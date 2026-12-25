# ST-XB2 — MENJELANG UAS (Arc Xiang Bai, beat 2, Hari 50–52)

**Konvensi naskah** sama dengan `st_xb1_jam_konsultasi.md`. Ucapan Devano kepada Xiang Bai ditulis dalam bahasa
Indonesia. Gerbang memakai nama kunci config.

**Jenis event:** story event arc, ukuran **M** (4 adegan + 1 adegan fallback), beat penutup arc Xiang Bai
(`story_bible_dan_tabel_gate.md` §4). **Bukan arc pertemanan dan tanpa romansa.**

**Fungsi cerita:** bible menulis "umpan balik jujur dari Xiang Bai soal sikap dan kemajuan Devano". Dia memberikannya
dengan caranya sendiri: bukan pujian, bukan nasihat, melainkan **data**. Sejak ST-MS1 dia selalu menulis sesuatu di
buku catatannya yang bersih, dan Devano tidak pernah bisa melihat isinya. Di sini dia memperlihatkannya.

**Yang dibuka:** baris pena adalah hal yang dia lihat. Baris pensil adalah hal yang tidak dia ketahui, dan ternyata dia
memikirkannya.

**Kenapa beat ini penting untuk proyek akhirmu:** isi buku catatannya disusun dari flag yang ditulis pemain selama
lima puluh hari. Ini adegan yang paling jelas memperlihatkan event berbasis kueri database kepada pemain dan penguji.

**Yang sengaja tidak dikonfirmasi:** pianonya (pintu 1495). Ada tiga isyarat dan tidak satu pun diucapkan.

**Tempat:** bangku taman rahasia Xiang Bai, yang disimpan untuk beat ini (`ev148x`, P5).

---

## METADATA EVENT

| Field | Nilai |
|---|---|
| ID | `ST-XB2` (alias numerik `1543`; fallback `1548`; lihat Lampiran E, S1) |
| Trigger | `BLOCK_START`, blok **Siang** pada **H50** (Senin). Cadangan: Siang **H51** dan **H52** |
| Prioritas / ulang | 60 / `ONCE` |
| Syarat (gate) | `(DAY >= 50 && DAY <= 52) && FLAG:xb1_done && GX:101 >= @xb2_min_gx && RUMOR < 2 && LN:101 < 40 && MH >= @withdrawn_mh_below && PRESENT:101` |
| NPC | Xiang Bai (101) |
| Lokasi | Halaman kecil di belakang Gedung Seni |
| Node | 18900–19099 (fallback di 19090) |
| Saat event selesai | `SET_FLAG:xb2_done=1; CONSUME_SLOT_ON_COMPLETE` |
| Blok | Satu blok. Tanpa efek aktivitas; hanya efek di Lampiran B |
| Aturan Burnout | `blocked_by_status = Burnout`; ditunda ke hari cadangan. Bila jendela habis, fallback |
| Bila XB1 terlewat | XB2 tidak terpicu dan tidak ada fallback |

**Kenapa bukan H53:** H53 hari badai, sekaligus tenggat rencana ST-MS4 ("Kamis malam, saya lihat").

---

## ADEGAN 1 — BUKAN JAM KERJA

*Di belakang Gedung Seni. Siang, menjelang sore. Dingin, tanpa angin.*

Jembatan penghubung ke perpustakaan ditutup untuk dicat, jadi aku memutar lewat belakang. Di antara tembok Gedung Seni dan gudang tua ada celah selebar satu orang. Aku mengira itu jalan buntu. Di Gedung Seni memang banyak jalan buntu.

Ujungnya sebuah halaman kecil. Satu pohon ginkgo, seluruhnya kuning. Daunnya sudah separuh turun dan menutup tanah begitu rapat sampai kelihatan seperti lantai yang dicat. Di bawahnya ada satu bangku kayu.

Xiang Bai duduk di sana dengan mantel panjang, termos di sebelahnya, buku catatan di pangkuan, dan mata tertutup.

Kukira dia tertidur. Lalu aku melihat tangan kanannya di atas lutut. Jari-jarinya bergerak. Kelingking, tengah, telunjuk, jeda di tempat yang aneh, lalu kembali.

Lima belas langkah dari sini, kelas-kelas masih berjalan. Di sini hanya ada bunyi daun yang jatuh ke daun lain.

### ▸ PILIHAN 1 — Lantai Kuning

**A. [Mundur, sepelan mungkin]**
> Satu langkah. Daunnya terlalu kering untuk dirahasiakan.
> XIANG BAI: "你的脚步，我认得。" *(Nǐ de jiǎobù, wǒ rènde. — "Langkahmu, saya kenal.")*
> Matanya masih tertutup.
> `flag: xb2_mundur`
> `efek: Guanxi(101) +1`

**B. [Berhenti tiga langkah dari bangku. "老师好。" pelan]**
> Jarinya berhenti. Matanya terbuka tanpa tergesa, seperti orang yang sudah lebih dulu tahu siapa yang akan ada di sana.
> `flag: xb2_sapa_pelan`
> `efek: Guanxi(101) +1`

**C. [Duduk di sebelahnya]**
> Bangkunya pendek. Aku sudah setengah duduk ketika dia membuka mata, memindahkan termosnya ke sisi lain, dan memandangi tempat termos itu tadi berada.
> Aku berdiri lagi.
> `flag: xb2_duduk_dulu`
> `efek: Guanxi(101) −1`

### ⤷ GABUNG

AKU: "Maaf, Laoshi. Saya tidak tahu ada orang di sini."

XIANG BAI: "现在不是办公时间。" *(Xiànzài bú shì bàngōng shíjiān. — "Sekarang bukan jam kerja.")*

AKU: "Ya, Laoshi. Saya pergi."

XIANG BAI: "所以，坐。" *(Suǒyǐ, zuò. — "Karena itu, duduk.")*

**[JIKA `dr_xb2_dengar`]**
> XIANG BAI: "上次你走的时候，也没有声音。" *(Shàng cì nǐ zǒu de shíhou, yě méiyǒu shēngyīn. — "Waktu itu, kamu pergi juga tanpa suara.")*
> Dia tidak mengatakan waktu yang mana. Aku tidak bertanya.

**[JIKA `dr_xb2_sapa`]**
> XIANG BAI: "上次，你敲了门。" *(Shàng cì, nǐ qiāo le mén. — "Waktu itu, kamu mengetuk pintu.")*
> Dia tidak mengatakan pintu yang mana. Tangan kanannya sudah masuk ke saku mantel.

---

## ADEGAN 2 — BUKU YANG BERSIH

*Bangku di bawah ginkgo.*

Dia menuang teh ke tutup termos dan memberikannya kepadaku. Dia sendiri minum dari termosnya. Aku berusaha tidak kelihatan memperhatikan itu.

**[JIKA `ms4_konsultasi`]**
> XIANG BAI: "那一条路，对了吗？" *(Nà yì tiáo lù, duì le ma? — "Jalur yang satu itu, sudah benar?")*
> AKU: "Hampir, Laoshi. Tinggal satu sumber."
> XIANG BAI: "嗯。" *(Ǹg. — "Hm.")*

**[JIKA `ms4_tawaran_ditolak`]**
> XIANG BAI: "你自己剪的。剪了什么？" *(Nǐ zìjǐ jiǎn de. Jiǎn le shénme? — "Kamu memotongnya sendiri. Apa yang kamu potong?")*
> AKU: "Dasbornya, Laoshi. Terlambat dua hari dari seharusnya."
> XIANG BAI: "两天，不贵。" *(Liǎng tiān, bú guì. — "Dua hari, tidak mahal.")*

Dia mengetuk sampul buku catatannya dengan satu jari.

XIANG BAI: "交换生的评语，这周要交。" *(Jiāohuànshēng de píngyǔ, zhè zhōu yào jiāo. — "Catatan penilaian mahasiswa pertukaran harus dikumpulkan minggu ini.")* "寄给你的学校。" *(Jì gěi nǐ de xuéxiào. — "Untuk dikirim ke kampusmu.")*

Tehku mendadak terasa lebih panas.

**[JIKA `uts_gagal`]**
> XIANG BAI: "不是那封信。" *(Bú shì nà fēng xìn. — "Bukan surat yang itu.")*

XIANG BAI: "没有数据的评语，是意见。" *(Méiyǒu shùjù de píngyǔ, shì yìjiàn. — "Penilaian tanpa data hanyalah opini.")*

Dia membuka buku itu, menggulir halamannya dengan ibu jari, berhenti, dan memutarnya ke arahku.

XIANG BAI: "你先看。有写错的，说。" *(Nǐ xiān kàn. Yǒu xiě cuò de, shuō. — "Kamu lihat dulu. Kalau ada yang salah tulis, katakan.")*

Halamannya bersih, seperti yang selalu kulihat dari sisi yang salah. Tulisannya kecil dan tegak. Di atasnya ada namaku, dengan huruf Latin. Di bawahnya, tinta hitam, satu baris untuk satu kejadian.

> **[JIKA `residence_late`]** 第一周。居留许可，逾期。陪他去了。 *(Minggu pertama. Izin tinggal, lewat tenggat. Saya temani ke sana.)*
>
> **[JIKA `ms1_tanya_publik`]** 第二周。当众举手提问。答案在简报里。但他举手了。 *(Minggu kedua. Angkat tangan di depan kelas. Jawabannya sudah ada di brief. Tapi dia angkat tangan.)*
> **[JIKA `ms1_tanya_privat`]** 第二周。读完简报才来。问简报里没有的。 *(Minggu kedua. Datang sesudah membaca brief. Menanyakan yang tidak ada di brief.)*
>
> **[JIKA `ms2_mianzi_terima`]** 第三周。当众说"我会更换"。换了。 *(Minggu ketiga. Di depan kelas berkata "akan saya ganti". Diganti.)*
> **[JIKA `ms2_mianzi_janji`]** 第三周。当众给了日期。 *(Minggu ketiga. Di depan kelas, menyebut tanggal.)*
> **[JIKA `ms2_mianzi_bantah`]** 第三周。当众反驳。他是对的，出处没带。 *(Minggu ketiga. Membantah di depan kelas. Dia benar, tapi sumbernya tidak dibawa.)*
>
> 第四周。国庆放假。回国。 *(Minggu keempat. Libur Hari Nasional. Pulang ke negaranya.)*
>
> **[JIKA `xb1_pura_paham`]** 第五周。说懂了。没懂。自己又说了。 *(Minggu kelima. Bilang mengerti. Tidak mengerti. Lalu mengatakannya sendiri.)*
> **[JIKA `xb1_tanya_langkah`]** 第五周。说得出哪一步不懂。 *(Minggu kelima. Bisa mengatakan langkah mana yang tidak dimengerti.)*
> **[JIKA `xb1_dari_awal`]** 第五周。说全都不懂。其实懂一半。 *(Minggu kelima. Bilang tidak mengerti semuanya. Sebenarnya mengerti separuh.)*
>
> **[JIKA `ms3_tandai_abu`]** 第六周。数据坏了。灰点是自己标的。 *(Minggu keenam. Datanya rusak. Titik abu-abunya dia tandai sendiri.)*
> **[JIKA `ms3_samarkan` && `ms4_tautan_diakui`]** 第六周。藏了。第七周，自己说了。 *(Minggu keenam. Disembunyikan. Minggu ketujuh, dia mengatakannya sendiri.)*
> **[JIKA `ms3_samarkan` && !`ms4_tautan_diakui`]** 第六周。藏了。 *(Minggu keenam. Disembunyikan.)*

**[JIKA LP < @lp_tier2]**
> Di sebelah tiap barisnya ada terjemahan bahasa Inggris, lebih kecil lagi, dengan tinta yang lebih baru. Dia menambahkannya belakangan. Dia sudah berniat memperlihatkan ini.

Tidak ada kata *rajin*. Tidak ada kata *sopan*. Tidak ada satu pun kata yang bisa kubantah.

**[JIKA `ms3_samarkan` && !`ms4_tautan_diakui`]**
> Baris terakhir itu hanya dua karakter. Aku membacanya lebih lama daripada yang lain.

Aku sampai di bawah, dan naik lagi, dan berhenti di minggu keempat.

### ▸ PILIHAN 2 — Minggu Keempat

**A. ["Laoshi, yang ini salah. Saya tidak pulang."]**
> Aku mengatakannya sepelan mungkin, seperti menunjuk noda di kerah seseorang.
> Dia mencondongkan badan dan membaca barisnya sendiri. Lalu dia mengeluarkan pena, mencoret dua karakter terakhir dengan satu garis lurus, dan menulis di atasnya: 留校。 *(Liú xiào. — "Tinggal di kampus.")*
> XIANG BAI: "谢谢。" *(Xièxie. — "Terima kasih.")*
> Aku tidak pernah tahu apakah itu kesalahan sungguhan.
> `flag: xb2_koreksi`
> `efek: Guanxi(101) +2`

**B. [Tunjuk baris yang paling memalukan. "Bolehkah yang ini tidak dikirim, Laoshi?"]**
> Dia melihat baris itu, lalu melihatku.
> XIANG BAI: "发生过的，不能删。" *(Fāshēng guo de, bù néng shān. — "Yang sudah terjadi tidak bisa dihapus.")* Dia membalik ke halaman kosong berikutnya dan memperlihatkannya. "可以往下写。" *(Kěyǐ wǎng xià xiě. — "Bisa ditulis lanjutannya.")*
> Lalu ujung penanya kembali ke atas, ke minggu keempat.
> XIANG BAI: "这一行，你没有说。你回国了吗？" *(Zhè yì háng, nǐ méiyǒu shuō. Nǐ huíguó le ma? — "Baris ini tidak kamu sebut. Kamu pulang?")*
> AKU: "...Tidak, Laoshi."
> Dia mencoretnya sendiri.
> `flag: xb2_minta_hapus`
> `efek: MH +3`

**C. ["Semuanya benar, Laoshi."]**
> XIANG BAI: "国庆，你回国了？" *(Guóqìng, nǐ huíguó le? — "Hari Nasional, kamu pulang ke negaramu?")*
> AKU: "...Tidak, Laoshi. Saya di asrama."
> XIANG BAI: "那为什么说都对？" *(Nà wèishénme shuō dōu duì? — "Lalu kenapa bilang semuanya benar?")*
> Karena itu buku Laoshi. Karena Laoshi yang menulisnya. Aku mendengar kedua alasan itu di kepalaku, dan dua-duanya terdengar seperti leherku sendiri, mengangguk.
> Dia mencoret dua karakter dengan satu garis lurus.
> `flag: xb2_semua_benar`
> `efek: Guanxi(101) −1`

### ⤷ GABUNG

---

## ADEGAN 3 — PENSIL

*Bangku di bawah ginkgo.*

Aku hendak mengembalikan buku itu ketika angin membalik halamannya.

Di halaman sebelah juga ada namaku. Tulisannya sama kecil dan sama tegak. Hanya warnanya yang lain.

Pensil.

> 不知道：晚上几点睡。 *(Tidak tahu: jam berapa dia tidur.)*
> 不知道：想不想家。没问过。 *(Tidak tahu: apakah dia rindu rumah. Belum pernah kutanyakan.)*
> 不知道：有没有人跟他一起吃饭。 *(Tidak tahu: apakah ada yang makan bersamanya.)*

Baris yang terakhir ditulis lebih dulu daripada yang lain. Pensilnya sudah agak pudar. Aku ingat hari itu. Aku ingat bertanya soal makan, dan dia menulis satu baris pendek yang tidak bisa kubaca dari seberang meja.

Xiang Bai melihat halaman yang terbuka itu. Dia tidak menutupnya. Dia juga tidak menjelaskan. Untuk pertama kalinya sejak aku mengenalnya, dia seperti orang yang datanya belum lengkap dan sadar bahwa ada yang melihat.

Pensilku ada di tas. Pensil dari lacinya.

### ▸ PILIHAN 3 — Tiga Baris

**A. [Tulis di sebelah baris ketiga: "有。" lalu nama-namanya]**
> *(Yǒu. — "Ada.")*
>
> **[JIKA `ea1_done`]** Edelweiss.
> **[JIKA `ym1_done`]** 杨梅.
> **[JIKA `lh1_done`]** 李浩然.
> **[JIKA tidak satu pun]** > Aku berhenti sesudah 有, dan memikirkannya, dan dengan jujur menambahkan di belakangnya: *kadang-kadang.*
>
> Dia membaca tiap barisnya.
> XIANG BAI: "写了名字。" *(Xiě le míngzi. — "Namanya ditulis.")*
> Dia mengambil penanya dan menebalkan semuanya, satu per satu, dari abu-abu menjadi hitam.
> `flag: xb2_ada_nama`
> `efek: Guanxi(101) +2`

**B. [Tulis di sebelah baris kedua: "想。"]**
> *(Xiǎng. — "Rindu.")*
>
> Satu karakter. Aku harus menulisnya dua kali karena yang pertama goyah.
> Dia tidak langsung bicara. Selembar daun jatuh ke halaman itu, dan dia membiarkannya di sana cukup lama.
> Lalu dia memutar tutup termos dan mengisi lagi cangkirku, sampai penuh, sampai hampir tumpah.
> XIANG BAI: "茶，还有。" *(Chá, hái yǒu. — "Tehnya masih ada.")*
> `flag: xb2_rindu`
> `efek: Guanxi(101) +2`

**C. ["Boleh saya biarkan tetap pensil, Laoshi?"]**
> Dia menimbangnya.
> XIANG BAI: "可以。" *(Kěyǐ. — "Boleh.")*
> Dia menutup buku itu pelan-pelan, dan tangannya tinggal di atas sampulnya.
> XIANG BAI: "不是每一行，都要有来源。" *(Bú shì měi yì háng, dōu yào yǒu láiyuán. — "Tidak semua baris harus punya sumber.")*
> Aku tidak yakin dia pernah mengucapkan kalimat itu sebelumnya. Dia sendiri kelihatannya sedang memeriksanya.
> `flag: xb2_tetap_pensil`
> `efek: Guanxi(101) +2`

### ⤷ GABUNG

---

## ADEGAN 4 — SUDAH MAKAN?

*Bangku di bawah ginkgo.*

Dia mengeluarkan selembar formulir yang terlipat di sampul belakang. Kotak penilaiannya besar, cukup untuk satu paragraf. Dia menulis satu kalimat di tengahnya, dengan pena, tanpa berhenti, dan memutarnya supaya aku bisa membaca.

**[JIKA `ms3_tandai_abu`]**
> > 他知道自己不知道什么。
> > *(Tā zhīdào zìjǐ bù zhīdào shénme. — "Dia tahu apa yang tidak dia ketahui.")*

**[JIKA `ms3_samarkan` && `ms4_tautan_diakui`]**
> > 做错了，他会回来说。
> > *(Zuò cuò le, tā huì huílái shuō. — "Kalau berbuat salah, dia kembali dan mengatakannya.")*

**[JIKA `ms3_samarkan` && !`ms4_tautan_diakui`]**
> > 能力够。诚实，还在学。
> > *(Nénglì gòu. Chéngshí, hái zài xué. — "Kemampuannya cukup. Kejujurannya masih belajar.")*

**[SELAIN ITU]**
> > 他会问。
> > *(Tā huì wèn. — "Dia bertanya.")*

Sisa kotaknya kosong. Dia tidak kelihatan merasa perlu mengisinya.

AKU: "Terima kasih, Laoshi."

XIANG BAI: "不用谢。是数据。" *(Búyòng xiè. Shì shùjù. — "Tidak perlu berterima kasih. Itu data.")*

Dari sebuah jendela di lantai dua Gedung Seni, sebuah terompet meniup satu nada yang salah, keras sekali. Bahunya naik. Aku melihat ke arah pohon. Ketika aku melihat ke arahnya lagi, kepalanya sudah sedikit miring ke jendela itu, dan bahunya sudah turun.

XIANG BAI: "高了半个音。" *(Gāo le bàn ge yīn. — "Ketinggian setengah nada.")*

Dia mengatakannya kepada daun-daun itu. Lalu dia ingat bahwa ada aku.

AKU: "Saya tidak dengar apa-apa, Laoshi."

XIANG BAI: "嗯。" *(Ǹg. — "Hm.")*

Aku berdiri, menunduk, dan mengembalikan tutup termosnya dengan dua tangan. Di celah antara dua tembok aku menoleh sekali. Dia sudah menutup mata lagi. Dari sini aku tidak bisa melihat tangannya.

### Tangga perpustakaan

Pukul lima lewat sepuluh. Belum pukul sepuluh malam. Aku menulisnya, menghapusnya, dan menulisnya lagi.

> AKU (Tongxin): "向老师您好，我是 Devano。您吃饭了吗？" *(Xiàng lǎoshī nín hǎo, wǒ shì Devano. Nín chīfàn le ma? — "Selamat sore, Laoshi Xiang. Saya Devano. Laoshi sudah makan?")*

Dua menit. Tiga. Cukup lama untuk menyesal.

> XIANG BAI (Tongxin): "还没。" *(Hái méi. — "Belum.")*

Lalu, sesudah jeda yang kira-kira sepanjang orang menutup buku:

> XIANG BAI (Tongxin): "现在去。" *(Xiànzài qù. — "Sekarang saya pergi.")*

`flag: xb2_done`

---

## FALLBACK — `fb_ST-XB2` (jika H50–52 lewat tanpa memenuhi syarat)

*Perpustakaan. Jumat, H54. Satu paragraf.*

Notifikasi dari Zhixuetong masuk di antara dua pengumuman ujian: *Catatan penilaian mahasiswa pertukaran telah dikirim ke universitas asal.* Ada tautannya, dan aku membukanya. Kotaknya besar, cukup untuk satu paragraf. Isinya dua karakter. 合格。 *(Hégé. — "Memenuhi syarat.")* Tidak ada yang salah dengan dua karakter itu. Aku menggulir ke bawah untuk memastikan tidak ada lanjutannya, dan di bawahnya hanya ada tanggal, ditulis dengan pena.

**[JIKA `uts_gagal`]**
> Surat yang satu lagi tidak disebut di sana.

`flag: xb2_missed` *(tanpa `xb2_done`)*
`efek: tidak ada`

---

## LAMPIRAN A — DAFTAR FLAG

| Flag | Disetel di | Dibaca oleh |
|---|---|---|
| `xb2_done` | Akhir event | Status arc `tuntas` (`EndingRules`, sudah ada di kode). ST-MS5A tidak membacanya |
| `xb2_missed` | Fallback | Status arc `sebagian` |
| `xb2_mundur` / `xb2_sapa_pelan` / `xb2_duduk_dulu` | Pilihan 1 A / B / C | Epilog (opsional) |
| `xb2_koreksi` / `xb2_minta_hapus` / `xb2_semua_benar` | Pilihan 2 A / B / C | Epilog (opsional) |
| `xb2_ada_nama` / `xb2_rindu` / `xb2_tetap_pensil` | Pilihan 3 A / B / C | Epilog Xiang Bai (tiga varian penutup) |

**Dibaca dari event lain (hanya varian teks):** `residence_late`; `ms1_tanya_publik`, `ms1_tanya_privat`;
`ms2_mianzi_terima`, `ms2_mianzi_janji`, `ms2_mianzi_bantah`; `xb1_pura_paham`, `xb1_tanya_langkah`, `xb1_dari_awal`;
`ms3_tandai_abu`, `ms3_samarkan`; `ms4_tautan_diakui`, `ms4_konsultasi`, `ms4_tawaran_ditolak`; `dr_xb2_dengar`,
`dr_xb2_sapa`; `ea1_done`, `ym1_done`, `lh1_done`; LP (`@lp_tier2`). `uts_gagal` (hasil UTS) menambah satu baris
tentang surat ke kampus asal, juga di fallback.

**Aturan tampilan buku:** setiap kelompok minggu menampilkan paling banyak satu baris. Kelompok tanpa flag dilewati
tanpa baris pengganti. Baris minggu keempat **selalu** tampil, karena Pilihan 2 bergantung padanya.

---

## LAMPIRAN B — EFEK

| Titik | Δ Guanxi(Xiang Bai) |
|---|---|
| Pilihan 1 A / B / C | +1 / +1 / −1 |
| Pilihan 2 A / B / C | +2 / 0 / −1. B juga MH +3 |
| Pilihan 3 A / B / C | +2 / +2 / +2 |

**Rentang total:** 0 s.d. +5. Tanpa stat lain di luar tabel, tanpa `tbl_promises`. Kunci config baru: `xb2_min_gx` = 35 (tabel gate
bible §4).

**Kenapa Pilihan 3 tidak punya jawaban salah:** itu pertanyaan tentang diri pemain, bukan ujian.

---

## LAMPIRAN C — CATATAN BUDAYA DAN FAKTA YANG PERLU DIVALIDASI

| Elemen | Klaim | Status |
|---|---|---|
| 评语 (*píngyǔ*) | Catatan penilaian tertulis dosen tentang mahasiswa | Istilahnya umum; pengiriman ke kampus asal adalah asumsi dunia |
| Dosen memperlihatkan catatannya lebih dulu kepada mahasiswa | Tidak lazim, dan sengaja ditulis sebagai tidak lazim | Jangan disajikan sebagai kebiasaan |
| Mengoreksi dosen secara pribadi dan pelan diterima baik | Sejalan dengan Q11 "bahas secara privat"; respondennya mahasiswa Indonesia | Konfirmasi ke responden |
| 您吃饭了吗 dari mahasiswa kepada dosen lewat pesan | Hangat, sedikit kurang formal | Cek penutur asli |
| Ginkgo menguning awal November | Wajar untuk kota pesisir utara | Cek cepat bila mau dipakai di laporan |
| 合格 | "Memenuhi syarat"; lulus, tanpa kehangatan | Umum |

---

## LAMPIRAN D — KASUS UJI (BVA)

| No | Input | Hasil yang diharapkan |
|---|---|---|
| T1 | `GX:101 = 34` vs `35` pada H50 Siang | Tidak terpicu vs terpicu |
| T2 | `RUMOR = 1` vs `2` | Terpicu vs tidak |
| T3 | `LN:101 = 39` vs `40` | Terpicu vs tidak |
| T4 | `MH = 14` vs `15` | Tidak terpicu vs terpicu |
| T5 | H49 sampai H53 Siang | Hanya H50–H52 |
| T6 | `xb1_done` tidak ada | XB2 dan fallback-nya tidak terpicu |
| T7 | XB2 vs 1481 (H51 Siang, prioritas 48) | XB2 menang bila terpicu di H51 |
| T8 | Tiap kelompok minggu dengan tiap flag-nya | Tepat satu baris per kelompok; kelompok tanpa flag dilewati |
| T9 | Pemain dengan semua flag kosong kecuali `xb1_done` | Minimal baris minggu keempat dan kelima tampil; alur utuh |
| T10 | `ms3_samarkan` dengan dan tanpa `ms4_tautan_diakui` | Baris minggu keenam dan kalimat formulir sesuai |
| T11 | Tidak ada `ms3_tandai_abu` maupun `ms3_samarkan` | Kalimat formulir "他会问。" |
| T12 | Pilihan 3 A dengan 0, 1, 2, 3 flag teman | Jumlah nama sesuai; "kadang-kadang" hanya pada 0 |
| T13 | `LP = @lp_tier2 − 1` vs `@lp_tier2` | Baris terjemahan Inggris muncul vs tidak |
| T14 | Semua kombinasi pilihan (27) | Total di antara 0 dan +5 |
| T15 | Jendela habis | Fallback H54 (Siang atau Malam); `xb2_missed` |

---

## LAMPIRAN E — KEPUTUSAN DIO

| # | Hal | Default |
|---|---|---|
| S1 | ID dan node | Alias `1543`, fallback `1548`; node 18900–19099 |
| S2 | Gate 35 vs 50–60 | Naskah memakai 35 (bible). Kalibrasi bersama beat lain |
| S3 | **Event karakter lama "Harmoni Jazz di Taman Rahasia"** (`tbl_character_events` 1, node 7101) | Di sana Xiang Bai mengakui pianonya, mengajak Devano mendengarkan, dan berkata menjadi mentornya adalah kehormatan. Itu membatalkan pintu 1495 dan beat ini. Usul: nonaktifkan. Lihat Lampiran F |
| S4 | Kesalahan di minggu keempat | Tidak pernah dijelaskan apakah itu ujian atau salah tulis. Usul: biarkan |
| S5 | Buku sebagai tampilan | Cukup node teks biasa, satu baris per node. Kalau ada waktu, satu panel bergaya halaman buku akan sangat membantu saat demo |
| S6 | Penyebutan minggu | Memakai "minggu ke-", bukan tanggal, supaya tetap benar walau event terpicu di hari cadangan |
| S7 | Lembar karakter | Sama dengan XB1 S6: belum dicocokkan dengan file aslinya |

---

## LAMPIRAN F — CALLBACK DAN TAMBAL

| Sasaran | Flag | Isi |
|---|---|---|
| ST-MS5B, epilog Xiang Bai | `xb2_ada_nama` / `xb2_rindu` / `xb2_tetap_pensil` | Halaman pensil itu, sekali lagi, dengan satu baris yang berubah |
| **`tbl_character_events` 1–5** | — | Lima milestone lama ini masih aktif di runtime (`StartCasualInteraction` → `TryStartPendingMilestoneEvent`), terbuka lewat `req_affection_state`, dan memberi Guanxi +15 sampai +25. Nadanya bertentangan dengan arc baru: 1 (piano Xiang Bai), 2–3 (Haoran, termasuk "engine visual"), 4 (memakai node 7301 yang sama dengan event 1003), 5 (Edelweiss membuka rahasia dan bersandar di bahu). Usul: nonaktifkan kelimanya begitu keempat arc diseed |
