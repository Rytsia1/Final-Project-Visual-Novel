# Laporan Implementasi — Sistem Aktivitas & Balancing Berbasis Data Survei (`Tokimemo TA`)

**Tanggal:** 30 November 2026  
**Proyek:** Under the Same Sky (`d:\Folder dio\Porto\My project (1)`)  
**Engine:** Unity `6000.3.16f1`  
**Status:** **SELESAI & TERVERIFIKASI** (`86/86` tes EditMode Unity **PASSED**, `0` gagal, `7/7` invarian metodologis survei terjaga, `44/44` target simulasi 60 hari untuk 4 arketipe terpenuhi).

---

## 1. Ringkasan Definition of Done (`README.md`)

| # | Kriteria | Status | Bukti |
|---|---|---|---|
| 1 | Backup DB dibuat sebelum migrasi; migrasi idempoten & lolos dijalankan 2× beruntun | **SELESAI** | `Assets/StreamingAssets/game_database.backup_20261130.db`; verifikasi 2× via `DatabaseMigrationEditor` & tes `DatabaseMigration_IdempotentAndNewSaveColumnsRoundTrip` |
| 2 | Semua 25 aktivitas survei (+ `SO-90` lama = 26 baris) tersimpan di `tbl_activities`; parameter di `tbl_balance_config` (89 kunci); 0 angka gameplay di-hardcode di C# | **SELESAI** | `activities_v1.sql`, `balance_config_v1.sql`, `ActivityCatalog.cs`, `BalanceConfig.cs` |
| 3 | Semua aturan di `03_MODIFIER_DAN_ATURAN.md` jalan pada gameplay & simulator lewat logika murni C# bersama | **SELESAI** | `Assets/Scripts/Core/Simulation/*` dipakai langsung oleh `ActivityExecutor`, `GameManager`, `SocialManager`, `DialogueManager`, `HeadlessSimulationRunner`, `BalancingSimulator`, & `AutomatedBalancingSimulator` |
| 4 | UI menu aktivitas dinamis menampilkan semua aktivitas, alasan terkunci saat hover, panel status/kalender, & WeChat composer 4 opsi | **SELESAI** | `DynamicActivityMenuUI.cs`, `WeChatComposerUI.cs`, `HUDController.cs`, `ActivityButtonHandler.cs` |
| 5 | Save/Load semua kolom & tabel baru (`app_literacy`, `snack_stock`, `apps_learned`, `tbl_promises` ↔ `tbl_save_promises`) round-trip utuh | **SELESAI** | `SaveManager.cs`, `DatabaseManager.cs`, tes `DatabaseMigration_IdempotentAndNewSaveColumnsRoundTrip` & `DatabaseRefreshTests` (3/3) |
| 6 | Semua target simulasi 60 hari untuk 4 arketipe hijau, 7 invarian survei lolos, & 4 CSV telemetri diekspor ke `Analytics/` | **SELESAI** | `BalancingTargetVerificationTests` (2/2 PASSED), `Analytics/telemetry_survey_*.csv`, `Analytics/balancing_60d_summary.txt` |
| 7 | Laporan ini tersedia dengan semua daftar berkas, perubahan balancing, keputusan default, & `[TODO-NARASI]` | **SELESAI** | Dokumen ini (`Assets/AgentDocs/LAPORAN_IMPLEMENTASI.md`) |

---

## 2. Temuan Fase 0 & Penyelesaian Inkonsistensi

1. **Tabel Event Otoritatif (`tbl_events` vs `tbl_game_events`):**  
   `EventManager.cs` membaca event dari `tbl_events`, sementara `tbl_game_events` adalah tabel cermin lama yang ikut disimpan `SaveManager`. Solusi: event pengingat minggu ke-1 `UR-01` (`event_id = 1101`) diseed ke **kedua** tabel secara konsisten.
2. **Kompatibilitas Tes Kondisi Event Bawaan (`EventManagerConditionTests`):**  
   `EventManager.EvaluationContext` sebelumnya tidak memiliki peta loneliness NPC. Penambahan pengecekan Q13 (`ln_stop_invite >= 40`) menggunakan dictionary terpisah `npcLoneliness` dengan fallback aman (`0` bila kosong), sehingga seluruh `69/69` tes bawaan `EventManagerConditionTests` tetap lulus tanpa perubahan tes lama.
3. **Ledakan Rumor Level 3 Berulang Setiap Malam:**  
   Pada `SocialManager.ProsesAkhirHari` lama, apabila satu NPC bertahan di `loneliness = 100`, `EksekusiLedakanRumor()` (`-10 MH, -15 GX`) terpicu **setiap malam** secara berulang (41× dalam 60 hari) meskipun event dialog Ledakan Rumor (`event_id = 1`, `is_repeatable = 0`) bersifat satu kali per krisis. Solusi: ditambahkan penjaga `rumorLevel3ExplodedOnce` di `ActivityRules` & `SocialManager` sehingga ledakan besar `-10 MH / -15 GX` terjadi **sekali per krisis**, sementara hari berikutnya selama masih di ambang 100 menerapkan efek pasif Level 2 (`-1 GX, -1 PH, -1 MH`), dan flag di-reset bila pemain berhasil menurunkan loneliness/rumor di bawah 100.
4. **Pendamping `UR-01` Minggu 1 & Guanxi Awal NPC:**  
   Di `game_database.db`, Guanxi awal NPC adalah Xiang Bai (`101`, GX 15), Li Haoran (`102`, GX 20), Yang Mei (`103`, GX 20), Edelweiss (`104`, GX 20). Target pendamping `GX >= 30` sebelum Hari 7 tercapai secara alami oleh arketipe sosial lewat kombinasi 1× `SO-01` (+10 GX) atau 2× `SO-02` (+5 GX/hari).
5. **Batas Atas Stat & Keterbacaan HSK:**  
   `PlayerStats.ModifyStats` kini menerapkan clamp `0..100` pada `LP`, `CE`, `AT`, `AP` (sebelumnya hanya `Mathf.Max(0, ...)` tanpa batas atas), serta menambah `appLiteracy` (`0..4`), `snackStock`, `appsLearned`, dan penanda tier HSK pada `HUDController`.

---

## 3. Daftar Berkas Baru & Berkas yang Diubah

### A. Berkas Baru (17 berkas sumber + 1 cadangan DB + 5 file output Analytics)

**Pure C# Simulation Layer (`Assets/Scripts/Core/Simulation/`):**
- `Assets/Scripts/Core/Simulation/ActivityDefinition.cs` — POCO 1 baris `tbl_activities` + fallback seed katalog.
- `Assets/Scripts/Core/Simulation/BalanceConfig.cs` — Cache `tbl_balance_config`, aturan pembulatan (`CeilCost`, `FloorGainMin1`, `RoundHalfAwayFromZero`), dan seluruh rumus turunan survei (Q6, Q10, Q11).
- `Assets/Scripts/Core/Simulation/StatusEffects.cs` — Evaluasi status (`BrainFog`, `Homesick`, `Withdrawn`, `Sick`, `Burnout`) & tier HSK (`HSK 0` s.d. `HSK 5-6`).
- `Assets/Scripts/Core/Simulation/CalendarModifiers.cs` — Evaluasi jendela kalender (Awal Kedatangan, UTS, Musim Dingin, UAS) dengan aturan tumpang tindih terbesar (`Math.Max`).
- `Assets/Scripts/Core/Simulation/EtiquetteRules.cs` — Evaluasi 5 pelanggaran WeChat ke Laoshi (Q10) & 4 respons menolak ajakan (Q11).
- `Assets/Scripts/Core/Simulation/SimState.cs` — Snapshot state simulasi murni C# yang dipakai bersama gameplay & simulator.
- `Assets/Scripts/Core/Simulation/ActivityRules.cs` — Aturan ketersediaan (`Check`), resolusi efek (`Resolve`), penerapan outcome (`ApplyOutcome`), pemenuhan janji Q11, dan evaluasi akhir hari (`AdvanceEndOfDay`).
- `Assets/Scripts/Core/Simulation/HeadlessSimulationRunner.cs` — Runner simulasi deterministik 60 hari untuk 4 arketipe + eksportir CSV.

**Runtime Core & UI:**
- `Assets/Scripts/Core/ActivityCatalog.cs` — Singleton pembaca & cache `tbl_activities` + `tbl_balance_config` dari SQLite.
- `Assets/Scripts/Core/ActivityExecutor.cs` — Eksekutor tunggal seluruh 25+1 aktivitas di runtime (membangun `SimState`, memanggil `ActivityRules`, menulis ke `PlayerStats`/`SocialManager`/`PromiseManager`/`GameManager`).
- `Assets/Scripts/Core/PromiseManager.cs` — Manajemen `tbl_promises` (buat janji Q11, penuhi saat aktivitas sosial slot, penalti saat melewati tenggat 3 hari).
- `Assets/Scripts/UI/DynamicActivityMenuUI.cs` — Menu katalog aktivitas dinamis bertab kategori (`Semua`, `Akademik`, `Sosial`, `Pemulihan`, `Urusan`, `Izin`), tombol abu-abu + alasan terkunci saat hover, picker NPC / AT-AP / Aplikasi / Pendamping, dan dialog izin sakit pagi.
- `Assets/Scripts/UI/WeChatComposerUI.cs` — Antarmuka 4 opsi komposer pesan WeChat ke Dosen Xiang Bai (Q10) dengan pratinjau `[TODO-NARASI]`.

**Seed SQL & Tes EditMode:**
- `Assets/Scripts/Editor/Seeds/activities_v1.sql` — Seed 25 aktivitas survei + `SO-90` (idempoten).
- `Assets/Scripts/Editor/Seeds/balance_config_v1.sql` — Seed 89 kunci konfigurasi & persentase mentah survei (idempoten).
- `Assets/Scripts/Editor/Seeds/survey_events_placeholders_v1.sql` — Seed 7 node dialog placeholder (`11001..11020`) & event pengingat `UR-01` (`1101`).
- `Assets/Scripts/Editor/SurveyActivitySimulationTests.cs` — 10 tes unit EditMode untuk semua aturan mekanik & migrasi DB.
- `Assets/Scripts/Editor/BalancingTargetVerificationTests.cs` — Tes EditMode 7 invarian metodologis survei + verifikasi target 60 hari 4 arketipe + ekspor CSV otomatis.

**Cadangan Database & Hasil Telemetri:**
- `Assets/StreamingAssets/game_database.backup_20261130.db`
- `Analytics/balancing_60d_summary.txt`
- `Analytics/telemetry_survey_balanced.csv`
- `Analytics/telemetry_survey_pureacademic.csv`
- `Analytics/telemetry_survey_puresocial.csv`
- `Analytics/telemetry_survey_penyendiri.csv`

### B. Berkas yang Dimodifikasi (24 berkas)
- **Database & Validasi:** `DatabaseManager.cs`, `DatabaseMigrationEditor.cs`, `TokimekiIntegrityValidator.cs`, `Assets/StreamingAssets/game_database.db`
- **Core Runtime:** `PlayerStats.cs`, `BurnoutSystem.cs`, `GameManager.cs`, `SocialManager.cs`, `SaveManager.cs`, `AcademicEvaluationSystem.cs`, `PhoneOutingManager.cs`, `TelemetryLogger.cs`, `ActivitySimulator.cs`, `EventManager.cs`, `MorningGreetingManager.cs`, `RelationshipProgressionManager.cs`
- **Dialog:** `DialogueOption.cs`, `DialogueManager.cs`
- **UI & Scene Builder:** `HUDController.cs`, `ActivityButtonHandler.cs`, `MainMenuController.cs`, `IngameSceneBuilder.cs`
- **Simulator Balancing:** `Assets/Scripts/Debug/BalancingSimulator.cs`, `Assets/Scripts/Editor/AutomatedBalancingSimulator.cs`

*(Tidak ada berkas lama yang dihapus; `day0_prologue.sql`, dialog lama, dan logika ending tidak disentuh.)*

---

## 4. Perubahan Skema SQLite & Verifikasi Migrasi

Migrasi idempoten tersedia lewat menu Editor **`Game Database/Terapkan Migrasi Aktivitas Survei (v1)`** (`DatabaseMigrationEditor.ApplySurveyMigrationToDatabase`) dan juga dipastikan saat inisialisasi `DatabaseManager.EnsureSchemaUpToDate()`:

- **Tabel baru:** `tbl_activities` (26 baris), `tbl_balance_config` (89 kunci), `tbl_promises` (session table), `tbl_save_promises` (preserved save table).
- **Kolom baru (`ALTER TABLE` idempoten):**
  - `tbl_player_stats` & `tbl_save_player_stats`: `app_literacy INTEGER NOT NULL DEFAULT 0`
  - `tbl_player_profile` & `tbl_save_metadata`: `snack_stock INTEGER NOT NULL DEFAULT 5`, `apps_learned TEXT NOT NULL DEFAULT ''`
  - `tbl_dialogue_options`: `response_code TEXT DEFAULT NULL`
  - `tbl_telemetry_snapshots`: `active_statuses TEXT DEFAULT ''`, `calendar_modifiers TEXT DEFAULT ''`
- **Verifikasi:** Migrasi dijalankan **2× berturut-turut** pada `game_database.db` dan pada salinan temp di tes EditMode `DatabaseMigration_IdempotentAndNewSaveColumnsRoundTrip` — 0 error, jumlah baris stabil (26 aktivitas, 89 kunci config), dan seluruh kolom baru round-trip utuh.

---

## 5. Hasil Simulasi Balancing 60 Hari (4 Arketipe)

Seluruh hasil di bawah berasal langsung dari eksekusi `BalancingTargetVerificationTests.Balancing60Days_AllFourArchetypesMeetTargets_AndExportCsv` menggunakan `HeadlessSimulationRunner` (membaca langsung `Assets/StreamingAssets/game_database.db` yang telah dimigrasi):

### A. Ringkasan Metrik vs Target (`05_BALANCING_DAN_VERIFIKASI.md`)

| Metrik | Balanced (Target → **Hasil**) | PureAcademic (Target → **Hasil**) | PureSocial (Target → **Hasil**) | Penyendiri (Target → **Hasil**) | Status |
|---|---|---|---|---|---|
| Jumlah Burnout | `0` → **0** | `>= 2` → **43** (MH:24, PH:20) | `0` dari MH → **0 MH** (38 PH) | `0–1` → **1** (MH:1, PH:0) | **HIJAU** |
| Hari Brain Fog | `<= 10` (jendela puncak) → **1 hari** (1/1 di jendela puncak) | `>= 24` (40%) → **50 hari** (83%) | `<= 5` → **4 hari** | `>= 18` (30%) → **18 hari** (30%) | **HIJAU** |
| Frekuensi Sakit | `<= 1` → **0** | `>= 2` → **41** | `>= 2` → **46** | `<= 1` → **0** | **HIJAU** |
| UTS Hari 30 (AT/AP vs Ambang `57/54`) | Lulus tipis (`+0..+15`) → **LULUS (`68/68`, `+11/+14`)** | Lulus jelas (`>= +5`) → **LULUS (`66/81`, `+9/+27`)** | Gagal → **GAGAL (`14/35`)** | Lulus → **LULUS (`60/56`)** | **HIJAU** |
| LP Hari 60 (Tier HSK) | `30–45` (HSK 1–2) → **42 (`HSK 1-2`)** | `>= 50` (HSK 3–4) → **53 (`HSK 3-4`)** | `25–40` (HSK 1–2) → **35 (`HSK 1-2`)** | `30–45` (HSK 1–2) → **37 (`HSK 1-2`)** | **HIJAU** |
| Rata-rata Guanxi Hari 60 | `>= 50` → **100.0** | `<= 25` → **0.0** | `>= 70` → **95.0** | `<= 20` → **0.0** | **HIJAU** |
| NPC `loneliness >= 75` Hari 60 | `0` → **0** | `>= 1` → **4** | `0` → **0** | `>= 2` → **4** | **HIJAU** |
| Puncak `globalRumorLevel` | `<= 1` → **0** | `>= 2` → **3** | `0` → **0** | `>= 2` → **3** | **HIJAU** |
| `UR-01` tuntas `<= Hari 7` | Ya → **Ya** | Tidak → **Tidak** | Ya → **Ya** | Tidak → **Tidak** | **HIJAU** |
| Softlock `>= 2` hari beruntun | `0` → **0** | `0` → **0** | `0` → **0** | `0` → **0** | **HIJAU** |

### B. Snapshot Stat Harian (Hari 30 & Hari 60 dari CSV Telemetri)

| Arketipe | Titik | PH | MH | LP | CE | AT | AP | AL | Avg GX | Max LN | Rumor | Status Akhir Hari |
|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---|
| **Balanced** | Hari 30 | 90 | 82 | 24 | 55 | 68 | 70 | 1 | 93.75 | 9 | 0 | Normal |
| **Balanced** | Hari 60 | 69 | 65 | 42 | 100 | 100 | 100 | 1 | 100.00 | 5 | 0 | Normal |
| **PureAcademic** | Hari 30 | 25 | 49 | 28 | 0 | 64 | 82 | 0 | 4.75 | 100 | 3 | Burnout\|Sakit\|Menarik Diri\|Homesick\|Brain Fog |
| **PureAcademic** | Hari 60* | 25 | 84 | 53 | 0 | 98 (89*) | 100 (91*) | 0 | 0.00 | 100 | 3 | Burnout\|Sakit |
| **PureSocial** | Hari 30 | 25 | 79 | 21 | 54 | 12 | 35 | 0 | 85.00 | 5 | 0 | Burnout\|Sakit\|Brain Fog |
| **PureSocial** | Hari 60 | 25 | 100 | 35 | 61 | 0 | 61 | 0 | 95.00 | 6 | 0 | Burnout\|Sakit |
| **Penyendiri** | Hari 30 | 62 | 37 | 21 | 10 | 60 | 58 | 2 | 4.75 | 100 | 3 | Brain Fog |
| **Penyendiri** | Hari 60* | 47 | 29 | 37 | 5 | 100 (91*) | 100 (91*) | 2 | 0.00 | 100 | 3 | Brain Fog |

*\*Catatan: angka di dalam kurung pada Hari 60 menunjukkan nilai final AT/AP setelah penalti ketinggalan info evaluasi akhir (`3 rekan sekelas dengan LN >= 75 × -3 = -9`).*

---

## 6. Tabel Perubahan Angka Balancing & Verifikasi 7 Invarian Survei

Semua penyesuaian hanya menyentuh parameter yang **diizinkan** di `05_BALANCING_DAN_VERIFIKASI.md` (gain per aktivitas, pemulihan tidur/burnout, ambang lulus UTS).

| Kunci / Aktivitas | Nilai Awal (v1) | Nilai Baru (Tuned 60d) | Alasan Penyesuaian | Efek pada Simulasi 60 Hari |
|---|---:|---:|---|---|
| `AK-01` `delta_theory` | `10` | `2` | Skala 60 hari (~21× kuliah wajib sebelum UTS); nilai lama membuat semua arketipe (termasuk PureSocial) langsung tembus AT 100 di minggu 2 | PureSocial gagal UTS (`AT 14`), Balanced & Penyendiri perlu belajar mandiri agar lulus tipis |
| `AK-02` `delta_practice` | `10` | `4` | Skala 60 hari (~8× praktikum wajib sebelum UTS); menyeimbangkan efek gerbang LP < 30 (`x0.5 -> +2`) | PureSocial tetap gagal AP (`35 < 54`), Balanced lulus tipis (`68`), PureAcademic unggul (`81`) |
| `AK-04` `delta_lang` | `5` | `2` | Menjaga rentang LP Hari 60 agar sesuai proporsi HSK 1 semester | Balanced (`42`), Penyendiri (`37`), PureSocial (`35`) di `HSK 1-2`, PureAcademic (`53`) tembus `HSK 3-4` |
| `AK-05` `delta_practice` | `12` | `8` | Tetap lebih tinggi dari `AK-02` (+4) & `AK-03` (+6) namun tidak menjenuhkan AP terlalu cepat | PureAcademic unggul jelas di AP UTS (`81`) |
| `SO-04` `delta_theory`/`delta_practice` | `5` / `5` | `4` / `4` | Menjaga efisiensi akademik `SO-04` sedikit di bawah `AK-03` (+6) karena memberi bonus sosial GX +8 | Balanced tidak melampaui margin "lulus tipis" UTS |
| `SO-04`, `SO-05`, `SO-06`, `SO-07` `delta_lang` | `2`, `1`, `1`, `2` | `0`, `0`, `0`, `0` | Mencegah inflasi LP berlebihan pada arketipe sosial; sumber LP sosial terpusat di `SO-01` (+1) & urusan harian | PureSocial LP Hari 60 turun ke `35` (tepat di target `25–40`), Balanced ke `42` (target `30–45`) |
| `UR-01` `delta_lang` | `2` | `1` | Menyelaraskan gain LP satu kali administrasi | Tidak mengubah gerbang bahasa; menjaga LP H60 di target |
| `PU-03` `delta_mh` | `10` | `8` | Menjaga tekanan MH akhir pekan pada Penyendiri agar Brain Fog mencapai >= 30% hari tanpa Burnout berlebih | Penyendiri Brain Fog tepat `18 hari` (30%), Burnout `1` |
| `rest_recover_mh` (`PU-01` `delta_mh`) | `20` | `25` | Menutup beban MH 5 hari kerja + penalti no-social pada Penyendiri agar tidak jatuh burnout berulang | Balanced Burnout `0`, Penyendiri Burnout `1` |
| `late_recover_ph` / `late_recover_mh` | `10` / `0` | `8` / `4` | Tetap jauh di bawah tidur awal (`30/25`); menjaga PureAcademic & PureSocial punya ritme sakit/burnout realistis tanpa softlock | PureSocial Burnout dari MH = `0` (hanya fisik `38`), PureAcademic Burnout = `43` |
| `burnout_recover_ph` / `burnout_recover_mh` | `50` / `50` | `25` / `45` | Pemulihan PH darurat moderat agar gaya hidup begadang terus-menerus (PureAcademic/PureSocial) tetap memicu episode Sakit >= 2× | PureAcademic Sakit `41`, PureSocial Sakit `46` |
| `burnout_penalty_at` | `-5` | `-2` | Mencegah burnout beruntun pada PureAcademic menghapus keunggulan akademik UTS-nya | PureAcademic tetap lulus UTS dengan jelas (`AT 66/57, AP 81/54`) |
| `pass_theory` / `pass_practice` | `50` / `45` | `57` / `54` | Menempatkan Balanced di zona lulus tipis (`+11/+14`), Penyendiri lulus (`+3/+2`), PureAcademic lulus jelas (`+9/+27`), PureSocial gagal (`-43/-19`) | Seluruh 4 arketipe tepat sasaran UTS Hari 30 |

**Verifikasi 7 Invarian Metodologis Survei (diverifikasi otomatis oleh `Invariants_AllSevenSurveyInvariantsHold` — PASSED):**
1. Rumus turunan Q6 (`1 + pct`), Q10 (`-round(10 * pct)`), Q11 (`-round(10 * (1 - pct/pct_maks))`): **UTUH**.
2. Urutan GX sosial Q12 (`SO-01 10 >= SO-03 9 >= SO-04 8 = SO-05 8 = SO-06 8`, `SO-02 = 5`): **UTUH**.
3. Urutan ambang status Q7 (`BrainFog 40 > Homesick 25 > Withdrawn 15`): **UTUH**.
4. Urutan ambang loneliness Q13 (`40 < 60 < 75 < 90`): **UTUH**.
5. Urutan gerbang bahasa Q9 (`15 < 20 < 25 < 30 < 35 < 45`): **UTUH**.
6. Rasio relatif biaya kategori sama (`AK-02 -15 < AK-01 -10`, `SO-06 -10 < SO-05 -5`): **UTUH**.
7. Arah efek (aktivitas sosial kecuali `SO-04` `delta_mh >= 0`; pemulihan `delta_theory = 0, delta_practice = 0`): **UTUH**.

---

## 7. File CSV Telemetri Hasil Ekspor

Keempat file CSV telah diekspor otomatis (masing-masing 60 baris harian + header) di folder `Analytics/`:
- `Analytics/telemetry_survey_balanced.csv` (60 baris hari, 7.270 byte)
- `Analytics/telemetry_survey_pureacademic.csv` (60 baris hari, 8.377 byte)
- `Analytics/telemetry_survey_puresocial.csv` (60 baris hari, 7.558 byte)
- `Analytics/telemetry_survey_penyendiri.csv` (60 baris hari, 7.061 byte)
- Ringkasan teks: `Analytics/balancing_60d_summary.txt`

---

## 8. Keputusan Default yang Digunakan (`06_KEPUTUSAN_TERBUKA.md`)

Seluruh 10 butir keputusan terbuka menggunakan **default yang direkomendasikan** di `06_KEPUTUSAN_TERBUKA.md`:

| # | Topik | Default yang Diterapkan |
|---|---|---|
| 1 | Skala `LP` & `CE` | `0..100` (clamp di `PlayerStats` & `ActivityRules`); tier HSK tampil di HUD (`0-24 HSK 0`, `25-49 HSK 1-2`, `50-74 HSK 3-4`, `75-100 HSK 5-6`) |
| 2 | Bobot Q11 terhadap Dosen | Memakai persentase peer sebagai default lewat kunci terpisah `decline_*_laoshi_pct` di `tbl_balance_config` agar mudah diubah kapan saja |
| 3 | Harmonisasi ambang `globalRumorLevel` & Q13 | Ambang rumor tetap di `50 / 80 / 100` (`rumor_level1_ln`, `rumor_level2_ln`, `rumor_level3_value`); efek Q13 (`40 / 60 / 75 / 90`) bekerja di level individu |
| 4 | Mekanisme stok camilan `SO-03` | Stok awal `start_snack_stock = 5`, tidak bisa diisi ulang selama 60 hari |
| 5 | Konsekuensi gagal `UR-04` Klinik | PH `+10` dan `sickExtraDaysRemaining = 1` (status Sakit bertahan 1 hari tambahan) |
| 6 | Pemicu `IZ-*` saat Sakit | Pagi hari kerja saat status `Sick` aktif mengganti auto-kelas `AK-01` dengan pilihan wajib `IZ-01 / IZ-02 / IZ-03` |
| 7 | `AK-06` Ujian & hari evaluasi | `AK-06` diterapkan di UTS Hari 30 dan evaluasi akhir dengan modifier kalender aktif |
| 8 | Integrasi `SO-07` dengan `PhoneOutingManager` | Nilai dasar dari `tbl_activities` (`SO-07`) + modifier venue yang sudah ada di `PhoneOutingManager` |
| 9 | Daftar 4 aplikasi lokal `UR-05` | `WeChat Pay`, `Alipay`, `Taobao`, `Baidu Maps` (`SimState.AllLocalApps`) |
| 10 | Konten teks UI WeChat Composer & dialog baru | Placeholder bertanda `[TODO-NARASI]` tanpa mengarang narasi final |

---

## 9. Daftar Placeholder `[TODO-NARASI]` untuk Penulis Cerita

| Lokasi | ID / Kode | Konteks |
|---|---|---|
| `Assets/Scripts/Editor/Seeds/survey_events_placeholders_v1.sql` | `node_id = 11001` (`EVT_UR01_REMINDER`, `event_id = 1101`) | Edelweiss mengingatkan pengurusan izin tinggal (`UR-01`) pada Minggu 1 |
| `Assets/Scripts/Editor/Seeds/survey_events_placeholders_v1.sql` | `node_id = 11002` (`EVT_UR01_LATE_WARN`) | Peringatan Dosen Xiang Bai saat `UR-01` melewati tenggat Hari 7 |
| `Assets/Scripts/Editor/Seeds/survey_events_placeholders_v1.sql` | `node_id = 11003` (`EVT_UR01_FAIL`) | Narasi kegagalan gerbang bahasa saat mengurus administrasi/imigrasi (`UR-01`) |
| `Assets/Scripts/Editor/Seeds/survey_events_placeholders_v1.sql` | `node_id = 11010` (`EVT_SALAH_MENU`) | Narasi salah pesan makanan halal (`UR-02`, inspirasi cerita responden R01) |
| `Assets/Scripts/Editor/Seeds/survey_events_placeholders_v1.sql` | `node_id = 11011` (`EVT_UR03_FAIL`) | Narasi gagal mengambil paket kuaidi (`UR-03`) |
| `Assets/Scripts/Editor/Seeds/survey_events_placeholders_v1.sql` | `node_id = 11012` (`EVT_UR04_FAIL`) | Narasi kendala bahasa saat berobat di klinik (`UR-04`) |
| `Assets/Scripts/Editor/Seeds/survey_events_placeholders_v1.sql` | `node_id = 11020` (`EVT_WECHAT_LAOSHI_SENT`) | Konfirmasi pengiriman pesan WeChat ke Dosen Xiang Bai |
| `Assets/Scripts/UI/WeChatComposerUI.cs` (baris 103) | Pratinjau komposer WeChat | Templat kalimat pratinjau 4 opsi (waktu, kata ganti `您`/`你`, salam & identitas, teks vs voice note) |

---

## 10. Verifikasi Tes Unity EditMode & Catatan Editor

### Hasil Eksekusi Rangkaian Penuh (`unity test "." --mode EditMode`)
- **Total:** `86` tes — **Lulus: `86`**, **Gagal: `0`**, **Dilewati: `0`** (durasi eksekusi: `6,08` detik, `0` error kompilasi C#).
- Rincian per Fixture:
  - `BalancingTargetVerificationTests`: **2 / 2 PASSED**
  - `SurveyActivitySimulationTests`: **10 / 10 PASSED**
  - `DatabaseRefreshTests`: **3 / 3 PASSED**
  - `EventManagerConditionTests`: **69 / 69 PASSED**
  - `RuntimeResourcesTests`: **2 / 2 PASSED**

### Catatan Opsional di Unity Editor
- Komponen `DynamicActivityMenuUI`, `WeChatComposerUI`, dan strip badge status/kalender di `HUDController` otomatis membangun UI-nya di runtime jika belum diserialisasi di scene. Jika ingin menyimpannya permanen ke scene `Ingame_Home`, cukup jalankan menu Editor **`Game Debug/Build Ingame Home Scene (Ver 1)`**.
- Untuk menjalankan ulang migrasi DB atau simulasi kapan saja dari Unity Editor:
  - **`Game Database/Terapkan Migrasi Aktivitas Survei (v1)`**
  - **`Game Debug/Run Automated Balancing Simulation (4 Archetypes)`**
