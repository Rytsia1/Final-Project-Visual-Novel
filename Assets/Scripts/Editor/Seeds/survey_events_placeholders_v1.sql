-- ============================================================================
-- Seed Event & Node Dialog Placeholder [TODO-NARASI] untuk Aktivitas Survei v1
-- Rentang node_id: 11000-11099 (tidak bentrok dengan 1000-10999 yang sudah ada)
-- Rentang event_id: 1101+ (tidak bentrok dengan 1-1050 di tbl_events)
-- Idempoten: menggunakan INSERT OR REPLACE.
-- ============================================================================

INSERT OR REPLACE INTO tbl_dialogue_nodes (
    node_id, npc_id, speaker_name, dialogue_text, req_language, req_etiquette, dialogue_code
) VALUES
(11001, 104, 'Edelweiss',
 '[TODO-NARASI] Hei Devano, jangan lupa urus izin tinggal / administrasi imigrasi (UR-01) sebelum akhir Hari ke-7 ya! Kalau Bahasa Mandarinmu belum sampai ambang, ajak rekan dengan Guanxi >= 30 untuk menemanimu.',
 0, 0, 'EVT_UR01_REMINDER'),

(11002, 101, 'Xiang Bai',
 '[TODO-NARASI] Devano, kantor urusan mahasiswa internasional baru saja menghubungi saya. Administrasi izin tinggalmu melewati tenggat Hari ke-7. Segera selesaikan minggu ini juga.',
 0, 0, 'EVT_UR01_LATE_WARN'),

(11003, 0, 'Sistem',
 '[TODO-NARASI] Urusan administrasi dan izin tinggal belum berhasil diselesaikan karena kendala bahasa di loket. Kamu kehilangan tenaga dan harus mengulang di hari lain (coba tingkatkan Bahasa atau ajak pendamping Guanxi >= 30).',
 0, 0, 'EVT_UR01_FAIL'),

(11010, 0, 'Sistem',
 '[TODO-NARASI] Salah menu! Karena keterbatasan Mandarin, pesanan makanan halalmu tertukar dengan hidangan non-halal (cerita responden R10: pesan rice bowl ayam, dapat braised pork). Mental Health turun.',
 0, 0, 'EVT_SALAH_MENU'),

(11011, 0, 'Sistem',
 '[TODO-NARASI] Paket kuaidi masih tertahan di loket pengambilan karena kamu belum memahami instruksi aplikasi atau bahasa petugas. Mental Health turun.',
 0, 0, 'EVT_UR03_FAIL'),

(11012, 0, 'Sistem',
 '[TODO-NARASI] Di klinik kampus, kamu kesulitan menjelaskan gejala kepada dokter karena kendala bahasa. Pemulihan fisik terbatas dan kondisi Sakit masih bertahan satu hari lagi.',
 0, 0, 'EVT_UR04_FAIL'),

(11020, 101, 'Xiang Bai (WeChat)',
 '[TODO-NARASI] Pesan WeChat telah dikirim ke Dosen Xiang Bai.',
 0, 0, 'EVT_WECHAT_LAOSHI_SENT');

-- Event pengingat wajib minggu 1 (UR-01 Izin Tinggal) di tbl_events (otoritatif)
-- Hanya muncul di hari 1-7 selama flag ur01_admin_done belum diset (>= 1), tidak menghalangi event hari 1 prioritas tinggi.
INSERT OR REPLACE INTO tbl_events (
    event_id, event_title, npc_id, min_day, max_day, time_block, day_type,
    min_lang, min_etiq, min_mh, max_mh, min_ph, max_ph, min_theory, min_practice,
    min_guanxi, min_affection_state, min_rumor_level, prereq_event_id,
    req_flag_name, req_flag_val, priority, start_node_id, is_repeatable, is_completed,
    event_name, day_trigger, day_end, time_slot, is_workday,
    required_language, required_etiquette, required_flag_key, required_flag_value,
    start_dialogue_id, fail_language_node_id, fail_mianzi_node_id
) VALUES (
    1101, 'Pengingat Izin Tinggal (UR-01)', 104, 2, 7, 'Pagi', 'Workday',
    0, 0, 0, 100, 0, 100, 0, 0,
    0, 0, 0, NULL,
    NULL, 1, 55, 11001, 0, 0,
    'EVT_UR01_WEEK1_REMINDER', 2, 7, 'Morning', 1,
    0, 0, NULL, 1,
    11001, 0, 0
);

-- Cermin kompatibilitas ke tbl_game_events (legacy mirror untuk SaveManager)
INSERT OR REPLACE INTO tbl_game_events (
    event_id, event_code, event_name, priority, start_day, end_day, time_block, day_type,
    req_npc_id, req_min_affection_state, req_min_guanxi, req_min_ph, req_max_ph,
    req_min_mh, req_max_mh, req_min_acad_theory, req_min_acad_practice,
    req_min_lang, req_min_etiquette, req_rumor_level, req_flags, set_flags,
    dialogue_node_id, prereq_event_id, is_repeatable, is_completed, cost_time_block
) VALUES (
    1101, 'EVT_UR01_WEEK1_REMINDER', 'Pengingat Izin Tinggal (UR-01)', 55, 2, 7, 'Pagi', 1,
    104, 0, 0, 0, 100,
    0, 100, 0, 0,
    0, 0, -1, NULL, 'ur01_reminded',
    11001, 0, 0, 0, 0
);
