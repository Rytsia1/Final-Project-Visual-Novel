-- ============================================================================
-- Seed Event ARC EDELWEISS BEAT 3 — ST-EA3: DIJEMPUT (Event 1512 + Fallback 1517)
-- Naskah dari Assets/AgentDocs/events/st_ea3_dijemput.md (Canghai / Lanwan / Tongxin)
-- Rentang ID: node 16800-16895, option 16801-16833, event_id 1512 & 1517
-- Idempoten: aman dijalankan berulang kali.
-- ============================================================================

DELETE FROM tbl_dialogue_options WHERE option_id BETWEEN 16800 AND 16899 OR node_id BETWEEN 16800 AND 16899;
DELETE FROM tbl_dialogue_nodes WHERE node_id BETWEEN 16800 AND 16899;

INSERT INTO tbl_dialogue_nodes (
    node_id, dialogue_id, dialogue_code, speaker_name, dialogue_text, character_sprite_path,
    next_dialogue_id, has_options, npc_id, req_language, req_etiquette, priority,
    condition_expr, alt_next_node_id, bg_texture
) VALUES
-- ==================== ADEGAN 1 — JANGAN NYARIIN (16800-16824) ====================
(16800, 16800, 'STEA3_01', '', 'Grup *Anak Indo Lanwan (38)* sudah ramai pukul dua belas. Pesan Edelweiss (08.41): "Hari ini aku off ya guys 🐱 Kalau darurat DM Bayu dulu. Jangan ada yang nyariin aku 🙏" — Sepuluh balasan dari Nadia, Rizky, dan Bayu. Tidak ada yang bertanya ke mana. Setelah pukul sembilan, grup berjalan sendiri tanpa satu pun pesan menyebut namanya.', '', 16801, 0, 0, 0, 0, 10, '', 0, 'Textures/Backgrounds/bg_dorm_lobby'),
(16801, 16801, 'STEA3_02', '', 'Aku turun ke ruang santai. Dispenser menyala hijau. Printer diam. Tidak ada bunyi *klik, klik* dari arah tangga dalam, dan aku baru sadar sejak kapan aku mendengarkan itu.', '', 16802, 0, 0, 0, 0, 10, '', 0, ''),
(16802, 16802, 'STEA3_R_EA2D', '', '', '', 16803, 0, 0, 0, 0, 10, 'FLAG:ea2_duduk', 16804, ''),
(16803, 16803, 'STEA3_EA2D', '', 'Aku melewati tangga dalam dan tidak berhenti. Anak tangga ketujuh dari bawah kosong. Lampu sensor menyala karena aku lewat, lalu padam.', '', 16806, 0, 0, 0, 0, 10, '', 0, ''),
(16804, 16804, 'STEA3_R_EA2P', '', '', '', 16805, 0, 0, 0, 0, 10, 'FLAG:ea2_pergi', 16806, ''),
(16805, 16805, 'STEA3_EA2P', '', 'Aku melewati tangga dalam tanpa melihat anak tangga kesembilan. Aku tetap tahu persis di mana letaknya.', '', 16806, 0, 0, 0, 0, 10, '', 0, ''),
(16806, 16806, 'STEA3_03', '', 'Di lobi, bibi penjaga asrama duduk di balik mejanya dengan termos dan buku catatan tebal bersampul plastik. Dia mengangkat kepala waktu pintu kaca menutup, dan melihatku lebih lama dari yang diperlukan.', 'Assets/Character/Minor/Ayi_Dorm.png', 16807, 0, 0, 0, 0, 10, '', 0, ''),
(16807, 16807, 'STEA3_R_LP1', '', '', '', 16808, 0, 0, 0, 0, 10, 'LP >= @lp_tier1', 16809, ''),
(16808, 16808, 'STEA3_BIBI1_ZH', 'Bibi Penjaga', '那个小姑娘,一早就出去了。 *(Nà ge xiǎo gūniang, yī zǎo jiù chūqù le. — "Gadis kecil itu keluar pagi-pagi sekali.")*', 'Assets/Character/Minor/Ayi_Dorm.png', 16810, 0, 0, 0, 0, 10, '', 0, ''),
(16809, 16809, 'STEA3_BIBI1_ID', '', 'Bibi mengatakan sesuatu dengan nada yang jelas ditujukan padaku. Aku menangkap satu kata, *一早*, pagi-pagi sekali. Sisanya kutebak dari arah dagunya menunjuk: pintu, dan seseorang yang sudah lewat dari pintu itu.', 'Assets/Character/Minor/Ayi_Dorm.png', 16810, 0, 0, 0, 0, 10, '', 0, ''),
(16810, 16810, 'STEA3_04', '', 'Dia memutar layar ponselnya ke arahku seperti menunjukkan foto cucu. Bukan foto: sebuah peta, satu titik biru di tepi laut di atas kontur bukit kecil. Di bawahnya balon pesan hijau lokasi yang dikirim pukul 12.04. Pengirimnya: *Edel 🐱*.', 'Assets/Character/Minor/Ayi_Dorm.png', 16811, 0, 0, 0, 0, 10, '', 0, ''),
(16811, 16811, 'STEA3_R_LP2', '', '', '', 16812, 0, 0, 0, 0, 10, 'LP >= @lp_tier1', 16813, ''),
(16812, 16812, 'STEA3_BIBI2_ZH', 'Bibi Penjaga', '她每次出去都发给我。就给我一个人。 *(Tā měi cì chūqù dōu fā gěi wǒ. Jiù gěi wǒ yí ge rén. — "Tiap kali keluar dia kirim ke saya. Cuma ke saya.")*', 'Assets/Character/Minor/Ayi_Dorm.png', 16814, 0, 0, 0, 0, 10, '', 0, ''),
(16813, 16813, 'STEA3_BIBI2_ID', '', 'Bibi mengetuk balon itu, lalu mengetuk dadanya sendiri, lalu mengangkat satu jari. Satu orang. Aku mengerti itu tanpa perlu kamus.', 'Assets/Character/Minor/Ayi_Dorm.png', 16814, 0, 0, 0, 0, 10, '', 0, ''),
(16814, 16814, 'STEA3_05', '', 'Aku tidak perlu bertanya titik itu di mana. Satu hal yang kutahu tentang Canghai: ada satu bukit di sana yang sudutnya membulat dimakan kaki orang.', '', 16815, 0, 0, 0, 0, 10, '', 0, ''),
(16815, 16815, 'STEA3_R_D6_1', '', '', '', 16816, 0, 0, 0, 0, 10, 'FLAG:d6_outing_accepted', 16817, ''),
(16816, 16816, 'STEA3_D6_1Y', '', 'Aku mengenali garis kontur itu sebelum mengenali jalannya. Atap-atap merah turun sampai ke air. Anak tangga ketujuh.', '', 16818, 0, 0, 0, 0, 10, '', 0, ''),
(16817, 16817, 'STEA3_D6_1N', '', 'Di peta ada nama jalan dalam huruf Mandarin yang tidak sanggup kubaca, dan satu ikon stasiun metro di ujung bawah layar. Cukup.', '', 16818, 0, 0, 0, 0, 10, '', 0, ''),
(16818, 16818, 'STEA3_06', '', 'Bibi menarik ponselnya kembali dan membuka termosnya. Aku berdiri di lobi dengan ponsel di tangan. Pesan di grup itu masih terbuka. *Jangan ada yang nyariin aku.*', '', 16819, 0, 0, 0, 0, 10, '', 0, ''),
(16819, 16819, 'STEA3_CH1', '', '', '', 0, 1, 104, 0, 0, 10, '', 0, ''),
(16820, 16820, 'STEA3_1A', '', 'Aku memasukkan ponsel ke saku dan mengambil jaket dari kamar. Kamera tetap di rak.', '', 16830, 0, 0, 0, 0, 10, '', 0, ''),
(16821, 16821, 'STEA3_1B', 'Edelweiss (Tongxin)', 'Di perpus 🐱 kenapa Dev? *(Balasan datang dalam tiga detik sebelum aku menurunkan ponsel. Di meja bibi, layar ponselnya belum padam. Titik biru itu masih di bukit.)*', 'Assets/Character/Edelweiss/Edelweiss.png', 16822, 0, 104, 0, 0, 10, '', 0, ''),
(16822, 16822, 'STEA3_CH1B', '', '', '', 0, 1, 104, 0, 0, 10, '', 0, ''),
(16823, 16823, 'STEA3_1BA', '', 'Aku tidak membalas. Aku mengambil jaket.', '', 16830, 0, 0, 0, 0, 10, '', 0, ''),
(16824, 16824, 'STEA3_1BB', 'Edelweiss (Tongxin)', 'Makasih Dev 🐱 *(Tiga detik lagi.)*', 'Assets/Character/Edelweiss/Edelweiss.png', 16825, 0, 104, 0, 0, 10, '', 0, ''),

-- ==================== ADEGAN 1X — YANG TIDAK DATANG (16825-16829) ====================
(16825, 16825, 'STEA3_1X_01', '', 'Aku belajar. Atau aku membuka buku di meja dan membalik halaman dengan interval yang masuk akal.', '', 16826, 0, 0, 0, 0, 10, '', 0, 'Textures/Backgrounds/bg_dorm_room_night'),
(16826, 16826, 'STEA3_1X_RPERC', '', '', '', 16827, 0, 0, 0, 0, 10, 'FLAG:ea3_percaya', 16828, ''),
(16827, 16827, 'STEA3_1X_PERC', '', 'Pukul 12.51 itu masih di layar chat kami. *Di perpus.* Perpustakaan tutup pukul setengah lima di akhir pekan, dan aku tahu itu karena dia sendiri yang pernah memberitahuku.', '', 16828, 0, 0, 0, 0, 10, '', 0, ''),
(16828, 16828, 'STEA3_1X_02', '', 'Matahari terbenam pukul lima lewat sedikit. Langit berganti warna dari putih ke abu-abu ke sesuatu yang lebih dekat ke tinta. Sekitar pukul sembilan, pintu kaca lobi terbuka perlahan di bawah. Aku mendengar langkahnya di tangga dalam. Satu-satu. Tidak ada *klik*.', '', 16829, 0, 0, 0, 0, 10, '', 0, ''),
(16829, 16829, 'STEA3_1X_03', 'Edelweiss (Tongxin)', 'Di grup, pukul 21.06: "Udah balik guys 🐱 ada yang butuh apa-apa? Bus Senin jadwalnya berubah, cek pengumuman ya." — Nadia: "makasih kak edel!! 🙏" — Tiga detik setelah pesan Nadia, jawaban Edelweiss sudah terkirim. Aku tidak menulis apa-apa.', 'Assets/Character/Edelweiss/Edelweiss.png', 0, 0, 104, 0, 0, 10, '', 0, ''),

-- ==================== ADEGAN 2 — TEROWONGAN (16830-16834) ====================
(16830, 16830, 'STEA3_2_01', '', 'Aku sampai di stasiun pukul 13.40. Kereta kedua penuh orang tua dengan troli belanja, seperti hari itu. Di bawah teluk, lampu-lampu dinding menyapu kaca dengan garis kuning. Aku membuka obrolan kami. Jariku mengetik *Aku* dan berhenti di situ.', '', 16831, 0, 0, 0, 0, 10, '', 0, 'Textures/Backgrounds/bg_qingdao_oldtown_street'),
(16831, 16831, 'STEA3_2_RTANYA', '', '', '', 16832, 0, 0, 0, 0, 10, 'FLAG:ea3_tanya_dulu', 16833, ''),
(16832, 16832, 'STEA3_2_TANYAY', '', 'Pukul 12.51. *Di perpus 🐱.* Aku menutup layarnya dengan ibu jari.', '', 16834, 0, 0, 0, 0, 10, '', 0, ''),
(16833, 16833, 'STEA3_2_TANYAN', '', 'Aku menghapus huruf-huruf itu satu per satu sampai kolomnya kosong lagi. Apa pun yang kutulis akan menjadi pertanyaan, dan aku sudah tahu bagaimana dia menjawab pertanyaan.', '', 16834, 0, 0, 0, 0, 10, '', 0, ''),
(16834, 16834, 'STEA3_2_02', '', 'Di Hari 0 aku bilang *nggak usah, aku bisa sendiri kok*. Sekarang aku berjalan ke arah seseorang yang hanya akan tersenyum lebih dulu. Dari stasiun ujung aku mengikuti titik biru lewat jalan batu menanjak dan atap genteng merah. Pukul 15.10, aku sampai di kaki undakan.', '', 16835, 0, 0, 0, 0, 10, '', 0, ''),

-- ==================== ADEGAN 3 — ANAK TANGGA KETUJUH (16835-16850) ====================
(16835, 16835, 'STEA3_3_01', '', 'Tangga itu tua, sudutnya membulat, daun platanus lembap menempel di batu. Tidak ada orang lain di sini kecuali satu: dia duduk di anak tangga ketujuh memeluk lutut, jaket krem dan kerah Peter Pan yang sedikit miring, ponsel menghadap bawah, kotak permen di pangkuannya kosong. Di anak tangga keempat, dia mendengar langkahku dan bahunya naik sedikit.', 'Assets/Character/Edelweiss/Edelweiss.png', 16836, 0, 104, 0, 0, 10, '', 0, 'Textures/Backgrounds/bg_qingdao_hill_stairs'),
(16836, 16836, 'STEA3_3_RDRT', '', '', '', 16837, 0, 0, 0, 0, 10, 'FLAG:dr_ea3_tawar', 16838, ''),
(16837, 16837, 'STEA3_3_DRT', 'Edelweiss', '(tanpa menoleh) Aku nggak bilang, lho. — "Aku tahu." *(Di kantin aku pernah bilang kalau butuh, bilang saja. Dia tidak menagihnya. Dia hanya mencatat bahwa dia tidak memakainya.)*', 'Assets/Character/Edelweiss/Edelweiss.png', 16838, 0, 104, 0, 0, 10, '', 0, ''),
(16838, 16838, 'STEA3_3_02', '', 'Dia menoleh. Wajahnya tidak ada apa-apanya selama satu detik penuh. Lalu senyumnya datang, terlambat setengah detik, seperti teks terjemahan yang tidak sinkron dengan filmnya.', 'Assets/Character/Edelweiss/Edelweiss.png', 16839, 0, 104, 0, 0, 10, '', 0, ''),
(16839, 16839, 'STEA3_3_RTANYA', '', '', '', 16840, 0, 0, 0, 0, 10, 'FLAG:ea3_tanya_dulu', 16841, ''),
(16840, 16840, 'STEA3_3_TANYAY', 'Edelweiss', 'Aku bilang di perpus. *(Aku tidak mengatakan apa-apa.)* …Bibi.', 'Assets/Character/Edelweiss/Edelweiss.png', 16842, 0, 104, 0, 0, 10, '', 0, ''),
(16841, 16841, 'STEA3_3_TANYAN', 'Edelweiss', 'Kok… *(Dia menghentikan dirinya sendiri dan menjawab pertanyaannya sendiri.)* …Bibi.', 'Assets/Character/Edelweiss/Edelweiss.png', 16842, 0, 104, 0, 0, 10, '', 0, ''),
(16842, 16842, 'STEA3_3_RDESAK', '', '', '', 16843, 0, 0, 0, 0, 10, 'FLAG:ea2_desak', 16844, ''),
(16843, 16843, 'STEA3_3_DESAK', '', 'Matanya turun ke tanganku, memeriksa apakah aku membawa sesuatu: kantong, tawaran, daftar. Tidak ada.', 'Assets/Character/Edelweiss/Edelweiss.png', 16844, 0, 104, 0, 0, 10, '', 0, ''),
(16844, 16844, 'STEA3_3_RPERGI', '', '', '', 16845, 0, 0, 0, 0, 10, 'FLAG:ea2_pergi', 16846, ''),
(16845, 16845, 'STEA3_3_PERGI', '', 'Dia melihat ke arah kakiku, anak tangga keempat, bukan kesembilan, lalu ke wajahku. Aku tidak tahu apakah dia sedang menghitung.', 'Assets/Character/Edelweiss/Edelweiss.png', 16846, 0, 104, 0, 0, 10, '', 0, ''),
(16846, 16846, 'STEA3_CH3', '', '', 'Assets/Character/Edelweiss/Edelweiss.png', 0, 1, 104, 0, 0, 10, '', 0, ''),
(16847, 16847, 'STEA3_3A_RESP', 'Edelweiss', '不用不用, ntar aku balik sendiri. Bentar lagi kok. Kamu duluan aja, pasti capek. *(Kalimatnya rapi dan selesai. Dia tidak menolak tumpangan. Dia menolak harus menjawab.)*', 'Assets/Character/Edelweiss/Edelweiss.png', 16848, 0, 104, 0, 0, 10, '', 0, ''),
(16848, 16848, 'STEA3_CH3B', '', '', 'Assets/Character/Edelweiss/Edelweiss.png', 0, 1, 104, 0, 0, 10, '', 0, ''),
(16849, 16849, 'STEA3_3B_RLP', '', '', '', 16850, 0, 0, 0, 0, 10, 'LP >= @lp_tier1', 16852, ''),
(16850, 16850, 'STEA3_3B_ZH', 'Devano', 'Aku mengatakannya dalam Mandarin tanpa memutuskan untuk melakukannya: "我来接你。" *(Wǒ lái jiē nǐ. — "Aku datang menjemputmu.")*', 'Assets/Character/Edelweiss/Edelweiss.png', 16852, 0, 0, 0, 0, 10, '', 0, ''),

-- ==================== ADEGAN 3B — SAMPAI GELAP (16852-16863) ====================
(16852, 16852, 'STEA3_3B_RTAW', '', '', '', 16853, 0, 0, 0, 0, 10, 'FLAG:ea3_tawar_dulu', 16854, ''),
(16853, 16853, 'STEA3_3B_TAW', 'Edelweiss', 'Tadi kamu nawarin. *(Dia mengatakannya tanpa menuduh.)* Sekarang nggak.', 'Assets/Character/Edelweiss/Edelweiss.png', 16854, 0, 104, 0, 0, 10, '', 0, ''),
(16854, 16854, 'STEA3_3B_RJEM', '', '', '', 16855, 0, 0, 0, 0, 10, 'FLAG:ea3_jemput', 16856, ''),
(16855, 16855, 'STEA3_3B_JEM', 'Edelweiss', '"Aku nggak minta." — "Iya." *(Senyumnya hilang, dan dia tidak memasangnya lagi.)* "Kamu telat." — "Iya." — "Dua tahun." *(Aku tidak mengatakan "iya" yang ketiga. Aku naik satu anak tangga lagi, ke anak tangga kelima.)*', 'Assets/Character/Edelweiss/Edelweiss.png', 16859, 0, 104, 0, 0, 10, '', 0, ''),
(16856, 16856, 'STEA3_3B_RDUD', '', '', '', 16857, 0, 0, 0, 0, 10, 'FLAG:ea3_duduk', 16858, ''),
(16857, 16857, 'STEA3_3B_DUD', 'Edelweiss', 'Aku naik ke anak tangga keenam dan duduk tanpa membuka ponsel. Lama. "Aku bilang jangan nyariin." — "Iya." — "Terus kenapa…" *(Dia tidak menyelesaikan kalimatnya.)* Lalu ke arah atap-atap: "Kamu telat." — "Iya."', 'Assets/Character/Edelweiss/Edelweiss.png', 16859, 0, 104, 0, 0, 10, '', 0, ''),
(16858, 16858, 'STEA3_3B_PUL', 'Edelweiss', 'Dia tidak bergerak. Bahunya naik satu menit penuh. "Itu bukan pulang." — "Iya." — "Itu asrama. Ada tangganya." — "Iya." — "…Curang kamu." *(Suaranya sangat kecil. Aku menunggu, dan dia membiarkanku menunggu.)*', 'Assets/Character/Edelweiss/Edelweiss.png', 16859, 0, 104, 0, 0, 10, '', 0, ''),
(16859, 16859, 'STEA3_3B_SUN', '', 'Matahari turun. Cahayanya miring dan jatuh di atas kami berdua dalam garis lurus, melewati celah antara dua atap.', 'Assets/Character/Edelweiss/Edelweiss.png', 16860, 0, 104, 0, 0, 10, '', 0, ''),
(16860, 16860, 'STEA3_3B_RD6', '', '', '', 16861, 0, 0, 0, 0, 10, 'FLAG:d6_outing_accepted', 16862, ''),
(16861, 16861, 'STEA3_3B_D6Y', 'Edelweiss', 'Dulu aku duduk di sini sampai gelap. *(Dia mengatakannya biasa. Aku mengangguk, dan tidak berkata bahwa aku ingat.)*', 'Assets/Character/Edelweiss/Edelweiss.png', 16863, 0, 104, 0, 0, 10, '', 0, ''),
(16862, 16862, 'STEA3_3B_D6N', 'Edelweiss', 'Aku pernah duduk di sini dari jam tiga sampai gelap. Hari pertama. Pesawatnya telat, yang mestinya jemput udah pulang. Naik bus salah, turun di sini. Nggak punya Tongxin. Nggak bisa baca apa-apa. Nunggu ada yang nemuin aku. Nggak ada.', 'Assets/Character/Edelweiss/Edelweiss.png', 16863, 0, 104, 0, 0, 10, '', 0, ''),
(16863, 16863, 'STEA3_3B_END', 'Edelweiss', 'Angin naik, dia menarik ritsleting jaket sampai dagu. "Tiap ada anak baru, aku yang jemput." — "Aku tahu." Setelah beberapa menit dia menutup kotak permen kosongnya sampai berbunyi. "Aku laper." — "Di bawah ada yang buka." — "…Mi Lanzhou." — "Iya." Dia berdiri dan memasukkan ponsel menghadap bawah ke saku. "Ya udah. Yuk."', 'Assets/Character/Edelweiss/Edelweiss.png', 16864, 0, 104, 0, 0, 10, '', 0, ''),

-- ==================== ADEGAN 4 — ENAM MEJA (16864-16880) ====================
(16864, 16864, 'STEA3_4_01', '', 'Papan nama hijau dengan 清真 di pojoknya, enam meja, uap naik dari balik kaca dapur. Laki-laki berpeci putih menarik adonan sampai jadi puluhan helai dalam beberapa ayunan. Selain dua pekerja pabrik di pojok, tidak ada orang.', 'Assets/Character/Edelweiss/Edelweiss.png', 16865, 0, 104, 0, 0, 10, '', 0, 'Textures/Backgrounds/bg_qingdao_noodle_shop'),
(16865, 16865, 'STEA3_4_RD6', '', '', '', 16866, 0, 0, 0, 0, 10, 'FLAG:d6_outing_accepted', 16867, ''),
(16866, 16866, 'STEA3_4_D6Y', '', 'Aku sudah pernah di sini. Hari itu dia memesan untuk kami bertiga tanpa melihat menu. Sekarang dia duduk, menaruh tangan di meja, dan menunggu.', 'Assets/Character/Edelweiss/Edelweiss.png', 16868, 0, 104, 0, 0, 10, '', 0, ''),
(16867, 16867, 'STEA3_4_D6N', '', 'Dia memilih meja paling dekat dapur seperti orang yang hafal restoran ini, lalu duduk, menaruh tangan di meja, dan menunggu. Orang yang selalu memesankan untuk orang lain sedang menunggu dipesankan.', 'Assets/Character/Edelweiss/Edelweiss.png', 16868, 0, 104, 0, 0, 10, '', 0, ''),
(16868, 16868, 'STEA3_4_RLP', '', '', '', 16869, 0, 0, 0, 0, 10, 'LP >= @lp_tier1', 16870, ''),
(16869, 16869, 'STEA3_4_LPY', 'Devano', 'Aku berdiri ke kasir: "两碗牛肉面。" *(Liǎng wǎn niúròu miàn. — "Dua mangkuk mi daging sapi.")* — Dari belakangku, pelan: "多放点辣。" *(Duō fàng diǎn là. — "Tambah pedasnya.")* Dia mengatakannya sendiri.', 'Assets/Character/Edelweiss/Edelweiss.png', 16871, 0, 0, 0, 0, 10, '', 0, ''),
(16870, 16870, 'STEA3_4_LPN', '', 'Aku berdiri ke kasir dan menunjuk gambar di papan menu, dua jari, lalu menunjuk meja. Dari belakangku, pelan, dalam bahasa yang tidak kupahami: dua kata tentang cabai. Dia tidak menunggu kepastianku.', 'Assets/Character/Edelweiss/Edelweiss.png', 16871, 0, 0, 0, 0, 10, '', 0, ''),
(16871, 16871, 'STEA3_4_02', 'Edelweiss', '"Kamu nunjuk." — "Iya." — "Biasanya aku yang mesenin. Nggak apa-apa. Bagus." *(Dua mangkuk datang. Tidak ada yang berbicara selama sepuluh menit, dan tidak ada yang canggung.)*', 'Assets/Character/Edelweiss/Edelweiss.png', 16872, 0, 104, 0, 0, 10, '', 0, ''),
(16872, 16872, 'STEA3_4_03', '', 'Setelah mangkuknya kosong, dia membalik ponselnya menghadap atas untuk pertama kalinya hari ini. Ibu jarinya mengetik, menghapus, berhenti lama di atas tombol kirim, lalu *Bip.* Dua puluh detik kemudian layar menyala: *Mama 🌷 — Udah makan, Nak?* Dia membalas tiga kata: *Udah, Ma.* Terkirim.', 'Assets/Character/Edelweiss/Edelweiss.png', 16873, 0, 104, 0, 0, 10, '', 0, ''),
(16873, 16873, 'STEA3_CH4', '', '', 'Assets/Character/Edelweiss/Edelweiss.png', 0, 1, 104, 0, 0, 10, '', 0, ''),
(16874, 16874, 'STEA3_4A', 'Edelweiss', 'Dia melihat tanganku menggeser botol cuka agar tidak tersenggol, lalu tertawa pendek tanpa suara. "Makasih." Hanya itu.', 'Assets/Character/Edelweiss/Edelweiss.png', 16876, 0, 104, 0, 0, 10, '', 0, ''),
(16875, 16875, 'STEA3_4B', 'Edelweiss', '(menarik ponselnya ke pangkuan) Rahasia. *(Dia tersenyum, kecil dan jujur, bukan senyum grup. Aku tidak menanyakannya lagi.)*', 'Assets/Character/Edelweiss/Edelweiss.png', 16876, 0, 104, 0, 0, 10, '', 0, ''),
(16876, 16876, 'STEA3_4_QR', '', 'Laki-laki berpeci mulai membereskan meja pekerja pabrik. Dia mengangkat ponselnya dengan satu tangan ke arah kode QR di dinding dekat kasir. Jempolnya sudah di atas layar.', 'Assets/Character/Edelweiss/Edelweiss.png', 16877, 0, 104, 0, 0, 10, '', 0, ''),
(16877, 16877, 'STEA3_CH5', '', '', 'Assets/Character/Edelweiss/Edelweiss.png', 0, 1, 104, 0, 0, 10, '', 0, ''),
(16878, 16878, 'STEA3_5A', 'Edelweiss', 'Aku sudah di kasir sebelum dia selesai berdiri. Kode terbaca dalam dua detik. *Bip.* "Dev—" — "Udah." Dia duduk lagi pelan. Tidak ada tarikan lengan baju, tidak ada *nggak usah, ah.*', 'Assets/Character/Edelweiss/Edelweiss.png', 16881, 0, 104, 0, 0, 10, '', 0, ''),
(16879, 16879, 'STEA3_5B', 'Edelweiss', 'Ponsel kami berdua saling dorong ke arah kode QR. "Nggak usah, ah! Kan kamu—" — "Aku." — "Aku senior!" — "Aku yang jemput." Dia berhenti, menatapku, lalu melepaskan lenganku. "…Dua kali. Aku kalah."', 'Assets/Character/Edelweiss/Edelweiss.png', 16881, 0, 104, 0, 0, 10, '', 0, ''),
(16880, 16880, 'STEA3_5C', 'Edelweiss', 'Dia bangkit dan sudah di kasir sebelum aku berpikir. *Bip.* Dia berbalik dengan senyum yang sudah terpasang. "Udah. Impas ya." *(Impas. Kalau dibalas, selesai. Itu kalimatnya sendiri.)*', 'Assets/Character/Edelweiss/Edelweiss.png', 16881, 0, 104, 0, 0, 10, '', 0, ''),

-- ==================== ADEGAN 5 — SATU SENTI (16881-16884) ====================
(16881, 16881, 'STEA3_5_01', '', 'Di stasiun dia membeli sebungkus permen susu karamel dan menuangnya satu per satu ke kotak permennya di kereta—dua puluh dua butir. Kereta masuk terowongan, lampu kuning menyapu jendela hitam. Kepalanya mulai miring ke arahku dan berhenti satu senti dari bahuku. Satu senti, bukan dua, bukan nol. Dia tidak mendekat. Aku tidak bergeser.', 'Assets/Character/Edelweiss/Edelweiss.png', 16882, 0, 104, 0, 0, 10, '', 0, 'Textures/Backgrounds/bg_campus_walkway'),
(16882, 16882, 'STEA3_5_RFOTO', '', '', '', 16883, 0, 0, 0, 0, 10, 'FLAG:d6_foto_edelweiss', 16884, ''),
(16883, 16883, 'STEA3_5_FOTO', '', 'Aku memikirkan foto di kameraku: wajah yang tidak tersenyum, menghadap atap-atap. Kameraku masih di rak kamar. Aku tidak merasa kehilangan apa-apa.', 'Assets/Character/Edelweiss/Edelweiss.png', 16884, 0, 104, 0, 0, 10, '', 0, ''),
(16884, 16884, 'STEA3_5_02', 'Edelweiss', 'Kereta keluar dari terowongan. Dia membuka mata, kepalanya tegak. "Stasiun kita berapa lagi?" — "Empat." — "Oh." Dia memegang tali tasnya sampai kami turun.', 'Assets/Character/Edelweiss/Edelweiss.png', 16885, 0, 104, 0, 0, 10, '', 0, ''),

-- ==================== ADEGAN 6 — PINTU KACA (16885-16894) ====================
(16885, 16885, 'STEA3_6_01', '', 'Asrama internasional, pukul 20.20. Pintu kaca lobi berat dan menutup keras bila dilepaskan. Edelweiss berjalan lebih dulu, aku menahannya dari luar sampai pegas terakhir menyentuh kusen tanpa bunyi. Bahunya tidak naik. Di balik meja, pulpen bibi menarik satu garis pendek di buku catatan, lalu menutup bukunya.', 'Assets/Character/Edelweiss/Edelweiss.png', 16886, 0, 104, 0, 0, 10, '', 0, 'Textures/Backgrounds/bg_dorm_lobby'),
(16886, 16886, 'STEA3_6_02', '', 'Edelweiss berhenti di kaki tangga dalam. Lampu sensor menyala. Dia mengambil satu butir permen dari kotaknya, menggenggamnya dengan kedua tangan, dan mengulurkannya padaku.', 'Assets/Character/Edelweiss/Edelweiss.png', 16887, 0, 104, 0, 0, 10, '', 0, ''),
(16887, 16887, 'STEA3_6_RPERM', '', '', '', 16888, 0, 0, 0, 0, 10, 'FLAG:dr_ea3_permen', 16889, ''),
(16888, 16888, 'STEA3_6_PERM_Y', 'Edelweiss', '"Itu kan punyamu." — "Sekarang punyamu." *(Dia mengatakannya terlalu cepat, seperti kalimat yang sudah disimpan lama.)*', 'Assets/Character/Edelweiss/Edelweiss.png', 16890, 0, 104, 0, 0, 10, '', 0, ''),
(16889, 16889, 'STEA3_6_PERM_N', '', 'Dua tangan, seperti orang yang menyerahkan sesuatu yang bisa pecah.', 'Assets/Character/Edelweiss/Edelweiss.png', 16890, 0, 104, 0, 0, 10, '', 0, ''),
(16890, 16890, 'STEA3_6_03', 'Edelweiss', '"Ini bukan bales." — "Iya."', 'Assets/Character/Edelweiss/Edelweiss.png', 16891, 0, 104, 0, 0, 10, '', 0, ''),
(16891, 16891, 'STEA3_6_RIMP', '', '', '', 16892, 0, 0, 0, 0, 10, 'FLAG:ea3_impas', 16893, ''),
(16892, 16892, 'STEA3_6_IMP_Y', 'Edelweiss', '…Ya udah. Ini bukan bales. Tapi aku nggak tahu mau ngomong apa lagi. *(Aku menerimanya dengan dua tangan. Dia tidak mengatakan "utang" apa pun. Kata itu sudah ditutup di restoran.)*', 'Assets/Character/Edelweiss/Edelweiss.png', 16894, 0, 104, 0, 0, 10, '', 0, ''),
(16893, 16893, 'STEA3_6_IMP_N', 'Edelweiss', 'Utang jemput. Aku catat. *(Dia mengetuk pelipisnya, dua kali.)* Jangan harap lunas. *(Aku menerima permennya dengan dua tangan juga. Telapak kami hampir bersentuhan. Hampir.)* — "Oke."', 'Assets/Character/Edelweiss/Edelweiss.png', 16894, 0, 104, 0, 0, 10, '', 0, ''),
(16894, 16894, 'STEA3_6_END', 'Edelweiss', 'Dia naik dua anak tangga, lalu berhenti dan berbicara ke dinding. "Yang tadi. Yang soal tangga, jangan bilang siapa-siapa. Kan aku— …Terserah." Dia naik melewati anak tangga ketujuh tanpa berhenti. Permen itu masih hangat dari tangannya. Aku tidak memakannya sampai di kamar.', 'Assets/Character/Edelweiss/Edelweiss.png', 0, 0, 104, 0, 0, 10, '', 0, ''),

-- ==================== FALLBACK — fb_ST-EA3 (16895) ====================
(16895, 16895, 'STEA3_FB', '', 'Pukul sembilan malam, dari jendela lantai tiga, aku melihatnya masuk lewat gerbang sendirian dengan kantong plastik dari restoran mi, langkahnya santai. Bibi di pos jaga mengangkat satu tangan, tanpa menoleh, dan Edelweiss mengangguk padanya seperti sesuatu yang sudah dilakukannya ribuan kali. Pintu kaca lobi menutup di belakangnya dengan keras. Dia tidak melonjak. Dia memegang pintu itu sebentar, lalu melepaskannya. Aku tidak turun.', 'Assets/Character/Edelweiss/Edelweiss.png', 0, 0, 104, 0, 0, 10, '', 0, 'Textures/Backgrounds/bg_dorm_lobby');

INSERT INTO tbl_dialogue_options (
    option_id, dialogue_id, node_id, option_text, next_dialogue_id, next_node_id,
    target_npc_id, delta_guanxi, delta_etiq, delta_lang, delta_mh, set_flag_key, set_flag_name, set_flag_value, set_flag_val,
    response_code, condition_expr, action_code
) VALUES
-- Pilihan 1 — Yang Dilarang (node 16819)
(16801, 16819, 16819, '[Pergi sekarang, tanpa mengirim pesan]', 16820, 16820, NULL, 0, 0, 0, 0, 'ea3_pergi', 'ea3_pergi', 1, 1, '', '', ''),
(16802, 16819, 16819, '[Kirim pesan dulu] "Kamu di mana?"', 16821, 16821, NULL, 0, 0, 0, 0, 'ea3_tanya_dulu', 'ea3_tanya_dulu', 1, 1, '', '', ''),
(16803, 16819, 16819, '[Tidak pergi. Dia sudah bilang jangan]', 16825, 16825, NULL, 0, 0, 0, 0, 'ea3_tidak_datang', 'ea3_tidak_datang', 1, 1, '', '', ''),

-- Pilihan 1b — Perpus (node 16822)
(16804, 16822, 16822, '[Pergi juga]', 16823, 16823, NULL, 0, 0, 0, 0, 'ea3_pergi', 'ea3_pergi', 1, 1, '', '', ''),
(16805, 16822, 16822, '[Percaya] "Oke. Semangat belajarnya."', 16824, 16824, NULL, 0, 0, 0, 0, 'ea3_tidak_datang', 'ea3_tidak_datang', 1, 1, '', '', 'SET_FLAG:ea3_percaya=1'),

-- Pilihan 3 — Di Anak Tangga Keempat (node 16846)
(16811, 16846, 16846, '[Tawarkan] "Mau pulang bareng?"', 16847, 16847, NULL, 0, 0, 0, 0, '', '', 1, 1, '', '', ''),
(16812, 16846, 16846, '[Katakan, jangan tanya] "Aku jemput."', 16849, 16849, 104, 4, 0, 0, 0, 'ea3_jemput', 'ea3_jemput', 1, 1, '', '', ''),
(16813, 16846, 16846, '[Naik dan duduk satu anak tangga di bawahnya. Diam.]', 16852, 16852, 104, 3, 0, 0, 0, 'ea3_duduk', 'ea3_duduk', 1, 1, '', '', ''),
(16814, 16846, 16846, '[Katakan satu kata] "Ayo pulang."', 16852, 16852, 104, 5, 0, 0, 0, 'ea3_pulang', 'ea3_pulang', 1, 1, '', 'FLAG:ea2_tanya_maunya', ''),

-- Pilihan 3b — Setelah "Nggak Usah" (node 16848; sudah termasuk bobot -1 dari ea3_tawar_dulu)
(16815, 16848, 16848, '[Katakan, jangan tanya] "Aku jemput."', 16849, 16849, 104, 3, 0, 0, 0, 'ea3_jemput', 'ea3_jemput', 1, 1, '', '', 'SET_FLAG:ea3_tawar_dulu=1'),
(16816, 16848, 16848, '[Berhenti menawar. Duduk satu anak tangga di bawahnya]', 16852, 16852, 104, 2, 0, 0, 0, 'ea3_duduk', 'ea3_duduk', 1, 1, '', '', 'SET_FLAG:ea3_tawar_dulu=1'),
(16817, 16848, 16848, '[Katakan satu kata] "Ayo pulang."', 16852, 16852, 104, 4, 0, 0, 0, 'ea3_pulang', 'ea3_pulang', 1, 1, '', 'FLAG:ea2_tanya_maunya', 'SET_FLAG:ea3_tawar_dulu=1'),

-- Pilihan 4 — Layar yang Menyala (node 16873)
(16821, 16873, 16873, '[Tidak bertanya. Menggeser botol cuka agar tidak tersenggol]', 16874, 16874, 104, 2, 0, 0, 0, 'ea3_mama_diam', 'ea3_mama_diam', 1, 1, '', '', ''),
(16822, 16873, 16873, '[Bertanya] "Mama bilang apa?"', 16875, 16875, 104, 0, 0, 0, 0, 'ea3_mama_tanya', 'ea3_mama_tanya', 1, 1, '', '', ''),

-- Pilihan 5 — Tagihan (node 16877)
(16831, 16877, 16877, '[Berdiri duluan, membayar tanpa menanyakan apa-apa]', 16878, 16878, 104, 3, 0, 0, 0, 'ea3_bayar', 'ea3_bayar', 1, 1, '', '', ''),
(16832, 16877, 16877, '[Mengeluarkan ponsel bersamaan] "Aku yang bayar."', 16879, 16879, 104, 2, 0, 0, 0, 'ea3_bayar', 'ea3_bayar', 1, 1, '', '', 'SET_FLAG:ea3_rebut=1'),
(16833, 16877, 16877, '[Membiarkan dia membayar]', 16880, 16880, 104, 0, 0, 0, 0, 'ea3_impas', 'ea3_impas', 1, 1, '', '', '');

-- ==================== REGISTRASI EVENT 1512 (ST-EA3) & 1517 (fb_ST-EA3) ====================
INSERT OR REPLACE INTO tbl_events (
    event_id, event_title, npc_id, min_day, max_day, time_block, day_type,
    min_lang, min_etiq, min_mh, max_mh, min_ph, max_ph, min_theory, min_practice,
    min_guanxi, min_affection_state, min_rumor_level, prereq_event_id,
    req_flag_name, req_flag_val, priority, start_node_id, is_repeatable, is_completed,
    fail_language_node_id, fail_mianzi_node_id,
    trigger_point, trigger_param, repeat_mode, cooldown_days, toast_text,
    chain_after, blocked_by_status, is_npc_initiative, condition_expr,
    on_start_action, on_complete_action, is_enabled
) VALUES
(1512, 'ST-EA3: Dijemput', 104, 41, 48, 'Siang', 'Any',
 0, 0, 0, 100, 0, 100, 0, 0, 0, 0, 0, NULL, NULL, 1, 60, 16800, 0, 0,
 0, 0,
 'BLOCK_START', '', 'ONCE', 0, NULL, NULL, 'Burnout', 0,
 '(DAY == 41 || DAY == 42 || DAY == 48) && FLAG:ea2_done && GX:104 >= @ea3_min_gx && RUMOR < 2 && LN:104 < 40 && MH >= @withdrawn_mh_below && PRESENT:104',
 '',
 'IF:FLAG:ea3_tidak_datang => SET_FLAG:ea3_missed=1; IF:!FLAG:ea3_tidak_datang => SET_FLAG:ea3_done=1; IF:!FLAG:ea3_tidak_datang => SET_FLAG:ea3_turun=1; ADVANCE_TO:EndOfDay',
 1),

(1517, 'fb_ST-EA3: Dijemput (Terlewat)', 104, 48, 49, 'Any', 'Any',
 0, 0, 0, 100, 0, 100, 0, 0, 0, 0, 0, NULL, NULL, 1, 55, 16895, 0, 0,
 0, 0,
 'BLOCK_START', '', 'ONCE', 0, NULL, NULL, NULL, 0,
 'FLAG:ea2_done && !FLAG:ea3_done && !FLAG:ea3_missed && !DONE:1512 && ((DAY == 48 && BLOCK:Malam) || DAY == 49)',
 '',
 'SET_FLAG:ea3_missed=1',
 1);
