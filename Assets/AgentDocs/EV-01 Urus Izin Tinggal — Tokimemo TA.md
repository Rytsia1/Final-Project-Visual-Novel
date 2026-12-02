# EV-01 Urus Izin Tinggal

Nov 17, 2026 · @Dio

Event wajib minggu 1. Dasar data: UR-01 di sheet Aktivitas, Q9 survei (47% responden kesulitan bahasa paling sering saat mengurus administrasi/imigrasi, tertinggi di Q9), dan modifier bulan awal kedatangan (Q6, ×1,47).

## 1. Ringkasan desain

- **Tujuan edukasi:** di minggu pertama, Mandarin pemain belum cukup untuk mengurus dokumen sendiri. Jalan yang realistis adalah membangun kedekatan (Guanxi) dengan Edelweiss lalu meminta tolong. Ini sejalan dengan Q14: survival Mandarin (72%) dan kesiapan sosial adalah persiapan terpenting.
- **Sifat event:** deterministik. Tidak ada peluang acak; hasil ditentukan oleh LP, Guanxi pendamping, dan hari.
- **Bentuk:** empat bagian: EV-01a pemberitahuan (paksa), EV-01b di loket (dipilih pemain lewat UR-01), EV-01c tenggat lewat (paksa, hanya kalau gagal sampai Jumat), EV-01d ambil kartu izin dua minggu kemudian.
- **Penyederhanaan:** di dunia nyata pengurusan izin tinggal punya beberapa tahap (registrasi tempat tinggal, pemeriksaan kesehatan, pengajuan ke kantor imigrasi). Di gim semuanya dipadatkan menjadi satu kunjungan ke Kantor Mahasiswa Internasional (留学生办公室).

## 2. Pemicu dan jendela waktu

| Bagian | Kapan | Syarat | Mode |
| --- | --- | --- | --- |
| EV-01a Pemberitahuan | Hari 1 (Senin), awal slot Pagi | Otomatis | Visual novel, paksa |
| EV-01b Di loket | Slot Siang, Hari 1–5 (Senin–Jumat) | flag\_residence\_done = 0, pemain memilih UR-01 | Visual novel setelah aktivitas dipilih |
| EV-01c Tenggat lewat | Hari 8 (Senin minggu 2), awal slot Pagi | flag\_residence\_done = 0 | Visual novel, paksa |
| EV-01d Ambil kartu izin | Slot Siang hari kerja, mulai 14 hari setelah izin berhasil diajukan (Senin berikutnya kalau jatuh di akhir pekan), jendela 5 hari kerja | residence\_done = 1, card\_collected = 0, pemain memilih aktivitas Ambil Kartu Izin | Visual novel setelah aktivitas dipilih |

Catatan slot: UR-01 di sheet tertulis Pagi dan Siang hari kerja, tetapi Pagi Senin–Jumat dikunci AK-01 Kuliah. Jadi dalam praktik UR-01 hanya bisa diambil di slot Siang, maksimal 5 kesempatan. Kantor tutup akhir pekan.

## 3. Logika cek di loket

Urutan cek saat EV-01b dimulai (berhenti di cek pertama yang lolos):

1. Pemain datang bersama Edelweiss (guanxi\_score Edelweiss ≥ 30) → **Rute B: Ditemani** (berhasil).
2. language\_proficiency ≥ 45 → **Rute A: Sendiri, lancar** (berhasil).
3. Selain itu → **Rute C: Sendiri, gagal**.

Rute B dicek lebih dulu supaya pemain yang LP-nya tinggi tetap bisa memilih ditemani untuk Guanxi tambahan.

**Kelayakan di minggu 1 (hitungan dari nilai awal sheet Stat):**

- Rute B: Guanxi awal 10, butuh +20. Contoh tercepat: Hari 1 sapa via Tongxin (+5) dan makan malam bersama (+10) = 25, Hari 2 pagi sapa lagi (+5) = 30, lalu Hari 2 Siang berangkat. Paling cepat lolos di Hari 2.
- Rute A: LP awal 5, butuh +40 = 8 sesi Belajar Kosakata (+5). Tiap sesi MH −10 × 1,47 ≈ −15, jadi 8 sesi menghabiskan sekitar 120 MH. Pemain pasti burnout sebelum sampai. Rute A praktis tertutup di minggu 1, dan itu disengaja: pesannya, minggu pertama tidak bisa diselesaikan sendirian. Rute A tetap ada untuk perpanjangan izin di semester berikutnya (kalau nanti dibuat).

## 4. Naskah

POV orang pertama (Devano), sama dengan prolog Hari 0. Teks Mandarin ditampilkan dalam hanzi; terjemahan hanya muncul kalau LP cukup atau ada pendamping (lihat mekanik bacaan di bawah).

### EV-01a Pemberitahuan (Hari 1, Pagi)

> *Kelas pertama. Xiang Bai menulis sesuatu di papan, lalu menoleh ke arah barisan mahasiswa internasional.*

**Xiang Bai:** 留学生请注意，这周五之前要去留学生办公室办居留许可。 *(Mahasiswa internasional, sebelum Jumat ini harus mengurus izin tinggal di Kantor Mahasiswa Internasional.)*

**Xiang Bai:** 带上护照、录取通知书和照片。 *(Bawa paspor, surat penerimaan, dan pas foto.)*

> *Aku cuma menangkap "周五". Jumat. Sisanya lewat begitu saja.*

**Xiang Bai** *(beralih ke bahasa Inggris, pelan)*: Devano. Residence permit. Before Friday. If your Chinese is not enough yet, ask a classmate to go with you.

> *Ask a classmate. Masalahnya, aku belum kenal siapa-siapa.*

**Efek:** UR-01 terbuka di menu Siang. Muncul tugas di HUD: "Urus izin tinggal — tenggat Jumat". Tidak ada perubahan stat.

### EV-01b Di loket — pembuka (semua rute)

> *Kantor Mahasiswa Internasional. Antrean pendek, kipas angin berderit, dan satu petugas yang mengetik tanpa mengangkat kepala.*

**Petugas:** 下一位。 *(Berikutnya.)*

**Pilihan sapaan** (cek etika ringan, tidak memengaruhi hasil rute):

- 「您好」(nín hǎo) → CE +1. *Petugas mengangkat kepala sebentar.*
- 「你好」(nǐ hǎo) → tanpa efek.
- "Hello, excuse me…" → tanpa efek. *Petugas menghela napas kecil.*

**Petugas:** 护照、录取通知书、照片。 *(Paspor, surat penerimaan, foto.)*

> *Kata pertama aku tahu. Aku sodorkan semuanya sekaligus, berharap sisanya ikut benar.*

**Petugas** *(menyodorkan formulir)*: 把这张表填好，地址用中文写。 *(Isi formulir ini, alamat ditulis dalam bahasa Mandarin.)*

### Rute B: Ditemani Edelweiss (Guanxi Edelweiss ≥ 30)

**Edelweiss:** 你好，我们来办居留许可。他刚到，中文还不太好。 *(Halo, kami mau mengurus izin tinggal. Dia baru datang, Mandarinnya belum terlalu bagus.)*

> *"Belum terlalu bagus." Cara sopan untuk bilang nol.*

**Edelweiss:** Your address, write it like this. 不对，“楼”不是这样写的。 Here, copy mine. *(Bukan, “楼” bukan begitu nulisnya.)*

> *Dia menyodorkan kertas kecil berisi alamat asrama, tulisannya rapi sekali. Rasanya seperti menyalin PR orang lain di depan gurunya.*

**Penutup:**

**Petugas:** 好了，这是回执。两周后带回执来拿。 *(Sudah, ini tanda terimanya. Dua minggu lagi bawa tanda terima ini untuk ambil.)*

> *Dua minggu. Kalau sendirian, aku bahkan tidak akan tahu kalimat barusan berarti selesai.*

**Pilihan berterima kasih:**

- 「谢谢！明天我请你喝奶茶。」*(Makasih! Besok aku traktir milk tea.)* → membuat **janji** (mekanik Q11): ditepati dalam ≤ 3 hari lewat SO-01 dengan NPC ini → Guanxi +5; tidak ditepati → Guanxi −10.
- 「谢谢你。」*(Terima kasih.)* → tanpa efek tambahan.

### Rute A: Sendiri, lancar (LP ≥ 45)

> *Aku isi formulirnya pelan-pelan. Alamat asrama sudah kuhafal sejak hari pertama. Petugas membaca sekilas, mengangguk.*

**Petugas:** 可以。这是回执，两周后带回执来拿。 *(Bisa. Ini tanda terimanya, dua minggu lagi bawa untuk ambil.)*

### Rute C: Sendiri, gagal

> *Formulirnya penuh hanzi. Aku mengenali 姓名 karena mirip yang di paspor, lalu buntu di kolom kedua.*

**Devano:** Sorry… English form?

**Petugas:** 没有英文的。你找个会中文的同学一起来吧。下一位。 *(Tidak ada versi Inggris. Datang lagi bersama teman yang bisa Mandarin. Berikutnya.)*

> *Aku keluar dengan formulir yang cuma terisi nama. Jumat makin dekat.*

**Efek:** flag tetap 0, attempt\_count +1. UR-01 bisa diambil lagi di Siang berikutnya (selama masih Hari 1–5).

### EV-01c Tenggat lewat (Hari 8, Pagi)

> *Ponselku bergetar sebelum kelas. Xiang Bai.*

**Xiang Bai (Tongxin):** Devano，你的居留许可还没办。办公室刚联系我。 *(Devano, izin tinggalmu belum diurus. Kantor barusan menghubungi saya.)*

**Xiang Bai (Tongxin):** 下课以后跟我一起去。 *(Setelah kelas, ikut saya ke sana.)*

> *Bukan teguran panjang. Justru itu yang bikin tidak enak.*

**Efek:** slot Siang Hari 8 otomatis terpakai untuk UR-01 dengan Xiang Bai sebagai pendamping (berhasil, tidak bisa gagal supaya tidak softlock). Guanxi Xiang Bai −10, MH −10. flag\_residence\_done = 1, flag\_residence\_late = 1 (bisa dirujuk dialog Xiang Bai berikutnya).

### EV-01d Ambil kartu izin (14 hari setelah pengajuan berhasil)

**Pemicu:** card\_due\_day = hari pengajuan berhasil + 14 (Senin berikutnya kalau jatuh di Sabtu/Minggu). Mulai hari itu, aktivitas **Ambil Kartu Izin** muncul di slot Siang hari kerja selama 5 hari kerja. Pendamping boleh, tidak wajib. Notifikasi HUD di pagi card\_due\_day: "Kartu izin tinggal sudah bisa diambil. Bawa tanda terima (回执)."

> *Dua minggu kemudian. Antrean yang sama, kipas angin yang sama, petugas yang sama.*

**Petugas:** 回执呢？ *(Tanda terimanya mana?)*

**Pilihan dokumen** (dari inventaris):

- 「回执」 tanda terima → benar.
- 「录取通知书」 surat penerimaan → salah.
- 「护照」 paspor saja → salah.

Cara tampil sesuai mekanik bacaan hanzi (bagian 5): LP ≥ 15 atau ada pendamping → nama dokumen dan kalimat petugas diterjemahkan, jadi pemain bisa memilih dengan benar. LP < 15 tanpa pendamping → hanya hanzi, pemain harus mengenali sendiri. Tetap deterministik: hasilnya bergantung pada pilihan pemain, bukan peluang.

**Kalau salah pilih:**

**Petugas:** 不是这个，是回执。 *(Bukan yang ini, tanda terimanya.)*

MH −5 per pilihan salah, lalu pemain memilih lagi dalam kunjungan yang sama (tidak makan slot tambahan, tidak bisa softlock).

**Kalau benar:**

**Petugas:** 好了。别丢了，出门要带着。 *(Sudah. Jangan sampai hilang, bawa kalau bepergian.)*

> *Kartu kecil dengan fotoku yang terlalu pucat. Baru sekarang rasanya aku resmi tinggal di sini.*

**Efek berhasil:** PH −5, MH +5 (lega), LP +1. card\_collected = 1. Kartu izin masuk inventaris (bisa dirujuk event lain, misalnya perjalanan ke luar kota atau check-in hotel).

**Kalau jendela 5 hari kerja lewat:** pagi berikutnya Xiang Bai mengirim Tongxin 「办公室说你的卡还没拿。」 *(Kantor bilang kartumu belum diambil.)* Guanxi Xiang Bai −5, dan slot Siang hari itu otomatis terpakai untuk mengambil kartu (pilihan dokumen tetap dimainkan).

## 5. Mekanik bacaan hanzi berdasarkan LP

Supaya cek bahasa terasa, kalimat petugas ditampilkan sesuai tier LP (sheet Stat):

- LP 0–24 (HSK 0): hanzi saja, tanpa terjemahan. Monolog Devano hanya menangkap kata kunci yang sudah dipelajari (护照, 周五).
- LP 25–49 (HSK 1–2): hanzi + pinyin, terjemahan untuk kalimat pendek saja.
- LP ≥ 50: hanzi + terjemahan penuh.
- Ada pendamping: terjemahan selalu muncul, ditulis sebagai bisikan pendamping.

## 6. Efek stat

Biaya dasar UR-01 dari sheet: PH −10, MH −10, LP +2. Di Hari 1–7 biaya MH dikali 1,47 (modifier bulan awal kedatangan), dibulatkan.

| Hasil | PH | MH | LP | CE | Guanxi | Flag |
| --- | --- | --- | --- | --- | --- | --- |
| Rute B berhasil | −10 | −15 | +2 | +1 jika 您好 | Janji: +5 / −10 | residence\_done = 1 |
| Rute A berhasil | −10 | −15 | +2 | +1 jika 您好 | — | residence\_done = 1 |
| Rute C gagal | −10 | −30 (−15 dasar, −15 tambahan gagal) | +2 | +1 jika 您好 | — | attempt\_count +1 |
| EV-01c tenggat lewat | −10 | −10 dasar, −10 teguran (tanpa pengali, sudah Hari 8) | +2 | — | Xiang Bai −10 | residence\_done = 1, residence\_late = 1 |

Keputusan yang perlu kamu konfirmasi: LP +2 tetap diberikan saat gagal (alasannya: tetap ada paparan bahasa). Kalau mau lebih keras, jadikan 0.

## 7. Data dan database

- **Flag baru di tbl\_player\_profile:** residence\_done (0/1), residence\_late (0/1), residence\_attempts (INTEGER), card\_due\_day (INTEGER), card\_collected (0/1).
- **Pendamping:** pemain memilih pendamping di layar persiapan UR-01; daftar hanya menampilkan NPC dengan guanxi\_score ≥ 30 di tbl\_npc\_relation. Saat ini hanya Edelweiss; daftar tetap dibaca dari database supaya NPC lain bisa ditambahkan nanti tanpa mengubah logika. Xiang Bai tidak bisa dipilih (dosen), hanya muncul di EV-01c.
- **Janji:** baris baru di tabel janji (atau kolom promise\_due\_day di tbl\_npc\_relation), dipakai juga oleh mekanik menolak ajakan dari Q11.
- **Inventaris:** item 回执 (tanda terima) masuk saat EV-01b/EV-01c berhasil dan keluar saat EV-01d selesai; item Kartu Izin Tinggal masuk saat EV-01d selesai.

## 8. Kasus uji Black-Box (BVA)

Cocok untuk subbab 3.4.1 proposal.

| No | Input | Hasil yang diharapkan |
| --- | --- | --- |
| 1 | LP 44, tanpa pendamping | Rute C (gagal) |
| 2 | LP 45, tanpa pendamping | Rute A (berhasil) |
| 3 | LP 46, tanpa pendamping | Rute A (berhasil) |
| 4 | LP 5, pendamping Guanxi 29 | NPC tidak muncul di daftar pendamping, Rute C |
| 5 | LP 5, pendamping Guanxi 30 | Rute B (berhasil) |
| 6 | LP 5, pendamping Guanxi 31 | Rute B (berhasil) |
| 7 | Hari 5 Siang, belum selesai | UR-01 masih bisa dipilih |
| 8 | Hari 6 (Sabtu) | UR-01 tidak muncul di menu |
| 9 | Hari 8 Pagi, residence\_done = 0 | EV-01c terpicu |
| 10 | Hari 8 Pagi, residence\_done = 1 | EV-01c tidak terpicu |
| 11 | Hari = card\_due\_day − 1 | Ambil Kartu Izin tidak muncul di menu |
| 12 | Hari = card\_due\_day, slot Siang | Ambil Kartu Izin muncul |
| 13 | EV-01d, pilih 护照 lalu 回执 | MH −5 sekali, lalu berhasil; card\_collected = 1 |
| 14 | LP 14 vs LP 15, tanpa pendamping | LP 14: hanzi saja; LP 15: dengan terjemahan |
| 15 | Hari ke-6 kerja sejak card\_due\_day, card\_collected = 0 | Tongxin Xiang Bai terpicu, Guanxi Xiang Bai −5, slot Siang terpakai otomatis |

## 9. Keputusan

- Edelweiss bisa jadi pendamping di Rute B, dan menjadi satu-satunya pendamping. Li Haoran dan Yang Mei tidak ikut di event ini.
- Pengambilan kartu izin dua minggu kemudian dibuat sebagai event lanjutan EV-01d.
