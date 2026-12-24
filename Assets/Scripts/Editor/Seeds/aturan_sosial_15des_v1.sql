-- ============================================================================
-- Seed Aturan Sosial Bab 3 revisi 15 Des 2026
-- Persamaan 3.2 (Loneliness), Persamaan 3.3 (Rumor Contribution), Tabel 3.5-3.7, Tabel 3.11.
-- Idempoten. HARUS dijalankan SETELAH activities_v1.sql dan balance_config_v1.sql,
-- karena kedua seed itu menulis ulang nilai yang di-deprecate di sini.
-- ============================================================================

-- 1. Key konfigurasi baru
INSERT OR REPLACE INTO tbl_balance_config (config_key, value, source, notes) VALUES
('so02_effective_ds_min', 3,   'Bab 3, revisi 15 Des 2026', 'SO-02 efektif hanya bila DS >= nilai ini (hari penuh tanpa kontak)'),
('so02_guanxi_cap',       25,  'Bab 3, revisi 15 Des 2026', 'SO-02 efektif menambah Guanxi +5 tetapi tidak melewati batas ini; tidak menurunkan GX di atasnya'),
('ln_daily_change',       5,   'Bab 3, revisi 15 Des 2026', 'R pada Persamaan 3.2: LN +R bila NPC hadir tanpa kontak, LN -R bila kontak tidak langsung sah; berlaku untuk semua NPC (menggantikan base_decay_rate)'),
('ln_rumor',              90,  'Bab 3, revisi 15 Des 2026', 'LN >= 90 (dicek setelah LN hari itu diperbarui): rumor_contribution +rc_daily_gain/hari'),
('rc_daily_gain',         5,   'Bab 3, revisi 15 Des 2026', 'Kenaikan rumor_contribution per hari selama LN >= ln_rumor (menggantikan ln_rumor_per_day)'),
('rumor_level2_rc',       40,  'Bab 3, revisi 15 Des 2026', 'RC tertinggi 40-99 -> level rumor 2 (RC 1-39 -> level 1, 0 -> level 0)'),
('rumor_level3_rc',       100, 'Bab 3, revisi 15 Des 2026', 'RC tertinggi 100 -> level rumor 3 / ledakan (menggantikan rumor_level3_value)'),
('rumor_explode_once',    1,   'Bab 3, revisi 15 Des 2026', '1 = ledakan rumor hanya sekali per permainan; sesudahnya level maksimal 2'),
('rc_reduce_talk',        15,  'Bab 3, revisi 15 Des 2026', 'Tabel 3.7 Berbicara singkat di kampus (SO-08)'),
('rc_reduce_phone',       20,  'Bab 3, revisi 15 Des 2026', 'Tabel 3.7 Telepon malam 15 menit; tanpa tatap muka, tidak mengubah LN/DS (SO-09)'),
('rc_reduce_meal',        30,  'Bab 3, revisi 15 Des 2026', 'Tabel 3.7 Mengajak makan siang (SO-01)'),
('rc_reduce_help',        50,  'Bab 3, revisi 15 Des 2026', 'Tabel 3.7 Membantu tugas NPC (SO-04, hanya bila CE >= rc_reduce_help_min_ce)'),
('rc_reduce_help_min_ce', 40,  'Bab 3, revisi 15 Des 2026', 'CE minimum agar SO-04 memberi reduksi RC'),
-- Angka Tabel 3.6 / 3.11 yang sebelumnya tertulis langsung di kode
('rumor_explode_gx_penalty',       -15, 'Bab 3, revisi 15 Des 2026', 'Tabel 3.6 ledakan: Guanxi semua NPC dikenal'),
('rumor_explode_mh_penalty',       -10, 'Bab 3, revisi 15 Des 2026', 'Tabel 3.6 ledakan: MH saat dosen memanggil (event 1 / node 3001)'),
('rumor_explode_social_lock_days', 3,   'Bab 3, revisi 15 Des 2026', 'Tabel 3.6 ledakan: jumlah hari setelah ledakan tanpa NPC yang mau diajak bicara (SO-01..SO-09 terkunci)'),
('ending_g_min_guanxi',            50,  'Bab 3, revisi 15 Des 2026', 'Tabel 3.11: G = jumlah NPC dikenal dengan Guanxi >= nilai ini'),
('ending_e1_min_g',                2,   'Bab 3, revisi 15 Des 2026', 'Tabel 3.11: E1 butuh G >= nilai ini'),
('ending_e1_min_j',                3,   'Bab 3, revisi 15 Des 2026', 'Tabel 3.11: E1 butuh J (janji ditepati - diingkari) >= nilai ini'),
('ending_e1_max_rumor',            1,   'Bab 3, revisi 15 Des 2026', 'Tabel 3.11: E1 butuh R <= nilai ini'),
('ending_e3_min_rumor',            2,   'Bab 3, revisi 15 Des 2026', 'Tabel 3.11: E3 bila R >= nilai ini (atau G = 0)');

-- 1b. Efek rumor level 1-2 (Tabel 3.6)
INSERT OR REPLACE INTO tbl_balance_config (config_key, value, source, notes) VALUES
('rumor_level1_gx_daily',       -1,  'Bab 3, revisi 22 Des 2026', 'Tabel 3.6: Guanxi semua NPC dikenal per hari di level 1 dan level 2 (tidak ditumpuk; minimum 0)'),
('rumor_level2_ph_daily',       -1,  'Bab 3, revisi 22 Des 2026', 'Tabel 3.6: PH per hari di level 2'),
('rumor_level2_mh_daily',       -1,  'Bab 3, revisi 22 Des 2026', 'Tabel 3.6: MH per hari di level 2'),
('rumor_level2_social_ce_mult', 0.5, 'Bab 3, revisi 22 Des 2026', 'Tabel 3.6: pengali gain CE positif dari aktivitas sosial saat level rumor >= 2'),
('rumor_level2_event_gx_lock',  20,  'Bab 3, revisi 22 Des 2026', 'Tabel 3.6: saat level rumor >= 2, event dengan min_guanxi >= nilai ini terkunci (kecuali ST-MS dan fallback fb_*)');

-- 2. Key lama yang tidak dibaca kode lagi
UPDATE tbl_balance_config SET notes = 'DEPRECATED (Bab 3, revisi 15 Des 2026): level rumor kini dari RC tertinggi (rumor_level2_rc / rumor_level3_rc). Tidak dibaca kode.' WHERE config_key IN ('rumor_level1_ln', 'rumor_level2_ln');
UPDATE tbl_balance_config SET notes = 'DEPRECATED (Bab 3, revisi 15 Des 2026): digantikan rumor_level3_rc. Tidak dibaca kode.' WHERE config_key = 'rumor_level3_value';
UPDATE tbl_balance_config SET notes = 'DEPRECATED (Bab 3, revisi 15 Des 2026): digantikan rc_daily_gain. Tidak dibaca kode.' WHERE config_key = 'ln_rumor_per_day';
UPDATE tbl_balance_config SET notes = 'DEPRECATED (Bab 3, revisi 15 Des 2026): SO-04 tatap muka kini membuat LN = 0; ambang CE pindah ke rc_reduce_help_min_ce. Tidak dibaca kode.' WHERE config_key IN ('so04_high_ce_threshold', 'so04_high_ce_ln_reduce');

-- 3. loneliness_reduction tidak dipakai lagi untuk LN (Persamaan 3.2 memakai kasus tatap muka / tidak langsung / hadir / AWAY)
UPDATE tbl_activities SET loneliness_reduction = 0 WHERE loneliness_reduction <> 0;
UPDATE tbl_activities SET description = 'Belajar bersama atau membantu tugas rekan (pilih AT/AP). Bila Etika >= 40, membantu tugas juga meredam rumor (Rumor Contribution -50).' WHERE activity_code = 'SO-04';
UPDATE tbl_activities SET description = 'Aksi cepat menyapa NPC lewat Tongxin (1x/NPC/hari, tanpa memakai blok waktu). Hanya berefek bila sudah 3 hari tanpa kontak: Guanxi +5 (maks. 25) dan kesepian berkurang. Menyapa Dosen Xiang Bai dikenai cek etika Tongxin.' WHERE activity_code = 'SO-02';

-- 3b. Dua tindakan reduksi rumor Tabel 3.7 (22 Des 2026). Besar reduksi: rc_reduce_talk dan rc_reduce_phone.
--     Buku tidak memberi angka stat/Guanxi, jadi biayanya hanya 1 slot waktu.
INSERT OR REPLACE INTO tbl_activities
    (activity_code, activity_name, category, allowed_blocks, day_type, slots_used, guanxi_target, is_social, is_survey_derived, survey_ref, description, sort_order, is_enabled)
VALUES
('SO-08', 'Berbicara Singkat di Kampus', 'Sosial', 'Siang', 'Any', 1, 'chosen', 1, 0, 'Tabel 3.7',
 'Menemui seseorang sebentar di kampus untuk meluruskan kabar. Meredam rumor dari orang itu dan dihitung sebagai tatap muka.', 180, 1),
('SO-09', 'Telepon Malam (15 Menit)', 'Sosial', 'Malam', 'Any', 1, 'chosen', 1, 0, 'Tabel 3.7',
 'Menelepon teman untuk meredam rumor. Bukan tatap muka, jadi kesepiannya tidak berkurang. Tidak untuk dosen.', 185, 1);

-- 4. Tiga ending Tabel 3.11 (Opsi A). Ending per NPC lama menjadi sumber epilog; teks lama disimpan
--    di Assets/AgentDocs/catatan_ending_lama_15des.md. Node 8101-8602 dibiarkan di tbl_dialogue_nodes.
--    Sejak 24 Des 2026 ending dan epilog memakai naskah ST-MS5B (st_ms5b_epilog_v1.sql); node 8701-8743 tidak dipakai lagi.
INSERT OR REPLACE INTO tbl_dialogue_nodes (node_id, npc_id, speaker_name, dialogue_text, next_dialogue_id, has_options) VALUES
(8701, 0, 'Narator', '[ENDING E1 – Dài Wénnuò]', 0, 0),
(8702, 0, 'Narator', '[ENDING E2 – Tamu yang Sopan]', 0, 0),
(8703, 0, 'Narator', '[ENDING E3 – Orang Asing]', 0, 0),
(8711, 101, 'Narator', '[EPILOG XB – tuntas]', 0, 0),
(8712, 101, 'Narator', '[EPILOG XB – sebagian]', 0, 0),
(8713, 101, 'Narator', '[EPILOG XB – terlewat]', 0, 0),
(8721, 102, 'Narator', '[EPILOG LH – tuntas]', 0, 0),
(8722, 102, 'Narator', '[EPILOG LH – sebagian]', 0, 0),
(8723, 102, 'Narator', '[EPILOG LH – terlewat]', 0, 0),
(8731, 103, 'Narator', '[EPILOG YM – tuntas]', 0, 0),
(8732, 103, 'Narator', '[EPILOG YM – sebagian]', 0, 0),
(8733, 103, 'Narator', '[EPILOG YM – terlewat]', 0, 0),
(8741, 104, 'Narator', '[EPILOG EA – tuntas]', 0, 0),
(8742, 104, 'Narator', '[EPILOG EA – sebagian]', 0, 0),
(8743, 104, 'Narator', '[EPILOG EA – terlewat]', 0, 0);

DELETE FROM tbl_endings;
INSERT INTO tbl_endings (ending_code, ending_title, npc_id, start_node_id, description) VALUES
('END_E1', 'Dài Wénnuò', NULL, 17507, 'Tabel 3.11: G >= 2 dan J >= 3 dan R <= 1 dan rumor tidak pernah meledak dan lulus UAS.'),
('END_E2', 'Tamu yang Sopan', NULL, 17553, 'Tabel 3.11: selain E1 dan E3.'),
('END_E3', 'Orang Asing', NULL, 17573, 'Tabel 3.11: R >= 2 atau G = 0.');

CREATE TABLE IF NOT EXISTS tbl_epilogues (
    epilogue_id INTEGER PRIMARY KEY AUTOINCREMENT,
    npc_id INTEGER NOT NULL,
    arc_status TEXT NOT NULL,            -- TUNTAS | SEBAGIAN | TERLEWAT
    source_ending_code TEXT,             -- ending per NPC lama yang menjadi sumber teks
    start_node_id INTEGER NOT NULL,
    UNIQUE (npc_id, arc_status)
);

INSERT OR REPLACE INTO tbl_epilogues (npc_id, arc_status, source_ending_code, start_node_id) VALUES
(101, 'TUNTAS', 'END_XIANG_BAI', 19100), (101, 'SEBAGIAN', 'END_XIANG_BAI', 19118), (101, 'TERLEWAT', 'END_XIANG_BAI', 19128),
(102, 'TUNTAS', 'END_LI_HAORAN', 19138), (102, 'SEBAGIAN', 'END_LI_HAORAN', 19158), (102, 'TERLEWAT', 'END_LI_HAORAN', 19167),
(103, 'TUNTAS', 'END_YANG_MEI',  19174), (103, 'SEBAGIAN', 'END_YANG_MEI',  19204), (103, 'TERLEWAT', 'END_YANG_MEI',  19215),
(104, 'TUNTAS', 'END_EDELWEISS', 19220), (104, 'SEBAGIAN', 'END_EDELWEISS', 19263), (104, 'TERLEWAT', 'END_EDELWEISS', 19276);

-- ---------------------------------------------------------------------------
-- Keputusan 20 Des 2026: minor event tidak memakan jatah event_max_per_trigger
-- (kolom counts_toward_cap ditambahkan oleh DatabaseManager.ApplySaveSchemaTo, default 1)
-- ---------------------------------------------------------------------------
UPDATE tbl_events SET counts_toward_cap = 0 WHERE event_id BETWEEN 1460 AND 1466 OR event_id BETWEEN 1470 AND 1483;
