# EVENT 1470–1483 — MINOR EVENT HARI 31–60

**Konvensi naskah** sama dengan `ev146x_minor_hari01_30.md`. Gerbang dan angka memakai nama kunci config.

**Tujuan:** separuh kedua game (Hari 31–60) tidak punya penanda cerita selain UAS dan 双十一. File ini mengisi hari-hari
kosong dengan adegan 1–3 node yang memakai fitur yang sudah ada: cuaca tetap (`tbl_weather_calendar`), musim dingin
tanpa pemanas (`cal_winter_start/end` = 50/60), aplikasi lokal (Q14), dan belanja 双十一.

**Aturan sama dengan 146x:** satu pilihan paling banyak; `ONCE`; pemicu deterministik; prioritas 45–59 sehingga
event wajib kalender (90–99), onset status (70–79), dan penanda (60–69) selalu menang; **tidak ada angka baru**.
Efek hanya flag atau aktivitas yang sudah ada (`SO-02`). File ini **tidak** menuntut balancing ulang.

Node: 16000–16209 (15 node per event).

| Event | Isi | Hari / blok | Prioritas | Node |
|---|---|---|---|---|
| 1470 | Hujan badai pagi sebelum kuliah | 33 Pagi (Jumat) | 52 | 16000–16014 |
| 1471 | Kantin penuh karena hujan | 38 Siang (Rabu) | 50 | 16015–16029 |
| 1472 | Cucian tidak kering | 44 Malam (Selasa) | 50 | 16030–16044 |
| 1473 | Minggu pagi hujan, lantai licin | 49 Pagi (Minggu) | 48 | 16045–16059 |
| 1474 | Payung hilang, sehari sebelum UAS | 53 Siang (Kamis) | 52 | 16060–16074 |
| 1475 | Petir malam hari | 57 Malam (Senin) | 58 | 16075–16089 |
| 1476 | Pagi mulai dingin | 46 Pagi (Kamis) | 50 | 16090–16104 |
| 1477 | Pemanas belum menyala | 56 Malam (Minggu) | 52 | 16105–16119 |
| 1478 | Peta Dituyun | 35 Siang (Minggu) | 48 | 16120–16134 |
| 1479 | Pesan antar (外卖) | 41 Siang (Sabtu) | 48 | 16135–16149 |
| 1480 | Paket pertama di 驿站 | 47 Siang (Jumat) | 50 | 16150–16164 |
| 1481 | Bayar QR di pedagang jalanan | 51 Siang (Selasa) | 48 | 16165–16179 |
| 1482 | Heboh 双十一 | 55 Siang (Sabtu) | 55 | 16180–16194 |
| 1483 | 双十一 tiba, 驿站 meluap | 59 Siang (Rabu) | 59 | 16195–16209 |

**Prasyarat teknis.**
1. Atom `APP:<kode>` (kode: `WECHATPAY`, `ALIPAY`, `TAOBAO`, `BAIDUMAP`), spesifikasi sama dengan 146x.
2. Untuk event hujan (1470–1475) pemicu memakai `DAY ==` saja. Hari-hari itu sudah hari hujan di `tbl_weather_calendar`
   (Hari 33, 38, 44, 49, 53, 57). Bila kalender cuaca diubah, ubah juga `trigger_param` event ini. Test T1 menjaga hal itu.
3. Hari 12 dipindah ke 11 (lihat ev145x). Perubahan itu tidak memengaruhi file ini.
4. Event di hari yang padat (54–60) berprioritas di bawah penanda UAS, jadi tertunda ke blok berikutnya bila batas
   `event_max_per_trigger = 2` sudah penuh. Tidak ada yang dibuang; `ONCE` tetap menunggu giliran sampai hari itu lewat.

---

## 1470 — HARI 33 PAGI: HUJAN SEBELUM KULIAH

| Field | Nilai |
|---|---|
| Lokasi | Depan asrama |
| Dasar | Cuaca tetap (badai); Q14 untuk baris peta |

Hujannya datang tiba-tiba. Di tangga asrama, deretan mahasiswa membuka payung seperti kelopak.

Aku tidak punya payung. Kuliah mulai dua puluh menit lagi, dan gedungnya tujuh menit berjalan kaki.

Seseorang di sampingku bergumam, "带伞了吗？" *(Dài sǎn le ma? — "Bawa payung?")*, bukan padaku.

### ▸ PILIHAN 1 — Tangga Asrama

**A. [Lari saja]**
> Aku menarik tas ke atas kepala dan berlari. Aku tiba dengan sepatu yang berbunyi setiap melangkah, dan
> tidak ada yang menertawakan. Beberapa orang menatapku seperti sedang membaca cerita yang pernah mereka alami.
> `flag: mn33_lari`

**B. [HANYA JIKA KNOWN:104] [Kirim pesan ke Edelweiss]**
> EDELWEISS (Tongxin): "Aku di lobi! Sini, payungnya cukup buat dua 🌂"
> Kami berjalan berdekatan di bawah payung sempit itu, dan sepanjang jalan dia sibuk menjaga agar bahuku tidak basah.
> `flag: mn33_payung_edel`

**C. [Tunggu sampai reda]**
> Aku berdiri di bawah atap tangga. Hujan tidak berhenti. Aku terlambat sepuluh menit, dan Xiang Bai hanya melirik
> ke arah kursi kosong tanpa berkata apa-apa.
> `flag: mn33_tunggu`

*(Event selesai. Tidak ada efek angka; kuliah berjalan seperti biasa.)*

---

## 1471 — HARI 38 SIANG: KANTIN PENUH

| Field | Nilai |
|---|---|
| Lokasi | Kantin |
| Dasar | Q9: 44% kesulitan memesan makanan halal |

Hujan membuat semua orang memilih kantin. Antrean di loket halal mengular sampai ke pintu.

Di dinding, papan menu bertuliskan angka dan karakter yang kukenali setengahnya. Penjual di loket tidak punya waktu
untuk mengulang.

PENJUAL: "要什么？快点！" *(Yào shénme? Kuài diǎn! — "Mau apa? Cepat!")*

**[JIKA LP ≥ @lp_tier1]**
> Aku menunjuk nama hidangan dan mengucapkannya dengan jelas. Penjual mengangguk dan sudah beralih ke orang berikutnya.
> Aku menemukan kursi kosong sebelum nasiku dingin.
> `flag: mn38_lancar`
> *(Event selesai.)*

**[SELAIN ITU]**

### ▸ PILIHAN 1 — Di Depan Loket

**A. [Tunjuk gambar di menu]**
> Aku menunjuk foto sebuah mangkuk. Penjual menciduk tanpa bertanya apa-apa. Isinya bukan yang kuharapkan, tapi
> halal, dan hangat.
> `flag: mn38_tunjuk`

**B. [HANYA JIKA KNOWN:104 || KNOWN:102] [Cari teman di antrean]**
> Aku melihat satu wajah yang kukenal dua baris di depan. Dia memesan untukku dengan satu kalimat panjang yang
> tidak kumengerti sepenuhnya, lalu menyodorkan nampan.
> `flag: mn38_dibantu`

**C. [Pergi, beli roti di minimarket]**
> Aku keluar dari antrean. Roti dan susu lebih mudah daripada kalimat yang tidak kupahami.
> `flag: mn38_menyerah`

*(Event selesai. Tidak ada efek angka; aktivitas kantin tetap `UR-02`.)*

---

## 1472 — HARI 44 MALAM: CUCIAN TIDAK KERING

| Field | Nilai |
|---|---|
| Lokasi | Balkon asrama |
| Dasar | Kebiasaan umum (Lampiran C) |

Hujan sudah tiga hari bergantian dengan mendung. Di balkon, bajuku masih menggantung dan terasa seperti
dicelupkan ke air.

Dari balkon sebelah, suara seseorang: "晾不干啊。" *(Liàng bù gān a. — "Tidak kering-kering.")*

Di pintu kamar mandi ada rak lipat kecil bertuliskan 公用. *(Gōngyòng — "Milik bersama.")* Isinya penuh kaus
kaki yang bukan punyaku.

### ▸ PILIHAN 1 — Kaus Kaki Basah

**A. [Tumpuk di rak bersama, rapat-rapat]**
> Aku menyelipkan bajuku di antara baju orang lain. Rak itu berderit pelan dan tidak ada yang protes.
> `flag: mn44_rak`

**B. [Gantung di jendela kamar, pakai kipas]**
> Aku memasang kipas angin kecil menghadap jemuran. Dengungnya menemaniku sampai larut. Pagi harinya baju itu
> hampir kering.
> `flag: mn44_kipas`

*(Event selesai.)*

---

## 1473 — HARI 49 PAGI: MINGGU HUJAN

| Field | Nilai |
|---|---|
| Lokasi | Koridor lantai dasar |
| Prioritas / ulang | 48 / `ONCE` |

Minggu pagi. Hujan turun pelan di luar jendela dan asrama masih tidur.

Di dekat tangga, bibi asrama sedang mengepel. Dia menaruh papan kuning kecil di lantai yang basah:
*小心地滑.* *(Xiǎoxīn dì huá — "Hati-hati, lantai licin.")*

**[JIKA LP ≥ @lp_tier1]**
> Aku membaca papan itu dalam satu kedipan dan melangkah di sisi yang kering.

**[SELAIN ITU]**
> Aku mengenali gambar orang yang terpeleset di papan itu. Itu cukup.

### ▸ PILIHAN 1 — Lantai Basah

**A. [Sapa bibi asrama]**
> Aku menunduk dan mengucapkan 辛苦了. Bibi itu tersenyum lebar, lalu menyodorkan sepotong permen jahe dari
> saku celemeknya tanpa berkata apa-apa.
> `flag: mn49_sapa`

**B. [Lewat saja dengan hati-hati]**
> Aku berjinjit melewati lantai itu. Di belakangku suara pel terus bergerak pelan.
> `flag: mn49_lewat`

**C. [Etika] Tunggu sampai lantainya kering, lalu bantu angkat embernya** · *syarat: `CE >= @gate_d4_ce_high`; tampil terkunci bila kurang*
> Aku berhenti di anak tangga sampai lantainya kering, lalu mengangkat ember itu dengan dua tangan ke lantai atas. "哎呀，这孩子。" *(Āiyā, zhè háizi. — "Aduh, anak ini.")* Sejak pagi itu, bibi asrama selalu menyapaku lebih dulu.
> `flag: mn49_bantu`

*(Event selesai.)*

---

## 1474 — HARI 53 SIANG: PAYUNG HILANG

| Field | Nilai |
|---|---|
| Lokasi | Pintu gedung kuliah |
| Prioritas / ulang | 52 / `ONCE` |
| Catatan | Sehari sebelum UAS (`cal_uas_start` = 54). Adegan ringan; jangan menambah tekanan |

Hujan turun lagi. Di rak payung di depan pintu, payung-payung disusun seperti barisan tentara.

Aku tidak menemukan payungku. Seseorang pasti mengambilnya, atau aku lupa meletakkannya di tempat lain.

**[JIKA KNOWN:102 && DONE:1130]**
> HAORAN: "Oh no. Is it the blue one? I think I took... no, mine is black. Sorry. Take mine, I'll find it."
> Dia menyodorkan payung hitam itu seolah-olah dia yang kehilangan.

**[SELAIN ITU]**
> Aku berdiri di pintu dan menghitung langkah sampai halte.

### ▸ PILIHAN 1 — Di Pintu

**A. [HANYA JIKA KNOWN:102 && DONE:1130] [Terima payung Haoran]**
> Payung itu terlalu besar. Aku mengembalikannya sebelum UAS, dan dia lupa bahwa dia pernah meminjamkannya.
> `flag: mn53_payung_haoran`

**B. [Beli payung murah di toko kampus]**
> Payung transparan seharga beberapa yuan. Aku menyimpannya di tas, dan sejak itu aku selalu punya payung.
> `flag: mn53_beli`

**C. [Berlari ke halte]**
> Aku basah, tapi aku tiba. Besok adalah hari pertama ujian, dan aku tidak ingin sakit.
> `flag: mn53_lari`

*(Event selesai.)*

---

## 1475 — HARI 57 MALAM: PETIR

| Field | Nilai |
|---|---|
| Lokasi | Kamar asrama |
| Prioritas / ulang | 58 / `ONCE` |
| Dasar | Karakter Yang Mei (astraphobia). Q10, Q11 untuk etika pesan |

Petir pertama datang pukul sembilan lewat sedikit. Tidak keras, tapi jendela bergetar.

**[JIKA GX:103 ≥ @companion_min_guanxi]**
> Ponselku menyala hampir bersamaan.
> YANG MEI (Tongxin): "……"
> YANG MEI (Tongxin): "打雷了。" *(Dǎ léi le. — "Petir.")*
> Dia tidak menulis lebih dari itu. Aku tahu dia tidak akan.

### ▸ PILIHAN 1 — Balasan

**A. [HANYA JIKA GX:103 ≥ @companion_min_guanxi] [Balas Yang Mei]**
> *(→ Penyusun pesan Tongxin, sama dengan SO-02. Versi teman: hanya pembuka dan format, tanpa penalti GX, lihat `03` D.)*
>
> **[JIKA pesan lolos semua cek etika]**
> > YANG MEI (Tongxin): "……谢谢。我没事。" *(……Xièxie. Wǒ méi shì. — "……Terima kasih. Aku baik-baik saja.")*
> > Beberapa menit kemudian dia mengirim satu stiker kucing yang sedang menutup telinga.
> > `flag: mn57_balas_yangmei`
>
> **[JIKA ada pelanggaran etika]**
> > YANG MEI (Tongxin): "好。" *(Hǎo. — "Baik.")* *(dan hanya itu)*
>
> `efek: APPLY_ACTIVITY SO-02 dengan NPC 103 (aksi cepat)`

**B. [Tidak membalas, biarkan dia]**
> Aku tidak ingin mengganggu seseorang yang sedang menahan napas. Aku menaruh ponsel di dada, dan petir terus
> berbunyi sampai lewat tengah malam.
> `flag: mn57_diam`

**C. [HANYA JIKA !GX:103 ≥ @companion_min_guanxi] [Tutup jendela, pakai headphone]**
> Aku menutup tirai dan menyalakan musik. Suara hujan tersisa sebagai desir halus di bawah lagu.
> `flag: mn57_headphone`

*(Event selesai.)*

---

## 1476 — HARI 46 PAGI: PAGI MULAI DINGIN

| Field | Nilai |
|---|---|
| Lokasi | Gerbang asrama |
| Prioritas / ulang | 50 / `ONCE` |
| Dasar | Musim dingin; pemanas belum menyala (Lampiran C) |

Napasku mengepul untuk pertama kalinya di luar ruangan. Aku mengira itu asap dari kedai sarapan, tapi bukan.

Di jalan menuju gedung kuliah, mahasiswa lain sudah berganti jaket tebal. Aku masih memakai jaket tipis dari
Surabaya.

**[JIKA KNOWN:104]**
> EDELWEISS (Tongxin): "Dingin ya? Jangan tunggu pemanasnya, belum ada sampai pertengahan November. Cari jaket!"

### ▸ PILIHAN 1 — Di Gerbang

**A. [Beli jaket tebal di toko sekitar kampus]**
> Penjualnya melihat jaket tipisku dan tersenyum seperti sudah sering menyaksikan hal ini. Jaket itu hangat dan
> terlalu besar, dan aku suka itu.
> `flag: mn46_jaket`

**B. [Pakai dua lapis saja]**
> Aku menumpuk kaus dan jaket tipis. Aku kedinginan sepanjang pagi dan tidak mengaku pada siapa pun.
> `flag: mn46_dua_lapis`

*(Event selesai.)*

---

## 1477 — HARI 56 MALAM: PEMANAS BELUM MENYALA

| Field | Nilai |
|---|---|
| Lokasi | Kamar asrama |
| Prioritas / ulang | 52 / `ONCE` |
| Dasar | Pemanas kota baru menyala 16 November (setelah game berakhir), lihat Lampiran C |

Di dinding kamar, di bawah jendela, ada radiator besi yang dingin seperti batu.

Di pintu kamar, sebuah pengumuman: *集中供暖时间：11月15日起。* *(Jízhōng gōngnuǎn shíjiān: shíyī yuè shíwǔ rì qǐ — "Pemanas
sentral mulai 15 November.")* Sepuluh hari lebih lambat dari rasa dinginku.

**[JIKA STATUS:Sakit]**
> Aku menarik selimut sampai ke hidung. Dinginnya terasa seperti tamu yang tidak mau pulang.

### ▸ PILIHAN 1 — Radiator Dingin

**A. [Pakai kaus kaki ganda dan minum air hangat]**
> Aku menuang air panas dari dispenser dan menyelimuti kakiku. Rasanya cukup.
> `flag: mn56_hangat`

**B. [HANYA JIKA KNOWN:104] [Tanya Edelweiss bagaimana dia bertahan]**
> EDELWEISS (Tongxin): "Tidur pakai kaus kaki, taruh botol air panas di kaki. Percaya deh!"
> `flag: mn56_tips_edel`

*(Event selesai. Tidak ada efek angka. Status `Sakit` tidak diubah.)*

---

## 1478 — HARI 35 SIANG: PETA DITUYUN

| Field | Nilai |
|---|---|
| Lokasi | Halte bus di luar kampus |
| Dasar | Q14: 69% aplikasi lokal persiapan penting |

Minggu siang. Aku sedang menuju sebuah toko buku yang kuingat dari brosur, tapi sudah lima belas menit aku berdiri
di halte yang sama.

Peta di ponselku tidak mencatat jalan apa pun.

**[JIKA APP:BAIDUMAP]**
> Aku membuka Peta Dituyun. Garis biru muncul di antara jalan-jalan kecil, dan bus nomor 11 akan tiba dalam tiga menit.
> `flag: mn35_peta_baidu`
> *(Event selesai.)*

**[SELAIN ITU]**

### ▸ PILIHAN 1 — Di Halte

**A. [Tanya orang di halte]**
> Seorang nenek mengangkat telunjuk dan menyebut tiga kata yang sama berulang. Aku tidak mengerti, tapi dia menepuk
> lenganku dan menunjuk ke arah bus yang datang.
> `flag: mn35_tanya`

**B. [Kembali ke asrama]**
> Toko buku itu akan tetap di sana. Aku pulang dan membuka tab aplikasi yang belum kupasang.
> `flag: mn35_pulang`

**C. [Bahasa] Tanya bus nomor berapa yang ke toko buku** · *syarat: `LP >= @lp_tier1`; tampil terkunci bila kurang*
> AKU: 请问，去书店坐几路车？ *(Qǐngwèn, qù shūdiàn zuò jǐ lù chē? — "Permisi, ke toko buku naik bus nomor berapa?")*
> Nenek di sebelahku memiringkan kepala, lalu tersenyum. "十一路，三站就到。" *(Shíyī lù, sān zhàn jiù dào. — "Nomor sebelas, tiga halte sampai.")* Bus itu datang sebelum aku selesai berterima kasih.
> `flag: mn35_bahasa`

*(Event selesai. Tidak ada efek angka.)*

---

## 1479 — HARI 41 SIANG: PESAN ANTAR

| Field | Nilai |
|---|---|
| Lokasi | Kamar asrama |
| Dasar | Q9: 41% kesulitan berurusan dengan kurir |

Sabtu siang. Aku terlalu malas turun ke kantin. Di ponsel, aplikasi pesan antar menampilkan puluhan foto makanan.

**[JIKA APP:ALIPAY || APP:WECHATPAY]**
> Aku memilih satu paket nasi. Tiga puluh menit kemudian ponselku berbunyi, dan kurir berkata sesuatu yang cepat
> dan padat dalam bahasa yang belum kupahami.
> KURIR: "到了，在楼下。" *(Dào le, zài lóuxià. — "Sudah sampai, di bawah.")*

### ▸ PILIHAN 1 — Telepon dari Kurir

**A. [Turun menjemput]**
> Aku menerima kantong plastik hangat itu dengan dua tangan. Kurir itu mengangguk dan sudah menghilang di tikungan.
> `flag: mn41_jemput`

**B. [Balas dengan pesan teks]**
> Aku mengetik "我在三楼" lalu menekan kirim. Beberapa saat kemudian seseorang mengetuk pintu. Makanannya masih hangat.
> `flag: mn41_pesan`

**C. [Bahasa] Minta kurir menaruhnya di lobi** · *syarat: `LP >= @lp_tier1`; tampil terkunci bila kurang*
> AKU: 放楼下就行，我马上来拿。谢谢！ *(Fàng lóuxià jiù xíng, wǒ mǎshàng lái ná. Xièxie! — "Taruh di bawah saja, saya segera ambil. Terima kasih!")*
> "好嘞！" *(Hǎo lei! — "Siap!")* Kurir itu menutup telepon. Aku hanya menangkap 楼下 dari kalimatnya tadi, dan ternyata itu cukup. Kantongnya sudah menunggu di meja lobi ketika aku turun.
> `flag: mn41_bahasa`

**[SELAIN ITU]**
> Aku menutup aplikasi itu. Halamannya meminta metode pembayaran yang belum kupunya. Siang itu aku makan mi instan.
> `flag: mn41_batal`

*(Event selesai. Tidak ada efek angka.)*

---

## 1480 — HARI 47 SIANG: PAKET PERTAMA

| Field | Nilai |
|---|---|
| Lokasi | 快递驿站 (pos kurir kampus) |
| Prioritas / ulang | 50 / `ONCE` |
| Dasar | Q14; kebiasaan umum |

Ponselku menerima pesan pendek berisi sederet angka: 取件码 *(qǔjiàn mǎ — "kode ambil paket")*.

Pos kurir kampus adalah ruangan kecil dengan rak-rak tinggi sampai langit-langit. Setiap rak diberi nomor, setiap
paket diberi label.

**[JIKA APP:TAOBAO]**
> Itu paket pertamaku dari Xiaoshi: sebuah lampu meja kecil.
> `flag: mn47_paket`

**[SELAIN ITU]**
> Itu paket dari rumah. Ibu mengirimnya tiga minggu lalu, dan kardusnya sudah penyok di salah satu sisi.
> `flag: mn47_paket`

### ▸ PILIHAN 1 — Di Rak 3B

**A. [Pindai kode dan ambil sendiri]**
> Aku mengikuti nomor di layar. Rak 3B, baris kedua. Kardusnya lebih berat dari yang kukira, dan aku tersenyum
> ketika menemukannya.
> `flag: mn47_ambil_sendiri`

**B. [Tanya penjaga]**
> Penjaga mengambil ponselku, membaca kode itu, dan mengambilnya dalam sepuluh detik. "下次自己找。" *(Xià cì zìjǐ
> zhǎo. — "Lain kali cari sendiri.")*
> `flag: mn47_tanya_penjaga`

**C. [Bahasa] Tanya di mana rak 3B, lalu ambil sendiri** · *syarat: `LP >= @lp_tier1`; tampil terkunci bila kurang*
> AKU: 你好，请问3B架在哪儿？ *(Nǐ hǎo, qǐngwèn sān B jià zài nǎr? — "Halo, permisi, rak 3B di mana?")*
> Penjaga menoleh dari layarnya. "最里面，左手边。" *(Zuì lǐmiàn, zuǒshǒu biān. — "Paling dalam, sebelah kiri.")* Aku menemukannya dalam sekali jalan. Waktu aku keluar, dia mengangkat dagu sedikit, seperti menyapa orang yang sudah biasa ke sini.
> `flag: mn47_bahasa`

*(Event selesai. Tidak ada efek angka. `mn47_paket` dibaca oleh 1483.)*

---

## 1481 — HARI 51 SIANG: BAYAR QR

| Field | Nilai |
|---|---|
| Lokasi | Pedagang jalanan di dekat gerbang |
| Dasar | Q14: pembayaran QR |

Di depan gerbang, seorang pedagang membalik adonan tipis di atas wajan besar. Aroma telur dan saus memenuhi udara.
Di bawah wajan, selembar kertas berkode QR ditempel di kaca.

PEDAGANG: "扫码。" *(Sǎomǎ. — "Pindai kodenya.")*

**[JIKA APP:ALIPAY || APP:WECHATPAY]**

### ▸ PILIHAN 1 — Kode di Kaca

**A. [Pindai dan bayar]**
> Layar menampilkan satu angka kecil. Aku menekan konfirmasi dan pedagang itu menyerahkan煎饼 hangat tanpa
> menoleh. Secepat itu.
> `flag: mn51_qr`

**B. [Tunjuk, lalu keluarkan uang tunai]**
> Pedagang itu menggeleng pelan dan menunjuk kode QR sekali lagi. Aku mengangguk, tersenyum, dan menunggu
> pelanggan berikutnya untuk melihat bagaimana mereka melakukannya.
> `flag: mn51_tunai`

**C. [Bahasa] Pesan tanpa daun bawang, ekstra pedas** · *syarat: `LP >= @lp_tier1`; tampil terkunci bila kurang*
> AKU: 老板，不要葱，多放点辣。 *(Lǎobǎn, bú yào cōng, duō fàng diǎn là. — "Bos, jangan pakai daun bawang, pedasnya ditambah.")*
> Pedagang itu mengangkat wajah untuk pertama kalinya. "能吃辣？" *(Néng chī là? — "Kuat pedas?")* Aku mengangguk dan memindai kodenya. 煎饼 yang kuterima merah sampai ke lipatannya, dan hampir terasa seperti sambal di rumah.
> `flag: mn51_bahasa`

**[SELAIN ITU]**
> Aku merogoh dompet. Pedagang itu menggeleng sopan dan menunjuk kode QR itu lagi.
> Seorang mahasiswa di belakangku maju, memindai, dan membayar untukku dengan satu gerakan kecil. Dia pergi
> sebelum aku sempat berterima kasih.
> `flag: mn51_dibayari`

*(Event selesai. Tidak ada efek angka. Tidak ada perubahan inventori.)*

---

## 1482 — HARI 55 SIANG: HEBOH 双十一

| Field | Nilai |
|---|---|
| Lokasi | Lorong gedung kuliah |
| Prioritas / ulang | 55 / `ONCE` |
| Catatan | UAS sedang berlangsung. Adegan ini sengaja ringan |
| Dasar | 双十一 (11 November); Q14 |

Di antara jam ujian, lorong dipenuhi orang yang menatap ponsel dengan wajah lain: wajah orang yang sedang menghitung.

TEMAN SEKELAS: "满减怎么算？" *(Mǎnjiǎn zěnme suàn? — "Diskon kelipatan itu hitungnya bagaimana?")*
TEMAN SEKELAS LAIN: "先加购物车，十一号再付。" *(Xiān jiā gòuwùchē, shíyī hào zài fù. — "Masukkan keranjang dulu, bayar tanggal sebelas.")*

**[JIKA KNOWN:104]**
> EDELWEISS (Tongxin): "Keranjangku udah 40 item 😭 tolong ingatkan aku, jangan beli semua."

### ▸ PILIHAN 1 — Di Lorong

**A. [Ikut lihat-lihat keranjang]**
> Aku membuka Xiaoshi sebentar. Sebuah lampu belajar kecil. Aku memasukkannya ke keranjang dan menutup layar.
> `flag: mn55_keranjang`

**B. [Abaikan, fokus belajar]**
> Aku menyimpan ponsel. Ujian ada lebih dulu daripada diskon.
> `flag: mn55_abaikan`

*(Event selesai. Tidak ada efek angka. Tidak ada pembelian di dalam game.)*

---

## 1483 — HARI 59 SIANG: 双十一 TIBA

| Field | Nilai |
|---|---|
| Lokasi | 快递驿站 |
| Prioritas / ulang | 59 / `ONCE` |
| Catatan | Hari 59 = 11 November. Dua hari setelah itu, game berakhir (Hari 60 = 12 November) |

Pos kurir yang tenang di Hari 47 sekarang tidak bisa dikenali. Kardus menumpuk sampai di luar pintu, dan antrean
mahasiswa mengular membawa ponsel.

**[JIKA FLAG:mn47_paket]**
> Aku sudah pernah ke sini. Aku tahu bahwa nomor rak ada di layar, dan bahwa penjaganya tidak suka diganggu.

**[SELAIN ITU]**
> Aku berdiri di ujung antrean dan memperhatikan bagaimana orang lain melakukannya.

**[JIKA KNOWN:104]**
> EDELWEISS: "Paketku 11! Tolong bantu bawa kalau sempat 🙏"

### ▸ PILIHAN 1 — Antrean Paket

**A. [HANYA JIKA KNOWN:104] [Bantu Edelweiss membawa paketnya]**
> Kotak-kotak itu lebih ringan dari penampilannya, tapi ada terlalu banyak. Dia berjalan di depan sambil menghitung
> dengan jari, dan sesekali menengok untuk memastikan aku masih ada.
> `flag: mn59_bantu_edel`

**B. [Ambil paket sendiri lalu pergi]**
> Aku mengambil kotakku dan pergi sebelum antrean menelanku.
> `flag: mn59_ambil`

**C. [Tidak ada paketku, hanya melihat]**
> Aku berdiri sebentar di pintu, menatap lautan kardus. Sebuah pemandangan yang tidak akan kulihat di Blitar.
> `flag: mn59_lihat`

*(Event selesai. Tidak ada efek angka.)*

---

## LAMPIRAN A — DAFTAR FLAG

| Event | Flag |
|---|---|
| 1470 | `mn33_lari` · `mn33_payung_edel` · `mn33_tunggu` |
| 1471 | `mn38_lancar` · `mn38_tunjuk` · `mn38_dibantu` · `mn38_menyerah` |
| 1472 | `mn44_rak` · `mn44_kipas` |
| 1473 | `mn49_sapa` · `mn49_lewat` |
| 1474 | `mn53_payung_haoran` · `mn53_beli` · `mn53_lari` |
| 1475 | `mn57_balas_yangmei` · `mn57_diam` · `mn57_headphone` |
| 1476 | `mn46_jaket` · `mn46_dua_lapis` |
| 1477 | `mn56_hangat` · `mn56_tips_edel` |
| 1478 | `mn35_peta_baidu` · `mn35_tanya` · `mn35_pulang` |
| 1479 | `mn41_jemput` · `mn41_pesan` · `mn41_batal` |
| 1480 | `mn47_paket` · `mn47_ambil_sendiri` · `mn47_tanya_penjaga` |
| 1481 | `mn51_qr` · `mn51_tunai` · `mn51_dibayari` |
| 1482 | `mn55_keranjang` · `mn55_abaikan` |
| 1483 | `mn59_bantu_edel` · `mn59_ambil` · `mn59_lihat` |

Flag yang dibaca event lain: `mn47_paket` (1483). Flag lainnya hanya untuk callback teks atau epilog.

## LAMPIRAN B — EFEK

| Event | Efek |
|---|---|
| 1470–1474, 1476–1483 | Flag saja |
| 1475 opsi A | `APPLY_ACTIVITY SO-02` dengan NPC 103 (composer) |
| 1475 opsi B, C | Flag saja |

Tidak ada kunci config baru. Tidak ada perubahan inventori (`snack_stock` tidak disentuh). Tidak ada perubahan status.

## LAMPIRAN C — ASUMSI DUNIA YANG DITETAPKAN

Disusun mengikuti kebiasaan umum kampus Tiongkok. Bukan data survei dan bukan kebijakan kampus nyata mana pun yang diverifikasi.

| Elemen | Ketetapan |
|---|---|
| Pemanas sentral Canghai | Kota fiksi ini memakai jadwal pemanas kota rujukan: 16 November–5 April (iFeng). Tidak ada pengumuman resmi 2026 yang ditemukan, jadi asrama diumumkan "mulai 15 November" sebagai pengumuman internal. Game berakhir 12 November, sehingga pemain tidak pernah merasakan pemanas |
| Radiator | Dingin sampai pemanas sentral dinyalakan |
| 外卖 | Dipesan lewat aplikasi; kurir menelepon saat tiba |
| 快递驿站 | Paket ditaruh di rak bernomor; 取件码 dikirim lewat pesan |
| Pembayaran QR | Pedagang kecil hanya menerima QR; tunai sering ditolak sopan |
| 双十一 | 11 November (Rabu, Hari 59) |
| Aplikasi | `BAIDUMAP`, `WECHATPAY`, `ALIPAY`, `TAOBAO` dipelajari lewat `UR-05` |
| Jaket tebal | Dijual di toko sekitar kampus; murah |
| Bibi asrama | Mengepel pagi hari; menaruh papan 小心地滑 |

## LAMPIRAN D — KASUS UJI (BVA)

| No | Input | Hasil yang diharapkan |
|---|---|---|
| T1 | Cocokkan `trigger_param` 1470–1475 dengan `tbl_weather_calendar` | Semua hari itu `HujanBadai` (33, 38, 44, 49, 53, 57) |
| T2 | 1470 tanpa `KNOWN:104` | Opsi B tidak muncul |
| T3 | 1471, `LP = @lp_tier1` | Tanpa pilihan, flag `mn38_lancar` |
| T4 | 1471, `LP = @lp_tier1 − 1` tanpa teman dikenal | Hanya opsi A dan C |
| T5 | 1473, Hari 49 (Minggu) | Tidak ada kuliah di hari itu; teks tidak menyebut kelas |
| T6 | 1474 tanpa `DONE:1130` | Opsi A tidak muncul |
| T7 | 1475 dengan `GX:103 = @companion_min_guanxi − 1` | Pesan Yang Mei tidak muncul; hanya opsi B dan C |
| T8 | 1475 opsi A dengan pesan melanggar etika | Balasan singkat "好。" |
| T9 | 1476 dan 1477 | Teks pemanas tidak menyebut tanggal 16 November sebagai tanggal resmi kampus |
| T10 | 1477 dengan `STATUS:Sakit` | Baris tambahan muncul; status tidak berubah |
| T11 | 1478 dengan dan tanpa `APP:BAIDUMAP` | Cabang berbeda; keduanya selesai |
| T12 | 1479, tanpa `APP:ALIPAY` dan `APP:WECHATPAY` | Hanya cabang [SELAIN ITU]; `mn41_batal` |
| T13 | 1480 dengan dan tanpa `APP:TAOBAO` | Teks paket berbeda; `mn47_paket` selalu set |
| T14 | 1481 tanpa aplikasi bayar | `mn51_dibayari` tanpa pilihan |
| T15 | 1483 tanpa 1480 | Cabang [SELAIN ITU] |
| T16 | Hari 55–59 dengan UAS dan 1482, 1483 | Prioritas di bawah penanda UAS; tidak ada event dibuang; tidak ada duplikat |
| T17 | Simulasi 60 hari, empat arketipe | Target `05` tidak berubah; Softlock 0 |
| T18 | Semua `ONCE` | Tidak ada event terpicu dua kali |

## LAMPIRAN E — KEPUTUSAN DIO

| # | Hal | Default |
|---|---|---|
| M1 | Pengumuman asrama "mulai 15 November" | Fiktif internal, tidak mengklaim pengumuman resmi kampus mana pun |
| M2 | Event di UAS (Hari 53, 55–59) | Adegan ringan, prioritas di bawah penanda UAS |
| M3 | Dampak mekanis pilihan | Tidak ada; flag dan callback saja |
| M4 | Keranjang belanja (1482) | Tidak ada pembelian di dalam game; hanya atmosfer |
