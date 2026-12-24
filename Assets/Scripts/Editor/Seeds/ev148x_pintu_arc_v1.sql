-- ============================================================================
-- Seed Event PINTU ARC (Event 1490-1495) + TAMBAL FLAG EVENT 1003
-- Naskah verbatim dari Assets/AgentDocs/events/ev148x_pintu_arc.md
-- Rentang ID: node 16210-16329, option 16210-16329, event_id 1490-1495
-- Aturan keras: 0 perubahan angka (hanya menulis flag); 1003 hanya tambah flag.
-- Idempoten: aman dijalankan berulang kali.
-- ============================================================================

DELETE FROM tbl_dialogue_options WHERE option_id BETWEEN 16210 AND 16329 OR node_id BETWEEN 16210 AND 16329;
DELETE FROM tbl_dialogue_nodes WHERE node_id BETWEEN 16210 AND 16329;

-- ==================== 0. TAMBAL FLAG EVENT 1003 (opsi 7301-7302) ====================
UPDATE tbl_dialogue_options
SET set_flag_key = 'dr_ym2_headphone',
    set_flag_name = 'dr_ym2_headphone',
    set_flag_value = 1,
    set_flag_val = 1
WHERE option_id = 7301;

UPDATE tbl_dialogue_options
SET set_flag_key = 'dr_ym2_genggam',
    set_flag_name = 'dr_ym2_genggam',
    set_flag_value = 1,
    set_flag_val = 1
WHERE option_id = 7302;

INSERT INTO tbl_dialogue_nodes (
    node_id, dialogue_id, dialogue_code, speaker_name, dialogue_text, character_sprite_path,
    next_dialogue_id, has_options, npc_id, req_language, req_etiquette, priority,
    condition_expr, alt_next_node_id, bg_texture
) VALUES
-- ==================== 1490 HARI 9-11 SIANG: TAWARAN YANG DITOLAK (16210-16229) ====================
(16210, 16210, 'EV1490_01', '', 'Edelweiss muncul dari tikungan lorong sambil membawa tumpukan handout cetak, dua botol minum yang bukan miliknya, dan tote bag penuh permen. Rambut kuncir duanya sedikit miring.', '', 16211, 0, 0, 0, 0, 10, '', 0, 'Textures/Backgrounds/bg_campus_walkway'),
(16211, 16211, 'EV1490_02', 'Edelweiss', 'Dev! Hai! Aduh, bentar, ini jatuh... eh tidak, aman.', 'Assets/Character/Edelweiss/Edelweiss.png', 16212, 0, 104, 0, 0, 10, '', 0, ''),
(16212, 16212, 'EV1490_03', '', 'Satu handout meluncur ke lantai. Dia menunduk, dan dua botol minum ikut bergeser.', 'Assets/Character/Edelweiss/Edelweiss.png', 16213, 0, 104, 0, 0, 10, '', 0, ''),
(16213, 16213, 'EV1490_04', 'Devano', 'Mau kubawakan sebagian?', '', 16214, 0, 0, 0, 0, 10, '', 0, ''),
(16214, 16214, 'EV1490_05', 'Edelweiss', '不用不用，没事的！ *(Bú yòng bú yòng, méi shì de! — "Tidak usah, tidak apa-apa!")* Cuma sedikit kok.', 'Assets/Character/Edelweiss/Edelweiss.png', 16215, 0, 104, 0, 0, 10, '', 0, ''),
(16215, 16215, 'EV1490_R1', '', '', '', 16216, 0, 0, 0, 0, 10, 'LP >= @lp_tier1', 16217, ''),
(16216, 16216, 'EV1490_LP', '', 'Aku menangkap nada kalimat itu. Bukan penolakan. Itu kata yang diucapkan orang supaya kamu tidak merasa berhutang.', '', 16218, 0, 0, 0, 0, 10, '', 0, ''),
(16217, 16217, 'EV1490_NOLP', '', 'Aku tidak yakin apakah itu "tidak" atau "terima kasih". Wajahnya bilang tidak. Tangannya bilang lain.', '', 16218, 0, 0, 0, 0, 10, '', 0, ''),
(16218, 16218, 'EV1490_CH', '', '', '', 0, 1, 0, 0, 0, 10, '', 0, ''),
(16219, 16219, 'EV1490_A1', '', 'Dia protes dua kali, lalu pasrah. Kami berjalan beriringan, dia dengan tiga botol di pelukan, dan aku dengan handout.', 'Assets/Character/Edelweiss/Edelweiss.png', 16220, 0, 104, 0, 0, 10, '', 0, ''),
(16220, 16220, 'EV1490_A2', 'Edelweiss', 'Nanti kutraktir permen. Jangan nolak, ya. Itu juga kèqi, tahu.', 'Assets/Character/Edelweiss/Edelweiss.png', 0, 0, 104, 0, 0, 10, '', 0, ''),
(16221, 16221, 'EV1490_B1', 'Devano', 'Tidak apa-apa, aku juga sedang ke arah situ.', '', 16222, 0, 0, 0, 0, 10, '', 0, ''),
(16222, 16222, 'EV1490_B2', '', 'Dia berhenti, menatapku sebentar, lalu menyerahkan satu botol.', 'Assets/Character/Edelweiss/Edelweiss.png', 16223, 0, 104, 0, 0, 10, '', 0, ''),
(16223, 16223, 'EV1490_B3', 'Edelweiss', '…Oke. Satu saja.', 'Assets/Character/Edelweiss/Edelweiss.png', 0, 0, 104, 0, 0, 10, '', 0, ''),
(16224, 16224, 'EV1490_C1', 'Devano', 'Oke, kalau begitu.', '', 16225, 0, 0, 0, 0, 10, '', 0, ''),
(16225, 16225, 'EV1490_C2', '', 'Dia tersenyum lebar dan melanjutkan berjalan. Dari belakang, kuncir duanya mengayun di setiap langkah, dan satu handout lagi meluncur ke lantai tanpa dia sadari. Aku memungutnya dan menaruhnya kembali di tumpukan tanpa suara.', 'Assets/Character/Edelweiss/Edelweiss.png', 0, 0, 104, 0, 0, 10, '', 0, ''),

-- ==================== 1491 HARI 14-17 SIANG: RUANG LATIHAN (16230-16249) ====================
(16230, 16230, 'EV1491_01', '', 'Dari ruang latihan di ujung koridor, terdengar satu frasa viola. Pelan, hati-hati, seperti seseorang yang menulis dengan pensil tipis.', '', 16231, 0, 0, 0, 0, 10, '', 0, 'Textures/Backgrounds/bg_art_studio'),
(16231, 16231, 'EV1491_02', '', 'Pintu setengah terbuka. Yang Mei duduk di sana dengan viola di bahu, dan di meja di sebelahnya ada sebuah buku sketsa yang tertutup. Frasa itu berhenti di tengah, diulang, lalu berhenti lagi.', 'Assets/Character/Yang Mei/Yang Mei.png', 16232, 0, 103, 0, 0, 10, '', 0, ''),
(16232, 16232, 'EV1491_03', '', 'Aku tidak sempat mundur. Dia melihatku lewat celah pintu dan langsung menurunkan busur.', 'Assets/Character/Yang Mei/Yang Mei.png', 16233, 0, 103, 0, 0, 10, '', 0, ''),
(16233, 16233, 'EV1491_04', 'Yang Mei', '啊……你、你怎么在这儿？ *(Ā... nǐ, nǐ zěnme zài zhèr? — "Ah... kamu, kamu kenapa di sini?")* Tidak, aku cuma... latihan. Belum bagus.', 'Assets/Character/Yang Mei/Yang Mei.png', 16234, 0, 103, 0, 0, 10, '', 0, ''),
(16234, 16234, 'EV1491_05', '', 'Buku sketsa itu bergeser setengah ke bawah lengannya tanpa dia sadari.', 'Assets/Character/Yang Mei/Yang Mei.png', 16235, 0, 103, 0, 0, 10, '', 0, ''),
(16235, 16235, 'EV1491_CH', '', '', '', 0, 1, 0, 0, 0, 10, '', 0, ''),
(16236, 16236, 'EV1491_A1', '', 'Aku tetap di tempat. Dia ragu, lalu mengangkat busur lagi dan memainkan frasa itu sampai ujungnya.', 'Assets/Character/Yang Mei/Yang Mei.png', 16237, 0, 103, 0, 0, 10, '', 0, ''),
(16237, 16237, 'EV1491_A2', 'Devano', 'Bagus sekali. Aku tidak akan cerita pada siapa-siapa.', '', 16238, 0, 0, 0, 0, 10, '', 0, ''),
(16238, 16238, 'EV1491_A3', '', 'Dia menunduk, dan telinganya memerah.', 'Assets/Character/Yang Mei/Yang Mei.png', 16239, 0, 103, 0, 0, 10, '', 0, ''),
(16239, 16239, 'EV1491_A4', 'Yang Mei', '…Terima kasih. Tapi nanti-nanti jangan bilang begitu lagi, ya.', 'Assets/Character/Yang Mei/Yang Mei.png', 0, 0, 103, 0, 0, 10, '', 0, ''),
(16240, 16240, 'EV1491_B1', 'Devano', 'Wah, hebat sekali, Yang Mei!', '', 16241, 0, 0, 0, 0, 10, '', 0, ''),
(16241, 16241, 'EV1491_B2', '', 'Dua mahasiswa yang lewat di koridor menoleh. Dia menegang. Senyum "gadis sempurna" yang dipakainya di depan umum muncul seperti topeng yang dipasang cepat.', 'Assets/Character/Yang Mei/Yang Mei.png', 16242, 0, 103, 0, 0, 10, '', 0, ''),
(16242, 16242, 'EV1491_B3', 'Yang Mei', '谢谢，一般般。 *(Xièxie, yībānbān. — "Terima kasih, biasa saja.")*', 'Assets/Character/Yang Mei/Yang Mei.png', 16243, 0, 103, 0, 0, 10, '', 0, ''),
(16243, 16243, 'EV1491_B4', '', 'Suaranya rata. Dia menutup buku sketsanya dan tidak memainkan apa pun lagi.', 'Assets/Character/Yang Mei/Yang Mei.png', 0, 0, 103, 0, 0, 10, '', 0, ''),
(16244, 16244, 'EV1491_C1', '', 'Aku mundur tanpa suara dan menutup pintu sedikit. Di belakangku frasa itu mulai lagi, kali ini sampai selesai.', '', 0, 0, 0, 0, 0, 10, '', 0, ''),

-- ==================== 1492 HARI 37-40 SIANG: YANG TIDAK PERNAH MINTA (16250-16269) ====================
(16250, 16250, 'EV1492_01', '', 'Siang itu mendung, dan Edelweiss duduk sendirian di meja dekat jendela dengan satu ponsel dan tiga grup Tongxin yang bergetar bergantian.', 'Assets/Character/Edelweiss/Edelweiss.png', 16251, 0, 104, 0, 0, 10, '', 0, 'Textures/Backgrounds/bg_campus_canteen'),
(16251, 16251, 'EV1492_02', '', 'Aku melihatnya membalas satu per satu. Seseorang minta catatan bab empat. Seseorang bertanya apakah loket cetak masih buka. Seseorang lain bertanya di mana letak ruang rapat yang pindah. Dia menjawab semuanya dalam hitungan detik.', 'Assets/Character/Edelweiss/Edelweiss.png', 16252, 0, 104, 0, 0, 10, '', 0, ''),
(16252, 16252, 'EV1492_03', '', 'Di sebelah ponselnya ada semangkuk bubur yang sudah dingin dan sama sekali belum disentuh.', 'Assets/Character/Edelweiss/Edelweiss.png', 16253, 0, 104, 0, 0, 10, '', 0, ''),
(16253, 16253, 'EV1492_04', 'Devano', 'Kamu sudah makan?', '', 16254, 0, 0, 0, 0, 10, '', 0, ''),
(16254, 16254, 'EV1492_05', 'Edelweiss', 'Nanti, nanti! Ini kan penting. Aku nggak pernah butuh bantuan, Dev. Aku kan senior.', 'Assets/Character/Edelweiss/Edelweiss.png', 16255, 0, 104, 0, 0, 10, '', 0, ''),
(16255, 16255, 'EV1492_CH', '', '', '', 0, 1, 0, 0, 0, 10, '', 0, ''),
(16256, 16256, 'EV1492_A1', '', 'Dia diam setengah detik terlalu lama.', 'Assets/Character/Edelweiss/Edelweiss.png', 16257, 0, 104, 0, 0, 10, '', 0, ''),
(16257, 16257, 'EV1492_A2', 'Edelweiss', '…Iya, iya. Kalau butuh, aku bilang.', 'Assets/Character/Edelweiss/Edelweiss.png', 16258, 0, 104, 0, 0, 10, '', 0, ''),
(16258, 16258, 'EV1492_A3', '', 'Dia tertawa kecil, dan tawa itu tidak menjangkau matanya. Aku mencatatnya dalam hati.', 'Assets/Character/Edelweiss/Edelweiss.png', 0, 0, 104, 0, 0, 10, '', 0, ''),
(16259, 16259, 'EV1492_B1', '', 'Dia menatap mangkuk itu, lalu menatapku, lalu mengambil sendok tanpa berkata apa-apa. Itu cukup.', 'Assets/Character/Edelweiss/Edelweiss.png', 0, 0, 104, 0, 0, 10, '', 0, ''),
(16260, 16260, 'EV1492_C1', '', 'Itu permen karamel susu yang dia berikan padaku di hari pertama. Dia menatapnya agak lama.', 'Assets/Character/Edelweiss/Edelweiss.png', 16261, 0, 104, 0, 0, 10, '', 0, ''),
(16261, 16261, 'EV1492_C2', 'Edelweiss', '…Itu kan punyaku.', 'Assets/Character/Edelweiss/Edelweiss.png', 16262, 0, 104, 0, 0, 10, '', 0, ''),
(16262, 16262, 'EV1492_C3', 'Devano', 'Sekarang punyamu lagi.', '', 16263, 0, 0, 0, 0, 10, '', 0, ''),
(16263, 16263, 'EV1492_C4', '', 'Dia tertawa dengan cara yang berbeda dari tadi.', 'Assets/Character/Edelweiss/Edelweiss.png', 0, 0, 104, 0, 0, 10, '', 0, ''),

-- ==================== 1493 HARI 37-41 SIANG: TIGA PERMINTAAN SEKALIGUS (16270-16289) ====================
(16270, 16270, 'EV1493_01', '', 'Haoran sedang di depan layar ketika tiga orang berdiri berurutan di dekat mejanya.', 'Assets/Character/Li Haoran/Li Haoran.png', 16271, 0, 102, 0, 0, 10, '', 0, 'Textures/Backgrounds/bg_it_lab'),
(16271, 16271, 'EV1493_02', 'Junior 1', 'Haoran-ge, bisa lihat bug ini? Sebentar saja.', '', 16272, 0, 0, 0, 0, 10, '', 0, ''),
(16272, 16272, 'EV1493_03', 'Junior 2', 'Haoran, proyek kelompok kami butuh review malam ini.', '', 16273, 0, 0, 0, 0, 10, '', 0, ''),
(16273, 16273, 'EV1493_04', 'Senior', 'Li Haoran, kamu masih pegang aku punya, kan? Tenggatnya besok.', '', 16274, 0, 0, 0, 0, 10, '', 0, ''),
(16274, 16274, 'EV1493_05', 'Li Haoran', 'Sure, sure, no problem! Absolutely. I''ll do all of them. *(Dia tersenyum, senyum yang sama untuk ketiganya.)*', 'Assets/Character/Li Haoran/Li Haoran.png', 16275, 0, 102, 0, 0, 10, '', 0, ''),
(16275, 16275, 'EV1493_06', '', 'Aku melihat kaus kakinya. Satu biru, satu abu-abu. Di sebelah laptop ada bungkus baozi yang sudah kosong dan segelas kopi kaleng yang mungkin sudah dua hari berada di sana.', 'Assets/Character/Li Haoran/Li Haoran.png', 16276, 0, 102, 0, 0, 10, '', 0, ''),
(16276, 16276, 'EV1493_CH', '', '', '', 0, 1, 0, 0, 0, 10, '', 0, ''),
(16277, 16277, 'EV1493_A1', 'Devano', 'Yang proyek kelompok itu, biar aku lihat sebentar.', '', 16278, 0, 0, 0, 0, 10, '', 0, ''),
(16278, 16278, 'EV1493_A2', 'Li Haoran', 'Oh! Oh, wow, thanks, man. *(Dia mengedip, seperti baru sadar punya tangan kedua.)*', 'Assets/Character/Li Haoran/Li Haoran.png', 0, 0, 102, 0, 0, 10, '', 0, ''),
(16279, 16279, 'EV1493_B1', '', 'Aku menunggu sampai ketiganya pergi.', 'Assets/Character/Li Haoran/Li Haoran.png', 16280, 0, 102, 0, 0, 10, '', 0, ''),
(16280, 16280, 'EV1493_B2', 'Devano', 'Kamu boleh bilang tidak.', '', 16281, 0, 0, 0, 0, 10, '', 0, ''),
(16281, 16281, 'EV1493_B3', 'Li Haoran', 'I... know. I know, right. …But then they''d, you know. Be stuck.', 'Assets/Character/Li Haoran/Li Haoran.png', 16282, 0, 102, 0, 0, 10, '', 0, ''),
(16282, 16282, 'EV1493_B4', '', 'Dia mengusap wajah dan tidak menjawab lagi.', 'Assets/Character/Li Haoran/Li Haoran.png', 0, 0, 102, 0, 0, 10, '', 0, ''),
(16283, 16283, 'EV1493_C1', '', 'Aku menarik kursi di meja sebelah dan mengerjakan tugasku sendiri. Dari sudut mataku Haoran mengetik cepat, lalu berhenti, lalu mengetik lagi, seolah-olah kehilangan tempat.', 'Assets/Character/Li Haoran/Li Haoran.png', 0, 0, 102, 0, 0, 10, '', 0, ''),

-- ==================== 1494 HARI 26-29 SIANG (DAY != 28): PINTU YANG TIDAK TERTUTUP (16290-16309) ====================
(16290, 16290, 'EV1494_01', '', 'Aku membawa lembar tugas untuk dikumpulkan. Pintu ruang kerja Xiang Bai tidak tertutup rapat, dan dari celahnya tidak ada suara apa pun.', '', 16291, 0, 0, 0, 0, 10, '', 0, 'Textures/Backgrounds/bg_professor_office'),
(16291, 16291, 'EV1494_02', '', 'Aku menengok sedikit.', '', 16292, 0, 0, 0, 0, 10, '', 0, ''),
(16292, 16292, 'EV1494_03', '', 'Dia tertidur di mejanya. Kepalanya bersandar di lipatan lengan, kacamata bundarnya miring, dan laptop masih menyala di sebelahnya. Di samping tumpukan berkas ada cangkir kecil berisi sisa teh Longjing yang sudah dingin. Pukul satu siang.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 16293, 0, 101, 0, 0, 10, '', 0, ''),
(16293, 16293, 'EV1494_04', '', 'Aku tidak pernah melihatnya sepelan ini.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 16294, 0, 101, 0, 0, 10, '', 0, ''),
(16294, 16294, 'EV1494_CH', '', '', '', 0, 1, 0, 0, 0, 10, '', 0, ''),
(16295, 16295, 'EV1494_A1', '', 'Aku menarik gagang pintu inci demi inci. Klik terakhirnya hampir tidak terdengar. Aku menaruh lembar tugas di kantong di luar pintu yang memang tersedia untuk itu.', '', 0, 0, 0, 0, 0, 10, '', 0, ''),
(16296, 16296, 'EV1494_B1', '', 'Aku menulis di kertas kecil, dengan hati-hati: *老师，作业放在这里。不打扰您休息了。* *(Lǎoshī, zuòyè fàng zài zhèlǐ. Bú dǎrǎo nín xiūxi le. — "Laoshi, tugasnya kuletakkan di sini. Tidak mengganggu istirahat Anda.")*', '', 16297, 0, 0, 0, 0, 10, '', 0, ''),
(16297, 16297, 'EV1494_B2', '', 'Aku menaruhnya di sudut meja, lalu pergi dengan langkah tanpa suara.', '', 0, 0, 0, 0, 0, 10, '', 0, ''),
(16298, 16298, 'EV1494_C1', 'Devano', '老师！', '', 16299, 0, 0, 0, 0, 10, '', 0, ''),
(16299, 16299, 'EV1494_C2', '', 'Dia terlonjak. Kacamatanya meluncur sampai ujung hidung dan cangkir di mejanya bergetar. Wajahnya, untuk sepersekian detik, benar-benar kosong. Lalu tegak, dingin, dan sangat formal.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 16300, 0, 101, 0, 0, 10, '', 0, ''),
(16300, 16300, 'EV1494_C3', 'Xiang Bai', 'Ada apa, Devano.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 16301, 0, 101, 0, 0, 10, '', 0, ''),
(16301, 16301, 'EV1494_C4', '', 'Dia tidak marah. Itu yang membuatnya lebih buruk.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 0, 0, 101, 0, 0, 10, '', 0, ''),

-- ==================== 1495 HARI 41-43 MALAM: DARI RUANG MUSIK (16310-16329) ====================
(16310, 16310, 'EV1495_01', '', 'Aku sedang melewati gedung seni ketika mendengar piano.', '', 16311, 0, 0, 0, 0, 10, '', 0, 'Textures/Backgrounds/bg_art_studio'),
(16311, 16311, 'EV1495_02', '', 'Bukan latihan. Itu seseorang yang tidak peduli bahwa ada orang lain di gedung. Nada-nadanya mengalir tanpa tergesa, ada jeda di tempat yang aneh, lalu kembali dengan sedikit ayunan. Aku mengenali melodinya samar-samar: *Autumn Leaves*.', '', 16312, 0, 0, 0, 0, 10, '', 0, ''),
(16312, 16312, 'EV1495_03', '', 'Aku menekan tombol senyap di ponselku sebelum mendekat. Itu refleks yang tidak kupikirkan.', '', 16313, 0, 0, 0, 0, 10, '', 0, ''),
(16313, 16313, 'EV1495_04', '', 'Pintu ruang musik di ujung koridor terbuka satu jengkal. Di dalamnya, Xiang Bai duduk di depan piano tanpa dasi. Jasnya tersampir di sandaran kursi. Dan dia tersenyum, sungguh-sungguh, dengan cara yang tidak pernah kulihat di ruang kelas.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 16314, 0, 101, 0, 0, 10, '', 0, ''),
(16314, 16314, 'EV1495_CH', '', '', '', 0, 1, 0, 0, 0, 10, '', 0, ''),
(16315, 16315, 'EV1495_A1', '', 'Aku berdiri di dinding koridor sampai nada terakhir menggantung. Aku pergi sebelum dia berbalik. Aku tidak yakin dia tidak tahu aku di sana.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 0, 0, 101, 0, 0, 10, '', 0, ''),
(16316, 16316, 'EV1495_B1', 'Devano', '老师，晚上好。 *(Lǎoshī, wǎnshang hǎo. — "Laoshi, selamat malam.")*', '', 16317, 0, 0, 0, 0, 10, '', 0, ''),
(16317, 16317, 'EV1495_B2', '', 'Senyumnya hilang dalam satu detik. Dia berdiri, merapikan kemeja, dan memakai dasinya kembali yang rupanya ada di saku.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 16318, 0, 101, 0, 0, 10, '', 0, ''),
(16318, 16318, 'EV1495_B3', 'Xiang Bai', '…Devano. Kamu belum pulang.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 16319, 0, 101, 0, 0, 10, '', 0, ''),
(16319, 16319, 'EV1495_B4', '', 'Aku tidak tahu apakah aku telah merusak sesuatu atau membuka sesuatu.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 0, 0, 101, 0, 0, 10, '', 0, ''),
(16320, 16320, 'EV1495_C1', '', 'Aku berbalik dengan hati-hati dan turun lewat tangga samping. Nada terakhir menyusulku sampai pintu keluar.', '', 0, 0, 0, 0, 0, 10, '', 0, '');

INSERT INTO tbl_dialogue_options (
    option_id, dialogue_id, node_id, option_text, next_dialogue_id, next_node_id,
    target_npc_id, delta_guanxi, delta_etiq, delta_lang, delta_mh, set_flag_key, set_flag_name, set_flag_value, set_flag_val,
    response_code, condition_expr, action_code
) VALUES
-- 1490 Pilihan 1 (node 16218)
(16211, 16218, 16218, '[Ambil separuh tumpukan tanpa bertanya lagi]', 16219, 16219, NULL, 0, 0, 0, 0, 'dr_ea1_ambil', 'dr_ea1_ambil', 1, 1, '', '', ''),
(16212, 16218, 16218, '[Tawarkan sekali lagi, lebih sopan]', 16221, 16221, NULL, 0, 0, 0, 0, 'dr_ea1_tawar_lagi', 'dr_ea1_tawar_lagi', 1, 1, '', '', ''),
(16213, 16218, 16218, '[Biarkan, "oke"]', 16224, 16224, NULL, 0, 0, 0, 0, 'dr_ea1_biarkan', 'dr_ea1_biarkan', 1, 1, '', '', ''),

-- 1491 Pilihan 1 (node 16235)
(16231, 16235, 16235, '[Berdiri diam sampai selesai, lalu bicara pelan]', 16236, 16236, NULL, 0, 0, 0, 0, 'dr_ym1_diam', 'dr_ym1_diam', 1, 1, '', '', ''),
(16232, 16235, 16235, '[Masuk dan memuji dengan suara keras]', 16240, 16240, NULL, 0, 0, 0, 0, 'dr_ym1_pujian_keras', 'dr_ym1_pujian_keras', 1, 1, '', '', ''),
(16233, 16235, 16235, '[Pergi, tidak ingin mengganggu]', 16244, 16244, NULL, 0, 0, 0, 0, 'dr_ym1_pergi', 'dr_ym1_pergi', 1, 1, '', '', ''),

-- 1492 Pilihan 1 (node 16255)
(16251, 16255, 16255, '[Bilang: "Kalau suatu hari kamu butuh, bilang ya."]', 16256, 16256, NULL, 0, 0, 0, 0, 'dr_ea3_tawar', 'dr_ea3_tawar', 1, 1, '', '', ''),
(16252, 16255, 16255, '[Hanya tersenyum, dan mendorong buburnya sedikit ke depannya]', 16259, 16259, NULL, 0, 0, 0, 0, 'dr_ea3_senyum', 'dr_ea3_senyum', 1, 1, '', '', ''),
(16253, 16255, 16255, '[Letakkan satu permen di sebelah ponselnya (balasan)]', 16260, 16260, NULL, 0, 0, 0, 0, 'dr_ea3_permen', 'dr_ea3_permen', 1, 1, '', '', ''),

-- 1493 Pilihan 1 (node 16276)
(16271, 16276, 16276, '[Ambil satu permintaan dari tangannya]', 16277, 16277, NULL, 0, 0, 0, 0, 'dr_lh2_ambil', 'dr_lh2_ambil', 1, 1, '', '', ''),
(16272, 16276, 16276, '[Bilang pelan: "Kamu boleh bilang tidak, kok."]', 16279, 16279, NULL, 0, 0, 0, 0, 'dr_lh2_tanya', 'dr_lh2_tanya', 1, 1, '', '', ''),
(16273, 16276, 16276, '[Pergi, bukan urusanku]', 16283, 16283, NULL, 0, 0, 0, 0, 'dr_lh2_pergi', 'dr_lh2_pergi', 1, 1, '', '', ''),

-- 1494 Pilihan 1 (node 16294)
(16291, 16294, 16294, '[Tutup pintu pelan, kembali lain kali]', 16295, 16295, NULL, 0, 0, 0, 0, 'dr_xb1_pergi', 'dr_xb1_pergi', 1, 1, '', '', ''),
(16292, 16294, 16294, '[Letakkan catatan sopan di meja, lalu pergi]', 16296, 16296, NULL, 0, 0, 0, 0, 'dr_xb1_catatan', 'dr_xb1_catatan', 1, 1, '', '', ''),
(16293, 16294, 16294, '[Ketuk keras dan panggil namanya]', 16298, 16298, NULL, 0, 0, 0, 0, 'dr_xb1_bangunkan', 'dr_xb1_bangunkan', 1, 1, '', '', ''),

-- 1495 Pilihan 1 (node 16314)
(16311, 16314, 16314, '[Dengarkan sampai selesai, lalu pergi tanpa suara]', 16315, 16315, NULL, 0, 0, 0, 0, 'dr_xb2_dengar', 'dr_xb2_dengar', 1, 1, '', '', ''),
(16312, 16314, 16314, '[Ketuk setelah lagu selesai, dan sapa dengan sopan]', 16316, 16316, NULL, 0, 0, 0, 0, 'dr_xb2_sapa', 'dr_xb2_sapa', 1, 1, '', '', ''),
(16313, 16314, 16314, '[Pergi sebelum dia sadar ada orang]', 16320, 16320, NULL, 0, 0, 0, 0, 'dr_xb2_pergi', 'dr_xb2_pergi', 1, 1, '', '', '');

-- ==================== REGISTRASI EVENT 1490-1495 ====================
-- Prioritas 51 (24 Des 2026): di atas ajakan Tongxin 1410-1412 dan 1002 (50), supaya pintu tidak selalu kalah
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
(1490, 'Pintu Arc: Tawaran yang Ditolak', 104, 9, 11, 'Siang', 'Any',
 0, 0, 0, 100, 0, 100, 0, 0, 0, 0, 0, NULL, NULL, 1, 51, 16210, 0, 0,
 0, 0,
 'BLOCK_START', '', 'ONCE', 0, NULL, NULL, 'Burnout', 0, 'DAY >= 9 && DAY <= 11 && KNOWN:104', '', '', 1),

(1491, 'Pintu Arc: Ruang Latihan', 103, 14, 17, 'Siang', 'Any',
 0, 0, 0, 100, 0, 100, 0, 0, 0, 0, 0, NULL, NULL, 1, 51, 16230, 0, 0,
 0, 0,
 'BLOCK_START', '', 'ONCE', 0, NULL, NULL, 'Burnout', 0, 'DAY >= 14 && DAY <= 17 && KNOWN:103', '', '', 1),

(1492, 'Pintu Arc: Yang Tidak Pernah Minta', 104, 37, 40, 'Siang', 'Any',
 0, 0, 0, 100, 0, 100, 0, 0, 0, 0, 0, NULL, NULL, 1, 51, 16250, 0, 0,
 0, 0,
 'BLOCK_START', '', 'ONCE', 0, NULL, NULL, 'Burnout', 0, 'DAY >= 37 && DAY <= 40 && KNOWN:104', '', '', 1),

(1493, 'Pintu Arc: Tiga Permintaan Sekaligus', 102, 37, 41, 'Siang', 'Any',
 0, 0, 0, 100, 0, 100, 0, 0, 0, 0, 0, NULL, NULL, 1, 51, 16270, 0, 0,
 0, 0,
 'BLOCK_START', '', 'ONCE', 0, NULL, NULL, 'Burnout', 0, 'DAY >= 37 && DAY <= 41 && KNOWN:102', '', '', 1),

(1494, 'Pintu Arc: Pintu yang Tidak Tertutup', 101, 26, 29, 'Siang', 'Any',
 0, 0, 0, 100, 0, 100, 0, 0, 0, 0, 0, NULL, NULL, 1, 51, 16290, 0, 0,
 0, 0,
 'BLOCK_START', '', 'ONCE', 0, NULL, NULL, 'Burnout', 0, 'DAY >= 26 && DAY <= 29 && DAY != 28 && KNOWN:101', '', '', 1),

(1495, 'Pintu Arc: Dari Ruang Musik', 101, 41, 43, 'Malam', 'Any',
 0, 0, 0, 100, 0, 100, 0, 0, 0, 0, 0, NULL, NULL, 1, 51, 16310, 0, 0,
 0, 0,
 'BLOCK_START', '', 'ONCE', 0, NULL, NULL, 'Burnout', 0, 'DAY >= 41 && DAY <= 43 && KNOWN:101', '', '', 1);

-- ==================== PILIHAN BAHASA / ETIKA (25 Des 2026) ====================
INSERT INTO tbl_dialogue_nodes (
    node_id, dialogue_id, dialogue_code, speaker_name, dialogue_text, character_sprite_path,
    next_dialogue_id, has_options, npc_id, req_language, req_etiquette, priority,
    condition_expr, alt_next_node_id, bg_texture
) VALUES
(16284, 16284, 'EV1493_D1', 'Devano', 'Maaf, malam ini Haoran sudah kupinjam. Besok pagi, ya?', '', 16285, 0, 0, 0, 0, 10, '', 0, ''),
(16285, 16285, 'EV1493_D2', '', 'Ketiganya saling pandang, lalu mundur satu per satu sambil mengangguk. Haoran tidak menolak siapa pun, dan tidak ada yang kehilangan muka.', '', 16286, 0, 0, 0, 0, 10, '', 0, ''),
(16286, 16286, 'EV1493_D3', 'Li Haoran', 'Wait. You didn''t borrow me for anything.', 'Assets/Character/Li Haoran/Li Haoran.png', 16287, 0, 102, 0, 0, 10, '', 0, ''),
(16287, 16287, 'EV1493_D4', 'Devano', 'Memang tidak. Lain kali kamu juga boleh bilang tidak, kok.', '', 16288, 0, 0, 0, 0, 10, '', 0, ''),
(16288, 16288, 'EV1493_D5', '', 'Dia tertawa pendek, lalu diam lebih lama dari biasanya. Kaleng kopi di sebelah laptopnya akhirnya dia buang.', 'Assets/Character/Li Haoran/Li Haoran.png', 0, 0, 102, 0, 0, 10, '', 0, ''),
(16302, 16302, 'EV1494_D1', '', 'Aku menaruh lembar tugas di kantong di luar pintu dan menutup pintunya inci demi inci. Lalu aku membalik papan kecil di gagangnya: *请勿打扰.* *(Qǐng wù dǎrǎo — "Mohon jangan diganggu.")*', '', 16303, 0, 0, 0, 0, 10, '', 0, ''),
(16303, 16303, 'EV1494_D2', '', 'Dua mahasiswa datang membawa map. Aku menunjuk papan itu dan menempelkan telunjuk ke bibir. Mereka mengangguk, dan kami bertiga menjauh dengan ujung sepatu.', '', 0, 0, 0, 0, 0, 10, '', 0, '');

INSERT INTO tbl_dialogue_options (
    option_id, dialogue_id, node_id, option_text, next_dialogue_id, next_node_id,
    target_npc_id, delta_guanxi, delta_etiq, delta_lang, delta_mh, set_flag_key, set_flag_name, set_flag_value, set_flag_val,
    response_code, condition_expr, action_code
) VALUES
(16274, 16276, 16276, '[Etika] Jadi alasan supaya dia bisa mundur tanpa menolak', 16284, 16284, NULL, 0, 0, 0, 0, 'dr_lh2_tanya', 'dr_lh2_tanya', 1, 1, '', 'CE >= @gate_d4_ce_high', ''),
(16294, 16294, 16294, '[Etika] Taruh tugas di luar, lalu jaga supaya tidak ada yang mengetuk', 16302, 16302, NULL, 0, 0, 0, 0, 'dr_xb1_pergi', 'dr_xb1_pergi', 1, 1, '', 'CE >= @gate_d4_ce_high', '');
