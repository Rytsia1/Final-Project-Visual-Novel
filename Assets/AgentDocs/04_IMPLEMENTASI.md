# 04 — Rencana Implementasi

Semua path relatif terhadap folder `Assets/`.

## Kondisi kode sekarang (baca dulu file-file ini)

| File | Yang relevan |
|---|---|
| `Scripts/Core/GameManager.cs` | `TimeBlock`, `IsWorkday()`, `GeserWaktu()`, `EksekusiKelasWajib()` (hardcode PH −15, MH −20, AT +10, AP +5), `EvaluasiAkhirHari()`, `EksekusiBurnoutLock()`, `PASS_THEORETICAL = 50`, `PASS_PRACTICAL = 45`, ending hari 60. |
| `Scripts/Core/PlayerStats.cs` | `ModifyStats(...)` — satu-satunya pintu mutasi stat; PH/MH di-clamp 0–100, stat lain hanya `Max(0)`; burnout di PH/MH ≤ 0. |
| `Scripts/Core/BurnoutSystem.cs` | Pemulihan malam tetap +40/+40; pemulihan burnout +50/+50 dengan CE −5, AT −5. |
| `Scripts/Core/SocialManager.cs` | `TambahGuanxi`, `ModifyGuanxi`, `ModifyLoneliness`, `TambahRumor`, `ProsesAkhirHari` (decay, rumor ≥ 80, level 50/80/100), `EvaluasiAffectionState` (30/60/80). |
| `Scripts/UI/ActivityButtonHandler.cs` | 4 tombol hardcode (Kosakata LP +15; Makan Li Haoran; Lapor Dosen; Tidur) + tooltip berangka hardcode. |
| `Scripts/Core/ActivitySimulator.cs` | Hotkey debug (Editor saja), juga berangka hardcode (Alpha1/Alpha2). |
| `Scripts/Debug/BalancingSimulator.cs` | Simulasi 60 hari 3 arketipe, **menduplikasi** angka kelas wajib & pemulihan. |
| `Scripts/Editor/AutomatedBalancingSimulator.cs`, `Scripts/Editor/BalancingAnalyticsWindow.cs` | Alat balancing editor — cek apakah ikut menduplikasi angka. |
| `Scripts/Core/AcademicEvaluationSystem.cs` | UTS hari 30. |
| `Scripts/Core/PhoneOutingManager.cs` | Outing akhir pekan via venue (`tbl_venues`, preferensi NPC). |
| `Scripts/Core/EventManager.cs`, `GameEvent.cs`, `FlagManager.cs` | Event berbasis data (`tbl_game_events`, `tbl_events`). |
| `Scripts/Core/SaveManager.cs` | Simpan/muat slot ke tabel `tbl_save_*`. |
| `Scripts/Core/TelemetryLogger.cs` | `LogActionSnapshot(name)`, `RecordDailySnapshot`, `RecordCriticalEvent`, ekspor CSV. |
| `Scripts/UI/HUDController.cs` | Tombol aktivitas, `ShowPredictiveTooltip(judul, detail)`. |
| `Scripts/Editor/DatabaseMigrationEditor.cs`, `VerticalSliceDatabaseSeeder.cs` | Pola migrasi & seed (menu Editor). |
| `StreamingAssets/game_database.db` | Database runtime. |

## Skema baru

```sql
CREATE TABLE IF NOT EXISTS tbl_activities (
    activity_code      TEXT PRIMARY KEY,          -- 'AK-01', 'SO-02', ...
    activity_name      TEXT NOT NULL,
    category           TEXT NOT NULL,             -- 'Akademik','Sosial','Pemulihan','Urusan','Izin'
    allowed_blocks     TEXT NOT NULL,             -- 'Pagi,Siang,Malam' | 'Quick'
    day_type           TEXT DEFAULT 'Any',        -- 'Workday','Weekend','Any'
    slots_used         INTEGER DEFAULT 1,         -- 0 = aksi cepat, 2 = outing
    ends_day           INTEGER DEFAULT 0,         -- 1 untuk PU-01
    delta_ph INTEGER DEFAULT 0, delta_mh INTEGER DEFAULT 0,
    delta_lang INTEGER DEFAULT 0, delta_etiq INTEGER DEFAULT 0,
    delta_theory INTEGER DEFAULT 0, delta_practice INTEGER DEFAULT 0,
    acad_choice        INTEGER DEFAULT 0,         -- 1 = pemain memilih AT atau AP (AK-03, SO-04)
    delta_guanxi       INTEGER DEFAULT 0,
    guanxi_target      TEXT DEFAULT 'none',       -- 'none','chosen','party','npc:101'
    loneliness_reduction INTEGER DEFAULT 0,
    req_min_lang       INTEGER DEFAULT 0,
    req_min_etiq       INTEGER DEFAULT 0,
    req_min_app        INTEGER DEFAULT 0,
    req_alt            TEXT DEFAULT NULL,         -- 'companion' | 'app_or_lang' | NULL
    req_status         TEXT DEFAULT NULL,         -- 'Sick' untuk UR-04, IZ-*
    req_item           TEXT DEFAULT NULL,         -- 'snack'
    fail_delta_ph INTEGER DEFAULT 0, fail_delta_mh INTEGER DEFAULT 0,
    fail_event_code    TEXT DEFAULT NULL,         -- mis. 'EVT_SALAH_MENU'
    daily_limit        INTEGER DEFAULT 0,         -- 0 = tanpa batas; untuk SO-02 dihitung per NPC
    locked_slot_rule   TEXT DEFAULT NULL,         -- 'workday_pagi' (AK-01), 'tue_thu_siang' (AK-02)
    is_social          INTEGER DEFAULT 0,         -- dihitung sebagai interaksi sosial hari ini
    is_survey_derived  INTEGER DEFAULT 1,
    survey_ref         TEXT,
    description        TEXT,                      -- teks tooltip
    sort_order         INTEGER DEFAULT 100,
    is_enabled         INTEGER DEFAULT 1
);

CREATE TABLE IF NOT EXISTS tbl_balance_config (
    config_key TEXT PRIMARY KEY,
    value      REAL NOT NULL,
    source     TEXT,
    notes      TEXT
);

CREATE TABLE IF NOT EXISTS tbl_promises (
    promise_id    INTEGER PRIMARY KEY AUTOINCREMENT,
    player_id     INTEGER NOT NULL,
    npc_id        INTEGER NOT NULL,
    created_day   INTEGER NOT NULL,
    deadline_day  INTEGER NOT NULL,
    status        INTEGER DEFAULT 0              -- 0 aktif, 1 ditepati, 2 diingkari
);
CREATE TABLE IF NOT EXISTS tbl_save_promises (
    slot_id INTEGER NOT NULL, npc_id INTEGER NOT NULL, created_day INTEGER NOT NULL,
    deadline_day INTEGER NOT NULL, status INTEGER DEFAULT 0
);
```

Kolom tambahan (dengan `ALTER TABLE ... ADD COLUMN` dalam try/catch):
- `tbl_player_stats.app_literacy INTEGER DEFAULT 0` dan `tbl_save_player_stats.app_literacy INTEGER DEFAULT 0`
- `tbl_player_profile.snack_stock INTEGER DEFAULT 5`, `tbl_player_profile.apps_learned TEXT DEFAULT ''`, dan padanannya di `tbl_save_metadata`
- `tbl_dialogue_options.response_code TEXT DEFAULT NULL`

Seed: `Scripts/Editor/Seeds/activities_v1.sql` (25 aktivitas + SO-90) dan `Scripts/Editor/Seeds/balance_config_v1.sql`,
dijalankan dari menu baru **Game Database/Terapkan Migrasi Aktivitas Survei (v1)** di `DatabaseMigrationEditor`
(atau file editor baru dengan pola yang sama). Migrasi membuat backup DB lebih dulu.

## Kelas baru (logika murni di `Scripts/Core/Simulation/`)

| Kelas | Tanggung jawab |
|---|---|
| `ActivityDefinition` | POCO satu baris `tbl_activities`. |
| `BalanceConfig` | Cache `tbl_balance_config` → `float Get(key, fallback)`; log warning bila memakai fallback. Menyediakan nilai turunan (pengali kalender, penalti Tongxin, Δ menolak) dihitung dari `*_pct` dengan rumus di `03`. |
| `SimState` | Snapshot stat pemain + relasi + hari/blok + inventori (snack, apps). Dipakai bersama gameplay & simulator. |
| `StatusEffects` | `static Flags Evaluate(ph, mh, cfg)` → BrainFog / Homesick / Sick / Withdrawn / Burnout. |
| `CalendarModifiers` | `static (float mhAcad, float mhAll, float phAll) For(day, cfg)` — aturan "ambil pengali terbesar". |
| `ActivityRules` | `Availability Check(def, state, npcId)` → boleh/tidak + alasan (untuk tombol abu-abu & tooltip). `ActivityOutcome Resolve(def, state, npcId, choice)` → delta final setelah status, kalender, gerbang, canggung, Brain Fog; termasuk sukses/gagal. **Tanpa efek samping.** |
| `EtiquetteRules` | Hitung penalti penyusun pesan Tongxin dan Δ respons menolak. |

## Kelas baru (Unity, `Scripts/Core/`)

| Kelas | Tanggung jawab |
|---|---|
| `ActivityCatalog` (singleton) | Muat `tbl_activities` sekali saat start (setelah `DatabaseManager` siap). |
| `ActivityExecutor` (singleton) | `bool TryExecute(code, npcId = 0, choice = null)`: bangun `SimState` dari runtime → `ActivityRules.Check` → `Resolve` → terapkan lewat **satu** panggilan `PlayerStats.ModifyStats` + `SocialManager` → update inventori → `TelemetryLogger.LogActionSnapshot(code)` → event gagal bila ada → `GeserWaktu()` sesuai `slots_used` / akhiri hari bila `ends_day`. |

Dengan begitu `BalancingSimulator` cukup memanggil `ActivityRules.Resolve` di atas `SimState` (headless, cepat)
atau `ActivityExecutor` (mode realistis) — keduanya memakai aturan yang sama.

## Titik integrasi dengan kode lama

1. `GameManager.EksekusiKelasWajib()` → `ActivityExecutor.TryExecute("AK-01")`. Bila status Sakit: jangan jalankan
   kelas; tampilkan pilihan IZ-01/02/03.
2. Jadwal lab: Siang Selasa & Kamis terkunci ke AK-02 (hari ke-2 dan ke-4 tiap minggu, `(currentDay-1)%7 ∈ {1,3}`).
   Terapkan lewat `locked_slot_rule`, bukan `if` baru di `GameManager`.
3. `BurnoutSystem.ApplyOvernightRecovery()` → terima parameter `bool sleptEarly`. `EvaluasiAkhirHari` dipanggil dari
   tombol Tidur → `true`; dari `GeserWaktu()` setelah aktivitas Malam → `false`. Angka dari config. Perilaku
   pemulihan burnout darurat dipertahankan, angkanya pindah ke config.
4. Di `EvaluasiAkhirHari`, sebelum `SocialManager.ProsesAkhirHari()`: terapkan MH −5 bila tidak ada interaksi sosial
   hari ini; terapkan loneliness tambahan bila Menarik Diri; proses tenggat `tbl_promises`.
5. `SocialManager.ProsesAkhirHari()` → ambang dari config (`03` bagian C), efek "canggung" & "berhenti mengajak"
   diekspos sebagai query (`IsAwkward(npcId)`, `StopsInviting(npcId)`) untuk dipakai `ActivityRules` dan sistem event.
6. `ActivityButtonHandler`: keempat tombol lama memanggil `ActivityExecutor` (Kosakata → AK-04, Makan → SO-01 dengan
   NPC 102 sampai pemilih NPC ada, Lapor Dosen → SO-90 lalu alur lama, Tidur → PU-01). Tooltip dirakit dari
   `ActivityRules.Check/Resolve` (tampilkan angka **setelah** modifier, dan alasan bila terkunci).
7. `ActivitySimulator` hotkey Alpha1/Alpha2 → `ActivityExecutor` juga, agar tidak ada angka ganda.
8. `AcademicEvaluationSystem`: terapkan penalti "ketinggalan info" (loneliness ≥ 75) dan biaya AK-06 saat UTS.
9. `PhoneOutingManager.AjakHangout`: ambil nilai dasar dari SO-07, lalu modifier venue yang sudah ada.
10. `SaveManager`: kolom & tabel baru ikut disimpan, dimuat, dan dihapus.
11. `DialogueManager`: bila opsi punya `response_code`, tambahkan Δ GX dari config (dan buat janji untuk
    `DECLINE_SOFT_PROMISE`).
12. `TelemetryLogger`: nama aktivitas = `activity_code`, tambahkan kolom/detil status efek aktif & pengali kalender
    agar Bab 4 (Balancing Analysis) bisa membaca penyebab perubahan stat.

## Fase kerja (selesaikan dan laporkan per fase)

| Fase | Isi | Selesai bila |
|---|---|---|
| 0 | Baca kode, backup DB, catat temuan yang bertentangan dengan dokumen ini. | Ringkasan temuan di laporan. |
| 1 | Skema, migrasi, seed v1, `BalanceConfig`, `ActivityCatalog`. | Migrasi idempoten; 26 baris aktivitas termuat. |
| 2 | Logika murni (`StatusEffects`, `CalendarModifiers`, `ActivityRules`, `EtiquetteRules`) + tes EditMode. | Tes mencakup setiap aturan di `01`–`03`. |
| 3 | `ActivityExecutor` + integrasi titik 1–7 dan 10. | Gameplay lama tetap bisa dimainkan hari 1–7 tanpa error; tidak ada angka hardcode tersisa di file-file itu. |
| 4 | UI: menu aktivitas dinamis per blok (tombol dari katalog, abu-abu + alasan bila terkunci), pemilih NPC, label status efek, tier HSK. Ikuti pola `Scripts/Editor/IngameSceneBuilder.cs` / `CanvasHierarchyBuilder.cs` untuk membangun hierarki. | Semua 25 aktivitas bisa dipicu dari UI di blok yang sah. |
| 5 | Penyusun pesan Tongxin (SO-02/IZ-01), janji (Q11), event UR-01 minggu 1, event salah menu — node dialog placeholder `[TODO-NARASI]`. Integrasi titik 8, 9, 11, 12. | Alur Sakit → izin → berobat bisa dimainkan ujung ke ujung. |
| 6 | Balancing (`05`). | Ketiga arketipe memenuhi target; laporan berisi tabel hasil. |

Jangan lompat ke fase berikutnya bila fase sebelumnya merusak alur lama; perbaiki dulu.
