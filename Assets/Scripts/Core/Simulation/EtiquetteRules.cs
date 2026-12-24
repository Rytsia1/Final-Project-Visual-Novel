using System;
using System.Collections.Generic;

namespace Tokimemo.Simulation
{
    [Serializable]
    public struct WeChatMessageChoices
    {
        public bool sendLateAtNight;        // true = "Sekarang (22.30)", false = "Besok pagi"
        public bool useCasualNi;            // true = 你 (nǐ), false = 您 (nín)
        public bool skipGreetingAndIdentity;// true = langsung ke inti, false = salam + nama + kelas
        public bool useVoiceNote;           // true = voice note, false = teks

        public static WeChatMessageChoices PoliteDefault => new WeChatMessageChoices
        {
            sendLateAtNight = false,
            useCasualNi = false,
            skipGreetingAndIdentity = false,
            useVoiceNote = false
        };
    }

    public struct WeChatEvaluationResult
    {
        public int totalGuanxiPenalty;
        public int bonusEtiquette;
        public bool passedAll;
        public List<string> violations;
    }

    public struct DeclineEvaluationResult
    {
        public string responseCode;
        public int deltaGuanxi;
        public int deltaLoneliness;
        public bool createsPromise;
    }

    /// <summary>
    /// Aturan etika chat WeChat ke Laoshi (Q10) dan respons menolak ajakan / beda pendapat (Q11).
    /// </summary>
    public static class EtiquetteRules
    {
        /// <summary>
        /// Penalti Q10 hanya untuk Laoshi (03 bagian D). Ke teman, 你 dan pesan malam itu wajar; pesan tanpa salam
        /// atau voice note hanya membuat balasannya singkat (cabang gagal di naskah), tanpa mengurangi Guanxi.
        /// </summary>
        public static WeChatEvaluationResult EvaluateWeChat(
            WeChatMessageChoices choices,
            bool isNightBlock,
            bool isIzin,
            BalanceConfig cfg,
            bool isLaoshi = true)
        {
            if (cfg == null) cfg = BalanceConfig.CreateDefaults();
            if (!isLaoshi)
            {
                bool ramah = !choices.skipGreetingAndIdentity && !choices.useVoiceNote;
                return new WeChatEvaluationResult
                {
                    bonusEtiquette = ramah ? (isIzin ? cfg.WeChatPassCeIzin : cfg.WeChatPassCeGreet) : 0,
                    passedAll = ramah,
                    violations = new List<string>()
                };
            }

            int penalty = 0;
            var violations = new List<string>();

            if (isNightBlock && choices.sendLateAtNight)
            {
                int p = cfg.WeChatLatePenalty;
                penalty += p;
                violations.Add($"Chat larut malam ({p} GX)");
            }

            if (choices.useCasualNi)
            {
                int p = cfg.WeChatNiPenalty;
                penalty += p;
                violations.Add($"Memakai sapaan 你/nǐ bukan 您/nín ({p} GX)");
            }

            if (choices.skipGreetingAndIdentity)
            {
                int p = cfg.WeChatNoGreetingPenalty;
                penalty += p;
                violations.Add($"Tanpa salam & identitas ({p} GX)");
            }

            if (choices.useVoiceNote)
            {
                int p = cfg.WeChatVoicePenalty;
                penalty += p;
                violations.Add($"Mengirim voice note ({p} GX)");
            }

            bool passed = violations.Count == 0;
            int bonusCe = passed ? (isIzin ? cfg.WeChatPassCeIzin : cfg.WeChatPassCeGreet) : 0;

            return new WeChatEvaluationResult
            {
                totalGuanxiPenalty = penalty,
                bonusEtiquette = bonusCe,
                passedAll = passed,
                violations = violations
            };
        }

        public static DeclineEvaluationResult EvaluateDeclineResponse(
            string responseCode,
            bool isLaoshi,
            BalanceConfig cfg)
        {
            if (cfg == null) cfg = BalanceConfig.CreateDefaults();
            if (string.IsNullOrEmpty(responseCode))
            {
                return new DeclineEvaluationResult { responseCode = "" };
            }

            string code = responseCode.Trim().ToUpperInvariant();
            int dGx = cfg.GetDeclineGuanxiDelta(code, isLaoshi);
            int dLn = code == "DECLINE_SILENT" ? cfg.DeclineSilentLoneliness : 0;
            bool promise = code == "DECLINE_SOFT_PROMISE";

            return new DeclineEvaluationResult
            {
                responseCode = code,
                deltaGuanxi = dGx,
                deltaLoneliness = dLn,
                createsPromise = promise
            };
        }
    }
}
