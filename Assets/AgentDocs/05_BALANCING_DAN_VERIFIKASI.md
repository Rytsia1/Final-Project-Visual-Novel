# 05 — Balancing 60 Hari dan Verifikasi

## Kenapa balancing wajib, bukan opsional

Nilai v1 di sheet dikalibrasi dengan simulasi kasar **~28 hari**. Kalender game sebenarnya **60 hari** (UTS hari
30, ending hari 60). Akibat yang sudah terlihat tanpa menjalankan apa pun:

- AK-01 memberi AT +10 di ±43 hari kerja → AT bisa > 400. `PASS_THEORETICAL = 50` lolos di minggu kedua.
- LP: AK-04 +5 dan paparan sosial +1 per interaksi → pemain seimbang bisa melewati 75 (HSK 5–6). Data survei:
  53% responden naik **satu** kelompok level, banyak di antaranya setelah > 1 tahun tinggal.
- Simulasi 28 hari menunjukkan PH/MH sudah wajar dengan v1 (kuliah −10/−10, tidur +30/+20). Ini kemungkinan
  besar tetap berlaku, tapi buktikan untuk 60 hari.

## Yang BOLEH disetel ulang

- Besaran absolut gain LP / AT / AP / CE di `tbl_activities`.
- Besaran pemulihan (`rest_recover_*`, `late_recover_*`, `nap_recover_*`).
- Nilai absolut gerbang LP (urutannya tidak).
- `PASS_THEORETICAL` / `PASS_PRACTICAL` — pindahkan ke `tbl_balance_config` (`pass_theory`, `pass_practice`). Sejak 24 Des 2026 keduanya hanya untuk UTS; UAS memakai `uas_pass_theory` dan `uas_pass_practice`.
- Rentang AT/AP: pilih salah satu dan catat (`06` #4).

## Invarian (TIDAK boleh berubah — ini klaim metodologis skripsi)

1. Rumus turunan di `03`: pengali = 1 + %, penalti etika = −round(10 × %), Δ menolak = −round(10 × (1 − %/%maks)).
2. Urutan GX aktivitas sosial mengikuti Q12: SO-01 ≥ SO-03 ≥ SO-04 = SO-05 = SO-06 (SO-02 = setengah karena tanpa slot).
3. Urutan ambang status efek mengikuti Q7: Brain Fog (MH) terpicu paling dulu, Menarik Diri paling akhir.
4. Urutan ambang loneliness mengikuti Q13: berhenti mengajak < canggung < ketinggalan info < rumor.
5. Urutan gerbang LP: kuaidi < makanan < portal < lab < klinik < administrasi.
6. Rasio relatif biaya antaraktivitas di kategori yang sama (mis. AK-02 lebih berat PH daripada AK-01).
7. Arah efek: tidak ada aktivitas Sosial yang menurunkan MH kecuali SO-04 (belajar), tidak ada aktivitas Pemulihan
   yang memberi gain akademik.

Setiap angka yang kamu ubah dicatat di laporan: `kunci/aktivitas | lama | baru | alasan | hasil simulasi`.

## Arketipe simulasi

Perbarui `BalancingSimulator` (dan `AutomatedBalancingSimulator` bila memakai angka sendiri) agar memakai
`ActivityRules`/`ActivityExecutor`. Jadwal per arketipe (hari kerja: Pagi selalu AK-01; Selasa & Kamis Siang AK-02):

| Arketipe | Siang hari kerja bebas | Malam | Akhir pekan |
|---|---|---|---|
| **Balanced** | bergantian SO-01 / AK-03 / SO-04 | PU-01 3×/minggu, AK-04 1×, SO-05 1× | Sabtu SO-07 (Pagi+Siang) + PU-01; Minggu PU-03 + AK-04 + PU-01 |
| **PureAcademic** | AK-03 | AK-04 (tidak pernah tidur awal) | AK-05, AK-03, AK-04 |
| **PureSocial** | SO-01 | SO-05 / SO-06 bergantian | SO-07 + SO-05; Minggu SO-01 + SO-03 (selama stok) + SO-05 |

Semua arketipe: SO-02 ke satu NPC tiap hari (Balanced & PureSocial) atau tidak sama sekali (PureAcademic);
saat Sakit pilih IZ-01 (Balanced, PureAcademic) atau IZ-03 (PureSocial); UR-05 di hari 1–4 untuk Balanced.
Jalankan juga satu arketipe tambahan **Penyendiri** (seperti Balanced tapi tanpa aktivitas sosial apa pun) untuk
menguji Q13.

## Target per arketipe (60 hari)

| Metrik | Balanced | PureAcademic | PureSocial | Penyendiri |
|---|---|---|---|---|
| Burnout | 0 | ≥ 2 | 0 dari MH | 0–1 |
| Hari Brain Fog | ≤ 10, sebagian besar di hari 1–7 & jendela UTS/UAS | ≥ 40% hari | ≤ 5 | ≥ 30% hari |
| Status Sakit | ≤ 1 | ≥ 2 | ≥ 2 | ≤ 1 |
| UTS hari 30 | Lulus tipis (AT/AP 0–15 di atas ambang) | Lulus jelas | Gagal (probation) | Lulus |
| LP hari 60 | 30–45 (HSK 1–2) | ≥ 50 | 25–40 | 30–45 |
| Rata-rata Guanxi hari 60 | ≥ 50 | ≤ 25 | ≥ 70 | ≤ 20 |
| NPC dengan loneliness ≥ 75 | 0 | ≥ 1 | 0 | ≥ 2 |
| `globalRumorLevel` maks | 0–1 | ≥ 2 | 0 | ≥ 2 |
| UR-01 sukses sebelum hari 7 | ya (lewat pendamping) | tidak | ya | tidak |
| Softlock (≥ 2 hari tanpa aksi sah) | tidak pernah | tidak pernah | tidak pernah | tidak pernah |

Target ini default yang diusulkan; bila mustahil dicapai bersamaan tanpa melanggar invarian, **berhenti**, laporkan
konflik spesifiknya dengan angka, dan tawarkan 2 opsi. Jangan melonggarkan invarian.

## Tes EditMode minimum

Letakkan di folder Editor tests yang sama dengan tes yang ada (`EventManagerConditionTests` dsb.).

- `StatusEffects`: batas tepat (MH 40 → tidak Brain Fog, 39 → Brain Fog; PH 15/14; tumpukan status).
- `CalendarModifiers`: hari 1, 7, 8, 24, 30, 50, 54, 60; tumpang tindih UAS & musim dingin memilih terbesar.
- Rumus: chat larut malam = −6, nǐ = −5, tanpa salam = −4, voice note = −3; menolak = 0/−3/−4/−8; pengali UAS = 1,6875.
- Pembulatan: biaya −10 × 1,47 = −15 (ceil); gain 5 × 0,5 = 2 (floor), gain 1 × 0,5 = 1 (minimum).
- Gerbang: setiap UR-* lolos/gagal di batas LP; jalur pendamping GX 29/30; UR-03 butuh dua syarat.
- AK-02 di LP 29 → AP ×0,5; LP 30 → penuh.
- SO-04 di CE 39 vs 40 → LN↓ 30 vs 50.
- Ketersediaan: AK-01 terkunci Pagi hari kerja; AK-02 terkunci Siang Sel/Kam; SO-07 hanya akhir pekan; SO-02 1×/NPC/hari;
  sosial terkunci saat Menarik Diri kecuali SO-02; SO-03 butuh stok.
- Tidur: PU-01 → +30/+25; Malam dipakai aktivitas → +8/+1; keduanya berhenti di 90 (`sleep_recover_cap`).
- Hari tanpa sosial → MH −5; dengan SO-02 saja → tidak kena.
- Janji: ditepati di hari ke-3 → +5; lewat → −10.
- Save/load: kolom baru (app_literacy, snack_stock, apps_learned, janji) kembali sama setelah simpan → muat.

## Bukti yang dilampirkan di laporan

- Tabel hasil keempat arketipe vs target (hari 30 dan hari 60).
- Path CSV telemetry tiap run.
- Daftar perubahan angka dengan alasan.
