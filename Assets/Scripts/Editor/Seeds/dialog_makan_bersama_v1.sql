-- Dialog santai SO-01 (Makan Bersama). RelationshipProgressionManager.GetCasualDialogueNode hanya dipakai saat
-- makan bersama di kantin, jadi baris yang latarnya lab, studio, atau ruang dosen ditulis ulang agar cocok.
-- Idempoten: aman dijalankan berulang kali.
UPDATE tbl_dialogue_nodes SET dialogue_text = 'Silakan duduk, Devano. Makan dulu. Setelah ini, mohon pastikan jurnal bacaan risetmu dikumpulkan tepat waktu tanpa ada plagiarisme.' WHERE node_id = 1100;
UPDATE tbl_dialogue_nodes SET dialogue_text = 'Devano, saya membawa termos teh Longjing musim semi dari Hangzhou. Duduklah di sini, mari kita bicara santai soal rencanamu setelah lulus nanti.' WHERE node_id = 1130;
UPDATE tbl_dialogue_nodes SET dialogue_text = 'Oh, halo Devano. Kursi ini kosong, duduk saja. Maaf kalau aku makan cepat, ada kompilasi batch data besar yang harus kucek lagi di lab.' WHERE node_id = 1200;
UPDATE tbl_dialogue_nodes SET dialogue_text = 'Hei sobat! Masih muat, kan? Di gerbang timur ada promo baozi daging sapi. Temani aku beli sehabis ini yuk, sekalian bahas modul neural network kita!' WHERE node_id = 1220;
UPDATE tbl_dialogue_nodes SET dialogue_text = 'Permisi... kursi ini kosong? Kantin sedang penuh sekali. Kalau kamu tidak keberatan, aku makan di sini saja.' WHERE node_id = 1300;
UPDATE tbl_dialogue_nodes SET dialogue_text = 'Devano... sejujurnya, sebelum kamu bergabung ke lab, aku sering merasa kesepian memecahkan kode sendirian. Makan pun biasanya sendiri. Terima kasih sudah selalu ada di sisiku, kawan.' WHERE node_id = 1230;

UPDATE tbl_dialogue_options SET option_text = 'Santai saja, Haoran. Semoga kompilasinya lancar.' WHERE option_id = 1201 AND node_id = 1200;
UPDATE tbl_dialogue_options SET option_text = 'Sama-sama Haoran. Berjuang bersamamu di lab adalah hal terbaik bagiku.' WHERE option_id = 1231 AND node_id = 1230;
UPDATE tbl_dialogue_options SET option_text = 'Silakan, kursinya kosong. Aku juga senang ada teman makan.' WHERE option_id = 1301 AND node_id = 1300;

-- Latar node menimpa latar aktivitas, jadi semua dialog makan bersama memakai kantin.
UPDATE tbl_dialogue_nodes SET bg_texture = 'Textures/Backgrounds/bg_campus_canteen'
  WHERE node_id IN (1100, 1110, 1120, 1130, 1200, 1210, 1220, 1230, 1300, 1310, 1320, 1330, 1400, 1410, 1420, 1430);
