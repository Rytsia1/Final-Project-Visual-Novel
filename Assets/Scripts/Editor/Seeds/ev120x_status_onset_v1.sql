-- ============================================================================
-- Seed Event STATUS ONSET: SAKIT (1203), HOMESICK (1201), MENARIK DIRI (1202)
-- Naskah verbatim dari Assets/AgentDocs/events/ev120x_status_onset.md
-- Rentang ID: node 15100-15199, option 15100-15199, event_id 1201-1203
-- Idempoten: aman dijalankan berulang kali.
-- ============================================================================

DELETE FROM tbl_dialogue_options WHERE option_id BETWEEN 15100 AND 15199 OR node_id BETWEEN 15100 AND 15199;
DELETE FROM tbl_dialogue_nodes WHERE node_id BETWEEN 15100 AND 15199;

INSERT INTO tbl_dialogue_nodes (
    node_id, dialogue_id, dialogue_code, speaker_name, dialogue_text, character_sprite_path,
    next_dialogue_id, has_options, npc_id, req_language, req_etiquette, priority,
    condition_expr, alt_next_node_id, bg_texture
) VALUES
-- ==================== 1203 SAKIT (15100-15119) ====================
(15100, 15100, 'EV1203_R1', '', '', '', 15102, 0, 0, 0, 0, 10, 'BLOCK:Malam', 15101, ''),
(15101, 15101, 'EV1203_DAY', '', 'Di tangga lantai tiga asrama, kakiku berhenti sendiri. Satu lantai lagi. Aku berdiri berpegangan pada pagar besi yang dingin dan menunggu tanganku berhenti gemetar.', '', 15103, 0, 0, 0, 0, 10, '', 0, ''),
(15102, 15102, 'EV1203_NIGHT', '', 'Aku baru sadar sedang menggigil waktu sendok di tanganku berdenting ke pinggir mangkuk. Mi di depanku sudah dingin. Aku belum memakannya separuh.', '', 15103, 0, 0, 0, 0, 10, '', 0, ''),
(15103, 15103, 'EV1203_02', '', 'Tenggorokanku seperti diampelas. Kepala berat di bagian belakang, berat yang tidak hilang kalau aku menunduk atau mendongak.', '', 15104, 0, 0, 0, 0, 10, '', 0, ''),
(15104, 15104, 'EV1203_03', '', 'Di kamar, aku membuka koper. Di kantong samping ada plastik kecil berisi obat-obatan yang dimasukkan Ibu tanpa bertanya. Ada tulisan tangannya di selotip: <i>kalau meriang</i>.', '', 15105, 0, 0, 0, 0, 10, '', 0, ''),
(15105, 15105, 'EV1203_CH', '', '', '', 0, 1, 0, 0, 0, 10, '', 0, ''),
-- Cabang A: Minum obat dari rumah
(15106, 15106, 'EV1203_A1', '', 'Rasanya pahit dan jahe. Rasanya rumah.', '', 15107, 0, 0, 0, 0, 10, '', 0, ''),
(15107, 15107, 'EV1203_A2', '', 'Aku menarik selimut sampai ke dagu dan tidak sempat berpikir apa-apa lagi.', '', 0, 0, 0, 0, 0, 10, '', 0, ''),
-- Cabang B: Cari tahu cara izin kuliah besok
(15108, 15108, 'EV1203_B1', '', 'Aku membuka grup kelas dan menggulir ke atas, mencari pesan apa pun tentang izin. Ada satu dari minggu lalu, panjang, penuh hanzi, dengan satu kata yang kukenali: 请假.', '', 15109, 0, 0, 0, 0, 10, '', 0, ''),
(15109, 15109, 'EV1203_B2', '', 'Aku menyalinnya ke aplikasi terjemahan. <i>Mengajukan izin.</i>', '', 15110, 0, 0, 0, 0, 10, '', 0, ''),
(15110, 15110, 'EV1203_B3', '', 'Di bawahnya ada tiga cara. Aku membacanya dua kali, lalu tertidur dengan ponsel di dada.', '', 0, 0, 0, 0, 0, 10, '', 0, ''),
-- Cabang C: Kabari Edelweiss
(15111, 15111, 'EV1203_C1', '', 'Aku mengetik <i>aku kayaknya sakit</i>, menghapusnya, lalu mengetiknya lagi dan menekan kirim sebelum sempat berubah pikiran.', '', 15112, 0, 0, 0, 0, 10, '', 0, ''),
(15112, 15112, 'EV1203_C2', '', 'Balasannya datang dalam waktu kurang dari semenit.', '', 15113, 0, 0, 0, 0, 10, '', 0, ''),
(15113, 15113, 'EV1203_C3', 'Edelweiss (WeChat)', 'Demam? Minum air anget. Kalau besok masih, ke klinik kampus. Aku temenin.', 'Assets/Character/Edelweiss/Edelweiss.png', 15114, 0, 104, 0, 0, 10, '', 0, ''),
(15114, 15114, 'EV1203_C4', 'Edelweiss (WeChat)', 'Jangan cuma dibaca. Bales ''oke''.', 'Assets/Character/Edelweiss/Edelweiss.png', 15115, 0, 104, 0, 0, 10, '', 0, ''),
(15115, 15115, 'EV1203_C5', '', 'Aku membalas <i>oke</i>.', '', 0, 0, 0, 0, 0, 10, '', 0, ''),

-- ==================== 1201 HOMESICK (15120-15139) ====================
(15120, 15120, 'EV1201_01', '', 'Ponselku bergetar sekali. Grup keluarga. Bukan foto kali ini. Pesan suara dari Ibu, 0:47.', '', 15121, 0, 0, 0, 0, 10, '', 0, ''),
(15121, 15121, 'EV1201_02', '', 'Aku menekannya.', '', 15122, 0, 0, 0, 0, 10, '', 0, ''),
(15122, 15122, 'EV1201_03', 'Ibu (pesan suara)', 'Dek. Udah makan belum? Di sana udah dingin belum? Ibu tadi masak sayur asem, Bapak nanya terus, ''Devano di sana makan apa.'' Ibu bilang ya makan, masa nggak makan.', '', 15123, 0, 0, 0, 0, 10, '', 0, ''),
(15123, 15123, 'EV1201_04', 'Ibu (pesan suara)', '(jeda, suara panci di belakang) Udah, gitu aja. Telepon kalau sempat. Nggak usah lama-lama.', '', 15124, 0, 0, 0, 0, 10, '', 0, ''),
(15124, 15124, 'EV1201_05', '', 'Aku memutarnya sekali lagi. Bagian "masa nggak makan" kudengar tiga kali.', '', 15125, 0, 0, 0, 0, 10, '', 0, ''),
(15125, 15125, 'EV1201_CH', '', '', '', 0, 1, 0, 0, 0, 10, '', 0, ''),
-- Cabang A: Video call sekarang
(15126, 15126, 'EV1201_A1', '', 'Ibu mengangkat di dering kedua. Layarnya penuh dagu dan langit-langit dapur sebelum dia menemukan cara memegang ponsel yang benar.', '', 15127, 0, 0, 0, 0, 10, '', 0, ''),
(15127, 15127, 'EV1201_A2', 'Ibu', 'Lho, kok pucat?', '', 15128, 0, 0, 0, 0, 10, '', 0, ''),
(15128, 15128, 'EV1201_A3', 'Devano', 'Lampunya, Bu.', '', 15129, 0, 0, 0, 0, 10, '', 0, ''),
(15129, 15129, 'EV1201_A4', '', 'Dia tidak percaya, dan aku tahu dia tidak percaya, dan kami berdua membiarkannya. Bapak muncul di belakang bahunya dan bertanya soal cuaca. Aku menjawab soal cuaca selama dua puluh menit.', '', 0, 0, 0, 0, 0, 10, '', 0, ''),
-- Cabang B: Balas teks
(15130, 15130, 'EV1201_B1', '', 'Aku mengetik <i>Udah, Bu. Di sini belum dingin. Salam buat Bapak.</i>', '', 15131, 0, 0, 0, 0, 10, '', 0, ''),
(15131, 15131, 'EV1201_B2', '', 'Dua kalimat pertama tidak sepenuhnya benar. Aku tetap mengirimnya.', '', 15132, 0, 0, 0, 0, 10, '', 0, ''),
(15132, 15132, 'EV1201_B3', '', 'Centang dua. Lalu: <i>Ibu sedang mengetik…</i> Lalu berhenti. Lalu tidak ada apa-apa.', '', 0, 0, 0, 0, 0, 10, '', 0, ''),
-- Cabang C: Taruh ponsel
(15133, 15133, 'EV1201_C1', '', 'Aku meletakkan ponsel menghadap ke bawah di samping bantal. Bunyi panci di pesan suara tadi masih terdengar di kepalaku, lebih jelas daripada suara Ibu sendiri.', '', 0, 0, 0, 0, 0, 10, '', 0, ''),

-- ==================== 1202 MENARIK DIRI (15140-15159) ====================
(15140, 15140, 'EV1202_01', '', 'Ponselku menyala di meja. Aku melihat cahayanya dari tempat tidur dan tidak bergerak.', '', 15141, 0, 0, 0, 0, 10, '', 0, ''),
(15141, 15141, 'EV1202_02', '', 'Menyala lagi.', '', 15142, 0, 0, 0, 0, 10, '', 0, ''),
(15142, 15142, 'EV1202_03', '', 'Waktu akhirnya kuambil, ada angka merah di ikon WeChat. Grup kelas: 99+. Di bawahnya, pesan pribadi yang belum kubuka. Aku membaca pratinjaunya tanpa membukanya, supaya tanda "dibaca" tidak muncul di layar mereka.', '', 15143, 0, 0, 0, 0, 10, '', 0, ''),
-- Pratinjau per NPC dikenal (affection_state >= 0), kecuali Xiang Bai
(15143, 15143, 'EV1202_R104', '', '', '', 15144, 0, 0, 0, 0, 10, 'KNOWN:104', 15145, ''),
(15144, 15144, 'EV1202_P104', 'Edelweiss (WeChat)', 'Devanoooo kamu masih hidup?? 🍬', 'Assets/Character/Edelweiss/Edelweiss.png', 15145, 0, 104, 0, 0, 10, '', 0, ''),
(15145, 15145, 'EV1202_R103', '', '', '', 15146, 0, 0, 0, 0, 10, 'KNOWN:103', 15147, ''),
(15146, 15146, 'EV1202_P103', 'Yang Mei (WeChat)', 'Hello, Devano. Edelweiss says you have been quiet. Are you well?', 'Assets/Character/Yang Mei/Yang Mei.png', 15147, 0, 103, 0, 0, 10, '', 0, ''),
(15147, 15147, 'EV1202_R102', '', '', '', 15148, 0, 0, 0, 0, 10, 'KNOWN:102', 15149, ''),
(15148, 15148, 'EV1202_P102', 'Li Haoran (WeChat)', 'yo u alive? lab''s open till 10 if u need anything', 'Assets/Character/Li Haoran/Li Haoran.png', 15149, 0, 102, 0, 0, 10, '', 0, ''),
(15149, 15149, 'EV1202_RONLY104', '', '', '', 15150, 0, 0, 0, 0, 10, 'KNOWN:104 && !KNOWN:103 && !KNOWN:102', 15151, ''),
(15150, 15150, 'EV1202_ONLY104', '', 'Satu nama. Pesannya dikirim empat jam lalu. Ada pesan lain di bawahnya, dikirim satu jam lalu, isinya hanya stiker kucing yang mengintip dari balik tembok.', '', 15151, 0, 0, 0, 0, 10, '', 0, ''),
(15151, 15151, 'EV1202_CH', '', '', '', 0, 1, 0, 0, 0, 10, '', 0, ''),
-- Cabang A: Balas satu pesan
(15152, 15152, 'EV1202_A1', '', 'Aku membuka pesan teratas. Mengetik, menghapus, mengetik lagi. Yang akhirnya terkirim pendek sekali.', '', 15153, 0, 0, 0, 0, 10, '', 0, ''),
(15153, 15153, 'EV1202_A2', 'Devano (WeChat)', 'masih. cuma capek.', '', 15154, 0, 0, 0, 0, 10, '', 0, ''),
(15154, 15154, 'EV1202_A3', '', 'Aku menaruh ponsel sebelum balasannya datang. Tapi aku tidak membaliknya.', '', 0, 0, 0, 0, 0, 10, '', 0, ''),
-- Cabang B: Balikkan ponsel
(15155, 15155, 'EV1202_B1', '', 'Layar menghadap meja. Cahayanya masih terlihat di sela-sela, setiap kali ada yang masuk. Aku menghitungnya sampai berhenti peduli berapa.', '', 0, 0, 0, 0, 0, 10, '', 0, '');

INSERT INTO tbl_dialogue_options (
    option_id, dialogue_id, node_id, option_text, next_dialogue_id, next_node_id,
    target_npc_id, stat_gain_guanxi_npc_id, delta_guanxi, effect_guanxi, stat_gain_guanxi_amount,
    delta_etiq, effect_etiquette, stat_gain_etiquette,
    delta_lang, effect_language, stat_gain_language,
    delta_mh, effect_mental,
    set_flag_key, set_flag_name, set_flag_value, set_flag_val, condition_expr, action_code
) VALUES
-- Pilihan 1203 Sakit (node 15105)
(15101, 15105, 15105, 'Minum obat dari rumah, langsung tidur', 15106, 15106, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 's1203_obat_rumah', 's1203_obat_rumah', 1, 1, '', ''),
(15102, 15105, 15105, 'Cari tahu cara izin kuliah besok', 15108, 15108, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 's1203_cari_izin', 's1203_cari_izin', 1, 1, '', ''),
(15103, 15105, 15105, 'Kabari Edelweiss', 15111, 15111, 104, 104, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 's1203_kabari_edelweiss', 's1203_kabari_edelweiss', 1, 1, 'GX:104 >= @companion_min_guanxi', 'RESET_DS:104'),

-- Pilihan 1201 Homesick (node 15125)
(15121, 15125, 15125, 'Video call sekarang', 15126, 15126, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 's1201_videocall', 's1201_videocall', 1, 1, '', 'APPLY_ACTIVITY:PU-04'),
(15122, 15125, 15125, 'Balas teks', 15130, 15130, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 's1201_teks', 's1201_teks', 1, 1, '', ''),
(15123, 15125, 15125, 'Taruh ponsel', 15133, 15133, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 's1201_diam', 's1201_diam', 1, 1, '', ''),

-- Pilihan 1202 Menarik Diri (node 15151)
(15141, 15151, 15151, 'Balas satu pesan', 15152, 15152, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 's1202_balas', 's1202_balas', 1, 1, '', 'APPLY_ACTIVITY:SO-02:npc=TOP_KNOWN_PEER'),
(15142, 15151, 15151, 'Balikkan ponsel', 15155, 15155, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 's1202_balik', 's1202_balik', 1, 1, '', '');

-- ==================== REGISTRASI EVENT 1201-1203 DI tbl_events ====================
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
(1203, 'Status Onset: Sakit', NULL, 1, 60, 'Any', 'Any',
 0, 0, 0, 100, 0, 100, 0, 0,
 0, 0, 0, NULL,
 NULL, 1, 75, 15100, 1, 0,
 'EV1203_ONSET_SAKIT', 1, 60, 'Any', 0,
 0, 0, NULL, 1,
 15100, 0, 0,
 'STATUS_ONSET', 'Sick', 'FIRST_FULL_THEN_TOAST', 0,
 'Badanmu drop lagi (Sakit). Besok pagi pilih cara izin kuliah, atau berobat ke klinik.',
 NULL, '', 0, 'STATUS:Sick',
 '', '', 1),

(1201, 'Status Onset: Homesick', NULL, 1, 60, 'Malam', 'Any',
 0, 0, 0, 100, 0, 100, 0, 0,
 0, 0, 0, NULL,
 NULL, 1, 74, 15120, 1, 0,
 'EV1201_ONSET_HOMESICK', 1, 60, 'Evening', 0,
 0, 0, NULL, 1,
 15120, 0, 0,
 'STATUS_ONSET', 'Homesick', 'FIRST_FULL_THEN_TOAST', 0,
 'Rindu rumah (Homesick). Video Call Keluarga bisa memulihkan Mental malam ini.',
 NULL, '', 0, 'DAY != 5 && STATUS:Homesick',
 '', '', 1),

(1202, 'Status Onset: Menarik Diri', NULL, 1, 60, 'Any', 'Any',
 0, 0, 0, 100, 0, 100, 0, 0,
 0, 0, 0, NULL,
 NULL, 1, 73, 15140, 1, 0,
 'EV1202_ONSET_WITHDRAWN', 1, 60, 'Any', 0,
 0, 0, NULL, 1,
 15140, 0, 0,
 'STATUS_ONSET', 'Withdrawn', 'FIRST_FULL_THEN_TOAST', 0,
 'Kamu menarik diri. Aktivitas sosial terkunci kecuali Sapa Duluan via WeChat.',
 NULL, '', 0, 'STATUS:Withdrawn',
 '', '', 1);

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
(1203, 'EV1203_ONSET_SAKIT', 'Status Onset: Sakit', 75, 1, 60, 'Any', 0,
 0, 0, 0, 0, 100, 0, 100, 0, 0, 0, 0, -1, NULL, NULL,
 15100, 0, 1, 0, 0,
 'STATUS_ONSET', 'Sick', 'FIRST_FULL_THEN_TOAST', 0,
 'Badanmu drop lagi (Sakit). Besok pagi pilih cara izin kuliah, atau berobat ke klinik.',
 NULL, '', 0, 'STATUS:Sick', '', '', 1),

(1201, 'EV1201_ONSET_HOMESICK', 'Status Onset: Homesick', 74, 1, 60, 'Malam', 0,
 0, 0, 0, 0, 100, 0, 100, 0, 0, 0, 0, -1, NULL, NULL,
 15120, 0, 1, 0, 0,
 'STATUS_ONSET', 'Homesick', 'FIRST_FULL_THEN_TOAST', 0,
 'Rindu rumah (Homesick). Video Call Keluarga bisa memulihkan Mental malam ini.',
 NULL, '', 0, 'DAY != 5 && STATUS:Homesick', '', '', 1),

(1202, 'EV1202_ONSET_WITHDRAWN', 'Status Onset: Menarik Diri', 73, 1, 60, 'Any', 0,
 0, 0, 0, 0, 100, 0, 100, 0, 0, 0, 0, -1, NULL, NULL,
 15140, 0, 1, 0, 0,
 'STATUS_ONSET', 'Withdrawn', 'FIRST_FULL_THEN_TOAST', 0,
 'Kamu menarik diri. Aktivitas sosial terkunci kecuali Sapa Duluan via WeChat.',
 NULL, '', 0, 'STATUS:Withdrawn', '', '', 1);
