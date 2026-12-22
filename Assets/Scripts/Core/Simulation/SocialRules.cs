using System;
using System.Collections.Generic;

namespace Tokimemo.Simulation
{
    /// <summary>Jenis kontak tidak langsung per NPC per hari (kolom indirect_contact_today).</summary>
    public static class IndirectContact
    {
        public const int None = 0;
        /// <summary>Hadir AK-01 (khusus Xiang Bai): LN -R, DS tidak direset.</summary>
        public const int Lecture = 1;
        /// <summary>SO-02 efektif: LN -R, DS direset ke 0.</summary>
        public const int So02 = 2;
    }

    public class SocialEndOfDayResult
    {
        public int newRumorLevel;
        public bool explosionTriggered;
        public int socialLockUntilDay;
        public int dPh;
        public int dMh;
    }

    /// <summary>
    /// Aturan sosial Bab 3 revisi 15 Des 2026 (Persamaan 3.2, Persamaan 3.3, Tabel 3.5-3.7).
    /// Satu-satunya implementasi akhir hari untuk runtime (SocialManager) dan simulasi (ActivityRules).
    /// </summary>
    public static class SocialRules
    {
        public const int XIANG_BAI_NPC_ID = 101;
        public const string So02IneffectiveNote = "Kamu baru saja menghubunginya.";

        /// <summary>Persamaan 3.2, urutan kasus: tatap muka, kontak tidak langsung sah, hadir, AWAY.</summary>
        public static int NextLoneliness(int ln, bool faceToFace, bool indirectContact, bool away, BalanceConfig cfg)
        {
            if (faceToFace) return 0;
            if (indirectContact) return Math.Max(0, ln - cfg.LnDailyChange);
            if (away) return ln;
            return Math.Min(100, ln + cfg.LnDailyChange);
        }

        /// <summary>DS direset oleh tatap muka dan SO-02 efektif; selain itu +1 per hari kalender (termasuk saat AWAY dan hari AK-01).</summary>
        public static int NextDaysSince(int ds, bool faceToFace, int indirectContact)
        {
            return (faceToFace || indirectContact == IndirectContact.So02) ? 0 : ds + 1;
        }

        public static bool IsSo02Effective(int daysSince, BalanceConfig cfg) => daysSince >= cfg.So02EffectiveDsMin;

        /// <summary>Gain Guanxi SO-02 efektif: tidak melewati so02_guanxi_cap dan tidak pernah menurunkan GX.</summary>
        public static int So02GuanxiGain(int currentGx, int baseGain, BalanceConfig cfg)
        {
            if (baseGain <= 0) return baseGain;
            return Math.Max(0, Math.Min(baseGain, cfg.So02GuanxiCap - currentGx));
        }

        /// <summary>
        /// Delta SO-02 di luar Resolve (fallback APPLY_ACTIVITY event): efektif bila DS >= so02_effective_ds_min,
        /// Guanxi dibatasi so02_guanxi_cap, kontak tak langsung (bukan tatap muka). Tidak efektif = tanpa efek.
        /// </summary>
        public static NpcRelationDelta So02Delta(int npcId, int daysSince, int currentGx, int baseGain, BalanceConfig cfg)
        {
            var nd = new NpcRelationDelta { npcId = npcId };
            if (IsSo02Effective(daysSince, cfg))
            {
                nd.deltaGuanxi = So02GuanxiGain(currentGx, baseGain, cfg);
                nd.indirectContact = IndirectContact.So02;
            }
            return nd;
        }

        /// <summary>Level rumor dari RC tertinggi (Tabel 3.6). Setelah ledakan (sekali per permainan) maksimal 2.</summary>
        public static int RumorLevelFromMaxRc(int maxRc, bool alreadyExploded, BalanceConfig cfg)
        {
            int level = maxRc <= 0 ? 0 : (maxRc < cfg.RumorLevel2Rc ? 1 : (maxRc < cfg.RumorLevel3Rc ? 2 : 3));
            if (level == 3 && alreadyExploded && cfg.RumorExplodeOnce) level = 2;
            return level;
        }

        /// <summary>Tabel 3.6 level 2: gain CE positif dari aktivitas sosial dikalikan rumor_level2_social_ce_mult.</summary>
        public static int SocialCeGain(int ce, int rumorLevel, BalanceConfig cfg)
        {
            return ce > 0 && rumorLevel >= 2 ? BalanceConfig.FloorGainMin1(ce, cfg.RumorLevel2SocialCeMult) : ce;
        }

        /// <summary>
        /// Tabel 3.6 level 2: event dengan min_guanxi >= rumor_level2_event_gx_lock terkunci.
        /// Main story (ST-MS) dan adegan fallback (judul fb_*) tidak pernah terkunci.
        /// Dipakai bersama EventManager.EvaluateConditions dan SimEventRunner.EvaluateEventConditions.
        /// </summary>
        public static bool IsEventLockedByRumor(int eventId, string eventTitle, int minGuanxi, int rumorLevel, BalanceConfig cfg)
        {
            if (rumorLevel < 2 || EventHistorySnapshot.IsMainStoryEvent(eventId)) return false;
            if (eventTitle != null && eventTitle.StartsWith("fb_", StringComparison.OrdinalIgnoreCase)) return false;
            if (cfg == null) cfg = BalanceConfig.CreateDefaults(suppressWarnings: true);
            return minGuanxi >= cfg.RumorLevel2EventGxLock;
        }

        /// <summary>Umpan balik pemain saat level rumor NAIK ke 1 atau 2; null bila tetap, turun, atau meledak (level 3 punya event 1).</summary>
        public static string RumorRiseMessage(int previousLevel, int newLevel)
        {
            if (newLevel <= previousLevel) return null;
            if (newLevel == 1) return "Kamu merasa ada yang membicarakanmu di belakang\u2026";
            if (newLevel == 2) return "Beberapa teman menghindarimu saat makan siang.";
            return null;
        }

        public static int ReduceRumor(int rc, int amount) => Math.Max(0, rc - Math.Max(0, amount));

        /// <summary>Menerapkan delta relasi aktivitas ke SimNpcRelation (LN tidak diubah; dievaluasi akhir hari).</summary>
        public static void ApplyRelationDelta(SimNpcRelation rel, NpcRelationDelta nd)
        {
            if (rel == null) return;
            rel.guanxiScore = Math.Max(0, Math.Min(100, rel.guanxiScore + nd.deltaGuanxi));
            if (nd.markInteractedToday) rel.interactedToday = true;
            if (nd.indirectContact > rel.indirectContactToday) rel.indirectContactToday = nd.indirectContact;
            if (nd.indirectContact == IndirectContact.So02) rel.daysSinceLastInteract = 0;
            if (nd.rumorReduction > 0) rel.rumorContribution = ReduceRumor(rel.rumorContribution, nd.rumorReduction);
            ActivityRules.UpdateAffectionState(rel);
        }

        /// <summary>
        /// Evaluasi akhir hari: LN (Pers. 3.2), DS, RC (+rc_daily_gain bila LN >= ln_rumor setelah LN diperbarui),
        /// level rumor dari RC tertinggi, ledakan sekali per permainan, dan efek harian level 1-2 (Tabel 3.6).
        /// Mengubah relasi di tempat; efek PH/MH dikembalikan untuk diterapkan pemanggil.
        /// </summary>
        public static SocialEndOfDayResult ProcessEndOfDay(IList<SimNpcRelation> relations, int day, bool alreadyExploded, BalanceConfig cfg)
        {
            if (cfg == null) cfg = BalanceConfig.CreateDefaults();
            var result = new SocialEndOfDayResult();
            int maxRc = 0;

            foreach (var rel in relations)
            {
                bool faceToFace = rel.interactedToday;
                int indirect = rel.indirectContactToday;
                rel.interactedToday = false;
                rel.indirectContactToday = IndirectContact.None;

                // NPC yang belum dikenal (affectionState < 0, mis. Yang Mei sebelum Hari 4) tidak dievaluasi
                if (rel.affectionState < 0) continue;

                bool away = NpcPresence.IsAway(rel.npcId, day);
                rel.lonelinessMeter = NextLoneliness(rel.lonelinessMeter, faceToFace, indirect != IndirectContact.None, away, cfg);
                rel.daysSinceLastInteract = NextDaysSince(rel.daysSinceLastInteract, faceToFace, indirect);
                if (rel.lonelinessMeter >= cfg.LnRumor)
                {
                    rel.rumorContribution = Math.Min(100, rel.rumorContribution + cfg.RcDailyGain);
                }
                maxRc = Math.Max(maxRc, rel.rumorContribution);
            }

            result.newRumorLevel = RumorLevelFromMaxRc(maxRc, alreadyExploded, cfg);

            if (result.newRumorLevel == 3)
            {
                result.explosionTriggered = true;
                result.socialLockUntilDay = day + cfg.RumorExplodeSocialLockDays;
                result.dMh = cfg.RumorExplodeMhPenalty;
                foreach (var rel in relations)
                {
                    rel.rumorContribution = 0;
                    if (rel.affectionState < 0) continue;
                    rel.guanxiScore = Math.Max(0, rel.guanxiScore + cfg.RumorExplodeGxPenalty);
                }
            }
            else if (result.newRumorLevel >= 1)
            {
                // Tabel 3.6: Guanxi harian berlaku sama di level 1 dan 2 (tidak ditumpuk); PH/MH hanya level 2
                foreach (var rel in relations)
                {
                    if (rel.affectionState < 0) continue;
                    rel.guanxiScore = Math.Max(0, rel.guanxiScore + cfg.RumorLevel1GxDaily);
                }
                if (result.newRumorLevel == 2)
                {
                    result.dPh = cfg.RumorLevel2PhDaily;
                    result.dMh = cfg.RumorLevel2MhDaily;
                }
            }

            foreach (var rel in relations) ActivityRules.UpdateAffectionState(rel);
            return result;
        }
    }
}
