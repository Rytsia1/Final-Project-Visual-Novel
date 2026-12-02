-- ============================================================================
-- Seed Event & Node Dialog Fallback untuk Aktivitas Survei v1
-- Rentang node_id: 11000-11099 (tidak bentrok dengan 1000-10999 yang sudah ada)
-- Rentang event_id: 1101+ (tidak bentrok dengan 1-1050 di tbl_events)
-- Idempoten: menggunakan INSERT OR REPLACE. Node 11010-11012 ditimpa naskah
-- penuh oleh ev130x_gagal_bahasa_v1.sql dan Event 1101 dinonaktifkan oleh
-- event_engine_v1.sql pada urutan migrasi standar.
-- ============================================================================

INSERT OR REPLACE INTO tbl_dialogue_nodes (
    node_id, npc_id, speaker_name, dialogue_text, req_language, req_etiquette, dialogue_code
) VALUES
(11001, 104, 'Edelweiss',
 'Hei Devano, jangan lupa urus izin tinggal di kantor mahasiswa internasional sebelum akhir Hari ke-7 ya! Kalau Bahasa Mandarinmu belum cukup, ajak teman yang sudah akrab untuk menemanimu.',
 0, 0, 'EVT_UR01_REMINDER'),

(11002, 101, 'Xiang Bai',
 'Devano, kantor urusan mahasiswa internasional baru saja menghubungi saya. Administrasi izin tinggalmu melewati tenggat Hari ke-7. Segera selesaikan minggu ini juga.',
 0, 0, 'EVT_UR01_LATE_WARN'),

(11003, 0, 'Sistem',
 'Urusan izin tinggal belum berhasil diselesaikan karena kendala bahasa di loket. Tenagamu terkuras dan kamu perlu mengulang di hari lain dengan kemampuan Mandarin yang lebih baik atau bersama teman.',
 0, 0, 'EVT_UR01_FAIL'),

(11010, 0, 'Sistem',
 'Salah menu! Karena keterbatasan Mandarin, pesanan makanan halalmu tertukar dengan hidangan non-halal. Mental Health menurun.',
 0, 0, 'EVT_SALAH_MENU'),

(11011, 0, 'Sistem',
 'Paket kuaidi masih tertahan di loket pengambilan karena kamu belum memahami instruksi aplikasi atau bahasa petugas. Mental Health menurun.',
 0, 0, 'EVT_UR03_FAIL'),

(11012, 0, 'Sistem',
 'Di klinik kampus, kamu kesulitan menjelaskan gejala kepada dokter karena kendala bahasa. Pemulihan fisik terbatas dan kondisi Sakit masih bertahan satu hari lagi.',
 0, 0, 'EVT_UR04_FAIL'),

(11020, 101, 'Xiang Bai (Tongxin)',
 'Pesan Tongxin telah dikirim ke Dosen Xiang Bai.',
 0, 0, 'EVT_WECHAT_LAOSHI_SENT');

-- Event pengingat wajib minggu 1 (UR-01 Izin Tinggal) di tbl_events (otoritatif)
-- Hanya muncul di hari 1-7 selama flag ur01_admin_done belum diset (>= 1), tidak menghalangi event hari 1 prioritas tinggi.
INSERT OR REPLACE INTO tbl_events (
    event_id, event_title, npc_id, min_day, max_day, time_block, day_type,
    min_lang, min_etiq, min_mh, max_mh, min_ph, max_ph, min_theory, min_practice,
    min_guanxi, min_affection_state, min_rumor_level, prereq_event_id,
    req_flag_name, req_flag_val, priority, start_node_id, is_repeatable, is_completed,
    fail_language_node_id, fail_mianzi_node_id
) VALUES (
    1101, 'Pengingat Izin Tinggal (UR-01)', 104, 2, 7, 'Pagi', 'Workday',
    0, 0, 0, 100, 0, 100, 0, 0,
    0, 0, 0, NULL,
    NULL, 1, 55, 11001, 0, 0,
    0, 0
);

