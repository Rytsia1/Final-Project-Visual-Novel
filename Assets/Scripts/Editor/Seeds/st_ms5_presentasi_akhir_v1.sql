-- ============================================================================
-- Seed Event MAIN STORY — ST-MS5A: PRESENTASI AKHIR (Event 1522, H58 Selasa Pagi)
-- Naskah dari Assets/AgentDocs/events/st_ms5_presentasi_akhir.md (Canghai / Lanwan / Tongxin / 智学通 Zhixuetong)
-- Rentang ID: node 17200-17399, option 17201-17243, event_id 1522
-- Idempoten: aman dijalankan berulang kali.
-- ============================================================================

DELETE FROM tbl_dialogue_options WHERE option_id BETWEEN 17200 AND 17399 OR node_id BETWEEN 17200 AND 17399;
DELETE FROM tbl_dialogue_nodes WHERE node_id BETWEEN 17200 AND 17399;

INSERT INTO tbl_dialogue_nodes (
    node_id, dialogue_id, dialogue_code, speaker_name, dialogue_text, character_sprite_path,
    next_dialogue_id, has_options, npc_id, req_language, req_etiquette, priority,
    condition_expr, alt_next_node_id, bg_texture
) VALUES
-- ============================================================================
-- ADEGAN 1 — DAFTAR YANG HAMPIR HABIS (17200-17230)
-- ============================================================================
(17200, 17200, 'STMS5_1_01', '', 'Lorong lantai tiga, depan Ruang Seminar 3. Selasa, 07.40. Cerah. Dingin yang bersih; pemanas belum menyala. Napasku terlihat di udara. Di pintu Ruang Seminar 3 tertempel kertas dengan selotip biru: 期末项目答辩 · 周二 · 第三研讨室 · 每人十二分钟，问答八分钟 · 请带电脑 · 手机静音 *(Sidang proyek akhir semester · Selasa · Ruang Seminar 3 · 12 menit paparan, 8 menit tanya-jawab · Bawa laptop · Ponsel senyap).*', '', 17201, 0, 0, 0, 0, 10, '', 0, 'Textures/Backgrounds/bg_professor_office'),
(17201, 17201, 'STMS5_1_RLP', '', '', '', 17202, 0, 0, 0, 0, 10, 'LP >= @lp_tier1', 17203, ''),
(17202, 17202, 'STMS5_1_LPH', '', 'Aku membaca kertas itu sampai selesai, termasuk angka-angka kecil di bawahnya. Dua belas dan delapan. Dua puluh menit untuk setiap orang, dan aku orang kelima.', '', 17204, 0, 0, 0, 0, 10, '', 0, ''),
(17203, 17203, 'STMS5_1_LPL', '', 'Aku mengenali 十二 dan 八, dan 静音 yang sudah kupelajari. Aku menghitung sisanya dari urutan nama di bawahnya. Dua puluh menit untuk setiap orang, dan namaku kelima.', '', 17204, 0, 0, 0, 0, 10, '', 0, ''),
(17204, 17204, 'STMS5_1_RST', '', 'Di bawah jadwal ada daftar nama dengan pena biru. Tiga nama di atasku sudah dicoret garis tipis. Satu nama di atasku belum: Wang Siyuan.', '', 17205, 0, 0, 0, 0, 10, 'BURNOUT || STATUS:Sick || STATUS:Homesick || STATUS:BrainFog || STATUS:Withdrawn', 17206, ''),
(17205, 17205, 'STMS5_1_ST', '', 'Aku datang dengan tubuh yang terasa setengah langkah di belakang dirinya sendiri. Laptopku sudah terbuka di tangan. Itu satu-satunya yang kupegang dengan yakin.', '', 17206, 0, 0, 0, 0, 10, '', 0, ''),
(17206, 17206, 'STMS5_1_RMSG', '', 'Dari balik pintu terdengar suara seseorang menjawab, tenang, dua kalimat, jeda, lalu satu kalimat lagi. Tidak ada tepuk tangan sejak awal semester.', '', 17207, 0, 0, 0, 0, 10, 'FLAG:ms5_ada_pesan', 17226, ''),
(17207, 17207, 'STMS5_1_REA3', '', 'Ponselku bergetar di saku, satu kali, lalu lagi. Aku mengeluarkannya dengan satu tangan.', '', 17208, 0, 0, 0, 0, 10, 'FLAG:ms5_ada_ea3', 17218, ''),
(17208, 17208, 'STMS5_1_EA3', 'Edelweiss (Tongxin)', '"Sarapan dulu. Roti, bukan cuma kopi." — "Aku nggak masuk ruangannya. Aku di ujung lorong aja. Kalau kamu butuh lihat muka yang kamu kenal, nengok ke kiri pas keluar."', 'Assets/Character/Edelweiss/Edelweiss.png', 17220, 0, 104, 0, 0, 10, '', 0, ''),
(17218, 17218, 'STMS5_1_REA1', '', '', '', 17219, 0, 0, 0, 0, 10, 'FLAG:ms5_ada_ea1', 17220, ''),
(17219, 17219, 'STMS5_1_EA1', 'Edelweiss (Tongxin)', '"Semangat ya hari ini. Jangan lupa sarapan."', 'Assets/Character/Edelweiss/Edelweiss.png', 17220, 0, 104, 0, 0, 10, '', 0, ''),
(17220, 17220, 'STMS5_1_RYM3', '', '', '', 17221, 0, 0, 0, 0, 10, 'FLAG:ms5_ada_ym3', 17222, ''),
(17221, 17221, 'STMS5_1_YM3', 'Yang Mei (Tongxin)', '"Ruang seminar tiga, kan? Aku lewat sana kalau kelasku selesai. Kalau pintunya terbuka satu senti, itu bukan angin."', 'Assets/Character/Yang Mei/Yang Mei.png', 17224, 0, 103, 0, 0, 10, '', 0, ''),
(17222, 17222, 'STMS5_1_RYM1', '', '', '', 17223, 0, 0, 0, 0, 10, 'FLAG:ms5_ada_ym1', 17224, ''),
(17223, 17223, 'STMS5_1_YM1', 'Yang Mei (Tongxin)', '"Semoga lancar. Aku ada kelas pagi, nggak bisa datang."', 'Assets/Character/Yang Mei/Yang Mei.png', 17224, 0, 103, 0, 0, 10, '', 0, ''),
(17224, 17224, 'STMS5_1_RLH2', '', '', '', 17225, 0, 0, 0, 0, 10, 'FLAG:ms5_ada_lh2', 17227, ''),
(17225, 17225, 'STMS5_1_LH2', 'Li Haoran (Tongxin)', '"Back row, second seat from the aisle. I''m taking notes. (I''m not taking notes.) You got this."', 'Assets/Character/Li Haoran/Li Haoran.png', 17209, 0, 102, 0, 0, 10, '', 0, ''),
(17227, 17227, 'STMS5_1_RLH1', '', '', '', 17228, 0, 0, 0, 0, 10, 'FLAG:ms5_ada_lh1', 17209, ''),
(17228, 17228, 'STMS5_1_LH1', 'Li Haoran (Tongxin)', '"Good luck today. Don''t read the slides. Read the room."', 'Assets/Character/Li Haoran/Li Haoran.png', 17209, 0, 102, 0, 0, 10, '', 0, ''),
(17226, 17226, 'STMS5_1_NOMSG', '', 'Tidak ada pesan. Ponselku hanya menampilkan jam, dan itu tidak cukup untuk dibaca sebagai apa-apa.', '', 17209, 0, 0, 0, 0, 10, '', 0, ''),
(17209, 17209, 'STMS5_1_WS', 'Wang Siyuan', 'Aku menyalakan mode senyap dan memeriksanya dua kali. Wang Siyuan duduk di bangku panjang depan pintu. "我的手在抖。" *(Wǒ de shǒu zài dǒu. — "Tanganku gemetar.")* Giliranku masih dua puluh menit lagi. Waktu yang kupunya cukup untuk satu hal.', '', 17210, 0, 0, 0, 0, 10, '', 0, ''),
(17210, 17210, 'STMS5_CH1', '', 'Dua puluh menit sebelum giliranku.', '', 0, 1, 0, 0, 0, 10, '', 0, ''),
(17211, 17211, 'STMS5_1A_R', '', 'Aku duduk di ujung bangku dan membuka Zhixuetong, memeriksa satu per satu titik graf yang akan kutunjukkan hari ini.', '', 17212, 0, 0, 0, 0, 10, 'FLAG:ms5_tautan_dibereskan', 17213, ''),
(17212, 17212, 'STMS5_1A_FIX', '', 'Titik keenam terbuka ke laporan tahunan empat puluh halaman. Aku mengingat kata-kata 全部，重新核对, lalu menandainya abu-abu bersama tiga titik lain di dekatnya. Selesai pukul 07.52.', '', 17216, 0, 0, 0, 0, 10, '', 0, ''),
(17213, 17213, 'STMS5_1A_OK', '', 'Semua titik terbuka ke tempat yang seharusnya. Aku menutup laptop dengan perasaan orang yang memeriksa kunci yang sudah dikunci.', '', 17216, 0, 0, 0, 0, 10, '', 0, ''),
(17214, 17214, 'STMS5_1B', 'Wang Siyuan', '"Lihat satu orang saja. Jangan lihat semuanya." — "谁？" *(Siapa?)* Aku hanya menunjuk pelan ke pintu. Dia tertawa pendek satu kali, dan tangannya berhenti gemetar sejenak.', '', 17216, 0, 0, 0, 0, 10, '', 0, ''),
(17215, 17215, 'STMS5_1C', '', 'Aku menarik napas tiga kali di dekat jendela dan menghitung uap yang keluar. Dingin di wajahku terasa jujur.', '', 17216, 0, 0, 0, 0, 10, '', 0, ''),
(17216, 17216, 'STMS5_1_RE3B', 'Xiang Bai', 'Pintu terbuka sedikit. "下一位。" *(Berikutnya.)* Wang Siyuan berdiri dan masuk; pintu menutup dengan klik sangat pelan.', '', 17217, 0, 101, 0, 0, 10, 'FLAG:ms5_ada_ea3', 17229, ''),
(17217, 17217, 'STMS5_1_E3HAL', 'Edelweiss', 'Di ujung lorong terjauh dari jendela, Edelweiss berdiri membawa sekotak kecil permen. Dia mengangkat tangan setengah. Aku mengangkat tanganku dengan cara yang sama.', 'Assets/Character/Edelweiss/Edelweiss.png', 17230, 0, 104, 0, 0, 10, '', 0, ''),
(17229, 17229, 'STMS5_1_EMPTY', '', 'Lorong itu kosong sampai ujungnya.', '', 17230, 0, 0, 0, 0, 10, '', 0, ''),
(17230, 17230, 'STMS5_1_NEXT', 'Xiang Bai', 'Dua puluh menit kemudian Wang Siyuan keluar dan mengangguk padaku sekali. Xiang Bai membuka pintu lebih lebar. "下一位。" *(Xià yí wèi. — "Berikutnya.")*', 'Assets/Character/Xiang Bai/Xiang Bai.png', 17240, 0, 101, 0, 0, 10, '', 0, ''),

-- ============================================================================
-- ADEGAN 2 — RUANG SEMINAR 3 (17240-17256)
-- ============================================================================
(17240, 17240, 'STMS5_2_01', '', 'Ruang Seminar 3. Selasa, 08.00. Meja huruf U menghadap layar. Di tengahnya duduk seorang perempuan bermantel abu-abu dengan kacamata baca di tali tipis. Xiang Bai duduk di sisi kiri dengan buku catatan dan cangkir porselen putih. Dua belas teman sekelas duduk di sepanjang dinding.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 17241, 0, 101, 0, 0, 10, '', 0, 'Textures/Backgrounds/bg_campus_classroom'),
(17241, 17241, 'STMS5_2_RLH2', '', '', '', 17242, 0, 0, 0, 0, 10, 'FLAG:ms5_ada_lh2', 17243, ''),
(17242, 17242, 'STMS5_2_LH2', '', 'Di barisan belakang, kursi kedua dari lorong, Haoran menatap buku catatan kosong dengan sungguh-sungguh. Aku merasa sedikit lebih tenang.', 'Assets/Character/Li Haoran/Li Haoran.png', 17245, 0, 102, 0, 0, 10, '', 0, ''),
(17243, 17243, 'STMS5_2_RLH1', '', '', '', 17244, 0, 0, 0, 0, 10, 'FLAG:ms5_ada_lh1', 17245, ''),
(17244, 17244, 'STMS5_2_LH1', '', 'Haoran duduk di barisan belakang dengan kopi kaleng, mengangkatnya setengah senti ketika mataku lewat.', 'Assets/Character/Li Haoran/Li Haoran.png', 17245, 0, 102, 0, 0, 10, '', 0, ''),
(17245, 17245, 'STMS5_2_RYM3', '', '', '', 17246, 0, 0, 0, 0, 10, 'FLAG:ms5_ada_ym3', 17247, ''),
(17246, 17246, 'STMS5_2_YM3', '', 'Pintu di belakangku menyisakan celah sempit satu senti di antara daun pintu dan kusennya. Aku sengaja tidak menoleh.', '', 17247, 0, 0, 0, 0, 10, '', 0, ''),
(17247, 17247, 'STMS5_2_RCE', 'Xiang Bai', '"这位是沈博士，外聘专家。" *(Zhè wèi shì Shěn bóshì, wàipìn zhuānjiā. — "Ini Dr. Shen, pakar undangan dari luar.")* Dr. Shen mengangkat kepala dan menatapku sebentar, lengkap, tanpa nada.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 17248, 0, 101, 0, 0, 10, 'FLAG:ms5_ce_ok', 17249, ''),
(17248, 17248, 'STMS5_2_CEH', '', 'Aku berdiri tegak dan menyapa dengan 您, menyebut gelarnya lebih dulu: "沈博士，您好。向老师，各位同学，早上好。" Dr. Shen mengangguk sekali; pena Xiang Bai tidak bergerak.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 17250, 0, 101, 0, 0, 10, '', 0, ''),
(17249, 17249, 'STMS5_2_CEL', '', 'Aku mulai bicara sebelum selesai berdiri dengan "Good morning, everyone". Dr. Shen menaikkan satu alis kecil; pena Xiang Bai bergerak dua kali. Aku segera mengoreksi diri dengan "沈博士，您好。"', 'Assets/Character/Xiang Bai/Xiang Bai.png', 17250, 0, 101, 0, 0, 10, '', 0, ''),
(17250, 17250, 'STMS5_2_RDEM', '', 'Kabel proyektor terhubung; neon di langit-langit berkedip sekali. Slide judul muncul: Churn Early-Warning Context Graph with Evidence-Cited AI Answers.', '', 17251, 0, 0, 0, 0, 10, 'FLAG:ms4_demo_siap', 17252, ''),
(17251, 17251, 'STMS5_2_DEM1', '', 'Di kiri bawah layar ada tombol kecil: Demo Langsung. Aku sudah memeriksanya tiga kali pagi ini.', '', 17255, 0, 0, 0, 0, 10, '', 0, ''),
(17252, 17252, 'STMS5_2_RONT', '', '', '', 17253, 0, 0, 0, 0, 10, 'FLAG:ms4_on_track', 17254, ''),
(17253, 17253, 'STMS5_2_DEM2', '', 'Di kiri bawah layar ada tombol kecil: Jawaban Tersimpan. Satu pertanyaan bersumber dari bukti sebelum Kamis.', '', 17255, 0, 0, 0, 0, 10, '', 0, ''),
(17254, 17254, 'STMS5_2_DEM3', '', 'Di kiri bawah layar ada tombol kecil: Tangkapan Layar. Itu gambar dari sistemnya, bukan sistemnya.', '', 17255, 0, 0, 0, 0, 10, '', 0, ''),
(17255, 17255, 'STMS5_2_RLP', 'Dr. Shen', 'Xiang Bai mengangkat satu tangan memberi izin mulai. Dr. Shen menyalakan pencatat waktu tanpa suara. "Please begin. Twelve minutes."', '', 17256, 0, 0, 0, 0, 10, 'LP >= @lp_tier1', 17270, ''),
(17256, 17256, 'STMS5_2_LPZH', 'Dr. Shen', 'Lalu dia mengulangnya dalam bahasa Mandarin kepada ruangan: "请开始。十二分钟。" *(Qǐng kāishǐ. Shí''èr fēnzhōng. — "Silakan mulai. Dua belas menit.")* Aku mengerti kedua versinya.', '', 17270, 0, 0, 0, 0, 10, '', 0, ''),

-- ============================================================================
-- ADEGAN 3 — DUA BELAS MENIT & LISTRIK PADAM (17270-17299)
-- ============================================================================
(17270, 17270, 'STMS5_3_RAT', '', '08.02. "Customers leave quietly. This project tries to see that thirty days in advance, with a source for every sentence." Aku menjelaskan slide kedua sampai keempat: kenapa graf, bagaimana jalur "kenapa" berjalan, dan apa arti garis tanpa bukti.', '', 17271, 0, 0, 0, 0, 10, 'FLAG:ms5_at_ok', 17272, ''),
(17271, 17271, 'STMS5_3_ATOK', '', 'Aku menjelaskannya tanpa melihat catatan. Dr. Shen menulis dua baris di slide ketiga dan satu baris lagi di slide keempat.', '', 17273, 0, 0, 0, 0, 10, '', 0, ''),
(17272, 17272, 'STMS5_3_ATNO', '', 'Pada slide ketiga aku kehilangan kalimat dan mengulang satu frasa dua kali. Pena Dr. Shen berhenti bergerak sampai slide kelima.', '', 17273, 0, 0, 0, 0, 10, '', 0, ''),
(17273, 17273, 'STMS5_3_RAP', '', 'Slide kelima: bagaimana satu kalimat jawaban mendapat penanda sumber dan garis bawah.', '', 17274, 0, 0, 0, 0, 10, 'FLAG:ms5_ap_ok', 17275, ''),
(17274, 17274, 'STMS5_3_APOK', '', 'Aku menunjukkan satu jalur dari kalimat ke halaman dua belas laporan dan kalimat kuningnya. Dr. Shen mengangguk tanpa sadar.', '', 17276, 0, 0, 0, 0, 10, '', 0, ''),
(17275, 17275, 'STMS5_3_APNO', '', 'Aku mengklik terlalu cepat dan harus mengoreksi arah sambil bicara. Dr. Shen melihat ke layar, bukan padaku.', '', 17276, 0, 0, 0, 0, 10, '', 0, ''),
(17276, 17276, 'STMS5_3_RDEM', '', 'Slide keenam adalah demonstrasinya.', '', 17277, 0, 0, 0, 0, 10, 'FLAG:ms4_demo_siap', 17278, ''),
(17277, 17277, 'STMS5_3_DM1', '', 'Aku menekan Demo Langsung dan mengetik pertanyaan churn 30 hari dalam bahasa Mandarin. Jawaban muncul kalimat demi kalimat, seluruhnya bergaris bawah gelap. Dr. Shen mencondongkan badan sedikit ke depan.', '', 17281, 0, 0, 0, 0, 10, '', 0, ''),
(17278, 17278, 'STMS5_3_RONT', '', '', '', 17279, 0, 0, 0, 0, 10, 'FLAG:ms4_on_track', 17280, ''),
(17279, 17279, 'STMS5_3_DM2', '', 'Aku menekan Jawaban Tersimpan. "This is a saved answer. The live system only covers this one question." Dr. Shen menulis satu kata.', '', 17281, 0, 0, 0, 0, 10, '', 0, ''),
(17280, 17280, 'STMS5_3_DM3', '', 'Aku menekan Tangkapan Layar. "This is a screenshot, not the live system. I''d rather tell you that now." Dr. Shen menulis satu baris panjang.', '', 17281, 0, 0, 0, 0, 10, '', 0, ''),
(17281, 17281, 'STMS5_3_RS3', 'Dr. Shen', '"Open source three, please." Aku mengklik angka [3].', '', 17282, 0, 0, 0, 0, 10, 'FLAG:ms4_tautan_diam && !FLAG:ms4_janji_ditepati && !FLAG:ms5_tautan_dibereskan', 17283, ''),
(17282, 17282, 'STMS5_3_S3BAD', 'Dr. Shen', 'Halaman yang terbuka adalah laporan tahunan empat puluh halaman tanpa kalimat kuning di halaman dua belas. "Where is the sentence?" Tiga detik panjang berlalu. "Next." Dia menulis sesuatu di bukunya.', '', 17284, 0, 0, 0, 0, 10, '', 0, ''),
(17283, 17283, 'STMS5_3_S3OK', 'Dr. Shen', 'Halaman dua belas dari laporan pendek terbuka dengan kalimat kuning yang tepat. Dr. Shen membandingkannya sampai selesai. "Okay."', '', 17284, 0, 0, 0, 0, 10, '', 0, ''),
(17284, 17284, 'STMS5_3_BLK', '', 'Menjelang slide ketujuh, lampu neon berkedip dua kali lalu ruangan turun dalam gelap-setengah. Proyektor mati dengan bunyi KLAK keras sekali. Xiang Bai tersentak tanpa bersuara; bahunya naik dan tidak turun, tangannya berhenti di tengah kalimat. Wi-Fi mati — seseorang berbisik "断电了。" *(Listrik padam.)* Gardu lagi.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 17285, 0, 101, 0, 0, 10, '', 0, ''),
(17285, 17285, 'STMS5_CH2', '', 'Ruangan menunggu dalam gelap-setengah.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 0, 1, 101, 0, 0, 10, '', 0, ''),
(17286, 17286, 'STMS5_2A', 'Dr. Shen', 'Aku meletakkan telapak tanganku di meja dan menunggu sepuluh detik sampai jam dinding kembali terdengar. Tangan Xiang Bai pelan-pelan melonggar dan dia mengangkat pena lagi. "Take your time." — "Let me tell you what you would have seen."', 'Assets/Character/Xiang Bai/Xiang Bai.png', 17289, 0, 101, 0, 0, 10, '', 0, ''),
(17287, 17287, 'STMS5_2B', '', 'Aku langsung menarik laptop dan berbicara lebih cepat: "I''m opening a local copy. One moment." Di sudut mataku, bahu Xiang Bai tetap naik.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 17289, 0, 101, 0, 0, 10, '', 0, ''),
(17288, 17288, 'STMS5_2C', 'Dr. Shen', 'Aku meminta maaf tiga kali berulang-ulang soal gardu gedung. "It''s fine." Itu jenis "fine" yang berarti lanjutkan.', '', 17289, 0, 0, 0, 0, 10, '', 0, ''),
(17289, 17289, 'STMS5_3_RPC', '', '', '', 17290, 0, 0, 0, 0, 10, 'FLAG:ms5_pulih_cepat', 17291, ''),
(17290, 17290, 'STMS5_3_PC', '', 'Di saku depan ranselku ada flashdisk sebesar kotak korek api dari Yang Mei — salinan kedua ekspor offline. Dua puluh detik. Ketika proyektor menyala kembali, slide ketujuh sudah siap tepat di tempat aku berhenti.', '', 17294, 0, 0, 0, 0, 10, '', 0, ''),
(17291, 17291, 'STMS5_3_RPL', '', '', '', 17292, 0, 0, 0, 0, 10, 'FLAG:ms5_pulih_lambat', 17293, ''),
(17292, 17292, 'STMS5_3_PL', '', 'Tidak ada salinan kedua, tapi ada catatan perubahan di samping graf dari Haoran yang mencatat berkas ekspor stabil terakhir. Sekitar satu menit kemudian aku menemukan berkas lokalnya; ketika proyektor menyala kembali aku tahu persis harus mulai dari mana.', '', 17294, 0, 0, 0, 0, 10, '', 0, ''),
(17293, 17293, 'STMS5_3_PG', '', 'Hanya ada satu salinan di Zhixuetong yang butuh jaringan. Di folder lokal ada sebelas berkas bernama hampir sama tanpa catatan perubahan; tiga yang kubuka bukan yang kucari.', '', 17294, 0, 0, 0, 0, 10, '', 0, ''),
(17294, 17294, 'STMS5_3_RMF', '', '', '', 17295, 0, 0, 0, 0, 10, 'FLAG:ms5_maaf_berulang', 17296, ''),
(17295, 17295, 'STMS5_3_MF', '', 'Pemulihan itu baru berjalan setelah listrik kembali tiga menit kemudian, dan sisa waktu presentasiku terpotong sepanjang itu.', '', 17296, 0, 0, 0, 0, 10, '', 0, ''),
(17296, 17296, 'STMS5_3_REND', '', '', '', 17298, 0, 0, 0, 0, 10, 'FLAG:ms5_pulih_gagal', 17297, ''),
(17297, 17297, 'STMS5_3_EOK', '', 'Aku melanjutkan dua slide terakhir dan menutup sebelum batas dua belas menit.', '', 17299, 0, 0, 0, 0, 10, '', 0, ''),
(17298, 17298, 'STMS5_3_EFL', '', 'Aku melanjutkan tanpa layar, menjelaskan slide ketujuh dan kedelapan dari ingatan. Cukup untuk menutup, belum cukup untuk meyakinkan.', '', 17299, 0, 0, 0, 0, 10, '', 0, ''),
(17299, 17299, 'STMS5_3_END', 'Xiang Bai', '"时间到。" *(Shíjiān dào. — "Waktu habis.")* Dia mengatakannya lebih pelan dari biasa.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 17320, 0, 101, 0, 0, 10, '', 0, ''),

-- ============================================================================
-- ADEGAN 4 — YANG TIDAK DILATIH (17320-17349)
-- ============================================================================
(17320, 17320, 'STMS5_4_RLP', 'Dr. Shen', '08.14. Delapan menit tanya-jawab. "Two questions. The first one you did not rehearse. If a customer upgraded their plan last month, would your system still warn you about them? Why, or why not?"', '', 17321, 0, 0, 0, 0, 10, 'LP >= @lp_tier1', 17322, ''),
(17321, 17321, 'STMS5_4_LPZH', 'Dr. Shen', 'Dia mengulangnya dalam bahasa Mandarin lebih lambat: "第一个问题，你没有准备过。如果一个客户上个月刚升级了套餐，系统还会提醒你吗？" *(Kalau pelanggan baru meningkatkan paket bulan lalu, apakah sistem masih akan memperingatkanmu?)*', '', 17322, 0, 0, 0, 0, 10, '', 0, ''),
(17322, 17322, 'STMS5_4_RDEM', '', '', '', 17323, 0, 0, 0, 0, 10, 'FLAG:ms4_demo_siap && !FLAG:ms5_pulih_gagal', 17324, ''),
(17323, 17323, 'STMS5_4_LIVE', '', 'Aku mengetik pertanyaannya ke kolom tanya yang sudah hidup kembali. Kalimat pertama ("Plan upgrades are recorded in the billing events table [2]") bergaris bawah gelap; kalimat kedua ("Customers who upgrade are generally less likely to leave soon after") bergaris bawah abu-abu putus-putus tanpa angka.', '', 17325, 0, 0, 0, 0, 10, '', 0, ''),
(17324, 17324, 'STMS5_4_HEAD', '', 'Aku tidak bisa mengetiknya ke sistem; di folder bukti/ hanya ada tabel pencatatan peningkatan paket, tanpa satu pun sumber yang menghubungkannya ke keputusan berhenti.', '', 17325, 0, 0, 0, 0, 10, '', 0, ''),
(17325, 17325, 'STMS5_CH3', 'Dr. Shen', 'Dr. Shen menunggu. Di sisi kiri, Xiang Bai juga tidak melihat jam.', '', 0, 1, 101, 0, 0, 10, '', 0, ''),
(17326, 17326, 'STMS5_3A_R', '', 'Aku menjawab dengan yakin: "Customers who upgrade are less likely to leave, Bóshì. The system would deprioritize them."', '', 17327, 0, 0, 0, 0, 10, 'FLAG:ms4_demo_siap && !FLAG:ms5_pulih_gagal', 17328, ''),
(17327, 17327, 'STMS5_3A_DM', 'Dr. Shen', 'Dia menunjuk kalimat kedua di layar: "That sentence is gray. What does gray mean on your slide four?" — "No source yet." — "And you said it as a fact." Pena Xiang Bai tidak bergerak sama sekali.', '', 17344, 0, 0, 0, 0, 10, '', 0, ''),
(17328, 17328, 'STMS5_3A_NO', 'Dr. Shen', '"What is the source?" Tiga detik panjang berlalu. "I see." Dia menulis satu baris; pena Xiang Bai tidak bergerak sama sekali.', '', 17344, 0, 0, 0, 0, 10, '', 0, ''),
(17329, 17329, 'STMS5_3B_R', '', '', '', 17330, 0, 0, 0, 0, 10, 'FLAG:ms4_demo_siap && !FLAG:ms5_pulih_gagal', 17331, ''),
(17330, 17330, 'STMS5_3B_DM', 'Dr. Shen', '"Bóshì, the second sentence is gray. The system is telling you it doesn''t know, and I won''t present it as a finding." — "Then what would you collect?" — "Whether they cancelled within the next billing cycle and whether they contacted support." Dia menulis dua baris setelah jeda panjang.', '', 17344, 0, 0, 0, 0, 10, '', 0, ''),
(17331, 17331, 'STMS5_3B_NO', 'Dr. Shen', '"Bóshì, I don''t have evidence for that, and I won''t present a guess as a finding." — "Then what would you collect?" — "Whether they cancelled within the next billing cycle and whether they contacted support." Dia menulis dua baris setelah jeda panjang.', '', 17344, 0, 0, 0, 0, 10, '', 0, ''),
(17332, 17332, 'STMS5_3C', 'Xiang Bai', 'Aku menoleh ke Xiang Bai. Dia tidak mengangkat kepala: "你回答。" *(Kamu yang menjawab.)* Dr. Shen menambahkan datar: "He''s not on the stage." Aku mengakui bahwa aku tidak punya bukti itu.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 17344, 0, 101, 0, 0, 10, '', 0, ''),
(17333, 17333, 'STMS5_3D', 'Dr. Shen', '"Bóshì, I don''t have the evidence yet. I''d like to check the data and send a written answer through Zhixuetong to Laoshi Xiang before Wednesday evening." — "Send it to Teacher Xiang." Xiang Bai mengangguk sekali dan mencatatnya di tepi halaman.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 17344, 0, 101, 0, 0, 10, '', 0, ''),
(17344, 17344, 'STMS5_4_Q2', 'Dr. Shen', '"Second. Let me be direct. What you showed is an explanation system, not early warning. Why should I call this early warning?" Dua belas teman sekelas menahan napas. Xiang Bai mengangkat satu jari dari meja: jawab sebagai dirimu sendiri.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 17345, 0, 101, 0, 0, 10, '', 0, ''),
(17345, 17345, 'STMS5_CH4', 'Dr. Shen', 'Kritik di depan dua belas orang.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 0, 1, 101, 0, 0, 10, '', 0, ''),
(17346, 17346, 'STMS5_4A', 'Dr. Shen', '"With respect, Bóshì, that''s not correct. Slide six is an example of exactly that." — "Is it? Slide six is a customer who already left." Di sisi kiri, Xiang Bai meletakkan penanya sejajar dengan buku catatannya dengan gerakan lambat.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 17349, 0, 101, 0, 0, 10, '', 0, ''),
(17347, 17347, 'STMS5_4B', 'Dr. Shen', '"You''re right, Bóshì. Warning someone in advance is the next step, and I can''t claim it yet." Pena Xiang Bai bergerak sekali. Dr. Shen menjawab: "That''s honest."', 'Assets/Character/Xiang Bai/Xiang Bai.png', 17349, 0, 101, 0, 0, 10, '', 0, ''),
(17348, 17348, 'STMS5_4C', 'Dr. Shen', '"Could you describe a case where you''d expect a warning that this system would miss?" — "A customer who goes quiet for six weeks and then cancels. No complaint. No billing issue." Dia menyobek sehelai kecil catatan dan meletakkannya di tepi meja.', '', 17349, 0, 0, 0, 0, 10, '', 0, ''),
(17349, 17349, 'STMS5_4_END', '', 'Xiang Bai mengangkat satu tangan, telapak terbuka ke arah ruangan. Waktu delapan menit sudah habis.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 17360, 0, 101, 0, 0, 10, '', 0, ''),

-- ============================================================================
-- ADEGAN 5 — PERTANYAAN TERAKHIR (17360-17379)
-- ============================================================================
(17360, 17360, 'STMS5_5_RB2', 'Xiang Bai', '08.22. "最后一个问题。" *(Pertanyaan terakhir.)* Kepada Dr. Shen: "It is a rule of this class." Lalu menatapku langsung: "谁帮了你？" *(Shéi bāng le nǐ? — "Siapa yang membantumu?")* Ini ketiga kalinya.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 17361, 0, 101, 0, 0, 10, 'FLAG:ms2_bantuan_tak_disebut', 17362, ''),
(17361, 17361, 'STMS5_5_B2', '', 'Dia tidak menyebut presentasi proposal waktu itu. Penanya sejajar di tepi bukunya dan tidak bergerak.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 17362, 0, 101, 0, 0, 10, '', 0, ''),
(17362, 17362, 'STMS5_5_RN0', '', '', '', 17363, 0, 0, 0, 0, 10, 'FLAG:ms3_n_bantu == 0', 17365, ''),
(17363, 17363, 'STMS5_5_N0', 'Xiang Bai', '"Tidak ada, Laoshi. Hanya saya." — "好。我记着。" *(Hǎo. Wǒ jìzhe. — "Baik. Saya ingat.")* Dr. Shen menulis catatan singkat.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 17379, 0, 101, 0, 0, 10, '', 0, ''),
(17365, 17365, 'STMS5_CH5', 'Xiang Bai', 'Dua belas teman sekelas dan Dr. Shen menunggu jawabanku.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 0, 1, 101, 0, 0, 10, '', 0, ''),
(17366, 17366, 'STMS5_5A_RY', '', 'Aku tidak menoleh ke slide. Aku menyebut nama mereka satu per satu bersama perannya.', '', 17367, 0, 0, 0, 0, 10, 'FLAG:ms3_bantu_ym', 17370, ''),
(17367, 17367, 'STMS5_5A_YM', '', '"Yang Mei. Dia memberi saya tempat kedua untuk menyimpan semuanya, supaya tidak hilang dua kali."', '', 17368, 0, 0, 0, 0, 10, 'FLAG:ms5_ada_ym3', 17369, ''),
(17368, 17368, 'STMS5_5A_Y3', '', 'Celah satu senti di pintu belakang tidak berubah, tapi terdengar bunyi sepatu cepat menjauh di lorong. Aku tidak menoleh.', '', 17370, 0, 0, 0, 0, 10, '', 0, ''),
(17369, 17369, 'STMS5_5A_YN', '', 'Dia tidak ada di ruangan itu. Aku tetap mengatakan namanya pada ruang kosong di antara dua kursi.', '', 17370, 0, 0, 0, 0, 10, '', 0, ''),
(17370, 17370, 'STMS5_5A_RL', '', '', '', 17371, 0, 0, 0, 0, 10, 'FLAG:ms3_bantu_lh', 17372, ''),
(17371, 17371, 'STMS5_5A_LH', '', '"Li Haoran. Dia membaca laporan bersama saya dan menunjukkan titik yang saya kira sudah mati." Di barisan belakang, kursi berderit dan terdengar sangat pelan: "Dude."', '', 17372, 0, 0, 0, 0, 10, '', 0, ''),
(17372, 17372, 'STMS5_5A_RE', '', '', '', 17373, 0, 0, 0, 0, 10, 'FLAG:ms3_bantu_ea', 17379, ''),
(17373, 17373, 'STMS5_5A_EA', '', '"Edelweiss. Dia memastikan saya makan, dan menemani saya duduk ketika saya tidak bisa melakukan apa pun."', '', 17374, 0, 0, 0, 0, 10, 'FLAG:ms3_ea_tak_ditulis', 17379, ''),
(17374, 17374, 'STMS5_5A_ET', 'Xiang Bai', 'Xiang Bai mengangkat kepala sedikit pada nama terakhir itu. "这次说出来了。" *(Zhè cì shuō chūlái le. — "Kali ini disebut.")* Dr. Shen menulis tiga baris pendek; Xiang Bai mengangguk kecil.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 17379, 0, 101, 0, 0, 10, '', 0, ''),
(17375, 17375, 'STMS5_5B_R', '', '"It''s on the last slide, Laoshi."', 'Assets/Character/Xiang Bai/Xiang Bai.png', 17376, 0, 101, 0, 0, 10, 'FLAG:ms5_slide_lengkap', 17377, ''),
(17376, 17376, 'STMS5_5B_OK', 'Xiang Bai', 'Nama-nama dan perannya tertulis lengkap di layar. Xiang Bai membacanya dari atas ke bawah. "写了。" *(Xiěle. — "Sudah tertulis.")*', 'Assets/Character/Xiang Bai/Xiang Bai.png', 17379, 0, 101, 0, 0, 10, '', 0, ''),
(17377, 17377, 'STMS5_5B_HL', 'Xiang Bai', 'Layar menampilkan daftar yang berlubang. Xiang Bai berhenti tepat di bagian itu: "这里，缺一个。" *(Di sini, kurang satu.)* — "Saya akan memperbaikinya, Laoshi." — "什么时候？" — "Setelah ini."', 'Assets/Character/Xiang Bai/Xiang Bai.png', 17379, 0, 101, 0, 0, 10, '', 0, ''),
(17378, 17378, 'STMS5_5C', 'Xiang Bai', '"Terima kasih untuk semua yang membantu, Laoshi." Xiang Bai menatapku lama. "朋友不是名字。" *(Péngyou bú shì míngzi. — "Teman bukan nama.")* Kata demi kata, persis seperti dulu.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 17379, 0, 101, 0, 0, 10, '', 0, ''),
(17379, 17379, 'STMS5_5_END', 'Dr. Shen', 'Dr. Shen menutup buku catatannya. "Thank you, Mr. Pratama." Xiang Bai berkata: "下一位。" Aku mencabut kabel laptop dan keluar.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 17380, 0, 101, 0, 0, 10, '', 0, ''),

-- ============================================================================
-- ADEGAN 6 — LORONG & HASIL (17380-17399 + 17351-17359, 17316-17319, 17334)
-- ============================================================================
(17380, 17380, 'STMS5_6_RB', '', 'Lorong lantai 3. Selasa, 08.26. Empat menit kemudian Xiang Bai keluar satu langkah membawa cangkir porselen putih, dan aku langsung berdiri.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 17381, 0, 101, 0, 0, 10, 'FLAG:ms5_hasil_baik', 17382, 'Textures/Backgrounds/bg_professor_office'),
(17381, 17381, 'STMS5_6_B', 'Xiang Bai', '"做得对。" *(Dikerjakan dengan benar.)* Dia menyesap tehnya. "沈博士写了很多。" *(Shěn bóshì xiě le hěn duō. — "Dr. Shen menulis banyak.")*', 'Assets/Character/Xiang Bai/Xiang Bai.png', 17385, 0, 101, 0, 0, 10, '', 0, ''),
(17382, 17382, 'STMS5_6_RC', '', '', '', 17383, 0, 0, 0, 0, 10, 'FLAG:ms5_hasil_cukup', 17384, ''),
(17383, 17383, 'STMS5_6_C', 'Xiang Bai', '"还可以。" *(Lumayan.)* "不够的地方，你自己知道。" *(Bú gòu de dìfang, nǐ zìjǐ zhīdào. — "Bagian yang kurang, kamu sendiri tahu.")*', 'Assets/Character/Xiang Bai/Xiang Bai.png', 17385, 0, 101, 0, 0, 10, '', 0, ''),
(17384, 17384, 'STMS5_6_K', 'Xiang Bai', '"这次不行。" *(Zhè cì bù xíng. — "Kali ini tidak.")* Datar, seperti membaca angka di papan.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 17385, 0, 101, 0, 0, 10, '', 0, ''),
(17385, 17385, 'STMS5_6_RTU', '', '', '', 17386, 0, 0, 0, 0, 10, 'FLAG:ms4_rencana_tunda', 17387, ''),
(17386, 17386, 'STMS5_6_TU', 'Xiang Bai', '"没有现场演示，我降了一档。" *(Méiyǒu xiànchǎng yǎnshì, wǒ jiàng le yì dǎng. — "Tidak ada demo langsung. Saya turunkan satu tingkat.")*', 'Assets/Character/Xiang Bai/Xiang Bai.png', 17387, 0, 101, 0, 0, 10, '', 0, ''),
(17387, 17387, 'STMS5_6_RBL', '', '', '', 17388, 0, 0, 0, 0, 10, 'FLAG:ms5_bluff', 17389, ''),
(17388, 17388, 'STMS5_6_BL', 'Xiang Bai', '"有一句话，你当成了事实。" *(Ada satu kalimat yang kamu ucapkan sebagai fakta.)*', 'Assets/Character/Xiang Bai/Xiang Bai.png', 17393, 0, 101, 0, 0, 10, '', 0, ''),
(17389, 17389, 'STMS5_6_RTT', '', '', '', 17390, 0, 0, 0, 0, 10, 'FLAG:ms5_tautan_terbuka', 17391, ''),
(17390, 17390, 'STMS5_6_TT', 'Xiang Bai', '"第三个来源，你没有打开过。" *(Sumber ketiga, kamu belum pernah membukanya.)*', 'Assets/Character/Xiang Bai/Xiang Bai.png', 17393, 0, 101, 0, 0, 10, '', 0, ''),
(17391, 17391, 'STMS5_6_RMB', '', '', '', 17392, 0, 0, 0, 0, 10, 'FLAG:ms5_mianzi_bantah', 17393, ''),
(17392, 17392, 'STMS5_6_MB', 'Xiang Bai', '"和客人争，不对。" *(Berdebat dengan tamu, itu tidak benar.)*', 'Assets/Character/Xiang Bai/Xiang Bai.png', 17393, 0, 101, 0, 0, 10, '', 0, ''),
(17393, 17393, 'STMS5_6_RJT', '', '', '', 17394, 0, 0, 0, 0, 10, 'FLAG:ms5_janji_tertulis', 17395, ''),
(17394, 17394, 'STMS5_6_JT', 'Xiang Bai', '"周三晚上，智学通。" *(Zhōusān wǎnshang, Zhìxuétōng. — "Rabu malam, Zhixuetong.")*', 'Assets/Character/Xiang Bai/Xiang Bai.png', 17395, 0, 101, 0, 0, 10, '', 0, ''),
(17395, 17395, 'STMS5_6_ROT', '', '', '', 17396, 0, 0, 0, 0, 10, 'FLAG:ms4_on_track', 17397, ''),
(17396, 17396, 'STMS5_6_OT1', 'Xiang Bai', '"周四晚上，我还是要看。" *(Kamis malam, saya tetap mau lihat.)*', 'Assets/Character/Xiang Bai/Xiang Bai.png', 17398, 0, 101, 0, 0, 10, '', 0, ''),
(17397, 17397, 'STMS5_6_OT0', 'Xiang Bai', '"周四晚上之前，补上。" *(Sebelum Kamis malam, lengkapi.)*', 'Assets/Character/Xiang Bai/Xiang Bai.png', 17398, 0, 101, 0, 0, 10, '', 0, ''),
(17398, 17398, 'STMS5_6_RE3', '', 'Dia kembali masuk ruangan. Di papan pengumuman tertempel pemberitahuan gardu listrik bertanggal hari ini. Ponselku bergetar.', '', 17351, 0, 0, 0, 0, 10, 'FLAG:ms5_ada_ea3', 17352, ''),
(17351, 17351, 'STMS5_6_EA3', 'Edelweiss', 'Edelweiss sudah berdiri di depanku dengan kotak permen terbuka. "Tadi ada bunyi klak keras banget dari dalam, permennya jatuh dua. Aku nggak tanya hasilnya — kamu cerita kalau mau." — "Aku mau. Tapi nanti." Permen di mulutku rasa jeruk.', 'Assets/Character/Edelweiss/Edelweiss.png', 17354, 0, 104, 0, 0, 10, '', 0, ''),
(17352, 17352, 'STMS5_6_RE1', '', '', '', 17353, 0, 0, 0, 0, 10, 'FLAG:ms5_ada_ea1', 17354, ''),
(17353, 17353, 'STMS5_6_EA1', 'Edelweiss (Tongxin)', '"Gedung tiga mati lampu ya? Kamu nggak apa-apa? Makan siang jangan dilewat."', 'Assets/Character/Edelweiss/Edelweiss.png', 17354, 0, 104, 0, 0, 10, '', 0, ''),
(17354, 17354, 'STMS5_6_RY3', '', '', '', 17355, 0, 0, 0, 0, 10, 'FLAG:ms5_ada_ym3 && FLAG:ms3_bantu_ym && FLAG:ms5_nama_lisan', 17356, ''),
(17355, 17355, 'STMS5_6_YM3', 'Yang Mei (Tongxin)', '"Aku dengar. Jangan bilang siapa-siapa aku dengar."', 'Assets/Character/Yang Mei/Yang Mei.png', 17359, 0, 103, 0, 0, 10, '', 0, ''),
(17356, 17356, 'STMS5_6_RY1', '', '', '', 17357, 0, 0, 0, 0, 10, 'FLAG:ms5_ada_ym3 || FLAG:ms5_ada_ym1', 17359, ''),
(17357, 17357, 'STMS5_6_YM1', 'Yang Mei (Tongxin)', '"Kudengar gedung tiga mati listrik. Kamu baik-baik aja?"', 'Assets/Character/Yang Mei/Yang Mei.png', 17359, 0, 103, 0, 0, 10, '', 0, ''),
(17359, 17359, 'STMS5_6_RL2', '', '', '', 17316, 0, 0, 0, 0, 10, 'FLAG:ms5_ada_lh2 && FLAG:ms3_bantu_lh && FLAG:ms5_nama_lisan', 17317, ''),
(17316, 17316, 'STMS5_6_LH2', 'Li Haoran (Tongxin)', '"Dude. That ''dude'' in the back was not me. (It was me.)"', 'Assets/Character/Li Haoran/Li Haoran.png', 17319, 0, 102, 0, 0, 10, '', 0, ''),
(17317, 17317, 'STMS5_6_RL1', '', '', '', 17318, 0, 0, 0, 0, 10, 'FLAG:ms5_ada_lh1 || FLAG:ms5_ada_lh2', 17319, ''),
(17318, 17318, 'STMS5_6_LH1', 'Li Haoran (Tongxin)', '"That blackout. Bro. Did the grey dots survive?"', 'Assets/Character/Li Haoran/Li Haoran.png', 17319, 0, 102, 0, 0, 10, '', 0, ''),
(17319, 17319, 'STMS5_6_RPG', '', '', '', 17334, 0, 0, 0, 0, 10, 'FLAG:ms5_pulih_gagal', 17399, ''),
(17334, 17334, 'STMS5_6_PG', '', 'Aku tidak menjawab satu pun dari pesan itu dengan benar. Aku akhirnya mengirim satu kata yang sama ke semuanya: selesai.', '', 17399, 0, 0, 0, 0, 10, '', 0, ''),
(17399, 17399, 'STMS5_6_END', '智学通 · Zhixuetong', 'Notifikasi baru muncul: 【期末评估通知】周四 · 学期总评 · 请查看详情 *(Pemberitahuan Evaluasi Akhir. Kamis. Penilaian semester.)* Kelas pagi mulai satu jam lagi. Aku menuruni tangga yang dingin, satu lantai demi satu lantai.', '', 0, 0, 0, 0, 0, 10, '', 0, '');

INSERT INTO tbl_dialogue_options (
    option_id, dialogue_id, node_id, option_text, next_dialogue_id, next_node_id,
    target_npc_id, delta_guanxi, delta_etiq, delta_lang, delta_mh, set_flag_key, set_flag_name, set_flag_value, set_flag_val,
    response_code, condition_expr, action_code
) VALUES
-- Pilihan 1 — Dua Puluh Menit (node 17210)
(17201, 17210, 17210, '[Memeriksa tautan terakhir di Zhixuetong]', 17211, 17211, NULL, 0, 0, 0, 0, 'ms5_cek_tautan', 'ms5_cek_tautan', 1, 1, '', '', 'IF:FLAG:ms4_tautan_diam && !FLAG:ms4_janji_ditepati => SET_FLAG:ms5_tautan_dibereskan=1'),
(17202, 17210, 17210, '[Duduk di sebelah Wang Siyuan]', 17214, 17214, NULL, 0, 0, 0, 0, 'ms5_siyuan_ditemani', 'ms5_siyuan_ditemani', 1, 1, '', '', ''),
(17203, 17210, 17210, '[Berdiri di dekat jendela, menarik napas]', 17215, 17215, NULL, 0, 0, 0, 0, 'ms5_diam_dulu', 'ms5_diam_dulu', 1, 1, '', '', ''),

-- Pilihan 2 — Dalam Gelap-Setengah (node 17285)
(17211, 17285, 17285, '[Diam — menunggu sampai ruangan tenang, lalu bicara pelan]', 17286, 17286, NULL, 0, 0, 0, 0, 'ms5_tenang', 'ms5_tenang', 1, 1, '', '', ''),
(17212, 17285, 17285, '[Langsung membuka salinan offline sambil terus bicara]', 17287, 17287, NULL, 0, 0, 0, 0, 'ms5_langsung', 'ms5_langsung', 1, 1, '', '', ''),
(17213, 17285, 17285, '[Meminta maaf kepada Dr. Shen berulang kali sambil menunggu listrik]', 17288, 17288, NULL, 0, 0, 0, 0, 'ms5_maaf_berulang', 'ms5_maaf_berulang', 1, 1, '', '', ''),

-- Pilihan 3 — Pertanyaan Tamu (node 17325)
(17221, 17325, 17325, '[Menjawab dengan yakin, seolah buktinya ada]', 17326, 17326, NULL, 0, 0, 0, 0, 'ms5_bluff', 'ms5_bluff', 1, 1, '', '', ''),
(17222, 17325, 17325, '[Mengatakan batasnya — jujur bahwa belum ada bukti]', 17329, 17329, NULL, 0, 0, 0, 0, 'ms5_jujur', 'ms5_jujur', 1, 1, '', '', ''),
(17223, 17325, 17325, '[Menoleh ke Xiang Bai untuk meminta dibantu menjawab]', 17332, 17332, NULL, 0, 0, 0, 0, 'ms5_serahkan', 'ms5_serahkan', 1, 1, '', '', ''),
(17224, 17325, 17325, '[Berjanji memeriksa data dan mengirim jawaban tertulis sebelum Rabu malam]', 17333, 17333, NULL, 0, 0, 0, 0, '', '', 1, 1, '', '', 'MS5_JANJI_TERTULIS'),

-- Pilihan 4 — Di Depan Dua Belas Orang (node 17345; semua opsi menjalankan MS5_HASIL)
(17231, 17345, 17345, '[Membantah kritik Dr. Shen di depan ruangan]', 17346, 17346, 101, 0, 0, 0, 0, 'ms5_mianzi_bantah', 'ms5_mianzi_bantah', 1, 1, 'GROUP_ARGUE_PUBLIC', '', 'MS5_HASIL'),
(17232, 17345, 17345, '[Menerima kritik dan menyebut batas sistem secara jujur]', 17347, 17347, NULL, 0, 0, 0, 0, 'ms5_mianzi_terima', 'ms5_mianzi_terima', 1, 1, '', '', 'MS5_HASIL'),
(17233, 17345, 17345, '[Bertanya balik dengan hormat meminta contoh kasus uji]', 17348, 17348, NULL, 0, 0, 0, 0, 'ms5_mianzi_tanya', 'ms5_mianzi_tanya', 1, 1, '', '', 'MS5_HASIL'),

-- Pilihan 5 — Nama-nama (node 17365)
(17241, 17365, 17365, '[Menyebut semua nama penolong dan perannya dengan suara sendiri]', 17366, 17366, NULL, 0, 0, 0, 0, 'ms5_nama_lisan', 'ms5_nama_lisan', 1, 1, '', '', ''),
(17242, 17365, 17365, '[Menunjuk ke slide Bantuan]', 17375, 17375, NULL, 0, 0, 0, 0, 'ms5_nama_slide', 'ms5_nama_slide', 1, 1, '', '!FLAG:ms5_pulih_gagal', 'IF:!FLAG:ms5_slide_lengkap => SET_FLAG:ms5_nama_belum=1'),
(17243, 17365, 17365, '[Mengucapkan terima kasih kepada semua yang membantu, tanpa nama]', 17378, 17378, NULL, 0, 0, 0, 0, 'ms5_nama_samar', 'ms5_nama_samar', 1, 1, '', '', '');

-- ============================================================================
-- REGISTRASI EVENT 1522 (ST-MS5A: PRESENTASI AKHIR)
-- ============================================================================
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
(1522, 'ST-MS5A: Presentasi Akhir', 101, 58, 58, 'Pagi', 'Any',
 0, 0, 0, 100, 0, 100, 0, 0, 0, 0, 0, NULL, NULL, 1, 88, 17200, 0, 0,
 0, 0,
 'BLOCK_START', '', 'ONCE', 0, NULL, NULL, NULL, 0,
 'DAY == 58 && FLAG:ms4_selesai',
 'MS5_INIT',
 'IF:FLAG:ms3_n_bantu == 0 => SET_FLAG:ms5_nama_kosong=1; SET_FLAG:ms5a_selesai=1',
 1);
