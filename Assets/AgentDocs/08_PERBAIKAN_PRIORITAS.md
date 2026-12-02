# 08 — Perbaikan Prioritas (kerjakan sebelum Fase 7)

Lima masalah di bawah ditemukan saat merancang sistem event (`07_EVENT.md`). Semuanya bisa diperbaiki
tanpa menunggu mesin event Fase 7 selesai, dan dua di antaranya (unsur acak dan ID responden) berisiko
langsung ditanyakan penguji. Kerjakan dokumen ini dulu, laporkan, baru lanjut ke Fase 7.

| # | Masalah | Kenapa penting |
|---|---|---|
| P1 | Masih ada unsur acak (`UnityEngine.Random`) di cuaca, sapaan pagi, dan dialog kasual | Proposal mengklaim parameter "tidak dibuat secara acak". Hasil uji juga tidak bisa diulang |
| P2 | Gerbang naskah Hari 4 dan Hari 6 ditulis angka mati (`LP >= 10`, dst.) | Fase 6 mengubah `AK-04 delta_lang` 5 → 2. Gerbang dihitung dengan angka lama, jalur Mandarin hampir tidak pernah terbuka |
| P3 | Event lama bertentangan dengan naskah | Yang Mei "bertemu pertama" di Hari 1 padahal naskah Hari 4 adalah pertemuan pertama; ada dua ajakan untuk Sabtu yang sama |
| P4 | Izin tinggal bisa tidak pernah selesai | Pemain yang tidak mengurus UR-01 hanya kena penalti di hari 7, lalu tanpa izin sampai hari 60 |
| P5 | Cerita salah menu dikutip sebagai R01 | Di `Data_Bersih`, cerita rice bowl ayam / braised pork ada di baris **R10** |

Aturan di `README.md` tetap berlaku: tanpa angka gameplay di C#, logika inti murni C# dan dipakai bersama
gameplay + simulator, migrasi idempoten, kolom baru ikut tabel save, jangan menulis narasi baru, jangan
menghapus file/tabel/baris.

Teks dialog yang dikutip di dokumen ini **berasal dari naskah Dio** (dokumen EV-01 dan EV-02). Salin apa
adanya. Itu bukan narasi baru.

---

## 0. Skema bersama (kerjakan pertama)

Tambahan ini juga dipakai `07_EVENT.md`. Namanya sengaja sama agar Fase 7 tinggal melanjutkan.

**`tbl_events` dan cerminnya `tbl_game_events`:**

```sql
ALTER TABLE tbl_events ADD COLUMN is_enabled INTEGER NOT NULL DEFAULT 1;
ALTER TABLE tbl_events ADD COLUMN condition_expr TEXT DEFAULT '';
ALTER TABLE tbl_events ADD COLUMN on_complete_action TEXT DEFAULT '';
```

(masing-masing dalam `try { } catch { }`, pola `DatabaseMigrationEditor`). `tbl_game_events` cukup
`is_enabled` agar cerminnya konsisten.

**`EventManager`:**

1. Query kandidat ditambah `AND is_enabled = 1`.
2. Setelah 14 kondisi lama lolos, evaluasi `condition_expr` dengan `DialogueConditionEvaluator`. Kosong = lolos.
   `EventEvaluationContext` perlu menyediakan `DialogueConditionContext` (atau dikonversi), termasuk hari.
3. Di `CompleteEvent`, jalankan `on_complete_action` lewat kelas baru `EventActionRunner`. Untuk dokumen ini
   cukup empat aksi (daftar lengkap di `07` bagian 5.2):

| Aksi | Arti |
|---|---|
| `ADD_GX:<npcId>:<n atau @kunci>` | `SocialManager.ModifyGuanxi` |
| `ADD_STAT:<MH\|PH\|LP\|CE>:<n atau @kunci>` | `PlayerStats.ModifyStats` |
| `SET_FLAG:<nama>=<nilai>` | `FlagManager.SetFlag` |
| `FORCE_ACTIVITY_NEXT_BLOCK:<kode>:companion=<npcId>` | Pasang flag `forced_activity_pending=<kode>` + pendamping; lihat P4 |

Beberapa aksi dipisah `;`. Parsing murni C# (bisa diuji EditMode); pemanggilan manager di lapisan runtime.

**`DialogueConditionEvaluator`:**

- Sisi kanan perbandingan boleh `@kunci` → nilai dari `tbl_balance_config` (lewat `BalanceConfig`). Kunci
  tidak ada = `Debug.LogWarning` + kondisi dianggap **gagal** (jangan diam-diam lolos).
- Atom baru `DAY` (hari sekarang). `DialogueConditionContext` diberi field `day`.
- `DialogueConditionContext.CreateFromRuntime` mengisi `day` dari `GameManager`.

Tes EditMode untuk evaluator: `LP >= @kunci` lolos/gagal di batas (BVA: kunci−1, kunci, kunci+1),
`DAY > @admin_deadline_day`, kunci tidak ada → gagal + warning, dan semua tes evaluator lama tetap lulus.

---

## P1. Hapus unsur acak

### P1.1 Cuaca: kalender tetap

Tabel baru:

```sql
CREATE TABLE IF NOT EXISTS tbl_weather_calendar (
  day INTEGER PRIMARY KEY,
  weather TEXT NOT NULL   -- 'Cerah' | 'Berawan' | 'HujanBadai' (sama dengan enum WeatherState)
);
```

Seed (`Scripts/Editor/Seeds/weather_calendar_v1.sql`, `INSERT OR REPLACE`). Proporsinya sama dengan roll lama
(60% / 25% / 15% dari 60 hari = 36 / 15 / 9):

- **HujanBadai (9):** 12, 19, 23, 33, 38, 44, 49, 53, 57
- **Berawan (15):** 3, 6, 9, 14, 17, 21, 26, 28, 31, 35, 40, 42, 47, 51, 55
- **Cerah (36):** semua hari lain

Pertimbangan penempatan (catat di laporan, Dio boleh mengubah):
- Hari 1–11 tanpa badai: minggu pertama sudah padat event, dan event 1003 (badai di perpustakaan, NPC Yang Mei)
  tidak masuk akal sebelum Yang Mei dikenal (P3).
- Hari 6 **Berawan**: naskah Hari 6 punya adegan "MENDUNG" dan hujan turun di akhir outing. Berawan cocok,
  sedangkan HujanBadai akan memicu event 1003 di malam yang sama.
- Hari 15 (festival) dan 45 (open house) Cerah.

`WeatherSystem.RollDailyWeather()` diganti `WeatherSystem.GetWeatherForDay(int day)` yang membaca tabel.
Hari di luar tabel → `Cerah` + warning. Nama method lama boleh dipertahankan sebagai pembungkus `[Obsolete]`.
Efek cuaca yang sudah ada (flag `weather_thunderstorm`, venue outing, dsb.) **tidak diubah**, hanya sumbernya.
Tabel ini data konten, bukan state pemain, jadi **tidak** perlu tabel save.

### P1.2 Sapaan pagi (`MorningGreetingManager`)

- Baris 80: pilih NPC dengan Guanxi tertinggi; seri → `npc_id` terkecil. Hapus `Random.Range`.
- Baris 108: pilih baris sapaan `matchingRows[(currentDay - 1) % matchingRows.Count]`, dengan `matchingRows`
  diurutkan berdasarkan kunci utama tabelnya (tambahkan `ORDER BY` di query).

### P1.3 Dialog kasual (`RelationshipProgressionManager` baris 251)

Ganti dengan indeks `(currentDay + npcId) % dt.Rows.Count`, query diberi `ORDER BY node_id`.

### P1.4 Sapu bersih

`grep` seluruh `Assets/Scripts` untuk `UnityEngine.Random`, `Random.Range`, `Random.value`, `System.Random`,
`new Random(`. Semua pemakaian di kode **runtime** diganti dengan aturan deterministik serupa dan dicatat di
laporan. Pemakaian di `Scripts/Editor` boleh tetap bila tidak memengaruhi gameplay atau hasil simulator; bila
memengaruhi simulator, beri seed tetap dan catat.

### Tes P1

- `Determinism_SameArchetypeTwice_IdenticalTelemetry`: jalankan `HeadlessSimulationRunner` dua kali dengan
  arketipe sama → CSV telemetri identik baris per baris.
- `WeatherCalendar_ProportionAndCoverage`: 60 baris, hari 1–60 lengkap, hitungan 36/15/9.
- `MorningGreeting_TieBreak`: dua NPC Guanxi sama → `npc_id` terkecil terpilih.

---

## P2. Gerbang naskah dari config

### P2.1 Kunci config baru (`balance_config_v1.sql` + `BalanceConfig`)

| Kunci | Nilai sekarang | Rumus (dihitung `BalanceConfig` saat dimuat) | Kolom `source` |
|---|---|---|---|
| `gate_d4_lp` | 9 | `start_lp + 2 × delta_lang(AK-04)` | `Naskah Hari 4: "LP ≥ 10 bisa dicapai dengan dua sesi kosakata penuh" (dihitung ulang setelah Fase 6)` |
| `gate_d4_ce` | 15 | `start_ce + delta_etiq(SO-01)` | `Naskah Hari 4: "CE ≥ 15 butuh minimal satu aktivitas makan bersama"` |
| `gate_d6_ce_high` | 25 | — (angka naskah, belum ada rumus) | `Naskah Hari 6, keputusan Dio` |

Nilai di tabel adalah fallback. `BalanceConfig` menghitung `gate_d4_lp` dan `gate_d4_ce` dari kunci sumbernya
(`start_lp`, `start_ce`, baris AK-04 dan SO-01 di `tbl_activities`). Jadi bila balancing mengubah AK-04 lagi,
gerbang ikut bergeser dan niat naskah ("dua sesi kosakata") tetap terjaga.

Hari 6 memakai ambang LP yang sama dengan Hari 4 (naskahnya menyalin gerbang Hari 4), jadi keduanya memakai
`gate_d4_lp`.

### P2.2 Ganti ekspresi di node dan opsi

Ini mengubah **kolom `condition_expr` saja**, bukan teks dialog. Ubah di database **dan** di file seed
`day4_dua_wajah.sql` / `day6_kota_lama.sql` (kalau hanya DB, seed ulang akan mengembalikan angka mati).
`day0_prologue.sql` tidak disentuh (tidak punya gerbang angka).

| Ekspresi lama (persis) | Ekspresi baru | Baris | Jumlah |
|---|---|---|---|
| `LP >= 10` | `LP >= @gate_d4_lp` | node 12023, 12029, 12032, 12050, 12086, 12098, 12100, 12106, 12128, 12147, 12151, 12159, 12167, 12171, 12180, 12185, 13042, 13085, 13098, 13102, 13113, 13120, 13151, 13155, 13168, 13184; opsi 12011, 13001 | 26 node + 2 opsi |
| `LP < 10` | `LP < @gate_d4_lp` | opsi 12012 | 1 |
| `CE >= 15` | `CE >= @gate_d4_ce` | node 12020, 12143, 12174; opsi 12007, 12008 | 3 + 2 |
| `CE < 15` | `CE < @gate_d4_ce` | opsi 12009 | 1 |
| `CE >= 25` | `CE >= @gate_d6_ce_high` | node 13030; opsi 13018 | 1 + 1 |
| `LP >= 25` | `LP >= @lp_tier1` | node 13163 | 1 |
| `MH < 40` | `MH < @brainfog_mh_below` | node 12002, 13004 | 2 |

Pakai pencocokan string persis dan bandingkan jumlah baris yang berubah dengan kolom "Jumlah". Bila berbeda,
berhenti dan laporkan (berarti seed sudah berubah sejak 1 Des 2026).

Setelah diganti: `SELECT ... WHERE condition_expr GLOB '*[<>=] [0-9]*'` pada node/opsi Hari 4 dan Hari 6 harus
kosong.

### P2.3 Tes P2

- `Gate_D4_LP_FollowsFormula`: `gate_d4_lp == start_lp + 2 × AK-04.delta_lang`. Ubah `delta_lang` AK-04 di
  config uji → gerbang ikut berubah.
- `Gate_D4_LP_Boundary` (BVA): state LP = gerbang − 1 → jalur Inggris; = gerbang → jalur Mandarin; + 1 → Mandarin.
- `Day4AndDay6NarrativeTests` tetap lulus. Tes yang memakai angka 10/15/25 secara literal diubah membaca kunci
  config, bukan angkanya (catat tes mana yang diubah).

---

## P3. Event lama yang bentrok dengan naskah

### P3.1 Nonaktifkan / perbaiki baris

| `event_id` | Event | Tindakan | Alasan |
|---|---|---|---|
| 101 | Pertemuan Pertama Yang Mei (H1 Pagi) | `is_enabled = 0` | Naskah Hari 4 = pertemuan pertama ("tidak bertemu di Hari 1–3"). `PrepareDay4DuaWajahEvent` juga menginisialisasi relasi 103 di Hari 4 |
| 105 | Ajakan Akhir Pekan Yang Mei (H5 Siang) | `is_enabled = 0` | Naskah EV-02g: yang mengajak Edelweiss, Yang Mei ikut. Diganti event 1126 (P3.3) |
| 102 | Memesan Makanan di Kantin (H2 Siang, `min_lang 25`) | `is_enabled = 0` | LP awal 5 → gerbang 25 mustahil di Hari 2, selalu jalur gagal. Sudah dicakup UR-02 + salah menu |
| 4 | Peringatan Dini Edelweiss | `npc_id` 101 → **104** | Judul dan node 2001 milik Edelweiss; 101 adalah Xiang Bai |
| 1101 | Pengingat Izin Tinggal | **Biarkan aktif** | Sampai EV-01a ditulis di Fase 7, ini satu-satunya pemberitahuan izin tinggal di minggu 1 |

Flag `independence_flag` (diset event 101) tidak dibaca kode mana pun di luar Editor. Cek juga
`condition_expr` dan `req_flag_name` di database; bila ada yang membacanya, laporkan, jangan diubah.

### P3.2 Yang Mei belum dikenal sebelum Hari 4

Menonaktifkan event 101 saja tidak cukup: relasi 103 sudah ada sejak awal dengan Guanxi 20, jadi Yang Mei
tetap bisa dipilih untuk SO-01 di Hari 1. Kode sudah punya konvensi "belum dikenal" = `affection_state < 0`
(`DynamicActivityMenuUI` baris 438). Pakai konvensi itu:

1. Di jalur **game baru** (cari tempat relasi awal diisi/di-reset, mis. `MainMenuController` → reset DB, atau
   seed relasi), relasi 103 diisi `affection_state = -1`.
2. `SocialManager.EvaluasiAffectionState` tidak boleh menaikkan `-1` menjadi ≥ 0. Hanya
   `EnsureOrInitNpcRelation` (dipanggil `PrepareDay4DuaWajahEvent`) yang membuatnya dikenal.
3. `SocialManager.ProsesAkhirHari`: lewati NPC dengan `affection_state < 0` (tanpa decay, tanpa loneliness,
   tanpa rumor). Tanpa ini Yang Mei sudah punya loneliness +15 dan menyumbang rumor sebelum pernah bertemu.
4. `MorningGreetingManager`, pemilih pendamping UR-01 (`DynamicActivityMenuUI` baris 385), dan
   `EventManager` (event dengan `npc_id` yang relasinya < 0) melewati NPC yang belum dikenal.
5. `HeadlessSimulationRunner` memakai aturan yang sama (arketipe tidak boleh memilih 103 sebelum hari 4).
6. Save/load: `affection_state` sudah ikut `tbl_save_npc_relations`; pastikan nilai −1 round-trip.

Li Haoran (102) **tidak** diubah di dokumen ini, karena event debutnya (hari 8) belum ditulis. Mengunci
Haoran tanpa debut membuatnya hilang selamanya. Itu dikerjakan di Fase 7 bersama event 1130.

### P3.3 Event 1126: ajakan Edelweiss (sementara, menggantikan 105)

Hari 6 (`event_id 106`) hanya jalan bila `d6_outing_accepted` atau `weekend_outing_accepted` = 1. Begitu 105
dimatikan, harus ada yang mengeset flag itu. Pasang EV-02g sekarang dengan mesin event yang ada.

**Baris `tbl_events`** (`INSERT OR REPLACE`, seed baru `Scripts/Editor/Seeds/ev02g_ajakan_v1.sql`):

| Kolom | Nilai |
|---|---|
| `event_id` | 1126 |
| `event_title` / `event_name` | `EV-02g Ajakan Edelweiss` / `EVT_EV02G_AJAKAN` |
| `npc_id` | 104 |
| `min_day` / `max_day` | 5 / 5 |
| `time_block` / `day_type` | `Malam` / `Workday` |
| `priority` | 80 |
| `start_node_id` | 14560 |
| `is_repeatable` | 0 |

Di Fase 7 event ini pindah ke titik cek `END_OF_DAY` dan dirantai setelah EV-02f (`07` bagian 6.1). Untuk
sekarang `BLOCK_START` Malam sudah cukup.

**Node** (rentang EV-02 di `07`: 14500–14999). Monolog/narasi memakai `speaker_name = ''` seperti seed Hari 4.

| `node_id` | `speaker_name` | `dialogue_text` | `condition_expr` | `next_dialogue_id` | `alt_next_node_id` | `has_options` |
|---|---|---|---|---|---|---|
| 14560 | (kosong) | (kosong) — node router | `FLAG:d4_ditunda` | 14562 | 14561 | 0 |
| 14561 | `Edelweiss (Tongxin)` | `Jadi besok ya! Kota lama, spot foto yang kubilang kemarin. Jalan kaki, makan, foto-foto. Jam sembilan di gerbang.` | | 14563 | 0 | 0 |
| 14562 | `Edelweiss (Tongxin)` | `Besok ada yang mau ke kota lama. Mau ikut? Jalan kaki, makan, foto-foto. Biar kamu tahu kota ini bukan cuma kampus.` | | 14563 | 0 | 0 |
| 14563 | (kosong) | (kosong) — pemegang pilihan | | 0 | 0 | 1 |

`npc_id` node 104; `character_sprite_path` ikuti pola node Tongxin Edelweiss yang sudah ada (bila tidak ada,
pakai sprite Edelweiss biasa seperti node 12004).

**Opsi node 14563** (`target_npc_id = 104` untuk semua):

| `option_id` | `option_text` | `response_code` | Flag | `next_node_id` |
|---|---|---|---|---|
| 14601 | `Ikut.` | — | `set_flag_name`/`set_flag_key` = `d6_outing_accepted`, nilai 1 | 0 (selesai) |
| 14602 | `"Besok aku mau beres-beres kamar dulu, minggu depan aku ikut ya."` | `DECLINE_SOFT_PROMISE` | — | 0 |
| 14603 | `"Nggak dulu, capek."` | `DECLINE_BLUNT` | — | 0 |
| 14604 | `[Tidak membalas]` | `DECLINE_SILENT` | — | 0 |

Delta Guanxi, loneliness, dan janji untuk 14602–14604 **tidak** ditulis di kolom `delta_*`. Semuanya dihitung
`DialogueManager` dari `response_code` (sudah ada). Hasilnya cocok dengan naskah: lugas −3, diam −8 dan LN +5,
halus 0 + janji. Efek outing (SO-07) tetap diterapkan oleh event 106, bukan di sini. Naskah tidak punya
balasan Edelweiss setelah pilihan, jadi dialog berakhir di pilihan. Jangan menambahkan balasan.

### P3.4 Tes P3

- `YangMei_UnknownBeforeDay4`: hari 1–3, 103 tidak muncul di daftar NPC SO-01/SO-02, pendamping, maupun sapaan
  pagi; loneliness 103 tetap 0; setelah event 104 selesai, 103 dikenal dengan Guanxi 10.
- `Event101And105And102_Disabled`: tidak pernah terpicu di simulasi hari 1–7.
- `EV02G_SetsOutingFlag`: opsi 14601 → event 106 terpicu di Hari 6 Pagi; opsi 14602–14604 → 106 tidak
  terpicu, dan Δ GX/LN/janji sesuai `EtiquetteRules`.
- `EV02G_RouterByDitunda`: `d4_ditunda = 1` → node 14562; selain itu 14561.
- 69 tes `EventManagerConditionTests` tetap lulus. Bila ada tes yang memakai event 101/102/105 sebagai contoh
  kondisi, ubah tes agar memakai salinan baris di mock context (bukan menghapus kasusnya) dan catat.

---

## P4. Izin tinggal selalu selesai (EV-01c)

### P4.1 Kunci config

| Kunci | Nilai | Sumber |
|---|---|---|
| `admin_deadline_day` | 7 (sudah ada) | — |
| `admin_late_gx_penalty` | −5 (sudah ada) | Lihat keputusan D1 |
| `admin_late_mh_penalty` | −10 (baru) | Naskah EV-01c: "MH −10 (teguran)" |

### P4.2 Event 1112: EV-01c Tenggat lewat

| Kolom | Nilai |
|---|---|
| `event_id` | 1112 |
| `event_title` / `event_name` | `EV-01c Tenggat Izin Tinggal` / `EVT_EV01C_LATE` |
| `npc_id` | 101 |
| `min_day` / `max_day` | 1 / 60 (hari diatur `condition_expr`) |
| `time_block` / `day_type` | `Pagi` / `Workday` |
| `condition_expr` | `DAY > @admin_deadline_day && !FLAG:ur01_admin_done` |
| `priority` | 94 |
| `start_node_id` | 14100 |
| `is_repeatable` | 0 |
| `on_complete_action` | `ADD_GX:101:@admin_late_gx_penalty; ADD_STAT:MH:@admin_late_mh_penalty; SET_FLAG:residence_late=1; FORCE_ACTIVITY_NEXT_BLOCK:UR-01:companion=101` |

Karena memakai `DAY > @admin_deadline_day` dan `Workday`, event ini jalan di hari kerja pertama setelah tenggat
(Hari 8 = Senin dengan nilai sekarang) dan tetap benar bila tenggat diubah.

**Node** (rentang EV-01: 14000–14499). Teks dari naskah EV-01c, salin apa adanya:

| `node_id` | `speaker_name` | `dialogue_text` | `next_dialogue_id` |
|---|---|---|---|
| 14100 | (kosong) | `Ponselku bergetar sebelum kelas. Xiang Bai.` | 14101 |
| 14101 | `Xiang Bai (Tongxin)` | `Devano，你的居留许可还没办。办公室刚联系我。 (Devano, izin tinggalmu belum diurus. Kantor barusan menghubungi saya.)` | 14102 |
| 14102 | `Xiang Bai (Tongxin)` | `下课以后跟我一起去。 (Setelah kelas, ikut saya ke sana.)` | 14103 |
| 14103 | (kosong) | `Bukan teguran panjang. Justru itu yang bikin tidak enak.` | 0 |

`npc_id` node 101, sprite Xiang Bai seperti node 11020. Terjemahan dalam kurung ditampilkan apa adanya. Mekanik
bacaan hanzi berdasarkan tier LP dari naskah EV-01 dikerjakan di Fase 7.

### P4.3 UR-01 paksa di Siang

1. `ActivityChoice` (murni C#) diberi field `bool forceSuccess`. `ActivityRules.EvaluateUrGate` mengembalikan
   `true` bila `forceSuccess`. Biaya dan gain UR-01 tetap dihitung normal dari katalog.
2. Logika "apakah hari ini UR-01 dipaksa" ditulis murni C# (mis. `ActivityRules.ShouldForceAdmin(state, cfg)`),
   dipakai **bersama** oleh `GameManager` dan `HeadlessSimulationRunner`. Aturannya sama dengan event 1112.
3. Runtime: `FORCE_ACTIVITY_NEXT_BLOCK` menyimpan `forced_activity_pending = UR-01` dan pendamping 101 (flag di
   `tbl_story_flags`, jadi ikut save). Di `GameManager.GeserWaktu`, saat masuk blok Siang dan flag ada:
   jalankan `ActivityExecutor.TryExecute("UR-01", choice: { companionNpcId = 101, forceSuccess = true })`,
   lalu hapus flag (set 0). Ini memakai slot Siang. `ur01_admin_done` diset oleh outcome UR-01 yang sudah ada
   (`ActivityExecutor` baris 374).
4. Pemilih pendamping tetap tidak menampilkan Xiang Bai. Pendamping 101 hanya lewat jalur paksa ini.
5. Bila hari itu pemain Burnout atau Sakit dan blok Siang hilang, flag tetap ada dan dieksekusi di Siang hari
   kerja berikutnya yang tersedia. Tidak boleh ada hari 60 tanpa izin.

### P4.4 Hapus logika tenggat lama

Blok "d) Evaluasi tenggat wajib minggu 1 (UR-01 Izin Tinggal)" di `GameManager.EvaluasiAkhirHari`
(baris ±749–772: penalti GX −5 di akhir hari 7 dan toast tiap `admin_reminder_every_days`) dijadikan method
`[Obsolete]` yang tidak dipanggil. Penalti sekarang diberikan sekali oleh event 1112. `admin_reminder_every_days`
tetap di config tapi tidak dipakai (catat di laporan). Terapkan perubahan yang sama di `HeadlessSimulationRunner`
bila di sana ada salinan aturan tenggat.

### P4.5 Tes P4

- `Admin_AllArchetypesDoneByDay8`: keempat arketipe punya `ur01_admin_done = 1` paling lambat akhir Hari 8.
- `Admin_PenaltyExactlyOnce`: arketipe yang terlambat kena `admin_late_gx_penalty` tepat sekali (bukan di hari 7
  dan lagi di hari 8).
- `Admin_NoEventIfDoneOnTime`: UR-01 selesai di Hari 2 → event 1112 tidak pernah terpicu.
- `Admin_DeferredWhenSiangLost`: Burnout di Hari 8 → UR-01 paksa jalan di Siang hari kerja berikutnya.
- Target `05` "UR-01 tuntas ≤ Hari 7" tidak berubah (PureAcademic & Penyendiri tetap "Tidak"); yang berubah
  hanya bahwa mereka sekarang tuntas di Hari 8.

---

## P5. R01 → R10

Di `Survei_Adaptasi_Data_Bersih.xlsx` sheet `Data_Bersih`, cerita "membeli dua rice bowl ayam, diberi satu
rice bowl braised pork" ada di baris **R10** (satu-satunya cerita Q15 selain R16).

Ganti `R01` → `R10` di:

| File / tabel | Lokasi |
|---|---|
| `Scripts/Editor/Seeds/activities_v1.sql` | `survey_ref` UR-02 (baris ±237) |
| `Scripts/Editor/Seeds/survey_events_placeholders_v1.sql` | teks node 11010 (baris ±24) |
| `tbl_activities` di `game_database.db` | `survey_ref` UR-02 |
| `tbl_dialogue_nodes` di `game_database.db` | node 11010 |
| `ActivityDefinition.cs` (fallback katalog) | bila ada string R01 |

Lalu `grep -rn "R01" Assets` (abaikan `.meta`, file biner, dan `LAPORAN_IMPLEMENTASI.md`). Hasilnya harus
kosong kecuali laporan. Di `LAPORAN_IMPLEMENTASI.md`, jangan ubah isi lama; tambahkan catatan koreksi di
bagian laporan baru.

Catatan untuk Dio (bukan tugas agent): sheet *Tokimemo TA — Daftar Aktivitas & Parameter Stat* di Project
claude.ai juga masih menulis R01 di baris UR-02.

---

## Urutan kerja dan laporan

| Langkah | Isi | Selesai bila |
|---|---|---|
| 8.0 | Backup DB (`game_database.backup_<yyyyMMdd>_p8.db`), skema bersama (bagian 0), tes evaluator | Migrasi idempoten 2×, tes evaluator lulus |
| 8.1 | P5 (paling kecil, tanpa risiko) | grep R01 bersih |
| 8.2 | P1 | Tes P1 lulus |
| 8.3 | P2 | Jumlah baris yang diganti cocok; tes P2 lulus |
| 8.4 | P3 | Tes P3 lulus |
| 8.5 | P4 | Tes P4 lulus |
| 8.6 | Jalankan seluruh tes EditMode + balancing 60 hari (`BalancingTargetVerificationTests`) | Semua lulus. Bila target `05` bergeser karena P3 (Yang Mei tidak bisa dipilih di hari 1–3) atau P4, setel ulang **hanya** parameter yang diizinkan `05`, lalu catat |

Laporan: tambahkan bagian **"Perbaikan Prioritas (08)"** di `LAPORAN_IMPLEMENTASI.md` (jangan menimpa isi
lama), berisi: file yang diubah, baris `condition_expr` yang diganti beserta jumlahnya, event yang
dinonaktifkan, kalender cuaca yang dipakai, semua pemakaian `Random` yang ditemukan dan perlakuannya, hasil
tes (dengan output, jangan mengklaim lulus tanpa bukti), dan perubahan angka balancing bila ada.

---

## Hubungan dengan `07_EVENT.md`

Setelah dokumen ini selesai, bagian berikut di `07` dianggap sudah dikerjakan sebagian:
- 5.1 (gerbang dari config): kunci `gate_d4_*`, `gate_d6_ce_high`, dan `@kunci` di evaluator sudah ada.
- 5.2 (hook aksi): empat aksi pertama sudah ada; Fase 7 menambah sisanya.
- 6.1: event 1112 dan 1126 sudah ada; Fase 7 memindahkan 1126 ke `END_OF_DAY` dan merantainya ke 1125.
- 6.6: event 101, 102, 105 nonaktif dan event 4 sudah diperbaiki. Event 1101 dinonaktifkan di Fase 7 setelah
  EV-01a ada.
- 7 (determinisme): selesai.

Kolom `07` lain (`trigger_point`, `repeat_mode`, dst.) tetap dikerjakan di Fase 7a.

---

## Keputusan Dio (default dipakai sampai diubah)

| # | Hal | Default |
|---|---|---|
| D1 | Penalti Guanxi Xiang Bai saat izin terlambat: naskah EV-01c −10, config −5 | Config (−5). Ubah `admin_late_gx_penalty` bila ingin −10 |
| D2 | Gerbang LP Hari 4/6 | `start_lp + 2 × delta_lang(AK-04)` = 9. Alternatif bila Brain Fog minggu 1 ikut dihitung: `start_lp + 2 × FloorGainMin1(delta_lang, brainfog_gain_mult)` = 7 |
| D3 | `gate_d6_ce_high` = 25 | Angka naskah; belum punya rumus. Bila ingin konsisten, bisa dijadikan `start_ce + 3 × delta_etiq(SO-01)` = 25 |
| D4 | Hari badai di kalender cuaca | Daftar di P1.1 |
| D5 | Event 102 kantin Hari 2 | Nonaktif |
