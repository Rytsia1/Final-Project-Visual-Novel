-- ============================================================================
-- Seed Event EV-02: MINGGU CULTURE SHOCK (1120-1127)
-- Naskah verbatim dari Assets/AgentDocs/EV-02 Minggu Culture Shock — Tokimemo TA.md
-- Rentang ID: node 14500-14999, option 14500-14999, event_id 1120-1127
-- Idempoten: aman dijalankan berulang kali.
-- ============================================================================

DELETE FROM tbl_dialogue_options WHERE option_id BETWEEN 14500 AND 14999 OR node_id BETWEEN 14500 AND 14999;
DELETE FROM tbl_dialogue_nodes WHERE node_id BETWEEN 14500 AND 14999;

INSERT INTO tbl_dialogue_nodes (
    node_id, dialogue_id, dialogue_code, speaker_name, dialogue_text, character_sprite_path,
    next_dialogue_id, has_options, npc_id, req_language, req_etiquette, priority,
    condition_expr, alt_next_node_id, bg_texture
) VALUES
-- ==================== EV-02a PEMBUKA (Event 1120, Hari 1 Pagi) ====================
(14500, 14500, 'EV02A_01', '', 'Alarm bunyi jam enam. Aku sempat lupa ada di mana. Langit-langit asrama, ranjang susun, bau deterjen yang bukan punya rumah.', '', 14501, 0, 0, 0, 0, 10, '', 0, ''),
(14501, 14501, 'EV02A_02', '', 'Kemarin rasanya seperti mimpi yang terlalu panjang. Hari ini baru benar-benar mulai.', '', 14502, 0, 0, 0, 0, 10, '', 0, ''),
(14502, 14502, 'EV02A_03', '', 'Semua hal kecil akan butuh tenaga lebih. Membaca papan nama, memesan makanan, menebak orang sedang marah atau cuma bicara cepat.', '', 0, 0, 0, 0, 0, 10, '', 0, ''),

-- ==================== EV-02b TOILET (Event 1121, Hari 1 Siang) ====================
(14510, 14510, 'EV02B_01', '', 'Toilet gedung kuliah lantai dua. Aku buka pintu, berhenti, lalu menutupnya lagi pelan-pelan.', '', 14511, 0, 0, 0, 0, 10, '', 0, ''),
(14511, 14511, 'EV02B_02', '', 'Jongkok. Tidak ada gayung. Tidak ada tisu di mana pun. Di pintu ada tulisan yang tidak bisa kubaca, tapi gambarnya jelas: bawa tisu sendiri.', '', 14512, 0, 0, 0, 0, 10, '', 0, ''),
(14512, 14512, 'EV02B_03', '', 'Catatan untuk diri sendiri: tisu masuk tas, setiap hari, selamanya.', '', 0, 0, 0, 0, 0, 10, '', 0, ''),

-- ==================== EV-02c GRUP KELAS (Event 1122, Hari 2 Malam) ====================
(14520, 14520, 'EV02C_01', '', 'Ponsel bergetar terus sejak sore. Grup kelas: 87 pesan baru. Semuanya hanzi, stiker, dan satu file PDF.', '', 14521, 0, 0, 0, 0, 10, '', 0, ''),
(14521, 14521, 'EV02C_R1', '', '', '', 14522, 0, 0, 0, 0, 10, 'LP >= @gate_hanzi_read', 14523, ''),
(14522, 14522, 'EV02C_02_TR', 'Li Haoran (grup)', '@全体成员 周四交实验报告，格式看文件。
<size=80%><i>Untuk semua anggota: laporan praktikum dikumpulkan hari Kamis, format lihat file.</i></size>', '', 14524, 0, 102, 0, 0, 10, '', 0, ''),
(14523, 14523, 'EV02C_02_HZ', 'Li Haoran (grup)', '@全体成员 周四交实验报告，格式看文件。', '', 14524, 0, 102, 0, 0, 10, '', 0, ''),
(14524, 14524, 'EV02C_CH', '', '', '', 0, 1, 0, 0, 0, 10, '', 0, ''),
(14525, 14525, 'EV02C_EDEL', 'Edelweiss (WeChat)', 'Laporan praktikum dikumpulkan hari Kamis, formatnya lihat file PDF di grup ya!', 'Assets/Character/Edelweiss/Edelweiss.png', 14527, 0, 104, 0, 0, 10, '', 0, ''),
(14526, 14526, 'EV02C_WECHAT', '', 'Terjemahan WeChat: "Untuk semua anggota: laporan praktikum dikumpulkan hari Kamis, format lihat file."', '', 14527, 0, 0, 0, 0, 10, '', 0, ''),
(14527, 14527, 'EV02C_KNOWN', '', 'Kamis. Dua hari lagi. Aku bahkan belum tahu laboratoriumnya di gedung mana.', '', 0, 0, 0, 0, 0, 10, '', 0, ''),

-- ==================== EV-02d KASIR QR (Event 1123, AFTER_ACTIVITY SO-01,UR-02 H3-H7 Siang) ====================
(14540, 14540, 'EV02D_01', '', 'Nampan sudah penuh. Aku sodorkan uang kertas yang kutukar di bandara. Kasir menatap uangnya seperti benda bersejarah.', '', 14541, 0, 0, 0, 0, 10, '', 0, ''),
(14541, 14541, 'EV02D_02', 'Kasir', '扫码。
<size=80%><i>Scan kodenya.</i></size>', '', 14542, 0, 0, 0, 0, 10, '', 0, ''),
(14542, 14542, 'EV02D_03', '', 'Dia mengetuk papan QR di meja. Di belakangku antrean mulai panjang.', '', 14543, 0, 0, 0, 0, 10, '', 0, ''),
(14543, 14543, 'EV02D_R1', '', '', '', 14545, 0, 0, 0, 0, 10, 'AL >= 1', 14544, ''),
(14544, 14544, 'EV02D_R2', '', '', '', 14546, 0, 0, 0, 0, 10, 'FLAG:ev02d_bersama_edelweiss', 14547, ''),
(14545, 14545, 'EV02D_OK', '', 'Aku scan, bunyi "ding", selesai. Rasanya seperti lulus ujian kecil.', '', 0, 1, 0, 0, 0, 10, '', 0, ''),
(14546, 14546, 'EV02D_EDEL', 'Edelweiss', 'Ganti nanti ya. Dan pasang Alipay malam ini, serius.', 'Assets/Character/Edelweiss/Edelweiss.png', 0, 1, 104, 0, 0, 10, '', 0, ''),
(14547, 14547, 'EV02D_ALONE', '', 'Kasir akhirnya menerima tunai dengan wajah kesal setelah lama mencari kembalian.', '', 0, 1, 0, 0, 0, 10, '', 0, ''),

-- ==================== EV-02g AJAKAN EDELWEISS (Event 1126, Hari 5 END_OF_DAY chain 1125) ====================
(14560, 14560, 'EV02G_R1', '', '', '', 14562, 0, 0, 0, 0, 10, 'FLAG:d4_ditunda || !DONE:104', 14561, ''),
(14561, 14561, 'EV02G_D4OK', 'Edelweiss (WeChat)', 'Jadi besok ya! Kota lama, spot foto yang kubilang kemarin. Jalan kaki, makan, foto-foto. Jam sembilan di gerbang.', 'Assets/Character/Edelweiss/Edelweiss.png', 14563, 0, 104, 0, 0, 10, '', 0, ''),
(14562, 14562, 'EV02G_D4SKIP', 'Edelweiss (WeChat)', 'Besok ada yang mau ke kota lama. Mau ikut? Jalan kaki, makan, foto-foto. Biar kamu tahu kota ini bukan cuma kampus.', 'Assets/Character/Edelweiss/Edelweiss.png', 14563, 0, 104, 0, 0, 10, '', 0, ''),
(14563, 14563, 'EV02G_CH', '', '', 'Assets/Character/Edelweiss/Edelweiss.png', 0, 1, 104, 0, 0, 10, '', 0, ''),

-- ==================== EV-02e CHAT KE LAOSHI (Event 1124, Hari 3 Malam) ====================
(14570, 14570, 'EV02E_R1', '', '', '', 14572, 0, 0, 0, 0, 10, 'FLAG:missed_lab_report', 14571, ''),
(14571, 14571, 'EV02E_01A', '', 'Laporan praktikum hampir selesai, tapi aku tidak tahu harus dikumpulkan ke mana. Satu-satunya yang bisa kutanya cuma Xiang Bai.', '', 14573, 0, 0, 0, 0, 10, '', 0, ''),
(14572, 14572, 'EV02E_01B', '', 'Tadi siang Haoran menyebut laporan praktikum yang dikumpulkan besok. Aku baru tahu sekarang, dan aku bahkan tidak tahu harus dikumpulkan ke mana.', '', 14573, 0, 0, 0, 0, 10, '', 0, ''),
(14573, 14573, 'EV02E_CH', '', '', '', 0, 1, 101, 0, 0, 10, '', 0, ''),
(14575, 14575, 'EV02E_PASS', 'Xiang Bai (WeChat)', '交到学习通上就可以。你的消息写得很有礼貌。
<size=80%><i>Kumpulkan di platform pembelajaran saja. Pesanmu sopan sekali.</i></size>', 'Assets/Character/Xiang Bai/Xiang Bai.png', 0, 0, 101, 0, 0, 10, '', 0, ''),
(14576, 14576, 'EV02E_FAIL', 'Xiang Bai (WeChat)', '学习通。以后太晚了可以明天再问。
<size=80%><i>Di platform. Lain kali kalau sudah terlalu malam, tanya besok saja.</i></size>', 'Assets/Character/Xiang Bai/Xiang Bai.png', 14577, 0, 101, 0, 0, 10, '', 0, ''),
(14577, 14577, 'EV02E_FAIL2', '', 'Satu kalimat. Tidak marah, tapi aku tahu aku salah.', '', 0, 0, 0, 0, 0, 10, '', 0, ''),

-- ==================== EV-02f RINDU RUMAH (Event 1125, Hari 5 END_OF_DAY) ====================
(14590, 14590, 'EV02F_01', '', 'Jumat malam. Grup keluarga ramai foto makan malam di rumah. Ada sambal di pinggir piring.', '', 14591, 0, 0, 0, 0, 10, '', 0, ''),
(14591, 14591, 'EV02F_02', '', 'Di koper masih ada lima bungkus camilan dari Indonesia.', '', 14592, 0, 0, 0, 0, 10, '', 0, ''),
(14592, 14592, 'EV02F_CH', '', '', '', 0, 1, 0, 0, 0, 10, '', 0, ''),

-- ==================== EV-02h PENUTUP (Event 1127, Hari 7 END_OF_DAY) ====================
(14610, 14610, 'EV02H_R1', '', '', '', 14611, 0, 0, 0, 0, 10, 'MH >= @brainfog_mh_below', 14613, ''),
(14611, 14611, 'EV02H_OK1', '', 'Seminggu. Aku sudah tahu kantin mana yang ada menu halal, sudah tahu tisu harus dibawa sendiri, sudah tahu jangan chat dosen jam sepuluh malam.', '', 14612, 0, 0, 0, 0, 10, '', 0, ''),
(14612, 14612, 'EV02H_OK2', '', 'Masih banyak yang belum kumengerti. Tapi besok rasanya tidak akan seberat hari pertama.', '', 14615, 0, 0, 0, 0, 10, '', 0, ''),
(14613, 14613, 'EV02H_LOW1', '', 'Seminggu, dan rasanya seperti sebulan. Kepalaku penuh, badanku capek dengan cara yang tidur pun tidak bisa betulkan.', '', 14614, 0, 0, 0, 0, 10, '', 0, ''),
(14614, 14614, 'EV02H_LOW2', '', 'Kata orang, minggu pertama memang yang paling berat. Aku harap mereka benar.', '', 14615, 0, 0, 0, 0, 10, '', 0, ''),
(14615, 14615, 'EV02H_R2', '', '', '', 14616, 0, 0, 0, 0, 10, '!FLAG:ur01_admin_done', 0, ''),
(14616, 14616, 'EV02H_WARN', '', 'Dan izin tinggalku masih belum diurus.', '', 0, 0, 0, 0, 0, 10, '', 0, '');

INSERT INTO tbl_dialogue_options (
    option_id, dialogue_id, node_id, option_text, next_dialogue_id, next_node_id,
    target_npc_id, stat_gain_guanxi_npc_id, delta_guanxi, effect_guanxi, stat_gain_guanxi_amount,
    delta_etiq, effect_etiquette, stat_gain_etiquette,
    delta_lang, effect_language, stat_gain_language,
    delta_mh, effect_mental,
    set_flag_key, set_flag_name, set_flag_value, set_flag_val,
    response_code, condition_expr, action_code
) VALUES
-- EV-02c Pilihan Grup Kelas (node 14524)
(14521, 14524, 14524, 'Tanya Edelweiss lewat chat pribadi', 14525, 14525, 104, 104, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 'ev02c_tanya_edelweiss', 'ev02c_tanya_edelweiss', 1, 1, '', '', 'APPLY_ACTIVITY:SO-02:npc=104'),
(14522, 14524, 14524, 'Pakai fitur terjemahan WeChat', 14526, 14526, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, '', '', 1, 1, '', 'AL >= 1', ''),
(14523, 14524, 14524, 'Biarkan, baca besok saja', 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 'missed_lab_report', 'missed_lab_report', 1, 1, '', '', ''),

-- EV-02d Konfirmasi cabang otomatis (nodes 14545, 14546, 14547)
(14541, 14545, 14545, 'Lanjutkan', 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 3, 3, '', '', 1, 1, '', '', ''),
(14542, 14546, 14546, 'Lanjutkan', 0, 0, 104, 104, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 'ev02d_traktir_aktif', 'ev02d_traktir_aktif', 1, 1, '', '', 'CREATE_PROMISE:104'),
(14543, 14547, 14547, 'Lanjutkan', 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, -5, -5, '', '', 1, 1, '', '', ''),

-- EV-02e Buka WeChat Composer (node 14573)
(14571, 14573, 14573, 'Susun pesan WeChat ke Dosen Xiang Bai', 14575, 14575, 101, 101, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, '', '', 1, 1, '', '', 'OPEN_WECHAT_COMPOSER:101:14575:14576'),

-- EV-02f Pilihan Rindu Rumah (node 14592)
(14591, 14592, 14592, 'Buka satu sekarang', 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 5, 5, '', '', 1, 1, '', '', 'ADD_SNACK:-1'),
(14592, 14592, 14592, 'Simpan untuk dibagi', 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, '', '', 1, 1, '', '', ''),
(14593, 14592, 14592, 'Video call keluarga', 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, '', '', 1, 1, '', 'STATUS:Homesick', 'APPLY_ACTIVITY:PU-04'),

-- EV-02g Pilihan Ajakan Edelweiss (node 14563, mekanik Q11)
(14601, 14563, 14563, 'Ikut!', 0, 0, 104, 104, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 'd6_outing_accepted', 'd6_outing_accepted', 1, 1, '', '', ''),
(14602, 14563, 14563, 'Besok aku mau beres-beres kamar dulu, minggu depan aku ikut ya.', 0, 0, 104, 104, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, '', '', 1, 1, 'DECLINE_SOFT_PROMISE', '', ''),
(14603, 14563, 14563, 'Nggak dulu, capek.', 0, 0, 104, 104, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, '', '', 1, 1, 'DECLINE_BLUNT', '', ''),
(14604, 14563, 14563, 'Tidak dibalas', 0, 0, 104, 104, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, '', '', 1, 1, 'DECLINE_SILENT', '', '');

-- ==================== REGISTRASI EVENT 1120-1127 DI tbl_events ====================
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
(1120, 'EV-02a Pembuka Culture Shock', NULL, 1, 1, 'Pagi', 'Any',
 0, 0, 0, 100, 0, 100, 0, 0,
 0, 0, 0, NULL,
 NULL, 1, 96, 14500, 0, 0,
 'EV02A_PEMBUKA', 1, 1, 'Morning', 1,
 0, 0, NULL, 1,
 14500, 0, 0,
 'BLOCK_START', '', 'ONCE', 0, NULL,
 NULL, '', 0, '',
 'HUD_STATUS:ADAPT:on', '', 1),

(1121, 'EV-02b Toilet Kampus', NULL, 1, 1, 'Siang', 'Any',
 0, 0, 0, 100, 0, 100, 0, 0,
 0, 0, 0, NULL,
 NULL, 1, 62, 14510, 0, 0,
 'EV02B_TOILET', 1, 1, 'Afternoon', 1,
 0, 0, NULL, 1,
 14510, 0, 0,
 'BLOCK_START', '', 'ONCE', 0, NULL,
 NULL, '', 0, '',
 '', 'SET_FLAG:seen_toilet=1', 1),

(1122, 'EV-02c Grup Kelas', NULL, 2, 2, 'Malam', 'Any',
 0, 0, 0, 100, 0, 100, 0, 0,
 0, 0, 0, NULL,
 NULL, 1, 64, 14520, 0, 0,
 'EV02C_GRUP_KELAS', 2, 2, 'Evening', 1,
 0, 0, NULL, 1,
 14520, 0, 0,
 'BLOCK_START', '', 'ONCE', 0, NULL,
 NULL, '', 0, '',
 '', '', 1),

(1123, 'EV-02d Kasir QR', NULL, 3, 7, 'Siang', 'Any',
 0, 0, 0, 100, 0, 100, 0, 0,
 0, 0, 0, NULL,
 NULL, 1, 66, 14540, 0, 0,
 'EV02D_KASIR_QR', 3, 7, 'Afternoon', 1,
 0, 0, NULL, 1,
 14540, 0, 0,
 'AFTER_ACTIVITY', 'SO-01,UR-02', 'ONCE', 0, NULL,
 NULL, '', 0, '',
 '', '', 1),

(1124, 'EV-02e Chat ke Laoshi', 101, 3, 3, 'Malam', 'Any',
 0, 0, 0, 100, 0, 100, 0, 0,
 0, 0, 0, NULL,
 NULL, 1, 64, 14570, 0, 0,
 'EV02E_CHAT_LAOSHI', 3, 3, 'Evening', 1,
 0, 0, NULL, 1,
 14570, 0, 0,
 'BLOCK_START', '', 'ONCE', 0, NULL,
 NULL, '', 0, '',
 '', '', 1),

(1125, 'EV-02f Rindu Rumah', NULL, 5, 5, 'Any', 'Any',
 0, 0, 0, 100, 0, 100, 0, 0,
 0, 0, 0, NULL,
 NULL, 1, 64, 14590, 0, 0,
 'EV02F_RINDU_RUMAH', 5, 5, 'Evening', 1,
 0, 0, NULL, 1,
 14590, 0, 0,
 'END_OF_DAY', '', 'ONCE', 0, NULL,
 NULL, '', 0, '',
 '', '', 1),

(1126, 'EV-02g Ajakan Edelweiss', 104, 5, 5, 'Any', 'Any',
 0, 0, 0, 100, 0, 100, 0, 0,
 0, 0, 0, NULL,
 NULL, 1, 63, 14560, 0, 0,
 'EV02G_AJAKAN_EDELWEISS', 5, 5, 'Evening', 1,
 0, 0, NULL, 1,
 14560, 0, 0,
 'END_OF_DAY', '', 'ONCE', 0, NULL,
 1125, '', 0, '',
 '', '', 1),

(1127, 'EV-02h Penutup Minggu Adaptasi', NULL, 7, 7, 'Any', 'Any',
 0, 0, 0, 100, 0, 100, 0, 0,
 0, 0, 0, NULL,
 NULL, 1, 64, 14610, 0, 0,
 'EV02H_PENUTUP', 7, 7, 'Evening', 0,
 0, 0, NULL, 1,
 14610, 0, 0,
 'END_OF_DAY', '', 'ONCE', 0, NULL,
 NULL, '', 0, '',
 '', 'HUD_STATUS:ADAPT:off', 1);

-- ==================== CERMIN tbl_game_events ====================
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
(1120, 'EV02A_PEMBUKA', 'EV-02a Pembuka Culture Shock', 96, 1, 1, 'Pagi', 0,
 0, 0, 0, 0, 100, 0, 100, 0, 0, 0, 0, -1, NULL, NULL,
 14500, 0, 0, 0, 0,
 'BLOCK_START', '', 'ONCE', 0, NULL, NULL, '', 0, '', 'HUD_STATUS:ADAPT:on', '', 1),

(1121, 'EV02B_TOILET', 'EV-02b Toilet Kampus', 62, 1, 1, 'Siang', 0,
 0, 0, 0, 0, 100, 0, 100, 0, 0, 0, 0, -1, NULL, 'seen_toilet',
 14510, 0, 0, 0, 0,
 'BLOCK_START', '', 'ONCE', 0, NULL, NULL, '', 0, '', '', 'SET_FLAG:seen_toilet=1', 1),

(1122, 'EV02C_GRUP_KELAS', 'EV-02c Grup Kelas', 64, 2, 2, 'Malam', 0,
 0, 0, 0, 0, 100, 0, 100, 0, 0, 0, 0, -1, NULL, NULL,
 14520, 0, 0, 0, 0,
 'BLOCK_START', '', 'ONCE', 0, NULL, NULL, '', 0, '', '', '', 1),

(1123, 'EV02D_KASIR_QR', 'EV-02d Kasir QR', 66, 3, 7, 'Siang', 0,
 0, 0, 0, 0, 100, 0, 100, 0, 0, 0, 0, -1, NULL, NULL,
 14540, 0, 0, 0, 0,
 'AFTER_ACTIVITY', 'SO-01,UR-02', 'ONCE', 0, NULL, NULL, '', 0, '', '', '', 1),

(1124, 'EV02E_CHAT_LAOSHI', 'EV-02e Chat ke Laoshi', 64, 3, 3, 'Malam', 0,
 101, 0, 0, 0, 100, 0, 100, 0, 0, 0, 0, -1, NULL, NULL,
 14570, 0, 0, 0, 0,
 'BLOCK_START', '', 'ONCE', 0, NULL, NULL, '', 0, '', '', '', 1),

(1125, 'EV02F_RINDU_RUMAH', 'EV-02f Rindu Rumah', 64, 5, 5, 'Any', 0,
 0, 0, 0, 0, 100, 0, 100, 0, 0, 0, 0, -1, NULL, NULL,
 14590, 0, 0, 0, 0,
 'END_OF_DAY', '', 'ONCE', 0, NULL, NULL, '', 0, '', '', '', 1),

(1126, 'EV02G_AJAKAN_EDELWEISS', 'EV-02g Ajakan Edelweiss', 63, 5, 5, 'Any', 0,
 104, 0, 0, 0, 100, 0, 100, 0, 0, 0, 0, -1, NULL, 'd6_outing_accepted',
 14560, 0, 0, 0, 0,
 'END_OF_DAY', '', 'ONCE', 0, NULL, 1125, '', 0, '', '', '', 1),

(1127, 'EV02H_PENUTUP', 'EV-02h Penutup Minggu Adaptasi', 64, 7, 7, 'Any', 0,
 0, 0, 0, 0, 100, 0, 100, 0, 0, 0, 0, -1, NULL, NULL,
 14610, 0, 0, 0, 0,
 'END_OF_DAY', '', 'ONCE', 0, NULL, NULL, '', 0, '', '', 'HUD_STATUS:ADAPT:off', 1);
