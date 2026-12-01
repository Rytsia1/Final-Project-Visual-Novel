-- ============================================================================
-- Seed Event 1130: DEBUT LI HAORAN (Hari 8-12, AFTER_ACTIVITY AK-01)
-- Naskah verbatim dari Assets/AgentDocs/events/ev1130_debut_haoran.md
-- Rentang ID: node 15000-15099, option 15000-15099, event_id 1130
-- Idempoten: aman dijalankan berulang kali.
-- ============================================================================

DELETE FROM tbl_dialogue_options WHERE option_id BETWEEN 15000 AND 15099 OR node_id BETWEEN 15000 AND 15099;
DELETE FROM tbl_dialogue_nodes WHERE node_id BETWEEN 15000 AND 15099;

INSERT INTO tbl_dialogue_nodes (
    node_id, dialogue_id, dialogue_code, speaker_name, dialogue_text, character_sprite_path,
    next_dialogue_id, has_options, npc_id, req_language, req_etiquette, priority,
    condition_expr, alt_next_node_id, bg_texture
) VALUES
-- ==================== ADEGAN 1 — KALIMAT TERAKHIR ====================
(15000, 15000, 'EV1130_01', '', 'Kelas Xiang Bai selesai seperti biasanya: tepat waktu, tanpa basa-basi. Dia menutup laptop, lalu mengucapkan satu kalimat terakhir sambil memasukkan kabel ke tas.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 15001, 0, 101, 0, 0, 10, '', 0, ''),
(15001, 15001, 'EV1130_02', 'Xiang Bai', '作业周三之前交到学习通，格式和上次一样。
<size=80%><i>Zuòyè zhōusān zhīqián jiāo dào Xuéxítōng, géshì hé shàng cì yíyàng. — "Tugas dikumpulkan di Xuexitong sebelum Rabu, formatnya sama seperti kemarin."</i></size>', 'Assets/Character/Xiang Bai/Xiang Bai.png', 15002, 0, 101, 0, 0, 10, '', 0, ''),
(15002, 15002, 'EV1130_R1', '', '', '', 15003, 0, 0, 0, 0, 10, 'LP >= @lp_tier1', 15004, ''),
(15003, 15003, 'EV1130_03_HI', '', '周三. Rabu. 学习通. Sisanya terlalu cepat, tapi dua kata itu cukup untuk tahu apa yang harus kucari.', '', 15005, 0, 0, 0, 0, 10, '', 0, ''),
(15004, 15004, 'EV1130_03_LO', '', 'Satu-satunya kata yang kutangkap: 学习通. Aku hafal kata itu sejak Xiang Bai menulisnya di WeChat malam itu. Kalimat sebelum dan sesudahnya lewat begitu saja.', '', 15005, 0, 0, 0, 0, 10, '', 0, ''),
(15005, 15005, 'EV1130_04', '', 'Ruangan mulai bergerak. Kursi bergeser, ritsleting tas, seseorang tertawa di barisan belakang.', '', 15006, 0, 0, 0, 0, 10, '', 0, ''),
(15006, 15006, 'EV1130_05', '', 'Dua baris di depanku, seorang laki-laki memutar badan sambil memegang gelas kopi kertas. Rambutnya bergelombang dan tidak rapi dengan cara yang kelihatan disengaja. Kemejanya dikancingkan meleset satu lubang. Kerah kirinya lebih tinggi daripada kanannya.', 'Assets/Character/Li Haoran/Li Haoran.png', 15007, 0, 102, 0, 0, 10, '', 0, ''),
(15007, 15007, 'EV1130_06', '', 'Wajahnya kukenal dari foto profil di grup kelas. Orang yang menulis @全体成员 malam itu.', 'Assets/Character/Li Haoran/Li Haoran.png', 15008, 0, 102, 0, 0, 10, '', 0, ''),
(15008, 15008, 'EV1130_RLATE', '', '', '', 15009, 0, 0, 0, 0, 10, 'FLAG:residence_late', 15020, ''),

-- ==================== CABANG SINGKAT — residence_late ====================
(15009, 15009, 'EV1130_L01', '', 'Di pintu, Xiang Bai berdiri dengan tas di bahu. Dia tidak memanggil. Dia menunggu.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 15010, 0, 101, 0, 0, 10, '', 0, ''),
(15010, 15010, 'EV1130_L02', '', 'Laki-laki itu mengikuti arah pandanganku ke pintu, lalu kembali menatapku.', 'Assets/Character/Li Haoran/Li Haoran.png', 15011, 0, 102, 0, 0, 10, '', 0, ''),
(15011, 15011, 'EV1130_L03', 'Haoran', '你就是那个……
<size=80%><i>Nǐ jiù shì nàge… — "Kamu yang…"</i></size>', 'Assets/Character/Li Haoran/Li Haoran.png', 15012, 0, 102, 0, 0, 10, '', 0, ''),
(15012, 15012, 'EV1130_L04', 'Haoran', 'Oh. You''re the residence permit guy. Laoshi told me. Go, go, don''t make him wait.', 'Assets/Character/Li Haoran/Li Haoran.png', 15013, 0, 102, 0, 0, 10, '', 0, ''),
(15013, 15013, 'EV1130_L05', '', 'Dia merobek pinggiran kertas pembungkus gelas kopinya, menulis sesuatu dengan pulpen yang dia temukan di saku kedua yang dia periksa, lalu menyelipkannya ke tanganku.', 'Assets/Character/Li Haoran/Li Haoran.png', 15014, 0, 102, 0, 0, 10, '', 0, ''),
(15014, 15014, 'EV1130_L06', 'Haoran', 'WeChat. Add me later. I''m Haoran.', 'Assets/Character/Li Haoran/Li Haoran.png', 15015, 0, 102, 0, 0, 10, '', 0, ''),
(15015, 15015, 'EV1130_L07', '', 'Tulisannya: <code>lihaoran_0211</code>.', 'Assets/Character/Li Haoran/Li Haoran.png', 15016, 0, 102, 0, 0, 10, '', 0, ''),
(15016, 15016, 'EV1130_L08', '', 'Aku mengikuti Xiang Bai keluar. Waktu menoleh, Haoran sedang menepuk-nepuk saku celananya, mencari pulpen yang baru saja dia pegang.', '', 0, 0, 0, 0, 0, 10, '', 0, ''),

-- ==================== ADEGAN 2 — NAMA DI GRUP ====================
(15020, 15020, 'EV1130_A2_01', 'Haoran', '你是印尼来的交换生吧？
<size=80%><i>Nǐ shì Yìnní lái de jiāohuànshēng ba? — "Kamu exchange student dari Indonesia, kan?"</i></size>', 'Assets/Character/Li Haoran/Li Haoran.png', 15021, 0, 102, 0, 0, 10, '', 0, ''),
(15021, 15021, 'EV1130_R2', '', '', '', 15022, 0, 0, 0, 0, 10, 'LP >= @gate_d4_lp', 15025, ''),
(15022, 15022, 'EV1130_A2_ZH1', '', '印尼, 交换生. Dua kata itu ada di halaman pertama aplikasiku.', 'Assets/Character/Li Haoran/Li Haoran.png', 15023, 0, 102, 0, 0, 10, '', 0, ''),
(15023, 15023, 'EV1130_A2_ZH2', 'Devano', '对，我是 Devano。
<size=80%><i>Duì, wǒ shì Devano. — "Iya, aku Devano."</i></size>', 'Assets/Character/Li Haoran/Li Haoran.png', 15024, 0, 102, 0, 0, 10, '', 0, ''),
(15024, 15024, 'EV1130_A2_ZH3', 'Haoran', 'Nice! 你好你好。
<size=80%><i>(Dia mengulang 你好 dua kali dengan nada senang, seperti menyambut tamu yang datang lebih cepat dari dugaan.)</i></size>', 'Assets/Character/Li Haoran/Li Haoran.png', 15026, 0, 102, 0, 0, 10, '', 0, ''),
(15025, 15025, 'EV1130_A2_EN1', '', 'Aku menangkap 印尼. Hanya itu. Wajahku pasti cukup jelas, karena dia langsung mengganti bahasa.', 'Assets/Character/Li Haoran/Li Haoran.png', 15026, 0, 102, 0, 0, 10, '', 0, ''),
(15026, 15026, 'EV1130_A2_02', 'Haoran', 'Sorry, sorry. Devano, right? I''m Haoran. I''m the guy who keeps spamming the class group.', 'Assets/Character/Li Haoran/Li Haoran.png', 15027, 0, 102, 0, 0, 10, '', 0, ''),
(15027, 15027, 'EV1130_RMISS', '', '', '', 15028, 0, 0, 0, 0, 10, 'FLAG:missed_lab_report', 15031, ''),
(15028, 15028, 'EV1130_MISS1', 'Haoran', 'Wait. You''re the one who didn''t turn in the lab report Thursday.', 'Assets/Character/Li Haoran/Li Haoran.png', 15029, 0, 102, 0, 0, 10, '', 0, ''),
(15029, 15029, 'EV1130_MISS2', '', '(Dia tidak menunggu jawaban.)', 'Assets/Character/Li Haoran/Li Haoran.png', 15030, 0, 102, 0, 0, 10, '', 0, ''),
(15030, 15030, 'EV1130_MISS3', 'Haoran', 'That''s on me. I posted the deadline in, like, four separate messages and a PDF. Nobody can read that. Not even locals.', 'Assets/Character/Li Haoran/Li Haoran.png', 15031, 0, 102, 0, 0, 10, '', 0, ''),
(15031, 15031, 'EV1130_P1Q', 'Haoran', 'So. Did you catch the last thing Laoshi said? He talks fast when he''s packing up.', 'Assets/Character/Li Haoran/Li Haoran.png', 15032, 0, 102, 0, 0, 10, '', 0, ''),
(15032, 15032, 'EV1130_P1_CH', '', '', 'Assets/Character/Li Haoran/Li Haoran.png', 0, 1, 102, 0, 0, 10, '', 0, ''),

-- Balasan Pilihan 1 -> Gabung 15040
(15033, 15033, 'EV1130_P1A_1', 'Haoran', 'Okay, that''s actually the most important word.', 'Assets/Character/Li Haoran/Li Haoran.png', 15034, 0, 102, 0, 0, 10, '', 0, ''),
(15034, 15034, 'EV1130_P1A_2', '', '(Dia menarik buku catatanku, menulis 周三 dan sebuah angka di pojok halaman, lalu menggambar panah dari 周三 ke 学习通.)', 'Assets/Character/Li Haoran/Li Haoran.png', 15035, 0, 102, 0, 0, 10, '', 0, ''),
(15035, 15035, 'EV1130_P1A_3', 'Haoran', 'Homework. Due Wednesday. Same format as last time. That''s the whole sentence.', 'Assets/Character/Li Haoran/Li Haoran.png', 15040, 0, 102, 0, 0, 10, '', 0, ''),

(15036, 15036, 'EV1130_P1B_1', 'Haoran', 'Cool, cool.', 'Assets/Character/Li Haoran/Li Haoran.png', 15037, 0, 102, 0, 0, 10, '', 0, ''),
(15037, 15037, 'EV1130_P1B_2', 'Haoran', 'Wednesday, by the way. People always miss the ''Wednesday'' part.
<size=80%><i>(Dia mengangguk juga, menyesap kopinya, lalu berkata ke arah gelas, tidak ke arahku.)</i></size>', 'Assets/Character/Li Haoran/Li Haoran.png', 15040, 0, 102, 0, 0, 10, '', 0, ''),

(15038, 15038, 'EV1130_P1C_1', 'Haoran', '对对对！周三！', 'Assets/Character/Li Haoran/Li Haoran.png', 15039, 0, 102, 0, 0, 10, '', 0, ''),
(15039, 15039, 'EV1130_P1C_2', 'Haoran', 'Dude. Your tones are legit. Wednesday, Xuexitong, same format. You got it.
<size=80%><i>(Dia mengangkat gelas kopinya seperti bersulang, sedikit kopinya tumpah ke punggung tangannya tanpa dia perhatikan.)</i></size>', 'Assets/Character/Li Haoran/Li Haoran.png', 15040, 0, 102, 0, 0, 10, '', 0, ''),

-- ==================== ADEGAN 3 — SATU PERSEN ====================
(15040, 15040, 'EV1130_A3_01', 'Haoran', 'Here, I''ll show you where the homework thing is on the app—', 'Assets/Character/Li Haoran/Li Haoran.png', 15041, 0, 102, 0, 0, 10, '', 0, ''),
(15041, 15041, 'EV1130_A3_02', '', 'Dia mengangkat ponselnya. Layarnya menyala sebentar, menampilkan ikon baterai merah, lalu mati.', 'Assets/Character/Li Haoran/Li Haoran.png', 15042, 0, 102, 0, 0, 10, '', 0, ''),
(15042, 15042, 'EV1130_A3_03', '', 'Haoran menatap layar hitam itu cukup lama.', 'Assets/Character/Li Haoran/Li Haoran.png', 15043, 0, 102, 0, 0, 10, '', 0, ''),
(15043, 15043, 'EV1130_A3_04', 'Haoran', '...It was at one percent this morning. I thought, ''one percent is a number.''', 'Assets/Character/Li Haoran/Li Haoran.png', 15044, 0, 102, 0, 0, 10, '', 0, ''),
(15044, 15044, 'EV1130_A3_05', '', 'Dia memasukkan ponsel ke saku, lalu mengulurkan tangan ke arahku. Aku butuh sedetik untuk paham bahwa yang dia minta adalah ponselku. Dia membuka Xuexitong di ponselku, menekan tiga kali, dan berhenti di halaman tugas. Lalu dia mengembalikannya dengan layar menghadapku.', 'Assets/Character/Li Haoran/Li Haoran.png', 15045, 0, 102, 0, 0, 10, '', 0, ''),
(15045, 15045, 'EV1130_RCE', '', '', '', 15046, 0, 0, 0, 0, 10, 'CE >= @gate_d4_ce', 15047, ''),
(15046, 15046, 'EV1130_A3_CE', '', 'Di dekat pintu, dua mahasiswi belum pergi. Mereka tidak sedang berbicara satu sama lain. Mereka sedang melihat Haoran, lalu melihat kerahnya, lalu saling melihat.', 'Assets/Character/Li Haoran/Li Haoran.png', 15047, 0, 102, 0, 0, 10, '', 0, ''),
(15047, 15047, 'EV1130_A3_06', '', 'Kancing kemejanya masih meleset satu lubang.', 'Assets/Character/Li Haoran/Li Haoran.png', 15048, 0, 102, 0, 0, 10, '', 0, ''),
(15048, 15048, 'EV1130_P2_CH', '', '', 'Assets/Character/Li Haoran/Li Haoran.png', 0, 1, 102, 0, 0, 10, '', 0, ''),

-- Balasan Pilihan 2 -> Gabung 15060
(15049, 15049, 'EV1130_P2A_1', '', '(Dia menunduk. Diam sebentar. Lalu tertawa tanpa suara, bahunya yang bergerak.)', 'Assets/Character/Li Haoran/Li Haoran.png', 15050, 0, 102, 0, 0, 10, '', 0, ''),
(15050, 15050, 'EV1130_P2A_2', 'Haoran', 'Since eight a.m.? And nobody said anything?', 'Assets/Character/Li Haoran/Li Haoran.png', 15051, 0, 102, 0, 0, 10, '', 0, ''),
(15051, 15051, 'EV1130_P2A_3', '', '(Dia membetulkannya sambil membelakangi pintu, satu kancing demi satu kancing, dari bawah ke atas.)', 'Assets/Character/Li Haoran/Li Haoran.png', 15052, 0, 102, 0, 0, 10, '', 0, ''),
(15052, 15052, 'EV1130_P2A_4', 'Haoran', 'Thanks, man. For real.', 'Assets/Character/Li Haoran/Li Haoran.png', 15060, 0, 102, 0, 0, 10, '', 0, ''),

(15053, 15053, 'EV1130_P2B_1', '', '(Salah satu mahasiswi di pintu tertawa. Haoran ikut tertawa, sedikit terlalu cepat.)', 'Assets/Character/Li Haoran/Li Haoran.png', 15054, 0, 102, 0, 0, 10, '', 0, ''),
(15054, 15054, 'EV1130_P2B_2', 'Haoran', 'Haha. Yeah. Fashion.', 'Assets/Character/Li Haoran/Li Haoran.png', 15055, 0, 102, 0, 0, 10, '', 0, ''),
(15055, 15055, 'EV1130_P2B_3', '', '(Dia membetulkan kancingnya dengan cepat sambil tetap tersenyum. Telinganya merah. Dia tidak melihat ke arah pintu lagi.)', 'Assets/Character/Li Haoran/Li Haoran.png', 15060, 0, 102, 0, 0, 10, '', 0, ''),

(15057, 15057, 'EV1130_P2C_1', '', '(Aku tidak mengatakan apa-apa. Bukan urusanku, dan kami baru kenal tiga menit.)', 'Assets/Character/Li Haoran/Li Haoran.png', 15060, 0, 102, 0, 0, 10, '', 0, ''),

-- ==================== ADEGAN 4 — GELAS KOPI ====================
(15060, 15060, 'EV1130_A4_01', 'Haoran', 'Okay, add me on WeChat. If the group''s too much, just ping me. I''ll translate. I like translating, honestly. It''s like debugging but for people.', 'Assets/Character/Li Haoran/Li Haoran.png', 15061, 0, 102, 0, 0, 10, '', 0, ''),
(15061, 15061, 'EV1130_RWC', '', '', '', 15062, 0, 0, 0, 0, 10, '!FLAG:d8_wechat_haoran', 15065, ''),
(15062, 15062, 'EV1130_A4_02', '', 'Ponselnya mati. Dia melihat sekeliling, lalu merobek pinggiran kertas pembungkus gelas kopinya dan menulis ID WeChat-nya dengan pulpen yang dia temukan di saku kedua yang dia periksa.', 'Assets/Character/Li Haoran/Li Haoran.png', 15063, 0, 102, 0, 0, 10, '', 0, ''),
(15063, 15063, 'EV1130_A4_03', '', 'Tulisannya: <code>lihaoran_0211</code>.', 'Assets/Character/Li Haoran/Li Haoran.png', 15064, 0, 102, 0, 0, 10, '', 0, ''),
(15064, 15064, 'EV1130_A4_04', '', 'Aku menambahkannya saat itu juga. Permintaan pertemanan menunggu di ponsel yang sedang mati.', 'Assets/Character/Li Haoran/Li Haoran.png', 15065, 0, 102, 0, 0, 10, '', 0, ''),
(15065, 15065, 'EV1130_A4_05', 'Haoran', 'And if you ever want to go through the lab stuff together, I''m usually in the lab after five. I''m serious. I''d rather explain stuff than debug alone.', 'Assets/Character/Li Haoran/Li Haoran.png', 15066, 0, 102, 0, 0, 10, '', 0, ''),
(15066, 15066, 'EV1130_P3_CH', '', '', 'Assets/Character/Li Haoran/Li Haoran.png', 0, 1, 102, 0, 0, 10, '', 0, ''),

-- Balasan Pilihan 3 -> Gabung 15073
(15067, 15067, 'EV1130_P3A_1', 'Haoran', 'No worries.
<size=80%><i>(Dia mengatakannya sambil sudah setengah berbalik, seperti urusan ini selesai dan tidak perlu dibicarakan lagi.)</i></size>', 'Assets/Character/Li Haoran/Li Haoran.png', 15073, 0, 102, 0, 0, 10, '', 0, ''),

(15069, 15069, 'EV1130_P3B_1', 'Haoran', 'You''re not taking it. I''m offering it.', 'Assets/Character/Li Haoran/Li Haoran.png', 15070, 0, 102, 0, 0, 10, '', 0, ''),
(15070, 15070, 'EV1130_P3B_2', 'Haoran', 'Offer stands. Whenever.
<size=80%><i>(Dia mengangkat bahu.)</i></size>', 'Assets/Character/Li Haoran/Li Haoran.png', 15073, 0, 102, 0, 0, 10, '', 0, ''),

(15072, 15072, 'EV1130_P3C_1', 'Haoran', 'Deal. Iced Americano. Large. I''m very cheap to bribe.', 'Assets/Character/Li Haoran/Li Haoran.png', 15073, 0, 102, 0, 0, 10, '', 0, ''),

-- Penutup Adegan 4
(15073, 15073, 'EV1130_END_1', '', 'Haoran berjalan ke pintu, berhenti, berbalik, kembali ke mejanya, dan mengambil gelas kopi yang dia tinggalkan di sana. Sambil lewat, dia mengangkat gelas itu sedikit ke arahku.', 'Assets/Character/Li Haoran/Li Haoran.png', 15074, 0, 102, 0, 0, 10, '', 0, ''),
(15074, 15074, 'EV1130_END_2', '', 'Kertas pembungkusnya sudah sobek di satu sisi, tempat ID WeChat-nya tadi ditulis.', '', 0, 0, 0, 0, 0, 10, '', 0, '');

INSERT INTO tbl_dialogue_options (
    option_id, dialogue_id, node_id, option_text, next_dialogue_id, next_node_id,
    target_npc_id, stat_gain_guanxi_npc_id, delta_guanxi, effect_guanxi, stat_gain_guanxi_amount,
    delta_etiq, effect_etiquette, stat_gain_etiquette,
    delta_lang, effect_language, stat_gain_language,
    delta_mh, effect_mental,
    set_flag_key, set_flag_name, set_flag_value, set_flag_val, condition_expr, action_code
) VALUES
-- Pilihan 1: Kalimat Terakhir (node 15032)
(15001, 15032, 15032, '[Jujur] "Honestly? I got 学习通. That''s it."', 15033, 15033, 102, 102, 3, 3, 3, 0, 0, 0, 0, 0, 0, 0, 0, 'd8_hr_jujur', 'd8_hr_jujur', 1, 1, '', ''),
(15002, 15032, 15032, '[Mengangguk] "Yeah, I got it."', 15036, 15036, 102, 102, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 'd8_hr_angguk', 'd8_hr_angguk', 1, 1, '', ''),
(15003, 15032, 15032, '[Mencoba dalam Mandarin] "老师说……周三？" (Lǎoshī shuō… zhōusān?)', 15038, 15038, 102, 102, 4, 4, 4, 0, 0, 0, 0, 0, 0, 0, 0, 'd8_hr_mandarin', 'd8_hr_mandarin', 1, 1, 'LP >= @gate_d4_lp', ''),

-- Pilihan 2: Kancing (node 15048)
(15011, 15048, 15048, '[Bilang pelan, hanya ke dia] "Hey. Your shirt. It''s off by one button."', 15049, 15049, 102, 102, 3, 3, 3, 1, 1, 1, 0, 0, 0, 0, 0, 'd8_hr_kancing_pelan', 'd8_hr_kancing_pelan', 1, 1, '', ''),
(15012, 15048, 15048, '[Bercanda keras] "Nice look. Is that a Qingdao thing or an American thing?"', 15053, 15053, 102, 102, -2, -2, -2, 0, 0, 0, 0, 0, 0, 0, 0, 'd8_hr_kancing_keras', 'd8_hr_kancing_keras', 1, 1, '', ''),
(15013, 15048, 15048, '[Diam saja]', 15057, 15057, 102, 102, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 'd8_hr_kancing_diam', 'd8_hr_kancing_diam', 1, 1, '', ''),

-- Pilihan 3: Tawaran (node 15066)
(15021, 15066, 15066, '[Terima] "That''d help a lot. 谢谢."', 15067, 15067, 102, 102, 2, 2, 2, 0, 0, 0, 0, 0, 0, 0, 0, 'd8_hr_tawaran_terima', 'd8_hr_tawaran_terima', 1, 1, '', ''),
(15022, 15066, 15066, '[Menolak sopan] "No, it''s fine. I don''t want to take your time."', 15069, 15069, 102, 102, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 'd8_hr_tawaran_tolak', 'd8_hr_tawaran_tolak', 1, 1, '', ''),
(15023, 15066, 15066, '[Balas dengan tawaran] "Only if I get to buy the coffee next time."', 15072, 15072, 102, 102, 2, 2, 2, 0, 0, 0, 0, 0, 0, 0, 0, 'd8_hr_tawaran_kopi', 'd8_hr_tawaran_kopi', 1, 1, '', 'CREATE_PROMISE:102');

-- ==================== REGISTRASI EVENT 1130 DI tbl_events ====================
-- Catatan: npc_id = NULL pada tbl_events karena 102 masih affection_state = -1 sebelum event ini;
--          on_start_action langsung mengenalkan 102 (GX 10, affection 0) + npc_known_102 = 1.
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
(1130, 'Debut Li Haoran', NULL, 8, 12, 'Any', 'Workday',
 0, 0, 0, 100, 0, 100, 0, 0,
 0, 0, 0, NULL,
 NULL, 1, 85, 15000, 0, 0,
 'EV1130_DEBUT_HAORAN', 8, 12, 'Morning', 1,
 0, 0, NULL, 1,
 15000, 0, 0,
 'AFTER_ACTIVITY', 'AK-01', 'ONCE', 0, NULL,
 NULL, '', 0, '',
 'INIT_NPC:102:10; SET_FLAG:npc_known_102=1',
 'SET_FLAG:d8_wechat_haoran=1; IF:FLAG:residence_late => SET_FLAG:d8_hr_singkat=1',
 1);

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
(1130, 'EV1130_DEBUT_HAORAN', 'Debut Li Haoran', 85, 8, 12, 'Any', 1,
 0, 0, 0, 0, 100, 0, 100, 0, 0, 0, 0, -1, NULL, 'npc_known_102',
 15000, 0, 0, 0, 0,
 'AFTER_ACTIVITY', 'AK-01', 'ONCE', 0, NULL,
 NULL, '', 0, '',
 'INIT_NPC:102:10; SET_FLAG:npc_known_102=1',
 'SET_FLAG:d8_wechat_haoran=1; IF:FLAG:residence_late => SET_FLAG:d8_hr_singkat=1',
 1);
