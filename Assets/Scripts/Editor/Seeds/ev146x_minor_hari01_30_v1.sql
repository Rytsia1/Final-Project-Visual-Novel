-- ============================================================================
-- Seed Event MINOR HARI 1-30 (Event 1460-1466)
-- Naskah verbatim dari Assets/AgentDocs/Events/ev146x_minor_hari01_30.md
-- Rentang ID: node 15900-15999, option 15900-15999, event_id 1460-1466
-- Idempoten: aman dijalankan berulang kali.
-- ============================================================================

DELETE FROM tbl_dialogue_options WHERE option_id BETWEEN 15900 AND 15999 OR node_id BETWEEN 15900 AND 15999;
DELETE FROM tbl_dialogue_nodes WHERE node_id BETWEEN 15900 AND 15999;

INSERT INTO tbl_dialogue_nodes (
    node_id, dialogue_id, dialogue_code, speaker_name, dialogue_text, character_sprite_path,
    next_dialogue_id, has_options, npc_id, req_language, req_etiquette, priority,
    condition_expr, alt_next_node_id, bg_texture
) VALUES
-- ==================== 1460 HARI 9 MALAM: AIR PANAS (15900-15909) ====================
(15900, 15900, 'EV1460_01', '', 'Aku baru selesai belajar kosakata ketika sadar bajuku sudah bau keringat dua hari. Pukul sepuluh empat puluh. Kamar mandi di ujung koridor kosong. Aku memutar keran, menunggu uapnya muncul. Uap tidak muncul. Air yang keluar terasa seperti besi.', '', 15901, 0, 0, 0, 0, 10, '', 0, ''),
(15901, 15901, 'EV1460_02', '', 'Di pintu, di bawah stiker perlengkapan darurat, ada selembar kertas: 热水供应时间：18:00–22:00. *(Rè shuǐ gōngyìng shíjiān: shíbā diǎn zhì èrshí''èr diǎn — "Jam air panas: 18.00 sampai 22.00.")*', '', 15902, 0, 0, 0, 0, 10, '', 0, ''),
(15902, 15902, 'EV1460_R1', '', '', '', 15903, 0, 0, 0, 0, 10, 'LP >= @lp_tier1', 15904, ''),
(15903, 15903, 'EV1460_LP', '', 'Aku membacanya dan tidak ada yang perlu diterjemahkan. Jam sepuluh, air panas berhenti. Sekarang jam sepuluh empat puluh.', '', 15905, 0, 0, 0, 0, 10, '', 0, ''),
(15904, 15904, 'EV1460_NOLP', '', 'Aku hanya mengenali angka-angkanya. Satu dari mereka lebih kecil daripada jam di ponselku, dan itu sudah cukup menjelaskan.', '', 15905, 0, 0, 0, 0, 10, '', 0, ''),
(15905, 15905, 'EV1460_R2', '', '', '', 15906, 0, 0, 0, 0, 10, 'KNOWN:104', 15907, ''),
(15906, 15906, 'EV1460_ED', 'Edelweiss (WeChat)', 'Ponselku bergetar saat aku masih memegang keran. "Eh, air panasnya cuma sampai jam 10 lho 😭 maaf lupa bilang!!"', 'Assets/Character/Edelweiss/Edelweiss.png', 15907, 0, 104, 0, 0, 10, '', 0, ''),
(15907, 15907, 'EV1460_CH', '', '', '', 0, 1, 0, 0, 0, 10, '', 0, ''),
(15908, 15908, 'EV1460_A1', '', 'Aku menyalakan keran dan menyesali semuanya dalam empat detik. Kamar mandi menggemakan sesuatu yang mungkin bukan nyanyian.', '', 0, 0, 0, 0, 0, 10, '', 0, ''),
(15909, 15909, 'EV1460_B1', '', 'Aku memotret kertas itu dan menyimpannya di galeri, di antara foto-foto yang sengaja kusimpan: tanda toilet, struk kantin, nomor loket. Besok aku tidak akan terlambat.', '', 0, 0, 0, 0, 0, 10, '', 0, ''),

-- ==================== 1461 AFTER_ACTIVITY PU-02 (H8-40): WUXIU (15910-15919) ====================
(15910, 15910, 'EV1461_01', '', 'Aku menutup pintu dan berbaring. Pukul dua belas empat puluh.', '', 15911, 0, 0, 0, 0, 10, '', 0, ''),
(15911, 15911, 'EV1461_02', '', 'Sunyinya berbeda dari sunyi malam. Tidak ada yang mematikan lampu, tapi semua pintu tertutup, dan koridor terdengar seperti perpustakaan. Dari kamar sebelah tidak ada satu pun suara.', '', 15912, 0, 0, 0, 0, 10, '', 0, ''),
(15912, 15912, 'EV1461_03', '', 'Di bawah pintu, seseorang menyelipkan secarik kertas bergaris tangan: *午休请保持安静。* *(Wǔxiū qǐng bǎochí ānjìng. — "Waktu tidur siang, mohon tenang.")*', '', 15913, 0, 0, 0, 0, 10, '', 0, ''),
(15913, 15913, 'EV1461_CH', '', '', '', 0, 1, 0, 0, 0, 10, '', 0, ''),
(15914, 15914, 'EV1461_A1', '', 'Aku menaruh ponsel dengan layar menghadap ke bawah. Sepuluh menit kemudian aku ikut tertidur, dan tidak ada yang membangunkanku.', '', 0, 0, 0, 0, 0, 10, '', 0, ''),
(15915, 15915, 'EV1461_B1', '', 'Aku memakai headphone dan menurunkan kecerahan layar. Tidak ada yang mengetuk. Tapi seluruh lantai terasa tahu bahwa aku ada.', '', 0, 0, 0, 0, 0, 10, '', 0, ''),

-- ==================== 1462 HARI 16 SIANG: SEPEDA BERSAMA (15920-15929) ====================
(15920, 15920, 'EV1462_01', '', 'Praktikum mulai jam dua. Sekarang jam satu empat puluh, dan gedung labnya ada di seberang kampus, lima belas menit berjalan kaki kalau tidak ada yang menghalangi jalan.', '', 15921, 0, 0, 0, 0, 10, '', 0, ''),
(15921, 15921, 'EV1462_02', '', 'Di depan asrama, deretan sepeda kuning berjajar rapi. Masing-masing punya kode QR di setang. Beberapa mahasiswa sudah melaju melewatiku tanpa melihat ke bawah.', '', 15922, 0, 0, 0, 0, 10, '', 0, ''),
(15922, 15922, 'EV1462_R1', '', '', '', 15923, 0, 0, 0, 0, 10, 'APP:WECHATPAY || APP:ALIPAY', 15924, ''),
(15923, 15923, 'EV1462_CH', '', '', '', 0, 1, 0, 0, 0, 10, '', 0, ''),
(15924, 15924, 'EV1462_ELSE1', '', 'Aku memindai kode itu dengan kamera biasa. Yang muncul hanya halaman yang meminta aku masuk ke sebuah aplikasi yang belum kupunya. Beberapa orang menatapku, lalu kembali ke ponsel mereka. Aku berlari.', '', 15927, 0, 0, 0, 0, 10, '', 0, ''),
(15925, 15925, 'EV1462_A1', '', 'Layar ponselku menyala hijau, lalu ada bunyi klik kecil dari gembok roda. Aku tiba di depan pintu lab dengan napas yang masih teratur, empat menit lebih awal.', '', 0, 0, 0, 0, 0, 10, '', 0, ''),
(15926, 15926, 'EV1462_B1', '', 'Aku memutuskan satu kampus cukup kupelajari dengan kaki. Aku tiba tepat ketika Xiang Bai menutup pintu.', '', 0, 0, 0, 0, 0, 10, '', 0, ''),
(15927, 15927, 'EV1462_ELSE2', '', 'Aku tiba di depan pintu lab dengan napas terputus-putus. Xiang Bai melirik jam, lalu mengangguk sedikit ke arah kursi kosong. Hari ini aku beruntung.', '', 0, 0, 0, 0, 0, 10, '', 0, ''),

-- ==================== 1463 HARI 17 SIANG: BESOK LIBUR (15930-15949) ====================
(15930, 15930, 'EV1463_01', '', 'Kelas sore dibatalkan separuh. Di lorong, mahasiswa berdiri berkelompok menatap ponsel dengan wajah orang yang menunggu hasil ujian. "票抢到了吗？" "没呢，12306一直转圈。" *(Sudah dapat tiketnya? — Belum, 12306 muter terus.)*', '', 15931, 0, 0, 0, 0, 10, '', 0, ''),
(15931, 15931, 'EV1463_R1', '', '', '', 15932, 0, 0, 0, 0, 10, 'LP >= @lp_tier1', 15933, ''),
(15932, 15932, 'EV1463_LP', '', 'Aku mengerti separuh dari semuanya sekarang. 12306 adalah aplikasi tiket kereta, dan malam ini seluruh kampus berebut kursi di dalamnya.', '', 15934, 0, 0, 0, 0, 10, '', 0, ''),
(15933, 15933, 'EV1463_NOLP', '', 'Aku mengenali angka 12306 dan wajah-wajah panik. Itu sudah cukup untuk tahu ada sesuatu yang besar.', '', 15934, 0, 0, 0, 0, 10, '', 0, ''),
(15934, 15934, 'EV1463_R2', '', '', '', 15935, 0, 0, 0, 0, 10, 'KNOWN:103', 15937, ''),
(15935, 15935, 'EV1463_YM1', 'Yang Mei', 'Yang Mei berhenti di sampingku. Kopernya sudah di tangan. "我明天一早的车。" *(Wǒ míngtiān yìzǎo de chē. — "Besok pagi-pagi keretaku.")*', 'Assets/Character/Yang Mei/Yang Mei.png', 15936, 0, 103, 0, 0, 10, '', 0, ''),
(15936, 15936, 'EV1463_YM2', 'Yang Mei', 'Sampai ketemu setelah libur.', 'Assets/Character/Yang Mei/Yang Mei.png', 15937, 0, 103, 0, 0, 10, '', 0, ''),
(15937, 15937, 'EV1463_R3', '', '', '', 15938, 0, 0, 0, 0, 10, 'KNOWN:102 && DONE:1130', 15939, ''),
(15938, 15938, 'EV1463_HR', 'Haoran', 'My flight''s at six. I haven''t packed. Or maybe I did. Have you seen a black charger?', 'Assets/Character/Li Haoran/Li Haoran.png', 15939, 0, 102, 0, 0, 10, '', 0, ''),
(15939, 15939, 'EV1463_R4', '', '', '', 15940, 0, 0, 0, 0, 10, 'KNOWN:104', 15941, ''),
(15940, 15940, 'EV1463_ED', 'Edelweiss (WeChat)', 'Besok mulai libur 7 hari, kantin tutup. Stok makanan sekarang ya, minimarket gerbang pasti penuh sore ini.', 'Assets/Character/Edelweiss/Edelweiss.png', 15941, 0, 104, 0, 0, 10, '', 0, ''),
(15941, 15941, 'EV1463_CH', '', '', '', 0, 1, 0, 0, 0, 10, '', 0, ''),
(15942, 15942, 'EV1463_A1', '', 'Antrean mengular sampai ke rak mi instan. Orang-orang membawa keranjang seperti sedang bersiap menghadapi musim dingin. Aku membeli roti, susu, dan sebungkus kacang. Aku membaca setiap label dua kali.', '', 0, 0, 0, 0, 0, 10, '', 0, ''),
(15943, 15943, 'EV1463_B1', '', 'Tujuh hari. Pasti ada jalan.', '', 0, 0, 0, 0, 0, 10, '', 0, ''),

-- ==================== 1464 HARI 25 PAGI: KEMBALI KE KELAS (15950-15969) ====================
(15950, 15950, 'EV1464_01', '', 'Kuliah pertama setelah libur. Ruangan lebih penuh dari yang kuingat, seperti semua orang pulang membawa lebih banyak energi dan lebih sedikit tidur.', '', 15951, 0, 0, 0, 0, 10, '', 0, ''),
(15951, 15951, 'EV1464_02', 'Xiang Bai', '下周二期中考试，闭卷，范围是第一章到第六章，带学生证。 *(Xià zhōu''èr qīzhōng kǎoshì, bìjuàn, fànwéi shì dì-yī zhāng dào dì-liù zhāng, dài xuéshēngzhèng. — "Selasa depan ujian tengah semester, tutup buku, cakupannya bab satu sampai enam, bawa kartu mahasiswa.")*', 'Assets/Character/Xiang Bai/Xiang Bai.png', 15952, 0, 101, 0, 0, 10, '', 0, ''),
(15952, 15952, 'EV1464_R1', '', '', '', 15953, 0, 0, 0, 0, 10, 'LP >= @lp_tier1', 15954, ''),
(15953, 15953, 'EV1464_LP', '', 'Aku menangkap semuanya, dan menulisnya di tepi catatan sebelum dia berpindah ke topik berikutnya.', '', 0, 0, 0, 0, 0, 10, '', 0, ''),
(15954, 15954, 'EV1464_NOLP', '', 'Kalimatnya kecil, cepat, dan padat. Aku menangkap 考试, ujian, dan 下周二, Selasa depan. Sisanya hilang sebelum aku sempat menandainya.', '', 15955, 0, 0, 0, 0, 10, '', 0, ''),
(15955, 15955, 'EV1464_CH', '', '', '', 0, 1, 0, 0, 0, 10, '', 0, ''),
(15956, 15956, 'EV1464_A1', '', 'Aku menunjukkan catatan kosongku. Dia membacanya sebentar, lalu menulis sendiri di tepi halaman: *Selasa 13 Okt. Tutup buku. Bab 1–6. Bawa kartu mahasiswa!!*', '', 0, 0, 0, 0, 0, 10, '', 0, ''),
(15957, 15957, 'EV1464_B1', '', 'Papan tulis hanya memuat bab-babnya. Aku mendapat cakupan ujian, tapi tidak mendapat bagian terakhir dari kalimat Xiang Bai.', '', 0, 0, 0, 0, 0, 10, '', 0, ''),
(15958, 15958, 'EV1464_C1', '', 'Satu kalimat tidak akan menentukan apa-apa. Aku akan melihat nanti.', '', 0, 0, 0, 0, 0, 10, '', 0, ''),

-- ==================== 1465 HARI 28 PAGI: REBUTAN KURSI PERPUSTAKAAN (15970-15984) ====================
(15970, 15970, 'EV1465_01', '', 'Pukul tujuh dua puluh, dan di depan pintu perpustakaan sudah ada antrean yang sama panjangnya dengan antrean tiket kereta kemarin. Tidak ada yang bicara. Semua orang memegang botol air dan tas yang terlalu berat.', '', 15971, 0, 0, 0, 0, 10, '', 0, ''),
(15971, 15971, 'EV1465_02', '', 'Begitu pintu dibuka, mereka bergerak seperti air yang dilepas. Aku melihat seorang anak laki-laki menaruh jaket di kursi dan langsung berlari ke kursi di seberangnya untuk menaruh buku. *占座.* *(Zhànzuò — "Memesan kursi.")* Seseorang yang tidak ada di tempat, tapi bukunya sudah duduk lebih dulu.', '', 15972, 0, 0, 0, 0, 10, '', 0, ''),
(15972, 15972, 'EV1465_R1', '', '', '', 15973, 0, 0, 0, 0, 10, 'GX:104 >= @companion_min_guanxi', 15974, ''),
(15973, 15973, 'EV1465_ED', 'Edelweiss (WeChat)', 'Ponselku bergetar saat aku masih di tengah antrean. "Aku udah di dalam. Ada kursi kosong di sebelahku, aku taruh buku catatan kamu di situ. Lantai 2, dekat jendela."', 'Assets/Character/Edelweiss/Edelweiss.png', 15974, 0, 104, 0, 0, 10, '', 0, ''),
(15974, 15974, 'EV1465_CH', '', '', '', 0, 1, 0, 0, 0, 10, '', 0, ''),
(15975, 15975, 'EV1465_A_R', '', '', '', 15976, 0, 0, 0, 0, 10, 'GX:104 >= @companion_min_guanxi', 15977, ''),
(15976, 15976, 'EV1465_A_ED', '', 'Kursinya di sana, bukunya kutemukan dengan stiker kuning di sampulnya: *Devano 👇*. Dia pura-pura tidak menoleh sampai aku duduk.', 'Assets/Character/Edelweiss/Edelweiss.png', 0, 0, 104, 0, 0, 10, '', 0, ''),
(15977, 15977, 'EV1465_A_ELSE', '', 'Aku menemukan satu kursi di sudut lantai tiga, di antara dua orang yang tidak mengangkat kepala sedikit pun.', '', 0, 0, 0, 0, 0, 10, '', 0, ''),
(15978, 15978, 'EV1465_B1', '', 'Aku membalik badan. Perpustakaan akan tetap ada, dan kursi mungkin tidak.', '', 0, 0, 0, 0, 0, 10, '', 0, ''),

-- ==================== 1466 HARI 29 MALAM: MALAM SEBELUM UTS (15985-15999) ====================
(15985, 15985, 'EV1466_01', '', 'Malam ini asrama tidak bersuara. Bukan jam tenang; ini sunyi orang yang pura-pura belajar. Ponselku berbunyi beberapa kali.', '', 15986, 0, 0, 0, 0, 10, '', 0, ''),
(15986, 15986, 'EV1466_R1', '', '', '', 15987, 0, 0, 0, 0, 10, 'GX:102 >= @companion_min_guanxi && DONE:1130', 15988, ''),
(15987, 15987, 'EV1466_HR', 'Haoran (WeChat)', 'Wait. Exam''s TOMORROW? Okay. Okay. Thank you for existing.', 'Assets/Character/Li Haoran/Li Haoran.png', 15988, 0, 102, 0, 0, 10, '', 0, ''),
(15988, 15988, 'EV1466_R2', '', '', '', 15989, 0, 0, 0, 0, 10, 'GX:103 >= @companion_min_guanxi', 15990, ''),
(15989, 15989, 'EV1466_YM', 'Yang Mei (WeChat)', '明天加油。早点睡。 *(Míngtiān jiāyóu. Zǎodiǎn shuì. — "Semangat besok. Tidur lebih awal.")*', 'Assets/Character/Yang Mei/Yang Mei.png', 15990, 0, 103, 0, 0, 10, '', 0, ''),
(15990, 15990, 'EV1466_R3', '', '', '', 15991, 0, 0, 0, 0, 10, 'GX:104 >= @companion_min_guanxi', 15992, ''),
(15991, 15991, 'EV1466_ED', 'Edelweiss (WeChat)', 'Aku nggak bisa tidur 😭 rangkuman bab 4 belum selesai. Kalau aku gagal gimana??', 'Assets/Character/Edelweiss/Edelweiss.png', 15992, 0, 104, 0, 0, 10, '', 0, ''),
(15992, 15992, 'EV1466_R4', '', '', '', 15993, 0, 0, 0, 0, 10, '!FLAG:uts_info_lengkap && GX:104 >= @companion_min_guanxi', 15994, ''),
(15993, 15993, 'EV1466_ED_KARTU', 'Edelweiss (WeChat)', 'Oh iya, jangan lupa bawa kartu mahasiswa besok!!', 'Assets/Character/Edelweiss/Edelweiss.png', 15994, 0, 104, 0, 0, 10, '', 0, ''),
(15994, 15994, 'EV1466_CH', '', '', '', 0, 1, 0, 0, 0, 10, '', 0, ''),
(15995, 15995, 'EV1466_A_PASS', 'Edelweiss (WeChat)', '…Iya. Kamu bener. Aku belajar dua kali lipat dari siapa pun. Makasih. 🥺', 'Assets/Character/Edelweiss/Edelweiss.png', 0, 0, 104, 0, 0, 10, '', 0, ''),
(15996, 15996, 'EV1466_A_FAIL', 'Edelweiss (WeChat)', 'Iya 😭', 'Assets/Character/Edelweiss/Edelweiss.png', 0, 0, 104, 0, 0, 10, '', 0, ''),
(15997, 15997, 'EV1466_B_PASS', 'Yang Mei (WeChat)', '谢谢。你也是，别熬夜。 *(Xièxie. Nǐ yě shì, bié áoyè. — "Terima kasih. Kamu juga, jangan begadang.")*', 'Assets/Character/Yang Mei/Yang Mei.png', 0, 0, 103, 0, 0, 10, '', 0, ''),
(15998, 15998, 'EV1466_B_FAIL', 'Yang Mei (WeChat)', '好。 *(Hǎo. — "Baik.")*', 'Assets/Character/Yang Mei/Yang Mei.png', 0, 0, 103, 0, 0, 10, '', 0, ''),
(15999, 15999, 'EV1466_C1', '', 'Aku menaruh ponsel dengan layar menghadap ke bawah. Besok hari yang besar, dan malam ini hanya milikku.', '', 0, 0, 0, 0, 0, 10, '', 0, '');

INSERT INTO tbl_dialogue_options (
    option_id, dialogue_id, node_id, option_text, next_dialogue_id, next_node_id,
    target_npc_id, stat_gain_guanxi_npc_id, delta_guanxi, effect_guanxi, stat_gain_guanxi_amount,
    delta_etiq, effect_etiquette, stat_gain_etiquette,
    delta_lang, effect_language, stat_gain_language,
    delta_mh, effect_mental,
    set_flag_key, set_flag_name, set_flag_value, set_flag_val,
    response_code, condition_expr, action_code
) VALUES
-- 1460 Pilihan 1 (node 15907)
(15901, 15907, 15907, '[Mandi air dingin saja]', 15908, 15908, NULL, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 'mn9_dingin', 'mn9_dingin', 1, 1, '', '', ''),
(15902, 15907, 15907, '[Foto jadwal itu, mandi besok]', 15909, 15909, NULL, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 'mn9_tahu_jadwal', 'mn9_tahu_jadwal', 1, 1, '', '', ''),

-- 1461 Pilihan 1 (node 15913)
(15911, 15913, 15913, '[Matikan suara dan tidur]', 15914, 15914, NULL, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 'mn_wuxiu_ikut', 'mn_wuxiu_ikut', 1, 1, '', '', ''),
(15912, 15913, 15913, '[Pakai headphone dan lanjut menonton]', 15915, 15915, NULL, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 'mn_wuxiu_abaikan', 'mn_wuxiu_abaikan', 1, 1, '', '', ''),

-- 1462 Pilihan 1 (node 15923)
(15921, 15923, 15923, '[Pindai kode dan naik]', 15925, 15925, NULL, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 'mn16_sepeda', 'mn16_sepeda', 1, 1, '', '', ''),
(15922, 15923, 15923, '[Jalan kaki saja]', 15926, 15926, NULL, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 'mn16_jalan', 'mn16_jalan', 1, 1, '', '', ''),

-- 1463 Pilihan 1 (node 15941)
(15931, 15941, 15941, '[Beli bekal di minimarket gerbang]', 15942, 15942, NULL, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 'lb17_bekal', 'lb17_bekal', 1, 1, '', '', ''),
(15932, 15941, 15941, '[Tidak usah, nanti saja]', 15943, 15943, NULL, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 'lb17_abaikan', 'lb17_abaikan', 1, 1, '', '', ''),

-- 1464 Pilihan 1 (node 15955)
(15951, 15955, 15955, '[Tanya teman setelah kelas]', 15956, 15956, NULL, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 'uts_info_lengkap', 'uts_info_lengkap', 1, 1, '', 'KNOWN:104 || KNOWN:102', ''),
(15952, 15955, 15955, '[Terjemahkan foto papan tulis]', 15957, 15957, NULL, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 'uts_info_sebagian', 'uts_info_sebagian', 1, 1, '', '', ''),
(15953, 15955, 15955, '[Abaikan]', 15958, 15958, NULL, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 'uts_info_lewat', 'uts_info_lewat', 1, 1, '', '', ''),

-- 1465 Pilihan 1 (node 15974)
(15971, 15974, 15974, '[Ikut masuk dan belajar]', 15975, 15975, NULL, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, '', '', 1, 1, '', '', 'IF:GX:104 >= @companion_min_guanxi => SET_FLAG:mn28_kursi_edel=1; APPLY_ACTIVITY:AK-03:bypass=1:focus=AT; CONSUME_SLOT_ON_COMPLETE'),
(15972, 15974, 15974, '[Tidur lebih lama, belajar nanti]', 15978, 15978, NULL, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 'mn28_tidur', 'mn28_tidur', 1, 1, '', '', ''),

-- 1466 Pilihan 1 (node 15994)
(15981, 15994, 15994, '[Balas Edelweiss]', 15995, 15995, 104, 104, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, '', '', 1, 1, '', 'GX:104 >= @companion_min_guanxi', 'OPEN_WECHAT_COMPOSER:104:15995:15996:sapa:SET_FLAG:mn29_balas_edel; APPLY_ACTIVITY:SO-02:npc=104'),
(15982, 15994, 15994, '[Balas Yang Mei]', 15997, 15997, 103, 103, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, '', '', 1, 1, '', 'GX:103 >= @companion_min_guanxi', 'OPEN_WECHAT_COMPOSER:103:15997:15998:sapa:SET_FLAG:mn29_balas_yangmei; APPLY_ACTIVITY:SO-02:npc=103'),
(15983, 15994, 15994, '[Letakkan ponsel]', 15999, 15999, NULL, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 'mn29_diam', 'mn29_diam', 1, 1, '', '', '');

-- ==================== REGISTRASI EVENT 1460-1466 ====================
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
(1460, 'Minor: Air Panas Asrama', NULL, 9, 9, 'Malam', 'Any',
 0, 0, 0, 100, 0, 100, 0, 0, 0, 0, 0, NULL, NULL, 1, 45, 15900, 0, 0,
 'EV1460_AIR_PANAS', 9, 9, 'Evening', 0, 0, 0, NULL, 1, 15900, 0, 0,
 'BLOCK_START', '', 'ONCE', 0, NULL, NULL, 'Burnout', 0, 'DAY == 9', '', '', 1),

(1461, 'Minor: Wuxiu Jam Tenang Siang', NULL, 8, 40, 'Any', 'Any',
 0, 0, 0, 100, 0, 100, 0, 0, 0, 0, 0, NULL, NULL, 1, 45, 15910, 0, 0,
 'EV1461_WUXIU_SIANG', 8, 40, 'Any', 0, 0, 0, NULL, 1, 15910, 0, 0,
 'AFTER_ACTIVITY', 'PU-02', 'ONCE', 0, NULL, NULL, 'Burnout', 0, 'DAY >= 8 && DAY <= 40', '', '', 1),

(1462, 'Minor: Sepeda Bersama', NULL, 16, 16, 'Siang', 'Any',
 0, 0, 0, 100, 0, 100, 0, 0, 0, 0, 0, NULL, NULL, 1, 48, 15920, 0, 0,
 'EV1462_SEPEDA_BERSAMA', 16, 16, 'Afternoon', 0, 0, 0, NULL, 1, 15920, 0, 0,
 'BLOCK_START', '', 'ONCE', 0, NULL, NULL, 'Burnout', 0, 'DAY == 16', '',
 'IF:!(APP:WECHATPAY || APP:ALIPAY) => SET_FLAG:mn16_jalan=1', 1),

(1463, 'Minor: Besok Libur', NULL, 17, 17, 'Siang', 'Any',
 0, 0, 0, 100, 0, 100, 0, 0, 0, 0, 0, NULL, NULL, 1, 62, 15930, 0, 0,
 'EV1463_BESOK_LIBUR', 17, 17, 'Afternoon', 0, 0, 0, NULL, 1, 15930, 0, 0,
 'BLOCK_START', '', 'ONCE', 0, NULL, NULL, 'Burnout', 0, 'DAY == 17', '',
 'IF:KNOWN:104 => SET_FLAG:lb17_edel=1', 1),

(1464, 'Minor: Kembali ke Kelas', NULL, 25, 25, 'Pagi', 'Any',
 0, 0, 0, 100, 0, 100, 0, 0, 0, 0, 0, NULL, NULL, 1, 60, 15950, 0, 0,
 'EV1464_KEMBALI_KELAS', 25, 25, 'Morning', 0, 0, 0, NULL, 1, 15950, 0, 0,
 'BLOCK_START', '', 'ONCE', 0, NULL, NULL, 'Burnout', 0, 'DAY == 25', '',
 'IF:LP >= @lp_tier1 => SET_FLAG:uts_info_lengkap=1', 1),

(1465, 'Minor: Rebutan Kursi Perpustakaan', NULL, 28, 28, 'Pagi', 'Any',
 0, 0, 0, 100, 0, 100, 0, 0, 0, 0, 0, NULL, NULL, 1, 55, 15970, 0, 0,
 'EV1465_REBUTAN_KURSI', 28, 28, 'Morning', 0, 0, 0, NULL, 1, 15970, 0, 0,
 'BLOCK_START', '', 'ONCE', 0, NULL, NULL, 'Burnout', 0, 'DAY == 28', '', '', 1),

(1466, 'Minor: Malam Sebelum UTS', NULL, 29, 29, 'Malam', 'Any',
 0, 0, 0, 100, 0, 100, 0, 0, 0, 0, 0, NULL, NULL, 1, 70, 15985, 0, 0,
 'EV1466_MALAM_UTS', 29, 29, 'Evening', 0, 0, 0, NULL, 1, 15985, 0, 0,
 'BLOCK_START', '', 'ONCE', 0, NULL, NULL, 'Burnout', 0, 'DAY == 29', '', '', 1);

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
(1460, 'EV1460_AIR_PANAS', 'Minor: Air Panas Asrama', 45, 9, 9, 'Malam', 0,
 0, 0, 0, 0, 100, 0, 100, 0, 0, 0, 0, -1, NULL, NULL, 15900, 0, 0, 0, 0,
 'BLOCK_START', '', 'ONCE', 0, NULL, NULL, 'Burnout', 0, 'DAY == 9', '', '', 1),

(1461, 'EV1461_WUXIU_SIANG', 'Minor: Wuxiu Jam Tenang Siang', 45, 8, 40, 'Any', 0,
 0, 0, 0, 0, 100, 0, 100, 0, 0, 0, 0, -1, NULL, NULL, 15910, 0, 0, 0, 0,
 'AFTER_ACTIVITY', 'PU-02', 'ONCE', 0, NULL, NULL, 'Burnout', 0, 'DAY >= 8 && DAY <= 40', '', '', 1),

(1462, 'EV1462_SEPEDA_BERSAMA', 'Minor: Sepeda Bersama', 48, 16, 16, 'Siang', 0,
 0, 0, 0, 0, 100, 0, 100, 0, 0, 0, 0, -1, NULL, NULL, 15920, 0, 0, 0, 0,
 'BLOCK_START', '', 'ONCE', 0, NULL, NULL, 'Burnout', 0, 'DAY == 16', '',
 'IF:!(APP:WECHATPAY || APP:ALIPAY) => SET_FLAG:mn16_jalan=1', 1),

(1463, 'EV1463_BESOK_LIBUR', 'Minor: Besok Libur', 62, 17, 17, 'Siang', 0,
 0, 0, 0, 0, 100, 0, 100, 0, 0, 0, 0, -1, NULL, NULL, 15930, 0, 0, 0, 0,
 'BLOCK_START', '', 'ONCE', 0, NULL, NULL, 'Burnout', 0, 'DAY == 17', '',
 'IF:KNOWN:104 => SET_FLAG:lb17_edel=1', 1),

(1464, 'EV1464_KEMBALI_KELAS', 'Minor: Kembali ke Kelas', 60, 25, 25, 'Pagi', 0,
 0, 0, 0, 0, 100, 0, 100, 0, 0, 0, 0, -1, NULL, NULL, 15950, 0, 0, 0, 0,
 'BLOCK_START', '', 'ONCE', 0, NULL, NULL, 'Burnout', 0, 'DAY == 25', '',
 'IF:LP >= @lp_tier1 => SET_FLAG:uts_info_lengkap=1', 1),

(1465, 'EV1465_REBUTAN_KURSI', 'Minor: Rebutan Kursi Perpustakaan', 55, 28, 28, 'Pagi', 0,
 0, 0, 0, 0, 100, 0, 100, 0, 0, 0, 0, -1, NULL, NULL, 15970, 0, 0, 0, 0,
 'BLOCK_START', '', 'ONCE', 0, NULL, NULL, 'Burnout', 0, 'DAY == 28', '', '', 1),

(1466, 'EV1466_MALAM_UTS', 'Minor: Malam Sebelum UTS', 70, 29, 29, 'Malam', 0,
 0, 0, 0, 0, 100, 0, 100, 0, 0, 0, 0, -1, NULL, NULL, 15985, 0, 0, 0, 0,
 'BLOCK_START', '', 'ONCE', 0, NULL, NULL, 'Burnout', 0, 'DAY == 29', '', '', 1);
