-- =============================================================================
-- Kalibrasi Fase 7f: Menyesuaikan hadiah stat opsi event placeholder lama (Fase 2)
-- dari skala 28 hari (+15/+20 AT/AP, +25 MH, +5 LP) ke skala seimbang 60 hari
-- agar tidak menggeser kurva balancing keempat arketipe di 05_BALANCING_DAN_VERIFIKASI.md.
-- Semua UPDATE bersifat idempoten dan tidak mengubah invariant 05.
-- =============================================================================

-- Event 6: Festival Budaya Musim Gugur (H15)
UPDATE tbl_dialogue_options
SET delta_ph = -5, delta_mh = 4, delta_theory = 0, delta_practice = 0, delta_lang = 1, delta_etiq = 3
WHERE option_id = 3041;

-- Event 7: Open House Laboratorium IT (H45)
UPDATE tbl_dialogue_options
SET delta_ph = -5, delta_mh = 5, delta_theory = 3, delta_practice = 4, delta_lang = 0, delta_etiq = 2, delta_guanxi = 10
WHERE option_id = 3051;

-- Event 8: Belajar Bersama Li Haoran
UPDATE tbl_dialogue_options
SET delta_ph = -5, delta_mh = 5, delta_theory = 1, delta_practice = 2, delta_guanxi = 8
WHERE option_id = 3061;

UPDATE tbl_dialogue_options
SET delta_ph = 0, delta_mh = 2, delta_theory = 1, delta_practice = 0
WHERE option_id = 3062;

-- Event 9: Tawaran Riset Dosen Xiang Bai
UPDATE tbl_dialogue_options
SET delta_ph = -5, delta_mh = -5, delta_theory = 2, delta_practice = 2, delta_lang = 0, delta_etiq = 3, delta_guanxi = 10
WHERE option_id = 3071;

-- Penyesuaian 05-allowed Fase 7f (SO-04 AT/AP, AK-05 AT/AP, late_recover_mh, pass_practice)
UPDATE tbl_activities
SET delta_theory = 1, delta_practice = 2
WHERE activity_code = 'SO-04';

UPDATE tbl_activities
SET delta_theory = 3, delta_practice = 6
WHERE activity_code = 'AK-05';

UPDATE tbl_balance_config SET value = 1 WHERE config_key = 'late_recover_mh';
UPDATE tbl_balance_config SET value = 52 WHERE config_key = 'pass_practice';

-- Event 10: Glitch Seni Multimedia Yang Mei
UPDATE tbl_dialogue_options
SET delta_ph = -5, delta_mh = 5, delta_theory = 0, delta_practice = 3, delta_etiq = 2, delta_guanxi = 10
WHERE option_id = 3081;

-- Event 1002 & 1003: Baozi Hangat & Badai Perpustakaan
UPDATE tbl_dialogue_options
SET delta_theory = 2
WHERE option_id IN (7501, 7502);

UPDATE tbl_dialogue_options
SET delta_theory = 2, delta_etiq = 3, delta_guanxi = 10
WHERE option_id = 7511;
