# ST-MS5B — EPILOG DAN TIGA ENDING (Main Story, Hari 60 dan tiga hari sesudahnya)

**Konvensi naskah** sama dengan `st_ms5_presentasi_akhir.md`. Teks biasa = narasi Devano (orang pertama, lampau);
`NAMA:` = dialog; `*(…)*` = pinyin + terjemahan; **▸ PILIHAN**; **[JIKA …]**; **⤷ GABUNG**; `flag:`. Xiang Bai
berbicara Mandarin pendek, Haoran bahasa Inggris, Yang Mei dan Edelweiss bahasa Indonesia.

**Jenis event:** story event wajib, ukuran **L**. Penutup permainan. Tidak ada syarat Guanxi dan tidak ada fallback.

**Susunan:**

| Urutan | Bagian | Hari cerita | Isi |
|---|---|---|---|
| 1 | Adegan 1–3 | Kamis, 12 Nov (H60) | Ujian terakhir, hasil, formulir terakhir |
| 2 | Epilog Xiang Bai | Jumat, 13 Nov | satu dari 3 varian |
| 3 | Epilog Haoran | Jumat malam | satu dari 3 varian |
| 4 | Epilog Yang Mei | Sabtu, 14 Nov | satu dari 3 varian |
| 5 | Epilog Edelweiss | Minggu pagi, 15 Nov | satu dari 3 varian |
| 6 | Ending | Minggu malam, 15 Nov | E1, E2, atau E3, lalu judul ending |

**Kenapa 15 November:** pengumuman di kamar asrama (node 16105) menulis *集中供暖时间：11月15日起*. Sejak H50 pemain
kedinginan tanpa pemanas. Pemanas menyala tepat pada malam terakhir Devano. Peristiwanya sama di ketiga ending; yang
berbeda adalah siapa yang ada di lobi.

**Benang tiga ending:** Edelweiss pernah bilang, "Kalau impas, ya… selesai" (EA1). Devano turun ke lobi untuk
mengembalikan barang pinjaman. Di E1 tidak ada yang mau menerimanya. Di E2 semuanya diterima dan dicentang. Di E3
tidak ada yang dipinjam. Naskah tidak menjelaskan ini, dan jangan ditambahi kalimat yang menjelaskannya.

---

## METADATA EVENT

| Field | Nilai |
|---|---|
| ID | `ST-MS5B` (alias numerik `1523`) |
| Trigger | H60, blok **Pagi**, menggantikan pemanggilan langsung `EvaluateEndingAtDay60()` di `GameManager.MulaiHari` |
| Syarat | `DAY == 60 && FLAG:ms5a_selesai` |
| NPC | Xiang Bai, Li Haoran, Yang Mei, Edelweiss. Figuran: Wang Siyuan, Dr. Shen (tulisan), bibi asrama (Āyí), Raka (mahasiswa baru) |
| Node | 17400–17499 (Adegan 1–3), 17500–17599 (ending), 19100–19299 (epilog), 19300–19327 (akibat hasil ujian), 19328–19399 (pilihan yang diingat lagi) |
| Efek angka | **Tidak ada.** Ending dihitung sebelum adegan pertama; semua pilihan hanya menyetel flag |
| Blok | Memakai seluruh H60. Sesudah judul ending, permainan kembali ke menu utama |

**Kunci bersyarat yang dipakai di seluruh naskah:**

- **PUNYA NAMA** = salah satu dari `d6_nama_ucap`, `d6_nama_tanya`, `d6_nama_canda`, `d6_nama_duatangan`,
  `d6_nama_perbaiki`, `ym3_nama_baru`.
- **DEKAT(id)** = `KNOWN:id && GX:id >= @ending_g_min_guanxi`.
- **GAGAL UAS** = `!uas_passed` dan hasil UTS tercatat (`uts_gagal` atau `uts_lulus`). Simpanan lama tanpa catatan UTS memakai
  cabang "selain itu" di semua tempat.

---

## ADEGAN 1 — SOAL KELIMA

*Ruang kuliah. Kamis, 09.00.*

Ruang ujian belum dipanaskan. Semua orang memakai jaket, dan bunyi dua puluh pena terdengar seperti hujan kecil di atas kain.

Xiang Bai berjalan di antara bangku tanpa suara sepatu. Empat soal pertama tentang hal-hal yang memang kami pelajari. Soal kelima lima poin, dan hanya dua kalimat.

> 五、这学期，你判断错过什么？你是怎么知道的？
> *(Zhè xuéqī, nǐ pànduàn cuò guo shénme? Nǐ shì zěnme zhīdào de? — "Semester ini, apa yang pernah salah kamu nilai? Bagaimana kamu mengetahuinya?")*

Di sebelahku seseorang mengembuskan napas lewat hidung. Pena-pena berhenti hampir bersamaan.

### ▸ PILIHAN 1 — Lima Poin

**A. [Tulis tentang cadangan data]**
> *Saya kira pekerjaan saya sudah aman. Cadangan terakhir saya berumur lebih dari dua minggu. Saya mengetahuinya pada malam folder itu menolak dibuka.*
> Aku menambahkan tanggalnya. Dia pasti akan mencari tanggalnya.
> `flag: ms5b_salah_cadangan`

**B. [Tulis tentang "sudah makan?"]**
> *Saya kira orang yang bertanya "sudah makan?" sedang menanyakan makan. Berkali-kali saya jawab "belum", dan tidak ada yang memberi saya makan. Yang mereka lakukan adalah melambat sedikit, melihat wajah saya, lalu pergi. Jadi yang diperiksa bukan perut saya.*
> Aku membaca ulang. Itu bukan jawaban ujian. Tapi pertanyaannya juga bukan pertanyaan ujian.
> `flag: ms5b_salah_makan`

**C. [Tidak tahu harus menulis apa]**
> Terlalu banyak yang salah, dan tidak satu pun yang kutahu persis kapan aku mengetahuinya.
> **[JIKA `xb1_pensil`]**
> > Aku mengambil pensil dari tempatnya, yang sekarang tinggal sepanjang jari kelingking, dan menulis tiga karakter. 不知道。 *(Bù zhīdào. — "Tidak tahu.")*
> **[SELAIN ITU]**
> > Aku menatap kotak itu sampai jamnya habis. Kotaknya tetap putih.
> `flag: ms5b_salah_kosong`

### ⤷ GABUNG

XIANG BAI: "时间到。" *(Shíjiān dào. — "Waktu habis.")*

Dia mengumpulkan kertasnya sendiri, satu per satu, dan merapikan tepinya di atas meja depan dengan dua ketukan pelan.

XIANG BAI: "这学期，到这里。" *(Zhè xuéqī, dào zhèlǐ. — "Semester ini, sampai di sini.")*

Tidak ada yang bertepuk tangan. Lalu, dari barisan belakang, ada yang bertepuk tangan, dan sisanya menyusul dengan lega. Xiang Bai menunggu bunyi itu selesai dengan bahu yang sedikit naik.

---

## ADEGAN 2 — LULUS, TIDAK LULUS

*Lorong lantai tiga. Kamis, 16.00.*

**[JIKA `ms5_siyuan_ditemani`]**
> Wang Siyuan sudah berdiri di depan papan pengumuman yang kosong, menunggu ponselnya seperti semua orang. Waktu melihatku, dia mengangkat tangan kanannya setinggi dada dan membukanya. Lima jari, diam.
> WANG SIYUAN: "今天没抖。" *(Jīntiān méi dǒu. — "Hari ini tidak gemetar.")*

**[SELAIN ITU]**
> Wang Siyuan berdiri di depan papan pengumuman, menunggu ponselnya seperti semua orang. Dia mengangguk kepadaku sekali, cepat, seperti sejak presentasi pertama. Aku mengangguk kembali.

Pukul empat tepat, seluruh lorong bergetar bersamaan.

> **智学通 · Zhixuetong**
> 学期总评 · Devano Baskara Pratama

**[JIKA lulus UAS]**
> > **通过** *(Tōngguò — "Lulus.")*
> Dua karakter. Aku menunggu perasaan yang seharusnya datang bersamanya. Yang datang lebih dulu ternyata lapar.

> **[JIKA `uts_gagal`]**
> Di bawah dua karakter itu ada satu lampiran. 致：派出院校 *(Zhì: pàichū yuànxiào — "Kepada: kampus asal")* Dibuat 13 Oktober.
> > 期中：未通过。 *(Qīzhōng: wèi tōngguò. — "Tengah semester: belum lulus.")*
> > 期末：通过。 *(Qīmò: tōngguò. — "Akhir semester: lulus.")*
>
> Baris pertamanya tidak dia hapus. Baris keduanya ditulis pukul 15.58.
> XIANG BAI (Tongxin): "信，不用发了。" *(Xìn, búyòng fā le. — "Suratnya tidak jadi dikirim.")*

**[SELAIN ITU]**
> > **未通过** *(Wèi tōngguò — "Belum lulus.")*
> Di bawahnya ada tautan untuk ujian susulan bulan Maret. Bulan Maret aku tidak di sini.
> Aku membacanya sampai layarnya meredup sendiri. Di sekelilingku orang-orang mulai menelepon ibunya.

> **[JIKA `uts_gagal`]**
> Layarnya kunyalakan lagi. Di bawah tautan tadi ada satu lampiran. 致：派出院校 *(Zhì: pàichū yuànxiào — "Kepada: kampus asal")* Dibuat 13 Oktober.
> > 期中：未通过。 *(Qīzhōng: wèi tōngguò. — "Tengah semester: belum lulus.")*
> > 期末：未通过。 *(Qīmò: wèi tōngguò. — "Akhir semester: belum lulus.")*
> > 原因：不知道。 *(Yuányīn: bù zhīdào. — "Alasan: tidak tahu.")*
>
> Dua bulan itu muat di satu layar ponsel, tanpa digulir.
> Di ujungnya cuma ada satu tombol. Sebelum kutekan, surat itu belum berangkat.
>
> **▸ Satu tombol: [本人已阅读 (Běnrén yǐ yuèdú — "Saya sudah membacanya.")]**
> `flag: ms5b_surat_dibaca`
>
> 已发送 16:11 *(Yǐ fāsòng — "Terkirim.")*
> Di Indonesia baru pukul tiga lewat. Kantor kampusku masih buka.

> **[SELAIN ITU, JIKA `uts_lulus`]**
> Layarnya menyala lagi.
> XIANG BAI (Tongxin): "期中，你过了。" *(Qīzhōng, nǐ guò le. — "Tengah semester, kamu lulus.")*
> XIANG BAI (Tongxin): "后来呢？" *(Hòulái ne? — "Sesudah itu?")*
> AKU (Tongxin): "是我没跟上，老师。" *(Shì wǒ méi gēn shàng, lǎoshī. — "Saya yang tertinggal, Laoshi.")*
> XIANG BAI (Tongxin): "从哪一周开始？" *(Cóng nǎ yì zhōu kāishǐ? — "Mulai dari minggu yang mana?")*
> Aku membuka kalender dan mundur sampai Oktober. Tidak ada minggu yang bisa kutunjuk.
> XIANG BAI (Tongxin): "成绩，我会发给你的学校。原因，你自己跟他们说。" *(Chéngjì, wǒ huì fā gěi nǐ de xuéxiào. Yuányīn, nǐ zìjǐ gēn tāmen shuō. — "Nilainya akan saya kirim ke kampusmu. Alasannya, kamu jelaskan sendiri kepada mereka.")*

Lalu masih ada satu kiriman lagi, dari penguji tamu, menempel di berkas proyekku. Satu baris.

**[JIKA `ms5_bluff`]**
> > DR. SHEN: "Slide four, sentence two. Still gray."

**[SELAIN ITU, JIKA `ms5_tautan_terbuka`]**
> > DR. SHEN: "Source three: I opened it. Please do the same."

**[SELAIN ITU, JIKA `ms5_mianzi_bantah`]**
> > DR. SHEN: "Slide six: I still disagree. Write to me. It is easier than a room."

**[SELAIN ITU, JIKA `ms5_pulih_cepat`]**
> > DR. SHEN: "The small drive was a good idea. Whose was it?"
> Aku menjawabnya dengan satu nama.

**[SELAIN ITU, JIKA `ms5_pulih_lambat`]**
> > DR. SHEN: "Three minutes of silence, and you did not fill it with nonsense. Noted."

**[SELAIN ITU]**
> > DR. SHEN: "Next time, two copies."

---

## ADEGAN 3 — KOLOM KELIMA

*Kamar 503. Kamis, 21.20.*

Kamis malam, katanya. Aku mengunggah semuanya dengan sarung tangan yang ujung jarinya kugunting sendiri.

Radiator di bawah jendela masih sedingin batu. Di pintu, pengumumannya masih sama: 11月15日起. Mulai 15 November. Hari Minggu. Tiketku hari Senin, 16 November, pukul sembilan pagi. Waktu pertama kali menyadarinya aku tertawa sendirian di kamar.

Formulir unggahan akhir punya enam kolom. Empat yang pertama sudah terisi. Kolom kelima bernama 协助者 *(xiézhùzhě — "yang membantu")*, dan ia menolak dikosongkan.

**[JIKA `ms5_nama_kosong`]**
> Aku mengetik 无 *(wú — "tidak ada")*. Sistem menerimanya. Garis merahnya hilang.
> Aku tidak langsung pindah ke kolom berikutnya.

**[SELAIN ITU, JIKA `ms5_nama_lisan`, atau `ms5_nama_slide` tanpa `ms5_nama_belum`]**
> Aku sudah pernah menyebutkannya, jadi sekarang tinggal menuliskannya. *(→ ⤷ DAFTAR NAMA)*

**[SELAIN ITU]** *(yaitu `ms5_nama_belum` atau `ms5_nama_samar`; lanjut ke Pilihan 2)*

### ▸ PILIHAN 2 — Setelah Ini *(hanya jika `ms5_nama_belum` atau `ms5_nama_samar`)*

**[JIKA `ms5_nama_belum`]**
> *Setelah ini*, kataku hari Selasa, di depan dua belas orang. Ini sudah setelah ini.

**[JIKA `ms5_nama_samar`]**
> Di kolom itu sudah kuketik *teman-teman saya*, karena itu yang kuucapkan hari Selasa. Aku membayangkan Xiang Bai membacanya, dan aku sudah tahu kalimat apa yang akan dia tulis.

**A. [Hapus, lalu tulis satu per satu]**
> *(→ ⤷ DAFTAR NAMA)*
> `flag: ms5b_nama_ditulis`

**B. [Biarkan. Sudah lewat jam sembilan]**
> Garis merahnya hilang juga. Sistem tidak bisa membedakan nama dan bukan nama.
> `flag: ms5b_nama_dibiarkan`

### ⤷ DAFTAR NAMA

**[JIKA `ms3_bantu_ym`]**
> > 杨梅 — cadangan kedua
> Aku menulis namanya. Ruangannya tidak.

**[JIKA `ms3_bantu_lh`]**
> > 李浩然 — membaca sampai selesai
> Di kepalaku ada yang berkata *dude* dengan sangat pelan.

**[JIKA `ms3_bantu_ea`]**
> > Edelweiss Mayori Lenathea —
> Untuk yang ini aku tidak menemukan istilah teknisnya. Akhirnya kutulis: *duduk*.

### ⤷ GABUNG — KOLOM KEENAM

Kolom terakhir: 签名 *(qiānmíng — "tanda tangan")*.

**[JIKA BUKAN PUNYA NAMA]**
> *Devano Baskara Pratama.* Dua puluh huruf di kolom yang dibuat untuk tiga karakter. Tulisannya mengecil sendiri supaya muat.
> `flag: ms5b_ttd_paspor`
> *(→ ⤷ TERKIRIM)*

### ▸ PILIHAN 3 — Tanda Tangan *(hanya jika PUNYA NAMA)*

**A. [Devano Baskara Pratama]**
> Nama di paspor. Tulisannya mengecil sendiri supaya muat.
> `flag: ms5b_ttd_paspor`

**B. [戴文诺]**
> Tiga karakter. Kolomnya memang dibuat untuk itu, dan untuk pertama kalinya tidak ada yang mengecil.
> `flag: ms5b_ttd_nuo`

**C. [戴文诺 (Devano Baskara Pratama)]**
> Yang satu diberikan ibuku. Yang satu lagi diberikan di atas selembar kertas yang dilipat. Kolomnya jadi dua baris, dan sistem tidak keberatan.
> `flag: ms5b_ttd_dua`

### ⤷ TERKIRIM

*Bip.*

> 状态：老师已阅 21:47
> *(Zhuàngtài: lǎoshī yǐ yuè — "Status: sudah dibaca dosen, 21.47.")*

Dia memang menunggu. Tentu saja dia menunggu. Tongxin menyala tepat sebelum pukul sepuluh.

> XIANG BAI (Tongxin): "收到。归档。" *(Shōudào. Guīdàng. — "Diterima. Diarsipkan.")*

**[JIKA `ms5_janji_ditepati`]**
> XIANG BAI (Tongxin): "周三的回答，也看了。" *(Zhōusān de huídá, yě kàn le. — "Jawaban hari Rabu juga sudah saya baca.")*

**[JIKA `ms5_janji_ingkar`]**
> XIANG BAI (Tongxin): "周三晚上，我等到十点。" *(Zhōusān wǎnshang, wǒ děng dào shí diǎn. — "Rabu malam, saya menunggu sampai pukul sepuluh.")*

**[JIKA `ms5b_nama_ditulis`]**
> XIANG BAI (Tongxin): "第五栏，写了。" *(Dì-wǔ lán, xiě le. — "Kolom kelima, sudah ditulis.")*

**[JIKA `ms5b_nama_dibiarkan`]**
> XIANG BAI (Tongxin): "第五栏。" *(Dì-wǔ lán. — "Kolom kelima.")*
> Hanya itu. Dia tidak mengulang kalimatnya, dan aku membacanya juga.

**[JIKA `ms5b_salah_cadangan`]**
> XIANG BAI (Tongxin): "第五题。现在有几份？" *(Dì-wǔ tí. Xiànzài yǒu jǐ fèn? — "Soal kelima. Sekarang ada berapa salinan?")*
> AKU (Tongxin): "三份，老师。" *(Sān fèn, lǎoshī. — "Tiga, Laoshi.")*

**[JIKA `ms5b_salah_makan` && `xb1_done`]**
> XIANG BAI (Tongxin): "第五题，看了两遍。" *(Dì-wǔ tí, kàn le liǎng biàn. — "Soal kelima, saya baca dua kali.")*
> XIANG BAI (Tongxin): "原来可以这样解释。" *(Yuánlái kěyǐ zhèyàng jiěshì. — "Ternyata bisa dijelaskan seperti itu.")*

**[JIKA `ms5b_salah_makan` && !`xb1_done`]**
> XIANG BAI (Tongxin): "第五题，看了两遍。" *(Dì-wǔ tí, kàn le liǎng biàn. — "Soal kelima, saya baca dua kali.")*

**[JIKA `ms5b_salah_kosong` && `xb1_pensil`]**
> XIANG BAI (Tongxin): "第五题，铅笔。不知为不知。" *(Dì-wǔ tí, qiānbǐ. Bù zhī wéi bù zhī. — "Soal kelima, pensil. Tidak tahu, katakan tidak tahu.")*
> Kalimat itu punya lanjutan. Dia rupanya yakin aku akan mencarinya.

**[JIKA `ms5b_salah_kosong` && !`xb1_pensil`]**
> XIANG BAI (Tongxin): "第五题，空着。" *(Dì-wǔ tí, kòng zhe. — "Soal kelima, kosong.")*

> AKU (Tongxin): "谢谢老师。晚安。" *(Xièxie lǎoshī. Wǎn'ān. — "Terima kasih, Laoshi. Selamat malam.")*

21.59. Aku memadamkan lampu dan tidur dengan jaket.

`flag: ms5b_selesai`

---

# EPILOG

*Empat bagian, diputar berurutan. Tiap NPC memutar satu varian menurut status arc-nya (`EndingRules.ArcStatus`).*

---

## EPILOG XIANG BAI — Jumat, 13 November

### XB · TUNTAS

*Ruang kerja Xiang Bai. 10.00. Bukan jam kerja.*

Pintunya terbuka. Aku menyapa, dia menunjuk kursi, dan cangkir kedua sudah berdiri di depannya, menghadap ke atas.

**[JIKA `xb1_zaima`]**
> Tadi pagi aku mengirim pesan lebih dulu, lengkap dengan nama dan jamnya. Balasannya datang dalam satu menit. Yang kukirim sesudah UTS dulu cuma 老师在吗？ dan butuh empat menit.

Aku bilang aku datang untuk pamit. Dia mengangguk, membuka buku catatannya, membaliknya ke arahku, dan pergi mencuci tekonya yang sudah bersih.

Halaman pensil itu.

**[JIKA `xb2_ada_nama`]**
> Nama-namanya masih hitam. Di bawahnya ada satu baris baru, abu-abu.
> > 不知道：回去以后，谁跟他吃饭。
> > *(Bù zhīdào: huíqù yǐhòu, shéi gēn tā chīfàn. — "Tidak tahu: sesudah pulang, siapa yang makan bersamanya.")*

**[JIKA `xb2_rindu`]**
> Karakter 想 itu masih di sana, goyah di goresan pertama. Di bawahnya ada satu baris baru, abu-abu.
> > 不知道：回去以后，想不想这里。
> > *(Bù zhīdào: huíqù yǐhòu, xiǎng bù xiǎng zhèlǐ. — "Tidak tahu: sesudah pulang, apakah dia akan rindu tempat ini.")*

**[JIKA `xb2_tetap_pensil`]**
> Ketiga barisnya masih pensil. Dia tidak menebalkannya dan tidak menghapusnya. Di bawahnya ada yang keempat.
> > 不知道：还来不来。
> > *(Bù zhīdào: hái lái bù lái. — "Tidak tahu: apakah dia akan datang lagi.")*

Aku mengeluarkan pensilku, yang sudah tinggal sepanjang jari kelingking, dan memegangnya di atas halaman itu cukup lama. Lalu kuletakkan sejajar dengan penanya, tanpa menulis apa-apa. Dia kembali membawa teko, melihat pensil itu, dan tidak menanyakan jawabannya.

**[JIKA `xb2_semua_benar`]**
> Dia menunjuk halaman di sebelahnya, yang bertinta.
> XIANG BAI: "都对吗？" *(Dōu duì ma? — "Semuanya benar?")*
> Kali ini aku tidak langsung mengangguk. Kubaca sekali lagi dari atas.

**[SELAIN ITU, JIKA `xb2_minta_hapus`]**
> Baris yang dulu kuminta tidak dikirim masih ada. Dia membalik ke halaman yang waktu itu dia perlihatkan kosong. Sekarang sudah ada dua baris di sana.

**[SELAIN ITU, JIKA `xb2_koreksi`]**
> Di halaman sebelahnya, 留校 masih berdiri di atas dua karakter yang dicoret.

Dia mengantarku sampai ke pintu. Pukul sepuluh lewat dua puluh. Belum ada orang yang makan apa pun pada jam itu.

XIANG BAI: "吃了吗？" *(Chī le ma? — "Sudah makan?")*

AKU: "吃了，老师。您呢？" *(Chī le, lǎoshī. Nín ne? — "Sudah, Laoshi. Anda sendiri?")*

XIANG BAI: "吃了。" *(Chī le. — "Sudah.")*

Dua-duanya bohong. Aku menuruni tangga dengan perasaan sudah kenyang.

### XB · SEBAGIAN

*Lorong dosen, lantai tiga. 12.40.*

Jam kerjanya. Ada dua mahasiswa di dalam, dan satu lagi mengantre di depanku, membaca ulang pesannya sendiri dengan bibir bergerak. *Nín hǎo, nín hǎo.* Aku ingin memberi tahu dia bahwa cangkir keduanya memang untuk tamu.

**[JIKA `xb1_pesan_lengkap`]**
> Pesanku sesudah UTS dulu juga dibuka dengan *nín hǎo*.

**[SELAIN ITU, JIKA `xb1_zaima`]**
> Pesanku sesudah UTS dulu tidak memakai *nín hǎo*. Tidak memakai nama juga.

Waktu giliranku tiba tinggal empat menit. Aku bilang aku pulang hari Senin.

XIANG BAI: "铅笔，还有吗？" *(Qiānbǐ, hái yǒu ma? — "Pensilnya masih ada?")*

Aku memperlihatkannya. Dia mengambilnya, mengukurnya dengan mata, dan mengembalikannya.

XIANG BAI: "用了。" *(Yòng le. — "Dipakai.")*

**[JIKA `ms4_tautan_diakui`]**
> Lalu, sambil merapikan tumpukan kertas yang sudah rapi: "那天早上，你先说的。" *(Nà tiān zǎoshang, nǐ xiān shuō de. — "Pagi itu, kamu yang bicara lebih dulu.")*

**[SELAIN ITU, JIKA `ms4_tautan_diam`]**
> Lalu, sambil merapikan tumpukan kertas yang sudah rapi: "那天早上，我等了一会儿。" *(Nà tiān zǎoshang, wǒ děng le yíhuìr. — "Pagi itu, saya sempat menunggu.")*

Di bukunya, yang terbuka di atas meja, ada namaku. Dari sini aku bisa melihat bahwa sebagian barisnya hitam dan sebagian abu-abu. Aku tidak bisa membaca yang mana. Pukul setengah dua. Dia berdiri, dan aku ikut berdiri.

### XB · TERLEWAT

*Lorong dosen, lantai tiga. 13.31.*

Aku terlambat satu menit. Pintunya sudah menutup.

Di anak tangga paling atas Wang Siyuan sedang meniup teh dari cangkir porselen putih yang jelas bukan miliknya.

WANG SIYUAN: "他对谁都倒茶。" *(Tā duì shéi dōu dào chá. — "Dia menuangkan teh untuk siapa saja.")* Dia melihat wajahku. "你没去过？" *(Nǐ méi qù guo? — "Kamu belum pernah ke sana?")*

Aku menghitung. Dua bulan, lima hari seminggu, satu jam sehari.

Aku mengetuk juga. Lama tidak ada apa-apa. Lalu, dari dalam:

XIANG BAI: "办公时间过了。" *(Bàngōng shíjiān guò le. — "Jam kerja sudah lewat.")*

AKU: "Saya cuma mau pamit, Laoshi."

Bunyi kursi. Pintu terbuka selebar satu wajah. Dia menatapku, mencari sesuatu di ingatannya, dan menemukannya di tempat yang paling rapi.

XIANG BAI: "Devano。作业，都按时。" *(Zuòyè, dōu ànshí. — "Tugas-tugasmu, semuanya tepat waktu.")*

**[JIKA GAGAL UAS]**
> Aku mengucapkan terima kasih. Dari semua yang dia tahu tentang aku sejak kemarin, dia memilih yang itu.

**[SELAIN ITU]**
> Aku mengucapkan terima kasih. Itu satu-satunya hal tentang diriku yang pernah kuperlihatkan kepadanya, dan dia mengingatnya dengan benar.

---

## EPILOG LI HAORAN — Jumat malam, 13 November

### LH · TUNTAS

*Kamar 503. 23.10.*

Ponselku bergetar sebelas kali sebelum aku sempat meraihnya.

> HAORAN (Tongxin): "DUDE"
> HAORAN (Tongxin): "WE FOUND HER"
> HAORAN (Tongxin): "404"

Lalu fotonya. Ruang server di gedung lab. Di atas rak paling bawah, di tempat angin panasnya keluar, ada seekor kucing hitam yang tidur dengan perut menghadap ke atas.

> AKU (Tongxin): "How long has she been there"
> HAORAN (Tongxin): "since OCTOBER probably. its the only warm room on campus. shes a GENIUS"
> HAORAN (Tongxin): "ok but we have a problem. she cant be 404 anymore"
> HAORAN (Tongxin): "so shes 302 now"

Titik tiga itu muncul, hilang, muncul. Dia sedang menungguku bertanya kenapa.

Kali ini aku tahu jawabannya. Aku mengetiknya, lalu menghapusnya.

> AKU (Tongxin): "Why 302?"
> HAORAN (Tongxin): "302 FOUND"
> HAORAN (Tongxin): "ive been waiting to tell somebody that for like NINE MINUTES"

Sesudah itu datang satu gambar lagi. Tabel empat kolom itu, digulir sampai ke bawah.

| Sentence | Source | Checked by | When |
|---|---|---|---|
| 今晚来不及 *(Jīnwǎn láibují — "Malam ini nggak keburu.")* | Devano | me | 23:21 |
| 明天再说 *(Míngtiān zàishuō — "Besok saja.")* | me | nobody | 22:05 |

**[JIKA `lh2_lugas`]**
> Satu baris lagi di tabel itu, di antara dua baris di atas: 不行，来不及 *(Bùxíng, láibují — "Nggak bisa, nggak keburu.")* · Source: Devano · Checked by: nobody yet · When: —

> HAORAN (Tongxin): "look at the source column"

Aku melihatnya.

**[JIKA `lh2_halus`]**
> HAORAN (Tongxin): "u were right about the different day. they just say ok. EVERYBODY SAYS OK"

**[SELAIN ITU, JIKA `lh2_jangan_jawab`]**
> HAORAN (Tongxin): "my phone was face down for an HOUR before this. on PURPOSE"

**[SELAIN ITU, JIKA `lh2_tidak_pertama`]**
> HAORAN (Tongxin): "the no is mine too btw. ur the only one who heard it live"

> HAORAN (Tongxin): "also u still have push access. 502 eats at 18:40. thats 17:40 for u. somebody has to remind me"

### LH · SEBAGIAN

*Kedai mi dekat gerbang timur. 19.40.*

Kami janjian pukul tujuh. Dia datang pukul delapan kurang dua puluh, berlari, dengan ransel di satu bahu dan laptop orang lain di bawah lengan.

HAORAN: "I'm so sorry. I'm so sorry. It was supposed to be five minutes."

AKU: "Whose is that?"

HAORAN: "I actually don't know." Dia melihat laptop itu seperti baru pertama kali bertemu. "He was in the hallway."

**[JIKA `mn53_payung_haoran`]**
> Waktu dia menaruh ranselnya, sebuah payung hitam besar ikut jatuh.
> HAORAN: "Is this yours?"
> AKU: "It's yours. I borrowed it."
> HAORAN: "Huh." Dia memandangi payung itu. "When?"

Kami makan. Ponselnya menyala enam kali di atas meja. Tiap kali menyala, tangannya bergerak setengah jalan. Pada yang keempat dia membaliknya, layar ke bawah, dan kelihatannya itu lebih berat daripada mengangkat laptopnya.

HAORAN: "Monday, right? I'll come see you off. What time?"

AKU: "Nine. You have the first-years at nine."

HAORAN: "I'll move them." Dia mengatakannya kepada mangkuknya. Kami berdua tahu berapa orang yang harus digeser, dan siapa yang tidak akan sanggup mengatakannya kepada mereka.

HAORAN: "I'll text you, though," katanya. Yang itu aku percaya.

### LH · TERLEWAT

*Tangga gedung IT. Sore.*

Dia naik, aku turun. Dua ransel, tiga gelas kopi di satu tangan, dan seseorang di belakangnya sedang menjelaskan sebuah masalah yang belum selesai.

HAORAN: "Hey, man! Good exam?"

**[JIKA GAGAL UAS]**
> AKU: "It's over, at least."

**[SELAIN ITU]**
> AKU: "Okay, I think."

HAORAN: "Nice, nice. See you Monday!"

Dia sudah setengah lantai di atasku ketika kalimat itu sampai. Aku membuka mulut. Orang di belakangnya masih bicara, dan Haoran mengangguk-angguk kepadanya dengan seluruh wajahnya.

AKU: "See you."

Senin pagi dia mungkin akan mencariku di baris ketiga. Mungkin juga tidak. Aku sadar bahwa aku tidak tahu yang mana.

---

## EPILOG YANG MEI — Sabtu, 14 November

### YM · TUNTAS

*Lobi Gedung Seni. 15.00.*

Kertas-kertasnya sudah diturunkan. Papannya belum. 《还没写完》, *belum selesai ditulis*, lalu namanya, lalu namaku, tanpa selotip.

**[JIKA `ym3_foto_ditunjukkan`]**
> Dia berdiri di seberang papan itu, bukan di sebelahku. Jarak itu sudah ada sejak pameran. Dia tidak pernah menyebutnya, dan aku tidak pernah pura-pura tidak melihatnya. Hari ini dia yang memutarinya.

**[JIKA `ym3_foto_izin`]**
> Aku memberinya cetakan foto itu, dengan dua tangan. Pitanya miring sedikit ke kiri. Dia membaliknya, menulis sesuatu di belakangnya, dan mengembalikannya kepadaku.
> YANG MEI: "Ini punyamu. Aku cuma memberi izin sekali lagi."
> Yang dia tulis hanya tanggal.

**[JIKA `ym3_tanpa_foto`]**
> YANG MEI: "Waktu itu kamu bilang mungkin lupa."
> AKU: "Pitamu miring. Ke kiri. Sedikit."
> Tangannya naik, lalu tidak jadi. Hari ini pitanya lurus.
> YANG MEI: "Ternyata tidak," katanya.

**[JIKA `ym3_foto_dibalik`]**
> Dia mengeluarkan selembar foto dari buku notnya. Aku, di depan papan ini, dengan tangan yang tidak tahu harus ditaruh di mana.
> AKU: "Kamu cetak."
> YANG MEI: "Seperti foto KTP." Dia memasukkannya kembali ke halaman yang sama. Halaman itu rupanya sudah punya bekas lipatan. "Boleh kusimpan?"
> AKU: "Kamu sudah nyimpan."
> YANG MEI: "Makanya kutanya sekarang."

**[JIKA `ym1_sketsa_tanya` atau `ym1_sketsa_biar`, dan bukan `ym3_foto_ditunjukkan`]**
> Dia mengeluarkan buku sketsanya.
>
> **[JIKA `ym1_sketsa_tanya`]**
> YANG MEI: "Satu halaman lagi saja."
>
> **[SELAIN ITU]**
> YANG MEI: "Boleh lihat. Kali ini kubilang duluan."
>
> **⤷** Dia membukanya dan memegangnya dengan dua tangan, menghadap ke arahku. Lobi ini, kertas-kertas yang tergantung, satu orang di dekat pilar. Pilarnya cuma dua garis. Tangan orang itu digambar sampai ke ruas-ruas jarinya. Lalu dia menutupnya dan mengapitnya di bawah lengan.

Dia menyodorkan satu sisi penyuara telinga. Yang satu lagi sudah dia pakai. Kabelnya pendek.

YANG MEI: "Aku sudah menemukan akhirnya. Tapi harus tanya kamu dulu."

Viola, sendirian. Frasa itu: naik, naik, turun. Dulu selalu berhenti di sana. Sekarang tidak. Satu nada lagi, rendah, dibiarkan sampai habis. Lalu bunyi ruangan. Lalu, jelas sekali, di atas kayu:

*Tok.*

Rekamannya selesai.

YANG MEI: "Itu bukan aku."

AKU: "...Itu di lorong. Waktu pameran."

YANG MEI: "Perekamnya masih jalan." Dia melihat ke papan, bukan ke aku. "Boleh kupakai?"

**[JIKA `ym3_suara_tolak`]**
> YANG MEI: "Ini bukan suaramu. Ini pintuku. Tapi tetap kutanya."

AKU: "Boleh."

Dia mengangguk. Tidak ada yang melepas penyuara telinganya. Tidak ada yang diputar juga. Di ujung kabel yang pendek itu kami mendengarkan lobi yang kosong, dan dari jarak ini aku bisa melihat bahwa judul di papan itu tidak dia ganti.

### YM · SEBAGIAN

*Pintu masuk perpustakaan. 15.00.*

Dia sedang keluar, aku sedang masuk. Kami berhenti di tempat yang membuat orang lain harus memutar.

YANG MEI: "Hari Senin?"

AKU: "Jam sembilan."

YANG MEI: "一路平安。" *(Yílù píng'ān. — "Selamat jalan.")* Dia mengucapkannya dengan nada yang tepat dan senyum yang lengkap, mulai dari sudut kiri. Senyum yang bagus. Aku sudah pernah melihatnya diberikan kepada fotografer, kepada dosen, dan kepada ketua panitia.

**[JIKA `ym2_done`]**
> Aku sudah membuka pintunya ketika terdengar dari belakang, pelan, buku jari di atas kusen.
> *Tok.*
> Aku menoleh. Dia sudah berjalan, dengan punggung lurus dan buku-buku di dada, dan kalau saja aku tidak tahu, aku akan mengira itu cuma bunyi gedung.
> Aku membalasnya. Satu kali. Langkahnya melambat setengah ketukan.

**[SELAIN ITU]**
> Aku mengucapkan terima kasih. Dia mengangguk dan merapikan pitanya, yang tidak miring.
> Dari arah Gedung Seni terdengar sebuah viola. Bukan dia, karena dia ada di depanku. Aku hendak bertanya apakah lagu yang waktu itu sudah selesai ditulis. Tapi seseorang memanggil namanya, dan dia menoleh dengan senyum yang sama.

### YM · TERLEWAT

*Papan pengumuman lantai satu. 15.00.*

年级第一：杨梅。 *(Niánjí dì-yī: Yáng Méi. — "Peringkat satu seangkatan: Yang Mei.")* Kertasnya masih baru. Dua orang di depanku sedang memotretnya.

Dia lewat di belakang mereka, dengan buku-buku di dada, dan salah satunya memanggil supaya dia berdiri di sebelah kertas itu. Dia berdiri di sebelah kertas itu. Klik. Dia mengucapkan terima kasih kepada orang yang memotretnya.

Kameraku ada di bahu. Matanya sampai ke tali kameranya, lalu ke wajahku, lalu berhenti di sana dengan sopan, menunggu.

Aku menggeleng dan menurunkannya ke belakang punggung.

Dia kelihatan heran sebentar. Lalu dia menunduk sedikit, lebih dalam dari yang perlu, dan berjalan lagi. Aku tidak pernah tahu apa yang dia kira kulakukan.

---

## EPILOG EDELWEISS — Minggu pagi, 15 November

### EA · TUNTAS

*Lobi asrama, lalu gerbang kampus. 09.30.*

Pesan itu masuk pukul 08.12. Bukan di grup.

> EDELWEISS (Tongxin): "Dev"
> EDELWEISS (Tongxin): "ada satu anak baru, visanya telat, nyampe jam 10. kopernya dua"
> EDELWEISS (Tongxin): "bantuin aku ya"

Aku membaca baris terakhirnya dua kali. Tidak ada *kalau sempat*. Tidak ada 🙏. Tidak ada *kalau sibuk gpp kok*.

> AKU (Tongxin): "Turun."

Namanya Raka. Roda kopernya masuk ke celah ubin di depan pilar kiri, tentu saja, satu-satunya celah dalam sepuluh meter persegi.

EDELWEISS: "RAKA?!"

Dia sudah berlari. Aku berjalan di belakangnya. Permennya keluar dari saku sebelum napasnya kembali.

EDELWEISS: "Nih. Buat penyambutan. Semua orang baru kukasih ini kok."

Lalu, tanpa menoleh dan tanpa keterangan apa pun, tangannya yang satu lagi menaruh sebutir di telapakku.

**[JIKA `d0_permen_tulus`]**
> EDELWEISS: "Udah makan belum? Kantin yang di sana buka sampai malam."
> Itu kepada Raka. Aku sudah pernah mendengarnya.

**[SELAIN ITU, JIKA `d0_permen_goda`]**
> Aku membuka mulut.
> EDELWEISS: "Pokoknya terima aja."

**[SELAIN ITU, JIKA `d0_permen_singkat`]**
> Yang pertama dulu kumasukkan ke saku jaket. Yang ini kubuka di situ juga.

AKU: "Sini, kopernya kubawa satu."

RAKA: "Eh, nggak usah, Kak. Makasih."

Edelweiss melihatku. Aku melihat Edelweiss. Kami mengambil koper itu masing-masing satu.

### Kaki tangga

EDELWEISS: "Aku cuma bisa antar sampai sini. Cewek nggak boleh naik."

Jadi aku yang naik, dengan dua koper dan Raka yang meminta maaf di setiap lantai. Kuncinya 305. Kartunya juga 305. Aku memeriksanya dua kali.

Waktu aku turun, dia masih di sana, duduk di anak tangga pertama dengan ponsel menghadap ke atas di sebelahnya.

AKU: "Kamu nungguin?"

EDELWEISS: "Nggak." Dia menggeser tote bag-nya supaya ada tempat. "Besok jam berapa?"

AKU: "Pesawatnya jam sembilan. Dari sini jam enam."

**[JIKA `ea3_pulang`]**
> EDELWEISS: "Kalau yang ini beneran pulang, ya."
> AKU: "Iya."
> Dia mengangguk beberapa kali, seperti orang yang mencocokkan sebuah kata dengan daftar.

**[JIKA `ea3_jemput`]**
> EDELWEISS: "Utang jemputku masih ada, lho."
> AKU: "Katanya jangan harap lunas."
> EDELWEISS: "Emang nggak. Ini cicilan."

**[JIKA `ea3_duduk`]**
> Aku duduk. Bukan di sebelahnya. Satu anak tangga di bawahnya, karena di situ tempatku. Dia menendang punggungku pelan dengan ujung sepatu, sekali, dan tidak menarik kakinya sesudah itu.

**[JIKA `ea3_impas`]**
> EDELWEISS: "Yang di tempat mi itu. Yang aku bilang impas." Dia memutar tutup kotak permennya. "Kucoret, ya."

EDELWEISS: "Besok aku anter."

AKU: "Nggak usah. Jam enam. Masih gelap."

Dia mengangkat satu jari.

EDELWEISS: "Satu."

**[JIKA BUKAN (`ea1_konkret` atau `ea1_ulang`)]**
> AKU: "Satu apa?"
> EDELWEISS: "Nolaknya. Di sini ada hitungannya. Yang ketiga baru boleh." Dia menunggu. "Lanjut."

AKU: "Beneran, nggak usah. Dingin."

**[JIKA `d6_maaf`]**
> EDELWEISS: "Bukan karena nggak butuh. Aku inget."

EDELWEISS: "Dua."

Jarinya dua sekarang, di antara kami, tidak turun-turun. Lampu sensor di atas tangga padam karena kami terlalu lama tidak bergerak.

Aku tidak mengatakan apa-apa lagi.

### EA · SEBAGIAN

*Gerbang kampus. 10.00.*

Aku sedang berjalan pulang dari minimarket waktu aku mendengarnya.

EDELWEISS: "RAKA?!"

Anak itu punya dua koper, dan satu rodanya sudah masuk ke celah ubin di depan pilar kiri. Permennya keluar sebelum napasnya kembali. Buat penyambutan. Semua orang baru kukasih ini kok.

Dia melihatku di belakang anak itu, dan melambai, dan berlari ke arahku dengan sisa tenaga yang sama.

EDELWEISS: "Dev! Besok, kan? Jam berapa? Udah pesan mobil? Paspor jangan taruh di koper!"

AKU: "Udah. Udah semua."

EDELWEISS: "Bagus!" Tangannya sudah masuk ke saku. "Nih. Buat di pesawat." Dia menaruh sebutir permen di telapakku. "Semua yang pulang kukasih ini kok."

AKU: "Butuh bantuan? Kopernya dua."

EDELWEISS: "不用不用! Aman!"

Senyumnya sampai lebih dulu daripada kalimatnya. Raka memanggilnya. Dia sudah berbalik.

**[JIKA `ea1_konkret` atau `ea1_ulang`]**
> Itu baru yang pertama. Aku tahu hitungannya. Aku mengambil koper yang paling dekat, dan dia menoleh, dan selama setengah detik senyumnya tidak tahu harus ke mana.

**[SELAIN ITU]**
> Aku berdiri di sana dengan permen di telapak tangan dan memperhatikan mereka sampai ke belokan. Satu koper masing-masing. Dia membawa yang lebih besar.

### EA · TERLEWAT

*Kamar 503. 10.00.*

Dari jendela lantai lima, gerbang kampus kelihatan seukuran kotak korek api.

Ada seseorang dengan dua koper di depan pilar kiri. Ada orang lain yang berlari ke arahnya, kuncir dua, satu tangan melambai terlalu semangat untuk ukuran pagi yang sepi. Dari sini aku tidak bisa mendengar apa-apa. Aku tidak perlu mendengarnya. *Nih. Buat penyambutan.*

Dia berjalan terlalu cepat. Lalu dia melirik ke belakang, dan langkahnya melambat, menyesuaikan langkah orang yang menyeret koper.

Aku tidak ingat pernah melihat bagian itu. Waktu itu aku yang di belakangnya, dan sedang melihat gedung.

---

# ENDING

## PEMBUKA BERSAMA — 来暖气了

*Kamar 503. Minggu, 15 November. 18.50.*

Kamarnya sudah hampir kembali seperti waktu kutemukan. Satu koper, satu tas kamera, satu kardus kecil di lantai.

**[JIKA GAGAL UAS]**
> Di atas koper ada map plastik berisi paspor, tiket, dan balasan dari kampusku yang kucetak hari Jumat. Satu kalimat. Nilai semester ini tidak diakui, dan mata kuliahnya harus kuulang.
>
> **[JIKA `uts_lulus`]**
> Di bawahnya ada kolom alasan. Aku belum mengisinya.

**[JIKA `mn48_keluarga`]**
> Ponselku bergetar. Di grup keluarga ada foto sepiring peyek di bawah tudung saji.
> IBU (Tongxin): "Kata Bapakmu jangan ada yang ambil sampai kamu pulang."

Mula-mula kukira ada orang mengetuk. *Tok.* Lalu dari bawah, dari jauh di dalam dinding: *tok, tok-tok*, naik satu lantai, lalu satu lantai lagi. Air. Pipa-pipa tua itu sedang diisi.

Seluruh gedung berhenti bicara.

Aku menaruh tangan di radiator. Dingin. Dingin. Lalu, di ujung kiri, tempat pipanya masuk, tidak.

Seseorang di lantai tiga berteriak sampai suaranya pecah.

> "来暖气了——！" *(Lái nuǎnqì le! — "Pemanasnya nyala!")*

Lalu semua orang. Pintu-pintu terbuka di setiap lantai. Aku mengangkat kardus kecil itu dan turun.

*(→ E1, E2, atau E3)*

---

## ENDING E1 — DÀI WÉNNUÒ

*Lobi Gedung C. 19.00.*

Kardus itu berisi semua yang kupinjam selama dua bulan. Aku sudah membuat daftarnya. Aku bermaksud membereskannya malam ini, satu per satu, supaya besok tidak ada yang tertinggal.

Tidak ada yang bilang mereka janjian.

**[JIKA DEKAT(104)]**
> Edelweiss duduk di meja panjang dengan jaket yang sudah terbuka, menikmati kemewahan jaket yang terbuka.
> AKU: "Ini. Adaptormu."
> EDELWEISS: "Simpan aja."
> AKU: "Di rumah nggak kepake. Colokannya beda."
> EDELWEISS: "Ya makanya. Bawa balik ke sini." Dia mendorong tanganku kembali ke kardus. "Juli. Aku ulang tahun tanggal dua belas. Jangan telat."

**[JIKA DEKAT(102)]**
> Haoran berdiri dengan punggung menempel di radiator lobi, mata terpejam, seperti sedang berdoa.
> AKU: "Your charger."
> HAORAN: "Keep it."
> AKU: "It's yours."
> HAORAN: "Yeah, so you gotta give it back." Dia membuka satu mata. "April. The first-years got a table this time. Third one from the door. I put your name on it already, so."

**[JIKA DEKAT(103)]**
> Yang Mei menerima payungnya, membukanya setengah, memeriksa rangkanya, lalu menutupnya lagi dan memberikannya kembali.
> YANG MEI: "Di Blitar hujan?"
> AKU: "Kalau Januari, tiap hari."
> YANG MEI: "Kalau begitu masih kamu pakai." Dia mengancingkan tali payung itu. "Kembalikan tanggal dua puluh dua Mei. Jam tujuh. Ada konser. Bagian terakhirnya butuh orang yang mengetuk."

**[JIKA DEKAT(101)]**
> Untuk yang terakhir aku harus mengirim pesan. *Laoshi, buku yang saya pinjam saya titipkan di bibi asrama.* Balasannya datang dalam dua menit.
> > XIANG BAI (Tongxin): "不用。下次还。" *(Búyòng. Xià cì huán. — "Tidak usah. Kembalikan lain kali.")*
> > XIANG BAI (Tongxin): "三月十五号，十二点半。" *(Sānyuè shíwǔ hào, shí'èr diǎn bàn. — "Tanggal 15 Maret, pukul 12.30.")*
> Jam kerjanya.

Bibi asrama memutar buku tebalnya ke arahku. Kolomnya empat: barang, nama, tanggal pinjam, tanggal kembali.

ĀYÍ: "什么时候还？" *(Shénme shíhou huán? — "Kapan kembalinya?")*

Aku menulis tanggal-tanggal itu. Semuanya. Penanya macet di yang terakhir dan aku menebalkannya.

ĀYÍ: "名字。" *(Míngzi. — "Nama.")*

**[JIKA `ms5b_ttd_nuo` atau `ms5b_ttd_dua`]**
> Aku menulisnya tanpa melihat contoh.

**[JIKA `ms5b_ttd_paspor` && PUNYA NAMA]**
> Aku mulai dari huruf D. Lalu penaku berhenti, dan aku mencoretnya, dan menulis yang satu lagi, dari goresan pertama.

**[JIKA BUKAN PUNYA NAMA]**
> Aku mulai dari huruf D, dan kolomnya sudah habis di huruf kesembilan.
> **[JIKA DEKAT(103)]**
> > YANG MEI: "Tunggu." Dia mengeluarkan selembar kertas yang dilipat dari buku notnya, sudah agak lusuh di lipatannya. "Ini sudah lama. Aku menunggu kamu butuh."
> **[SELAIN ITU, JIKA DEKAT(104)]**
> > EDELWEISS: "Eh, eh, bentar!" Dia mengaduk tote bag-nya dan mengeluarkan selembar kertas yang dilipat. "Titipan Mei. Dari September. Aku lupa terus, sumpah."
> **[SELAIN ITU, JIKA DEKAT(102)]**
> > HAORAN: "Oh! Oh, wait." Dia mengeluarkan selembar kertas yang dilipat dari kantong yang salah, lalu dari kantong yang benar. "This is from Mei. It's been in my laptop case since, like, September. I'm so sorry."
> Tiga karakter, ditulis dengan kuas. Tebal di awal goresan, menipis di ujungnya. Aku menyalinnya pelan-pelan, dan tidak ada yang menyuruhku cepat.
> `flag: ms5b_nama_titip`

> **戴文诺**

Bibi asrama mendorong kacamatanya naik.

ĀYÍ: "戴、文、诺。" Dia mengetuk karakter yang terakhir dengan ujung pena. "这个字，不能乱写。" *(Zhège zì, bù néng luàn xiě. — "Karakter yang ini nggak boleh ditulis sembarangan.")*

AKU: "我知道。" *(Wǒ zhīdào. — "Saya tahu.")*

Pukul sembilan aku naik lagi ke lantai lima. Tangganya hangat sampai ke pegangannya. Kardus itu kubawa kembali, dan isinya tidak berkurang satu pun.

> **DÀI WÉNNUÒ**
> 戴文诺

---

## ENDING E2 — TAMU YANG SOPAN

*Lobi Gedung C. 19.00.*

Kardus itu berisi semua yang kupinjam selama dua bulan. Aku sudah membuat daftarnya, dan bibi asrama juga punya daftarnya, dan kedua daftar itu cocok.

Selimut tambahan. Ember. Payung lobi. Kabel dari kamar 507. Bibi memeriksa tiap barang di bawah lampu, melipat yang bisa dilipat, dan menarik satu garis di bukunya. Satu barang, satu garis. Bunyi penanya menyenangkan.

**[JIKA `mn49_bantu`]**
> Waktu sampai di ember, garisnya tidak langsung ditarik. Bibi menunjuk lantai atas, lalu menunjukku, lalu tertawa sendiri.

Anak dari kamar 507 turun mengambil kabelnya.

ANAK 507: "哎呀，不急的！" *(Āiyā, bù jí de! — "Aduh, nggak buru-buru, kok!")*

AKU: "谢谢，用好了。" *(Xièxie, yòng hǎo le. — "Terima kasih, sudah selesai dipakai.")*

Aku menyerahkannya dengan dua tangan. Dia menerimanya dengan dua tangan. Kami berdua sedikit membungkuk, dan tidak ada yang salah dengan satu pun dari gerakan itu.

Bibi menarik garis terakhir. Lalu dia masuk ke ruangannya dan keluar membawa kantong plastik merah berisi apel, enam, yang besar-besar, sudah dilap.

ĀYÍ: "路上吃。" *(Lùshang chī. — "Buat di jalan.")*

AKU: "不用不用，阿姨——" *(Bú yòng bú yòng, āyí — "Nggak usah, Bi —")*

ĀYÍ: "拿着！" *(Ná zhe! — "Bawa!")*

Aku menolak satu kali lagi, karena memang begitu caranya, lalu menerimanya. Dia tertawa senang. Kepada anak 507 dia berkata, sambil menunjukku dengan dagu, bahwa anak ini sopan sekali.

**[JIKA `lb21_pangsit`]**
> Di bawah apelnya ada satu kotak plastik yang masih hangat.
> ĀYÍ: "韭菜鸡蛋。" *(Jiǔcài jīdàn. — "Kucai telur.")* Lalu, sebelum aku sempat bertanya: "没有猪油。" *(Méiyǒu zhūyóu. — "Tidak ada lemak babinya.")*

ĀYÍ: "下次再来啊！" *(Xià cì zài lái a! — "Lain kali datang lagi, ya!")*

ANAK 507: "一定要来！" *(Yídìng yào lái! — "Harus datang lagi!")*

AKU: "一定，一定。" *(Yídìng, yídìng. — "Pasti, pasti.")*

Kami bertiga tersenyum. Tidak ada yang menyebut bulan.

**[JIKA DEKAT(101), DEKAT(102), DEKAT(103), atau DEKAT(104)]**
> Di saku, ponselku bergetar. Satu nama yang kukenal, satu kalimat, tanda tanya di ujungnya. Aku sedang memegang apel dengan dua tangan. *Nanti kubalas*, pikirku, dan aku sungguh-sungguh waktu memikirkannya.

Di depan meja sudah ada orang lain yang menunggu dengan formulir. Aku menggeser badanku supaya dia bisa lewat.

Waktu aku sampai di kamar, radiatornya sudah panas. Kardusnya kosong. Aku membukanya di sepanjang lipatannya, meratakannya, dan menyandarkannya di dinding, supaya orang berikutnya bisa memakainya.

> **TAMU YANG SOPAN**
> 客人

---

## ENDING E3 — ORANG ASING

*Lobi Gedung C. 19.00.*

Kardus itu berisi barang-barangku sendiri, yang tidak muat di koper. Aku membawanya turun untuk ditinggalkan di rak barang bebas.

Lobi penuh. Orang-orang turun hanya untuk berdiri di dekat radiator besar di bawah jendela. Ada yang membawa mi gelas, ada yang membawa bantal. Seseorang memutar lagu.

**[JIKA RUMOR >= 2]**
> Waktu aku keluar dari tangga, percakapan yang paling dekat dengan pintu turun setengah nada. Tidak berhenti. Hanya turun, lalu naik lagi sesudah aku lewat. Aku sudah hafal ukuran setengah nada itu.

**[SELAIN ITU]**
> Waktu aku keluar dari tangga, orang yang berdiri di depanku bergeser supaya aku bisa lewat, tanpa menoleh, seperti orang bergeser untuk pintu.

Aku menaruh kardus itu di rak, dan mengantre di meja bibi asrama. Ada tiga orang di depanku.

**[JIKA `mn49_bantu`]**
> Waktu giliranku tiba, bibi asrama menyapaku lebih dulu, seperti setiap pagi sejak ember itu. Lalu dia membuka bukunya.

ĀYÍ: "名字？" *(Míngzi? — "Nama?")*

AKU: "Devano."

Dia mencarinya di buku tebal itu dengan ujung pena, dari atas ke bawah, lalu membalik halaman.

ĀYÍ: "几号房？" *(Jǐ hào fáng? — "Kamar berapa?")*

AKU: "五零三。" *(Wǔ líng sān. — "Lima-nol-tiga.")*

Dia menulis. Aku melihat angkanya dari atas, terbalik. 305.

**[JIKA `d0_reg_lugas`]**
> Di hari pertama kubilang 不对, dan dia menukar kuncinya tanpa melihat ke arahku lagi.

**[SELAIN ITU, JIKA `d0_reg_beri_muka`]**
> Di hari pertama kalimatku cuma sampai 不好意思. Sisanya kertas.

**[SELAIN ITU, JIKA `d0_reg_diam` atau `d0_reg_perantara`]**
> Di hari pertama ada yang membetulkannya untukku.

Di belakangku antreannya sudah sampai ke pintu.

AKU: "阿姨，不好意思，可能是我没说清楚。" *(Āyí, bù hǎo yìsi, kěnéng shì wǒ méi shuō qīngchu. — "Bi, maaf, mungkin saya yang kurang jelas.")* Aku memutar kartuku supaya menghadap ke dia. "是五零三。" *(Shì wǔ líng sān. — "Lima-nol-tiga.")*

Dia menyipitkan mata ke kartu itu, lalu ke bukunya.

ĀYÍ: "哎呀，我又写反了！" *(Āiyā, wǒ yòu xiě fǎn le! — "Aduh, kebalik lagi nulisnya!")* Dia tertawa, mencoretnya, dan membetulkannya, dan tidak ada seorang pun di antrean itu yang tahu bahwa ada yang salah.

Aku mengucapkannya dengan sempurna. Aku ingin memberi tahu seseorang.

ĀYÍ: "明天早上，钥匙放这儿。" *(Míngtiān zǎoshang, yàoshi fàng zhèr. — "Besok pagi, kuncinya taruh di sini.")*

AKU: "好。" *(Hǎo. — "Baik.")*

ĀYÍ: "下一个！" *(Xià yí ge! — "Berikutnya!")*

**[JIKA DEKAT(101), DEKAT(102), DEKAT(103), atau DEKAT(104)]**
> Di tangga lantai tiga ponselku menyala. Satu nama yang kukenal. *Kamu di mana? Kok nggak bilang?* Aku mengetik, menghapus, mengetik. Di bawah, lagunya berganti. Aku menaruh ponsel itu kembali ke saku dengan layar yang masih menyala.

Radiator di kamarku sudah panas waktu aku kembali. Aku duduk di lantai dan menyandarkan punggung di sana, masih dengan jaket.

Lewat pipanya, kalau aku diam, aku bisa mendengar seluruh gedung.

> **ORANG ASING**
> 陌生人

---

# LAMPIRAN

## LAMPIRAN A — DAFTAR FLAG

| Flag | Disetel di | Dibaca oleh |
|---|---|---|
| `ms5b_salah_cadangan` / `ms5b_salah_makan` / `ms5b_salah_kosong` | Adegan 1, Pilihan 1 A / B / C | Adegan 3 |
| `ms5b_nama_ditulis` / `ms5b_nama_dibiarkan` | Adegan 3, Pilihan 2 A / B | Adegan 3 |
| `ms5b_ttd_paspor` / `ms5b_ttd_nuo` / `ms5b_ttd_dua` | Adegan 3, kolom keenam atau Pilihan 3 A / B / C | Ending E1 |
| `ms5b_surat_dibaca` | Adegan 2, tombol surat (gagal UTS dan UAS) | Penanda |
| `ms5b_nama_titip` | Ending E1, bila BUKAN PUNYA NAMA | Penanda |
| `ms5b_selesai` | Akhir Adegan 3 | Rantai epilog; pengaman putar ulang saat muat simpanan |

**Dibaca dari event lain:** `ms5_siyuan_ditemani`, `ms5_bluff`, `ms5_tautan_terbuka`, `ms5_mianzi_bantah`,
`ms5_pulih_cepat`, `ms5_pulih_lambat`, `ms5_nama_kosong`, `ms5_nama_lisan`, `ms5_nama_slide`, `ms5_nama_belum`,
`ms5_nama_samar`, `ms5_janji_ditepati`, `ms5_janji_ingkar`, `ms3_bantu_ym`, `ms3_bantu_lh`, `ms3_bantu_ea`,
`ms4_tautan_diakui`, `ms4_tautan_diam`, `xb1_done`, `xb1_pensil`, `xb2_ada_nama`, `xb2_rindu`, `xb2_tetap_pensil`,
`ym2_done`, `ym3_foto_ditunjukkan`, `ym3_foto_izin`, `ym3_tanpa_foto`, `ym3_foto_dibalik`, `ym3_suara_tolak`,
`ea1_konkret`, `ea1_ulang`, `ea3_pulang`, `ea3_jemput`, `ea3_duduk`, `ea3_impas`, `d6_nama_*` (lima flag di daftar
PUNYA NAMA), `ym3_nama_baru`, `uas_passed`, `uts_lulus`, `uts_gagal`, serta GX dan RUMOR.

**Pilihan yang diingat lagi (usulan nomor 7, hanya varian teks):** `d0_permen_*` (tiga), `d0_reg_*` (empat), `d6_maaf`,
`lh2_lugas`, `lh2_halus`, `lh2_jangan_jawab`, `lh2_tidak_pertama`, `mn53_payung_haoran`, `ym1_sketsa_tanya`,
`ym1_sketsa_biar`, `xb1_pesan_lengkap`, `xb1_zaima`, `xb2_koreksi`, `xb2_minta_hapus`, `xb2_semua_benar`,
`lb21_pangsit`, `mn48_keluarga`, `mn49_bantu`.

**Eksklusif:** flag di dalam tiap pilihan. `ea3_impas` boleh muncul bersama salah satu dari `ea3_pulang`, `ea3_jemput`,
`ea3_duduk`.

---

## LAMPIRAN B — EFEK DAN PERHITUNGAN

**Tidak ada perubahan stat, Guanxi, rumor, atau janji di MS5B.** Ending dihitung satu kali, sebelum Adegan 1, dengan
`EndingRules.Select` yang sudah ada (Tabel 3.11). Naskah ini tidak mengubah rumusnya.

**Jaminan E1:** E1 butuh G ≥ 2 dari empat NPC, dan hanya Xiang Bai yang bukan teman sebaya. Jadi paling sedikit satu
teman sebaya selalu DEKAT. Karena itu lobi E1 tidak pernah kosong, dan kertas titipan selalu punya pembawa.

---

## LAMPIRAN C — CATATAN BUDAYA DAN FAKTA YANG PERLU DIVALIDASI

| Elemen | Klaim | Status |
|---|---|---|
| Pemanas sentral mulai 15 November | Lazim untuk banyak kota Tiongkok utara; tanggal ditetapkan tiap kota | Sudah ditulis di 1477 (node 16105); di sini hanya dipakai |
| "来暖气了" | Seruan sehari-hari saat pemanas menyala | Cek penutur asli |
| Bunyi pipa saat sistem diisi air | Umum pada radiator lama | Masuk akal secara teknis |
| 下次 sebagai formula sopan | "Lain kali" tanpa tanggal sering merupakan kesopanan. **Jangan ditulis di laporan sebagai aturan** | Tanyakan ke responden |
| Menolak lalu menerima oleh-oleh | Sama dengan "tiga kali" di EA1, yang juga belum divalidasi | Ikut status EA1 |
| 不知为不知 | Potongan kalimat *Analek* (知之为知之，不知为不知，是知也) | Teks klasik; sumbernya mudah dirujuk |
| 302 Found, 404 Not Found | Kode status HTTP; frasa "302 Found" berasal dari standar | Fakta |
| Ujian susulan bulan Maret | Awal semester genap | Asumsi dunia |
| Surat ke kampus asal, tombol 本人已阅读, semester tidak diakui | Prosedur mahasiswa pertukaran | Asumsi dunia. **Jangan ditulis di laporan sebagai fakta** |
| Kalimat Tongxin dan surat di Adegan 2 | Wajar diucapkan dosen | Cek penutur asli |

---

## LAMPIRAN D — KASUS UJI (BVA)

| No | Input | Hasil yang diharapkan |
|---|---|---|
| T1 | G = 2, J = 3, R = 1, belum meledak, lulus | E1 |
| T2 | G = 1, sisanya seperti T1 | E2 |
| T3 | J = 2, sisanya seperti T1 | E2 |
| T4 | R = 2, sisanya seperti T1 | E3 |
| T5 | G = 0, R = 0 | E3, varian lobi "bergeser untuk pintu", tanpa pesan di tangga |
| T6 | `rumor_exploded`, R = 0, G = 4, J = 10, lulus | E2 |
| T7 | Tidak lulus, sisanya seperti T1 | E2; Adegan 2 menampilkan 未通过 |
| T8 | E1 dengan DEKAT hanya 101 dan 102, BUKAN PUNYA NAMA | Kertas dibawa Haoran; `ms5b_nama_titip` |
| T9 | E1 dengan keempat NPC DEKAT | Empat barang, empat tanggal; urutan 104, 102, 103, 101 |
| T10 | `GX:103 = 49` vs `50` pada E1 | Baris Yang Mei tidak muncul vs muncul |
| T11 | Tiap NPC × tiap status arc (12 kombinasi) | Tepat satu varian epilog per NPC |
| T12 | XB TUNTAS dengan tiap flag `xb2_*` Pilihan 3 | Baris pensil yang sesuai |
| T13 | YM TUNTAS dengan `ym3_foto_ditunjukkan` | Hanya baris jarak; tidak ada baris foto; bagian "Tok" tetap ada |
| T14 | EA TUNTAS tanpa `ea1_konkret` dan `ea1_ulang` | Penjelasan "Satu apa?" muncul |
| T15 | EA TUNTAS dengan `ea3_jemput` dan `ea3_impas` | Kedua baris muncul, jemput lebih dulu |
| T16 | `ms3_n_bantu = 0` | Kolom kelima 无; tidak ada Pilihan 2 |
| T17 | `ms5_nama_belum` | Pilihan 2 muncul dengan pembuka "Setelah ini" |
| T18 | `ms5_nama_lisan` | Langsung ke daftar nama, tanpa Pilihan 2 |
| T19 | BUKAN PUNYA NAMA | Pilihan 3 tidak muncul; `ms5b_ttd_paspor` |
| T20 | Semua pilihan di MS5B | Stat, Guanxi, dan kode ending tidak berubah |
| T21 | Simpan sesudah Adegan 3, lalu muat | Ending yang sama; `ENDING_REACHED` tercatat satu kali |
| T22 | Judul ending | Baru tampil sesudah adegan ending, tidak di awal H60 |
| T23 | Empat kombinasi UTS × UAS, dan simpanan lama tanpa catatan UTS | Surat, percakapan, epilog Jumat, dan malam terakhir sesuai cabangnya; simpanan lama seperti semula |
| T24 | Gagal atau lulus UTS, simpan, muat, lalu gagal UAS | Catatan UTS ikut simpanan; adegan yang sesuai tayang; ending tetap E2 |
| T25 | Tiap catatan "pilihan yang diingat lagi", dengan dan tanpa catatannya | Barisnya muncul hanya bila ada catatannya; sisa adegan sama persis |

---

## LAMPIRAN E — KEPUTUSAN DIO

| # | Hal | Default |
|---|---|---|
| S1 | **Devano pulang Senin, 16 November.** Belum pernah tertulis di naskah mana pun berapa lama pertukarannya | Pulang. Bila kamu ingin dia tetap tinggal, yang berubah besar: kalimat tiket di Adegan 3, epilog, dan ketiga ending |
| S2 | **Hari 0, node 9023:** Edelweiss berkata "Sebulan doang kan di sini?", padahal permainan 60 hari | Ganti jadi "Dua bulan doang kan di sini?". README melarang agen mengubah Hari 0, jadi ini butuh izinmu |
| S3 | **Urutan putar.** Kode sekarang memutar ending dulu, lalu epilog | Balik: Adegan 1–3, epilog, baru ending |
| S4 | **Waktu.** Bible menaruh epilog di Malam H60 sesudah ujian; kode memutarnya di Pagi H60 | Tetap dipicu di Pagi, dan naskahnya mencakup seluruh hari itu. H60 tidak punya slot aktivitas, sama seperti sekarang, jadi angka Bab 4 tidak bergeser karena ini |
| S5 | **Lulus UAS dihitung di awal H58**, padahal keputusanmu 9 Des meminta sesudah UAS selesai | Pindahkan ke awal H60. Rumus sama; hanya harinya. Jalankan ulang ekspor tujuh profil sesudahnya |
| S6 | Judul ending | Memakai nama yang sudah ada di `tbl_endings`, ditambah satu baris hanzi |
| S7 | Romansa tersirat bila arc Yang Mei dan Edelweiss dua-duanya tuntas | Keduanya diputar apa adanya. Tidak ada yang dibandingkan, sesuai bible |
| S8 | Ulang tahun Edelweiss 12 Juli dipakai di E1 | Dari `tbl_npc_list` |
| S9 | **Empat tanggal di E1** (15 Maret, April, 22 Mei, 12 Juli) | Tidak diceritakan apakah Devano menepatinya. Usul: biarkan terbuka |
| S10 | Halaman penutup (usulan) | "Cerita ini disusun dari jawaban 32 mahasiswa Indonesia yang pernah kuliah di Tiongkok." Kuat untuk demo sidang; boleh dibuang |

---

## LAMPIRAN F — PERUBAHAN KODE YANG DIBUTUHKAN

| Tempat | Perubahan |
|---|---|
| `GameManager.MulaiHari` (H60 Pagi) | Memanggil alur MS5B, bukan langsung memutar ending |
| `RelationshipProgressionManager.EvaluateEndingAtDay60` | Pisahkan **menghitung** (di awal, tanpa tampilan) dan **memutar** (Adegan 1–3 → 4 epilog → ending → judul → menu utama) |
| Toast `[HARI 60 - TAMAT] {title}` | Sekarang muncul sebelum adegan apa pun dan membocorkan ending. Pindahkan ke sesudah adegan ending |
| `OnEndingReached` | Tidak ada pendengarnya di kode. Pakai untuk layar judul dan kembali ke menu; tanpa itu permainan berhenti di H60 tanpa jalan keluar |
| `FlagEndingFinal` | Jadikan pengaman supaya memuat simpanan H60 tidak menghitung dan mencatat ulang |
| `tbl_endings`, `tbl_epilogues` | Arahkan `start_node_id` ke node baru; hapus `[placeholder]` dari deskripsi. Node lama 8101–8402 dan 8701–8743 dibiarkan |
| Evaluator | `GX:id >= @kunci`, `KNOWN:`, `RUMOR`, dan `FLAG:` sudah ada. PUNYA NAMA cukup ditulis sebagai enam `FLAG:` dengan `\|\|` |
| Latar | `bg_dorm_lobby` dan `bg_dorm_room_night` sudah ada. Belum ada: gerbang kampus dan lobi Gedung Seni; pakai `bg_campus_walkway` sementara |

**Callback yang ditutup di sini:** kotak kosong dan pensil (XB1), halaman pensil (XB2), kucing 404 dan kolom *Source*
(LH2), 《还没写完》 dan ketukan (YM2, YM3), hitungan tiga dan utang jemput (EA1, EA3), "Setelah ini" dan "朋友不是名字"
(MS5A), Kamis malam (MS5A), kunci 503/305 dan celah ubin (Hari 0), pemanas 15 November (1477).
