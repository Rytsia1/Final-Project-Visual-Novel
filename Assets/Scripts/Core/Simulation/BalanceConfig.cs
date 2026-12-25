using System;
using System.Collections.Generic;
using System.Data;

namespace Tokimemo.Simulation
{
    /// <summary>
    /// Cache konfigurasi balancing (tbl_balance_config) murni C# beserta rumus turunan survei.
    /// Nilai fallback harus selalu sama dengan seed balance_config_v1.sql dan memberi peringatan bila terpakai.
    /// </summary>
    public class BalanceConfig
    {
        private readonly Dictionary<string, double> _values = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);
        private readonly HashSet<string> _warnedKeys = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        private readonly Action<string> _warnLogger;
        private int? _ak04DeltaLang;
        private int? _so01DeltaEtiq;
        private int? _ur02FailMh;

        public bool SuppressMissingWarnings { get; set; }

        public BalanceConfig(Action<string> warnLogger = null)
        {
            _warnLogger = warnLogger;
        }

        public static BalanceConfig CreateDefaults(bool suppressWarnings = true)
        {
            var cfg = new BalanceConfig { SuppressMissingWarnings = suppressWarnings };
            foreach (var kv in DefaultSeedValues)
            {
                cfg._values[kv.Key] = kv.Value;
            }
            cfg.BindActivityCatalog(ActivityDefinition.CreateDefaultV1Catalog());
            return cfg;
        }

        /// <summary>
        /// Mengikat katalog aktivitas agar gerbang naskah turunan (gate_d4_lp, gate_d4_ce)
        /// dihitung langsung dari rumus sumber (AK-04.delta_lang & SO-01.delta_etiq), bukan angka statis.
        /// </summary>
        public void BindActivityCatalog(IReadOnlyDictionary<string, ActivityDefinition> catalog)
        {
            if (catalog == null) return;
            if (catalog.TryGetValue("AK-04", out var ak04) && ak04 != null)
            {
                _ak04DeltaLang = ak04.deltaLang;
            }
            if (catalog.TryGetValue("SO-01", out var so01) && so01 != null)
            {
                _so01DeltaEtiq = so01.deltaEtiq;
            }
            if (catalog.TryGetValue("UR-02", out var ur02) && ur02 != null)
            {
                _ur02FailMh = ur02.failDeltaMh;
            }
        }

        public void BindActivityDeltas(int ak04DeltaLang, int so01DeltaEtiq, int? ur02FailMh = null)
        {
            _ak04DeltaLang = ak04DeltaLang;
            _so01DeltaEtiq = so01DeltaEtiq;
            if (ur02FailMh.HasValue) _ur02FailMh = ur02FailMh;
        }

        public void LoadFromDataTable(DataTable dt)
        {
            _values.Clear();
            _warnedKeys.Clear();
            if (dt == null) return;

            foreach (DataRow row in dt.Rows)
            {
                if (row["config_key"] == DBNull.Value || row["value"] == DBNull.Value) continue;
                string key = row["config_key"].ToString();
                double val = Convert.ToDouble(row["value"]);
                _values[key] = val;
            }
        }

        public void Set(string key, double value)
        {
            _values[key] = value;
        }

        public bool ContainsKey(string key) => !string.IsNullOrEmpty(key) && _values.ContainsKey(key);

        /// <summary>
        /// Menyelesaikan kunci konfigurasi bertipe bilangan bulat untuk ekspresi @kunci
        /// (memprioritaskan rumus dinamis untuk gate_d4_lp, gate_d4_ce, gate_hanzi_read, gate_ev01d_read).
        /// Mengembalikan false bila kunci tidak terdaftar.
        /// </summary>
        public bool TryGetResolvedInt(string key, out int value)
        {
            value = 0;
            if (string.IsNullOrWhiteSpace(key)) return false;

            string norm = key.Trim().ToLowerInvariant();
            switch (norm)
            {
                case "gate_d4_lp":
                    if (_ak04DeltaLang.HasValue && _values.ContainsKey("start_lp"))
                    {
                        value = StartLp + 2 * _ak04DeltaLang.Value;
                        return true;
                    }
                    break;
                case "gate_d4_ce":
                    if (_so01DeltaEtiq.HasValue && _values.ContainsKey("start_ce"))
                    {
                        value = StartCe + _so01DeltaEtiq.Value;
                        return true;
                    }
                    break;
                case "gate_hanzi_read":
                    if (_values.ContainsKey("lp_tier1"))
                    {
                        value = LpTier1;
                        return true;
                    }
                    break;
                case "gate_ev01d_read":
                    if (_values.ContainsKey("gate_lp_kuaidi"))
                    {
                        value = GateLpKuaidi;
                        return true;
                    }
                    break;
                case "ur02_fail_mh":
                    value = Ur02FailMh;
                    return true;
                case "gate_d6_ce_high":
                    if (_values.TryGetValue("gate_d6_ce_high", out double d6High))
                    {
                        value = RoundHalfAwayFromZero(d6High);
                        return true;
                    }
                    if (_values.TryGetValue("gate_d4_ce_high", out double d4HighAlias))
                    {
                        value = RoundHalfAwayFromZero(d4HighAlias);
                        return true;
                    }
                    return false;
                case "gate_d4_ce_high":
                    if (_values.TryGetValue("gate_d4_ce_high", out double d4High))
                    {
                        value = RoundHalfAwayFromZero(d4High);
                        return true;
                    }
                    if (_values.TryGetValue("gate_d6_ce_high", out double d6HighAlias))
                    {
                        value = RoundHalfAwayFromZero(d6HighAlias);
                        return true;
                    }
                    return false;
            }

            if (_values.TryGetValue(norm, out double raw))
            {
                value = RoundHalfAwayFromZero(raw);
                return true;
            }

            return false;
        }

        public float Get(string key, float fallback)
        {
            return (float)GetDouble(key, fallback);
        }

        public double GetDouble(string key, double fallback)
        {
            if (_values.TryGetValue(key, out double val))
            {
                return val;
            }

            if (!SuppressMissingWarnings && _warnedKeys.Add(key))
            {
                string msg = $"<color=orange>[BalanceConfig Warning]</color> Kunci '{key}' tidak ditemukan di tbl_balance_config; memakai fallback {fallback}.";
                if (_warnLogger != null)
                {
                    _warnLogger(msg);
                }
                else
                {
#if UNITY_5_3_OR_NEWER
                    UnityEngine.Debug.LogWarning(msg);
#endif
                }
            }

            return fallback;
        }

        public int GetInt(string key, int fallback)
        {
            return RoundHalfAwayFromZero(GetDouble(key, fallback));
        }

        // =====================================================================
        // ATURAN PEMBULATAN EKSPLISIT (03_MODIFIER_DAN_ATURAN.md)
        // =====================================================================

        public static int RoundHalfAwayFromZero(double value)
        {
            return (int)Math.Round(value, MidpointRounding.AwayFromZero);
        }

        /// <summary>
        /// Biaya negatif dikali pengali: ceil(|biaya| * pengali) lalu diberi tanda negatif lagi.
        /// Nilai >= 0 tidak diubah.
        /// </summary>
        public static int CeilCost(int cost, double multiplier)
        {
            if (cost >= 0) return cost;
            double scaled = Math.Abs(cost) * multiplier;
            // Toleransi epsilon mencegah overshoot floating-point (mis. 10.000000000000002 -> 11)
            return -(int)Math.Ceiling(scaled - 1e-9);
        }

        /// <summary>
        /// Gain positif dikali pengali < 1: floor(gain * pengali), minimum 1 bila gain dasar > 0.
        /// Nilai <= 0 tidak diubah.
        /// </summary>
        public static int FloorGainMin1(int gain, double multiplier)
        {
            if (gain <= 0) return gain;
            int scaled = (int)Math.Floor(gain * multiplier + 1e-9);
            return Math.Max(1, scaled);
        }

        // =====================================================================
        // RUMUS TURUNAN SURVEI (dihitung dari *_pct, BUKAN nilai statis)
        // =====================================================================

        // 1. Pengali biaya kalender (Q6): 1 + pct
        public double CalUasMult => 1.0 + GetDouble("cal_uas_pct", 0.6875);
        public double CalArrivalMult => 1.0 + GetDouble("cal_arrival_pct", 0.46875);
        public double CalUtsMult => 1.0 + GetDouble("cal_uts_pct", 0.3125);
        public double CalWinterMult => 1.0 + GetDouble("cal_winter_pct", 0.21875);

        // 2. Penalti etika WeChat ke Laoshi (Q10): -round(10 * pct)
        public int WeChatLatePenalty => -RoundHalfAwayFromZero(10.0 * GetDouble("wechat_late_pct", 0.59375));
        public int WeChatNiPenalty => -RoundHalfAwayFromZero(10.0 * GetDouble("wechat_ni_pct", 0.5));
        public int WeChatNoGreetingPenalty => -RoundHalfAwayFromZero(10.0 * GetDouble("wechat_no_greeting_pct", 0.40625));
        public int WeChatVoicePenalty => -RoundHalfAwayFromZero(10.0 * GetDouble("wechat_voice_pct", 0.25));
        public int WeChatGroupArguePenalty => -RoundHalfAwayFromZero(10.0 * GetDouble("wechat_group_argue_pct", 0.375));

        // 3. Kehilangan GX respons menolak ajakan (Q11): -round(10 * (1 - pct / pct_maks))
        public int GetDeclineGuanxiDelta(string responseCode, bool isLaoshi = false)
        {
            string suffix = isLaoshi ? "_laoshi_pct" : "_pct";
            double pSoft = GetDouble("decline_soft" + suffix, 0.40625);
            double pBlunt = GetDouble("decline_blunt" + suffix, 0.28125);
            double pPublic = GetDouble("decline_public_yes" + suffix, 0.25);
            double pSilent = GetDouble("decline_silent" + suffix, 0.0625);

            double maxPct = Math.Max(Math.Max(pSoft, pBlunt), Math.Max(pPublic, pSilent));
            if (maxPct <= 0.0) return 0;

            double pct;
            switch (responseCode?.ToUpperInvariant())
            {
                case "GROUP_ARGUE_PUBLIC":
                case "ARGUE_PUBLIC":
                    return WeChatGroupArguePenalty;
                case "DECLINE_SOFT_PROMISE": pct = pSoft; break;
                case "DECLINE_BLUNT": pct = pBlunt; break;
                case "DECLINE_PUBLIC_YES": pct = pPublic; break;
                case "DECLINE_SILENT": pct = pSilent; break;
                default: return 0;
            }

            return -RoundHalfAwayFromZero(10.0 * (1.0 - (pct / maxPct)));
        }

        // =====================================================================
        // AKSESOR TERKETIK (mengacu kunci tbl_balance_config)
        // =====================================================================

        public int StartPh => GetInt("start_ph", 100);
        public int StartMh => GetInt("start_mh", 70);
        public int StartLp => GetInt("start_lp", 5);
        public int StartCe => GetInt("start_ce", 10);
        public int StartAt => GetInt("start_at", 20);
        public int StartAp => GetInt("start_ap", 20);
        public int StartSnackStock => GetInt("start_snack_stock", 5);

        public int RestRecoverPh => GetInt("rest_recover_ph", 30);
        public int RestRecoverMh => GetInt("rest_recover_mh", 25);
        public int LateRecoverPh => GetInt("late_recover_ph", 8);
        public int LateRecoverMh => GetInt("late_recover_mh", 1);
        public int SleepRecoverCap => GetInt("sleep_recover_cap", 90);
        public int NapRecoverPh => GetInt("nap_recover_ph", 15);
        public int NapRecoverMh => GetInt("nap_recover_mh", 5);
        public int BurnoutRecoverPh => GetInt("burnout_recover_ph", 25);
        public int BurnoutRecoverMh => GetInt("burnout_recover_mh", 45);
        public int BurnoutPenaltyCe => GetInt("burnout_penalty_ce", -5);
        public int BurnoutPenaltyAt => GetInt("burnout_penalty_at", -2);
        public int Pu04HomesickMh => GetInt("pu04_homesick_mh", 20);
        public int NoSocialDayMhPenalty => GetInt("no_social_day_mh_penalty", -5);

        public int CalUasStart => GetInt("cal_uas_start", 54);
        public int CalUasEnd => GetInt("cal_uas_end", 60);
        public int CalArrivalStart => GetInt("cal_arrival_start", 1);
        public int CalArrivalEnd => GetInt("cal_arrival_end", 7);
        public int CalUtsStart => GetInt("cal_uts_start", 25);
        public int CalUtsEnd => GetInt("cal_uts_end", 30);
        public int CalWinterStart => GetInt("cal_winter_start", 50);
        public int CalWinterEnd => GetInt("cal_winter_end", 60);

        public int BrainFogMhBelow => GetInt("brainfog_mh_below", 40);
        public int HomesickMhBelow => GetInt("homesick_mh_below", 25);
        public int WithdrawnMhBelow => GetInt("withdrawn_mh_below", 15);
        public int SickPhBelow => GetInt("sick_ph_below", 15);
        public double BrainFogGainMult => GetDouble("brainfog_gain_mult", 0.5);
        public double HomesickSocialMhMult => GetDouble("homesick_social_mh_mult", 0.5);
        public int WithdrawnExtraLoneliness => GetInt("withdrawn_extra_loneliness", 5);
        public double LabLowLpApMult => GetDouble("lab_low_lp_ap_mult", 0.5);
        public int SickIzinPhRecover => GetInt("sick_izin_ph_recover", 10);

        public int GateLpKuaidi => GetInt("gate_lp_kuaidi", 15);
        public int GateLpFood => GetInt("gate_lp_food", 20);
        public int GateLpPortal => GetInt("gate_lp_portal", 25);
        public int GateLpLab => GetInt("gate_lp_lab", 30);
        public int GateLpClinic => GetInt("gate_lp_clinic", 35);
        public int GateLpAdmin => GetInt("gate_lp_admin", 45);
        public int CompanionMinGuanxi => GetInt("companion_min_guanxi", 30);

        public int LnStopInvite => GetInt("ln_stop_invite", 40);
        public int LnAwkward => GetInt("ln_awkward", 60);
        public int LnMissInfo => GetInt("ln_miss_info", 75);
        public int LnRumor => GetInt("ln_rumor", 90);
        public double LnAwkwardGainMult => GetDouble("ln_awkward_gain_mult", 0.5);
        public int LnMissInfoAcadPenalty => GetInt("ln_miss_info_acad_penalty", -3);

        // Aturan sosial Bab 3 revisi 15 Des 2026 (Persamaan 3.2, 3.3, Tabel 3.5-3.7).
        // Menggantikan ln_rumor_per_day, rumor_level1_ln, rumor_level2_ln, rumor_level3_value (deprecated).
        public int So02EffectiveDsMin => GetInt("so02_effective_ds_min", 3);
        public int So02GuanxiCap => GetInt("so02_guanxi_cap", 25);
        public int LnDailyChange => GetInt("ln_daily_change", 5);
        public int RcDailyGain => GetInt("rc_daily_gain", 5);
        public int RumorLevel2Rc => GetInt("rumor_level2_rc", 40);
        public int RumorLevel3Rc => GetInt("rumor_level3_rc", 100);
        public bool RumorExplodeOnce => GetInt("rumor_explode_once", 1) != 0;
        public int RcReduceTalk => GetInt("rc_reduce_talk", 15);
        public int RcReducePhone => GetInt("rc_reduce_phone", 20);
        public int RcReduceMeal => GetInt("rc_reduce_meal", 30);
        public int RcReduceHelp => GetInt("rc_reduce_help", 50);
        public int RcReduceHelpMinCe => GetInt("rc_reduce_help_min_ce", 40);
        // Efek ledakan Tabel 3.6 (dulu angka tertulis langsung di SocialManager/ActivityRules)
        public int RumorExplodeGxPenalty => GetInt("rumor_explode_gx_penalty", -15);
        public int RumorExplodeMhPenalty => GetInt("rumor_explode_mh_penalty", -10);
        public int RumorExplodeSocialLockDays => GetInt("rumor_explode_social_lock_days", 3);
        // Efek rumor level 1-2 Tabel 3.6 (revisi 22 Des 2026)
        public int RumorLevel1GxDaily => GetInt("rumor_level1_gx_daily", -1);
        public int RumorLevel2PhDaily => GetInt("rumor_level2_ph_daily", -1);
        public int RumorLevel2MhDaily => GetInt("rumor_level2_mh_daily", -1);
        public double RumorLevel2SocialCeMult => GetDouble("rumor_level2_social_ce_mult", 0.5);
        public int RumorLevel2EventGxLock => GetInt("rumor_level2_event_gx_lock", 20);
        // Syarat ending Tabel 3.11
        public int EndingGMinGuanxi => GetInt("ending_g_min_guanxi", 50);
        public int EndingE1MinG => GetInt("ending_e1_min_g", 2);
        public int EndingE1MinJ => GetInt("ending_e1_min_j", 3);
        public int EndingE1MaxRumor => GetInt("ending_e1_max_rumor", 1);
        public int EndingE3MinRumor => GetInt("ending_e3_min_rumor", 2);

        public int WeChatPassCeGreet => GetInt("wechat_pass_ce_greet", 1);
        public int WeChatPassCeIzin => GetInt("wechat_pass_ce_izin", 2);

        public int DeclineSilentLoneliness => GetInt("decline_silent_loneliness", 5);
        public int PromiseWindowDays => GetInt("promise_window_days", 3);
        public int PromiseKeptGx => GetInt("promise_kept_gx", 5);
        public int PromiseBrokenGx => GetInt("promise_broken_gx", -10);

        public int BolosAtPenalty => GetInt("bolos_at_penalty", -5);
        public int BolosGxPenalty => GetInt("bolos_gx_penalty", -10);
        public int BolosRumor => GetInt("bolos_rumor", 5);
        public int AdminDeadlineDay => GetInt("admin_deadline_day", 7);
        public int AdminLateGxPenalty => GetInt("admin_late_gx_penalty", -5);
        public int AdminLateMhPenalty => GetInt("admin_late_mh_penalty", -10);
        public int AdminReminderEveryDays => GetInt("admin_reminder_every_days", 3);

        public int LpTier1 => GetInt("lp_tier1", 25);
        public int LpTier2 => GetInt("lp_tier2", 50);
        public int LpTier3 => GetInt("lp_tier3", 75);
        public int PassTheory => GetInt("pass_theory", 54);
        public int PassPractice => GetInt("pass_practice", 52);
        public int UasPassTheory => GetInt("uas_pass_theory", 85);
        public int UasPassPractice => GetInt("uas_pass_practice", 83);

        /// <summary>Ambang ujian berikutnya untuk ditampilkan ke pemain: UTS sampai Hari cal_uts_end, sesudahnya UAS.</summary>
        public (int theory, int practice) NextExamPass(int day) =>
            day <= CalUtsEnd ? (PassTheory, PassPractice) : (UasPassTheory, UasPassPractice);

        // Gerbang naskah & konfigurasi engine event (07_EVENT.md 5.1)
        public int GateD4Lp => _ak04DeltaLang.HasValue
            ? StartLp + 2 * _ak04DeltaLang.Value
            : GetInt("gate_d4_lp", 9);
        public int GateD4Ce => _so01DeltaEtiq.HasValue
            ? StartCe + _so01DeltaEtiq.Value
            : GetInt("gate_d4_ce", 15);
        public int GateD4CeHigh => ContainsKey("gate_d4_ce_high")
            ? GetInt("gate_d4_ce_high", 25)
            : GetInt("gate_d6_ce_high", 25);
        public int GateHanziRead => ContainsKey("lp_tier1") ? LpTier1 : GetInt("gate_hanzi_read", 25);
        public int Ms2AtMin => GetInt("ms2_at_min", 38);
        public int Ms2ApMin => GetInt("ms2_ap_min", 36);
        public int Ms3MhSolo => GetInt("ms3_mh_solo", -15);
        public int Ms3MhDibantu => GetInt("ms3_mh_dibantu", -5);
        public int Ms3MhBantu => GetInt("ms3_mh_bantu", 6);
        public int Ms4SlotPenuh => GetInt("ms4_slot_penuh", 3);
        public int Ms4SlotInti => GetInt("ms4_slot_inti", 1);
        public int Ms5AtMin => GetInt("ms5_at_min", 70);
        public int Ms5ApMin => GetInt("ms5_ap_min", 70);
        public int Ea1MinGx => GetInt("ea1_min_gx", 30);
        public int Ea2MinGx => GetInt("ea2_min_gx", 45);
        public int Ea3MinGx => GetInt("ea3_min_gx", 60);
        public int Ym1MinGx => GetInt("ym1_min_gx", 30);
        public int Ym2MinGx => GetInt("ym2_min_gx", 45);
        public int Ym3MinGx => GetInt("ym3_min_gx", 60);
        public int Lh1MinGx => GetInt("lh1_min_gx", 30);
        public int Lh2MinGx => GetInt("lh2_min_gx", 45);
        public int Xb1MinGx => GetInt("xb1_min_gx", 20);
        public int Xb2MinGx => GetInt("xb2_min_gx", 35);
        public int GateEv01dRead => ContainsKey("gate_lp_kuaidi") ? GateLpKuaidi : GetInt("gate_ev01d_read", 15);
        public int CardLateGxPenalty => GetInt("card_late_gx_penalty", -5);
        public int CardDueOffsetDays => GetInt("card_due_offset_days", 14);
        public int EventMaxPerTrigger => Math.Max(1, GetInt("event_max_per_trigger", 2));
        public int EvStatusCooldownDays => Math.Max(0, GetInt("ev_status_cooldown_days", 0));
        public double LateClassGainMult => GetDouble("late_class_gain_mult", 0.5);
        public int LateClassGxPenalty => GetInt("late_class_gx_penalty", -3);
        public int LibCandyGx => GetInt("lib_candy_gx", 3);
        public int Ur02FailMh => _ur02FailMh ?? -5;

        public static readonly Dictionary<string, double> DefaultSeedValues = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase)
        {
            ["start_ph"] = 100, ["start_mh"] = 70, ["start_lp"] = 5, ["start_ce"] = 10,
            ["start_at"] = 20, ["start_ap"] = 20, ["start_snack_stock"] = 5,
            ["rest_recover_ph"] = 30, ["rest_recover_mh"] = 25,
            ["late_recover_ph"] = 8, ["late_recover_mh"] = 1, ["sleep_recover_cap"] = 90,
            ["nap_recover_ph"] = 15, ["nap_recover_mh"] = 5,
            ["burnout_recover_ph"] = 25, ["burnout_recover_mh"] = 45,
            ["burnout_penalty_ce"] = -5, ["burnout_penalty_at"] = -2,
            ["pu04_homesick_mh"] = 20,
            ["no_social_day_mh_penalty"] = -5,
            ["cal_uas_pct"] = 0.6875, ["cal_uas_start"] = 54, ["cal_uas_end"] = 60,
            ["cal_arrival_pct"] = 0.46875, ["cal_arrival_start"] = 1, ["cal_arrival_end"] = 7,
            ["cal_uts_pct"] = 0.3125, ["cal_uts_start"] = 25, ["cal_uts_end"] = 30,
            ["cal_winter_pct"] = 0.21875, ["cal_winter_start"] = 50, ["cal_winter_end"] = 60,
            ["brainfog_mh_below"] = 40, ["homesick_mh_below"] = 25,
            ["withdrawn_mh_below"] = 15, ["sick_ph_below"] = 15,
            ["brainfog_gain_mult"] = 0.5, ["homesick_social_mh_mult"] = 0.5,
            ["withdrawn_extra_loneliness"] = 5, ["lab_low_lp_ap_mult"] = 0.5,
            ["sick_izin_ph_recover"] = 10,
            ["gate_lp_kuaidi"] = 15, ["gate_lp_food"] = 20, ["gate_lp_portal"] = 25,
            ["gate_lp_lab"] = 30, ["gate_lp_clinic"] = 35, ["gate_lp_admin"] = 45,
            ["companion_min_guanxi"] = 30,
            ["ln_stop_invite"] = 40, ["ln_awkward"] = 60, ["ln_miss_info"] = 75, ["ln_rumor"] = 90,
            ["ln_awkward_gain_mult"] = 0.5, ["ln_miss_info_acad_penalty"] = -3,
            ["so02_effective_ds_min"] = 3, ["so02_guanxi_cap"] = 25, ["ln_daily_change"] = 5,
            ["rc_daily_gain"] = 5, ["rumor_level2_rc"] = 40, ["rumor_level3_rc"] = 100, ["rumor_explode_once"] = 1,
            ["rc_reduce_talk"] = 15, ["rc_reduce_phone"] = 20, ["rc_reduce_meal"] = 30,
            ["rc_reduce_help"] = 50, ["rc_reduce_help_min_ce"] = 40,
            ["rumor_explode_gx_penalty"] = -15, ["rumor_explode_mh_penalty"] = -10, ["rumor_explode_social_lock_days"] = 3,
            ["rumor_level1_gx_daily"] = -1, ["rumor_level2_ph_daily"] = -1, ["rumor_level2_mh_daily"] = -1,
            ["rumor_level2_social_ce_mult"] = 0.5, ["rumor_level2_event_gx_lock"] = 20,
            ["ending_g_min_guanxi"] = 50, ["ending_e1_min_g"] = 2, ["ending_e1_min_j"] = 3,
            ["ending_e1_max_rumor"] = 1, ["ending_e3_min_rumor"] = 2,
            ["wechat_late_pct"] = 0.59375, ["wechat_ni_pct"] = 0.5,
            ["wechat_no_greeting_pct"] = 0.40625, ["wechat_voice_pct"] = 0.25,
            ["wechat_group_argue_pct"] = 0.375,
            ["wechat_pass_ce_greet"] = 1, ["wechat_pass_ce_izin"] = 2,
            ["decline_soft_pct"] = 0.40625, ["decline_blunt_pct"] = 0.28125,
            ["decline_public_yes_pct"] = 0.25, ["decline_silent_pct"] = 0.0625,
            ["decline_silent_loneliness"] = 5,
            ["decline_soft_laoshi_pct"] = 0.40625, ["decline_blunt_laoshi_pct"] = 0.28125,
            ["decline_public_yes_laoshi_pct"] = 0.25, ["decline_silent_laoshi_pct"] = 0.0625,
            ["promise_window_days"] = 3, ["promise_kept_gx"] = 5, ["promise_broken_gx"] = -10,
            ["bolos_at_penalty"] = -5, ["bolos_gx_penalty"] = -10, ["bolos_rumor"] = 5,
            ["admin_deadline_day"] = 7, ["admin_late_gx_penalty"] = -5, ["admin_late_mh_penalty"] = -10, ["admin_reminder_every_days"] = 3,
            ["lp_tier1"] = 25, ["lp_tier2"] = 50, ["lp_tier3"] = 75,
            ["pass_theory"] = 54, ["pass_practice"] = 52, ["uas_pass_theory"] = 85, ["uas_pass_practice"] = 83,
            ["gate_d4_lp"] = 9, ["gate_d4_ce"] = 15, ["gate_d4_ce_high"] = 25, ["gate_d6_ce_high"] = 25,
            ["ms2_at_min"] = 38, ["ms2_ap_min"] = 36, ["ms3_mh_solo"] = -15, ["ms3_mh_dibantu"] = -5, ["ms3_mh_bantu"] = 6,
            ["ms4_slot_penuh"] = 3, ["ms4_slot_inti"] = 1, ["ms5_at_min"] = 70, ["ms5_ap_min"] = 70,
            ["ea1_min_gx"] = 30, ["ea2_min_gx"] = 45, ["ea3_min_gx"] = 60,
            ["ym1_min_gx"] = 30, ["ym2_min_gx"] = 45, ["ym3_min_gx"] = 60,
            ["lh1_min_gx"] = 30, ["lh2_min_gx"] = 45, ["xb1_min_gx"] = 20, ["xb2_min_gx"] = 35,
            ["gate_hanzi_read"] = 25, ["gate_ev01d_read"] = 15,
            ["card_late_gx_penalty"] = -5, ["card_due_offset_days"] = 14,
            ["event_max_per_trigger"] = 2, ["ev_status_cooldown_days"] = 0,
            ["late_class_gain_mult"] = 0.5, ["late_class_gx_penalty"] = -3, ["lib_candy_gx"] = 3
        };
    }
}
