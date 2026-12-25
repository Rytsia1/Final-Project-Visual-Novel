# 03 — Modifier, Rumus Turunan Survei, dan Aturan Sosial

Semua angka di file ini masuk `tbl_balance_config` dengan kolom `source` berisi rujukan survei. Persentase
selalu = jumlah responden ÷ 32.

## Tiga rumus turunan (inilah metodologi yang dipertahankan di sidang)

| Rumus | Dipakai untuk | Contoh |
|---|---|---|
| **Pengali biaya = 1 + %** | Modifier kalender (Q6) | UAS 22/32 = 69% → ×1,69 |
| **Penalti = −round(10 × %)** | Pelanggaran etika Tongxin (Q10) | Chat larut malam 19/32 = 59% → −6 |
| **Kehilangan = −round(10 × (1 − % / %maks))** | Respons menolak ajakan (Q11) | Lugas 28% vs maks 41% → −3 |
| **Urutan ambang mengikuti frekuensi** | Status efek (Q7), dampak isolasi (Q13), gerbang bahasa (Q9) | Lebih sering dialami → terpicu lebih dulu |

Simpan persentase mentah di config (`*_pct`), lalu **hitung nilai turunannya di kode** dari persentase itu —
jangan simpan hasil akhir saja. Dengan begitu, bila data survei bertambah, cukup ganti persentase.

Pembulatan (eksplisit, jangan pakai `Mathf.RoundToInt` yang banker's rounding):
- `RoundHalfAwayFromZero(x)` = `(int)Math.Round(x, MidpointRounding.AwayFromZero)`.
- Biaya yang dikali pengali: `ceil(|biaya| × pengali)` lalu diberi tanda negatif lagi.
- Gain yang dikali pengali < 1 (Brain Fog, lab LP rendah): `floor(gain × pengali)`, minimum 1 bila gain dasar > 0.

## A. Modifier kalender (Q6)

Hari 1 = Senin 14 Sep 2026; kalender 60 hari. Jendela hari disimpan di config agar mudah digeser.

| Periode | Resp. | % | Pengali | Jendela hari v1 | Berlaku pada |
|---|---|---|---|---|---|
| UAS / evaluasi proyek lab | 22 | 69% | ×1,69 | 54–60 | biaya MH aktivitas kategori Akademik |
| Bulan awal kedatangan | 15 | 47% | ×1,47 | 1–7 | biaya MH **semua** aktivitas |
| UTS | 10 | 31% | ×1,31 | 24–30 | biaya MH aktivitas kategori Akademik |
| Musim dingin / cuaca ekstrem | 7 | 22% | ×1,22 | 50–60 | biaya PH semua aktivitas |
| Beban konstan tiap minggu | 7 | 22% | — | setiap hari | bukan pengali: hari tanpa interaksi sosial apa pun → MH −5 di akhir hari |

Bila dua jendela tumpang tindih pada stat yang sama, **ambil pengali terbesar**, jangan dikalikan berantai.
`WeatherSystem` (Cerah/Berawan/HujanBadai) tetap jalan apa adanya; tidak digabung dengan musim dingin kecuali
Dio memutuskan lain (`06` #6).

## B. Status efek (Q7)

Lihat tabel di `01_STAT.md`. Config: `brainfog_mh_below = 40`, `homesick_mh_below = 25`,
`withdrawn_mh_below = 15`, `sick_ph_below = 15`, `brainfog_gain_mult = 0.5`, `homesick_social_mh_mult = 0.5`,
`withdrawn_extra_loneliness = 5`.

## C. Dampak isolasi per NPC (Q13) — ambang `loneliness_meter`

| Dampak | Resp. | % | Ambang | Efek |
|---|---|---|---|---|
| Rekan berhenti mengajak | 15 | 47% | ≥ 40 | NPC tidak lagi memicu ajakan/event inisiatif NPC (cek `RelationshipProgressionManager`, `MorningGreetingManager`, event `tbl_game_events` dengan `req_npc_id`). |
| Hubungan canggung | 13 | 41% | ≥ 60 | Gain GX dari NPC itu ×0,5. |
| Ketinggalan info tugas/lab | 11 | 34% | ≥ 75 | Saat UTS/evaluasi akhir: AT dan AP −3 per NPC sekelas yang berada di ambang ini. |
| Dianggap tertutup (gosip) | 7 | 22% | ≥ 90 | `rumor_contribution` +5 per hari. |
| Tidak berdampak apa-apa | 14 | 44% | — | Alasan laju decay dibiarkan pelan (5/hari): dampak pertama baru muncul di hari ke-8. |

**Konflik dengan kode lama** (`SocialManager.ProsesAkhirHari`): sekarang rumor bertambah di loneliness ≥ 80 dan
`globalRumorLevel` naik di ≥ 50 / ≥ 80 / ≥ 100. Default yang harus kamu pakai: ganti ambang penambahan rumor
per-NPC menjadi ≥ 90 (dari config), **pertahankan** logika `globalRumorLevel` 0–3 dan `EksekusiLedakanRumor`
apa adanya, tetapi pindahkan ambang 50/80/100 ke config juga. Lihat `06` #3.

## D. Etika chat Tongxin ke Laoshi (Q10)

Dipakai oleh SO-02 (bila target Xiang Bai) dan IZ-01. Implementasikan sebagai **penyusun pesan** sederhana:
pemain memilih 4 hal, lalu sistem menghitung penalti.

| Pilihan di penyusun pesan | Pelanggaran | Resp. | % | Penalti GX |
|---|---|---|---|---|
| Waktu kirim: "Sekarang (22.30)" vs "Besok pagi" — hanya muncul bila blok = Malam | Chat larut malam | 19 | 59% | −6 |
| Sapaan: 您 (nín) vs 你 (nǐ) | Pakai nǐ | 16 | 50% | −5 |
| Pembuka: salam + nama + kelas vs langsung ke inti | Tanpa salam & identitas | 13 | 41% | −4 |
| Format: teks vs voice note | Voice note | 8 | 25% | −3 |
| (event grup kelas, bukan penyusun pesan) | Membantah koreksi di grup | 12 | 38% | −4 |

Lolos semua: CE +1 (SO-02) atau CE +2 (IZ-01). Penalti dijumlahkan. Untuk SO-02 ke NPC **selain** dosen, cek
etika tidak berlaku (data Q10 khusus tentang Laoshi).

Balasan ke teman di dalam event (1452, 1466, 1475) tetap memakai penyusun pesan, tetapi hanya menampilkan
pembuka dan format. Tanpa salam atau voice note memicu balasan singkat (cabang gagal), tanpa penalti GX.

Teks pilihan di penyusun pesan cukup label UI; isi pesan lengkap boleh berupa contoh singkat bertanda
`[TODO-NARASI]`.

## E. Respons menolak ajakan / beda pendapat (Q11)

Ini **nilai efek opsi dialog**, bukan aktivitas. Simpan sebagai config, dan sediakan helper agar penulis dialog
cukup mengisi kode respons di `tbl_dialogue_options` (kolom baru `response_code TEXT`), lalu `DialogueManager`
mengambil delta GX dari config.

| `response_code` | Respons | Resp. | % | Δ GX (peer) |
|---|---|---|---|---|
| `DECLINE_SOFT_PROMISE` | Menolak halus + janji waktu pengganti | 13 | 41% | 0, lalu janji |
| `DECLINE_BLUNT` | Lugas & terbuka saat itu juga | 9 | 28% | −3 |
| `DECLINE_PUBLIC_YES` | Iyakan di depan umum, bahas privat | 8 | 25% | −4 |
| `DECLINE_SILENT` | Diam / pakai teman sebagai penengah | 2 | 6% | −8, dan loneliness NPC +5 |

Janji (`DECLINE_SOFT_PROMISE`): buat entri janji ke NPC itu dengan tenggat 3 hari. Bila pemain melakukan
aktivitas sosial slot (SO-01/03/04/05/06/07) dengan NPC itu sebelum tenggat → GX +5; bila lewat → GX −10.
Ajakan yang diterima (EV-02g, 1410–1412) dihitung sebagai janji yang ditepati saat dijalani (GX +5, J +1). Bila batal
karena Sakit atau Burnout, janji tidak pernah dibuat, jadi tanpa penalti.
Simpan di tabel baru `tbl_promises` (+ tabel save paralel), lihat `04`.

Untuk dosen (Xiang Bai), nilainya **belum diputuskan** — lihat `06` #2. Sediakan kunci config terpisah
`decline_*_laoshi`; default sama dengan peer.

## F. Daftar kunci `tbl_balance_config` minimum

```
start_ph, start_mh, start_lp, start_ce, start_at, start_ap, start_snack_stock
rest_recover_ph, rest_recover_mh, late_recover_ph, late_recover_mh, sleep_recover_cap, nap_recover_ph, nap_recover_mh
no_social_day_mh_penalty
cal_uas_pct, cal_uas_start, cal_uas_end
cal_arrival_pct, cal_arrival_start, cal_arrival_end
cal_uts_pct, cal_uts_start, cal_uts_end
cal_winter_pct, cal_winter_start, cal_winter_end
brainfog_mh_below, homesick_mh_below, withdrawn_mh_below, sick_ph_below
brainfog_gain_mult, homesick_social_mh_mult, withdrawn_extra_loneliness, lab_low_lp_ap_mult
sick_izin_ph_recover
gate_lp_kuaidi, gate_lp_food, gate_lp_portal, gate_lp_lab, gate_lp_clinic, gate_lp_admin, companion_min_guanxi
ln_stop_invite, ln_awkward, ln_miss_info, ln_rumor, ln_awkward_gain_mult, ln_miss_info_acad_penalty, ln_rumor_per_day
rumor_level1_ln, rumor_level2_ln, rumor_level3_value
wechat_late_pct, wechat_ni_pct, wechat_no_greeting_pct, wechat_voice_pct, wechat_group_argue_pct
wechat_pass_ce_greet, wechat_pass_ce_izin
decline_soft_pct, decline_blunt_pct, decline_public_yes_pct, decline_silent_pct, decline_silent_loneliness
promise_window_days, promise_kept_gx, promise_broken_gx
bolos_at_penalty, bolos_gx_penalty, bolos_rumor
admin_deadline_day, admin_late_gx_penalty, admin_reminder_every_days
lp_tier1, lp_tier2, lp_tier3
```

Kolom `tbl_balance_config`: `config_key TEXT PRIMARY KEY, value REAL NOT NULL, source TEXT, notes TEXT`.
