-- ============================================================================
-- Seed Event MINOR HARI 31-60 (Event 1470-1483)
-- Naskah verbatim dari Assets/AgentDocs/Events/ev147x_minor_hari31_60.md
-- Rentang ID: node 16000-16209, option 16000-16209, event_id 1470-1483
-- Idempoten: aman dijalankan berulang kali.
-- ============================================================================

DELETE FROM tbl_dialogue_options WHERE option_id BETWEEN 16000 AND 16209 OR node_id BETWEEN 16000 AND 16209;
DELETE FROM tbl_dialogue_nodes WHERE node_id BETWEEN 16000 AND 16209;

INSERT INTO tbl_dialogue_nodes (
    node_id, dialogue_id, dialogue_code, speaker_name, dialogue_text, character_sprite_path,
    next_dialogue_id, has_options, npc_id, req_language, req_etiquette, priority,
    condition_expr, alt_next_node_id, bg_texture
) VALUES
-- ==================== 1470 HARI 33 PAGI: HUJAN SEBELUM KULIAH (16000-16014) ====================
(16000, 16000, 'EV1470_01', '', 'Hujannya datang tiba-tiba. Di tangga asrama, deretan mahasiswa membuka payung seperti kelopak.', '', 16001, 0, 0, 0, 0, 10, '', 0, ''),
(16001, 16001, 'EV1470_02', '', 'Aku tidak punya payung. Kuliah mulai dua puluh menit lagi, dan gedungnya tujuh menit berjalan kaki. Seseorang di sampingku bergumam, "带伞了吗？" *(Dài sǎn le ma? — "Bawa payung?")*, bukan padaku.', '', 16002, 0, 0, 0, 0, 10, '', 0, ''),
(16002, 16002, 'EV1470_CH', '', '', '', 0, 1, 0, 0, 0, 10, '', 0, ''),
(16003, 16003, 'EV1470_A1', '', 'Aku menarik tas ke atas kepala dan berlari. Aku tiba dengan sepatu yang berbunyi setiap melangkah, dan tidak ada yang menertawakan. Beberapa orang menatapku seperti sedang membaca cerita yang pernah mereka alami.', '', 0, 0, 0, 0, 0, 10, '', 0, ''),
(16004, 16004, 'EV1470_B1', 'Edelweiss (WeChat)', 'Aku di lobi! Sini, payungnya cukup buat dua 🌂', 'Assets/Character/Edelweiss/Edelweiss.png', 16005, 0, 104, 0, 0, 10, '', 0, ''),
(16005, 16005, 'EV1470_B2', '', 'Kami berjalan berdekatan di bawah payung sempit itu, dan sepanjang jalan dia sibuk menjaga agar bahuku tidak basah.', 'Assets/Character/Edelweiss/Edelweiss.png', 0, 0, 104, 0, 0, 10, '', 0, ''),
(16006, 16006, 'EV1470_C1', '', 'Aku berdiri di bawah atap tangga. Hujan tidak berhenti. Aku terlambat sepuluh menit, dan Xiang Bai hanya melirik ke arah kursi kosong tanpa berkata apa-apa.', '', 0, 0, 0, 0, 0, 10, '', 0, ''),

-- ==================== 1471 HARI 38 SIANG: KANTIN PENUH (16015-16029) ====================
(16015, 16015, 'EV1471_01', '', 'Hujan membuat semua orang memilih kantin. Antrean di loket halal mengular sampai ke pintu. Di dinding, papan menu bertuliskan angka dan karakter yang kukenali setengahnya. Penjual di loket tidak punya waktu untuk mengulang.', '', 16016, 0, 0, 0, 0, 10, '', 0, ''),
(16016, 16016, 'EV1471_02', 'Penjual Kantin', '要什么？快点！ *(Yào shénme? Kuài diǎn! — "Mau apa? Cepat!")*', '', 16017, 0, 0, 0, 0, 10, '', 0, ''),
(16017, 16017, 'EV1471_R1', '', '', '', 16018, 0, 0, 0, 0, 10, 'LP >= @lp_tier1', 16019, ''),
(16018, 16018, 'EV1471_LP', '', 'Aku menunjuk nama hidangan dan mengucapkannya dengan jelas. Penjual mengangguk dan sudah beralih ke orang berikutnya. Aku menemukan kursi kosong sebelum nasiku dingin.', '', 0, 0, 0, 0, 0, 10, '', 0, ''),
(16019, 16019, 'EV1471_CH', '', '', '', 0, 1, 0, 0, 0, 10, '', 0, ''),
(16020, 16020, 'EV1471_A1', '', 'Aku menunjuk foto sebuah mangkuk. Penjual menciduk tanpa bertanya apa-apa. Isinya bukan yang kuharapkan, tapi halal, dan hangat.', '', 0, 0, 0, 0, 0, 10, '', 0, ''),
(16021, 16021, 'EV1471_B1', '', 'Aku melihat satu wajah yang kukenal dua baris di depan. Dia memesan untukku dengan satu kalimat panjang yang tidak kumengerti sepenuhnya, lalu menyodorkan nampan.', '', 0, 0, 0, 0, 0, 10, '', 0, ''),
(16022, 16022, 'EV1471_C1', '', 'Aku keluar dari antrean. Roti dan susu lebih mudah daripada kalimat yang tidak kupahami.', '', 0, 0, 0, 0, 0, 10, '', 0, ''),

-- ==================== 1472 HARI 44 MALAM: CUCIAN TIDAK KERING (16030-16044) ====================
(16030, 16030, 'EV1472_01', '', 'Hujan sudah tiga hari bergantian dengan mendung. Di balkon, bajuku masih menggantung dan terasa seperti dicelupkan ke air. Dari balkon sebelah, suara seseorang: "晾不干啊。" *(Liàng bù gān a. — "Tidak kering-kering.")*', '', 16031, 0, 0, 0, 0, 10, '', 0, ''),
(16031, 16031, 'EV1472_02', '', 'Di pintu kamar mandi ada rak lipat kecil bertuliskan 公用. *(Gōngyòng — "Milik bersama.")* Isinya penuh kaus kaki yang bukan punyaku.', '', 16032, 0, 0, 0, 0, 10, '', 0, ''),
(16032, 16032, 'EV1472_CH', '', '', '', 0, 1, 0, 0, 0, 10, '', 0, ''),
(16033, 16033, 'EV1472_A1', '', 'Aku menyelipkan bajuku di antara baju orang lain. Rak itu berderit pelan dan tidak ada yang protes.', '', 0, 0, 0, 0, 0, 10, '', 0, ''),
(16034, 16034, 'EV1472_B1', '', 'Aku memasang kipas angin kecil menghadap jemuran. Dengungnya menemaniku sampai larut. Pagi harinya baju itu hampir kering.', '', 0, 0, 0, 0, 0, 10, '', 0, ''),

-- ==================== 1473 HARI 49 PAGI: MINGGU HUJAN (16045-16059) ====================
(16045, 16045, 'EV1473_01', '', 'Minggu pagi. Hujan turun pelan di luar jendela dan asrama masih tidur.', '', 16046, 0, 0, 0, 0, 10, '', 0, ''),
(16046, 16046, 'EV1473_02', '', 'Di dekat tangga, bibi asrama sedang mengepel. Dia menaruh papan kuning kecil di lantai yang basah: *小心地滑.* *(Xiǎoxīn dì huá — "Hati-hati, lantai licin.")*', '', 16047, 0, 0, 0, 0, 10, '', 0, ''),
(16047, 16047, 'EV1473_R1', '', '', '', 16048, 0, 0, 0, 0, 10, 'LP >= @lp_tier1', 16049, ''),
(16048, 16048, 'EV1473_LP', '', 'Aku membaca papan itu dalam satu kedipan dan melangkah di sisi yang kering.', '', 16050, 0, 0, 0, 0, 10, '', 0, ''),
(16049, 16049, 'EV1473_NOLP', '', 'Aku mengenali gambar orang yang terpeleset di papan itu. Itu cukup.', '', 16050, 0, 0, 0, 0, 10, '', 0, ''),
(16050, 16050, 'EV1473_CH', '', '', '', 0, 1, 0, 0, 0, 10, '', 0, ''),
(16051, 16051, 'EV1473_A1', '', 'Aku menunduk dan mengucapkan 辛苦了. Bibi itu tersenyum lebar, lalu menyodorkan sepotong permen jahe dari saku celemeknya tanpa berkata apa-apa.', '', 0, 0, 0, 0, 0, 10, '', 0, ''),
(16052, 16052, 'EV1473_B1', '', 'Aku berjinjit melewati lantai itu. Di belakangku suara pel terus bergerak pelan.', '', 0, 0, 0, 0, 0, 10, '', 0, ''),

-- ==================== 1474 HARI 53 SIANG: PAYUNG HILANG (16060-16074) ====================
(16060, 16060, 'EV1474_01', '', 'Hujan turun lagi. Di rak payung di depan pintu, payung-payung disusun seperti barisan tentara. Aku tidak menemukan payungku. Seseorang pasti mengambilnya, atau aku lupa meletakkannya di tempat lain.', '', 16061, 0, 0, 0, 0, 10, '', 0, ''),
(16061, 16061, 'EV1474_R1', '', '', '', 16062, 0, 0, 0, 0, 10, 'KNOWN:102 && DONE:1130', 16064, ''),
(16062, 16062, 'EV1474_HR1', 'Haoran', 'Oh no. Is it the blue one? I think I took... no, mine is black. Sorry. Take mine, I''ll find it.', 'Assets/Character/Li Haoran/Li Haoran.png', 16063, 0, 102, 0, 0, 10, '', 0, ''),
(16063, 16063, 'EV1474_HR2', '', 'Dia menyodorkan payung hitam itu seolah-olah dia yang kehilangan.', 'Assets/Character/Li Haoran/Li Haoran.png', 16065, 0, 102, 0, 0, 10, '', 0, ''),
(16064, 16064, 'EV1474_ELSE', '', 'Aku berdiri di pintu dan menghitung langkah sampai halte.', '', 16065, 0, 0, 0, 0, 10, '', 0, ''),
(16065, 16065, 'EV1474_CH', '', '', '', 0, 1, 0, 0, 0, 10, '', 0, ''),
(16066, 16066, 'EV1474_A1', '', 'Payung itu terlalu besar. Aku mengembalikannya sebelum UAS, dan dia lupa bahwa dia pernah meminjamkannya.', 'Assets/Character/Li Haoran/Li Haoran.png', 0, 0, 102, 0, 0, 10, '', 0, ''),
(16067, 16067, 'EV1474_B1', '', 'Payung transparan seharga beberapa yuan. Aku menyimpannya di tas, dan sejak itu aku selalu punya payung.', '', 0, 0, 0, 0, 0, 10, '', 0, ''),
(16068, 16068, 'EV1474_C1', '', 'Aku basah, tapi aku tiba. Besok adalah hari pertama ujian, dan aku tidak ingin sakit.', '', 0, 0, 0, 0, 0, 10, '', 0, ''),

-- ==================== 1475 HARI 57 MALAM: PETIR (16075-16089) ====================
(16075, 16075, 'EV1475_01', '', 'Petir pertama datang pukul sembilan lewat sedikit. Tidak keras, tapi jendela bergetar.', '', 16076, 0, 0, 0, 0, 10, '', 0, ''),
(16076, 16076, 'EV1475_R1', '', '', '', 16077, 0, 0, 0, 0, 10, 'GX:103 >= @companion_min_guanxi', 16080, ''),
(16077, 16077, 'EV1475_YM1', '', 'Ponselku menyala hampir bersamaan.', 'Assets/Character/Yang Mei/Yang Mei.png', 16078, 0, 103, 0, 0, 10, '', 0, ''),
(16078, 16078, 'EV1475_YM2', 'Yang Mei (WeChat)', '……\n打雷了。 *(Dǎ léi le. — "Petir.")*', 'Assets/Character/Yang Mei/Yang Mei.png', 16079, 0, 103, 0, 0, 10, '', 0, ''),
(16079, 16079, 'EV1475_YM3', '', 'Dia tidak menulis lebih dari itu. Aku tahu dia tidak akan.', 'Assets/Character/Yang Mei/Yang Mei.png', 16080, 0, 103, 0, 0, 10, '', 0, ''),
(16080, 16080, 'EV1475_CH', '', '', '', 0, 1, 0, 0, 0, 10, '', 0, ''),
(16081, 16081, 'EV1475_A_PASS1', 'Yang Mei (WeChat)', '……谢谢。我没事。 *(……Xièxie. Wǒ méi shì. — "……Terima kasih. Aku baik-baik saja.")*', 'Assets/Character/Yang Mei/Yang Mei.png', 16082, 0, 103, 0, 0, 10, '', 0, ''),
(16082, 16082, 'EV1475_A_PASS2', '', 'Beberapa menit kemudian dia mengirim satu stiker kucing yang sedang menutup telinga.', 'Assets/Character/Yang Mei/Yang Mei.png', 0, 0, 103, 0, 0, 10, '', 0, ''),
(16083, 16083, 'EV1475_A_FAIL', 'Yang Mei (WeChat)', '好。 *(Hǎo. — "Baik.")*', 'Assets/Character/Yang Mei/Yang Mei.png', 0, 0, 103, 0, 0, 10, '', 0, ''),
(16084, 16084, 'EV1475_B1', '', 'Aku tidak ingin mengganggu seseorang yang sedang menahan napas. Aku menaruh ponsel di dada, dan petir terus berbunyi sampai lewat tengah malam.', '', 0, 0, 0, 0, 0, 10, '', 0, ''),
(16085, 16085, 'EV1475_C1', '', 'Aku menutup tirai dan menyalakan musik. Suara hujan tersisa sebagai desir halus di bawah lagu.', '', 0, 0, 0, 0, 0, 10, '', 0, ''),

-- ==================== 1476 HARI 46 PAGI: PAGI MULAI DINGIN (16090-16104) ====================
(16090, 16090, 'EV1476_01', '', 'Napasku mengepul untuk pertama kalinya di luar ruangan. Aku mengira itu asap dari kedai sarapan, tapi bukan. Di jalan menuju gedung kuliah, mahasiswa lain sudah berganti jaket tebal. Aku masih memakai jaket tipis dari Surabaya.', '', 16091, 0, 0, 0, 0, 10, '', 0, ''),
(16091, 16091, 'EV1476_R1', '', '', '', 16092, 0, 0, 0, 0, 10, 'KNOWN:104', 16093, ''),
(16092, 16092, 'EV1476_ED', 'Edelweiss (WeChat)', 'Dingin ya? Jangan tunggu pemanasnya, belum ada sampai pertengahan November. Cari jaket!', 'Assets/Character/Edelweiss/Edelweiss.png', 16093, 0, 104, 0, 0, 10, '', 0, ''),
(16093, 16093, 'EV1476_CH', '', '', '', 0, 1, 0, 0, 0, 10, '', 0, ''),
(16094, 16094, 'EV1476_A1', '', 'Penjualnya melihat jaket tipisku dan tersenyum seperti sudah sering menyaksikan hal ini. Jaket itu hangat dan terlalu besar, dan aku suka itu.', '', 0, 0, 0, 0, 0, 10, '', 0, ''),
(16095, 16095, 'EV1476_B1', '', 'Aku menumpuk kaus dan jaket tipis. Aku kedinginan sepanjang pagi dan tidak mengaku pada siapa pun.', '', 0, 0, 0, 0, 0, 10, '', 0, ''),

-- ==================== 1477 HARI 56 MALAM: PEMANAS BELUM MENYALA (16105-16119) ====================
(16105, 16105, 'EV1477_01', '', 'Di dinding kamar, di bawah jendela, ada radiator besi yang dingin seperti batu. Di pintu kamar, sebuah pengumuman: *集中供暖时间：11月15日起。* *(Jízhōng gōngnuǎn shíjiān: shíyī yuè shíwǔ rì qǐ — "Pemanas sentral mulai 15 November.")* Sepuluh hari lebih lambat dari rasa dinginku.', '', 16106, 0, 0, 0, 0, 10, '', 0, ''),
(16106, 16106, 'EV1477_R1', '', '', '', 16107, 0, 0, 0, 0, 10, 'STATUS:Sakit', 16108, ''),
(16107, 16107, 'EV1477_SAKIT', '', 'Aku menarik selimut sampai ke hidung. Dinginnya terasa seperti tamu yang tidak mau pulang.', '', 16108, 0, 0, 0, 0, 10, '', 0, ''),
(16108, 16108, 'EV1477_CH', '', '', '', 0, 1, 0, 0, 0, 10, '', 0, ''),
(16109, 16109, 'EV1477_A1', '', 'Aku menuang air panas dari dispenser dan menyelimuti kakiku. Rasanya cukup.', '', 0, 0, 0, 0, 0, 10, '', 0, ''),
(16110, 16110, 'EV1477_B1', 'Edelweiss (WeChat)', 'Tidur pakai kaus kaki, taruh botol air panas di kaki. Percaya deh!', 'Assets/Character/Edelweiss/Edelweiss.png', 0, 0, 104, 0, 0, 10, '', 0, ''),

-- ==================== 1478 HARI 35 SIANG: PETA BAIDU (16120-16134) ====================
(16120, 16120, 'EV1478_01', '', 'Minggu siang. Aku sedang menuju sebuah toko buku yang kuingat dari brosur, tapi sudah lima belas menit aku berdiri di halte yang sama. Peta di ponselku tidak mencatat jalan apa pun.', '', 16121, 0, 0, 0, 0, 10, '', 0, ''),
(16121, 16121, 'EV1478_R1', '', '', '', 16122, 0, 0, 0, 0, 10, 'APP:BAIDUMAP', 16123, ''),
(16122, 16122, 'EV1478_BAIDU', '', 'Aku membuka Baidu Maps. Garis biru muncul di antara jalan-jalan kecil, dan bus nomor 11 akan tiba dalam tiga menit.', '', 0, 0, 0, 0, 0, 10, '', 0, ''),
(16123, 16123, 'EV1478_CH', '', '', '', 0, 1, 0, 0, 0, 10, '', 0, ''),
(16124, 16124, 'EV1478_A1', '', 'Seorang nenek mengangkat telunjuk dan menyebut tiga kata yang sama berulang. Aku tidak mengerti, tapi dia menepuk lenganku dan menunjuk ke arah bus yang datang.', '', 0, 0, 0, 0, 0, 10, '', 0, ''),
(16125, 16125, 'EV1478_B1', '', 'Toko buku itu akan tetap di sana. Aku pulang dan membuka tab aplikasi yang belum kupasang.', '', 0, 0, 0, 0, 0, 10, '', 0, ''),

-- ==================== 1479 HARI 41 SIANG: PESAN ANTAR (16135-16149) ====================
(16135, 16135, 'EV1479_01', '', 'Sabtu siang. Aku terlalu malas turun ke kantin. Di ponsel, aplikasi pesan antar menampilkan puluhan foto makanan.', '', 16136, 0, 0, 0, 0, 10, '', 0, ''),
(16136, 16136, 'EV1479_R1', '', '', '', 16137, 0, 0, 0, 0, 10, 'APP:ALIPAY || APP:WECHATPAY', 16141, ''),
(16137, 16137, 'EV1479_PAY1', '', 'Aku memilih satu paket nasi. Tiga puluh menit kemudian ponselku berbunyi, dan kurir berkata sesuatu yang cepat dan padat dalam bahasa yang belum kupahami. KURIR: "到了，在楼下。" *(Dào le, zài lóuxià. — "Sudah sampai, di bawah.")*', '', 16138, 0, 0, 0, 0, 10, '', 0, ''),
(16138, 16138, 'EV1479_CH', '', '', '', 0, 1, 0, 0, 0, 10, '', 0, ''),
(16139, 16139, 'EV1479_A1', '', 'Aku menerima kantong plastik hangat itu dengan dua tangan. Kurir itu mengangguk dan sudah menghilang di tikungan.', '', 0, 0, 0, 0, 0, 10, '', 0, ''),
(16140, 16140, 'EV1479_B1', '', 'Aku mengetik "我在三楼" lalu menekan kirim. Beberapa saat kemudian seseorang mengetuk pintu. Makanannya masih hangat.', '', 0, 0, 0, 0, 0, 10, '', 0, ''),
(16141, 16141, 'EV1479_ELSE', '', 'Aku menutup aplikasi itu. Halamannya meminta metode pembayaran yang belum kupunya. Siang itu aku makan mi instan.', '', 0, 0, 0, 0, 0, 10, '', 0, ''),

-- ==================== 1480 HARI 47 SIANG: PAKET PERTAMA (16150-16164) ====================
(16150, 16150, 'EV1480_01', '', 'Ponselku menerima pesan pendek berisi sederet angka: 取件码 *(qǔjiàn mǎ — "kode ambil paket")*. Pos kurir kampus adalah ruangan kecil dengan rak-rak tinggi sampai langit-langit. Setiap rak diberi nomor, setiap paket diberi label.', '', 16151, 0, 0, 0, 0, 10, '', 0, ''),
(16151, 16151, 'EV1480_R1', '', '', '', 16152, 0, 0, 0, 0, 10, 'APP:TAOBAO', 16153, ''),
(16152, 16152, 'EV1480_TAOBAO', '', 'Itu paket pertamaku dari Taobao: sebuah lampu meja kecil.', '', 16154, 0, 0, 0, 0, 10, '', 0, ''),
(16153, 16153, 'EV1480_ELSE', '', 'Itu paket dari rumah. Ibu mengirimnya tiga minggu lalu, dan kardusnya sudah penyok di salah satu sisi.', '', 16154, 0, 0, 0, 0, 10, '', 0, ''),
(16154, 16154, 'EV1480_CH', '', '', '', 0, 1, 0, 0, 0, 10, '', 0, ''),
(16155, 16155, 'EV1480_A1', '', 'Aku mengikuti nomor di layar. Rak 3B, baris kedua. Kardusnya lebih berat dari yang kukira, dan aku tersenyum ketika menemukannya.', '', 0, 0, 0, 0, 0, 10, '', 0, ''),
(16156, 16156, 'EV1480_B1', '', 'Penjaga mengambil ponselku, membaca kode itu, dan mengambilnya dalam sepuluh detik. "下次自己找。" *(Xià cì zìjǐ zhǎo. — "Lain kali cari sendiri.")*', '', 0, 0, 0, 0, 0, 10, '', 0, ''),

-- ==================== 1481 HARI 51 SIANG: BAYAR QR (16165-16179) ====================
(16165, 16165, 'EV1481_01', '', 'Di depan gerbang, seorang pedagang membalik adonan tipis di atas wajan besar. Aroma telur dan saus memenuhi udara. Di bawah wajan, selembar kertas berkode QR ditempel di kaca.', '', 16166, 0, 0, 0, 0, 10, '', 0, ''),
(16166, 16166, 'EV1481_02', 'Pedagang', '扫码。 *(Sǎomǎ. — "Pindai kodenya.")*', '', 16167, 0, 0, 0, 0, 10, '', 0, ''),
(16167, 16167, 'EV1481_R1', '', '', '', 16168, 0, 0, 0, 0, 10, 'APP:ALIPAY || APP:WECHATPAY', 16171, ''),
(16168, 16168, 'EV1481_CH', '', '', '', 0, 1, 0, 0, 0, 10, '', 0, ''),
(16169, 16169, 'EV1481_A1', '', 'Layar menampilkan satu angka kecil. Aku menekan konfirmasi dan pedagang itu menyerahkan 煎饼 hangat tanpa menoleh. Secepat itu.', '', 0, 0, 0, 0, 0, 10, '', 0, ''),
(16170, 16170, 'EV1481_B1', '', 'Pedagang itu menggeleng pelan dan menunjuk kode QR sekali lagi. Aku mengangguk, tersenyum, dan menunggu pelanggan berikutnya untuk melihat bagaimana mereka melakukannya.', '', 0, 0, 0, 0, 0, 10, '', 0, ''),
(16171, 16171, 'EV1481_ELSE', '', 'Aku merogoh dompet. Pedagang itu menggeleng sopan dan menunjuk kode QR itu lagi. Seorang mahasiswa di belakangku maju, memindai, dan membayar untukku dengan satu gerakan kecil. Dia pergi sebelum aku sempat berterima kasih.', '', 0, 0, 0, 0, 0, 10, '', 0, ''),

-- ==================== 1482 HARI 55 SIANG: HEBOH SHUANGSHIYI (16180-16194) ====================
(16180, 16180, 'EV1482_01', '', 'Di antara jam ujian, lorong dipenuhi orang yang menatap ponsel dengan wajah lain: wajah orang yang sedang menghitung. "满减怎么算？" *(Mǎnjiǎn zěnme suàn? — "Diskon kelipatan itu hitungnya bagaimana?")* "先加购物车，十一号再付。" *(Xiān jiā gòuwùchē, shíyī hào zài fù. — "Masukkan keranjang dulu, bayar tanggal sebelas.")*', '', 16181, 0, 0, 0, 0, 10, '', 0, ''),
(16181, 16181, 'EV1482_R1', '', '', '', 16182, 0, 0, 0, 0, 10, 'KNOWN:104', 16183, ''),
(16182, 16182, 'EV1482_ED', 'Edelweiss (WeChat)', 'Keranjangku udah 40 item 😭 tolong ingatkan aku, jangan beli semua.', 'Assets/Character/Edelweiss/Edelweiss.png', 16183, 0, 104, 0, 0, 10, '', 0, ''),
(16183, 16183, 'EV1482_CH', '', '', '', 0, 1, 0, 0, 0, 10, '', 0, ''),
(16184, 16184, 'EV1482_A1', '', 'Aku membuka Taobao sebentar. Sebuah lampu belajar kecil. Aku memasukkannya ke keranjang dan menutup layar.', '', 0, 0, 0, 0, 0, 10, '', 0, ''),
(16185, 16185, 'EV1482_B1', '', 'Aku menyimpan ponsel. Ujian ada lebih dulu daripada diskon.', '', 0, 0, 0, 0, 0, 10, '', 0, ''),

-- ==================== 1483 HARI 59 SIANG: SHUANGSHIYI TIBA (16195-16209) ====================
(16195, 16195, 'EV1483_01', '', 'Pos kurir yang tenang di Hari 47 sekarang tidak bisa dikenali. Kardus menumpuk sampai di luar pintu, dan antrean mahasiswa mengular membawa ponsel.', '', 16196, 0, 0, 0, 0, 10, '', 0, ''),
(16196, 16196, 'EV1483_R1', '', '', '', 16197, 0, 0, 0, 0, 10, 'FLAG:mn47_paket', 16198, ''),
(16197, 16197, 'EV1483_PAKET', '', 'Aku sudah pernah ke sini. Aku tahu bahwa nomor rak ada di layar, dan bahwa penjaganya tidak suka diganggu.', '', 16199, 0, 0, 0, 0, 10, '', 0, ''),
(16198, 16198, 'EV1483_NOPAKET', '', 'Aku berdiri di ujung antrean dan memperhatikan bagaimana orang lain melakukannya.', '', 16199, 0, 0, 0, 0, 10, '', 0, ''),
(16199, 16199, 'EV1483_R2', '', '', '', 16200, 0, 0, 0, 0, 10, 'KNOWN:104', 16201, ''),
(16200, 16200, 'EV1483_ED', 'Edelweiss', 'Paketku 11! Tolong bantu bawa kalau sempat 🙏', 'Assets/Character/Edelweiss/Edelweiss.png', 16201, 0, 104, 0, 0, 10, '', 0, ''),
(16201, 16201, 'EV1483_CH', '', '', '', 0, 1, 0, 0, 0, 10, '', 0, ''),
(16202, 16202, 'EV1483_A1', '', 'Kotak-kotak itu lebih ringan dari penampilannya, tapi ada terlalu banyak. Dia berjalan di depan sambil menghitung dengan jari, dan sesekali menengok untuk memastikan aku masih ada.', 'Assets/Character/Edelweiss/Edelweiss.png', 0, 0, 104, 0, 0, 10, '', 0, ''),
(16203, 16203, 'EV1483_B1', '', 'Aku mengambil kotakku dan pergi sebelum antrean menelanku.', '', 0, 0, 0, 0, 0, 10, '', 0, ''),
(16204, 16204, 'EV1483_C1', '', 'Aku berdiri sebentar di pintu, menatap lautan kardus. Sebuah pemandangan yang tidak akan kulihat di Blitar.', '', 0, 0, 0, 0, 0, 10, '', 0, '');

INSERT INTO tbl_dialogue_options (
    option_id, dialogue_id, node_id, option_text, next_dialogue_id, next_node_id,
    target_npc_id, stat_gain_guanxi_npc_id, delta_guanxi, effect_guanxi, stat_gain_guanxi_amount,
    delta_etiq, effect_etiquette, stat_gain_etiquette,
    delta_lang, effect_language, stat_gain_language,
    delta_mh, effect_mental,
    set_flag_key, set_flag_name, set_flag_value, set_flag_val,
    response_code, condition_expr, action_code
) VALUES
-- 1470 (node 16002)
(16001, 16002, 16002, '[Lari saja]', 16003, 16003, NULL, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 'mn33_lari', 'mn33_lari', 1, 1, '', '', ''),
(16002, 16002, 16002, '[Kirim pesan ke Edelweiss]', 16004, 16004, 104, 104, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 'mn33_payung_edel', 'mn33_payung_edel', 1, 1, '', 'KNOWN:104', ''),
(16003, 16002, 16002, '[Tunggu sampai reda]', 16006, 16006, NULL, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 'mn33_tunggu', 'mn33_tunggu', 1, 1, '', '', ''),

-- 1471 (node 16019)
(16015, 16019, 16019, '[Tunjuk gambar di menu]', 16020, 16020, NULL, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 'mn38_tunjuk', 'mn38_tunjuk', 1, 1, '', '', ''),
(16016, 16019, 16019, '[Cari teman di antrean]', 16021, 16021, NULL, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 'mn38_dibantu', 'mn38_dibantu', 1, 1, '', 'KNOWN:104 || KNOWN:102', ''),
(16017, 16019, 16019, '[Pergi, beli roti di minimarket]', 16022, 16022, NULL, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 'mn38_menyerah', 'mn38_menyerah', 1, 1, '', '', ''),

-- 1472 (node 16032)
(16031, 16032, 16032, '[Tumpuk di rak bersama, rapat-rapat]', 16033, 16033, NULL, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 'mn44_rak', 'mn44_rak', 1, 1, '', '', ''),
(16032, 16032, 16032, '[Gantung di jendela kamar, pakai kipas]', 16034, 16034, NULL, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 'mn44_kipas', 'mn44_kipas', 1, 1, '', '', ''),

-- 1473 (node 16050)
(16045, 16050, 16050, '[Sapa bibi asrama]', 16051, 16051, NULL, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 'mn49_sapa', 'mn49_sapa', 1, 1, '', '', ''),
(16046, 16050, 16050, '[Lewat saja dengan hati-hati]', 16052, 16052, NULL, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 'mn49_lewat', 'mn49_lewat', 1, 1, '', '', ''),

-- 1474 (node 16065)
(16061, 16065, 16065, '[Terima payung Haoran]', 16066, 16066, 102, 102, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 'mn53_payung_haoran', 'mn53_payung_haoran', 1, 1, '', 'KNOWN:102 && DONE:1130', ''),
(16062, 16065, 16065, '[Beli payung murah di toko kampus]', 16067, 16067, NULL, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 'mn53_beli', 'mn53_beli', 1, 1, '', '', ''),
(16063, 16065, 16065, '[Berlari ke halte]', 16068, 16068, NULL, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 'mn53_lari', 'mn53_lari', 1, 1, '', '', ''),

-- 1475 (node 16080)
(16075, 16080, 16080, '[Balas Yang Mei]', 16081, 16081, 103, 103, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, '', '', 1, 1, '', 'GX:103 >= @companion_min_guanxi', 'OPEN_WECHAT_COMPOSER:103:16081:16083:sapa:SET_FLAG:mn57_balas_yangmei; APPLY_ACTIVITY:SO-02:npc=103'),
(16076, 16080, 16080, '[Tidak membalas, biarkan dia]', 16084, 16084, NULL, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 'mn57_diam', 'mn57_diam', 1, 1, '', '', ''),
(16077, 16080, 16080, '[Tutup jendela, pakai headphone]', 16085, 16085, NULL, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 'mn57_headphone', 'mn57_headphone', 1, 1, '', '!(GX:103 >= @companion_min_guanxi)', ''),

-- 1476 (node 16093)
(16091, 16093, 16093, '[Beli jaket tebal di toko sekitar kampus]', 16094, 16094, NULL, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 'mn46_jaket', 'mn46_jaket', 1, 1, '', '', ''),
(16092, 16093, 16093, '[Pakai dua lapis saja]', 16095, 16095, NULL, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 'mn46_dua_lapis', 'mn46_dua_lapis', 1, 1, '', '', ''),

-- 1477 (node 16108)
(16105, 16108, 16108, '[Pakai kaus kaki ganda dan minum air hangat]', 16109, 16109, NULL, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 'mn56_hangat', 'mn56_hangat', 1, 1, '', '', ''),
(16106, 16108, 16108, '[Tanya Edelweiss bagaimana dia bertahan]', 16110, 16110, 104, 104, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 'mn56_tips_edel', 'mn56_tips_edel', 1, 1, '', 'KNOWN:104', ''),

-- 1478 (node 16123)
(16121, 16123, 16123, '[Tanya orang di halte]', 16124, 16124, NULL, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 'mn35_tanya', 'mn35_tanya', 1, 1, '', '', ''),
(16122, 16123, 16123, '[Kembali ke asrama]', 16125, 16125, NULL, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 'mn35_pulang', 'mn35_pulang', 1, 1, '', '', ''),

-- 1479 (node 16138)
(16135, 16138, 16138, '[Turun menjemput]', 16139, 16139, NULL, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 'mn41_jemput', 'mn41_jemput', 1, 1, '', '', ''),
(16136, 16138, 16138, '[Balas dengan pesan teks]', 16140, 16140, NULL, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 'mn41_pesan', 'mn41_pesan', 1, 1, '', '', ''),

-- 1480 (node 16154)
(16151, 16154, 16154, '[Pindai kode dan ambil sendiri]', 16155, 16155, NULL, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 'mn47_ambil_sendiri', 'mn47_ambil_sendiri', 1, 1, '', '', ''),
(16152, 16154, 16154, '[Tanya penjaga]', 16156, 16156, NULL, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 'mn47_tanya_penjaga', 'mn47_tanya_penjaga', 1, 1, '', '', ''),

-- 1481 (node 16168)
(16165, 16168, 16168, '[Pindai dan bayar]', 16169, 16169, NULL, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 'mn51_qr', 'mn51_qr', 1, 1, '', '', ''),
(16166, 16168, 16168, '[Tunjuk, lalu keluarkan uang tunai]', 16170, 16170, NULL, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 'mn51_tunai', 'mn51_tunai', 1, 1, '', '', ''),

-- 1482 (node 16183)
(16181, 16183, 16183, '[Ikut lihat-lihat keranjang]', 16184, 16184, NULL, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 'mn55_keranjang', 'mn55_keranjang', 1, 1, '', '', ''),
(16182, 16183, 16183, '[Abaikan, fokus belajar]', 16185, 16185, NULL, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 'mn55_abaikan', 'mn55_abaikan', 1, 1, '', '', ''),

-- 1483 (node 16201)
(16195, 16201, 16201, '[Bantu Edelweiss membawa paketnya]', 16202, 16202, 104, 104, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 'mn59_bantu_edel', 'mn59_bantu_edel', 1, 1, '', 'KNOWN:104', ''),
(16196, 16201, 16201, '[Ambil paket sendiri lalu pergi]', 16203, 16203, NULL, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 'mn59_ambil', 'mn59_ambil', 1, 1, '', '', ''),
(16197, 16201, 16201, '[Tidak ada paketku, hanya melihat]', 16204, 16204, NULL, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 'mn59_lihat', 'mn59_lihat', 1, 1, '', '', '');

-- ==================== REGISTRASI EVENT 1470-1483 ====================
INSERT OR REPLACE INTO tbl_events (
    event_id, event_title, npc_id, min_day, max_day, time_block, day_type,
    min_lang, min_etiq, min_mh, max_mh, min_ph, max_ph, min_theory, min_practice,
    min_guanxi, min_affection_state, min_rumor_level, prereq_event_id,
    req_flag_name, req_flag_val, priority, start_node_id, is_repeatable, is_completed,
    event_name, day_trigger, day_end, time_slot, is_workday,
    required_language, required_etiquette, required_flag_key, required_flag_value,
    start_dialogue_id, fail_language_node_id, fail_mianzi_node_id,
    trigger_point, trigger_param, repeat_mode, cooldown_days, toast_text,
    chain_after, blocked_by_status, is_npc_initiative, condition_expr,
    on_start_action, on_complete_action, is_enabled
) VALUES
(1470, 'Minor: Hujan Sebelum Kuliah', NULL, 33, 33, 'Pagi', 'Any',
 0, 0, 0, 100, 0, 100, 0, 0, 0, 0, 0, NULL, NULL, 1, 52, 16000, 0, 0,
 'EV1470_HUJAN_KULIAH', 33, 33, 'Morning', 0, 0, 0, NULL, 1, 16000, 0, 0,
 'BLOCK_START', '', 'ONCE', 0, NULL, NULL, 'Burnout', 0, 'DAY == 33', '', '', 1),

(1471, 'Minor: Kantin Penuh Karena Hujan', NULL, 38, 38, 'Siang', 'Any',
 0, 0, 0, 100, 0, 100, 0, 0, 0, 0, 0, NULL, NULL, 1, 50, 16015, 0, 0,
 'EV1471_KANTIN_PENUH', 38, 38, 'Afternoon', 0, 0, 0, NULL, 1, 16015, 0, 0,
 'BLOCK_START', '', 'ONCE', 0, NULL, NULL, 'Burnout', 0, 'DAY == 38', '',
 'IF:LP >= @lp_tier1 => SET_FLAG:mn38_lancar=1', 1),

(1472, 'Minor: Cucian Tidak Kering', NULL, 44, 44, 'Malam', 'Any',
 0, 0, 0, 100, 0, 100, 0, 0, 0, 0, 0, NULL, NULL, 1, 50, 16030, 0, 0,
 'EV1472_CUCIAN_BASAH', 44, 44, 'Evening', 0, 0, 0, NULL, 1, 16030, 0, 0,
 'BLOCK_START', '', 'ONCE', 0, NULL, NULL, 'Burnout', 0, 'DAY == 44', '', '', 1),

(1473, 'Minor: Minggu Hujan, Lantai Licin', NULL, 49, 49, 'Pagi', 'Any',
 0, 0, 0, 100, 0, 100, 0, 0, 0, 0, 0, NULL, NULL, 1, 48, 16045, 0, 0,
 'EV1473_MINGGU_HUJAN', 49, 49, 'Morning', 0, 0, 0, NULL, 1, 16045, 0, 0,
 'BLOCK_START', '', 'ONCE', 0, NULL, NULL, 'Burnout', 0, 'DAY == 49', '', '', 1),

(1474, 'Minor: Payung Hilang', NULL, 53, 53, 'Siang', 'Any',
 0, 0, 0, 100, 0, 100, 0, 0, 0, 0, 0, NULL, NULL, 1, 52, 16060, 0, 0,
 'EV1474_PAYUNG_HILANG', 53, 53, 'Afternoon', 0, 0, 0, NULL, 1, 16060, 0, 0,
 'BLOCK_START', '', 'ONCE', 0, NULL, NULL, 'Burnout', 0, 'DAY == 53', '', '', 1),

(1475, 'Minor: Petir Malam Hari', NULL, 57, 57, 'Malam', 'Any',
 0, 0, 0, 100, 0, 100, 0, 0, 0, 0, 0, NULL, NULL, 1, 58, 16075, 0, 0,
 'EV1475_PETIR_MALAM', 57, 57, 'Evening', 0, 0, 0, NULL, 1, 16075, 0, 0,
 'BLOCK_START', '', 'ONCE', 0, NULL, NULL, 'Burnout', 0, 'DAY == 57', '', '', 1),

(1476, 'Minor: Pagi Mulai Dingin', NULL, 46, 46, 'Pagi', 'Any',
 0, 0, 0, 100, 0, 100, 0, 0, 0, 0, 0, NULL, NULL, 1, 50, 16090, 0, 0,
 'EV1476_PAGI_DINGIN', 46, 46, 'Morning', 0, 0, 0, NULL, 1, 16090, 0, 0,
 'BLOCK_START', '', 'ONCE', 0, NULL, NULL, 'Burnout', 0, 'DAY == 46', '', '', 1),

(1477, 'Minor: Pemanas Belum Menyala', NULL, 56, 56, 'Malam', 'Any',
 0, 0, 0, 100, 0, 100, 0, 0, 0, 0, 0, NULL, NULL, 1, 52, 16105, 0, 0,
 'EV1477_PEMANAS_DINGIN', 56, 56, 'Evening', 0, 0, 0, NULL, 1, 16105, 0, 0,
 'BLOCK_START', '', 'ONCE', 0, NULL, NULL, 'Burnout', 0, 'DAY == 56', '', '', 1),

(1478, 'Minor: Peta Baidu', NULL, 35, 35, 'Siang', 'Any',
 0, 0, 0, 100, 0, 100, 0, 0, 0, 0, 0, NULL, NULL, 1, 48, 16120, 0, 0,
 'EV1478_PETA_BAIDU', 35, 35, 'Afternoon', 0, 0, 0, NULL, 1, 16120, 0, 0,
 'BLOCK_START', '', 'ONCE', 0, NULL, NULL, 'Burnout', 0, 'DAY == 35', '',
 'IF:APP:BAIDUMAP => SET_FLAG:mn35_peta_baidu=1', 1),

(1479, 'Minor: Pesan Antar', NULL, 41, 41, 'Siang', 'Any',
 0, 0, 0, 100, 0, 100, 0, 0, 0, 0, 0, NULL, NULL, 1, 48, 16135, 0, 0,
 'EV1479_PESAN_ANTAR', 41, 41, 'Afternoon', 0, 0, 0, NULL, 1, 16135, 0, 0,
 'BLOCK_START', '', 'ONCE', 0, NULL, NULL, 'Burnout', 0, 'DAY == 41', '',
 'IF:!(APP:ALIPAY || APP:WECHATPAY) => SET_FLAG:mn41_batal=1', 1),

(1480, 'Minor: Paket Pertama di Yizhan', NULL, 47, 47, 'Siang', 'Any',
 0, 0, 0, 100, 0, 100, 0, 0, 0, 0, 0, NULL, NULL, 1, 50, 16150, 0, 0,
 'EV1480_PAKET_YIZHAN', 47, 47, 'Afternoon', 0, 0, 0, NULL, 1, 16150, 0, 0,
 'BLOCK_START', '', 'ONCE', 0, NULL, NULL, 'Burnout', 0, 'DAY == 47', '',
 'SET_FLAG:mn47_paket=1', 1),

(1481, 'Minor: Bayar QR', NULL, 51, 51, 'Siang', 'Any',
 0, 0, 0, 100, 0, 100, 0, 0, 0, 0, 0, NULL, NULL, 1, 48, 16165, 0, 0,
 'EV1481_BAYAR_QR', 51, 51, 'Afternoon', 0, 0, 0, NULL, 1, 16165, 0, 0,
 'BLOCK_START', '', 'ONCE', 0, NULL, NULL, 'Burnout', 0, 'DAY == 51', '',
 'IF:!(APP:ALIPAY || APP:WECHATPAY) => SET_FLAG:mn51_dibayari=1', 1),

(1482, 'Minor: Heboh Shuangshiyi', NULL, 55, 55, 'Any', 'Any',
 0, 0, 0, 100, 0, 100, 0, 0, 0, 0, 0, NULL, NULL, 1, 55, 16180, 0, 0,
 'EV1482_HEBOH_SHUANGSHIYI', 55, 55, 'Afternoon', 0, 0, 0, NULL, 1, 16180, 0, 0,
 'BLOCK_START', '', 'ONCE', 0, NULL, NULL, 'Burnout', 0, 'DAY == 55 && !BLOCK:Pagi', '', '', 1),

(1483, 'Minor: Shuangshiyi Tiba', NULL, 59, 59, 'Any', 'Any',
 0, 0, 0, 100, 0, 100, 0, 0, 0, 0, 0, NULL, NULL, 1, 59, 16195, 0, 0,
 'EV1483_SHUANGSHIYI_TIBA', 59, 59, 'Afternoon', 0, 0, 0, NULL, 1, 16195, 0, 0,
 'BLOCK_START', '', 'ONCE', 0, NULL, NULL, 'Burnout', 0, 'DAY == 59 && !BLOCK:Pagi', '', '', 1);

INSERT OR REPLACE INTO tbl_game_events (
    event_id, event_code, event_name, priority, start_day, end_day, time_block, day_type,
    req_npc_id, req_min_affection_state, req_min_guanxi, req_min_ph, req_max_ph,
    req_min_mh, req_max_mh, req_min_acad_theory, req_min_acad_practice,
    req_min_lang, req_min_etiquette, req_rumor_level, req_flags, set_flags,
    dialogue_node_id, prereq_event_id, is_repeatable, is_completed, cost_time_block,
    trigger_point, trigger_param, repeat_mode, cooldown_days, toast_text,
    chain_after, blocked_by_status, is_npc_initiative, condition_expr,
    on_start_action, on_complete_action, is_enabled
) VALUES
(1470, 'EV1470_HUJAN_KULIAH', 'Minor: Hujan Sebelum Kuliah', 52, 33, 33, 'Pagi', 0,
 0, 0, 0, 0, 100, 0, 100, 0, 0, 0, 0, -1, NULL, NULL, 16000, 0, 0, 0, 0,
 'BLOCK_START', '', 'ONCE', 0, NULL, NULL, 'Burnout', 0, 'DAY == 33', '', '', 1),

(1471, 'EV1471_KANTIN_PENUH', 'Minor: Kantin Penuh Karena Hujan', 50, 38, 38, 'Siang', 0,
 0, 0, 0, 0, 100, 0, 100, 0, 0, 0, 0, -1, NULL, NULL, 16015, 0, 0, 0, 0,
 'BLOCK_START', '', 'ONCE', 0, NULL, NULL, 'Burnout', 0, 'DAY == 38', '',
 'IF:LP >= @lp_tier1 => SET_FLAG:mn38_lancar=1', 1),

(1472, 'EV1472_CUCIAN_BASAH', 'Minor: Cucian Tidak Kering', 50, 44, 44, 'Malam', 0,
 0, 0, 0, 0, 100, 0, 100, 0, 0, 0, 0, -1, NULL, NULL, 16030, 0, 0, 0, 0,
 'BLOCK_START', '', 'ONCE', 0, NULL, NULL, 'Burnout', 0, 'DAY == 44', '', '', 1),

(1473, 'EV1473_MINGGU_HUJAN', 'Minor: Minggu Hujan, Lantai Licin', 48, 49, 49, 'Pagi', 0,
 0, 0, 0, 0, 100, 0, 100, 0, 0, 0, 0, -1, NULL, NULL, 16045, 0, 0, 0, 0,
 'BLOCK_START', '', 'ONCE', 0, NULL, NULL, 'Burnout', 0, 'DAY == 49', '', '', 1),

(1474, 'EV1474_PAYUNG_HILANG', 'Minor: Payung Hilang', 52, 53, 53, 'Siang', 0,
 0, 0, 0, 0, 100, 0, 100, 0, 0, 0, 0, -1, NULL, NULL, 16060, 0, 0, 0, 0,
 'BLOCK_START', '', 'ONCE', 0, NULL, NULL, 'Burnout', 0, 'DAY == 53', '', '', 1),

(1475, 'EV1475_PETIR_MALAM', 'Minor: Petir Malam Hari', 58, 57, 57, 'Malam', 0,
 0, 0, 0, 0, 100, 0, 100, 0, 0, 0, 0, -1, NULL, NULL, 16075, 0, 0, 0, 0,
 'BLOCK_START', '', 'ONCE', 0, NULL, NULL, 'Burnout', 0, 'DAY == 57', '', '', 1),

(1476, 'EV1476_PAGI_DINGIN', 'Minor: Pagi Mulai Dingin', 50, 46, 46, 'Pagi', 0,
 0, 0, 0, 0, 100, 0, 100, 0, 0, 0, 0, -1, NULL, NULL, 16090, 0, 0, 0, 0,
 'BLOCK_START', '', 'ONCE', 0, NULL, NULL, 'Burnout', 0, 'DAY == 46', '', '', 1),

(1477, 'EV1477_PEMANAS_DINGIN', 'Minor: Pemanas Belum Menyala', 52, 56, 56, 'Malam', 0,
 0, 0, 0, 0, 100, 0, 100, 0, 0, 0, 0, -1, NULL, NULL, 16105, 0, 0, 0, 0,
 'BLOCK_START', '', 'ONCE', 0, NULL, NULL, 'Burnout', 0, 'DAY == 56', '', '', 1),

(1478, 'EV1478_PETA_BAIDU', 'Minor: Peta Baidu', 48, 35, 35, 'Siang', 0,
 0, 0, 0, 0, 100, 0, 100, 0, 0, 0, 0, -1, NULL, NULL, 16120, 0, 0, 0, 0,
 'BLOCK_START', '', 'ONCE', 0, NULL, NULL, 'Burnout', 0, 'DAY == 35', '',
 'IF:APP:BAIDUMAP => SET_FLAG:mn35_peta_baidu=1', 1),

(1479, 'EV1479_PESAN_ANTAR', 'Minor: Pesan Antar', 48, 41, 41, 'Siang', 0,
 0, 0, 0, 0, 100, 0, 100, 0, 0, 0, 0, -1, NULL, NULL, 16135, 0, 0, 0, 0,
 'BLOCK_START', '', 'ONCE', 0, NULL, NULL, 'Burnout', 0, 'DAY == 41', '',
 'IF:!(APP:ALIPAY || APP:WECHATPAY) => SET_FLAG:mn41_batal=1', 1),

(1480, 'EV1480_PAKET_YIZHAN', 'Minor: Paket Pertama di Yizhan', 50, 47, 47, 'Siang', 0,
 0, 0, 0, 0, 100, 0, 100, 0, 0, 0, 0, -1, NULL, NULL, 16150, 0, 0, 0, 0,
 'BLOCK_START', '', 'ONCE', 0, NULL, NULL, 'Burnout', 0, 'DAY == 47', '',
 'SET_FLAG:mn47_paket=1', 1),

(1481, 'EV1481_BAYAR_QR', 'Minor: Bayar QR', 48, 51, 51, 'Siang', 0,
 0, 0, 0, 0, 100, 0, 100, 0, 0, 0, 0, -1, NULL, NULL, 16165, 0, 0, 0, 0,
 'BLOCK_START', '', 'ONCE', 0, NULL, NULL, 'Burnout', 0, 'DAY == 51', '',
 'IF:!(APP:ALIPAY || APP:WECHATPAY) => SET_FLAG:mn51_dibayari=1', 1),

(1482, 'EV1482_HEBOH_SHUANGSHIYI', 'Minor: Heboh Shuangshiyi', 55, 55, 55, 'Any', 0,
 0, 0, 0, 0, 100, 0, 100, 0, 0, 0, 0, -1, NULL, NULL, 16180, 0, 0, 0, 0,
 'BLOCK_START', '', 'ONCE', 0, NULL, NULL, 'Burnout', 0, 'DAY == 55 && !BLOCK:Pagi', '', '', 1),

(1483, 'EV1483_SHUANGSHIYI_TIBA', 'Minor: Shuangshiyi Tiba', 59, 59, 59, 'Any', 0,
 0, 0, 0, 0, 100, 0, 100, 0, 0, 0, 0, -1, NULL, NULL, 16195, 0, 0, 0, 0,
 'BLOCK_START', '', 'ONCE', 0, NULL, NULL, 'Burnout', 0, 'DAY == 59 && !BLOCK:Pagi', '', '', 1);
