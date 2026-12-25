# 02 — Katalog Aktivitas

25 aktivitas dalam 5 kategori. Nilai di tabel adalah **v1** (dari sheet desain). Biaya dan gain akan disetel
ulang di tahap balancing (`05`) — tetapi rasio dan urutan yang ditandai invarian tidak boleh berubah.

Singkatan stat: PH, MH, LP (bahasa), CE (etika), AT (teori), AP (praktik), GX (Guanxi ke NPC target),
LN↓ (pengurangan loneliness NPC target). Sel kosong = 0.

## Konsep slot

- Hari = 3 blok: **Pagi → Siang → Malam** (`TimeBlock`, `GameManager.GeserWaktu`). Hari 1 = Senin 14 Sep 2026;
  Senin–Jumat = hari kerja (`GameManager.IsWorkday`).
- **Aktivitas slot**: memakai satu blok lalu `GeserWaktu()`.
- **Aksi cepat**: tidak memakai blok, tidak memajukan waktu, dibatasi per hari (lihat kolom Batas).
- **Pagi hari kerja terkunci** ke AK-01 (perilaku lama `EksekusiKelasWajib`), kecuali status Sakit (lihat IZ).
- **Tidur**: lihat PU-01. Bila blok Malam dipakai aktivitas lain, hari berakhir otomatis dengan
  **pemulihan larut** (`late_recover_ph` = +8, `late_recover_mh` = +1) — ini representasi "begadang" dari Q7.
  Tidur awal maupun larut berhenti di `sleep_recover_cap` = 90. Di atas itu, Fisik dan Mental hanya naik lewat aktivitas
  (istirahat siang atau akhir pekan, teman, keluarga). Pemulihan darurat Burnout tidak dibatasi.

## A. Akademik

| ID | Aktivitas | Blok | Hari | PH | MH | LP | CE | AT | AP | GX | Syarat / aturan | Dasar survei |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| AK-01 | Kuliah Teori (Kelas Wajib) | Pagi (terkunci), Siang | Kerja | −10 | −10 | | | +10 | | | Otomatis di Pagi hari kerja. Lama: PH −15, MH −20, AT +10, AP +5 (diubah: angka lama membuat pemain seimbang burnout di minggu 1). | Q4a 100% kuliah pagi; Q4b 81% siang |
| AK-02 | Praktikum Lab | Siang (wajib Sel & Kam), Malam | Kerja | −15 | −10 | | | | +10 | | LP < 30 → gain AP ×0,5. Siang Selasa & Kamis terkunci ke AK-02 (jadwal lab). | Q4b 81%, Q4c 38%; Q9 44% sulit pahami dosen |
| AK-03 | Belajar Mandiri / Tugas | Siang, Malam | Semua | −5 | −10 | | | +6 *atau* | +6 | | Pemain memilih AT atau AP. | Q4: 34% / 44% / 56% (pagi/siang/malam) |
| AK-04 | Belajar Kosakata Mandarin | Bebas | Semua | −5 | −10 | +5 | | | | | Lama: LP +15 (diubah: dikalibrasi ke data HSK, 53% naik satu kelompok level). | Q14 72% survival Mandarin |
| AK-05 | Lembur Lab / Riset | Bebas | Akhir pekan | −15 | −10 | | | | +12 | | Tidak ada interaksi sosial. | Q5 22% tetap riset di akhir pekan |
| AK-06 | Ujian (UTS / evaluasi akhir) | Event | — | −15 | −20 | | | | | | Bukan tombol; biaya dikenakan event UTS hari 30 (`AcademicEvaluationSystem`) dan evaluasi akhir. Kena modifier ujian (`03`). | Q6 UAS 69%, UTS 31% |

## B. Sosial (NPC target dipilih pemain kecuali disebut lain)

Invarian: **GX mengikuti bobot Q12** — makan (53%) ≥ sapa Tongxin (50%) ≥ berbagi camilan (47%) ≥ belajar
bersama = game/olahraga (41%). Nilai GX = round(10 × % / 53%) dibulatkan, dengan penyesuaian biaya waktu
(SO-02 tidak memakai slot, jadi diberi setengahnya).

| ID | Aktivitas | Blok | Hari | PH | MH | LP | CE | AT/AP | GX | LN↓ | Batas | Syarat / aturan | Dasar survei |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| SO-01 | Makan Bersama / Beli Milk Tea | Siang, Malam | Semua | −5 | +10 | +1 | +5 | | +10 | 30 | — | Patokan bobot 1,00. Bisa digabung UR-02 (aksi cepat di slot yang sama). Menggantikan tombol "Makan Siang Li Haoran". | Q12 53%; Q4b 63% |
| SO-02 | Sapa Duluan via Tongxin | Aksi cepat | Semua | | | | +1* | | +5 | 20 | 1×/NPC/hari | *CE +1 hanya jika lolos semua cek etika Tongxin (`03`). Penalti etika masuk ke GX NPC itu. | Q12 50%; Q10 |
| SO-03 | Berbagi Camilan Indonesia | Bebas | Semua | | +5 | | +3 | | +9 | 20 | — | Butuh `snack_stock ≥ 1`, mengurangi 1. Stok awal 5. | Q12 47% |
| SO-04 | Belajar Bersama NPC | Siang, Malam | Semua | −5 | −5 | +2 | | +5 (pilih) | +8 | 30 | — | Bila CE ≥ 40: LN↓ 50 (= "Membantu Tugas NPC" di Tabel 3.5 proposal). | Q12 41% |
| SO-05 | Main Game Bersama | Malam | Semua | −5 | +10 | +1 | | | +8 | 30 | — | | Q12 41% |
| SO-06 | Olahraga Malam | Malam | Semua | −10 | +10 | +1 | | | +8 | 30 | — | Versi fisik SO-05. | Q12 41% |
| SO-07 | Outing Akhir Pekan | Pagi+Siang (2 slot) | Akhir pekan | −10/slot | +15/slot | +2 | +5 | | +10 | 30 | — | GX & LN↓ ke semua NPC yang ikut. **Jalankan lewat `PhoneOutingManager.AjakHangout`**; modifier venue favorit/dibenci yang sudah ada tetap berlaku di atas nilai ini. | Q5 25% |
| SO-08 | Berbicara Singkat di Kampus | Siang | Semua | | | | | | | — | — | RC −15 (`rc_reduce_talk`). Tatap muka: LN = 0, DS direset. Berlaku juga untuk Xiang Bai. Terkunci bila NPC AWAY. | Tabel 3.7 (bukan survei) |
| SO-09 | Telepon Malam (15 Menit) | Malam | Semua | | | | | | | — | — | RC −20 (`rc_reduce_phone`). Bukan tatap muka: LN dan DS tidak berubah, janji bertemu tidak terpenuhi. Hanya untuk teman; menelepon dosen larut malam melanggar etika. Bisa saat NPC AWAY. | Tabel 3.7 (bukan survei) |

SO-08 dan SO-09 ditambahkan 22 Des 2026 dengan `is_survey_derived = 0`. Buku tidak memberi angka PH/MH/CE/GX untuk
keduanya, jadi biayanya hanya 1 slot. Kartu relasi memberi label "Sumber rumor (RC/100)" pada setiap NPC dengan RC > 0.

Aktivitas lama di luar katalog survei: **Lapor Progres ke Dosen Xiang Bai** (`OnClick_ReportToLecturer`,
dialog 1001 / milestone). Biarkan perilakunya; cukup daftarkan di katalog sebagai `SO-90` dengan semua delta 0
dan `is_survey_derived = 0` agar UI bisa merendernya seragam.

## C. Pemulihan

| ID | Aktivitas | Blok | Hari | PH | MH | Aturan | Dasar survei |
|---|---|---|---|---|---|---|---|
| PU-01 | Tidur Lebih Awal | Bebas (mengakhiri hari) | Semua | +30 (maks. sampai 90) | +25 (maks. sampai 90) | Rest_recover Persamaan 3.1. Menggantikan pemulihan tetap +40/+40 di `BurnoutSystem`. Bila ditekan di Siang, sisa blok hangus, tanpa bonus tambahan. Lama: +40/+40 (diubah: stat selalu mentok 100 sejak minggu 2, tidak ada ketegangan). | Q4c 75% istirahat malam |
| PU-02 | Istirahat di Asrama | Siang | Semua | +15 | +5 | | Q4b 19% |
| PU-03 | Istirahat Total | Bebas | Akhir pekan | +20 | +10 | Per slot. | Q5 22% |
| PU-04 | Video Call Keluarga | Malam | Semua | | +10 | Saat Homesick: MH +20 (tidak dikali ×0,5) dan Homesick hilang sampai MH turun lagi. Tidak mengurangi loneliness NPC. | Q7 59% homesick |

## D. Urusan harian (gerbang bahasa)

Sukses: terapkan delta. Gagal: terapkan delta gagal, aksi bisa diulang di hari lain.

| ID | Aktivitas | Blok | Hari | PH | MH | LP | Syarat | Gagal | Dasar survei |
|---|---|---|---|---|---|---|---|---|---|
| UR-01 | Urus Administrasi / Imigrasi | Pagi, Siang | Kerja | −10 | −10 | +2 | LP ≥ 45 **atau** pilih NPC pendamping dengan GX ≥ 30 | MH −10 tambahan; wajib diulang | Q9 47% |
| UR-02 | Pesan Makanan Halal | Aksi cepat (Siang/Malam) | Semua | | | +2 | LP ≥ 20 | Event "salah menu" `[TODO-NARASI]`, MH −5 | Q9 44%; cerita responden R10 (pesan rice bowl ayam, dapat braised pork) |
| UR-03 | Ambil Paket Kuaidi | Aksi cepat (Siang/Malam) | Semua | | | +2 | LP ≥ 15 **dan** AL ≥ 1 | MH −5, paket tertahan | Q9 41% |
| UR-04 | Berobat ke Klinik | Pagi, Siang (saat Sakit) | Semua | +30 | | +2 | LP ≥ 35 **atau** NPC pendamping GX ≥ 30 | PH hanya +10, Sakit bertahan 1 hari lagi | Q9 41%; Q7 41% sakit |
| UR-05 | Belajar Aplikasi Lokal | Bebas | Semua | | −5 | | Pilih 1 dari 4 aplikasi yang belum dipelajari (Tongxin Pay, Huipay, Xiaoshi, Peta Dituyun) | — | Q14 69% |

UR-01 juga **event wajib minggu 1** (izin tinggal): buat `tbl_game_events` hari 1–7 yang mengingatkan pemain.
Bila belum sukses di akhir hari 7: GX Xiang Bai −5 dan pengingat diulang tiap 3 hari. Cek di seed berapa GX awal
tiap NPC — pendamping GX ≥ 30 harus *bisa* dicapai di minggu 1 oleh pemain yang bersosialisasi; kalau tidak,
laporkan, jangan diam-diam menurunkan syaratnya.

## E. Izin & etika (saat status Sakit di Pagi hari kerja)

Pagi hari kerja + status Sakit: kelas wajib tidak dijalankan; tampilkan tiga pilihan ini. Pilihan apa pun memakai
blok Pagi dan memberi PH +10 (istirahat).

| ID | Aktivitas | MH | AT | GX Xiang Bai | Aturan | Dasar survei |
|---|---|---|---|---|---|---|
| IZ-01 | Izin via Tongxin ke Laoshi | | | penalti etika | Penyusun pesan dengan cek etika Tongxin (`03` bagian D). Lolos semua → CE +2. | Q8 50% |
| IZ-02 | Formulir Izin Portal Kampus | −5 | | | Syarat AL ≥ 1 **atau** LP ≥ 25. Tanpa cek etika. | Q8 19% (+16% surat dokter) |
| IZ-03 | Bolos Tanpa Izin | | −5 | −10 | `rumor_contribution` +5 ke semua relasi kelas (`SocialManager.TambahRumor(5)`). | Q8 6% |

## Kolom `tbl_activities` per aktivitas

Pemetaan kolom untuk seed ada di `04_IMPLEMENTASI.md`. Isi `survey_ref` dengan teks kolom "Dasar survei" di atas —
dipakai tooltip mode debug dan laporan Bab 4.
