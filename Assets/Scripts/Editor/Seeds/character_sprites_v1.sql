-- Migrasi character_sprite_path untuk seluruh karakter utama & NPC minor
-- Idempoten: hanya mengisi node yang character_sprite_path-nya kosong/NULL, dan menyelaraskan theme_color NPC.

-- 1. Karakter Utama
UPDATE tbl_dialogue_nodes
SET character_sprite_path = 'Assets/Character/Xiang Bai/Xiang Bai.png'
WHERE speaker_name IN ('Xiang Bai', 'Dosen Xiang Bai', 'Xiang Bai (Tongxin)', 'Xiang Bai (grup)')
  AND TRIM(COALESCE(character_sprite_path, '')) = '';

UPDATE tbl_dialogue_nodes
SET character_sprite_path = 'Assets/Character/Li Haoran/Li Haoran.png'
WHERE speaker_name IN ('Li Haoran', 'Li Haoran (Tongxin)', 'Haoran (Tongxin)', 'Li Haoran (grup)')
  AND TRIM(COALESCE(character_sprite_path, '')) = '';

UPDATE tbl_dialogue_nodes
SET character_sprite_path = 'Assets/Character/Yang Mei/Yang Mei.png'
WHERE speaker_name IN ('Yang Mei', 'Yang Mei (Tongxin)')
  AND TRIM(COALESCE(character_sprite_path, '')) = '';

UPDATE tbl_dialogue_nodes
SET character_sprite_path = 'Assets/Character/Edelweiss/Edelweiss.png'
WHERE speaker_name IN ('Edelweiss', 'Edelweiss (Tongxin)')
  AND TRIM(COALESCE(character_sprite_path, '')) = '';

-- 2. NPC Minor
UPDATE tbl_dialogue_nodes
SET character_sprite_path = 'Assets/Character/Minor/Ayi_Dorm.png'
WHERE speaker_name IN ('Āyí', 'Ayi')
  AND TRIM(COALESCE(character_sprite_path, '')) = '';

UPDATE tbl_dialogue_nodes
SET character_sprite_path = 'Assets/Character/Minor/Bibi_Kantin.png'
WHERE speaker_name = 'Bibi Kantin'
  AND TRIM(COALESCE(character_sprite_path, '')) = '';

UPDATE tbl_dialogue_nodes
SET character_sprite_path = 'Assets/Character/Minor/Petugas_Medis.png'
WHERE speaker_name = 'Petugas Medis Kampus'
  AND TRIM(COALESCE(character_sprite_path, '')) = '';

-- 3. Selaraskan warna tema di tbl_npc_list sesuai dokumen karakter (.md)
UPDATE tbl_npc_list SET theme_color = '#1B2A47' WHERE npc_id = 101;
UPDATE tbl_npc_list SET theme_color = '#16A085' WHERE npc_id = 102;
UPDATE tbl_npc_list SET theme_color = '#C0392B' WHERE npc_id = 103;
UPDATE tbl_npc_list SET theme_color = '#E8A5B8' WHERE npc_id = 104;
