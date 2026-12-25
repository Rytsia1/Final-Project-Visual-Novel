# ST-MS4 — PEMERIKSAAN II (Main Story, Hari 45–47)

**Konvensi naskah** sama dengan `day4_dua_wajah_v2.md`, `st_ms1_penugasan.md`, `st_ms2_presentasi_proposal.md`, dan `st_ms3_krisis_tengah.md`. Narasi orang pertama, lampau, oleh Devano. Dialog `NAMA:`; Mandarin ditulis *(pinyin — terjemahan)*; bahasa Inggris Devano–Haoran tidak diterjemahkan. Gerbang dan angka memakai nama kunci config. Efek sosial memakai mekanisme janji yang sudah ada (`SET_PROMISE_DEADLINE`, +5 / −10). Angka baru hanya **dua kunci config** (Lampiran B).

**Jenis event:** main story, ukuran **M** (3 adegan, satu event, satu hari), wajib dilalui, tanpa gate Guanxi dan tanpa aturan rumor/loneliness (`story_bible_dan_tabel_gate.md` §3, §6). Prioritas 88, sama dengan MS1–MS3.

**Fungsi cerita:** MS3 adalah bencana; MS4 adalah jam dinding. Tidak ada yang rusak hari ini. Seseorang hanya bertanya *kapan*. Tiga hal ditanam dan dipanen.
1. **Tanggal.** "Rencana tanpa tanggal hanyalah harapan." Biaya peluang UAS lawan proyek tidak dijelaskan sebagai ceramah; ia muncul sebagai satu bilangan: berapa sore atau malam yang harus diambil dari hal lain. Pemain memilih sendiri dengan angka di depan mata.
2. **Tawaran yang tulus.** Seluruh kota ini mengajar pemain bahwa "nggak usah" adalah hitungan pertama (EA1–EA2, MS3 Pilihan 6b). Xiang Bai adalah satu-satunya orang yang menawarkan sekali dan tidak mengulang. Pemain yang terlatih menolak pada kali pertama akan kehilangan tawaran itu; teksnya adil, karena ia mengatakannya dengan jelas.
3. **Pelajaran yang menjadi kebiasaan.** Apa yang ditinggalkan para penolong di MS3 (cadangan dua tempat dari Yang Mei, catatan perubahan dari Haoran) kembali sebagai jawaban Devano atas pertanyaan proses. Bantuan yang dulu hanya menyelamatkan satu malam sekarang terlihat sebagai cara kerja.

**Motif visual:** jawaban AI bertanda, kelanjutan graf MS2–MS3. Kalimat dengan garis bawah gelap punya sumber; garis bawah abu-abu putus-putus belum punya. Di MS4 motif itu berpindah dari graf ke kalimat. Jangan dijelaskan sebagai metafora.

**Dasar data survei:** Q6 (UAS 69% sebagai puncak tekanan; MS4 jatuh sembilan hari sebelum UAS), Q10 (etika ke Laoshi: 您, kerapian, kebisingan), Q11 (menolak halus + janji pengganti 41%; dasar Pilihan 5C), Q5 (22% tetap meriset di akhir pekan; dasar bobot "akhir pekan, pagi juga dihitung").

**Romansa:** tidak ada. Pesan Haoran dan Xiang Bai tidak diberi lapisan itu.

---

## METADATA EVENT

| Field | Nilai |
|---|---|
| ID (usulan) | `ST-MS4`, alias numerik `1503` (blok main story `1500–1509`) |
| Trigger | `BLOCK_START`, blok **Pagi**, **hari pertama di H45–H47 yang memenuhi syarat**. Nominal **H45 (Rabu)**. H46 dan H47 hanya cadangan bila Pagi H45 diambil event berprioritas di atas 88 (mis. event rumor `1`, prioritas 90) |
| Prioritas / ulang | 88 / `ONCE` |
| Syarat | `FLAG:ms3_selesai` (dijamin MS3). Tanpa gate lain |
| NPC | Xiang Bai (101). Li Haoran (102) hanya sebagai pesan, bila `FLAG:lh2_done`. Wang Siyuan sebagai figuran (dari MS2) |
| Lokasi | Ruang kuliah teori (singkat); lorong lantai tiga; ruang kerja Xiang Bai |
| Node | 17100–17199 (100 node dicadangkan; naskah ini memakai kira-kira 80). MS5 dimulai dari 17200 |
| Kelas Pagi | AK-01 tetap berjalan normal setelah event; tidak ada efek stat tambahan dari event ini |
| `on_start_action` | — |
| Aksi baru | Node sebelum Pilihan 5: `MS4_HITUNG` · Pilihan 5: `MS4_RENCANA:<penuh\|inti\|tunda>` (Lampiran B). Pilihan 1–4 hanya menyetel flag |
| Saat selesai | `SET_FLAG ms4_selesai = 1`; HUD kartu tugas diperbarui (Lampiran B.6) |
| Efek angka dalam event | Tidak ada. Satu janji ke 101 hanya bila pemain memilih rencana Lengkap atau Inti (Lampiran B.5) |
| Fallback | Tidak ada. MS4 wajib dan tidak membaca rumor |
| Aturan Burnout | Burnout menghapus slot aktivitas, bukan event cerita. Event tetap terjadi; Devano hadir dengan baris keadaan (Adegan 1) |

**Kenapa Rabu H45:** H45 Pagi bebas dari minor event (1476 jatuh di H46 Pagi, 1480 di H47 Siang). H45 Siang dipakai Open House (event 7), jadi MS4 hanya boleh memakai Pagi. H44 adalah hari badai (1472, Malam); itu memberi MS4 satu detail yang tidak perlu dijelaskan (lihat Adegan 1). Jarak ke UAS (H54) sembilan hari: cukup untuk satu rencana yang bisa dikerjakan, cukup sempit untuk membuat setiap sore terasa berharga. Jendela cadangan H46–H47 memakai Pagi yang sama; bila H46 dipakai, minor event 1476 (prioritas 50) tertunda dan hilang (jendela satu hari). Itu efek samping yang diterima (Lampiran E, S2).

**Yang dibaca saat event berjalan (dibekukan di Adegan 1):** `ms3_hasil_pulih` / `_sebagian` / `_goyah`; `ms3_samarkan`; `ms3_tandai_abu`; `ms2_hasil_buruk`; `ms3_bantu_ym`, `ms3_bantu_lh`; `ms3_nama_*`; `lh2_done`; `xb1_done`; `CE` (varian pintu); `LP` (satu baris di Adegan 1); status aktif (baris keadaan). `ea1_done` **tidak** dibaca: Edelweiss tidak muncul di MS4 (Lampiran E, E8).

**Tentang `lh2_done`:** ST-LH2 punya jendela H43–46 dan bisa terjadi setelah MS4 (mis. Malam H45 atau H46). MS4 membaca flag itu **sekali, saat mulai**. Bila LH2 belum selesai, pesan Haoran tidak muncul dan tidak ada baris yang menyebut ketidakhadirannya. Lihat Lampiran E, S1.

---

## ADEGAN 1 — DAFTAR TUNGGU

*Ruang kuliah teori, lalu lorong lantai tiga, lalu ruang kerja Xiang Bai. Rabu, 07.55. Cerah. Dingin yang bersih, sisa badai semalam.*

Papan tulis hanya berisi satu baris: 练习题，四十分钟。 *(Liànxí tí, sìshí fēnzhōng. — "Soal latihan, empat puluh menit.")*

Xiang Bai tidak mengajar pagi itu. Soalnya sudah ada di Zhixuetong, dan dia berdiri di samping pintu dengan secarik daftar nama dan sebatang pena. Setiap kali pintu menutup di belakang seseorang, dia mengetuk satu nama berikutnya dengan ujung pena. Satu orang bangkit, membawa laptop, keluar. Tidak ada yang bicara. Kami mengerjakan soal yang tidak kami baca.

**[JIKA STATUS aktif apa pun (Brain Fog, Homesick, Burnout)]**
> Aku datang dengan tubuh yang terasa setengah jam lebih lambat dari dirinya sendiri. Laptopku sudah terbuka. Itu satu-satunya yang kupegang dengan yakin.

Wang Siyuan masuk kembali dari lorong dan duduk. Dia menatap layarnya lama tanpa mengetik. Ketika melewati bangkuku, dia bicara nyaris tanpa menggerakkan bibir.

WANG SIYUAN: "他一直在问日期。" *(Tā yìzhí zài wèn rìqī. — "Dia terus menanyakan tanggal.")*

Pena Xiang Bai mengetuk sebuah nama di daftar. Namaku. Aku yang ketiga.

Lorong lantai tiga lebih sepi dari biasanya. Satu panel plafon dekat tangga berbintik air, dan lantai di bawahnya baru dipel; baunya kapur dan karbol. Di tangga, sebuah spanduk merah untuk Open House siang nanti dipasang miring. Kampus sedang bersiap menerima orang yang belum tahu apa-apa tentangnya.

Di pintu ujung lorong, selembar kertas ditempel dengan selotip biru:

> 进度检查（二）· 周三至周五 · 每人十五分钟 · 请带电脑 · 手机静音
> *(Jìndù jiǎnchá (èr) · Zhōusān zhì Zhōuwǔ · Měi rén shíwǔ fēnzhōng · Qǐng dài diànnǎo · Shǒujī jìngyīn — "Pemeriksaan Kemajuan II · Rabu sampai Jumat · Lima belas menit per orang · Bawa laptop · Ponsel dalam mode senyap.")*

**[JIKA FLAG:lh2_done]**
> Ponselku bergetar sekali di saku, tepat sebelum aku mengetuk.
> HAORAN (Tongxin): "Dude. Second check today, right? My lab-night notes are still on my laptop. Want a copy before exam week? No pressure. Door's open either way."

### ▸ PILIHAN 1 — Catatan Haoran *(hanya `lh2_done`)*

**A. Menerima.**
> AKU (Tongxin): "Yes please. Thank you, Haoran."
> HAORAN (Tongxin): "On its way. Go. Don't be late for the man."
> `flag: ms4_haoran_catatan`

**B. Belum perlu.**
> AKU (Tongxin): "Not yet, but thank you. I'll tell you if I need them."
> HAORAN (Tongxin): "Cool. Door's open."
> `flag: ms4_haoran_tunda`

### ⤷ GABUNG

**[JIKA LP ≥ @lp_tier1]**
> Aku membaca kertas itu sampai selesai, lalu menyalakan mode senyap.

**[SELAIN ITU]**
> Aku hanya mengenali 静音, dan itu cukup. Aku menyalakan mode senyap.

Aku mengetuk satu kali.

XIANG BAI: "进。" *(Jìn. — "Masuk.")*

**[JIKA CE ≥ @gate_d4_ce_high]**
> Aku menutup pintu dengan dua tangan, pelan, sampai gagangnya kembali ke tempatnya tanpa bunyi. Ada penahan karet kecil yang terpasang di engselnya. Aku baru memperhatikan itu sekarang.

**[SELAIN ITU]**
> Pintunya menutup dengan klik yang lebih keras dari niatku. Bahu Xiang Bai naik setengah senti, lalu turun lagi. Dia tidak menoleh. Aku mengerti, dengan agak terlambat, untuk apa penahan karet di engsel itu.

Tirai di ruangannya setengah tertutup, padahal pagi ini cerah. Cangkir porselen putih di sudut meja, tehnya sudah dingin, belum disentuh. Dia melepas kacamatanya, melapnya, memasangnya kembali, dan baru kemudian menatapku. Dia tidak menyebut semalam. Aku juga tidak.

**[JIKA STATUS aktif apa pun]**
> Dia melihatku sekilas, lebih lama dari yang biasa dia lakukan, lalu kembali ke layar. Dia tidak mengatakan apa-apa tentang itu.

XIANG BAI: "坐。" *(Zuò. — "Duduk.")*

Aku menyapanya dengan 您 sebelum duduk. Dia mengangguk sekali, seperti mencatat sesuatu yang sudah dia ketahui.

XIANG BAI: "第二次检查。" *(Dì-èr cì jiǎnchá. — "Pemeriksaan kedua.")*

**[JIKA FLAG:ms3_samarkan]**
> Dia tidak menanyakan apa pun. Dia membuka Zhixuetong, lalu tampilan graf, dan mengklik sebuah titik. Tautannya terbuka. Dia menutupnya dan mengklik titik kedua. Terbuka.
> Titik ketiga terbuka ke sebuah laporan tahunan, empat puluh halaman. Dia tidak menggulirnya dan tidak menutupnya. Dia membiarkan halaman itu di layar dan menunggu.
> Aku mengenal titik itu. Aku yang menautkannya.

### ▸ PILIHAN 2 — Tautan yang Terbuka *(hanya `ms3_samarkan`)*

**A. Bicara lebih dulu.**
> AKU: "Laoshi, tautan itu bukan sumbernya. Saya menautkannya ke laporan tahunan supaya titiknya tampak bersumber. Saya mau menandainya abu-abu sekarang. Dan yang lain yang saya buat dengan cara yang sama."
> Dia tidak menjawab dulu. Dia menggeser tetikus ke arahku, dua jari, dan menunggu.
> Aku menandai titik itu. Lalu aku membuka daftar titik yang kutautkan dengan cara yang sama dan menandainya satu per satu. Dia menonton tanpa bicara sampai yang terakhir.
> XIANG BAI: "现在说，比被我找到好。" *(Xiànzài shuō, bǐ bèi wǒ zhǎodào hǎo. — "Mengatakannya sekarang lebih baik daripada ketahuan olehku.")*
> Tidak ada hukuman, dan tidak ada pujian. Dia hanya menutup satu halaman.
> `flag: ms4_tautan_diakui`

**B. Diam, dan berharap itu satu-satunya.**
> Aku menatap layar. Dia menatapku tiga detik, lalu membuka titik berikutnya. Laporan tahunan yang sama. Titik berikutnya. Laporan tahunan yang sama.
> Pada titik keenam dia berhenti. Bukan karena sudah cukup. Karena dia sudah tahu polanya.
> XIANG BAI: "全部，重新核对。" *(Quánbù, chóngxīn héduì. — "Semuanya, periksa ulang.")*
> Dia mengatakannya kepada layar, bukan kepadaku.
> `flag: ms4_tautan_diam`

### ⤷ GABUNG

**[JIKA FLAG:ms3_tandai_abu]**
> Dia membuka daftar titik abu-abu yang sudah tersimpan di Zhixuetong, dan membacanya dari baris pertama, tanpa melewatkan satu baris pun.

**[JIKA FLAG:ms3_samarkan]**
> Dia membuka tampilan graf dan menggulirnya pelan, dari kiri ke kanan.

Dari sisi yang salah, aku masih bisa melihat apa yang dia lihat.

**[JIKA FLAG:ms3_hasil_pulih]**
> Hampir semuanya gelap. Di sudut kanan bawah, sekelompok kecil abu-abu.
> XIANG BAI: "上周一我说，周一前补齐灰点。今天周三。" *(Shàng zhōuyī wǒ shuō, zhōuyī qián bǔqí huī diǎn. Jīntiān zhōusān. — "Senin lalu saya bilang: lengkapi titik abu-abu sebelum Senin. Hari ini Rabu.")*
> Dia menyebut hari, bukan sekadar "nanti". Dia memang menghitungnya.

**[JIKA FLAG:ms3_hasil_sebagian]**
> Lebih dari separuhnya gelap. Abu-abu menumpuk di dua tempat.
> XIANG BAI: "第二稿，我说，下次检查前补齐。今天就是下次检查。" *(Dì-èr gǎo, wǒ shuō, xià cì jiǎnchá qián bǔqí. Jīntiān jiù shì xià cì jiǎnchá. — "Draf kedua, saya bilang, lengkapi sebelum pemeriksaan berikutnya. Hari ini pemeriksaan berikutnya itu.")*

**[JIKA FLAG:ms3_hasil_goyah]**
> Sekitar separuhnya gelap. Abu-abu merata, dan di satu sudut ada beberapa titik yang tidak punya warna sama sekali.
> XIANG BAI: "第二稿，我说，下次检查前重新提交。今天就是下次检查。" *(Dì-èr gǎo, wǒ shuō, xià cì jiǎnchá qián chóngxīn tíjiāo. Jīntiān jiù shì xià cì jiǎnchá. — "Draf kedua, saya bilang, kumpulkan ulang sebelum pemeriksaan berikutnya. Hari ini pemeriksaan berikutnya itu.")*

Dia tidak menaikkan nada. Dia tidak perlu. Dia meletakkan pena sejajar dengan tepi buku catatannya.

XIANG BAI: "进度，你自己说。" *(Jìndù, nǐ zìjǐ shuō. — "Kemajuan. Katakan sendiri.")*

### ▸ PILIHAN 3 — Penilaian Sendiri

*Ketiganya tersedia di semua jalur. Benar atau tidaknya A ditentukan oleh `ms3_hasil_pulih`, bukan oleh kata-katanya (Lampiran B.3).*

**A. "Sesuai jadwal, Laoshi."**
> Aku mengatakannya dengan nada yang kupilih supaya terdengar tenang. Kalimatnya keluar lebih rapi dari yang kurasakan.
> XIANG BAI: "依据？" *(Yījù? — "Dasarnya?")*
> Dia tidak menunggu jawabanku. Dia memutar layarnya setengah ke arahku, dan menunggu aku menoleh.
>
> **[JIKA FLAG:ms3_hasil_pulih]**
> > Gelap hampir di semua tempat. Abu-abu kecil di sudut. Dia melihat layar, lalu aku, lalu layar.
> > XIANG BAI: "嗯。" *(Ǹg. — "Hm.")*
> > Satu suku kata. Dia menulis sesuatu di buku catatannya, dan dari cara pena itu bergerak, aku tahu itu bukan tanda tanya.
> > `flag: ms4_klaim_lancar`, `ms4_klaim_terbukti`
>
> **[SELAIN ITU]**
> > Abu-abu menumpuk di dua tempat, dan di satu sudut ada titik tanpa warna. Dia tidak berkata aku salah. Dia hanya membiarkan layar itu menjawab, dan menunggu cukup lama sampai aku mendengar detik jam di dinding.
> > `flag: ms4_klaim_lancar`, `ms4_klaim_berlebih`

**B. "Belum sesuai, Laoshi. Masih ada yang tertinggal."**
> Aku mengatakannya tanpa membela diri, dan tanpa menghias.
>
> **[JIKA FLAG:ms3_hasil_pulih]**
> > XIANG BAI: "没有那么差。" *(Méiyǒu nàme chà. — "Tidak seburuk itu.")*
> > Dia memiringkan layar ke arahku, seperti mengembalikan sesuatu yang kuberikan terlalu rendah. "谦虚可以。不准确，不行。" *(Qiānxū kěyǐ. Bù zhǔnquè, bù xíng. — "Rendah hati boleh. Tidak akurat, tidak boleh.")*
>
> **[SELAIN ITU]**
> > XIANG BAI: "好。说清楚了。" *(Hǎo. Shuō qīngchu le. — "Baik. Sudah dikatakan dengan jelas.")*
> > Dia menulis satu baris di buku catatannya. Aku tidak melihat apa isinya.
>
> `flag: ms4_klaim_tertinggal`

**C. "Saya tunjukkan datanya dulu, Laoshi."**
> Aku membuka catatan kerjaku di laptop dan menggesernya ke tengah meja. Dia mencondongkan badan sedikit, cukup untuk membaca, tidak lebih.
> XIANG BAI: "好。" *(Hǎo. — "Baik.")*
> Dia membacanya tanpa menyela. Aku baru sadar bahwa aku menahan napas sejak kalimat pertama, dan baru melepaskannya ketika dia menggulir ke bawah.
> `flag: ms4_klaim_data`


### ⤷ GABUNG

Dia memutar layar kembali ke posisinya.

---

## ADEGAN 2 — SATU PERTANYAAN

*Ruang kerja Xiang Bai. Rabu, 08.07.*

XIANG BAI: "问一个问题。" *(Wèn yí ge wèntí. — "Satu pertanyaan.")*

Dia tidak menyuruhku mengetik. Dia menarik laptopnya ke tengah meja dan mengetik sendiri ke kolom tanya sistemku, dengan dua jari yang tidak ragu sedikit pun.

> 合同到期前三十天，哪类客户最容易流失？为什么？
> *(Hétong dàoqī qián sānshí tiān, nǎ lèi kèhù zuì róngyì liúshī? Wèishénme? — "Dalam tiga puluh hari sebelum kontrak berakhir, jenis pelanggan mana yang paling mudah berhenti? Kenapa?")*

Jawaban muncul kalimat demi kalimat. Setiap kalimat berakhir dengan angka kecil dalam kurung siku. Aturan antarmukanya sederhana, dan kutulis sendiri: garis bawah gelap berarti kalimat itu punya sumber; garis bawah abu-abu putus-putus berarti sistem belum menemukannya.

Ini pertama kalinya aku melihat sistemku dibaca oleh seseorang yang tidak menulisnya.

**[JIKA FLAG:ms3_hasil_pulih]**
> Customers on <u>month-to-month plans are the most likely to leave in the 30 days before contract end [1]</u>. <u>Their usage usually falls for two months before they go [2]</u>. <u>Billing complaints often come first [3]</u>. ~~Discounts alone rarely bring them back [4].~~
> *(tiga kalimat bergaris bawah gelap; kalimat keempat, abu-abu putus-putus)*

**[JIKA FLAG:ms3_hasil_sebagian]**
> Customers on <u>month-to-month plans are the most likely to leave in the 30 days before contract end [1]</u>. ~~Their usage usually falls for two months before they go [2].~~ <u>Billing complaints often come first [3]</u>. ~~Discounts alone rarely bring them back [4].~~
> *(kalimat 1 dan 3 gelap; kalimat 2 dan 4 abu-abu putus-putus)*

**[JIKA FLAG:ms3_hasil_goyah]**
> Customers on <u>month-to-month plans are the most likely to leave in the 30 days before contract end [1]</u>. ~~Their usage usually falls for two months before they go [2].~~ ~~Billing complaints often come first [3].~~ Discounts alone rarely bring them back.
> *(kalimat 1 gelap; kalimat 2 dan 3 abu-abu putus-putus; kalimat 4 tanpa angka dan tanpa garis bawah sama sekali)*

Dia tidak membaca jawabannya keras-keras. Dia mengklik angka [1]. Sebuah halaman terbuka dari folder `bukti/`, halaman dua belas dari sebuah laporan, dengan satu kalimat diwarnai kuning. Dia membandingkan kalimat kuning itu dengan kalimat di jawaban, bukan dengan cepat, tapi sampai selesai.

XIANG BAI: "这一句，有来源。" *(Zhè yí jù, yǒu láiyuán. — "Kalimat ini, ada sumbernya.")*

**[JIKA FLAG:ms3_hasil_pulih]**
> Dia mengklik [2], lalu [3]. Keduanya terbuka. Kemudian dia menggeser kursor ke kalimat terakhir, ke garis bawah yang putus-putus, dan mengklik angka [4]. Tidak ada halaman yang terbuka. Hanya satu baris kecil: *belum ada sumber*.
> XIANG BAI: "这一句。你为什么留着？" *(Zhè yí jù. Nǐ wèishénme liú zhe? — "Kalimat ini. Kenapa kamu biarkan?")*
> AKU: "Karena menurut saya kalimat itu benar, Laoshi, tapi saya belum menemukan sumbernya. Karena itu sistem saya menandainya abu-abu, supaya tidak ada yang mengira kalimat itu sudah bersumber."
> Dia membaca baris kecil itu sekali lagi.
> XIANG BAI: "灰色，是系统在说它不知道。多数人，不会说。" *(Huīsè, shì xìtǒng zài shuō tā bù zhīdào. Duōshù rén, bú huì shuō. — "Abu-abu adalah sistem yang mengatakan bahwa ia tidak tahu. Kebanyakan orang tidak mau mengatakannya.")*

**[JIKA FLAG:ms3_hasil_sebagian]**
> Dia mengklik [3]. Terbuka. Lalu dia menggeser kursor ke kalimat kedua dan kalimat keempat, dua garis bawah putus-putus, dan membiarkannya di sana tanpa mengklik apa pun.
> XIANG BAI: "两句，灰色。几时补？" *(Liǎng jù, huīsè. Jǐ shí bǔ? — "Dua kalimat, abu-abu. Kapan dilengkapi?")*
> Aku membuka mulut, dan sadar bahwa aku belum punya tanggal. Aku punya niat, dan itu bukan hal yang sama.
> XIANG BAI: "等一下，说日期。" *(Děng yíxià, shuō rìqī. — "Sebentar lagi, sebut tanggalnya.")*

**[JIKA FLAG:ms3_hasil_goyah]**
> Dia mengklik [2], lalu [3]. Keduanya hanya menampilkan baris kecil: *belum ada sumber*. Lalu dia menggeser kursor ke kalimat keempat, yang tidak punya angka, tidak punya garis bawah, tidak punya apa pun, dan berhenti di sana.
> XIANG BAI: "这一句，没有标记。连灰色都没有。" *(Zhè yí jù, méiyǒu biāojì. Lián huīsè dōu méiyǒu. — "Kalimat ini tidak ada penandanya. Abu-abu pun tidak.")*
> Dia tidak menaikkan nada.
> XIANG BAI: "没有标记，我分不出它是真的，还是编的。" *(Méiyǒu biāojì, wǒ fēn bù chū tā shì zhēn de, háishi biān de. — "Tanpa penanda, saya tidak bisa membedakan apakah ini benar atau karangan.")*
> AKU: "Itu kesalahan sistem saya, Laoshi. Penandanya hilang waktu graf dipulihkan. Saya belum memeriksa semuanya."
> XIANG BAI: "那就先修这个。灰色，至少说了实话。" *(Nà jiù xiān xiū zhège. Huīsè, zhìshǎo shuō le shíhuà. — "Kalau begitu, perbaiki ini dulu. Abu-abu, paling tidak, mengatakan yang sebenarnya.")*

Dia menutup halaman-halaman itu satu per satu. Setiap kali, dia menutupnya dengan cara yang sama, seolah sedang meletakkan sesuatu kembali ke tempatnya.

### Pertanyaan proses

XIANG BAI: "上次数据坏了。备份，现在有几处？" *(Shàng cì shùjù huài le. Bèifèn, xiànzài yǒu jǐ chù? — "Terakhir kali datanya rusak. Cadangannya sekarang ada di berapa tempat?")*

Itu pertanyaan yang tidak punya garis bawah. Tidak ada angka kecil di ujungnya. Jawabannya hanya benar atau tidak, dan dia akan tahu mana.

**[JIKA NOT FLAG:ms3_bantu_ym]**
> AKU: "Satu, Laoshi. Di Zhixuetong."
> XIANG BAI: "一处，不算备份。" *(Yí chù, bú suàn bèifèn. — "Satu tempat tidak terhitung cadangan.")*
> Dia menulis sesuatu. Dia tidak menjelaskan. Dia tidak perlu.
> `flag: ms4_cadangan_satu`

**[JIKA FLAG:ms3_bantu_ym]**
> AKU: "Dua, Laoshi. Satu di Zhixuetong. Satu lagi di tempat yang tidak ada hubungannya dengan laptop saya."
> XIANG BAI: "两处。好。" *(Liǎng chù. Hǎo. — "Dua tempat. Baik.")*
> Kalimat yang baru saja kuucapkan sudah pernah kudengar lebih dulu, di lantai empat sebuah gedung seni. Aku meneruskannya begitu saja.
> `flag: ms4_cadangan_dua`

**[JIKA FLAG:ms3_bantu_lh]**
> AKU: "Dan catatan perubahan, Laoshi. Setiap perubahan tercatat di samping grafnya. Kalau ada yang rusak lagi, saya tahu persis harus mulai dari mana."
> Dia berhenti menulis.
> XIANG BAI: "变更记录，谁教你的？" *(Biàngēng jìlù, shéi jiāo nǐ de? — "Catatan perubahan, siapa yang mengajarimu?")*
>
> **[JIKA FLAG:ms3_nama_lengkap atau FLAG:ms3_nama_kecuali_ea]**
> > AKU: "Li Haoran, Laoshi. Namanya sudah ada di halaman Bantuan."
> > XIANG BAI: "我看到了。" *(Wǒ kàndào le. — "Saya sudah lihat.")*
> > Itu saja. Tapi dia mengatakannya dengan nada orang yang sedang memeriksa sesuatu yang sudah dia tahu akan benar.
>
> **[JIKA FLAG:ms3_nama_samar]**
> > AKU: "Seorang teman, Laoshi."
> > Dia mengangkat kepalanya. Dia tidak menyebut kata "teman". Dia tidak menyebut apa pun.
> > XIANG BAI: "名字？" *(Míngzi? — "Namanya?")*
> > AKU: "Li Haoran."
> > XIANG BAI: "写上。" *(Xiě shàng. — "Tuliskan.")*
> > Dia memutar laptopnya ke arahku. Aku membuka halaman Bantuan dan menulis nama itu di baris yang dulu hanya berisi satu kata. Tanganku lebih tenang dari waktu itu.
> > `flag: ms4_nama_diperbaiki`
>
> `flag: ms4_catatan_perubahan`

---

## ADEGAN 3 — TANGGAL

*Ruang kerja Xiang Bai. Rabu, 08.19.*

Dia menutup tampilan graf. Tidak keras, tidak cepat. Lalu dia membuka kalender di Zhixuetong, dan kolom paling kanan, Jumat pekan depan, berwarna merah muda pucat. Di sana tertulis satu baris: 期末考试开始。 *(Qīmò kǎoshì kāishǐ. — "Ujian akhir dimulai.")*

XIANG BAI: "你的考试，下周五开始。" *(Nǐ de kǎoshì, xià zhōuwǔ kāishǐ. — "Ujianmu mulai Jumat pekan depan.")*

**[JIKA FLAG:uts_gagal]**
> XIANG BAI: "那封信，还没发。" *(Nà fēng xìn, hái méi fā. — "Surat itu belum dikirim.")*
> Berarti baris keduanya masih kosong.

Dia menggeser kursor ke kolom di kirinya, Kamis, dan berhenti.

XIANG BAI: "下周四晚上之前，系统要能回答我刚才那个问题。每一句，有来源。" *(Xià zhōusì wǎnshang zhīqián, xìtǒng yào néng huídá wǒ gāngcái nàge wèntí. Měi yí jù, yǒu láiyuán. — "Sebelum Kamis malam pekan depan, sistem harus bisa menjawab pertanyaan saya tadi. Setiap kalimat bersumber.")*

Dia menyebut satu hari, bukan "secepatnya". Aku mencatat itu tanpa sadar bahwa aku mencatatnya.

XIANG BAI: "两种做法。" *(Liǎng zhǒng zuòfǎ. — "Dua cara.")*

Dia mengangkat satu jari.

XIANG BAI: "完整版。那个问题，加上演示，加上你想展示的其他问题。" *(Wánzhěng bǎn. Nàge wèntí, jiāshàng yǎnshì, jiāshàng nǐ xiǎng zhǎnshì de qítā wèntí. — "Versi lengkap. Pertanyaan itu, ditambah demo, ditambah pertanyaan lain yang ingin kamu tunjukkan.")*

Jari kedua.

XIANG BAI: "核心版。只做那一个问题。只要它是对的。" *(Héxīn bǎn. Zhǐ zuò nà yí ge wèntí. Zhǐyào tā shì duì de. — "Versi inti. Hanya satu pertanyaan itu. Asal benar.")*

Dia menurunkan tangannya.

**[JIKA FLAG:xb1_done]**
> Dia tidak langsung melanjutkan. Dia mengambil pena dan meletakkannya kembali di tempat yang sama, sejajar dengan buku catatannya. Hanya itu yang dia lakukan dengan tangannya.
> XIANG BAI: "你以前来找过我。所以这件事，我只说一次。" *(Nǐ yǐqián lái zhǎo guo wǒ. Suǒyǐ zhè jiàn shì, wǒ zhǐ shuō yí cì. — "Kamu pernah datang menemui saya. Karena itu hal ini saya hanya katakan satu kali.")*
> XIANG BAI: "我可以告诉你，哪些部分可以不做。要不要？" *(Wǒ kěyǐ gàosu nǐ, nǎxiē bùfen kěyǐ bú zuò. Yào bu yào? — "Saya bisa memberitahumu bagian mana yang boleh tidak dikerjakan. Mau?")*

### ▸ PILIHAN 4 — Tawaran Laoshi *(hanya `xb1_done`)*

**A. "Mohon petunjuknya, Laoshi."**
> Aku mengatakannya dengan 请 di depan, dan membuka catatan di laptop sebelum dia sempat menjawab.
> XIANG BAI: "仪表盘，不要做。图谱只留一条路：从那个问题出发的那一条。" *(Yíbiǎopán, bú yào zuò. Túpǔ zhǐ liú yì tiáo lù: cóng nàge wèntí chūfā de nà yì tiáo. — "Dasbornya, jangan dikerjakan. Dari grafnya, sisakan satu jalur saja: yang berangkat dari pertanyaan itu.")*
> Aku menulisnya kata demi kata. Dia menunggu sampai tanganku berhenti.
> XIANG BAI: "别的，我不管。那一条，要对。" *(Bié de, wǒ bù guǎn. Nà yì tiáo, yào duì. — "Yang lain, saya tidak peduli. Satu jalur itu harus benar.")*
> Dia tidak mengulang apa pun.
> `flag: ms4_konsultasi`

**B. "Terima kasih, Laoshi. Saya coba sendiri dulu."**
> Aku mengatakannya dengan sopan, dengan 您, dan setengah yakin bahwa itu jawaban yang benar. Selama sebulan terakhir aku berlatih mengatakan "tidak usah" sebelum orang sempat menawarkan kedua kalinya.
> XIANG BAI: "好。" *(Hǎo. — "Baik.")*
> Dia mengangguk sekali, dan kembali ke layarnya. Dia tidak bertanya lagi. Dia tidak mengatakan bahwa dia akan bertanya lagi nanti.
> `flag: ms4_tawaran_ditolak`

### ⤷ GABUNG

*(Di titik ini aksi `MS4_HITUNG` dijalankan; rumus di Lampiran B.3. Ia menyetel `ms4_ta` untuk rencana Lengkap dan `ms4_ti` untuk rencana Inti, dan hanya membaca flag yang sudah ditetapkan di Adegan 1–3.)*

Dia menarik secarik kertas tempel dari laci. Warnanya kuning, dengan satu sisi sudah melengkung karena lembap. Dia menulis tanpa menutupi tulisannya dari mataku.

XIANG BAI: "我算给你看。一段，是一个下午，或一个晚上，或周末的一个早上。" *(Wǒ suàn gěi nǐ kàn. Yí duàn, shì yí ge xiàwǔ, huò yí ge wǎnshang, huò zhōumò de yí ge zǎoshang. — "Saya hitungkan untukmu. Satu blok adalah satu sore, atau satu malam, atau satu pagi akhir pekan.")*

Dia berhenti sebentar.

XIANG BAI: "周末的早上，也算。" *(Zhōumò de zǎoshang, yě suàn. — "Pagi akhir pekan juga dihitung.")*

Dia menulis dua baris dasar di kertas itu: 完整版 · 三 dan 核心版 · 一. Lalu dia melanjutkan, satu alasan setiap kali, dengan pena yang berhenti sebentar sebelum setiap tanda tambah.

**[JIKA FLAG:ms4_tautan_diam]**
> XIANG BAI: "链接的事，还没有说清楚。加一段。" *(Liànjiē de shì, hái méiyǒu shuō qīngchu. Jiā yí duàn. — "Soal tautan belum dijelaskan. Tambah satu blok.")*

**[JIKA FLAG:ms4_klaim_berlebih]**
> XIANG BAI: "你说按计划。图上不是这样。加一段。" *(Nǐ shuō àn jìhuà. Tú shàng búshì zhèyàng. Jiā yí duàn. — "Kamu bilang sesuai jadwal. Di graf bukan begitu. Tambah satu blok.")*

**[JIKA FLAG:ms3_hasil_goyah]**
> XIANG BAI: "第二稿，还没有稳。加一段。" *(Dì-èr gǎo, hái méiyǒu wěn. Jiā yí duàn. — "Draf kedua belum stabil. Tambah satu blok.")*

**[JIKA FLAG:ms2_hasil_buruk]**
> XIANG BAI: "第一次展示的问题，还在。加一段。" *(Dì-yī cì zhǎnshì de wèntí, hái zài. Jiā yí duàn. — "Masalah dari presentasi pertama masih ada. Tambah satu blok.")*

**[JIKA jumlah flag yang menyala di antara `ms4_tautan_diam`, `ms4_klaim_berlebih`, `ms3_hasil_goyah`, `ms2_hasil_buruk` ≥ 3]**
> XIANG BAI: "原因不止两个。我只算两个。" *(Yuányīn bù zhǐ liǎng ge. Wǒ zhǐ suàn liǎng ge. — "Alasannya lebih dari dua. Saya hanya menghitung dua.")*
> Dia mengatakannya seperti orang yang menyebut batas dari aturan yang dia sendiri tetapkan, bukan yang sedang dia longgarkan.

**[JIKA FLAG:ms4_klaim_terbukti]**
> XIANG BAI: "你说按计划。图上也是。减一段。" *(Nǐ shuō àn jìhuà. Tú shàng yě shì. Jiǎn yí duàn. — "Kamu bilang sesuai jadwal. Di graf juga begitu. Kurangi satu blok.")*
> Dia menulis tanda kurang dengan lebih cepat dari tanda tambah mana pun.

**[JIKA FLAG:ms4_konsultasi]**
> XIANG BAI: "没有仪表盘，一条路。减一段。" *(Méiyǒu yíbiǎopán, yì tiáo lù. Jiǎn yí duàn. — "Tanpa dasbor, satu jalur. Kurangi satu blok.")*

Dia memutar kertas tempel itu ke arahku. Dua angka di sana belum tahu tentang apa yang ada di laptopku.

**[JIKA FLAG:ms4_haoran_catatan]**
> Aku membuka salinan catatan Haoran di sisi layar. Halaman pertama berisi satu tabel: kolom kalimat, kolom sumber, kolom "dicek oleh", kolom "kapan". Aku selama ini mengerjakan pemeriksaan sumber dengan caraku sendiri, satu per satu, tanpa tabel. Dengan tabel itu, satu malam bisa kupangkas.
> AKU: "Laoshi, satu lagi. Saya punya templat pemeriksaan sumber dari rekan lab. Itu memangkas satu blok."
> XIANG BAI: "谁的？" *(Shéi de? — "Punya siapa?")*
> AKU: "Li Haoran."
> XIANG BAI: "写在帮助页面上。" *(Xiě zài bāngzhù yèmiàn shàng. — "Tuliskan di halaman Bantuan.")*
> Dia tidak mengatakan "bagus". Dia menuliskan tanda kurang di kertas itu dengan pena yang sama, dan menambahkan satu tanda kecil di tepi: titik, bukan centang.

Dia menyobek kertas itu dan meletakkannya di tepi meja, di antara dia dan aku. Tangannya tidak menyentuhnya lagi.

**[JIKA ms4_ta = 2]**
> XIANG BAI: "完整版：两段。" *(Wánzhěng bǎn: liǎng duàn. — "Versi lengkap: dua blok.")*

**[JIKA ms4_ta = 3]**
> XIANG BAI: "完整版：三段。" *(Wánzhěng bǎn: sān duàn. — "Versi lengkap: tiga blok.")*

**[JIKA ms4_ta = 4]**
> XIANG BAI: "完整版：四段。" *(Wánzhěng bǎn: sì duàn. — "Versi lengkap: empat blok.")*

**[JIKA ms4_ta = 5]**
> XIANG BAI: "完整版：五段。" *(Wánzhěng bǎn: wǔ duàn. — "Versi lengkap: lima blok.")*
> Aku menghitung hari di kalender di belakangnya: Rabu sampai Kamis berikutnya, sembilan hari. Lima blok di antaranya, dan tidak satu pun dari lima itu kosong sekarang.

**[JIKA ms4_ti = 1]**
> XIANG BAI: "核心版：一段。" *(Héxīn bǎn: yí duàn. — "Versi inti: satu blok.")*

**[JIKA ms4_ti = 2]**
> XIANG BAI: "核心版：两段。" *(Héxīn bǎn: liǎng duàn. — "Versi inti: dua blok.")*

**[JIKA ms4_ti = 3]**
> XIANG BAI: "核心版：三段。" *(Héxīn bǎn: sān duàn. — "Versi inti: tiga blok.")*

Dia menyandarkan punggung ke kursi untuk pertama kalinya hari itu. Sesuatu di bahunya turun setengah senti.

XIANG BAI: "每一段，你要从别的地方拿。我不替你决定从哪里拿。" *(Měi yí duàn, nǐ yào cóng biéde dìfang ná. Wǒ bù tì nǐ juédìng cóng nǎlǐ ná. — "Setiap blok, kamu harus ambil dari tempat lain. Saya tidak memutuskan dari mana kamu mengambilnya.")*

Dia tidak menyebut kata "UAS" lagi. Dia tidak perlu. Kata itu sudah ada di kolom merah muda di layarnya.

**[JIKA Burnout aktif]**
> Aku menatap kertas tempel itu dan tidak merasakan apa pun selain bahwa angka-angka itu terlihat lebih besar dari yang seharusnya. Jatah yang bisa kupakai sudah berkurang oleh sesuatu yang tidak tertulis di kertas itu.

### ▸ PILIHAN 5 — Rencana

*Ketiganya tersedia di semua jalur, dengan satu perbedaan: angka di A dan B berasal dari hitungan di atas (Lampiran B.3). Kalimat Devano tidak memuat angka; angka muncul di balasan Xiang Bai.*

**A. Rencana Lengkap.**
> AKU: "Versi lengkap, Laoshi. Kamis malam, sebelum UAS."
> Dia menatapku dua detik, dan aku tidak mengalihkan pandangan.
> XIANG BAI: "好。" *(Hǎo. — "Baik.")*
>
> **[JIKA ms4_ta = 2]** XIANG BAI: "两段。周四晚上，我看。" *(Liǎng duàn. Zhōusì wǎnshang, wǒ kàn. — "Dua blok. Kamis malam, saya lihat.")*
> **[JIKA ms4_ta = 3]** XIANG BAI: "三段。周四晚上，我看。" *(Sān duàn. Zhōusì wǎnshang, wǒ kàn. — "Tiga blok. Kamis malam, saya lihat.")*
> **[JIKA ms4_ta = 4]** XIANG BAI: "四段。周四晚上，我看。" *(Sì duàn. Zhōusì wǎnshang, wǒ kàn. — "Empat blok. Kamis malam, saya lihat.")*
> **[JIKA ms4_ta = 5]** XIANG BAI: "五段。周四晚上，我看。" *(Wǔ duàn. Zhōusì wǎnshang, wǒ kàn. — "Lima blok. Kamis malam, saya lihat.")*
>
> Dia mengambil kertas tempel itu, menulis satu kata di sudutnya, 周四 *(zhōusì — "Kamis")*, dan menempelkannya di tepi layarnya sendiri. Bukan di layarku.
> `action_code: MS4_RENCANA:penuh` → `SET_PROMISE_DEADLINE:101:53`; `flag: ms4_rencana_penuh`

**B. Rencana Inti.**
> AKU: "Versi inti, Laoshi. Satu pertanyaan itu saja, dan benar."
> XIANG BAI: "只一个问题。演示那天，也只能展示这一个。" *(Zhǐ yí ge wèntí. Yǎnshì nà tiān, yě zhǐ néng zhǎnshì zhè yí ge. — "Hanya satu pertanyaan. Pada hari presentasi pun, hanya itu yang bisa kamu tunjukkan.")*
> AKU: "Saya mengerti."
> XIANG BAI: "好。" *(Hǎo. — "Baik.")*
>
> **[JIKA ms4_ti = 1]** XIANG BAI: "一段。周四晚上，我看。" *(Yí duàn. Zhōusì wǎnshang, wǒ kàn. — "Satu blok. Kamis malam, saya lihat.")*
> **[JIKA ms4_ti = 2]** XIANG BAI: "两段。周四晚上，我看。" *(Liǎng duàn. Zhōusì wǎnshang, wǒ kàn. — "Dua blok. Kamis malam, saya lihat.")*
> **[JIKA ms4_ti = 3]** XIANG BAI: "三段。周四晚上，我看。" *(Sān duàn. Zhōusì wǎnshang, wǒ kàn. — "Tiga blok. Kamis malam, saya lihat.")*
>
> Dia menempelkan kertas itu di tepi layarnya. Sama seperti tadi. Aku tidak tahu kenapa aku memperhatikan itu.
> `action_code: MS4_RENCANA:inti` → `SET_PROMISE_DEADLINE:101:53`; `flag: ms4_rencana_inti`

**C. Menunda.**
> AKU: "Laoshi, boleh saya mulai setelah UAS hari pertama? Senin, hari ke-57."
> Dia tidak langsung menjawab. Dia membuka kalender lagi dan menggulirnya ke hari Selasa, 10 November. Satu kotak berwarna biru.
> XIANG BAI: "周一。演示的前一天。" *(Zhōuyī. Yǎnshì de qián yì tiān. — "Senin. Sehari sebelum presentasi.")*
> Dia mengatakannya tanpa nada. Tanpa kata "tapi".
> XIANG BAI: "你给了日期。比多数人好。" *(Nǐ gěi le rìqī. Bǐ duōshù rén hǎo. — "Kamu memberi tanggal. Lebih baik daripada kebanyakan orang.")*
> XIANG BAI: "但这个日期，在考试里面。我记下，不当计划。" *(Dàn zhège rìqī, zài kǎoshì lǐmiàn. Wǒ jì xià, bú dàng jìhuà. — "Tapi tanggal ini ada di dalam masa ujian. Saya catat, bukan sebagai rencana.")*
> Dia menulis sesuatu di buku catatannya, kali ini pendek.
> `action_code: MS4_RENCANA:tunda` → tanpa janji, tanpa perubahan Guanxi; `flag: ms4_rencana_tunda`, `ms4_telat`

### ⤷ GABUNG

Dia membuka pintu sendiri, bukan menunggu aku.

XIANG BAI: "下一位。" *(Xià yí wèi. — "Berikutnya.")*

Di lorong, Wang Siyuan sudah berdiri dengan laptop terbuka. Dia mengangguk padaku sekali, cepat, seperti orang yang sedang menahan napas, dan masuk tanpa menoleh. Pintu menutup dengan klik yang pelan. Penahan karet di engselnya bekerja dengan baik.

Spanduk Open House di tangga masih miring. Seseorang akan membetulkannya sebelum siang. Aku melewatinya dan turun ke kelas.

**[JIKA rencana A atau B]**
> Di layar ponselku muncul satu kartu kecil yang belum pernah ada: **Blok kerja 0/** (angka sesuai rencana) **· Tenggat Kamis (H53)**.

**[JIKA rencana C]**
> Ponselku diam. Aku tidak punya kartu apa pun yang menghitung mundur untukku.

`flag: ms4_selesai`

---

## LAMPIRAN A — FLAG

Semua flag baru berawalan `ms4_`. Tidak ada flag lama yang diubah. Flag lama yang **dibaca** tercantum di bawah.

### A.1 Flag yang dibaca (dari event lain)

| Flag | Asal | Dipakai untuk |
|---|---|---|
| `ms3_selesai` | MS3 | Syarat event |
| `ms3_hasil_pulih` / `_sebagian` / `_goyah` | MS3 | Keadaan graf di Adegan 2 (jawaban bergaris bawah); alasan `goyah` ke target; `pulih` menentukan klaim terbukti atau berlebih |
| `ms3_samarkan` / `ms3_tandai_abu` | MS3 | Pilihan 2 (hanya `samarkan`); baris pembuka Xiang Bai |
| `ms3_bantu_ym` | MS3 | Jawaban cadangan: satu atau dua tempat |
| `ms3_bantu_lh` | MS3 | Jawaban catatan perubahan |
| `uts_gagal` | Hasil UTS (H30, opsi 5031) | Pengingat surat ke kampus asal, Adegan 3 |
| `ms3_nama_lengkap` / `_kecuali_ea` / `_samar` | MS3 | Apakah nama Haoran sudah di halaman Bantuan (`samar` memicu perbaikan) |
| `ms2_hasil_buruk` | MS2 | Alasan ke target (+1) |
| `lh2_done` | ST-LH2 | Tawaran catatan Haoran (Pilihan 1) |
| `xb1_done` | ST-XB1 | Tawaran Laoshi (Pilihan 4) |
| `CE`, `LP`, status aktif | stat | Varian baris pintu, baris bahasa, baris keadaan |

### A.2 Flag yang ditetapkan

| Flag | Ditetapkan oleh | Dipakai oleh |
|---|---|---|
| `ms4_haoran_catatan` / `ms4_haoran_tunda` | Pilihan 1 A / B | Pengurang target (−1); ST-LH2, MS5 |
| `ms4_tautan_diakui` / `ms4_tautan_diam` | Pilihan 2 A / B | `diam` menambah target (+1); MS5 |
| `ms4_klaim_lancar` | Pilihan 3 A | Penanda pilihan; tanpa efek angka |
| `ms4_klaim_terbukti` | Pilihan 3 A **dan** `ms3_hasil_pulih` | Pengurang target (−1) |
| `ms4_klaim_berlebih` | Pilihan 3 A **dan** bukan `ms3_hasil_pulih` | Penambah target (+1); MS5 |
| `ms4_klaim_tertinggal` | Pilihan 3 B | Tanpa efek angka; MS5 |
| `ms4_klaim_data` | Pilihan 3 C | Tanpa efek angka |
| `ms4_cadangan_satu` / `ms4_cadangan_dua` | Pertanyaan proses (`ms3_bantu_ym`) | MS5, ST-YM3 |
| `ms4_catatan_perubahan` | Pertanyaan proses (`ms3_bantu_lh`) | MS5, ST-LH2 |
| `ms4_nama_diperbaiki` | Pertanyaan proses (`ms3_nama_samar`) | MS5, ST-LH2 |
| `ms4_konsultasi` / `ms4_tawaran_ditolak` | Pilihan 4 A / B | `konsultasi` mengurangi target (−1); MS5, ST-XB2 |
| `ms4_ta`, `ms4_ti` | `MS4_HITUNG` | Target rencana Lengkap dan Inti (angka, dibekukan) |
| `ms4_rencana_penuh` / `_inti` / `_tunda` | Pilihan 5 A / B / C | Hook hitung, MS5 |
| `ms4_tp` | `MS4_RENCANA` | Target terpilih (salinan `ms4_ta` atau `ms4_ti`); 0 bila Tunda |
| `ms4_tb` | Hook hitung | Jumlah blok kualifikasi yang sudah dijalani (angka) |
| `ms4_janji_ditepati` / `ms4_janji_ingkar` | Hook hitung / `END_OF_DAY` H53 | Resolusi janji |
| `ms4_on_track` | Janji ditepati | MS5 (hasil akhir MS4: tepat waktu) |
| `ms4_telat` | Janji diingkari **atau** Pilihan 5 C | MS5 (hasil akhir MS4: terlambat) |
| `ms4_demo_siap` | Janji ditepati **dan** `ms4_rencana_penuh` | MS5 (demo hidup tersedia) |
| `ms4_selesai` | Akhir Adegan 3 | Penanda event; ST-MS5 |

`ms4_on_track` dan `ms4_telat` bersifat eksklusif. Tepat salah satunya menyala pada akhir H53, atau pada akhir event bila Pilihan 5 C.

### A.3 Catatan nama

`ms4_tautan_diam` adalah nama final untuk apa yang di rancangan awal disebut `ms4_samarkan_dibiarkan`. Rumus di B.3 memakai nama final.

---

## LAMPIRAN B — KONFIG, RUMUS, DAN HOOK

### B.1 Kunci config baru

| Kunci | Nilai | Dasar | Dipakai |
|---|---|---|---|
| `ms4_slot_penuh` | 3 | Angka naskah (`is_survey_derived = 0`). Rencana Lengkap = tiga blok dasar: satu untuk pertanyaan utama bersumber penuh, satu untuk jalur graf, satu untuk demo | `MS4_HITUNG` |
| `ms4_slot_inti` | 1 | Angka naskah. Rencana Inti = satu blok dasar: satu pertanyaan, bersumber | `MS4_HITUNG` |

Tidak ada kunci lain. Batas bawah dan atas diturunkan dari dua kunci itu (B.3). Alasan memakai dua kunci kecil dan bukan tabel: tim keseimbangan menyetel dua angka itu saja bila hasil simulasi menunjukkan target terlalu mudah atau terlalu sulit.

### B.2 Aksi baru

| Aksi | Dipasang di | Efek |
|---|---|---|
| `MS4_HITUNG` | Node tepat sebelum Pilihan 5 (setelah Pilihan 4 atau setelah ia dilewati) | Menghitung `ms4_ta` dan `ms4_ti` dari flag di B.3, menyimpannya sebagai flag angka. Berjalan sekali; bila event dimulai ulang karena kegagalan, hasilnya ditimpa dengan nilai yang sama |
| `MS4_RENCANA:<penuh\|inti\|tunda>` | Opsi Pilihan 5 A / B / C | `penuh` / `inti`: menyetel `ms4_rencana_*`, menyalin `ms4_ta` / `ms4_ti` ke `ms4_tp`, memanggil `SET_PROMISE_DEADLINE:101:53`, memasang kartu HUD. `tunda`: menyetel `ms4_rencana_tunda` dan `ms4_telat`; tanpa janji, tanpa kartu |

Selain itu event memakai aksi yang sudah ada: `SET_FLAG`.

### B.3 Rumus target

```
r_pos = min(2, [ms2_hasil_buruk] + [ms3_hasil_goyah] + [ms4_tautan_diam] + [ms4_klaim_berlebih])
trust = [ms4_klaim_terbukti]
mit   = [ms4_konsultasi] + [ms4_haoran_catatan]

base_A = ms4_slot_penuh          (3)       base_B = ms4_slot_inti          (1)

ms4_ta = clamp(base_A + r_pos − trust − mit,  base_A − 1,  base_A + 2)      → 2 … 5
ms4_ti = clamp(base_B + r_pos − trust − mit,  base_B,      base_B + 2)      → 1 … 3
```

`trust` dan `mit` berlaku untuk kedua rencana. Batas bawah rencana Lengkap lebih rendah satu dari dasar karena ia punya satu blok demo yang bisa dipangkas oleh konsultasi Xiang Bai; rencana Inti tidak punya yang bisa dipangkas.

**Contoh (semua dihitung dari rumus di atas):**

| Keadaan | `r_pos` | `trust` | `mit` | `ms4_ta` | `ms4_ti` |
|---|---|---|---|---|---|
| Pulih, klaim A, tanpa mitigasi | 0 | 1 | 0 | 2 | 1 |
| Pulih, klaim B atau C, tanpa mitigasi | 0 | 0 | 0 | 3 | 1 |
| Sebagian, klaim C, konsultasi | 0 | 0 | 1 | 2 | 1 |
| Goyah, `tautan_diam`, `ms2_hasil_buruk` | 2 (dari 3, dibatasi) | 0 | 0 | 5 | 3 |
| Goyah, klaim berlebih, konsultasi + catatan Haoran | 2 | 0 | 2 | 3 | 1 |
| Goyah, `tautan_diam`, `klaim_berlebih`, `ms2_hasil_buruk`, tanpa mitigasi | 2 (dari 4, dibatasi) | 0 | 0 | 5 | 3 |
| Pulih, klaim A, konsultasi + catatan Haoran | 0 | 1 | 2 | 2 | 1 |

Kasus yang mustahil: `trust = 1` bersama `ms4_klaim_berlebih`, atau bersama `ms3_hasil_goyah`. `ms4_klaim_terbukti` hanya ada bila `ms3_hasil_pulih`, dan `ms4_klaim_berlebih` hanya bila tidak.

### B.4 Hook hitung blok

Memakai pola hook janji MS2 (Lampiran B MS2, LAPORAN §20.1). Bekerja hanya bila `ms4_rencana_penuh` atau `ms4_rencana_inti`.

```
Pada AFTER_ACTIVITY, hari >= hari event dan hari <= 53, sebelum ms4_janji_ditepati/ingkar:
  bila aktivitas yang baru selesai termasuk:
     AK-02 pada blok yang tidak terkunci
     AK-03 dengan pilihan AP
     AK-05
  maka ms4_tb += 1
  bila ms4_tb >= ms4_tp:
     SET_FLAG ms4_janji_ditepati = 1
     ADD_GX:101:@promise_kept_gx           (+5)
     SET_FLAG ms4_on_track = 1
     bila ms4_rencana_penuh: SET_FLAG ms4_demo_siap = 1
     HUD: kartu diganti "Pemeriksaan II: siap" (B.6)

Pada END_OF_DAY, hari = 53, ms4_janji_ditepati belum ada, rencana penuh/inti:
  SET_FLAG ms4_janji_ingkar = 1
  ADD_GX:101:@promise_broken_gx           (−10)
  SET_FLAG ms4_telat = 1
  HUD: kartu diganti "Pemeriksaan II: terlambat"
```

Aktivitas yang **tidak** dihitung: AK-01 (blok kerja kelas), AK-02 pada blok terkunci (Selasa/Kamis Siang), AK-03 pilihan AT, SO-04 dan PU-01 (aktivitas lain).

Hanya blok yang benar-benar dijalankan yang dihitung. Blok yang dihapus status (Burnout) atau diambil event tidak menambah `ms4_tb`.

### B.5 Resolusi janji

| Hasil | Guanxi 101 | Flag | Dampak ke akhir cerita |
|---|---|---|---|
| Ditepati | +5 (`@promise_kept_gx`) | `ms4_janji_ditepati`, `ms4_on_track` | J naik satu |
| Diingkari (rencana Lengkap/Inti) | −10 (`@promise_broken_gx`) | `ms4_janji_ingkar`, `ms4_telat` | J turun satu |
| Rencana Tunda | 0 | `ms4_telat` | Tanpa janji; J tidak berubah |

Rencana Tunda dirancang tidak berbiaya langsung: ia membeli waktu belajar penuh untuk UAS dengan harga di MS5 (Lampiran C). Itu biaya peluang yang sebenarnya, ditaruh di tempat yang nanti bisa dilihat pemain.

### B.6 HUD

`Panel_ProjectTaskCard` (sudah ada, dipakai MS2 dan MS3):

| Keadaan | Header kartu |
|---|---|
| Rencana A atau B, belum selesai | `Blok kerja {ms4_tb}/{ms4_tp} · Tenggat Kamis (H53)` |
| Janji ditepati | `Pemeriksaan II: siap` |
| Janji diingkari atau rencana C | `Pemeriksaan II: terlambat` |

Kartu hanya memperbarui angka `ms4_tb` setelah aktivitas yang dihitung. Teks kartu tidak berubah setiap hari.

### B.7 Alokasi node

| Rentang | Isi |
|---|---|
| 17100–17139 | Adegan 1 (termasuk Pilihan 1–3 dan tiga varian hasil graf) |
| 17140–17169 | Adegan 2 (tiga varian jawaban; pertanyaan proses) |
| 17170–17199 | Adegan 3 (Pilihan 4–5, ledger, penutup) |

Pembagian di atas indikatif. Baris varian pendek bisa digabung dalam satu node dengan kondisi per baris jika pemutar mendukung, atau dipecah satu node per baris dengan kondisi `FLAG:` jika tidak. Kedua cara memberi teks yang sama. Total node yang dipakai bergantung pada cara itu; ruang 100 cukup dalam kedua kasus. MS5 dimulai dari 17200.

---

## LAMPIRAN C — CALLBACK UNTUK EVENT BERIKUTNYA

Arah baris, bukan teks final.

| Beat | Flag | Callback |
|---|---|---|
| ST-MS5 | `ms4_on_track` / `ms4_telat` | Nada Xiang Bai di ruang presentasi. `on_track`: dia membuka graf tanpa bertanya apa pun. `telat`: dia membuka graf dan bertanya satu hal, tanggal; dia sudah tahu jawabannya |
| ST-MS5 | `ms4_demo_siap` | Demo hidup tersedia sebagai pilihan. Tanpa flag ini: hanya jawaban tersimpan (statis), satu pertanyaan |
| ST-MS5 | `ms4_rencana_tunda` | **Ketergantungan keras (lihat E, S7).** Rencana Tunda tidak berbiaya Guanxi; biayanya harus muncul di MS5: demo hidup tidak tersedia dan hasil presentasi turun satu tingkat |
| ST-MS5 | `ms4_rencana_inti` | Presentasi hanya menampilkan satu pertanyaan. Satu baris Xiang Bai: dia sudah memperingatkan |
| ST-MS5 | `ms4_konsultasi` | Satu baris Xiang Bai: "路径只有一条，但它是对的." Dia tidak menyebut tawarannya |
| ST-MS5 | `ms4_tawaran_ditolak` | Tidak ada baris. Ketidakhadiran adalah callback-nya; epilog Xiang Bai (12 paragraf NPC) boleh menyebutnya dengan satu kalimat netral |
| ST-MS5 | `ms4_tautan_diakui` | Epilog Xiang Bai: satu baris. Dia mengingat pagi itu sebagai saat Devano berbicara lebih dulu |
| ST-MS5 | `ms4_tautan_diam` | Epilog Xiang Bai: satu baris. Dia mengingat pagi itu sebagai saat dia menemukannya sendiri |
| ST-MS5 | `ms4_cadangan_dua`, `ms4_catatan_perubahan` | Jawaban Devano saat ditanya proses oleh penguji tamu: dua kalimat yang sama dengan jawaban di MS4, lebih lancar |
| ST-LH2 | `ms4_haoran_catatan` | Haoran melihat templatnya muncul di ruang kerja Xiang Bai. Dia tidak mengatakan apa-apa; dia hanya memeriksa layar dua kali |
| ST-LH2 | `ms4_nama_diperbaiki` | Haoran mengetahui namanya akhirnya ditulis. Pengakuan datang dari Devano, bukan dari Xiang Bai |
| ST-XB2 | `ms4_konsultasi` / `ms4_tawaran_ditolak` | Xiang Bai menanyakan satu hal tentang cara Devano memotong; yang menerima tawaran mendengar ringkasan jalur satu kalimat, yang menolak mendengar satu pertanyaan |
| ST-YM3 | `ms4_cadangan_dua` | Yang Mei mendengar bahwa cadangan kedua sekarang kebiasaan, bukan satu malam |
| Akhir cerita | `ms4_janji_ditepati` / `ms4_janji_ingkar` | Masuk hitungan J (janji ditepati dikurangi diingkari). Rencana Tunda tidak masuk |

---

## LAMPIRAN D — KASUS UJI (BVA)

| No | Input | Hasil yang diharapkan |
|---|---|---|
| T1 | H44 Pagi | Tidak terpicu |
| T2 | H45 Pagi, `ms3_selesai` ada | Terpicu (prioritas 88) |
| T3 | H45 Siang | Tidak terpicu (Siang: Open House) |
| T4 | H45 Pagi diambil event berprioritas > 88 | Terpicu H46 Pagi (cadangan), minor event 1476 tertunda dan hilang |
| T5 | H48 Pagi | Tidak terpicu (di luar jendela) |
| T6 | Tanpa `ms3_selesai` | Tidak terpicu di hari mana pun |
| T7 | Event sudah dijalankan | Tidak terpicu lagi (`ONCE`) |
| T8 | Status Burnout aktif pada H45 | Event tetap terpicu; baris keadaan muncul di Adegan 1; baris Burnout tampil di Adegan 3 |
| T9 | Semua flag alasan dan mitigator mati, klaim B | `ms4_ta = 3`, `ms4_ti = 1` |
| T10 | `ms2_hasil_buruk`, `ms3_hasil_goyah`, `ms4_tautan_diam`, `ms4_klaim_berlebih` menyala, tanpa mitigasi | `r_pos = 2` (dibatasi), `ms4_ta = 5`, `ms4_ti = 3` |
| T11 | `ms3_hasil_pulih`, klaim A, `ms4_konsultasi`, `ms4_haoran_catatan` | `ms4_ta = 2` (batas bawah), `ms4_ti = 1` |
| T12 | Pilihan 3 A dengan `ms3_hasil_pulih` | `ms4_klaim_terbukti`; tidak `ms4_klaim_berlebih` |
| T13 | Pilihan 3 A tanpa `ms3_hasil_pulih` | `ms4_klaim_berlebih`; tidak `ms4_klaim_terbukti` |
| T14 | Pilihan 3 B atau C | Tidak `ms4_klaim_terbukti`, tidak `ms4_klaim_berlebih` |
| T15 | Tanpa `lh2_done` | Pilihan 1 tidak muncul; tidak ada baris yang menyebut ketidakhadirannya |
| T16 | Tanpa `ms3_samarkan` | Pilihan 2 tidak muncul |
| T17 | Tanpa `xb1_done` | Tawaran dan Pilihan 4 tidak muncul; `ms4_konsultasi` dan `ms4_tawaran_ditolak` tidak ditetapkan |
| T18 | Pilihan 4 B | `ms4_tawaran_ditolak`; Xiang Bai tidak mengulang tawaran di node mana pun |
| T19 | Pilihan 5 C | `ms4_telat` langsung; Guanxi 101 tidak berubah; tanpa janji; tanpa kartu HUD |
| T20 | Pilihan 5 A, target `ms4_ta`, `ms4_tb` mencapai `ms4_tp` pada H51 | `ms4_janji_ditepati`, +5 Guanxi 101, `ms4_on_track`, `ms4_demo_siap`; hook berhenti menghitung |
| T21 | Pilihan 5 B, `ms4_tb < ms4_tp` di `END_OF_DAY` H53 | `ms4_janji_ingkar`, −10 Guanxi 101, `ms4_telat`; tanpa `ms4_demo_siap` |
| T22 | Aktivitas yang dihitung: AK-02 pada blok tidak terkunci, AK-03 pilihan AP, AK-05 | Masing-masing `ms4_tb += 1` |
| T23 | Aktivitas yang tidak dihitung: AK-01, AK-02 pada blok terkunci, AK-03 pilihan AT, SO-04, PU-01 | `ms4_tb` tidak berubah |
| T24 | Aktivitas di H54 atau setelahnya | Tidak dihitung; janji sudah ditutup di `END_OF_DAY` H53 |
| T25 | Sisa blok pada H45 setelah event (Siang tidak tersedia, Malam tersedia) | Hanya Malam yang bisa dihitung di H45 |
| T26 | `ms4_ta` dihitung, lalu `lh2_done` menyala setelah event | `ms4_ta` tidak dihitung ulang (dibekukan) |
| T27 | Event dimulai ulang karena kegagalan | `MS4_HITUNG` menghasilkan nilai yang sama; tidak ada flag ganda |
| T28 | Salah satu dari `ms4_on_track` / `ms4_telat` | Tepat satu menyala di akhir H53 (atau di akhir event untuk Rencana Tunda) |
| T29 | Rentang node | Semua node dan opsi berada di 17100–17199 |
| T30 | HUD | Kartu menampilkan `{ms4_tb}/{ms4_tp}` setelah aktivitas yang dihitung; header berganti saat janji ditutup |

---

## LAMPIRAN E — KEPUTUSAN

### E.1 Keputusan desain (saya ambil; bisa dibalik)

| # | Keputusan | Alasan |
|---|---|---|
| E1 | Biaya peluang UAS lawan proyek muncul sebagai **jumlah blok**, bukan stat baru | Memakai mekanisme janji yang sudah ada (MS2); tidak menambah sistem |
| E2 | Pemain memilih rencana **dengan angka di depan mata**; angka tidak tersembunyi | Keadilan: pemain tahu persis apa yang ia janjikan |
| E3 | Tawaran Xiang Bai (Pilihan 4) **hanya satu kali** | Tema: tawaran yang tulus tidak diulang; "tidak usah" tidak selalu hitungan pertama |
| E4 | Penilaian sendiri (Pilihan 3 A) diperiksa terhadap `ms3_hasil_pulih`, bukan terhadap kata-kata pemain | Pemain yang melebih-lebihkan membayar sendiri; jujur diperlakukan jujur |
| E5 | Rencana Tunda (5 C) **tanpa penalti Guanxi**, tanpa janji; biayanya dipindah ke MS5 | Q11: menolak halus dengan tanggal pengganti adalah perilaku umum (41%); itu tidak dihukum sebagai pelanggaran, hanya dicatat |
| E6 | Target dibekukan saat `MS4_HITUNG`; tidak dihitung ulang | Sederhana; menghindari pemain yang "mengoptimalkan" flag setelah event |
| E7 | Alasan yang diucapkan Xiang Bai mencakup semua flag yang menyala, ditambah satu baris bila lebih dari dua | Keadilan tanpa interpolasi teks |
| E8 | Edelweiss, Yang Mei, dan Haoran tidak hadir di ruang kerja; hanya Haoran sebagai pesan | MS4 adalah adegan dua orang; Open House di siang hari memberi ruang bagi arc lain |
| E9 | Tidak ada romansa | Aturan proyek: hanya Yang Mei dan Edelweiss |

### E.2 Pertanyaan terbuka untuk Dio

| # | Pertanyaan | Opsi | Saran saya |
|---|---|---|---|
| S1 | **`lh2_done` bisa menyala setelah MS4** (jendela LH2 H43–46; MS4 nominal H45 Pagi). Pilihan 1 dibaca sekali saat mulai | (a) terima: tawaran hanya muncul bila LH2 selesai lebih dulu; (b) persempit jendela LH2 supaya tutup sebelum H45; (c) baca `lh2_done` atau `DAY == 47` | **Dikunci Dio (9 Des 2026):** (a) — dibaca sekali via `MS4_INIT` (`ms4_ada_lh2`), tanpa mengubah jendela LH2 |
| S2 | Cadangan H46–H47 menggeser minor event 1476 (H46 Pagi, prioritas 50) | Terima; pindahkan 1476; atau tutup jendela cadangan | **Dikunci Dio (9 Des 2026):** Terima; 1503 (prio 88) mengalahkan 1476 (prio 50) bila jatuh di H46 |
| S3 | Burnout di jendela H45–H53 **tidak menurunkan target** | Biarkan; atau kurangi 1 bila Burnout aktif saat event | **Dikunci Dio (9 Des 2026):** Biarkan; Burnout tidak memberi keringanan target |
| S4 | **Ketercapaian target 5 blok belum diverifikasi.** Saya tidak menghitung jumlah blok kualifikasi yang tersedia H45–H53 pada kalender default (blok terkunci, Open House H45 Siang, 1480 H47 Siang, badai H49) | Jalankan simulasi sebelum implementasi; bila blok tersedia < `ms4_slot_penuh + 3`, turunkan `ms4_slot_penuh` ke 2 | **Dikunci Dio (9 Des 2026):** Terverifikasi lewat audit DB & telemetri 60 hari — tersedia **16–17 blok kualifikasi** di H45–H53 (5–8 tanpa begadang; `PureAcademic` 7 blok aktual), jauh di atas ambang `6`. `ms4_slot_penuh = 3` dipertahankan; Event 7 Open House tetap tanpa `CONSUME_SLOT` |
| S5 | Pilihan 3 B ("belum sesuai") pada `ms3_hasil_pulih` tidak mendapat `trust` | Biarkan; atau beri `trust` | **Dikunci Dio (9 Des 2026):** Biarkan; hanya Pilihan 3A saat `ms3_hasil_pulih` yang memberi `trust` |
| S6 | Edelweiss dan Yang Mei absen. Tidak ada beat arc di MS4 | Tambah satu baris pesan opsional; atau biarkan | **Dikunci Dio (9 Des 2026):** Biarkan; MS4 tetap fokus dua orang (+ pesan Haoran bila `lh2_done`) |
| S7 | Rencana Tunda terlalu menarik bagi pemain yang hanya mengejar UAS? (tanpa biaya Guanxi) | Perkuat biaya di MS5; atau beri −3 Guanxi | **Dikunci Dio (9 Des 2026):** Rencana Tunda tetap **0 penalti Guanxi** di MS4 (`ms4_rencana_tunda = 1`, `ms4_telat = 1`), dengan **kontrak biaya keras di ST-MS5** (tanpa demo hidup + hasil presentasi turun 1 tingkat). Simulasi 60 hari: `PureAcademic` → 5A, `Balanced`/`Penyendiri` → 5B, `PureSocial` → 5C |
| S8 | Penamaan `xb1_done` / `lh2_done` | Ikuti nama aktual dari tim implementasi (seperti S9 di MS3) | **Dikunci Dio (9 Des 2026):** Memakai `xb1_done` & `lh2_done` via jembatan `MS4_INIT` (`ms4_ada_xb1`, `ms4_ada_lh2`) agar `EventScheduleTests.T6` tetap ketat |
| S9 | Aturan "satu tawaran" mungkin terasa menghukum pemain yang menolak karena kebiasaan (Q11) | Sengaja; atau beri tawaran kedua yang lebih lemah | **Dikunci Dio (9 Des 2026):** Sengaja; tawaran Pilihan 4 hanya diberikan satu kali |

---

## LAMPIRAN F — ASUMSI DUNIA

Detail baru yang diperkenalkan MS4. Penulis event berikutnya perlu menjaganya tetap konsisten.

| Detail | Pertama muncul | Catatan |
|---|---|---|
| Penahan karet di engsel pintu ruang kerja Xiang Bai | Adegan 1 | Petunjuk bahwa dia sensitif pada bunyi; selaras dengan kebisingan di Q10. Tidak dijelaskan |
| Kertas tempel kuning sebagai buku hitungan Xiang Bai | Adegan 3 | Dia menulis di depan Devano; kertas itu ditempel di layarnya, bukan di layar Devano |
| Folder `bukti/` di sistem Devano | Adegan 2 | Tempat halaman sumber (kalimat diwarnai kuning). Konsisten dengan model "garis bawah gelap = ada sumber" |
| Pertanyaan demo: pelanggan mana yang paling mudah berhenti 30 hari sebelum kontrak berakhir | Adegan 2 | Pertanyaan yang sama harus dipakai di MS5 untuk demo hidup |
| Catatan lab Haoran (templat pemeriksaan sumber) | Adegan 1 dan 3 | **Penulis ST-LH2 perlu menegakkan bahwa catatan itu ada**: tabel kalimat, sumber, "dicek oleh", "kapan" |
| Kolom UAS berwarna merah muda pucat di Zhixuetong | Adegan 3 | Bersifat visual; bukan mekanisme |
| Wang Siyuan sebagai orang berikutnya di daftar tunggu | Adegan 1 dan 3 | Figuran dari MS2 |
| Pemeriksaan 15 menit per orang, Rabu sampai Jumat | Adegan 1 | Selaras dengan jendela MS4 (H45–47); bukan jadwal sistem |
| Pena Xiang Bai selalu diletakkan sejajar dengan buku catatan | Adegan 1 dan 3 | Kebiasaan, bukan petunjuk |
| "Tiga puluh hari sebelum kontrak berakhir" | Adegan 2 | Horizon churn yang dipakai proyek |

**Yang tidak diperkenalkan:** nama tempat baru, NPC baru bernama, atau merek baru. Semua nama dunia mengikuti peta nama fiksi yang sudah dipakai (kota Canghai, kampus Lanwan, Zhixuetong, Tongxin).

---

*Akhir ST-MS4.*
