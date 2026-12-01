-- ============================================================================
-- Seed Event LIBUR HARI NASIONAL: KAMPUS KOSONG (Event 1450-1455 — Hari 18-24)
-- Naskah verbatim dari Assets/AgentDocs/Events/ev145x_libur_nasional.md
-- Rentang ID: node 15750-15899, option 15750-15899, event_id 1450-1455
-- Idempoten: aman dijalankan berulang kali.
-- ============================================================================

DELETE FROM tbl_dialogue_options WHERE option_id BETWEEN 15750 AND 15899 OR node_id BETWEEN 15750 AND 15899;
DELETE FROM tbl_dialogue_nodes WHERE node_id BETWEEN 15750 AND 15899;

INSERT INTO tbl_dialogue_nodes (
    node_id, dialogue_id, dialogue_code, speaker_name, dialogue_text, character_sprite_path,
    next_dialogue_id, has_options, npc_id, req_language, req_etiquette, priority,
    condition_expr, alt_next_node_id, bg_texture
) VALUES
-- ==================== 1450 HARI 18 PAGI: YANG TERSISA HANYA RODA KOPER (15750-15779) ====================
(15750, 15750, 'EV1450_01', '', 'Aku terbangun karena sunyi. Sudah beberapa minggu aku terbiasa dengan pintu yang dibanting di lantai atas dan keran yang menyala di ujung koridor sebelum aku sempat membuka mata.', '', 15751, 0, 0, 0, 0, 10, '', 0, ''),
(15751, 15751, 'EV1450_02', '', 'Pagi ini hanya ada suara roda koper. Satu, lalu satu lagi, menggelinding di keramik koridor dan menjauh ke arah tangga. Lalu tidak ada apa-apa.', '', 15752, 0, 0, 0, 0, 10, '', 0, ''),
(15752, 15752, 'EV1450_03', '', 'Di tangga, bibi penjaga asrama sedang menyapu. Bendera merah kecil sudah dipasang di dekat pintu masuk, dan spanduk merah di pagar kampus bertuliskan 欢度国庆. *(Huāndù Guóqìng — "Rayakan Hari Nasional dengan gembira.")*', '', 15753, 0, 0, 0, 0, 10, '', 0, ''),
(15753, 15753, 'EV1450_04', 'Bibi Asrama', '国庆你不回家吗？ *(Guóqìng nǐ bù huí jiā ma? — "Hari Nasional kamu tidak pulang?")*', '', 15754, 0, 0, 0, 0, 10, '', 0, ''),
(15754, 15754, 'EV1450_R1', '', '', '', 15755, 0, 0, 0, 0, 10, 'LP >= @lp_tier1', 15758, ''),
(15755, 15755, 'EV1450_LP1', '', 'Aku mengerti semuanya. 国庆, 回家. Pulang.', '', 15756, 0, 0, 0, 0, 10, '', 0, ''),
(15756, 15756, 'EV1450_LP2', 'Devano', '太远了。 *(Tài yuǎn le. — "Terlalu jauh.")*', '', 15757, 0, 0, 0, 0, 10, '', 0, ''),
(15757, 15757, 'EV1450_LP3', 'Bibi Asrama', '哦，印尼啊，是远。食堂这几天不一定开门，你自己想办法啊。 *(Ó, Yìnní a, shì yuǎn. Shítáng zhè jǐ tiān bù yídìng kāimén, nǐ zìjǐ xiǎng bànfǎ a. — "Oh, Indonesia, memang jauh. Kantin beberapa hari ini belum tentu buka. Cari akal sendiri ya.")*', '', 15761, 0, 0, 0, 0, 10, '', 0, ''),
(15758, 15758, 'EV1450_NOLP1', '', 'Aku menangkap 国庆 dan 家, tidak lebih. Kujawab dengan satu-satunya yang kuyakini.', '', 15759, 0, 0, 0, 0, 10, '', 0, ''),
(15759, 15759, 'EV1450_NOLP2', 'Devano', 'Indonesia. *(dengan menunjuk ke arah yang kuduga adalah selatan)*', '', 15760, 0, 0, 0, 0, 10, '', 0, ''),
(15760, 15760, 'EV1450_NOLP3', '', 'Bibi itu mengangguk lama, seperti menghitung sesuatu. Dia mengatakan beberapa kalimat lagi yang tidak kutangkap, lalu menepuk bahuku dua kali dan kembali menyapu.', '', 15761, 0, 0, 0, 0, 10, '', 0, ''),

(15761, 15761, 'EV1450_S2_01', '', 'Ponselku bergetar di saku.', '', 15762, 0, 0, 0, 0, 10, '', 0, ''),
(15762, 15762, 'EV1450_S2_R1', '', '', '', 15763, 0, 0, 0, 0, 10, 'KNOWN:104 && !FLAG:lb17_edel', 15778, ''),
(15763, 15763, 'EV1450_ED', 'Edelweiss (WeChat)', 'Aku nggak pulang, Indo kejauhan. Tapi kantin biasanya tutup pas libur. Kamu stok makanan ya, jangan nunggu laper.', 'Assets/Character/Edelweiss/Edelweiss.png', 15764, 0, 104, 0, 0, 10, '', 0, ''),
(15778, 15778, 'EV1450_S2_R1B', '', '', '', 15779, 0, 0, 0, 0, 10, 'KNOWN:104 && FLAG:lb17_edel', 15764, ''),
(15779, 15779, 'EV1450_ED_REMIND', 'Edelweiss (WeChat)', 'Aku nggak pulang, Indo kejauhan. Semoga stokmu cukup ya 🥹', 'Assets/Character/Edelweiss/Edelweiss.png', 15764, 0, 104, 0, 0, 10, '', 0, ''),
(15764, 15764, 'EV1450_S2_R2', '', '', '', 15765, 0, 0, 0, 0, 10, 'KNOWN:103', 15766, ''),
(15765, 15765, 'EV1450_YM', '', 'Di Moments, foto dari Yang Mei: sepiring tumis telur dan tomat di atas meja kayu yang bukan meja asrama. Keterangannya cuma dua huruf: 回家了。 *(Huí jiā le. — "Sudah pulang.")*', 'Assets/Character/Yang Mei/Yang Mei.png', 15766, 0, 103, 0, 0, 10, '', 0, ''),
(15766, 15766, 'EV1450_S2_R3', '', '', '', 15767, 0, 0, 0, 0, 10, 'KNOWN:102', 15768, ''),
(15767, 15767, 'EV1450_HR', '', 'Status WeChat Haoran berubah: satu emoji pesawat, tanpa kata-kata.', 'Assets/Character/Li Haoran/Li Haoran.png', 15768, 0, 102, 0, 0, 10, '', 0, ''),
(15768, 15768, 'EV1450_S2_GRUP', '', 'Grup kelas ikut berbunyi. Satu pengumuman panjang dari ketua kelas, dengan tanda 【放假通知】 di depannya. *(Fàngjià tōngzhī — "Pemberitahuan libur.")*', '', 15769, 0, 0, 0, 0, 10, '', 0, ''),
(15769, 15769, 'EV1450_R2', '', '', '', 15770, 0, 0, 0, 0, 10, 'TAHU_INFO_GRUP', 15772, ''),
(15770, 15770, 'EV1450_A1', '', 'Aku membacanya sampai habis. 10月1日至10月7日放假，10月8日正常上课。10月10日（周六）上课，按周一课表。 *(1 Oktober sampai 7 Oktober libur; 8 Oktober kuliah seperti biasa; 10 Oktober (Sabtu) kuliah, mengikuti jadwal hari Senin.)*', '', 15771, 0, 0, 0, 0, 10, '', 0, ''),
(15771, 15771, 'EV1450_A2', '', 'Tanggal sepuluh, Sabtu. Aku memasukkannya ke catatan sebelum sempat lupa.', '', 0, 0, 0, 0, 0, 10, '', 0, ''),
(15772, 15772, 'EV1450_B1', '', 'Tulisannya panjang, rapat, dan semuanya hanzi. Yang kukenali hanya 放假 di baris pertama.', '', 15773, 0, 0, 0, 0, 10, '', 0, ''),
(15773, 15773, 'EV1450_B_CH', '', '', '', 0, 1, 0, 0, 0, 10, '', 0, ''),
(15774, 15774, 'EV1450_BA1', '', 'Aku menahan jari di pesan itu sampai menu muncul, lalu memilih terjemahkan. Hasilnya canggung tapi jelas: *1–7 Oktober libur. 8 Oktober kuliah seperti biasa. 10 Oktober (Sabtu) kuliah mengikuti jadwal hari Senin.*', '', 15775, 0, 0, 0, 0, 10, '', 0, ''),
(15775, 15775, 'EV1450_BA2', '', 'Sabtu, tanggal sepuluh. Aku mengetiknya di catatan.', '', 15777, 0, 0, 0, 0, 10, '', 0, ''),
(15776, 15776, 'EV1450_BB1', '', '放假. Libur. Itu yang kutangkap. Tujuh hari tanpa alarm. Aku menaruh ponsel dan tidak membuka grup itu lagi.', '', 15777, 0, 0, 0, 0, 10, '', 0, ''),
(15777, 15777, 'EV1450_END', '', 'Tujuh hari. Gedung kuliah di seberang jalan sudah gelap dari luar.', '', 0, 0, 0, 0, 0, 10, '', 0, ''),

-- ==================== 1451 HARI 18 SIANG: KANTIN TUTUP (15780-15799) ====================
(15780, 15780, 'EV1451_01', '', 'Gulungan besi kantin di lantai bawah gedung asrama sudah turun sampai hampir menyentuh lantai. Selembar kertas merah ditempel dengan selotip di tengahnya.', '', 15781, 0, 0, 0, 0, 10, '', 0, ''),
(15781, 15781, 'EV1451_02', '', '*国庆期间食堂营业时间调整，详见通知。* *(Guóqìng qījiān shítáng yíngyè shíjiān tiáozhěng, xiángjiàn tōngzhī. — "Selama Hari Nasional jam buka kantin disesuaikan; lihat pengumuman.")*', '', 15782, 0, 0, 0, 0, 10, '', 0, ''),
(15782, 15782, 'EV1451_R1', '', '', '', 15783, 0, 0, 0, 0, 10, 'LP >= @lp_tier1', 15784, ''),
(15783, 15783, 'EV1451_LP', '', '调整. Disesuaikan. Cara sopan untuk mengatakan "hari ini tutup".', '', 15785, 0, 0, 0, 0, 10, '', 0, ''),
(15784, 15784, 'EV1451_NOLP', '', 'Aku hanya mengerti 食堂, kantin. Gulungannya hampir menyentuh lantai, dan dari celahnya tidak ada bau masakan sama sekali.', '', 15785, 0, 0, 0, 0, 10, '', 0, ''),
(15785, 15785, 'EV1451_03', '', 'Perutku sudah menunggu sejak tadi.', '', 15786, 0, 0, 0, 0, 10, '', 0, ''),
(15786, 15786, 'EV1451_CH', '', '', '', 0, 1, 0, 0, 0, 10, '', 0, ''),
(15787, 15787, 'EV1451_A1', '', 'Aku membuka aplikasi pesan antar. Hampir setiap restoran memasang label 休息中. *(Xiūxi zhōng — "Sedang tutup/istirahat.")* Aku menggulir sampai menemukan satu yang masih buka.', '', 0, 0, 0, 0, 0, 10, '', 0, ''),
(15788, 15788, 'EV1451_B_R', '', '', '', 15794, 0, 0, 0, 0, 10, 'FLAG:lb17_bekal', 15795, ''),
(15794, 15794, 'EV1451_B1_BEKAL', '', 'Aku membuka kantong dari minimarket kemarin: roti, susu, dan sebungkus kacang. Aku memilih kacang lebih dulu. Tidak mengenyangkan, tapi cukup.', '', 0, 0, 0, 0, 0, 10, '', 0, ''),
(15795, 15795, 'EV1451_B1', '', 'Aku membuka kaleng camilan dari koper. Makan siangku: biskuit, teh hangat dari termos, dan satu bungkus kacang. Tidak mengenyangkan, tapi cukup.', '', 0, 0, 0, 0, 0, 10, '', 0, ''),
(15789, 15789, 'EV1451_C1', '', 'Ponselku bergetar sebelum aku sempat memutuskan.', '', 15790, 0, 104, 0, 0, 10, '', 0, ''),
(15790, 15790, 'EV1451_C2', 'Edelweiss (WeChat)', 'Kantinnya tutup kan?? Aku di gerbang belakang. Ada warung yang buka. Ayo, aku traktir permen penutup.', 'Assets/Character/Edelweiss/Edelweiss.png', 15791, 0, 104, 0, 0, 10, '', 0, ''),
(15791, 15791, 'EV1451_C3', '', 'Gerbang belakang, lima menit jalan kaki. Di luar, jalanan Qingdao penuh orang yang tidak tinggal di sini: koper, topi wisata, bendera kecil.', 'Assets/Character/Edelweiss/Edelweiss.png', 15792, 0, 104, 0, 0, 10, '', 0, ''),
(15792, 15792, 'EV1451_C4', 'Edelweiss', 'Libur Hari Nasional, kota ini isinya turis. Kampus kosong, kota penuh. Aneh, kan?', 'Assets/Character/Edelweiss/Edelweiss.png', 0, 0, 104, 0, 0, 10, '', 0, ''),
(15793, 15793, 'EV1451_D1', '', 'Aku kembali ke kamar dan berbaring. Itu bukan keputusan; itu hanya yang tersisa.', '', 0, 0, 0, 0, 0, 10, '', 0, ''),

-- ==================== 1452 HARI 19 MALAM: PETIR DI ASRAMA KOSONG (15800-15829) ====================
(15800, 15800, 'EV1452_01', '', 'Hujan sudah turun sejak sore, dan malam ini hujannya bukan hujan biasa. Kaca jendela bergetar setiap kali langit berderak.', '', 15801, 0, 0, 0, 0, 10, '', 0, ''),
(15801, 15801, 'EV1452_02', '', 'Aku membuka pintu kamar sedikit untuk melihat koridor. Dari bawah pintu-pintu lain tidak ada garis cahaya. Hanya lampu kamarku, dan satu di ujung koridor yang entah milik siapa.', '', 15802, 0, 0, 0, 0, 10, '', 0, ''),
(15802, 15802, 'EV1452_R1', '', '', '', 15803, 0, 0, 0, 0, 10, 'STATUS:Homesick || MH < @homesick_mh_below', 15805, ''),
(15803, 15803, 'EV1452_HS1', '', 'Petir kedua datang lebih dekat dari yang pertama. Aku tidak tahu kenapa, tapi yang kupikirkan adalah rumah. Di sana sekarang satu jam lebih awal. Mungkin ruang tengah masih menyala, mungkin ada yang sedang menonton sesuatu dengan suara terlalu keras.', '', 15804, 0, 0, 0, 0, 10, '', 0, ''),
(15804, 15804, 'EV1452_HS2', '', 'Kamar ini tiba-tiba terlalu besar untuk satu orang.', '', 15806, 0, 0, 0, 0, 10, '', 0, ''),
(15805, 15805, 'EV1452_OK1', '', 'Petirnya tidak menakutiku. Yang mengusikku adalah gemanya di koridor: suaranya terdengar sendirian.', '', 15806, 0, 0, 0, 0, 10, '', 0, ''),
(15806, 15806, 'EV1452_R2', '', '', '', 15807, 0, 0, 0, 0, 10, 'KNOWN:104 && GX:104 >= @companion_min_guanxi', 15809, ''),
(15807, 15807, 'EV1452_ED1', '', 'Ponselku bergetar.', 'Assets/Character/Edelweiss/Edelweiss.png', 15808, 0, 104, 0, 0, 10, '', 0, ''),
(15808, 15808, 'EV1452_ED2', 'Edelweiss (WeChat)', 'KAMU DENGER ITU??😭 aku loncat dari kursi. jangan bilang siapa2, aku kan senior.', 'Assets/Character/Edelweiss/Edelweiss.png', 15809, 0, 104, 0, 0, 10, '', 0, ''),
(15809, 15809, 'EV1452_CH', '', '', '', 0, 1, 0, 0, 0, 10, '', 0, ''),
(15811, 15811, 'EV1452_A_PASS1', 'Edelweiss (WeChat)', 'Besok ke perpus bareng, ya? Aku takut lewat lorong sendirian kalau gelap. 🥺', 'Assets/Character/Edelweiss/Edelweiss.png', 15812, 0, 104, 0, 0, 10, '', 0, ''),
(15812, 15812, 'EV1452_A_PASS2', '', 'Aku membacanya dua kali. Entah kenapa itu yang paling menenangkan dari semuanya.', '', 0, 0, 0, 0, 0, 10, '', 0, ''),
(15813, 15813, 'EV1452_A_FAIL', 'Edelweiss (WeChat)', 'Hehe iya 😭', 'Assets/Character/Edelweiss/Edelweiss.png', 0, 0, 104, 0, 0, 10, '', 0, ''),
(15814, 15814, 'EV1452_B1', '', 'Sinyal wifi asrama putus-putus karena badai, tapi cukup untuk melihat wajah-wajah di sofa rumah. Mereka bertanya apakah aku sudah makan. Aku bilang sudah, bahkan sebelum mereka selesai bertanya.', '', 0, 0, 0, 0, 0, 10, '', 0, ''),
(15815, 15815, 'EV1452_C1', '', 'Aku menarik selimut sampai ke dagu dan menghitung jeda antara kilat dan gemuruh, seperti yang diajarkan orang waktu aku kecil. Satu, dua, tiga. Jaraknya makin jauh.', '', 0, 0, 0, 0, 0, 10, '', 0, ''),

-- ==================== 1453 HARI 20 SIANG: PERPUSTAKAAN SETENGAH TERANG (15830-15859) ====================
(15830, 15830, 'EV1453_01', '', 'Siang di hari Sabtu yang seharusnya sudah biasa. Hanya saja sekarang tidak ada suara di kamar sebelah, tidak ada tawa di tangga, dan jam dindingku terdengar terlalu jelas.', '', 15831, 0, 0, 0, 0, 10, '', 0, ''),
(15831, 15831, 'EV1453_CH1', '', '', '', 0, 1, 0, 0, 0, 10, '', 0, ''),
(15832, 15832, 'EV1453_A1', '', 'Perpustakaan buka, tapi hanya separuh lampunya yang menyala. Lantai dua kosong. Di dekat jendela, satu meja penuh stabilo warna-warni.', '', 15833, 0, 0, 0, 0, 10, '', 0, ''),
(15833, 15833, 'EV1453_R1', '', '', '', 15834, 0, 0, 0, 0, 10, 'GX:104 >= @companion_min_guanxi', 15850, ''),
(15834, 15834, 'EV1453_ED1', '', 'Edelweiss mengangkat kepala dan wajahnya langsung cerah, seperti seseorang yang baru dijemput.', 'Assets/Character/Edelweiss/Edelweiss.png', 15835, 0, 104, 0, 0, 10, '', 0, ''),
(15835, 15835, 'EV1453_ED2', 'Edelweiss', 'Kamu datang! Duduk sini. Aku lagi bikin ringkasan Bab 3. UTS tinggal sepuluh hari dan aku mulai panik.', 'Assets/Character/Edelweiss/Edelweiss.png', 15836, 0, 104, 0, 0, 10, '', 0, ''),
(15836, 15836, 'EV1453_R2', '', '', '', 15837, 0, 0, 0, 0, 10, 'FLAG:lb19_edel_ajak', 15838, ''),
(15837, 15837, 'EV1453_ED3', 'Edelweiss', 'Makasih ya semalam. Lorongnya masih serem sih, tapi siang gini lebih berani.', 'Assets/Character/Edelweiss/Edelweiss.png', 15838, 0, 104, 0, 0, 10, '', 0, ''),
(15838, 15838, 'EV1453_CH2', '', '', 'Assets/Character/Edelweiss/Edelweiss.png', 0, 1, 104, 0, 0, 10, '', 0, ''),
(15839, 15839, 'EV1453_B1', '', 'Aku memutuskan satu hari saja tidak keluar. Sore datang lebih lambat dari biasanya.', '', 0, 0, 0, 0, 0, 10, '', 0, ''),
(15842, 15842, 'EV1453_P2A', '', 'Dia menggeser setengah tumpukan catatannya ke arahku tanpa ditanya. Kami bekerja sampai cahaya di jendela berubah warna.', 'Assets/Character/Edelweiss/Edelweiss.png', 0, 0, 104, 0, 0, 10, '', 0, ''),
(15843, 15843, 'EV1453_P2B', '', 'Aku duduk lima belas menit, mengambil satu permen karamel, dan pamit sebelum dia sempat menambah tumpukan lagi.', '', 0, 0, 0, 0, 0, 10, '', 0, ''),
(15850, 15850, 'EV1453_C_01', '', 'Gadis berkuncir dua itu mengangkat kepala, melihatku, dan tersenyum canggung. Kami baru bertukar beberapa kalimat sejak minggu pertama, dan belum pernah benar-benar mengobrol.', 'Assets/Character/Edelweiss/Edelweiss.png', 15851, 0, 104, 0, 0, 10, '', 0, ''),
(15851, 15851, 'EV1453_C_02', 'Edelweiss', 'Eh. Kamu juga nggak pulang?', 'Assets/Character/Edelweiss/Edelweiss.png', 15852, 0, 104, 0, 0, 10, '', 0, ''),
(15852, 15852, 'EV1453_C_03', '', 'Dia mendorong sebungkus kecil permen karamel susu ke tepi mejanya, ragu-ragu, seperti ini kebiasaan lama yang masih dia coba.', 'Assets/Character/Edelweiss/Edelweiss.png', 15853, 0, 104, 0, 0, 10, '', 0, ''),
(15853, 15853, 'EV1453_C_04', 'Edelweiss', 'Libur gini semuanya pulang, ya. Perpustakaan sepi banget.', 'Assets/Character/Edelweiss/Edelweiss.png', 15854, 0, 104, 0, 0, 10, '', 0, ''),
(15854, 15854, 'EV1453_C_05', '', 'Aku mengambil satu. Rasanya terlalu manis dan entah kenapa pas sekali.', '', 0, 0, 0, 0, 0, 10, '', 0, ''),

-- ==================== 1454 HARI 22 SIANG: HAORAN LUPA KARTU (15860-15879) ====================
(15860, 15860, 'EV1454_01', '', 'Ponselku bergetar saat aku sedang menatap langit-langit.', '', 15861, 0, 0, 0, 0, 10, '', 0, ''),
(15861, 15861, 'EV1454_02', 'Haoran (WeChat)', 'Hey Devano. Are you on campus? Please say yes. I''m locked out of my own lab.', 'Assets/Character/Li Haoran/Li Haoran.png', 15862, 0, 102, 0, 0, 10, '', 0, ''),
(15862, 15862, 'EV1454_CH1', '', '', '', 0, 1, 102, 0, 0, 10, '', 0, ''),
(15863, 15863, 'EV1454_A1', '', 'Di depan pintu gedung lab, Li Haoran berdiri dengan gelas kopi kaleng di satu tangan dan ransel laptop di bahu. Kancing bajunya meleset satu lubang. Penjaga gedung menunggu dengan buku catatan.', 'Assets/Character/Li Haoran/Li Haoran.png', 15864, 0, 102, 0, 0, 10, '', 0, ''),
(15864, 15864, 'EV1454_A2', 'Haoran', 'My card''s in my other jacket. At home. Probably.', 'Assets/Character/Li Haoran/Li Haoran.png', 15865, 0, 102, 0, 0, 10, '', 0, ''),
(15865, 15865, 'EV1454_A3', '', 'Aku menulis namaku di buku tamu, dan penjaga itu mengetuk garis kosong di sebelahnya sampai aku menambahkan nomor kartu mahasiswaku.', '', 15866, 0, 0, 0, 0, 10, '', 0, ''),
(15866, 15866, 'EV1454_A4', 'Haoran', 'Server''s down for maintenance. Three days. I only need to restart one script. *(tersenyum minta maaf)* Okay, maybe two scripts.', 'Assets/Character/Li Haoran/Li Haoran.png', 15867, 0, 102, 0, 0, 10, '', 0, ''),
(15867, 15867, 'EV1454_CH2', '', '', 'Assets/Character/Li Haoran/Li Haoran.png', 0, 1, 102, 0, 0, 10, '', 0, ''),
(15868, 15868, 'EV1454_A_P2A1', '', 'Kami berdua duduk di depan satu layar. Dia mengetik cepat dan menjelaskan lebih cepat lagi. Dua jam kemudian, skripnya berjalan, dan dia hampir lupa kopinya.', 'Assets/Character/Li Haoran/Li Haoran.png', 0, 0, 102, 0, 0, 10, '', 0, ''),
(15869, 15869, 'EV1454_A_P2A2', '', 'Aku menunggu sampai pintu lab terbuka dan dia melambai dari dalam. Di lorong tidak ada siapa-siapa selain aku dan suara lampu neon.', '', 0, 0, 0, 0, 0, 10, '', 0, ''),
(15872, 15872, 'EV1454_B1', '', 'Aku menaruh ponsel. Notifikasi baru masuk beberapa menit kemudian dengan emoji kucing, tanpa teks. Aku tidak tahu apakah itu berarti dia sudah menemukan jalan masuk.', '', 0, 0, 0, 0, 0, 10, '', 0, ''),

-- ==================== 1455 HARI 24 MALAM: SEMUA PULANG (15880-15899) ====================
(15880, 15880, 'EV1455_01', '', 'Suara roda koper lagi. Kali ini ke arah sebaliknya: masuk, bukan keluar. Lampu di ujung koridor menyala satu per satu. Pintu dibanting di lantai atas. Seseorang tertawa terlalu keras di tangga.', '', 15881, 0, 0, 0, 0, 10, '', 0, ''),
(15881, 15881, 'EV1455_02', '', 'Aku tidak sadar aku tersenyum sampai aku menyentuh wajahku.', '', 15882, 0, 0, 0, 0, 10, '', 0, ''),
(15882, 15882, 'EV1455_R1', '', '', '', 15883, 0, 0, 0, 0, 10, 'KNOWN:103', 15889, ''),
(15883, 15883, 'EV1455_YM1', '', 'Ketukan di pintu. Yang Mei berdiri di luar dengan ransel di punggung dan sebuah kotak di tangan, seperti seseorang yang masih belum yakin ini tindakan yang pantas.', 'Assets/Character/Yang Mei/Yang Mei.png', 15884, 0, 103, 0, 0, 10, '', 0, ''),
(15884, 15884, 'EV1455_YM2', 'Yang Mei', 'Aku baru sampai. Ini buatan ibuku. Kue kering. Jangan bilang yang lain, nanti mereka minta semua.', 'Assets/Character/Yang Mei/Yang Mei.png', 15885, 0, 103, 0, 0, 10, '', 0, ''),
(15885, 15885, 'EV1455_YM_R', '', '', '', 15886, 0, 0, 0, 0, 10, 'FLAG:zq_tahu_minyak', 15887, ''),
(15886, 15886, 'EV1455_YM3A', 'Yang Mei', '这次我问过了，没有猪油。 *(Zhè cì wǒ wèn guo le, méiyǒu zhūyóu. — "Kali ini aku sudah tanya, tidak pakai minyak babi.")* *(Dia berusaha tampak biasa saja. Telinganya merah.)*', 'Assets/Character/Yang Mei/Yang Mei.png', 15888, 0, 103, 0, 0, 10, '', 0, ''),
(15887, 15887, 'EV1455_YM3B', 'Yang Mei', 'Tidak ada daging di dalamnya. Aku sudah cek ke ibuku.', 'Assets/Character/Yang Mei/Yang Mei.png', 15888, 0, 103, 0, 0, 10, '', 0, ''),
(15888, 15888, 'EV1455_YM4', '', 'Dia pergi sebelum aku sempat berterima kasih dengan benar.', '', 15889, 0, 0, 0, 0, 10, '', 0, ''),
(15889, 15889, 'EV1455_R2', '', '', '', 15890, 0, 0, 0, 0, 10, 'KNOWN:104', 15893, ''),
(15890, 15890, 'EV1455_ED1', 'Edelweiss (WeChat)', 'Libur selesai! UTS mulai besok, aku udah siap mental. (bohong)', 'Assets/Character/Edelweiss/Edelweiss.png', 15891, 0, 104, 0, 0, 10, '', 0, ''),
(15891, 15891, 'EV1455_ED_R', '', '', '', 15892, 0, 0, 0, 0, 10, 'FLAG:lb18_baca', 15893, ''),
(15892, 15892, 'EV1455_ED2', 'Edelweiss (WeChat)', 'Oh iya, Sabtu tanggal 10 masuk lagi ya. Jadwal Senin. Jangan lupa.', 'Assets/Character/Edelweiss/Edelweiss.png', 15893, 0, 104, 0, 0, 10, '', 0, ''),
(15893, 15893, 'EV1455_R3', '', '', '', 15894, 0, 0, 0, 0, 10, 'DONE:1130 && FLAG:lb22_bantu_haoran', 15895, ''),
(15894, 15894, 'EV1455_HR1', 'Haoran (WeChat)', 'Thanks again for the lab thing. Server''s back. I owe you coffee. Real coffee, not canned.', 'Assets/Character/Li Haoran/Li Haoran.png', 15895, 0, 102, 0, 0, 10, '', 0, ''),
(15895, 15895, 'EV1455_PEN1', '', 'Tujuh hari. Aku menghitungnya dari jendela: bendera merah kecil di pintu masuk, spanduk yang sudah mulai pudar, dan bangunan kuliah yang malam ini dinyalakan lagi lampunya satu per satu.', '', 15896, 0, 0, 0, 0, 10, '', 0, ''),
(15896, 15896, 'EV1455_PEN_R', '', '', '', 15897, 0, 0, 0, 0, 10, 'FLAG:lb19_sendiri && FLAG:lb20_kamar', 15898, ''),
(15897, 15897, 'EV1455_PEN2A', '', 'Dalam tujuh hari, yang paling banyak kuajak bicara adalah bibi penjaga asrama. Aku tidak tahu apakah itu lucu atau tidak.', '', 0, 0, 0, 0, 0, 10, '', 0, ''),
(15898, 15898, 'EV1455_PEN2B', '', 'Besok pagi alarm berbunyi lagi. Anehnya aku tidak keberatan.', '', 0, 0, 0, 0, 0, 10, '', 0, '');

INSERT INTO tbl_dialogue_options (
    option_id, dialogue_id, node_id, option_text, next_dialogue_id, next_node_id,
    target_npc_id, stat_gain_guanxi_npc_id, delta_guanxi, effect_guanxi, stat_gain_guanxi_amount,
    delta_etiq, effect_etiquette, stat_gain_etiquette,
    delta_lang, effect_language, stat_gain_language,
    delta_mh, effect_mental,
    set_flag_key, set_flag_name, set_flag_value, set_flag_val,
    response_code, condition_expr, action_code
) VALUES
-- 1450 B Pilihan 1 (node 15773)
(15771, 15773, 15773, '[Terjemahkan seluruhnya dengan fitur terjemahan WeChat]', 15774, 15774, NULL, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 'lb18_baca', 'lb18_baca', 1, 1, '', '', ''),
(15772, 15773, 15773, '[Cukup tahu bahwa libur]', 15776, 15776, NULL, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 'lb18_lewati', 'lb18_lewati', 1, 1, '', '', ''),

-- 1451 Pilihan 1 (node 15786)
(15781, 15786, 15786, '[Pesan lewat aplikasi]', 15787, 15787, NULL, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, '', '', 1, 1, '', '', 'APPLY_ACTIVITY:UR-02; CONSUME_SLOT_ON_COMPLETE'),
(15782, 15786, 15786, '[Makan camilan atau bekal]', 15788, 15788, NULL, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 'lb18_camilan', 'lb18_camilan', 1, 1, '', 'SNACK >= 1 || FLAG:lb17_bekal', 'IF:!FLAG:lb17_bekal => ADD_SNACK:-1'),
(15783, 15786, 15786, '[Terima ajakan Edelweiss]', 15789, 15789, 104, 104, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 'lb18_edel_makan', 'lb18_edel_makan', 1, 1, '', 'GX:104 >= @companion_min_guanxi', 'APPLY_ACTIVITY:SO-01:npc=104; CONSUME_SLOT_ON_COMPLETE'),
(15784, 15786, 15786, '[Lewati makan siang]', 15793, 15793, NULL, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 'lb18_lapar', 'lb18_lapar', 1, 1, '', '', 'ADD_STAT:MH:@ur02_fail_mh'),

-- 1452 Pilihan 1 (node 15809)
(15801, 15809, 15809, '[Balas Edelweiss]', 15811, 15811, 104, 104, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, '', '', 1, 1, '', 'GX:104 >= @companion_min_guanxi', 'OPEN_WECHAT_COMPOSER:104:15811:15813:sapa:SET_FLAG:lb19_edel_ajak; APPLY_ACTIVITY:SO-02:npc=104'),
(15802, 15809, 15809, '[Video call keluarga]', 15814, 15814, NULL, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 'lb19_videocall', 'lb19_videocall', 1, 1, '', '', 'APPLY_ACTIVITY:PU-04; CONSUME_SLOT_ON_COMPLETE'),
(15803, 15809, 15809, '[Tahan sendiri]', 15815, 15815, NULL, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 'lb19_sendiri', 'lb19_sendiri', 1, 1, '', '', ''),

-- 1453 Pilihan 1 (node 15831)
(15831, 15831, 15831, '[Ke perpustakaan]', 15832, 15832, NULL, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, '', '', 1, 1, '', '', ''),
(15832, 15831, 15831, '[Tetap di kamar]', 15839, 15839, NULL, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 'lb20_kamar', 'lb20_kamar', 1, 1, '', '', ''),

-- 1453 Pilihan 2 (node 15838)
(15841, 15838, 15838, '[Belajar bersama]', 15842, 15842, 104, 104, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 'lb20_belajar', 'lb20_belajar', 1, 1, '', '', 'APPLY_ACTIVITY:SO-04:npc=104; CONSUME_SLOT_ON_COMPLETE'),
(15842, 15838, 15838, '[Mampir sebentar saja]', 15843, 15843, NULL, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 'lb20_mampir', 'lb20_mampir', 1, 1, '', '', ''),

-- 1454 Pilihan 1 (node 15862)
(15861, 15862, 15862, '[Datang]', 15863, 15863, 102, 102, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, '', '', 1, 1, '', '', ''),
(15862, 15862, 15862, '[Abaikan pesannya]', 15872, 15872, 102, 102, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 'lb22_abaikan_haoran', 'lb22_abaikan_haoran', 1, 1, '', '', ''),

-- 1454 Pilihan 2 (node 15867)
(15871, 15867, 15867, '[Bantu dia]', 15868, 15868, 102, 102, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 'lb22_bantu_haoran', 'lb22_bantu_haoran', 1, 1, '', '', 'APPLY_ACTIVITY:SO-04:npc=102; CONSUME_SLOT_ON_COMPLETE'),
(15872, 15867, 15867, '[Antar dia masuk, lalu pergi]', 15869, 15869, 102, 102, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 'lb22_antar_haoran', 'lb22_antar_haoran', 1, 1, '', '', '');

-- ==================== REGISTRASI EVENT 1450-1455 ====================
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
(1450, 'Libur Nasional: Roda Koper', NULL, 18, 18, 'Pagi', 'Any',
 0, 0, 0, 100, 0, 100, 0, 0, 0, 0, 0, NULL, NULL, 1, 92, 15750, 0, 0,
 'EV1450_LIBUR_RODA_KOPER', 18, 18, 'Morning', 0, 0, 0, NULL, 1, 15750, 0, 0,
 'BLOCK_START', '', 'ONCE', 0, NULL, NULL, 'Burnout', 0, 'DAY == 18', '',
 'IF:LP >= @lp_tier1 => SET_FLAG:lb18_tahu_kantin=1; IF:KNOWN:104 => SET_FLAG:lb18_pesan_edel=1; IF:TAHU_INFO_GRUP => SET_FLAG:lb18_baca=1', 1),

(1451, 'Libur Nasional: Kantin Tutup', NULL, 18, 18, 'Siang', 'Any',
 0, 0, 0, 100, 0, 100, 0, 0, 0, 0, 0, NULL, NULL, 1, 80, 15780, 0, 0,
 'EV1451_LIBUR_KANTIN_TUTUP', 18, 18, 'Afternoon', 0, 0, 0, NULL, 1, 15780, 0, 0,
 'BLOCK_START', '', 'ONCE', 0, NULL, NULL, 'Burnout', 0, 'DAY == 18', '', '', 1),

(1452, 'Libur Nasional: Petir di Asrama Kosong', NULL, 19, 19, 'Malam', 'Any',
 0, 0, 0, 100, 0, 100, 0, 0, 0, 0, 0, NULL, NULL, 1, 80, 15800, 0, 0,
 'EV1452_LIBUR_PETIR_ASRAMA', 19, 19, 'Evening', 0, 0, 0, NULL, 1, 15800, 0, 0,
 'BLOCK_START', '', 'ONCE', 0, NULL, NULL, 'Burnout', 0, 'DAY == 19', '',
 'IF:KNOWN:104 && GX:104 >= @companion_min_guanxi => SET_FLAG:lb19_pesan_edel=1', 1),

(1453, 'Libur Nasional: Perpustakaan Setengah Terang', NULL, 20, 20, 'Siang', 'Any',
 0, 0, 0, 100, 0, 100, 0, 0, 0, 0, 0, NULL, NULL, 1, 70, 15830, 0, 0,
 'EV1453_LIBUR_PERPUS', 20, 20, 'Afternoon', 0, 0, 0, NULL, 1, 15830, 0, 0,
 'BLOCK_START', '', 'ONCE', 0, NULL, NULL, 'Burnout', 0, 'DAY == 20 && KNOWN:104', '',
 'IF:!FLAG:lb20_kamar && GX:104 < @companion_min_guanxi => SET_FLAG:lb20_permen=1; IF:!FLAG:lb20_kamar && GX:104 < @companion_min_guanxi => ADD_GX:104:@lib_candy_gx', 1),

(1454, 'Libur Nasional: Haoran Lupa Kartu', NULL, 22, 22, 'Siang', 'Any',
 0, 0, 0, 100, 0, 100, 0, 0, 0, 0, 0, NULL, NULL, 1, 60, 15860, 0, 0,
 'EV1454_LIBUR_HAORAN_LAB', 22, 22, 'Afternoon', 0, 0, 0, NULL, 1, 15860, 0, 0,
 'BLOCK_START', '', 'ONCE', 0, NULL, NULL, 'Burnout', 0, 'DAY == 22 && DONE:1130', '', '', 1),

(1455, 'Libur Nasional: Semua Pulang', NULL, 24, 24, 'Malam', 'Any',
 0, 0, 0, 100, 0, 100, 0, 0, 0, 0, 0, NULL, NULL, 1, 85, 15880, 0, 0,
 'EV1455_LIBUR_SEMUA_PULANG', 24, 24, 'Evening', 0, 0, 0, NULL, 1, 15880, 0, 0,
 'BLOCK_START', '', 'ONCE', 0, NULL, NULL, 'Burnout', 0, 'DAY == 24', '',
 'IF:KNOWN:103 => SET_FLAG:lb24_oleh_yangmei=1; IF:KNOWN:104 && FLAG:lb18_baca => SET_FLAG:lb24_ingatkan_sabtu=1; SET_FLAG:lb_libur_selesai=1', 1);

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
(1450, 'EV1450_LIBUR_RODA_KOPER', 'Libur Nasional: Roda Koper', 92, 18, 18, 'Pagi', 0,
 0, 0, 0, 0, 100, 0, 100, 0, 0, 0, 0, -1, NULL, NULL, 15750, 0, 0, 0, 0,
 'BLOCK_START', '', 'ONCE', 0, NULL, NULL, 'Burnout', 0, 'DAY == 18', '',
 'IF:LP >= @lp_tier1 => SET_FLAG:lb18_tahu_kantin=1; IF:KNOWN:104 => SET_FLAG:lb18_pesan_edel=1; IF:TAHU_INFO_GRUP => SET_FLAG:lb18_baca=1', 1),

(1451, 'EV1451_LIBUR_KANTIN_TUTUP', 'Libur Nasional: Kantin Tutup', 80, 18, 18, 'Siang', 0,
 0, 0, 0, 0, 100, 0, 100, 0, 0, 0, 0, -1, NULL, NULL, 15780, 0, 0, 0, 0,
 'BLOCK_START', '', 'ONCE', 0, NULL, NULL, 'Burnout', 0, 'DAY == 18', '', '', 1),

(1452, 'EV1452_LIBUR_PETIR_ASRAMA', 'Libur Nasional: Petir di Asrama Kosong', 80, 19, 19, 'Malam', 0,
 0, 0, 0, 0, 100, 0, 100, 0, 0, 0, 0, -1, NULL, NULL, 15800, 0, 0, 0, 0,
 'BLOCK_START', '', 'ONCE', 0, NULL, NULL, 'Burnout', 0, 'DAY == 19', '',
 'IF:KNOWN:104 && GX:104 >= @companion_min_guanxi => SET_FLAG:lb19_pesan_edel=1', 1),

(1453, 'EV1453_LIBUR_PERPUS', 'Libur Nasional: Perpustakaan Setengah Terang', 70, 20, 20, 'Siang', 0,
 0, 0, 0, 0, 100, 0, 100, 0, 0, 0, 0, -1, NULL, NULL, 15830, 0, 0, 0, 0,
 'BLOCK_START', '', 'ONCE', 0, NULL, NULL, 'Burnout', 0, 'DAY == 20 && KNOWN:104', '',
 'IF:!FLAG:lb20_kamar && GX:104 < @companion_min_guanxi => SET_FLAG:lb20_permen=1; IF:!FLAG:lb20_kamar && GX:104 < @companion_min_guanxi => ADD_GX:104:@lib_candy_gx', 1),

(1454, 'EV1454_LIBUR_HAORAN_LAB', 'Libur Nasional: Haoran Lupa Kartu', 60, 22, 22, 'Siang', 0,
 0, 0, 0, 0, 100, 0, 100, 0, 0, 0, 0, -1, NULL, NULL, 15860, 0, 0, 0, 0,
 'BLOCK_START', '', 'ONCE', 0, NULL, NULL, 'Burnout', 0, 'DAY == 22 && DONE:1130', '', '', 1),

(1455, 'EV1455_LIBUR_SEMUA_PULANG', 'Libur Nasional: Semua Pulang', 85, 24, 24, 'Malam', 0,
 0, 0, 0, 0, 100, 0, 100, 0, 0, 0, 0, -1, NULL, NULL, 15880, 0, 0, 0, 0,
 'BLOCK_START', '', 'ONCE', 0, NULL, NULL, 'Burnout', 0, 'DAY == 24', '',
 'IF:KNOWN:103 => SET_FLAG:lb24_oleh_yangmei=1; IF:KNOWN:104 && FLAG:lb18_baca => SET_FLAG:lb24_ingatkan_sabtu=1; SET_FLAG:lb_libur_selesai=1', 1);
