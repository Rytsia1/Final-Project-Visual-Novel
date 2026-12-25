using System;
using System.Collections.Generic;

namespace Tokimemo.Simulation
{
    public class ActivityChoice
    {
        public int targetNpcId;
        public int companionNpcId;
        public bool choosePractical; // false = AT (Teori), true = AP (Praktik)
        public string appNameToLearn;
        public WeChatMessageChoices? weChatChoices;
        public List<int> partyNpcIds;
        public bool forceSuccess; // true untuk jalur paksa FORCE_ACTIVITY_NEXT_BLOCK (UR-01/UR-06)
        public bool bypassReqChecks; // true untuk eksekusi deklaratif APPLY_ACTIVITY dari naskah event
        public bool isLateClass;     // true untuk AK-01 varian terlambat 调休 (gain AT x @late_class_gain_mult, GX 101)
    }

    public struct ActivityAvailability
    {
        public bool isAvailable;
        public bool isForcedSlot;
        public string reason;

        public static ActivityAvailability Ok(string note = "") => new ActivityAvailability { isAvailable = true, reason = note };
        public static ActivityAvailability Locked(string reason) => new ActivityAvailability { isAvailable = false, reason = reason };
    }

    public struct NpcRelationDelta
    {
        public int npcId;
        public int deltaGuanxi;
        public bool markInteractedToday;  // tatap muka
        public int indirectContact;       // IndirectContact.*
        public int rumorReduction;        // Tabel 3.7
    }

    public class ActivityOutcome
    {
        public bool valid = true;
        public bool succeeded = true;
        public string activityCode;
        public string activityName;
        public string blockReason;

        public int dPh;
        public int dMh;
        public int dLang;
        public int dEtiq;
        public int dTheory;
        public int dPractice;
        public int dAppLiteracy;
        public int dSnackStock;
        public string learnedAppName;

        public List<NpcRelationDelta> npcDeltas = new List<NpcRelationDelta>();
        public int globalRumorAdd;
        public bool clearsHomesick;
        public bool addsSickExtraDay;
        public bool marksUr01Done;
        public bool marksCardCollected;
        public bool isSocialSlot;
        public int rumorReduction;   // Tabel 3.7, terisi juga saat pratinjau tanpa target
        public bool recordsWeChatDailyLimit;
        public bool recordsQuickDailyLimit;
        public bool so02Ineffective;   // SO-02 dengan DS < so02_effective_ds_min: tanpa efek, UI "Kamu baru saja menghubunginya."
        public string failEventCode;
        public int slotsUsed;
        public bool endsDay;

        public StatusFlag statusesBefore;
        public CalendarModifierSet calendarMods;
        public string summaryNote;
    }

    public class EndOfDayOutcome
    {
        public bool hadNoSocialToday;
        public int noSocialMhPenalty;
        public int withdrawnExtraLoneliness;
        public List<int> brokenPromiseNpcIds = new List<int>();
        public bool ur01LatePenaltyApplied;
        public bool ur01ReminderDue;
        public bool recoveredFromBurnout;
        public bool burnoutTriggeredByPh;
        public bool burnoutTriggeredByMh;
        public int recoverPh;
        public int recoverMh;
        public int burnoutPenaltyCe;
        public int burnoutPenaltyAt;
        public int newGlobalRumorLevel;
        public bool rumorExplosionTriggered;
    }

    /// <summary>
    /// Aturan ketersediaan (Check), resolusi efek (Resolve), dan evaluasi akhir hari murni C#.
    /// Satu sumber kebenaran untuk gameplay runtime (ActivityExecutor) dan simulator balancing.
    /// </summary>
    public static class ActivityRules
    {
        public const int LECTURER_NPC_ID = 101;

        /// <summary>
        /// Menghitung card_due_day = hari UR-01 selesai + card_due_offset_days (14),
        /// digeser ke hari kerja berikutnya bila jatuh di akhir pekan atau libur nasional (CalendarDays).
        /// </summary>
        public static int ComputeCardDueDay(int completedDay, int offsetDays = 14)
        {
            int target = completedDay + offsetDays;
            while (target <= 60 && !CalendarDays.IsWorkday(target))
            {
                target++;
            }
            return target;
        }

        /// <summary>
        /// Menghitung hari kerja ke-6 sejak card_due_day (hari pemicu EV-01d terlambat, event 1114).
        /// Jendela pengambilan kartu = 5 hari kerja mulai card_due_day (inklusif).
        /// </summary>
        public static int ComputeCardOverdueDay(int cardDueDay)
        {
            if (cardDueDay <= 0) return int.MaxValue;
            int workdaysSeen = 0;
            int d = cardDueDay;
            while (d <= 200)
            {
                if (CalendarDays.IsWorkday(d))
                {
                    workdaysSeen++;
                    if (workdaysSeen == 6) return d;
                }
                d++;
            }
            return cardDueDay + 7;
        }

        /// <summary>
        /// Aturan bersama runtime & simulator: apakah izin tinggal wajib dipaksa hari ini (EV-01c).
        /// </summary>
        public static bool ShouldForceAdmin(SimState state, BalanceConfig cfg)
        {
            if (state == null) return false;
            if (cfg == null) cfg = BalanceConfig.CreateDefaults();
            return !state.ur01Completed && state.day > cfg.AdminDeadlineDay && state.IsWorkday;
        }

        public static string GetActiveLockedSlotRule(SimState state, BalanceConfig cfg)
        {
            if (state == null) return null;
            StatusFlag statuses = state.GetStatuses(cfg);
            if ((statuses & StatusFlag.Burnout) != 0) return null;

            if (state.IsWorkday && state.timeBlock == SimTimeBlock.Pagi && (statuses & StatusFlag.Sick) == 0)
            {
                return "workday_pagi";
            }

            if (state.IsWorkday && state.IsTuesdayOrThursday && state.timeBlock == SimTimeBlock.Siang)
            {
                return "tue_thu_siang";
            }

            return null;
        }

        public static ActivityAvailability Check(
            ActivityDefinition def,
            SimState state,
            BalanceConfig cfg,
            int targetNpcId = 0)
        {
            if (def == null || state == null) return ActivityAvailability.Locked("Data aktivitas tidak valid.");
            if (!def.isEnabled) return ActivityAvailability.Locked("Aktivitas dinonaktifkan.");
            if (cfg == null) cfg = BalanceConfig.CreateDefaults();

            if (string.Equals(def.allowedBlocks, "Event", StringComparison.OrdinalIgnoreCase))
            {
                return ActivityAvailability.Locked("Hanya dipicu oleh event ujian resmi.");
            }

            StatusFlag statuses = state.GetStatuses(cfg);
            bool isBurnout = (statuses & StatusFlag.Burnout) != 0;
            bool isSick = (statuses & StatusFlag.Sick) != 0;
            bool isWithdrawn = (statuses & StatusFlag.Withdrawn) != 0;

            // 1. Burnout mengunci semua aktivitas kecuali PU-01 (Tidur)
            if (isBurnout && !def.endsDay)
            {
                return ActivityAvailability.Locked("Kondisi Burnout: wajib tidur untuk pemulihan darurat.");
            }

            // 2. Cek tipe hari
            if (string.Equals(def.dayType, "Workday", StringComparison.OrdinalIgnoreCase) && !state.IsWorkday)
            {
                return ActivityAvailability.Locked("Hanya tersedia pada hari kerja (Senin-Jumat).");
            }
            if (string.Equals(def.dayType, "Weekend", StringComparison.OrdinalIgnoreCase) && state.IsWorkday)
            {
                return ActivityAvailability.Locked("Hanya tersedia pada akhir pekan (Sabtu-Minggu).");
            }

            // 3. Cek blok waktu
            if (!def.IsBlockAllowed(state.BlockName))
            {
                return ActivityAvailability.Locked($"Tidak tersedia di blok {state.BlockName} (khusus: {def.allowedBlocks}).");
            }

            // 4. Cek status khusus (mis. Sick untuk UR-04, IZ-*)
            if (!string.IsNullOrEmpty(def.reqStatus))
            {
                if (string.Equals(def.reqStatus, "Sick", StringComparison.OrdinalIgnoreCase) && !isSick)
                {
                    return ActivityAvailability.Locked($"Hanya tersedia saat status Sakit (PH < {cfg.SickPhBelow}).");
                }
            }

            // 5. Pagi hari kerja saat Sakit: kelas wajib diganti pilihan izin IZ-01/02/03
            if (state.IsWorkday && state.timeBlock == SimTimeBlock.Pagi && isSick)
            {
                bool isIzin = string.Equals(def.category, "Izin", StringComparison.OrdinalIgnoreCase);
                if (!isIzin && !def.IsQuickAction && !def.endsDay)
                {
                    return ActivityAvailability.Locked("Sedang Sakit di Pagi hari kerja: pilih cara izin kuliah.");
                }
            }

            // 6. Aturan slot terkunci (AK-01 Pagi hari kerja, AK-02 Siang Selasa & Kamis)
            string activeLock = GetActiveLockedSlotRule(state, cfg);
            if (!string.IsNullOrEmpty(activeLock))
            {
                bool matchesLock = string.Equals(def.lockedSlotRule, activeLock, StringComparison.OrdinalIgnoreCase);
                if (matchesLock)
                {
                    return new ActivityAvailability { isAvailable = true, isForcedSlot = true, reason = "Jadwal wajib blok ini." };
                }

                // Pada slot terkunci: aktivitas yang memakai slot terkunci kecuali slot wajib itu sendiri.
                // Aksi cepat (slotsUsed == 0 & !endsDay) tetap boleh dilakukan di Siang Sel/Kam (mis. SO-02),
                // tetapi Pagi hari kerja dieksekusi otomatis untuk AK-01.
                if (string.Equals(activeLock, "workday_pagi", StringComparison.OrdinalIgnoreCase))
                {
                    if (!def.endsDay)
                        return ActivityAvailability.Locked("Pagi hari kerja terkunci ke Kuliah Teori Wajib.");
                }
                else if (string.Equals(activeLock, "tue_thu_siang", StringComparison.OrdinalIgnoreCase))
                {
                    bool allowCardPickup = string.Equals(def.activityCode, "UR-06", StringComparison.OrdinalIgnoreCase)
                        && state.ur01Completed && !state.cardCollected && state.cardDueDay > 0 && state.day >= state.cardDueDay;
                    if (def.slotsUsed > 0 && !allowCardPickup)
                        return ActivityAvailability.Locked("Siang Selasa & Kamis terkunci ke Praktikum Lab Wajib.");
                }
            }

            // 7. Status Menarik Diri (MH < 15): semua kategori Sosial terkunci kecuali SO-02 (dan SO-90 non-survei)
            if (isWithdrawn &&
                string.Equals(def.category, "Sosial", StringComparison.OrdinalIgnoreCase) &&
                def.isSocial &&
                !string.Equals(def.activityCode, "SO-02", StringComparison.OrdinalIgnoreCase))
            {
                return ActivityAvailability.Locked("Menarik Diri (MH < 15): aktivitas sosial terkunci kecuali Sapa Tongxin.");
            }

            // 7b. Tabel 3.6 ledakan rumor: beberapa hari tidak ada NPC yang mau diajak bicara (SO-01..SO-09, termasuk SO-02)
            if (state.socialLockUntilDay >= state.day &&
                string.Equals(def.category, "Sosial", StringComparison.OrdinalIgnoreCase) &&
                def.isSocial)
            {
                return ActivityAvailability.Locked($"Rumor meledak: belum ada yang mau diajak bicara (sampai Hari {state.socialLockUntilDay}).");
            }

            // 8. Prasyarat keras IZ-02 (AL >= 1 atau LP >= gate_lp_portal)
            if (string.Equals(def.reqAlt, "app_or_lang", StringComparison.OrdinalIgnoreCase))
            {
                int lpReq = GetEffectiveLpGate(def, cfg);
                int appReq = Math.Max(1, def.reqMinApp);
                if (state.appLiteracy < appReq && state.lp < lpReq)
                {
                    return ActivityAvailability.Locked($"Butuh Literasi Aplikasi >= {appReq} atau Bahasa >= {lpReq}.");
                }
            }

            // 9. Prasyarat item (SO-03 stok camilan)
            if (string.Equals(def.reqItem, "snack", StringComparison.OrdinalIgnoreCase) && state.snackStock < 1)
            {
                return ActivityAvailability.Locked("Stok camilan Indonesia habis (0).");
            }

            // 10. UR-05: masih ada aplikasi lokal yang belum dipelajari
            if (string.Equals(def.activityCode, "UR-05", StringComparison.OrdinalIgnoreCase) && state.GetNextUnlearnedApp() == null)
            {
                return ActivityAvailability.Locked("Keempat aplikasi lokal sudah dikuasai (AL 4/4).");
            }

            // 11. UR-01: bila sudah tuntas
            if (string.Equals(def.activityCode, "UR-01", StringComparison.OrdinalIgnoreCase) && state.ur01Completed)
            {
                return ActivityAvailability.Locked("Administrasi / izin tinggal sudah selesai.");
            }

            // 11b. UR-06: hanya tersedia setelah UR-01 selesai, kartu belum diambil, dan berada di jendela 5 hari kerja
            if (string.Equals(def.activityCode, "UR-06", StringComparison.OrdinalIgnoreCase))
            {
                if (!state.ur01Completed)
                    return ActivityAvailability.Locked("Selesaikan pengurusan izin tinggal terlebih dahulu.");
                if (state.cardCollected)
                    return ActivityAvailability.Locked("Kartu izin tinggal sudah diambil.");
                if (state.cardDueDay <= 0 || state.day < state.cardDueDay)
                    return ActivityAvailability.Locked($"Kartu izin belum jadi (mulai Hari {state.cardDueDay}).");
                if (state.day >= ComputeCardOverdueDay(state.cardDueDay))
                    return ActivityAvailability.Locked("Jendela pengambilan mandiri sudah lewat; ikuti arahan dosen.");
            }

            // 11c. NPC target belum dikenal (affection_state < 0) atau sedang pulang kampung (AWAY)
            if (targetNpcId > 0)
            {
                var targetRel = state.FindRelation(targetNpcId);
                if (targetRel != null && targetRel.affectionState < 0)
                {
                    return ActivityAvailability.Locked("Belum mengenal NPC ini.");
                }

                // SO-09 hanya untuk teman: menelepon dosen larut malam melanggar etika
                if (targetNpcId == LECTURER_NPC_ID && string.Equals(def.activityCode, "SO-09", StringComparison.OrdinalIgnoreCase))
                {
                    return ActivityAvailability.Locked("Menelepon dosen larut malam tidak sopan. Temui langsung di kampus (Siang).");
                }

                bool requiresPhysicalPresence =
                    string.Equals(def.activityCode, "SO-01", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(def.activityCode, "SO-03", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(def.activityCode, "SO-04", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(def.activityCode, "SO-05", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(def.activityCode, "SO-06", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(def.activityCode, "SO-07", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(def.activityCode, "SO-08", StringComparison.OrdinalIgnoreCase);
                if (requiresPhysicalPresence && NpcPresence.IsAway(targetNpcId, state.day))
                {
                    return ActivityAvailability.Locked("Sedang pulang kampung.");
                }
            }

            // 12. Batas harian
            if (def.dailyLimit > 0)
            {
                if (string.Equals(def.activityCode, "SO-02", StringComparison.OrdinalIgnoreCase))
                {
                    if (targetNpcId > 0 && state.wechatGreetedNpcIdsToday.Contains(targetNpcId))
                    {
                        return ActivityAvailability.Locked("Sudah menyapa NPC ini lewat Tongxin hari ini (maks 1x/NPC/hari).");
                    }
                    if (targetNpcId == 0 && state.relations.Count > 0)
                    {
                        bool anyLeft = false;
                        foreach (var r in state.relations)
                        {
                            if (r.affectionState >= 0 && !state.wechatGreetedNpcIdsToday.Contains(r.npcId)) { anyLeft = true; break; }
                        }
                        if (!anyLeft)
                            return ActivityAvailability.Locked("Semua NPC sudah disapa lewat Tongxin hari ini.");
                    }
                }
                else
                {
                    if (state.quickActionCountToday.TryGetValue(def.activityCode, out int cnt) && cnt >= def.dailyLimit)
                    {
                        return ActivityAvailability.Locked($"Batas harian tercapai ({cnt}/{def.dailyLimit}).");
                    }
                }
            }

            // 13. Syarat etika keras jika ada (di luar UR/IZ)
            if (def.reqMinEtiq > 0 && state.ce < def.reqMinEtiq)
            {
                return ActivityAvailability.Locked($"Butuh Etika >= {def.reqMinEtiq}.");
            }

            return ActivityAvailability.Ok();
        }

        public static int GetEffectiveLpGate(ActivityDefinition def, BalanceConfig cfg)
        {
            if (def == null) return 0;
            if (cfg == null) cfg = BalanceConfig.CreateDefaults();

            switch (def.activityCode?.ToUpperInvariant())
            {
                case "UR-03": return cfg.GateLpKuaidi;
                case "UR-02": return cfg.GateLpFood;
                case "IZ-02": return cfg.GateLpPortal;
                case "AK-02": return cfg.GateLpLab;
                case "UR-04": return cfg.GateLpClinic;
                case "UR-01": return cfg.GateLpAdmin;
                default: return def.reqMinLang;
            }
        }

        /// <summary>
        /// Menghitung seluruh efek bersih aktivitas (tanpa mengubah state).
        /// Memperhitungkan gerbang bahasa/aplikasi/pendamping, etika WeChat, modifier kalender,
        /// status efek (Brain Fog, Homesick), dan status canggung NPC.
        /// </summary>
        public static ActivityOutcome Resolve(
            ActivityDefinition def,
            SimState state,
            BalanceConfig cfg,
            ActivityChoice choice = null)
        {
            if (cfg == null) cfg = BalanceConfig.CreateDefaults();
            choice = choice ?? new ActivityChoice();

            int targetNpcId = choice.targetNpcId > 0 ? choice.targetNpcId : def.GetFixedTargetNpcId();
            var avail = choice.bypassReqChecks
                ? ActivityAvailability.Ok("Dieksekusi oleh aksi event.")
                : Check(def, state, cfg, targetNpcId);
            // Jalur paksa FORCE_ACTIVITY_NEXT_BLOCK (UR-01 / UR-06) melewati kunci jendela/slot selama tidak Burnout
            if (!avail.isAvailable && choice.forceSuccess &&
                (string.Equals(def.activityCode, "UR-01", StringComparison.OrdinalIgnoreCase) ||
                 string.Equals(def.activityCode, "UR-06", StringComparison.OrdinalIgnoreCase)) &&
                (state.GetStatuses(cfg) & StatusFlag.Burnout) == 0)
            {
                avail = ActivityAvailability.Ok("Dipaksa oleh event tenggat.");
            }

            StatusFlag statuses = state.GetStatuses(cfg);
            CalendarModifierSet cal = CalendarModifiers.For(state.day, cfg);

            var outcome = new ActivityOutcome
            {
                valid = avail.isAvailable,
                succeeded = avail.isAvailable,
                activityCode = def.activityCode,
                activityName = def.activityName,
                blockReason = avail.reason,
                slotsUsed = def.slotsUsed,
                endsDay = def.endsDay,
                statusesBefore = statuses,
                calendarMods = cal,
                // SO-09 (telepon) bukan tatap muka: janji bertemu tidak terpenuhi
                isSocialSlot = def.isSocial && def.slotsUsed > 0 && !string.Equals(def.activityCode, "SO-09", StringComparison.OrdinalIgnoreCase)
            };

            if (!avail.isAvailable)
            {
                return outcome;
            }

            string code = def.activityCode.ToUpperInvariant();
            bool isPhoneCall = code == "SO-09"; // satu-satunya reduksi rumor tanpa tatap muka (Tabel 3.7)

            // 1. Delta dasar
            int dPh = def.deltaPh;
            int dMh = def.deltaMh;
            int dLang = def.deltaLang;
            int dEtiq = def.deltaEtiq;
            int dTheory = def.deltaTheory;
            int dPractice = def.deltaPractice;
            int dGx = def.deltaGuanxi;
            // loneliness_reduction tidak dipakai lagi: LN dihitung akhir hari lewat SocialRules (Persamaan 3.2)
            bool isSo02 = code == "SO-02";
            bool so02Effective = false;
            int rcReduction = 0;

            // Sinkronkan nilai config untuk aktivitas khusus agar 0 angka hardcode
            if (code == "PU-01")
            {
                // Preview menampilkan pemulihan tidur; efek aktual diterapkan saat EndOfDay agar tidak ganda
                if ((statuses & StatusFlag.Burnout) != 0)
                {
                    dPh = cfg.BurnoutRecoverPh;
                    dMh = cfg.BurnoutRecoverMh;
                    dEtiq = cfg.BurnoutPenaltyCe;
                    dTheory = cfg.BurnoutPenaltyAt;
                }
                else
                {
                    dPh = SleepGain(state.ph, cfg.RestRecoverPh, cfg);
                    dMh = SleepGain(state.mh, cfg.RestRecoverMh, cfg);
                }
            }
            else if (code == "PU-02")
            {
                dPh = cfg.NapRecoverPh;
                dMh = cfg.NapRecoverMh;
            }
            else if (code == "PU-04" && (statuses & StatusFlag.Homesick) != 0)
            {
                dMh = cfg.Pu04HomesickMh;
                outcome.clearsHomesick = true;
            }
            else if (code == "IZ-01" || code == "IZ-02" || code == "IZ-03")
            {
                dPh = (statuses & StatusFlag.Sick) != 0 ? cfg.SickIzinPhRecover : 0;
                if (code == "IZ-03")
                {
                    dTheory = cfg.BolosAtPenalty;
                    dGx = cfg.BolosGxPenalty;
                    outcome.globalRumorAdd = cfg.BolosRumor;
                }
            }

            // Pilihan AT atau AP (AK-03, SO-04)
            if (def.acadChoice)
            {
                if (choice.choosePractical) dTheory = 0;
                else dPractice = 0;
            }

            // Kuliah pengganti 调休 varian terlambat (Event 1440/1441): gain AT x @late_class_gain_mult
            if (choice.isLateClass && code == "AK-01" && dTheory > 0)
            {
                dTheory = BalanceConfig.FloorGainMin1(dTheory, cfg.LateClassGainMult);
            }

            // 2. Cek gerbang urusan harian (UR-01, UR-02, UR-03, UR-04)
            if (code == "UR-01" || code == "UR-02" || code == "UR-03" || code == "UR-04")
            {
                bool passedGate = choice.forceSuccess || EvaluateUrGate(def, state, cfg, choice.companionNpcId);
                if (!passedGate)
                {
                    outcome.succeeded = false;
                    dPh = def.failDeltaPh;
                    dMh = def.failDeltaMh;
                    dLang = 0;
                    dEtiq = 0;
                    dTheory = 0;
                    dPractice = 0;
                    outcome.failEventCode = def.failEventCode;
                    if (code == "UR-04")
                    {
                        outcome.addsSickExtraDay = true;
                    }
                    outcome.summaryNote = "Gagal melewati gerbang bahasa/aplikasi.";
                }
                else
                {
                    if (code == "UR-01") outcome.marksUr01Done = true;
                    if (code == "UR-04") outcome.summaryNote = "Berhasil berobat di klinik.";
                }
            }

            // 2b. UR-06 Ambil Kartu Izin: selalu menandai kartu sudah diambil
            if (code == "UR-06")
            {
                outcome.marksCardCollected = true;
                outcome.summaryNote = "Kartu izin tinggal berhasil diambil.";
            }

            // 3. UR-05: belajar 1 aplikasi lokal
            if (code == "UR-05")
            {
                string requestedApp = SimConditionData.NormalizeAppName(choice.appNameToLearn);
                string chosenApp = !string.IsNullOrEmpty(requestedApp) && !state.HasLearnedApp(requestedApp)
                    ? requestedApp
                    : state.GetNextUnlearnedApp();
                outcome.learnedAppName = chosenApp;
                outcome.dAppLiteracy = string.IsNullOrEmpty(chosenApp) ? 0 : 1;
            }

            // 4. SO-03: konsumsi stok camilan
            if (string.Equals(def.reqItem, "snack", StringComparison.OrdinalIgnoreCase))
            {
                outcome.dSnackStock = -1;
            }

            // 5. AK-02: LP < gate_lp_lab -> gain AP x0.5
            if (code == "AK-02" && state.lp < cfg.GateLpLab && dPractice > 0)
            {
                dPractice = BalanceConfig.FloorGainMin1(dPractice, cfg.LabLowLpApMult);
                outcome.summaryNote = $"Bahasa < {cfg.GateLpLab}: gain Praktik x{cfg.LabLowLpApMult:0.##}.";
            }

            // 6. Reduksi Rumor Contribution Tabel 3.7 (SO-04 membantu tugas hanya bila CE cukup)
            if (code == "SO-01")
            {
                rcReduction = cfg.RcReduceMeal;
            }
            else if (code == "SO-04" && state.ce >= cfg.RcReduceHelpMinCe)
            {
                rcReduction = cfg.RcReduceHelp;
            }
            else if (code == "SO-08")
            {
                rcReduction = cfg.RcReduceTalk;
            }
            else if (isPhoneCall)
            {
                rcReduction = cfg.RcReducePhone;
            }
            outcome.rumorReduction = rcReduction;

            // 6b. SO-02 efektif hanya bila DS >= so02_effective_ds_min; Guanxi tidak melewati so02_guanxi_cap
            if (isSo02)
            {
                var so02Rel = targetNpcId > 0 ? state.FindRelation(targetNpcId) : null;
                so02Effective = so02Rel != null && SocialRules.IsSo02Effective(so02Rel.daysSinceLastInteract, cfg);
                dGx = so02Effective ? SocialRules.So02GuanxiGain(so02Rel.guanxiScore, dGx, cfg) : 0;
            }

            // 7. Etika chat WeChat ke Laoshi (SO-02 target 101 & IZ-01).
            //    Penalti (Modifier D) berlaku di setiap pesan; bonus CE SO-02 hanya bila SO-02 efektif.
            if ((isSo02 && targetNpcId == LECTURER_NPC_ID) || code == "IZ-01")
            {
                var wcChoices = choice.weChatChoices ?? WeChatMessageChoices.PoliteDefault;
                bool isNight = state.timeBlock == SimTimeBlock.Malam;
                bool isIzin = code == "IZ-01";
                var wcEval = EtiquetteRules.EvaluateWeChat(wcChoices, isNight, isIzin, cfg);

                dGx += wcEval.totalGuanxiPenalty;
                bool grantsCe = !isSo02 || so02Effective;
                if (grantsCe) dEtiq += wcEval.bonusEtiquette;
                if (!wcEval.passedAll)
                {
                    outcome.summaryNote = "Pelanggaran etika Tongxin: " + string.Join(", ", wcEval.violations);
                }
                else if (grantsCe)
                {
                    outcome.summaryNote = $"Etika Tongxin sempurna (CE +{wcEval.bonusEtiquette}).";
                }
            }

            if (isSo02 && !so02Effective)
            {
                outcome.summaryNote = string.IsNullOrEmpty(outcome.summaryNote)
                    ? SocialRules.So02IneffectiveNote
                    : SocialRules.So02IneffectiveNote + " " + outcome.summaryNote;
            }

            // 8. Modifier kalender pada biaya negatif (ceil)
            if (dPh < 0)
            {
                dPh = BalanceConfig.CeilCost(dPh, cal.phAllMult);
            }
            if (dMh < 0)
            {
                double mhMult = cal.GetEffectiveMhMult(def.category);
                dMh = BalanceConfig.CeilCost(dMh, mhMult);
            }

            // 9. Status efek pada gain positif
            bool hasBrainFog = (statuses & StatusFlag.BrainFog) != 0;
            bool hasHomesick = (statuses & StatusFlag.Homesick) != 0;

            if (hasBrainFog)
            {
                if (dLang > 0) dLang = BalanceConfig.FloorGainMin1(dLang, cfg.BrainFogGainMult);
                if (dEtiq > 0) dEtiq = BalanceConfig.FloorGainMin1(dEtiq, cfg.BrainFogGainMult);
                if (dTheory > 0) dTheory = BalanceConfig.FloorGainMin1(dTheory, cfg.BrainFogGainMult);
                if (dPractice > 0) dPractice = BalanceConfig.FloorGainMin1(dPractice, cfg.BrainFogGainMult);
            }

            // Rumor level >= 2: gain CE dari bersosialisasi berkurang (Tabel 3.6)
            if (def.isSocial) dEtiq = SocialRules.SocialCeGain(dEtiq, state.globalRumorLevel, cfg);

            // Homesick hanya memengaruhi gain MH dari aktivitas sosial (bukan PU-04)
            if (hasHomesick && def.isSocial && dMh > 0)
            {
                dMh = BalanceConfig.FloorGainMin1(dMh, cfg.HomesickSocialMhMult);
            }

            // 10. Delta relasi NPC (dengan Brain Fog & Canggung >= 60 pada gain GX positif)
            if (code == "AK-01" && choice.isLateClass)
            {
                // Varian terlambat 调休: tetap dihitung tatap muka dengan Xiang Bai (keputusan 20 Des, #8)
                outcome.npcDeltas.Add(new NpcRelationDelta
                {
                    npcId = LECTURER_NPC_ID,
                    deltaGuanxi = cfg.LateClassGxPenalty,
                    markInteractedToday = true
                });
            }
            else if (code == "AK-01")
            {
                // Kehadiran Kuliah Teori: kontak tidak langsung sah dengan Xiang Bai (LN -R, DS tidak direset)
                outcome.npcDeltas.Add(new NpcRelationDelta
                {
                    npcId = SocialRules.XIANG_BAI_NPC_ID,
                    indirectContact = IndirectContact.Lecture
                });
            }

            // SO-02 dan telepon SO-09 bukan tatap muka; aktivitas sosial lain adalah tatap muka
            bool faceToFace = def.isSocial && !isSo02 && !isPhoneCall;
            int indirect = isSo02 && so02Effective ? IndirectContact.So02 : IndirectContact.None;
            outcome.so02Ineffective = isSo02 && !so02Effective;

            if (string.Equals(def.guanxiTarget, "party", StringComparison.OrdinalIgnoreCase))
            {
                List<int> party = (choice.partyNpcIds != null && choice.partyNpcIds.Count > 0)
                    ? choice.partyNpcIds
                    : (targetNpcId > 0 ? new List<int> { targetNpcId } : GetAllPeerNpcIds(state));

                foreach (int id in party)
                {
                    outcome.npcDeltas.Add(BuildNpcDelta(id, dGx, faceToFace, indirect, rcReduction, hasBrainFog, state, cfg));
                }
            }
            else if (choice.partyNpcIds != null && choice.partyNpcIds.Count > 0)
            {
                foreach (int id in choice.partyNpcIds)
                {
                    outcome.npcDeltas.Add(BuildNpcDelta(id, dGx, faceToFace, indirect, rcReduction, hasBrainFog, state, cfg));
                }
            }
            else if (targetNpcId > 0 && (dGx != 0 || def.isSocial))
            {
                outcome.npcDeltas.Add(BuildNpcDelta(targetNpcId, dGx, faceToFace, indirect, rcReduction, hasBrainFog, state, cfg));
            }

            // 11. Pelacakan batas harian
            if (def.dailyLimit > 0)
            {
                if (code == "SO-02") outcome.recordsWeChatDailyLimit = true;
                else outcome.recordsQuickDailyLimit = true;
            }

            outcome.dPh = dPh;
            outcome.dMh = dMh;
            outcome.dLang = dLang;
            outcome.dEtiq = dEtiq;
            outcome.dTheory = dTheory;
            outcome.dPractice = dPractice;

            return outcome;
        }

        public static bool EvaluateUrGate(ActivityDefinition def, SimState state, BalanceConfig cfg, int companionNpcId)
        {
            int lpReq = GetEffectiveLpGate(def, cfg);
            int appReq = def.reqMinApp;

            // Cek apakah companion valid bila reqAlt == "companion"
            bool companionValid = false;
            if (string.Equals(def.reqAlt, "companion", StringComparison.OrdinalIgnoreCase) && companionNpcId > 0)
            {
                var rel = state.FindRelation(companionNpcId);
                if (rel != null && rel.guanxiScore >= cfg.CompanionMinGuanxi)
                {
                    companionValid = true;
                }
            }

            if (string.Equals(def.reqAlt, "companion", StringComparison.OrdinalIgnoreCase))
            {
                return state.lp >= lpReq || companionValid;
            }

            // UR-03 membutuhkan keduanya (LP >= 15 DAN AL >= 1); UR-02 butuh LP >= 20
            return state.lp >= lpReq && state.appLiteracy >= appReq;
        }

        private static NpcRelationDelta BuildNpcDelta(
            int npcId,
            int baseGx,
            bool faceToFace,
            int indirectContact,
            int rumorReduction,
            bool hasBrainFog,
            SimState state,
            BalanceConfig cfg)
        {
            int gx = baseGx;
            if (gx > 0)
            {
                if (hasBrainFog)
                {
                    gx = BalanceConfig.FloorGainMin1(gx, cfg.BrainFogGainMult);
                }

                var rel = state.FindRelation(npcId);
                if (rel != null && rel.lonelinessMeter >= cfg.LnAwkward)
                {
                    gx = BalanceConfig.FloorGainMin1(gx, cfg.LnAwkwardGainMult);
                }
            }

            return new NpcRelationDelta
            {
                npcId = npcId,
                deltaGuanxi = gx,
                markInteractedToday = faceToFace,
                indirectContact = indirectContact,
                rumorReduction = rumorReduction
            };
        }

        private static List<int> GetAllPeerNpcIds(SimState state)
        {
            var ids = new List<int>();
            foreach (var r in state.relations)
            {
                if (r.IsPeer && r.affectionState >= 0 && !NpcPresence.IsAway(r.npcId, state.day))
                {
                    ids.Add(r.npcId);
                }
            }
            return ids;
        }

        /// <summary>
        /// Menerapkan ActivityOutcome ke SimState (untuk simulator headless & unit test).
        /// Untuk PU-01 (endsDay), delta PH/MH tidak diterapkan di sini melainkan saat AdvanceEndOfDay(sleptEarly: true).
        /// </summary>
        public static void ApplyOutcome(SimState state, ActivityOutcome outcome, BalanceConfig cfg)
        {
            if (state == null || outcome == null || !outcome.valid) return;
            if (cfg == null) cfg = BalanceConfig.CreateDefaults();

            if (!outcome.endsDay)
            {
                ApplyStatsDelta(state, outcome.dPh, outcome.dMh, outcome.dLang, outcome.dEtiq, outcome.dTheory, outcome.dPractice, outcome.dAppLiteracy);
            }

            if (outcome.clearsHomesick)
            {
                state.homesickSuppressed = true;
            }

            if (outcome.addsSickExtraDay)
            {
                state.sickExtraDaysRemaining = Math.Max(state.sickExtraDaysRemaining, 1);
            }
            else if (string.Equals(outcome.activityCode, "UR-04", StringComparison.OrdinalIgnoreCase) && outcome.succeeded)
            {
                state.sickExtraDaysRemaining = 0;
            }

            if (outcome.marksUr01Done)
            {
                state.ur01Completed = true;
                state.cardDueDay = ComputeCardDueDay(state.day, cfg.CardDueOffsetDays);
            }

            if (outcome.marksCardCollected)
            {
                state.cardCollected = true;
            }

            if (outcome.dSnackStock != 0)
            {
                state.snackStock = Math.Max(0, state.snackStock + outcome.dSnackStock);
            }

            if (!string.IsNullOrEmpty(outcome.learnedAppName))
            {
                state.appsLearned.Add(outcome.learnedAppName);
                state.appLiteracy = Math.Min(4, state.appsLearned.Count);
            }

            foreach (var nd in outcome.npcDeltas)
            {
                var rel = state.FindRelation(nd.npcId);
                if (rel == null) continue;

                SocialRules.ApplyRelationDelta(rel, nd);

                if (outcome.recordsWeChatDailyLimit)
                {
                    state.wechatGreetedNpcIdsToday.Add(nd.npcId);
                }

                // Cek pemenuhan janji Q11 bila ini aktivitas sosial slot bersama NPC tersebut
                if (outcome.isSocialSlot)
                {
                    FulfillPromisesForNpc(state, nd.npcId, cfg);
                }
            }

            if (outcome.recordsQuickDailyLimit)
            {
                state.quickActionCountToday.TryGetValue(outcome.activityCode, out int c);
                state.quickActionCountToday[outcome.activityCode] = c + 1;
            }

            if (outcome.globalRumorAdd > 0)
            {
                foreach (var rel in state.relations)
                {
                    rel.rumorContribution = Clamp(rel.rumorContribution + outcome.globalRumorAdd, 0, 100);
                }
            }
        }

        public static void ApplyStatsDelta(
            SimState state,
            int dPh = 0, int dMh = 0, int dLang = 0, int dEtiq = 0, int dTheory = 0, int dPractice = 0, int dApp = 0)
        {
            int prevMh = state.mh;

            state.ph = Clamp(state.ph + dPh, 0, 100);
            state.mh = Clamp(state.mh + dMh, 0, 100);
            state.lp = Clamp(state.lp + dLang, 0, 100);
            state.ce = Clamp(state.ce + dEtiq, 0, 100);
            state.at = Clamp(state.at + dTheory, 0, 100);
            state.ap = Clamp(state.ap + dPractice, 0, 100);
            state.appLiteracy = Clamp(state.appLiteracy + dApp, 0, 4);

            // Homesick yang sempat diredakan PU-04 aktif kembali jika MH turun lagi
            if (state.homesickSuppressed && state.mh < prevMh)
            {
                state.homesickSuppressed = false;
            }

            if ((state.ph <= 0 || state.mh <= 0) && !state.isBurnedOut)
            {
                state.isBurnedOut = true;
            }
        }

        public static int FulfillPromisesForNpc(SimState state, int npcId, BalanceConfig cfg, bool allowMs4ProjectFulfill = false)
        {
            if (npcId == Ms4Rules.XIANG_BAI_NPC_ID && !allowMs4ProjectFulfill &&
                (state.ms4ProjectPromiseActive || state.ms5WrittenPromiseActive))
            {
                return 0;
            }
            int keptCount = 0;
            foreach (var p in state.promises)
            {
                if (p.status == 0 && p.npcId == npcId && state.day <= p.deadlineDay)
                {
                    p.status = 1;
                    keptCount++;
                    var rel = state.FindRelation(npcId);
                    if (rel != null)
                    {
                        rel.guanxiScore = Clamp(rel.guanxiScore + cfg.PromiseKeptGx, 0, 100);
                        UpdateAffectionState(rel);
                    }
                }
            }
            return keptCount;
        }

        /// <summary>
        /// Pemulihan tidur malam (awal maupun larut) berhenti di sleep_recover_cap dan tidak pernah menurunkan stat.
        /// Di atas batas itu Fisik/Mental hanya naik lewat aktivitas (istirahat, teman, keluarga).
        /// </summary>
        public static int SleepGain(int current, int recover, BalanceConfig cfg)
        {
            return Math.Max(0, Math.Min(recover, cfg.SleepRecoverCap - current));
        }

        /// <summary>
        /// Evaluasi akhir hari murni C#:
        /// 1) Penalti MH -5 bila 0 interaksi sosial hari ini (sebelum reset flag),
        /// 2) Loneliness tambahan bila Menarik Diri,
        /// 3) Tenggat janji Q11 & tenggat UR-01,
        /// 4) Decay loneliness & rumor (ambang Q13 & globalRumorLevel dari config),
        /// 5) Pemulihan tidur (Burnout / tidur awal / begadang),
        /// 6) Geser ke hari berikutnya Pagi.
        /// </summary>
        public static EndOfDayOutcome AdvanceEndOfDay(SimState state, bool sleptEarly, BalanceConfig cfg)
        {
            if (cfg == null) cfg = BalanceConfig.CreateDefaults();
            var eod = new EndOfDayOutcome();

            // 1. Cek hari tanpa interaksi sosial (SEBELUM reset flag interactedToday)
            if (!state.HasInteractedTodayWithAnyone())
            {
                eod.hadNoSocialToday = true;
                eod.noSocialMhPenalty = cfg.NoSocialDayMhPenalty;
                ApplyStatsDelta(state, dMh: cfg.NoSocialDayMhPenalty);
            }

            // 2. Status Menarik Diri -> loneliness semua NPC yang sudah dikenal +5 tambahan per hari
            StatusFlag statusesBeforeSleep = state.GetStatuses(cfg);
            if ((statusesBeforeSleep & StatusFlag.Withdrawn) != 0)
            {
                eod.withdrawnExtraLoneliness = cfg.WithdrawnExtraLoneliness;
                foreach (var rel in state.relations)
                {
                    if (rel.affectionState < 0 || NpcPresence.IsAway(rel.npcId, state.day)) continue;
                    rel.lonelinessMeter = Clamp(rel.lonelinessMeter + cfg.WithdrawnExtraLoneliness, 0, 100);
                }
            }

            // 3. Evaluasi tenggat janji (Q11)
            foreach (var p in state.promises)
            {
                if (p.status == 0 && state.day >= p.deadlineDay)
                {
                    p.status = 2; // Diingkari
                    eod.brokenPromiseNpcIds.Add(p.npcId);
                    var rel = state.FindRelation(p.npcId);
                    if (rel != null && rel.affectionState >= 0)
                    {
                        rel.guanxiScore = Clamp(rel.guanxiScore + cfg.PromiseBrokenGx, 0, 100);
                        UpdateAffectionState(rel);
                    }
                }
            }

            // 4. Tenggat wajib UR-01 kini ditangani oleh EV-01c (event 1112) pada hari kerja pertama
            //    setelah admin_deadline_day agar penalti terjadi tepat sekali dan izin selalu selesai (07 6.1 / 08 P4.4).

            // 5. Loneliness, DS, Rumor Contribution & level rumor (SocialRules, sama persis dengan runtime)
            var social = SocialRules.ProcessEndOfDay(state.relations, state.day, state.rumorLevel3ExplodedOnce, cfg);
            state.globalRumorLevel = social.newRumorLevel;
            if (social.explosionTriggered)
            {
                state.rumorLevel3ExplodedOnce = true;
                state.socialLockUntilDay = social.socialLockUntilDay;
                eod.rumorExplosionTriggered = true;
            }
            if (social.dPh != 0 || social.dMh != 0)
            {
                ApplyStatsDelta(state, dPh: social.dPh, dMh: social.dMh);
            }
            eod.newGlobalRumorLevel = state.globalRumorLevel;

            // 6. Pemulihan tidur malam
            if (state.isBurnedOut)
            {
                eod.burnoutTriggeredByPh = state.ph <= 0;
                eod.burnoutTriggeredByMh = state.mh <= 0;
                state.isBurnedOut = false;
                eod.recoveredFromBurnout = true;
                eod.recoverPh = cfg.BurnoutRecoverPh;
                eod.recoverMh = cfg.BurnoutRecoverMh;
                eod.burnoutPenaltyCe = cfg.BurnoutPenaltyCe;
                eod.burnoutPenaltyAt = cfg.BurnoutPenaltyAt;
                ApplyStatsDelta(state, dPh: cfg.BurnoutRecoverPh, dMh: cfg.BurnoutRecoverMh, dEtiq: cfg.BurnoutPenaltyCe, dTheory: cfg.BurnoutPenaltyAt);
            }
            else if (sleptEarly)
            {
                eod.recoverPh = SleepGain(state.ph, cfg.RestRecoverPh, cfg);
                eod.recoverMh = SleepGain(state.mh, cfg.RestRecoverMh, cfg);
                ApplyStatsDelta(state, dPh: eod.recoverPh, dMh: eod.recoverMh);
            }
            else
            {
                eod.recoverPh = SleepGain(state.ph, cfg.LateRecoverPh, cfg);
                eod.recoverMh = SleepGain(state.mh, cfg.LateRecoverMh, cfg);
                ApplyStatsDelta(state, dPh: eod.recoverPh, dMh: eod.recoverMh);
            }

            // 7. Kurangi sisa hari sakit paksa (dari gagal klinik) & lanjut ke hari berikutnya
            if (state.sickExtraDaysRemaining > 0)
            {
                state.sickExtraDaysRemaining--;
            }

            state.day++;
            state.timeBlock = SimTimeBlock.Pagi;
            state.ResetDailyTracking();

            return eod;
        }

        /// <summary>
        /// Penalti ketinggalan info saat UTS/UAS: AT & AP -3 per rekan sekelas dengan loneliness >= ln_miss_info (75).
        /// </summary>
        public static int CountPeersMissingInfo(SimState state, BalanceConfig cfg)
        {
            if (state == null) return 0;
            if (cfg == null) cfg = BalanceConfig.CreateDefaults();
            int count = 0;
            foreach (var rel in state.relations)
            {
                if (rel.IsPeer && rel.affectionState >= 0 && rel.lonelinessMeter >= cfg.LnMissInfo)
                {
                    count++;
                }
            }
            return count;
        }

        public static void UpdateAffectionState(SimNpcRelation rel)
        {
            if (rel == null || rel.affectionState < 0) return; // NPC belum dikenal tetap -1
            if (rel.guanxiScore >= 80) rel.affectionState = 3;
            else if (rel.guanxiScore >= 60) rel.affectionState = 2;
            else if (rel.guanxiScore >= 30) rel.affectionState = 1;
            else rel.affectionState = 0;
        }

        private static int Clamp(int value, int min, int max)
        {
            if (value < min) return min;
            if (value > max) return max;
            return value;
        }
    }
}
