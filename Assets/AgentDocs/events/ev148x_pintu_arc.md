# EVENT 1490–1495 — PINTU ARC (enam event baru) + TAMBAL FLAG EVENT LAMA

**Konvensi naskah** sama dengan `day4_dua_wajah_v2.md` dan `ev146x_minor_hari01_30.md`. Gerbang dan angka memakai nama kunci config.

**Apa itu pintu:** adegan 1–2 node dengan satu pilihan, `ONCE`, prioritas 51, dipicu deterministik oleh jendela hari. Pintu adalah lapisan "minor membuka pintu, story adalah ruangnya" di `story_bible_dan_tabel_gate.md` §1 dan §12. Setiap pintu menunjuk satu beat arc (ST-*), dan **hanya menulis flag**.

**Aturan keras:**
1. **Pintu bukan syarat.** Gate ST-* tidak membaca pintu. Pintu yang terlewat tidak menutup arc.
2. **Tanpa angka baru.** Tidak ada perubahan Guanxi, stat, atau inventori di pintu. (Berbeda dari pilihan di event 1003 dan 10, yang sudah punya angka sendiri.)
3. **Tidak ada romansa yang dinyatakan.** Kedekatan Yang Mei dan Edelweiss hanya lewat jeda dan pilihan kata. Haoran dan Xiang Bai tidak diberi lapisan itu.
4. Hanya `KNOWN:<npc>` yang jadi syarat; tidak ada gerbang Guanxi. Pintu juga berfungsi sebagai petunjuk adil bagi pemain: tokoh ini punya sesuatu, investasikan di dia.

Node: 16210–16329 (20 per event). Event 1490–1495, `npc_id` = NPC tokoh, `blocked_by_status = Burnout`.

| Event | Isi | Beat tujuan | Trigger | Kondisi | Prioritas | Node |
|---|---|---|---|---|---|---|
| 1490 | Tawaran yang ditolak | ST-EA1 | `BLOCK_START` Siang | `DAY >= 9 && DAY <= 11 && KNOWN:104` | 51 | 16210–16229 |
| 1491 | Ruang latihan | ST-YM1 | `BLOCK_START` Siang | `DAY >= 14 && DAY <= 17 && KNOWN:103` | 51 | 16230–16249 |
| 1492 | Yang tidak pernah minta | ST-EA3 | `BLOCK_START` Siang | `DAY >= 37 && DAY <= 40 && KNOWN:104` | 51 | 16250–16269 |
| 1493 | Tiga permintaan sekaligus | ST-LH2 | `BLOCK_START` Siang | `DAY >= 37 && DAY <= 41 && KNOWN:102` | 51 | 16270–16289 |
| 1494 | Pintu yang tidak tertutup | ST-XB1 | `BLOCK_START` Siang | `DAY >= 26 && DAY <= 29 && DAY != 28 && KNOWN:101` | 51 | 16290–16309 |
| 1495 | Dari ruang musik | ST-XB2 | `BLOCK_START` Malam | `DAY >= 41 && DAY <= 43 && KNOWN:101` | 51 | 16310–16329 |

**Pintu yang memakai event lama** (tidak ditulis ulang, hanya diberi flag):

| Beat tujuan | Event lama | Status flag sekarang | Tindakan |
|---|---|---|---|
| ST-EA2 | 1452, 1453 (`ev145x_libur_nasional.md`) | `lb19_*`, `lb20_*` sudah ada | Tidak perlu apa pun |
| ST-LH1 | 1401 (`ev14xx_sosial_kalender.md`) | `e1401_bantah_grup`, `e1401_iyakan_privat`, `e1401_diam_perbaiki`, `e1401_lewat_haoran` sudah ada | Tidak perlu apa pun |
| ST-YM3 | 10 (`tbl_events`, node 3080) | opsi 3081 sudah menyetel `helped_yang_mei_art` | Tidak perlu apa pun |
| ST-YM2 | 1003 (node 7301–7302) | **belum ada flag** | **Tambal** (lihat bagian 0) |

---

## 0. TAMBAL EVENT 1003 (WAJIB SEBELUM ST-YM2 DISEED)

Event 1003 (Yang Mei saat badai di perpustakaan, `ONCE`, prioritas 60) tidak menulis flag apa pun. Tambahkan:

| Node | Opsi | Flag yang ditambah |
|---|---|---|
| 7301 | opsi 7301 ("Pasangkan headphone...") | `dr_ym2_headphone` = 1 |
| 7302 | opsi 7302 ("Genggam tangannya...") | `dr_ym2_genggam` = 1 |

Angka Guanxi di dua opsi itu **tidak diubah** di file ini. Teks node 7301–7302 sengaja tidak ditulis ulang di sini; keputusan melunakkan baris "genggam tangan" (romansa kini tersirat) ada di `story_bible_dan_tabel_gate.md` §13 poin 2.

---

## 1490 — HARI 9–11 SIANG: TAWARAN YANG DITOLAK

| Field | Nilai |
|---|---|
| Lokasi | Lorong gedung kuliah |
| Beat tujuan | ST-EA1 (H13–16) |
| Dasar | Konsep kèqi (menolak sopan, menawar dua-tiga kali). Q11, Q12 |

Edelweiss muncul dari tikungan lorong sambil membawa tumpukan handout cetak, dua botol minum yang bukan miliknya, dan tote bag penuh permen. Rambut kuncir duanya sedikit miring.

EDELWEISS: "Dev! Hai! Aduh, bentar, ini jatuh... eh tidak, aman."

Satu handout meluncur ke lantai. Dia menunduk, dan dua botol minum ikut bergeser.

AKU: "Mau kubawakan sebagian?"

EDELWEISS: "不用不用，没事的！" *(Bú yòng bú yòng, méi shì de! — "Tidak usah, tidak apa-apa!")* "Cuma sedikit kok."

**[JIKA LP ≥ @lp_tier1]**
> Aku menangkap nada kalimat itu. Bukan penolakan. Itu kata yang diucapkan orang supaya kamu tidak merasa berhutang.

**[SELAIN ITU]**
> Aku tidak yakin apakah itu "tidak" atau "terima kasih". Wajahnya bilang tidak. Tangannya bilang lain.

### ▸ PILIHAN 1 — Di Lorong

**A. [Ambil separuh tumpukan tanpa bertanya lagi]**
> Dia protes dua kali, lalu pasrah. Kami berjalan beriringan, dia dengan tiga botol di pelukan, dan aku dengan handout.
> EDELWEISS: "Nanti kutraktir permen. Jangan nolak, ya. Itu juga kèqi, tahu."
> `flag: dr_ea1_ambil`

**B. [Tawarkan sekali lagi, lebih sopan]**
> AKU: "Tidak apa-apa, aku juga sedang ke arah situ."
> Dia berhenti, menatapku sebentar, lalu menyerahkan satu botol.
> EDELWEISS: "…Oke. Satu saja."
> `flag: dr_ea1_tawar_lagi`

**C. [Biarkan, "oke"]**
> AKU: "Oke, kalau begitu."
> Dia tersenyum lebar dan melanjutkan berjalan. Dari belakang, kuncir duanya mengayun di setiap langkah, dan satu handout lagi meluncur ke lantai tanpa dia sadari. Aku memungutnya dan menaruhnya kembali di tumpukan tanpa suara.
> `flag: dr_ea1_biarkan`

*(Event selesai. Tidak ada efek angka.)*

---

## 1491 — HARI 14–17 SIANG: RUANG LATIHAN

| Field | Nilai |
|---|---|
| Lokasi | Gedung seni, koridor ruang latihan |
| Beat tujuan | ST-YM1 (H25–29, cadangan H31–32) |
| Dasar | Yang Mei rendah hati dan tidak suka dipuji di depan umum (Topik Tabu Mianzi) |

Dari ruang latihan di ujung koridor, terdengar satu frasa viola. Pelan, hati-hati, seperti seseorang yang menulis dengan pensil tipis.

Pintu setengah terbuka. Yang Mei duduk di sana dengan viola di bahu, dan di meja di sebelahnya ada sebuah buku sketsa yang tertutup. Frasa itu berhenti di tengah, diulang, lalu berhenti lagi.

Aku tidak sempat mundur. Dia melihatku lewat celah pintu dan langsung menurunkan busur.

YANG MEI: "啊……你、你怎么在这儿？" *(Ā... nǐ, nǐ zěnme zài zhèr? — "Ah... kamu, kamu kenapa di sini?")* "Tidak, aku cuma... latihan. Belum bagus."

Buku sketsa itu bergeser setengah ke bawah lengannya tanpa dia sadari.

### ▸ PILIHAN 1 — Di Pintu

**A. [Berdiri diam sampai selesai, lalu bicara pelan]**
> Aku tetap di tempat. Dia ragu, lalu mengangkat busur lagi dan memainkan frasa itu sampai ujungnya.
> AKU: "Bagus sekali. Aku tidak akan cerita pada siapa-siapa."
> Dia menunduk, dan telinganya memerah.
> YANG MEI: "…Terima kasih. Tapi nanti-nanti jangan bilang begitu lagi, ya."
> `flag: dr_ym1_diam`

**B. [Masuk dan memuji dengan suara keras]**
> AKU: "Wah, hebat sekali, Yang Mei!"
> Dua mahasiswa yang lewat di koridor menoleh. Dia menegang. Senyum "gadis sempurna" yang dipakainya di depan umum muncul seperti topeng yang dipasang cepat.
> YANG MEI: "谢谢，一般般。" *(Xièxie, yībānbān. — "Terima kasih, biasa saja.")*
> Suaranya rata. Dia menutup buku sketsanya dan tidak memainkan apa pun lagi.
> `flag: dr_ym1_pujian_keras`

**C. [Pergi, tidak ingin mengganggu]**
> Aku mundur tanpa suara dan menutup pintu sedikit. Di belakangku frasa itu mulai lagi, kali ini sampai selesai.
> `flag: dr_ym1_pergi`

*(Event selesai. Tidak ada efek angka. Opsi B sengaja tidak menurunkan Guanxi; konsekuensinya dibaca oleh ST-YM1.)*

---

## 1492 — HARI 37–40 SIANG: YANG TIDAK PERNAH MINTA

| Field | Nilai |
|---|---|
| Lokasi | Kantin, meja dekat jendela |
| Beat tujuan | ST-EA3 (H41–48, akhir pekan) |
| Dasar | Tema ST-EA: pemandu yang lupa dirinya |

Siang itu mendung, dan Edelweiss duduk sendirian di meja dekat jendela dengan satu ponsel dan tiga grup Tongxin yang bergetar bergantian.

Aku melihatnya membalas satu per satu. Seseorang minta catatan bab empat. Seseorang bertanya apakah loket cetak masih buka. Seseorang lain bertanya di mana letak ruang rapat yang pindah. Dia menjawab semuanya dalam hitungan detik.

Di sebelah ponselnya ada semangkuk bubur yang sudah dingin dan sama sekali belum disentuh.

AKU: "Kamu sudah makan?"

EDELWEISS: "Nanti, nanti! Ini kan penting." Dia menoleh sebentar dan tersenyum. "Aku nggak pernah butuh bantuan, Dev. Aku kan senior."

### ▸ PILIHAN 1 — Meja Dekat Jendela

**A. [Bilang: "Kalau suatu hari kamu butuh, bilang ya."]**
> Dia diam setengah detik terlalu lama.
> EDELWEISS: "…Iya, iya. Kalau butuh, aku bilang."
> Dia tertawa kecil, dan tawa itu tidak menjangkau matanya. Aku mencatatnya dalam hati.
> `flag: dr_ea3_tawar`

**B. [Hanya tersenyum, dan mendorong buburnya sedikit ke depannya]**
> Dia menatap mangkuk itu, lalu menatapku, lalu mengambil sendok tanpa berkata apa-apa. Itu cukup.
> `flag: dr_ea3_senyum`

**C. [Letakkan satu permen di sebelah ponselnya (balasan)]**
> Itu permen karamel susu yang dia berikan padaku di hari pertama. Dia menatapnya agak lama.
> EDELWEISS: "…Itu kan punyaku."
> AKU: "Sekarang punyamu lagi."
> Dia tertawa dengan cara yang berbeda dari tadi.
> `flag: dr_ea3_permen`

*(Event selesai. Tidak ada efek angka. Tidak ada janji yang dicatat di `tbl_promises` oleh pintu ini; bila Dio ingin opsi A menjadi janji bertenggat, itu keputusan P4 di Lampiran E.)*

---

## 1493 — HARI 37–41 SIANG: TIGA PERMINTAAN SEKALIGUS

| Field | Nilai |
|---|---|
| Lokasi | Lab IT, depan meja Haoran |
| Beat tujuan | ST-LH2 (H43–46) |
| Dasar | Karakter Haoran: sulit menolak (people pleaser) dan pelupa |

Haoran sedang di depan layar ketika tiga orang berdiri berurutan di dekat mejanya.

JUNIOR 1: "Haoran-ge, bisa lihat bug ini? Sebentar saja."
JUNIOR 2: "Haoran, proyek kelompok kami butuh review malam ini."
SENIOR: "Li Haoran, kamu masih pegang aku punya, kan? Tenggatnya besok."

HAORAN: "Sure, sure, no problem! Absolutely. I'll do all of them." Dia tersenyum, senyum yang sama untuk ketiganya.

Aku melihat kaus kakinya. Satu biru, satu abu-abu. Di sebelah laptop ada bungkus baozi yang sudah kosong dan segelas kopi kaleng yang mungkin sudah dua hari berada di sana.

### ▸ PILIHAN 1 — Di Meja Haoran

**A. [Ambil satu permintaan dari tangannya]**
> AKU: "Yang proyek kelompok itu, biar aku lihat sebentar."
> HAORAN: "Oh! Oh, wow, thanks, man." Dia mengedip, seperti baru sadar punya tangan kedua.
> `flag: dr_lh2_ambil`

**B. [Bilang pelan: "Kamu boleh bilang tidak, kok."]**
> Aku menunggu sampai ketiganya pergi.
> AKU: "Kamu boleh bilang tidak."
> HAORAN: "I... know. I know, right." Dia tertawa, lalu berhenti. "…But then they'd, you know. Be stuck."
> Dia mengusap wajah dan tidak menjawab lagi.
> `flag: dr_lh2_tanya`

**C. [Pergi, bukan urusanku]**
> Aku menarik kursi di meja sebelah dan mengerjakan tugasku sendiri. Dari sudut mataku Haoran mengetik cepat, lalu berhenti, lalu mengetik lagi, seolah-olah kehilangan tempat.
> `flag: dr_lh2_pergi`

**D. [Etika] Jadi alasan supaya dia bisa mundur tanpa menolak** · *syarat: `CE >= @gate_d4_ce_high`; tampil terkunci bila kurang*
> AKU: Maaf, malam ini Haoran sudah kupinjam. Besok pagi, ya?
> Ketiganya saling pandang, lalu mundur satu per satu sambil mengangguk. Haoran tidak menolak siapa pun, dan tidak ada yang kehilangan muka.
> HAORAN: Wait. You didn't borrow me for anything.
> AKU: Memang tidak. Lain kali kamu juga boleh bilang tidak, kok.
> Dia tertawa pendek, lalu diam lebih lama dari biasanya. Kaleng kopi di sebelah laptopnya akhirnya dia buang.
> `flag: dr_lh2_tanya`

*(Event selesai. Tidak ada efek angka. Haoran tidak dinyatakan "sakit" atau "burnout" di pintu ini; itu urusan ST-LH2.)*

---

## 1494 — HARI 26–29 SIANG: PINTU YANG TIDAK TERTUTUP

| Field | Nilai |
|---|---|
| Lokasi | Ruang kerja Xiang Bai |
| Beat tujuan | ST-XB1 (H31–33) |
| Dasar | Karakter Xiang Bai: kelelahan tersembunyi, fobia suara mendadak. Q10 (etika ke Laoshi: 您, ketuk pintu, Tongxin) |

Aku membawa lembar tugas untuk dikumpulkan. Pintu ruang kerja Xiang Bai tidak tertutup rapat, dan dari celahnya tidak ada suara apa pun.

Aku menengok sedikit.

Dia tertidur di mejanya. Kepalanya bersandar di lipatan lengan, kacamata bundarnya miring, dan laptop masih menyala di sebelahnya. Di samping tumpukan berkas ada cangkir kecil berisi sisa teh Longjing yang sudah dingin. Pukul satu siang.

Aku tidak pernah melihatnya sepelan ini.

### ▸ PILIHAN 1 — Di Ambang Pintu

**A. [Tutup pintu pelan, kembali lain kali]**
> Aku menarik gagang pintu inci demi inci. Klik terakhirnya hampir tidak terdengar. Aku menaruh lembar tugas di kantong di luar pintu yang memang tersedia untuk itu.
> `flag: dr_xb1_pergi`

**B. [Letakkan catatan sopan di meja, lalu pergi]**
> Aku menulis di kertas kecil, dengan hati-hati:
> *老师，作业放在这里。不打扰您休息了。* *(Lǎoshī, zuòyè fàng zài zhèlǐ. Bú dǎrǎo nín xiūxi le. — "Laoshi, tugasnya kuletakkan di sini. Tidak mengganggu istirahat Anda.")*
> Aku menaruhnya di sudut meja, lalu pergi dengan langkah tanpa suara.
> `flag: dr_xb1_catatan`

**C. [Ketuk keras dan panggil namanya]**
> AKU: "老师！"
> Dia terlonjak. Kacamatanya meluncur sampai ujung hidung dan cangkir di mejanya bergetar. Wajahnya, untuk sepersekian detik, benar-benar kosong. Lalu tegak, dingin, dan sangat formal.
> XIANG BAI: "Ada apa, Devano."
> Dia tidak marah. Itu yang membuatnya lebih buruk.
> `flag: dr_xb1_bangunkan`

**D. [Etika] Taruh tugas di luar, lalu jaga supaya tidak ada yang mengetuk** · *syarat: `CE >= @gate_d4_ce_high`; tampil terkunci bila kurang*
> Aku menaruh lembar tugas di kantong di luar pintu dan menutup pintunya inci demi inci. Lalu aku membalik papan kecil di gagangnya: *请勿打扰.* *(Qǐng wù dǎrǎo — "Mohon jangan diganggu.")*
> Dua mahasiswa datang membawa map. Aku menunjuk papan itu dan menempelkan telunjuk ke bibir. Mereka mengangguk, dan kami bertiga menjauh dengan ujung sepatu.
> `flag: dr_xb1_pergi`

*(Event selesai. Tidak ada efek angka. Opsi C sengaja tidak mengubah Guanxi di pintu; konsekuensinya dibaca ST-XB1.)*

---

## 1495 — HARI 41–43 MALAM: DARI RUANG MUSIK

| Field | Nilai |
|---|---|
| Lokasi | Gedung seni, koridor lantai dua |
| Beat tujuan | ST-XB2 (H50–53) |
| Dasar | Karakter Xiang Bai: pianis jazz tersembunyi, pembina klub Brass Band |

Aku sedang melewati gedung seni ketika mendengar piano.

Bukan latihan. Itu seseorang yang tidak peduli bahwa ada orang lain di gedung. Nada-nadanya mengalir tanpa tergesa, ada jeda di tempat yang aneh, lalu kembali dengan sedikit ayunan. Aku mengenali melodinya samar-samar: *Autumn Leaves*.

Aku menekan tombol senyap di ponselku sebelum mendekat. Itu refleks yang tidak kupikirkan.

Pintu ruang musik di ujung koridor terbuka satu jengkal. Di dalamnya, Xiang Bai duduk di depan piano tanpa dasi. Jasnya tersampir di sandaran kursi. Dan dia tersenyum, sungguh-sungguh, dengan cara yang tidak pernah kulihat di ruang kelas.

### ▸ PILIHAN 1 — Di Koridor

**A. [Dengarkan sampai selesai, lalu pergi tanpa suara]**
> Aku berdiri di dinding koridor sampai nada terakhir menggantung. Aku pergi sebelum dia berbalik. Aku tidak yakin dia tidak tahu aku di sana.
> `flag: dr_xb2_dengar`

**B. [Ketuk setelah lagu selesai, dan sapa dengan sopan]**
> AKU: "老师，晚上好。" *(Lǎoshī, wǎnshang hǎo. — "Laoshi, selamat malam.")*
> Senyumnya hilang dalam satu detik. Dia berdiri, merapikan kemeja, dan memakai dasinya kembali yang rupanya ada di saku.
> XIANG BAI: "…Devano. Kamu belum pulang."
> Aku tidak tahu apakah aku telah merusak sesuatu atau membuka sesuatu.
> `flag: dr_xb2_sapa`

**C. [Pergi sebelum dia sadar ada orang]**
> Aku berbalik dengan hati-hati dan turun lewat tangga samping. Nada terakhir menyusulku sampai pintu keluar.
> `flag: dr_xb2_pergi`

*(Event selesai. Tidak ada efek angka. Bangku taman rahasia sengaja belum dipakai di pintu ini; itu bagian ST-XB2.)*

---

## LAMPIRAN A — DAFTAR FLAG

| Event | Flag |
|---|---|
| 1490 | `dr_ea1_ambil` · `dr_ea1_tawar_lagi` · `dr_ea1_biarkan` |
| 1491 | `dr_ym1_diam` · `dr_ym1_pujian_keras` · `dr_ym1_pergi` |
| 1492 | `dr_ea3_tawar` · `dr_ea3_senyum` · `dr_ea3_permen` |
| 1493 | `dr_lh2_ambil` · `dr_lh2_tanya` · `dr_lh2_pergi` |
| 1494 | `dr_xb1_pergi` · `dr_xb1_catatan` · `dr_xb1_bangunkan` |
| 1495 | `dr_xb2_dengar` · `dr_xb2_sapa` · `dr_xb2_pergi` |
| 1003 (tambal) | `dr_ym2_headphone` · `dr_ym2_genggam` |

Semua flag di tabel ini **dibaca oleh ST-***, bukan oleh event lain di file ini atau di file minor event. Tidak ada flag yang dipakai sebagai syarat gate.

## LAMPIRAN B — EFEK

Semua pilihan di 1490–1495 hanya menulis flag. Tidak ada angka, tidak ada aktivitas, tidak ada perubahan inventori, tidak ada janji. Tambal 1003 hanya menambah flag pada dua opsi yang sudah ada. Tidak ada kunci config baru.

## LAMPIRAN C — CALLBACK YANG PERLU DITULIS DI ST-*

Contoh arah baris callback; teks akhirnya ditulis bersama naskah ST-* masing-masing. Tanpa flag pintu, ST-* memakai baris netral.

| Beat | Flag | Callback (arah, bukan teks final) |
|---|---|---|
| ST-EA1 | `dr_ea1_ambil` / `_tawar_lagi` | Edelweiss ingat Devano pernah menawar; dia lebih mudah menerima. `_biarkan`: dia merasa tidak ada yang melihat |
| ST-EA2 | `lb20_belajar` / `lb20_mampir` | Dia ingat saat perpustakaan libur; kalimat "aku nggak pulang" bergema |
| ST-EA3 | `dr_ea3_permen` | Permen karamel kembali di akhir adegan "dijemput" |
| ST-EA3 | `dr_ea3_tawar` | "Kamu bilang kalau butuh…" jadi pembuka |
| ST-YM1 | `dr_ym1_diam` | Dia membuka pintu studio sendiri. `dr_ym1_pujian_keras`: dia mengecek siapa saja yang ada di sekitar dulu |
| ST-YM2 | `dr_ym2_headphone` | Dia mengambil headphone-nya sendiri sebelum badai |
| ST-YM3 | `helped_yang_mei_art` | Instalasi yang pernah dibantu Devano ikut dipamerkan |
| ST-LH1 | `e1401_*` | Cara Devano menanggapi koreksi di grup kelas membentuk nada Haoran |
| ST-LH2 | `dr_lh2_ambil` / `_tanya` | Haoran mengingat ada yang pernah berkata ia boleh menolak |
| ST-XB1 | `dr_xb1_catatan` | Xiang Bai menyebut catatan itu tanpa komentar. `dr_xb1_bangunkan`: sapaannya lebih dingin satu tingkat |
| ST-XB2 | `dr_xb2_dengar` / `_sapa` | Satu referensi halus pada piano, tanpa dikonfirmasi |

## LAMPIRAN D — KASUS UJI (BVA)

| No | Input | Hasil yang diharapkan |
|---|---|---|
| 1 | 1490 di H8 vs H9 vs H11 vs H12 | Tidak terpicu vs terpicu vs terpicu vs tidak |
| 2 | 1490 tanpa `KNOWN:104` | Tidak terpicu |
| 3 | 1491 di H13, H14, H17, H18 | Tidak, terpicu, terpicu, tidak (Yang Mei pergi H18) |
| 4 | 1492 dan 1493 di H37 | 1492 di H37, 1493 di kesempatan berikutnya (H38); masing-masing `ONCE`. Satu titik cek = satu event cerita (24 Des 2026) |
| 5 | 1494 di H28 | Tidak terpicu (hari Minggu, bukan hari kerja) |
| 6 | 1494 di H26, H27, H29 | Terpicu pada hari pertama yang memenuhi |
| 7 | 1495 di H40 vs H41 vs H43 vs H44 | Tidak, terpicu, terpicu, tidak |
| 8 | Badai di H44 Malam bersama 1472 (prioritas 50) dan 1495 di H43 | 1495 tidak berbenturan (H44 di luar jendela) |
| 9 | Semua pintu dilewati (tidak ada yang terpicu) | Gate ST-* tidak berubah; arc tetap bisa dimainkan |
| 10 | 1003 opsi 7301 dipilih | `dr_ym2_headphone` set |
| 11 | 1003 opsi 7302 dipilih | `dr_ym2_genggam` set |
| 12 | `Burnout` aktif di jendela pintu | Pintu tertunda ke hari berikutnya dalam jendela |
| 13 | Pilihan opsional `dr_ea3_tawar` | Tidak membuat entri di `tbl_promises` |
| 14 | Simulasi 60 hari, empat arketipe | Target `05` tidak berubah; Softlock 0 (tidak ada angka baru) |

## LAMPIRAN E — KEPUTUSAN DIO

| # | Hal | Default |
|---|---|---|
| P1 | Pintu sebagai syarat | **Tidak.** Referensi saja |
| P2 | Jumlah pintu | 10 (satu per beat): enam baru, empat memakai event lama |
| P3 | Melunakkan teks "genggam tangan" di 1003 | Terbuka. Lihat `story_bible_dan_tabel_gate.md` §13 poin 2 |
| P4 | `dr_ea3_tawar` sebagai janji di `tbl_promises` | Tidak. Hanya flag. Bila ingin janji bertenggat, itu mengubah hitungan J di ending (E1) |
| P5 | Bangku taman rahasia Xiang Bai | Belum dipakai; disimpan untuk ST-XB2 |

## LAMPIRAN F — ASUMSI DUNIA YANG DITETAPKAN

Disusun mengikuti kebiasaan umum kampus Tiongkok. Bukan data survei dan bukan kebijakan kampus nyata mana pun yang diverifikasi.

| Elemen | Ketetapan | Event |
|---|---|---|
| Kantong pengumpulan tugas | Dosen punya kantong atau rak di luar pintu ruang kerja untuk tugas yang dikumpulkan saat dia tidak di tempat | 1494 |
| Xiang Bai di kampus pada hari masuk pengganti | Hari 27 (Sabtu 调休) dia mengajar dan ada di ruang kerjanya | 1494 |
| Ruang musik gedung seni | Dipakai sampai malam; ada piano. Xiang Bai pembina klub Brass Band, jadi punya akses | 1495 |
| Lagu | Hanya judulnya yang disebut (*Autumn Leaves*); tidak ada lirik yang dikutip | 1495 |
| Panggilan | 哥 (gē) untuk senior laki-laki ("Haoran-ge"); 老师 dan 您 untuk dosen | 1493, 1494, 1495 |
