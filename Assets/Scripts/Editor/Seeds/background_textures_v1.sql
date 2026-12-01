-- Migrasi bg_texture untuk seluruh transisi adegan cerita Under the Same Sky (Qingdao)
-- Idempoten: aman dijalankan berulang kali. Node 13067 tetap Textures/ingame_bedroom_bg
-- sesuai kontrak Day4AndDay6NarrativeTests (otomatis di-resolve Siang/Malam di GameManager).

-- Day 0 Prolog (Gerbang Kampus -> Jalan Kampus -> Lobi Asrama -> Kamar 503 Malam)
UPDATE tbl_dialogue_nodes SET bg_texture = 'Textures/campus_gate_bg' WHERE node_id IN (9001);
UPDATE tbl_dialogue_nodes SET bg_texture = 'Textures/Backgrounds/bg_campus_walkway' WHERE node_id IN (9019);
UPDATE tbl_dialogue_nodes SET bg_texture = 'Textures/Backgrounds/bg_dorm_lobby' WHERE node_id IN (9028);
UPDATE tbl_dialogue_nodes SET bg_texture = 'Textures/Backgrounds/bg_dorm_room_night' WHERE node_id IN (9054);

-- Minggu 1 (Hari 1-3, 5, 7)
UPDATE tbl_dialogue_nodes SET bg_texture = 'Textures/Backgrounds/bg_classroom_lecture' WHERE node_id IN (10101, 10701);
UPDATE tbl_dialogue_nodes SET bg_texture = 'Textures/Backgrounds/bg_campus_canteen' WHERE node_id IN (10201);
UPDATE tbl_dialogue_nodes SET bg_texture = 'Textures/Backgrounds/bg_it_lab' WHERE node_id IN (10301);
UPDATE tbl_dialogue_nodes SET bg_texture = 'Textures/Backgrounds/bg_dorm_room_night' WHERE node_id IN (10401);
UPDATE tbl_dialogue_nodes SET bg_texture = 'Textures/Backgrounds/bg_campus_walkway' WHERE node_id IN (10501);

-- Hari 4 (Dua Wajah — Minimarket Sore; 12001 router menuju 12062/12063)
UPDATE tbl_dialogue_nodes SET bg_texture = 'Textures/Backgrounds/bg_minimarket_evening' WHERE node_id IN (12001, 12062, 12063);

-- Hari 6 (Kota Lama — Gerbang -> Kota Lama -> Kedai Mi Lanzhou -> Tangga Bukit -> Kamar)
UPDATE tbl_dialogue_nodes SET bg_texture = 'Textures/campus_gate_bg' WHERE node_id IN (13001);
UPDATE tbl_dialogue_nodes SET bg_texture = 'Textures/Backgrounds/bg_qingdao_oldtown_street' WHERE node_id IN (13023);
UPDATE tbl_dialogue_nodes SET bg_texture = 'Textures/Backgrounds/bg_qingdao_noodle_shop' WHERE node_id IN (13033);
UPDATE tbl_dialogue_nodes SET bg_texture = 'Textures/Backgrounds/bg_qingdao_hill_stairs' WHERE node_id IN (13050);
UPDATE tbl_dialogue_nodes SET bg_texture = 'Textures/ingame_bedroom_bg' WHERE node_id IN (13067);

-- Mid-game, Sapaan Pagi, Milestone NPC & Interaksi Kampus
UPDATE tbl_dialogue_nodes SET bg_texture = 'Textures/Backgrounds/bg_professor_office'
  WHERE node_id IN (1001, 1100, 1110, 1120, 1130, 3001, 3070, 11002);
UPDATE tbl_dialogue_nodes SET bg_texture = 'Textures/Backgrounds/bg_it_lab'
  WHERE node_id IN (1200, 1210, 1220, 1230, 3050, 7201);
UPDATE tbl_dialogue_nodes SET bg_texture = 'Textures/Backgrounds/bg_art_studio'
  WHERE node_id IN (1300, 1310, 1320, 1330, 3080);
UPDATE tbl_dialogue_nodes SET bg_texture = 'Textures/Backgrounds/bg_campus_walkway'
  WHERE node_id IN (1400, 1410, 1420, 1430, 2001, 11001);
UPDATE tbl_dialogue_nodes SET bg_texture = 'Textures/Backgrounds/bg_campus_clinic'
  WHERE node_id IN (3010);
UPDATE tbl_dialogue_nodes SET bg_texture = 'Textures/Backgrounds/bg_dorm_room_night'
  WHERE node_id IN (3020);
UPDATE tbl_dialogue_nodes SET bg_texture = 'Textures/Backgrounds/bg_classroom_lecture'
  WHERE node_id IN (3030, 5001);
UPDATE tbl_dialogue_nodes SET bg_texture = 'Textures/Backgrounds/bg_autumn_festival'
  WHERE node_id IN (3040);
UPDATE tbl_dialogue_nodes SET bg_texture = 'Textures/Backgrounds/bg_library'
  WHERE node_id IN (3060, 7301);
UPDATE tbl_dialogue_nodes SET bg_texture = 'Textures/Backgrounds/bg_teahouse_traditional'
  WHERE node_id IN (6001);
UPDATE tbl_dialogue_nodes SET bg_texture = 'Textures/Backgrounds/bg_electronics_market'
  WHERE node_id IN (6101, 4100);
UPDATE tbl_dialogue_nodes SET bg_texture = 'Textures/Backgrounds/bg_campus_canteen'
  WHERE node_id IN (6201, 11010);

-- 6 Ending Hari 60
UPDATE tbl_dialogue_nodes SET bg_texture = 'Textures/Backgrounds/bg_airport_departure' WHERE node_id IN (8101);
UPDATE tbl_dialogue_nodes SET bg_texture = 'Textures/Backgrounds/bg_highspeed_station' WHERE node_id IN (8201);
UPDATE tbl_dialogue_nodes SET bg_texture = 'Textures/Backgrounds/bg_autumn_festival' WHERE node_id IN (8301);
UPDATE tbl_dialogue_nodes SET bg_texture = 'Textures/campus_gate_bg' WHERE node_id IN (8401);
UPDATE tbl_dialogue_nodes SET bg_texture = 'Textures/Backgrounds/bg_campus_auditorium' WHERE node_id IN (8501);
UPDATE tbl_dialogue_nodes SET bg_texture = 'Textures/Backgrounds/bg_dorm_room_night' WHERE node_id IN (8601);
