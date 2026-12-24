# EVENT 1460–1466 — MINOR EVENT HARI 1–30

**Konvensi naskah** sama dengan `day4_dua_wajah_v2.md`. Gerbang dan angka memakai nama kunci config.

**Apa itu minor event:** adegan 1–3 node dengan paling banyak satu pilihan, prioritas 45–70, `ONCE`, pemicu
deterministik (hari tetap, aktivitas tertentu, atau flag). **Tidak ada angka baru.** Efek hanya memakai
aktivitas yang sudah ada (`AK-03`, `SO-02`) atau berupa flag. Jadi file ini **tidak** menuntut balancing
ulang. Flag dipakai untuk baris callback di event lain.

**Hari yang diisi:** 9, 16, 17, 25, 28, 29 (hari yang tadinya kosong), ditambah satu event dipicu aktivitas
(1461). Hari 1–7 sudah padat (EV-01, EV-02) dan Hari 13–14 sudah dipenuhi janji dari 1431, jadi tidak ditambah.

Node: 15900–15999.

| Event | Isi | Trigger | Prioritas | Node |
|---|---|---|---|---|
| 1460 | Air panas asrama | `BLOCK_START` Malam, `DAY == 9` | 45 | 15900–15909 |
| 1461 | 午休 (tidur siang) | `AFTER_ACTIVITY` `PU-02`, Hari 8–40 | 45 | 15910–15919 |
| 1462 | Sepeda bersama | `BLOCK_START` Siang, `DAY == 16` | 48 | 15920–15929 |
| 1463 | Besok libur | `BLOCK_START` Siang, `DAY == 17` | 62 | 15930–15949 |
| 1464 | Kembali ke kelas | `BLOCK_START` Pagi, `DAY == 25` | 60 | 15950–15969 |
| 1465 | Rebutan kursi perpustakaan | `BLOCK_START` Pagi, `DAY == 28` | 55 | 15970–15984 |
| 1466 | Malam sebelum UTS | `BLOCK_START` Malam, `DAY == 29` | 70 | 15985–15999 |

**Prasyarat teknis.** Atom evaluator `APP:<kode>` untuk 1462 (kode: `WECHATPAY`, `ALIPAY`, `TAOBAO`,
`BAIDUMAP`). Periksa dulu bagaimana `UR-05` menyimpan aplikasi yang dipelajari. Bila hanya berupa hitungan
`AL`, tambahkan penyimpanan per aplikasi (satu kolom atau satu flag per aplikasi). File `ev147x_minor_hari31_60.md`
memakai atom yang sama.

---

## 1460 — HARI 9 MALAM: AIR PANAS

| Field | Nilai |
|---|---|
| Lokasi | Kamar mandi asrama |
| Dasar | Kebiasaan hidup asrama (Lampiran C). Bukan data survei |

Aku baru selesai belajar kosakata ketika sadar bajuku sudah bau keringat dua hari. Pukul sepuluh empat puluh.
Kamar mandi di ujung koridor kosong. Aku memutar keran, menunggu uapnya muncul.

Uap tidak muncul. Air yang keluar terasa seperti besi.

Di pintu, di bawah stiker perlengkapan darurat, ada selembar kertas: 热水供应时间：18:00–22:00. *(Rè shuǐ
gōngyìng shíjiān: shíbā diǎn zhì èrshí'èr diǎn — "Jam air panas: 18.00 sampai 22.00.")*

**[JIKA LP ≥ @lp_tier1]**
> Aku membacanya dan tidak ada yang perlu diterjemahkan. Jam sepuluh, air panas berhenti. Sekarang jam
> sepuluh empat puluh.

**[SELAIN ITU]**
> Aku hanya mengenali angka-angkanya. Satu dari mereka lebih kecil daripada jam di ponselku, dan itu sudah
> cukup menjelaskan.

**[JIKA KNOWN:104]**
> Ponselku bergetar saat aku masih memegang keran.
> EDELWEISS (Tongxin): "Eh, air panasnya cuma sampai jam 10 lho 😭 maaf lupa bilang!!"

### ▸ PILIHAN 1 — Jam 22.40

**A. [Mandi air dingin saja]**
> Aku menyalakan keran dan menyesali semuanya dalam empat detik. Kamar mandi menggemakan sesuatu yang
> mungkin bukan nyanyian.
> `flag: mn9_dingin`

**B. [Foto jadwal itu, mandi besok]**
> Aku memotret kertas itu dan menyimpannya di galeri, di antara foto-foto yang sengaja kusimpan: tanda
> toilet, struk kantin, nomor loket. Besok aku tidak akan terlambat.
> `flag: mn9_tahu_jadwal`

*(Event selesai. Tidak ada efek angka.)*

---

## 1461 — 午休: JAM TENANG SIANG HARI

| Field | Nilai |
|---|---|
| Trigger | `AFTER_ACTIVITY` `PU-02` (Istirahat di Asrama), Hari 8–40 |
| Prioritas / ulang | 45 / `ONCE` |
| Lokasi | Kamar asrama |
| Dasar | Q4b: 19% beristirahat di asrama di siang hari. Jam tenang adalah kebiasaan umum (Lampiran C) |

Aku menutup pintu dan berbaring. Pukul dua belas empat puluh.

Sunyinya berbeda dari sunyi malam. Tidak ada yang mematikan lampu, tapi semua pintu tertutup, dan
koridor terdengar seperti perpustakaan. Dari kamar sebelah tidak ada satu pun suara.

Di bawah pintu, seseorang menyelipkan secarik kertas bergaris tangan:

*午休请保持安静。* *(Wǔxiū qǐng bǎochí ānjìng. — "Waktu tidur siang, mohon tenang.")*

### ▸ PILIHAN 1 — Video di Ponsel

**A. [Matikan suara dan tidur]**
> Aku menaruh ponsel dengan layar menghadap ke bawah. Sepuluh menit kemudian aku ikut tertidur, dan tidak
> ada yang membangunkanku.
> `flag: mn_wuxiu_ikut`

**B. [Pakai headphone dan lanjut menonton]**
> Aku memakai headphone dan menurunkan kecerahan layar. Tidak ada yang mengetuk. Tapi seluruh lantai
> terasa tahu bahwa aku ada.
> `flag: mn_wuxiu_abaikan`

*(Event selesai.)*

---

## 1462 — HARI 16 SIANG: SEPEDA BERSAMA

| Field | Nilai |
|---|---|
| Lokasi | Depan asrama |
| Catatan | Hari Selasa. Siang terkunci ke praktikum `AK-02` di gedung seberang kampus |
| Dasar | Q14: 69% aplikasi lokal persiapan terpenting kedua |

Praktikum mulai jam dua. Sekarang jam satu empat puluh, dan gedung labnya ada di seberang kampus, lima belas
menit berjalan kaki kalau tidak ada yang menghalangi jalan.

Di depan asrama, deretan sepeda kuning berjajar rapi. Masing-masing punya kode QR di setang. Beberapa
mahasiswa sudah melaju melewatiku tanpa melihat ke bawah.

**[JIKA APP:WECHATPAY || APP:ALIPAY]**

### ▸ PILIHAN 1 — Lima Belas Menit

**A. [Pindai kode dan naik]**
> Layar ponselku menyala hijau, lalu ada bunyi klik kecil dari gembok roda. Aku tiba di depan pintu lab
> dengan napas yang masih teratur, empat menit lebih awal.
> `flag: mn16_sepeda`

**B. [Jalan kaki saja]**
> Aku memutuskan satu kampus cukup kupelajari dengan kaki. Aku tiba tepat ketika Xiang Bai menutup pintu.
> `flag: mn16_jalan`

**[SELAIN ITU]**
> Aku memindai kode itu dengan kamera biasa. Yang muncul hanya halaman yang meminta aku masuk ke sebuah
> aplikasi yang belum kupunya. Beberapa orang menatapku, lalu kembali ke ponsel mereka. Aku berlari.
> Aku tiba di depan pintu lab dengan napas terputus-putus. Xiang Bai melirik jam, lalu mengangguk sedikit
> ke arah kursi kosong. Hari ini aku beruntung.
> `flag: mn16_jalan`

*(Event selesai. Tidak ada efek angka; praktikum berjalan seperti biasa.)*

---

## 1463 — HARI 17 SIANG: BESOK LIBUR

| Field | Nilai |
|---|---|
| Lokasi | Lorong gedung kuliah dan gerbang kampus |
| Prioritas / ulang | 62 / `ONCE` |
| Fungsi | Memberi pemain peringatan sebelum kampus kosong (`ev145x_libur_nasional.md`) |
| Dasar | Q13: 34% sering ketinggalan informasi penting |

### ADEGAN 1 — LORONG

Kelas sore dibatalkan separuh. Di lorong, mahasiswa berdiri berkelompok menatap ponsel dengan wajah orang
yang menunggu hasil ujian.

TEMAN SEKELAS: "票抢到了吗？" *(Piào qiǎng dào le ma? — "Sudah dapat tiketnya?")*
TEMAN SEKELAS LAIN: "没呢，铁宝一直转圈。" *(Méi ne, Tiěbǎo yìzhí zhuànquān. — "Belum, Tiebao muter terus.")*

**[JIKA LP ≥ @lp_tier1]**
> Aku mengerti separuh dari semuanya sekarang. Tiěbǎo adalah aplikasi tiket kereta, dan malam ini seluruh
> kampus berebut kursi di dalamnya.

**[SELAIN ITU]**
> Aku mengenali nama aplikasi itu dan wajah-wajah panik. Itu sudah cukup untuk tahu ada sesuatu yang besar.

**[JIKA KNOWN:103]**
> Yang Mei berhenti di sampingku. Kopernya sudah di tangan.
> YANG MEI: "我明天一早的车。" *(Wǒ míngtiān yìzǎo de chē. — "Besok pagi-pagi keretaku.")*
> YANG MEI: "Sampai ketemu setelah libur."

**[JIKA KNOWN:102 && DONE:1130]**
> HAORAN: "My flight's at six. I haven't packed. Or maybe I did. Have you seen a black charger?"

**[JIKA KNOWN:104]**
> EDELWEISS (Tongxin): "Besok mulai libur 7 hari, kantin tutup. Stok makanan sekarang ya, minimarket gerbang pasti penuh sore ini."
> `flag: lb17_edel`

### ▸ PILIHAN 1 — Sore Terakhir

**A. [Beli bekal di minimarket gerbang]**
> Antrean mengular sampai ke rak mi instan. Orang-orang membawa keranjang seperti sedang bersiap menghadapi
> musim dingin. Aku membeli roti, susu, dan sebungkus kacang. Aku membaca setiap label dua kali.
> `flag: lb17_bekal`

**B. [Tidak usah, nanti saja]**
> Tujuh hari. Pasti ada jalan.
> `flag: lb17_abaikan`

*(Event selesai. Tidak ada efek angka. `lb17_bekal` dibaca oleh event 1451 di `ev145x_libur_nasional.md`.)*

---

## 1464 — HARI 25 PAGI: KEMBALI KE KELAS

| Field | Nilai |
|---|---|
| Prioritas / ulang | 60 / `ONCE` (di bawah 1420, penanda UTS, prioritas 66; badge tetap muncul lebih dulu) |
| Lokasi | Ruang kuliah teori |
| Dasar | Q9: 44% kesulitan memahami penjelasan cepat dosen. Q6: UTS 31% |

Kuliah pertama setelah libur. Ruangan lebih penuh dari yang kuingat, seperti semua orang pulang membawa
lebih banyak energi dan lebih sedikit tidur.

Xiang Bai tidak menunggu semua orang duduk.

XIANG BAI: "下周二期中考试，闭卷，范围是第一章到第六章，带学生证。" *(Xià zhōu'èr qīzhōng kǎoshì, bìjuàn,
fànwéi shì dì-yī zhāng dào dì-liù zhāng, dài xuéshēngzhèng. — "Selasa depan ujian tengah semester, tutup buku,
cakupannya bab satu sampai enam, bawa kartu mahasiswa.")*

**[JIKA LP ≥ @lp_tier1]**
> Aku menangkap semuanya, dan menulisnya di tepi catatan sebelum dia berpindah ke topik berikutnya.
> `flag: uts_info_lengkap`
> *(Event selesai.)*

**[SELAIN ITU]**
> Kalimatnya kecil, cepat, dan padat. Aku menangkap 考试, ujian, dan 下周二, Selasa depan. Sisanya hilang
> sebelum aku sempat menandainya.

### ▸ PILIHAN 1 — Setelah Kelas

**A. [HANYA JIKA KNOWN:104 || KNOWN:102] [Tanya teman setelah kelas]**
> Aku menunjukkan catatan kosongku. Dia membacanya sebentar, lalu menulis sendiri di tepi halaman:
> *Selasa 13 Okt. Tutup buku. Bab 1–6. Bawa kartu mahasiswa!!*
> `flag: uts_info_lengkap`

**B. [Terjemahkan foto papan tulis]**
> Papan tulis hanya memuat bab-babnya. Aku mendapat cakupan ujian, tapi tidak mendapat bagian terakhir dari
> kalimat Xiang Bai.
> `flag: uts_info_sebagian`

**C. [Abaikan]**
> Satu kalimat tidak akan menentukan apa-apa. Aku akan melihat nanti.
> `flag: uts_info_lewat`

*(Event selesai. `uts_info_lengkap` dibaca 1466. Tidak ada efek angka. Opsional: `1001` boleh memakai flag ini untuk baris pembuka; tidak ada efek stat.)*

---

## 1465 — HARI 28 PAGI: REBUTAN KURSI

| Field | Nilai |
|---|---|
| Prioritas / ulang | 55 / `ONCE` |
| Lokasi | Pintu perpustakaan |
| Catatan | Hari Minggu, dua hari setelah hari masuk pengganti; UTS dua hari lagi |
| Dasar | Q6: 31% merasakan beban UTS. 占座 (Lampiran C) |

Pukul tujuh dua puluh, dan di depan pintu perpustakaan sudah ada antrean yang sama panjangnya dengan antrean
tiket kereta kemarin. Tidak ada yang bicara. Semua orang memegang botol air dan tas yang terlalu berat.

Begitu pintu dibuka, mereka bergerak seperti air yang dilepas. Aku melihat seorang anak laki-laki menaruh
jaket di kursi dan langsung berlari ke kursi di seberangnya untuk menaruh buku.

*占座.* *(Zhànzuò — "Memesan kursi.")* Seseorang yang tidak ada di tempat, tapi bukunya sudah duduk lebih dulu.

**[JIKA GX:104 ≥ @companion_min_guanxi]**
> Ponselku bergetar saat aku masih di tengah antrean.
> EDELWEISS (Tongxin): "Aku udah di dalam. Ada kursi kosong di sebelahku, aku taruh buku catatan kamu di situ. Lantai 2, dekat jendela."

### ▸ PILIHAN 1 — Pagi Minggu

**A. [Ikut masuk dan belajar]**
> **[JIKA GX:104 ≥ @companion_min_guanxi]**
> > Kursinya di sana, bukunya kutemukan dengan stiker kuning di sampulnya: *Devano 👇*. Dia pura-pura tidak
> > menoleh sampai aku duduk.
> `flag: mn28_kursi_edel`
>
> **[SELAIN ITU]**
> > Aku menemukan satu kursi di sudut lantai tiga, di antara dua orang yang tidak mengangkat kepala sedikit pun.
>
> `efek: APPLY_ACTIVITY AK-03 (Pagi; pilih AT atau AP)`

**B. [Tidur lebih lama, belajar nanti]**
> Aku membalik badan. Perpustakaan akan tetap ada, dan kursi mungkin tidak.
> `flag: mn28_tidur`

*(Event selesai.)*

---

## 1466 — HARI 29 MALAM: MALAM SEBELUM UTS

| Field | Nilai |
|---|---|
| Prioritas / ulang | 70 / `ONCE` |
| Lokasi | Kamar asrama |
| Dasar | Q10, Q11 (etika Tongxin dan cara menanggapi teman) |

Malam ini asrama tidak bersuara. Bukan jam tenang; ini sunyi orang yang pura-pura belajar.

Ponselku berbunyi beberapa kali.

**[JIKA GX:102 ≥ @companion_min_guanxi && DONE:1130]**
> HAORAN (Tongxin): "Wait. Exam's TOMORROW? Okay. Okay. Thank you for existing."

**[JIKA GX:103 ≥ @companion_min_guanxi]**
> YANG MEI (Tongxin): "明天加油。早点睡。" *(Míngtiān jiāyóu. Zǎodiǎn shuì. — "Semangat besok. Tidur lebih awal.")*

**[JIKA GX:104 ≥ @companion_min_guanxi]**
> EDELWEISS (Tongxin): "Aku nggak bisa tidur 😭 rangkuman bab 4 belum selesai. Kalau aku gagal gimana??"

**[JIKA !FLAG:uts_info_lengkap && GX:104 ≥ @companion_min_guanxi]**
> EDELWEISS (Tongxin): "Oh iya, jangan lupa bawa kartu mahasiswa besok!!"
> *(Pengingat ini ada supaya ketidaktahuan karena 1464 tidak membuat pemain gagal masuk ruang ujian.)*

### ▸ PILIHAN 1 — Satu Pesan Sebelum Tidur

**A. [HANYA JIKA GX:104 ≥ @companion_min_guanxi] [Balas Edelweiss]**
> *(→ Penyusun pesan Tongxin, sama dengan SO-02. Versi teman: hanya pembuka dan format, tanpa penalti GX, lihat `03` D.)*
>
> **[JIKA pesan lolos semua cek etika]**
> > EDELWEISS (Tongxin): "…Iya. Kamu bener. Aku belajar dua kali lipat dari siapa pun. Makasih. 🥺"
> > `flag: mn29_balas_edel`
>
> **[JIKA ada pelanggaran etika]**
> > EDELWEISS (Tongxin): "Iya 😭" *(dan hanya itu)*
>
> `efek: APPLY_ACTIVITY SO-02 dengan NPC 104 (aksi cepat)`

**B. [HANYA JIKA GX:103 ≥ @companion_min_guanxi] [Balas Yang Mei]**
> *(→ Penyusun pesan Tongxin, sama dengan SO-02.)*
>
> **[JIKA pesan lolos semua cek etika]**
> > YANG MEI (Tongxin): "谢谢。你也是，别熬夜。" *(Xièxie. Nǐ yě shì, bié áoyè. — "Terima kasih. Kamu juga, jangan begadang.")*
> > `flag: mn29_balas_yangmei`
>
> **[JIKA ada pelanggaran etika]**
> > YANG MEI (Tongxin): "好。" *(Hǎo. — "Baik.")*
>
> `efek: APPLY_ACTIVITY SO-02 dengan NPC 103 (aksi cepat)`

**C. [Letakkan ponsel]**
> Aku menaruh ponsel dengan layar menghadap ke bawah. Besok hari yang besar, dan malam ini hanya milikku.
> `flag: mn29_diam`

*(Event selesai. Pemain lanjut memilih aktivitas Malam seperti biasa.)*

---

## LAMPIRAN A — DAFTAR FLAG

| Event | Flag |
|---|---|
| 1460 | `mn9_dingin` · `mn9_tahu_jadwal` |
| 1461 | `mn_wuxiu_ikut` · `mn_wuxiu_abaikan` |
| 1462 | `mn16_sepeda` · `mn16_jalan` |
| 1463 | `lb17_edel` · `lb17_bekal` · `lb17_abaikan` |
| 1464 | `uts_info_lengkap` · `uts_info_sebagian` · `uts_info_lewat` |
| 1465 | `mn28_kursi_edel` · `mn28_tidur` |
| 1466 | `mn29_balas_edel` · `mn29_balas_yangmei` · `mn29_diam` |

Flag yang dibaca event lain: `lb17_bekal`, `lb17_edel` (1450 dan 1451 di `ev145x_libur_nasional.md`),
`uts_info_lengkap` (1466).

## LAMPIRAN B — EFEK

| Event | Opsi | Efek |
|---|---|---|
| 1460, 1461, 1462, 1463, 1464 | semua | Flag saja |
| 1465 | A | `APPLY_ACTIVITY AK-03` (Pagi) |
| 1465 | B | Flag saja |
| 1466 | A | `SO-02` dengan 104 (composer) |
| 1466 | B | `SO-02` dengan 103 (composer) |
| 1466 | C | Flag saja |

Tidak ada kunci config baru. Tidak ada angka di luar yang sudah ada di `tbl_activities`.

## LAMPIRAN C — ASUMSI DUNIA YANG DITETAPKAN

Disusun mengikuti kebiasaan umum kampus Tiongkok. Bukan data survei dan bukan kebijakan kampus nyata mana pun yang diverifikasi.

| Elemen | Ketetapan |
|---|---|
| Air panas asrama | Hanya tersedia 18.00–22.00, jadwal ditempel di pintu kamar mandi |
| 午休 | Jam tenang siang 12.30–14.00; catatan tulis tangan diselipkan di bawah pintu |
| Sepeda bersama | Dibuka dengan memindai QR lewat Tongxin Pay atau Huipay. Tanpa aplikasi tidak bisa dibuka |
| Gedung lab praktikum | Di seberang kampus, sekitar 15 menit berjalan kaki |
| 抢票 铁宝 | Kereta penuh menjelang libur panjang; mahasiswa berebut tiket lewat aplikasi |
| Minimarket gerbang | Ramai pada H-1 libur. Label dibaca dua kali karena halal |
| Format UTS | Tutup buku, bab 1–6, wajib bawa kartu mahasiswa. Tanggal 13 Oktober (Selasa) |
| 占座 | Menaruh buku/jaket di kursi perpustakaan untuk memesan; kebiasaan umum di minggu ujian |

## LAMPIRAN D — KASUS UJI (BVA)

| No | Input | Hasil yang diharapkan |
|---|---|---|
| 1 | 1460, `LP = @lp_tier1 − 1` vs `@lp_tier1` | Baris angka-saja vs baris membaca |
| 2 | 1460, `KNOWN:104` | Pesan Edelweiss muncul |
| 3 | 1461 setelah `PU-02` di Hari 7 | Tidak terpicu (jendela Hari 8–40) |
| 4 | 1461 dua kali `PU-02` | Terpicu sekali |
| 5 | 1462, tanpa `APP:WECHATPAY` dan `APP:ALIPAY` | Hanya cabang [SELAIN ITU]; praktikum tetap jalan |
| 6 | 1462, `APP:ALIPAY` | Opsi A dan B muncul |
| 7 | 1463, `KNOWN:104` | `lb17_edel` set |
| 8 | 1463 opsi A | `lb17_bekal` set; 1451 opsi B tersedia walau `snack_stock = 0` |
| 9 | 1464, `LP = @lp_tier1` | Langsung `uts_info_lengkap`, tanpa pilihan |
| 10 | 1464, LP rendah, tidak `KNOWN:104` dan tidak `KNOWN:102` | Opsi A tidak muncul |
| 11 | 1464 dan 1420 di Hari 25 Pagi | Keduanya jalan; 1420 lebih dulu (prioritas 66 > 60) |
| 12 | 1465, `GX:104 = @companion_min_guanxi − 1` | Cabang [SELAIN ITU]; tidak ada pesan Edelweiss |
| 13 | 1466, `GX:104 ≥ @companion_min_guanxi` dan `!uts_info_lengkap` | Pengingat kartu mahasiswa muncul |
| 14 | 1466, semua GX < `@companion_min_guanxi` | Opsi A dan B tidak muncul; hanya C |
| 15 | Simulasi 60 hari, empat arketipe | Target `05` tidak berubah; Softlock 0 |

## LAMPIRAN E — KEPUTUSAN DIO

| # | Hal | Default |
|---|---|---|
| N1 | Konsekuensi mekanis untuk pilihan minor event | Tidak ada; hanya flag dan callback teks |
| N2 | 1464 dan `1001` | `1001` boleh membaca `uts_info_lengkap` untuk baris pembuka, tanpa efek stat |
| N3 | Jam tenang, air panas, dan kebiasaan lain | Ditetapkan di Lampiran C |
