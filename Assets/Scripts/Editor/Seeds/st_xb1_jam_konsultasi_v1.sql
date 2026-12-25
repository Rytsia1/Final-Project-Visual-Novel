-- ============================================================================
-- Seed Event ARC XIANG BAI BEAT 1 — ST-XB1: Jam Konsultasi (Event 1542 + Fallback 1547)
-- Naskah dari Assets/AgentDocs/events/st_xb1_jam_konsultasi.md (Canghai / Lanwan / Tongxin); teks disalin apa adanya.
-- Rentang ID: node 18700-18899 (fallback 18890), option 18701-18709, event_id 1542 & 1547
-- Idempoten: aman dijalankan berulang kali.
-- ============================================================================

DELETE FROM tbl_dialogue_options WHERE option_id BETWEEN 18700 AND 18899 OR node_id BETWEEN 18700 AND 18899;
DELETE FROM tbl_dialogue_nodes WHERE node_id BETWEEN 18700 AND 18899;

INSERT INTO tbl_dialogue_nodes (
    node_id, dialogue_id, dialogue_code, speaker_name, dialogue_text, character_sprite_path,
    next_dialogue_id, has_options, npc_id, req_language, req_etiquette, priority,
    condition_expr, alt_next_node_id, bg_texture
) VALUES
(18700, 18700, 'STXB1_000', '', 'Kertas ujian dibagikan terbalik. Xiang Bai berjalan di antara bangku dan meletakkannya satu per satu, sejajar dengan tepi meja, tanpa menyebut nama siapa pun.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 18701, 0, 101, 0, 0, 10, '', 0, 'Textures/Backgrounds/bg_classroom_lecture'),
(18701, 18701, 'STXB1_R01', '', '', '', 18702, 0, 0, 0, 0, 10, 'FLAG:uts_lulus || (!FLAG:uts_gagal && AT >= @pass_theory && AP >= @pass_practice)', 18703, ''),
(18702, 18702, 'STXB1_002', '', 'Nilaiku di pojok kanan atas, tinta hitam. Cukup. Aku membacanya dua kali untuk memastikan itu punyaku.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 18704, 0, 101, 0, 0, 10, '', 0, ''),
(18703, 18703, 'STXB1_003', '', 'Nilaiku di pojok kanan atas, tinta hitam. Aku sudah tahu angkanya. Melihatnya ditulis tangan ternyata lain.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 18704, 0, 101, 0, 0, 10, '', 0, ''),
(18704, 18704, 'STXB1_004', '', 'Di halaman ketiga ada dua kotak jawaban yang kubiarkan kosong. Dia tidak mencoretnya. Di sebelah masing-masing hanya ada satu garis pendek, dan di bawah keduanya, kecil sekali, satu kata yang ditulis dengan pensil.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 18705, 0, 101, 0, 0, 10, '', 0, ''),
(18705, 18705, 'STXB1_005', '', '来。
*(Lái. — "Datang.")*', 'Assets/Character/Xiang Bai/Xiang Bai.png', 18706, 0, 101, 0, 0, 10, '', 0, ''),
(18706, 18706, 'STXB1_CH1', '', '', 'Assets/Character/Xiang Bai/Xiang Bai.png', 0, 1, 101, 0, 0, 10, '', 0, ''),
(18707, 18707, 'STXB1_007', 'Devano (Tongxin)', '向老师您好，我是 Devano。今天十二点四十，方便吗？ *(Xiàng lǎoshī nín hǎo, wǒ shì Devano. Jīntiān shí''èr diǎn sìshí, fāngbiàn ma? — "Selamat siang, Laoshi Xiang. Saya Devano. Hari ini pukul 12.40, apakah Anda berkenan?")*', 'Assets/Character/Xiang Bai/Xiang Bai.png', 18708, 0, 0, 0, 0, 10, '', 0, ''),
(18708, 18708, 'STXB1_008', '', 'Satu menit.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 18709, 0, 101, 0, 0, 10, '', 0, ''),
(18709, 18709, 'STXB1_009', 'Xiang Bai (Tongxin)', '可以。 *(Kěyǐ. — "Bisa.")*', 'Assets/Character/Xiang Bai/Xiang Bai.png', 18715, 0, 101, 0, 0, 10, '', 0, ''),
(18710, 18710, 'STXB1_010', '', 'Jamnya tertempel di pintu. 12:30–13:30. Itu undangan yang sudah ditulis untuk semua orang, dan aku memutuskan bahwa "semua orang" termasuk aku.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 18715, 0, 101, 0, 0, 10, '', 0, ''),
(18711, 18711, 'STXB1_011', 'Devano (Tongxin)', '老师在吗？ *(Lǎoshī zài ma? — "Laoshi, ada?")*', 'Assets/Character/Xiang Bai/Xiang Bai.png', 18712, 0, 0, 0, 0, 10, '', 0, ''),
(18712, 18712, 'STXB1_012', '', 'Empat menit.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 18713, 0, 101, 0, 0, 10, '', 0, ''),
(18713, 18713, 'STXB1_013', 'Xiang Bai (Tongxin)', '在。请说事。 *(Zài. Qǐng shuō shì. — "Ada. Silakan sebutkan keperluannya.")*', 'Assets/Character/Xiang Bai/Xiang Bai.png', 18714, 0, 101, 0, 0, 10, '', 0, ''),
(18714, 18714, 'STXB1_014', '', 'Aku membaca ulang pesanku. Tidak ada salam, tidak ada nama, tidak ada keperluan. Aku mengetuk pintu seseorang lalu bertanya apakah pintunya ada.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 18715, 0, 101, 0, 0, 10, '', 0, ''),
(18715, 18715, 'STXB1_015', 'Xiang Bai', '进。 *(Jìn. — "Masuk.")*', 'Assets/Character/Xiang Bai/Xiang Bai.png', 18716, 0, 101, 0, 0, 10, '', 0, 'Textures/Backgrounds/bg_professor_office'),
(18716, 18716, 'STXB1_R02', '', '', '', 18717, 0, 0, 0, 0, 10, 'FLAG:dr_xb1_catatan', 18720, ''),
(18717, 18717, 'STXB1_017', '', 'Kertas kecil yang kutinggalkan sebelum ujian masih ada di sudut mejanya. Sekarang ia menjadi alas cangkir. Alas yang dipasang lurus, dengan tulisannya menghadap ke atas.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 18718, 0, 101, 0, 0, 10, '', 0, ''),
(18718, 18718, 'STXB1_018', 'Xiang Bai', '纸条，看到了。 *(Zhǐtiáo, kàndào le. — "Catatannya, sudah saya lihat.")*', 'Assets/Character/Xiang Bai/Xiang Bai.png', 18719, 0, 101, 0, 0, 10, '', 0, ''),
(18719, 18719, 'STXB1_019', '', 'Hanya itu yang dia katakan tentang hari itu.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 18720, 0, 101, 0, 0, 10, '', 0, ''),
(18720, 18720, 'STXB1_R03', '', '', '', 18721, 0, 0, 0, 0, 10, 'FLAG:dr_xb1_bangunkan', 18722, ''),
(18721, 18721, 'STXB1_021', '', 'Dia sudah berdiri ketika aku masuk. Punggungnya lurus, laptopnya tertutup, dan tidak ada satu pun di ruangan itu yang kelihatan seperti baru dipakai. Rasanya seperti masuk ke ruangan yang sudah diberi tahu bahwa aku akan datang.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 18722, 0, 101, 0, 0, 10, '', 0, ''),
(18722, 18722, 'STXB1_R04', '', '', '', 18723, 0, 0, 0, 0, 10, 'FLAG:dr_xb1_pergi', 18724, ''),
(18723, 18723, 'STXB1_023', '', 'Kantong kertas di luar pintunya sudah kosong. Lembar tugas yang kutinggalkan di sana sebelum ujian ada di tumpukan sebelah kiri, yang paling atas.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 18724, 0, 101, 0, 0, 10, '', 0, ''),
(18724, 18724, 'STXB1_024', '', 'Dia menungguku menyapa. Aku menyapa, dengan 您. Dia menunjuk kursi.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 18725, 0, 101, 0, 0, 10, '', 0, ''),
(18725, 18725, 'STXB1_025', '', 'Dia membuka halaman ketiga dan mulai dari kotak kosong yang pertama. Suaranya rata dan cepat, seperti di kelas: *langkah pertama, lalu dari sini, karena syaratnya ini, maka*.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 18726, 0, 101, 0, 0, 10, '', 0, ''),
(18726, 18726, 'STXB1_026', '', 'Penanya bergerak lebih cepat dari kalimatnya. Aku mengikuti langkah pertama. Aku mengikuti sebagian besar langkah kedua. Di suatu tempat sesudah itu kalimatnya terus berjalan dan aku tertinggal di pinggir jalan.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 18727, 0, 101, 0, 0, 10, '', 0, ''),
(18727, 18727, 'STXB1_027', '', 'Penanya berhenti.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 18728, 0, 101, 0, 0, 10, '', 0, ''),
(18728, 18728, 'STXB1_028', 'Xiang Bai', '懂了吗？ *(Dǒng le ma? — "Mengerti?")*', 'Assets/Character/Xiang Bai/Xiang Bai.png', 18729, 0, 101, 0, 0, 10, '', 0, ''),
(18729, 18729, 'STXB1_029', '', 'Kepalaku sudah mulai turun sebelum aku memutuskan apa pun. Leherku melakukannya sendiri. Leher itu sudah dilatih dua belas tahun di sekolah untuk pertanyaan yang satu ini.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 18730, 0, 101, 0, 0, 10, '', 0, ''),
(18730, 18730, 'STXB1_CH2', '', '', 'Assets/Character/Xiang Bai/Xiang Bai.png', 0, 1, 101, 0, 0, 10, '', 0, ''),
(18731, 18731, 'STXB1_031', 'Devano', '懂了，谢谢老师。 *(Dǒng le, xièxie lǎoshī. — "Mengerti, terima kasih, Laoshi.")*', 'Assets/Character/Xiang Bai/Xiang Bai.png', 18732, 0, 0, 0, 0, 10, '', 0, ''),
(18732, 18732, 'STXB1_032', 'Xiang Bai', '好。你讲一遍。 *(Hǎo. Nǐ jiǎng yí biàn. — "Baik. Kamu jelaskan ulang.")*', 'Assets/Character/Xiang Bai/Xiang Bai.png', 18733, 0, 101, 0, 0, 10, '', 0, ''),
(18733, 18733, 'STXB1_033', '', 'Dia menggeser penanya ke arahku.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 18734, 0, 101, 0, 0, 10, '', 0, ''),
(18734, 18734, 'STXB1_034', '', 'Aku menjelaskan langkah pertama. Aku menjelaskan sebagian besar langkah kedua. Lalu aku mendengar jam dinding.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 18735, 0, 101, 0, 0, 10, '', 0, ''),
(18735, 18735, 'STXB1_035', '', 'Dia tidak membantu, dan dia tidak kelihatan kecewa. Dia menunggu seperti orang menunggu air mendidih.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 18736, 0, 101, 0, 0, 10, '', 0, ''),
(18736, 18736, 'STXB1_036', 'Devano', '...Dari sini, Laoshi. Dari sini saya tidak mengerti.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 18743, 0, 0, 0, 0, 10, '', 0, ''),
(18737, 18737, 'STXB1_037', '', 'Dia melihat ujung jariku di kertas, tepat di tempat aku tertinggal.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 18738, 0, 101, 0, 0, 10, '', 0, ''),
(18738, 18738, 'STXB1_038', 'Xiang Bai', '这里。 *(Zhèlǐ. — "Di sini.")*', 'Assets/Character/Xiang Bai/Xiang Bai.png', 18739, 0, 101, 0, 0, 10, '', 0, ''),
(18739, 18739, 'STXB1_039', '', 'Dia mengulangi langkah itu, dan sekarang kecepatannya separuh. Dia tidak mengulangi yang lain. Rupanya selama ini kecepatannya bisa diubah, asal ada yang memberi tahu di mana.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 18743, 0, 101, 0, 0, 10, '', 0, ''),
(18740, 18740, 'STXB1_040', '', 'Kalimat itu terdengar jauh lebih buruk di ruangan daripada di kepalaku.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 18741, 0, 101, 0, 0, 10, '', 0, ''),
(18741, 18741, 'STXB1_041', 'Xiang Bai', '从哪一句开始？ *(Cóng nǎ yí jù kāishǐ? — "Dari kalimat yang mana?")*', 'Assets/Character/Xiang Bai/Xiang Bai.png', 18742, 0, 101, 0, 0, 10, '', 0, ''),
(18742, 18742, 'STXB1_042', '', 'Dia menanyakannya seperti menanyakan nomor halaman. Aku mencari kalimat itu. Ada. Ternyata bukan dari awal.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 18743, 0, 101, 0, 0, 10, '', 0, ''),
(18743, 18743, 'STXB1_043', '', 'Dia menyelesaikannya. Lalu dia kembali ke dua kotak kosong itu dan mengetuknya, satu kali masing-masing, dengan ujung pena.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 18744, 0, 101, 0, 0, 10, '', 0, ''),
(18744, 18744, 'STXB1_044', 'Xiang Bai', '这两题，为什么空着？ *(Zhè liǎng tí, wèishénme kòng zhe? — "Dua soal ini, kenapa kosong?")*', 'Assets/Character/Xiang Bai/Xiang Bai.png', 18745, 0, 101, 0, 0, 10, '', 0, ''),
(18745, 18745, 'STXB1_045', 'Devano', 'Saya tidak tahu jawabannya, Laoshi.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 18746, 0, 0, 0, 0, 10, '', 0, ''),
(18746, 18746, 'STXB1_046', 'Xiang Bai', '空着，我分不出：是不会，还是没看到，还是没时间。 *(Kòng zhe, wǒ fēn bù chū: shì bú huì, háishi méi kàndào, háishi méi shíjiān. — "Kalau kosong, saya tidak bisa membedakan: tidak bisa, tidak melihat soalnya, atau tidak sempat.")*', 'Assets/Character/Xiang Bai/Xiang Bai.png', 18747, 0, 101, 0, 0, 10, '', 0, ''),
(18747, 18747, 'STXB1_047', '', 'Dia membuka laci, mengambil sebatang pensil, dan meletakkannya di sebelah penanya. Sejajar.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 18748, 0, 101, 0, 0, 10, '', 0, ''),
(18748, 18748, 'STXB1_048', 'Xiang Bai', '知道的，用钢笔。 *(Zhīdào de, yòng gāngbǐ. — "Yang kamu tahu, pakai pena.")*', 'Assets/Character/Xiang Bai/Xiang Bai.png', 18749, 0, 101, 0, 0, 10, '', 0, ''),
(18749, 18749, 'STXB1_049', '', 'Dia menyentuh pensilnya.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 18750, 0, 101, 0, 0, 10, '', 0, ''),
(18750, 18750, 'STXB1_050', 'Xiang Bai', '"不知道的，用铅笔。写''不知道''，写猜的，都可以。" *(Bù zhīdào de, yòng qiānbǐ. Xiě ''bù zhīdào'', xiě cāi de, dōu kěyǐ. — "Yang tidak kamu tahu, pakai pensil. Tulis ''tidak tahu'', tulis tebakanmu, semuanya boleh.")* "不要空着。" *(Bú yào kòng zhe. — "Jangan dikosongkan.")*', 'Assets/Character/Xiang Bai/Xiang Bai.png', 18751, 0, 101, 0, 0, 10, '', 0, ''),
(18751, 18751, 'STXB1_R05', '', '', '', 18752, 0, 0, 0, 0, 10, 'LP < @lp_tier1', 18753, ''),
(18752, 18752, 'STXB1_052', '', 'Lalu, melihat wajahku, dia mengulanginya. "Pen: what you know. Pencil: what you do not know." Bahasa Inggrisnya datar dan sangat benar. "Not blank."', 'Assets/Character/Xiang Bai/Xiang Bai.png', 18753, 0, 101, 0, 0, 10, '', 0, ''),
(18753, 18753, 'STXB1_053', '', 'Aku mengambil pensil itu. Di kotak pertama aku menulis *tidak tahu langkah ketiga.* Di kotak kedua aku menulis sebuah tebakan, dan menggarisbawahinya karena itu tebakan.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 18754, 0, 101, 0, 0, 10, '', 0, ''),
(18754, 18754, 'STXB1_054', '', 'Dia membaca keduanya.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 18755, 0, 101, 0, 0, 10, '', 0, ''),
(18755, 18755, 'STXB1_055', 'Xiang Bai', '这个猜得不差。 *(Zhège cāi de bú chà. — "Tebakan yang ini tidak buruk.")*', 'Assets/Character/Xiang Bai/Xiang Bai.png', 18756, 0, 101, 0, 0, 10, '', 0, ''),
(18756, 18756, 'STXB1_056', '', 'Dia sedang menunjukkan kenapa tebakanku tidak buruk ketika sebuah pintu di ujung lorong dibanting.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 18757, 0, 101, 0, 0, 10, '', 0, ''),
(18757, 18757, 'STXB1_057', '', 'Bukan orang marah. Hanya angin, dan jendela yang lupa ditutup. Tapi bunyinya masuk sampai ke dinding, dan cangkir di atas mejanya bergetar di alasnya.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 18758, 0, 101, 0, 0, 10, '', 0, ''),
(18758, 18758, 'STXB1_058', '', 'Kalimatnya putus di tengah kata.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 18759, 0, 101, 0, 0, 10, '', 0, ''),
(18759, 18759, 'STXB1_059', '', 'Penanya masih menyentuh kertas. Di bawah ujungnya sebuah titik tinta membesar, pelan sekali. Matanya ada di titik itu, tapi aku tidak yakin dia sedang melihatnya. Buku jarinya putih.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 18760, 0, 101, 0, 0, 10, '', 0, ''),
(18760, 18760, 'STXB1_060', '', 'Aku pernah melihat ini. Di kelas, waktu ponsel seseorang berdering. Waktu itu setengah detik. Sekarang tidak ada dua puluh orang yang menonton, dan ini lebih lama.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 18761, 0, 101, 0, 0, 10, '', 0, ''),
(18761, 18761, 'STXB1_061', '', 'Di lorong pintu yang sama berayun terbuka lagi. Engselnya berderit, mengumpulkan jarak.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 18762, 0, 101, 0, 0, 10, '', 0, ''),
(18762, 18762, 'STXB1_CH3', '', '', 'Assets/Character/Xiang Bai/Xiang Bai.png', 0, 1, 101, 0, 0, 10, '', 0, ''),
(18763, 18763, 'STXB1_063', '', 'Aku sampai di sana waktu daun pintunya sudah setengah jalan. Aku menahannya dengan telapak tangan, menutupnya dengan dua tangan, lalu menutup jendela yang bersalah.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 18764, 0, 101, 0, 0, 10, '', 0, ''),
(18764, 18764, 'STXB1_064', '', 'Waktu aku kembali, dia sudah duduk tegak dan titik tinta itu sudah menjadi ujung dari sebuah garis yang rapi.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 18765, 0, 101, 0, 0, 10, '', 0, ''),
(18765, 18765, 'STXB1_065', 'Devano', 'Jendelanya terbuka, Laoshi.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 18766, 0, 0, 0, 0, 10, '', 0, ''),
(18766, 18766, 'STXB1_066', 'Xiang Bai', '嗯。 *(Ǹg. — "Hm.")*', 'Assets/Character/Xiang Bai/Xiang Bai.png', 18767, 0, 101, 0, 0, 10, '', 0, ''),
(18767, 18767, 'STXB1_067', '', 'Dia melanjutkan tepat dari kata yang tadi terputus.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 18774, 0, 101, 0, 0, 10, '', 0, ''),
(18768, 18768, 'STXB1_068', '', 'Dia mengangkat kepala. Wajahnya kembali ke tempatnya dalam satu gerakan, seperti laci yang didorong masuk.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 18769, 0, 101, 0, 0, 10, '', 0, ''),
(18769, 18769, 'STXB1_069', 'Xiang Bai', '继续。 *(Jìxù. — "Lanjutkan.")*', 'Assets/Character/Xiang Bai/Xiang Bai.png', 18770, 0, 101, 0, 0, 10, '', 0, ''),
(18770, 18770, 'STXB1_070', '', 'Aku tidak sedang mengatakan apa pun yang bisa dilanjutkan. Aku mengangguk dan melihat ke kertasku.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 18774, 0, 101, 0, 0, 10, '', 0, ''),
(18771, 18771, 'STXB1_071', '', 'Aku menunduk dan menyalin langkah ketiga, huruf demi huruf, lebih pelan dari yang perlu. Waktu aku sampai di ujungnya, penanya sudah bergerak lagi.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 18772, 0, 101, 0, 0, 10, '', 0, ''),
(18772, 18772, 'STXB1_072', '', 'Dia melihat salinanku. Rapi sekali. Terlalu rapi untuk orang yang tidak sedang menunggu.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 18773, 0, 101, 0, 0, 10, '', 0, ''),
(18773, 18773, 'STXB1_073', '', 'Dia tidak mengatakan apa-apa tentang itu.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 18774, 0, 101, 0, 0, 10, '', 0, ''),
(18774, 18774, 'STXB1_074', '', 'Dia menutup kertas ujianku dan mengembalikannya. Lalu dia mengambil cangkir kedua dari rak, menuang teh, dan meletakkannya di depanku. Dia tidak kembali ke layarnya.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 18775, 0, 101, 0, 0, 10, '', 0, ''),
(18775, 18775, 'STXB1_075', 'Xiang Bai', '你来了一个月。 *(Nǐ lái le yí ge yuè. — "Kamu sudah sebulan di sini.")*', 'Assets/Character/Xiang Bai/Xiang Bai.png', 18776, 0, 101, 0, 0, 10, '', 0, ''),
(18776, 18776, 'STXB1_076', 'Devano', 'Ya, Laoshi.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 18777, 0, 0, 0, 0, 10, '', 0, ''),
(18777, 18777, 'STXB1_077', 'Xiang Bai', '课以外，有什么不懂的？ *(Kè yǐwài, yǒu shénme bù dǒng de? — "Di luar pelajaran, apa yang tidak kamu mengerti?")*', 'Assets/Character/Xiang Bai/Xiang Bai.png', 18778, 0, 101, 0, 0, 10, '', 0, ''),
(18778, 18778, 'STXB1_078', '', 'Kukira itu basa-basi. Lalu aku melihat dia sudah membuka buku catatannya yang bersih itu, dan yang dia pegang adalah pensil.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 18779, 0, 101, 0, 0, 10, '', 0, ''),
(18779, 18779, 'STXB1_079', '', 'Aku mencari sesuatu yang pantas ditanyakan kepada seorang dosen. Tidak ada. Yang ada cuma satu hal yang sudah mengganggu sejak minggu pertama.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 18780, 0, 101, 0, 0, 10, '', 0, ''),
(18780, 18780, 'STXB1_080', 'Devano', 'Kenapa semua orang bertanya apakah saya sudah makan, Laoshi? Bibi asrama. Penjaga perpustakaan. Orang yang tidak kenal saya. Setiap saya jawab belum, mereka juga tidak memberi saya makan.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 18781, 0, 0, 0, 0, 10, '', 0, ''),
(18781, 18781, 'STXB1_081', '', 'Dia mempertimbangkannya. Dia betul-betul mempertimbangkannya, dengan alis yang turun sedikit, seperti di hadapan sebuah grafik yang tidak punya satuan.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 18782, 0, 101, 0, 0, 10, '', 0, ''),
(18782, 18782, 'STXB1_082', 'Xiang Bai', '不是在问吃饭。 *(Bú shì zài wèn chīfàn. — "Yang ditanyakan bukan soal makan.")*', 'Assets/Character/Xiang Bai/Xiang Bai.png', 18783, 0, 101, 0, 0, 10, '', 0, ''),
(18783, 18783, 'STXB1_083', 'Devano', 'Lalu apa?', 'Assets/Character/Xiang Bai/Xiang Bai.png', 18784, 0, 0, 0, 0, 10, '', 0, ''),
(18784, 18784, 'STXB1_084', '', 'Dia membuka mulut, dan menutupnya lagi.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 18785, 0, 101, 0, 0, 10, '', 0, ''),
(18785, 18785, 'STXB1_085', 'Xiang Bai', '……没有人教过我怎么解释。 *(…Méiyǒu rén jiāo guo wǒ zěnme jiěshì. — "…Tidak pernah ada yang mengajari saya cara menjelaskannya.")*', 'Assets/Character/Xiang Bai/Xiang Bai.png', 18786, 0, 101, 0, 0, 10, '', 0, ''),
(18786, 18786, 'STXB1_086', '', 'Dia menulis satu baris pendek di buku itu. Dari seberang meja aku tidak bisa membacanya. Aku hanya bisa melihat warnanya: abu-abu.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 18787, 0, 101, 0, 0, 10, '', 0, ''),
(18787, 18787, 'STXB1_087', '', 'Pukul 13.29 dia berdiri. Aku berdiri. Tehku sudah habis. Baru di dasar cangkirnya aku sadar bahwa rasanya enak.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 18788, 0, 101, 0, 0, 10, '', 0, ''),
(18788, 18788, 'STXB1_088', '', 'Aku meletakkan pensil itu di sebelah penanya, sejajar.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 18789, 0, 101, 0, 0, 10, '', 0, ''),
(18789, 18789, 'STXB1_089', 'Xiang Bai', '带走。 *(Dài zǒu. — "Bawa.")*', 'Assets/Character/Xiang Bai/Xiang Bai.png', 18790, 0, 101, 0, 0, 10, '', 0, ''),
(18790, 18790, 'STXB1_090', 'Devano', 'Laoshi, ini punya —', 'Assets/Character/Xiang Bai/Xiang Bai.png', 18791, 0, 0, 0, 0, 10, '', 0, ''),
(18791, 18791, 'STXB1_091', 'Xiang Bai', '"我还有。" *(Wǒ hái yǒu. — "Saya masih punya.")* Dia membuka lacinya untuk memasukkan kertas, dan sebelum tertutup lagi aku sempat melihat isinya. Selusin, mungkin lebih. Semuanya sudah pendek.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 0, 0, 101, 0, 0, 10, '', 0, ''),
(18890, 18890, 'FBXB1_001', '', 'Pintu di ujung lorong itu terbuka, seperti selalu pada jam kerja. Dari tangga aku bisa melihat sudut mejanya: cangkir porselen putih yang masih mengepul, dan di sebelahnya cangkir kedua, terbalik di atas alasnya, menunggu.', '', 18891, 0, 0, 0, 0, 10, '', 0, 'Textures/Backgrounds/bg_professor_office'),
(18891, 18891, 'FBXB1_002', '', 'Di tasku ada kertas ujian dengan satu kata berpensil di pojoknya. Aku berdiri di anak tangga paling atas dan menyusun kalimat pembuka, lalu memperbaikinya, lalu memperbaikinya lagi. Pukul setengah dua tepat, sebuah tangan menarik pintu itu sampai menutup, pelan sekali, tanpa bunyi klik.', '', 0, 0, 0, 0, 0, 10, '', 0, '');

INSERT INTO tbl_dialogue_options (
    option_id, dialogue_id, node_id, option_text, next_dialogue_id, next_node_id, target_npc_id,
    delta_guanxi, delta_etiq, delta_lang, delta_mh, set_flag_key, set_flag_name, set_flag_value, set_flag_val,
    response_code, condition_expr, action_code
) VALUES
(18701, 18706, 18706, '[Kirim pesan dulu: "向老师您好，我是 Devano。今天十二点四十，方便吗？"]', 18707, 18707, 101, 1, 0, 0, 0, 'xb1_pesan_lengkap', 'xb1_pesan_lengkap', 1, 1, '', '', ''),
(18702, 18706, 18706, '[Datang saja pada jam kerjanya, ketuk dua kali, tunggu]', 18710, 18710, 101, 1, 0, 0, 0, 'xb1_langsung', 'xb1_langsung', 1, 1, '', '', ''),
(18703, 18706, 18706, '[Kirim: "老师在吗？"]', 18711, 18711, 101, -1, 0, 0, 0, 'xb1_zaima', 'xb1_zaima', 1, 1, '', '', ''),
(18704, 18730, 18730, '"懂了，谢谢老师。"', 18731, 18731, 101, -1, 0, 0, 0, 'xb1_pura_paham', 'xb1_pura_paham', 1, 1, '', '', ''),
(18705, 18730, 18730, '"Langkah kedua ke ketiga, Laoshi. Kenapa syaratnya berubah?"', 18737, 18737, 101, 2, 0, 0, 0, 'xb1_tanya_langkah', 'xb1_tanya_langkah', 1, 1, '', '', ''),
(18706, 18730, 18730, '"Maaf, Laoshi. Saya tertinggal hampir dari awal."', 18740, 18740, 101, 1, 0, 0, 3, 'xb1_dari_awal', 'xb1_dari_awal', 1, 1, '', '', ''),
(18707, 18762, 18762, '[Berdiri, keluar, tahan pintu itu sebelum membanting lagi]', 18763, 18763, 101, 2, 0, 0, 0, 'xb1_tutup_pintu', 'xb1_tutup_pintu', 1, 1, '', '', ''),
(18708, 18762, 18762, '"Laoshi, Anda tidak apa-apa?"', 18768, 18768, 101, 0, 0, 0, 0, 'xb1_tanya_kabar', 'xb1_tanya_kabar', 1, 1, '', '', ''),
(18709, 18762, 18762, '[Tidak melihat apa-apa. Terus menulis]', 18771, 18771, 101, 1, 1, 0, 0, 'xb1_tidak_lihat', 'xb1_tidak_lihat', 1, 1, '', '', '');

INSERT OR REPLACE INTO tbl_events (
    event_id, event_title, npc_id, min_day, max_day, time_block, day_type,
    min_lang, min_etiq, min_mh, max_mh, min_ph, max_ph, min_theory, min_practice,
    min_guanxi, min_affection_state, min_rumor_level, prereq_event_id, req_flag_name, req_flag_val,
    priority, start_node_id, is_repeatable, is_completed, fail_language_node_id, fail_mianzi_node_id,
    trigger_point, trigger_param, repeat_mode, cooldown_days, toast_text, chain_after, blocked_by_status,
    is_npc_initiative, condition_expr, on_start_action, on_complete_action, is_enabled
) VALUES
(1542, 'ST-XB1: Jam Konsultasi', 101, 31, 33, 'Siang', 'Any', 0, 0, 0, 100, 0, 100, 0, 0, 0, 0, 0, NULL, NULL, 1, 60, 18700, 0, 0, 0, 0, 'BLOCK_START', '', 'ONCE', 0, NULL, NULL, 'Burnout', 0, '(DAY >= 31 && DAY <= 33) && KNOWN:101 && GX:101 >= @xb1_min_gx && RUMOR < 2 && LN:101 < 40 && MH >= @withdrawn_mh_below && PRESENT:101', '', 'SET_FLAG:xb1_done=1; SET_FLAG:xb1_pensil=1; CONSUME_SLOT_ON_COMPLETE', 1),
(1547, 'fb_ST-XB1: Jam Konsultasi (Terlewat)', 101, 33, 34, 'Any', 'Any', 0, 0, 0, 100, 0, 100, 0, 0, 0, 0, 0, NULL, NULL, 1, 55, 18890, 0, 0, 0, 0, 'BLOCK_START', '', 'ONCE', 0, NULL, NULL, NULL, 0, 'KNOWN:101 && !FLAG:xb1_done && !FLAG:xb1_missed && !DONE:1542 && ((DAY == 33 && BLOCK:Malam) || (DAY == 34 && !BLOCK:Malam))', '', 'SET_FLAG:xb1_missed=1', 1);

-- Efek yang kolomnya tidak ada di INSERT di atas (LAPORAN 39)
UPDATE tbl_dialogue_options SET delta_theory = 1 WHERE option_id = 18705;
