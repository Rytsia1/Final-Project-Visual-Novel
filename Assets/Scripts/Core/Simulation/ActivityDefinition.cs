using System;
using System.Collections.Generic;
using System.Data;

namespace Tokimemo.Simulation
{
    /// <summary>
    /// POCO satu baris tabel tbl_activities. Murni C# tanpa dependensi MonoBehaviour
    /// agar dapat dipakai bersama oleh gameplay runtime dan simulator balancing headless.
    /// </summary>
    [Serializable]
    public class ActivityDefinition
    {
        public string activityCode;
        public string activityName;
        public string category;            // 'Akademik','Sosial','Pemulihan','Urusan','Izin'
        public string allowedBlocks;       // 'Pagi,Siang,Malam' | 'Quick' | 'Event'
        public string dayType = "Any";     // 'Workday','Weekend','Any'
        public int slotsUsed = 1;          // 0 = aksi cepat, 1 = normal, 2 = outing
        public bool endsDay;               // true untuk PU-01

        public int deltaPh;
        public int deltaMh;
        public int deltaLang;
        public int deltaEtiq;
        public int deltaTheory;
        public int deltaPractice;
        public bool acadChoice;            // true = pemain memilih AT atau AP (AK-03, SO-04)

        public int deltaGuanxi;
        public string guanxiTarget = "none"; // 'none','chosen','party','npc:101'
        public int lonelinessReduction;

        public int reqMinLang;
        public int reqMinEtiq;
        public int reqMinApp;
        public string reqAlt;              // 'companion' | 'app_or_lang' | null
        public string reqStatus;           // 'Sick' untuk UR-04, IZ-*
        public string reqItem;             // 'snack'

        public int failDeltaPh;
        public int failDeltaMh;
        public string failEventCode;       // mis. 'EVT_SALAH_MENU'

        public int dailyLimit;             // 0 = tanpa batas; untuk SO-02 dihitung per NPC
        public string lockedSlotRule;      // 'workday_pagi' (AK-01), 'tue_thu_siang' (AK-02)
        public bool isSocial;              // dihitung sebagai interaksi sosial hari ini
        public bool isSurveyDerived = true;
        public string surveyRef;
        public string description;
        public int sortOrder = 100;
        public bool isEnabled = true;

        public bool IsOuting => string.Equals(activityCode, "SO-07", StringComparison.OrdinalIgnoreCase);

        /// <summary>Teks pratinjau Guanxi bila angkanya baru pasti setelah orang atau tempat dipilih; null = pakai angka.</summary>
        public string GuanxiHint =>
            IsOuting ? "Mental dan Guanxi sesuai tempat"
            : string.Equals(activityCode, "SO-02", StringComparison.OrdinalIgnoreCase) ? $"Guanxi hingga +{deltaGuanxi}"
            : null;

        public bool IsQuickAction => slotsUsed == 0 && !endsDay && !string.Equals(allowedBlocks, "Event", StringComparison.OrdinalIgnoreCase);

        public bool IsBlockAllowed(string blockName)
        {
            if (string.IsNullOrEmpty(allowedBlocks)) return false;
            if (string.Equals(allowedBlocks, "Event", StringComparison.OrdinalIgnoreCase)) return false;
            if (string.Equals(allowedBlocks, "Quick", StringComparison.OrdinalIgnoreCase)) return true;

            string[] parts = allowedBlocks.Split(',');
            for (int i = 0; i < parts.Length; i++)
            {
                if (string.Equals(parts[i].Trim(), blockName, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }
            return false;
        }

        public int GetFixedTargetNpcId()
        {
            if (!string.IsNullOrEmpty(guanxiTarget) &&
                guanxiTarget.StartsWith("npc:", StringComparison.OrdinalIgnoreCase) &&
                int.TryParse(guanxiTarget.Substring(4), out int id))
            {
                return id;
            }
            return 0;
        }

        public static ActivityDefinition FromDataRow(DataRow row)
        {
            if (row == null) return null;

            return new ActivityDefinition
            {
                activityCode = GetStr(row, "activity_code"),
                activityName = GetStr(row, "activity_name"),
                category = GetStr(row, "category"),
                allowedBlocks = GetStr(row, "allowed_blocks", "Pagi,Siang,Malam"),
                dayType = GetStr(row, "day_type", "Any"),
                slotsUsed = GetInt(row, "slots_used", 1),
                endsDay = GetInt(row, "ends_day", 0) == 1,
                deltaPh = GetInt(row, "delta_ph", 0),
                deltaMh = GetInt(row, "delta_mh", 0),
                deltaLang = GetInt(row, "delta_lang", 0),
                deltaEtiq = GetInt(row, "delta_etiq", 0),
                deltaTheory = GetInt(row, "delta_theory", 0),
                deltaPractice = GetInt(row, "delta_practice", 0),
                acadChoice = GetInt(row, "acad_choice", 0) == 1,
                deltaGuanxi = GetInt(row, "delta_guanxi", 0),
                guanxiTarget = GetStr(row, "guanxi_target", "none"),
                lonelinessReduction = GetInt(row, "loneliness_reduction", 0),
                reqMinLang = GetInt(row, "req_min_lang", 0),
                reqMinEtiq = GetInt(row, "req_min_etiq", 0),
                reqMinApp = GetInt(row, "req_min_app", 0),
                reqAlt = GetNullableStr(row, "req_alt"),
                reqStatus = GetNullableStr(row, "req_status"),
                reqItem = GetNullableStr(row, "req_item"),
                failDeltaPh = GetInt(row, "fail_delta_ph", 0),
                failDeltaMh = GetInt(row, "fail_delta_mh", 0),
                failEventCode = GetNullableStr(row, "fail_event_code"),
                dailyLimit = GetInt(row, "daily_limit", 0),
                lockedSlotRule = GetNullableStr(row, "locked_slot_rule"),
                isSocial = GetInt(row, "is_social", 0) == 1,
                isSurveyDerived = GetInt(row, "is_survey_derived", 1) == 1,
                surveyRef = GetStr(row, "survey_ref"),
                description = GetStr(row, "description"),
                sortOrder = GetInt(row, "sort_order", 100),
                isEnabled = GetInt(row, "is_enabled", 1) == 1
            };
        }

        private static string GetStr(DataRow row, string col, string fallback = "")
        {
            if (!row.Table.Columns.Contains(col) || row[col] == DBNull.Value) return fallback;
            return row[col].ToString();
        }

        private static string GetNullableStr(DataRow row, string col)
        {
            if (!row.Table.Columns.Contains(col) || row[col] == DBNull.Value) return null;
            string s = row[col].ToString();
            return string.IsNullOrEmpty(s) ? null : s;
        }

        private static int GetInt(DataRow row, string col, int fallback)
        {
            if (!row.Table.Columns.Contains(col) || row[col] == DBNull.Value) return fallback;
            return Convert.ToInt32(row[col]);
        }

        /// <summary>
        /// Membangun salinan katalog default v1 di memori untuk pengujian unit / fallback bila DB belum tersedia.
        /// Harus identik dengan Scripts/Editor/Seeds/activities_v1.sql (SO-08 & SO-09: aturan_sosial_15des_v1.sql).
        /// </summary>
        public static Dictionary<string, ActivityDefinition> CreateDefaultV1Catalog()
        {
            var list = new List<ActivityDefinition>
            {
                new ActivityDefinition { activityCode="AK-01", activityName="Kuliah Teori (Kelas Wajib)", category="Akademik", allowedBlocks="Pagi,Siang", dayType="Workday", slotsUsed=1, deltaPh=-10, deltaMh=-10, deltaTheory=2, lockedSlotRule="workday_pagi", surveyRef="Q4a 100% kuliah pagi; Q4b 81% siang", description="Kuliah teori wajib bersama Dosen Xiang Bai.", sortOrder=10 },
                new ActivityDefinition { activityCode="AK-02", activityName="Praktikum Lab", category="Akademik", allowedBlocks="Siang,Malam", dayType="Workday", slotsUsed=1, deltaPh=-15, deltaMh=-10, deltaPractice=4, lockedSlotRule="tue_thu_siang", surveyRef="Q4b 81%, Q4c 38%; Q9 44% sulit pahami dosen", description="Praktikum lab IT (wajib Siang Selasa & Kamis).", sortOrder=20 },
                new ActivityDefinition { activityCode="AK-03", activityName="Belajar Mandiri / Tugas", category="Akademik", allowedBlocks="Siang,Malam", dayType="Any", slotsUsed=1, deltaPh=-5, deltaMh=-10, deltaTheory=6, deltaPractice=6, acadChoice=true, surveyRef="Q4: 34% / 44% / 56%", description="Belajar mandiri memilih fokus AT atau AP.", sortOrder=30 },
                new ActivityDefinition { activityCode="AK-04", activityName="Belajar Kosakata Mandarin", category="Akademik", allowedBlocks="Pagi,Siang,Malam", dayType="Any", slotsUsed=1, deltaPh=-5, deltaMh=-10, deltaLang=2, surveyRef="Q14 72% survival Mandarin", description="Mengulang kosakata HSK dan frasa Mandarin.", sortOrder=40 },
                new ActivityDefinition { activityCode="AK-05", activityName="Lembur Lab / Riset", category="Akademik", allowedBlocks="Pagi,Siang,Malam", dayType="Weekend", slotsUsed=1, deltaPh=-15, deltaMh=-10, deltaTheory=3, deltaPractice=6, surveyRef="Q5 22% tetap riset di akhir pekan", description="Riset lab tambahan di akhir pekan.", sortOrder=50 },
                new ActivityDefinition { activityCode="AK-06", activityName="Ujian (UTS / Evaluasi Akhir)", category="Akademik", allowedBlocks="Event", dayType="Any", slotsUsed=0, deltaPh=-15, deltaMh=-20, surveyRef="Q6 UAS 69%, UTS 31%", description="Biaya ujian resmi UTS/UAS.", sortOrder=60 },

                new ActivityDefinition { activityCode="SO-01", activityName="Makan Bersama / Beli Milk Tea", category="Sosial", allowedBlocks="Siang,Malam", dayType="Any", slotsUsed=1, deltaPh=-5, deltaMh=10, deltaLang=1, deltaEtiq=5, deltaGuanxi=10, guanxiTarget="chosen", lonelinessReduction=0, isSocial=true, surveyRef="Q12 53%; Q4b 63%", description="Makan bersama / beli milk tea dengan rekan.", sortOrder=110 },
                new ActivityDefinition { activityCode="SO-02", activityName="Sapa Duluan via Tongxin", category="Sosial", allowedBlocks="Quick", dayType="Any", slotsUsed=0, deltaGuanxi=5, guanxiTarget="chosen", lonelinessReduction=0, dailyLimit=1, isSocial=true, surveyRef="Q12 50%; Q10", description="Aksi cepat sapa NPC via Tongxin (1x/NPC/hari).", sortOrder=120 },
                new ActivityDefinition { activityCode="SO-03", activityName="Berbagi Camilan Indonesia", category="Sosial", allowedBlocks="Pagi,Siang,Malam", dayType="Any", slotsUsed=1, deltaMh=5, deltaEtiq=3, deltaGuanxi=9, guanxiTarget="chosen", lonelinessReduction=0, reqItem="snack", isSocial=true, surveyRef="Q12 47%", description="Berbagi camilan khas Indonesia (butuh 1 stok).", sortOrder=130 },
                new ActivityDefinition { activityCode="SO-04", activityName="Belajar Bersama NPC", category="Sosial", allowedBlocks="Siang,Malam", dayType="Any", slotsUsed=1, deltaPh=-5, deltaMh=-5, deltaLang=0, deltaTheory=1, deltaPractice=2, acadChoice=true, deltaGuanxi=8, guanxiTarget="chosen", lonelinessReduction=0, isSocial=true, surveyRef="Q12 41%", description="Belajar bersama rekan (CE >= 40 -> RC -50).", sortOrder=140 },
                new ActivityDefinition { activityCode="SO-05", activityName="Main Game Bersama", category="Sosial", allowedBlocks="Malam", dayType="Any", slotsUsed=1, deltaPh=-5, deltaMh=10, deltaLang=0, deltaGuanxi=8, guanxiTarget="chosen", lonelinessReduction=0, isSocial=true, surveyRef="Q12 41%", description="Main game bersama rekan di malam hari.", sortOrder=150 },
                new ActivityDefinition { activityCode="SO-06", activityName="Olahraga Malam", category="Sosial", allowedBlocks="Malam", dayType="Any", slotsUsed=1, deltaPh=-10, deltaMh=10, deltaLang=0, deltaGuanxi=8, guanxiTarget="chosen", lonelinessReduction=0, isSocial=true, surveyRef="Q12 41%", description="Olahraga malam bersama rekan.", sortOrder=160 },
                new ActivityDefinition { activityCode="SO-07", activityName="Outing Akhir Pekan", category="Sosial", allowedBlocks="Pagi", dayType="Weekend", slotsUsed=2, deltaPh=-20, deltaMh=30, deltaLang=0, deltaEtiq=5, deltaGuanxi=10, guanxiTarget="party", lonelinessReduction=0, isSocial=true, surveyRef="Q5 25%", description="Outing akhir pekan 2 slot (Pagi+Siang).", sortOrder=170 },
                // SO-08 & SO-09: Tabel 3.7 (bukan turunan survei)
                new ActivityDefinition { activityCode="SO-08", activityName="Berbicara Singkat di Kampus", category="Sosial", allowedBlocks="Siang", dayType="Any", slotsUsed=1, guanxiTarget="chosen", isSocial=true, isSurveyDerived=false, surveyRef="Tabel 3.7", description="Menemui seseorang sebentar di kampus untuk meluruskan kabar. Meredam rumor dari orang itu dan dihitung sebagai tatap muka.", sortOrder=180 },
                new ActivityDefinition { activityCode="SO-09", activityName="Telepon Malam (15 Menit)", category="Sosial", allowedBlocks="Malam", dayType="Any", slotsUsed=1, guanxiTarget="chosen", isSocial=true, isSurveyDerived=false, surveyRef="Tabel 3.7", description="Menelepon teman untuk meredam rumor. Bukan tatap muka, jadi kesepiannya tidak berkurang. Tidak untuk dosen.", sortOrder=185 },
                new ActivityDefinition { activityCode="SO-90", activityName="Lapor Progres ke Dosen Xiang Bai", category="Sosial", allowedBlocks="Siang,Malam", dayType="Any", slotsUsed=0, guanxiTarget="npc:101", isSocial=false, isSurveyDerived=false, surveyRef="Aktivitas lama", description="Lapor progres ke Dosen Xiang Bai (dialog 1001).", sortOrder=190 },

                new ActivityDefinition { activityCode="PU-01", activityName="Tidur Lebih Awal", category="Pemulihan", allowedBlocks="Pagi,Siang,Malam", dayType="Any", slotsUsed=0, endsDay=true, deltaPh=30, deltaMh=25, surveyRef="Q4c 75% istirahat malam", description="Akhiri hari lebih awal untuk tidur penuh.", sortOrder=210 },
                new ActivityDefinition { activityCode="PU-02", activityName="Istirahat di Asrama", category="Pemulihan", allowedBlocks="Siang", dayType="Any", slotsUsed=1, deltaPh=15, deltaMh=5, surveyRef="Q4b 19%", description="Istirahat siang di asrama.", sortOrder=220 },
                new ActivityDefinition { activityCode="PU-03", activityName="Istirahat Total", category="Pemulihan", allowedBlocks="Pagi,Siang,Malam", dayType="Weekend", slotsUsed=1, deltaPh=20, deltaMh=8, surveyRef="Q5 22%", description="Istirahat total 1 slot di akhir pekan.", sortOrder=230 },
                new ActivityDefinition { activityCode="PU-04", activityName="Video Call Keluarga", category="Pemulihan", allowedBlocks="Malam", dayType="Any", slotsUsed=1, deltaMh=10, surveyRef="Q7 59% homesick", description="Video call keluarga (bonus saat Homesick).", sortOrder=240 },

                new ActivityDefinition { activityCode="UR-01", activityName="Urus Administrasi / Imigrasi", category="Urusan", allowedBlocks="Pagi,Siang", dayType="Workday", slotsUsed=1, deltaPh=-10, deltaMh=-10, deltaLang=1, reqMinLang=45, reqAlt="companion", failDeltaPh=-10, failDeltaMh=-20, failEventCode="EVT_UR01_FAIL", surveyRef="Q9 47%", description="Urus izin tinggal / administrasi.", sortOrder=310 },
                new ActivityDefinition { activityCode="UR-02", activityName="Pesan Makanan Halal", category="Urusan", allowedBlocks="Siang,Malam", dayType="Any", slotsUsed=0, deltaLang=2, reqMinLang=20, failDeltaMh=-5, failEventCode="EVT_SALAH_MENU", dailyLimit=1, surveyRef="Q9 44%; cerita Q15 R10", description="Aksi cepat pesan makanan halal.", sortOrder=320 },
                new ActivityDefinition { activityCode="UR-03", activityName="Ambil Paket Kuaidi", category="Urusan", allowedBlocks="Siang,Malam", dayType="Any", slotsUsed=0, deltaLang=2, reqMinLang=15, reqMinApp=1, failDeltaMh=-5, failEventCode="EVT_UR03_FAIL", dailyLimit=1, surveyRef="Q9 41%", description="Aksi cepat ambil paket kuaidi.", sortOrder=330 },
                new ActivityDefinition { activityCode="UR-04", activityName="Berobat ke Klinik", category="Urusan", allowedBlocks="Pagi,Siang", dayType="Any", slotsUsed=1, deltaPh=30, deltaLang=2, reqMinLang=35, reqAlt="companion", reqStatus="Sick", failDeltaPh=10, failEventCode="EVT_UR04_FAIL", surveyRef="Q9 41%; Q7 41% sakit", description="Berobat ke klinik saat Sakit.", sortOrder=340 },
                new ActivityDefinition { activityCode="UR-05", activityName="Belajar Aplikasi Lokal", category="Urusan", allowedBlocks="Pagi,Siang,Malam", dayType="Any", slotsUsed=1, deltaMh=-5, surveyRef="Q14 69%", description="Pelajari 1 dari 4 aplikasi lokal penting.", sortOrder=350 },
                new ActivityDefinition { activityCode="UR-06", activityName="Ambil Kartu Izin", category="Urusan", allowedBlocks="Siang", dayType="Workday", slotsUsed=1, deltaPh=-5, deltaMh=5, deltaLang=1, isSurveyDerived=false, surveyRef="Lanjutan UR-01 (desain)", description="Mengambil kartu izin tinggal 14 hari setelah UR-01 selesai.", sortOrder=360 },

                new ActivityDefinition { activityCode="IZ-01", activityName="Izin via Tongxin ke Laoshi", category="Izin", allowedBlocks="Pagi", dayType="Workday", slotsUsed=1, deltaPh=10, guanxiTarget="npc:101", reqStatus="Sick", surveyRef="Q8 50%", description="Izin sakit via Tongxin ke Dosen Xiang Bai.", sortOrder=410 },
                new ActivityDefinition { activityCode="IZ-02", activityName="Formulir Izin Portal Kampus", category="Izin", allowedBlocks="Pagi", dayType="Workday", slotsUsed=1, deltaPh=10, deltaMh=-5, reqMinLang=25, reqMinApp=1, reqAlt="app_or_lang", reqStatus="Sick", surveyRef="Q8 19%", description="Izin sakit lewat portal kampus.", sortOrder=420 },
                new ActivityDefinition { activityCode="IZ-03", activityName="Bolos Tanpa Izin", category="Izin", allowedBlocks="Pagi", dayType="Workday", slotsUsed=1, deltaPh=10, deltaTheory=-5, deltaGuanxi=-10, guanxiTarget="npc:101", reqStatus="Sick", surveyRef="Q8 6%", description="Bolos tanpa memberi kabar.", sortOrder=430 },
            };

            var dict = new Dictionary<string, ActivityDefinition>(StringComparer.OrdinalIgnoreCase);
            foreach (var def in list) dict[def.activityCode] = def;
            return dict;
        }
    }
}
