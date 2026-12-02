# EV-02 Minggu Culture Shock

Nov 17, 2026 · @Dio

Rangkaian event Hari 1–7. Dasar data: Q6 survei (47% responden menyebut bulan-bulan awal kedatangan sebagai puncak burnout, jadi pengali biaya MH 1 + 0,47 = 1,47), ditambah Q5, Q9, Q10, Q11, Q12, Q14 dan cerita Q15.

## 1. Ringkasan desain

- **Mekanik inti:** selama Hari 1–7, semua biaya MH dari aktivitas dikali 1,47 (sheet Modifier & Status, bagian A). Hari 8 pengali hilang.
- **Masalah yang diselesaikan event ini:** pengali yang diam-diam bekerja di belakang angka tidak terasa sebagai "culture shock". Pemain hanya melihat MH turun lebih cepat tanpa tahu sebabnya. EV-02 membungkus pengali itu dengan cerita: satu pembuka yang menjelaskannya, satu kejadian kecil tiap hari yang memperlihatkan sumber kelelahannya, dan satu penutup yang menandai berakhirnya.
- **Sifat:** deterministik. Tiap vignette terpicu di hari dan slot tertentu, sekali saja. Cabang ditentukan oleh pilihan pemain dan stat, bukan peluang.
- **Prinsip angka:** efek stat di vignette sudah final dan **tidak** dikali 1,47. Pengali hanya berlaku untuk biaya aktivitas, supaya tidak terhitung ganda.
- **Pemeran:** Devano (POV orang pertama), Edelweiss sebagai teman paling dekat di minggu ini, Li Haoran di grup kelas, Xiang Bai lewat Tongxin.

## 2. Jadwal event

| Kode | Hari | Slot | Isi | Dasar data |
| --- | --- | --- | --- | --- |
| EV-02a Pembuka | Hari 1 (Senin) | Bangun pagi, sebelum EV-01a | Pengali MH diperkenalkan | Q6 47% |
| EV-02b Toilet | Hari 1 | Awal Siang | Flavor, tanpa pilihan | Q15 (R16) |
| EV-02c Grup kelas | Hari 2 (Selasa) | Awal Malam | Pengumuman tugas dalam hanzi | Q9, Q13 ketinggalan info 34% |
| EV-02d Kasir QR | Hari 3 (Rabu) | Saat aktivitas makan di Siang | Kasir hanya terima scan QR | Q14 aplikasi lokal 69% |
| EV-02e Chat ke Laoshi | Hari 3 (Rabu) | Malam, pukul 22.00 | Penyusun pesan Tongxin pertama | Q10 |
| EV-02f Rindu rumah | Hari 5 (Jumat) | Akhir Malam | Camilan Indonesia: makan sendiri atau simpan | Q7 homesick 59%, Q12 berbagi camilan 47% |
| EV-02g Ajakan Edelweiss | Hari 5 (Jumat) | Setelah EV-02f | Ajakan outing Sabtu | Q5, Q11 |
| EV-02h Penutup | Hari 7 (Minggu) | Akhir Malam | Pengali dicabut, refleksi | Q6 |

Urutan kalau bertabrakan dengan EV-01: EV-02a → EV-01a di Hari 1 pagi. Vignette tidak pernah memakai slot Siang hari kerja, jadi UR-01 (izin tinggal) tetap bisa diambil. Hari 4 sengaja tidak punya vignette EV-02. Hari itu milik event Dua Wajah (day4\_dua\_wajah.md, awal Malam di depan minimarket), supaya beat emosional di akhir event itu tidak langsung ditimpa vignette lain.

## 3. Naskah

### EV-02a Pembuka (Hari 1, bangun pagi)

> *Alarm bunyi jam enam. Aku sempat lupa ada di mana. Langit-langit asrama, ranjang susun, bau deterjen yang bukan punya rumah.*

> *Kemarin rasanya seperti mimpi yang terlalu panjang. Hari ini baru benar-benar mulai.*

> *Semua hal kecil akan butuh tenaga lebih. Membaca papan nama, memesan makanan, menebak orang sedang marah atau cuma bicara cepat.*

**Efek:** HUD menampilkan ikon status **Masa Adaptasi** dengan hitungan mundur 7 hari. Tooltip: "Semua biaya MH dari aktivitas ×1,47 sampai Hari 7. Hal yang biasa pun terasa melelahkan di minggu pertama." Tidak ada perubahan stat.

### EV-02b Toilet (Hari 1, awal Siang)

> *Toilet gedung kuliah lantai dua. Aku buka pintu, berhenti, lalu menutupnya lagi pelan-pelan.*

> *Jongkok. Tidak ada gayung. Tidak ada tisu di mana pun. Di pintu ada tulisan yang tidak bisa kubaca, tapi gambarnya jelas: bawa tisu sendiri.*

> *Catatan untuk diri sendiri: tisu masuk tas, setiap hari, selamanya.*

**Efek:** tidak ada perubahan stat. Flag seen\_toilet = 1 (bisa dirujuk sebagai lelucon di dialog Edelweiss nanti). Sengaja tanpa pilihan: datanya hanya dari satu responden, jadi cukup jadi warna, bukan mekanik.

### EV-02c Grup kelas (Hari 2, awal Malam)

> *Ponsel bergetar terus sejak sore. Grup kelas: 87 pesan baru. Semuanya hanzi, stiker, dan satu file PDF.*

**Li Haoran (grup):** @全体成员 周四交实验报告，格式看文件。 *(Untuk semua anggota: laporan praktikum dikumpulkan hari Kamis, format lihat file.)*

> *Terjemahan di atas hanya muncul kalau LP ≥ 25 atau pemain memilih cara yang membuka artinya.*

**Pilihan:**

- **Tanya Edelweiss lewat chat pribadi** → Edelweiss menjelaskan singkat. Flag ev02c\_tanya\_edelweiss = 1. Dihitung sebagai SO-02 Sapa Duluan (Guanxi Edelweiss +5, days\_since\_last\_interact direset). Kalau SO-02 ke Edelweiss sudah dipakai hari ini, Guanxi tidak naik, tapi info tetap didapat.
- **Pakai fitur terjemahan Tongxin** (syarat app\_literacy ≥ 1) → arti didapat, tanpa Guanxi.
- **Biarkan, baca besok saja** → flag missed\_lab\_report = 1: di AK-06 berikutnya AP −3 (sama dengan efek "ketinggalan info" di sheet Modifier bagian C).

> *Kalau pemain tahu artinya: Kamis. Dua hari lagi. Aku bahkan belum tahu laboratoriumnya di gedung mana.*

### EV-02d Kasir QR (Hari 3, saat aktivitas makan di Siang)

Terpicu hanya kalau pemain mengambil SO-01 atau UR-02 di kantin pada Hari 3. Kalau tidak, pindah ke kesempatan makan berikutnya sampai Hari 7. Kalau makannya bersama Edelweiss (cabang apa pun), flag ev02d\_bersama\_edelweiss = 1.

> *Nampan sudah penuh. Aku sodorkan uang kertas yang kutukar di bandara. Kasir menatap uangnya seperti benda bersejarah.*

**Kasir:** 扫码。 *(Scan kodenya.)*

> *Dia mengetuk papan QR di meja. Di belakangku antrean mulai panjang.*

**Cabang otomatis:**

- **app\_literacy ≥ 1 (sudah belajar Tongxin Pay/Huipay lewat UR-05)** → *Aku scan, bunyi "ding", selesai. Rasanya seperti lulus ujian kecil.* MH +3.
- **app\_literacy = 0, makan bersama Edelweiss** → Edelweiss membayarkan. *"Ganti nanti ya. Dan pasang Huipay malam ini, serius."* Guanxi Edelweiss +0, terbentuk **janji** (aturan janji Q11: dibalas lewat traktir dalam ≤ 3 hari → Guanxi +5, tidak → −10). UR-05 diberi tanda "disarankan".
- **app\_literacy = 0, makan sendiri** → kasir akhirnya menerima tunai dengan wajah kesal setelah lama mencari kembalian. MH −5. UR-05 diberi tanda "disarankan".

### EV-02e Chat ke Laoshi (Hari 3, Malam pukul 22.00)

> *Laporan praktikum hampir selesai, tapi aku tidak tahu harus dikumpulkan ke mana. Satu-satunya yang bisa kutanya cuma Xiang Bai.*

Kalau missed\_lab\_report = 1, baris di atas diganti: *Tadi siang Haoran menyebut laporan praktikum yang dikumpulkan besok. Aku baru tahu sekarang, dan aku bahkan tidak tahu harus dikumpulkan ke mana.*

Layar berganti ke **penyusun pesan Tongxin** dengan empat keputusan. Penalti memakai sheet Modifier bagian D (Guanxi Xiang Bai):

| Keputusan | Pilihan aman | Pilihan berisiko | Penalti |
| --- | --- | --- | --- |
| Waktu kirim | Simpan, kirim besok pagi | Kirim sekarang (22.00) | −6 |
| Sapaan | 老师您好 | 老师你好 | −5 |
| Pembuka | Sebut nama dan kelas dulu | Langsung tanya | −4 |
| Format | Teks | Voice note | −3 |

**Kalau semua aman (dikirim besok pagi):**

**Xiang Bai:** 交到智学通上就可以。你的消息写得很有礼貌。 *(Kumpulkan di platform pembelajaran saja. Pesanmu sopan sekali.)*

CE +2 (sesuai IZ-01 di sheet; ini pesan resmi pertama ke dosen).

**Kalau ada pelanggaran:** Xiang Bai tetap menjawab info yang sama, tapi lebih pendek, dan penalti Guanxi dijumlahkan. Contoh kirim sekarang + 你好: −6 + −5 = −11.

**Xiang Bai (kalau dikirim 22.00):** 智学通。以后太晚了可以明天再问。 *(Di platform. Lain kali kalau sudah terlalu malam, tanya besok saja.)*

> *Satu kalimat. Tidak marah, tapi aku tahu aku salah.*

### EV-02f Rindu rumah (Hari 5, akhir Malam)

> *Jumat malam. Grup keluarga ramai foto makan malam di rumah. Ada sambal di pinggir piring.*

> *Di koper masih ada lima bungkus camilan dari Indonesia.*

**Pilihan:**

- **Buka satu sekarang** → MH +5, stok camilan −1.
- **Simpan untuk dibagi** → tanpa efek sekarang. Stok tetap untuk SO-03 Berbagi Camilan (Guanxi +9, aktivitas keakraban dengan bobot tertinggi ketiga di Q12).

Kalau MH < 25 saat event ini terpicu, status Homesick sudah aktif dan muncul pilihan ketiga: **Video call keluarga** (PU-04: MH +20, status Homesick hilang, slot Malam berikutnya terpakai).

### EV-02g Ajakan Edelweiss (Hari 5, setelah EV-02f)

**Edelweiss (Tongxin), kalau event Hari 4 sudah terpicu:** Jadi besok ya! Kota lama, spot foto yang kubilang kemarin. Jalan kaki, makan, foto-foto. Jam sembilan di gerbang.

**Edelweiss (Tongxin), kalau event Hari 4 belum terpicu (d4\_ditunda):** Besok ada yang mau ke kota lama. Mau ikut? Jalan kaki, makan, foto-foto. Biar kamu tahu kota ini bukan cuma kampus.

**Pilihan** (mekanik Q11, sheet Modifier bagian E):

- **Ikut** → Sabtu Pagi + Siang otomatis jadi SO-07 Outing (per slot: PH −10, MH +15, LP +2, CE +5, Guanxi +10).
- **Tolak halus + janji ganti waktu** ("Besok aku mau beres-beres kamar dulu, minggu depan aku ikut ya.") → Guanxi 0, terbentuk janji (≤ 3 hari: +5, diingkari: −10).
- **Tolak lugas** ("Nggak dulu, capek.") → Guanxi −3.
- **Tidak dibalas** → Guanxi −8, loneliness Edelweiss +5.

Catatan desain: ajakan ini sudah ditanam secara lisan di akhir event Hari 4 ("Spot fotonya Sabtu, ya!"), dan EV-02g menjadi titik keputusannya. Tetap satu-satunya ajakan Edelweiss di minggu 1, dan Guanxi Edelweiss menentukan Rute B di EV-01. Kalau pemain belum mengurus izin tinggal, ikut outing adalah cara cepat mencapai Guanxi 30.

### EV-02h Penutup (Hari 7, akhir Malam)

Cabang berdasarkan MH di akhir hari:

**MH ≥ 40:**

> *Seminggu. Aku sudah tahu kantin mana yang ada menu halal, sudah tahu tisu harus dibawa sendiri, sudah tahu jangan chat dosen jam sepuluh malam.*

> *Masih banyak yang belum kumengerti. Tapi besok rasanya tidak akan seberat hari pertama.*

**MH < 40:**

> *Seminggu, dan rasanya seperti sebulan. Kepalaku penuh, badanku capek dengan cara yang tidur pun tidak bisa betulkan.*

> *Kata orang, minggu pertama memang yang paling berat. Aku harap mereka benar.*

**Tambahan kalau residence\_done = 0:**

> *Dan izin tinggalku masih belum diurus.* (Foreshadow EV-01c besok pagi.)

**Efek:** status Masa Adaptasi hilang dari HUD. Notifikasi: "Masa adaptasi selesai. Biaya MH kembali normal." Tidak ada perubahan stat.

## 4. Ringkasan efek stat

| Event | Pilihan / cabang | Efek |
| --- | --- | --- |
| EV-02a | — | Pengali MH ×1,47 aktif Hari 1–7 |
| EV-02b | — | Flag seen\_toilet |
| EV-02c | Tanya Edelweiss | Guanxi Edelweiss +5, DS direset |
| EV-02c | Terjemahan Tongxin (AL ≥ 1) | — |
| EV-02c | Biarkan | AP −3 di AK-06 berikutnya |
| EV-02d | AL ≥ 1 | MH +3 |
| EV-02d | AL = 0, bersama Edelweiss | Janji (+5 / −10) |
| EV-02d | AL = 0, sendiri | MH −5 |
| EV-02e | Semua aman | CE +2 |
| EV-02e | Ada pelanggaran | Guanxi Xiang Bai −3 s.d. −18 |
| EV-02f | Buka camilan | MH +5, stok −1 |
| EV-02f | Video call (MH < 25) | MH +20, Homesick hilang |
| EV-02g | Ikut / janji / lugas / diam | SO-07 / 0 + janji / −3 / −8 + LN +5 |
| EV-02h | — | Pengali MH dicabut |

## 5. Data dan database

- **tbl\_player\_profile:** adaptation\_active (0/1, aktif Hari 1–7), flag seen\_toilet, missed\_lab\_report, snack\_stock (awal 5), ev02c\_tanya\_edelweiss dan ev02d\_bersama\_edelweiss (keduanya dibaca event Hari 4 untuk memilih sapaan Edelweiss).
- **Pengali:** GameManager mengecek adaptation\_active sebelum menghitung biaya MH aktivitas; efek event dibaca apa adanya.
- **Event log:** tiap vignette punya event\_id dan kolom fired (0/1) supaya hanya terpicu sekali, termasuk EV-02d yang bisa tertunda.

## 6. Kasus uji Black-Box (BVA)

| No | Input | Hasil yang diharapkan |
| --- | --- | --- |
| 1 | Hari 7, aktivitas MH −10 | MH turun 15 (dibulatkan dari 14,7) |
| 2 | Hari 8, aktivitas MH −10 | MH turun 10 |
| 3 | EV-02c, LP 24 | Pengumuman tampil tanpa terjemahan |
| 4 | EV-02c, LP 25 | Pengumuman tampil dengan terjemahan |
| 5 | EV-02d, app\_literacy 0 vs 1 | Cabang gagal vs MH +3 |
| 6 | EV-02d, Hari 3 tanpa makan di kantin | Event tertunda ke kesempatan makan berikutnya |
| 7 | EV-02e, kirim 22.00 + 你好 | Guanxi Xiang Bai −11 |
| 8 | EV-02f, MH 24 vs 25 | Pilihan video call muncul vs tidak |
| 9 | EV-02h, MH 39 vs 40 | Cabang berat vs ringan |
| 10 | EV-02h, residence\_done 0 | Baris foreshadow muncul |

## 7. Hal yang perlu kamu putuskan

- **Dasar pengali 1,47.** Rumus 1 + persentase responden mudah dijelaskan, tapi penguji bisa bertanya kenapa persentase responden boleh langsung jadi besar pengali. Siapkan satu kalimat pembenaran di laporan, misalnya bahwa persentase dipakai sebagai bobot relatif antarperiode, bukan ukuran tekanan absolut, dan konsisten dipakai untuk UTS (1,31), UAS (1,69) dan musim dingin (1,22).
- **"Bulan awal" jadi "7 hari".** Responden bicara soal bulan-bulan awal, sedangkan gim memadatkannya jadi satu minggu. Wajar untuk skala gim, tapi sebaiknya disebut sebagai penyederhanaan di laporan.
- **Laporan praktikum, tenggat Kamis (EV-02c).** Saya pakai tenggat laporan praktikum sebagai isi pengumuman. Kalau di desainmu belum ada tugas semacam ini di minggu 1, isi pengumumannya bisa diganti (misalnya perubahan ruang kelas).
