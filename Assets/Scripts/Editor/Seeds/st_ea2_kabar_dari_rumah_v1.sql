-- ============================================================================
-- Seed Event ARC EDELWEISS BEAT 2 — ST-EA2: KABAR DARI RUMAH (Event 1511 + Fallback 1516)
-- Naskah verbatim dari Assets/AgentDocs/events/st_ea2_kabar_dari_rumah.md
-- Rentang ID: node 16700-16799, option 16700-16799, event_id 1511 & 1516
-- Idempoten: aman dijalankan berulang kali.
-- ============================================================================

DELETE FROM tbl_dialogue_options WHERE option_id BETWEEN 16700 AND 16799 OR node_id BETWEEN 16700 AND 16799;
DELETE FROM tbl_dialogue_nodes WHERE node_id BETWEEN 16700 AND 16799;

INSERT INTO tbl_dialogue_nodes (
    node_id, dialogue_id, dialogue_code, speaker_name, dialogue_text, character_sprite_path,
    next_dialogue_id, has_options, npc_id, req_language, req_etiquette, priority,
    condition_expr, alt_next_node_id, bg_texture
) VALUES
-- ==================== ADEGAN 1 — DUA JAM SEPULUH MENIT (16700-16718) ====================
(16700, 16700, 'STEA2_R_GRUP', '', '', '', 16701, 0, 0, 0, 0, 10, 'DAY >= 25', 16702, ''),
(16701, 16701, 'STEA2_01_MALAM', '', 'Aku membuka bisuan grup *Anak Indo Lanwan (38)* sehari setelah ruang santai. Malam ini grup itu bergerak pelan: Rizky (17.52) tanya isi ulang kartu bus, Nadia (18.40) tanya jadwal bus, Bayu (19.35) heran Kak Edel belum membalas, lalu Rizky (20.02): "yaudah, aku tanya anak lain deh". Dua jam sepuluh menit tanpa jawaban.', '', 16703, 0, 0, 0, 0, 10, '', 0, 'Textures/Backgrounds/bg_dorm_lobby'),
(16702, 16702, 'STEA2_01_SIANG', '', 'Aku membuka bisuan grup *Anak Indo Lanwan (38)* sehari setelah ruang santai. Siang ini grup itu bergerak pelan: Rizky (11.52) tanya isi ulang kartu bus, Nadia (12.40) tanya jadwal bus, Bayu (13.35) heran Kak Edel belum membalas, lalu Rizky (14.02): "yaudah, aku tanya anak lain deh". Dua jam sepuluh menit tanpa jawaban.', '', 16703, 0, 0, 0, 0, 10, '', 0, 'Textures/Backgrounds/bg_dorm_lobby'),
(16703, 16703, 'STEA2_02', '', 'Ruang santai kosong. Dispenser menyala hijau. Printer diam, dengan selembar kertas miring di nampannya.', '', 16704, 0, 0, 0, 0, 10, '', 0, ''),
(16704, 16704, 'STEA2_R_TUKAR1', '', '', '', 16705, 0, 0, 0, 0, 10, 'FLAG:ea1_tukar', 16706, ''),
(16705, 16705, 'STEA2_TUKAR1', '', 'Aku mengisi satu gelas kertas dari dispenser tanpa memutuskan untuk melakukannya, dan membawanya.', '', 16706, 0, 0, 0, 0, 10, '', 0, ''),
(16706, 16706, 'STEA2_03', 'Edelweiss', 'Di tangga dalam terdengar *klik. Klik.* Tutup stabilo. Dia duduk di anak tangga ketujuh dari bawah, kerah Peter Pan-nya miring. "Aku nggak apa-apa." — "Aku belum nanya." Senyumnya datang setengah detik terlambat. "Oh. Iya."', 'Assets/Character/Edelweiss/Edelweiss.png', 16707, 0, 104, 0, 0, 10, '', 0, ''),
(16707, 16707, 'STEA2_R_PERPUS', '', '', '', 16708, 0, 0, 0, 0, 10, 'DAY >= 25', 16709, ''),
(16708, 16708, 'STEA2_PERPUS_UTS', 'Edelweiss', 'Perpus rame banget hari ini, UTS. Cari yang lantai tiga aja.', 'Assets/Character/Edelweiss/Edelweiss.png', 16710, 0, 104, 0, 0, 10, '', 0, ''),
(16709, 16709, 'STEA2_PERPUS_LIBUR', 'Edelweiss', 'Kamu nyari buku? Perpus buka sampai setengah lima. Lantai dua sama tiga doang yang dibuka.', 'Assets/Character/Edelweiss/Edelweiss.png', 16710, 0, 104, 0, 0, 10, '', 0, ''),
(16710, 16710, 'STEA2_04', '', 'Ponselnya tergeletak di anak tangga di sebelahnya, layarnya menyala dengan satu notifikasi: *Mama 🌷 — Nggak apa-apa nggak pulang, Nak. Mama ngerti, tiketnya pasti maha…* Untuk yang satu ini, dia tidak membaliknya.', 'Assets/Character/Edelweiss/Edelweiss.png', 16711, 0, 104, 0, 0, 10, '', 0, ''),
(16711, 16711, 'STEA2_R_MAMA1', '', '', '', 16712, 0, 0, 0, 0, 10, 'FLAG:ea1_tanya_mama', 16713, ''),
(16712, 16712, 'STEA2_MAMA_TANYA', 'Edelweiss', 'Kamu udah nanya sekali. *(Dia tidak menambahkan apa-apa lagi. Itu sudah jelas.)*', 'Assets/Character/Edelweiss/Edelweiss.png', 16714, 0, 104, 0, 0, 10, '', 0, ''),
(16713, 16713, 'STEA2_MAMA_BIAR', 'Edelweiss', 'Waktu itu kamu nggak nanya. *(Aku tidak tahu apakah itu terima kasih atau bukan. Dia juga tidak menjelaskan.)*', 'Assets/Character/Edelweiss/Edelweiss.png', 16714, 0, 104, 0, 0, 10, '', 0, ''),
(16714, 16714, 'STEA2_CH1', '', '', '', 0, 1, 104, 0, 0, 10, '', 0, ''),
(16715, 16715, 'STEA2_1A_RESP', 'Edelweiss', 'Nggak usah. *(Satu kata. Tidak ada 不用不用. Tidak ada alasan sopan, tidak ada senyum yang datang lebih dulu dari jawabannya. Stabilonya tidak berhenti.)*', 'Assets/Character/Edelweiss/Edelweiss.png', 16716, 0, 104, 0, 0, 10, '', 0, ''),
(16716, 16716, 'STEA2_1A_RENGSEL', '', '', '', 16718, 0, 0, 0, 0, 10, 'FLAG:ea1_konkret || FLAG:ea1_ulang', 16717, ''),
(16718, 16718, 'STEA2_1A_ENGSEL', '', 'Yang di ruang santai punya engsel. Yang ini tidak.', '', 16717, 0, 0, 0, 0, 10, '', 0, ''),
(16717, 16717, 'STEA2_CH1B', '', '', '', 0, 1, 104, 0, 0, 10, '', 0, ''),

-- ==================== ADEGAN 2B — SATU ANAK TANGGA DI BAWAH (16720-16737) ====================
(16720, 16720, 'STEA2_2B_RBERH', '', '', '', 16721, 0, 0, 0, 0, 10, 'FLAG:ea2_berhenti', 16722, ''),
(16721, 16721, 'STEA2_2B_BERH', '', 'Dia melirikku sekali, seperti memeriksa apakah tawaran kedua akan datang. Tidak datang.', 'Assets/Character/Edelweiss/Edelweiss.png', 16722, 0, 104, 0, 0, 10, '', 0, ''),
(16722, 16722, 'STEA2_2B_01', 'Edelweiss', 'Aku naik ke anak tangga keenam dan duduk. "Dev. Nggak usah." — "Aku nggak nawarin apa-apa. Aku cuma duduk." Dia menoleh, lalu kembali ke catatannya. Bahunya turun dua senti.', 'Assets/Character/Edelweiss/Edelweiss.png', 16723, 0, 104, 0, 0, 10, '', 0, ''),
(16723, 16723, 'STEA2_2B_RLP', '', '', '', 16724, 0, 0, 0, 0, 10, 'LP >= @lp_tier1', 16725, ''),
(16724, 16724, 'STEA2_2B_LPY', '', '陪. Menemani. Bukan 帮, membantu. Dua kata yang sudah kukenal, dan baru sekarang kutahu bedanya. Aku tidak mengatakannya.', '', 16725, 0, 0, 0, 0, 10, '', 0, ''),
(16725, 16725, 'STEA2_2B_RLB20', '', '', '', 16726, 0, 0, 0, 0, 10, 'FLAG:lb20_belajar', 16727, ''),
(16726, 16726, 'STEA2_2B_LB20', 'Edelweiss', 'Kayak di perpus waktu libur. Kamu juga nggak nanya waktu itu.', 'Assets/Character/Edelweiss/Edelweiss.png', 16727, 0, 104, 0, 0, 10, '', 0, ''),
(16727, 16727, 'STEA2_2B_RWIN', '', '', '', 16728, 0, 0, 0, 0, 10, 'DAY >= 25', 16729, ''),
(16728, 16728, 'STEA2_2B_WIN_M', 'Edelweiss', 'Lampu sensor padam setelah beberapa menit. Yang tersisa hanya lampu jalan dari jendela berkawat. Tangannya mengaduk tote bag, lalu berhenti di kotak permen yang kosong. "Permenku abis."', 'Assets/Character/Edelweiss/Edelweiss.png', 16730, 0, 104, 0, 0, 10, '', 0, ''),
(16729, 16729, 'STEA2_2B_WIN_S', 'Edelweiss', 'Lampu sensor padam setelah beberapa menit. Yang tersisa hanya cahaya dari jendela berkawat, abu-abu dan tipis. Tangannya mengaduk tote bag, lalu berhenti di kotak permen yang kosong. "Permenku abis."', 'Assets/Character/Edelweiss/Edelweiss.png', 16730, 0, 104, 0, 0, 10, '', 0, ''),
(16730, 16730, 'STEA2_2B_RTUKAR', '', '', '', 16731, 0, 0, 0, 0, 10, 'FLAG:ea1_tukar', 16732, ''),
(16731, 16731, 'STEA2_2B_TUKAR', 'Edelweiss', 'Aku mengulurkan gelas kertas air panas. Dia menerimanya dengan dua tangan. "Aku nggak punya yang buat bales." — "Nggak usah dibales." — "Itu kalimatku." — "Kalau dibales, selesai. Kata kamu."', 'Assets/Character/Edelweiss/Edelweiss.png', 16732, 0, 104, 0, 0, 10, '', 0, ''),
(16732, 16732, 'STEA2_2B_02', 'Edelweiss', 'Aku bilang Indo kejauhan waktu libur. Itu bener. Cuma bukan itu alasannya. Dua tahun, Dev. Tiap mau beli tiket, selalu ada yang lebih penting. Anak baru dateng. UTS. Visa orang. Selalu ada.', 'Assets/Character/Edelweiss/Edelweiss.png', 16733, 0, 104, 0, 0, 10, '', 0, ''),
(16733, 16733, 'STEA2_2B_03', 'Edelweiss', 'Empat belas pesan yang waktu itu semuanya nanya kapan pulang. Dua tahun Mama nanya terus. Kali ini aku nggak jawab. Terus Mama berhenti nanya. Tiap tahun aku ngajarin anak baru bedanya yang beneran sama yang sopan. Aku nggak bisa baca yang ini.', 'Assets/Character/Edelweiss/Edelweiss.png', 16734, 0, 104, 0, 0, 10, '', 0, ''),
(16734, 16734, 'STEA2_CH2', '', '', '', 0, 1, 104, 0, 0, 10, '', 0, ''),
(16735, 16735, 'STEA2_2A_JUJUR', 'Edelweiss', 'Dia tertawa pendek tanpa suara. "Jujur banget. Semua orang bakal bilang ''pasti beneran kok''. Kamu nggak."', 'Assets/Character/Edelweiss/Edelweiss.png', 16770, 0, 104, 0, 0, 10, '', 0, ''),
(16736, 16736, 'STEA2_2B_YAKIN', 'Edelweiss', '…Iya. Mungkin. *(Stabilonya klik. Kalimatku masuk ke tumpukan yang sama dengan empat belas pesan itu.)*', 'Assets/Character/Edelweiss/Edelweiss.png', 16770, 0, 104, 0, 0, 10, '', 0, ''),
(16737, 16737, 'STEA2_2C_TANYA', 'Edelweiss', '…''Pulang, Nak.'' Itu aja. Terus aku tetep nggak bakal pulang. Gila ya.', 'Assets/Character/Edelweiss/Edelweiss.png', 16770, 0, 104, 0, 0, 10, '', 0, ''),

-- ==================== ADEGAN 2C — ANAK TANGGA KESEMBILAN (16750-16753) ====================
(16750, 16750, 'STEA2_2C_01', 'Devano', '"Oke." Dia mengangguk ke catatannya. Aku naik. Di anak tangga kesembilan aku berhenti. Dia tidak memanggil. Aku tidak berbalik.', '', 16751, 0, 0, 0, 0, 10, '', 0, ''),
(16751, 16751, 'STEA2_2C_RMUND', '', '', '', 16752, 0, 0, 0, 0, 10, 'FLAG:ea1_mundur', 16753, ''),
(16752, 16752, 'STEA2_2C_MUND', '', 'Di ruang santai, mundur pada yang pertama ternyata keliru. Aku tidak tahu apakah sekarang benar.', '', 16753, 0, 0, 0, 0, 10, '', 0, ''),
(16753, 16753, 'STEA2_2C_02', '', 'Lampu sensor padam di belakangku, dan aku tidak tahu apakah itu karena dia sudah pergi atau karena dia tidak bergerak.', '', 16770, 0, 0, 0, 0, 10, '', 0, ''),

-- ==================== ADEGAN 2A — DUA (16760-16761) ====================
(16760, 16760, 'STEA2_2A_01', 'Edelweiss', 'Stabilonya berhenti. Tutupnya dipasang: *klik.* "Dev. Aku bilang nggak usah." Wajahnya tidak marah. Wajahnya tidak ada apa-apanya, dan itu lebih buruk.', 'Assets/Character/Edelweiss/Edelweiss.png', 16761, 0, 104, 0, 0, 10, '', 0, ''),
(16761, 16761, 'STEA2_2A_02', 'Edelweiss', 'Layar ponsel itu dibalik menghadap bawah. Baru sekarang. "Aku mau ke atas. Belajar." Di lantai dua dia menutup pintu dengan tangan, pelan-pelan, sampai bunyi klik terakhir. Tidak ada yang dibanting.', 'Assets/Character/Edelweiss/Edelweiss.png', 16770, 0, 104, 0, 0, 10, '', 0, ''),

-- ==================== GABUNG — ADEGAN 3: SORE (16770-16779) ====================
(16770, 16770, 'STEA2_3_RDUDUK', '', '', '', 16771, 0, 0, 0, 0, 10, 'FLAG:ea2_duduk', 16776, ''),
(16771, 16771, 'STEA2_3_D1', 'Edelweiss', 'Dari lantai bawah, pintu kaca lobi dibanting. Edelweiss melonjak dan catatannya jatuh dua anak tangga. "Aduh— Senior kok kagetan." Aku memungut catatannya. Dia tidak bilang nggak usah.', 'Assets/Character/Edelweiss/Edelweiss.png', 16772, 0, 104, 0, 0, 10, '', 0, ''),
(16772, 16772, 'STEA2_3_D2', 'Edelweiss', 'Makasih. Udah ah. Grup pasti udah ribut. Yang soal tangga, nggak usah bilang siapa-siapa ya. Kan aku senior. *(Dia naik. Lampu sensor menyala di atas kepalanya.)*', 'Assets/Character/Edelweiss/Edelweiss.png', 16773, 0, 104, 0, 0, 10, '', 0, ''),
(16773, 16773, 'STEA2_3_RTUK', '', '', '', 16774, 0, 0, 0, 0, 10, 'FLAG:ea1_tukar', 16775, ''),
(16774, 16774, 'STEA2_3_TUK_Y', '', 'Gelas kertas itu ikut naik bersamanya. Tidak dikembalikan. Belum impas.', '', 0, 0, 0, 0, 0, 10, '', 0, ''),
(16775, 16775, 'STEA2_3_TUK_N', '', 'Aku duduk di anak tangga keenam sampai lampu itu padam lagi.', '', 0, 0, 0, 0, 0, 10, '', 0, ''),
(16776, 16776, 'STEA2_3_ALT', 'Edelweiss (Tongxin)', 'Kamar, pukul 17.05. Di grup: "Maaf baru bales!! Isi ulang kartu bus di mesin dekat gerbang timur, bawa KTP 🐱👍" — Tiga detik setelah pesan Rizky yang terakhir. Seolah dua jam sepuluh menit itu tidak pernah ada.', 'Assets/Character/Edelweiss/Edelweiss.png', 16777, 0, 104, 0, 0, 10, '', 0, ''),
(16777, 16777, 'STEA2_3_RDESAK', '', '', '', 16778, 0, 0, 0, 0, 10, 'FLAG:ea2_desak', 16779, ''),
(16778, 16778, 'STEA2_3_DESAK', '', 'Aku tidak mengirim apa-apa. Aku sudah tahu bunyi pintu lantai dua yang ditutup pelan.', '', 0, 0, 0, 0, 0, 10, '', 0, ''),
(16779, 16779, 'STEA2_3_PERGI', '', 'Aku masih memikirkan anak tangga kesembilan, dan apakah seharusnya aku berbalik.', '', 0, 0, 0, 0, 0, 10, '', 0, ''),

-- ==================== FALLBACK — fb_ST-EA2 (16790) ====================
(16790, 16790, 'STEA2_FB', '', 'Aku melihatnya dari ujung lorong lantai dua: bibi penjaga asrama duduk dua anak tangga di bawah Edelweiss, sapunya bersandar di dinding. Tidak ada percakapan yang bisa kudengar. Bibi itu mengupas apel dengan pisau lipat, lalu menyodorkan potongan pertama tanpa menoleh. Edelweiss menerimanya dengan dua tangan, tanpa menolak sekali pun. Lampu sensor padam tanpa ada yang menyalakannya lagi. Aku tidak naik, dan tidak turun.', 'Assets/Character/Edelweiss/Edelweiss.png', 0, 0, 104, 0, 0, 10, '', 0, 'Textures/Backgrounds/bg_dorm_lobby');

INSERT INTO tbl_dialogue_options (
    option_id, dialogue_id, node_id, option_text, next_dialogue_id, next_node_id,
    target_npc_id, delta_guanxi, delta_etiq, delta_lang, delta_mh, set_flag_key, set_flag_name, set_flag_value, set_flag_val,
    response_code, condition_expr, action_code
) VALUES
-- Pilihan 1 — Di Anak Tangga (node 16714)
(16701, 16714, 16714, '[Tawarkan sesuatu yang spesifik] "Aku ke minimarket sebentar. Kamu mau titip apa?"', 16715, 16715, NULL, 0, 0, 0, 0, '', '', 1, 1, '', '', ''),
(16702, 16714, 16714, '[Duduk satu anak tangga di bawahnya, tanpa menawarkan apa pun]', 16720, 16720, 104, 1, 1, 0, 0, 'ea2_duduk', 'ea2_duduk', 1, 1, '', '', ''),
(16703, 16714, 16714, '[Bilang "Oke" dan naik lagi]', 16750, 16750, 104, 1, 0, 0, 0, 'ea2_pergi', 'ea2_pergi', 1, 1, '', '', ''),

-- Pilihan 1b — Setelah "Nggak Usah" (node 16717)
(16711, 16717, 16717, '[Tawar lagi] "Beneran, lima menit aja. Kamu belum makan dari tadi, kan."', 16760, 16760, 104, -2, 0, 0, 0, 'ea2_desak', 'ea2_desak', 1, 1, '', '', ''),
(16712, 16717, 16717, '[Berhenti menawar. Duduk satu anak tangga di bawahnya]', 16720, 16720, 104, 1, 1, 0, 0, 'ea2_berhenti', 'ea2_berhenti', 1, 1, '', '', 'SET_FLAG:ea2_duduk=1'),
(16713, 16717, 16717, '["Oke."]', 16750, 16750, 104, 1, 0, 0, 0, 'ea2_pergi', 'ea2_pergi', 1, 1, '', '', ''),

-- Pilihan 2 — Yang Tidak Bisa Dibaca (node 16734)
(16721, 16734, 16734, '[Jujur] "Aku juga nggak bisa baca. Aku bahkan belum bisa baca kamu."', 16735, 16735, 104, 3, 0, 0, 0, 'ea2_jujur', 'ea2_jujur', 1, 1, '', '', ''),
(16722, 16734, 16734, '[Meyakinkan] "Mama kamu pasti pengen kamu pulang. Beneran."', 16736, 16736, 104, 0, 0, 0, 0, 'ea2_yakinkan', 'ea2_yakinkan', 1, 1, '', '', ''),
(16723, 16734, 16734, '[Bertanya] "Kamu maunya Mama bilang apa?"', 16737, 16737, 104, 4, 0, 0, 0, 'ea2_tanya_maunya', 'ea2_tanya_maunya', 1, 1, '', '', '');

-- ==================== REGISTRASI EVENT 1511 (ST-EA2) & 1516 (fb_ST-EA2) ====================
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
(1511, 'ST-EA2: Kabar dari Rumah', 104, 24, 28, 'Any', 'Any',
 0, 0, 0, 100, 0, 100, 0, 0, 0, 0, 0, NULL, NULL, 1, 60, 16700, 0, 0,
 0, 0,
 'BLOCK_START', '', 'ONCE', 0, NULL, NULL, 'Burnout', 0,
 '((DAY == 24 && BLOCK:Siang) || (DAY >= 25 && DAY <= 28 && BLOCK:Malam)) && FLAG:ea1_done && GX:104 >= @ea2_min_gx && RUMOR < 2 && LN:104 < 40 && MH >= @withdrawn_mh_below && PRESENT:104',
 '',
 'SET_FLAG:ea2_done=1; CONSUME_SLOT_ON_COMPLETE',
 1),

(1516, 'fb_ST-EA2: Kabar dari Rumah (Terlewat)', 104, 28, 29, 'Any', 'Any',
 0, 0, 0, 100, 0, 100, 0, 0, 0, 0, 0, NULL, NULL, 1, 55, 16790, 0, 0,
 0, 0,
 'BLOCK_START', '', 'ONCE', 0, NULL, NULL, NULL, 0,
 'FLAG:ea1_done && !FLAG:ea2_done && !DONE:1511 && ((DAY == 28 && BLOCK:Malam) || DAY == 29)',
 '',
 'SET_FLAG:ea2_missed=1',
 1);
