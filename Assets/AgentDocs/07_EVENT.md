# 07 — Sistem Event Terkondisi (Fase 7)

Dokumen ini melanjutkan paket `01`–`06`. Fase 0–6 sudah selesai (lihat `LAPORAN_IMPLEMENTASI.md`).
Fase 7 menata **event yang memotong jadwal** ("sudden event" dalam bahasa sehari-hari Dio): kapan event
dicek, event mana yang menang kalau bentrok, kapan event boleh berulang, dan dari mana angka gerbangnya.

Di laporan proyek akhir istilahnya **event terkondisi**, bukan "sudden/acak". Proposal mengklaim semua
parameter "tidak dibuat secara acak", jadi setiap event harus terkunci ke hari, slot, aktivitas, atau ambang
stat. Lihat bagian 7 untuk tiga sumber acak yang masih ada di kode dan wajib dihapus.

**Kerjakan `08_PERBAIKAN_PRIORITAS.md` lebih dulu.** Dokumen itu memasang sebagian isi Fase 7 (kolom
`is_enabled`, `condition_expr`, `on_complete_action`, `@kunci` di evaluator, gerbang dari config, kalender
cuaca, event 1112 dan 1126). Bagian "Hubungan dengan 07" di `08` menyebut apa saja yang sudah selesai.

Baca dokumen ini setelah `README.md`. Aturan kerja di `README.md` tetap berlaku (tanpa hardcode angka,
logika murni C#, migrasi idempoten, kolom baru ikut ke tabel save, jangan menulis narasi final, jangan
menghapus file/tabel).

---

## 1. Kondisi kode sekarang (hasil baca 1 Des 2026)

Yang sudah benar dan **dipertahankan**:

- `EventManager` membaca `tbl_events` (otoritatif), mengevaluasi kondisi lewat `EventEvaluationContext`
  yang bisa di-mock, memilih prioritas tertinggi, menandai selesai di `CompleteEvent`, dan mencerminkan
  status ke `tbl_game_events` (legacy). 69 tes `EventManagerConditionTests` bergantung pada perilaku ini.
- `DialogueConditionEvaluator` sudah mendukung `LP/CE/MH/PH/AT/AP`, `FLAG:`, `PROMISE:`, `DS:`, `BURNOUT`,
  dan `|| && !`.
- `tbl_dialogue_options.action_code` sudah ada (`FULFILL_PROMISE:104`).

Masalah yang ditemukan:

| # | Masalah | Lokasi | Akibat |
|---|---|---|---|
| M1 | Event hanya dicek di awal blok (`MulaiHari`, `GeserWaktu`). Tidak ada titik cek setelah aktivitas atau di akhir hari. | `GameManager` | EV-01b (di loket), EV-02d (kasir QR), EV-02f/h (akhir malam) tidak bisa dipicu dengan benar. |
| M2 | Event gagal aktivitas (salah menu, kuaidi, klinik, UR-01) dipicu langsung oleh `ActivityExecutor.TriggerFailDialogue`, di luar `EventManager`. | `ActivityExecutor` baris 386–428 | Adegan salah menu muncul **setiap** kali gagal, tanpa aturan sekali/berulang dan tanpa prioritas. |
| M3 | Hanya satu event per evaluasi. Setelah `CompleteEvent` di Pagi, alur langsung ke `LanjutRutinitasPagi` tanpa cek ulang. | `EventManager.CompleteEvent` | Hari 1 Pagi butuh dua event berurutan (EV-02a lalu EV-01a); yang kalah hilang kalau jendelanya satu hari. |
| M4 | `_repeatableLastDay` hanya di memori. | `EventManager` baris 47 | Setelah load, event berulang bisa terpicu lagi di hari yang sama. |
| M5 | Event status (ID 2 PH ≤ 10, ID 3 MH ≤ 10) `is_repeatable = 1`, prioritas 100. Ambangnya tidak sama dengan status baru (Sakit PH < 15, Menarik Diri MH < 15, Burnout = 0). | `tbl_events` | Arketipe PureAcademic sakit 41× dalam 60 hari → adegan krisis bisa tampil hampir setiap hari. |
| M6 | Kasus khusus ditulis per `event_id` di C# (104, 106, 107, 1001, 1101, node 3001). | `EventManager.EvaluateConditions/ExecuteEvent/CompleteEvent` | Bertentangan dengan klaim "database sebagai otak". Setiap event baru menambah `if`. |
| M7 | Aturan "NPC berhenti mengajak" (Q13, LN ≥ 40) memakai `priority < 70` sebagai penanda event inisiatif NPC. | `EventManager` baris 236 | Vinyet EV-02 yang punya `npc_id` dan prioritas < 70 ikut terblokir padahal bukan ajakan. |
| M8 | Gerbang di naskah ditulis angka mati (`LP >= 10` di 26 node Hari 4 dan Hari 6, `CE >= 15`, `LP >= 25`, `CE >= 25`). | `tbl_dialogue_nodes/options.condition_expr` | Fase 6 mengubah `AK-04 delta_lang` 5 → 2. Gerbang Hari 4 dihitung dengan +5 ("dua sesi kosakata"); sekarang butuh tiga sesi atau lebih. Jalur Mandarin Hari 4 hampir tidak pernah terbuka untuk arketipe Balanced (LP Balanced di hari 30 baru 24). |
| M9 | Tenggat UR-01 diurus di `EvaluasiAkhirHari` (penalti GX −5 di hari 7, toast tiap 3 hari) tanpa penyelesaian paksa. | `GameManager` baris 749–772 | Arketipe yang tidak mengurus izin tetap tidak punya izin sampai hari 60. EV-01c di naskah justru menyelesaikan paksa di hari 8 agar tidak softlock. |
| M10 | Bentrok isi event lama dengan naskah baru — lihat bagian 5. | `tbl_events` | Yang Mei "bertemu pertama" di Hari 1 dan lagi di Hari 4; dua ajakan akhir pekan di Hari 5; dll. |

---

## 2. Titik cek (trigger point)

Tambah kolom `trigger_point TEXT NOT NULL DEFAULT 'BLOCK_START'` dan `trigger_param TEXT DEFAULT NULL`
ke `tbl_events` (dan cerminnya ke `tbl_game_events`). Nilai:

| `trigger_point` | Dipanggil dari | `trigger_param` | Contoh |
|---|---|---|---|
| `BLOCK_START` | `GameManager.MulaiHari` dan `GeserWaktu` (perilaku sekarang) | — | EV-01a, Hari 4, Hari 6, UTS |
| `AFTER_ACTIVITY` | `ActivityExecutor`, setelah outcome diterapkan, sebelum `GeserWaktu` | `KODE[:OK\|:FAIL]`, boleh beberapa dipisah koma, mis. `SO-01,UR-02` | EV-01b (`UR-01`), salah menu (`UR-02:FAIL`), EV-02d (`SO-01,UR-02`) |
| `END_OF_DAY` | Awal `GameManager.EvaluasiAkhirHari`, **sebelum** `ProsesAkhirHari` dan pemulihan tidur | — | EV-02f, EV-02g, EV-02h |
| `STATUS_ONSET` | Setelah setiap perubahan stat (`PlayerStats.ModifyStats`), dibandingkan dengan status sebelumnya | `Sick`, `Homesick`, `Withdrawn`, `Burnout` | Adegan Sakit pertama, adegan Homesick malam |

Aturan:

1. `TryTriggerEligibleEvent(TriggerPoint tp, string param = null)` hanya mengambil kandidat dengan
   `trigger_point` yang sama. Overload lama tanpa argumen = `BLOCK_START` (agar tes lama tetap lulus).
2. Untuk `AFTER_ACTIVITY`, `ActivityExecutor` **tidak lagi** memanggil `DialogueManager` langsung untuk
   `fail_event_code`. Ia memanggil `EventManager.TryTriggerEligibleEvent(AFTER_ACTIVITY, "UR-02:FAIL")`.
   Bila tidak ada event yang cocok, fallback ke perilaku lama (toast). `fail_event_code` di `tbl_activities`
   tetap ada sebagai penunjuk, tapi yang menentukan tampil atau tidak adalah baris di `tbl_events`.
3. `STATUS_ONSET` hanya terpicu pada **transisi** dari tidak aktif ke aktif. Simpan status hari sebelumnya di
   `PlayerStats` (sudah ada `GetActiveStatuses`) dan bandingkan. Bila transisi terjadi di tengah aktivitas,
   event diantrekan sampai aktivitas selesai, lalu diperiksa bersama kandidat `AFTER_ACTIVITY`.
4. Event yang menunggu dialog lain selesai memakai mekanisme `_activeEvent` yang sudah ada.

---

## 3. Prioritas, rantai, dan penundaan

### 3.1 Pita prioritas

Prioritas tetap angka 1–100 di kolom `priority`. Yang baru adalah pembagian pitanya, supaya penulis event
tidak menebak:

| Pita | Isi | Contoh |
|---|---|---|
| 100 | Paksa sistem | Burnout, ending hari 60 |
| 90–99 | Kalender wajib | EV-02a (96), EV-01a (95), UTS 1001 (95), EV-01c (94), evaluasi mingguan 107 (90), ledakan rumor 1 (90) |
| 80–89 | Cerita utama | Hari 4 (88), Hari 6 (88), debut Li Haoran (85), lab Mianzi 103 (80) |
| 70–79 | Status onset | Sakit (75), Homesick (74), Menarik Diri (73) |
| 60–69 | Vinyet & penanda kalender | EV-02b–h, festival 6 (65), open house 7 (65), penanda UTS/UAS/musim dingin |
| 40–59 | Inisiatif NPC | ajakan, belajar bersama, tawaran riset |
| 10–39 | Flavor | sapaan acak lama, dsb. |

Remap prioritas event lama ke pita ini di seed (lihat katalog bagian 6). Urutan relatif antarevent lama
yang tidak disebut di katalog dipertahankan.

### 3.2 Batas interupsi dan rantai

- Config baru `event_max_per_trigger = 2`: paling banyak dua event VN per satu titik cek.
- Event kedua hanya boleh jalan bila kolom baru `chain_after INTEGER DEFAULT NULL` berisi `event_id` event
  pertama dan event pertama baru saja selesai di titik cek yang sama. Contoh: EV-01a `chain_after = 1120`
  (EV-02a). Tanpa `chain_after`, satu titik cek = satu event; sisanya menunggu titik cek berikutnya.
- Implementasi: di `CompleteEvent`, sebelum `LanjutRutinitasPagi`/`UpdateHUD`, cek kandidat dengan
  `chain_after = e.eventId` di titik cek yang sama. Kalau ada, jalankan dan kembali.
- **Minor event** (`counts_toward_cap = 0`; keputusan Dio 24 Des 2026): boleh menyusul event cerita di titik cek yang sama,
  selama event cerita itu tidak memakan bloknya (`CONSUME_SLOT_ON_COMPLETE`, `ADVANCE_TO`) dan bukan bab cerita utama
  (1500–1509, 1520–1529; keputusan S2 ST-MS4). Sebaliknya juga berlaku sejak 25 Des 2026: bila minor event memakan bloknya
  (mis. 1484–1487), tidak ada event yang menyusul di titik cek itu. `EventManager` dan `SimEventRunner` memakai aturan yang sama.
- **Slot satu-kesempatan cerita utama** dicadangkan dari ledakan rumor (event `1`): H34 Malam, H35 Pagi, H36 Siang (24 Des 2026)
  dan H58 Pagi (S7 ST-MS5). Ledakan rumor menunggu blok berikutnya.

### 3.3 Penundaan

Event yang kalah prioritas **tidak** disimpan di antrean. Yang menentukan ia masih punya kesempatan adalah
jendela `min_day..max_day` dan `time_block`. Karena itu:

- Event yang **wajib terjadi** harus punya jendela lebih dari satu kesempatan (contoh: EV-02d jendela hari
  3–7, Hari 4 `min_day 4 .. max_day 60` dengan `d4_ditunda`).
- Event satu-hari yang kalah dianggap **hilang**, dan itu hanya boleh untuk flavor. Tes di bagian 8 memastikan
  tidak ada event wajib yang hilang.

Kolom baru `blocked_by_status TEXT DEFAULT NULL` (mis. `Burnout` atau `Burnout,Sick`) menggantikan
`if (e.eventId == 104 && ctx.isBurnedOut)`. Event yang terblokir status tetap di jendelanya dan dicek lagi
nanti. Logika `d4_ditunda` di `GameManager` boleh tetap ada untuk flag naratif, tapi keputusan tunda
diambil dari kolom ini.

### 3.4 Inisiatif NPC (perbaikan M7)

Tambah kolom `is_npc_initiative INTEGER DEFAULT 0`. Aturan Q13 (`ln_stop_invite`) hanya berlaku pada event
dengan `is_npc_initiative = 1`. Hapus syarat `priority < 70 && eventId != 1101`. Seed: event 8, 9, 10, 1002,
1050, dan semua ajakan baru diberi `1`.

---

## 4. Sekali atau berulang

Ganti arti `is_repeatable` dengan kolom baru `repeat_mode TEXT NOT NULL DEFAULT 'ONCE'`
(`is_repeatable` tetap dibaca untuk kompatibilitas: `1` ≡ `ONCE_PER_DAY`):

| `repeat_mode` | Perilaku | Dipakai untuk |
|---|---|---|
| `ONCE` | Sekali seumur permainan (perilaku `is_completed` sekarang) | Hampir semua event cerita dan vinyet |
| `ONCE_PER_DAY` | Paling banyak sekali per hari selama kondisi terpenuhi | Penanda kalender yang memang harian (jarang) |
| `ONCE_PER_ONSET` | Sekali tiap kali kondisi berubah dari salah ke benar | Ledakan rumor level 3 |
| `FIRST_FULL_THEN_TOAST` | Kejadian pertama memutar VN penuh; berikutnya hanya efek stat + toast dari kolom `toast_text` | Status onset, salah menu, kuaidi, klinik |

Kolom tambahan: `cooldown_days INTEGER DEFAULT 0` (jarak minimal antarpemicu, dipakai ajakan NPC),
`toast_text TEXT DEFAULT NULL`.

**Riwayat pemicu wajib persisten** (perbaikan M4). Tabel baru:

```sql
CREATE TABLE IF NOT EXISTS tbl_event_log (
  log_id INTEGER PRIMARY KEY AUTOINCREMENT,
  event_id INTEGER NOT NULL,
  day INTEGER NOT NULL,
  time_block TEXT NOT NULL,
  trigger_point TEXT NOT NULL,
  mode_played TEXT NOT NULL,      -- 'FULL' | 'TOAST' | 'SKIPPED_CAP'
  start_node_id INTEGER
);
```

Plus `tbl_save_event_log` dan integrasi `SaveManager` (simpan, muat, hapus slot), sesuai aturan README.
`_repeatableLastDay` diganti query ke tabel ini. `TelemetryLogger` juga mencatat `mode_played`, karena Bab 4
butuh bukti event mana yang benar-benar dilihat pemain.

---

## 5. Gerbang dari config dan hook aksi

### 5.1 Referensi config di kondisi (perbaikan M8)

Perluas `DialogueConditionEvaluator`:

- Sisi kanan boleh `@kunci` → nilai dari `tbl_balance_config`. Contoh: `LP >= @gate_d4_lp`.
- Atom baru: `GX:<npcId>`, `LN:<npcId>`, `AL` (app_literacy), `DAY`, `STATUS:<nama>`, `DONE:<eventId>`,
  `BLOCK:<Pagi|Siang|Malam>` (blok saat dialog berjalan; dipakai naskah status onset).

Tambah kolom `condition_expr TEXT DEFAULT ''` ke `tbl_events` yang dievaluasi **setelah** 14 kondisi lama.
Kolom lama (`min_lang`, dst.) tetap jalan. Event baru sebaiknya memakai `condition_expr`.

Kunci config baru untuk gerbang naskah:

| Kunci | Nilai default | Rumus / dasar | Dipakai |
|---|---|---|---|
| `gate_d4_lp` | `start_lp + 2 × delta_lang(AK-04)` = **9** | Niat naskah Hari 4: "LP ≥ 10 bisa dicapai dengan dua sesi kosakata penuh" (ditulis saat AK-04 masih +5). Lihat K7 | 26 node Hari 4 dan Hari 6, opsi `LP >= 10` / `LP < 10` |
| `gate_d4_ce` | `start_ce + delta_etiq(SO-01)` = **15** | "Butuh minimal satu kali makan bersama" | node/opsi `CE >= 15` / `CE < 15` |
| `gate_d4_ce_high` | 25 | Angka naskah, belum ada dasar rumus | `CE >= 25` |
| `gate_hanzi_read` | `lp_tier1` = 25 | Tier HSK 1–2 (sudah ada) | EV-01, EV-02c terjemahan |
| `gate_ev01d_read` | `gate_lp_kuaidi` = 15 | EV-01d: baca nama dokumen | EV-01d |
| `card_late_gx_penalty` | −5 | Naskah EV-01d (desain, bukan survei) | 1114 |
| `card_due_offset_days` | 14 | Naskah EV-01d | 1113, 1114 |
| `event_max_per_trigger` | 2 | Bagian 3.2 | Engine |
| `ev_status_cooldown_days` | 0 | Cadangan, bila Dio ingin onset tidak terlalu rapat | Status onset |

**Tulis rumusnya, bukan hanya angkanya.** `BalanceConfig` menghitung `gate_d4_lp` dan `gate_d4_ce` dari kunci
sumbernya saat dimuat (nilai di tabel hanya fallback). Dengan begitu, bila balancing mengubah `AK-04` lagi,
gerbang Hari 4 ikut bergeser dan niat naskah tetap terjaga. Tambah satu invarian di
`BalancingTargetVerificationTests`: `gate_d4_lp == start_lp + 2 × AK-04.delta_lang`.

Migrasi: ganti teks `condition_expr` yang memakai angka mati di node/opsi Hari 4 dan Hari 6 dengan
referensi `@kunci`. Ini **bukan** mengubah isi dialog (aturan README), hanya ekspresi kondisinya. Catat
setiap baris yang diubah di laporan.

### 5.2 Hook aksi (perbaikan M6)

Kolom baru `on_start_action TEXT DEFAULT ''` dan `on_complete_action TEXT DEFAULT ''` di `tbl_events`,
dieksekusi oleh satu `EventActionRunner` (murni C# untuk parsing, pemanggilan manager di lapisan runtime).
Daftar aksi awal = kasus khusus yang sekarang di-hardcode, ditambah kebutuhan EV-01/EV-02:

| Aksi | Menggantikan / untuk |
|---|---|
| `PREP_D4` | `PrepareDay4DuaWajahEvent()` |
| `SET_BG:<path>` / `BG_PROLOGUE` / `BG_BEDROOM` | `SetCustomBackground`, `SetPrologueBackground`, `SetBedroomBackground` |
| `APPLY_ACTIVITY:<kode>[:party=103,104]` | `ApplyDay6OutingSlotEffects()`; juga EV-02g "Ikut" (SO-07), EV-02c "Tanya Edelweiss" (SO-02) |
| `ADVANCE_TO:Malam` | `AdvanceDirectlyToEvening()` |
| `EVAL_WEEKLY` / `EVAL_MIDTERM` | kasus 107 dan 1001 |
| `RUMOR_RESET:2` | kasus node 3001 |
| `SET_FLAG:<nama>=<nilai>` | flag di awal/akhir event |
| `ADD_GX:<npcId>:<nilai atau @kunci>` | penalti/bonus Guanxi yang bukan pilihan dialog (EV-01c, EV-01d terlambat) |
| `ADD_STAT:<MH\|PH\|LP\|CE>:<nilai atau @kunci>` | efek stat event yang bukan pilihan dialog (EV-01c teguran) |
| `FORCE_ACTIVITY_NEXT_BLOCK:<kode>[:companion=<npcId>]` | EV-01c (UR-01 ditemani Xiang Bai, selalu berhasil agar tidak softlock), EV-01d terlambat (UR-06). Aktivitas dijalankan otomatis di blok Siang berikutnya lewat `ActivityExecutor` dengan `forceSuccess`, sehingga event `AFTER_ACTIVITY`-nya ikut terpicu. Detail di `08` P4.3 |
| `HUD_STATUS:<kode>:on/off` | EV-02a/h: badge "Masa Adaptasi" |

Ganti `if (e.eventId == ...)` di `EventManager` dengan pemanggilan runner. Hasil akhirnya harus sama persis:
69 tes kondisi + `Day4AndDay6NarrativeTests` tetap lulus.

**Aturan angka di event:** bila sebuah pilihan event pada dasarnya adalah aktivitas yang sudah ada di katalog
(Ikut outing = SO-07, Tanya Edelweiss = SO-02, Video call = PU-04), efeknya diambil lewat
`APPLY_ACTIVITY`, **bukan** angka yang tertulis di naskah. Angka di naskah EV-01/EV-02 ditulis sebelum
Fase 6 (contoh: naskah menyebut outing LP +2 per slot, katalog sekarang LP 0). Katalog yang menang. Angka
khusus event (yang tidak punya padanan aktivitas, mis. EV-02d MH +3) tetap dari naskah dan disimpan di
opsi dialog (`delta_*`).

---

## 6. Katalog event

Kolom: **ID** (event_id), **TP** (trigger point), **Jendela** (hari, blok), **Syarat**, **P** (prioritas),
**Ulang** (repeat_mode), **Naskah** (status teks). Rentang ID baru: event `1110–1499`; node dialog
`14000–15999` (belum terpakai; node tertinggi sekarang 13220).

Status naskah:
- **ADA** = sudah di database (seed Day 0/4/6).
- **DOC** = naskah lengkap ada di dokumen Dio (`AgentDocs/events/*.md`, lihat 6.7). Agent **menyalin** teksnya
  ke seed, tidak menulis ulang.
- **TODO** = belum ada naskah → node `[TODO-NARASI]`.

### 6.1 Minggu pertama (Hari 1–8)

| ID | Kode | TP | Jendela | Syarat | P | Ulang | Naskah |
|---|---|---|---|---|---|---|---|
| 1120 | EV-02a Pembuka culture shock | BLOCK_START | H1 Pagi | — | 96 | ONCE | DOC. `on_start: HUD_STATUS:ADAPT:on` |
| 1110 | EV-01a Pemberitahuan izin tinggal | BLOCK_START | H1 Pagi | `chain_after 1120` | 95 | ONCE | DOC |
| 1121 | EV-02b Toilet | BLOCK_START | H1 Siang | — | 62 | ONCE | DOC. Set `seen_toilet` |
| 1111 | EV-01b Di loket | AFTER_ACTIVITY `UR-01` | H1–H5 Siang | — (jangan cek `ur01_admin_done` di sini: outcome UR-01 sudah menyetelnya sebelum event dicek; UR-01 sendiri tidak tersedia lagi setelah selesai) | 92 | ONCE_PER_DAY | DOC. Cabang node mengikuti outcome yang sudah dihitung `ActivityRules`, bukan menghitung ulang: B (`GX:104 >= @companion_min_guanxi` & pendamping dipilih) → A (`LP >= @gate_lp_admin`) → C |
| 1122 | EV-02c Grup kelas | BLOCK_START | H2 Malam | — | 64 | ONCE | DOC |
| 1123 | EV-02d Kasir QR | AFTER_ACTIVITY `SO-01,UR-02` | H3–H7 Siang | — | 66 | ONCE | DOC. Cabang `AL >= 1` / bersama 104 / sendiri |
| 1124 | EV-02e Chat ke Laoshi | BLOCK_START | H3 Malam | — | 64 | ONCE | DOC. Pakai `WeChatComposerUI` yang sudah ada |
| 104 | Hari 4: Dua Wajah | BLOCK_START | H4–H60 Malam | `blocked_by_status Burnout` | 88 | ONCE | ADA |
| 1125 | EV-02f Rindu rumah | END_OF_DAY | H5 | — | 64 | ONCE | DOC. Opsi video call memakai `APPLY_ACTIVITY:PU-04` bila `STATUS:Homesick` |
| 1126 | EV-02g Ajakan Edelweiss | END_OF_DAY | H5 | `chain_after 1125` | 63 | ONCE | DOC. Versi sementara (BLOCK_START Malam, prioritas 80) sudah dipasang oleh `08` P3.3; Fase 7 memindahkannya ke sini. "Ikut" → `SET_FLAG:d6_outing_accepted=1`; efek outing dibiarkan ke event 106 |
| 106 | Hari 6: Kota Lama | BLOCK_START | H6 Pagi | `FLAG:d6_outing_accepted` (alias `weekend_outing_accepted`) | 88 | ONCE | ADA |
| 107 | Evaluasi mingguan | BLOCK_START | H7 Siang | — | 90 | ONCE | ADA |
| 1127 | EV-02h Penutup | END_OF_DAY | H7 | — | 64 | ONCE | DOC. `on_complete: HUD_STATUS:ADAPT:off` |
| 1112 | EV-01c Tenggat lewat | BLOCK_START | hari kerja pertama setelah `admin_deadline_day`, Pagi | `DAY > @admin_deadline_day && !FLAG:ur01_admin_done` | 94 | ONCE | DOC. **Sudah dipasang oleh `08` P4** (node 14100–14103, aksi penalti + UR-01 paksa). Fase 7 cukup memindahkan ke kolom baru |
| 1130 | Debut Li Haoran | AFTER_ACTIVITY `AK-01` | H8–H12 | — | 85 | ONCE | DOC `events/ev1130_debut_haoran.md`. Set `npc_known_102`; init relasi 102 GX 10 |

**Penggantian logika lama:** blok "d) Evaluasi tenggat wajib minggu 1" di `EvaluasiAkhirHari` (penalti
−5 di akhir hari 7 + toast tiap 3 hari) tidak dipanggil lagi; tandai `[Obsolete]`. Penaltinya pindah ke
EV-01c lewat `on_complete_action: ADD_GX:101:@admin_late_gx_penalty` (lihat K5), dan EV-01c menyelesaikan
izin secara paksa sehingga toast pengingat tidak diperlukan. Hasilnya penalti tetap terjadi tepat sekali.

### 6.2 Lanjutan izin tinggal

| ID | Kode | TP | Jendela | Syarat | P | Ulang | Naskah |
|---|---|---|---|---|---|---|---|
| 1113 | EV-01d Ambil kartu | AFTER_ACTIVITY `UR-06` | `card_due_day` .. +5 hari kerja, Siang | `FLAG:ur01_admin_done && !FLAG:card_collected` | 80 | ONCE | DOC |
| 1114 | EV-01d terlambat | BLOCK_START | hari kerja ke-6 sejak `card_due_day`, Pagi | `!FLAG:card_collected` | 93 | ONCE | DOC. `on_complete: ADD_GX:101:@card_late_gx_penalty; FORCE_ACTIVITY_NEXT_BLOCK:UR-06` → 1113 terpicu lewat `AFTER_ACTIVITY` |

Butuh aktivitas baru `UR-06 Ambil Kartu Izin` di `tbl_activities` dengan `is_survey_derived = 0`,
`survey_ref = 'Lanjutan UR-01 (desain)'`, Siang hari kerja, muncul hanya di jendela di atas. Tandai jelas
sebagai bukan turunan survei agar tidak ikut dihitung di invarian.
`card_due_day` = hari `ur01_admin_done` diset + 14, digeser ke Senin bila jatuh di akhir pekan. Simpan
sebagai flag bernilai angka di `tbl_story_flags` (sudah mendukung `flag_value INTEGER`).

### 6.3 Status onset (perbaikan M5)

| ID | Kode | TP | Syarat | P | Ulang | Naskah |
|---|---|---|---|---|---|---|
| 2 → ubah | Burnout fisik | STATUS_ONSET `Burnout` | `PH <= 0` | 100 | FIRST_FULL_THEN_TOAST | Node 3010 ADA (Devano pingsan). Gantikan teks hardcode di `EksekusiBurnoutLock` |
| 3 → ubah | Burnout mental | STATUS_ONSET `Burnout` | `MH <= 0` | 100 | FIRST_FULL_THEN_TOAST | Node 3020 ADA (konsentrasi runtuh). Idem |
| 1203 | Sakit | STATUS_ONSET `Sick` | — | 75 | FIRST_FULL_THEN_TOAST | DOC `events/ev120x_status_onset.md`. Setelah dialog, `ShowSickIzinPrompt` tetap jalan pagi berikutnya |
| 1201 | Homesick | STATUS_ONSET `Homesick` | dicek di Malam, `DAY != 5` | 74 | FIRST_FULL_THEN_TOAST | DOC `events/ev120x_status_onset.md`. Opsi video call = `APPLY_ACTIVITY:PU-04` |
| 1202 | Menarik Diri | STATUS_ONSET `Withdrawn` | — | 73 | FIRST_FULL_THEN_TOAST | DOC `events/ev120x_status_onset.md` |
| — | Brain Fog | — | — | — | — | Bukan event VN. Cukup badge HUD + toast (status paling sering, 83% hari pada PureAcademic) |

Ubah baris 2 dan 3: hapus `max_ph 10` / `max_mh 10`, set `trigger_point = 'STATUS_ONSET'`, pembeda fisik/mental
lewat `condition_expr`. Isi node 3010/3020 cocok untuk burnout (pingsan, runtuh), bukan untuk status Sakit
biasa (PH < 15), karena itu Sakit mendapat event baru 1203. Ambang diambil dari `StatusEffects` (yang sudah
membaca config), jadi tidak ada angka ganda.

### 6.4 Gagal urusan harian karena bahasa

| ID | Kode | TP | Syarat | P | Ulang | Node |
|---|---|---|---|---|---|---|
| 1301 | Salah menu | AFTER_ACTIVITY `UR-02:FAIL` | — | 70 | FIRST_FULL_THEN_TOAST | 11010 + 15200-an. DOC `events/ev130x_gagal_bahasa.md` |
| 1302 | Kuaidi tertahan | AFTER_ACTIVITY `UR-03:FAIL` | — | 70 | FIRST_FULL_THEN_TOAST | 11011 + 15200-an. DOC `events/ev130x_gagal_bahasa.md` |
| 1303 | Gagal di klinik | AFTER_ACTIVITY `UR-04:FAIL` | — | 72 | FIRST_FULL_THEN_TOAST | 11012 + 15200-an. DOC `events/ev130x_gagal_bahasa.md` |
| — | Lab LP < 30 | — | — | — | — | Bukan event. Pengali AP di aktivitas + tooltip |

EV-01b menggantikan node 11003 (`EVT_UR01_FAIL`) untuk kegagalan UR-01. Biarkan node 11003 tidak terpanggil.

**Perbaiki ID responden:** teks placeholder 11010 dan `survey_ref` UR-02 di `activities_v1.sql` menyebut
**R01**. Di `Survei_Adaptasi_Data_Bersih.xlsx` sheet `Data_Bersih`, cerita rice bowl ayam / braised pork ada
di baris **R10**. Ganti R01 → R10 di kedua tempat.

### 6.5 Sosial, kalender, rumor (hari 8–60)

| ID | Kode | TP | Jendela | Syarat | P | Ulang | Naskah |
|---|---|---|---|---|---|---|---|
| 1401 | Koreksi dosen di grup kelas (Q10, 37,5%) | BLOCK_START | H10–H15 Malam hari kerja | `DONE:1130` | 55 | ONCE | DOC `events/ev14xx_sosial_kalender.md`. Pakai `response_code` baru `GROUP_ARGUE_PUBLIC` (dari `wechat_group_argue_pct`) + kode Q11 Laoshi |
| 1410–1412 | Ajakan NPC (Q11), satu per NPC: 104, 103, 102 | BLOCK_START | H8–H59 Siang | `GX:<npc> >= @companion_min_guanxi`, NPC dikenal, `is_npc_initiative 1` | 50 | ONCE_PER_DAY + `cooldown_days 7` | DOC `events/ev14xx_sosial_kalender.md`. Terima → SO-01 / SO-06 / SO-05; tolak → 4 `response_code` DECLINE_* |
| 1420 | Penanda minggu UTS | BLOCK_START | H`cal_uts_start` Pagi | — | 66 | ONCE | DOC `events/ev14xx_sosial_kalender.md`. `HUD_STATUS:UTS:on` |
| 1421 | Penanda musim dingin | BLOCK_START | H`cal_winter_start` Pagi | — | 66 | ONCE | DOC `events/ev14xx_sosial_kalender.md`. `HUD_STATUS:WINTER:on` |
| 1422 | Penanda minggu UAS | BLOCK_START | H`cal_uas_start` Pagi | — | 66 | ONCE | DOC `events/ev14xx_sosial_kalender.md`. `HUD_STATUS:UAS:on` |
| 1430–1432 | Zhongqiu: pagi libur, kue bulan, bulan (event terjadwal tersembunyi) | BLOCK_START | H12 Pagi / Siang / Malam | lihat file | 90 / 80 / 80 | ONCE | DOC `events/ev143x_zhongqiu.md`. Butuh `tbl_calendar_days` |
| 1450–1455 | Libur Hari Nasional H18–24: kampus kosong, kantin tutup, petir di asrama, perpustakaan, Haoran lupa kartu, semua pulang | BLOCK_START | H18 Pagi/Siang, H19 Malam, H20 Siang, H22 Siang, H24 Malam | lihat file | 92 / 80 / 80 / 70 / 60 / 85 | ONCE | DOC `events/ev145x_libur_nasional.md`. Butuh `tbl_npc_presence` (NPC AWAY), `cal_uts_start = 25`, dan badai Hari 12 dipindah ke Hari 11 |
| 1460–1466 | Minor event H9–29: air panas, 午休, sepeda bersama, besok libur, kembali ke kelas, rebutan kursi, malam sebelum UTS | BLOCK_START (kecuali 1461: AFTER_ACTIVITY `PU-02`) | H9 Malam, H8–40 (setelah PU-02), H16 Siang, H17 Siang, H25 Pagi, H28 Pagi, H29 Malam | lihat file | 45 / 45 / 48 / 62 / 60 / 55 / 70 | ONCE | DOC `events/ev146x_minor_hari01_30.md`. Hanya flag; satu `AK-03` dan dua `SO-02` lewat composer. Butuh atom `APP:` |
| 1470–1483 | Minor event H31–60: hujan (6), dingin (2), aplikasi lokal (4), 双十一 (2) | BLOCK_START | H33, 38, 44, 49, 53, 57 (hujan); H46, 56 (dingin); H40, 41, 47, 51 (aplikasi; 1478 dipindah H35→H40 per S2 MS3); H55, 59 (双十一) | lihat file | 48–59 | ONCE | DOC `events/ev147x_minor_hari31_60.md`. Hanya flag; satu `SO-02` lewat composer (1475). Butuh atom `APP:` |
| 1467, 1484–1487 | Hari kosong: dua hal berebut satu blok (pangsit di lobi, dua ajakan makan, papan Edelweiss, telepon keluarga, dua tumpukan) | BLOCK_START | H21, H42, H43 Siang; H48, H52 Malam | lihat file | 52 (1486: 57) | ONCE | DOC `events/ev1484_hari_kosong.md`. Dua pilihan memakai aktivitas katalog dan memakan blok, satu pilihan netral hanya flag |
| 1490–1495 | Pintu arc: tawaran yang ditolak, ruang latihan, yang tidak pernah minta, tiga permintaan sekaligus, pintu yang tidak tertutup, dari ruang musik | BLOCK_START | H9–11 Siang, H14–17 Siang, H37–40 Siang, H37–41 Siang, H26–29 Siang (bukan H28), H41–43 Malam | lihat file | 51 | ONCE | DOC `events/ev148x_pintu_arc.md`. Hanya flag; tanpa angka. Memuat tambal flag untuk event 1003 (`dr_ym2_headphone`, `dr_ym2_genggam`). Pintu hanya referensi untuk ST-*, bukan syarat gate |
| 1500 (`ST-MS1`) | Penugasan: Xiang Bai memperkenalkan Proyek Bimbingan (Churn Graph); pemain bertanya di depan kelas atau menemui dia di jam kerja | BLOCK_START | H9–11 Pagi (ditunda bila Burnout; batas keras H14) | tanpa syarat (main story) | 88 | ONCE | DOC `events/st_ms1_penugasan.md`. Hanya flag; tanpa angka. Judul proyek ditulis Devano di penutup. **Nonaktifkan event 9 begitu 1500 diseed** (tumpang tindih tawaran asisten penelitian) |
| 1501 (`ST-MS2`) | Presentasi Proposal: ujian Mianzi pertama (kritik sumber data di depan kelas), pertanyaan "siapa yang membantu?" | BLOCK_START | H16 Pagi (cadangan H17 Pagi) | `FLAG:ms_proyek_aktif` | 88 | ONCE | DOC `events/st_ms2_presentasi_proposal.md`. Kode respons ke 101 (`GROUP_ARGUE_PUBLIC` / `DECLINE_PUBLIC_YES` / `DECLINE_SOFT_PROMISE`). Dua kunci config baru `ms2_at_min`, `ms2_ap_min`. Satu janji opsional untuk NPC 101 |
| 1502 (`ST-MS3A`) | Krisis Tengah, Bab A: data proyek rusak setelah gardu asrama tak stabil; Xiang Bai memajukan tenggat ke Senin 12.30; pemain menjawab pesannya; malam terendah. Menyetel jalur `ms3_jalur_dibantu` / `_solo` | BLOCK_START | H34 Malam | `FLAG:ms2_selesai` | 88 | ONCE | DOC `events/st_ms3_krisis_tengah.md`. `on_start: MS3_JALUR` (aksi baru); `on_complete: ADD_STAT:MH:@ms3_mh_solo` atau `@ms3_mh_dibantu`. Node 16900–16949 |
| 1520 (`ST-MS3B`) | Krisis Tengah, Bab B: Minggu; pemain memilih meminta tolong (Edelweiss, Yang Mei, Li Haoran) atau bekerja sendiri | BLOCK_START | H35 Pagi | `FLAG:ms3a_selesai` | 88 | ONCE | DOC sama. `on_complete: ADVANCE_TO:Malam`; blok Siang H35 hilang, event 1478 dipindah ke H40 Siang (dikunci Dio 9 Des, S2). `ADD_STAT:MH:@ms3_mh_bantu` per penolong. Node 16950–17009 |
| 1521 (`ST-MS3C`) | Krisis Tengah, Bab C: penyerahan draf kedua ke Xiang Bai; titik abu-abu ditandai atau disamarkan; halaman Bantuan; hasil `ms3_hasil_pulih` / `_sebagian` / `_goyah` | BLOCK_START | H36 Siang | `FLAG:ms3b_selesai` | 88 | ONCE | DOC sama. Resolusi janji penolong (+5 / −10 lewat mekanisme janji). Node 17010–17049 |
| 1503 (`ST-MS4`) | Pemeriksaan II: Xiang Bai memeriksa kemajuan sembilan hari sebelum UAS; tautan graf dan jawaban bertanda diperiksa langsung; pemain menilai kemajuannya sendiri, ditanya cadangan dan catatan perubahan, lalu memilih rencana Lengkap / Inti / Tunda dengan angka blok kerja di depan mata. Menyetel `ms4_on_track` / `ms4_telat` | BLOCK_START | H45 Pagi; cadangan Pagi H46–47 | `FLAG:ms3_selesai` | 88 | ONCE | DOC `events/st_ms4_pemeriksaan_ii.md`. Node 17100–17199. Tanpa gate Guanxi, tanpa aturan rumor/loneliness; tetap jalan saat Burnout dengan baris keadaan. Target blok: Lengkap `ms4_slot_penuh`=3 (2–5), Inti `ms4_slot_inti`=1 (1–3); alasan +1 (`ms2_hasil_buruk`, `ms3_hasil_goyah`, `ms4_tautan_diam`, `ms4_klaim_berlebih`, dibatasi +2), pengurang −1 (`ms4_klaim_terbukti`, `ms4_konsultasi`, `ms4_haoran_catatan`). Janji ke 101 hanya untuk Lengkap/Inti: +5 / −10 GX, tenggat END_OF_DAY H53; Tunda = `ms4_telat` tanpa janji. Aksi baru `MS4_HITUNG`, `MS4_RENCANA:<penuh\|inti\|tunda>`; hook hitung blok AK-02 (tidak terkunci), AK-03 pilihan AP, AK-05 |
| 1522 (`ST-MS5A`) | Presentasi Akhir: sidang proyek di Ruang Seminar 3 di depan Xiang Bai dan penguji tamu Dr. Shen; pertanyaan tak terlatih, kritik di depan umum, listrik padam yang dipulihkan menurut cadangan MS3–MS4, dan pertanyaan "谁帮了你？" untuk ketiga kalinya. Menyetel `ms5_hasil_baik` / `_cukup` / `_buruk`. **Tanpa epilog dan tanpa penentuan ending** | BLOCK_START | H58 Pagi (Selasa; slot sebaiknya dicadangkan, lihat naskah Lampiran E S7) | `FLAG:ms4_selesai` | 88 | ONCE | DOC `events/st_ms5_presentasi_akhir.md`. Node 17200–17399. 6 adegan, ukuran L; tanpa gate Guanxi, tanpa aturan rumor/loneliness; tetap jalan saat Burnout dengan baris keadaan. AK-01 Pagi berjalan normal setelah event. Membekukan `AT`/`AP`/`CE`. Hasil: `prep` = `at_ok`+`ap_ok`+`ce_ok`+`ms4_on_track` (0–4) + `live` = `jujur_ok`+`mianzi_ok`+`gangguan_ok` (0–3); baik ≥ 6, cukup 3–5, buruk ≤ 2; cap ke `cukup` bila `ms5_bluff` / `ms5_tautan_terbuka` / `ms5_mianzi_bantah`; `ms4_rencana_tunda` menurunkan satu tingkat. Aksi baru `MS5_HASIL`; satu janji ke 101 (Pilihan 3 D, `SET_PROMISE_DEADLINE:101:59`, +5 / −10 GX). Dua kunci config baru `ms5_at_min`, `ms5_ap_min` (70 / 70, belum dikalibrasi). `1523` dan node 17400–17599 dicadangkan untuk `ST-MS5B` (epilog dan ending, H60) |
| 1523 (`ST-MS5B`) | Epilog dan tiga ending: ujian terakhir, nilai semester, formulir unggahan, empat epilog NPC, lalu pemanas menyala di Gedung C dan ending E1 / E2 / E3. **Alias; tidak ada baris di `tbl_events`**, diputar `RelationshipProgressionManager.PlayEndingAtDay60` | `GameManager.MulaiHari` | H60 Pagi, memakai seluruh hari | Adegan 1–3: `FLAG:ms5a_selesai` dan belum `ms5b_selesai` | — | ONCE | DOC `events/st_ms5b_epilog.md`. Node 17400–17499 (adegan), 17500–17599 (ending), 19100–19299 (epilog), 19300–19399 (akibat hasil ujian: `uts_lulus` / `uts_gagal` × `uas_passed`); opsi 17401–17409. Tidak mengubah stat, Guanxi, rumor, atau janji. Ending dihitung sekali sebelum Adegan 1 (`ending_final`), dan UAS (`uas_passed`) dihitung di awal H60 |
| 1510 (`ST-EA1`) | Yang Selalu Hadir: Edelweiss mengurus logistik semua orang; Devano menawarkan bantuan (kèqi dari sisi penerima, hitungan tiga) | BLOCK_START | H13–14 Siang; cadangan H15 Malam (H16 Malam bila MS2 belum terjadi) | `KNOWN:104 && GX:104 >= @ea1_min_gx && rumor_level < 2 && LN:104 < 40 && MH >= @withdrawn_mh_below && PRESENT:104` | 60 | ONCE | DOC `events/st_ea1_yang_selalu_hadir.md`. Node 16600–16699. Guanxi +1 s.d. +5 (rentang Hari 6). Fallback `fb_ST-EA1` bila jendela habis (arc tertutup). Kunci config baru `ea1_min_gx` = 30 |
| 1511 (`ST-EA2`) | Kabar dari Rumah: Edelweiss menarik diri setelah izin dari Mama ("nggak apa-apa nggak pulang"); pemain membaca penolakan sungguhan dan memilih tinggal tanpa membawa tugas | BLOCK_START | H24 Siang; cadangan Malam H25–28 | `FLAG:ea1_done && GX:104 >= @ea2_min_gx && rumor_level < 2 && LN:104 < 40 && MH >= @withdrawn_mh_below && PRESENT:104` | 60 | ONCE | DOC `events/st_ea2_kabar_dari_rumah.md`. Node 16700–16799. Guanxi −2 s.d. +5. Fallback `fb_ST-EA2` bila jendela habis (arc tertutup). Kunci config baru `ea2_min_gx` = 45. Tanpa janji di `tbl_promises` |
| 1512 (`ST-EA3`) | Dijemput: Edelweiss (tetap di Canghai, tidak pulang) duduk sendirian di anak tangga kota lama; Devano datang tanpa diminta dan menjemputnya kembali ke asrama | BLOCK_START | H41 Siang; cadangan Siang H42 dan H48 | `FLAG:ea2_done && GX:104 >= @ea3_min_gx && rumor_level < 2 && LN:104 < 40 && MH >= @withdrawn_mh_below && PRESENT:104` dan hari ∈ {41, 42, 48} | 60 | ONCE | DOC `events/st_ea3_dijemput.md`. Node 16800–16899. Memakai blok Siang dan Malam di hari yang sama (tanpa efek aktivitas). Guanxi +2 s.d. +10 pada jalur datang; jalur tidak datang 0 (`ea3_missed`). Fallback `fb_ST-EA3` bila jendela habis. Kunci config baru `ea3_min_gx` = 60. Tanpa janji di `tbl_promises` |
| 1530 (`ST-YM1`) | Ruang Latihan: Devano mendengar frasa viola yang selalu berhenti di titik yang sama; Yang Mei tertawa tanpa menahan diri, dan satu gambar tentang tawa itu (foto kereta di kameranya, atau halaman sketsa Yang Mei) ada di tangan Devano; yang diuji adalah apakah ia menjawab atas nama Yang Mei atau bertanya padanya | BLOCK_START | H26 Siang; cadangan Siang H28, H29, lalu H31–32 | `KNOWN:103 && GX:103 >= @ym1_min_gx && rumor_level < 2 && LN:103 < 40 && MH >= @withdrawn_mh_below && PRESENT:103` | 60 | ONCE | DOC `events/st_ym1_ruang_latihan.md`. Node 17600–17799 (fallback 17790). Guanxi −2 s.d. +5 (jalur foto) dan −1 s.d. +5 (jalur sketsa). Fallback `fb_ST-YM1` (alias `1535`) bila jendela habis (arc tertutup, YM2 dan YM3 tidak terpicu). Kunci config baru `ym1_min_gx` = 30. Janji foto berumur panjang (`ym1_foto_janji`) tidak masuk `tbl_promises`; lihat K21. Alias `1530`/`1535` dipakai di database. **Diimplementasikan 24 Des 2026** |
| 1531 (`ST-YM2`) | Cuaca: badai datang satu setengah jam lebih awal dan rencana Yang Mei buyar; Devano menemukannya di ruang alat dan harus bertanya dengan cara yang bisa dijawab tanpa suara. Lahirnya kode pintu terbuka satu senti dan rekaman badai | BLOCK_START | H38 Siang; cadangan H44 Siang (hanya hari badai) | `(DAY == 38 \|\| DAY == 44) && FLAG:ym1_done && GX:103 >= @ym2_min_gx && RUMOR < 2 && LN:103 < 40 && MH >= @withdrawn_mh_below && PRESENT:103` | 60 | ONCE | DOC `events/st_ym2_cuaca.md`. Node 17800–17999 (fallback 17990). Guanxi −2 s.d. +5. Fallback `fb_ST-YM2` (alias `1536`) di H45–46 Malam. Kunci config baru `ym2_min_gx` = 45. Event 1003 dibatasi ke `DAY <= 33`. **Diimplementasikan 24 Des 2026** |
| 1532 (`ST-YM3`) | Pameran: karya Yang Mei dibuka untuk umum; tiga tekanan (pujian yang membandingkan, permintaan foto, pertanyaan soal takut petir) menguji apakah Devano menjawab atas namanya atau bertanya padanya; janji foto YM1 ditagih | BLOCK_START | H55 Siang; cadangan H56 Siang | `(DAY == 55 \|\| DAY == 56) && FLAG:ym2_done && GX:103 >= @ym3_min_gx && RUMOR < 2 && LN:103 < 40 && MH >= @withdrawn_mh_below && PRESENT:103` | 60 | ONCE | DOC `events/st_ym3_pameran.md`. Node 18000–18299 (fallback 18290). Guanxi −12 s.d. +10 (dengan janji), −6 s.d. +8 (foto tanpa janji), −4 s.d. +8 (tanpa foto). Fallback `fb_ST-YM3` (alias `1537`) di H57. Kunci config baru `ym3_min_gx` = 60. Tambal: event 10 `max_day` 54; event 1475 baris `ym3_done`. **Diimplementasikan 24 Des 2026** |
| 1540 (`ST-LH1`) | Grup Kelas: Haoran mengumumkan ruang ujian yang salah di grup kelas; Devano memegang koreksinya dan memilih cara membetulkan teman tanpa menjadikannya tontonan | BLOCK_START | H25 Malam; cadangan Malam H27, H28 | `(DAY == 25 \|\| DAY == 27 \|\| DAY == 28) && KNOWN:102 && GX:102 >= @lh1_min_gx && rumor_level < 2 && LN:102 < 40 && MH >= @withdrawn_mh_below && PRESENT:102` | 60 | ONCE | DOC `events/st_lh1_grup_kelas.md`. Node 18300–18499 (fallback 18490). Guanxi −2 s.d. +5. Fallback `fb_ST-LH1` (alias `1545`) di H29 Pagi/Siang. Kunci config baru `lh1_min_gx` = 30. **Diimplementasikan 24 Des 2026** |
| 1541 (`ST-LH2`) | Malam di Lab: tiga permintaan terbuka di layar Haoran, satu proyek miliknya tertutup di belakang; ia mencari satu kalimat untuk menolak | BLOCK_START | H43 Malam; cadangan H46 Malam | `(DAY == 43 \|\| DAY == 46) && FLAG:lh1_done && GX:102 >= @lh2_min_gx && rumor_level < 2 && LN:102 < 40 && MH >= @withdrawn_mh_below && PRESENT:102` | 60 | ONCE | DOC `events/st_lh2_malam_di_lab.md`. Node 18500–18699 (fallback 18690). Guanxi 0 s.d. +5. Fallback `fb_ST-LH2` (alias `1546`) di H47 atau H49 Malam. Kunci config baru `lh2_min_gx` = 45. **Diimplementasikan 24 Des 2026** |
| 1542 (`ST-XB1`) | Jam Konsultasi: dua kotak jawaban kosong di kertas UTS membawa Devano ke ruang Xiang Bai; ia belajar membedakan yang diketahui (pena) dari yang belum (pensil) | BLOCK_START | H31 Siang; cadangan Siang H32, H33 | `(DAY >= 31 && DAY <= 33) && KNOWN:101 && GX:101 >= @xb1_min_gx && rumor_level < 2 && LN:101 < 40 && MH >= @withdrawn_mh_below && PRESENT:101` | 60 | ONCE | DOC `events/st_xb1_jam_konsultasi.md`. Node 18700–18899 (fallback 18890). Guanxi −2 s.d. +5. Fallback `fb_ST-XB1` (alias `1547`) di H33 Malam atau H34 Pagi/Siang; XB2 lalu tidak terpicu. Kunci config baru `xb1_min_gx` = 20. **Diimplementasikan 24 Des 2026** |
| 1543 (`ST-XB2`) | Menjelang UAS: Xiang Bai memperlihatkan buku catatannya tentang Devano, satu baris per minggu menurut pilihan pemain, dan satu halaman pensil berisi hal yang tidak ia ketahui | BLOCK_START | H50 Siang; cadangan Siang H51, H52 | `(DAY >= 50 && DAY <= 52) && FLAG:xb1_done && GX:101 >= @xb2_min_gx && rumor_level < 2 && LN:101 < 40 && MH >= @withdrawn_mh_below && PRESENT:101` | 60 | ONCE | DOC `events/st_xb2_menjelang_uas.md`. Node 18900–19099 (fallback 19090). Guanxi 0 s.d. +5. Fallback `fb_ST-XB2` (alias `1548`) di H54 Siang/Malam. Kunci config baru `xb2_min_gx` = 35. **Diimplementasikan 24 Des 2026** |
| 1440–1441 | 调休: kuliah di hari Minggu (H7) dan Sabtu (H27) | BLOCK_START | H7 Pagi, H27 Pagi | lihat file | 93 | ONCE | DOC `events/ev144x_tiaoxiu.md`. Berisi spesifikasi `tbl_calendar_days` (libur nasional + hari masuk pengganti) dan kunci `late_class_*` |
| 1 | Ledakan rumor kampus | BLOCK_START | H1–H60 | `min_rumor_level 3` | 90 | ONCE_PER_ONSET | ADA (node 3001) |
| 4 | Peringatan dini Edelweiss (NPC Pemandu) | BLOCK_START | H1–H60 Pagi, kecuali pagi penanda 1420–1422 | `min_rumor_level 1`, tanpa syarat kedekatan (25 Des 2026; dulu H10–H20, afeksi ≥ 1, tanpa syarat rumor). `npc_id` 101 → 104 | 80→78 | ONCE | ADA |
| 6, 7, 1001 | Festival, open house, UTS | — | tetap | — | 65, 65, 95 | ONCE | ADA |
| 8, 9, 10, 1002, 1050 | Event NPC lama | — | tetap | `is_npc_initiative 1` | tetap (40–60) | ONCE | ADA |
| 1003 | Badai di perpustakaan | BLOCK_START | — | `FLAG:weather_thunderstorm && !AWAY:103 && DAY <= 33` | 70→60 | ONCE | ADA. Dibatasi ke H33 (24 Des 2026) supaya tidak muncul lagi sesudah ST-YM2. **Bergantung cuaca acak**, lihat bagian 7 |

Penanda kalender 1420–1422 punya alasan yang sama dengan EV-02a: pengali yang bekerja diam-diam tidak terasa
sebagai "minggu ujian". Setiap pengali kalender (Q6) harus punya pembuka yang terlihat pemain.

Ambang loneliness per NPC (40/60/75/90) **bukan** event VN. Efeknya sudah jalan sebagai aturan (`03` bagian C).
Ajakan NPC terhenti otomatis lewat `is_npc_initiative` + `ln_stop_invite`.

### 6.6 Event lama yang bentrok dengan naskah

Jangan hapus baris. Tambah kolom `is_enabled INTEGER DEFAULT 1` ke `tbl_events` dan nonaktifkan bila perlu.

| ID | Bentrok | Default (pakai bila Dio belum memutuskan) |
|---|---|---|
| 101 Pertemuan Pertama Yang Mei (H1 Pagi) | Naskah Hari 4 adalah pertemuan pertama dengan Yang Mei ("tidak bertemu di Hari 1–3"); `PREP_D4` menginisialisasi relasi 103 di Hari 4 | `is_enabled = 0` |
| 102 Memesan Makanan di Kantin (H2 Siang, `min_lang 25`) | Gerbang 25 mustahil di Hari 2 (LP awal 5) → selalu jalur gagal. Tumpang tindih dengan UR-02 + salah menu dan EV-02d | `is_enabled = 0` |
| 105 Ajakan Akhir Pekan Yang Mei (H5 Siang) | Naskah EV-02g: yang mengajak Edelweiss, Yang Mei ikut. Dua ajakan untuk Sabtu yang sama | `is_enabled = 0`; 1126 mengeset `d6_outing_accepted`, `weekend_outing_accepted` tetap diterima sebagai alias |
| 1101 Pengingat Izin Tinggal (H2–7 Pagi) | EV-01a + tugas HUD sudah memberi tahu; EV-01c menangani terlambat | `is_enabled = 0`, node 11001/11002 dibiarkan |
| 103 Lab Mianzi (H3 Pagi, `min_etiq 20`) | Bukan bentrok jadwal. Tapi CE awal 10 → hampir selalu jalur gagal Mianzi di Hari 3 | Pertahankan. Catat di laporan bahwa gerbang 20 tidak bisa dicapai di Hari 3 tanpa 2× SO-01 |
| 2, 3 | Lihat 6.3 | Ubah, jangan nonaktifkan |

### 6.7 Naskah EV-01 dan EV-02

Dio sudah mengekspor kedua dokumen (1 Des 2026). Lokasinya di akar `AgentDocs/`, bukan di `events/`:

- `Assets/AgentDocs/EV-01 Urus Izin Tinggal — Tokimemo TA.md`
- `Assets/AgentDocs/EV-02 Minggu Culture Shock — Tokimemo TA.md`

Baca dari sana; jangan memindahkan atau mengganti namanya. Angka di kedua naskah ditulis sebelum Fase 6:
ikuti aturan 5.2 (katalog dan config yang menang, naskah hanya memberi efek khusus event).

Flag dari naskah yang **sudah dibaca** kode/node lain dan harus diset oleh event di atas:
`ev02c_tanya_edelweiss`, `ev02d_bersama_edelweiss`, `ev02d_traktir_aktif` (atau janji di `tbl_promises`),
`d6_outing_accepted`, `missed_lab_report`, `seen_toilet`, `ur01_admin_done`, `residence_late`,
`card_due_day`, `card_collected`.

Naskah event lain ada di `AgentDocs/events/` (ditulis 1 Des 2026): `ev1130_debut_haoran.md`,
`ev120x_status_onset.md`, `ev130x_gagal_bahasa.md`, `ev14xx_sosial_kalender.md`, `ev143x_zhongqiu.md`,
`ev144x_tiaoxiu.md`, `ev145x_libur_nasional.md`, `ev146x_minor_hari01_30.md`, `ev147x_minor_hari31_60.md`, `ev148x_pintu_arc.md`, `st_ms1_penugasan.md`, `st_ms2_presentasi_proposal.md`, `st_ms3_krisis_tengah.md`, `st_ms4_pemeriksaan_ii.md`, `st_ms5_presentasi_akhir.md`, `st_ea1_yang_selalu_hadir.md`, `st_ea2_kabar_dari_rumah.md`, `st_ea3_dijemput.md`, `st_ym1_ruang_latihan.md`, `st_ym2_cuaca.md`, `st_ym3_pameran.md`. Setiap file punya metadata,
naskah, daftar flag, matriks efek, dan kasus uji. Salin teksnya apa adanya. Kasus uji di file-file itu masuk T10.

---

## 7. Determinisme (wajib sebelum sidang)

Proposal mengklaim parameter "tidak dibuat secara acak". Tiga tempat masih memakai `UnityEngine.Random`:

| Lokasi | Sekarang | Ganti dengan |
|---|---|---|
| `WeatherSystem.RollDailyWeather` | Roll 60/25/15 tiap pagi | Tabel baru `tbl_weather_calendar(day INTEGER PRIMARY KEY, weather TEXT)`, 60 baris di-seed dengan proporsi yang sama (36 Cerah / 15 Berawan / 9 HujanBadai) dalam pola tetap. Dio boleh mengedit harinya. Event 1003 jadi bisa diprediksi dan diuji. |
| `MorningGreetingManager` baris 80, 108 | Pilih NPC dan baris sapaan acak | NPC: Guanxi tertinggi, seri → `npc_id` terkecil. Baris: indeks `(currentDay − 1) mod jumlah_baris`. |
| `RelationshipProgressionManager` baris 251 | Pilih node kasual acak | Indeks `(currentDay + npcId) mod jumlah_baris`. |

Bila ada pemanggilan `Random` lain di luar `Scripts/Editor`, perlakukan sama dan laporkan.
Tes: jalankan simulasi yang sama dua kali → `tbl_event_log` identik (bagian 8).

---

## 8. Verifikasi

Tes EditMode baru `EventScheduleTests` (murni C#, memakai `EventEvaluationContext` + `HeadlessSimulationRunner`).
`HeadlessSimulationRunner` perlu memanggil evaluator event di titik cek yang sama dengan gameplay, dengan
**pilihan default per arketipe** untuk opsi event (mis. Balanced memilih opsi pertama yang aman, Penyendiri
menolak ajakan dengan `DECLINE_SILENT`). Tanpa ini, efek stat event tidak masuk balancing dan angka simulasi
berbeda dari permainan.

| # | Tes | Lulus bila |
|---|---|---|
| T1 | Jadwal minggu 1, keempat arketipe | Urutan di log sama dengan tabel 6.1; tiap titik cek ≤ `event_max_per_trigger` |
| T2 | Event wajib tidak hilang | 1120, 1110, 1001 terpicu tepat sekali; 104 terpicu sekali (boleh tertunda); 1112 terpicu **iff** izin belum selesai di akhir hari 7 |
| T3 | Izin tinggal selesai | Semua arketipe punya `ur01_admin_done = 1` paling lambat hari 8 (tidak ada softlock) |
| T4 | Onset tidak spam | PureAcademic: event Sakit `FULL` tepat 1×, sisanya `TOAST` |
| T5 | Deterministik | Dua kali jalan dengan arketipe sama → `tbl_event_log` identik baris per baris |
| T6 | Graf flag | Setiap `FLAG:x` / `req_flag_name` yang dibaca event atau node diset oleh minimal satu opsi/aksi/event. Daftar yang tidak diset = gagal |
| T7 | Referensi | Setiap `start_node_id`, `chain_after`, `prereq_event_id` menunjuk baris yang ada; setiap `@kunci` ada di config |
| T8 | Gerbang Hari 4 | `gate_d4_lp` sama dengan rumus K7 yang berlaku; state uji "LP awal + 2× AK-04 tanpa Brain Fog" lolos gerbang, "LP awal + 1× AK-04" tidak |
| T9 | Regresi | 69 tes `EventManagerConditionTests`, `Day4AndDay6NarrativeTests`, `BalancingTargetVerificationTests` tetap lulus |
| T10 | BVA naskah | Kasus uji di bagian "Kasus uji Black-Box" dokumen EV-01 (15 kasus) dan EV-02 (10 kasus) dijadikan tes, **dengan angka dibaca dari config**, bukan angka di naskah |

Setelah T1–T10 lulus, jalankan ulang balancing 60 hari. Bila efek event menggeser target `05` keluar
rentang, setel ulang hanya parameter yang diizinkan di `05`, lalu catat.

---

## 9. Urutan kerja Fase 7

Kerjakan per subfase, laporkan, berhenti bila subfase merusak alur lama.

| Subfase | Isi | Selesai bila |
|---|---|---|
| 7a | Skema: kolom baru `tbl_events`/`tbl_game_events` (`trigger_point`, `trigger_param`, `repeat_mode`, `cooldown_days`, `toast_text`, `chain_after`, `blocked_by_status`, `is_npc_initiative`, `condition_expr`, `on_start_action`, `on_complete_action`, `is_enabled`), `tbl_event_log` + save, `tbl_weather_calendar`, kunci config bagian 5.1, `tbl_calendar_days` (spesifikasi di `events/ev144x_tiaoxiu.md` bagian 0; `IsWorkday()` membaca tabel ini), `tbl_npc_presence` + atom `AWAY:`/`PRESENT:` (spesifikasi di `events/ev145x_libur_nasional.md` bagian 0) | Migrasi idempoten 2× berturut-turut |
| 7b | Engine: titik cek, rantai, repeat mode, `@kunci` & atom baru di evaluator, `EventActionRunner`, pindahkan kasus khusus `if eventId` ke kolom aksi. | T7, T9 lulus; perilaku Hari 4/6/7/30 tidak berubah |
| 7c | Determinisme (bagian 7). | T5 lulus |
| 7d | Seed: remap prioritas, nonaktifkan/perbaiki event lama (6.6), event EV-01/EV-02 dari `events/*.md`, status onset, gagal bahasa, perbaikan R01 → R10, aktivitas UR-06. Ganti angka mati di `condition_expr` dengan `@kunci`. | T1–T4, T6, T8 lulus |
| 7e | Seed naskah dari `events/ev1130_debut_haoran.md`, `ev120x_status_onset.md`, `ev130x_gagal_bahasa.md`, `ev14xx_sosial_kalender.md` (1130, 1201–1203, 1301–1303, 1401, 1410–1412, 1420–1422). Atom `BLOCK:`, response code `GROUP_ARGUE_PUBLIC`, relasi Haoran "belum dikenal" sampai 1130 (pola `08` P3.2). | Semua bisa dipicu dan selesai tanpa error; kasus uji di keempat file lulus |
| 7f | Simulator memakai evaluator event, balancing ulang, T10, laporan. | Semua tes lulus; laporan ditambah bagian "Fase 7" |

Laporan Fase 7 ditambahkan ke `LAPORAN_IMPLEMENTASI.md` (bagian baru, jangan menimpa isi lama), berisi:
daftar event aktif beserta pita prioritasnya, event yang dinonaktifkan dan alasannya, baris `condition_expr`
yang diubah, hasil T1–T10, perubahan angka balancing, dan daftar `[TODO-NARASI]` baru.

---

## 10. Keputusan Dio (default dipakai sampai diubah)

| # | Hal | Default |
|---|---|---|
| K1 | Event 101 Yang Mei Hari 1 | Nonaktif (Hari 4 = pertemuan pertama) |
| K2 | Event 102 kantin Hari 2 | Nonaktif (diganti UR-02/salah menu + EV-02d) |
| K3 | Event 105 vs EV-02g | EV-02g menggantikan 105 |
| K4 | Event 1101 pengingat izin | Nonaktif |
| K5 | Penalti EV-01c: naskah −10, config `admin_late_gx_penalty` −5 | Pakai config (−5). Ubah config bila ingin −10; jangan tulis angka di node |
| K6 | Cuaca | Kalender tetap 60 hari dengan proporsi 60/25/15, hari badai bebas diedit Dio |
| K7 | Gerbang Hari 4 | Rumus `start_lp + 2 × delta_lang(AK-04)` → LP 9; CE `start_ce + delta_etiq(SO-01)` → 15. Alternatif bila Dio ingin memperhitungkan Brain Fog minggu 1: `start_lp + 2 × FloorGainMin1(delta_lang, brainfog_gain_mult)` → LP 7 |
| K8 | Debut Li Haoran | Hari 8 setelah kelas pagi; naskah di `events/ev1130_debut_haoran.md`. Haoran diperlakukan "belum dikenal" sampai event ini, sama seperti Yang Mei |
| K9 | Event 103 lab Mianzi dengan gerbang CE 20 di Hari 3 | Dipertahankan; Dio memutuskan apakah gerbang diturunkan atau jalur gagal memang disengaja |
| K10 | Brain Fog | Tanpa adegan VN, cukup badge + toast |
| K11 | Libur Hari Nasional H18–24 | Naskah di `events/ev145x_libur_nasional.md`; keputusan L1–L6 ada di Lampiran F file itu (UTS mulai H25, badai H12 pindah ke H11, Yang Mei dan Haoran pulang, tanpa penalti sunyi) |
| K12 | Minor event H9–60 | Naskah di `events/ev146x_minor_hari01_30.md` (1460–1466) dan `events/ev147x_minor_hari31_60.md` (1470–1483). Tanpa angka baru; hanya flag dan callback teks, sehingga balancing tidak perlu diulang. Butuh atom `APP:<kode>` (`WECHATPAY`, `ALIPAY`, `TAOBAO`, `BAIDUMAP`) |
| K13 | Pintu arc H9–43 | Naskah di `events/ev148x_pintu_arc.md` (1490–1495). Pintu menunjuk beat ST-* di `story_bible_dan_tabel_gate.md` §12. Hanya referensi, bukan syarat. Kalender story direvisi 2 Des 2026 (jendela ST-MS2, EA1, YM1, YM2, LH1, XB1, XB2 bergeser; lihat bible §5). Event 1003 harus ditambal dengan dua flag |
| K14 | Main story ST-MS1 dan ST-MS2 | Naskah di `events/st_ms1_penugasan.md` (1500) dan `events/st_ms2_presentasi_proposal.md` (1501). Topik proyek tetap: *Churn Early-Warning Context Graph with Evidence-Cited AI Answers* (keputusan Dio 2 Des). Event 9 dinonaktifkan. Hanya dua kunci config baru (`ms2_at_min`, `ms2_ap_min`), nilainya angka naskah sampai ada simulasi |
| K15 | Arc Edelweiss beat 1 | Naskah di `events/st_ea1_yang_selalu_hadir.md` (1510). Motif "hitungan tiga" dan satu benih "pesan dari rumah" untuk EA2. Alias ID 1510–1512 disarankan untuk EA1–EA3 |
| K16 | Arc Edelweiss beat 2 | Naskah di `events/st_ea2_kabar_dari_rumah.md` (1511). Keputusan Dio 2 Des: Edelweiss belum pernah pulang dalam dua tahun; kabarnya berupa izin dari Mama, bukan masalah di rumah. Edelweiss tidak meminta apa pun (selaras pintu 1492); jawaban yang benar adalah tinggal tanpa membawa tugas. Satu kunci config baru `ea2_min_gx` = 45 |
| K17 | Arc Edelweiss beat 3 | Naskah di `events/st_ea3_dijemput.md` (1512). Keputusan Dio 2 Des: Edelweiss tetap stay di Canghai dan tidak pulang; romansa hanya tersirat. "Dijemput" berarti Devano datang tanpa diminta dan membawa Edelweiss kembali ke asrama dari anak tangga ketujuh; tidak ada perjalanan pulang ke Indonesia. **Keputusan Dio 9 Des (dikunci):** S1 tanpa `SO-07` (`ADVANCE_TO:EndOfDay`), S4 opsi D `"Ayo pulang."` dipertahankan, S13 `DAY ==` terverifikasi di `SimConditionEvaluator` (lulus `T5`), S14 kalimat `"Dua tahun."` & `"Itu asrama. Ada tangganya."` keduanya dipertahankan. Satu kunci config `ea3_min_gx` = 60 (terverifikasi tercapai di audit Bagian 24) |
| K18 | Main story ST-MS3 | Naskah di `events/st_ms3_krisis_tengah.md` (1502, 1520, 1521: tiga ID karena memotong H34–36, satu event cerita per hari). Jalur dibantu bila ≥ 2 beat dari {EA1, EA2, YM1, LH1, XB1} selesai; selain itu solo. Tiga kunci config baru: `ms3_mh_solo` (−15), `ms3_mh_dibantu` (−5), `ms3_mh_bantu` (+6); satu aksi baru `MS3_JALUR`. Kejujuran tentang titik abu-abu menyelamatkan satu tingkat hasil; menyamarkan membatasinya. Bantuan yang diterima menjadi janji "sebut namanya" (J untuk ending). Rentang node 16900–17099. **Keputusan Dio 9 Des (dikunci):** S2 Event 1478 dipindah ke H40 Siang (Jumat) agar Bab B mempertahankan `ADVANCE_TO:Malam`; S5 `ms3_samarkan` tanpa penalti Guanxi Xiang Bai (hanya membatasi hasil setinggi `sebagian`, konsisten dengan MS2); S8 jebakan kèqi Edelweiss di 6b = 2 dihitung ingkar janji (`−10` GX via `@promise_broken_gx`). Terimplementasi penuh pada Fase 7p (Bagian 25 `LAPORAN_IMPLEMENTASI.md`, lulus 192/192 tes EditMode) |
| K19 | Main story ST-MS4 | Naskah di `events/st_ms4_pemeriksaan_ii.md` (1503, satu ID, M, Pagi H45; cadangan H46–47 dapat menggeser minor event 1476). Biaya peluang UAS lawan proyek dimodelkan sebagai jumlah blok kerja dengan mekanisme janji MS2; dua kunci config baru `ms4_slot_penuh` (3) dan `ms4_slot_inti` (1); aksi `MS4_INIT`, `MS4_HITUNG`, `MS4_RENCANA:<penuh\|inti\|tunda>`. Tawaran Xiang Bai (hanya `xb1_done`) diucapkan satu kali. **Keputusan Dio 9 Des (dikunci):** S4 terverifikasi audit H45–H53 menyediakan **16–17 blok kualifikasi** (5–8 tanpa begadang; `PureAcademic` 7 blok aktual) sehingga `ms4_slot_penuh = 3` dipertahankan dan Event `7` Open House tetap tanpa `CONSUME_SLOT`; S7 Rencana Tunda tanpa penalti Guanxi dengan **kontrak keras di MS5** (tanpa demo hidup + hasil presentasi turun 1 tingkat); S1–S3/S5/S6/S8/S9 dikunci sesuai saran penyusun; janji NPC `101` (`ms4_promise_active`) dilindungi dari pelunasan tidak sengaja oleh aktivitas sosial biasa. Rentang node 17100–17199; MS5 mulai 17200. Terimplementasi penuh pada Fase 7q (Bagian 26 `LAPORAN_IMPLEMENTASI.md`, lulus 199/199 tes EditMode) |
| K20 | Main story ST-MS5A | Naskah di `events/st_ms5_presentasi_akhir.md` (1522, satu ID, L, Pagi H58). **Keputusan Dio 9 Des (dikunci):** S1 epilog & penentuan ending dipindahkan ke `ST-MS5B` (`1523`, H60, node `17400–17599`) setelah UAS selesai; S2 ambang `ms5_at_min = 70` & `ms5_ap_min = 70` terverifikasi lewat telemetri H58 aktual (`Balanced`/`PureAcademic`/`Penyendiri` `98–100`, `PureSocial` `13/62`); S3 aturan Tunda penuh (`graf_ok = 0` + turun 1 tingkat) dipertahankan agar kontrak keras MS4 benar-benar menurunkan `Balanced + Tunda` dari `baik` ke `cukup`; S5 listrik padam seragam (2A tetap lolos `gangguan_ok`); S6 janji tertulis 3D (`MS5_JANJI_TERTULIS`, batas H59, syarat `AK-03` ≥ 1× + pengaman janji NPC 101); S7 slot H58 Pagi dicadangkan lewat pengecualian Event `1` (`!(DAY == 58 && BLOCK:Pagi)`); S9 `ms4_cadangan_dua` = flashdisk Yang Mei, `ms4_catatan_perubahan` = catatan perubahan di samping graf dari Haoran; S4/S8/S10–S12 sesuai saran penyusun. Aksi baru `MS5_INIT`, `MS5_JANJI_TERTULIS`, `MS5_HASIL`. Terimplementasi penuh pada Fase 7r (Bagian 27 `LAPORAN_IMPLEMENTASI.md`, lulus 204/204 tes EditMode) |
| K21 | Arc Yang Mei beat 1 | Naskah di `events/st_ym1_ruang_latihan.md` (1530, M, Siang H26; cadangan H28, H29, H31–32). **Diterima secara garis besar (9 Des), belum dikonfirmasi satu per satu:** (1) lokasi ruang latihan, bukan studio, supaya studio lantai empat di MS3 tetap menjadi hal baru; (2) janji foto berumur panjang (`ym1_foto_janji`) yang ditagih YM3, di luar `tbl_promises` yang bertenggat 3 hari (hanya flag, atau satu entri janji ke J; belum diputuskan); (3) isi karya YM3 (instalasi rekaman badai) adalah usulan penyusun dan tidak disentuh YM1. Jalur tanpa foto memakai halaman sketsa, menggantikan "bertanya soal kamera" di bible §4. Benih petir hanya ruangan kedap suara dan celah pintu; ketakutannya tidak disebut. Kalimat "Kalau minta dulu" identik dengan echo di MS3. Satu kunci config baru `ym1_min_gx` = 30. **Diimplementasikan 24 Des 2026** (seed `st_ym1_ruang_latihan_v1.sql`; LAPORAN §28). Janji foto hanya flag, tidak masuk J (keputusan Dio 24 Des). Terbuka: S16 (aturan penentu dua arc di hari yang sama; engine hanya memisahkan arc dari main story) |
| K22 | Arc Yang Mei beat 2 dan 3 | Naskah di `events/st_ym2_cuaca.md` (1531) dan `events/st_ym3_pameran.md` (1532), ditulis 24 Des 2026. **Diimplementasikan 24 Des 2026** bersama YM1 (seed `st_ym2_cuaca_v1.sql`, `st_ym3_pameran_v1.sql`; tambal 1003 / 10 / 1475; LAPORAN §28), jadi cabang `ym3_done` di ST-MS5A bisa muncul. **Keputusan Dio 24 Des:** janji cerita (YM3 dan ST-MS3) tidak dihitung di `EndingRules.PromiseBalance`, hanya mengubah Guanxi; `ym3_done` tetap terset walau janji foto diingkari |
| K23 | Arc Li Haoran | Naskah di `events/st_lh1_grup_kelas.md` (1540) dan `events/st_lh2_malam_di_lab.md` (1541). **Diimplementasikan 24 Des 2026** dengan semua default Lampiran E (LAPORAN §29). Terbuka: proyek pribadi Haoran (penghitung kucing di LH2; milestone lama node 7251 yang menyebut "engine visual" sudah dinonaktifkan, K24); jendela pintu 1495 (usul H40–44, saat arc Xiang Bai ditulis); badge arc untuk NPC 102 |
| K24 | Arc Xiang Bai | Naskah di `events/st_xb1_jam_konsultasi.md` (1542) dan `events/st_xb2_menjelang_uas.md` (1543). **Diimplementasikan 24 Des 2026** dengan default Lampiran E (LAPORAN §32). Lima milestone lama `tbl_character_events` 1–5 dinonaktifkan (`is_enabled = 0`, keputusan Dio 24 Des). Terbuka: jendela pintu 1495 (lihat K23) |
| K25 | Main story ST-MS5B | Naskah di `events/st_ms5b_epilog.md` (1523). **Diimplementasikan 24 Des 2026** dengan default Lampiran E (LAPORAN §33). S2 disetujui Dio 24 Des: Hari 0 node 9023 menjadi "Dua bulan doang". S10 (halaman penutup survei) tidak dipakai, keputusan Dio 24 Des |
