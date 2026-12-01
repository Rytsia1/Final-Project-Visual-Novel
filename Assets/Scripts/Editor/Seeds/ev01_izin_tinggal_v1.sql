-- ============================================================================
-- Seed Event EV-01: URUS IZIN TINGGAL (1110-1114)
-- Naskah verbatim dari Assets/AgentDocs/EV-01 Urus Izin Tinggal — Tokimemo TA.md
-- Rentang ID: node 14000-14199, option 14000-14199, event_id 1110-1114
-- Idempoten: aman dijalankan berulang kali.
-- ============================================================================

DELETE FROM tbl_dialogue_options WHERE option_id BETWEEN 14000 AND 14199 OR node_id BETWEEN 14000 AND 14199;
DELETE FROM tbl_dialogue_nodes WHERE node_id BETWEEN 14000 AND 14199;

INSERT INTO tbl_dialogue_nodes (
    node_id, dialogue_id, dialogue_code, speaker_name, dialogue_text, character_sprite_path,
    next_dialogue_id, has_options, npc_id, req_language, req_etiquette, priority,
    condition_expr, alt_next_node_id, bg_texture
) VALUES
-- ==================== EV-01a PEMBERITAHUAN (Event 1110, Hari 1 Pagi) ====================
(14000, 14000, 'EV01A_01', '', 'Kelas pertama. Xiang Bai menulis sesuatu di papan, lalu menoleh ke arah barisan mahasiswa internasional.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 14001, 0, 101, 0, 0, 10, '', 0, ''),
(14001, 14001, 'EV01A_R1', '', '', '', 14002, 0, 0, 0, 0, 10, 'LP >= @gate_hanzi_read', 14003, ''),
(14002, 14002, 'EV01A_02_TR', 'Xiang Bai', '留学生请注意，这周五之前要去留学生办公室办居留许可。
<size=80%><i>Mahasiswa internasional, sebelum Jumat ini harus mengurus izin tinggal di Kantor Mahasiswa Internasional.</i></size>', 'Assets/Character/Xiang Bai/Xiang Bai.png', 14004, 0, 101, 0, 0, 10, '', 0, ''),
(14003, 14003, 'EV01A_02_HZ', 'Xiang Bai', '留学生请注意，这周五之前要去留学生办公室办居留许可。', 'Assets/Character/Xiang Bai/Xiang Bai.png', 14005, 0, 101, 0, 0, 10, '', 0, ''),
(14004, 14004, 'EV01A_03_TR', 'Xiang Bai', '带上护照、录取通知书和照片。
<size=80%><i>Bawa paspor, surat penerimaan, dan pas foto.</i></size>', 'Assets/Character/Xiang Bai/Xiang Bai.png', 14006, 0, 101, 0, 0, 10, '', 0, ''),
(14005, 14005, 'EV01A_03_HZ', 'Xiang Bai', '带上护照、录取通知书和照片。', 'Assets/Character/Xiang Bai/Xiang Bai.png', 14006, 0, 101, 0, 0, 10, '', 0, ''),
(14006, 14006, 'EV01A_04', '', 'Aku cuma menangkap "周五". Jumat. Sisanya lewat begitu saja.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 14007, 0, 0, 0, 0, 10, '', 0, ''),
(14007, 14007, 'EV01A_05', 'Xiang Bai', 'Devano. Residence permit. Before Friday. If your Chinese is not enough yet, ask a classmate to go with you.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 14008, 0, 101, 0, 0, 10, '', 0, ''),
(14008, 14008, 'EV01A_06', '', 'Ask a classmate. Masalahnya, aku belum kenal siapa-siapa.', '', 0, 0, 0, 0, 0, 10, '', 0, ''),

-- ==================== EV-01b DI LOKET (Event 1111, AFTER_ACTIVITY UR-01 H1-H5 Siang) ====================
(14020, 14020, 'EV01B_01', '', 'Kantor Mahasiswa Internasional. Antrean pendek, kipas angin berderit, dan satu petugas yang mengetik tanpa mengangkat kepala.', '', 14021, 0, 0, 0, 0, 10, '', 0, ''),
(14021, 14021, 'EV01B_R1', '', '', '', 14022, 0, 0, 0, 0, 10, 'LP >= @gate_hanzi_read || FLAG:ur01_last_companion', 14023, ''),
(14022, 14022, 'EV01B_02_TR', 'Petugas', '下一位。
<size=80%><i>Berikutnya.</i></size>', '', 14024, 0, 0, 0, 0, 10, '', 0, ''),
(14023, 14023, 'EV01B_02_HZ', 'Petugas', '下一位。', '', 14024, 0, 0, 0, 0, 10, '', 0, ''),
(14024, 14024, 'EV01B_CH1', '', '', '', 0, 1, 0, 0, 0, 10, '', 0, ''),
(14025, 14025, 'EV01B_SAPA_A', '', 'Petugas mengangkat kepala sebentar.', '', 14027, 0, 0, 0, 0, 10, '', 0, ''),
(14026, 14026, 'EV01B_SAPA_C', '', 'Petugas menghela napas kecil.', '', 14027, 0, 0, 0, 0, 10, '', 0, ''),
(14027, 14027, 'EV01B_R2', '', '', '', 14028, 0, 0, 0, 0, 10, 'LP >= @gate_hanzi_read || FLAG:ur01_last_companion', 14029, ''),
(14028, 14028, 'EV01B_03_TR', 'Petugas', '护照、录取通知书、照片。
<size=80%><i>Paspor, surat penerimaan, foto.</i></size>', '', 14030, 0, 0, 0, 0, 10, '', 0, ''),
(14029, 14029, 'EV01B_03_HZ', 'Petugas', '护照、录取通知书、照片。', '', 14030, 0, 0, 0, 0, 10, '', 0, ''),
(14030, 14030, 'EV01B_04', '', 'Kata pertama aku tahu. Aku sodorkan semuanya sekaligus, berharap sisanya ikut benar.', '', 14031, 0, 0, 0, 0, 10, '', 0, ''),
(14031, 14031, 'EV01B_R3', '', '', '', 14032, 0, 0, 0, 0, 10, 'LP >= @gate_hanzi_read || FLAG:ur01_last_companion', 14033, ''),
(14032, 14032, 'EV01B_05_TR', 'Petugas', '把这张表填好，地址用中文写。
<size=80%><i>Isi formulir ini, alamat ditulis dalam bahasa Mandarin.</i></size>', '', 14034, 0, 0, 0, 0, 10, '', 0, ''),
(14033, 14033, 'EV01B_05_HZ', 'Petugas', '把这张表填好，地址用中文写。', '', 14034, 0, 0, 0, 0, 10, '', 0, ''),

-- Router rute EV-01b: B (pendamping Edelweiss) -> A (LP >= @gate_lp_admin) -> C (gagal)
(14034, 14034, 'EV01B_ROUTE_B', '', '', '', 14040, 0, 0, 0, 0, 10, 'FLAG:ur01_last_companion', 14035, ''),
(14035, 14035, 'EV01B_ROUTE_A', '', '', '', 14060, 0, 0, 0, 0, 10, 'LP >= @gate_lp_admin', 14070, ''),

-- Rute B: Ditemani Edelweiss
(14040, 14040, 'EV01B_B01', 'Edelweiss', '你好，我们来办居留许可。他刚到，中文还不太好。
<size=80%><i>Halo, kami mau mengurus izin tinggal. Dia baru datang, Mandarinnya belum terlalu bagus.</i></size>', 'Assets/Character/Edelweiss/Edelweiss.png', 14041, 0, 104, 0, 0, 10, '', 0, ''),
(14041, 14041, 'EV01B_B02', '', '"Belum terlalu bagus." Cara sopan untuk bilang nol.', 'Assets/Character/Edelweiss/Edelweiss.png', 14042, 0, 0, 0, 0, 10, '', 0, ''),
(14042, 14042, 'EV01B_B03', 'Edelweiss', 'Your address, write it like this. 不对，“楼”不是这样写的。 Here, copy mine.
<size=80%><i>Bukan, “楼” bukan begitu nulisnya.</i></size>', 'Assets/Character/Edelweiss/Edelweiss.png', 14043, 0, 104, 0, 0, 10, '', 0, ''),
(14043, 14043, 'EV01B_B04', '', 'Dia menyodorkan kertas kecil berisi alamat asrama, tulisannya rapi sekali. Rasanya seperti menyalin PR orang lain di depan gurunya.', 'Assets/Character/Edelweiss/Edelweiss.png', 14044, 0, 0, 0, 0, 10, '', 0, ''),
(14044, 14044, 'EV01B_B05', 'Petugas', '好了，这是回执。两周后带回执来拿。
<size=80%><i>Sudah, ini tanda terimanya. Dua minggu lagi bawa tanda terima ini untuk ambil.</i></size>', '', 14045, 0, 0, 0, 0, 10, '', 0, ''),
(14045, 14045, 'EV01B_B06', '', 'Dua minggu. Kalau sendirian, aku bahkan tidak akan tahu kalimat barusan berarti selesai.', 'Assets/Character/Edelweiss/Edelweiss.png', 14046, 0, 0, 0, 0, 10, '', 0, ''),
(14046, 14046, 'EV01B_B_CH', '', '', 'Assets/Character/Edelweiss/Edelweiss.png', 0, 1, 104, 0, 0, 10, '', 0, ''),

-- Rute A: Sendiri, lancar (LP >= @gate_lp_admin)
(14060, 14060, 'EV01B_A01', '', 'Aku isi formulirnya pelan-pelan. Alamat asrama sudah kuhafal sejak hari pertama. Petugas membaca sekilas, mengangguk.', '', 14061, 0, 0, 0, 0, 10, '', 0, ''),
(14061, 14061, 'EV01B_A02', 'Petugas', '可以。这是回执，两周后带回执来拿。
<size=80%><i>Bisa. Ini tanda terimanya, dua minggu lagi bawa untuk ambil.</i></size>', '', 0, 0, 0, 0, 0, 10, '', 0, ''),

-- Rute C: Sendiri, gagal
(14070, 14070, 'EV01B_C01', '', 'Formulirnya penuh hanzi. Aku mengenali 姓名 karena mirip yang di paspor, lalu buntu di kolom kedua.', '', 14071, 0, 0, 0, 0, 10, '', 0, ''),
(14071, 14071, 'EV01B_C02', 'Devano', 'Sorry… English form?', '', 14072, 0, 0, 0, 0, 10, '', 0, ''),
(14072, 14072, 'EV01B_C_R1', '', '', '', 14073, 0, 0, 0, 0, 10, 'LP >= @gate_hanzi_read', 14074, ''),
(14073, 14073, 'EV01B_C03_TR', 'Petugas', '没有英文的。你找个会中文的同学一起来吧。下一位。
<size=80%><i>Tidak ada versi Inggris. Datang lagi bersama teman yang bisa Mandarin. Berikutnya.</i></size>', '', 14075, 0, 0, 0, 0, 10, '', 0, ''),
(14074, 14074, 'EV01B_C03_HZ', 'Petugas', '没有英文的。你找个会中文的同学一起来吧。下一位。', '', 14075, 0, 0, 0, 0, 10, '', 0, ''),
(14075, 14075, 'EV01B_C04', '', 'Aku keluar dengan formulir yang cuma terisi nama. Jumat makin dekat.', '', 0, 0, 0, 0, 0, 10, '', 0, ''),

-- ==================== EV-01c TENGGAT LEWAT (Event 1112, Hari 8 Pagi) ====================
(14100, 14100, 'EV01C_01', '', 'Ponselku bergetar sebelum kelas. Xiang Bai.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 14101, 0, 101, 0, 0, 10, '', 0, ''),
(14101, 14101, 'EV01C_02', 'Xiang Bai (WeChat)', 'Devano，你的居留许可还没办。办公室刚联系我。
<size=80%><i>Devano, izin tinggalmu belum diurus. Kantor barusan menghubungi saya.</i></size>', 'Assets/Character/Xiang Bai/Xiang Bai.png', 14102, 0, 101, 0, 0, 10, '', 0, ''),
(14102, 14102, 'EV01C_03', 'Xiang Bai (WeChat)', '下课以后跟我一起去。
<size=80%><i>Setelah kelas, ikut saya ke sana.</i></size>', 'Assets/Character/Xiang Bai/Xiang Bai.png', 14103, 0, 101, 0, 0, 10, '', 0, ''),
(14103, 14103, 'EV01C_04', '', 'Bukan teguran panjang. Justru itu yang bikin tidak enak.', '', 0, 0, 0, 0, 0, 10, '', 0, ''),

-- ==================== EV-01d AMBIL KARTU IZIN (Event 1113, AFTER_ACTIVITY UR-06) ====================
(14120, 14120, 'EV01D_01', '', 'Dua minggu kemudian. Antrean yang sama, kipas angin yang sama, petugas yang sama.', '', 14121, 0, 0, 0, 0, 10, '', 0, ''),
(14121, 14121, 'EV01D_R1', '', '', '', 14122, 0, 0, 0, 0, 10, 'LP >= @gate_ev01d_read || FLAG:ur06_last_companion', 14123, ''),
(14122, 14122, 'EV01D_02_TR', 'Petugas', '回执呢？
<size=80%><i>Tanda terimanya mana?</i></size>', '', 14124, 0, 0, 0, 0, 10, '', 0, ''),
(14123, 14123, 'EV01D_02_HZ', 'Petugas', '回执呢？', '', 14125, 0, 0, 0, 0, 10, '', 0, ''),
-- Choice holder dengan terjemahan (LP >= @gate_ev01d_read atau ada pendamping)
(14124, 14124, 'EV01D_CH_TR', '', '', '', 0, 1, 0, 0, 0, 10, '', 0, ''),
-- Choice holder hanya hanzi (LP < @gate_ev01d_read tanpa pendamping)
(14125, 14125, 'EV01D_CH_HZ', '', '', '', 0, 1, 0, 0, 0, 10, '', 0, ''),
-- Salah pilih (kembali ke pilihan dokumen yang sesuai)
(14126, 14126, 'EV01D_WRONG_TR', 'Petugas', '不是这个，是回执。
<size=80%><i>Bukan yang ini, tanda terimanya.</i></size>', '', 14124, 0, 0, 0, 0, 10, '', 0, ''),
(14127, 14127, 'EV01D_WRONG_HZ', 'Petugas', '不是这个，是回执。', '', 14125, 0, 0, 0, 0, 10, '', 0, ''),
-- Benar pilih 回执
(14128, 14128, 'EV01D_OK_R1', '', '', '', 14129, 0, 0, 0, 0, 10, 'LP >= @gate_ev01d_read || FLAG:ur06_last_companion', 14130, ''),
(14129, 14129, 'EV01D_OK_TR', 'Petugas', '好了。别丢了，出门要带着。
<size=80%><i>Sudah. Jangan sampai hilang, bawa kalau bepergian.</i></size>', '', 14131, 0, 0, 0, 0, 10, '', 0, ''),
(14130, 14130, 'EV01D_OK_HZ', 'Petugas', '好了。别丢了，出门要带着。', '', 14131, 0, 0, 0, 0, 10, '', 0, ''),
(14131, 14131, 'EV01D_END', '', 'Kartu kecil dengan fotoku yang terlalu pucat. Baru sekarang rasanya aku resmi tinggal di sini.', '', 0, 0, 0, 0, 0, 10, '', 0, ''),

-- ==================== EV-01d TERLAMBAT (Event 1114, Hari kerja ke-6 sejak card_due_day) ====================
(14170, 14170, 'EV01DL_01', 'Xiang Bai (WeChat)', '办公室说你的卡还没拿。
<size=80%><i>Kantor bilang kartumu belum diambil.</i></size>', 'Assets/Character/Xiang Bai/Xiang Bai.png', 0, 0, 101, 0, 0, 10, '', 0, '');

INSERT INTO tbl_dialogue_options (
    option_id, dialogue_id, node_id, option_text, next_dialogue_id, next_node_id,
    target_npc_id, stat_gain_guanxi_npc_id, delta_guanxi, effect_guanxi, stat_gain_guanxi_amount,
    delta_etiq, effect_etiquette, stat_gain_etiquette,
    delta_lang, effect_language, stat_gain_language,
    delta_mh, effect_mental,
    set_flag_key, set_flag_name, set_flag_value, set_flag_val, condition_expr, action_code
) VALUES
-- Pilihan sapaan EV-01b (node 14024)
(14021, 14024, 14024, '「您好」(nín hǎo)', 14025, 14025, 0, 0, 0, 0, 0, 1, 1, 1, 0, 0, 0, 0, 0, '', '', 1, 1, '', ''),
(14022, 14024, 14024, '「你好」(nǐ hǎo)', 14027, 14027, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, '', '', 1, 1, '', ''),
(14023, 14024, 14024, '"Hello, excuse me…"', 14026, 14026, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, '', '', 1, 1, '', ''),

-- Pilihan berterima kasih EV-01b Rute B (node 14046)
(14041, 14046, 14046, '「谢谢！明天我请你喝奶茶。」 (Makasih! Besok aku traktir milk tea.)', 0, 0, 104, 104, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, '', '', 1, 1, '', 'CREATE_PROMISE:104'),
(14042, 14046, 14046, '「谢谢你。」 (Terima kasih.)', 0, 0, 104, 104, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, '', '', 1, 1, '', ''),

-- Pilihan dokumen EV-01d dengan terjemahan (node 14124)
(14121, 14124, 14124, '「回执」 tanda terima', 14128, 14128, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 'card_collected', 'card_collected', 1, 1, '', ''),
(14122, 14124, 14124, '「录取通知书」 surat penerimaan', 14126, 14126, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, -5, -5, '', '', 1, 1, '', ''),
(14123, 14124, 14124, '「护照」 paspor saja', 14126, 14126, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, -5, -5, '', '', 1, 1, '', ''),

-- Pilihan dokumen EV-01d hanzi saja (node 14125)
(14124, 14125, 14125, '「回执」', 14128, 14128, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 'card_collected', 'card_collected', 1, 1, '', ''),
(14125, 14125, 14125, '「录取通知书」', 14127, 14127, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, -5, -5, '', '', 1, 1, '', ''),
(14126, 14125, 14125, '「护照」', 14127, 14127, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, -5, -5, '', '', 1, 1, '', '');

-- ==================== REGISTRASI EVENT 1110-1114 DI tbl_events ====================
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
(1110, 'EV-01a Pemberitahuan Izin Tinggal', 101, 1, 1, 'Pagi', 'Workday',
 0, 0, 0, 100, 0, 100, 0, 0,
 0, 0, 0, NULL,
 NULL, 1, 95, 14000, 0, 0,
 'EV01A_PEMBERITAHUAN', 1, 1, 'Morning', 1,
 0, 0, NULL, 1,
 14000, 0, 0,
 'BLOCK_START', '', 'ONCE', 0, NULL,
 1120, '', 0, '',
 '', '', 1),

(1111, 'EV-01b Urus Izin Tinggal di Loket', NULL, 1, 5, 'Siang', 'Workday',
 0, 0, 0, 100, 0, 100, 0, 0,
 0, 0, 0, NULL,
 NULL, 1, 92, 14020, 1, 0,
 'EV01B_DI_LOKET', 1, 5, 'Afternoon', 1,
 0, 0, NULL, 1,
 14020, 0, 0,
 'AFTER_ACTIVITY', 'UR-01', 'ONCE_PER_DAY', 0, NULL,
 NULL, '', 0, '',
 '', '', 1),

(1112, 'EV-01c Tenggat Izin Tinggal Lewat', 101, 1, 60, 'Pagi', 'Workday',
 0, 0, 0, 100, 0, 100, 0, 0,
 0, 0, 0, NULL,
 NULL, 1, 94, 14100, 0, 0,
 'EV01C_TENGGAT_LEWAT', 8, 60, 'Morning', 1,
 0, 0, NULL, 1,
 14100, 0, 0,
 'BLOCK_START', '', 'ONCE', 0, NULL,
 NULL, '', 0, 'DAY > @admin_deadline_day && !FLAG:ur01_admin_done',
 '', 'ADD_GX:101:@admin_late_gx_penalty; ADD_STAT:MH:@admin_late_mh_penalty; SET_FLAG:residence_late=1; FORCE_ACTIVITY_NEXT_BLOCK:UR-01:companion=101', 1),

(1113, 'EV-01d Ambil Kartu Izin Tinggal', NULL, 1, 60, 'Siang', 'Workday',
 0, 0, 0, 100, 0, 100, 0, 0,
 0, 0, 0, NULL,
 NULL, 1, 80, 14120, 0, 0,
 'EV01D_AMBIL_KARTU', 1, 60, 'Afternoon', 1,
 0, 0, NULL, 1,
 14120, 0, 0,
 'AFTER_ACTIVITY', 'UR-06', 'ONCE', 0, NULL,
 NULL, '', 0, 'FLAG:ur01_admin_done && !FLAG:card_collected',
 '', 'SET_FLAG:card_collected=1; SET_FLAG:card_overdue=0', 1),

(1114, 'EV-01d Terlambat Ambil Kartu Izin', 101, 1, 60, 'Pagi', 'Workday',
 0, 0, 0, 100, 0, 100, 0, 0,
 0, 0, 0, NULL,
 NULL, 1, 93, 14170, 0, 0,
 'EV01D_TERLAMBAT', 1, 60, 'Morning', 1,
 0, 0, NULL, 1,
 14170, 0, 0,
 'BLOCK_START', '', 'ONCE', 0, NULL,
 NULL, '', 0, 'FLAG:ur01_admin_done && !FLAG:card_collected && FLAG:card_overdue',
 '', 'ADD_GX:101:@card_late_gx_penalty; FORCE_ACTIVITY_NEXT_BLOCK:UR-06', 1);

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
(1110, 'EV01A_PEMBERITAHUAN', 'EV-01a Pemberitahuan Izin Tinggal', 95, 1, 1, 'Pagi', 1,
 101, 0, 0, 0, 100, 0, 100, 0, 0, 0, 0, -1, NULL, NULL,
 14000, 0, 0, 0, 0,
 'BLOCK_START', '', 'ONCE', 0, NULL, 1120, '', 0, '', '', '', 1),

(1111, 'EV01B_DI_LOKET', 'EV-01b Urus Izin Tinggal di Loket', 92, 1, 5, 'Siang', 1,
 0, 0, 0, 0, 100, 0, 100, 0, 0, 0, 0, -1, NULL, NULL,
 14020, 0, 1, 0, 0,
 'AFTER_ACTIVITY', 'UR-01', 'ONCE_PER_DAY', 0, NULL, NULL, '', 0, '', '', '', 1),

(1112, 'EV01C_TENGGAT_LEWAT', 'EV-01c Tenggat Izin Tinggal Lewat', 94, 1, 60, 'Pagi', 1,
 101, 0, 0, 0, 100, 0, 100, 0, 0, 0, 0, -1, NULL, 'residence_late',
 14100, 0, 0, 0, 0,
 'BLOCK_START', '', 'ONCE', 0, NULL, NULL, '', 0, 'DAY > @admin_deadline_day && !FLAG:ur01_admin_done',
 '', 'ADD_GX:101:@admin_late_gx_penalty; ADD_STAT:MH:@admin_late_mh_penalty; SET_FLAG:residence_late=1; FORCE_ACTIVITY_NEXT_BLOCK:UR-01:companion=101', 1),

(1113, 'EV01D_AMBIL_KARTU', 'EV-01d Ambil Kartu Izin Tinggal', 80, 1, 60, 'Siang', 1,
 0, 0, 0, 0, 100, 0, 100, 0, 0, 0, 0, -1, NULL, 'card_collected',
 14120, 0, 0, 0, 0,
 'AFTER_ACTIVITY', 'UR-06', 'ONCE', 0, NULL, NULL, '', 0, 'FLAG:ur01_admin_done && !FLAG:card_collected',
 '', 'SET_FLAG:card_collected=1; SET_FLAG:card_overdue=0', 1),

(1114, 'EV01D_TERLAMBAT', 'EV-01d Terlambat Ambil Kartu Izin', 93, 1, 60, 'Pagi', 1,
 101, 0, 0, 0, 100, 0, 100, 0, 0, 0, 0, -1, NULL, NULL,
 14170, 0, 0, 0, 0,
 'BLOCK_START', '', 'ONCE', 0, NULL, NULL, '', 0, 'FLAG:ur01_admin_done && !FLAG:card_collected && FLAG:card_overdue',
 '', 'ADD_GX:101:@card_late_gx_penalty; FORCE_ACTIVITY_NEXT_BLOCK:UR-06', 1);
