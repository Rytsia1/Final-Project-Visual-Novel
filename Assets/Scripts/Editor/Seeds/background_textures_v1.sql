-- Migrasi bg_texture untuk seluruh transisi adegan cerita Under the Same Sky (Canghai)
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
  WHERE node_id IN (1001, 3001, 3070, 11002);
UPDATE tbl_dialogue_nodes SET bg_texture = 'Textures/Backgrounds/bg_it_lab'
  WHERE node_id IN (3050, 7201);
UPDATE tbl_dialogue_nodes SET bg_texture = 'Textures/Backgrounds/bg_art_studio'
  WHERE node_id IN (3080);
UPDATE tbl_dialogue_nodes SET bg_texture = 'Textures/Backgrounds/bg_campus_walkway'
  WHERE node_id IN (2001, 11001);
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

-- Kejadian minor, libur, izin tinggal & gagal bahasa (temuan playtest T10, 24 Des 2026):
-- tanpa baris ini adegan di luar kamar tampil dengan latar kamar tidur.
UPDATE tbl_dialogue_nodes SET bg_texture = 'Textures/Backgrounds/bg_classroom_lecture' WHERE node_id IN (14000, 14510, 15000, 15930, 15950, 16180); -- Kelas & lorong gedung kuliah
UPDATE tbl_dialogue_nodes SET bg_texture = 'Textures/Backgrounds/bg_dorm_lobby' WHERE node_id IN (14020, 14120, 11011, 15231, 15562, 15752, 15780, 16000, 16006, 16060, 16150, 16195); -- Loket izin tinggal, pos paket, lobi & tangga asrama
UPDATE tbl_dialogue_nodes SET bg_texture = 'Textures/Backgrounds/bg_campus_clinic' WHERE node_id IN (11012); -- Klinik kampus
UPDATE tbl_dialogue_nodes SET bg_texture = 'Textures/Backgrounds/bg_campus_canteen' WHERE node_id IN (14540, 16015); -- Kantin
UPDATE tbl_dialogue_nodes SET bg_texture = 'Textures/Backgrounds/bg_library' WHERE node_id IN (15530, 15832, 15970); -- Perpustakaan
UPDATE tbl_dialogue_nodes SET bg_texture = 'Textures/Backgrounds/bg_it_lab' WHERE node_id IN (15863); -- Gedung lab
UPDATE tbl_dialogue_nodes SET bg_texture = 'Textures/Backgrounds/bg_minimarket_evening' WHERE node_id IN (15942); -- Minimarket
UPDATE tbl_dialogue_nodes SET bg_texture = 'Textures/Backgrounds/bg_campus_walkway' WHERE node_id IN (15791, 15921, 16003, 16005, 16090, 16120); -- Jalan kampus & luar ruangan
UPDATE tbl_dialogue_nodes SET bg_texture = 'Textures/campus_gate_bg' WHERE node_id IN (16165); -- Pedagang di depan gerbang
UPDATE tbl_dialogue_nodes SET bg_texture = 'Textures/ingame_bedroom_bg' WHERE node_id IN (15272, 15577, 15793, 15794); -- Kembali ke kamar
