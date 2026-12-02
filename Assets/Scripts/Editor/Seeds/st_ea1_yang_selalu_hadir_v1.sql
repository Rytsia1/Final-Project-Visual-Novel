-- ============================================================================
-- Seed Event ARC EDELWEISS BEAT 1 — ST-EA1: YANG SELALU HADIR (Event 1510 + Fallback 1515)
-- Naskah verbatim dari Assets/AgentDocs/events/st_ea1_yang_selalu_hadir.md
-- Rentang ID: node 16600-16699, option 16600-16699, event_id 1510 & 1515
-- Idempoten: aman dijalankan berulang kali.
-- ============================================================================

DELETE FROM tbl_dialogue_options WHERE option_id BETWEEN 16600 AND 16699 OR node_id BETWEEN 16600 AND 16699;
DELETE FROM tbl_dialogue_nodes WHERE node_id BETWEEN 16600 AND 16699;

INSERT INTO tbl_dialogue_nodes (
    node_id, dialogue_id, dialogue_code, speaker_name, dialogue_text, character_sprite_path,
    next_dialogue_id, has_options, npc_id, req_language, req_etiquette, priority,
    condition_expr, alt_next_node_id, bg_texture
) VALUES
-- ==================== ADEGAN 1 — GETARAN (16600-16615) ====================
(16600, 16600, 'STEA1_R_TIME', '', '', '', 16601, 0, 0, 0, 0, 10, 'BLOCK:Malam', 16602, ''),
(16601, 16601, 'STEA1_01_MALAM', '', 'Lampu ruang santai lantai satu masih menyala terang sementara jendela di luar sudah gelap. Hanya ada satu meja panjang, dan satu orang di ujungnya. Aku datang untuk printer. Draf presentasiku harus dicetak sebelum maju.', '', 16603, 0, 0, 0, 0, 10, '', 0, 'Textures/Backgrounds/bg_dorm_lobby'),
(16602, 16602, 'STEA1_01_SIANG', '', 'Lantai satu sepi sejak Jumat. Separuh penghuninya pulang untuk libur Zhongqiu, separuh lagi tidur. Ruang santai di sebelah lobi hanya berisi satu meja panjang, dan satu orang di ujungnya. Aku datang untuk printer. Draf presentasiku harus dicetak sebelum maju.', '', 16603, 0, 0, 0, 0, 10, '', 0, 'Textures/Backgrounds/bg_dorm_lobby'),
(16603, 16603, 'STEA1_02', '', 'Edelweiss tidak mendongak. Di depannya: laptop terbuka, dua kardus kecil yang sudah diselotip, tumpukan amplop putih bertuliskan nama tangan, selembar peta kampus yang dilaminasi sendiri dan dicoret stabilo, dan ponselnya, yang bergetar di meja seperti serangga terbalik. Bergetar, berhenti, bergetar lagi.', 'Assets/Character/Edelweiss/Edelweiss.png', 16604, 0, 104, 0, 0, 10, '', 0, ''),
(16604, 16604, 'STEA1_03', 'Edelweiss', 'Dev! Hai. Printernya macet kalau kertasnya miring. Tendang aja sisi kirinya. *(Aku menendang sisi kirinya. Printer itu berbunyi, lalu bekerja.)*', 'Assets/Character/Edelweiss/Edelweiss.png', 16605, 0, 104, 0, 0, 10, '', 0, ''),
(16605, 16605, 'STEA1_R_DR1', '', '', '', 16606, 0, 0, 0, 0, 10, 'FLAG:dr_ea1_ambil', 16607, ''),
(16606, 16606, 'STEA1_DR_AMBIL', 'Edelweiss', 'Dia merogoh tote bag di kakinya, mengeluarkan satu butir permen karamel susu, dan melemparnya ke arahku tanpa menatap. "Utang lorong. Jangan nolak."', 'Assets/Character/Edelweiss/Edelweiss.png', 16611, 0, 104, 0, 0, 10, '', 0, ''),
(16607, 16607, 'STEA1_R_DR2', '', '', '', 16608, 0, 0, 0, 0, 10, 'FLAG:dr_ea1_tawar_lagi', 16609, ''),
(16608, 16608, 'STEA1_DR_TAWAR', 'Edelweiss', 'Kamu keras kepala, tahu nggak, minggu lalu. Nawarin dua kali. Cuma botol, lagi. *(Dia tersenyum ke layar, bukan ke aku.)*', 'Assets/Character/Edelweiss/Edelweiss.png', 16611, 0, 104, 0, 0, 10, '', 0, ''),
(16609, 16609, 'STEA1_R_DR3', '', '', '', 16610, 0, 0, 0, 0, 10, 'FLAG:dr_ea1_biarkan', 16611, ''),
(16610, 16610, 'STEA1_DR_BIAR', 'Edelweiss', 'Minggu lalu kamu bilang ''oke'' terus jalan. Nggak apa-apa, kok. Aku yang bilang nggak usah, kan. *(Jawabannya terlalu cepat. Aku baru sadar bahwa aku sedang menunggu yang lain.)*', 'Assets/Character/Edelweiss/Edelweiss.png', 16611, 0, 104, 0, 0, 10, '', 0, ''),
(16611, 16611, 'STEA1_04', '', 'Ponselnya bergetar lagi. *Anak Indo Lanwan (38)*. Rizky bertanya password wifi—dibalas dalam tiga detik. Nadia bertanya tempat beli adaptor—tiga detik lagi. Bayu meminta ditemani ke kantor imigrasi besok—jarinya mengambang setengah detik, lalu mengetik: *Bisa dong!!* Dari semua yang kulihat, tidak ada satu pun pesan yang menanyakan sesuatu tentang dirinya.', 'Assets/Character/Edelweiss/Edelweiss.png', 16612, 0, 104, 0, 0, 10, '', 0, ''),
(16612, 16612, 'STEA1_05', '', 'Di sebelah laptopnya ada plastik putih berisi sebuah bakpao. Uapnya sudah lama habis. Plastiknya masih terikat. Dua kardus itu berlabel *ember, bantal, colokan* untuk dua mahasiswa baru yang tiba hari Rabu. Dia akan membawa semuanya sendiri ke lantai tiga.', 'Assets/Character/Edelweiss/Edelweiss.png', 16613, 0, 104, 0, 0, 10, '', 0, ''),
(16613, 16613, 'STEA1_CH1', '', '', '', 0, 1, 104, 0, 0, 10, '', 0, ''),
(16614, 16614, 'STEA1_1A_RESP', 'Edelweiss', 'Hm? 不用不用，没事的！ *(Bú yòng bú yòng, méi shì de! — "Tidak usah, tidak apa-apa!")* Aman! Dikit kok. *(Dia tidak mengangkat kepala. Aku sadar itu bukan jawaban—itu refleks.)*', 'Assets/Character/Edelweiss/Edelweiss.png', 16615, 0, 104, 0, 0, 10, '', 0, ''),
(16615, 16615, 'STEA1_CH1B', '', '', '', 0, 1, 104, 0, 0, 10, '', 0, ''),

-- ==================== ADEGAN 2B — TIGA (16620-16629) ====================
(16620, 16620, 'STEA1_2B_RULANG', '', '', '', 16621, 0, 0, 0, 0, 10, 'FLAG:ea1_ulang', 16622, ''),
(16621, 16621, 'STEA1_2B_ULANG', '', 'Dia mengangkat kepala untuk pertama kali. Tatapannya berhenti di wajahku seperti seseorang yang baru menyadari bahwa aku belum pergi.', 'Assets/Character/Edelweiss/Edelweiss.png', 16622, 0, 104, 0, 0, 10, '', 0, ''),
(16622, 16622, 'STEA1_2B_01', 'Edelweiss', 'Eh, nggak usah, Dev. Itu berat. — "Kardusnya kecil." — Tapi tetap ... nggak usah, beneran, nanti kamu juga ada urusan. — "Printernya masih dua puluh menit."', 'Assets/Character/Edelweiss/Edelweiss.png', 16623, 0, 104, 0, 0, 10, '', 0, ''),
(16623, 16623, 'STEA1_2B_02', 'Edelweiss', '…Itu tiga. Tiga kali. Aturannya: yang pertama ditolak. Yang kedua ditolak juga. Yang ketiga baru boleh. Itu 客气, *kèqi*. Kayak sungkan, tapi ada hitungannya.', 'Assets/Character/Edelweiss/Edelweiss.png', 16625, 0, 104, 0, 0, 10, '', 0, ''),
(16625, 16625, 'STEA1_2B_RLP', '', '', '', 16626, 0, 0, 0, 0, 10, 'LP >= @lp_tier1', 16627, ''),
(16626, 16626, 'STEA1_2B_LPY', '', 'Aku mengenal kata itu. Aku belum pernah tahu bahwa ia punya hitungan.', '', 16628, 0, 0, 0, 0, 10, '', 0, ''),
(16627, 16627, 'STEA1_2B_LPN', '', 'Aku mencatat kata itu di kepalaku, dengan nada yang tadi dia pakai.', '', 16628, 0, 0, 0, 0, 10, '', 0, ''),
(16628, 16628, 'STEA1_2B_03', 'Edelweiss', '"Itu bukan aturan. Itu jebakan." — Makanya orang sini kelihatan ribet. Hari pertama, kamu nolak koper sekali, dan aku langsung mundur. Aku pikir kamu beneran nggak mau. Sekarang kebalikannya. Dan kamu nggak mundur.', 'Assets/Character/Edelweiss/Edelweiss.png', 16629, 0, 104, 0, 0, 10, '', 0, ''),
(16629, 16629, 'STEA1_2B_04', 'Edelweiss', 'Di lift, lampu angka naik: 2, 3. "Dev... Makasih." Pintu lift terbuka. Dia keluar duluan, memunggungiku. "Bukan 客气."', 'Assets/Character/Edelweiss/Edelweiss.png', 16660, 0, 104, 0, 0, 10, '', 0, ''),

-- ==================== ADEGAN 2C — AIR PANAS (16640-16644) ====================
(16640, 16640, 'STEA1_2C_01', '', 'Dispenser di sudut ruang santai menyala hijau. Aku mengambil gelas kertas, mengisinya sampai tiga perempat, dan menaruhnya di meja, di samping bakpao yang dingin. Aku tidak berkata apa-apa. Aku kembali ke printer.', '', 16641, 0, 0, 0, 0, 10, '', 0, ''),
(16641, 16641, 'STEA1_2C_02', 'Edelweiss', '"Apaan ini?" — "Air panas." — "Aku nggak minta air panas." — "Makanya." *(Dia tertawa pendek dan lepas. Dia mengambil gelas itu dengan dua tangan dan meminumnya pelan-pelan.)*', 'Assets/Character/Edelweiss/Edelweiss.png', 16642, 0, 104, 0, 0, 10, '', 0, ''),
(16642, 16642, 'STEA1_2C_03', 'Edelweiss', 'Aku harus bales ini. *(Dia meletakkan satu permen karamel susu di pinggir mejaku.)* Bukan impas, ya. Di sini, utang kecil itu tanda orangnya masih dianggap teman. Kalau impas, ya… selesai.', 'Assets/Character/Edelweiss/Edelweiss.png', 16643, 0, 104, 0, 0, 10, '', 0, ''),
(16643, 16643, 'STEA1_2C_RDR', '', '', '', 16644, 0, 0, 0, 0, 10, 'FLAG:dr_ea1_ambil', 16660, ''),
(16644, 16644, 'STEA1_2C_DR', 'Edelweiss', 'Yang ini bukan yang lorong. Yang itu udah lunas.', 'Assets/Character/Edelweiss/Edelweiss.png', 16660, 0, 104, 0, 0, 10, '', 0, ''),

-- ==================== ADEGAN 2A — NGGAK USAH (16650-16655) ====================
(16650, 16650, 'STEA1_2A_RTIME', '', '', '', 16651, 0, 0, 0, 0, 10, 'BLOCK:Malam', 16652, ''),
(16651, 16651, 'STEA1_2A_MALAM', '', 'Aku kembali ke printer. Edelweiss terus mengetik dan menjawab ponsel. Lampu ruangan menyala terang di depan jendela yang gelap. Akhirnya dia menutup laptop dan mulai mengangkat kardus ke lobi.', '', 16653, 0, 0, 0, 0, 10, '', 0, ''),
(16652, 16652, 'STEA1_2A_SIANG', '', 'Aku kembali ke printer. Edelweiss terus mengetik. Cahaya di jendela bergeser dari putih ke kuning. Pukul lima, dia menutup laptop dan mulai mengangkat kardus ke lobi. Bakpao yang dingin itu tertinggal di meja.', '', 16653, 0, 0, 0, 0, 10, '', 0, ''),
(16653, 16653, 'STEA1_2A_01', 'Edelweiss', 'Pintu kaca lobi dibanting angin. Bunyinya seperti tembakan kecil. Edelweiss melonjak dan kardus itu jatuh; amplop putih menyebar di lantai. "A—aduh! Maaf, maaf, aku—nggak usah, Dev, biar aku—"', 'Assets/Character/Edelweiss/Edelweiss.png', 16654, 0, 104, 0, 0, 10, '', 0, ''),
(16654, 16654, 'STEA1_2A_02', 'Edelweiss', 'Aku sudah berlutut memungut amplop pertama sebelum kalimatnya selesai. "…Ya udah." Kami memungutnya dalam diam. Bantuan yang datang dari kecelakaan tidak perlu ditolak.', 'Assets/Character/Edelweiss/Edelweiss.png', 16655, 0, 104, 0, 0, 10, '', 0, ''),
(16655, 16655, 'STEA1_2A_03', 'Edelweiss', 'Makasih, Dev. *(Nadanya cerah, seperti nada yang dia pakai untuk semua orang di grup itu. Dia membawa kedua kardus itu naik sendirian.)*', 'Assets/Character/Edelweiss/Edelweiss.png', 16660, 0, 104, 0, 0, 10, '', 0, ''),

-- ==================== GABUNG — ADEGAN 3: YANG DIBALIK (16660-16671) ====================
(16660, 16660, 'STEA1_3_RKONK', '', '', '', 16661, 0, 0, 0, 0, 10, 'FLAG:ea1_konkret', 16662, ''),
(16661, 16661, 'STEA1_3_KONK', '', 'Lorong lantai tiga. Dia berdiri di depan pintu kamar kosong dengan satu tangan memegang kunci dan tangan lainnya memegang ponsel. Kardus-kardus sudah di dalam.', 'Assets/Character/Edelweiss/Edelweiss.png', 16665, 0, 104, 0, 0, 10, '', 0, ''),
(16662, 16662, 'STEA1_3_RTUK', '', '', '', 16663, 0, 0, 0, 0, 10, 'FLAG:ea1_tukar', 16664, ''),
(16663, 16663, 'STEA1_3_TUK', '', 'Ruang santai. Dia menutup laptopnya dan merapikan amplop-amplop menjadi satu tumpukan sambil memegang ponsel dengan tangan satunya.', 'Assets/Character/Edelweiss/Edelweiss.png', 16665, 0, 104, 0, 0, 10, '', 0, ''),
(16664, 16664, 'STEA1_3_MUND', '', 'Ruang santai. Dia turun lagi, hanya untuk mengambil bakpao yang tertinggal. Dia berdiri di ambang pintu dengan plastik itu di satu tangan dan ponsel di tangan lainnya.', 'Assets/Character/Edelweiss/Edelweiss.png', 16665, 0, 104, 0, 0, 10, '', 0, ''),
(16665, 16665, 'STEA1_3_MAMA', 'Edelweiss', 'Ponsel itu bergetar. Bukan grup. Layarnya menunjukkan satu nama lain: *Mama 🌷*. Di bawahnya, angka merah: empat belas. Dengan gerakan halus dan terlatih, dia membalik ponselnya menghadap meja. "Spam. Provider." — Tidak ada provider yang memakai emoji bunga tulip.', 'Assets/Character/Edelweiss/Edelweiss.png', 16666, 0, 104, 0, 0, 10, '', 0, ''),
(16666, 16666, 'STEA1_CH2', '', '', '', 0, 1, 104, 0, 0, 10, '', 0, ''),
(16667, 16667, 'STEA1_2A_MAMA', 'Edelweiss', 'Senyumnya berhenti di tempat. "Nggak usah dipikirin, Dev." Itu bukan "tidak usah" yang tadi. Yang ini lebih tipis, dan lebih dingin, dan lebih sungguh-sungguh. Aku tidak mendesak. Aku baru menghitung satu.', 'Assets/Character/Edelweiss/Edelweiss.png', 16669, 0, 104, 0, 0, 10, '', 0, ''),
(16668, 16668, 'STEA1_2B_MAMA', 'Edelweiss', 'Aku tidak berkata apa-apa. "Yuk. Bakpaoku pasti udah jadi batu."', 'Assets/Character/Edelweiss/Edelweiss.png', 16669, 0, 104, 0, 0, 10, '', 0, ''),
(16669, 16669, 'STEA1_3_RPERMEN', '', '', '', 16670, 0, 0, 0, 0, 10, 'FLAG:ea1_tukar || FLAG:dr_ea1_ambil', 16671, ''),
(16670, 16670, 'STEA1_3_PERMEN', '', 'Permen karamel itu masih di genggamanku, hangat dari tanganku.', '', 16671, 0, 0, 0, 0, 10, '', 0, ''),
(16671, 16671, 'STEA1_3_END', '', 'Dari jendela, aku melihat lapangan yang sepi. Edelweiss berjalan duluan ke arah tangga, dua langkah di depanku. Di anak tangga pertama, dia menoleh sekali, hanya untuk memastikan aku mengikuti.', 'Assets/Character/Edelweiss/Edelweiss.png', 0, 0, 104, 0, 0, 10, '', 0, ''),

-- ==================== FALLBACK — fb_ST-EA1 (16690) ====================
(16690, 16690, 'STEA1_FB', '', 'Aku melihatnya dari seberang lobi: Edelweiss mendorong dua kardus kecil dengan lututnya, ponsel terjepit di bahu, dan satu kantong plastik berisi bakpao bergelantung di jarinya. Seseorang dari grup itu berlari mengambil pintu kaca untuknya. Dia berterima kasih dengan senyum yang rapi. Aku tidak sempat menyeberang, dan tidak yakin aku akan diterima kalau sempat. Dia menghilang ke arah tangga, dan pintu kaca menutup perlahan di belakangnya, tanpa bunyi.', 'Assets/Character/Edelweiss/Edelweiss.png', 0, 0, 104, 0, 0, 10, '', 0, 'Textures/Backgrounds/bg_dorm_lobby');

INSERT INTO tbl_dialogue_options (
    option_id, dialogue_id, node_id, option_text, next_dialogue_id, next_node_id,
    target_npc_id, delta_guanxi, delta_etiq, delta_lang, delta_mh, set_flag_key, set_flag_name, set_flag_value, set_flag_val,
    response_code, condition_expr, action_code
) VALUES
-- Pilihan 1 — Cara Menawarkan (node 16613)
(16601, 16613, 16613, '[Tanya terbuka] "Ada yang bisa kubantu?"', 16614, 16614, NULL, 0, 0, 0, 0, '', '', 1, 1, '', '', ''),
(16602, 16613, 16613, '[Tawarkan bagian yang spesifik] "Dua kardus itu ke lantai tiga, biar aku yang bawa. Kamu duduk dulu."', 16620, 16620, 104, 5, 1, 0, 0, 'ea1_konkret', 'ea1_konkret', 1, 1, '', '', ''),
(16603, 16613, 16613, '[Isi cangkir dengan air panas, taruh di mejanya, tanpa bicara]', 16640, 16640, 104, 4, 0, 0, 0, 'ea1_tukar', 'ea1_tukar', 1, 1, '', '', ''),

-- Pilihan 1b — Setelah "Tidak Usah" (node 16615)
(16611, 16615, 16615, '[Ulangi, kali ini lebih konkret] "Dua kardus itu, aku yang bawa ke lantai tiga."', 16620, 16620, 104, 5, 1, 0, 0, 'ea1_ulang', 'ea1_ulang', 1, 1, '', '', 'SET_FLAG:ea1_konkret=1'),
(16612, 16615, 16615, '[Terima penolakannya] "Oke."', 16650, 16650, 104, 1, 0, 0, 0, 'ea1_mundur', 'ea1_mundur', 1, 1, '', '', ''),

-- Pilihan 2 — Angka Merah (node 16666)
(16621, 16666, 16666, '[Tanya sekali] "Itu dari Mama kamu, kan? Nggak dibuka?"', 16667, 16667, NULL, 0, 0, 0, 0, 'ea1_tanya_mama', 'ea1_tanya_mama', 1, 1, '', '', ''),
(16622, 16666, 16666, '[Biarkan]', 16668, 16668, NULL, 0, 0, 0, 0, 'ea1_biarkan_mama', 'ea1_biarkan_mama', 1, 1, '', '', '');

-- ==================== REGISTRASI EVENT 1510 (ST-EA1) & 1515 (fb_ST-EA1) ====================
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
(1510, 'ST-EA1: Yang Selalu Hadir', 104, 13, 16, 'Any', 'Any',
 0, 0, 0, 100, 0, 100, 0, 0, 0, 0, 0, NULL, NULL, 1, 60, 16600, 0, 0,
 0, 0,
 'BLOCK_START', '', 'ONCE', 0, NULL, NULL, 'Burnout', 0,
 '(((DAY == 13 || DAY == 14) && BLOCK:Siang) || (DAY == 15 && BLOCK:Malam) || (DAY == 16 && BLOCK:Malam && !DONE:1501)) && KNOWN:104 && GX:104 >= @ea1_min_gx && RUMOR < 2 && LN:104 < 40 && MH >= @withdrawn_mh_below && PRESENT:104',
 '',
 'SET_FLAG:ea1_done=1; CONSUME_SLOT_ON_COMPLETE',
 1),

(1515, 'fb_ST-EA1: Yang Selalu Hadir (Terlewat)', 104, 16, 17, 'Any', 'Any',
 0, 0, 0, 100, 0, 100, 0, 0, 0, 0, 0, NULL, NULL, 1, 55, 16690, 0, 0,
 0, 0,
 'BLOCK_START', '', 'ONCE', 0, NULL, NULL, NULL, 0,
 '!FLAG:ea1_done && !DONE:1510 && ((DAY == 16 && BLOCK:Malam) || DAY == 17)',
 '',
 'SET_FLAG:ea1_missed=1',
 1);
