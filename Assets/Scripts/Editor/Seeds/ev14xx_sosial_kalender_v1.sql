-- ============================================================================
-- Seed Event SOSIAL & KALENDER: 1401 (Koreksi Dosen), 1410-1412 (Ajakan Q11), 1420-1422 (Kalender)
-- Naskah verbatim dari Assets/AgentDocs/events/ev14xx_sosial_kalender.md
-- Rentang ID: 1401 -> 15300-15349; 1410-1412 -> 15350-15499; 1420-1422 -> 15500-15549
-- Idempoten: aman dijalankan berulang kali.
-- ============================================================================

DELETE FROM tbl_dialogue_options WHERE option_id BETWEEN 15300 AND 15549 OR node_id BETWEEN 15300 AND 15549;
DELETE FROM tbl_dialogue_nodes WHERE node_id BETWEEN 15300 AND 15549;

INSERT INTO tbl_dialogue_nodes (
    node_id, dialogue_id, dialogue_code, speaker_name, dialogue_text, character_sprite_path,
    next_dialogue_id, has_options, npc_id, req_language, req_etiquette, priority,
    condition_expr, alt_next_node_id, bg_texture
) VALUES
-- ==================== 1401 KOREKSI DOSEN DI GRUP KELAS (15300-15349) ====================
(15300, 15300, 'EV1401_01', '', 'Grup kelas berbunyi sekali. Bukan rentetan pesan seperti biasanya. Satu pesan saja, dari Xiang Bai.', '', 15301, 0, 101, 0, 0, 10, '', 0, ''),
(15301, 15301, 'EV1401_02', 'Xiang Bai (grup)', '以下同学作业的参考文献格式不对，请按 GB/T 7714 修改，周五前重新提交：王思远、张悦、Devano。
<size=80%><i>Yǐxià tóngxué zuòyè de cānkǎo wénxiàn géshì bú duì, qǐng àn GB/T 7714 xiūgǎi, zhōuwǔ qián chóngxīn tíjiāo. — "Format daftar pustaka tugas mahasiswa berikut salah. Perbaiki sesuai GB/T 7714 dan kumpulkan ulang sebelum Jumat: Wang Siyuan, Zhang Yue, Devano."</i></size>', 'Assets/Character/Xiang Bai/Xiang Bai.png', 15302, 0, 101, 0, 0, 10, '', 0, ''),
(15302, 15302, 'EV1401_R1', '', '', '', 15303, 0, 0, 0, 0, 10, 'LP >= @lp_tier1', 15304, ''),
(15303, 15303, 'EV1401_03_HI', '', '格式, 不对, 周五. Format, salah, Jumat. Dan namaku sendiri, satu-satunya yang ditulis dengan huruf Latin.', '', 15305, 0, 0, 0, 0, 10, '', 0, ''),
(15304, 15304, 'EV1401_03_LO', '', 'Pesannya penuh hanzi, kecuali satu kata di ujung: Devano. Aplikasi terjemahan memberiku sisanya.', '', 15305, 0, 0, 0, 0, 10, '', 0, ''),
(15305, 15305, 'EV1401_04', '', 'Aku membuka tugasku. Format daftar pustakanya mengikuti template yang di-pin di grup. Aku menggulir ke pesan yang di-pin itu.', '', 15306, 0, 0, 0, 0, 10, '', 0, ''),
(15306, 15306, 'EV1401_05', '', 'Pengirimnya Li Haoran. Nama filenya: <code>模板_2025.docx</code>.', '', 15307, 0, 102, 0, 0, 10, '', 0, ''),
(15307, 15307, 'EV1401_06', '', 'Tahun lalu.', '', 15308, 0, 0, 0, 0, 10, '', 0, ''),
(15308, 15308, 'EV1401_RCE', '', '', '', 15309, 0, 0, 0, 0, 10, 'CE >= @gate_d4_ce', 15310, ''),
(15309, 15309, 'EV1401_CE', '', 'Wang Siyuan dan Zhang Yue belum membalas apa pun. Di bawah pesan Xiang Bai hanya ada satu reaksi: jempol dari akun yang tidak kukenal.', '', 15310, 0, 0, 0, 0, 10, '', 0, ''),
(15310, 15310, 'EV1401_CH', '', '', '', 0, 1, 101, 0, 0, 10, '', 0, ''),

-- Cabang A: Jelaskan di grup
(15312, 15312, 'EV1401_A1', 'Devano (grup)', '老师，我用的是群里的模板。
<size=80%><i>Lǎoshī, wǒ yòng de shì qún lǐ de múbǎn. — "Laoshi, saya memakai template yang ada di grup."</i></size>', '', 15313, 0, 0, 0, 0, 10, '', 0, ''),
(15313, 15313, 'EV1401_A2', '', 'Pesanku muncul di bawah pesan Xiang Bai. Lalu tidak ada apa-apa selama empat menit.', '', 15314, 0, 0, 0, 0, 10, '', 0, ''),
(15314, 15314, 'EV1401_A3', 'Xiang Bai (grup)', '模板已更新。以后有问题私下联系我。
<size=80%><i>Múbǎn yǐ gēngxīn. Yǐhòu yǒu wèntí sīxià liánxì wǒ. — "Template sudah diperbarui. Lain kali kalau ada masalah, hubungi saya secara pribadi."</i></size>', 'Assets/Character/Xiang Bai/Xiang Bai.png', 15315, 0, 101, 0, 0, 10, '', 0, ''),
(15315, 15315, 'EV1401_A4', '', 'File baru muncul di pin. Pengirimnya Xiang Bai. Beberapa menit kemudian, pesan pribadi dari Haoran.', '', 15316, 0, 0, 0, 0, 10, '', 0, ''),
(15316, 15316, 'EV1401_A5', 'Haoran (WeChat)', 'dude. my bad on the template. u could''ve just pinged me tho 😅', 'Assets/Character/Li Haoran/Li Haoran.png', 0, 0, 102, 0, 0, 10, '', 0, ''),

-- Cabang B: Iyakan di grup, jelaskan lewat chat pribadi (WeChat Composer)
(15320, 15320, 'EV1401_B1', 'Devano (grup)', '收到，谢谢老师。
<size=80%><i>Shōudào, xièxie lǎoshī. — "Diterima, terima kasih, Laoshi."</i></size>', '', 15321, 0, 0, 0, 0, 10, '', 0, ''),
(15321, 15321, 'EV1401_B2', '', 'Lalu aku membuka chat pribadi dengan Xiang Bai.', '', 15322, 0, 101, 0, 0, 10, '', 0, ''),
(15322, 15322, 'EV1401_B_WC', '', '', '', 0, 1, 101, 0, 0, 10, '', 0, ''),
(15323, 15323, 'EV1401_B_PASS', 'Xiang Bai (WeChat)', '模板是去年的。我会更新。谢谢你告诉我。
<size=80%><i>Múbǎn shì qùnián de. Wǒ huì gēngxīn. Xièxie nǐ gàosu wǒ. — "Templatenya memang yang tahun lalu. Akan saya perbarui. Terima kasih sudah memberi tahu."</i></size>', 'Assets/Character/Xiang Bai/Xiang Bai.png', 15325, 0, 101, 0, 0, 10, '', 0, ''),
(15324, 15324, 'EV1401_B_FAIL', 'Xiang Bai (WeChat)', '知道了。
<size=80%><i>Zhīdào le. — "Baik."</i></size>', 'Assets/Character/Xiang Bai/Xiang Bai.png', 15325, 0, 101, 0, 0, 10, '', 0, ''),
(15325, 15325, 'EV1401_B_END', '', 'Pagi berikutnya, template baru ada di pin grup. Tidak ada penjelasan siapa yang memberi tahu.', '', 0, 0, 0, 0, 0, 10, '', 0, ''),

-- Cabang C: Iyakan, perbaiki diam-diam
(15327, 15327, 'EV1401_C1', 'Devano (grup)', '收到，谢谢老师。', '', 15328, 0, 0, 0, 0, 10, '', 0, ''),
(15328, 15328, 'EV1401_C2', '', 'Aku mencari GB/T 7714 di internet, membaca tiga contoh, dan memperbaiki daftar pustakaku satu per satu. Butuh satu jam.', '', 15329, 0, 0, 0, 0, 10, '', 0, ''),
(15329, 15329, 'EV1401_C3', '', 'Pagi berikutnya, template baru ada di pin grup. Formatnya persis seperti yang kubuat semalam.', '', 0, 0, 0, 0, 0, 10, '', 0, ''),

-- Cabang D: Tanya Haoran dulu lewat chat pribadi
(15331, 15331, 'EV1401_D1', 'Devano (WeChat)', 'The template in the group, is it last year''s?', '', 15332, 0, 102, 0, 0, 10, '', 0, ''),
(15332, 15332, 'EV1401_D2', '', 'Balasan datang tiga detik kemudian. Lalu satu lagi. Lalu satu lagi.', 'Assets/Character/Li Haoran/Li Haoran.png', 15333, 0, 102, 0, 0, 10, '', 0, ''),
(15333, 15333, 'EV1401_D3', 'Haoran (WeChat)', 'wait', 'Assets/Character/Li Haoran/Li Haoran.png', 15334, 0, 102, 0, 0, 10, '', 0, ''),
(15334, 15334, 'EV1401_D4', 'Haoran (WeChat)', 'OH NO', 'Assets/Character/Li Haoran/Li Haoran.png', 15335, 0, 102, 0, 0, 10, '', 0, ''),
(15335, 15335, 'EV1401_D5', 'Haoran (WeChat)', 'yeah that''s 2025. my bad. i''ll tell laoshi rn, don''t worry about it', 'Assets/Character/Li Haoran/Li Haoran.png', 15336, 0, 102, 0, 0, 10, '', 0, ''),
(15336, 15336, 'EV1401_D6', '', 'Dua puluh menit kemudian, template baru muncul di pin grup. Di bawahnya, Xiang Bai menulis: "@李浩然 谢谢。"', '', 0, 0, 0, 0, 0, 10, '', 0, ''),

-- ==================== 1410 AJAKAN EDELWEISS (15350-15399) ====================
(15350, 15350, 'EV1410_RAFF', '', '', '', 15353, 0, 0, 0, 0, 10, 'AFF:104 >= 2', 15351, ''),
(15351, 15351, 'EV1410_RV_T', '', '', '', 15355, 0, 0, 0, 0, 10, 'EVTVAR:1410:2 == 0', 15356, ''),
(15353, 15353, 'EV1410_RV_A', '', '', '', 15357, 0, 0, 0, 0, 10, 'EVTVAR:1410:2 == 0', 15358, ''),
(15355, 15355, 'EV1410_T1', 'Edelweiss (WeChat)', 'Aku lagi di toko boba deket gerbang timur. Mau nggak? Yang pertama aku traktir, yang kedua kamu.', 'Assets/Character/Edelweiss/Edelweiss.png', 15360, 0, 104, 0, 0, 10, '', 0, ''),
(15356, 15356, 'EV1410_T2', 'Edelweiss (WeChat)', 'Devano, kamu udah makan siang belum? Kantin lantai dua ada menu baru. Temenin aku nyobain dong.', 'Assets/Character/Edelweiss/Edelweiss.png', 15360, 0, 104, 0, 0, 10, '', 0, ''),
(15357, 15357, 'EV1410_A1', 'Edelweiss (WeChat)', 'Turun. Sekarang. Aku udah pesenin brown sugar buat kamu. Kalau nggak dateng, aku minum dua-duanya.', 'Assets/Character/Edelweiss/Edelweiss.png', 15360, 0, 104, 0, 0, 10, '', 0, ''),
(15358, 15358, 'EV1410_A2', 'Edelweiss (WeChat)', 'Aku butuh orang buat dengerin aku ngeluh soal tugas. Bayarannya milk tea. Lima menit lagi di depan perpus.', 'Assets/Character/Edelweiss/Edelweiss.png', 15360, 0, 104, 0, 0, 10, '', 0, ''),
(15360, 15360, 'EV1410_CH', '', '', 'Assets/Character/Edelweiss/Edelweiss.png', 0, 1, 104, 0, 0, 10, '', 0, ''),
(15361, 15361, 'EV1410_R_ACC', 'Edelweiss (WeChat)', 'Yay! Cepetan, esnya keburu cair.', 'Assets/Character/Edelweiss/Edelweiss.png', 0, 0, 104, 0, 0, 10, '', 0, ''),
(15362, 15362, 'EV1410_R_PR', 'Edelweiss (WeChat)', 'Oke! Janji ya. Aku catet. (stiker kelingking)', 'Assets/Character/Edelweiss/Edelweiss.png', 0, 0, 104, 0, 0, 10, '', 0, ''),
(15363, 15363, 'EV1410_R_BL', 'Edelweiss (WeChat)', '...oh. Oke.', 'Assets/Character/Edelweiss/Edelweiss.png', 0, 0, 104, 0, 0, 10, '', 0, ''),
(15364, 15364, 'EV1410_R_PUB1', '', 'Boleh, bentar ya. (Aku mengiyakan dulu di chat.)', 'Assets/Character/Edelweiss/Edelweiss.png', 0, 0, 104, 0, 0, 10, '', 0, ''),
(15365, 15365, 'EV1410_R_PUB2', 'Devano (WeChat)', 'Eh maaf, nggak jadi, ada urusan.', '', 15366, 0, 104, 0, 0, 10, '', 0, ''),
(15366, 15366, 'EV1410_R_PUB3', 'Edelweiss (WeChat)', 'Lho. Ya udah deh.', 'Assets/Character/Edelweiss/Edelweiss.png', 0, 0, 104, 0, 0, 10, '', 0, ''),
(15367, 15367, 'EV1410_R_SIL', 'Edelweiss (WeChat)', '(satu jam kemudian) Devano?', 'Assets/Character/Edelweiss/Edelweiss.png', 0, 0, 104, 0, 0, 10, '', 0, ''),

-- ==================== 1411 AJAKAN YANG MEI (15400-15449) ====================
(15400, 15400, 'EV1411_RAFF', '', '', '', 15403, 0, 0, 0, 0, 10, 'AFF:103 >= 2', 15401, ''),
(15401, 15401, 'EV1411_RV_T', '', '', '', 15405, 0, 0, 0, 0, 10, 'EVTVAR:1411:2 == 0', 15406, ''),
(15403, 15403, 'EV1411_RV_A', '', '', '', 15407, 0, 0, 0, 0, 10, 'EVTVAR:1411:2 == 0', 15408, ''),
(15405, 15405, 'EV1411_T1', 'Yang Mei (WeChat)', 'Good afternoon, Devano. Edelweiss and I will play badminton at the north gym tonight. We need a fourth player. Would you like to join us?', 'Assets/Character/Yang Mei/Yang Mei.png', 15410, 0, 103, 0, 0, 10, '', 0, ''),
(15406, 15406, 'EV1411_T2', 'Yang Mei (WeChat)', 'Hello. I am going running at the track at seven tonight. It is good for the mind before exams. You are welcome to come.', 'Assets/Character/Yang Mei/Yang Mei.png', 15410, 0, 103, 0, 0, 10, '', 0, ''),
(15407, 15407, 'EV1411_A1', 'Yang Mei (WeChat)', 'Badminton again tonight? I promise I will not aim at your face this time. Probably.', 'Assets/Character/Yang Mei/Yang Mei.png', 15410, 0, 103, 0, 0, 10, '', 0, ''),
(15408, 15408, 'EV1411_A2', 'Yang Mei (WeChat)', 'Seven o''clock, the track. If you are late, you run one extra lap. Those are the rules. I made them just now.', 'Assets/Character/Yang Mei/Yang Mei.png', 15410, 0, 103, 0, 0, 10, '', 0, ''),
(15410, 15410, 'EV1411_CH', '', '', 'Assets/Character/Yang Mei/Yang Mei.png', 0, 1, 103, 0, 0, 10, '', 0, ''),
(15411, 15411, 'EV1411_R_ACC', 'Yang Mei (WeChat)', 'Wonderful. Please wear proper shoes.', 'Assets/Character/Yang Mei/Yang Mei.png', 0, 0, 103, 0, 0, 10, '', 0, ''),
(15412, 15412, 'EV1411_R_PR', 'Yang Mei (WeChat)', 'Of course. Next week, then. I will remember.', 'Assets/Character/Yang Mei/Yang Mei.png', 0, 0, 103, 0, 0, 10, '', 0, ''),
(15413, 15413, 'EV1411_R_BL', 'Yang Mei (WeChat)', 'I understand. Have a good evening.', 'Assets/Character/Yang Mei/Yang Mei.png', 0, 0, 103, 0, 0, 10, '', 0, ''),
(15414, 15414, 'EV1411_R_PUB1', '', 'Sure, I''ll come. (Aku mengiyakan dulu di chat.)', 'Assets/Character/Yang Mei/Yang Mei.png', 0, 0, 103, 0, 0, 10, '', 0, ''),
(15415, 15415, 'EV1411_R_PUB2', 'Devano (WeChat)', 'Sorry, something came up. I can''t make it.', '', 15416, 0, 103, 0, 0, 10, '', 0, ''),
(15416, 15416, 'EV1411_R_PUB3', 'Yang Mei (WeChat)', 'Oh. It is alright. Perhaps another time.', 'Assets/Character/Yang Mei/Yang Mei.png', 0, 0, 103, 0, 0, 10, '', 0, ''),
(15417, 15417, 'EV1411_R_SIL', '', '(tidak ada pesan lanjutan; status "dibaca" tetap terlihat di sisinya)', 'Assets/Character/Yang Mei/Yang Mei.png', 0, 0, 103, 0, 0, 10, '', 0, ''),
(15418, 15418, 'EV1411_CANCEL', 'Yang Mei (WeChat)', 'Please rest well. The court will still be there.', 'Assets/Character/Yang Mei/Yang Mei.png', 0, 0, 103, 0, 0, 10, '', 0, ''),

-- ==================== 1412 AJAKAN LI HAORAN (15450-15499) ====================
(15450, 15450, 'EV1412_RAFF', '', '', '', 15453, 0, 0, 0, 0, 10, 'AFF:102 >= 2', 15451, ''),
(15451, 15451, 'EV1412_RV_T', '', '', '', 15455, 0, 0, 0, 0, 10, 'EVTVAR:1412:2 == 0', 15456, ''),
(15453, 15453, 'EV1412_RV_A', '', '', '', 15457, 0, 0, 0, 0, 10, 'EVTVAR:1412:2 == 0', 15458, ''),
(15455, 15455, 'EV1412_T1', 'Haoran (WeChat)', 'yo, 5v5 tonight? we''re one short. Honor of Kings. u play?', 'Assets/Character/Li Haoran/Li Haoran.png', 15459, 0, 102, 0, 0, 10, '', 0, ''),
(15456, 15456, 'EV1412_T2', 'Haoran (WeChat)', 'lab crew is doing a game night at 8. no skill required, i''m proof', 'Assets/Character/Li Haoran/Li Haoran.png', 15459, 0, 102, 0, 0, 10, '', 0, ''),
(15457, 15457, 'EV1412_A1', 'Haoran (WeChat)', 'squad needs u tonight. bring snacks (that''s a joke) (unless?)', 'Assets/Character/Li Haoran/Li Haoran.png', 15459, 0, 102, 0, 0, 10, '', 0, ''),
(15458, 15458, 'EV1412_A2', 'Haoran (WeChat)', 'tonight. 8pm. i saved u the support role bc u''re the only one who actually listens to calls', 'Assets/Character/Li Haoran/Li Haoran.png', 15459, 0, 102, 0, 0, 10, '', 0, ''),
(15459, 15459, 'EV1412_RKOPI', '', '', '', 15460, 0, 0, 0, 0, 10, 'FLAG:d8_hr_tawaran_kopi && PROMISE:102', 15461, ''),
(15460, 15460, 'EV1412_KOPI', 'Haoran (WeChat)', 'also u still owe me an iced americano. large. not that i''m counting. (i''m counting)', 'Assets/Character/Li Haoran/Li Haoran.png', 15461, 0, 102, 0, 0, 10, '', 0, ''),
(15461, 15461, 'EV1412_CH', '', '', 'Assets/Character/Li Haoran/Li Haoran.png', 0, 1, 102, 0, 0, 10, '', 0, ''),
(15462, 15462, 'EV1412_R_ACC', 'Haoran (WeChat)', 'LET''S GO. i''ll send the room code at 8', 'Assets/Character/Li Haoran/Li Haoran.png', 0, 0, 102, 0, 0, 10, '', 0, ''),
(15463, 15463, 'EV1412_R_PR', 'Haoran (WeChat)', 'bet. next week, holding u to it', 'Assets/Character/Li Haoran/Li Haoran.png', 0, 0, 102, 0, 0, 10, '', 0, ''),
(15464, 15464, 'EV1412_R_BL', 'Haoran (WeChat)', 'all good man', 'Assets/Character/Li Haoran/Li Haoran.png', 0, 0, 102, 0, 0, 10, '', 0, ''),
(15465, 15465, 'EV1412_R_PUB1', '', 'Sure. (Aku mengiyakan dulu di chat.)', 'Assets/Character/Li Haoran/Li Haoran.png', 0, 0, 102, 0, 0, 10, '', 0, ''),
(15466, 15466, 'EV1412_R_PUB2', 'Devano (WeChat)', 'Sorry man, can''t make it tonight.', '', 15467, 0, 102, 0, 0, 10, '', 0, ''),
(15467, 15467, 'EV1412_R_PUB3', 'Haoran (WeChat)', 'np np', 'Assets/Character/Li Haoran/Li Haoran.png', 0, 0, 102, 0, 0, 10, '', 0, ''),
(15468, 15468, 'EV1412_R_SIL', 'Haoran (WeChat)', '(dua jam kemudian) 👀', 'Assets/Character/Li Haoran/Li Haoran.png', 0, 0, 102, 0, 0, 10, '', 0, ''),
(15469, 15469, 'EV1412_CANCEL', 'Haoran (WeChat)', 'no worries, rest up. we''ll carry. badly. but we''ll carry', 'Assets/Character/Li Haoran/Li Haoran.png', 0, 0, 102, 0, 0, 10, '', 0, ''),

-- ==================== 1420-1422 PENANDA KALENDER (15500-15549) ====================
-- 1420 Minggu UTS
(15500, 15500, 'EV1420_01', '', 'Grup kelas tidak seramai biasanya. Hanya satu pesan yang di-pin pagi ini: jadwal ujian dalam bentuk tabel, nama mata kuliah, tanggal, nomor ruangan.', '', 15501, 0, 0, 0, 0, 10, '', 0, ''),
(15501, 15501, 'EV1420_02', '', 'Di perpustakaan, kursi di dekat stopkontak sudah terisi sebelum jam delapan. Tas-tas diletakkan di kursi kosong sebagai tanda. Pemiliknya entah di mana.', '', 15502, 0, 0, 0, 0, 10, '', 0, ''),
(15502, 15502, 'EV1420_03', '', 'Aku menemukan satu kursi di ujung, di bawah lampu yang berkedip setiap beberapa menit, dan membuka catatan minggu pertama. Tulisanku sendiri di halaman awal terlihat seperti tulisan orang lain.', '', 0, 0, 0, 0, 0, 10, '', 0, ''),

-- 1421 Musim Dingin
(15515, 15515, 'EV1421_01', '', 'Angin dari arah laut berubah dalam satu malam.', '', 15516, 0, 0, 0, 0, 10, '', 0, ''),
(15516, 15516, 'EV1421_02', '', 'Pagi ini napasku terlihat waktu keluar asrama. Mahasiswa lain sudah memakai jaket tebal yang entah kapan mereka keluarkan. Aku masih memakai jaket yang kubawa dari Indonesia, yang kupikir sudah tebal.', '', 15517, 0, 0, 0, 0, 10, '', 0, ''),
(15517, 15517, 'EV1421_03', '', 'Radiator di kamar asrama masih dingin waktu kusentuh. Kata papan pengumuman di lantai satu, pemanas baru menyala pertengahan bulan.', '', 15518, 0, 0, 0, 0, 10, '', 0, ''),
(15518, 15518, 'EV1421_RGX', '', '', '', 15519, 0, 0, 0, 0, 10, 'GX:104 >= @companion_min_guanxi', 0, ''),
(15519, 15519, 'EV1421_EDEL', 'Edelweiss (WeChat)', 'Udah liat ramalan cuaca? Pake dua lapis. Serius. Tahun pertamaku aku cuma pake satu, terus seminggu flu.', 'Assets/Character/Edelweiss/Edelweiss.png', 0, 0, 104, 0, 0, 10, '', 0, ''),

-- 1422 Minggu UAS
(15530, 15530, 'EV1422_01', '', 'Lampu perpustakaan sudah menyala waktu aku datang, padahal langit di luar masih gelap.', '', 15531, 0, 0, 0, 0, 10, '', 0, ''),
(15531, 15531, 'EV1422_02', '', 'Di meja panjang lantai tiga, catatan orang-orang bertumpuk lebih tinggi daripada minggu UTS. Seseorang tertidur dengan kepala di atas lengan, pulpen masih di tangan.', '', 15532, 0, 0, 0, 0, 10, '', 0, ''),
(15532, 15532, 'EV1422_RHR', '', '', '', 15533, 0, 0, 0, 0, 10, 'DONE:1130', 15534, ''),
(15533, 15533, 'EV1422_HR', '', 'Di meja seberang, Haoran melambai kecil tanpa mengangkat kepala dari laptopnya. Gelas kopinya ada tiga, dan dua di antaranya kosong.', 'Assets/Character/Li Haoran/Li Haoran.png', 15534, 0, 102, 0, 0, 10, '', 0, ''),
(15534, 15534, 'EV1422_REDEL', '', '', '', 15535, 0, 0, 0, 0, 10, 'GX:104 >= @companion_min_guanxi', 15536, ''),
(15535, 15535, 'EV1422_EDEL', '', 'Di meja sebelahnya, Edelweiss sedang menggarisbawahi buku dengan tiga warna stabilo berbeda. Dia tidak melihatku. Dia tidak melihat apa pun selain halaman di depannya.', 'Assets/Character/Edelweiss/Edelweiss.png', 15536, 0, 104, 0, 0, 10, '', 0, ''),
(15536, 15536, 'EV1422_03', '', 'Sepuluh hari lagi.', '', 0, 0, 0, 0, 0, 10, '', 0, '');

INSERT INTO tbl_dialogue_options (
    option_id, dialogue_id, node_id, option_text, next_dialogue_id, next_node_id,
    target_npc_id, stat_gain_guanxi_npc_id, delta_guanxi, effect_guanxi, stat_gain_guanxi_amount,
    delta_etiq, effect_etiquette, stat_gain_etiquette,
    delta_lang, effect_language, stat_gain_language,
    delta_mh, effect_mental,
    set_flag_key, set_flag_name, set_flag_value, set_flag_val,
    response_code, condition_expr, action_code
) VALUES
-- Pilihan 1401 Koreksi Dosen di Grup Kelas (node 15310)
(15301, 15310, 15310, '[Jelaskan di grup] "老师，我用的是群里的模板。"', 15312, 15312, 101, 101, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 'e1401_bantah_grup', 'e1401_bantah_grup', 1, 1, 'GROUP_ARGUE_PUBLIC', '', 'ADD_GX:102:-2'),
(15302, 15310, 15310, '[Iyakan di grup, jelaskan lewat chat pribadi]', 15320, 15320, 101, 101, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 'e1401_iyakan_privat', 'e1401_iyakan_privat', 1, 1, 'DECLINE_PUBLIC_YES', '', ''),
(15303, 15310, 15310, '[Iyakan, perbaiki diam-diam]', 15327, 15327, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 'e1401_diam_perbaiki', 'e1401_diam_perbaiki', 1, 1, '', '', ''),
(15304, 15310, 15310, '[Tanya Haoran dulu lewat chat pribadi]', 15331, 15331, 101, 101, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 'e1401_lewat_haoran', 'e1401_lewat_haoran', 1, 1, 'DECLINE_SILENT', '', 'ADD_GX:102:2; RESET_DS:102'),

-- Opsi pembuka WeChat Composer di cabang 1401-B (node 15322)
(15311, 15322, 15322, 'Susun pesan WeChat pribadi ke Dosen Xiang Bai', 15323, 15323, 101, 101, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, '', '', 1, 1, '', '', 'OPEN_WECHAT_COMPOSER:101:15323:15324'),

-- Pilihan 1410 Ajakan Edelweiss (node 15360)
(15351, 15360, 15360, 'Otw.', 15361, 15361, 104, 104, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, '', '', 1, 1, '', '', 'APPLY_ACTIVITY:SO-01:npc=104; CONSUME_SLOT_ON_COMPLETE'),
(15352, 15360, 15360, 'Siang ini ada tugas. Minggu ini kita ke sana ya, aku yang traktir.', 15362, 15362, 104, 104, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, '', '', 1, 1, 'DECLINE_SOFT_PROMISE', '', ''),
(15353, 15360, 15360, 'Nggak dulu.', 15363, 15363, 104, 104, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, '', '', 1, 1, 'DECLINE_BLUNT', '', ''),
(15354, 15360, 15360, 'Boleh, bentar ya. (batalkan satu blok kemudian)', 15364, 15364, 104, 104, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, '', '', 1, 1, 'DECLINE_PUBLIC_YES', '', 'DEFER_DIALOGUE_NEXT_BLOCK:15365'),
(15355, 15360, 15360, '[Tidak membalas]', 15367, 15367, 104, 104, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, '', '', 1, 1, 'DECLINE_SILENT', '', ''),

-- Pilihan 1411 Ajakan Yang Mei (node 15410)
(15401, 15410, 15410, 'I''m in. See you tonight.', 15411, 15411, 103, 103, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, '', '', 1, 1, '', '', 'FORCE_ACTIVITY_NEXT_BLOCK:SO-06:npc=103:cancel=15418'),
(15402, 15410, 15410, 'I have an assignment tonight. Next week, I promise.', 15412, 15412, 103, 103, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, '', '', 1, 1, 'DECLINE_SOFT_PROMISE', '', ''),
(15403, 15410, 15410, 'Not tonight, sorry.', 15413, 15413, 103, 103, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, '', '', 1, 1, 'DECLINE_BLUNT', '', ''),
(15404, 15410, 15410, 'Sure, I''ll come. (batalkan satu blok kemudian)', 15414, 15414, 103, 103, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, '', '', 1, 1, 'DECLINE_PUBLIC_YES', '', 'DEFER_DIALOGUE_NEXT_BLOCK:15415'),
(15405, 15410, 15410, '[Tidak membalas]', 15417, 15417, 103, 103, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, '', '', 1, 1, 'DECLINE_SILENT', '', ''),

-- Pilihan 1412 Ajakan Li Haoran (node 15461)
(15451, 15461, 15461, 'I''m in.', 15462, 15462, 102, 102, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, '', '', 1, 1, '', '', 'FORCE_ACTIVITY_NEXT_BLOCK:SO-05:npc=102:cancel=15469'),
(15452, 15461, 15461, 'Got an assignment tonight. Next week for sure.', 15463, 15463, 102, 102, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, '', '', 1, 1, 'DECLINE_SOFT_PROMISE', '', ''),
(15453, 15461, 15461, 'Not tonight.', 15464, 15464, 102, 102, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, '', '', 1, 1, 'DECLINE_BLUNT', '', ''),
(15454, 15461, 15461, 'Sure. (batalkan satu blok kemudian)', 15465, 15465, 102, 102, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, '', '', 1, 1, 'DECLINE_PUBLIC_YES', '', 'DEFER_DIALOGUE_NEXT_BLOCK:15466'),
(15455, 15461, 15461, '[Tidak membalas]', 15468, 15468, 102, 102, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, '', '', 1, 1, 'DECLINE_SILENT', '', '');

-- ==================== REGISTRASI EVENT 1401, 1410-1412, 1420-1422 ====================
INSERT OR REPLACE INTO tbl_events (
    event_id, event_title, npc_id, min_day, max_day, time_block, day_type,
    min_lang, min_etiq, min_mh, max_mh, min_ph, max_ph, min_theory, min_practice,
    min_guanxi, min_affection_state, min_rumor_level, prereq_event_id,
    req_flag_name, req_flag_val, priority, start_node_id, is_repeatable, is_completed,
    event_name, day_trigger, day_end, time_slot, is_workday,
    required_language, required_etiquette, required_flag_key, required_flag_value,
    start_dialogue_id, fail_language_node_id, fail_mianzi_node_id,
    trigger_point, trigger_param, repeat_mode, cooldown_days, toast_text,
    chain_after, blocked_by_status, is_npc_initiative, condition_expr,
    on_start_action, on_complete_action, is_enabled
) VALUES
(1401, 'Koreksi Dosen di Grup Kelas', 101, 10, 15, 'Malam', 'Workday',
 0, 0, 0, 100, 0, 100, 0, 0,
 0, 0, 0, NULL,
 NULL, 1, 55, 15300, 0, 0,
 'EV1401_KOREKSI_DOSEN', 10, 15, 'Evening', 1,
 0, 0, NULL, 1,
 15300, 0, 0,
 'BLOCK_START', '', 'ONCE', 0, NULL,
 NULL, '', 0, 'DONE:1130',
 '', '', 1),

(1410, 'Ajakan WeChat Edelweiss (Q11)', 104, 8, 59, 'Siang', 'Any',
 0, 0, 0, 100, 0, 100, 0, 0,
 0, 0, 0, NULL,
 NULL, 1, 50, 15350, 1, 0,
 'EV1410_AJAKAN_EDELWEISS', 8, 59, 'Afternoon', 0,
 0, 0, NULL, 1,
 15350, 0, 0,
 'BLOCK_START', '', 'ONCE_PER_DAY', 7, NULL,
 NULL, 'Burnout', 1, 'GX:104 >= @companion_min_guanxi',
 '', '', 1),

(1411, 'Ajakan WeChat Yang Mei (Q11)', 103, 8, 59, 'Siang', 'Any',
 0, 0, 0, 100, 0, 100, 0, 0,
 0, 0, 0, NULL,
 NULL, 1, 50, 15400, 1, 0,
 'EV1411_AJAKAN_YANGMEI', 8, 59, 'Afternoon', 0,
 0, 0, NULL, 1,
 15400, 0, 0,
 'BLOCK_START', '', 'ONCE_PER_DAY', 7, NULL,
 NULL, 'Burnout', 1, 'GX:103 >= @companion_min_guanxi && !AWAY:103',
 '', '', 1),

(1412, 'Ajakan WeChat Li Haoran (Q11)', 102, 8, 59, 'Siang', 'Any',
 0, 0, 0, 100, 0, 100, 0, 0,
 0, 0, 0, NULL,
 NULL, 1, 50, 15450, 1, 0,
 'EV1412_AJAKAN_HAORAN', 8, 59, 'Afternoon', 0,
 0, 0, NULL, 1,
 15450, 0, 0,
 'BLOCK_START', '', 'ONCE_PER_DAY', 7, NULL,
 NULL, 'Burnout', 1, 'GX:102 >= @companion_min_guanxi && !AWAY:102',
 '', '', 1),

(1420, 'Penanda Kalender: Minggu UTS', NULL, 1, 60, 'Pagi', 'Any',
 0, 0, 0, 100, 0, 100, 0, 0,
 0, 0, 0, NULL,
 NULL, 1, 66, 15500, 0, 0,
 'EV1420_CAL_UTS', 1, 60, 'Morning', 0,
 0, 0, NULL, 1,
 15500, 0, 0,
 'BLOCK_START', '', 'ONCE', 0, NULL,
 NULL, '', 0, 'DAY == @cal_uts_start',
 'HUD_STATUS:UTS:on', '', 1),

(1421, 'Penanda Kalender: Musim Dingin', NULL, 1, 60, 'Pagi', 'Any',
 0, 0, 0, 100, 0, 100, 0, 0,
 0, 0, 0, NULL,
 NULL, 1, 66, 15515, 0, 0,
 'EV1421_CAL_WINTER', 1, 60, 'Morning', 0,
 0, 0, NULL, 1,
 15515, 0, 0,
 'BLOCK_START', '', 'ONCE', 0, NULL,
 NULL, '', 0, 'DAY == @cal_winter_start',
 'HUD_STATUS:WINTER:on', '', 1),

(1422, 'Penanda Kalender: Minggu UAS', NULL, 1, 60, 'Pagi', 'Any',
 0, 0, 0, 100, 0, 100, 0, 0,
 0, 0, 0, NULL,
 NULL, 1, 66, 15530, 0, 0,
 'EV1422_CAL_UAS', 1, 60, 'Morning', 0,
 0, 0, NULL, 1,
 15530, 0, 0,
 'BLOCK_START', '', 'ONCE', 0, NULL,
 NULL, '', 0, 'DAY == @cal_uas_start',
 'HUD_STATUS:UAS:on', '', 1);

-- ==================== CERMIN tbl_game_events ====================
INSERT OR REPLACE INTO tbl_game_events (
    event_id, event_code, event_name, priority, start_day, end_day, time_block, day_type,
    req_npc_id, req_min_affection_state, req_min_guanxi, req_min_ph, req_max_ph,
    req_min_mh, req_max_mh, req_min_acad_theory, req_min_acad_practice,
    req_min_lang, req_min_etiquette, req_rumor_level, req_flags, set_flags,
    dialogue_node_id, prereq_event_id, is_repeatable, is_completed, cost_time_block,
    trigger_point, trigger_param, repeat_mode, cooldown_days, toast_text,
    chain_after, blocked_by_status, is_npc_initiative, condition_expr,
    on_start_action, on_complete_action, is_enabled
) VALUES
(1401, 'EV1401_KOREKSI_DOSEN', 'Koreksi Dosen di Grup Kelas', 55, 10, 15, 'Malam', 1,
 101, 0, 0, 0, 100, 0, 100, 0, 0, 0, 0, -1, NULL, NULL,
 15300, 0, 0, 0, 0,
 'BLOCK_START', '', 'ONCE', 0, NULL, NULL, '', 0, 'DONE:1130', '', '', 1),

(1410, 'EV1410_AJAKAN_EDELWEISS', 'Ajakan WeChat Edelweiss (Q11)', 50, 8, 59, 'Siang', 0,
 104, 0, 0, 0, 100, 0, 100, 0, 0, 0, 0, -1, NULL, NULL,
 15350, 0, 1, 0, 0,
 'BLOCK_START', '', 'ONCE_PER_DAY', 7, NULL, NULL, 'Burnout', 1, 'GX:104 >= @companion_min_guanxi', '', '', 1),

(1411, 'EV1411_AJAKAN_YANGMEI', 'Ajakan WeChat Yang Mei (Q11)', 50, 8, 59, 'Siang', 0,
 103, 0, 0, 0, 100, 0, 100, 0, 0, 0, 0, -1, NULL, NULL,
 15400, 0, 1, 0, 0,
 'BLOCK_START', '', 'ONCE_PER_DAY', 7, NULL, NULL, 'Burnout', 1, 'GX:103 >= @companion_min_guanxi && !AWAY:103', '', '', 1),

(1412, 'EV1412_AJAKAN_HAORAN', 'Ajakan WeChat Li Haoran (Q11)', 50, 8, 59, 'Siang', 0,
 102, 0, 0, 0, 100, 0, 100, 0, 0, 0, 0, -1, NULL, NULL,
 15450, 0, 1, 0, 0,
 'BLOCK_START', '', 'ONCE_PER_DAY', 7, NULL, NULL, 'Burnout', 1, 'GX:102 >= @companion_min_guanxi && !AWAY:102', '', '', 1),

(1420, 'EV1420_CAL_UTS', 'Penanda Kalender: Minggu UTS', 66, 1, 60, 'Pagi', 0,
 0, 0, 0, 0, 100, 0, 100, 0, 0, 0, 0, -1, NULL, NULL,
 15500, 0, 0, 0, 0,
 'BLOCK_START', '', 'ONCE', 0, NULL, NULL, '', 0, 'DAY == @cal_uts_start', 'HUD_STATUS:UTS:on', '', 1),

(1421, 'EV1421_CAL_WINTER', 'Penanda Kalender: Musim Dingin', 66, 1, 60, 'Pagi', 0,
 0, 0, 0, 0, 100, 0, 100, 0, 0, 0, 0, -1, NULL, NULL,
 15515, 0, 0, 0, 0,
 'BLOCK_START', '', 'ONCE', 0, NULL, NULL, '', 0, 'DAY == @cal_winter_start', 'HUD_STATUS:WINTER:on', '', 1),

(1422, 'EV1422_CAL_UAS', 'Penanda Kalender: Minggu UAS', 66, 1, 60, 'Pagi', 0,
 0, 0, 0, 0, 100, 0, 100, 0, 0, 0, 0, -1, NULL, NULL,
 15530, 0, 0, 0, 0,
 'BLOCK_START', '', 'ONCE', 0, NULL, NULL, '', 0, 'DAY == @cal_uas_start', 'HUD_STATUS:UAS:on', '', 1);
