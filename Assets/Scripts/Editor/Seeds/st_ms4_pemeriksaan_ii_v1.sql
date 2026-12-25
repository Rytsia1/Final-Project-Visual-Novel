-- ============================================================================
-- Seed Event MAIN STORY — ST-MS4: PEMERIKSAAN II (Event 1503, H45-H47 Pagi)
-- Naskah dari Assets/AgentDocs/events/st_ms4_pemeriksaan_ii.md (Canghai / Lanwan / Tongxin / Zhixuetong)
-- Rentang ID: node 17100-17199, option 17101-17133, event_id 1503
-- Idempoten: aman dijalankan berulang kali.
-- ============================================================================

DELETE FROM tbl_dialogue_options WHERE option_id BETWEEN 17100 AND 17199 OR node_id BETWEEN 17100 AND 17199;
DELETE FROM tbl_dialogue_nodes WHERE node_id BETWEEN 17100 AND 17199;

INSERT INTO tbl_dialogue_nodes (
    node_id, dialogue_id, dialogue_code, speaker_name, dialogue_text, character_sprite_path,
    next_dialogue_id, has_options, npc_id, req_language, req_etiquette, priority,
    condition_expr, alt_next_node_id, bg_texture
) VALUES
-- ============================================================================
-- ADEGAN 1 — DAFTAR TUNGGU (17100-17136)
-- ============================================================================
(17100, 17100, 'STMS4_1_01', '', 'Ruang kuliah teori, Rabu, 07.55. Cerah. Dingin yang bersih, sisa badai semalam. Papan tulis hanya berisi satu baris: 练习题，四十分钟。 *(Liànxí tí, sìshí fēnzhōng. — "Soal latihan, empat puluh menit.")* Xiang Bai tidak mengajar pagi itu. Soalnya sudah ada di Zhixuetong, dan dia berdiri di samping pintu dengan secarik daftar nama dan sebatang pena. Setiap kali pintu menutup di belakang seseorang, dia mengetuk satu nama berikutnya dengan ujung pena.', '', 17101, 0, 0, 0, 0, 10, '', 0, 'Textures/Backgrounds/bg_campus_classroom'),
(17101, 17101, 'STMS4_R_ST1', '', '', '', 17102, 0, 0, 0, 0, 10, 'BURNOUT || STATUS:Sick || STATUS:Homesick || STATUS:BrainFog || STATUS:Withdrawn', 17103, ''),
(17102, 17102, 'STMS4_ST1', '', 'Aku datang dengan tubuh yang terasa setengah jam lebih lambat dari dirinya sendiri. Laptopku sudah terbuka. Itu satu-satunya yang kupegang dengan yakin.', '', 17103, 0, 0, 0, 0, 10, '', 0, ''),
(17103, 17103, 'STMS4_1_02', 'Wang Siyuan', 'Wang Siyuan masuk kembali dari lorong dan duduk. Ketika melewati bangkuku, dia bicara nyaris tanpa menggerakkan bibir: "他一直在问日期。" *(Tā yìzhí zài wèn rìqī. — "Dia terus menanyakan tanggal.")* Pena Xiang Bai mengetuk namaku. Lorong lantai tiga lebih sepi dari biasanya; spanduk merah Open House siang nanti dipasang miring di tangga. Di pintu ujung lorong tertempel kertas biru: 进度检查（二）· 周三至周五 · 每人十五分钟 · 请带电脑 · 手机静音 *(Pemeriksaan Kemajuan II · Rabu sampai Jumat · 15 menit · Bawa laptop · Ponsel senyap).*', '', 17135, 0, 0, 0, 0, 10, '', 0, 'Textures/Backgrounds/bg_professor_office'),
(17135, 17135, 'STMS4_R_LH2', '', '', '', 17104, 0, 0, 0, 0, 10, 'FLAG:ms4_ada_lh2', 17107, ''),
(17104, 17104, 'STMS4_CH1', 'Li Haoran (Tongxin)', 'Ponselku bergetar sekali di saku, tepat sebelum aku mengetuk. "Dude. Second check today, right? My lab-night notes are still on my laptop. Want a copy before exam week? No pressure. Door''s open either way."', 'Assets/Character/Li Haoran/Li Haoran.png', 0, 1, 102, 0, 0, 10, '', 0, ''),
(17105, 17105, 'STMS4_1A', 'Li Haoran (Tongxin)', '"Yes please. Thank you, Haoran." — "On its way. Go. Don''t be late for the man."', 'Assets/Character/Li Haoran/Li Haoran.png', 17107, 0, 102, 0, 0, 10, '', 0, ''),
(17106, 17106, 'STMS4_1B', 'Li Haoran (Tongxin)', '"Not yet, but thank you. I''ll tell you if I need them." — "Cool. Door''s open."', 'Assets/Character/Li Haoran/Li Haoran.png', 17107, 0, 102, 0, 0, 10, '', 0, ''),
(17107, 17107, 'STMS4_R_LP', '', '', '', 17108, 0, 0, 0, 0, 10, 'LP >= @lp_tier1', 17109, ''),
(17108, 17108, 'STMS4_LP_HI', '', 'Aku membaca kertas itu sampai selesai, lalu menyalakan mode senyap.', '', 17110, 0, 0, 0, 0, 10, '', 0, ''),
(17109, 17109, 'STMS4_LP_LO', '', 'Aku hanya mengenali 静音, dan itu cukup. Aku menyalakan mode senyap.', '', 17110, 0, 0, 0, 0, 10, '', 0, ''),
(17110, 17110, 'STMS4_R_CE', 'Xiang Bai', 'Aku mengetuk satu kali. "进。" *(Jìn. — "Masuk.")*', 'Assets/Character/Xiang Bai/Xiang Bai.png', 17111, 0, 101, 0, 0, 10, 'CE >= @gate_d4_ce_high', 17136, ''),
(17111, 17111, 'STMS4_CE_HI', '', 'Aku menutup pintu dengan dua tangan, pelan, sampai gagangnya kembali ke tempatnya tanpa bunyi. Ada penahan karet kecil yang terpasang di engselnya. Aku baru memperhatikan itu sekarang.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 17115, 0, 101, 0, 0, 10, '', 0, ''),
(17136, 17136, 'STMS4_CE_LO', '', 'Pintunya menutup dengan klik yang lebih keras dari niatku. Bahu Xiang Bai naik setengah senti, lalu turun lagi. Dia tidak menoleh. Aku mengerti, dengan agak terlambat, untuk apa penahan karet di engsel itu.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 17115, 0, 101, 0, 0, 10, '', 0, ''),
(17115, 17115, 'STMS4_R_ST2', '', 'Tirai di ruangannya setengah tertutup, padahal pagi ini cerah. Cangkir porselen putih di sudut meja, tehnya sudah dingin, belum disentuh. Dia melepas kacamatanya, melapnya, memasangnya kembali, dan baru kemudian menatapku.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 17116, 0, 101, 0, 0, 10, 'BURNOUT || STATUS:Sick || STATUS:Homesick || STATUS:BrainFog || STATUS:Withdrawn', 17117, ''),
(17116, 17116, 'STMS4_ST2', '', 'Dia melihatku sekilas, lebih lama dari yang biasa dia lakukan, lalu kembali ke layar. Dia tidak mengatakan apa-apa tentang itu.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 17117, 0, 101, 0, 0, 10, '', 0, ''),
(17117, 17117, 'STMS4_1_03', 'Xiang Bai', '"坐。" *(Zuò. — "Duduk.")* Aku menyapanya dengan 您 sebelum duduk. Dia mengangguk sekali. "第二次检查。" *(Dì-èr cì jiǎnchá. — "Pemeriksaan kedua.")*', 'Assets/Character/Xiang Bai/Xiang Bai.png', 17118, 0, 101, 0, 0, 10, '', 0, ''),
(17118, 17118, 'STMS4_R_SAM', '', '', '', 17112, 0, 0, 0, 0, 10, 'FLAG:ms3_samarkan', 17119, ''),
(17112, 17112, 'STMS4_CH2', '', 'Dia tidak menanyakan apa pun. Dia membuka Zhixuetong, lalu tampilan graf, dan mengklik titik pertama, kedua, lalu ketiga. Titik ketiga terbuka ke sebuah laporan tahunan, empat puluh halaman. Dia membiarkan halaman itu di layar dan menunggu. Aku mengenal titik itu. Aku yang menautkannya.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 0, 1, 101, 0, 0, 10, '', 0, ''),
(17113, 17113, 'STMS4_2A', 'Xiang Bai', '"Laoshi, tautan itu bukan sumbernya. Saya mau menandainya abu-abu sekarang, dan yang lain yang saya buat dengan cara yang sama." Dia menggeser tetikus ke arahku dan menonton tanpa bicara sampai titik terakhir kutandai. "现在说，比被我找到好。" *(Xiànzài shuō, bǐ bèi wǒ zhǎodào hǎo. — "Mengatakannya sekarang lebih baik daripada ketahuan olehku.")*', 'Assets/Character/Xiang Bai/Xiang Bai.png', 17119, 0, 101, 0, 0, 10, '', 0, ''),
(17114, 17114, 'STMS4_2B', 'Xiang Bai', 'Aku menatap layar. Dia menatapku tiga detik, lalu membuka titik berikutnya: laporan tahunan yang sama. Pada titik keenam dia berhenti karena sudah tahu polanya. "全部，重新核对。" *(Quánbù, chóngxīn héduì. — "Semuanya, periksa ulang.")* Dia mengatakannya kepada layar, bukan kepadaku.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 17119, 0, 101, 0, 0, 10, '', 0, ''),
(17119, 17119, 'STMS4_R_TND', '', '', '', 17120, 0, 0, 0, 0, 10, 'FLAG:ms3_tandai_abu', 17121, ''),
(17120, 17120, 'STMS4_TND', '', 'Dia membuka daftar titik abu-abu yang sudah tersimpan di Zhixuetong, dan membacanya dari baris pertama, tanpa melewatkan satu baris pun.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 17122, 0, 101, 0, 0, 10, '', 0, ''),
(17121, 17121, 'STMS4_SMR', '', 'Dia membuka tampilan graf dan menggulirnya pelan, dari kiri ke kanan.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 17122, 0, 101, 0, 0, 10, '', 0, ''),
(17122, 17122, 'STMS4_R_PUL', '', '', '', 17123, 0, 0, 0, 0, 10, 'FLAG:ms3_hasil_pulih', 17124, ''),
(17123, 17123, 'STMS4_G_PUL', 'Xiang Bai', 'Hampir semuanya gelap; di sudut kanan bawah ada sekelompok kecil abu-abu. "上周一我说，周一前补齐灰点。今天周三。" *(Shàng zhōuyī wǒ shuō, zhōuyī qián bǔqí huī diǎn. Jīntiān zhōusān. — "Senin lalu saya bilang: lengkapi titik abu-abu sebelum Senin. Hari ini Rabu.")* Dia memang menghitungnya.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 17125, 0, 101, 0, 0, 10, '', 0, ''),
(17124, 17124, 'STMS4_R_SEB', '', '', '', 17126, 0, 0, 0, 0, 10, 'FLAG:ms3_hasil_sebagian', 17127, ''),
(17126, 17126, 'STMS4_G_SEB', 'Xiang Bai', 'Lebih dari separuhnya gelap; abu-abu menumpuk di dua tempat. "第二稿，我说，下次检查前补齐。今天就是下次检查。" *(Dì-èr gǎo, wǒ shuō, xià cì jiǎnchá qián bǔqí. Jīntiān jiù shì xià cì jiǎnchá. — "Draf kedua, saya bilang, lengkapi sebelum pemeriksaan berikutnya. Hari ini pemeriksaan berikutnya itu.")*', 'Assets/Character/Xiang Bai/Xiang Bai.png', 17125, 0, 101, 0, 0, 10, '', 0, ''),
(17127, 17127, 'STMS4_G_GOY', 'Xiang Bai', 'Sekitar separuhnya gelap; abu-abu merata, dan di satu sudut ada titik tanpa warna sama sekali. "第二稿，我说，下次检查前重新提交。今天就是下次检查。" *(Dì-èr gǎo, wǒ shuō, xià cì jiǎnchá qián chóngxīn tíjiāo. Jīntiān jiù shì xià cì jiǎnchá. — "Draf kedua, saya bilang, kumpulkan ulang sebelum pemeriksaan berikutnya. Hari ini pemeriksaan berikutnya itu.")*', 'Assets/Character/Xiang Bai/Xiang Bai.png', 17125, 0, 101, 0, 0, 10, '', 0, ''),
(17125, 17125, 'STMS4_CH3', 'Xiang Bai', 'Dia meletakkan pena sejajar dengan tepi buku catatannya. "进度，你自己说。" *(Jìndù, nǐ zìjǐ shuō. — "Kemajuan. Katakan sendiri.")*', 'Assets/Character/Xiang Bai/Xiang Bai.png', 0, 1, 101, 0, 0, 10, '', 0, ''),
(17128, 17128, 'STMS4_3A_R', 'Xiang Bai', 'Aku mengatakannya dengan nada tenang: "Sesuai jadwal, Laoshi." — "依据？" *(Yījù? — "Dasarnya?")* Dia memutar layarnya setengah ke arahku.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 17129, 0, 101, 0, 0, 10, 'FLAG:ms3_hasil_pulih', 17130, ''),
(17129, 17129, 'STMS4_3A_OK', 'Xiang Bai', 'Gelap hampir di semua tempat. Dia melihat layar, lalu aku, lalu layar. "嗯。" *(Ǹg. — "Hm.")* Satu suku kata. Dari cara penanya bergerak di buku catatan, aku tahu itu bukan tanda tanya.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 17140, 0, 101, 0, 0, 10, '', 0, ''),
(17130, 17130, 'STMS4_3A_OV', '', 'Abu-abu menumpuk di layar. Dia tidak berkata aku salah. Dia hanya membiarkan layar itu menjawab, dan menunggu cukup lama sampai aku mendengar detik jam di dinding.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 17140, 0, 101, 0, 0, 10, '', 0, ''),
(17131, 17131, 'STMS4_3B_R', '', '', '', 17132, 0, 0, 0, 0, 10, 'FLAG:ms3_hasil_pulih', 17133, ''),
(17132, 17132, 'STMS4_3B_OK', 'Xiang Bai', '"没有那么差。" *(Méiyǒu nàme chà. — "Tidak seburuk itu.")* Dia memiringkan layar ke arahku. "谦虚可以。不准确，不行。" *(Qiānxū kěyǐ. Bù zhǔnquè, bù xíng. — "Rendah hati boleh. Tidak akurat, tidak boleh.")*', 'Assets/Character/Xiang Bai/Xiang Bai.png', 17140, 0, 101, 0, 0, 10, '', 0, ''),
(17133, 17133, 'STMS4_3B_NO', 'Xiang Bai', '"好。说清楚了。" *(Hǎo. Shuō qīngchu le. — "Baik. Sudah dikatakan dengan jelas.")* Dia menulis satu baris di buku catatannya.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 17140, 0, 101, 0, 0, 10, '', 0, ''),
(17134, 17134, 'STMS4_3C', 'Xiang Bai', 'Aku membuka catatan kerjaku di laptop dan menggesernya ke tengah meja. "好。" *(Hǎo. — "Baik.")* Dia membacanya tanpa menyela.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 17140, 0, 101, 0, 0, 10, '', 0, ''),

-- ============================================================================
-- ADEGAN 2 — SATU PERTANYAAN (17140-17152)
-- ============================================================================
(17140, 17140, 'STMS4_2_01', 'Xiang Bai', 'Rabu, 08.07. "问一个问题。" *(Wèn yí ge wèntí. — "Satu pertanyaan.")* Dia mengetik sendiri ke kolom tanya sistemku: 合同到期前三十天，哪类客户最容易流失？为什么？ *(Dalam 30 hari sebelum kontrak berakhir, jenis pelanggan mana yang paling mudah berhenti? Kenapa?)* Jawaban muncul: garis bawah gelap berarti bersumber; garis bawah abu-abu putus-putus berarti belum ada sumber.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 17141, 0, 101, 0, 0, 10, '', 0, ''),
(17141, 17141, 'STMS4_2_RP', '', '', '', 17142, 0, 0, 0, 0, 10, 'FLAG:ms3_hasil_pulih', 17143, ''),
(17142, 17142, 'STMS4_2_PUL', 'Xiang Bai', 'Tiga kalimat bergaris bawah gelap ([1][2][3]), kalimat keempat abu-abu putus-putus ([4]: belum ada sumber). Dia mengklik [1], [2], [3] — terbuka ke folder bukti/ — lalu berhenti di [4]. "这一句。你为什么留着？" Aku menjawab kalimat itu belum bersumber sehingga kutandai abu-abu. "灰色，是系统在说它不知道。多数人，不会说。" *(Huīsè, shì xìtǒng zài shuō tā bù zhīdào. Duōshù rén, bú huì shuō. — "Abu-abu adalah sistem yang mengatakan bahwa ia tidak tahu. Kebanyakan orang tidak mau mengatakannya.")*', 'Assets/Character/Xiang Bai/Xiang Bai.png', 17146, 0, 101, 0, 0, 10, '', 0, ''),
(17143, 17143, 'STMS4_2_RS', '', '', '', 17144, 0, 0, 0, 0, 10, 'FLAG:ms3_hasil_sebagian', 17145, ''),
(17144, 17144, 'STMS4_2_SEB', 'Xiang Bai', 'Kalimat [1] dan [3] bergaris bawah gelap; kalimat [2] dan [4] abu-abu putus-putus. Dia mengklik [1] dan [3], lalu membiarkan kursor berhenti di dua kalimat abu-abu. "两句，灰色。几时补？" *(Dua kalimat, abu-abu. Kapan dilengkapi?)* Aku sadar belum punya tanggal. "等一下，说日期。" *(Děng yíxià, shuō rìqī. — "Sebentar lagi, sebut tanggalnya.")*', 'Assets/Character/Xiang Bai/Xiang Bai.png', 17146, 0, 101, 0, 0, 10, '', 0, ''),
(17145, 17145, 'STMS4_2_GOY', 'Xiang Bai', 'Hanya [1] yang gelap; [2] dan [3] abu-abu; kalimat keempat tanpa angka dan tanpa garis bawah sama sekali. "这一句，没有标记。连灰色都没有。没有标记，我分不出它是真的，还是编的。" *(Tanpa penanda, saya tidak bisa membedakan apakah ini benar atau karangan.)* — "那就先修这个。灰色，至少说了实话。" *(Perbaiki ini dulu. Abu-abu, paling tidak, mengatakan yang sebenarnya.)*', 'Assets/Character/Xiang Bai/Xiang Bai.png', 17146, 0, 101, 0, 0, 10, '', 0, ''),
(17146, 17146, 'STMS4_2_RYM', 'Xiang Bai', 'Dia menutup halaman-halaman itu satu per satu. "上次数据坏了。备份，现在有几处？" *(Shàng cì shùjù huài le. Bèifèn, xiànzài yǒu jǐ chù? — "Terakhir kali datanya rusak. Cadangannya sekarang ada di berapa tempat?")*', 'Assets/Character/Xiang Bai/Xiang Bai.png', 17148, 0, 101, 0, 0, 10, 'FLAG:ms3_bantu_ym', 17147, ''),
(17147, 17147, 'STMS4_CAD1', 'Xiang Bai', '"Satu, Laoshi. Di Zhixuetong." — "一处，不算备份。" *(Yí chù, bú suàn bèifèn. — "Satu tempat tidak terhitung cadangan.")* Dia menulis sesuatu tanpa menjelaskan.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 17149, 0, 101, 0, 0, 10, '', 0, ''),
(17148, 17148, 'STMS4_CAD2', 'Xiang Bai', '"Dua, Laoshi. Satu di Zhixuetong. Satu lagi di tempat yang tidak ada hubungannya dengan laptop saya." — "两处。好。" *(Liǎng chù. Hǎo. — "Dua tempat. Baik.")* Kalimat itu sudah pernah kudengar lebih dulu, di lantai empat sebuah gedung seni.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 17149, 0, 101, 0, 0, 10, '', 0, ''),
(17149, 17149, 'STMS4_2_RLH', '', '', '', 17150, 0, 0, 0, 0, 10, 'FLAG:ms3_bantu_lh', 17160, ''),
(17150, 17150, 'STMS4_LH_R', 'Xiang Bai', '"Dan catatan perubahan, Laoshi. Setiap perubahan tercatat di samping grafnya." Dia berhenti menulis. "变更记录，谁教你的？" *(Biàngēng jìlù, shéi jiāo nǐ de? — "Catatan perubahan, siapa yang mengajarimu?")*', 'Assets/Character/Xiang Bai/Xiang Bai.png', 17152, 0, 101, 0, 0, 10, 'FLAG:ms3_nama_samar', 17151, ''),
(17151, 17151, 'STMS4_LH_OK', 'Xiang Bai', '"Li Haoran, Laoshi. Namanya sudah ada di halaman Bantuan." — "我看到了。" *(Wǒ kàndào le. — "Saya sudah lihat.")*', 'Assets/Character/Xiang Bai/Xiang Bai.png', 17160, 0, 101, 0, 0, 10, '', 0, ''),
(17152, 17152, 'STMS4_LH_FIX', 'Xiang Bai', '"Seorang teman, Laoshi." Dia mengangkat kepala. "名字？" *(Namanya?)* — "Li Haoran." — "写上。" *(Tuliskan.)* Dia memutar laptopnya; aku menuliskan nama itu di halaman Bantuan. Tanganku lebih tenang dari waktu itu.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 17160, 0, 101, 0, 0, 10, '', 0, ''),

-- ============================================================================
-- ADEGAN 3 — TANGGAL & RENCANA (17160-17198 + 17153-17159)
-- ============================================================================
(17160, 17160, 'STMS4_3_01', 'Xiang Bai', 'Rabu, 08.19. Dia membuka kalender di Zhixuetong; kolom Jumat pekan depan berwarna merah muda pucat: 期末考试开始 *(Ujian akhir dimulai)*. "你的考试，下周五开始。" *(Ujianmu mulai Jumat pekan depan.)*', 'Assets/Character/Xiang Bai/Xiang Bai.png', 17137, 0, 101, 0, 0, 10, '', 0, ''),
(17137, 17137, 'STMS4_R_SURAT', '', '', '', 17161, 0, 0, 0, 0, 10, 'FLAG:uts_gagal', 17163, ''),
(17161, 17161, 'STMS4_SURAT1', 'Xiang Bai', '"那封信，还没发。" *(Nà fēng xìn, hái méi fā. — "Surat itu belum dikirim.")*', 'Assets/Character/Xiang Bai/Xiang Bai.png', 17162, 0, 101, 0, 0, 10, '', 0, ''),
(17162, 17162, 'STMS4_SURAT2', '', 'Berarti baris keduanya masih kosong.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 17163, 0, 101, 0, 0, 10, '', 0, ''),
(17163, 17163, 'STMS4_3_02', 'Xiang Bai', '"下周四晚上之前，系统要能回答我刚才那个问题。每一句，有来源。" *(Sebelum Kamis malam pekan depan, sistem harus bisa menjawab pertanyaan tadi. Setiap kalimat bersumber.)* "两种做法。完整版：那个问题，加上演示，加上你想展示的其他问题。核心版：只做那一个问题。只要它是对的。"', 'Assets/Character/Xiang Bai/Xiang Bai.png', 17164, 0, 101, 0, 0, 10, '', 0, ''),
(17164, 17164, 'STMS4_R_XB1', '', '', '', 17165, 0, 0, 0, 0, 10, 'FLAG:ms4_ada_xb1', 17168, ''),
(17165, 17165, 'STMS4_CH4', 'Xiang Bai', 'Dia meletakkan pena sejajar dengan buku catatannya. "你以前来找过我。所以这件事，我只说一次。我可以告诉你，哪些部分可以不做。要不要？" *(Kamu pernah datang menemui saya. Karena itu hal ini saya hanya katakan satu kali. Saya bisa memberitahumu bagian mana yang boleh tidak dikerjakan. Mau?)*', 'Assets/Character/Xiang Bai/Xiang Bai.png', 0, 1, 101, 0, 0, 10, '', 0, ''),
(17166, 17166, 'STMS4_4A', 'Xiang Bai', '"Mohon petunjuknya, Laoshi." — "仪表盘，不要做。图谱只留一条路：从那个问题出发的那一条。别的，我不管。那一条，要对。" *(Dasbornya jangan dikerjakan. Dari grafnya, sisakan satu jalur saja. Satu jalur itu harus benar.)* Dia tidak mengulang apa pun.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 17168, 0, 101, 0, 0, 10, '', 0, ''),
(17167, 17167, 'STMS4_4B', 'Xiang Bai', '"Terima kasih, Laoshi. Saya coba sendiri dulu." — "好。" *(Hǎo. — "Baik.")* Dia mengangguk sekali dan kembali ke layarnya. Dia tidak bertanya lagi.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 17168, 0, 101, 0, 0, 10, '', 0, ''),
(17168, 17168, 'STMS4_LED0', 'Xiang Bai', 'Dia menarik secarik kertas tempel kuning dari laci. "我算给你看。一段，是一个下午，或一个晚上，或周末的一个早上。周末的早上，也算。" *(Satu blok adalah satu sore, atau satu malam, atau satu pagi akhir pekan. Pagi akhir pekan juga dihitung.)* Dia menulis dua baris dasar: 完整版 · 三 dan 核心版 · 一.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 17169, 0, 101, 0, 0, 10, '', 0, ''),
(17169, 17169, 'STMS4_R_L1', '', '', '', 17170, 0, 0, 0, 0, 10, 'FLAG:ms4_tautan_diam', 17171, ''),
(17170, 17170, 'STMS4_L1', 'Xiang Bai', '"链接的事，还没有说清楚。加一段。" *(Liànjiē de shì, hái méiyǒu shuō qīngchu. Jiā yí duàn. — "Soal tautan belum dijelaskan. Tambah satu blok.")*', 'Assets/Character/Xiang Bai/Xiang Bai.png', 17171, 0, 101, 0, 0, 10, '', 0, ''),
(17171, 17171, 'STMS4_R_L2', '', '', '', 17172, 0, 0, 0, 0, 10, 'FLAG:ms4_klaim_berlebih', 17173, ''),
(17172, 17172, 'STMS4_L2', 'Xiang Bai', '"你说按计划。图上不是这样。加一段。" *(Nǐ shuō àn jìhuà. Tú shàng búshì zhèyàng. Jiā yí duàn. — "Kamu bilang sesuai jadwal. Di graf bukan begitu. Tambah satu blok.")*', 'Assets/Character/Xiang Bai/Xiang Bai.png', 17173, 0, 101, 0, 0, 10, '', 0, ''),
(17173, 17173, 'STMS4_R_L3', '', '', '', 17174, 0, 0, 0, 0, 10, 'FLAG:ms3_hasil_goyah', 17175, ''),
(17174, 17174, 'STMS4_L3', 'Xiang Bai', '"第二稿，还没有稳。加一段。" *(Dì-èr gǎo, hái méiyǒu wěn. Jiā yí duàn. — "Draf kedua belum stabil. Tambah satu blok.")*', 'Assets/Character/Xiang Bai/Xiang Bai.png', 17175, 0, 101, 0, 0, 10, '', 0, ''),
(17175, 17175, 'STMS4_R_L4', '', '', '', 17176, 0, 0, 0, 0, 10, 'FLAG:ms2_hasil_buruk', 17177, ''),
(17176, 17176, 'STMS4_L4', 'Xiang Bai', '"第一次展示的问题，还在。加一段。" *(Dì-yī cì zhǎnshì de wèntí, hái zài. Jiā yí duàn. — "Masalah dari presentasi pertama masih ada. Tambah satu blok.")*', 'Assets/Character/Xiang Bai/Xiang Bai.png', 17177, 0, 101, 0, 0, 10, '', 0, ''),
(17177, 17177, 'STMS4_R_LC', '', '', '', 17178, 0, 0, 0, 0, 10, 'FLAG:ms4_rpos_ge3', 17179, ''),
(17178, 17178, 'STMS4_LC', 'Xiang Bai', '"原因不止两个。我只算两个。" *(Yuányīn bù zhǐ liǎng ge. Wǒ zhǐ suàn liǎng ge. — "Alasannya lebih dari dua. Saya hanya menghitung dua.")*', 'Assets/Character/Xiang Bai/Xiang Bai.png', 17179, 0, 101, 0, 0, 10, '', 0, ''),
(17179, 17179, 'STMS4_R_TR', '', '', '', 17180, 0, 0, 0, 0, 10, 'FLAG:ms4_klaim_terbukti', 17181, ''),
(17180, 17180, 'STMS4_TR', 'Xiang Bai', '"你说按计划。图上也是。减一段。" *(Nǐ shuō àn jìhuà. Tú shàng yě shì. Jiǎn yí duàn. — "Kamu bilang sesuai jadwal. Di graf juga begitu. Kurangi satu blok.")*', 'Assets/Character/Xiang Bai/Xiang Bai.png', 17181, 0, 101, 0, 0, 10, '', 0, ''),
(17181, 17181, 'STMS4_R_KS', '', '', '', 17182, 0, 0, 0, 0, 10, 'FLAG:ms4_konsultasi', 17183, ''),
(17182, 17182, 'STMS4_KS', 'Xiang Bai', '"没有仪表盘，一条路。减一段。" *(Méiyǒu yíbiǎopán, yì tiáo lù. Jiǎn yí duàn. — "Tanpa dasbor, satu jalur. Kurangi satu blok.")*', 'Assets/Character/Xiang Bai/Xiang Bai.png', 17183, 0, 101, 0, 0, 10, '', 0, ''),
(17183, 17183, 'STMS4_R_HC', '', '', '', 17184, 0, 0, 0, 0, 10, 'FLAG:ms4_haoran_catatan', 17186, ''),
(17184, 17184, 'STMS4_HC', 'Xiang Bai', 'Aku membuka salinan catatan Haoran — tabel kalimat, sumber, dicek oleh, kapan — dan menyebut templat itu memangkas satu blok. "谁的？" — "Li Haoran." — "写在帮助页面上。" *(Tuliskan di halaman Bantuan.)* Dia menuliskan tanda kurang di kertas tempel itu.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 17186, 0, 101, 0, 0, 10, '', 0, ''),

-- Pengumuman angka akhir ms4_ta & ms4_ti
(17186, 17186, 'STMS4_R_TA2', '', '', '', 17187, 0, 0, 0, 0, 10, 'FLAG:ms4_ta == 2', 17188, ''),
(17187, 17187, 'STMS4_TA2', 'Xiang Bai', 'Dia menyobek kertas itu dan meletakkannya di tepi meja. "完整版：两段。" *(Wánzhěng bǎn: liǎng duàn. — "Versi lengkap: dua blok.")*', 'Assets/Character/Xiang Bai/Xiang Bai.png', 17192, 0, 101, 0, 0, 10, '', 0, ''),
(17188, 17188, 'STMS4_R_TA3', '', '', '', 17189, 0, 0, 0, 0, 10, 'FLAG:ms4_ta == 3', 17190, ''),
(17189, 17189, 'STMS4_TA3', 'Xiang Bai', 'Dia menyobek kertas itu dan meletakkannya di tepi meja. "完整版：三段。" *(Wánzhěng bǎn: sān duàn. — "Versi lengkap: tiga blok.")*', 'Assets/Character/Xiang Bai/Xiang Bai.png', 17192, 0, 101, 0, 0, 10, '', 0, ''),
(17190, 17190, 'STMS4_R_TA4', '', '', '', 17191, 0, 0, 0, 0, 10, 'FLAG:ms4_ta == 4', 17153, ''),
(17191, 17191, 'STMS4_TA4', 'Xiang Bai', 'Dia menyobek kertas itu dan meletakkannya di tepi meja. "完整版：四段。" *(Wánzhěng bǎn: sì duàn. — "Versi lengkap: empat blok.")*', 'Assets/Character/Xiang Bai/Xiang Bai.png', 17192, 0, 101, 0, 0, 10, '', 0, ''),
(17153, 17153, 'STMS4_TA5', 'Xiang Bai', 'Dia menyobek kertas itu dan meletakkannya di tepi meja. "完整版：五段。" *(Wánzhěng bǎn: wǔ duàn. — "Versi lengkap: lima blok.")* Aku menghitung hari di kalender di belakangnya: Rabu sampai Kamis berikutnya, sembilan hari. Lima blok di antaranya, dan tidak satu pun kosong sekarang.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 17192, 0, 101, 0, 0, 10, '', 0, ''),
(17192, 17192, 'STMS4_R_TI1', '', '', '', 17193, 0, 0, 0, 0, 10, 'FLAG:ms4_ti == 1', 17194, ''),
(17193, 17193, 'STMS4_TI1', 'Xiang Bai', '"核心版：一段。" *(Héxīn bǎn: yí duàn. — "Versi inti: satu blok.")*', 'Assets/Character/Xiang Bai/Xiang Bai.png', 17155, 0, 101, 0, 0, 10, '', 0, ''),
(17194, 17194, 'STMS4_R_TI2', '', '', '', 17195, 0, 0, 0, 0, 10, 'FLAG:ms4_ti == 2', 17154, ''),
(17195, 17195, 'STMS4_TI2', 'Xiang Bai', '"核心版：两段。" *(Héxīn bǎn: liǎng duàn. — "Versi inti: dua blok.")*', 'Assets/Character/Xiang Bai/Xiang Bai.png', 17155, 0, 101, 0, 0, 10, '', 0, ''),
(17154, 17154, 'STMS4_TI3', 'Xiang Bai', '"核心版：三段。" *(Héxīn bǎn: sān duàn. — "Versi inti: tiga blok.")*', 'Assets/Character/Xiang Bai/Xiang Bai.png', 17155, 0, 101, 0, 0, 10, '', 0, ''),
(17155, 17155, 'STMS4_R_BO3', 'Xiang Bai', '"每一段，你要从别的地方拿。我不替你决定从哪里拿。" *(Měi yí duàn, nǐ yào cóng biéde dìfang ná. Wǒ bù tì nǐ juédìng cóng nǎlǐ ná. — "Setiap blok, kamu harus ambil dari tempat lain. Saya tidak memutuskan dari mana kamu mengambilnya.")*', 'Assets/Character/Xiang Bai/Xiang Bai.png', 17156, 0, 101, 0, 0, 10, 'BURNOUT', 17185, ''),
(17156, 17156, 'STMS4_BO3', '', 'Aku menatap kertas tempel itu dan tidak merasakan apa pun selain bahwa angka-angka itu terlihat lebih besar dari yang seharusnya. Jatah yang bisa kupakai sudah berkurang oleh sesuatu yang tidak tertulis di kertas itu.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 17185, 0, 101, 0, 0, 10, '', 0, ''),

-- Pilihan 5 — Rencana (17185)
(17185, 17185, 'STMS4_CH5', 'Xiang Bai', 'Kertas tempel kuning itu menunggu di tepi meja.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 0, 1, 101, 0, 0, 10, '', 0, ''),
(17157, 17157, 'STMS4_5A', 'Xiang Bai', '"Versi lengkap, Laoshi. Kamis malam, sebelum UAS." Dia menatapku dua detik. "好。周四晚上，我看。" *(Baik. Kamis malam, saya lihat.)* Dia menulis satu kata di sudut kertas tempel itu — 周四 *(Kamis)* — dan menempelkannya di tepi layarnya sendiri.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 17196, 0, 101, 0, 0, 10, '', 0, ''),
(17158, 17158, 'STMS4_5B', 'Xiang Bai', '"Versi inti, Laoshi. Satu pertanyaan itu saja, dan benar." — "只一个问题。演示那天，也只能展示这一个。好。周四晚上，我看。" *(Hanya satu pertanyaan. Pada hari presentasi pun, hanya itu yang bisa kamu tunjukkan. Baik. Kamis malam, saya lihat.)* Dia menempelkan kertas itu di tepi layarnya.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 17196, 0, 101, 0, 0, 10, '', 0, ''),
(17159, 17159, 'STMS4_5C', 'Xiang Bai', '"Laoshi, boleh saya mulai setelah UAS hari pertama? Senin, hari ke-57." Dia menggulir kalender ke Selasa, 10 November. "周一。演示的前一天。你给了日期。比多数人好。但这个日期，在考试里面。我记下，不当计划。" *(Senin, sehari sebelum presentasi. Kamu memberi tanggal, lebih baik daripada kebanyakan orang. Tapi tanggal ini ada di dalam masa ujian. Saya catat, bukan sebagai rencana.)*', 'Assets/Character/Xiang Bai/Xiang Bai.png', 17196, 0, 101, 0, 0, 10, '', 0, ''),

-- Penutup (17196-17198)
(17196, 17196, 'STMS4_END_R', 'Xiang Bai', 'Dia membuka pintu sendiri. "下一位。" *(Xià yí wèi. — "Berikutnya.")* Di lorong, Wang Siyuan sudah berdiri dengan laptop terbuka. Pintu menutup dengan klik yang pelan. Spanduk Open House di tangga masih miring; aku melewatinya dan turun ke kelas.', '', 17198, 0, 0, 0, 0, 10, 'FLAG:ms4_rencana_tunda', 17197, 'Textures/Backgrounds/bg_campus_classroom'),
(17197, 17197, 'STMS4_END_AB', '', 'Di layar ponselku muncul satu kartu kecil yang belum pernah ada: penghitung blok kerja proyek dengan tenggat Kamis (H53).', '', 0, 0, 0, 0, 0, 10, '', 0, ''),
(17198, 17198, 'STMS4_END_C', '', 'Ponselku diam. Aku tidak punya kartu apa pun yang menghitung mundur untukku.', '', 0, 0, 0, 0, 0, 10, '', 0, '');

INSERT INTO tbl_dialogue_options (
    option_id, dialogue_id, node_id, option_text, next_dialogue_id, next_node_id,
    target_npc_id, delta_guanxi, delta_etiq, delta_lang, delta_mh, set_flag_key, set_flag_name, set_flag_value, set_flag_val,
    response_code, condition_expr, action_code
) VALUES
-- Pilihan 1 — Catatan Haoran (node 17104)
(17101, 17104, 17104, '[Menerima salinan catatan lab Haoran]', 17105, 17105, NULL, 0, 0, 0, 0, 'ms4_haoran_catatan', 'ms4_haoran_catatan', 1, 1, '', '', ''),
(17102, 17104, 17104, '[Belum perlu dulu — terima kasih]', 17106, 17106, NULL, 0, 0, 0, 0, 'ms4_haoran_tunda', 'ms4_haoran_tunda', 1, 1, '', '', ''),

-- Pilihan 2 — Tautan yang Terbuka (node 17112)
(17105, 17112, 17112, '[Bicara lebih dulu — akui dan tandai titik yang disamarkan]', 17113, 17113, NULL, 0, 0, 0, 0, 'ms4_tautan_diakui', 'ms4_tautan_diakui', 1, 1, '', '', ''),
(17106, 17112, 17112, '[Diam, dan berharap itu satu-satunya]', 17114, 17114, NULL, 0, 0, 0, 0, 'ms4_tautan_diam', 'ms4_tautan_diam', 1, 1, '', '', ''),

-- Pilihan 3 — Penilaian Sendiri (node 17125; semuanya menghitung ulang MS4_HITUNG)
(17111, 17125, 17125, '"Sesuai jadwal, Laoshi."', 17128, 17128, NULL, 0, 0, 0, 0, 'ms4_klaim_lancar', 'ms4_klaim_lancar', 1, 1, '', '', 'IF:FLAG:ms3_hasil_pulih => SET_FLAG:ms4_klaim_terbukti=1; IF:!FLAG:ms3_hasil_pulih => SET_FLAG:ms4_klaim_berlebih=1; MS4_HITUNG'),
(17112, 17125, 17125, '"Belum sesuai, Laoshi. Masih ada yang tertinggal."', 17131, 17131, NULL, 0, 0, 0, 0, 'ms4_klaim_tertinggal', 'ms4_klaim_tertinggal', 1, 1, '', '', 'MS4_HITUNG'),
(17113, 17125, 17125, '"Saya tunjukkan datanya dulu, Laoshi."', 17134, 17134, NULL, 0, 0, 0, 0, 'ms4_klaim_data', 'ms4_klaim_data', 1, 1, '', '', 'MS4_HITUNG'),

-- Pilihan 4 — Tawaran Laoshi (node 17165; memperbarui MS4_HITUNG setelah konsultasi/tolak)
(17121, 17165, 17165, '"Mohon petunjuknya, Laoshi."', 17166, 17166, NULL, 0, 0, 0, 0, 'ms4_konsultasi', 'ms4_konsultasi', 1, 1, '', '', 'MS4_HITUNG'),
(17122, 17165, 17165, '"Terima kasih, Laoshi. Saya coba sendiri dulu."', 17167, 17167, NULL, 0, 0, 0, 0, 'ms4_tawaran_ditolak', 'ms4_tawaran_ditolak', 1, 1, '', '', 'MS4_HITUNG'),

-- Pilihan 5 — Rencana (node 17185)
(17131, 17185, 17185, '[Rencana Lengkap — Kamis malam, sebelum UAS]', 17157, 17157, NULL, 0, 0, 0, 0, '', '', 1, 1, '', '', 'MS4_RENCANA:penuh'),
(17132, 17185, 17185, '[Rencana Inti — Satu pertanyaan itu saja, dan benar]', 17158, 17158, NULL, 0, 0, 0, 0, '', '', 1, 1, '', '', 'MS4_RENCANA:inti'),
(17133, 17185, 17185, '[Menunda — Mulai setelah UAS hari pertama, Senin H57]', 17159, 17159, NULL, 0, 0, 0, 0, '', '', 1, 1, '', '', 'MS4_RENCANA:tunda');

-- ============================================================================
-- REGISTRASI EVENT 1503 (ST-MS4: PEMERIKSAAN II)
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
(1503, 'ST-MS4: Pemeriksaan II', 101, 45, 47, 'Pagi', 'Any',
 0, 0, 0, 100, 0, 100, 0, 0, 0, 0, 0, NULL, NULL, 1, 88, 17100, 0, 0,
 0, 0,
 'BLOCK_START', '', 'ONCE', 0, NULL, NULL, NULL, 0,
 'DAY >= 45 && DAY <= 47 && FLAG:ms3_selesai',
 'MS4_INIT',
 'IF:FLAG:ms3_bantu_ym => SET_FLAG:ms4_cadangan_dua=1; IF:!FLAG:ms3_bantu_ym => SET_FLAG:ms4_cadangan_satu=1; IF:FLAG:ms3_bantu_lh => SET_FLAG:ms4_catatan_perubahan=1; IF:FLAG:ms3_bantu_lh && FLAG:ms3_nama_samar => SET_FLAG:ms4_nama_diperbaiki=1; SET_FLAG:ms4_selesai=1',
 1);
