-- ============================================================================
-- Seed Migrasi Kolom Event Engine v1 (Fase 7a / 7b / 7d)
-- Memindahkan kasus khusus hardcode if (e.eventId == ...) di EventManager.cs
-- ke kolom deklaratif tbl_events (dan cermin tbl_game_events), menyelaraskan
-- prioritas & event lama yang bentrok (07_EVENT.md 6.3, 6.5, 6.6), serta
-- menyiapkan status awal Yang Mei (103) belum dikenal sebelum Hari 4.
-- Idempoten: seluruh pernyataan berupa UPDATE deterministik.
-- ============================================================================

-- 1. Pastikan seluruh baris is_repeatable = 1 memakai repeat_mode ONCE_PER_DAY sebagai baseline
UPDATE tbl_events
SET repeat_mode = 'ONCE_PER_DAY'
WHERE is_repeatable = 1 AND (repeat_mode IS NULL OR repeat_mode = '' OR repeat_mode = 'ONCE');

UPDATE tbl_game_events
SET repeat_mode = 'ONCE_PER_DAY'
WHERE is_repeatable = 1 AND (repeat_mode IS NULL OR repeat_mode = '' OR repeat_mode = 'ONCE');

-- 2. Event 1 (Ledakan Rumor Kampus, start_node_id = 3001): ONCE_PER_ONSET, P=90, reset rumor level 3 -> 2
UPDATE tbl_events
SET priority = 90,
    repeat_mode = 'ONCE_PER_ONSET',
    on_start_action = 'RUMOR_RESET:2'
WHERE event_id = 1;

UPDATE tbl_game_events
SET priority = 90,
    repeat_mode = 'ONCE_PER_ONSET',
    on_start_action = 'RUMOR_RESET:2'
WHERE event_id = 1;

-- 3. Event 2 & 3 (Burnout Fisik & Mental — 07_EVENT.md 6.3):
--    Pindahkan ke trigger_point = STATUS_ONSET Burnout + FIRST_FULL_THEN_TOAST,
--    hapus batas lama max_ph=10 / max_mh=10, bedakan fisik vs mental lewat condition_expr.
UPDATE tbl_events
SET trigger_point = 'STATUS_ONSET',
    trigger_param = 'Burnout',
    repeat_mode = 'FIRST_FULL_THEN_TOAST',
    priority = 100,
    max_ph = 100,
    max_mh = 100,
    condition_expr = 'PH <= 0',
    toast_text = 'Tubuhmu kolaps karena kelelahan fisik (Burnout). Istirahat otomatis dijalankan.'
WHERE event_id = 2;

UPDATE tbl_game_events
SET trigger_point = 'STATUS_ONSET',
    trigger_param = 'Burnout',
    repeat_mode = 'FIRST_FULL_THEN_TOAST',
    priority = 100,
    req_max_ph = 100,
    req_max_mh = 100,
    condition_expr = 'PH <= 0',
    toast_text = 'Tubuhmu kolaps karena kelelahan fisik (Burnout). Istirahat otomatis dijalankan.'
WHERE event_id = 2;

UPDATE tbl_events
SET trigger_point = 'STATUS_ONSET',
    trigger_param = 'Burnout',
    repeat_mode = 'FIRST_FULL_THEN_TOAST',
    priority = 100,
    max_ph = 100,
    max_mh = 100,
    condition_expr = 'MH <= 0',
    toast_text = 'Konsentrasimu runtuh karena kelelahan mental (Burnout). Istirahat otomatis dijalankan.'
WHERE event_id = 3;

UPDATE tbl_game_events
SET trigger_point = 'STATUS_ONSET',
    trigger_param = 'Burnout',
    repeat_mode = 'FIRST_FULL_THEN_TOAST',
    priority = 100,
    req_max_ph = 100,
    req_max_mh = 100,
    condition_expr = 'MH <= 0',
    toast_text = 'Konsentrasimu runtuh karena kelelahan mental (Burnout). Istirahat otomatis dijalankan.'
WHERE event_id = 3;

-- 4. Event 4 (Peringatan Dini Edelweiss — 07_EVENT.md 6.5): perbaiki npc_id 101 -> 104, P=78,
--    serta set flag edelweiss_warning_given yang dibaca node 7531 (perbaikan T6).
UPDATE tbl_events
SET npc_id = 104,
    priority = 78,
    on_complete_action = 'SET_FLAG:edelweiss_warning_given=1'
WHERE event_id = 4;

UPDATE tbl_game_events
SET req_npc_id = 104,
    priority = 78,
    on_complete_action = 'SET_FLAG:edelweiss_warning_given=1'
WHERE event_id = 4;

-- 4b. Event 1002 (Baozi Hangat & Debugging Lab): ganti flag yatim intro_haoran_done -> KNOWN:102 && !AWAY:102
UPDATE tbl_events
SET req_flag_name = NULL,
    required_flag_key = NULL,
    condition_expr = 'KNOWN:102 && !AWAY:102'
WHERE event_id = 1002;

UPDATE tbl_game_events
SET req_flags = NULL,
    condition_expr = 'KNOWN:102 && !AWAY:102'
WHERE event_id = 1002;

-- 5. Remap prioritas event kalender & cuaca lama (07_EVENT.md 6.5): 6, 7 -> P=65; 1003 -> P=60 (+ !AWAY:103, 8 -> !AWAY:102, 10 -> !AWAY:103)
UPDATE tbl_events
SET priority = 65
WHERE event_id IN (6, 7);

UPDATE tbl_game_events
SET priority = 65
WHERE event_id IN (6, 7);

UPDATE tbl_events
SET priority = 60,
    condition_expr = '!AWAY:103'
WHERE event_id = 1003;

UPDATE tbl_game_events
SET priority = 60,
    condition_expr = '!AWAY:103'
WHERE event_id = 1003;

UPDATE tbl_events SET condition_expr = '!AWAY:102' WHERE event_id = 8;
UPDATE tbl_game_events SET condition_expr = '!AWAY:102' WHERE event_id = 8;
UPDATE tbl_events SET condition_expr = '!AWAY:103' WHERE event_id = 10;
UPDATE tbl_game_events SET condition_expr = '!AWAY:103' WHERE event_id = 10;

-- 6. Nonaktifkan event lama yang bentrok dengan naskah EV-01/EV-02/Hari 4 (07_EVENT.md 6.6, K1-K4)
--    Baris tidak dihapus sesuai aturan README, hanya is_enabled = 0.
UPDATE tbl_events
SET is_enabled = 0
WHERE event_id IN (101, 102, 105, 1101);

UPDATE tbl_game_events
SET is_enabled = 0
WHERE event_id IN (101, 102, 105, 1101);

-- 7. Event 104 (Hari 4: Dua Wajah): tunda saat Burnout, PREP_D4 + latar minimarket saat mulai, kamar saat selesai
UPDATE tbl_events
SET blocked_by_status = 'Burnout',
    on_start_action = 'PREP_D4; SET_BG:Textures/Backgrounds/bg_minimarket_evening',
    on_complete_action = 'BG_BEDROOM'
WHERE event_id = 104;

UPDATE tbl_game_events
SET blocked_by_status = 'Burnout',
    on_start_action = 'PREP_D4; SET_BG:Textures/Backgrounds/bg_minimarket_evening',
    on_complete_action = 'BG_BEDROOM'
WHERE event_id = 104;

-- 8. Event 106 (Hari 6: Kota Lama): syarat flag ajakan, latar luar saat mulai, SO-07 party + geser Malam saat selesai
UPDATE tbl_events
SET condition_expr = 'FLAG:d6_outing_accepted || FLAG:weekend_outing_accepted',
    on_start_action = 'BG_PROLOGUE',
    on_complete_action = 'APPLY_ACTIVITY:SO-07:party=103,104; ADVANCE_TO:Malam'
WHERE event_id = 106;

UPDATE tbl_game_events
SET condition_expr = 'FLAG:d6_outing_accepted || FLAG:weekend_outing_accepted',
    on_start_action = 'BG_PROLOGUE',
    on_complete_action = 'APPLY_ACTIVITY:SO-07:party=103,104; ADVANCE_TO:Malam'
WHERE event_id = 106;

-- 9. Event 107 (Evaluasi Mingguan Hari 7): evaluasi otomatis sebelum node 10701
UPDATE tbl_events
SET on_start_action = 'EVAL_WEEKLY'
WHERE event_id = 107;

UPDATE tbl_game_events
SET on_start_action = 'EVAL_WEEKLY'
WHERE event_id = 107;

-- 10. Event 1001 (Evaluasi UTS Hari 30): evaluasi midterm otomatis sebelum node 5001
UPDATE tbl_events
SET on_start_action = 'EVAL_MIDTERM'
WHERE event_id = 1001;

UPDATE tbl_game_events
SET on_start_action = 'EVAL_MIDTERM'
WHERE event_id = 1001;

-- 11. Penanda event inisiatif NPC (perbaikan M7 — 07_EVENT.md bagian 3.4)
UPDATE tbl_events
SET is_npc_initiative = 1
WHERE event_id IN (8, 9, 10, 1002, 1050);

UPDATE tbl_game_events
SET is_npc_initiative = 1
WHERE event_id IN (8, 9, 10, 1002, 1050);

-- 12. Status awal NPC belum dikenal (-1): Yang Mei (103) sampai Hari 4 (PREP_D4),
--     Li Haoran (102) sampai Debut Hari 8+ (Event 1130: INIT_NPC:102:10).
UPDATE tbl_npc_relations
SET affection_state = -1,
    guanxi_score = 10,
    loneliness_meter = 0,
    days_since_last_interaction = 0,
    interacted_today = 0
WHERE npc_id IN (102, 103);
