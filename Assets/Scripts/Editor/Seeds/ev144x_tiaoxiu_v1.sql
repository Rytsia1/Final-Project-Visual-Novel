-- ============================================================================
-- Seed Event 调休 (TIAOXIU): KULIAH DI HARI LIBUR (Event 1440 Hari 7 & 1441 Hari 27)
-- Naskah verbatim dari Assets/AgentDocs/Events/ev144x_tiaoxiu.md
-- Rentang ID: node 15650-15749, option 15650-15749, event_id 1440-1441
-- Idempoten: aman dijalankan berulang kali.
-- ============================================================================

DELETE FROM tbl_dialogue_options WHERE option_id BETWEEN 15650 AND 15749 OR node_id BETWEEN 15650 AND 15749;
DELETE FROM tbl_dialogue_nodes WHERE node_id BETWEEN 15650 AND 15749;

INSERT INTO tbl_dialogue_nodes (
    node_id, dialogue_id, dialogue_code, speaker_name, dialogue_text, character_sprite_path,
    next_dialogue_id, has_options, npc_id, req_language, req_etiquette, priority,
    condition_expr, alt_next_node_id, bg_texture
) VALUES
-- ==================== 1440 HARI 7: MINGGU YANG BUKAN MINGGU (15650-15699) ====================
(15650, 15650, 'EV1440_R1', '', '', '', 15651, 0, 0, 0, 0, 10, 'TAHU_INFO_GRUP', 15660, ''),

-- Cabang A: Tahu info grup
(15651, 15651, 'EV1440_A_R1', '', '', '', 15652, 0, 0, 0, 0, 10, 'GX:104 >= @companion_min_guanxi && !(LP >= @lp_tier1)', 15653, ''),
(15652, 15652, 'EV1440_A_ED', 'Edelweiss (WeChat)', 'Besok Minggu masuk ya!! 调休. Jangan bangun siang.', 'Assets/Character/Edelweiss/Edelweiss.png', 15654, 0, 104, 0, 0, 10, '', 0, ''),
(15653, 15653, 'EV1440_A_GRUP', '', 'Pengumuman di grup kelas dua hari lalu: 9月20日（周日）正常上课. Tanggal 20, hari Minggu, kuliah seperti biasa. Waktu pertama membacanya, kupikir aku salah menerjemahkan.', '', 15654, 0, 0, 0, 0, 10, '', 0, ''),
(15654, 15654, 'EV1440_A_END', '', 'Aku berangkat jam tujuh empat puluh. Jalan ke gedung kuliah sama ramainya dengan hari Senin. Toko-toko di luar gerbang buka seperti biasa. Hanya kalender di ponselku yang masih mewarnai hari ini dengan merah.', '', 0, 0, 0, 0, 0, 10, '', 0, ''),

-- Cabang B: Terlambat jam 09.40
(15660, 15660, 'EV1440_B_01', '', 'Aku bangun karena matahari, bukan alarm. Hari Minggu. Alarm memang tidak kupasang.', '', 15661, 0, 0, 0, 0, 10, '', 0, ''),
(15661, 15661, 'EV1440_B_02', '', 'Ponselku penuh notifikasi. Grup kelas: 34 pesan baru. Yang paling atas, dari nomor yang tidak kukenal, dikirim jam delapan lewat lima:', '', 15662, 0, 0, 0, 0, 10, '', 0, ''),
(15662, 15662, 'EV1440_B_03', 'Teman Sekelas (grup)', '老师点名了，没来的同学请说明情况。 *(Lǎoshī diǎnmíng le, méi lái de tóngxué qǐng shuōmíng qíngkuàng. — "Dosen sudah absen. Yang tidak datang, tolong beri penjelasan.")*', '', 15663, 0, 0, 0, 0, 10, '', 0, ''),
(15663, 15663, 'EV1440_B_04', '', 'Aku menggulir ke atas sampai menemukan pesan dua hari lalu. 9月20日（周日）正常上课. Aplikasi terjemahan menerjemahkannya dengan jelas: *20 September (Minggu) kuliah seperti biasa.*', '', 15664, 0, 0, 0, 0, 10, '', 0, ''),
(15664, 15664, 'EV1440_B_05', '', 'Jam di layar: 09.40. Kuliahnya mulai jam delapan.', '', 15666, 0, 0, 0, 0, 10, '', 0, ''),
(15666, 15666, 'EV1440_B_CH1', '', '', '', 0, 1, 101, 0, 0, 10, '', 0, ''),

(15667, 15667, 'EV1440_B_A1', '', 'Aku sampai di pintu kelas dengan napas terputus-putus, kaus yang kupakai tidur masih di balik jaket. Xiang Bai berhenti bicara. Dia melihat jam di dinding, lalu melihatku, lalu menunjuk kursi kosong di barisan paling belakang dengan dagunya. Dia melanjutkan kalimatnya dari kata yang tadi terputus.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 15672, 0, 101, 0, 0, 10, '', 0, ''),
(15668, 15668, 'EV1440_B_B1_OK', 'Xiang Bai (WeChat)', '调休。以后注意看群通知。 *(Tiáoxiū. Yǐhòu zhùyì kàn qún tōngzhī. — "Hari masuk pengganti. Lain kali perhatikan pengumuman di grup.")*', 'Assets/Character/Xiang Bai/Xiang Bai.png', 15670, 0, 101, 0, 0, 10, '', 0, ''),
(15669, 15669, 'EV1440_B_B1_FAIL', 'Xiang Bai (WeChat)', '知道了。 *(Zhīdào le. — "Baik.")*', 'Assets/Character/Xiang Bai/Xiang Bai.png', 15670, 0, 101, 0, 0, 10, '', 0, ''),
(15670, 15670, 'EV1440_B_B2', '', 'Aku mencari 调休 di aplikasi terjemahan. *Penyesuaian hari kerja dan libur.* Lalu artikel panjang soal libur Hari Nasional yang kubaca sampai habis.', '', 15672, 0, 0, 0, 0, 10, '', 0, ''),
(15671, 15671, 'EV1440_B_C1', '', 'Kuliahnya tinggal satu jam. Aku menaruh ponsel dan menatap langit-langit. Notifikasi grup masih masuk satu per satu.', '', 15672, 0, 0, 0, 0, 10, '', 0, ''),

-- Pilihan 2: Grup kelas (Siang)
(15672, 15672, 'EV1440_B_06', '', 'Siangnya, aku membuka grup kelas lagi. Pengumuman soal hari Minggu itu ada di sana sejak dua hari lalu, di antara stiker dan foto makanan.', '', 15673, 0, 0, 0, 0, 10, '', 0, ''),
(15673, 15673, 'EV1440_B_CH2', '', '', '', 0, 1, 0, 0, 0, 10, '', 0, ''),
(15674, 15674, 'EV1440_B_P2A', '', 'Aku menyematkan grup kelas di urutan paling atas dan mematikan mode senyap. Ponselku akan lebih berisik mulai sekarang.', '', 0, 0, 0, 0, 0, 10, '', 0, ''),
(15675, 15675, 'EV1440_B_P2B', '', 'Grupnya terlalu ramai. Kalau semua notifikasi dinyalakan, ponselku tidak akan berhenti bergetar.', '', 0, 0, 0, 0, 0, 10, '', 0, ''),

-- ==================== 1441 HARI 27: SABTU YANG BUKAN SABTU (15700-15749) ====================
(15700, 15700, 'EV1441_R1', '', '', '', 15701, 0, 0, 0, 0, 10, 'TAHU_INFO_GRUP || FLAG:tx7_izin || FLAG:lb18_baca', 15710, ''),

-- Cabang A: Tahu Hari 27
(15701, 15701, 'EV1441_A_R1', '', '', '', 15702, 0, 0, 0, 0, 10, 'FLAG:tx7_terlambat || FLAG:tx7_bolos || FLAG:tx7_izin', 15703, ''),
(15702, 15702, 'EV1441_A_LEARNED', '', 'Sabtu, tanggal 10. Kali ini alarmku sudah menyala sejak semalam. Pengumumannya sudah kubaca hari Rabu, lalu kubaca sekali lagi hari Jumat, untuk jaga-jaga.', '', 15704, 0, 0, 0, 0, 10, '', 0, ''),
(15703, 15703, 'EV1441_A_TAHU', '', 'Sabtu, tanggal 10. Hari masuk kedua. Yang ini tidak mengejutkan lagi.', '', 15704, 0, 0, 0, 0, 10, '', 0, ''),
(15704, 15704, 'EV1441_A_R2', '', '', '', 15705, 0, 0, 0, 0, 10, 'DONE:1130', 0, ''),
(15705, 15705, 'EV1441_A_HR1', '', 'Di tangga gedung kuliah, Haoran berjalan di depanku dengan gelas kopi di tangan dan mata setengah tertutup. Dia menoleh, mengangkat gelasnya sedikit.', 'Assets/Character/Li Haoran/Li Haoran.png', 15706, 0, 102, 0, 0, 10, '', 0, ''),
(15706, 15706, 'EV1441_A_HR2', 'Haoran', 'Saturday class. Welcome to 调休. Nobody likes it. Not even the teachers.', 'Assets/Character/Li Haoran/Li Haoran.png', 0, 0, 102, 0, 0, 10, '', 0, ''),

-- Cabang B: Terlambat lagi
(15710, 15710, 'EV1441_B_01', '', 'Aku bangun jam sembilan. Sabtu, minggu UTS, dan aku sudah merencanakan belajar seharian di perpustakaan.', '', 15711, 0, 0, 0, 0, 10, '', 0, ''),
(15711, 15711, 'EV1441_B_02', '', 'Grup kelas: 51 pesan baru.', '', 15712, 0, 0, 0, 0, 10, '', 0, ''),
(15712, 15712, 'EV1441_B_03', '', 'Butuh beberapa detik sampai aku sadar. Ini bukan pertama kalinya.', '', 15713, 0, 0, 0, 0, 10, '', 0, ''),
(15713, 15713, 'EV1441_B_CH', '', '', '', 0, 1, 101, 0, 0, 10, '', 0, ''),
(15714, 15714, 'EV1441_B_A1', '', 'Xiang Bai tidak berhenti bicara kali ini. Dia hanya melihat jam di dinding, lalu kembali ke papan tulis. Itu lebih buruk.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 0, 0, 101, 0, 0, 10, '', 0, ''),
(15715, 15715, 'EV1441_B_B1', 'Xiang Bai (WeChat)', '知道了。 *(Zhīdào le. — "Baik.")*', 'Assets/Character/Xiang Bai/Xiang Bai.png', 0, 0, 101, 0, 0, 10, '', 0, ''),
(15716, 15716, 'EV1441_B_C1', '', 'Kuliahnya tinggal satu jam. Aku menaruh ponsel dan menatap langit-langit. Notifikasi grup masih masuk satu per satu.', '', 0, 0, 0, 0, 0, 10, '', 0, '');

INSERT INTO tbl_dialogue_options (
    option_id, dialogue_id, node_id, option_text, next_dialogue_id, next_node_id,
    target_npc_id, stat_gain_guanxi_npc_id, delta_guanxi, effect_guanxi, stat_gain_guanxi_amount,
    delta_etiq, effect_etiquette, stat_gain_etiquette,
    delta_lang, effect_language, stat_gain_language,
    delta_mh, effect_mental,
    set_flag_key, set_flag_name, set_flag_value, set_flag_val,
    response_code, condition_expr, action_code
) VALUES
-- 1440 Cabang B P1 (node 15666)
(15661, 15666, 15666, '[Lari ke kelas]', 15667, 15667, 101, 101, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 'tx7_terlambat', 'tx7_terlambat', 1, 1, '', '', 'APPLY_ACTIVITY:AK-01:late=1; CONSUME_SLOT_ON_COMPLETE'),
(15662, 15666, 15666, '[Kirim pesan izin ke Xiang Bai]', 15668, 15668, 101, 101, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 'tx7_izin', 'tx7_izin', 1, 1, '', '', 'OPEN_WECHAT_COMPOSER:101:15668:15669; CONSUME_SLOT_ON_COMPLETE'),
(15663, 15666, 15666, '[Tidak masuk, tidak memberi kabar]', 15671, 15671, 101, 101, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 'tx7_bolos', 'tx7_bolos', 1, 1, '', '', 'APPLY_ACTIVITY:IZ-03; CONSUME_SLOT_ON_COMPLETE'),

-- 1440 Cabang B P2 (node 15673)
(15671, 15673, 15673, '[Pin grup kelas dan nyalakan notifikasinya]', 15674, 15674, NULL, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 'tx_cek_grup', 'tx_cek_grup', 1, 1, '', '', ''),
(15672, 15673, 15673, '[Biarkan]', 15675, 15675, NULL, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 'tx7_biarkan', 'tx7_biarkan', 1, 1, '', '', ''),

-- 1441 Cabang B (node 15713)
(15711, 15713, 15713, '[Lari ke kelas]', 15714, 15714, 101, 101, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 'tx27_terlambat', 'tx27_terlambat', 1, 1, '', '', 'APPLY_ACTIVITY:AK-01:late=1; CONSUME_SLOT_ON_COMPLETE'),
(15712, 15713, 15713, '[Kirim pesan izin ke Xiang Bai]', 15715, 15715, 101, 101, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 'tx27_izin', 'tx27_izin', 1, 1, '', '', 'OPEN_WECHAT_COMPOSER:101:15715:15715; CONSUME_SLOT_ON_COMPLETE'),
(15713, 15713, 15713, '[Tidak masuk, tidak memberi kabar]', 15716, 15716, 101, 101, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 'tx27_bolos', 'tx27_bolos', 1, 1, '', '', 'APPLY_ACTIVITY:IZ-03; CONSUME_SLOT_ON_COMPLETE');

-- ==================== REGISTRASI EVENT 1440-1441 ====================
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
(1440, '调休: Minggu yang Bukan Minggu', NULL, 7, 7, 'Pagi', 'Any',
 0, 0, 0, 100, 0, 100, 0, 0, 0, 0, 0, NULL, NULL, 1, 93, 15650, 0, 0,
 'EV1440_TIAOXIU_H7', 7, 7, 'Morning', 1, 0, 0, NULL, 1, 15650, 0, 0,
 'BLOCK_START', '', 'ONCE', 0, NULL, NULL, 'Burnout,Sick', 0, 'DAY == 7', '',
 'IF:TAHU_INFO_GRUP => SET_FLAG:tx7_tahu=1', 1),

(1441, '调休: Sabtu yang Bukan Sabtu', NULL, 27, 27, 'Pagi', 'Any',
 0, 0, 0, 100, 0, 100, 0, 0, 0, 0, 0, NULL, NULL, 1, 93, 15700, 0, 0,
 'EV1441_TIAOXIU_H27', 27, 27, 'Morning', 1, 0, 0, NULL, 1, 15700, 0, 0,
 'BLOCK_START', '', 'ONCE', 0, NULL, NULL, 'Burnout,Sick', 0, 'DAY == 27', '',
 'IF:TAHU_INFO_GRUP || FLAG:tx7_izin || FLAG:lb18_baca => SET_FLAG:tx27_tahu=1', 1);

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
(1440, 'EV1440_TIAOXIU_H7', '调休: Minggu yang Bukan Minggu', 93, 7, 7, 'Pagi', 0,
 0, 0, 0, 0, 100, 0, 100, 0, 0, 0, 0, -1, NULL, NULL, 15650, 0, 0, 0, 0,
 'BLOCK_START', '', 'ONCE', 0, NULL, NULL, 'Burnout,Sick', 0, 'DAY == 7', '',
 'IF:TAHU_INFO_GRUP => SET_FLAG:tx7_tahu=1', 1),

(1441, 'EV1441_TIAOXIU_H27', '调休: Sabtu yang Bukan Sabtu', 93, 27, 27, 'Pagi', 0,
 0, 0, 0, 0, 100, 0, 100, 0, 0, 0, 0, -1, NULL, NULL, 15700, 0, 0, 0, 0,
 'BLOCK_START', '', 'ONCE', 0, NULL, NULL, 'Burnout,Sick', 0, 'DAY == 27', '',
 'IF:TAHU_INFO_GRUP || FLAG:tx7_izin || FLAG:lb18_baca => SET_FLAG:tx27_tahu=1', 1);
