-- ============================================================================
-- Seed Kehadiran NPC selama Libur Hari Nasional (tbl_npc_presence)
-- Sumber: Assets/AgentDocs/Events/ev145x_libur_nasional.md Bagian 0.1
--   - 103 Yang Mei: AWAY Hari 18-24 (kembali Hari 24 Malam via Event 1455)
--   - 102 Li Haoran: AWAY Hari 18-21 (kembali Hari 22 untuk server lab via 1454)
--   - 104 Edelweiss: tetap di kampus (tidak diatur / tidak pernah AWAY)
-- Idempoten: DELETE + INSERT OR REPLACE.
-- ============================================================================

DELETE FROM tbl_npc_presence;
INSERT OR REPLACE INTO tbl_npc_presence (npc_id, day_from, day_to, state, note) VALUES
(103, 18, 24, 'AWAY', 'Mahasiswi lokal pulang ke rumah orang tuanya; kembali Hari 24 Malam (Event 1455)'),
(102, 18, 21, 'AWAY', 'Pulang kampung; kembali Hari 22 untuk server lab (Event 1454)');
