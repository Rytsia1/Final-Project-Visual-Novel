# EV-1467 & EV-1484–1487: HARI KOSONG

Lima event kecil untuk hari yang di playtest cuma berisi rutinitas (Hari 21, 42, 43, 48, 52). Pola semuanya sama: **dua hal yang sama-sama layak berebut satu blok waktu**, dan yang ditinggalkan terlihat di teks.

## Aturan

- Tidak ada angka baru. Efek hanya lewat aktivitas katalog (`APPLY_ACTIVITY`) atau flag.
- Pilihan A dan B memakan blok. Pilihan C netral: hanya flag, blok tetap milik pemain.
- Tokoh hanya muncul bila `GX >= @companion_min_guanxi`. Pemain tanpa teman tetap mendapat adegan dan dua pilihan berisi.
- `ONCE`, `BLOCK_START`, `counts_toward_cap = 0`, ditahan saat `Burnout` atau `Sick`.
- 1486 dan 1487 tidak muncul bila malam itu sudah ada ajakan yang diterima (SO-05/SO-06).
- Bot simulasi selalu memilih C, jadi angka Bab 4 tidak berubah.
- UAS mulai Hari 54 (`cal_uas_start`), jadi hitungan hari di naskah mengacu ke sana.

---

## 1467 — HARI 21 SIANG: PANGSIT DI LOBI

| Field | Nilai |
|---|---|
| Prioritas / ulang | 52 / `ONCE` |
| Syarat | `DAY == 21` |
| Hari | berawan, libur nasional |
| Node awal | 16330 |

**16330** Minggu siang, berawan. Di lobi hanya ada bunyi penggilas adonan di atas meja kayu. Termos dan buku catatan sudah digeser ke ujung, dan di tempatnya bibi asrama membungkus 饺子 *(jiǎozi — "pangsit")* sendirian. Satu nampan hampir penuh. Nampan kedua baru ditaburi tepung. → 16331

**16331** Aku turun cuma untuk mengisi termos. Di kamar, catatan kuliahku terbuka di bab yang sudah dua kali kutunda, dan UTS sembilan hari lagi. → 16332

**16332** ĀYÍ: 来，坐。会包吗？ *(Lái, zuò. Huì bāo ma? — "Sini, duduk. Bisa membungkus?")* → 16333

**16333** `[JIKA LP >= @lp_tier1]` → 16334, selain itu → 16335

**16334** Aku mengerti seluruh kalimatnya. Jawabannya: tidak bisa. Dia sudah menarik satu kursi keluar, dan melihat nampan kedua itu, siapa pun yang duduk di sana baru akan berdiri lagi sore nanti. → 16336

**16335** Aku menangkap 坐, duduk. Sisanya dijelaskan oleh tangannya: selembar kulit, sesendok isi, jepit. Dia sudah menarik satu kursi keluar, dan melihat nampan kedua itu, siapa pun yang duduk di sana baru akan berdiri lagi sore nanti. → 16336

### ▸ PILIHAN (16336)

| Opsi | Teks | Syarat | Efek | Flag | Lanjut |
|---|---|---|---|---|---|
| 16330 | [Duduk dan bantu Āyí membungkus] | selalu | `APPLY_ACTIVITY:AK-04; CONSUME_SLOT_ON_COMPLETE` | `lb21_pangsit` | 16337 |
| 16331 | [Naik lagi, kerjakan bab yang tertunda] | selalu | `APPLY_ACTIVITY:AK-03:focus=AT; CONSUME_SLOT_ON_COMPLETE` | `lb21_belajar` | 16341 |
| 16332 | [Isi termos saja] | selalu | netral | `lb21_lewat` | 16345 |

**16337** Sebelum menyentuh apa pun, aku mengetik di ponsel dan membaca hasilnya keras-keras. "里面有猪肉吗？有没有猪油？" *(Lǐmiàn yǒu zhūròu ma? Yǒu méiyǒu zhūyóu? — "Di dalamnya ada daging babi? Ada lemak babi?")* → 16338

**16338** ĀYÍ: "都没有。韭菜鸡蛋，花生油。" *(Dōu méiyǒu. Jiǔcài jīdàn, huāshēngyóu. — "Dua-duanya tidak ada. Kucai telur, minyak kacang.")* Dia mengikuti arah mataku ke panci listrik di belakangnya. "这个锅只煮过鸡蛋。" *(Zhège guō zhǐ zhǔ guo jīdàn. — "Panci ini cuma pernah dipakai merebus telur.")* → 16339

**16339** Pangsit pertamaku rebah. "馅儿多了。" *(Xiànr duō le. — "Isinya kebanyakan.")* Aku mengulang kalimat itu sampai nadanya dia terima. Sambil melipat dia bertanya di rumah biasanya masak apa. Kata yang tidak kutemukan kugambar di tepung. → 16340

**16340** Di panci, pangsit buatanku gampang dikenali: yang isinya lepas. Dia menyendok semuanya untukku. Waktu aku akhirnya naik, bab tadi masih terbuka di halaman yang sama, dan sekarang ada bekas tepung di sudutnya. → selesai

**16341** Aku menunjuk ke lantai atas. "要考试了。" *(Yào kǎoshì le. — "Sebentar lagi ujian.")* Dia mengibaskan tangannya yang bertepung, menyuruhku cepat naik. → 16342

**16342** ĀYÍ: 学习要紧。 *(Xuéxí yàojǐn. — "Belajar lebih penting.")* → 16343

**16343** Aku membaca bab itu dari awal, pelan, dengan pensil. Di halaman ketiga baru ketahuan apa yang membuatku menundanya: satu definisi yang dulu kusalin tanpa kupahami. Sesudah itu sisanya lebih lancar. → 16344

**16344** Sore baru aku ingat termosku masih kosong. Di lobi, mejanya sudah dilap. Buku catatan kembali ke tempatnya, dan kursi yang tadi ditarik sudah didorong masuk. → selesai

**16345** "谢谢阿姨。" *(Xièxie āyí. — "Terima kasih, Bi.")* Aku menunjuk termosku. Dia mengangguk dan mengambil selembar kulit lagi. Termosku penuh dalam satu menit. Waktu aku lewat lagi, kursi yang tadi ditarik sudah dipakai untuk menaruh nampan. → selesai

---

## 1484 — HARI 42 SIANG: DUA KURSI

| Field | Nilai |
|---|---|
| Prioritas / ulang | 52 / `ONCE` |
| Syarat | `DAY == 42` |
| Hari | Minggu, berawan |
| Node awal | 16350 |

**16350** Minggu, pukul setengah dua belas lewat. Langit di balik kaca kantin putih rata, dan separuh asrama rupanya turun makan pada menit yang sama. → 16351

**16351** Rencanaku sudah jadi sejak pagi: makan, lalu membuka catatan kuliah yang kubawa di tas. Satu-satunya meja kosong ada di sebelah tiang. Kursinya satu. → 16352

**16352** `[JIKA GX:102 >= @companion_min_guanxi]` → 16353, selain itu → 16354

**16353** HAORAN (TONGXIN): lunch at 12? the halal noodle place, east gate. its 2 for 1 and the coupon dies at 2. also i remembered lunch. by myself. kind of a big deal → 16354

**16354** `[JIKA GX:103 >= @companion_min_guanxi]` → 16355, selain itu → 16356

**16355** YANG MEI (TONGXIN): Selamat siang. Aku ke kantin utara jam dua belas. Di loket halalnya hari ini ada telur tomat. Siangku jarang kosong, tapi hari ini kosong. Kamu mau ikut? → 16356

**16356** `[JIKA GX:102 >= @companion_min_guanxi && GX:103 >= @companion_min_guanxi]` → 16357, selain itu → 16358

**16357** Dua pesan, selisih sebelas detik, dua-duanya jam dua belas. Gerbang timur dan kantin utara ada di dua ujung kampus. Aku pernah menjalani jaraknya: dua puluh menit, kalau tidak berhenti. → 16359

**16358** Nampanku masih kosong. Rombongan bertiga dan berempat mendekati meja di sebelah tiang itu, menghitung kursinya, lalu pergi lagi. Tali tasku ditarik turun oleh catatan yang belum kubuka hari ini. → 16359

### ▸ PILIHAN (16359)

| Opsi | Teks | Syarat | Efek | Flag | Lanjut |
|---|---|---|---|---|---|
| 16350 | [Ke gerbang timur, makan dengan Haoran] | `GX:102 >= @companion_min_guanxi && GX:103 >= @companion_min_guanxi` | `APPLY_ACTIVITY:SO-01:npc=102; CONSUME_SLOT_ON_COMPLETE` | `mn42_haoran` | 16360 |
| 16351 | [Ke gerbang timur, makan dengan Haoran] | `GX:102 >= @companion_min_guanxi && !(GX:103 >= @companion_min_guanxi)` | `APPLY_ACTIVITY:SO-01:npc=102; CONSUME_SLOT_ON_COMPLETE` | `mn42_haoran` | 16361 |
| 16352 | [Ke kantin utara, makan dengan Yang Mei] | `GX:102 >= @companion_min_guanxi && GX:103 >= @companion_min_guanxi` | `APPLY_ACTIVITY:SO-01:npc=103; CONSUME_SLOT_ON_COMPLETE` | `mn42_yangmei` | 16363 |
| 16353 | [Ke kantin utara, makan dengan Yang Mei] | `GX:103 >= @companion_min_guanxi && !(GX:102 >= @companion_min_guanxi)` | `APPLY_ACTIVITY:SO-01:npc=103; CONSUME_SLOT_ON_COMPLETE` | `mn42_yangmei` | 16364 |
| 16354 | [Tetap pada rencana: makan cepat, lalu belajar] | `(GX:102 >= @companion_min_guanxi \|\| GX:103 >= @companion_min_guanxi) && !(GX:102 >= @companion_min_guanxi && GX:103 >= @companion_min_guanxi)` | `APPLY_ACTIVITY:AK-03:focus=AT; CONSUME_SLOT_ON_COMPLETE` | `mn42_belajar` | 16366 |
| 16355 | [Makan cepat, lalu belajar di perpustakaan] | `!(GX:102 >= @companion_min_guanxi \|\| GX:103 >= @companion_min_guanxi)` | `APPLY_ACTIVITY:AK-03:focus=AT; CONSUME_SLOT_ON_COMPLETE` | `mn42_belajar` | 16367 |
| 16356 | [Makan cepat, lalu istirahat di kamar] | `!(GX:102 >= @companion_min_guanxi \|\| GX:103 >= @companion_min_guanxi)` | `APPLY_ACTIVITY:PU-02; CONSUME_SLOT_ON_COMPLETE` | `mn42_kamar` | 16368 |
| 16358 | [Duduk di sebelah tiang dan makan dulu] | selalu | netral | `mn42_lewat` | 16369 |

**16360** Kutulis kepada Yang Mei bahwa siang ini aku sudah diajak makan di luar. "Baik. Selamat makan," balasnya. Pukul dua belas lewat sedikit masuk satu lagi: "Aku telanjur mengambil dua pasang sumpit. Yang satu sudah kukembalikan." → 16361

**16361** Haoran baru muncul pukul satu lewat empat puluh, dua puluh menit sebelum kuponnya mati. Kancing jaketnya meleset satu lubang. Kami makan di bangku depan kedai, mangkuk di pangkuan. Catatan kuliahku tetap di dalam tas, di bawah bangku. → 16362

**16362** LI HAORAN: The alarm worked! It went off and everything. It says EAT. I just, like, turned it off and kept typing. *(Dia tidak meletakkan sumpitnya sekali pun sampai mangkuk itu kosong.)* → selesai

**16363** Kutulis kepada Haoran bahwa siang ini aku sudah diajak makan di kantin. "all good!!" balasnya, sebelum aku sempat menurunkan ponsel. Lalu satu lagi: "ill just eat at my desk. probably" → 16364

**16364** Pukul dua belas tepat, di kantin utara, Yang Mei sudah duduk di depan dua nampan yang sejajar. Bubur di sisinya, telur tomat di tengah. Tasku kutaruh di bawah meja, berikut catatan yang tadinya mau kubuka siang ini. → 16365

**16365** YANG MEI: Telur tomatnya lumayan. Punya ibuku lebih asam. *(Dengan sumpit yang belum dipakai, dia memindahkan potongan telur terbesar ke piringku, lalu sibuk merapikan serbet yang sudah rapi.)* → selesai

**16366** Ajakan itu kubalas dengan alasan yang sebenarnya: belajar. Jawabannya cepat dan ramah, tanpa satu pun pertanyaan. Aku membacanya dua kali, mencari nada kecewa. Kalaupun ada, disimpannya rapi. → 16367

**16367** Kursi pojok di perpustakaan kosong. Aku membuka bab delapan dan terus berjalan sampai penjaga menyalakan lampu meja satu per satu. Di tengah halaman aku mencoba mengingat makan siangku tadi apa. Kepalaku minta tidur. Kuberi air putih. → selesai

**16368** Kamar di siang hari sunyi, tirainya separuh tertutup. Aku berbaring dengan niat lima menit. Waktu kubuka mata, teh yang kuseduh sebelum berbaring sudah dingin, dan catatanku masih di dalam tas, di halaman yang sama dengan tadi pagi. → selesai

**16369** Kursi di sebelah tiang itu akhirnya milikku. Nasinya habis lebih cepat daripada antreannya. Ponsel kutaruh telungkup di samping piring, dan jam dinding kantin melewati angka dua belas tanpa bunyi. Seseorang sudah menatap kursiku. Siangnya sendiri masih utuh. → selesai

---

## 1485 — HARI 43 SIANG: BELUM RAPI

| Field | Nilai |
|---|---|
| Prioritas / ulang | 52 / `ONCE` |
| Syarat | `DAY == 43` |
| Hari | Senin, cerah |
| Node awal | 16370 |

**16370** Senin siang, cerah. Kuliah pagi sudah selesai dan aku belum makan. Pemeriksaan proyek yang kedua hari Rabu. Di catatan ponselku masih ada satu bagian yang kutandai *belum rapi*. → 16371

**16371** `[JIKA GX:104 >= @companion_min_guanxi]` → 16372, selain itu → 16375

**16372** Edelweiss lewat memeluk papan lipat yang hampir setinggi dirinya. Di dekat tangga masih ada satu papan lagi dan dua kardus spanduk, sisa stan kegiatan mahasiswa. Orang-orang menepi memberinya jalan, lalu berjalan lagi. → 16373

**16373** EDELWEISS: Eh, Dev! Nggak usah, nggak usah, aku bisa kok. Tinggal tiga kali lagi. Yang lain masih ada kelas. → 16374

**16374** Aku belum menawarkan apa-apa. Tali tote bag-nya sudah merosot ke siku, dan gudang kegiatan ada di ujung lain kampus. Kalau aku ikut, siang ini habis di jalan itu. → 16376

**16375** Bahuku berat sejak bangun tadi. Di kelas aku menulis satu baris yang sama dua kali, dan baru sadar waktu papannya sudah dihapus. Perpustakaan ada di kiri, asrama di kanan. Siang ini cuma cukup untuk satu arah. → 16376

### ▸ PILIHAN (16376)

| Opsi | Teks | Syarat | Efek | Flag | Lanjut |
|---|---|---|---|---|---|
| 16370 | [Angkat papan yang satu lagi, temani Edelweiss] | `GX:104 >= @companion_min_guanxi` | `APPLY_ACTIVITY:SO-01:npc=104; CONSUME_SLOT_ON_COMPLETE` | `mn43_edel` | 16377 |
| 16371 | [Pulang ke asrama dan tidur sebentar] | `!(GX:104 >= @companion_min_guanxi)` | `APPLY_ACTIVITY:PU-02; CONSUME_SLOT_ON_COMPLETE` | `mn43_istirahat` | 16380 |
| 16372 | [Ke perpustakaan, selesaikan bagian yang belum rapi] | selalu | `APPLY_ACTIVITY:AK-03:focus=AP; CONSUME_SLOT_ON_COMPLETE` | `mn43_proyek` | 16382 |
| 16373 | [Simpan ponsel, belum memutuskan] | selalu | netral | `mn43_tunda` | 16387 |

**16377** Aku mengangkat papan yang satu lagi dan berjalan duluan ke arah gudang. Di belakangku ada jeda, lalu langkah kecil yang menyusul. Yang mestinya empat kali jalan selesai dalam dua. → 16378

**16378** Kantin sudah sepi waktu kami sampai. Di loket halal tinggal ada tumis buncis dan nasi yang mulai kering di pinggirnya. Edelweiss sudah membawa dua mangkuk sup dari loket yang sama ke meja sebelum aku selesai mengambil sumpit. → 16379

**16379** EDELWEISS: "Rabu kamu ada pemeriksaan, kan? Tuh. Makanya tadi aku bilang nggak usah." Dia menukar mangkuk supku dengan mangkuknya yang lebih penuh. Aku meminumnya supaya tidak perlu menjawab. Di ponselku, bagian itu masih bertanda *belum rapi*. → selesai

**16380** Aku menarik tirai dan menaruh ponsel dengan layar ke bawah. Di koridor ada yang menyeret sandal, lalu berhenti. Setelah itu aku tidak mendengar apa-apa lagi. → 16381

**16381** Waktu aku bangun, garis cahaya di lantai sudah pindah ke kaki meja. Bahuku lebih ringan. Laptopku masih tertutup, dan bagian yang belum rapi masih persis seperti sebelum aku tidur. → selesai

**16382** `[JIKA GX:104 >= @companion_min_guanxi]` → 16383, selain itu → 16385

**16383** EDELWEISS: Iya, sana, sana! Kamu kan juga ada yang harus dikerjain. Ini tinggal dikit, kok. → 16384

**16384** Di perpustakaan, bagian itu kuubah dan kujalankan ulang sampai orang lain bisa membacanya tanpa aku di sebelahnya. Dari jendela, Edelweiss lewat memeluk kardus, kembali dengan tangan kosong, lalu lewat lagi dengan kardus yang lain. Aku menghitungnya tanpa sengaja. → selesai

**16385** Aku mengambil meja dekat colokan. Bagian itu kuubah sedikit, kujalankan ulang, kuubah lagi, sampai orang lain bisa membacanya tanpa aku di sebelahnya. Tandanya di ponsel kuhapus. → 16386

**16386** Menjelang sore aku menguap sampai mataku berair. Bahuku masih berat, dan makan siangku akhirnya sebungkus roti yang kumakan sambil berdiri di luar pintu. → selesai

**16387** `[JIKA GX:104 >= @companion_min_guanxi]` → 16388, selain itu → 16389

**16388** "Hati-hati," kataku. Edelweiss mengacungkan jempol dari balik papan, dan papan itu langsung miring. Dia membetulkannya dengan lutut, lalu berjalan lagi. Jam makan siang belum lewat. → selesai

**16389** Aku memasukkan ponsel ke saku tanpa mengubah apa-apa. Tanda *belum rapi* itu ikut masuk, dan bahuku tetap berat. Jam makan siang belum lewat. → selesai

---

## 1486 — HARI 48 MALAM: DUA LAYAR

| Field | Nilai |
|---|---|
| Prioritas / ulang | 57 / `ONCE` |
| Syarat | `DAY == 48 && !FLAG:forced_activity_SO-05 && !FLAG:forced_activity_SO-06` |
| Hari | Sabtu, cerah |
| Node awal | 16390 |

**16390** Sabtu malam. Grup keluarga ramai sejak sore. Di Blitar orang-orang sedang kumpul di rumah kami, dan yang sampai ke ponselku cuma potongannya: tikar yang digelar, sandal yang menumpuk di teras. → 16391

**16391** IBU (TONGXIN): Dek, nanti Ibu telepon ya, jam tujuh sini, jam delapan sana. Mumpung kumpul semua. HP Bapak sudah disandarkan di kaleng kerupuk. → 16392

**16392** `[JIKA GX:103 >= @companion_min_guanxi]` → 16393, selain itu → 16395

**16393** YANG MEI (TONGXIN): Selamat malam. Jam delapan aku lari di lapangan, lima putaran. Besok ramalannya badai, jadi aku ingin lari selagi langitnya begini. Kalau kamu mau ikut, pakai sepatu yang benar. → 16394

**16394** Pesannya muncul di laptop. Di ponsel, orang-orang sudah berebut tempat di depan kaleng kerupuk. Dua layar, jam yang sama, dan panggilan keluarga tidak pernah selesai sebelum baterai seseorang habis. → 16396

**16395** Di layar satunya, laptopku, latihan soal UAS terbuka sejak magrib. Ujian pertama enam hari lagi. Nomor empat belum mau selesai, dan jam delapan biasanya jam kepalaku paling mau bekerja. Panggilan keluarga tidak pernah selesai sebelum baterai seseorang habis. → 16396

### ▸ PILIHAN (16396)

| Opsi | Teks | Syarat | Efek | Flag | Lanjut |
|---|---|---|---|---|---|
| 16390 | [Angkat telepon dari Blitar] | `GX:103 >= @companion_min_guanxi` | `APPLY_ACTIVITY:PU-04; CONSUME_SLOT_ON_COMPLETE` | `mn48_keluarga` | 16397 |
| 16391 | [Angkat telepon dari Blitar] | `!(GX:103 >= @companion_min_guanxi)` | `APPLY_ACTIVITY:PU-04; CONSUME_SLOT_ON_COMPLETE` | `mn48_keluarga` | 16398 |
| 16392 | [Pakai sepatu, turun ke lapangan] | `GX:103 >= @companion_min_guanxi` | `APPLY_ACTIVITY:SO-06:npc=103; CONSUME_SLOT_ON_COMPLETE` | `mn48_yangmei` | 16481 |
| 16393 | [Selesaikan latihan soal UAS] | `!(GX:103 >= @companion_min_guanxi)` | `APPLY_ACTIVITY:AK-03:focus=AT; CONSUME_SLOT_ON_COMPLETE` | `mn48_belajar` | 16483 |
| 16394 | [Senyapkan dulu dua-duanya] | selalu | netral | `mn48_senyap` | 16484 |

**16397** Kutulis kepada Yang Mei bahwa malam ini keluargaku menelepon. "Baik. Salam untuk ibumu," balasnya. Lalu satu lagi, pukul delapan kurang dua: "Lapangannya kosong. Aku mulai, ya." → 16398

**16398** Layarnya penuh dahi. Ponsel di Blitar berpindah dari tangan ke tangan, dan setiap orang menanyakan hal yang sama: sudah makan belum. Aku menjawab semuanya seolah baru sekali ditanya. → 16399

**16399** IBU: Bapakmu mau ngomong, tapi malu, banyak orang. *(Di belakangnya Bapak mengangkat sepotong peyek ke arah kamera, lama sekali, seperti orang menunjukkan barang bukti.)* → 16480

**16480** Panggilannya ditutup tiga kali karena selalu ada yang belum pamit. Sesudah itu kamarku terasa sunyi sekali. Laptop di sebelahku sudah lama gelap sendiri, dengan semua yang tadi terbuka di dalamnya. → selesai

**16481** Kutulis di grup keluarga bahwa malam ini aku diajak olahraga. "Iya, sana, biar sehat," balas Ibu. Lalu sebuah foto: ponsel Bapak, masih bersandar di kaleng kerupuk, menghadap tikar yang penuh orang. → 16482

**16482** YANG MEI: Napasmu terlalu cepat. Hitung empat langkah, baru buang. *(Lampu lapangan hanya menyala separuh. Dia sendiri belum berkeringat. Di putaran keempat dia menengok ke langit yang bersih, lebih lama daripada yang perlu.)* → selesai

**16483** Kutulis di grup bahwa malam ini aku belajar. "Iya, yang penting ujiannya," balas Ibu, disusul foto ponsel Bapak yang masih bersandar di kaleng kerupuk. Nomor empat selesai lewat pukul sepuluh. Jawabannya ternyata pendek. → selesai

**16484** Ponsel kusenyapkan, laptop kututup. Yang tersisa di kaca jendela cuma bayanganku dan lampu gedung seberang. Belum jam delapan. Di Blitar pasti ada yang sedang membetulkan letak kaleng kerupuk itu. → selesai

---

## 1487 — HARI 52 MALAM: DUA TUMPUKAN

| Field | Nilai |
|---|---|
| Prioritas / ulang | 52 / `ONCE` |
| Syarat | `DAY == 52 && !FLAG:forced_activity_SO-05 && !FLAG:forced_activity_SO-06` |
| Hari | Rabu, cerah |
| Node awal | 16485 |

**16485** UAS mulai lusa. Di ujung koridor, orang menghafal sambil mengantre air panas. → 16486

**16486** Di mejaku ada dua tumpukan: materi kuliah dan kartu kosakata. Tebalnya sama. Aku sudah merapikan keduanya tiga kali, dan sejauh ini cuma itu kemajuanku. → 16487

**16487** `[JIKA GX:102 >= @companion_min_guanxi]` → 16488, selain itu → 16489

**16488** HAORAN (TONGXIN): yo. lab. we're 4, need a 5th. just one game. (its never one game.) (but like. one game) → 16489

**16489** `[JIKA GX:104 >= @companion_min_guanxi]` → 16490, selain itu → 16491

**16490** EDELWEISS (TONGXIN): Aku di perpus lantai 2, meja yang deket jendela. Kursi sebelah kosong, kali aja kamu lewat. Nggak usah dibales 🐱 → 16491

**16491** Pukul tujuh lewat. Satu malam cukup untuk satu hal. Aku sudah mencoba menghitungnya dengan cara lain, dan hasilnya tetap satu. → 16492

### ▸ PILIHAN (16492)

| Opsi | Teks | Syarat | Efek | Flag | Lanjut |
|---|---|---|---|---|---|
| 16485 | [Ke lab, ikut main dengan Haoran] | `GX:102 >= @companion_min_guanxi && GX:104 >= @companion_min_guanxi` | `APPLY_ACTIVITY:SO-05:npc=102; CONSUME_SLOT_ON_COMPLETE` | `mn52_haoran` | 16493 |
| 16486 | [Ke lab, ikut main dengan Haoran] | `GX:102 >= @companion_min_guanxi && !(GX:104 >= @companion_min_guanxi)` | `APPLY_ACTIVITY:SO-05:npc=102; CONSUME_SLOT_ON_COMPLETE` | `mn52_haoran` | 16494 |
| 16487 | [Ke perpustakaan, ke kursi dekat jendela] | `GX:102 >= @companion_min_guanxi && GX:104 >= @companion_min_guanxi` | `APPLY_ACTIVITY:SO-04:npc=104; CONSUME_SLOT_ON_COMPLETE` | `mn52_edel` | 16495 |
| 16488 | [Ke perpustakaan, ke kursi dekat jendela] | `GX:104 >= @companion_min_guanxi && !(GX:102 >= @companion_min_guanxi)` | `APPLY_ACTIVITY:SO-04:npc=104; CONSUME_SLOT_ON_COMPLETE` | `mn52_edel` | 16496 |
| 16489 | [Buka materi kuliah, belajar sendiri] | `!(GX:102 >= @companion_min_guanxi && GX:104 >= @companion_min_guanxi)` | `APPLY_ACTIVITY:AK-03:focus=AT; CONSUME_SLOT_ON_COMPLETE` | `mn52_sendiri` | 16497 |
| 16490 | [Ambil kartu kosakata] | `!(GX:102 >= @companion_min_guanxi \|\| GX:104 >= @companion_min_guanxi)` | `APPLY_ACTIVITY:AK-04; CONSUME_SLOT_ON_COMPLETE` | `mn52_kosakata` | 16498 |
| 16491 | [Tutup dulu dua-duanya] | selalu | netral | `mn52_tutup` | 16499 |

**16493** Kutulis kepada Edelweiss bahwa malam ini aku tidak lewat. "Kan udah kubilang nggak usah dibales," jawabnya. Lalu sebuah foto: kursi kosong itu, dengan satu permen karamel di dudukannya. "Buat siapa aja yang lewat." → 16494

**16494** LI HAORAN: See? One game. *(Ini yang ketiga. Di sebelah laptopnya ada dua kaleng kopi kosong, dan dia menguap ke arah tembok supaya tidak kelihatan. Di kamar, dua tumpukanku masih setebal tadi.)* → selesai

**16495** Kutulis kepada Haoran bahwa malam ini aku belajar. "np np," balasnya. "we'll play with 4. thats just hard mode" → 16496

**16496** EDELWEISS: Aku nggak nungguin, ya. Mejanya aja yang kelebaran. *(Dia menggeser stabilonya supaya bukuku muat. Dua jam kemudian catatanku baru maju tiga halaman, tapi semuanya berwarna. Kartu kosakataku tertinggal di kamar.)* → selesai

**16497** Materi kuliah menang. Kepada siapa pun yang bertanya malam ini, jawabanku satu kata: belajar. Aku mengerjakannya dari depan sampai ke bagian yang kemarin kulompati, dan kali ini kubaca. Kartu kosakata tidak tersentuh sama sekali. → selesai

**16498** Kartu kosakata menang. 复习 *(fùxí — "mengulang pelajaran")*: aku mengulang kata "mengulang" sampai bunyinya berhenti terasa asing. Tumpukan satunya kubalik, supaya judul babnya tidak menghadap ke arahku. → selesai

**16499** Kedua tumpukan kututup dengan jaket. Dari jendela aku menghitung lampu perpustakaan yang masih menyala, lalu berhenti, karena menghitung juga terasa seperti belajar. Malamnya masih ada. → selesai
