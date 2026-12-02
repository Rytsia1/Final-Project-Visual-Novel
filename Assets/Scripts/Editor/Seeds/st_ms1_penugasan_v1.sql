-- ============================================================================
-- Seed Event MAIN STORY ST-MS1: PENUGASAN (Event 1500 — Hari 9-11, batas keras H14)
-- Naskah verbatim dari Assets/AgentDocs/events/st_ms1_penugasan.md
-- Rentang ID: node 16400-16499, option 16400-16499, event_id 1500
-- Juga menonaktifkan Event 9 (Tawaran Riset Dosen Xiang Bai) sesuai Lampiran E S2.
-- Idempoten: aman dijalankan berulang kali.
-- ============================================================================

DELETE FROM tbl_dialogue_options WHERE option_id BETWEEN 16400 AND 16499 OR node_id BETWEEN 16400 AND 16499;
DELETE FROM tbl_dialogue_nodes WHERE node_id BETWEEN 16400 AND 16499;

-- Lampiran E S2 & T12: Nonaktifkan Event 9 (tumpang tindih dengan Proyek Bimbingan)
UPDATE tbl_events SET is_enabled = 0 WHERE event_id = 9;

INSERT INTO tbl_dialogue_nodes (
    node_id, dialogue_id, dialogue_code, speaker_name, dialogue_text, character_sprite_path,
    next_dialogue_id, has_options, npc_id, req_language, req_etiquette, priority,
    condition_expr, alt_next_node_id, bg_texture
) VALUES
-- ==================== ADEGAN 1 — SEPULUH MENIT TERAKHIR (16400-16417) ====================
(16400, 16400, 'STMS1_01', '', 'Sepuluh menit sebelum kuliah selesai, Xiang Bai menutup spidolnya. Bunyi tutupnya kecil, tapi seisi ruangan ikut menutup sesuatu: buku, tas, mulut.', '', 16401, 0, 0, 0, 0, 10, '', 0, 'Textures/Backgrounds/bg_classroom_lecture'),
(16401, 16401, 'STMS1_02', '', 'Dia tidak memberi aba-aba. Dia berdiri di samping papan dengan kedua tangan di belakang punggung dan menunggu sampai kepala terakhir terangkat.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 16402, 0, 101, 0, 0, 10, '', 0, ''),
(16402, 16402, 'STMS1_03', 'Xiang Bai', '最后十分钟，说一件事。 *(Zuìhòu shí fēnzhōng, shuō yí jiàn shì. — "Sepuluh menit terakhir, satu hal.")*', 'Assets/Character/Xiang Bai/Xiang Bai.png', 16403, 0, 101, 0, 0, 10, '', 0, ''),
(16403, 16403, 'STMS1_R1', '', '', '', 16404, 0, 0, 0, 0, 10, 'LP >= @lp_tier1', 16405, ''),
(16404, 16404, 'STMS1_LP1', '', 'Sepuluh menit terakhir, satu hal. Aku menegakkan punggung lebih cepat daripada yang kuinginkan.', '', 16406, 0, 0, 0, 0, 10, '', 0, ''),
(16405, 16405, 'STMS1_NOLP1', '', 'Aku menangkap 十分钟 dan 一. Itu cukup untuk tahu bahwa ini bukan pengumuman nilai.', '', 16406, 0, 0, 0, 0, 10, '', 0, ''),
(16406, 16406, 'STMS1_04', 'Xiang Bai', '这学期有一个项目。选一个真实存在的问题，收集数据，提出方案，期末汇报。题目自己定。 *(Zhè xuéqī yǒu yí ge xiàngmù. Xuǎn yí ge zhēnshí cúnzài de wèntí, shōují shùjù, tíchū fāng''àn, qīmò huìbào. Tímù zìjǐ dìng. — "Semester ini ada satu proyek. Pilih satu masalah yang nyata, kumpulkan data, ajukan solusi, presentasi di akhir semester. Judul tentukan sendiri.")*', 'Assets/Character/Xiang Bai/Xiang Bai.png', 16407, 0, 101, 0, 0, 10, '', 0, ''),
(16407, 16407, 'STMS1_05', 'Xiang Bai', '提案汇报在中秋假期之后。 *(Tí''àn huìbào zài Zhōngqiū jiàqī zhīhòu. — "Presentasi proposal setelah libur Zhongqiu.")*', 'Assets/Character/Xiang Bai/Xiang Bai.png', 16408, 0, 101, 0, 0, 10, '', 0, ''),
(16408, 16408, 'STMS1_06', '', 'Dia berhenti sejenak. Matanya tidak mencari siapa pun, tapi arahnya jelas.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 16409, 0, 101, 0, 0, 10, '', 0, ''),
(16409, 16409, 'STMS1_07', 'Xiang Bai', '交换生的项目，由我直接指导。 *(Jiāohuànshēng de xiàngmù, yóu wǒ zhíjiē zhǐdǎo. — "Proyek mahasiswa pertukaran, saya bimbing langsung.")*', 'Assets/Character/Xiang Bai/Xiang Bai.png', 16410, 0, 101, 0, 0, 10, '', 0, ''),
(16410, 16410, 'STMS1_08', '', 'Beberapa kepala menoleh ke arahku. Sisanya pura-pura tidak. Aku baru ingat bahwa di ruangan ini, aku satu-satunya yang dimaksud.', '', 16411, 0, 0, 0, 0, 10, '', 0, ''),
(16411, 16411, 'STMS1_09', '', 'Dari baris belakang, sebuah ponsel berdering. Bukan dering biasa. Itu lagu pop dengan volume penuh, dengan bagian reff yang paling keras. Pemiliknya menyambar tasnya dengan dua tangan, seperti memadamkan api.', '', 16412, 0, 0, 0, 0, 10, '', 0, ''),
(16412, 16412, 'STMS1_10', '', 'Xiang Bai berhenti di tengah napas. Hanya setengah detik. Tangan yang memegang spidol mengencang, dan buku jarinya memutih. Lalu bahunya turun lagi.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 16413, 0, 101, 0, 0, 10, '', 0, ''),
(16413, 16413, 'STMS1_11', 'Xiang Bai', '手机。 *(Shǒujī. — "Ponsel.")*', 'Assets/Character/Xiang Bai/Xiang Bai.png', 16414, 0, 101, 0, 0, 10, '', 0, ''),
(16414, 16414, 'STMS1_12', '', 'Dering itu mati. Dia melanjutkan tepat dari kata yang tadi terputus, dengan nada yang sama persis. Hanya spidolnya yang belum dia lepas.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 16415, 0, 101, 0, 0, 10, '', 0, ''),
(16415, 16415, 'STMS1_13', 'Xiang Bai', '简报已经发到智学通上。有问题，现在问。 *(Jiǎnbào yǐjīng fā dào Zhìxuétōng shàng. Yǒu wèntí, xiànzài wèn. — "Brief sudah diunggah di Zhixuetong. Ada pertanyaan, tanyakan sekarang.")*', 'Assets/Character/Xiang Bai/Xiang Bai.png', 16416, 0, 101, 0, 0, 10, '', 0, ''),
(16416, 16416, 'STMS1_14', '', 'Ponselku bergetar sekali. Notifikasi dari 智学通, satu berkas baru. Aku belum membukanya. Tidak ada yang mengangkat tangan. Ruangan menahan napas, lima detik, enam. Xiang Bai menunggu. Dia tidak melihat jam. Aku punya satu pertanyaan, dan belum satu baris pun dari brief itu kubaca.', '', 16417, 0, 0, 0, 0, 10, '', 0, ''),
(16417, 16417, 'STMS1_CH', '', '', '', 0, 1, 0, 0, 0, 10, '', 0, ''),

-- ==================== ADEGAN 2A — DI DEPAN KELAS (16420-16435) ====================
(16420, 16420, 'STMS1_2A_01', '', 'Tanganku sudah di atas sebelum aku selesai memutuskannya.', '', 16421, 0, 0, 0, 0, 10, '', 0, ''),
(16421, 16421, 'STMS1_2A_02', 'Xiang Bai', '请说。 *(Qǐng shuō. — "Silakan.")*', 'Assets/Character/Xiang Bai/Xiang Bai.png', 16422, 0, 101, 0, 0, 10, '', 0, ''),
(16422, 16422, 'STMS1_2A_R1', '', '', '', 16423, 0, 0, 0, 0, 10, 'LP >= @lp_tier1', 16425, ''),
(16423, 16423, 'STMS1_2A_LP1', 'Devano', '老师，我可以请同学帮忙吗？ *(Lǎoshī, wǒ kěyǐ qǐng tóngxué bāngmáng ma? — "Laoshi, bolehkah saya meminta bantuan teman?")*', '', 16424, 0, 0, 0, 0, 10, '', 0, ''),
(16424, 16424, 'STMS1_2A_LP2', '', 'Kalimatnya pendek dan tidak ada yang salah dengannya. Itu lebih dari yang kuharapkan dari pagi ini.', '', 16428, 0, 0, 0, 0, 10, '', 0, ''),
(16425, 16425, 'STMS1_2A_NOLP1', 'Devano', 'Laoshi, sorry, may I ask in English? Can I get help from my classmates?', '', 16426, 0, 0, 0, 0, 10, '', 0, ''),
(16426, 16426, 'STMS1_2A_NOLP2', 'Xiang Bai', 'Please. *(dalam bahasa Inggris)*', 'Assets/Character/Xiang Bai/Xiang Bai.png', 16427, 0, 101, 0, 0, 10, '', 0, ''),
(16427, 16427, 'STMS1_2A_NOLP3', '', 'Dia mengatakannya dengan tenang. Seisi ruangan menoleh sedikit, lalu menunduk lagi seperti orang yang sedang mendengar sesuatu yang tidak ingin ketahuan mereka dengar.', '', 16428, 0, 0, 0, 0, 10, '', 0, ''),
(16428, 16428, 'STMS1_2A_03', '', 'Xiang Bai tidak langsung menjawab. Dua detik. Di ruangan sebesar ini, dua detik terasa seperti bagian dari kalimatnya.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 16429, 0, 101, 0, 0, 10, '', 0, ''),
(16429, 16429, 'STMS1_2A_04', 'Xiang Bai', '简报第三条。 *(Jiǎnbào dì-sān tiáo. — "Butir ketiga brief.")*', 'Assets/Character/Xiang Bai/Xiang Bai.png', 16430, 0, 101, 0, 0, 10, '', 0, ''),
(16430, 16430, 'STMS1_2A_05', 'Xiang Bai', 'Item three. Assistance is permitted, if it is stated in your report. *(dalam bahasa Inggris, satu kali, tanpa diulang)*', 'Assets/Character/Xiang Bai/Xiang Bai.png', 16431, 0, 101, 0, 0, 10, '', 0, ''),
(16431, 16431, 'STMS1_2A_06', 'Xiang Bai', '下次，课后来问。 *(Xià cì, kèhòu lái wèn. — "Lain kali, tanyakan setelah kelas.")*', 'Assets/Character/Xiang Bai/Xiang Bai.png', 16432, 0, 101, 0, 0, 10, '', 0, ''),
(16432, 16432, 'STMS1_2A_07', '', 'Dia menulis sesuatu di buku catatannya yang bersih. Aku tidak bisa melihat apa. Dia tidak terlihat marah. Dia terlihat seperti seseorang yang menambahkan satu baris data. Aku membuka brief di bawah meja. Butir ketiga memang ada. Panjangnya dua baris.', '', 16433, 0, 0, 0, 0, 10, '', 0, ''),
(16433, 16433, 'STMS1_2A_R2', '', '', '', 16434, 0, 0, 0, 0, 10, 'KNOWN:102', 16470, ''),
(16434, 16434, 'STMS1_2A_HR1', '', 'Layar ponselku menyala satu kali sebelum kelas bubar.', '', 16435, 0, 0, 0, 0, 10, '', 0, ''),
(16435, 16435, 'STMS1_2A_HR2', 'Haoran (Tongxin)', 'relax. he once wrote ''this variable name is a cry for help'' on my code. that means he read it. welcome to the club', 'Assets/Character/Li Haoran/Li Haoran.png', 16470, 0, 102, 0, 0, 10, '', 0, ''),

-- ==================== ADEGAN 2B — JAM KERJA (16440-16468) ====================
(16440, 16440, 'STMS1_2B_01', '', 'Aku membaca brief itu dua kali sebelum kelas bubar, dan sekali lagi sambil makan. Butir ketiga tidak menjawab pertanyaanku. Itu justru yang kuperlukan.', '', 16441, 0, 0, 0, 0, 10, '', 0, 'Textures/Backgrounds/bg_professor_office'),
(16441, 16441, 'STMS1_2B_02', '', 'Pukul dua belas empat puluh. Lorong dosen lebih dingin daripada lantai lain. Mungkin hanya perasaanku. Di pintu ujung tertempel selembar kertas dengan huruf tegak yang rapi: *办公室时间：工作日 12:30–13:30.* *(Bàngōngshì shíjiān: gōngzuòrì shí''èr diǎn bàn dào shísān diǎn bàn. — "Jam kerja: hari kerja 12.30 sampai 13.30.")*', '', 16442, 0, 0, 0, 0, 10, '', 0, ''),
(16442, 16442, 'STMS1_2B_03', '', 'Aku mengetuk dua kali, lalu menunggu.', '', 16443, 0, 0, 0, 0, 10, '', 0, ''),
(16443, 16443, 'STMS1_2B_04', 'Xiang Bai', '请进。 *(Qǐng jìn. — "Silakan masuk.")*', 'Assets/Character/Xiang Bai/Xiang Bai.png', 16444, 0, 101, 0, 0, 10, '', 0, ''),
(16444, 16444, 'STMS1_2B_05', '', 'Ruangannya lebih kecil daripada yang kubayangkan. Meja, rak, laptop, tumpukan berkas yang disusun menurut tinggi. Di sudut meja ada cangkir kecil dari porselen putih, dengan teh hijau di dalamnya yang masih mengepul tipis.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 16445, 0, 101, 0, 0, 10, '', 0, ''),
(16445, 16445, 'STMS1_2B_06', '', 'Dia tidak mengangkat kepala. Dia menyelesaikan satu baris di layar, menekan satu tombol, dan baru menoleh.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 16446, 0, 101, 0, 0, 10, '', 0, ''),
(16446, 16446, 'STMS1_2B_R1', '', '', '', 16447, 0, 0, 0, 0, 10, 'CE >= @gate_d4_ce', 16450, ''),
(16447, 16447, 'STMS1_2B_CE1_Y1', 'Devano', '老师好。 *(Lǎoshī hǎo. — "Selamat siang, Laoshi.")*', '', 16448, 0, 0, 0, 0, 10, '', 0, ''),
(16448, 16448, 'STMS1_2B_CE1_Y2', '', 'Aku tetap berdiri sampai dia menyuruhku duduk. Itu hal kecil yang kuamati dari cara mahasiswa lain berdiri di depan pintu ini.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 16449, 0, 101, 0, 0, 10, '', 0, ''),
(16449, 16449, 'STMS1_2B_CE1_Y3', 'Xiang Bai', '坐。 *(Zuò. — "Duduk.")*', 'Assets/Character/Xiang Bai/Xiang Bai.png', 16452, 0, 101, 0, 0, 10, '', 0, ''),
(16450, 16450, 'STMS1_2B_CE1_N1', 'Devano', '老师好。 *(Lǎoshī hǎo. — "Selamat siang, Laoshi.")*', '', 16451, 0, 0, 0, 0, 10, '', 0, ''),
(16451, 16451, 'STMS1_2B_CE1_N2', '', 'Aku sudah duduk sebelum dia menyuruhku. Alisnya naik, setengah milimeter, lalu kembali. Dia tidak berkata apa-apa.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 16452, 0, 101, 0, 0, 10, '', 0, ''),
(16452, 16452, 'STMS1_2B_R2', '', '', '', 16453, 0, 0, 0, 0, 10, 'LP >= @lp_tier1', 16454, ''),
(16453, 16453, 'STMS1_2B_LP_Y', '', 'Aku mengucapkan pertanyaanku dalam bahasa Mandarin yang kupilih kata demi kata. Dia mendengarkan sampai habis dan menjawab dengan kecepatan yang disesuaikan, sedikit lebih lambat daripada di kelas.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 16456, 0, 101, 0, 0, 10, '', 0, ''),
(16454, 16454, 'STMS1_2B_LP_N1', '', 'Aku sampai di kalimat kedua sebelum kehabisan kata.', '', 16455, 0, 0, 0, 0, 10, '', 0, ''),
(16455, 16455, 'STMS1_2B_LP_N2', 'Xiang Bai', 'English is fine. Be specific. *(dalam bahasa Inggris, tanpa nada apa pun)*', 'Assets/Character/Xiang Bai/Xiang Bai.png', 16456, 0, 101, 0, 0, 10, '', 0, ''),
(16456, 16456, 'STMS1_2B_07', 'Devano', 'Laoshi, what would make a proposal good, in your view?', '', 16457, 0, 0, 0, 0, 10, '', 0, ''),
(16457, 16457, 'STMS1_2B_08', '', 'Dia menyandarkan punggung. Jari-jarinya bertaut di atas meja.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 16458, 0, 101, 0, 0, 10, '', 0, ''),
(16458, 16458, 'STMS1_2B_09', 'Xiang Bai', 'Data. A claim without data is an opinion, and I do not grade opinions.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 16459, 0, 101, 0, 0, 10, '', 0, ''),
(16459, 16459, 'STMS1_2B_10', 'Xiang Bai', 'When you write to me, use 您, and greet first. Not after ten at night. I will answer tomorrow either way.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 16460, 0, 101, 0, 0, 10, '', 0, ''),
(16460, 16460, 'STMS1_2B_11', 'Xiang Bai', 'Item three of the brief. People will help you. Write their names down. Whoever helps you and is not named, I will hear about eventually.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 16461, 0, 101, 0, 0, 10, '', 0, ''),
(16461, 16461, 'STMS1_2B_12', '', 'Aku mengangguk. Itu sebuah daftar, dan daftar adalah sesuatu yang bisa kuikuti.', '', 16462, 0, 0, 0, 0, 10, '', 0, ''),
(16462, 16462, 'STMS1_2B_13', '', 'Dia berdiri tanpa suara, mengambil cangkir kedua dari rak di belakangnya, dan menuang dari teko kecil di meja. Tidak bertanya apakah aku mau. Dia meletakkannya di depanku dan kembali duduk, dan kembali ke layarnya, seolah-olah tidak ada yang terjadi.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 16463, 0, 101, 0, 0, 10, '', 0, ''),
(16463, 16463, 'STMS1_2B_R3', '', '', '', 16464, 0, 0, 0, 0, 10, 'CE >= @gate_d4_ce', 16465, ''),
(16464, 16464, 'STMS1_2B_CE2_Y', '', 'Aku menerimanya dengan dua tangan, seperti yang kulihat orang lain lakukan. Teh itu pahit dan wangi, seperti daun yang pernah hidup di tempat yang lebih tinggi.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 16466, 0, 101, 0, 0, 10, '', 0, ''),
(16465, 16465, 'STMS1_2B_CE2_N', '', 'Aku mengambilnya dengan satu tangan. Dia melirik tanganku sebentar, dan tidak berkata apa-apa. Teh itu pahit dan wangi.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 16466, 0, 101, 0, 0, 10, '', 0, ''),
(16466, 16466, 'STMS1_2B_14', '', 'Aku menghabiskannya dalam tiga tegukan, karena tidak tahu cara lain menolak dengan sopan. Saat aku berdiri untuk pergi, dia tidak menoleh.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 16467, 0, 101, 0, 0, 10, '', 0, ''),
(16467, 16467, 'STMS1_2B_15', 'Xiang Bai', '问得好。 *(Wèn de hǎo. — "Pertanyaan yang bagus.")*', 'Assets/Character/Xiang Bai/Xiang Bai.png', 16468, 0, 101, 0, 0, 10, '', 0, ''),
(16468, 16468, 'STMS1_2B_16', '', 'Hanya itu. Aku menutup pintu pelan sampai bunyi kliknya hampir tidak terdengar.', '', 16470, 0, 0, 0, 0, 10, '', 0, ''),

-- ==================== GABUNG — BARIS KOSONG (16470-16477) ====================
(16470, 16470, 'STMS1_G_01', '', 'Aku membuka 智学通 lagi. Berkas itu bernama *项目简报 / Project Brief*, dan hanya satu halaman.', '', 16471, 0, 0, 0, 0, 10, '', 0, ''),
(16471, 16471, 'STMS1_G_02', '', '1. 题目自定。 *(Tímù zìdìng. — "Judul ditentukan sendiri.")* — 2. 至少三个数据来源。 *(Zhìshǎo sān ge shùjù láiyuán. — "Minimal tiga sumber data.")* — 3. 可请他人协助，须在报告中注明。 *(Kě qǐng tārén xiézhù, xū zài bàogào zhōng zhùmíng. — "Boleh meminta bantuan orang lain; wajib dicantumkan dalam laporan.")* — 4. 提案汇报：中秋假期后。 *(Tí''àn huìbào: Zhōngqiū jiàqī hòu. — "Presentasi proposal: setelah libur Zhongqiu.")* — 5. 期末汇报。 *(Qīmò huìbào. — "Presentasi akhir.")*', '', 16472, 0, 0, 0, 0, 10, '', 0, ''),
(16472, 16472, 'STMS1_G_03', '', 'Di bawahnya ada satu baris lagi, dengan garis di tempat jawaban: 题目：______________ *(Tímù: — "Judul:")*. Garis kosong itu tidak menunggu lama. Ada satu masalah yang sudah lama tidak mau pergi dari kepalaku, dan sekarang ia punya tempat.', '', 16473, 0, 0, 0, 0, 10, '', 0, ''),
(16473, 16473, 'STMS1_G_04', '', 'Aku mengetik pelan-pelan, karena judulnya panjang dan aku tidak mau salah huruf. 题目：*Churn Early-Warning Context Graph with Evidence-Cited AI Answers*', '', 16474, 0, 0, 0, 0, 10, '', 0, ''),
(16474, 16474, 'STMS1_G_05', '', 'Perusahaan kehilangan pelanggan diam-diam, dan baru sadar setelah angkanya turun. Sistem yang bisa memperingatkan lebih awal sudah ada. Yang jarang ada adalah sistem yang menunjukkan dari mana jawabannya berasal.', '', 16475, 0, 0, 0, 0, 10, '', 0, ''),
(16475, 16475, 'STMS1_G_R1', '', '', '', 16476, 0, 0, 0, 0, 10, 'FLAG:ms1_tanya_privat', 16477, ''),
(16476, 16476, 'STMS1_G_PRIV', '', '*A claim without data is an opinion.* Judul ini sudah memuat jawabannya sendiri, di bagian akhir.', '', 16477, 0, 0, 0, 0, 10, '', 0, ''),
(16477, 16477, 'STMS1_G_END', '', 'Judulnya terlalu panjang untuk satu napas. Aku membiarkannya begitu, menyimpan berkasnya, dan menutup laptop.', '', 0, 0, 0, 0, 0, 10, '', 0, '');

INSERT INTO tbl_dialogue_options (
    option_id, dialogue_id, node_id, option_text, next_dialogue_id, next_node_id,
    target_npc_id, delta_guanxi, delta_etiq, delta_lang, delta_mh, set_flag_key, set_flag_name, set_flag_value, set_flag_val,
    response_code, condition_expr, action_code
) VALUES
-- ST-MS1 Pilihan 1 — Lima Detik (node 16417)
(16401, 16417, 16417, '[Angkat tangan dan bertanya sekarang]', 16420, 16420, NULL, 0, 0, 0, 0, 'ms1_tanya_publik', 'ms1_tanya_publik', 1, 1, '', '', ''),
(16402, 16417, 16417, '[Tahan dulu. Baca brief, temui dia di jam kerja]', 16440, 16440, NULL, 0, 0, 0, 0, 'ms1_tanya_privat', 'ms1_tanya_privat', 1, 1, '', '', 'SET_FLAG:ms1_teh=1');

-- ==================== REGISTRASI EVENT 1500 (ST-MS1) ====================
INSERT OR REPLACE INTO tbl_events (
    event_id, event_title, npc_id, min_day, max_day, time_block, day_type,
    min_lang, min_etiq, min_mh, max_mh, min_ph, max_ph, min_theory, min_practice,
    min_guanxi, min_affection_state, min_rumor_level, prereq_event_id,
    req_flag_name, req_flag_val, priority, start_node_id, is_repeatable, is_completed,
    fail_language_node_id, fail_mianzi_node_id,
    trigger_point, trigger_param, repeat_mode, cooldown_days, toast_text,
    chain_after, blocked_by_status, is_npc_initiative, condition_expr,
    on_start_action, on_complete_action, is_enabled
) VALUES
(1500, 'ST-MS1: Penugasan', 101, 9, 14, 'Pagi', 'Any',
 0, 0, 0, 100, 0, 100, 0, 0, 0, 0, 0, NULL, NULL, 1, 88, 16400, 0, 0,
 0, 0,
 'BLOCK_START', '', 'ONCE', 0, NULL, NULL, NULL, 0,
 '((DAY >= 9 && DAY <= 11) && !BURNOUT) || (DAY == 13 && !BURNOUT) || DAY == 14',
 '',
 'SET_FLAG:ms_proyek_aktif=1; SET_FLAG:ms1_aturan_bantuan=1; HUD_STATUS:PROYEK:on',
 1);
