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
            return cfg;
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

        public bool ContainsKey(string key) => _values.ContainsKey(key);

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
        public int LateRecoverMh => GetInt("late_recover_mh", 4);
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
        public int CalUtsStart => GetInt("cal_uts_start", 24);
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
        public int So04HighCeThreshold => GetInt("so04_high_ce_threshold", 40);
        public int So04HighCeLnReduce => GetInt("so04_high_ce_ln_reduce", 50);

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
        public int LnRumorPerDay => GetInt("ln_rumor_per_day", 5);
        public int RumorLevel1Ln => GetInt("rumor_level1_ln", 50);
        public int RumorLevel2Ln => GetInt("rumor_level2_ln", 80);
        public int RumorLevel3Value => GetInt("rumor_level3_value", 100);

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
        public int AdminReminderEveryDays => GetInt("admin_reminder_every_days", 3);

        public int LpTier1 => GetInt("lp_tier1", 25);
        public int LpTier2 => GetInt("lp_tier2", 50);
        public int LpTier3 => GetInt("lp_tier3", 75);
        public int PassTheory => GetInt("pass_theory", 57);
        public int PassPractice => GetInt("pass_practice", 54);

        public static readonly Dictionary<string, double> DefaultSeedValues = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase)
        {
            ["start_ph"] = 100, ["start_mh"] = 70, ["start_lp"] = 5, ["start_ce"] = 10,
            ["start_at"] = 20, ["start_ap"] = 20, ["start_snack_stock"] = 5,
            ["rest_recover_ph"] = 30, ["rest_recover_mh"] = 25,
            ["late_recover_ph"] = 8, ["late_recover_mh"] = 4,
            ["nap_recover_ph"] = 15, ["nap_recover_mh"] = 5,
            ["burnout_recover_ph"] = 25, ["burnout_recover_mh"] = 45,
            ["burnout_penalty_ce"] = -5, ["burnout_penalty_at"] = -2,
            ["pu04_homesick_mh"] = 20,
            ["no_social_day_mh_penalty"] = -5,
            ["cal_uas_pct"] = 0.6875, ["cal_uas_start"] = 54, ["cal_uas_end"] = 60,
            ["cal_arrival_pct"] = 0.46875, ["cal_arrival_start"] = 1, ["cal_arrival_end"] = 7,
            ["cal_uts_pct"] = 0.3125, ["cal_uts_start"] = 24, ["cal_uts_end"] = 30,
            ["cal_winter_pct"] = 0.21875, ["cal_winter_start"] = 50, ["cal_winter_end"] = 60,
            ["brainfog_mh_below"] = 40, ["homesick_mh_below"] = 25,
            ["withdrawn_mh_below"] = 15, ["sick_ph_below"] = 15,
            ["brainfog_gain_mult"] = 0.5, ["homesick_social_mh_mult"] = 0.5,
            ["withdrawn_extra_loneliness"] = 5, ["lab_low_lp_ap_mult"] = 0.5,
            ["sick_izin_ph_recover"] = 10,
            ["so04_high_ce_threshold"] = 40, ["so04_high_ce_ln_reduce"] = 50,
            ["gate_lp_kuaidi"] = 15, ["gate_lp_food"] = 20, ["gate_lp_portal"] = 25,
            ["gate_lp_lab"] = 30, ["gate_lp_clinic"] = 35, ["gate_lp_admin"] = 45,
            ["companion_min_guanxi"] = 30,
            ["ln_stop_invite"] = 40, ["ln_awkward"] = 60, ["ln_miss_info"] = 75, ["ln_rumor"] = 90,
            ["ln_awkward_gain_mult"] = 0.5, ["ln_miss_info_acad_penalty"] = -3, ["ln_rumor_per_day"] = 5,
            ["rumor_level1_ln"] = 50, ["rumor_level2_ln"] = 80, ["rumor_level3_value"] = 100,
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
            ["admin_deadline_day"] = 7, ["admin_late_gx_penalty"] = -5, ["admin_reminder_every_days"] = 3,
            ["lp_tier1"] = 25, ["lp_tier2"] = 50, ["lp_tier3"] = 75,
            ["pass_theory"] = 57, ["pass_practice"] = 54
        };
    }
}
