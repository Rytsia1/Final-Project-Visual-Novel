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
| 4 | UI menu aktivitas dinamis menampilkan semua aktivitas, alasan terkunci saat hover, panel status/kalender, & Tongxin composer 4 opsi | **SELESAI** | `DynamicActivityMenuUI.cs`, `WeChatComposerUI.cs`, `HUDController.cs`, `ActivityButtonHandler.cs` |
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
- `Assets/Scripts/Core/Simulation/EtiquetteRules.cs` — Evaluasi 5 pelanggaran Tongxin ke Laoshi (Q10) & 4 respons menolak ajakan (Q11).
- `Assets/Scripts/Core/Simulation/SimState.cs` — Snapshot state simulasi murni C# yang dipakai bersama gameplay & simulator.
- `Assets/Scripts/Core/Simulation/ActivityRules.cs` — Aturan ketersediaan (`Check`), resolusi efek (`Resolve`), penerapan outcome (`ApplyOutcome`), pemenuhan janji Q11, dan evaluasi akhir hari (`AdvanceEndOfDay`).
- `Assets/Scripts/Core/Simulation/HeadlessSimulationRunner.cs` — Runner simulasi deterministik 60 hari untuk 4 arketipe + eksportir CSV.

**Runtime Core & UI:**
- `Assets/Scripts/Core/ActivityCatalog.cs` — Singleton pembaca & cache `tbl_activities` + `tbl_balance_config` dari SQLite.
- `Assets/Scripts/Core/ActivityExecutor.cs` — Eksekutor tunggal seluruh 25+1 aktivitas di runtime (membangun `SimState`, memanggil `ActivityRules`, menulis ke `PlayerStats`/`SocialManager`/`PromiseManager`/`GameManager`).
- `Assets/Scripts/Core/PromiseManager.cs` — Manajemen `tbl_promises` (buat janji Q11, penuhi saat aktivitas sosial slot, penalti saat melewati tenggat 3 hari).
- `Assets/Scripts/UI/DynamicActivityMenuUI.cs` — Menu katalog aktivitas dinamis bertab kategori (`Semua`, `Akademik`, `Sosial`, `Pemulihan`, `Urusan`, `Izin`), tombol abu-abu + alasan terkunci saat hover, picker NPC / AT-AP / Aplikasi / Pendamping, dan dialog izin sakit pagi.
- `Assets/Scripts/UI/WeChatComposerUI.cs` — Antarmuka 4 opsi komposer pesan Tongxin ke Dosen Xiang Bai (Q10) dengan pratinjau `[TODO-NARASI]`.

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
| 9 | Daftar 4 aplikasi lokal `UR-05` | `Tongxin Pay`, `Huipay`, `Xiaoshi`, `Peta Dituyun` (`SimState.AllLocalApps`) |
| 10 | Konten teks UI Tongxin Composer & dialog baru | Placeholder bertanda `[TODO-NARASI]` tanpa mengarang narasi final |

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
| `Assets/Scripts/Editor/Seeds/survey_events_placeholders_v1.sql` | `node_id = 11020` (`EVT_WECHAT_LAOSHI_SENT`) | Konfirmasi pengiriman pesan Tongxin ke Dosen Xiang Bai |
| `Assets/Scripts/UI/WeChatComposerUI.cs` (baris 103) | Pratinjau komposer Tongxin | Templat kalimat pratinjau 4 opsi (waktu, kata ganti `您`/`你`, salam & identitas, teks vs voice note) |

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

---

## 11. Perbaikan Prioritas (`08_PERBAIKAN_PRIORITAS.md`, Langkah 8.0–8.6)

Seluruh lima perbaikan prioritas (**P1–P5**) beserta skema bersama (**8.0**) dan verifikasi penuh (**8.6**) telah diselesaikan dan diselaraskan dengan fondasi Fase 7a–7d (`07_EVENT.md`). Cadangan database dibuat di `Assets/StreamingAssets/game_database.backup_20261201_p8.db` (serta cadangan sebelumnya `game_database.backup_20261201.db` dan `game_database.backup_20261201_f7d.db`). Migrasi 2× berturut-turut pada `Assets/StreamingAssets/game_database.db` terverifikasi idempoten (`tbl_activities = 27` dengan `is_survey_derived = 1` sebanyak `25`, `tbl_balance_config = 100`, `tbl_weather_calendar = 60`, `tbl_events = 40`, `tbl_dialogue_nodes = 892`, `tbl_dialogue_options = 191`).

### 11.1 Daftar File Utama yang Diubah / Ditambahkan
- **Skema & Save/Load:** `Assets/Scripts/Database/DatabaseManager.cs`, `Assets/Scripts/Core/SaveManager.cs`, `Assets/Scripts/Editor/DatabaseMigrationEditor.cs`.
- **Evaluator, Config, & Action Runner:** `Assets/Scripts/Dialogue/DialogueConditionEvaluator.cs`, `Assets/Scripts/Core/Simulation/BalanceConfig.cs`, `Assets/Scripts/Core/Simulation/EventEngineModels.cs`, `Assets/Scripts/Core/EventActionRunner.cs`, `Assets/Scripts/Core/GameEvent.cs`, `Assets/Scripts/Core/EventManager.cs`.
- **Determinisme (P1):** `Assets/Scripts/Core/WeatherSystem.cs`, `Assets/Scripts/Core/MorningGreetingManager.cs`, `Assets/Scripts/Core/RelationshipProgressionManager.cs`, `Assets/Scripts/Editor/BalancingAnalyticsWindow.cs`, `Assets/Scripts/Editor/Seeds/weather_calendar_v1.sql`.
- **Aturan Inti, Yang Mei Belum Dikenal (P3), & EV-01c (P4):** `Assets/Scripts/Core/Simulation/SimState.cs`, `Assets/Scripts/Core/Simulation/ActivityDefinition.cs`, `Assets/Scripts/Core/Simulation/ActivityRules.cs`, `Assets/Scripts/Core/Simulation/HeadlessSimulationRunner.cs`, `Assets/Scripts/Core/SocialManager.cs`, `Assets/Scripts/Core/ActivityExecutor.cs`, `Assets/Scripts/Core/GameManager.cs`, `Assets/Scripts/UI/DynamicActivityMenuUI.cs`.
- **Seed SQL:** `Assets/Scripts/Editor/Seeds/activities_v1.sql`, `Assets/Scripts/Editor/Seeds/balance_config_v1.sql`, `Assets/Scripts/Editor/Seeds/survey_events_placeholders_v1.sql`, `Assets/Scripts/Editor/Seeds/day4_dua_wajah.sql`, `Assets/Scripts/Editor/Seeds/day6_kota_lama.sql`, `Assets/Scripts/Editor/Seeds/event_engine_v1.sql`, `Assets/Scripts/Editor/Seeds/ev01_izin_tinggal_v1.sql`, `Assets/Scripts/Editor/Seeds/ev02_culture_shock_v1.sql`.
- **Tes EditMode:** `Assets/Scripts/Editor/PriorityFixes08Tests.cs` (**baru**, 15 tes bernama P0–P5), `Assets/Scripts/Editor/Day4AndDay6NarrativeTests.cs` (diperbarui membaca kunci config), `Assets/Scripts/Editor/EventEngineAndDeterminismTests.cs`, `Assets/Scripts/Editor/EventScheduleTests.cs`, `Assets/Scripts/Editor/SurveyActivitySimulationTests.cs`.

### 11.2 Koreksi ID Responden `R01 → R10` (P5)
- Cerita salah menu makanan halal (membeli dua rice bowl ayam, mendapat satu ayam dan satu braised pork) pada `Survei_Adaptasi_Data_Bersih.xlsx` sheet `Data_Bersih` berada di baris **R10**, bukan R01.
- Koreksi `R01 → R10` diterapkan pada `Assets/Scripts/Editor/Seeds/activities_v1.sql` (`UR-02`), `Assets/Scripts/Editor/Seeds/survey_events_placeholders_v1.sql` (node `11010`), `Assets/Scripts/Core/Simulation/ActivityDefinition.cs` (`UR-02`), serta `tbl_activities` dan `tbl_dialogue_nodes` di `game_database.db`.
- Audit `grep` untuk responden `R01` (tidak termasuk substring kode aktivitas `UR01`, `.meta`, biner, dan dokumen spesifikasi/laporan ini): **0 kemunculan**. Catatan: bagian 9 lama laporan ini tidak diubah sesuai aturan dokumentasi; entri `11010` di bagian 9 resmi terkoreksi menjadi **R10**.

### 11.3 Sapu Bersih `Random` & Kalender Cuaca Tetap 60 Hari (P1)
Audit `UnityEngine.Random` / `Random.Range` / `Random.value` / `System.Random` / `new Random(` di seluruh `Assets/Scripts` menghasilkan **0 pemakaian tersisa**:

| Lokasi Lama | Pemakaian Lama | Pengganti Deterministik |
|---|---|---|
| `WeatherSystem.cs` | `RollDailyWeather()` (roll 60/25/15) | `GetWeatherForDay(int day)` membaca `tbl_weather_calendar` (`RollDailyWeather` ditandai `[Obsolete]`) |
| `MorningGreetingManager.cs` | Pilih NPC acak & baris sapaan acak | `SelectDeterministicNpc` (Guanxi tertinggi, seri → `npc_id` terkecil, lewati `affectionState < 0`) & `(currentDay - 1) mod jumlah_baris` dengan `ORDER BY min_affection_state DESC, greeting_id ASC` |
| `RelationshipProgressionManager.cs` | Pilih dialog kasual acak | Indeks `(currentDay + npcId) mod dt.Rows.Count` dengan `ORDER BY node_id ASC` |
| `BalancingAnalyticsWindow.cs` | `UnityEngine.Random.Range` (Editor) | Pola modulo deterministik tanpa RNG |

**Kalender Cuaca Tetap (`tbl_weather_calendar`, 60 hari — 36 Cerah / 15 Berawan / 9 HujanBadai):**
- **HujanBadai (9):** Hari `12, 19, 23, 33, 38, 44, 49, 53, 57` (Hari 1–11 bebas badai agar Minggu 1 tidak bentrok dan Yang Mei sudah dikenal sebelum Event `1003`).
- **Berawan (15):** Hari `3, 6, 9, 14, 17, 21, 26, 28, 31, 35, 40, 42, 47, 51, 55` (Hari 6 Berawan selaras dengan adegan mendung/hujan di akhir outing Kota Lama tanpa memicu badai perpustakaan `1003`).
- **Cerah (36):** Seluruh hari lainnya (termasuk Hari 15 Festival dan Hari 45 Open House).

### 11.4 Migrasi Gerbang Naskah Hari 4 & Hari 6 ke `@kunci` (P2)
Seluruh **40 baris** `condition_expr` numerik pada `day4_dua_wajah.sql`, `day6_kota_lama.sql`, dan `game_database.db` telah diganti ke referensi `@kunci` tanpa mengubah satu kata pun teks dialog (`SELECT ... WHERE condition_expr GLOB '*[<>=] [0-9]*'` = **0 baris**):

| Ekspresi Lama | Ekspresi Baru | Jumlah Baris | Lokasi ID |
|---|---|---:|---|
| `LP >= 10` | `LP >= @gate_d4_lp` | **28** (26 node + 2 opsi) | Node `12023, 12029, 12032, 12050, 12086, 12098, 12100, 12106, 12128, 12147, 12151, 12159, 12167, 12171, 12180, 12185, 13042, 13085, 13098, 13102, 13113, 13120, 13151, 13155, 13168, 13184`; Opsi `12011, 13001` |
| `LP < 10` | `LP < @gate_d4_lp` | **1** (opsi) | Opsi `12012` |
| `CE >= 15` | `CE >= @gate_d4_ce` | **5** (3 node + 2 opsi) | Node `12020, 12143, 12174`; Opsi `12007, 12008` |
| `CE < 15` | `CE < @gate_d4_ce` | **1** (opsi) | Opsi `12009` |
| `CE >= 25` | `CE >= @gate_d6_ce_high` | **2** (1 node + 1 opsi) | Node `13030`; Opsi `13018` |
| `LP >= 25` | `LP >= @lp_tier1` | **1** (node) | Node `13163` |
| `MH < 40` | `MH < @brainfog_mh_below` | **2** (node) | Node `12002, 13004` |

- **Rumus dinamis di `BalanceConfig`:** `gate_d4_lp = start_lp + 2 × delta_lang(AK-04)` (`9`), `gate_d4_ce = start_ce + delta_etiq(SO-01)` (`15`), `gate_d6_ce_high = 25` (D3).
- **Tes `Day4AndDay6NarrativeTests.cs` yang diubah membaca kunci config (bukan angka literal `10/15/25/40`):**
  1. `DialogueConditionEvaluator_StatsFlagsPromisesAndOperators`
  2. `Day4_FullTraversal_BestAndWorstPaths_MatchEffectMatrix`
  3. `Day6_FullTraversal_AcceptedNameWithPromise_Vs_RejectedNameNoPromise`

### 11.5 Event Lama yang Dinonaktifkan / Diperbaiki, Yang Mei Hari 1–3, & EV-01c (P3 & P4)
- **Event dinonaktifkan (`is_enabled = 0`, baris tidak dihapus):**
  - `101` (Pertemuan Pertama Yang Mei H1 Pagi) — bentrok dengan pertemuan pertama naskah Hari 4.
  - `102` (Memesan Makanan di Kantin H2 Siang, `min_lang 25`) — mustahil dicapai Hari 2; diganti `UR-02` + `1301` + `1123`.
  - `105` (Ajakan Akhir Pekan Yang Mei H5 Siang) — diganti Event `1126` (EV-02g Ajakan Edelweiss, node `14560–14563`, opsi `14601–14604`).
  - `1101` (Pengingat Izin Tinggal H2–7) — dinonaktifkan karena Event `1110` (EV-01a) sudah aktif pada Fase 7d (selaras dengan `08` bagian *"Hubungan dengan `07_EVENT.md`"*).
- **Event diperbaiki:**
  - `4` (Peringatan Dini Edelweiss): `npc_id` `101 → 104`, prioritas `80 → 78`, `on_complete_action = 'SET_FLAG:edelweiss_warning_given=1'`.
  - `1002` (Baozi Hangat & Debugging Lab): flag yatim `intro_haoran_done` diganti `condition_expr = 'KNOWN:102'`.
- **Audit `independence_flag`:** Hanya ditulis pada opsi legacy `1012` (milik event nonaktif `101`) dan `VerticalSliceDatabaseSeeder.cs`; **tidak dibaca** di kode runtime maupun kolom kondisi database mana pun.
- **Yang Mei (`103`) belum dikenal Hari 1–3:** `tbl_npc_relations` baseline & `SimState.CreateNewGame` menyetel `affection_state = -1, guanxi_score = 10`, dilewati oleh aktivitas sosial/decay/pendamping/sapaan pagi/event, round-trip utuh di `tbl_save_npc_relations`, dan baru diaktifkan menjadi `0` oleh `PREP_D4` pada Hari 4.
- **EV-01c (`1112`) & penghentian tenggat lama:** Event `1112` (node `14100–14103`, `DAY > @admin_deadline_day && !FLAG:ur01_admin_done`) mengeksekusi `ADD_GX:101:@admin_late_gx_penalty; ADD_STAT:MH:@admin_late_mh_penalty; SET_FLAG:residence_late=1; FORCE_ACTIVITY_NEXT_BLOCK:UR-01:companion=101`. Method tenggat lama `GameManager.EvaluateLegacyUr01Deadline` ditandai `[Obsolete]` dan tidak lagi dipanggil. Kunci `admin_reminder_every_days` tetap disimpan di `tbl_balance_config` untuk kompatibilitas namun tidak lagi dipakai oleh logika aktif.

### 11.6 Hasil Verifikasi Tes EditMode Unity & Balancing 60 Hari (Langkah 8.6)
Eksekusi langsung via Unity Pipeline (`unity recompile --format json` → **`0` error, `0` warning**; `unity command run_tests --mode editor` → **`139 / 139 PASSED`, `0` Failed, `0` Skipped**, durasi `12,41` detik):

| Test Fixture | Hasil | Keterangan |
|---|---:|---|
| `PriorityFixes08Tests` | **15 / 15 PASSED** | Seluruh tes bernama 8.0–8.5 (`Evaluator_ConfigRef_BvaAndMissingKeyFailsWithWarning`, `P5_NoRespondentR01ReferencesInDbOrCatalog`, `Determinism_SameArchetypeTwice_IdenticalTelemetry`, `WeatherCalendar_ProportionAndCoverage`, `MorningGreeting_TieBreak`, `Gate_D4_LP_FollowsFormula`, `Gate_D4_LP_Boundary`, `YangMei_UnknownBeforeDay4`, `Event101And105And102_Disabled`, `EV02G_SetsOutingFlag`, `EV02G_RouterByDitunda`, `Admin_AllArchetypesDoneByDay8`, `Admin_PenaltyExactlyOnce`, `Admin_NoEventIfDoneOnTime`, `Admin_DeferredWhenSiangLost`) |
| `EventManagerConditionTests` | **69 / 69 PASSED** | Regresi kondisi event lama |
| `EventEngineAndDeterminismTests` | **10 / 10 PASSED** | Engine event 7a–7c, T5, T7 |
| `EventScheduleTests` | **7 / 7 PASSED** | T1–T4, T6 (0 orphan flag), T8, & integritas seed 7d |
| `Day4AndDay6NarrativeTests` | **6 / 6 PASSED** | Graf, traversal (berbasis kunci config), & migrasi idempoten Hari 4/6 |
| `BalancingTargetVerificationTests` | **2 / 2 PASSED** | 7 invarian survei + 2 invarian gerbang dinamis + target 60 hari 4 arketipe |
| `SurveyActivitySimulationTests` | **10 / 10 PASSED** | Aturan aktivitas, gerbang bahasa, status efek, janji Q11, migrasi DB |
| `DatabaseRefreshTests` | **3 / 3 PASSED** | Refresh template & reset New Game |
| `RuntimeResourcesTests` | **17 / 17 PASSED** | Aset latar & sprite karakter |

**Perubahan Angka Balancing 60 Hari (hanya parameter yang diizinkan di `05_BALANCING_DAN_VERIFIKASI.md`; 0 invarian diubah):**

| Kunci / Parameter | Lama | Baru | Alasan | Hasil Simulasi |
|---|---:|---:|---|---|
| `pass_theory` (`tbl_balance_config`) | `57` | `54` | Penerapan EV-01c (P4) secara sah memakai 1 slot Siang Hari 8 (`UR-01` + `MH -10`) pada `PureAcademic` sehingga AT Hari 30 bergeser `62 → 59`; menurunkan `pass_theory` ke `54` menjaga `PureAcademic` lulus jelas (`59 ≥ 54+5`) sekaligus `Balanced` tetap lulus tipis (`68 − 54 = 14 ≤ 15`). | Keempat arketipe memenuhi seluruh target 60 hari |

**Ringkasan Simulasi 60 Hari (`Analytics/balancing_60d_summary.txt`):**
- **`Balanced`:** Burnout `0`, BrainFog `1d` (win `1d`), Sakit `0`, UTS **LULUS** (`AT 68/54, AP 68/54`), H60 LP `42` (HSK 1–2), AvgGX `100.0`, LN≥75 `0`, MaxRumor `0`, UR-01≤H7 `True`, Softlock `0`.
- **`PureAcademic`:** Burnout `44` (MH `24`, PH `20`), BrainFog `50d`, Sakit `39`, UTS **LULUS** (`AT 59/54, AP 81/54`), H60 LP `54` (HSK 3–4), AvgGX `0.0`, LN≥75 `4`, MaxRumor `3`, UR-01≤H7 `False` (tuntas Hari 8 via EV-01c), Softlock `0`.
- **`PureSocial`:** Burnout `38` (MH `0`, PH `38`), BrainFog `4d`, Sakit `46`, UTS **GAGAL** (`AT 14/54, AP 35/54`), H60 LP `35` (HSK 1–2), AvgGX `95.5`, LN≥75 `0`, MaxRumor `0`, UR-01≤H7 `True`, Softlock `0`.
- **`Penyendiri`:** Burnout `1` (MH `1`, PH `0`), BrainFog `19d`, Sakit `0`, UTS **LULUS** (`AT 54/54, AP 55/54`), H60 LP `38` (HSK 1–2), AvgGX `0.0`, LN≥75 `4`, MaxRumor `3`, UR-01≤H7 `False` (tuntas Hari 8 via EV-01c), Softlock `0`.

---

## 12. Fase 7: Sistem Event Terkondisi (7a–7f)

### 12.1 Arsitektur Engine, Determinisme, & Eksekutor Event (`7a`–`7f`)
- **Skema & Save/Load Persisten (`7a`):** Penambahan 12 kolom deklaratif (`trigger_point`, `trigger_param`, `repeat_mode`, `cooldown_days`, `toast_text`, `chain_after`, `blocked_by_status`, `is_npc_initiative`, `condition_expr`, `on_start_action`, `on_complete_action`, `is_enabled`) pada `tbl_events` & `tbl_game_events`, tabel `tbl_event_log` / `tbl_save_event_log`, `tbl_weather_calendar` (60 hari tetap: 36 Cerah / 15 Berawan / 9 HujanBadai), serta 10 kunci config di `tbl_balance_config` (`gate_d4_lp`, `gate_d4_ce`, `gate_d4_ce_high`, `gate_d6_ce_high`, `gate_hanzi_read`, `gate_ev01d_read`, `card_late_gx_penalty`, `card_due_offset_days`, `event_max_per_trigger`, `ev_status_cooldown_days`).
- **Evaluator & Parser Deklaratif Murni C# (`7b`–`7e`):**
  - `SimConditionEvaluator` (`Assets/Scripts/Core/Simulation/SimConditionEvaluator.cs`) menyatukan evaluasi runtime (`DialogueConditionEvaluator`) dan simulator tanpa kode duplikat, mendukung `@kunci`, `FLAG:`, `PROMISE:`, `STATUS:`, `DONE:`, `BLOCK:`, `KNOWN:`, `BURNOUT`, `AFF:<npcId>`, `EVTVAR:<eventId>:<mod>`, serta `GX:`, `LN:`, `DS:`, `LP/CE/MH/PH/AT/AP/AL/DAY`.
  - `EventActionParser` & `EventActionRunner` mendukung kondisi per aksi `IF:<condExpr> => <aksi>`, `INIT_NPC:<npcId>:<gx>`, `DEFER_DIALOGUE_NEXT_BLOCK:<nodeId>`, `CONSUME_SLOT_ON_COMPLETE`, `FORCE_ACTIVITY_NEXT_BLOCK:<kode>:npc=<id>:cancel=<node>`, `OPEN_WECHAT_COMPOSER`, `CREATE_PROMISE`, `ADD_SNACK`, `RESET_DS`, dan sinkronisasi kadaluwarsa badge `HUD_STATUS:UTS:off` saat `DAY > @cal_uts_end`.
  - `EtiquetteRules.GetDeclineGuanxiDelta` memetakan kode Q10/Q11 `GROUP_ARGUE_PUBLIC` → `WeChatGroupArguePenalty` (`-round(10 × wechat_group_argue_pct)` = `-4`).
- **Determinisme (`7c`):** Pengacakan pada `WeatherSystem`, `MorningGreetingManager`, `RelationshipProgressionManager`, dan `BalancingAnalyticsWindow` diganti pola deterministik (`tbl_weather_calendar` / indeks modulo). Audit `Random.` di luar `Assets/Scripts/Editor`: **0 temuan**.
- **Pola Relasi NPC Belum Dikenal (`7d`–`7e`, mengacu `08_PERBAIKAN_PRIORITAS.md` P3.2 & K8):** Yang Mei (`103`, aktif Hari 4 via `PREP_D4`) dan Li Haoran (`102`, aktif Hari 8 pasca `AK-01` via Event `1130` dengan `INIT_NPC:102:10; SET_FLAG:npc_known_102=1`) sama-sama dimulai pada `affection_state = -1`, dikecualikan dari `PhoneUIController.LoadContacts()`, `SocialStatusWindowUI.OpenWindow()`, decay, pendamping, dan sapaan pagi hingga event debut masing-masing selesai.
- **Integrasi Simulator (`7f`):** `SimEventRunner` (`Assets/Scripts/Core/Simulation/SimEventRunner.cs`) & `SimEventDatasetLoader` (`Assets/Scripts/Database/SimEventDatasetLoader.cs`) terhubung ke `HeadlessSimulationRunner.Run60Days(...)` pada keempat titik cek (`BLOCK_START`, `AFTER_ACTIVITY`, `STATUS_ONSET`, `END_OF_DAY`) dengan kebijakan pilihan per arketipe dan eksekusi `forcedActivityCode` / `deferredDialogueNodeId` / `CONSUME_SLOT_ON_COMPLETE`.

### 12.2 Katalog Event Aktif & Pita Prioritas (44 Aktif, 4 Nonaktif)

| Pita Prioritas | Event ID & Judul | Trigger Point & Param | Repeat Mode | Ringkasan `condition_expr` |
|---|---|---|---|---|
| **P100** (Darurat Burnout) | `2` Kelelahan Fisik Ekstrem · `3` Krisis Burnout Mental | `STATUS_ONSET` (`Burnout`) | `FIRST_FULL_THEN_TOAST` | `PH <= 0` (`2`) · `MH <= 0` (`3`) |
| **P90–96** (Wajib, Kedatangan, Rumor) | `1120` EV-02a Pembuka · `1001` UTS · `1110` EV-01a · `1112` EV-01c · `1114` EV-01d Terlambat · `1111` EV-01b Loket · `1` Rumor · `107` Review Mingguan | `BLOCK_START` / `AFTER_ACTIVITY` (`UR-01` pada `1111`) | `ONCE` / `ONCE_PER_DAY` (`1111`) / `ONCE_PER_ONSET` (`1`) | `DAY > @admin_deadline_day && !FLAG:ur01_admin_done` (`1112`) · `FLAG:ur01_admin_done && !FLAG:card_collected && FLAG:card_overdue` (`1114`) |
| **P80–88** (Cerita Utama, Debut, Pengambilan Kartu) | `104` Hari 4: Dua Wajah · `106` Hari 6: Kota Lama · `1130` Debut Li Haoran · `103` Lab & Uji Mianzi · `1113` EV-01d Ambil Kartu | `BLOCK_START` / `AFTER_ACTIVITY` (`AK-01` pada `1130`, `UR-06` pada `1113`) | `ONCE` | `FLAG:d6_outing_accepted \|\| FLAG:weekend_outing_accepted` (`106`) · `FLAG:ur01_admin_done && !FLAG:card_collected` (`1113`) |
| **P70–78** (Onset Status & Gagal Bahasa UR) | `4` Peringatan Edelweiss · `1203` Sakit · `1201` Homesick · `1202` Menarik Diri · `1303` Gagal Klinik · `1301` Salah Menu (R10) · `1302` Kuaidi Tertahan | `BLOCK_START` (`4`) / `STATUS_ONSET` (`1201–1203`) / `AFTER_ACTIVITY` (`UR-02/03/04:FAIL`) | `ONCE` (`4`) / `FIRST_FULL_THEN_TOAST` | `STATUS:Sick` (`1203`) · `DAY != 5 && STATUS:Homesick` (`1201`) · `STATUS:Withdrawn` (`1202`) |
| **P60–66** (Vignette Adaptation, Kalender, Cuaca) | `1123` EV-02d · `1420` Minggu UTS · `1421` Musim Dingin · `1422` Minggu UAS · `6` Festival · `7` Open House · `1121–1122, 1124–1127` EV-02b/c/e/f/g/h · `1003` Badai Perpus · `1050` Ingatan Haoran | `BLOCK_START` / `AFTER_ACTIVITY` (`SO-01,UR-02` pada `1123`) / `END_OF_DAY` (`1125–1127`) | `ONCE` | `DAY == @cal_uts_start` (`1420`) · `DAY == @cal_winter_start` (`1421`) · `DAY == @cal_uas_start` (`1422`) |
| **P50–55** (Sosial Lanjutan & Q11 Tongxin) | `1401` Koreksi Dosen Grup Kelas · `1002` Baozi & Debugging · `1410` Ajakan Edelweiss · `1411` Ajakan Yang Mei · `1412` Ajakan Haoran | `BLOCK_START` | `ONCE` (`1401, 1002`) / `ONCE_PER_DAY` (`cooldown 7` pd `1410–1412`) | `DONE:1130` (`1401`) · `KNOWN:102` (`1002`) · `GX:104 >= @companion_min_guanxi` (`1410`) · `GX:103 >= @companion_min_guanxi` (`1411`) · `GX:102 >= @companion_min_guanxi` (`1412`) |
| **P40–45** (Opsional NPC) | `9` Tawaran Riset Xiang Bai · `8` Belajar Bersama Haoran · `10` Glitch Seni Yang Mei | `BLOCK_START` | `ONCE` | Berbasis kolom stat/guanxi |

**4 Event Dinonaktifkan (`is_enabled = 0`):**
1. **`101` Pertemuan Pertama Yang Mei (Hari 1 Pagi):** Bentrok dengan naskah kanonik Hari 4 (`104` / `PREP_D4`).
2. **`102` Memesan Makanan di Kantin (Hari 2 Siang, `min_lang 25`):** Gerbang 25 mustahil dicapai Hari 2 (`LP awal = 5`), fungsinya digantikan `UR-02` + `1301` + `1123` (EV-02d).
3. **`105` Ajakan Akhir Pekan Yang Mei (Hari 5 Siang):** Digantikan `1126` (EV-02g Ajakan Edelweiss) yang memicu `d6_outing_accepted` untuk Hari 6.
4. **`1101` Pengingat Izin Tinggal (Hari 2–7 Pagi):** Digantikan `1110` (EV-01a) + task HUD + penegakan `1112` (EV-01c) pada Hari 8 (`11001–11003` tetap dibiarkan di DB).
- **Catatan Keputusan K9 (Event `103` Lab Mianzi Hari 3 Pagi):** Tetap aktif dengan `min_etiq = 20` (tidak diubah); karena `start_ce = 10`, pemain umumnya masuk jalur gagal kecuali sudah mengambil ≥2× `SO-01` sebelum Hari 3 Pagi.

**Ringkasan `condition_expr` yang Diubah / Ditambahkan:**
- `1112`: `DAY > @admin_deadline_day && !FLAG:ur01_admin_done` (ganti angka mati `> 7`).
- `1113` & `1114`: `FLAG:ur01_admin_done && !FLAG:card_collected` dan `+ && FLAG:card_overdue` (untuk `UR-06`).
- `1002`: `intro_haoran_done` (flag yatim) → `KNOWN:102`.
- `2` & `3`: `PH <= 0` dan `MH <= 0` (`max_ph`/`max_mh` dibuka ke `100` agar hanya memicu Burnout).
- `1201–1203`: `DAY != 5 && STATUS:Homesick`, `STATUS:Withdrawn`, `STATUS:Sick` (mencegah pemicuan palsu di batas `@sick_ph_below`).
- `1401, 1410–1412, 1420–1422`: `DONE:1130`, `GX:<npc> >= @companion_min_guanxi`, dan `DAY == @cal_uts_start / @cal_winter_start / @cal_uas_start`.

### 12.3 Catatan Budaya & Penyederhanaan Desain (`07_EVENT.md` Lampiran C)
- **Pemadatan Periode Adaptasi (`EV-02`):** Narasi "bulan-bulan awal" dari responden survei dipadatkan menjadi 7 hari pertama kalender 60 hari; pengali `1,47` (`cal_arrival_pct = 0,46875`) berfungsi sebagai bobot relatif konsisten bersama UTS (`1,31`), UAS (`1,69`), dan musim dingin (`1,22`).
- **Musim Dingin Awal November (`1421`):** Hari ke-50 kalender gim bertepatan dengan 2 November di Canghai (ketika pemanas kota biasanya menyala pertengahan November), sehingga naskah menggambarkannya sebagai peralihan cuaca dingin awal sebelum ekstrem.
- **Tabu Grup Kelas Q10 (`1401` / `GROUP_ARGUE_PUBLIC`):** Meski `62,5%` responden tidak memilih membantah dosen di grup sebagai tabu, `37,5%` (`wechat_group_argue_pct = 0,375`, >⅓ responden) mencatatnya sebagai tabu sehingga penalti Guanxi `-4` tetap diterapkan dan didokumentasikan.

### 12.4 Hasil Verifikasi Lengkap (T1–T10 & 42 Kasus Naskah 7e)
Setelah seluruh perubahan final, `unity recompile --format json` lulus (**`0` error, `0` warning**) dan **seluruh 11 test fixture EditMode (`146 / 146 PASSED`, `0 Failed`, `0 Skipped`)** terverifikasi:

| Test Fixture | Hasil | Ringkasan Cakupan (T1–T10 & BVA Naskah) |
|---|---:|---|
| `Fase7eScriptBvaTests` | **4 / 4 PASSED** | **42 kasus BVA naskah 7e**: `ev1130` (10), `ev120x` (10), `ev130x` (10), `ev14xx` (12) + tooltip badge kalender & Haoran belum dikenal H1–7 |
| `Fase7fT10BvaTests` | **2 / 2 PASSED** | **T10 (25 kasus Black-Box)**: `EV-01` (15) & `EV-02` (10), seluruh ambang dibaca dari `BalanceConfig` |
| `EventScheduleTests` | **8 / 8 PASSED** | **T1** (jadwal minggu 1 ≤ cap 2), **T2** (1120/1110/1001/104 & 1112 iff telat), **T3** (UR-01 tuntas ≤ H8), **T4** (`HeadlessSimulationRunner` PureAcademic 1203 FULL 1× lalu TOAST), **T5** (`eventLog` 60h identik), **T6** (0 orphan flag), **T8** (`gate_d4_lp`), & integritas tautan `14000–15549` |
| `EventEngineAndDeterminismTests` | **10 / 10 PASSED** | **T5** determinisme cuaca/sapaan/kasual/harian, **T7** referensial node/chain/prereq/`@kunci`, skema 7a–7b |
| `BalancingTargetVerificationTests` | **2 / 2 PASSED** | **T9** + 7 invarian survei + 2 invarian gerbang + simulasi 60 hari 4 arketipe dengan `SimEventRunner` aktif |
| `PriorityFixes08Tests` | **15 / 15 PASSED** | **T9** perbaikan prioritas P1–P5 |
| `EventManagerConditionTests` | **69 / 69 PASSED** | **T9** regresi evaluator kondisi |
| `Day4AndDay6NarrativeTests` | **6 / 6 PASSED** | Regresi graf & traversal Hari 4 / Hari 6 |
| `SurveyActivitySimulationTests` | **10 / 10 PASSED** | Regresi aturan aktivitas, status, kalender, janji, migrasi DB (diperbarui untuk status debut Haoran H8) |
| `DatabaseRefreshTests` | **3 / 3 PASSED** | Refresh template DB & reset New Game |
| `RuntimeResourcesTests` | **17 / 17 PASSED** | Latar & sprite karakter `Resources` |

### 12.5 Perubahan Angka Balancing & Hasil Simulasi 60 Hari Pasca-Event (`05` + `07` Bagian 8)
Ketika seluruh event diaktifkan dalam simulator 60 hari, hadiah stat placeholder v1 pada opsi event lama `6–10` (`+15` s.d. `+20` AT/AP, `+25` MH, `+5` LP per event) menyebabkan lonjakan tak terkalibrasi (`Balanced` AT UTS `99` vs `Penyendiri` `59`, dan `Penyendiri` BrainFog turun ke `13d`). Dilakukan penyetelan ulang parameter yang diizinkan di `05_BALANCING_DAN_VERIFIKASI.md` serta penskalaan hadiah placeholder event `6–10`/`1002–1003` ke skala 60 hari tanpa mengubah satu pun invarian:

| Kunci / Parameter | Lama | Baru | Alasan & Dampak |
|---|---:|---:|---|
| `SO-04.delta_theory / delta_practice` (`tbl_activities`) | `4 / 4` | `1 / 2` | Menjaga fungsi utama belajar bersama (reduksi loneliness Q12) tanpa membuat `Balanced` melampaui batas tipis UTS `+15`. |
| `AK-05.delta_theory / delta_practice` (`tbl_activities`) | `0 / 8` | `3 / 6` | Mengimbangi hilangnya aksi riset `PureAcademic` saat Burnout/BrainFog agar UTS AT tetap lulus jelas (`≥ ambang + 5`). |
| `late_recover_mh` (`tbl_balance_config`) | `4` | `1` | Mendekatkan pemulihan begadang ke desain `05` sehingga `Penyendiri` mencapai `BrainFog = 19d` (`≥ 18d`) tanpa mengganggu `Balanced` (`2d`). |
| `pass_practice` (`tbl_balance_config`) | `54` | `52` | Menjaga `Penyendiri` lulus AP UTS (`55 ≥ 52`) sembari mempertahankan `PureSocial` gagal UTS (`40 < 52`). |
| Hadiah opsi placeholder `3041–3081, 7501–7511` (`balancing_60d_events_v1.sql`) | `+15..20 AT/AP, +25 MH, +5 LP` | `+1..4 AT/AP, +2..6 MH, 0..1 LP` | Menyelaraskan hadiah event lama era 28-hari ke skala Fase 6 60-hari. |

**Ringkasan Simulasi 60 Hari Final (`Analytics/balancing_60d_summary.txt`, `Analytics/telemetry_survey_{balanced,pureacademic,puresocial,penyendiri}.csv`):**
- **`Balanced`:** Burnout `0`, BrainFog `2d` (win `2d`), Sakit `0`, UTS **LULUS** (`AT 68/54, AP 64/52`), H60 LP `44` (HSK 1–2), AvgGX `100.0`, LN≥75 `0`, MaxRumor `0`, UR-01≤H7 `True`, Softlock `0`.
- **`PureAcademic`:** Burnout `40` (MH `27`, PH `16`), BrainFog `50d` (win `14d`), Sakit `31`, UTS **LULUS** (`AT 70/54, AP 71/52`), H60 LP `50` (HSK 3–4), AvgGX `0.0`, LN≥75 `4`, MaxRumor `3`, UR-01≤H7 `False` (tuntas via EV-01c), Softlock `0`.
- **`PureSocial`:** Burnout `30` (MH `0`, PH `30`), BrainFog `4d`, Sakit `49`, UTS **GAGAL** (`AT 17/54, AP 40/52`), H60 LP `37` (HSK 1–2), AvgGX `87.8`, LN≥75 `0`, MaxRumor `0`, UR-01≤H7 `True`, Softlock `0`.
- **`Penyendiri`:** Burnout `1` (MH `1`, PH `0`), BrainFog `19d` (win `11d`), Sakit `0`, UTS **LULUS** (`AT 56/54, AP 55/52`), H60 LP `40` (HSK 1–2), AvgGX `0.0`, LN≥75 `4`, MaxRumor `3`, UR-01≤H7 `False` (tuntas via EV-01c), Softlock `0`.

### 12.6 Daftar `[TODO-NARASI]` Tersisa di Database
Terdapat **4 node placeholder legacy** yang masih memuat tag `[TODO-NARASI]` (seluruhnya pada jalur lama yang tidak dipanggil di alur aktif Fase 7d–7f):
- Node `11001` (`Edelweiss` — pengingat legacy milik Event `1101` yang dinonaktifkan).
- Node `11002` (`Xiang Bai` — teguran legacy milik Event `1101` yang dinonaktifkan).
- Node `11003` (`Sistem` — fallback kegagalan UR-01 lama; digantikan Event `1111` EV-01b).
- Node `11020` (`Xiang Bai (Tongxin)` — fallback placeholder konfirmasi Tongxin lama; digantikan naskah penuh EV-02e `14570–14589` & `1401` `15300–15335`).

---

## 13. Fase 7g: Kalender Libur Nasional & 调休 (`tbl_calendar_days`), Zhongqiu (`1430–1432`), & 调休 (`1440–1441`)

Seluruh mekanika kalender dinamis, seed naskah `ev143x_zhongqiu.md` (`1430–1432`), `ev144x_tiaoxiu.md` (`1440–1441`), serta simulasi ulang balancing 60 hari untuk **40 hari kerja** telah diimplementasikan dan diverifikasi penuh.

### 13.1 Implementasi `tbl_calendar_days` & Kalender Dinamis (`40` Hari Kerja)
- **Skema & Seed Kalender:** Tabel baru `tbl_calendar_days (day_number PRIMARY KEY, real_date, weekday_index, is_workday, day_kind, label)` ditambahkan pada `SaveSchemaTables` (`Assets/Scripts/Database/DatabaseManager.cs`) dan diisi lewat `Assets/Scripts/Editor/Seeds/calendar_days_v1.sql` untuk Hari `1–60` (`2026-09-14` s.d. `2026-11-12`):
  - **Libur Nasional (`is_workday = 0`, `day_kind = 'Holiday'`):** Hari `12` (*Zhongqiu*, Jum 25 Sep) dan Hari `18–24` (*Guoqing*, Kam 1 Okt – Rab 7 Okt; berimpit dengan akhir pekan).
  - **Masuk Pengganti 调休 (`is_workday = 1`, `day_kind = 'MakeupWorkday'`):** Hari `7` (Min 20 Sep) dan Hari `27` (Sab 10 Okt). Total hari kerja bersih menjadi **40 hari** (sebelumnya 44 hari).
  - **Event `107`:** `day_type` diperbarui dari `'Weekend'` menjadi `'Any'` pada `tbl_events` agar tetap berjalan di Hari `7` yang kini menjadi hari kerja.
- **Helper Murni C# & Sinkronisasi Runtime:** `Assets/Scripts/Core/Simulation/CalendarDays.cs` menggantikan rumus `(day - 1) % 7 < 5` pada `SimState.IsWorkday`, `GameManager.IsWorkday()`, serta `ActivityRules.ComputeCardDueDay` dan `ActivityRules.ComputeCardOverdueDay`. `SimEventDatasetLoader.SyncCalendarDaysFromDefault()` / `SyncCalendarDaysFromSqliteFile()` menyinkronkan data `tbl_calendar_days` saat startup dan saat `ActivityCatalog` dimuat ulang.
- **Jendela `UR-06` (`ComputeCardDueDay` / `ComputeCardOverdueDay`):** Tanggal ambil kartu izin tinggal otomatis melompati akhir pekan dan hari libur nasional (`ComputeCardDueDay(5, 14) = 25`, `ComputeCardOverdueDay(25) = 31`), serta `ActivityRules.Check` mengizinkan `UR-06` diambil pada Siang hari kerja ketika kartu siap meskipun bertepatan hari lab Selasa/Kamis.

### 13.2 Perluasan Evaluator, Aksi, & Aturan Aktivitas
- **Konfigurasi Non-Survei Baru (`balance_config_v1.sql` & `BalanceConfig.cs`):**
  - `late_class_gain_mult = 0.5` (`is_survey_derived = 0`): pengali gain AT kuliah terlambat pada Event `1440`/`1441`.
  - `late_class_gx_penalty = -3` (`is_survey_derived = 0`): penalti Guanxi ke Dosen Xiang Bai (`101`) saat terlambat masuk kelas pengganti.
- **Evaluator (`SimConditionEvaluator.cs` & `DialogueConditionEvaluator.cs`):**
  - Penambahan atom `SNACK` / `SNACK_STOCK` serta makro `TAHU_INFO_GRUP` (`LP >= @lp_tier1 || AL >= 1 || GX:104 >= @companion_min_guanxi || FLAG:tx_cek_grup`).
  - Pembaruan parser ekspresi boolean agar mendukung pengelompokan tanda kurung `(...)` bersarang (`DONE:106 && (FLAG:zq_iyakan || FLAG:zq_simpan_diam)` maupun `!(LP >= @lp_tier1)`) sambil menjaga invarian keamanan bahwa negasi terhadap kunci `@config` yang hilang tetap bernilai `false`.
- **Aksi & Aktivitas (`EventEngineModels.cs`, `ActivityRules.cs`, `SimEventRunner.cs`, `EventActionRunner.cs`):**
  - Dukungan `APPLY_ACTIVITY:AK-01:late=1` (melalui `ActivityChoice.isLateClass`), `APPLY_ACTIVITY:SO-01:party=104,103`, serta `bypassReqChecks` bagi `IZ-01` / `IZ-03` dari Event `1440`/`1441` pada hari non-Sick (hanya memberi bonus `sick_izin_ph_recover` bila status `Sick` aktif).
  - Penyelarasan `SO-01` `guanxiTarget = 'chosen'` agar tetap menerapkan `partyNpcIds` saat diinisiasi melalui `1432` opsi `15631`.

### 13.3 Seed Event `1430–1432` & `1440–1441` (Graf `15550–15749`)
- `Assets/Scripts/Editor/Seeds/ev143x_zhongqiu_v1.sql`: Mengisi Event `1430` (Pagi Libur), `1431` (Kue Bulan — V1 Yang Mei `DONE:106` beserta alur `P1`/`P2` langsung & Tongxin serta janji `DECLINE_SOFT_PROMISE`, maupun V2 Tetangga dengan balas camilan `SNACK >= 1` / `ADD_SNACK:-1`), dan `1432` (Malam Zhongqiu — opsi `15631` `SO-01:party`, `15632` foto bulan, `15633` `PU-04` saat Homesick). Rentang `15550–15649` terverifikasi 0 broken links.
- `Assets/Scripts/Editor/Seeds/ev144x_tiaoxiu_v1.sql`: Mengisi Event `1440` (Hari 7 — Minggu pengganti) dan Event `1441` (Hari 27 — Sabtu pengganti, cabang A tahu vs cabang B terlambat; opsi `late=1`, Tongxin `IZ-01`, dan `IZ-03`). Rentang `15650–15749` terverifikasi 0 broken links.
- Keduanya didaftarkan di `DatabaseMigrationEditor.cs` dan terverifikasi idempoten 2× pada `Assets/StreamingAssets/game_database.db` (backup tersimpan di `Assets/StreamingAssets/game_database.backup_20261201_143x144x.db`).

### 13.4 Penyesuaian Simulasi 60 Hari (40 Hari Kerja) & Keputusan Desain (`T1–T3`)
- **Keputusan T1–T3 (`ev144x_tiaoxiu.md` Lampiran F):**
  - `T1`: `cal_uts_start = 24` dipertahankan.
  - `T2`: Hari `18–24` bebas kuliah wajib (`is_workday = 0`) tanpa event cerita baru tambahan.
  - `T3`: Hari libur nasional dianggap hari non-kerja/akhir pekan bagi ketersediaan aktivitas (`SO-07`, `AK-05`, `PU-03`).
- **Kebijakan Simulator & Janji (`SimEventRunner.cs` & `HeadlessSimulationRunner.cs`):**
  - Seluruh angka konstanta survei (`BalanceConfig` & `tbl_activities`, termasuk `pass_theory = 54` dan `pass_practice = 52`) **tidak diubah** dan seluruh **7+1 invarian metodologi** tetap utuh.
  - Penyesuaian dilakukan pada kebijakan agen arketipe di `HeadlessSimulationRunner.cs` & `SimEventRunner.cs` agar realistis terhadap 6 hari libur nasional tengah semester (`12`, `18–24`): (1) `PickSocialTarget` memprioritaskan peer dengan janji aktif (`status == 0`, mis. `1431 P2-A` ke Yang Mei pada Hari `13–14`); (2) pada hari libur nasional hari kerja (`!IsWorkday && DayOfWeekIndex < 5`), `Balanced` memilih pemulihan `PU-03`/`PU-01` alih-alih mengulang `AK-04`, `PureSocial` memilih outing `SO-07` (`0 LP`) & menolak halus+janji saat ajakan `1410` berbenturan jadwal praktikum Selasa/Kamis, sedangkan `Penyendiri` memanfaatkan hari libur nasional dengan riset/belajar mandiri (`AK-05`/`AK-03`) sepanjang PH/MH aman agar jam persiapan UTS & durasi BrainFog tetap proporsional.

**Hasil Simulasi 60 Hari Final (`Analytics/balancing_60d_summary.txt`, 40 hari kerja):**
- **`Balanced`:** Burnout `0` (`MH:0, PH:0`), BrainFog `1d` (`win:1d`), Sakit `0`, UTS **LULUS** (`AT 60/54, AP 59/52`), H60 LP `40` (`HSK 1-2`), AT `100`, AP `100`, AvgGX `100.0`, LN≥75 `0`, MaxRumor `0`, UR-01≤H7 `True`, Softlock `0`.
- **`PureAcademic`:** Burnout `41` (`MH:23, PH:18`), BrainFog `49d` (`win:14d`), Sakit `31`, UTS **LULUS** (`AT 74/54, AP 88/52`), H60 LP `53` (`HSK 3-4`), AT `89`, AP `91`, AvgGX `0.0`, LN≥75 `4`, MaxRumor `3`, UR-01≤H7 `False`, Softlock `0`.
- **`PureSocial`:** Burnout `39` (`MH:0, PH:39`), BrainFog `4d` (`win:4d`), Sakit `49`, UTS **GAGAL** (`AT 16/54, AP 36/52`), H60 LP `36` (`HSK 1-2`), AT `0`, AP `68`, AvgGX `97.5`, LN≥75 `0`, MaxRumor `0`, UR-01≤H7 `True`, Softlock `0`.
- **`Penyendiri`:** Burnout `1` (`MH:1, PH:0`), BrainFog `18d` (`win:10d`), Sakit `0`, UTS **LULUS** (`AT 78/54, AP 83/52`), H60 LP `34` (`HSK 1-2`), AT `91`, AP `91`, AvgGX `0.0`, LN≥75 `4`, MaxRumor `3`, UR-01≤H7 `False`, Softlock `0`.

### 13.5 Hasil Verifikasi EditMode & BVA Fase 7g (`148 / 148 PASSED`)
Seluruh 12 test fixture EditMode berjalan lewat `unity recompile` (`0` errors, `0` warnings) dan `unity command run_tests --mode editor` dengan hasil **148 / 148 PASSED (`18.98s`)**, mencakup `Fase7gZhongqiuTiaoxiuBvaTests` (`2 / 2` — 11 kasus BVA `ev143x` + 11 kasus BVA `ev144x`, total 22 kasus BVA), `EventScheduleTests` (`8 / 8`, jangkauan tautan graf `14000–15749` & kalender `ComputeCardDueDay`/`Overdue`), `BalancingTargetVerificationTests` (`2 / 2`), `Fase7eScriptBvaTests` (`4 / 4`), `Fase7fT10BvaTests` (`2 / 2`), `EventEngineAndDeterminismTests` (`10 / 10`), `EventManagerConditionTests` (`69 / 69`), `PriorityFixes08Tests` (`15 / 15`), `Day4AndDay6NarrativeTests` (`6 / 6`), `SurveyActivitySimulationTests` (`10 / 10`), `DatabaseRefreshTests` (`3 / 3`), dan `RuntimeResourcesTests` (`17 / 17`). Pengecekan statik `Random.` di `Assets/Scripts` (kecuali `Editor/`) menghasilkan **0 kecocokan**.

---

## 14. Fase 7h: `ev145x_libur_nasional` (`1450–1455`), `tbl_npc_presence` (`AWAY`/`PRESENT`), Cuaca `12→11`, & `cal_uts_start = 25`

Seluruh fitur minggu Libur Hari Nasional Hari `18–24` dari `Assets/AgentDocs/Events/ev145x_libur_nasional.md` (Event `1450–1455`, node/opsi `15750–15899`), sistem kehadiran NPC (`tbl_npc_presence`), pemindahan badai Hari `12→11`, pergeseran `cal_uts_start = 25`, lencana HUD Hari Nasional, dan simulasi ulang balancing 60 hari telah selesai diterapkan.

### 14.1 Kehadiran NPC (`tbl_npc_presence` & `NpcPresence.cs`)
- **Skema & Seed:** Tabel konten `tbl_npc_presence (npc_id, day_from, day_to, state, note, PRIMARY KEY (npc_id, day_from))` ditambahkan ke `SaveSchemaTables` (`Assets/Scripts/Database/DatabaseManager.cs`) dan diisi lewat `Assets/Scripts/Editor/Seeds/npc_presence_v1.sql` (`103` Yang Mei `AWAY` Hari `18–24`; `102` Li Haoran `AWAY` Hari `18–21`; `104` Edelweiss tetap hadir). Sinkronisasi runtime/Editor berjalan via `SimEventDatasetLoader.SyncNpcPresenceFromDefault()` / `SyncNpcPresenceFromSqliteFile()` dan `Assets/Scripts/Core/Simulation/NpcPresence.cs`.
- **Evaluator & Guard Aktivitas:**
  - `SimConditionEvaluator.cs` mendukung atom `AWAY:<npcId>` dan `PRESENT:<npcId>`.
  - `ActivityRules.Check`: menolak aktivitas tatap muka (`SO-01`, `SO-03`, `SO-04`, `SO-05`, `SO-06`, `SO-07`) bila NPC target sedang `AWAY` (*"Sedang pulang kampung."*), sementara `SO-02` Tongxin tetap diizinkan. `SO-07` party mengecualikan NPC `AWAY` saat membangun daftar rekan hadir. UI `DynamicActivityMenuUI.cs` dan `PhoneOutingManager.cs` turut menampilkan/menolak target yang sedang pulang kampung.
- **Pembekuan Loneliness & Event NPC `AWAY`:**
  - `ActivityRules.AdvanceEndOfDay` dan `SocialManager.ProsesAkhirHari` / `ApplyWithdrawnExtraLoneliness` membekukan kenaikan loneliness (termasuk penalti ekstra `Withdrawn`) saat NPC `AWAY`, lalu melanjutkan normal saat kembali.
  - Guard eksplisit `!AWAY:103` ditambahkan pada `condition_expr` Event `1411`, `1003`, `10` dan `!AWAY:102` pada `1412`, `1002`, `8` (`ev14xx_sosial_kalender_v1.sql`, `event_engine_v1.sql`), sehingga event kenangan `1050` (`npc_id = 102`) tetap dapat berjalan sesuai ketentuan `0.1`.

### 14.2 Kalender, Cuaca `12→11`, `cal_uts_start = 25`, HUD Badge, & `TAHU_HARI_27`
- **Badai Hari `12 → 11`:** `weather_calendar_v1.sql` dan `WeatherSystem.cs` memindahkan badai Hari `12` ke Hari `11` (`HujanBadai`), menjaga Hari `12` tetap `Cerah` untuk Zhongqiu serta Hari `19` tetap `HujanBadai` untuk Event `1452` (proporsi tetap `36/15/9`).
- **Mulai UTS (`cal_uts_start = 25`):** Diperbarui di `balance_config_v1.sql` & `BalanceConfig.cs` agar UTS dimulai pada Kamis `8 Okt` (hari masuk pertama pasca libur), dan `1420` menyalakan `HUD_STATUS:UTS:on` pada Hari `25`.
- **HUD Libur Hari Nasional & `day_kind`:** `calendar_days_v1.sql` membedakan Hari `12` sebagai `libur_zhongqiu` sehingga `day_kind = 'libur_nasional'` eksklusif bagi Hari `18–24`; `CalendarDays.GetDayKind(day)` & `HUDController.cs` menampilkan lencana *"Libur Hari Nasional"* secara otomatis di Hari `18–24`.
- **`lib_candy_gx = 3` & `@ur02_fail_mh`:** Kunci non-survei `lib_candy_gx = 3` (`is_survey_derived = 0`) ditambahkan ke `balance_config_v1.sql` & `BalanceConfig.cs`, sedangkan `@ur02_fail_mh` diturunkan langsung dari `UR-02.fail_delta_mh` untuk opsi `1451-D`.
- **`TAHU_HARI_27`:** Router `15700` dan `on_complete_action` Event `1441` (`ev144x_tiaoxiu_v1.sql`) diperbarui menjadi `TAHU_INFO_GRUP || FLAG:tx7_izin || FLAG:lb18_baca`.

### 14.3 Seed Event `1450–1455` (`15750–15899`) & Tongxin Mode `sapa`
- `EventEngineModels.cs`, `EventActionRunner.cs`, & `SimEventRunner.cs` mendukung parameter mode `sapa` (`isIzin = false`) serta `:SET_FLAG:<flag>` pada `OPEN_WECHAT_COMPOSER` untuk opsi `1452-A` (`OPEN_WECHAT_COMPOSER:104:15811:15813:sapa:SET_FLAG:lb19_edel_ajak; APPLY_ACTIVITY:SO-02:npc=104`).
- `Assets/Scripts/Editor/Seeds/ev145x_libur_nasional_v1.sql` didaftarkan ke `DatabaseMigrationEditor.cs` dan dimigrasikan idempoten 2× pada `Assets/StreamingAssets/game_database.db` (backup: `Assets/StreamingAssets/game_database.backup_20261201_145x.db`) dengan `0` broken links (`14000–15899`).

### 14.4 Simulasi Ulang 60 Hari & Hasil Uji Akhir (`150 / 150 PASSED`)
- `HeadlessSimulationRunner.cs` (`PickSocialTarget`, `PickWeChatTarget`, `FindValidCompanion`) serta kebijakan `1450–1455` pada `SimEventRunner.cs` diperbarui agar arketipe sosial mengecualikan NPC yang `AWAY` (beralih ke Edelweiss `104`, dan Haoran setelah Hari `22`). Seluruh konstanta survei (`05`) & **7+1 invarian** tidak diubah.
- **Hasil Simulasi 60 Hari Final (`Analytics/balancing_60d_summary.txt`, 40 hari kerja):**
  - **`Balanced`:** Burnout `0` (`MH:0, PH:0`), BrainFog `1d` (`win:1d`), Sakit `0`, UTS **LULUS** (`AT 60/54, AP 61/52`), H60 LP `41`, AT `100`, AP `100`, AvgGX `100.0`, LN≥75 `0`, MaxRumor `0`, UR-01≤H7 `True`, Softlock `0`.
  - **`PureAcademic`:** Burnout `41` (`MH:23, PH:18`), BrainFog `49d` (`win:13d`), Sakit `32`, UTS **LULUS** (`AT 77/54, AP 89/52`), H60 LP `53`, AT `89`, AP `91`, AvgGX `0.0`, LN≥75 `4`, MaxRumor `3`, UR-01≤H7 `False`, Softlock `0`.
  - **`PureSocial`:** Burnout `38` (`MH:0, PH:38`), BrainFog `4d` (`win:4d`), Sakit `46`, UTS **GAGAL** (`AT 21/54, AP 36/52`), H60 LP `36`, AT `12`, AP `68`, AvgGX `100.0`, LN≥75 `0`, MaxRumor `0`, UR-01≤H7 `True`, Softlock `0`.
  - **`Penyendiri`:** Burnout `1` (`MH:0, PH:0`), BrainFog `21d` (`win:13d`), Sakit `0`, UTS **LULUS** (`AT 78/54, AP 78/52`), H60 LP `34`, AT `91`, AP `91`, AvgGX `0.0`, LN≥75 `4`, MaxRumor `3`, UR-01≤H7 `False`, Softlock `0`.
- **Verifikasi EditMode (`unity test . --mode EditMode`):** **150 / 150 PASSED (`11.75s`), 0 Failed, 0 Skipped** di seluruh 13 fixture (`Fase7hLiburNasionalBvaTests` **2/2** mencakup seluruh 26 kasus BVA `T1–T26`, `BalancingTargetVerificationTests` **2/2**, `EventEngineAndDeterminismTests` **10/10**, `PriorityFixes08Tests` **15/15**, `SurveyActivitySimulationTests` **10/10**, `EventScheduleTests` **8/8**, `Fase7gZhongqiuTiaoxiuBvaTests` **2/2**, `Fase7fT10BvaTests` **2/2**, `Fase7eScriptBvaTests` **4/4**, `EventManagerConditionTests` **69/69**, `Day4AndDay6NarrativeTests` **6/6**, `DatabaseRefreshTests` **3/3**, `RuntimeResourcesTests` **17/17**). Pengecekan statik `Random.` di luar `Editor/` = **0 kecocokan**.

---

## 15. Fase 7i: Evaluator `APP:<kode>`, Prasyarat `ev145x`, & Minor Event `ev146x`–`ev147x` (`1460–1483`)

Kebutuhan **K11–K12** dari `Assets/AgentDocs/07_EVENT.md` beserta seluruh naskah `ev146x_minor_hari01_30.md` (`1460–1466`) dan `ev147x_minor_hari31_60.md` (`1470–1483`) telah selesai diimplementasikan dan diverifikasi tanpa mengubah stat akhir survei.

### 15.1 Atom `APP:<kode>` & Verifikasi Prasyarat `ev145x`
- **Penyimpanan `UR-05` per aplikasi (sudah ada):** `PlayerStats.appsLearned` (`List<string>`, persisted CSV di `tbl_player_profile.apps_learned` & `tbl_save_metadata.apps_learned`) dan `SimState.appsLearned` (`HashSet<string>` dengan daftar kanonik `SimState.AllLocalApps`) sudah menyimpan masing-masing aplikasi secara eksplisit.
- **Evaluator `APP:<kode>`:** `SimConditionData`, `DialogueConditionContext`, `EventEvaluationContext`, dan `SimEventRuntime.BuildConditionData()` kini meneruskan `appsLearned`, sementara `SimConditionEvaluator.EvaluatePositiveAtom` mendukung atom `APP:<kode>` untuk `WECHATPAY` (`Tongxin Pay`), `ALIPAY` (`Huipay`), `TAOBAO` (`Xiaoshi`), dan `BAIDUMAP` (`Peta Dituyun`).
- **Prasyarat `ev145x` terverifikasi di DB & C#:** `tbl_npc_presence` + `AWAY:`/`PRESENT:` (`102` AWAY Hari `18–21`, `103` AWAY Hari `18–24`), badai Hari `12 → 11` (`tbl_weather_calendar` HujanBadai: `11, 19, 23, 33, 38, 44, 49, 53, 57`), serta `cal_uts_start = 25.0`.
- **Integrasi Callback `1463 → 1450/1451` (`ev145x_libur_nasional_v1.sql`):**
  - `1450` node `15762` & `15778–15779` membedakan pengingat singkat Edelweiss saat `FLAG:lb17_edel` aktif (`T29`).
  - `1451` Opsi B (`15782`) memakai kondisi `SNACK >= 1 || FLAG:lb17_bekal`, cabang teks `15788`/`15794` vs `15795`, dan aksi `IF:!FLAG:lb17_bekal => ADD_SNACK:-1` agar stok camilan tidak berkurang saat memakai bekal Hari 17 (`T27–T28`, Kasus 8 `ev146x`).

### 15.2 Perbaikan Fokus Tunggal `AK-03` (`1465-A`) & Seed Minor Event `1460–1483`
- **`APPLY_ACTIVITY:AK-03` Pagi:** `EventEngineModels.cs`, `EventActionRunner.cs`, dan `SimEventRunner.cs` mendukung parameter `:bypass=1` serta `:focus=AT|AP`, dan menghormati `def.acadChoice` saat fallback agar `1465-A` pada Hari 28 Pagi memberi tepat satu fokus (`+6 AT`, `0 AP`) serta memakan blok Pagi (`CONSUME_SLOT_ON_COMPLETE`).
- **Seed `ev146x_minor_hari01_30_v1.sql` (`1460–1466`, node/opsi `15900–15999`)** dan **`ev147x_minor_hari31_60_v1.sql` (`1470–1483`, node/opsi `16000–16209`):** Terdaftar di `DatabaseMigrationEditor.cs` dan dimigrasikan idempoten 2× pada `Assets/StreamingAssets/game_database.db` (`174` node baru, `49` opsi baru, `21` event aktif `ONCE`, `0` broken links untuk `14000–16209`; cadangan: `Assets/StreamingAssets/game_database.backup_20261201_146x147x.db`).
- **Pelimpahan Blok Padat UAS (`1482`, `1483`):** Menggunakan `time_block = 'Any'` dengan `DAY == 55 && !BLOCK:Pagi` (`1482`) dan `DAY == 59 && !BLOCK:Pagi` (`1483`) agar tetap terpicu di `Siang` secara normal dan otomatis tertunda ke `Malam` bila `Siang` dilewati `SO-07` atau penuh oleh `event_max_per_trigger = 2` (ketentuan #4 `ev147x` & `T16`).

### 15.3 Hasil Uji BVA (`T1–T18` + `15` Kasus `ev146x` + `T27–T29`) & Simulasi 60 Hari
- **Invariansi Stat & `Softlock 0` (`Analytics/balancing_60d_summary.txt`):** Penambahan `21` minor event (`1460–1466`, `1470–1483`) menghasilkan **0 perubahan stat** pada seluruh 4 arketipe dibandingkan simulasi tanpa minor event dan **Softlock = 0**:
  - **`Balanced`:** Burnout `0` (`MH:0, PH:0`), BrainFog `1d` (`win:1d`), Sakit `0`, UTS **LULUS** (`AT 60/54, AP 61/52`), H60 LP `41`, AT `100`, AP `100`, AvgGX `100.0`, LN≥75 `0`, MaxRumor `0`, UR-01≤H7 `True`, Softlock `0`.
  - **`PureAcademic`:** Burnout `41` (`MH:23, PH:18`), BrainFog `49d` (`win:13d`), Sakit `32`, UTS **LULUS** (`AT 77/54, AP 89/52`), H60 LP `53`, AT `89`, AP `91`, AvgGX `0.0`, LN≥75 `4`, MaxRumor `3`, UR-01≤H7 `False`, Softlock `0`.
  - **`PureSocial`:** Burnout `38` (`MH:0, PH:38`), BrainFog `4d` (`win:4d`), Sakit `46`, UTS **GAGAL** (`AT 21/54, AP 36/52`), H60 LP `36`, AT `12`, AP `68`, AvgGX `100.0`, LN≥75 `0`, MaxRumor `0`, UR-01≤H7 `True`, Softlock `0`.
  - **`Penyendiri`:** Burnout `1` (`MH:0, PH:0`), BrainFog `21d` (`win:13d`), Sakit `0`, UTS **LULUS** (`AT 78/54, AP 78/52`), H60 LP `34`, AT `91`, AP `91`, AvgGX `0.0`, LN≥75 `4`, MaxRumor `3`, UR-01≤H7 `False`, Softlock `0`.
- **Verifikasi EditMode (`unity test . --mode EditMode --json`):** **154 / 154 PASSED (`16.47s`), 0 Failed, 0 Skipped** di seluruh 14 fixture (`Fase7iMinorEventsBvaTests` **4/4**, `Fase7hLiburNasionalBvaTests` **2/2**, `BalancingTargetVerificationTests` **2/2**, `EventEngineAndDeterminismTests` **10/10**, `PriorityFixes08Tests` **15/15**, `SurveyActivitySimulationTests` **10/10**, `EventScheduleTests` **8/8**, `Fase7gZhongqiuTiaoxiuBvaTests` **2/2**, `Fase7fT10BvaTests` **2/2**, `Fase7eScriptBvaTests` **4/4**, `EventManagerConditionTests` **69/69**, `Day4AndDay6NarrativeTests` **6/6**, `DatabaseRefreshTests` **3/3**, `RuntimeResourcesTests` **17/17**). Pengecekan statik `Random.` di luar `Editor/` & `Debug/` = **0 kecocokan**.

---

## 16. Fase B: Perapian Drift Skema (`tbl_events`, `tbl_dialogue_options`, `tbl_game_events`)

Kolom ganda warisan fase 7a–7i dirapikan **tanpa mengubah perilaku gameplay**. Prinsipnya: runtime (`GameEvent.FromDataRow`, `DialogueOption.FromDataRow`) selalu membaca satu kolom lebih dulu dan hanya jatuh ke kolom lain bila kolom itu NULL/kosong; kolom yang dibaca dipertahankan, nilai fallback dilipat ke dalamnya dengan aturan yang sama, lalu kolom lainnya dibuang. Cadangan sebelum migrasi: `DbBackups/game_database.backup_20261201_phaseB_pre.db` (StreamingAssets) dan `DbBackups/persistent_game_database.backup_20261201_phaseB_pre.db` (DB runtime `persistentDataPath`).

### 16.1 Kolom yang Dipertahankan vs Dibuang
- **`tbl_events` (dipertahankan ← dibuang):** `event_title` ← `event_name`, `min_day` ← `day_trigger`, `max_day` ← `day_end`, `time_block` ← `time_slot` (`Morning/Afternoon/Night` → `Pagi/Siang/Malam`), `day_type` ← `is_workday` (`1` → `Workday`, lainnya `Weekend`), `min_lang` ← `required_language`, `min_etiq` ← `required_etiquette`, `req_flag_name` ← `required_flag_key`, `req_flag_val` ← `required_flag_value`, `start_node_id` ← `start_dialogue_id`. 49 → 39 kolom.
- **`tbl_dialogue_options`:** `delta_ph/mh/theory/practice/lang/etiq/guanxi/loneliness/rumor` ← `effect_*` lalu `stat_cost_*` (dinegasikan) / `stat_gain_*`; `target_npc_id` ← `stat_gain_guanxi_npc_id`; `effect_mianzi_penalty` dibuang (tidak pernah dibaca kode mana pun). 47 → 29 kolom. Fallback `set_flag_key`/`dialogue_id`/`next_dialogue_id` di luar cakupan dan tidak diubah.
- **Temuan data:** pada DB saat ini kolom yang dipertahankan **tidak pernah** NULL/kosong pada baris yang fallback-nya berisi, jadi pelipatan tidak mengubah satu nilai pun — runtime memang sudah mengabaikan kolom yang dibuang. Selisih `time_block`/`time_slot` (70/80 baris) dan `start_node_id`/`start_dialogue_id` (13 baris) adalah data mati.
- **Nilai mati yang ikut terbuang (dicatat untuk Dio):** 22 opsi menyimpan `effect_*`/`stat_*` berbeda dari `delta_*` yang dipakai runtime: `1011–1062` (Hari 1–6, `effect_*` = 0, `stat_*` = salinan lama `delta_*`), `3041–3081`, `7501`, `7502`, `7511` (`effect_*` = angka pra-balancing yang lebih besar, mis. `3051` `effect_practical 20` vs `delta_practice 4`), `4101–4102` (`effect_*` = 0). `effect_mianzi_penalty` bernilai `20` (opsi `1`) dan `15` (opsi `401`). Semua nilai tetap ada di cadangan dan riwayat git.

### 16.2 Migrasi Idempoten (`DatabaseManager.CleanupLegacySchemaColumns`)
- Dipanggil di akhir `DatabaseManager.ApplySaveSchemaTo`, sehingga berjalan di semua jalur migrasi (boot runtime `EnsureSaveSchema`, `RefreshFromTemplate`, menu `Terapkan Migrasi Skema Save/Load`, dan `ApplySurveyMigrationToDatabase` milik semua menu Fase 7a). Tabel `LegacyColumnDrops` berisi `{tabel, kolom dibuang, kolom dipertahankan, ekspresi, kondisi}`; per kolom yang masih ada: `UPDATE ... WHERE <kondisi fallback lama>` lalu `ALTER TABLE ... DROP COLUMN` (SQLite 3.46 bawaan System.Data.SQLite 1.0.119), semuanya dalam satu transaksi. Kolom yang sudah tidak ada dilewati → idempoten.
- Ikut dibersihkan: baris `tbl_save_game_events` dengan `source_table = 'tbl_game_events'`.

### 16.3 `tbl_game_events` Dipensiunkan
- Semua penulisan dihapus: `EventManager.CompleteEvent` / `ResetEvent`, `SaveManager` (snapshot langkah E dan restore langkah E), `SessionTables` (salin ulang saat New Game), blok `INSERT OR REPLACE INTO tbl_game_events` di 14 seed event, `UPDATE tbl_game_events` di `event_engine_v1.sql` (16 pernyataan) dan `calendar_days_v1.sql` (1).
- **Tabel tidak dihapus** (aturan README "Jangan menghapus file atau tabel"); isinya beku dan tidak dibaca kode mana pun. Kolom Fase 7a-nya tetap di `SaveSchemaColumns` karena `EventEngineAndDeterminismTests.Phase7a_...` masih memeriksanya. Bila Dio setuju, `DROP TABLE tbl_game_events` bisa dilakukan terpisah.

### 16.4 Berkas yang Diubah
- `Database/DatabaseManager.cs` — `LegacyColumnDrops` + `CleanupLegacySchemaColumns`; `tbl_game_events` keluar dari `SessionTables`.
- `Core/GameEvent.cs`, `Dialogue/DialogueOption.cs` — cabang fallback kolom lama dihapus; masing-masing kini membaca satu kolom (`DialogueOption.ReadInt`).
- `Core/EventManager.cs`, `Core/SaveManager.cs` — penulisan `tbl_game_events` dihapus.
- `Editor/DatabaseMigrationEditor.cs` — `ApplyTokiMemoMigration` tidak lagi menambah kolom `effect_*`; opsi hangout `601–623` kini ditulis ke `delta_*` (nilai identik dengan DB; sebelumnya menjalankan ulang menu ini justru me-reset `delta_*` opsi tersebut ke 0).
- `Editor/VerticalSliceDatabaseSeeder.cs` — kolom lama dikeluarkan dari `EnsureTableColumns` dan dari `INSERT` event `101–107` / opsi `1011–1071`.
- `Editor/Seeds/*.sql` (16 berkas) — kolom/nilai lama dikeluarkan dari `INSERT` (tata letak baris dipertahankan) dan penulisan `tbl_game_events` dihapus. `day0_prologue.sql` tidak disentuh.
- `Editor/DatabaseRefreshTests.cs` — tes baru `ApplySaveSchema_LegacyColumns_FoldedThenDropped_Idempotent` (pelipatan fallback, pembuangan kolom, pembersihan baris save, aman dijalankan 2×).
- `StreamingAssets/game_database.db` — dimigrasikan lewat `DatabaseManager.ApplySaveSchemaMigrationEditor` (hanya langkah skema, tanpa menjalankan ulang seed; lihat 16.6).

### 16.5 Verifikasi
- **Migrasi 2× berturut-turut (`unity run -executeMethod DatabaseManager.ApplySaveSchemaMigrationEditor`):** jalan 1 mencatat `Skema dirapikan: 28 kolom ganda warisan dibuang` pada DB StreamingAssets dan DB runtime; jalan 2 tanpa pembuangan dan tanpa error. `PRAGMA integrity_check` = `ok`; `tbl_events` 39 kolom, `tbl_dialogue_options` 29 kolom.
- **Kesetaraan data:** dibandingkan dengan cadangan pra-migrasi, nilai efektif seluruh 80 event dan 311 opsi (port Python dari `FromDataRow`) identik, dan seluruh tabel identik pada kolom yang tersisa (termasuk `tbl_game_events`). Uji luring tambahan: seed lama dijalankan ulang vs migrasi + seed baru (dua kali) → hasil identik di semua tabel.
- **EditMode (`unity test . --mode EditMode`):** **155 / 155 PASSED**, 0 Failed (sebelum perubahan 154 / 154; +1 tes baru). `EventScheduleTests` 8/8, `DatabaseRefreshTests` 4/4, `EventEngineAndDeterminismTests` 10/10, `Fase7iMinorEventsBvaTests` 4/4, `BalancingTargetVerificationTests` 2/2.
- **`TokimekiIntegrityValidator.RunAllValidations` (Edit Mode, batch):** 3/3 `[PASS]` + `[SUKSES] SELURUH VALIDASI INTEGRITAS TOKIMEKI LOLOS TANPA KENDALA!` (cek runtime/Save-Load round-trip hanya jalan di Play Mode, tidak dijalankan).
- **Simulasi 60 hari:** `telemetry_survey_{balanced,pureacademic,puresocial,penyendiri}.csv` dan `balancing_60d_summary.txt` yang ditulis ulang oleh `BalancingTargetVerificationTests` **identik byte-per-byte** dengan hasil sebelum perubahan (dan dengan versi di git).

### 16.6 Tidak Dikerjakan / Catatan Lanjutan
- **Opsional #4 (`tbl_dialogue_nodes.npc_id = 0`, 957 baris narator):** tidak dikerjakan. FK tidak ditegakkan (`PRAGMA foreign_keys` mati), dan mengganti ke NULL menuntut semua cek `npc_id == 0` di C# (mis. `SimEventDatasetLoader` membaca NULL sebagai 0) ikut diubah tanpa manfaat perilaku.
- **Drift seed terpisah (bukan dari Fase B):** DB di StreamingAssets belum memuat 10 nilai `bg_texture` dari `background_textures_v1.sql` (mis. node `11001`, `11002`, `11010`, `12001`, `12062`). Muncul identik bila seed lama dijalankan ulang, jadi sengaja tidak ikut diterapkan di sini agar diff DB hanya berisi perapian skema.
- `tbl_game_events` dan kolom Fase 7a-nya masih ada (16.3).

---

## 17. Audit Pra-Demo, Suite Tes Editor Penuh, & Build `.exe` Pertama

### 17.1 Audit Teks Mentah (`survey_events_placeholders_v1.sql` & `06_KEPUTUSAN_TERBUKA.md`)
- **`WeChatComposerUI.cs` (`06_KEPUTUSAN_TERBUKA.md` #10):** Tag literal `[TODO-NARASI]` pada kotak pratinjau pesan (`RefreshVisuals`) dihapus sehingga pratinjau menampilkan metadata waktu/format + draf pesan bersih saat komposer dibuka (termasuk pada `EV-02e` Hari 3 Malam, `1440` Hari 7, `SO-02`, dan `IZ-01`). Butir #1–#9 `06_KEPUTUSAN_TERBUKA.md` terverifikasi murni keputusan skema/config tanpa kebocoran teks mentah di UI.
- **`survey_events_placeholders_v1.sql` & `Assets/StreamingAssets/game_database.db`:** Seluruh tag `[TODO-NARASI]` dan istilah teknis internal pada 7 node fallback (`11001`, `11002`, `11003`, `11010`, `11011`, `11012`, `11020`) dibersihkan tanpa menghapus baris/ID. Cadangan DB dibuat di `DbBackups/game_database.backup_20261202_pre_demo.db`, lalu seluruh urutan seed `DatabaseMigrationEditor.ApplySurveyActivitiesMigrationV1` dijalankan **2× berturut-turut** (idempoten). Event `1101` tetap nonaktif (`is_enabled = 0`) dan node `11010–11012` tetap menggunakan naskah penuh `ev130x_gagal_bahasa_v1.sql`.
- **`ActivityExecutor.cs`:** Pesan toast fallback pada `TriggerFailDialogue` dibersihkan agar tidak mencetak kode internal mentah (`EVT_UR01_FAIL`, dsb.).
- **Catatan Dialog Lama (tidak diubah sesuai `README.md`):** Node warisan `10304` (Hari 3 Pagi), `10702`/`10703` (Hari 7 Siang), dan `1002–1004` tetap dibiarkan apa adanya.

### 17.2 Verifikasi Suite Tes EditMode Penuh (`156 / 156 PASSED`)
- Tes regresi baru `RuntimeResourcesTests.Database_ContainsNoTodoNarasiPlaceholderText` ditambahkan untuk memastikan `0` kemunculan `TODO-NARASI`/`PLACEHOLDER` di `tbl_dialogue_nodes`, `tbl_dialogue_options`, dan `tbl_events.toast_text`.
- Eksekusi `unity test "." --mode EditMode` lulus penuh: **156 / 156 PASSED**, **0 Failed**, **0 Skipped** (`16,10` detik) di seluruh 14 fixture:
  - `RuntimeResourcesTests`: **18/18**, `EventManagerConditionTests`: **69/69**, `PriorityFixes08Tests`: **15/15**, `EventEngineAndDeterminismTests`: **10/10**, `SurveyActivitySimulationTests`: **10/10**, `EventScheduleTests`: **8/8**, `Day4AndDay6NarrativeTests`: **6/6**, `DatabaseRefreshTests`: **4/4**, `Fase7eScriptBvaTests`: **4/4**, `Fase7iMinorEventsBvaTests`: **4/4**, `BalancingTargetVerificationTests`: **2/2**, `Fase7fT10BvaTests`: **2/2**, `Fase7gZhongqiuTiaoxiuBvaTests`: **2/2**, `Fase7hLiburNasionalBvaTests`: **2/2**.

### 17.3 Build Standalone Windows 64-bit (`.exe`) Pertama
- Perintah: `unity build "." --target StandaloneWindows64 --output "./Build/Windows/UnderTheSameSky.exe" --log-file "./Logs/build-win64.log"`.
- Status: **SUKSES** (`exit code 0`, 0 error kompilasi C#, ukuran total build `219,3 MB` / user assets `98,9 MB`).
- Artefak terverifikasi lengkap:
  - `Build/Windows/UnderTheSameSky.exe` (`667.648` byte)
  - `Build/Windows/UnderTheSameSky_Data/StreamingAssets/game_database.db` (`602.112` byte, 0 `[TODO-NARASI]`)
  - `Build/Windows/UnderTheSameSky_Data/Plugins/x86_64/SQLite.Interop.dll` (`2.005.688` byte)
  - `Build/Windows/UnderTheSameSky_Data/Managed/System.Data.SQLite.dll` (`446.136` byte)

---

## 18. Fase 7j: Pintu Arc (`ev148x_pintu_arc`: Event `1490–1495`) & Tambal Flag Event `1003`

Seluruh spesifikasi `Assets/AgentDocs/events/ev148x_pintu_arc.md` telah diimplementasikan sesuai aturan keras (hanya menulis flag, `0` perubahan angka/stat/inventori/janji, bukan syarat gate ST-*, default Lampiran E `P1–P5`).

### 18.1 Seed & Migrasi Database
- **`Assets/Scripts/Editor/Seeds/ev148x_pintu_arc_v1.sql`:**
  - Menambal Event `1003` secara idempoten: opsi `7301` menyetel `dr_ym2_headphone = 1` (`delta_guanxi` tetap `15`) dan opsi `7302` menyetel `dr_ym2_genggam = 1` (`delta_guanxi` tetap `10`), tanpa mengubah teks node `7301–7302` (`P3`).
  - Menyuntikkan 6 event Pintu Arc (`1490–1495`, `82` node pada `16210–16329`, `18` opsi flag-only, `ONCE`, prioritas `50`, `blocked_by_status = 'Burnout'`, gerbang hanya `KNOWN:<npc>` + jendela hari/blok, termasuk router `LP >= @lp_tier1` pada `1490` dan guard `DAY != 28` pada `1494`).
  - Mematuhi skema pasca-Fase B (`tbl_events` 39 kolom, `tbl_dialogue_options` 29 kolom, tanpa penulisan `tbl_game_events`).
- **`Assets/Scripts/Editor/DatabaseMigrationEditor.cs`:** Mendaftarkan `ev148x_pintu_arc_v1.sql` tepat setelah `ev147x_minor_hari31_60_v1.sql` pada `ApplySurveyActivitiesMigrationV1` dan `ApplyEventEngineMigrationPhase7a`.
- **Migrasi Idempoten 2× (`Assets/StreamingAssets/game_database.db`):** Cadangan dibuat di `DbBackups/game_database.backup_20261202_148x_pintu_arc.db`, lalu `DatabaseMigrationEditor.ApplySurveyActivitiesMigrationV1` dijalankan 2× berturut-turut (exit code `0`, `PRAGMA integrity_check = ok`).

### 18.2 Verifikasi BVA (14 Kasus), Integritas Graf, & Simulasi 60 Hari
- **`Assets/Scripts/Editor/EventScheduleTests.cs`:** Rentang integritas tautan graf diperluas dari `14000–16209` menjadi `14000–16329`.
- **`Assets/Scripts/Editor/Fase7jPintuArcBvaTests.cs`:** Menguji seluruh **14 kasus uji BVA (Lampiran D)** — jendela hari `1490–1495`, router `LP >= @lp_tier1` pada `1490`, `KNOWN:104`, koeksistensi `1492` + `1493` di `H37` (`event_max_per_trigger = 2`), pengecualian `H28` Minggu pada `1494`, non-benturan `1495` vs `1472` di `H44` Malam, penundaan `Burnout`, tambal flag `1003` (`7301`/`7302`), `0` perubahan angka & `0` entri `tbl_promises` untuk `dr_ea3_tawar` (`P4`), tidak ada syarat gate `dr_*` di event lain, serta invariansi simulasi 60 hari untuk 4 arketipe (`Softlock = 0`, `Analytics/balancing_60d_summary.txt` 0 perubahan).
- **Suite EditMode Penuh (`unity test "." --mode EditMode`):** **159 / 159 PASSED (`17,95` detik), 0 Failed, 0 Skipped** di seluruh 15 fixture (`Fase7jPintuArcBvaTests` **3/3**, `EventScheduleTests` **8/8**, `RuntimeResourcesTests` **18/18**, `BalancingTargetVerificationTests` **2/2**, `Fase7iMinorEventsBvaTests` **4/4**, dsb.).
- **`TokimekiIntegrityValidator.RunAllValidations` (batch EditMode):** `3/3 [PASS]` — `[SUKSES] SELURUH VALIDASI INTEGRITAS TOKIMEKI LOLOS TANPA KENDALA!`.

---

## 19. Fase 7k: Main Story `ST-MS1: Penugasan` (`event_id = 1500`) & HUD Tugas Proyek Bimbingan

Seluruh spesifikasi `Assets/AgentDocs/events/st_ms1_penugasan.md` telah diimplementasikan sesuai keputusan Lampiran E (`S1–S6`).

### 19.1 Seed, Penonaktifan Event `9`, & Migrasi Database
- **`Assets/Scripts/Editor/Seeds/st_ms1_penugasan_v1.sql`:**
  - Menyuntikkan Main Story `ST-MS1: Penugasan` (`event_id = 1500`, `71` node pada `16400–16477`, `2` opsi `16401–16402`, `ONCE`, prioritas `88`, `0` perubahan angka).
  - Kondisi jendela & Burnout (`T1`, `T2`, `S3`): `min_day = 9`, `max_day = 14`, `time_block = 'Pagi'`, `day_type = 'Any'`, `condition_expr = '((DAY >= 9 && DAY <= 11) && !BURNOUT) || (DAY == 13 && !BURNOUT) || DAY == 14'` — melewati libur Zhongqiu Hari `12`, menunda saat Burnout, dan memaksa jalan pada batas keras Hari `14` Pagi.
  - Penutup menyetel `ms_proyek_aktif = 1`, `ms1_aturan_bantuan = 1`, dan `HUD_STATUS:PROYEK:on`; Cabang 2B menyetel `ms1_tanya_privat = 1` + `ms1_teh = 1`; Cabang 2A menyetel `ms1_tanya_publik = 1`.
  - Menonaktifkan Event `9` (`Tawaran Riset Dosen Xiang Bai`, `is_enabled = 0`) sesuai `S2` & `T12`.
- **`Assets/Scripts/Editor/DatabaseMigrationEditor.cs`:** Mendaftarkan `st_ms1_penugasan_v1.sql` pada `ApplySurveyActivitiesMigrationV1` dan `ApplyEventEngineMigrationPhase7a`.
- **Migrasi Idempoten 2× (`Assets/StreamingAssets/game_database.db`):** Cadangan di `DbBackups/game_database.backup_20261202_st_ms1.db`; 2× migrasi exit code `0`, `PRAGMA integrity_check = ok`.

### 19.2 HUD Tugas "Proyek Bimbingan" (`T9` & `T16`)
- **`Assets/Scripts/Core/EventActionRunner.cs`:** Menambahkan konstanta `PROYEK_BIMBINGAN_LABEL` (`"Proyek Bimbingan"`), `PROYEK_BIMBINGAN_TITLE` (`"Churn Early-Warning Context Graph with Evidence-Cited AI Answers"`), serta pemetaan `HudBadgeLabels["PROYEK"]`.
- **`Assets/Scripts/UI/HUDController.cs`:** Menambahkan kartu tugas HUD dinamis `Panel_ProjectTaskCard` (`EnsureProjectTaskCard`, `UpdateProjectTaskCard`, `FormatProjectTaskDisplay`, `ConfigureProjectTaskLabel`) yang tampil otomatis saat `ms_proyek_aktif >= 1` dengan `TextWrappingModes.Normal`, `TextOverflowModes.Overflow`, dan `ContentSizeFitter` vertikal agar judul 64 karakter (Latin & CJK) tampil utuh tanpa terpotong.

### 19.3 Verifikasi BVA (`T1–T16`), Integritas Graf, & Simulasi 60 Hari
- **`Assets/Scripts/Editor/EventScheduleTests.cs`:** Rentang integritas tautan graf diperluas hingga `14000–16499`.
- **`Assets/Scripts/Editor/Fase7kStMs1PenugasanBvaTests.cs`:** Menguji seluruh **16 kasus BVA (`T1–T16`)**, `0` perubahan stat dari `ST-MS1`, `0` kemunculan Event `9`, `Softlock = 0`, serta label HUD wrap-safe.
- **Suite EditMode Penuh (`unity test "." --mode EditMode`):** **162 / 162 PASSED (`18,80` detik), 0 Failed, 0 Skipped** di seluruh 16 fixture (`Fase7kStMs1PenugasanBvaTests` **3/3**, `BalancingTargetVerificationTests` **2/2**, `EventScheduleTests` **8/8**, `RuntimeResourcesTests` **18/18**, dsb.).
- **Simulasi 60 Hari (`Analytics/balancing_60d_summary.txt`):** Seluruh target `05` lulus & `Softlock = 0` (`Balanced` UTS `LULUS AT:58/54, AP:59/52` akibat penonaktifan Event `9` sesuai `S2`; H60 `LP=41, AT=100, AP=100, AvgGX=100.0`; tiga arketipe lain identik penuh; `ST-MS1` sendiri `0` drift stat).
- **`TokimekiIntegrityValidator.RunAllValidations` (batch EditMode):** `3/3 [PASS]` — `[SUKSES] SELURUH VALIDASI INTEGRITAS TOKIMEKI LOLOS TANPA KENDALA!`.

---

## 20. Fase 7l: Main Story `ST-MS2: Presentasi Proposal` (`event_id = 1501`)

Seluruh spesifikasi `Assets/AgentDocs/events/st_ms2_presentasi_proposal.md` telah diimplementasikan sesuai keputusan Lampiran E (`S1–S8`).

### 20.1 Config Baru, Kode Respons `ARGUE_PUBLIC`, & Janji `ms2_janji_sumber`
- **`balance_config_v1.sql` & `BalanceConfig.cs`:** Menambahkan `ms2_at_min = 38` dan `ms2_ap_min = 36` (`is_survey_derived = 0`), serta alias `ARGUE_PUBLIC` sejajar dengan `GROUP_ARGUE_PUBLIC` di `GetDeclineGuanxiDelta` (Event `1401` tetap kompatibel).
- **`EventEngineModels.cs`, `PromiseManager.cs`, `EventActionRunner.cs`, `ActivityExecutor.cs`, & `SimEventRunner.cs`:**
  - Menambahkan aksi `SET_PROMISE_DEADLINE:<npcId>:<day>` agar Pilihan 2 C (`ms2_janji_sumber`) menambatkan tenggat janji NPC `101` ke Hari `17`.
  - Menambahkan hook pemenuhan janji saat `AK-03` selesai dijalankan pada `day <= 17` (`+5 GX` ke `101`, `ms2_janji_ditepati = 1`), dan pelacakan ingkar (`-10 GX`, `ms2_janji_ingkar = 1`) di `END_OF_DAY` Hari `17`.
  - Perbaikan bug `SimEventRunner.cs`: `rel.interactedToday = true` kini hanya diset bila `decl.deltaGuanxi > 0`, sehingga penalti negatif Mianzi/Q11 tidak lagi tanpa sengaja menghapus penalti isolasi `-5 MH`.
- **`HUDController.cs`:** Kartu tugas `Panel_ProjectTaskCard` kini memperbarui header dengan status hasil proposal (`Proposal: Baik` / `Cukup` / `Perlu Revisi`) pasca `ST-MS2`.

### 20.2 Seed, Migrasi, & Verifikasi (`T1–T20`)
- **`Assets/Scripts/Editor/Seeds/st_ms2_presentasi_proposal_v1.sql`:** Event `1501` (`81` node `16500–16586`, `9` opsi `16501–16532`, `ONCE`, prioritas `88`, `H16–H17` Pagi hari kerja, tetap jalan saat Burnout dengan baris keadaan, callback `ms1_tanya_*`, `ms1_teh`, `e1401_*`, cabang opsional Haoran, cabang Jam Kerja, dan penentuan hasil deklaratif `ms2_hasil_baik`/`_cukup`/`_buruk`). Terdaftar di `DatabaseMigrationEditor.cs` dan dimigrasikan 2× (cadangan `DbBackups/game_database.backup_20261202_st_ms2.db`, `PRAGMA integrity_check = ok`).
- **`Assets/Scripts/Editor/EventScheduleTests.cs`:** Rentang graf diperluas hingga `14000–16599`.
- **`Assets/Scripts/Editor/Fase7lStMs2ProposalBvaTests.cs`:** Seluruh **20 kasus BVA (`T1–T20`)** lulus penuh.
- **Suite EditMode Penuh (`unity test "." --mode EditMode`):** **165 / 165 PASSED (`20,17` detik), 0 Failed, 0 Skipped** di seluruh 17 fixture (`Fase7lStMs2ProposalBvaTests` **3/3**, `BalancingTargetVerificationTests` **2/2**, `EventScheduleTests` **8/8**, `RuntimeResourcesTests` **18/18**, dsb.).
- **`TokimekiIntegrityValidator.RunAllValidations` (batch EditMode):** `3/3 [PASS]` — `[SUKSES] SELURUH VALIDASI INTEGRITAS TOKIMEKI LOLOS TANPA KENDALA!`.

---

## 21. Fase 7m: Arc Edelweiss Beat 1 `ST-EA1: Yang Selalu Hadir` (`1510` & `fb_ST-EA1` `1515`)

Seluruh spesifikasi `Assets/AgentDocs/events/st_ea1_yang_selalu_hadir.md` telah diimplementasikan sesuai keputusan Lampiran E (`S1–S10`).

### 21.1 Config, Variabel `RUMOR`, & Penanda Arc HUD Karakter
- **`balance_config_v1.sql` & `BalanceConfig.cs`:** Menambahkan kunci non-survei `ea1_min_gx = 30` (`is_survey_derived = 0`).
- **`SimConditionEvaluator.cs`, `SimEventRunner.cs`, `DialogueConditionEvaluator.cs`, & `EventManager.cs`:** Menambahkan `globalRumorLevel` pada `SimConditionData`/`DialogueConditionContext` serta menyelesaikan variabel `RUMOR` dan `RUMOR_LEVEL` di evaluator kondisi (`RUMOR < 2`).
- **`NPCRelationCardUI.cs`:** Menambahkan `FormatArcBadge(104, ea1Done, ea1Missed)` untuk menampilkan penanda `"Arc 1/3"` (atau `"Arc: Terlewat"`) pada kartu Edelweiss.

### 21.2 Seed, Migrasi, & Verifikasi (`T1–T17`)
- **`Assets/Scripts/Editor/Seeds/st_ea1_yang_selalu_hadir_v1.sql`:**
  - Event `1510` (`ST-EA1: Yang Selalu Hadir`, `48` node `16600–16671`, `7` opsi `16601–16622`, `ONCE`, prioritas `60`, `blocked_by_status = 'Burnout'`, jendela utama `H13–H14 Siang` + cadangan `H15 Malam` & `H16 Malam && !DONE:1501`, varian suasana malam `BLOCK:Malam`, callback `dr_ea1_*`, +1/+4/+5 GX & +1 CE sesuai Lampiran B, `CONSUME_SLOT_ON_COMPLETE`).
  - Event `1515` (`fb_ST-EA1`, node `16690`, prioritas `55`, menyetel `ea1_missed = 1` tanpa `ea1_done` bila jendela habis).
- Terdaftar di `DatabaseMigrationEditor.cs` dan dimigrasikan 2× (cadangan `DbBackups/game_database.backup_20261202_st_ea1.db`, `PRAGMA integrity_check = ok`).
- **`Assets/Scripts/Editor/EventScheduleTests.cs`:** Rentang graf diperluas hingga `14000–16699`.
- **`Assets/Scripts/Editor/Fase7mStEa1EdelweissBvaTests.cs`:** Seluruh **17 kasus BVA (`T1–T17`)** lulus penuh.
- **Suite EditMode Penuh (`unity test "." --mode EditMode`):** **168 / 168 PASSED (`21,71` detik), 0 Failed, 0 Skipped** di seluruh 18 fixture (`Fase7mStEa1EdelweissBvaTests` **3/3**, `BalancingTargetVerificationTests` **2/2**, `EventScheduleTests` **8/8**, `RuntimeResourcesTests` **18/18**, dsb.).
- **`TokimekiIntegrityValidator.RunAllValidations` (batch EditMode):** `3/3 [PASS]` — `[SUKSES] SELURUH VALIDASI INTEGRITAS TOKIMEKI LOLOS TANPA KENDALA!`.

---

## 22. Fase 7n: Arc Edelweiss Beat 2 `ST-EA2: Kabar dari Rumah` (`1511` & `fb_ST-EA2` `1516`)

Seluruh spesifikasi `Assets/AgentDocs/events/st_ea2_kabar_dari_rumah.md` telah diimplementasikan sesuai keputusan Lampiran E (`S1–S12`).

### 22.1 Config, Policy Simulasi, & Penanda Arc `"2/3"`
- **`balance_config_v1.sql` & `BalanceConfig.cs`:** Menambahkan kunci non-survei `ea2_min_gx = 45` (`is_survey_derived = 0`).
- **`SimEventRunner.cs`:** Default pilihan simulasi untuk `1511` pada Pilihan 1 (`16714`) memilih `16702` (`ea2_duduk`) saat `pickOptionOverride == null`.
- **`NPCRelationCardUI.cs`:** Memperluas `FormatArcBadge` untuk menampilkan `"Arc 2/3"` saat `ea2_done` dan `"Arc 1/3 (Terlewat)"` saat `ea1_done && ea2_missed`.

### 22.2 Seed, Migrasi, & Verifikasi (`T1–T23`)
- **`Assets/Scripts/Editor/Seeds/st_ea2_kabar_dari_rumah_v1.sql`:**
  - Event `1511` (`ST-EA2: Kabar dari Rumah`, `53` node `16700–16779`, `9` opsi `16701–16723`, `ONCE`, prioritas `60`, `blocked_by_status = 'Burnout'`, jendela utama `H24 Siang` + cadangan `H25–28 Malam` dengan adaptasi stempel waktu `17.52–20.02`, baris perpustakaan UTS, dan lampu jalan `S10`, delta `-2` s.d. `+5` GX & `+1` CE, `CONSUME_SLOT_ON_COMPLETE`).
  - Event `1516` (`fb_ST-EA2`, node `16790`, prioritas `55`, hanya aktif bila `FLAG:ea1_done` — tidak ada fallback jika `ea1_missed`).
- Terdaftar di `DatabaseMigrationEditor.cs` dan dimigrasikan 2× (cadangan `DbBackups/game_database.backup_20261202_st_ea2.db`, `PRAGMA integrity_check = ok`).
- **`Assets/Scripts/Editor/EventScheduleTests.cs`:** Rentang graf diperluas hingga `14000–16799`.
- **`Assets/Scripts/Editor/Fase7nStEa2EdelweissBvaTests.cs`:** Seluruh **23 kasus BVA (`T1–T23`)** lulus penuh, termasuk verifikasi `Balanced` dan `PureSocial` mencapai `GX(104) >= 45` pada Hari `24` dan menuntaskan `ea2_done`.
- **Suite EditMode Penuh (`unity test "." --mode EditMode`):** **171 / 171 PASSED (`22,26` detik), 0 Failed, 0 Skipped** di seluruh 19 fixture (`Fase7nStEa2EdelweissBvaTests` **3/3**, `BalancingTargetVerificationTests` **2/2**, `EventScheduleTests` **8/8**, `RuntimeResourcesTests` **18/18**, dsb.).
- **`TokimekiIntegrityValidator.RunAllValidations` (batch EditMode):** `3/3 [PASS]` — `[SUKSES] SELURUH VALIDASI INTEGRITAS TOKIMEKI LOLOS TANPA KENDALA!`.

---

## 23. Fase 7o (`ST-EA3: Dijemput`), Audit Nama Fiksi Kode & DB, Sinkronisasi Migrasi, & Rebuild Windows

### 23.1 Status `ST-EA3: Dijemput` (`1512` & `fb_ST-EA3` `1517`)
- **`Assets/Scripts/Editor/Seeds/st_ea3_dijemput_v1.sql` & `balance_config_v1.sql`:** Event `1512` (`ST-EA3: Dijemput`, node `16800–16894`), fallback `1517` (`fb_ST-EA3`, node `16895`), kunci non-survei `ea3_min_gx = 60`, konsumsi 2 blok Siang + Malam (`ADVANCE_TO:EndOfDay`), serta penanda HUD `"Arc 3/3"` / `"Arc 2/3 (Sebagian)"` telah aktif dan terverifikasi lewat `Fase7oStEa3EdelweissBvaTests` (**4/4 PASSED**, mencakup seluruh 28 kasus BVA `T1–T28`).
- **`Assets/Scripts/Editor/EventScheduleTests.cs`:** Rentang cek integritas tautan graf node & opsi pada `T7` diperluas dari `14000–16799` menjadi **`14000–16899`** (`0` tautan rusak).

### 23.2 Audit & Pembersihan Nama Fiksi Kode C# + Database (`README.md`)
- **Label `UR-05` & Teks Pemain DB:** `SimState.AllLocalApps` (`{"Tongxin Pay", "Huipay", "Xiaoshi", "Peta Dituyun"}`), `ActivityDefinition.CreateDefaultV1Catalog()`, `WeChatComposerUI.cs`, `PhoneSceneBuilder.cs`, serta seluruh tabel teks pemain di `game_database.db` (`tbl_dialogue_nodes`, `tbl_dialogue_options`, `tbl_activities`, `tbl_events`, `tbl_game_events`) terverifikasi **0 pelanggaran nama nyata**.
- **Pembersihan sisa string deskriptif non-identifier:**
  - `Assets/Scripts/UI/PhoneUIController.cs`: atribut `[Header("Sub-Panel WeTalk")]` → `[Header("Sub-Panel Tongxin")]`, `[Header("...sapa WeTalk")]` → `[Header("...sapa Tongxin")]`, dan log telemetry `"WeTalk intel Edelweiss: ..."` → `"Tongxin intel Edelweiss: ..."`.
  - `Assets/Scripts/Core/EventActionRunner.cs`: deskripsi flag `"WeChat composer lolos seluruh cek etika"` → `"Komposer Tongxin lolos seluruh cek etika"`.
- **Identifier & aset internal dipertahankan sesuai `README.md`:** kelas `WeChatComposerUI`, field `screenWeTalkApp`, `Panel_WeChatComposerModal`, kode `APP:WECHATPAY`/`ALIPAY`/`TAOBAO`/`BAIDUMAP`, kunci config `wechat_*`, nama flag `d8_wechat_haoran`, tes backward-compatibility save lama (`"WeChat Pay,Alipay"`), dan path tekstur fallback internal `Textures/Backgrounds/bg_qingdao_*`.
- **Tes regresi baru (`Assets/Scripts/Editor/RuntimeResourcesTests.cs`):** Menambahkan `CodebasePlayerFacingStrings_ContainNoRealWorldBrandOrCityNames` yang secara otomatis memverifikasi `SimState.AllLocalApps`, `ActivityDefinition.CreateDefaultV1Catalog()`, dan seluruh string literal di `Assets/Scripts/UI/*.cs`.

### 23.3 Sinkronisasi Migrasi 2×, Verifikasi Penuh, & Rebuild Windows `.exe`
- **`Assets/Scripts/Editor/DatabaseMigrationEditor.cs`:** Menyinkronkan `ApplyEventEngineMigrationPhase7a()` dengan menambahkan `background_textures_v1.sql` agar identik dengan `ApplySurveyActivitiesMigrationV1()`.
- **Cadangan & Migrasi Idempoten 2×:** Cadangan dibuat di `DbBackups/game_database.backup_20261209_sync_1490_1512.db` (`692.224` byte). Menu `Game Database/Terapkan Migrasi Aktivitas Survei (v1)` dijalankan **2× berturut-turut** tanpa error pada `Assets/StreamingAssets/game_database.db` dan DB runtime `AppData\LocalLow\DefaultCompany\Under the Same Sky\game_database.db` (`PRAGMA integrity_check = ok`, 16 event target `9` nonaktif + `1003` bertambal `dr_ym2_headphone`/`dr_ym2_genggam` + `1490–1495` + `1500` + `1501` + `1510–1512` + `1515–1517`, `0` pelanggaran nama nyata).
  - *Catatan:* DB lama tak terpakai di `AppData\LocalLow\DefaultCompany\My project (1)\game_database.db` (sisa sebelum `productName` diubah ke `Under the Same Sky`) sengaja tidak dihapus sesuai aturan `README.md`.
- **Suite EditMode Penuh (`unity command run_tests -- --mode editor`):** **178 / 178 PASSED (`34,11` detik), 0 Failed, 0 Skipped** di seluruh 20 fixture (`RuntimeResourcesTests` **20/20**, `EventScheduleTests` **8/8**, `Fase7jPintuArcBvaTests` **3/3**, `Fase7kStMs1PenugasanBvaTests` **3/3**, `Fase7lStMs2ProposalBvaTests` **3/3**, `Fase7mStEa1EdelweissBvaTests` **3/3**, `Fase7nStEa2EdelweissBvaTests` **3/3**, `Fase7oStEa3EdelweissBvaTests` **4/4**, `BalancingTargetVerificationTests` **2/2**, `EventManagerConditionTests` **69/69**, dsb.).
- **Simulasi 60 Hari (`Analytics/balancing_60d_summary.txt`):** `Softlock = 0` pada keempat arketipe (`Balanced`: Burnout `0`, UTS **LULUS** `AT:58/54 AP:59/52`, H60 `LP=37 AT=100 AP=100 AvgGX=100.0`, `UR01<=H7=True`; `PureAcademic`: Burnout `41`, UTS **LULUS**, `UR01<=H7=False`; `PureSocial`: Burnout `33`, UTS **GAGAL**, `AvgGX=95.5`, `UR01<=H7=True`; `Penyendiri`: Burnout `1`, UTS **LULUS**, `UR01<=H7=False`).
- **`TokimekiIntegrityValidator.RunAllValidations`:** `[SUKSES] SELURUH VALIDASI INTEGRITAS TOKIMEKI LOLOS TANPA KENDALA!`.
- **Rebuild Windows Standalone 64-bit (`Build/Windows/UnderTheSameSky.exe`):** Status **`Succeeded`** (`0` error kompilasi). Artefak terverifikasi:
  - `Build/Windows/UnderTheSameSky.exe` (`667.648` byte)
  - `Build/Windows/UnderTheSameSky_Data/StreamingAssets/game_database.db` (`692.224` byte, MD5 `9485a3f90469709b7fc3c2bc37d5e465` — **identik byte-per-byte** dengan `Assets/StreamingAssets/game_database.db`, memuat seluruh event `1490–1512`, tambalan `1003`, dan `0` pelanggaran nama nyata)
  - `Build/Windows/UnderTheSameSky_Data/Plugins/x86_64/SQLite.Interop.dll` (`2.005.688` byte)
  - `Build/Windows/UnderTheSameSky_Data/Managed/System.Data.SQLite.dll` (`446.136` byte)

---

## 24. Audit Ketercapaian Gate EA3 (`GX >= 60` H41), Ending E1 (`G >= 2`, `GX >= 50`), & Patokan Gate Beat Arc Mendatang

### 24.1 Perluasan Simulator & Tes Diagnostik (Non-Invasif)
- **`Assets/Scripts/Core/Simulation/HeadlessSimulationRunner.cs`:**
  - `SimDailySnapshot` & `ExportReportToCsv` (`Analytics/telemetry_survey_*.csv`) diperluas dengan 4 kolom per-NPC di ujung kanan (`GX101,GX102,GX103,GX104`, menjaga urutan kolom 1–17 tetap kompatibel).
  - `SimRunReport` dilengkapi metrik Ending E1 (`day60NpcCountGxGe50`, `day60PeerCountGxGe50`, `meetsEndingE1`, `meetsEndingE1PeersOnly`) dan helper `GetSnapshotForDay(int day)`.
  - Menambahkan `SimDiagnosticProfile` opsional (`CasualBalanced`: `SO-02` 2×/minggu + `SO-07` 2 minggu sekali; `FocusOneNpc(npcId)`: fokus akademik + merawat 1 NPC target tanpa `SO-07`) tanpa mengubah enum `SurveyArchetype` (4 nilai baku tetap utuh) dan tanpa mengubah angka config/aktivitas.
- **`Assets/Scripts/Debug/BalancingSimulator.cs`, `Assets/Scripts/Editor/AutomatedBalancingSimulator.cs`, & `Assets/Scripts/Editor/BalancingTargetVerificationTests.cs`:** Menampilkan status Gate EA3 (`H41 GX104`, `EA1/EA2/EA3`) dan Ending E1 (`G/4`, peer `G/3`) di log runtime, panel EditorWindow, serta `Analytics/balancing_60d_summary.txt`.
- **`Assets/Scripts/Editor/ArcGateAndEndingE1ReachabilityTests.cs`:** Menjalankan audit 7 profil penuh (4 arketipe baku + `CasualBalanced`, `FocusNpc_104_Edelweiss`, `FocusNpc_102_Haoran`) dan mengekspor laporan ke **`Analytics/arc_gate_and_e1_audit.txt`**.

### 24.2 Hasil Audit 7 Profil (`Analytics/arc_gate_and_e1_audit.txt`)
Config aktif: `ea1_min_gx = 30`, `ea2_min_gx = 45`, `ea3_min_gx = 60`.

| Profil | GX104 H13/H24/H41/H60 | EA1 / EA2 / EA3 | E1 All (`>=50`) | E1 Peer (`>=50`) | UTS | Burnout | Softlock |
|---|---|---|---|---|---|---|---|
| `Balanced` | `100 / 100 / 100 / 100` | `OK(14)` / `OK(24)` / `OK(42)` | **YA (4/4)** | **YA (3/3)** | PASS | 0 | 0 |
| `PureSocial` | `100 / 100 / 100 / 100` | `OK(14)` / `OK(26)` / `OK(42)` | **YA (4/4)** | **YA (3/3)** | FAIL | 33 | 0 |
| `CasualBalanced` | `89 / 100 / 100 / 100` | `OK(13)` / `OK(24)` / `OK(41)` | **YA (4/4)** | **YA (3/3)** | PASS | 0 | 0 |
| `FocusNpc_104_Edelweiss` | `100 / 100 / 98 / 99` | `OK(13)` / `OK(24)` / **`MISS`** *(Rumor=3)* | **TIDAK (1/4)** | **TIDAK (1/3)** | PASS | 0 | 0 |
| `FocusNpc_102_Haoran` | `47 / 79 / 38 / 19` | `OK(13)` / `OK(24)` / `MISS` *(GX=38, Rumor=3)* | **TIDAK (1/4)** | **TIDAK (1/3)** | PASS | 0 | 0 |
| `PureAcademic` | `21 / 0 / 0 / 0` | `MISS` / `-` / `-` | **TIDAK (0/4)** | **TIDAK (0/3)** | PASS | 41 | 0 |
| `Penyendiri` | `17 / 15 / 0 / 0` | `MISS` / `-` / `-` | **TIDAK (0/4)** | **TIDAK (0/3)** | PASS | 1 | 0 |

Kurva Guanxi per-NPC pada profil acuan **`CasualBalanced`** (`SO-02` 2×/minggu, `SO-07` 2 minggu sekali, `UTS PASS`, `Burnout 0`, `MaxRumor 0`):
- **H13 (`ST-EA1`):** XB `25`, LH `23`, YM `76`, EA `89`
- **H24–H25 (`ST-EA2`, `ST-YM1`):** XB `26`, LH `49`, YM `66→71`, EA `100`
- **H31 (`ST-XB1`, pasca UTS +20):** XB `56`, LH `75`, YM `86`, EA `100`
- **H41–H43 (`ST-EA3`, `ST-LH2`):** XB `61`, LH `98→100`, YM `100`, EA `100`
- **H50 (`ST-XB2`):** XB `66`, LH `100`, YM `100`, EA `100`
- **H60 (`Ending E1`):** XB `66`, LH `100`, YM `100`, EA `100`

### 24.3 Temuan & Rekomendasi Sebelum Menulis Beat Arc Berikutnya
1. **Gate `ea3_min_gx = 60` aman & tidak perlu diturunkan:** `Balanced`, `PureSocial`, dan `CasualBalanced` semuanya mencapai `GX104 = 100` pada H41–42 dan menuntaskan `ST-EA3`.
2. **Pembatas sebenarnya untuk pemain satu-rute adalah `RUMOR < 2`:** Pada `FocusNpc_104_Edelweiss`, `GX104` sudah `98` di H41 namun `ST-EA3` tetap gagal (`MISS`) karena mengabaikan `102/103` membuat `MaxLN = 100` dan `globalRumorLevel = 3`. Ini sejalan dengan pesan Q13 Tokimemo (mengabaikan lingkungan kampus memicu rumor), namun perlu disadari saat menyetel `RUMOR < 2` pada beat `LH/YM/XB`.
3. **Syarat Ending `E1` (`G >= 2` dengan `GX >= 50`) sehat:** Terpisah tegas antara gaya bermain yang merawat komunitas (`Balanced`, `PureSocial`, `CasualBalanced` → `4/4`) vs fokus satu NPC (`1/4`) vs anti-sosial (`0/4`).
4. **Patokan gate Guanxi untuk beat mendatang (berdasarkan `CasualBalanced` & `PureSocial`):**
   - `ST-LH1` (~H20–25): aman di **`30–40`** (`CasualBalanced` H24 = `49`).
   - `ST-LH2` (H43–46): aman di **`50–60`** (`CasualBalanced` H43 = `100`; `FocusNpc_102` H43 = `99`).
   - `ST-YM1` (H25–29): aman di **`35–45`** (`CasualBalanced` H25 = `71`).
   - `ST-YM2/3` (H35–55): aman di **`50–65`** (`CasualBalanced` H41 = `100`).
   - `ST-XB1` (H31–33): **perhatian khusus** — Xiang Bai tidak ikut `SO-01`/`SO-07` peer; pada H31 `CasualBalanced = 56` dan `PureSocial = 47` (akibat penalti gagal UTS `-20`). Disarankan gate **`35–45`** (jangan `>= 60`).
   - `ST-XB2` (H50–53): pada H50 `CasualBalanced = 66` dan `PureSocial = 67`. Disarankan gate **`50–60`**.
5. **Verifikasi Suite EditMode Penuh:** **180 / 180 PASSED (`44,37` detik), 0 Failed, 0 Skipped** di seluruh 21 fixture (`ArcGateAndEndingE1ReachabilityTests` **2/2**, `BalancingTargetVerificationTests` **2/2**, `Fase7oStEa3EdelweissBvaTests` **4/4**, dsb.).

---

## 25. Fase 7p: Implementasi Main Story `ST-MS3: Krisis Tengah` (`1502`, `1520`, `1521`)

### 25.1 Keputusan Dio yang Dikunci (9 Des 2026, Lampiran E & K18)
- **S1 / S13:** Memakai 3 ID event terpisah — **`1502`** (Bab A, H34 Malam), **`1520`** (Bab B, H35 Pagi), dan **`1521`** (Bab C, H36 Siang), prioritas `88`, `ONCE`, tanpa `blocked_by_status` (tetap berjalan saat Burnout), dengan rentang node/opsi **`16900–17099`**.
- **S2:** Event minor **`1478`** (*Peta Dituyun*) dipindah dari H35 Siang ke **H40 Siang (Jumat)** (`ev147x_minor_hari31_60_v1.sql` & node `16120`: `"Minggu siang."` → `"Jumat siang."`, flag `mn35_*` dipertahankan), sehingga Bab B (`1520`) mempertahankan `ADVANCE_TO:Malam`.
- **S3 / S4:** Menambahkan 3 kunci config non-survei (`ms3_mh_solo = -15`, `ms3_mh_dibantu = -5`, `ms3_mh_bantu = 6`) di `BalanceConfig.cs` + `balance_config_v1.sql` dan aksi baru **`MS3_JALUR`** di `EventEngineModels.cs`, `EventActionRunner.cs`, dan `SimEventRunner.cs`.
- **S5:** `ms3_samarkan` (Pilihan 5B) **tidak memberi penalti Guanxi** ke Xiang Bai (`101`); hanya membatasi hasil setinggi `sebagian` (Tabel B.4), mengarahkan Adegan 7 ke `"去吃饭。"`, dan menyiapkan callback ST-MS4/XB2/MS5.
- **S6 / S8:** Resolusi janji penolong di akhir Bab C memakai `@promise_kept_gx` (`+5`) / `@promise_broken_gx` (`-10`) dan flag `ms3_janji_{ea,ym,lh}_{ditepati,ingkar}`. Jebakan kèqi Edelweiss di Pilihan 6b = 2 (`ms3_ea_tak_ditulis`) **dihitung ingkar janji** (`-10` GX ke `104`).

### 25.2 Ringkasan Perubahan Kode, Seed, & Pengaman Engine
- **Engine & Simulator:**
  - `BalanceConfig.cs`: menambahkan properti & seed default `Ms3MhSolo`, `Ms3MhDibantu`, `Ms3MhBantu`.
  - `SimConditionEvaluator.cs`: menambahkan dukungan perbandingan numerik untuk `FLAG:<nama> <op> <nilai>` (mis. `FLAG:ms3_n_beat == 1`, `FLAG:ms3_n_bantu >= 2`, `FLAG:ms3_n_bantu == 0`) sambil mempertahankan perilaku boolean untuk atom `FLAG:<nama>` tanpa operator.
  - `EventEngineModels.cs`, `EventManager.cs`, `SimEventRunner.cs`: memperluas klasifikasi Main Story (`1500–1509` dan `1520–1529`) vs Character Arc (`1510–1519` dan `1530–1549`) via `EventHistorySnapshot.IsMainStoryEvent` / `IsCharacterArcEvent` / `HasPlayedMainStoryOnDay`; menambahkan `EventActionType.Ms3Jalur` + kebijakan pilihan default S14 (`1502/1520/1521`).
  - `EventActionRunner.cs`: implementasi `ExecuteMs3Jalur()` membaca `{ea1_done, ea2_done, ym1_done, lh1_done, xb1_done}` dan menyetel `ms3_n_beat`, `ms3_ada_*`, `ms3_jalur_dibantu` (`n >= 2`), `ms3_jalur_solo` (`n <= 1`).
  - **Pengaman Main Story Saat Burnout Tidur Awal (`GameManager.cs`, `EventManager.cs`, `HeadlessSimulationRunner.cs`):** Saat uji simulasi 60 hari ditemukan bahwa `PureAcademic` mengalami Burnout di H34 Pagi sehingga `PU-01` (`endsDay = true`) melewati blok Malam (`1502`). Ditambahkan `EventManager.TryTriggerSkippedMainStoryBeforeSleep` + filter `mainStoryOnly` pada `SimEventRunner.TryTrigger` agar tidur dini `PU-01` tetap memicu Main Story wajib pada blok tersisa hari tersebut sebelum `END_OF_DAY` (memenuhi aturan naskah: *"Burnout menghapus slot aktivitas, bukan event cerita"*).
  - `HUDController.cs`: memperluas `ResolveProjectProposalStatusLabel` & `UpdateProjectTaskCard` menampilkan `"Tenggat: Senin 12.30"` selama MS3 berlangsung dan `"Draf 2: Pulih / Sebagian / Goyah"` setelah `ms3_selesai`.
- **Database & Seed:**
  - Cadangan DB sebelum migrasi: `DbBackups/game_database.backup_20261209_st_ms3.db`.
  - Seed baru: **`Assets/Scripts/Editor/Seeds/st_ms3_krisis_tengah_v1.sql`** (177 node `16900–17084`, 21 opsi `16901–17015`, 3 event `1502/1520/1521`, 100% nama fiksi `Lanwan`/`Tongxin`/`Zhixuetong`/`Souyun`, 0 `[TODO-NARASI]`). Node `16923`/`17060` membaca jembatan flag `ms3_ada_xb`/`ms3_ada_ym` dari `MS3_JALUR` sehingga invarian graf flag `EventScheduleTests.T6` tetap 100% ketat tanpa flag yatim.
  - Registrasi di `DatabaseMigrationEditor.cs` (kedua menu migrasi) dan migrasi 2× berturut-turut ke `Assets/StreamingAssets/game_database.db` & `persistentDataPath/game_database.db`.

### 25.3 Hasil Verifikasi Fase 7p
- **Integritas SQLite (pasca migrasi 2×):** `PRAGMA integrity_check = ok`, 177 node & 21 opsi `16900–17099` dengan `0` tautan putus, Event `1478` terverifikasi di H40 Siang (`"Jumat siang."`), 3 kunci `ms3_mh_*` aktif.
- **Kompilasi Unity (`recompile_status`):** `completed`, `failed: false`, `0` error.
- **Suite Uji EditMode Penuh (22 fixture, termasuk `Fase7pStMs3KrisisTengahBvaTests` 12 tes / `T1–T18` + HUD + simulasi 60 hari 4 arketipe):** **192 / 192 PASSED (`37,33` detik), `0 Failed`, `0 Skipped`**. Seluruh target balancing 60 hari (`BalancingTargetVerificationTests`) dan audit EA3/E1 (`ArcGateAndEndingE1ReachabilityTests`) tetap lulus tanpa regresi.
- **`TokimekiIntegrityValidator`:** `[SUKSES] SELURUH VALIDASI INTEGRITAS TOKIMEKI LOLOS TANPA KENDALA!`.

---

## 26. Fase 7q: Implementasi Main Story `ST-MS4: Pemeriksaan II` (`1503`)

### 26.1 Audit Ketercapaian Slot H45–H53 & Keputusan Dio yang Dikunci (9 Des 2026, `S1–S9` & `K19`)
- **Audit Slot Kualifikasi H45–H53 (`S4`):** Dari `tbl_calendar_days`, `tbl_weather_calendar`, `tbl_events`, dan `ActivityRules`, rentang H45 (Rabu) – H53 (Kamis) menyediakan **16–17 blok kualifikasi** (`AK-02` tak terkunci, `AK-03` pilih AP, `AK-05`), termasuk **5–8 blok tanpa begadang malam sama sekali** (`PureAcademic` di CSV telemetri aktual mengeksekusi **7 blok** di H45–H53 meski mengalami Burnout). Karena jauh di atas ambang `ms4_slot_penuh + 3 = 6`, **`ms4_slot_penuh = 3`** (`ms4_ta = 2..5`) dan **`ms4_slot_inti = 1`** (`ms4_ti = 1..3`) dipertahankan; Event `7` (*Open House* H45 Siang) dibiarkan tanpa `CONSUME_SLOT` agar tidak menggeser balancing lama.
- **Rencana Tunda (`S7`) & Kontrak Keras ke ST-MS5:** Pilihan `5C` (*Menunda*) tetap `0` penalti Guanxi di MS4 (`ms4_rencana_tunda = 1`, `ms4_telat = 1`, tanpa janji `tbl_promises`), dengan biaya keras dicatat untuk **ST-MS5** (tanpa demo hidup + hasil presentasi turun satu tingkat). Di simulator 60 hari, Pilihan 5 mengikuti arketipe (`PureAcademic` → `5A`, `Balanced`/`Penyendiri` → `5B`, `PureSocial` → `5C`).
- **`S1, S2, S3, S5, S6, S8, S9`:** Dikunci sesuai saran penyusun; jembatan `MS4_INIT` (`lh2_done → ms4_ada_lh2`, `xb1_done → ms4_ada_xb1`) menjaga `EventScheduleTests.T6` tetap 100% ketat tanpa flag yatim.

### 26.2 Ringkasan Perubahan Kode, Seed, & Pengaman Janji
- **Konfigurasi & Rumus Murni (`Tokimemo.Simulation`):**
  - `BalanceConfig.cs` + `balance_config_v1.sql`: menambahkan `ms4_slot_penuh = 3` dan `ms4_slot_inti = 1`.
  - **`Assets/Scripts/Core/Simulation/Ms4Rules.cs`** *(BARU)*: memusatkan `ComputeTargets(...)` (Lampiran B.3) dan `IsQualifyingActivity(...)` (Lampiran B.4) agar runtime dan simulator 100% identik.
- **Engine Aksi, Hook Blok Kualifikasi, & Pengaman Janji NPC `101`:**
  - `EventEngineModels.cs`, `EventActionRunner.cs`, `SimEventRunner.cs`: menambahkan aksi `MS4_INIT`, `MS4_HITUNG`, dan `MS4_RENCANA:<penuh|inti|tunda>` (idempoten, tanpa menambah kolom skema DB baru) serta kebijakan pilihan default `1503`.
  - `ActivityExecutor.cs`, `PromiseManager.cs`, `SimState.cs`, `ActivityRules.cs`, `HeadlessSimulationRunner.cs`: memasang hook penghitung `ms4_tb` pada aktivitas kualifikasi H45–H53, pelunasan janji `+5` GX (`ms4_janji_ditepati`, `ms4_on_track`, `ms4_demo_siap` untuk rencana penuh), pengaman `allowMs4ProjectFulfill` agar aktivitas sosial biasa ke NPC `101` tidak melunasi janji MS4 sebelum `ms4_tb >= ms4_tp`, serta resolusi kadaluwarsa `END_OF_DAY` H53 (`-10` GX tepat `1×`, `ms4_janji_ingkar`, `ms4_telat`).
  - `HUDController.cs`: memperluas `ResolveProjectProposalStatusLabel` & `UpdateProjectTaskCard` untuk `"Blok kerja {tb}/{tp} · Tenggat Kamis (H53)"`, `"Pemeriksaan II: siap"`, dan `"Pemeriksaan II: terlambat"`.
- **Database & Seed:**
  - Cadangan DB: `DbBackups/game_database.backup_20261209_st_ms4.db`.
  - Seed baru: **`Assets/Scripts/Editor/Seeds/st_ms4_pemeriksaan_ii_v1.sql`** (`93` node `17100–17198`, `12` opsi `17101–17133`, Event `1503`, 100% nama fiksi, `0` `[TODO-NARASI]`).
  - Terdaftar di kedua menu migrasi `DatabaseMigrationEditor.cs` dan diverifikasi 2× idempoten.

### 26.3 Hasil Verifikasi Fase 7q
- **Integritas SQLite (pasca migrasi 2×):** `PRAGMA integrity_check = ok`, 93 node & 12 opsi `17100–17199`, `0` tautan putus, Event `1503` & 2 kunci `ms4_slot_*` aktif.
- **Kompilasi Unity (`recompile_status`):** `completed`, `failed: false`, `0` error.
- **Suite Uji EditMode Penuh (23 fixture, termasuk `Fase7qStMs4PemeriksaanIiBvaTests` 7 tes / `T1–T30` + pengaman janji + simulasi 60 hari 4 arketipe):** **199 / 199 PASSED (`40,1` detik), `0 Failed`, `0 Skipped`**. Seluruh target balancing 60 hari (`BalancingTargetVerificationTests`) dan audit EA3/E1 (`ArcGateAndEndingE1ReachabilityTests`) tetap lulus tanpa regresi.
- **`TokimekiIntegrityValidator`:** `[SUKSES] SELURUH VALIDASI INTEGRITAS TOKIMEKI LOLOS TANPA KENDALA!`.

---

## 27. Fase 7r: Implementasi Main Story `ST-MS5A: Presentasi Akhir` (`1522`)

### 27.1 Audit Telemetri H58 & Keputusan Dio yang Dikunci (9 Des 2026, `S1–S12` & `K20`)
- **S1:** Epilog & penentuan ending dipindahkan ke **`ST-MS5B`** (`1523`, H60, node `17400–17599`) setelah UAS selesai; `ST-MS5A` (`1522`, H58 Pagi, node `17200–17399`) fokus pada Presentasi Akhir dan menyerahkan seluruh flag hasil (`ms5_hasil_*`, `ms5_nama_*`, `ms5_janji_*`, `ms5a_selesai`).
- **S2 (`ms5_at_min` / `ms5_ap_min`):** Terverifikasi lewat telemetri H58 aktual (`Balanced`: `100/100`, `PureAcademic`: `98/100`, `Penyendiri`: `100/100`, `PureSocial`: `13/62`), ambang **`70 / 70`** dipertahankan.
- **S3 (Rencana Tunda):** Aturan penuh (`graf_ok = 0` + turun 1 tingkat di akhir `MS5_HASIL`) dipertahankan agar kontrak keras MS4 menurunkan `Balanced + Tunda` dari `baik` ke `cukup`.
- **S7 (Pencadangan Slot H58 Pagi):** Event `1` (*Ledakan Rumor Kampus*, prio `90`) diberi pengecualian `!(DAY == 58 && BLOCK:Pagi)` di `event_engine_v1.sql` sehingga slot H58 Pagi tercadang mutlak bagi `ST-MS5A` (`T36`).
- **S5, S6, S9, & S4/S8/S10–S12:** Listrik padam seragam (2A tetap `gangguan_ok = 1`); janji tertulis 3D (`MS5_JANJI_TERTULIS`, batas H59, syarat `AK-03` ≥ 1× + pengaman janji NPC `101`); `ms4_cadangan_dua` = flashdisk Yang Mei, `ms4_catatan_perubahan` = catatan perubahan di samping graf dari Haoran; Dr. Shen figuran tanpa NPC ID; Pilihan 5 flag-only untuk MS5B.

### 27.2 Ringkasan Perubahan Kode, Seed, & Pengaman Janji
- **Konfigurasi & Rumus Murni (`Tokimemo.Simulation`):**
  - `BalanceConfig.cs` + `balance_config_v1.sql`: menambahkan `ms5_at_min = 70` dan `ms5_ap_min = 70`.
  - **`Assets/Scripts/Core/Simulation/Ms5Rules.cs`** *(BARU)*: memusatkan `ComputeRecoveryMode`, `IsSlideComplete`, `IsSourceThreeExposed`, dan `ComputeResultTier` agar runtime & simulator 100% identik.
- **Engine Aksi, Hook Janji Tertulis H59, & HUD:**
  - `EventEngineModels.cs`, `EventActionRunner.cs`, `SimEventRunner.cs`: menambahkan aksi `MS5_INIT` (bekukan `AT/AP/CE`, hitung `ms5_pulih_*`, `ms5_slide_lengkap`, jembatan flag arc `ms5_ada_*`), `MS5_JANJI_TERTULIS`, `MS5_HASIL`, serta kebijakan pilihan default `1522`.
  - `SimState.cs`, `ActivityRules.cs`, `PromiseManager.cs`, `ActivityExecutor.cs`, `HeadlessSimulationRunner.cs`: memasang hook pemenuhan janji tertulis lewat `AK-03` di H58–H59 (`+5` GX, `ms5_janji_ditepati = 1`), pengaman janji NPC `101` terhadap aktivitas sosial biasa, dan resolusi kadaluwarsa `END_OF_DAY` H59 (`-10` GX tepat `1×`, `ms5_janji_ingkar = 1`).
  - `HUDController.cs`: memperluas `ResolveProjectProposalStatusLabel` & `UpdateProjectTaskCard` menampilkan `"Presentasi Akhir: Baik / Cukup / Perlu Revisi"`.
- **Database & Seed:**
  - Cadangan DB: `DbBackups/game_database.backup_20261209_st_ms5a.db`.
  - Seed baru: **`Assets/Scripts/Editor/Seeds/st_ms5_presentasi_akhir_v1.sql`** (`150` node `17200–17399`, `16` opsi `17201–17243`, Event `1522`, 100% nama fiksi, `0` `[TODO-NARASI]`).
  - Terdaftar di kedua menu migrasi `DatabaseMigrationEditor.cs` + `event_engine_v1.sql` pengecualian H58 Pagi Event `1`.

### 27.3 Hasil Verifikasi Fase 7r
- **Integritas SQLite (pasca migrasi 2×):** `PRAGMA integrity_check = ok`, 150 node & 16 opsi `17200–17399`, `0` tautan putus, Event `1` & `1522` dan 2 kunci `ms5_*_min` aktif.
- **Kompilasi Unity (`recompile_status`):** `completed`, `failed: false`, `0` error.
- **Suite Uji EditMode Penuh (24 fixture, termasuk `Fase7rStMs5PresentasiAkhirBvaTests` 5 tes / `T1–T36` + HUD + simulasi 60 hari 4 arketipe):** **204 / 204 PASSED (`44,44` detik), `0 Failed`, `0 Skipped`**. Seluruh target balancing 60 hari (`BalancingTargetVerificationTests`) dan audit EA3/E1 (`ArcGateAndEndingE1ReachabilityTests`) tetap lulus tanpa regresi.
- **`TokimekiIntegrityValidator`:** `[SUKSES] SELURUH VALIDASI INTEGRITAS TOKIMEKI LOLOS TANPA KENDALA!`.

---

## 28. Fase 7s–7u: Implementasi Arc Yang Mei `ST-YM1`, `ST-YM2`, `ST-YM3` (`1530`–`1532`)

**Status 24 Des 2026: selesai, 324/324 tes lolos. Play Mode belum diuji (28.6).**

### 28.1 Keputusan Dio
- `HITUNG_JANJI_CERITA = TIDAK`: janji foto YM3 dan janji ST-MS3 hanya mengubah Guanxi, tidak masuk `EndingRules.PromiseBalance`.
- `YM3_SAAT_JANJI_INGKAR = SELESAI`: `ym3_done` tetap terset walau janji foto diingkari.
- Rotasi bot simulator diperbaiki dan harapan tes PureSocial disesuaikan (28.4).

### 28.2 Ringkasan Perubahan
- **Seed baru:** `st_ym1_ruang_latihan_v1.sql`, `st_ym2_cuaca_v1.sql`, `st_ym3_pameran_v1.sql` (553 node di `17600–18299`, 47 opsi, event `1530–1532` dan fallback `1535–1537`), terdaftar di kedua menu migrasi.
- **Konfigurasi:** `ym1_min_gx = 30`, `ym2_min_gx = 45`, `ym3_min_gx = 60`.
- **Tambalan event lama:** `1003` hanya sampai H33 dan saat Yang Mei hadir, teks node `7302` diganti; event `10` hanya sampai H54; `1475` punya varian pesan bila `ym3_done` (node `16086–16089`).
- **Simulator dan HUD:** kebijakan pilihan default `1530–1532`; batas lompatan node 128 → 256; badge arc di kartu relasi untuk Yang Mei; kolom YM1–YM3 di laporan audit dan ekspor.
- **Tes:** `Fase7sStYm1YangMeiBvaTests`, `Fase7tStYm2YangMeiBvaTests`, `Fase7uStYm3YangMeiBvaTests`, dasar bersama `YangMeiArcTestBase` (sekarang `ArcBvaTestBase`); pemeriksaan tautan di `EventScheduleTests` diperluas sampai node `18299`.

### 28.3 Hasil Verifikasi
- **EditMode:** **324 / 324 lolos**, 0 gagal, 0 dilewati (sebelumnya 301/301; 23 tes baru).
- **Migrasi dua kali:** isi sama, kecuali nomor `AUTOINCREMENT` di `tbl_endings` dan `tbl_epilogues`. Seed lama menghapus lalu mengisi ulang kedua tabel itu; perilaku ini sudah ada sebelum fase ini dan tidak diubah.
- **Database:** `PRAGMA integrity_check = ok` di dua database, 0 `[TODO-NARASI]`. `TokimekiIntegrityValidator` lolos.
- **Ekspor tujuh profil** (`Analytics/2026-12-24-arc-yang-mei/`, dibanding `2026-12-22-so08-so09/`), softlock 0 di semua profil:

| Profil | YM1 / YM2 / YM3 | GX Yang Mei H60 | G | J | R | Burnout | UTS | Ending |
|---|---|---|---|---|---|---|---|---|
| Balanced | H26 / H38 / H56 | 100 | 4 | 13 → 11 | 0 | 0 | LULUS | E1 |
| CasualBalanced | H26 / H38 / H55 | 100 | 4 | 16 → 14 | 0 | 0 | LULUS | E1 |
| PureSocial | H26 / H38 / terlewat | 98 | 3 | 5 | 1 → 2 | 34 → 33 | GAGAL | **E2 → E3** |
| FocusNpc_104 | H26 / terlewat / - | 2 | 1 | 7 → 5 | 1 | 0 | LULUS | E2 |
| FocusNpc_102 | terlewat | 0 | 1 | 1 | 1 | 0 | LULUS | E2 |
| PureAcademic | terlewat | 0 | 0 | 1 | 2 | 41 | LULUS | E3 |
| Penyendiri | terlewat | 0 | 0 | 1 | 2 | 1 | LULUS | E3 |

FocusNpc_104 tidak lagi mengalami ledakan rumor (rumor tertinggi 3 → 1).

### 28.4 Perubahan Simulator dan Tes Lama (disetujui Dio 24 Des)
Sebelum perubahan ini, tiga tes lama gagal karena arc baru memakai slot Siang.

- **Rotasi bot (`HeadlessSimulationRunner.cs`, satu baris):** slot Siang bebas yang dipakai event sekarang ikut memajukan rotasi mingguan, sama seperti aktivitas paksa. Sebelumnya YM1 di H26 menggeser AK-03 di H29 menjadi SO-01, sehingga AP Balanced saat UTS 51 dari ambang 52. Sekarang AT 59, AP 57. Aturan game tidak berubah; ini hanya jadwal bot.
- **PureSocial:** sesudah YM2 di H38, bot masuk H39 dalam keadaan Sakit (bukan Burnout) lalu bolos (`IZ-03`). RC Xiang Bai 35 → 40, rumor menjadi level 2, dan gate EA3 `RUMOR < 2` tertutup sampai H48. Ini akibat aturan yang ada, jadi harapan tesnya yang diubah:

| Tes | Sebelumnya | Sekarang |
|---|---|---|
| `BalancingTargetVerificationTests` | Rumor PureSocial paling tinggi 1 | Paling tinggi 2; ledakan (3) tetap dilarang |
| `ArcGateAndEndingE1ReachabilityTests`, `Fase7oStEa3EdelweissBvaTests` T28 | PureSocial wajib menyelesaikan EA3 | Boleh terlewat hanya bila rumor mencapai level 2; Balanced tetap wajib |

### 28.5 Beda Naskah dan Kode
- **Event minor di blok yang sama (dikoreksi di Fase 7v):** naskah menulis 1471 hilang (YM2 T9) dan 1482 pindah ke Malam (YM3 T7). Di game memang begitu: `EventManager` berhenti sesudah satu event cerita. Dulu simulator (`SimEventRunner`) memutar event kedua di pemicu yang sama; sudah disamakan di bagian 30.
- **YM1 T7 dan T8:** engine tidak mencegah dua arc di hari yang sama, dan LH1 belum ada. Tes mencatat perilaku yang ada.
- **YM1 T17:** naskah memakai batas LP 9/10, kode memakai `lp_tier1` = 25. Dipakai nilai kode.
- **Judul lokasi adegan** di naskah adalah petunjuk panggung dan tidak dimasukkan sebagai dialog.

### 28.6 Belum Diuji dan Gambar yang Kurang
- Play Mode belum dijalankan: tampilan dialog, badge, dan simpan/muat di tengah arc.
- Latar: ruang latihan musik, koridor Gedung Seni, ruang alat, studio lantai empat (`bg_art_studio`), lobi pameran, ruang persiapan. Sementara memakai latar terdekat yang ada.
- Potret: Tang Laoshi dan Lin Yue.

---

## 29. Fase 7v–7w: Implementasi Arc Li Haoran `ST-LH1`, `ST-LH2` (`1540`–`1541`)

**Status 24 Des 2026: selesai, 338/338 tes lolos. Play Mode belum diuji.**

### 29.1 Ringkasan Perubahan
- **Seed baru:** `st_lh1_grup_kelas_v1.sql`, `st_lh2_malam_di_lab_v1.sql` (287 node di `18300–18699`, 20 opsi, event `1540`, `1541` dan fallback `1545`, `1546`), terdaftar di kedua menu migrasi. Teks naskah disalin apa adanya.
- **Konfigurasi:** `lh1_min_gx = 30`, `lh2_min_gx = 45`.
- **Simulator:** kebijakan pilihan default mengikuti pola Q11 terbanyak (halus): LH1 1C/2A/3A, LH2 1A/2B/3A. Naskah tidak menentukan ini.
- **Audit dan ekspor:** kolom LH1, LH2, dan Guanxi Haoran H60.
- **Tidak perlu diubah:** `MS3_JALUR`, `MS4_INIT`, `MS5_INIT`, dan `EndingRules.ArcBeatFlags` sudah membaca `lh1_done` / `lh2_done`.
- **Tes:** `Fase7vStLh1LiHaoranBvaTests`, `Fase7wStLh2LiHaoranBvaTests`. `YangMeiArcTestBase` diganti nama menjadi `ArcBvaTestBase` karena dipakai dua arc. Tes YM1 T8 diperbarui: dulu memastikan LH1 belum ada, sekarang memastikan LH1 tidak berebut blok dengan YM1.
- **Keputusan:** semua default Lampiran E kedua naskah dipakai. Naskah LH1 dipindah ke `events/`.

### 29.2 Hasil Verifikasi
- **EditMode:** **338 / 338 lolos**, 0 gagal, 0 dilewati (sebelumnya 324; 14 tes baru). Tidak ada tes lama yang dilonggarkan.
- **Migrasi dua kali:** isi sama, kecuali nomor `AUTOINCREMENT` di `tbl_endings` dan `tbl_epilogues` (lihat 28.3). Tidak ada baris lama yang berubah di tabel node, opsi, event, dan config.
- **Database:** `PRAGMA integrity_check = ok` di dua database, 0 `[TODO-NARASI]`. `TokimekiIntegrityValidator` lolos.

### 29.3 Ekspor Tujuh Profil (`Analytics/2026-12-24-arc-li-haoran/`, dibanding `2026-12-24-arc-yang-mei/`)

| Profil | LH1 / LH2 | GX Haoran H60 | G | J | R | Burnout | UTS | Ending |
|---|---|---|---|---|---|---|---|---|
| Balanced | H25 / H43 | 100 | 4 | 11 | 0 | 0 | LULUS | E1 |
| CasualBalanced | H25 / H43 | 100 | 4 | 14 → 11 | 0 | 0 | LULUS | E1 |
| PureSocial | H27 / H43 | 96 | 3 | 5 | 2 → 1 | 33 | GAGAL | **E3 → E2** |
| FocusNpc_102 | H25 / H43 | 89 | 1 | 1 → −1 | 1 | 0 | LULUS | E2 |
| FocusNpc_104 | terlewat | 5 | 1 | 5 | 1 | 0 | LULUS | E2 |
| PureAcademic | terlewat | 0 | 0 | 1 | 2 | 41 | LULUS | E3 |
| Penyendiri | terlewat | 0 | 0 | 1 | 2 | 1 | LULUS | E3 |

Softlock 0 di semua profil. PureSocial kembali menyelesaikan EA3 dan rumornya paling tinggi 1, seperti sebelum arc Yang Mei. Hasil profil ini peka terhadap pergeseran satu slot, jadi kelonggaran tes di 28.4 dibiarkan walau sekarang tidak terpakai.

### 29.4 Beda Naskah dan Kode
- **Simulator memutar lebih banyak event daripada game.** `EventManager` memutar satu event cerita per pemicu lalu menggeser waktu. `SimEventRunner` memutar sampai `event_max_per_trigger` (2) walau event tidak berantai. Akibatnya LH1 T8 (EA2 lalu LH1 mundur ke H27) dan LH2 T7 (1495 hilang) hanya terjadi di game; di simulator keduanya muncul bersama. Perbedaan ini sudah ada sebelum fase ini. **Disamakan di bagian 30.**
- **Proyek pribadi Haoran (LH2 S3):** naskah memakai penghitung kucing. Milestone lama (`tbl_character_events` 3, node `7251`) masih menyebut "engine visual" dan tidak diubah. **Dinonaktifkan di 32.6.**
- **Kalimat Mandarin di teks pilihan** (LH1 1A, 1C; LH2 2A, 2B) ditampilkan sekali lagi sebagai ucapan Devano bersama terjemahannya, mengikuti pola event 1401.
- **Badge arc di kartu relasi** belum ada untuk Haoran. Teksnya "x/3", sedangkan arc ini dua beat, dan tes lama mensyaratkan `null` untuk NPC 102.

### 29.5 Belum Diuji dan Gambar
- Play Mode belum dijalankan: tampilan pesan grup, tabel penutup LH2, dan simpan/muat di tengah arc.
- Latar yang dipakai sudah ada (`bg_it_lab`, `bg_dorm_room_night`, `bg_classroom_lecture`). Koridor gedung IT belum punya latar sendiri.

---

## 30. Penyamaan Pemicu Event antara Simulator dan Game (24 Des 2026)

**Status: selesai, 340/340 tes lolos. Perubahan di `EventManager` belum dicoba di Play Mode.**

### 30.1 Simulator Mengikuti Game
- Satu titik cek memutar satu event cerita. Event kedua hanya lewat `chain_after`, atau minor event (30.2). Sebelumnya simulator memutar sampai dua event yang tidak berantai.
- TOAST mengakhiri titik cek.
- Selesai aktivitas dan status baru (`AFTER_ACTIVITY` + `STATUS_ONSET`) dievaluasi dalam satu titik cek. Sebelumnya terpisah.
- **Belum sama persis:** status baru di akhir hari tetap diperiksa satu per satu di simulator.

### 30.2 Bug Game yang Terungkap (diperbaiki dengan persetujuan Dio)
- **Rantai cerita utama bisa putus.** Ledakan rumor (event `1`, prioritas 90) di H35 Pagi mengalahkan MS3B (`1520`, prioritas 88) yang hanya punya satu kesempatan. MS3C, MS4, dan MS5A ikut hilang. Terjadi di profil PureAcademic. Event `1` sekarang menunggu bila jatuh di H34 Malam, H35 Pagi, atau H36 Siang, sama dengan keputusan S7 untuk H58 Pagi.
- **Minor event hilang.** `1464` (H25 Pagi) tidak pernah bisa muncul karena selalu kalah dari `1420`. Minor sekarang menyusul event cerita yang tidak memakan blok. `1471` tetap hilang saat YM2 dan `1482` tetap pindah ke Malam saat YM3, sesuai naskah. Minor tidak menyusul bab cerita utama, supaya keputusan S2 ST-MS4 (1503 mengalahkan 1476) tetap berlaku.

### 30.3 Tes yang Berubah
Aturan yang berubah hanya "dua event cerita boleh bertumpuk di satu titik cek".

| Tes | Perubahan |
|---|---|
| Fixture 7e, 7h, 7i, 7j, 7m, 7n, 7o, 7p | Event awal (mis. Hari 4, tenggat izin) ditandai sudah tayang; dulu ikut tampil di hari akhir dan tertutup oleh penumpukan |
| 7j Kasus 4 | `1492` di H37 lalu `1493` di H38; dulu keduanya di H37. Naskah `ev148x` Kasus 4 masih menulis aturan lama |
| 7j Kasus 14 | Pintu dibuat tidak memakan jatah selama pengukuran, supaya yang diuji hanya angka milik pintu |
| 7i T16 | `1482` tertunda karena blok Siang dimakan event cerita, bukan karena batas dua event |
| Tes baru | `TriggerPoint_PlaysOneCappedEvent_PlusMinorsAndChain`, `RumorExplosion_DoesNotDisplaceMs3Slots` |

### 30.4 Ekspor Tujuh Profil (`Analytics/2026-12-24-pemicu-event/`, dibanding `2026-12-24-arc-li-haoran/`)

| Profil | G | J | R | Burnout | UTS | Ending |
|---|---|---|---|---|---|---|
| Balanced | 4 | 11 → 15 | 0 | 0 | LULUS | E1 |
| CasualBalanced | 4 | 11 → 13 | 0 | 0 | LULUS | E1 |
| PureSocial | 3 | 5 → 6 | 1 → 2 | 33 → 32 | GAGAL | **E2 → E3** |
| FocusNpc_102 | 1 | −1 → 1 | 1 | 0 | LULUS | E2 |
| FocusNpc_104 | 1 | 5 | 1 | 0 | LULUS | E2 |
| PureAcademic | 0 | 1 | 2 | 41 → 40 | LULUS | E3 |
| Penyendiri | 0 | 1 | 2 | 1 | LULUS | E3 |

Hari tayang YM dan LH tidak berubah. Softlock 0 di semua profil, dan semua profil menuntaskan MS3 sampai MS5A. Angka ini digantikan oleh ekspor di bagian 31.

### 30.5 Catatan Terbuka (diselesaikan di bagian 31)
- **Pintu arc sering tidak terlihat oleh pemain yang akrab dengan semua orang.** Ajakan Tongxin (`1410`–`1412`) berprioritas sama (50) dan nomornya lebih kecil, jadi selalu menang. Di Balanced, pintu `1491`, `1492`, dan `1493` tidak muncul; di PureSocial juga `1495`. Pintu bukan syarat gate, jadi alur arc tidak terganggu.

---

## 31. Prioritas Pintu Arc `1490`–`1495` Naik dari 50 ke 51 (24 Des 2026)

**Status: selesai atas keputusan Dio, 340/340 tes lolos. Play Mode belum diuji.**

- **Perubahan:** seed `ev148x_pintu_arc_v1.sql`. Pintu sekarang menang atas ajakan Tongxin (`1410`–`1412`) dan `1002`, yang tetap 50. Fallback arc (55) dan event arc (60) tetap di atas pintu.
- **Tes:** 7j menguji bahwa pintu menang dan ajakan tetap datang sesudahnya. Fixture 7e Kasus 9 menandai `1490` sudah tayang.
- **Hasil:** keenam pintu muncul di semua profil. Sebelumnya Balanced kehilangan tiga, PureSocial empat, CasualBalanced dua, dan FocusNpc_102 satu.

### 31.1 Ekspor Tujuh Profil (`Analytics/2026-12-24-prioritas-pintu/`, dibanding `2026-12-24-pemicu-event/`)

| Profil | YM1 / YM2 / YM3 | LH1 / LH2 | G | J | R | Burnout | UTS | Ending |
|---|---|---|---|---|---|---|---|---|
| Balanced | H26 / H38 / H56 | H25 / H43 | 4 | 15 → 12 | 0 | 0 | LULUS | E1 |
| CasualBalanced | H26 / H38 / H55 | H25 / H43 | 4 | 13 → 10 | 0 | 0 | LULUS | E1 |
| PureSocial | H26 / **H38 → terlewat** / - | H27 / **H43 → terlewat** | 3 | 6 → 5 | 2 | 32 | GAGAL | E3 |
| FocusNpc_102 | terlewat | H25 / H43 | 1 | 1 → 3 | 1 | 0 | LULUS | E2 |
| FocusNpc_104 | H26 / terlewat / - | terlewat | 1 | 5 → 6 | 1 | 0 | LULUS | E2 |
| PureAcademic | terlewat | terlewat | 0 | 1 | 2 | 40 | LULUS | E3 |
| Penyendiri | terlewat | terlewat | 0 | 1 | 2 | 1 | LULUS | E3 |

Softlock 0 dan tidak ada ending yang berubah. **Pakai folder ini untuk angka Bab 4.**

- **PureSocial kehilangan YM2, LH2, dan EA3.** Pergeseran satu slot membuat bot membolos di H37, sehingga RC Xiang Bai mencapai 40 dan rumor naik ke level 2 mulai H37 (dulu H45). Gate ketiganya mensyaratkan `RUMOR < 2`. Aturannya tidak berubah, dan kelonggaran tes di 28.4 terpakai lagi.
- **J turun** di Balanced dan CasualBalanced karena sebagian ajakan Tongxin tergeser oleh pintu.

---

## 32. Fase 7x–7y: Implementasi Arc Xiang Bai `ST-XB1`, `ST-XB2` (`1542`–`1543`)

**Status 24 Des 2026: selesai di branch `feat/arc-xiang-bai`, 354/354 tes lolos. Play Mode belum diuji.**

### 32.1 Ringkasan Perubahan
- **Seed baru:** `st_xb1_jam_konsultasi_v1.sql`, `st_xb2_menjelang_uas_v1.sql` (238 node di `18700–19099`, 18 opsi, event `1542`, `1543` dan fallback `1547`, `1548`), terdaftar di kedua daftar migrasi. Teks naskah disalin apa adanya.
- **Konfigurasi:** `xb1_min_gx = 20`, `xb2_min_gx = 35`.
- **Simulator:** pilihan default XB1 1A/2C/3C dan XB2 1B/2A/3A (pesan sopan, mengaku tertinggal, mengoreksi secara privat). Naskah tidak menentukan ini.
- **Audit dan ekspor:** kolom XB1, XB2, dan Guanxi Xiang Bai H60.
- **Tidak perlu diubah:** `MS3_JALUR`, `MS4_INIT`, dan `EndingRules.ArcBeatFlags` sudah membaca flag XB.
- **Tes:** `Fase7xStXb1XiangBaiBvaTests`, `Fase7yStXb2XiangBaiBvaTests` (14 tes). Pemeriksaan tautan graf diperluas sampai node 19099. Tes LH1 T8 diperketat: H25 Malam sekarang harus berisi EA2 saja, sesuai aturan pemicu di bagian 30.
- **Keputusan:** default Lampiran E kedua naskah dipakai, termasuk XB2 S3 (32.6).

### 32.2 Hasil Verifikasi
- **EditMode:** **354 / 354 lolos**, 0 gagal, 0 dilewati (sebelumnya 340). Tidak ada tes lama yang dilonggarkan.
- **Migrasi dua kali:** isi sama, kecuali nomor `AUTOINCREMENT` di `tbl_endings` dan `tbl_epilogues`. Dibanding `main`, dua node lama (`18402`, `18644`) hanya berganti akhir baris dari LF ke CRLF, karena git menulis ulang file seed; teksnya sama.
- **Database:** `PRAGMA integrity_check = ok` di dua database, 0 `[TODO-NARASI]`. `TokimekiIntegrityValidator` lolos.

### 32.3 Ekspor Tujuh Profil (`Analytics/2026-12-24-arc-xiang-bai/`, dibanding `2026-12-24-prioritas-pintu/`)

| Profil | XB1 / XB2 | GX Xiang Bai H60 | G | J | R | Burnout | UTS | Ending |
|---|---|---|---|---|---|---|---|---|
| Balanced | H31 / H50 | 55 → 48 | 4 → 3 | 12 → 10 | 0 | 0 | LULUS | E1 |
| CasualBalanced | H31 / H50 | 55 → 48 | 4 → 3 | 10 → 8 | 0 | 0 | LULUS | E1 |
| PureSocial | terlewat | 0 | 3 | 5 | 2 | 32 | GAGAL | E3 |
| FocusNpc_102 | H31 / terlewat | 6 | 1 | 3 | 1 | 0 | LULUS | E2 |
| FocusNpc_104 | H31 / terlewat | 23 | 1 | 6 | 1 | 0 | LULUS | E2 |
| PureAcademic | terlewat | 0 | 0 | 1 | 2 | 40 | LULUS | E3 |
| Penyendiri | terlewat | 0 | 0 | 1 | 2 | 1 | LULUS | E3 |

Softlock 0, tidak ada ending yang berubah, dan tidak ada event lama yang hilang. Hari YM, LH, main story, dan pintu arc sama. **Folder ini menggantikan `2026-12-24-prioritas-pintu/` untuk angka Bab 4.**

- **G dan J turun di Balanced dan CasualBalanced karena jadwal bot, bukan karena isi XB2.** Janji proyek MS4 ke Xiang Bai bertenggat H53 dan ditepati lewat `AK-03`. Bot hanya menjadwalkan `AK-03` di H50 pada rentang itu, dan slotnya sekarang dipakai XB2. Janji ingkar, Guanxi −10 di H53, dan nilainya (48) jatuh di bawah batas G (50). Pemain bisa mengerjakan proyek di hari lain. Aturan dan bot tidak diubah.
- **PureSocial melewatkan XB1** karena Guanxi Xiang Bai 0 sesudah gagal UTS. FocusNpc melewatkan XB2 karena Guanxi 28–33 pada H50–52, di bawah 35.

### 32.4 Beda Naskah dan Kode
- **Milestone lama `tbl_character_events` 1–5 dinonaktifkan** (XB2 S3, keputusan Dio 24 Des). Lihat 32.6.
- **XB2 T9** meminta baris minggu keempat dan kelima tampil bila hanya `xb1_done` yang ada. Baris minggu kelima bergantung pada Pilihan 2 XB1, jadi dengan `xb1_done` saja hanya minggu keempat yang tampil. Di permainan nyata keduanya selalu tampil, karena XB1 selalu menyetel salah satu flag itu.
- **Lembar karakter (XB1 S6, XB2 S7)** sudah dicocokkan dengan `向白(Xiàng Bái).md`: tidak ada pertentangan soal usia, pakaian, buku catatan, brass band, kepekaan suara, dan topik tabu. Lembar itu tidak menyebut asal Xiang Bai, dan naskah juga tidak.
- **Kalimat Mandarin di teks pilihan** (XB1 1A, 1C, 2A; XB2 3A, 3B) ditampilkan sekali lagi bersama terjemahannya, mengikuti pola arc Li Haoran.
- **Badge arc di kartu relasi** belum ada untuk Xiang Bai, sama seperti Haoran.

### 32.5 Belum Diuji dan Gambar
- Play Mode belum dijalankan: buku catatan XB2, pesan Tongxin, dan simpan/muat di tengah arc.
- XB2 memakai `bg_campus_walkway` karena halaman ginkgo belum punya latar. Fallback XB1 memakai `bg_professor_office` karena lorong dosen belum punya latar.

### 32.6 Milestone Karakter Lama Dinonaktifkan
- **Perubahan:** kolom baru `is_enabled` di `tbl_character_events` (default 1), disetel 0 untuk event 1–5 oleh `event_engine_v1.sql`. `RelationshipProgressionManager` hanya membuka dan memutar milestone dengan `is_enabled = 1`. Baris dan nodenya tidak dihapus.
- **Save lama aman:** save yang menyimpan milestone dalam keadaan terbuka tidak lagi memutarnya sesudah dimuat. Ini diperiksa `TokimekiIntegrityValidator` pada uji simpan/muat.
- **Akibat di game:** obrolan santai dan `SO-90` langsung memutar dialog biasa, notifikasi "[EVENT BARU]" milestone tidak muncul, dan bonus Guanxi +25 per milestone hilang.
- **Tidak ikut berubah:** event `1002` dan `1003` memakai node yang sama (`7201`, `7301`) dan tetap aktif.
- **Verifikasi:** **355 / 355 tes lolos** (1 tes baru), validator lolos, migrasi dua kali sama. File hasil simulasi tidak berubah, jadi tabel 32.3 tetap berlaku. Play Mode belum diuji.

---

## 33. Fase 7z: Implementasi Epilog dan Ending `ST-MS5B` (`1523`)

**Status 24 Des 2026: selesai, 397/397 tes lolos. Play Mode belum diuji.**

### 33.1 Ringkasan Perubahan
- **Seed baru:** `st_ms5b_epilog_v1.sql` (378 node di `17400–17597` dan `19100–19279`, 8 opsi `17401–17408`), terdaftar di kedua daftar migrasi. Teks naskah disalin apa adanya.
- **Urutan H60:** hitung ending tanpa tampilan, Adegan 1–3, epilog Xiang Bai, Haoran, Yang Mei, Edelweiss (satu varian tiap NPC), pembuka ending, E1 / E2 / E3, judul, lalu menu utama.
- **`RelationshipProgressionManager`:** `EvaluateEndingAtDay60` hanya menghitung dan mencatat; `PlayEndingAtDay60` memutar. `ending_final` menjadi pengaman, jadi memuat simpanan H60 tidak menghitung atau mencatat ulang. `Ms5bRules` memusatkan urutan putar dan daftar flag nama.
- **UAS pindah hari (S5):** `uas_passed` ditetapkan di awal H60, bukan H58. Rumus sama. Di H58 hanya ada ending sementara dengan perkiraan UAS. Simulator ikut berubah.
- **`tbl_endings` dan `tbl_epilogues`:** menunjuk ke node baru, dan `[placeholder]` dihapus dari deskripsi. Node lama 8101–8402 dan 8701–8743 tidak dihapus.
- **Ambang rumor varian E3** membaca `@ending_e3_min_rumor` (nilainya tetap 2).
- **Tes:** `Fase7zStMs5bEpilogBvaTests` (42 tes, T1–T22 dan S2). T21 dan T22 menjalankan `DialogueManager`, `FlagManager`, dan `SaveManager` asli di atas salinan database. Pemeriksaan tautan graf diperluas sampai node 19299.

### 33.2 Hasil Verifikasi
- **EditMode:** **397 / 397 lolos** (sebelumnya 355). Tidak ada tes lama yang dilonggarkan.
- **Migrasi dua kali:** isi sama, kecuali nomor `AUTOINCREMENT` di `tbl_endings` dan `tbl_epilogues`. Lima node Xiang Bai (`18705`, `19019`, `19022`–`19024`) hanya berganti akhir baris; teksnya sama.
- **Database:** `PRAGMA integrity_check = ok` di dua database, 0 `[TODO-NARASI]`. `TokimekiIntegrityValidator` lolos.

### 33.3 Ekspor Tujuh Profil (`Analytics/2026-12-24-ms5b-epilog/`, dibanding `2026-12-24-arc-xiang-bai/`)
Ending, G, J, R, dan lulus/gagal UAS ketujuh profil **tidak berubah**, dan semua file CSV identik. Yang berbeda hanya judul berkas, label kolom, dan AT/AP PureSocial saat UAS: 3/58 di H58 menjadi 0/62 di H60, tetap GAGAL. Tabel 32.3 tetap berlaku. **Pakai folder baru ini untuk angka Bab 4**, karena UAS di sini dihitung di H60.

### 33.4 Beda Naskah dan Kode
- **Toast `[HARI 60 - TAMAT]` dihapus, bukan dipindah.** Judul ending sudah menjadi layar terakhir adegan ending, jadi toast hanya mengulangnya.
- **Simpanan lama tanpa `ms5a_selesai`** melewati Adegan 1–3 dan langsung ke epilog dan ending. Naskah mensyaratkan flag itu; tanpa jalan ini, pemain akan terhenti di H60.
- **Simpan sesudah Adegan 3 (T21):** `SaveManager` menolak menyimpan saat dialog berjalan, jadi pemain tidak bisa melakukannya di tengah H60. Pengamannya tetap dipasang dan diuji.
- **Tabel buku catatan Haoran** ditampilkan sebagai baris "kolom: isi", mengikuti pola LH2.

### 33.5 Keputusan Dio
- **S2: selesai, disetujui Dio 24 Des.** Hari 0 node `9023` menjadi "Dua bulan doang kan di sini?". Diubah di `day0_prologue.sql`, `Tools/gen_day0_prologue.py`, dan `day0_kedatangan_vn_v2.md`; `st_ms5b_epilog_v1.sql` membawanya ke database lewat migrasi, karena seed Hari 0 tidak ikut migrasi.
- **S10: tidak dipakai (keputusan Dio 24 Des).** Halaman penutup survei tidak dibuat; permainan berakhir di judul ending.

### 33.6 Belum Diuji dan Gambar
- Play Mode belum dijalankan: ukuran teks judul, pergantian latar antaradegan, dan kembali ke menu utama.
- Gerbang kampus memakai `Textures/campus_gate_bg` yang sudah ada. Lobi Gedung Seni belum punya latar dan memakai `bg_campus_walkway`.
- Wang Siyuan, Dr. Shen, dan anak 507 tampil tanpa potret.

---

## 34. Ambang UAS Terpisah dari UTS (24 Desember 2026)

- **Masalah:** UAS memakai ambang UTS (54/52). Balanced sudah melewatinya di H30, jadi paruh kedua tidak punya sasaran akademik.
- **Perubahan:** kunci baru `uas_pass_theory = 85` dan `uas_pass_practice = 83` di `tbl_balance_config`, `BalanceConfig`, dan `balance_config_v1.sql`. Ambang UTS tetap 54/52. `EndingRules.IsUasPassed` memakai ambang baru; HUD dan ponsel menampilkannya sejak H31 lewat `BalanceConfig.NextExamPass`.
- **Dasar angka:** pilihan desain, bukan data survei. Balanced melewati 85/83 sekitar H46, sekitar dua minggu sebelum UAS. Pada ambang 80/78 sampai 95/93, hasil UAS dan ending ke-11 simulasi sama.
- **Ekspor (`Analytics/2026-12-24-ambang-uas/`, dibanding `2026-12-24-ms5b-epilog/`):** semua CSV identik; ending, G, J, R, dan lulus/gagal UAS tidak berubah. Yang berbeda hanya judul berkas dan ambang di baris "Aturan". **Pakai folder ini untuk Bab 4.**
- **Tetap memakai ambang UTS:** syarat dialog ST-XB1 (`@pass_theory`, `@pass_practice`).
- **Batasan:** semua profil yang belajar tetap mencapai 98–100 di H60, jadi ambang ini menambah sasaran, bukan membuat UAS sulit bagi pemain yang rajin.
- **Tes:** 411 tes EditMode lolos. Play Mode: 84/100 dan 100/82 gagal, 85/83 lulus.

---

## 35. Ajakan yang Diterima Menambah J (25 Desember 2026)

- **Masalah:** pada ajakan EV-02g dan 1410–1412, `DECLINE_SOFT_PROMISE` bisa menambah J, sedangkan menerima dan datang tidak. Pemain yang selalu datang justru lebih sulit mencapai E1.
- **Aturan baru:** ajakan yang dijalani dicatat sebagai janji yang ditepati (J +1, GX +5). 1410 dan event 106 (outing EV-02g) memakai `CREATE_PROMISE:104` sebelum `APPLY_ACTIVITY`; 1411 dan 1412 mencatatnya saat aktivitas paksa dijalankan. Batal karena Sakit atau Burnout tetap tanpa penalti.
- **Janji ganda:** `PromiseManager.CreatePromise` sekarang memperbarui tenggat janji aktif ke NPC yang sama, seperti di simulator. Dulu game menumpuk dua baris.
- **Jalur cadangan `APPLY_ACTIVITY`** (mis. outing saat Burnout) sekarang ikut menepati janji, di game dan simulator.
- **Bug lama yang ditemukan:** aktivitas paksa yang belum bisa jalan (UR-01 yang tertunda ke siang) menahan ajakan malam yang sudah diterima, dan keduanya berbagi satu flag pendamping. `TryFindRunnableForcedActivity` melewati yang belum bisa jalan; nilai flag sekarang menyimpan pendampingnya. Simpanan lama tetap terbaca.

### 35.1 Ekspor (`Analytics/2026-12-25-janji-ajakan/`, dibanding `2026-12-24-ambang-uas/`)

| Profil | J | Ending |
|---|---|---|
| Balanced | 10 → 11 | E1 |
| CasualBalanced | 8 → 9 | E1 |
| PureSocial | 5 → 10 | E3 |
| FocusNpc_104 | 6 → 7 | E2 |
| FocusNpc_102 | 3 → 4 | E2 |
| PureAcademic, Penyendiri | 1 (tetap) | E3 |

Tidak ada ending yang berubah. Selain J, yang berubah hanya Guanxi Edelweiss dan rata-rata Guanxi. **Folder ini menggantikan `2026-12-24-ambang-uas/` untuk angka Bab 4.**

- **Tes:** 413 tes EditMode lolos, termasuk dua tes baru. Play Mode: 1410 diterima, 1411 batal karena Sakit, 1411 dijalani saat UR-01 tertunda, dan jalur cadangan outing.

---

## 36. Pilihan Dialog yang Dibuka Bahasa dan Etika (25 Desember 2026)

- **Masalah:** opsi bersyarat disembunyikan bila stat kurang, jadi pemain tidak tahu Bahasa dan Etika membuka sesuatu. Sesudah Hari 13 juga hampir tidak ada opsi yang memakai kedua stat itu.
- **Tampilan:** opsi berlabel `[Bahasa]` atau `[Etika]` yang syaratnya belum terpenuhi tetap tampil, redup, dengan label "Terkunci · Etika 20/25", dan tidak bisa dipilih. Opsi dengan syarat lain (Guanxi, flag, kenal tokoh) tetap disembunyikan seperti semula.
- **Cara menambah:** awali `option_text` dengan `[Bahasa]` atau `[Etika]` dan isi `condition_expr` dengan `LP >= @kunci` atau `CE >= @kunci`. Node itu harus tetap punya minimal satu opsi tanpa syarat.

| Event | Hari | Pilihan baru | Syarat | Flag |
|---|---|---|---|---|
| 1494 Xiang Bai tertidur | 26–29 | Menjaga supaya tidak ada yang mengetuk | Etika 25 | `dr_xb1_pergi` (dibaca ST-XB1) |
| 1493 Tiga permintaan | 37–41 | Menjadi alasan supaya Haoran bisa mundur | Etika 25 | `dr_lh2_tanya` (dibaca ST-LH2) |
| 1478 Halte | 40 | Bertanya nomor bus | Bahasa 25 | `mn35_bahasa` |
| 1479 Kurir | 41 | Meminta kurir menaruh di lobi | Bahasa 25 | `mn41_bahasa` |
| 1480 Pos paket | 47 | Bertanya letak rak | Bahasa 25 | `mn47_bahasa` |
| 1473 Bibi asrama | 49 | Mengangkatkan ember | Etika 25 | `mn49_bantu` |
| 1481 Pedagang | 51 | Memesan sesuai selera | Bahasa 25 | `mn51_bahasa` |

- **Tanpa efek angka**, sesuai aturan event minor dan pintu arc. Imbalannya adegan yang berbeda.
- **Bab 4 tidak berubah:** bot simulasi tidak memilih opsi baru ini, dan ekspor ulang ke `Analytics/2026-12-25-janji-ajakan/` identik di 15 berkas.
- **Tes:** 414 tes EditMode lolos. Tes pintu arc sekarang mengharapkan 20 opsi, bukan 18. Di Play Mode, ketujuh opsi dicek pada stat 24 (terkunci) dan 25 (terbuka).

---

## 37. Mengisi Hari Kosong (25 Desember 2026)

- **Masalah:** di paruh kedua ada hari yang hanya berisi rutinitas. Dari 7 profil simulasi, tidak ada event sama sekali di Hari 21 (7 profil), 52 (6), 48 (5), 42 dan 43 (4).
- **Isi baru:** lima event kecil. Di tiap event dua hal yang sama-sama layak berebut satu blok, dan ada satu pilihan netral. Naskah: `events/ev1484_hari_kosong.md`; seed: `ev1484_hari_kosong_v1.sql` (node dan opsi 16330–16399, 16480–16499).

| Event | Hari | Yang berebut (berteman) | Yang berebut (tanpa teman) |
|---|---|---|---|
| 1467 Pangsit di Lobi | 21 Siang | Membungkus pangsit dengan bibi asrama / belajar | sama |
| 1484 Dua Kursi | 42 Siang | Makan dengan Haoran / dengan Yang Mei | Belajar / istirahat |
| 1485 Belum Rapi | 43 Siang | Menemani Edelweiss / merapikan proyek | Istirahat / merapikan proyek |
| 1486 Dua Layar | 48 Malam | Telepon keluarga / lari dengan Yang Mei | Telepon keluarga / latihan UAS |
| 1487 Dua Tumpukan | 52 Malam | Main dengan Haoran / belajar dengan Edelweiss | Materi kuliah / kosakata |

- **Tanpa angka baru:** efeknya aktivitas katalog yang sudah ada. Bila hanya kenal sebagian tokoh, ajakannya berebut dengan rencana Devano sendiri.
- **Perbaikan mesin:**
  - Event kecil yang memakan blok tidak lagi bisa disusul event lain di blok yang sama (`EventManager`, `SimEventRunner`).
  - Ajakan yang sudah diterima dan pesan tertunda tetap berjalan sesudah event yang tidak memakan blok. Dulu di game keduanya mundur ke hari berikutnya, sedangkan simulator sudah benar.
- **Perbaikan teks lama:** node 15536 (UAS hari pertama, Hari 54) berbunyi "Sepuluh hari lagi.", padahal ujian mulai hari itu. Sekarang "Ujian pertama hari ini."
- **Bab 4 tidak berubah:** bot memilih opsi netral. Ekspor ulang ke `Analytics/2026-12-25-janji-ajakan/` hanya berbeda di kolom `Actions` (39 sel); ringkasan, metrik, dan regresi identik.
- **Uji kepekaan** (bot dipaksa mengambil pilihan yang berisi): tidak ada kemacetan, kelulusan UTS tetap. Perubahan terbesar: Bahasa Penyendiri 32 → 28 dengan burnout 1 → 2, Balanced sakit 0 → 2.
- **Tes:** 420 tes EditMode lolos. Play Mode: 30 jalur (5 event × berteman/tidak × 3 pilihan), ajakan malam yang sudah diterima, dan panjang teks semua dialog.
- **Belum dicek:** bahasa Mandarin belum dibaca penutur asli. Gambar bibi asrama (`Assets/Character/Minor/Ayi_Dorm.png`) dirujuk oleh basis data tetapi berkasnya belum ada, jadi ia tampil tanpa potret.

---

## 38. Batas Pemulihan Tidur (25 Desember 2026)

- **Masalah:** Fisik dan Mental profil seimbang penuh (≥ 95) selama 23 dari 60 hari. Pemain yang selalu tidur awal penuh 45 hari, tanpa risiko.
- **Koreksi:** 44 malam tidur awal di profil Balanced adalah jadwal tetap bot, bukan bukti bahwa tidur awal paling menguntungkan. Uji dengan pemain simulasi yang memutuskan sendiri tiap malam (salinan simulator, tidak masuk proyek) menunjukkan aturan lama sudah adil bagi yang tidur saat lelah: 30 malam tidur, burnout 0.
- **Aturan baru:** tidur malam, awal maupun larut, berhenti di `sleep_recover_cap` = 90 (`ActivityRules.SleepGain`, dipakai gim, simulator, dan pratinjau). Angka +30/+25 dan +8/+1 tetap. Tidur siang, istirahat akhir pekan, aktivitas sosial, dan pemulihan darurat Burnout tidak dibatasi.

| Alternatif yang diuji | Alasan ditolak |
|---|---|
| Tidur beruntun makin kurang memulihkan (18/12) | Pemain yang selalu tidur malah burnout 3 kali |
| Batas 85 atau 80 | Balanced mulai sakit 1–2 kali |
| Begadang lebih ringan (12/5) | Ending PureSocial berubah E3 → E2; gaya main ekstrem makin aman |

| Pemain simulasi (malam tidur awal) | Hari penuh | Burnout |
|---|---|---|
| Selalu tidur awal (56) | 45 → 8 | 0 → 0 |
| Tidur saat Mental < 60 atau Fisik < 50 (30) | 5 → 1 | 0 → 0 |
| Tidak pernah tidur awal (0) | 1 → 1 | 13 → 14 |

- **Tampilan:** tombol Tidur Lebih Awal menampilkan pemulihan yang benar-benar didapat, atau "Sudah bugar" bila nol. Saat Burnout, pratinjaunya sekarang menampilkan angka darurat (+25/+45, Etika −5, Teori −2); dulu angka tidur biasa. Petunjuk Hari 2 dan deskripsi aktivitas disesuaikan.

### 38.1 Ekspor (`Analytics/2026-12-25-batas-tidur/`, dibanding `2026-12-25-janji-ajakan/`)

| Profil | Hari penuh | Rata-rata Fisik | Rata-rata Mental | Perubahan lain |
|---|---|---|---|---|
| Balanced | 23 → 5 | 90 → 82 | 85 → 80 | – |
| CasualBalanced | 24 → 5 | 90 → 82 | 86 → 78 | – |
| FocusNpc_104 | 25 → 7 | 91 → 84 | 84 → 77 | Etika 83 → 77 |
| FocusNpc_102 | 21 → 7 | 91 → 85 | 79 → 75 | Bahasa 42 → 40, Etika 67 → 65, Guanxi Haoran 84 → 80 |
| Penyendiri | 9 → 0 | 92 → 85 | 62 → 60 | Bahasa 32 → 30, Brain Fog 22 → 23 hari |
| PureAcademic, PureSocial | 0 → 0 | tetap | tetap | – |

Ending, J, kelulusan UTS/UAS, jumlah burnout, dan rumor tidak berubah di ketujuh profil. Folder ini menggantikan `2026-12-25-janji-ajakan/` untuk angka Bab 4, dan sejak itu digantikan lagi oleh ekspor di bagian 42. Bahasa Penyendiri (30) sekarang tepat di batas bawah target 30–45.

- **Yang belum selesai:** pemain yang selalu tidur awal masih bisa mencapai E1. Biayanya ada di nilai UTS (57 dibanding 77) dan Bahasa (22 dibanding 32), dan keduanya belum memengaruhi ending.
- **Tes:** satu tes baru (batas 89/90/91, awal dan larut, pratinjau sama dengan hasil, Burnout). Play Mode: pratinjau, pemulihan, dan satu malam penuh sampai pagi berikutnya.

---

## 39. Pilihan Dialog yang Jawabannya Terlalu Jelas (25 Desember 2026)

- **Masalah:** dari 68 titik pilihan aktif yang jawabannya berbeda angka, 47 hanya punya satu jawaban yang tidak kalah di angka mana pun.
- **Perubahan:** angka 32 jawaban di 23 titik. Tidak ada teks, syarat, flag, kunci config, atau aturan ending yang berubah, dan tidak ada hukuman baru.
- **Pola:** Guanxi untuk jawaban yang paling mengakrabkan, Etika +1 untuk yang menjaga muka atau menghormati batas, Bahasa +1 untuk yang memakai atau mempelajari Mandarin, Mental +3 untuk yang melegakan.

| Titik pilihan | Sebelum | Sesudah |
|---|---|---|
| Hanya satu jawaban terbaik | 47 | 27 |
| Dua jawaban atau lebih sama-sama terbaik | 16 | 15 |
| Setiap jawaban punya kelebihan sendiri | 5 | 26 |

- **27 yang dibiarkan** adalah pelajaran adegan (misalnya tidak membantah dosen di depan umum), punya akibat di luar angka (janji, cabang berikutnya), atau hadiah pilihan sebelumnya. Dua di antaranya (15032, 15566) hanya begitu bila Bahasa pemain belum cukup untuk melihat opsi Mandarin.
- **Dibatalkan setelah dicek ke naskah:** memindahkan Etika ke jawaban "pergi" di EA2 (naskah menyebut menemani sebagai jawaban yang benar), dan Fisik −5 untuk membawa kardus di EA1 (kardusnya kecil dan mereka naik lift).
- **Cara menghitung:** hanya angka langsung di opsi, akibat `response_code`, `ADD_GX`, dan stok camilan. Waktu, janji, dan akibat tertunda tidak dihitung.
- **Data:** 14 seed dan `game_database.db`. `delta_mh` dan `delta_theory` di seed Hari 4, Hari 6, dan XB1 ditulis sebagai `UPDATE` di akhir berkas karena kolomnya tidak ada di `INSERT`-nya. Tabel efek di 14 naskah event sudah disesuaikan.
- **Simulasi 60 hari** (salinan simulator, bukan ekspor resmi): kelulusan UTS/UAS dan ending ketujuh profil tetap.

| Profil | Bahasa | Teori/Praktik UTS |
|---|---|---|
| Balanced | 32 → 34 | 58/55 → 59/57 |
| CasualBalanced | 38 → 38 | 58/55 → 59/57 |
| Penyendiri | 30 → 30 | 77/83 → 82/77 |
| PureAcademic | 55 → 53 | 86/87 → 86/84 |
| PureSocial | 33 → 34 | 11/31 → 11/31 |

- **Perlu diperhatikan:** Brain Fog PureSocial naik dari 4 ke 5 hari, tepat di batas target. Data Bab 4 sudah diekspor ulang; lihat bagian 42.
- **Tes:** `KeseimbanganPilihanTests` gagal bila ada titik baru dengan satu jawaban terbaik di luar daftar yang disengaja. Dua tes lama disesuaikan (jalur penuh Hari 6 dan kombinasi LH1).

---

## 40. Gagal Ujian yang Terasa: Surat ke Kampus Asal (25 Desember 2026)

- **Masalah:** saat gagal UTS, Xiang Bai mengancam pemulangan lebih awal di Hari 60, tetapi ancaman itu tidak pernah dibahas lagi. Gagal UAS hanya menambah tiga baris teks.
- **Perubahan:** ancamannya diganti surat ke kampus asal. Aturan, angka, dan syarat ending tidak berubah.

| UTS | UAS | Hari 60 | Sesudahnya |
|---|---|---|---|
| Lulus | Lulus | Seperti semula | Seperti semula |
| Gagal | Lulus | Surat diberi baris kedua dan tidak jadi dikirim | Seperti semula |
| Lulus | Gagal | Xiang Bai bertanya sejak minggu mana Devano tertinggal | Epilog Jumat "terlewat" (Xiang Bai, Haoran) dan malam terakhir berubah |
| Gagal | Gagal | Surat dikirim lewat satu tombol yang ditekan pemain | Epilog Jumat "terlewat" (Xiang Bai, Haoran) dan malam terakhir berubah |

- **Flag:** `uts_lulus` (opsi 5021) dan `uts_gagal` (opsi 5031), ditulis di `event_engine_v1.sql` bagian 10b. Simpanan lama tanpa kedua flag memutar adegan seperti semula. `ms5b_surat_dibaca` hanya penanda.
- **Pengingat:** MS4 (node 17137, 17161–17163), XB2 (19040–19041), dan fallback XB2 (19092–19093).
- **Hari 60 sampai malam terakhir:** 28 node di 19300–19327 dan opsi 17409, di `st_ms5b_epilog_v1.sql`.
- **Tanggal ujian di MS4 dibetulkan:** UAS mulai Jumat pekan depan (H54), bukan Jumat pekan yang sama. 周五 → 下周五, tenggatnya 周四 → 下周四, dan hari presentasi di rencana Tunda menjadi Selasa, 10 November.
- **Urutan "Terapkan Semua Seed" dibetulkan:** `ev1484` sekarang sesudah `st_ms1`. Sebelumnya `DELETE` milik `st_ms1` menghapus 20 node dan 7 opsi event 1486 dan 1487. Tes `TerapkanSemuaSeed_IsiDatabaseTetap` menjaga urutan ini.
- **Nilai UTS di XB1 (H31–33) dibetulkan:** node 18701 sekarang membaca hasil UTS yang tercatat. Sebelumnya membaca AT/AP saat itu, sehingga pemain yang gagal tipis lalu belajar bisa melihat nilainya "Cukup". Simpanan lama tetap memakai AT/AP.
- **Ikut berubah:** lima pesan Tongxin di event 1484, 1486, dan 1487 (node 16353, 16355, 16393, 16488, 16490) sekarang menampilkan potret pengirimnya, sesuai aturan `character_sprites_v1.sql`.
- **Data Bab 4:** tidak terpengaruh oleh nomor ini; simulator tidak memutar adegan Hari 60. Simulator selalu mencatat `uts_lulus` karena alurnya selalu lewat node 5002, termasuk pada profil yang gagal UTS. Catatan itu hanya memilih teks, jadi kelulusan di laporan tetap dibaca dari hasil hitungan, bukan dari flag ini.
- **Perlu divalidasi:** kalimat Mandarin baru oleh penutur asli. Surat ke kampus asal, tombol 本人已阅读, dan semester yang tidak diakui adalah asumsi cerita, bukan fakta.
- **Tes:** keempat kombinasi UTS × UAS, simpanan lama, simpan-muat dengan manager asli sampai judul ending, pengingat MS4 dan XB2, serta urutan seed.

---

## 41. Pilihan Pemain yang Diingat Lagi (25 Desember 2026)

- **Masalah:** dari 398 catatan pilihan, 249 tidak dibaca oleh `condition_expr` mana pun (sebagian kecil dibaca lewat kode), sehingga pemain tidak pernah melihat bekas pilihannya.
- **Perubahan:** 13 pilihan (26 catatan) dimunculkan lagi lewat 44 baris pendek di epilog, malam terakhir, dan pameran Yang Mei. Naskahnya disetujui Dio. Catatan yang tidak dibaca turun dari 249 menjadi 224; sisanya sengaja dibiarkan sebagai data permainan.
- **Tidak berubah:** nilai, Guanxi, janji, rumor, aturan ending, dan teks lama. Tanpa catatannya, termasuk pada simpanan lama, setiap adegan sama persis seperti sebelumnya.

| Tempat | Pilihan yang diingat | Node |
|---|---|---|
| Pameran Yang Mei (YM3), jalur foto | Berhenti di foto kereta (Hari 6), janji soal foto (YM1) | 18232–18245 |
| Epilog Edelweiss, tuntas | Jawaban soal permen (Hari 0), minta maaf di tangga (Hari 6) | 19328–19337 |
| Epilog Haoran | Cara menolak kakak tingkat (LH2), payung (Hari 53) | 19338–19350 |
| Epilog Yang Mei, tuntas | Buku sketsa yang jatuh (YM1, jalur sketsa) | 19351–19356 |
| Epilog Xiang Bai | Pesan sesudah UTS (XB1), jawaban soal buku catatan (XB2) | 19357–19370 |
| Malam terakhir | Telepon keluarga (Hari 48) | 19371–19373 |
| Ending E2 dan E3 | Ember dan pangsit bibi asrama, kunci 305 (Hari 0) | 19374–19386 |

- **Ikut dibetulkan:** sesudah ember diangkat di Hari 49, bibi asrama "selalu menyapaku lebih dulu", tetapi di E3 dia langsung bertanya "Nama?". Sekarang dia menyapa dulu.
- **Data:** `st_ms5b_epilog_v1.sql`, `st_ym3_pameran_v1.sql`, dan `game_database.db`. 73 node baru (29 di antaranya percabangan), dan 21 node lama hanya berubah sambungannya.
- **Data Bab 4:** tidak terpengaruh; baris baru tidak mengubah angka apa pun.
- **Perlu divalidasi:** 都对吗？, 韭菜鸡蛋。, dan 没有猪油。 oleh penutur asli.
- **Tes:** setiap baris diuji dengan dan tanpa catatannya, sisa adegannya harus sama persis, dan setiap nama catatan harus benar-benar disetel oleh sebuah opsi. Tes jumlah node MS5B disesuaikan dari 406 ke 465.

---

## 42. Ekspor Ulang Data Bab 4 (25 Desember 2026)

**Folder `Analytics/2026-12-25-pilihan-dialog/` menggantikan `2026-12-25-batas-tidur/` untuk angka Bab 4.** Ending, kelulusan UTS/UAS, dan level rumor tertinggi tidak berubah di ketujuh profil; softlock tetap 0.

| Profil | Ending | Perubahan dibanding `2026-12-25-batas-tidur/` |
|---|---|---|
| Balanced | E1 | Bahasa 32 → 34, UTS 58/55 → 59/57 |
| CasualBalanced | E1 | Etika 91 → 93 |
| FocusNpc_104 | E2 | J 7 → 6, Guanxi Haoran 15 → 6, Bahasa 41 → 42, Etika 77 → 79 |
| FocusNpc_102 | E2 | J 4 → 3, Etika 65 → 73, Bahasa 40 → 42 |
| PureAcademic | E3 | Bahasa 55 → 53, burnout 40 → 39, UTS 86/87 → 86/84 |
| PureSocial | E3 | J 10 → 9, Brain Fog 4 → 5 hari, Bahasa 33 → 34, Etika 30 → 27 |
| Penyendiri | E3 | UTS 73/79 → 82/77, Brain Fog 23 → 26 hari, rumor level 2 H26 → H34, meledak H38 → H46 |

- **Sumber perubahan:** penyeimbangan pilihan dialog (bagian 39) dan perbaikan syarat peringatan Edelweiss (event 4). Pengaruh keduanya tidak dipisahkan. Bagian 40 dan 41 tidak mengubah angka simulasi.
- **Tepat di batas target:** Brain Fog PureSocial (5 hari) dan Bahasa Penyendiri (30).
- **Isi folder:** 15 berkas seperti ekspor sebelumnya, ditambah `test_results_editmode.xml` (486 dari 486 tes lolos). Keempat CSV survei dihitung ulang oleh tes dan hasilnya sama persis.
- **Kode:** hanya folder tujuan dan judul laporan di `RevisiSosialSimulationExport.cs`.
