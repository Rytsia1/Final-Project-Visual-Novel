-- ============================================================================
-- Seed Event ZHONGQIU: KUE BULAN (Event 1430, 1431, 1432 — Hari 12)
-- Naskah verbatim dari Assets/AgentDocs/Events/ev143x_zhongqiu.md
-- Rentang ID: node 15550-15649, option 15550-15649, event_id 1430-1432
-- Idempoten: aman dijalankan berulang kali.
-- ============================================================================

DELETE FROM tbl_dialogue_options WHERE option_id BETWEEN 15550 AND 15649 OR node_id BETWEEN 15550 AND 15649;
DELETE FROM tbl_dialogue_nodes WHERE node_id BETWEEN 15550 AND 15649;

INSERT INTO tbl_dialogue_nodes (
    node_id, dialogue_id, dialogue_code, speaker_name, dialogue_text, character_sprite_path,
    next_dialogue_id, has_options, npc_id, req_language, req_etiquette, priority,
    condition_expr, alt_next_node_id, bg_texture
) VALUES
-- ==================== 1430 ZHONGQIU: PAGI LIBUR (15550-15559) ====================
(15550, 15550, 'EV1430_R1', '', '', '', 15551, 0, 0, 0, 0, 10, 'TAHU_INFO_GRUP', 15553, ''),
(15551, 15551, 'EV1430_A1', '', 'Tidak ada alarm pagi ini. Grup kelas sepi sejak semalam, kecuali satu pesan yang di-pin: 中秋节放假三天. Libur tiga hari.', '', 15552, 0, 0, 0, 0, 10, '', 0, ''),
(15552, 15552, 'EV1430_A2', '', 'Dari jendela, separuh lapangan parkir asrama sudah kosong. Koper-koper kemarin sore sudah pergi.', '', 0, 0, 0, 0, 0, 10, '', 0, ''),
(15553, 15553, 'EV1430_B1', '', 'Pintu gedung kuliah dikunci. Lampunya mati. Di kaca pintu ada kertas yang ditempel dengan selotip, hanzi besar berwarna merah. Satu-satunya yang kukenali: 中秋.', '', 15554, 0, 0, 0, 0, 10, '', 0, ''),
(15554, 15554, 'EV1430_B2', '', 'Satpam di pos melambai ke arahku dari balik jendelanya.', '', 15555, 0, 0, 0, 0, 10, '', 0, ''),
(15555, 15555, 'EV1430_B3', 'Satpam', '放假了！放假！ *(Fàngjià le! Fàngjià! — "Libur! Libur!")*', '', 15556, 0, 0, 0, 0, 10, '', 0, ''),
(15556, 15556, 'EV1430_B4', '', 'Dia membuat gerakan pulang dengan tangannya. Aku berjalan kembali ke asrama lewat lapangan parkir yang setengah kosong.', '', 0, 0, 0, 0, 0, 10, '', 0, ''),

-- ==================== 1431 ZHONGQIU: KUE BULAN (15560-15629) ====================
(15560, 15560, 'EV1431_RV', '', '', '', 15561, 0, 0, 0, 0, 10, 'DONE:106', 15610, ''),

-- V1: Yang Mei (15561-15609)
(15561, 15561, 'EV1431_V1_01', 'Yang Mei (WeChat)', 'Good afternoon. I am in the lobby of your dormitory. I brought something. It will only take one minute.', 'Assets/Character/Yang Mei/Yang Mei.png', 15562, 0, 103, 0, 0, 10, '', 0, ''),
(15562, 15562, 'EV1431_V1_02', '', 'Dia berdiri di dekat papan pengumuman lobi, memegang kaleng biskuit bulat dengan dua tangan. Pitanya hari ini merah, bukan putih.', 'Assets/Character/Yang Mei/Yang Mei.png', 15563, 0, 103, 0, 0, 10, '', 0, ''),
(15563, 15563, 'EV1431_V1_03', 'Yang Mei', 'Happy Mid-Autumn Festival. These are mooncakes. My grandmother''s recipe.', 'Assets/Character/Yang Mei/Yang Mei.png', 15564, 0, 103, 0, 0, 10, '', 0, ''),
(15564, 15564, 'EV1431_V1_04', '', 'Dia membuka tutup kalengnya. Enam kue bundar, kulitnya berlapis-lapis tipis dan mengilap, dengan cap merah kecil di tengah masing-masing.', 'Assets/Character/Yang Mei/Yang Mei.png', 15565, 0, 103, 0, 0, 10, '', 0, ''),
(15565, 15565, 'EV1431_V1_05', 'Yang Mei', 'I made too many. Edelweiss already has six. Please, take these.', 'Assets/Character/Yang Mei/Yang Mei.png', 15566, 0, 103, 0, 0, 10, '', 0, ''),
(15566, 15566, 'EV1431_V1_CH1', '', '', 'Assets/Character/Yang Mei/Yang Mei.png', 0, 1, 103, 0, 0, 10, '', 0, ''),

(15567, 15567, 'EV1431_P1A_1', 'Devano', '谢谢。Thank you, really.', '', 15568, 0, 0, 0, 0, 10, '', 0, ''),
(15568, 15568, 'EV1431_P1A_2', '', 'Aku menerima kalengnya dengan dua tangan. Dia mengangguk sekali, puas.', '', 15577, 0, 0, 0, 0, 10, '', 0, ''),

(15569, 15569, 'EV1431_P1B_1', 'Yang Mei', 'No, no pork. Red bean only. 豆沙.', 'Assets/Character/Yang Mei/Yang Mei.png', 15570, 0, 103, 0, 0, 10, '', 0, ''),
(15570, 15570, 'EV1431_P1B_2', '', '(Dia mengatakannya dengan yakin, karena itu memang benar untuk isinya.)', '', 15571, 0, 0, 0, 0, 10, '', 0, ''),
(15571, 15571, 'EV1431_P1B_3', '', 'Aku menerima kalengnya.', '', 15577, 0, 0, 0, 0, 10, '', 0, ''),

(15572, 15572, 'EV1431_P1C_1', '', 'Yang Mei berhenti. Tangannya masih memegang tutup kaleng.', 'Assets/Character/Yang Mei/Yang Mei.png', 15573, 0, 103, 0, 0, 10, '', 0, ''),
(15573, 15573, 'EV1431_P1C_2', 'Yang Mei', '…The crust.', 'Assets/Character/Yang Mei/Yang Mei.png', 15574, 0, 103, 0, 0, 10, '', 0, ''),
(15574, 15574, 'EV1431_P1C_3', 'Yang Mei', 'Yes. Lard. My grandmother always uses— I did not think. I am so sorry. We ate at the halal noodle place together, and I still—', 'Assets/Character/Yang Mei/Yang Mei.png', 15575, 0, 103, 0, 0, 10, '', 0, ''),
(15575, 15575, 'EV1431_P1C_4', '', 'Kalimatnya pecah tiga kali. Tutup kaleng di tangannya miring, dan dua kue hampir tergelincir. Gadis yang berdiri setegak foto di gerbang kota lama sedang kehilangan pegangan di lobi asrama laki-laki.', 'Assets/Character/Yang Mei/Yang Mei.png', 15595, 0, 103, 0, 0, 10, '', 0, ''),

-- Adegan 2 Kamar
(15577, 15577, 'EV1431_S2_01', '', 'Di kamar, aku membuka kalengnya lagi. Kulitnya rapuh dan meninggalkan serpihan berkilap minyak di jariku.', '', 15578, 0, 0, 0, 0, 10, '', 0, ''),
(15578, 15578, 'EV1431_S2_R1', '', '', '', 15579, 0, 0, 0, 0, 10, 'AL >= 1', 15581, ''),
(15579, 15579, 'EV1431_S2_AL1', '', 'Aku memotretnya dan mencari 酥皮月饼 di Baidu. Hasil pertama: resep. Baris kedua daftar bahannya: 低筋面粉、猪油.', '', 15580, 0, 0, 0, 0, 10, '', 0, ''),
(15580, 15580, 'EV1431_S2_AL2', '', '猪. Babi.', '', 15593, 0, 0, 0, 0, 10, '', 0, ''),
(15581, 15581, 'EV1431_S2_R2', '', '', '', 15582, 0, 0, 0, 0, 10, 'GX:104 >= @companion_min_guanxi', 15584, ''),
(15582, 15582, 'EV1431_S2_ED1', 'Edelweiss (WeChat)', 'Yang Mei ngasih kamu kue bulan buatan neneknya ya?', 'Assets/Character/Edelweiss/Edelweiss.png', 15583, 0, 104, 0, 0, 10, '', 0, ''),
(15583, 15583, 'EV1431_S2_ED2', 'Edelweiss (WeChat)', 'Jangan dimakan dulu. Kulit yang model gitu biasanya pake 猪油, lemak babi. Dia pasti lupa. Dia nggak bakal sengaja.', 'Assets/Character/Edelweiss/Edelweiss.png', 15593, 0, 104, 0, 0, 10, '', 0, ''),
(15584, 15584, 'EV1431_S2_EL1', '', 'Isinya kacang merah. Yang Mei bilang begitu, dan aku percaya. Tapi aku tidak tahu kulitnya dibuat dari apa, dan aku tidak tahu kata untuk menanyakannya.', '', 15585, 0, 0, 0, 0, 10, '', 0, ''),
(15585, 15585, 'EV1431_S2_EL2', '', 'Aku menutup kalengnya dan menaruhnya di meja.', '', 15586, 0, 0, 0, 0, 10, '', 0, ''),
(15586, 15586, 'EV1431_CH2', '', '', '', 0, 1, 103, 0, 0, 10, '', 0, ''),

(15587, 15587, 'EV1431_P2A_WC1', 'Yang Mei (WeChat)', 'Flour and lard. Lard is pig fat.', 'Assets/Character/Yang Mei/Yang Mei.png', 15588, 0, 103, 0, 0, 10, '', 0, ''),
(15588, 15588, 'EV1431_P2A_WC2', 'Yang Mei (WeChat)', 'Oh no.', 'Assets/Character/Yang Mei/Yang Mei.png', 15589, 0, 103, 0, 0, 10, '', 0, ''),
(15589, 15589, 'EV1431_P2A_WC3', 'Yang Mei (WeChat)', 'Devano, I am so sorry. I only thought about the filling.', 'Assets/Character/Yang Mei/Yang Mei.png', 15602, 0, 103, 0, 0, 10, '', 0, ''),
(15591, 15591, 'EV1431_P2B_DIAM', '', 'Kalengnya tetap di meja, tidak dibuka lagi.', '', 0, 0, 0, 0, 0, 10, '', 0, ''),

(15593, 15593, 'EV1431_WC_INIT1', 'Devano (WeChat)', 'The mooncakes, I think the crust has lard. I can''t eat pork, including lard. I''m sorry.', '', 15594, 0, 0, 0, 0, 10, '', 0, ''),
(15594, 15594, 'EV1431_WC_INIT2', 'Yang Mei (WeChat)', 'Oh no. Devano, I am so sorry. I only thought about the filling.', 'Assets/Character/Yang Mei/Yang Mei.png', 15602, 0, 103, 0, 0, 10, '', 0, ''),

-- P2 Versi Langsung
(15595, 15595, 'EV1431_P2_DIR_CH', '', '', 'Assets/Character/Yang Mei/Yang Mei.png', 0, 1, 103, 0, 0, 10, '', 0, ''),
(15596, 15596, 'EV1431_P2_DIR_A1', '', 'Yang Mei menatapku sebentar, lalu menutup kalengnya pelan-pelan dan memeluknya ke dada.', 'Assets/Character/Yang Mei/Yang Mei.png', 15597, 0, 103, 0, 0, 10, '', 0, ''),
(15597, 15597, 'EV1431_P2_DIR_A2', 'Yang Mei', 'With oil. Yes. I will ask my grandmother how. Tea. Yes.', 'Assets/Character/Yang Mei/Yang Mei.png', 0, 0, 103, 0, 0, 10, '', 0, ''),
(15598, 15598, 'EV1431_P2_DIR_B1', 'Yang Mei', 'Of course. Of course. (Dia menutup kalengnya dan mengangguk dua kali, terlalu cepat.)', 'Assets/Character/Yang Mei/Yang Mei.png', 0, 0, 103, 0, 0, 10, '', 0, ''),
(15599, 15599, 'EV1431_P2_DIR_C1', 'Yang Mei', 'Are you sure?', 'Assets/Character/Yang Mei/Yang Mei.png', 15600, 0, 103, 0, 0, 10, '', 0, ''),
(15600, 15600, 'EV1431_P2_DIR_C2', '', 'Aku mengangguk. Kalengnya akan tetap di mejaku, tidak dimakan.', '', 0, 0, 0, 0, 0, 10, '', 0, ''),

-- P2 Versi WeChat
(15602, 15602, 'EV1431_P2_WC_CH', '', '', 'Assets/Character/Yang Mei/Yang Mei.png', 0, 1, 103, 0, 0, 10, '', 0, ''),
(15603, 15603, 'EV1431_P2_WC_A1', 'Yang Mei (WeChat)', 'With oil. Yes. I will ask my grandmother how.', 'Assets/Character/Yang Mei/Yang Mei.png', 15604, 0, 103, 0, 0, 10, '', 0, ''),
(15604, 15604, 'EV1431_P2_WC_A2', 'Yang Mei (WeChat)', 'Tea, yes. Thank you for telling me.', 'Assets/Character/Yang Mei/Yang Mei.png', 0, 0, 103, 0, 0, 10, '', 0, ''),
(15605, 15605, 'EV1431_P2_WC_B1', 'Yang Mei (WeChat)', 'I understand. Sorry again.', 'Assets/Character/Yang Mei/Yang Mei.png', 0, 0, 103, 0, 0, 10, '', 0, ''),
(15606, 15606, 'EV1431_P2_WC_C1', 'Yang Mei (WeChat)', 'Are you sure?', 'Assets/Character/Yang Mei/Yang Mei.png', 15607, 0, 103, 0, 0, 10, '', 0, ''),
(15607, 15607, 'EV1431_P2_WC_C2', '', 'Aku membalas dengan stiker jempol. Kalengnya akan tetap di mejaku, tidak dimakan.', '', 0, 0, 0, 0, 0, 10, '', 0, ''),

-- V2: Tetangga Kamar (15610-15629)
(15610, 15610, 'EV1431_V2_01', '', 'Pintu kamarku diketuk. Penghuni kamar sebelah, dengan kotak karton kecil di tangan.', '', 15611, 0, 0, 0, 0, 10, '', 0, ''),
(15611, 15611, 'EV1431_V2_R1', '', '', '', 15612, 0, 0, 0, 0, 10, 'FLAG:s1301_tetangga', 15613, ''),
(15612, 15612, 'EV1431_V2_HONG', 'Tetangga', '红烧肉！ (Dia menunjuk dirinya, lalu menunjukku, lalu tertawa.) 回礼！ *(Huílǐ! — "Balasan!")*', '', 15614, 0, 0, 0, 0, 10, '', 0, ''),
(15613, 15613, 'EV1431_V2_NORM', 'Tetangga', '中秋快乐！我妈寄的。 *(Zhōngqiū kuàilè! Wǒ mā jì de. — "Selamat Zhongqiu! Kiriman ibuku.")*', '', 15614, 0, 0, 0, 0, 10, '', 0, ''),
(15614, 15614, 'EV1431_V2_02', '', 'Dia membuka kotaknya. Empat kue bulan, masih sedikit hangat dari microwave, dengan tulisan merah di bungkusnya: 鲜肉月饼.', '', 15615, 0, 0, 0, 0, 10, '', 0, ''),
(15615, 15615, 'EV1431_V2_R2', '', '', '', 15616, 0, 0, 0, 0, 10, 'LP >= @lp_tier1 || FLAG:s1301_catat_kata', 15619, ''),
(15616, 15616, 'EV1431_V2_LP1', '', '肉. Daging. Aku tahu kata yang di depannya bukan 鸡.', '', 15617, 0, 0, 0, 0, 10, '', 0, ''),
(15617, 15617, 'EV1431_V2_LP2', 'Devano', '猪肉？', '', 15618, 0, 0, 0, 0, 10, '', 0, ''),
(15618, 15618, 'EV1431_V2_LP3', 'Tetangga', '对！猪肉！很香！', '', 15621, 0, 0, 0, 0, 10, '', 0, ''),
(15619, 15619, 'EV1431_V2_NOLP1', '', 'Aku menunjuk isinya yang terlihat dari pinggir, lalu memasang wajah bertanya.', '', 15620, 0, 0, 0, 0, 10, '', 0, ''),
(15620, 15620, 'EV1431_V2_NOLP2', 'Tetangga', '肉！猪肉！ (Dia menempelkan jari ke ujung hidung dan mendorongnya ke atas.)', '', 15621, 0, 0, 0, 0, 10, '', 0, ''),
(15621, 15621, 'EV1431_V2_CH', '', '', '', 0, 1, 0, 0, 0, 10, '', 0, ''),
(15622, 15622, 'EV1431_V2_A1', '', 'Aku mengambil satu bungkus camilan dari koper dan menyerahkannya. "我不吃猪肉。这个给你。" *(Wǒ bù chī zhūròu. Zhège gěi nǐ. — "Aku tidak makan babi. Ini buat kamu.")*', '', 15623, 0, 0, 0, 0, 10, '', 0, ''),
(15623, 15623, 'EV1431_V2_A2', '', 'Dia melihat bungkusnya, membalik-baliknya, membaca tulisan yang tidak bisa dia baca.', '', 15624, 0, 0, 0, 0, 10, '', 0, ''),
(15624, 15624, 'EV1431_V2_A3', 'Tetangga', '哦！清真！明白明白。 *(Ó! Qīngzhēn! Míngbai míngbai. — "Oh! Halal! Paham, paham.")*', '', 15625, 0, 0, 0, 0, 10, '', 0, ''),
(15625, 15625, 'EV1431_V2_A4', '', 'Dia membawa camilanku dan kue bulannya kembali ke kamarnya, dan lima menit kemudian aku mendengarnya tertawa sendiri di balik dinding sambil mengunyah.', '', 0, 0, 0, 0, 0, 10, '', 0, ''),
(15626, 15626, 'EV1431_V2_B1', 'Tetangga', '哦哦，没事没事！ *(Ó ó, méishì méishì! — "Oh, nggak apa-apa!")*', '', 15627, 0, 0, 0, 0, 10, '', 0, ''),
(15627, 15627, 'EV1431_V2_B2', '', 'Dia menutup kotaknya dan kembali ke kamarnya. Pintunya tertutup sedikit lebih cepat daripada waktu dia datang.', '', 0, 0, 0, 0, 0, 10, '', 0, ''),
(15628, 15628, 'EV1431_V2_C1', '', 'Aku menerimanya dan berterima kasih. Sorenya, kotak itu kutaruh di meja dapur bersama di lantai ini. Malam harinya sudah kosong.', '', 0, 0, 0, 0, 0, 10, '', 0, ''),

-- ==================== 1432 ZHONGQIU: BULAN (15630-15649) ====================
(15630, 15630, 'EV1432_01', '', 'Dari jendela kamar, bulannya terlihat di atas atap gedung seberang. Bulat, lebih kuning daripada yang kuingat.', '', 15631, 0, 0, 0, 0, 10, '', 0, ''),
(15631, 15631, 'EV1432_02', '', 'Lantai asrama sepi. Kamar-kamar di kiri dan kananku gelap. Yang tidak pulang kampung sedang di luar, entah di mana.', '', 15632, 0, 0, 0, 0, 10, '', 0, ''),
(15632, 15632, 'EV1432_R1', '', '', '', 15633, 0, 0, 0, 0, 10, 'GX:104 >= @companion_min_guanxi', 15639, ''),
(15633, 15633, 'EV1432_ED1', 'Edelweiss (WeChat)', 'Turun ke lapangan! Aku bawa kue bulan 清真, beli di toko roti deket restoran Lanzhou.', 'Assets/Character/Edelweiss/Edelweiss.png', 15634, 0, 104, 0, 0, 10, '', 0, ''),
(15634, 15634, 'EV1432_ED2', 'Edelweiss (WeChat)', 'Zhongqiu tuh kayak Lebaran-nya mereka. Semua pulang. Yang nggak pulang, ya kumpul sama yang ada.', 'Assets/Character/Edelweiss/Edelweiss.png', 15635, 0, 104, 0, 0, 10, '', 0, ''),
(15635, 15635, 'EV1432_R2', '', '', '', 15636, 0, 0, 0, 0, 10, 'DONE:106', 15639, ''),
(15636, 15636, 'EV1432_ED3', 'Edelweiss (WeChat)', 'Yang Mei juga ikut.', 'Assets/Character/Edelweiss/Edelweiss.png', 15637, 0, 104, 0, 0, 10, '', 0, ''),
(15637, 15637, 'EV1432_R3', '', '', '', 15638, 0, 0, 0, 0, 10, 'FLAG:zq_iyakan || FLAG:zq_simpan_diam', 15639, ''),
(15638, 15638, 'EV1432_ED4', 'Edelweiss (WeChat)', 'Dia nanya kamu suka kuenya nggak. Aku bilang tanya sendiri.', 'Assets/Character/Edelweiss/Edelweiss.png', 15639, 0, 104, 0, 0, 10, '', 0, ''),
(15639, 15639, 'EV1432_CH3', '', '', '', 0, 1, 0, 0, 0, 10, '', 0, ''),

(15640, 15640, 'EV1432_A1', '', 'Lapangan olahraga penuh mahasiswa yang tidak pulang. Duduk melingkar di atas rumput sintetis, ponsel menyala, kotak kue bulan dibuka di tengah. Edelweiss melambai dengan dua tangan dari lingkaran paling dekat dengan lampu.', 'Assets/Character/Edelweiss/Edelweiss.png', 15641, 0, 104, 0, 0, 10, '', 0, ''),
(15641, 15641, 'EV1432_RA1', '', '', '', 15642, 0, 0, 0, 0, 10, 'DONE:106 && (FLAG:zq_jujur_janji || FLAG:zq_jujur_singkat)', 15643, ''),
(15642, 15642, 'EV1432_A_YM_J', '', 'Yang Mei duduk di sebelahnya. Dia menggeser kotak kue bulan 清真 ke arahku sebelum aku duduk, lalu pura-pura sedang melihat bulan.', 'Assets/Character/Yang Mei/Yang Mei.png', 15646, 0, 103, 0, 0, 10, '', 0, ''),
(15643, 15643, 'EV1432_RA2', '', '', '', 15644, 0, 0, 0, 0, 10, 'DONE:106 && (FLAG:zq_iyakan || FLAG:zq_simpan_diam)', 15646, ''),
(15644, 15644, 'EV1432_A_YM_C1', 'Yang Mei', 'Did you try the mooncakes?', 'Assets/Character/Yang Mei/Yang Mei.png', 15645, 0, 103, 0, 0, 10, '', 0, ''),
(15645, 15645, 'EV1432_A_YM_C2', 'Yang Mei', 'Oh. Please do, before they become dry.', 'Assets/Character/Yang Mei/Yang Mei.png', 15646, 0, 103, 0, 0, 10, '', 0, ''),
(15646, 15646, 'EV1432_A_END', '', 'Kue bulan Edelweiss isinya biji teratai. Terlalu manis. Aku makan dua.', '', 0, 0, 0, 0, 0, 10, '', 0, ''),

(15647, 15647, 'EV1432_B1', '', 'Aku memotret bulan dari jendela. Lensaku tidak cukup panjang; hasilnya titik putih di langit hitam. Aku tetap mengirimnya.', '', 15648, 0, 0, 0, 0, 10, '', 0, ''),
(15648, 15648, 'EV1432_B2', '', 'Satu jam kemudian Ibu membalas dengan foto juga. Bulan di atas genteng rumah, sama kecilnya, sama putihnya, dengan kabel listrik melintang di depannya.', '', 15649, 0, 0, 0, 0, 10, '', 0, ''),
(15649, 15649, 'EV1432_B3', 'Ibu (WeChat)', 'Di sini juga bulat.', '', 0, 0, 0, 0, 0, 10, '', 0, '');

INSERT INTO tbl_dialogue_options (
    option_id, dialogue_id, node_id, option_text, next_dialogue_id, next_node_id,
    target_npc_id, stat_gain_guanxi_npc_id, delta_guanxi, effect_guanxi, stat_gain_guanxi_amount,
    delta_etiq, effect_etiquette, stat_gain_etiquette,
    delta_lang, effect_language, stat_gain_language,
    delta_mh, effect_mental,
    set_flag_key, set_flag_name, set_flag_value, set_flag_val,
    response_code, condition_expr, action_code
) VALUES
-- 1431 P1 (node 15566)
(15561, 15566, 15566, '[Terima dengan dua tangan]', 15567, 15567, 103, 103, 0, 0, 0, 1, 1, 1, 0, 0, 0, 0, 0, 'zq_terima', 'zq_terima', 1, 1, '', '', ''),
(15562, 15566, 15566, '[Tanya isinya] "What''s inside? Is there any pork?"', 15569, 15569, 103, 103, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 'zq_tanya_isi', 'zq_tanya_isi', 1, 1, '', '', ''),
(15563, 15566, 15566, '[Tanya soal minyaknya] "皮里……有猪油吗？"', 15572, 15572, 103, 103, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 'zq_tanya_minyak', 'zq_tanya_minyak', 1, 1, '', 'LP >= @lp_tier1 || FLAG:s1301_catat_kata', ''),

-- 1431 P2-tahu (node 15586)
(15571, 15586, 15586, '[Tanya Yang Mei lewat WeChat] "Thank you again! Can I ask what the crust is made of?"', 15587, 15587, 103, 103, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 'zq_tahu_minyak', 'zq_tahu_minyak', 1, 1, '', '', ''),
(15572, 15586, 15586, '[Simpan, tidak dimakan, tidak bertanya]', 15591, 15591, 103, 103, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 'zq_simpan_diam', 'zq_simpan_diam', 1, 1, '', '', ''),

-- 1431 P2 Versi Langsung (node 15595)
(15581, 15595, 15595, '[Jujur, lalu tawarkan ganti] "It''s okay, really. Teach me to make them with oil one day? And this weekend, tea?"', 15596, 15596, 103, 103, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 'zq_jujur_janji', 'zq_jujur_janji', 1, 1, 'DECLINE_SOFT_PROMISE', '', ''),
(15582, 15595, 15595, '[Jujur, singkat] "Sorry, I can''t eat lard."', 15598, 15598, 103, 103, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 'zq_jujur_singkat', 'zq_jujur_singkat', 1, 1, 'DECLINE_BLUNT', '', ''),
(15583, 15595, 15595, '[Terima saja, bilang tidak apa-apa] "No, no, it''s fine. I''ll keep them. Thank you."', 15599, 15599, 103, 103, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 'zq_iyakan', 'zq_iyakan', 1, 1, 'DECLINE_PUBLIC_YES', '', ''),

-- 1431 P2 Versi WeChat (node 15602)
(15584, 15602, 15602, '[Jujur, lalu tawarkan ganti] "Teach me to make them with oil one day? And this weekend, tea?"', 15603, 15603, 103, 103, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 'zq_jujur_janji', 'zq_jujur_janji', 1, 1, 'DECLINE_SOFT_PROMISE', '', ''),
(15585, 15602, 15602, '[Jujur, singkat] "Sorry, I can''t eat lard."', 15605, 15605, 103, 103, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 'zq_jujur_singkat', 'zq_jujur_singkat', 1, 1, 'DECLINE_BLUNT', '', ''),
(15586, 15602, 15602, '[Terima saja, bilang tidak apa-apa] "No, no, it''s fine. I''ll keep them. Thank you."', 15606, 15606, 103, 103, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 'zq_iyakan', 'zq_iyakan', 1, 1, 'DECLINE_PUBLIC_YES', '', ''),

-- 1431 V2 Tetangga (node 15621)
(15601, 15621, 15621, '[Jelaskan, balas dengan camilan Indonesia]', 15622, 15622, NULL, 0, 0, 0, 0, 1, 1, 1, 0, 0, 0, 0, 0, 'zq_tetangga_balas', 'zq_tetangga_balas', 1, 1, '', 'SNACK >= 1', 'ADD_SNACK:-1'),
(15602, 15621, 15621, '[Jelaskan, kembalikan] "不好意思，我不吃猪肉。"', 15626, 15626, NULL, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 'zq_tetangga_tolak', 'zq_tetangga_tolak', 1, 1, '', '', ''),
(15603, 15621, 15621, '[Terima, lalu berikan ke orang lain]', 15628, 15628, NULL, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 'zq_tetangga_diam', 'zq_tetangga_diam', 1, 1, '', '', ''),

-- 1432 Malam Zhongqiu (node 15639)
(15631, 15639, 15639, '[Turun ke lapangan]', 15640, 15640, 104, 104, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 'zq_lapangan', 'zq_lapangan', 1, 1, '', 'GX:104 >= @companion_min_guanxi', 'IF:DONE:106 => APPLY_ACTIVITY:SO-01:party=104,103; IF:!DONE:106 => APPLY_ACTIVITY:SO-01:npc=104; CONSUME_SLOT_ON_COMPLETE'),
(15632, 15639, 15639, '[Foto bulan, kirim ke grup keluarga]', 15647, 15647, NULL, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 'zq_foto_bulan', 'zq_foto_bulan', 1, 1, '', '', ''),
(15633, 15639, 15639, '[Video call keluarga]', 0, 0, NULL, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 'zq_videocall', 'zq_videocall', 1, 1, '', 'STATUS:Homesick', 'APPLY_ACTIVITY:PU-04; CONSUME_SLOT_ON_COMPLETE');

-- ==================== REGISTRASI EVENT 1430-1432 ====================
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
(1430, 'Zhongqiu: Pagi Libur', NULL, 12, 12, 'Pagi', 'Any',
 0, 0, 0, 100, 0, 100, 0, 0, 0, 0, 0, NULL, NULL, 1, 90, 15550, 0, 0,
 'EV1430_ZHONGQIU_PAGI', 12, 12, 'Morning', 0, 0, 0, NULL, 1, 15550, 0, 0,
 'BLOCK_START', '', 'ONCE', 0, NULL, NULL, 'Burnout', 0, 'DAY == 12', '',
 'IF:!TAHU_INFO_GRUP => SET_FLAG:zq_tidak_tahu=1', 1),

(1431, 'Zhongqiu: Kue Bulan', NULL, 12, 12, 'Siang', 'Any',
 0, 0, 0, 100, 0, 100, 0, 0, 0, 0, 0, NULL, NULL, 1, 80, 15560, 0, 0,
 'EV1431_ZHONGQIU_KUE', 12, 12, 'Afternoon', 0, 0, 0, NULL, 1, 15560, 0, 0,
 'BLOCK_START', '', 'ONCE', 0, NULL, NULL, 'Burnout', 0, 'DAY == 12', '',
 'IF:DONE:106 && !FLAG:zq_tanya_minyak && !FLAG:zq_simpan_diam && (AL >= 1 || GX:104 >= @companion_min_guanxi) => SET_FLAG:zq_tahu_minyak=1', 1),

(1432, 'Zhongqiu: Bulan', NULL, 12, 12, 'Malam', 'Any',
 0, 0, 0, 100, 0, 100, 0, 0, 0, 0, 0, NULL, NULL, 1, 80, 15630, 0, 0,
 'EV1432_ZHONGQIU_BULAN', 12, 12, 'Evening', 0, 0, 0, NULL, 1, 15630, 0, 0,
 'BLOCK_START', '', 'ONCE', 0, NULL, NULL, 'Burnout', 0, 'DAY == 12', '', '', 1);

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
(1430, 'EV1430_ZHONGQIU_PAGI', 'Zhongqiu: Pagi Libur', 90, 12, 12, 'Pagi', 0,
 0, 0, 0, 0, 100, 0, 100, 0, 0, 0, 0, -1, NULL, NULL, 15550, 0, 0, 0, 0,
 'BLOCK_START', '', 'ONCE', 0, NULL, NULL, 'Burnout', 0, 'DAY == 12', '',
 'IF:!TAHU_INFO_GRUP => SET_FLAG:zq_tidak_tahu=1', 1),

(1431, 'EV1431_ZHONGQIU_KUE', 'Zhongqiu: Kue Bulan', 80, 12, 12, 'Siang', 0,
 0, 0, 0, 0, 100, 0, 100, 0, 0, 0, 0, -1, NULL, NULL, 15560, 0, 0, 0, 0,
 'BLOCK_START', '', 'ONCE', 0, NULL, NULL, 'Burnout', 0, 'DAY == 12', '',
 'IF:DONE:106 && !FLAG:zq_tanya_minyak && !FLAG:zq_simpan_diam && (AL >= 1 || GX:104 >= @companion_min_guanxi) => SET_FLAG:zq_tahu_minyak=1', 1),

(1432, 'EV1432_ZHONGQIU_BULAN', 'Zhongqiu: Bulan', 80, 12, 12, 'Malam', 0,
 0, 0, 0, 0, 100, 0, 100, 0, 0, 0, 0, -1, NULL, NULL, 15630, 0, 0, 0, 0,
 'BLOCK_START', '', 'ONCE', 0, NULL, NULL, 'Burnout', 0, 'DAY == 12', '', '', 1);
