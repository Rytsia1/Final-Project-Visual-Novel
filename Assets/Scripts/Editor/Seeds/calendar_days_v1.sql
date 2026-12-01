-- ============================================================================
-- Seed Kalender Hari 60 Hari (tbl_calendar_days) — Zhongqiu & 调休 (Tiaoxiu)
-- Sumber: Assets/AgentDocs/Events/ev144x_tiaoxiu.md Bagian 0
-- Hari 1 = Senin 2026-09-14 s.d. Hari 60 = Kamis 2026-11-12
-- Total hari kerja: 40 (dari sebelumnya 44: -6 libur nasional, +2 masuk pengganti)
-- Idempoten: INSERT OR REPLACE + UPDATE day_type Event 107.
-- ============================================================================

INSERT OR REPLACE INTO tbl_calendar_days (day, date, weekday, is_workday, day_kind, note) VALUES
(1,  '2026-09-14', 'Senin',  1, 'normal', ''),
(2,  '2026-09-15', 'Selasa', 1, 'normal', ''),
(3,  '2026-09-16', 'Rabu',   1, 'normal', ''),
(4,  '2026-09-17', 'Kamis',  1, 'normal', ''),
(5,  '2026-09-18', 'Jumat',  1, 'normal', ''),
(6,  '2026-09-19', 'Sabtu',  0, 'normal', ''),
(7,  '2026-09-20', 'Minggu', 1, 'masuk_pengganti', '调休: ganti libur Hari Nasional'),
(8,  '2026-09-21', 'Senin',  1, 'normal', ''),
(9,  '2026-09-22', 'Selasa', 1, 'normal', ''),
(10, '2026-09-23', 'Rabu',   1, 'normal', ''),
(11, '2026-09-24', 'Kamis',  1, 'normal', ''),
(12, '2026-09-25', 'Jumat',  0, 'libur_zhongqiu', 'Zhongqiu: libur tersembunyi 25-27 Sep'),
(13, '2026-09-26', 'Sabtu',  0, 'normal', 'Akhir pekan Zhongqiu'),
(14, '2026-09-27', 'Minggu', 0, 'normal', 'Akhir pekan Zhongqiu'),
(15, '2026-09-28', 'Senin',  1, 'normal', ''),
(16, '2026-09-29', 'Selasa', 1, 'normal', ''),
(17, '2026-09-30', 'Rabu',   1, 'normal', ''),
(18, '2026-10-01', 'Kamis',  0, 'libur_nasional', 'Hari Nasional Tiongkok 1-7 Okt'),
(19, '2026-10-02', 'Jumat',  0, 'libur_nasional', 'Hari Nasional Tiongkok'),
(20, '2026-10-03', 'Sabtu',  0, 'libur_nasional', 'Hari Nasional Tiongkok'),
(21, '2026-10-04', 'Minggu', 0, 'libur_nasional', 'Hari Nasional Tiongkok'),
(22, '2026-10-05', 'Senin',  0, 'libur_nasional', 'Hari Nasional Tiongkok'),
(23, '2026-10-06', 'Selasa', 0, 'libur_nasional', 'Hari Nasional Tiongkok'),
(24, '2026-10-07', 'Rabu',   0, 'libur_nasional', 'Hari Nasional Tiongkok (jendela UTS mulai sesuai T1)'),
(25, '2026-10-08', 'Kamis',  1, 'normal', ''),
(26, '2026-10-09', 'Jumat',  1, 'normal', ''),
(27, '2026-10-10', 'Sabtu',  1, 'masuk_pengganti', '调休: ganti libur Hari Nasional'),
(28, '2026-10-11', 'Minggu', 0, 'normal', ''),
(29, '2026-10-12', 'Senin',  1, 'normal', ''),
(30, '2026-10-13', 'Selasa', 1, 'normal', 'Evaluasi Tengah Semester (UTS)'),
(31, '2026-10-14', 'Rabu',   1, 'normal', ''),
(32, '2026-10-15', 'Kamis',  1, 'normal', ''),
(33, '2026-10-16', 'Jumat',  1, 'normal', ''),
(34, '2026-10-17', 'Sabtu',  0, 'normal', ''),
(35, '2026-10-18', 'Minggu', 0, 'normal', ''),
(36, '2026-10-19', 'Senin',  1, 'normal', ''),
(37, '2026-10-20', 'Selasa', 1, 'normal', ''),
(38, '2026-10-21', 'Rabu',   1, 'normal', ''),
(39, '2026-10-22', 'Kamis',  1, 'normal', ''),
(40, '2026-10-23', 'Jumat',  1, 'normal', ''),
(41, '2026-10-24', 'Sabtu',  0, 'normal', ''),
(42, '2026-10-25', 'Minggu', 0, 'normal', ''),
(43, '2026-10-26', 'Senin',  1, 'normal', ''),
(44, '2026-10-27', 'Selasa', 1, 'normal', ''),
(45, '2026-10-28', 'Rabu',   1, 'normal', 'Open House Lab IT'),
(46, '2026-10-29', 'Kamis',  1, 'normal', ''),
(47, '2026-10-30', 'Jumat',  1, 'normal', ''),
(48, '2026-10-31', 'Sabtu',  0, 'normal', ''),
(49, '2026-11-01', 'Minggu', 0, 'normal', ''),
(50, '2026-11-02', 'Senin',  1, 'normal', ''),
(51, '2026-11-03', 'Selasa', 1, 'normal', ''),
(52, '2026-11-04', 'Rabu',   1, 'normal', ''),
(53, '2026-11-05', 'Kamis',  1, 'normal', ''),
(54, '2026-11-06', 'Jumat',  1, 'normal', ''),
(55, '2026-11-07', 'Sabtu',  0, 'normal', ''),
(56, '2026-11-08', 'Minggu', 0, 'normal', ''),
(57, '2026-11-09', 'Senin',  1, 'normal', ''),
(58, '2026-11-10', 'Selasa', 1, 'normal', ''),
(59, '2026-11-11', 'Rabu',   1, 'normal', ''),
(60, '2026-11-12', 'Kamis',  1, 'normal', 'Evaluasi Akhir Semester');

-- Event 107 (Hari 7 Siang) sebelumnya memakai day_type = 'Weekend'.
-- Karena Hari 7 kini menjadi hari masuk pengganti (is_workday = 1), ubah ke 'Any'.
UPDATE tbl_events SET day_type = 'Any' WHERE event_id = 107;
UPDATE tbl_game_events SET day_type = 0 WHERE event_id = 107;
