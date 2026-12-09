-- ============================================================================
-- Seed Event MAIN STORY — ST-MS3: KRISIS TENGAH (Event 1502 Bab A, 1520 Bab B, 1521 Bab C)
-- Naskah dari Assets/AgentDocs/events/st_ms3_krisis_tengah.md (Canghai / Lanwan / Tongxin / Zhixuetong / Souyun)
-- Rentang ID: node 16900-17099, option 16901-17015, event_id 1502, 1520, 1521
-- Idempoten: aman dijalankan berulang kali.
-- ============================================================================

DELETE FROM tbl_dialogue_options WHERE option_id BETWEEN 16900 AND 17099 OR node_id BETWEEN 16900 AND 17099;
DELETE FROM tbl_dialogue_nodes WHERE node_id BETWEEN 16900 AND 17099;

INSERT INTO tbl_dialogue_nodes (
    node_id, dialogue_id, dialogue_code, speaker_name, dialogue_text, character_sprite_path,
    next_dialogue_id, has_options, npc_id, req_language, req_etiquette, priority,
    condition_expr, alt_next_node_id, bg_texture
) VALUES
-- ============================================================================
-- BAB A — SABTU H34 MALAM (Event 1502, nodes 16900-16948)
-- ============================================================================
-- ADEGAN 1 — FOLDER YANG KOSONG (16900-16904)
(16900, 16900, 'STMS3A_01', '', 'Kamar asrama. Sabtu malam, pukul tujuh lewat. Lampu belum kunyalakan. Sepanjang Sabtu aku tidak menyentuh laptop. UTS sudah selesai, dan hari itu kuberikan kepada diriku sendiri. Jumat malam aku menyuruh skripnya berjalan semalaman, membangun ulang indeks bukti, lalu menutup layar dan tidur. Aku tidak tahu bahwa badai pagi itu meninggalkan gardu di belakang asrama dalam keadaan setengah pulih. Laptopku tua. Baterainya hanya hidup bila dicolok. Layar menyala setelah kutekan dua kali.', '', 16901, 0, 0, 0, 0, 10, '', 0, 'Textures/Backgrounds/bg_dorm_room_night'),
(16901, 16901, 'STMS3A_R_ST', '', '', '', 16902, 0, 0, 0, 0, 10, 'BURNOUT || STATUS:Sick || STATUS:Homesick || STATUS:BrainFog || STATUS:Withdrawn', 16903, ''),
(16902, 16902, 'STMS3A_ST', '', 'Aku duduk di kursi tanpa melepas jaket. Tubuhku sudah lebih dulu lelah sebelum aku tahu apa yang membuatku lelah.', '', 16903, 0, 0, 0, 0, 10, '', 0, ''),
(16903, 16903, 'STMS3A_02', '', 'Folder churn_graph masih ada. Isinya tidak. Folder mentah/ utuh: data publik, yang bisa diunduh siapa pun, kapan pun. Folder bukti/, tempat empat puluh satu laporan dan makalah yang kuberi catatan, menolak terbuka. graf.db, tempat setiap titik terhubung ke sumbernya, berukuran nol byte.', '', 16904, 0, 0, 0, 0, 10, '', 0, ''),
(16904, 16904, 'STMS3A_03', '', 'Aku membuka tampilan graf. Titik-titik pelanggan, peristiwa, keluhan, garis di antaranya, semuanya masih termuat dari data mentah. Tidak satu pun yang gelap. Semuanya abu-abu. Cadangan terakhirku ada di Zhixuetong. Draf pertama, diunggah 30 September, sehari sebelum libur. Tujuh belas hari yang lalu. Bagian ketiga, dua minggu terakhir, tautan setiap peringatan ke sumbernya, tidak ada di sana. Jumat kemarin aku berniat menyalinnya setelah hujan reda.', '', 16910, 0, 0, 0, 0, 10, '', 0, ''),

-- ADEGAN 2 — PESAN PUKUL TUJUH LEWAT (16910-16926)
(16910, 16910, 'STMS3A_2_01', 'Xiang Bai (Tongxin)', 'Pukul 19.48, notifikasi Tongxin masuk. "学院把进度检查提前了。第二稿和数据，周一十二点半交到我办公室。" *(Xuéyuàn bǎ jìndù jiǎnchá tíqián le. Dì-èr gǎo hé shùjù, zhōuyī shí''èr diǎn bàn jiāo dào wǒ bàngōngshì. — "Fakultas memajukan pemeriksaan kemajuan. Draf kedua dan data, kumpulkan ke kantor saya Senin pukul dua belas tiga puluh.")* Senin pukul dua belas tiga puluh. Empat puluh jam lebih sedikit dari sekarang, dikurangi tidur, dikurangi kelas pagi hari Senin.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 16911, 0, 101, 0, 0, 10, '', 0, ''),
(16911, 16911, 'STMS3A_R_MS2B', '', '', '', 16912, 0, 0, 0, 0, 10, 'FLAG:ms2_hasil_baik', 16913, ''),
(16912, 16912, 'STMS3A_MS2B', 'Xiang Bai (Tongxin)', '"你的进度没有问题，所以我不担心提前。" *(Nǐ de jìndù méiyǒu wèntí, suǒyǐ wǒ bù dānxīn tíqián. — "Kemajuanmu tidak bermasalah, jadi aku tidak khawatir soal pemajuan ini.")* Kalimat itu pasti ditulis dengan niat baik. Aku membacanya sekali dan tidak membacanya lagi.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 16917, 0, 101, 0, 0, 10, '', 0, ''),
(16913, 16913, 'STMS3A_R_MS2C', '', '', '', 16914, 0, 0, 0, 0, 10, 'FLAG:ms2_hasil_cukup', 16915, ''),
(16914, 16914, 'STMS3A_MS2C', 'Xiang Bai (Tongxin)', '"上次说的第二部分，一并改好。" *(Shàng cì shuō de dì-èr bùfen, yìbìng gǎi hǎo. — "Bagian kedua yang kusebut waktu itu, sekalian diperbaiki.")*', 'Assets/Character/Xiang Bai/Xiang Bai.png', 16917, 0, 101, 0, 0, 10, '', 0, ''),
(16915, 16915, 'STMS3A_R_MS2K', '', '', '', 16916, 0, 0, 0, 0, 10, 'FLAG:ms2_hasil_buruk', 16917, ''),
(16916, 16916, 'STMS3A_MS2K', 'Xiang Bai (Tongxin)', '"重做的部分，我要看修改记录。" *(Chóngzuò de bùfen, wǒ yào kàn xiūgǎi jìlù. — "Bagian yang dikerjakan ulang, saya ingin melihat catatan perubahannya.")* Catatan perubahan. Itu juga ada di graf.db.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 16917, 0, 101, 0, 0, 10, '', 0, ''),
(16917, 16917, 'STMS3A_R_BTD', '', '', '', 16918, 0, 0, 0, 0, 10, 'FLAG:ms2_bantuan_tak_disebut', 16919, ''),
(16918, 16918, 'STMS3A_BTD', 'Xiang Bai (Tongxin)', '"第二稿请写明谁帮了你。我已经知道答案，但这不是不写的理由。" *(Dì-èr gǎo qǐng xiěmíng shéi bāng le nǐ. Wǒ yǐjīng zhīdào dá''àn, dàn zhè bú shì bù xiě de lǐyóu. — "Pada draf kedua tuliskan siapa yang membantumu. Aku sudah tahu jawabannya, tapi itu bukan alasan untuk tidak menuliskannya.")* Dia sudah tahu. Aku juga tahu bahwa dia tahu.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 16919, 0, 101, 0, 0, 10, '', 0, ''),
(16919, 16919, 'STMS3A_2_02', '', 'Pesan itu menunggu dibalas. Sekarang belum pukul sepuluh malam. Itu satu-satunya hal yang tidak perlu kukhawatirkan hari ini.', '', 16920, 0, 0, 0, 0, 10, '', 0, ''),
(16920, 16920, 'STMS3A_CH1', '', '', 'Assets/Character/Xiang Bai/Xiang Bai.png', 0, 1, 101, 0, 0, 10, '', 0, ''),
(16921, 16921, 'STMS3A_1A', '', 'Aku mengetik "收到，老师。" dan menekan kirim. Aku tidak menulis soal graf.db. Dia tidak membalas. Itu caranya menyatakan bahwa pesan sudah dibaca dan tidak ada yang perlu ditambahkan.', '', 16926, 0, 0, 0, 0, 10, '', 0, ''),
(16922, 16922, 'STMS3A_1B', 'Xiang Bai (Tongxin)', 'Aku menulis dalam bahasa Inggris: "Good evening, Laoshi. This evening I found that a power fault corrupted my project database. I will try to recover it. On Monday I will state exactly what is missing." Dua menit kemudian: "知道了。周一带来你能带来的。" *(Zhīdào le. Zhōuyī dàilái nǐ néng dàilái de. — "Aku tahu. Senin bawa apa yang bisa kamu bawa.")* Tidak ada perpanjangan.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 16923, 0, 101, 0, 0, 10, '', 0, ''),
(16923, 16923, 'STMS3A_R_XB1', '', '', '', 16924, 0, 0, 0, 0, 10, 'FLAG:ms3_ada_xb', 16926, ''),
(16924, 16924, 'STMS3A_XB1', 'Xiang Bai (Tongxin)', 'Lalu pesan kedua, lebih pendek: "哪里没有来源，标出来。" *(Nǎlǐ méiyǒu láiyuán, biāo chūlái. — "Di mana tidak ada sumber, tandai.")* Dia mengirimnya seolah itu hal yang sudah kutahu. Aku menyalin tiga kata terakhir ke catatan ponselku tanpa diminta.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 16926, 0, 101, 0, 0, 10, '', 0, ''),
(16925, 16925, 'STMS3A_1C', 'Xiang Bai (Tongxin)', 'Aku meletakkan ponsel menghadap ke bawah. Pukul 21.30, ponsel bergetar: "收到请回复。" *(Shōudào qǐng huífù. — "Setelah menerima, mohon dibalas.")* Aku mengetik 收到 dengan jari yang dingin dan mengirimnya tanpa salam. Baru setelah terkirim aku sadar apa yang kulewatkan.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 16926, 0, 101, 0, 0, 10, '', 0, ''),
(16926, 16926, 'STMS3A_2_END', '', 'Aku menghitung sekali lagi. Empat puluh jam.', '', 16930, 0, 0, 0, 0, 10, '', 0, ''),

-- ADEGAN 3 — MALAM YANG HABIS (16930-16948)
(16930, 16930, 'STMS3A_3_01', '', 'Aku mencoba tiga cara. Alat pemulihan berkas menemukan nol berkas. Pemeriksa basis data menjawab bahwa berkas itu bukan basis data. Forum di Souyun kubaca lewat penerjemah yang tidak mengerti kata-kata yang paling kubutuhkan. Cara keempat tidak bisa dihindari: mulai dari cadangan dan membuat ulang semua tautan dengan tangan. Satu tautan empat menit, tiga ratus enam puluh tautan — dua puluh empat jam kalau tidak ada yang salah. Aku punya empat puluh jam, dikurangi tidur, makan, dan kelas pagi hari Senin.', '', 16931, 0, 0, 0, 0, 10, '', 0, ''),
(16931, 16931, 'STMS3A_R_HS', '', '', '', 16932, 0, 0, 0, 0, 10, 'STATUS:Homesick', 16933, ''),
(16932, 16932, 'STMS3A_HS', '', 'Menjelang pukul sepuluh aku berhenti sebentar dan memikirkan rumah. Tidak ada gunanya, dan aku melakukannya juga.', '', 16933, 0, 0, 0, 0, 10, '', 0, ''),
(16933, 16933, 'STMS3A_R_BF', '', '', '', 16934, 0, 0, 0, 0, 10, 'STATUS:BrainFog', 16935, ''),
(16934, 16934, 'STMS3A_BF', '', 'Pukul sepuluh, aku membaca satu kalimat yang sama sebanyak empat kali dan tidak mengingat satu kata pun. Aku menutup laporan itu dan membukanya lagi seolah itu akan membuatnya lebih mudah.', '', 16935, 0, 0, 0, 0, 10, '', 0, ''),
(16935, 16935, 'STMS3A_3_02', '', 'Aku melewatkan makan malam. Pukul 23.40, tiga jam bekerja menjadi tiga puluh satu titik gelap di tengah ratusan titik abu-abu. Ia tidak berbohong. Ia hanya tidak punya apa pun untuk ditunjukkan. Aku mengenali keadaannya.', '', 16936, 0, 0, 0, 0, 10, '', 0, ''),
(16936, 16936, 'STMS3A_R_JAL', '', '', '', 16937, 0, 0, 0, 0, 10, 'FLAG:ms3_jalur_dibantu', 16938, ''),
(16937, 16937, 'STMS3A_DIB', '', 'Ponselku tergeletak di samping bantal. Ada nama-nama di daftar kontak yang bisa kupanggil. Aku tahu itu. Beberapa dari mereka pernah memberiku sesuatu tanpa kuminta, atau menerima sesuatu dariku dengan cara yang tidak bisa dihitung. Aku tidak memakainya. Belum.', '', 16939, 0, 0, 0, 0, 10, '', 0, ''),
(16938, 16938, 'STMS3A_SOL', '', 'Aku mencoba memikirkan siapa yang bisa kuhubungi. Aku membuka daftar kontak dan menggulirnya sampai ke bawah, dua kali. Nama-nama itu ada. Hubunganku dengan mereka belum cukup untuk jam seperti ini, dan aku tidak tahu cara mengubah itu dalam satu malam.', '', 16948, 0, 0, 0, 0, 10, '', 0, ''),
(16939, 16939, 'STMS3A_R_EA', '', '', '', 16940, 0, 0, 0, 0, 10, 'FLAG:ms3_ada_ea', 16948, ''),
(16940, 16940, 'STMS3A_EA_MSG', 'Edelweiss (Tongxin)', 'Satu pesan masuk pukul 23.52: "Dev, lampu kamarmu masih nyala. Udah makan? Mau kubawain sesuatu?" Dia pasti melihatnya dari halaman asrama.', 'Assets/Character/Edelweiss/Edelweiss.png', 16941, 0, 104, 0, 0, 10, '', 0, ''),
(16941, 16941, 'STMS3A_CH2', '', '', 'Assets/Character/Edelweiss/Edelweiss.png', 0, 1, 104, 0, 0, 10, '', 0, ''),
(16942, 16942, 'STMS3A_2A', 'Edelweiss (Tongxin)', 'Aku mengetiknya tanpa berpikir: "Nggak usah, aku baik-baik aja." Tiga titik muncul, hilang, muncul lagi. Lalu: "Oke." Hanya itu. Aku mengenal hitungan itu. Aku tidak menghitungnya malam ini.', 'Assets/Character/Edelweiss/Edelweiss.png', 16948, 0, 104, 0, 0, 10, '', 0, ''),
(16943, 16943, 'STMS3A_2B', 'Edelweiss (Tongxin)', 'Aku mengetik dua kata, menghapus tanda tanya yang masih ragu, lalu mengirim: "Boleh. Besok pagi." Balasannya hampir seketika: "Oke. Kamu lompat dua." Lalu satu emoji tangan terangkat. Tidak lebih.', 'Assets/Character/Edelweiss/Edelweiss.png', 16948, 0, 104, 0, 0, 10, '', 0, ''),
(16944, 16944, 'STMS3A_2C', '', 'Aku membacanya. Aku meletakkan ponsel. Pesannya menunggu di layar kunci sampai layar itu sendiri mati.', '', 16948, 0, 0, 0, 0, 10, '', 0, ''),
(16948, 16948, 'STMS3A_END', '', 'Aku tidur setelah pukul dua. Aku tidak ingat kapan tepatnya.', '', 0, 0, 0, 0, 0, 10, '', 0, ''),

-- ============================================================================
-- BAB B — MINGGU H35 PAGI (Event 1520, nodes 16950-17009 + 16945-16947, 16949, 17050-17065)
-- ============================================================================
-- ADEGAN 4 — DAFTAR KONTAK (16950-16975)
(16950, 16950, 'STMS3B_01', '', 'Kamar asrama. Minggu pagi, 06.40. Aku tidur kurang dari empat jam. Cahaya di jendela putih, bukan abu-abu; hari ini cerah. Itu tidak membantu.', '', 16951, 0, 0, 0, 0, 10, '', 0, 'Textures/Backgrounds/bg_dorm_room_night'),
(16951, 16951, 'STMS3B_R_ST', '', '', '', 16952, 0, 0, 0, 0, 10, 'BURNOUT || STATUS:Sick || STATUS:Homesick || STATUS:BrainFog || STATUS:Withdrawn', 16953, ''),
(16952, 16952, 'STMS3B_ST', '', 'Kepalaku terasa seperti sesuatu yang kupinjam dan harus kukembalikan hari ini. Aku duduk di tepi kasur dan menunggu tubuhku setuju untuk berdiri.', '', 16953, 0, 0, 0, 0, 10, '', 0, ''),
(16953, 16953, 'STMS3B_02', '', 'Layar laptop masih menyala di meja, dengan graf yang kutinggalkan semalam. Tiga puluh satu titik gelap. Aku melihatnya sekali, lalu mengalihkan pandangan.', '', 16954, 0, 0, 0, 0, 10, '', 0, ''),
(16954, 16954, 'STMS3B_R_JAL', '', '', '', 16955, 0, 0, 0, 0, 10, 'FLAG:ms3_jalur_dibantu', 16969, ''),

-- Jalur dibantu: Edelweiss tawaran kedua
(16955, 16955, 'STMS3B_R_EA', '', '', '', 16956, 0, 0, 0, 0, 10, 'FLAG:ms3_ada_ea', 16963, ''),
(16956, 16956, 'STMS3B_R_EAL', '', '', '', 16957, 0, 0, 0, 0, 10, 'FLAG:ms3_ea_langsung', 16958, ''),
(16957, 16957, 'STMS3B_EAL', 'Edelweiss (Tongxin)', 'Pukul 07.31, ponselku bergetar. "Aku di bawah. Bubur."', 'Assets/Character/Edelweiss/Edelweiss.png', 16963, 0, 104, 0, 0, 10, '', 0, ''),
(16958, 16958, 'STMS3B_R_EAT1', '', '', '', 16959, 0, 0, 0, 0, 10, 'FLAG:ms3_ea_tolak1', 16960, ''),
(16959, 16959, 'STMS3B_EAT1', 'Edelweiss (Tongxin)', 'Pukul 07.05, ponselku bergetar. "Dev. Itu satu." Lalu: "Aku nanya lagi ya. Aku boleh naik?"', 'Assets/Character/Edelweiss/Edelweiss.png', 16961, 0, 104, 0, 0, 10, '', 0, ''),
(16960, 16960, 'STMS3B_EAD', 'Edelweiss (Tongxin)', 'Pukul 07.05, ponselku bergetar. "Dev. Aku anggap diam itu satu." Lalu: "Aku nanya lagi ya. Aku boleh naik?"', 'Assets/Character/Edelweiss/Edelweiss.png', 16961, 0, 104, 0, 0, 10, '', 0, ''),
(16961, 16961, 'STMS3B_CH3', '', '', 'Assets/Character/Edelweiss/Edelweiss.png', 0, 1, 104, 0, 0, 10, '', 0, ''),
(16962, 16962, 'STMS3B_3A', 'Edelweiss (Tongxin)', '"Boleh." Satu kata. "Dua. Cepet juga kamu." Lalu: "Lima menit."', 'Assets/Character/Edelweiss/Edelweiss.png', 16963, 0, 104, 0, 0, 10, '', 0, ''),
(16968, 16968, 'STMS3B_3B', 'Edelweiss (Tongxin)', '"Nggak usah, serius." Balasan datang: "Dua." Pukul 07.22: "Tiga. Aku naik, Dev." Tidak ada tanda tanya di akhir kalimatnya. Itu aturannya: yang ketiga bukan lagi pertanyaan.', 'Assets/Character/Edelweiss/Edelweiss.png', 16963, 0, 104, 0, 0, 10, '', 0, ''),

-- Jalur dibantu: Pilihan 4 — Meminta (maks 2 penolong total)
(16963, 16963, 'STMS3B_KONTAK', '', 'Aku membuka daftar kontak. Nama-nama itu ada di sana. Hari ini, untuk pertama kalinya sejak aku datang, yang kubutuhkan bukan sesuatu yang bisa kuambil dari kantin atau kuurus lewat Tongxin Pay. Yang kubutuhkan harus diminta.', '', 16964, 0, 0, 0, 0, 10, '', 0, ''),
(16964, 16964, 'STMS3B_CH4', '', '', '', 0, 1, 0, 0, 0, 10, '', 0, ''),
(16965, 16965, 'STMS3B_4A', 'Yang Mei (Tongxin)', 'Aku mengetik pesan itu tiga kali: "Mei, proyek bimbinganku bermasalah dan aku butuh tempat yang tenang. Boleh pinjam ruangmu hari ini? Aku akan bertanya dulu sebelum menyentuh apa pun." Semenit kemudian: "Boleh. Jam dua. Jangan bawa makanan berminyak." Dia menjawab permintaan dengan aturan. Dari Yang Mei, itu berarti ya.', 'Assets/Character/Yang Mei/Yang Mei.png', 16974, 0, 103, 0, 0, 10, '', 0, ''),
(16966, 16966, 'STMS3B_4B', 'Li Haoran (Tongxin)', '"Hey Haoran, I lost my project database in the power cut. Do you know how to recover files, or know someone who does? No pressure." — "Dude. Lab. Now. Bring your laptop AND your charger. The dorm one is probably what killed it." Aku belum bilang bahwa laptopku hanya hidup bila dicolok. Dia sudah menebak.', 'Assets/Character/Li Haoran/Li Haoran.png', 16974, 0, 102, 0, 0, 10, '', 0, ''),
(16967, 16967, 'STMS3B_4C', '', 'Aku menutup daftar itu. Bukan karena aku tidak membutuhkan. Karena aku tidak tahu bagaimana meminta tanpa terdengar seperti meminta.', '', 16976, 0, 0, 0, 0, 10, '', 0, ''),
(16974, 16974, 'STMS3B_R_4B', '', '', '', 16975, 0, 0, 0, 0, 10, '!FLAG:ms3_ada_ea && ((FLAG:ms3_ada_ym && !FLAG:ms3_minta_ym) || (FLAG:ms3_ada_lh && !FLAG:ms3_minta_lh))', 16976, ''),
(16975, 16975, 'STMS3B_CH4B', '', 'Dan satu lagi?', '', 0, 1, 0, 0, 0, 10, '', 0, ''),
(16945, 16945, 'STMS3B_4B_YM', 'Yang Mei (Tongxin)', 'Aku mengirim pesan ke Yang Mei: "Mei, proyek bimbinganku bermasalah dan aku butuh tempat yang tenang. Boleh pinjam ruangmu hari ini? Aku akan bertanya dulu sebelum menyentuh apa pun." Balasannya: "Boleh. Jam dua. Jangan bawa makanan berminyak."', 'Assets/Character/Yang Mei/Yang Mei.png', 16976, 0, 103, 0, 0, 10, '', 0, ''),
(16946, 16946, 'STMS3B_4B_LH', 'Li Haoran (Tongxin)', 'Aku mengirim pesan ke Haoran soal basis data yang rusak. Balasannya langsung masuk: "Dude. Lab. Now. Bring your laptop AND your charger. The dorm one is probably what killed it."', 'Assets/Character/Li Haoran/Li Haoran.png', 16976, 0, 102, 0, 0, 10, '', 0, ''),

-- Jalur solo: Adegan 4 (16969-16973)
(16969, 16969, 'STMS3B_SR_EA', '', '', '', 16970, 0, 0, 0, 0, 10, 'FLAG:ms3_ada_ea', 16971, ''),
(16970, 16970, 'STMS3B_S_EA', '', 'Pukul 07.10, ada bunyi pelan di gagang pintu. Bukan ketukan. Sebuah kantong plastik tergantung di sana: bubur dalam wadah yang masih hangat, dan selembar kertas dilipat dua — "Nggak usah dibales. —E." Dia tahu aku sedang tidak ingin ada yang melihatku. Aku makan semuanya, berdiri, dengan pintu setengah terbuka.', '', 17003, 0, 0, 0, 0, 10, '', 0, ''),
(16971, 16971, 'STMS3B_SR_N1', '', '', '', 16972, 0, 0, 0, 0, 10, 'FLAG:ms3_n_beat == 1', 16973, ''),
(16972, 16972, 'STMS3B_S_N1', '', 'Ada satu nama di daftar kontak yang bisa kuminta. Aku mengetik pesan, menghapusnya, mengetik lagi, menghapusnya. Tidak ada satu pun kalimat yang tidak terdengar seperti meminta, dan aku belum tahu bagaimana caranya meminta.', '', 17003, 0, 0, 0, 0, 10, '', 0, ''),
(16973, 16973, 'STMS3B_S_N0', '', 'Aku membuka daftar kontak. Aku menggulirnya sekali. Aku menutupnya.', '', 17003, 0, 0, 0, 0, 10, '', 0, ''),

-- ADEGAN 5 — YANG DATANG (Edelweiss -> Li Haoran -> Yang Mei)
-- Bagian Edelweiss (16976-16987 + 16947, 16949, 17050-17053)
(16976, 16976, 'STMS3B_5_REA', '', '', '', 16977, 0, 0, 0, 0, 10, 'FLAG:ms3_ada_ea', 16988, ''),
(16977, 16977, 'STMS3B_5_EA1', '', 'Ruang santai asrama, lantai tiga. Minggu, pukul delapan. Dia berdiri di ambang pintu dengan kantong plastik di satu tangan, dan stabilo kuning di tangan lain.', 'Assets/Character/Edelweiss/Edelweiss.png', 16978, 0, 104, 0, 0, 10, '', 0, 'Textures/Backgrounds/bg_dorm_lobby'),
(16978, 16978, 'STMS3B_5_REAL', '', '', '', 16979, 0, 0, 0, 0, 10, 'FLAG:ms3_ea_langsung', 16980, ''),
(16979, 16979, 'STMS3B_5_EAL', 'Edelweiss', '"Aku nggak nyangka kamu beneran bilang boleh." — "Aku nggak punya tenaga buat tiga." — "Aku tau. Biasanya orang butuh tiga."', 'Assets/Character/Edelweiss/Edelweiss.png', 16982, 0, 104, 0, 0, 10, '', 0, ''),
(16980, 16980, 'STMS3B_5_REA2', '', '', '', 16981, 0, 0, 0, 0, 10, 'FLAG:ms3_ea_dua', 16947, ''),
(16981, 16981, 'STMS3B_5_EA2', 'Edelweiss', '"Dua. Itu cepet buat kamu." — "Kemarin aku tolak yang pertama." — "Aku inget."', 'Assets/Character/Edelweiss/Edelweiss.png', 16982, 0, 104, 0, 0, 10, '', 0, ''),
(16947, 16947, 'STMS3B_5_EA3', 'Edelweiss', 'Dia mengangkat tiga jari tanpa bicara, lalu menurunkannya. "Tiga. Itu yang aku tunggu."', 'Assets/Character/Edelweiss/Edelweiss.png', 16982, 0, 104, 0, 0, 10, '', 0, ''),
(16982, 16982, 'STMS3B_5_EA4', '', 'Dia tidak bertanya apa yang terjadi. Dia melihat laptopku di meja panjang, lalu graf di layar, lalu aku. Itu cukup.', 'Assets/Character/Edelweiss/Edelweiss.png', 16983, 0, 104, 0, 0, 10, '', 0, ''),
(16983, 16983, 'STMS3B_5_R2D', '', '', '', 16984, 0, 0, 0, 0, 10, 'FLAG:ea2_duduk', 16949, ''),
(16984, 16984, 'STMS3B_5_2D', 'Edelweiss', '"Waktu itu kamu duduk di bawah aku. Nggak nawarin apa-apa." Dia meletakkan bubur di meja. "Sekarang giliranku duduk."', 'Assets/Character/Edelweiss/Edelweiss.png', 16985, 0, 104, 0, 0, 10, '', 0, ''),
(16949, 16949, 'STMS3B_5_R2P', '', '', '', 17050, 0, 0, 0, 0, 10, 'FLAG:ea2_pergi', 17051, ''),
(17050, 17050, 'STMS3B_5_2P', 'Edelweiss', '"Waktu itu kamu naik lagi." Dia tidak mengatakannya dengan nada menuduh. "Aku nggak nyalahin."', 'Assets/Character/Edelweiss/Edelweiss.png', 16985, 0, 104, 0, 0, 10, '', 0, ''),
(17051, 17051, 'STMS3B_5_R2DB', '', '', '', 17052, 0, 0, 0, 0, 10, 'FLAG:ea2_desak || FLAG:ea2_berhenti', 16985, ''),
(17052, 17052, 'STMS3B_5_2DB', '', 'Dia melihatku sebentar lebih lama dari yang perlu, lalu menggeser kursi.', 'Assets/Character/Edelweiss/Edelweiss.png', 16985, 0, 104, 0, 0, 10, '', 0, ''),
(16985, 16985, 'STMS3B_5_EA5', '', 'Dia membaca laporan berbahasa Mandarin langsung dari layar, jari kiri di bawah baris, stabilo di tangan kanan diklik-klik tanpa menyentuh apa pun, dan setiap kali menemukan kalimat yang kubutuhkan dia berkata: "Yang ini?" Empat menit menjadi dua.', 'Assets/Character/Edelweiss/Edelweiss.png', 16986, 0, 104, 0, 0, 10, '', 0, ''),
(16986, 16986, 'STMS3B_5_R1K', '', '', '', 17053, 0, 0, 0, 0, 10, 'FLAG:ea1_konkret', 16987, ''),
(17053, 17053, 'STMS3B_5_1K', 'Edelweiss', '"Kamu selalu nawarin yang spesifik. Itu enak, tau. Kebalikannya capek. Sekarang aku yang bawain."', 'Assets/Character/Edelweiss/Edelweiss.png', 16987, 0, 104, 0, 0, 10, '', 0, ''),
(16987, 16987, 'STMS3B_5_EA6', 'Edelweiss', '"Aku utang." — "Utang kecil. Itu bagus. Artinya masih hidup." Pukul dua belas dia meletakkan stabilo di samping laptopku: "Pinjem. Balikin nanti." Lalu di ambang pintu, hampir seperti pikiran terlambat: "Soal siapa yang bantu itu. Aku nggak usah ditulis." Aku tidak menjawab. Aku tahu hitungan itu. Itu baru yang pertama.', 'Assets/Character/Edelweiss/Edelweiss.png', 16988, 0, 104, 0, 0, 10, '', 0, ''),

-- Bagian Li Haoran (16988-16993 + 17054-17059)
(16988, 16988, 'STMS3B_5_RLH', '', '', '', 16989, 0, 0, 0, 0, 10, 'FLAG:ms3_minta_lh', 16994, ''),
(16989, 16989, 'STMS3B_5_LH1', 'Li Haoran', 'Ruang lab, lantai dua gedung IT. Minggu, siang. Haoran duduk di depan dua layar dengan kaus kaki berbeda warna. Dia menunjuk berkas kecil di sebelah graf.db yang dia sebut "the leftovers": "It''s not dead. It''s just... unfinished."', 'Assets/Character/Li Haoran/Li Haoran.png', 16990, 0, 102, 0, 0, 10, '', 0, 'Textures/Backgrounds/bg_it_lab'),
(16990, 16990, 'STMS3B_5_RHD', '', '', '', 17054, 0, 0, 0, 0, 10, 'FLAG:ms2_haoran_dicantumkan', 17055, ''),
(17054, 17054, 'STMS3B_5_HD', 'Li Haoran', '"You put my name on that slide, last time. Most people forget. I noticed."', 'Assets/Character/Li Haoran/Li Haoran.png', 16991, 0, 102, 0, 0, 10, '', 0, ''),
(17055, 17055, 'STMS3B_5_RHT', '', '', '', 17056, 0, 0, 0, 0, 10, 'FLAG:ms2_haoran_tak_disebut', 16991, ''),
(17056, 17056, 'STMS3B_5_HT', '', 'Dia tidak menyebut soal slide itu. Dia hanya sedikit lebih lama menunggu sebelum menjawab, seolah menunggu apakah aku akan mengingatnya sendiri.', 'Assets/Character/Li Haoran/Li Haoran.png', 16991, 0, 102, 0, 0, 10, '', 0, ''),
(16991, 16991, 'STMS3B_5_R14B', '', '', '', 17057, 0, 0, 0, 0, 10, 'FLAG:e1401_bantah_grup', 17058, ''),
(17057, 17057, 'STMS3B_5_14B', 'Li Haoran', '"After the group chat thing, I figured you''d never ask me for anything. I''m glad I was wrong."', 'Assets/Character/Li Haoran/Li Haoran.png', 16992, 0, 102, 0, 0, 10, '', 0, ''),
(17058, 17058, 'STMS3B_5_R14P', '', '', '', 17059, 0, 0, 0, 0, 10, 'FLAG:e1401_iyakan_privat || FLAG:e1401_diam_perbaiki || FLAG:e1401_lewat_haoran', 16992, ''),
(17059, 17059, 'STMS3B_5_14P', 'Li Haoran', '"You handled that group chat thing right. I remember. So. Of course."', 'Assets/Character/Li Haoran/Li Haoran.png', 16992, 0, 102, 0, 0, 10, '', 0, ''),
(16992, 16992, 'STMS3B_5_LH2', 'Li Haoran', 'Dia bekerja cepat dan tidak tenang. Dua jam kemudian, dia memutar layar ke arahku: "Seventy percent. The links, not the structure. The structure''s fine." Tujuh puluh persen tautan kembali, sisanya kukerjakan dengan tangan.', 'Assets/Character/Li Haoran/Li Haoran.png', 16993, 0, 102, 0, 0, 10, '', 0, ''),
(16993, 16993, 'STMS3B_5_LH3', 'Li Haoran', '"Haoran. Terima kasih." — "No, no, it''s nothing, really." Lalu dia berhenti karena aku tidak berhenti menatapnya, dan menambahkan lebih pelan: "...Put my name on it. Okay? Like, in the thing." — "Pasti."', 'Assets/Character/Li Haoran/Li Haoran.png', 16994, 0, 102, 0, 0, 10, '', 0, ''),

-- Bagian Yang Mei (16994-16998 + 17060-17061)
(16994, 16994, 'STMS3B_5_RYM', '', '', '', 16995, 0, 0, 0, 0, 10, 'FLAG:ms3_minta_ym', 16999, ''),
(16995, 16995, 'STMS3B_5_YM1', 'Yang Mei', 'Studio seni, gedung belakang kampus Lanwan. Minggu, pukul dua. "Satu. Yang ditutup kain, jangan disentuh. Dua. Kalau mau memotret, tanya dulu. Tiga. Kalau aku pakai headphone, aku bukan sengaja tidak mendengar. Aku memang tidak mendengar." — "Aku mau tanya dulu kalau perlu apa pun." Dia menunjukkan colokan di jalur listrik terpisah.', 'Assets/Character/Yang Mei/Yang Mei.png', 16996, 0, 103, 0, 0, 10, '', 0, 'Textures/Backgrounds/bg_library'),
(16996, 16996, 'STMS3B_5_YM2', 'Yang Mei', '"Semuanya hilang?!" Lalu dia menghela napas dan merendahkan suara: "Bukan semuanya. Kamu masih punya data mentah." Pukul empat dia meletakkan teh krisan di sebelah laptopku: "Kalau mau bicara, bilang. Kalau nggak, aku nggak akan nanya." Izin untuk diam.', 'Assets/Character/Yang Mei/Yang Mei.png', 16997, 0, 103, 0, 0, 10, '', 0, ''),
(16997, 16997, 'STMS3B_5_YM3', 'Yang Mei', 'Menjelang pukul lima: "Kalau cuma satu tempat, itu bukan cadangan." Dia mengeluarkan flashdisk sebesar kotak korek api. "Pakai punyaku. Dua tempat." Aku menyalin berkasnya dalam dua menit.', 'Assets/Character/Yang Mei/Yang Mei.png', 17060, 0, 103, 0, 0, 10, '', 0, ''),
(17060, 17060, 'STMS3B_5_RY1', '', '', '', 17061, 0, 0, 0, 0, 10, 'FLAG:ms3_ada_ym', 16998, ''),
(17061, 17061, 'STMS3B_5_Y1', 'Yang Mei', '"Kamu bisa ke sini lagi." Jeda. "Kalau minta dulu." Aku mengerti bahwa kalimat kedua bukan syarat. Itu cara dia mengatakan bahwa pintu itu ada.', 'Assets/Character/Yang Mei/Yang Mei.png', 16998, 0, 103, 0, 0, 10, '', 0, ''),
(16998, 16998, 'STMS3B_5_YM4', 'Yang Mei', 'Sebelum aku pergi, tanpa menoleh dari kanvas: "Kalau kamu menulis siapa yang membantu... tulis namaku. Jangan tulis ruangannya."', 'Assets/Character/Yang Mei/Yang Mei.png', 16999, 0, 103, 0, 0, 10, '', 0, ''),

-- Penutup Adegan 5 (dibantu: 16999-17002, 17062-17065)
(16999, 16999, 'STMS3B_5_END0', '', 'Kamar asrama. Minggu, menjelang pukul enam. Aku duduk di tepi kasur dengan laptop di pangkuan. Tampilan graf terbuka.', '', 17000, 0, 0, 0, 0, 10, '', 0, 'Textures/Backgrounds/bg_dorm_room_night'),
(17000, 17000, 'STMS3B_5_RENDL', '', '', '', 17001, 0, 0, 0, 0, 10, 'FLAG:ms3_minta_lh', 17002, ''),
(17001, 17001, 'STMS3B_5_ENDL', '', 'Hampir semuanya gelap. Yang abu-abu bisa kuhitung satu per satu, dan aku tahu persis di mana mereka berada. Itu perbedaannya.', '', 17009, 0, 0, 0, 0, 10, '', 0, ''),
(17002, 17002, 'STMS3B_5_REND2', '', '', '', 17062, 0, 0, 0, 0, 10, 'FLAG:ms3_ada_ea && FLAG:ms3_minta_ym', 17063, ''),
(17062, 17062, 'STMS3B_5_END2', '', 'Sebagian besar gelap. Yang abu-abu masih banyak, tapi aku tahu persis di mana mereka berada, dan sekarang tidak ada yang kukerjakan sendirian.', '', 17009, 0, 0, 0, 0, 10, '', 0, ''),
(17063, 17063, 'STMS3B_5_REND1', '', '', '', 17064, 0, 0, 0, 0, 10, 'FLAG:ms3_ada_ea || FLAG:ms3_minta_ym', 17065, ''),
(17064, 17064, 'STMS3B_5_END1', '', 'Lebih dari separuhnya gelap. Sisanya abu-abu, dan aku tidak tahu apakah aku akan sampai ke semuanya sebelum Senin. Tapi hari ini ada yang duduk di sampingku.', '', 17009, 0, 0, 0, 0, 10, '', 0, ''),
(17065, 17065, 'STMS3B_5_END0B', '', 'Aku sendirian di kamar dengan tiga puluh satu titik gelap dan sisanya abu-abu. Aku menatapnya sampai layar meredup.', '', 17009, 0, 0, 0, 0, 10, '', 0, ''),

-- ADEGAN 5s — SENDIRI (jalur solo: 17003-17008)
(17003, 17003, 'STMS3B_5S_01', '', 'Kamar asrama. Minggu, sepanjang hari. Aku bekerja. Empat menit per tautan. Buka laporan, temukan kalimat, salin, tautkan. Pukul sepuluh, pukul dua belas, pukul dua. Aku tidak ingat kapan aku menyalakan lampu.', '', 17004, 0, 0, 0, 0, 10, '', 0, 'Textures/Backgrounds/bg_dorm_room_night'),
(17004, 17004, 'STMS3B_5S_RBF', '', '', '', 17005, 0, 0, 0, 0, 10, 'STATUS:BrainFog', 17006, ''),
(17005, 17005, 'STMS3B_5S_BF', '', 'Pukul satu aku membaca dua laporan yang sama, berturut-turut, tanpa menyadarinya sampai tautan keduanya gagal.', '', 17006, 0, 0, 0, 0, 10, '', 0, ''),
(17006, 17006, 'STMS3B_5S_RHS', '', '', '', 17007, 0, 0, 0, 0, 10, 'STATUS:Homesick', 17008, ''),
(17007, 17007, 'STMS3B_5S_HS', '', 'Pukul tiga ponselku menampilkan satu notifikasi dari grup keluarga. Aku tidak membukanya. Itu satu-satunya keputusan hari itu yang kubuat dengan jelas.', '', 17008, 0, 0, 0, 0, 10, '', 0, ''),
(17008, 17008, 'STMS3B_5S_02', '', 'Menjelang pukul enam, aku berdiri dan kakiku tidak mau mengikuti. Aku membuka tampilan graf. Sekitar separuh titik sudah gelap. Separuh lagi abu-abu. Aku akan berdiri di depan Xiang Bai Senin siang dengan sesuatu yang separuh. Itu bukan penyerahan diri. Itu perhitungan.', '', 17009, 0, 0, 0, 0, 10, '', 0, ''),

-- GABUNG AKHIR BAB B (17009)
(17009, 17009, 'STMS3B_END', '', 'Aku membuat daftar kecil di catatan ponsel: titik mana yang masih abu-abu, dan kenapa. Itu satu-satunya hal hari itu yang terasa seperti kemajuan.', '', 0, 0, 0, 0, 0, 10, '', 0, ''),

-- ============================================================================
-- BAB C — SENIN H36 SIANG (Event 1521, nodes 17010-17049 + 17066-17084)
-- ============================================================================
-- ADEGAN 6 — PUKUL DUA BELAS TIGA PULUH
(17010, 17010, 'STMS3C_01', '', 'Lorong dosen, lantai tiga. Senin, 12.25. Kuliah pagi lewat seperti pesan yang tidak kubaca. Pintu ujung lorong dosen terbuka. Cangkir porselen putih di sudut meja, uapnya tipis. Xiang Bai sudah di sana.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 17011, 0, 101, 0, 0, 10, '', 0, 'Textures/Backgrounds/bg_professor_office'),
(17011, 17011, 'STMS3C_R_ATUR', '', '', '', 17012, 0, 0, 0, 0, 10, 'FLAG:ms1_aturan_bantuan', 17013, ''),
(17012, 17012, 'STMS3C_ATUR', '', 'Halaman Bantuan sudah kusiapkan Minggu malam, di bagian paling akhir draf. Aku belum tahu apa isinya waktu menyiapkannya, tapi aku tahu bahwa halaman itu harus ada.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 17013, 0, 101, 0, 0, 10, '', 0, ''),
(17013, 17013, 'STMS3C_R_CE', '', '', '', 17014, 0, 0, 0, 0, 10, 'CE >= @gate_d4_ce_high', 17015, ''),
(17014, 17014, 'STMS3C_CE_HI', '', 'Aku berhenti di ambang pintu dan menunggu sampai dia mengangkat kepala. Aku menyapanya dengan 您, sebelum kata apa pun yang lain.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 17016, 0, 101, 0, 0, 10, '', 0, ''),
(17015, 17015, 'STMS3C_CE_LO', '', 'Aku sudah melangkah masuk sebelum sadar bahwa aku belum menyapanya. Aku mundur setengah langkah dan memperbaikinya, dengan 您, terlambat dua detik.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 17016, 0, 101, 0, 0, 10, '', 0, ''),
(17016, 17016, 'STMS3C_02', 'Xiang Bai', '"坐。" *(Zuò. — "Duduk.")*', 'Assets/Character/Xiang Bai/Xiang Bai.png', 17017, 0, 101, 0, 0, 10, '', 0, ''),
(17017, 17017, 'STMS3C_R_LAPJ', '', '', '', 17018, 0, 0, 0, 0, 10, 'FLAG:ms3_lapor_jujur', 17019, ''),
(17018, 17018, 'STMS3C_LAPJ', '', 'Dia tidak bertanya kenapa. Dia sudah tahu kenapa. Dia membuka halaman Zhixuetong yang kuunggah pukul 11.50, dan menggulirnya sampai ke tampilan graf.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 17021, 0, 101, 0, 0, 10, '', 0, ''),
(17019, 17019, 'STMS3C_R_LAPD', '', '', '', 17020, 0, 0, 0, 0, 10, 'FLAG:ms3_lapor_diam', 17066, ''),
(17020, 17020, 'STMS3C_LAPD', 'Xiang Bai', '"周六你没说数据坏了。" *(Zhōuliù nǐ méi shuō shùjù huài le. — "Sabtu kamu tidak bilang bahwa datanya rusak.")* Dia membuka halaman Zhixuetong dan menggulirnya ke tampilan graf.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 17021, 0, 101, 0, 0, 10, '', 0, ''),
(17066, 17066, 'STMS3C_LAPT', 'Xiang Bai', '"周六的消息，你晚上九点半才回。" *(Zhōuliù de xiāoxi, nǐ wǎnshang jiǔ diǎn bàn cái huí. — "Pesan hari Sabtu, kamu baru membalas pukul sembilan lewat tiga puluh.")* Dia membuka halaman Zhixuetong dan menggulirnya ke tampilan graf.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 17021, 0, 101, 0, 0, 10, '', 0, ''),
(17021, 17021, 'STMS3C_03', '', 'Layar laptopnya menghadap setengah ke arahku. Aku melihat titik-titik itu dari sisi yang salah, tapi cukup untuk tahu apa yang dia lihat.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 17022, 0, 101, 0, 0, 10, '', 0, ''),
(17022, 17022, 'STMS3C_R_GLH', '', '', '', 17023, 0, 0, 0, 0, 10, 'FLAG:ms3_bantu_lh', 17024, ''),
(17023, 17023, 'STMS3C_GLH', '', 'Hampir semuanya gelap. Di sebelah kanan bawah ada sekelompok kecil abu-abu, seperti sisa kabut.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 17025, 0, 101, 0, 0, 10, '', 0, ''),
(17024, 17024, 'STMS3C_R_GN2', '', '', '', 17067, 0, 0, 0, 0, 10, 'FLAG:ms3_n_bantu >= 2', 17068, ''),
(17067, 17067, 'STMS3C_GN2', '', 'Sebagian besar gelap. Abu-abu tersebar di beberapa tempat, bukan menumpuk.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 17025, 0, 101, 0, 0, 10, '', 0, ''),
(17068, 17068, 'STMS3C_R_GN1', '', '', '', 17069, 0, 0, 0, 0, 10, 'FLAG:ms3_n_bantu == 1', 17070, ''),
(17069, 17069, 'STMS3C_GN1', '', 'Lebih dari separuhnya gelap. Abu-abu menumpuk di bagian ketiga, di tempat yang paling kubutuhkan.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 17025, 0, 101, 0, 0, 10, '', 0, ''),
(17070, 17070, 'STMS3C_GN0', '', 'Sekitar separuh gelap. Separuh lagi abu-abu, merata, seperti hujan yang belum memutuskan.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 17025, 0, 101, 0, 0, 10, '', 0, ''),
(17025, 17025, 'STMS3C_04', '', 'Dia menggulir lebih lambat. Lalu berhenti pada sebuah titik, mengkliknya, dan menunggu tautannya terbuka.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 17026, 0, 101, 0, 0, 10, '', 0, ''),

-- Pilihan 5 — Titik Abu-abu (17026)
(17026, 17026, 'STMS3C_CH5', '', '', 'Assets/Character/Xiang Bai/Xiang Bai.png', 0, 1, 101, 0, 0, 10, '', 0, ''),
(17027, 17027, 'STMS3C_5A', 'Xiang Bai', 'Aku menyodorkan daftar titik abu-abu di ponselku. "这个，是你自己列的？" *(Zhège, shì nǐ zìjǐ liè de? — "Ini, kamu sendiri yang membuat daftarnya?")* — "Ya, Laoshi." — "标出来的灰色，我能评。藏起来的，我不能。" *(Biāo chūlái de huīsè, wǒ néng píng. Cáng qǐlái de, wǒ bù néng. — "Abu-abu yang ditandai, bisa kuperiksa. Yang disembunyikan, tidak bisa.")*', 'Assets/Character/Xiang Bai/Xiang Bai.png', 17028, 0, 101, 0, 0, 10, '', 0, ''),
(17028, 17028, 'STMS3C_R_5XB', '', '', '', 17071, 0, 0, 0, 0, 10, 'FLAG:ms3_lapor_jujur && FLAG:ms3_ada_xb', 17030, ''),
(17071, 17071, 'STMS3C_5XB', '', 'Dia menulis sesuatu di buku catatannya. Aku tidak melihat apa yang dia tulis, tapi aku tahu bagian halaman mana yang dipakai. Itu halaman milikku.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 17030, 0, 101, 0, 0, 10, '', 0, ''),
(17029, 17029, 'STMS3C_5B', 'Xiang Bai', 'Titik yang dia klik terbuka ke laporan tahunan empat puluh halaman tanpa satu pun kalimat yang menyebut klaimnya. "这条链接，是哪里来的？" *(Zhè tiáo liànjiē, shì nǎlǐ lái de? — "Tautan ini dari mana?")* Dia menutup laptopnya pelan. "不完整，可以。不诚实，不行。" *(Bù wánzhěng, kěyǐ. Bù chéngshí, bù xíng. — "Tidak lengkap, boleh. Tidak jujur, tidak boleh.")*', 'Assets/Character/Xiang Bai/Xiang Bai.png', 17030, 0, 101, 0, 0, 10, '', 0, ''),

-- Halaman Bantuan & Pilihan 6 / 6b (17030-17039, 17072-17078)
(17030, 17030, 'STMS3C_HB0', 'Xiang Bai', 'Dia membuka halaman terakhir draf: Halaman Bantuan. "谁帮了你？写名字。" *(Shéi bāng le nǐ? Xiě míngzi. — "Siapa yang membantumu? Tulis namanya.")*', 'Assets/Character/Xiang Bai/Xiang Bai.png', 17031, 0, 101, 0, 0, 10, '', 0, ''),
(17031, 17031, 'STMS3C_R_BTD', '', '', '', 17072, 0, 0, 0, 0, 10, 'FLAG:ms2_bantuan_tak_disebut', 17032, ''),
(17072, 17072, 'STMS3C_BTD', '', 'Dia tidak mengingatkanku soal waktu itu. Dia hanya meletakkan penanya di sebelah halaman kosong itu, mengarah ke aku.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 17032, 0, 101, 0, 0, 10, '', 0, ''),
(17032, 17032, 'STMS3C_R_NB0', '', '', '', 17033, 0, 0, 0, 0, 10, 'FLAG:ms3_n_bantu == 0', 17034, ''),
(17033, 17033, 'STMS3C_NB0', 'Xiang Bai', '"Tidak ada, Laoshi. Hanya saya." — "好。" *(Hǎo. — "Baik.")* Dia menulis satu baris di halaman itu: tidak ada. "我记住了。" *(Wǒ jìzhù le. — "Saya catat.")*', 'Assets/Character/Xiang Bai/Xiang Bai.png', 17040, 0, 101, 0, 0, 10, '', 0, ''),
(17034, 17034, 'STMS3C_CH6', '', '', 'Assets/Character/Xiang Bai/Xiang Bai.png', 0, 1, 101, 0, 0, 10, '', 0, ''),
(17035, 17035, 'STMS3C_6A', '', 'Aku menuliskannya satu per satu. Jenis bantuannya, bukan hanya namanya.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 17073, 0, 101, 0, 0, 10, '', 0, ''),
(17073, 17073, 'STMS3C_R_6YM', '', '', '', 17074, 0, 0, 0, 0, 10, 'FLAG:ms3_bantu_ym', 17075, ''),
(17074, 17074, 'STMS3C_6YM', '', 'Aku menulis nama Yang Mei, dan tidak menulis di mana. Xiang Bai membacanya tanpa bertanya, seolah itu keterangan yang sudah lengkap.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 17075, 0, 101, 0, 0, 10, '', 0, ''),
(17075, 17075, 'STMS3C_R_6EA', '', '', '', 17076, 0, 0, 0, 0, 10, 'FLAG:ms3_bantu_ea', 17077, ''),
(17076, 17076, 'STMS3C_6EA', '', 'Aku menulis nama Edelweiss dengan huruf yang sama besar dengan yang lain. Dia bilang tidak usah. Aku tahu itu hitungan pertama.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 17077, 0, 101, 0, 0, 10, '', 0, ''),
(17077, 17077, 'STMS3C_6A_END', 'Xiang Bai', '"……名字写全了。" *(Míngzi xiě quán le. — "Namanya lengkap.")* Itu hampir pujian.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 17040, 0, 101, 0, 0, 10, '', 0, ''),
(17036, 17036, 'STMS3C_6B', 'Xiang Bai', 'Aku menulis "teman-teman", tanpa nama. Dia membacanya, mengangkat kepala, lalu menatapku. "朋友不是名字。" *(Péngyou bú shì míngzi. — "Teman bukan nama.")* Dia mendorong penanya kembali.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 17040, 0, 101, 0, 0, 10, '', 0, ''),
(17037, 17037, 'STMS3C_6C', 'Xiang Bai', 'Aku membiarkan satu baris kosong. Xiang Bai berhenti di baris kosong itu dan menunggu sampai aku mendengar kipas AC. "还有一个人吧？" *(Hái yǒu yí ge rén ba? — "Masih ada satu orang lagi, kan?")*', 'Assets/Character/Xiang Bai/Xiang Bai.png', 17038, 0, 101, 0, 0, 10, '', 0, ''),
(17038, 17038, 'STMS3C_CH6B', '', '', 'Assets/Character/Xiang Bai/Xiang Bai.png', 0, 1, 101, 0, 0, 10, '', 0, ''),
(17039, 17039, 'STMS3C_6B1', 'Xiang Bai', 'Aku menulis namanya. Tangan yang menulis lebih lambat dari tangan yang menulis nama-nama lain. Xiang Bai mengangguk sekali, tanpa komentar.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 17040, 0, 101, 0, 0, 10, '', 0, ''),
(17078, 17078, 'STMS3C_6B2', 'Xiang Bai', '"Dia bilang tidak perlu, Laoshi." — "她说不用，是客气。" *(Tā shuō bú yòng, shì kèqi. — "Dia bilang tidak perlu, itu sopan santun.")* Dia tidak menambahkan apa-apa lagi. Aku sendiri yang menutup halaman itu.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 17040, 0, 101, 0, 0, 10, '', 0, ''),

-- GABUNG HASIL (rumus B.4: s = ms3_n_bantu + (1 jika ms3_ada_xb && ms3_lapor_jujur))
(17040, 17040, 'STMS3C_R_PUL', '', '', '', 17041, 0, 0, 0, 0, 10, 'FLAG:ms3_tandai_abu && (FLAG:ms3_n_bantu >= 2 || (FLAG:ms3_n_bantu >= 1 && FLAG:ms3_ada_xb && FLAG:ms3_lapor_jujur))', 17042, ''),
(17041, 17041, 'STMS3C_PUL', 'Xiang Bai', '"第二稿可以。下周一前，把剩下的灰点补齐。" *(Dì-èr gǎo kěyǐ. Xià zhōuyī qián, bǎ shèngxià de huī diǎn bǔqí. — "Draf kedua bisa. Sebelum Senin depan, lengkapi sisa titik abu-abu.")* Dia menyebut sebuah hari, bukan sekadar "nanti".', 'Assets/Character/Xiang Bai/Xiang Bai.png', 17045, 0, 101, 0, 0, 10, '', 0, ''),
(17042, 17042, 'STMS3C_R_SEB', '', '', '', 17043, 0, 0, 0, 0, 10, 'FLAG:ms3_tandai_abu || (FLAG:ms3_samarkan && (FLAG:ms3_n_bantu >= 2 || (FLAG:ms3_n_bantu >= 1 && FLAG:ms3_ada_xb && FLAG:ms3_lapor_jujur)))', 17044, ''),
(17043, 17043, 'STMS3C_SEB', 'Xiang Bai', '"第二稿，一部分可以。灰点太多，下次检查前补齐。" *(Dì-èr gǎo, yí bùfen kěyǐ. Huī diǎn tài duō, xià cì jiǎnchá qián bǔqí. — "Draf kedua, sebagian bisa. Titik abu-abu terlalu banyak; lengkapi sebelum pemeriksaan berikutnya.")*', 'Assets/Character/Xiang Bai/Xiang Bai.png', 17045, 0, 101, 0, 0, 10, '', 0, ''),
(17044, 17044, 'STMS3C_GOY', 'Xiang Bai', '"第二稿暂不通过。下次检查前重新提交。" *(Dì-èr gǎo zàn bù tōngguò. Xià cì jiǎnchá qián chóngxīn tíjiāo. — "Draf kedua belum diluluskan. Kumpulkan ulang sebelum pemeriksaan berikutnya.")* Itu pemisah. Bukan hukuman.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 17045, 0, 101, 0, 0, 10, '', 0, ''),

-- ADEGAN 7 — KORIDOR (17045-17049, 17079-17084)
(17045, 17045, 'STMS3C_7_01', '', 'Dia menutup draf. Aku berdiri, menunduk, mengucapkan terima kasih dengan 您 sekali lagi. Aku sudah sampai di pintu ketika dia berkata, tanpa mengangkat kepala.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 17046, 0, 101, 0, 0, 10, '', 0, ''),
(17046, 17046, 'STMS3C_R_SAM', '', '', '', 17047, 0, 0, 0, 0, 10, 'FLAG:ms3_samarkan', 17048, ''),
(17047, 17047, 'STMS3C_7_SAM', 'Xiang Bai', '"去吃饭。" *(Qù chīfàn. — "Pergi makan.")* Satu perintah. Tidak ada pertanyaan.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 17049, 0, 101, 0, 0, 10, '', 0, ''),
(17048, 17048, 'STMS3C_7_OK', 'Xiang Bai', '"你吃饭了吗？" *(Nǐ chīfàn le ma? — "Sudah makan?")* — "Belum, Laoshi." — "去吃。" *(Qù chī. — "Makan sana.")* Itu satu-satunya perintah hari itu yang tidak punya tenggat.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 17049, 0, 101, 0, 0, 10, '', 0, ''),
(17049, 17049, 'STMS3C_7_02', '', 'Aku turun ke kantin dengan langkah yang terlalu pelan. Di tangga, aku membuka tampilan graf di ponsel. Beberapa titik masih abu-abu. Sebagian gelap. Aku tidak menutupnya.', '', 17079, 0, 0, 0, 0, 10, '', 0, 'Textures/Backgrounds/bg_campus_canteen'),
(17079, 17079, 'STMS3C_R_MSG', '', '', '', 17080, 0, 0, 0, 0, 10, 'FLAG:ms3_bantu_ea || FLAG:ms3_bantu_ym || FLAG:ms3_bantu_lh', 0, ''),
(17080, 17080, 'STMS3C_R_MEA', '', '', '', 17081, 0, 0, 0, 0, 10, 'FLAG:ms3_bantu_ea', 17082, ''),
(17081, 17081, 'STMS3C_MEA', 'Edelweiss (Tongxin)', '"Udah selesai? Udah makan?" Aku menatap layar itu cukup lama, lalu menjawab dengan jujur.', 'Assets/Character/Edelweiss/Edelweiss.png', 0, 0, 104, 0, 0, 10, '', 0, ''),
(17082, 17082, 'STMS3C_R_MYM', '', '', '', 17083, 0, 0, 0, 0, 10, 'FLAG:ms3_bantu_ym', 17084, ''),
(17083, 17083, 'STMS3C_MYM', 'Yang Mei (Tongxin)', '"Sudah selesai? Aku mau tahu hasilnya, kalau kamu mau cerita." Aku menatap layar itu cukup lama, lalu menjawab dengan jujur.', 'Assets/Character/Yang Mei/Yang Mei.png', 0, 0, 103, 0, 0, 10, '', 0, ''),
(17084, 17084, 'STMS3C_MLH', 'Li Haoran (Tongxin)', '"Dude. Report. Did the grey dots survive?" Aku menatap layar itu cukup lama, lalu menjawab dengan jujur.', 'Assets/Character/Li Haoran/Li Haoran.png', 0, 0, 102, 0, 0, 10, '', 0, '');

INSERT INTO tbl_dialogue_options (
    option_id, dialogue_id, node_id, option_text, next_dialogue_id, next_node_id,
    target_npc_id, delta_guanxi, delta_etiq, delta_lang, delta_mh, set_flag_key, set_flag_name, set_flag_value, set_flag_val,
    response_code, condition_expr, action_code
) VALUES
-- Pilihan 1 — Membalas Xiang Bai (node 16920)
(16901, 16920, 16920, '"收到，老师。" saja.', 16921, 16921, NULL, 0, 0, 0, 0, 'ms3_lapor_diam', 'ms3_lapor_diam', 1, 1, '', '', ''),
(16902, 16920, 16920, '[Laporkan kerusakan apa adanya dalam bahasa Inggris]', 16922, 16922, NULL, 0, 0, 0, 0, 'ms3_lapor_jujur', 'ms3_lapor_jujur', 1, 1, '', '', ''),
(16903, 16920, 16920, '[Belum membalas dulu. Menunggu ada sesuatu yang bisa dikatakan]', 16925, 16925, NULL, 0, 0, 0, 0, 'ms3_tak_balas', 'ms3_tak_balas', 1, 1, '', '', ''),

-- Pilihan 2 — Tawaran Pertama Edelweiss (node 16941)
(16911, 16941, 16941, '"Nggak usah, aku baik-baik aja."', 16942, 16942, NULL, 0, 0, 0, 0, 'ms3_ea_tolak1', 'ms3_ea_tolak1', 1, 1, '', '', ''),
(16912, 16941, 16941, '"Boleh. Besok pagi."', 16943, 16943, NULL, 0, 0, 0, 0, 'ms3_ea_langsung', 'ms3_ea_langsung', 1, 1, '', '', ''),
(16913, 16941, 16941, '[Membaca pesan itu, dan tidak membalas]', 16944, 16944, NULL, 0, 0, 0, 0, 'ms3_ea_diam', 'ms3_ea_diam', 1, 1, '', '', ''),

-- Pilihan 3 — Tawaran Kedua Edelweiss (node 16961)
(16921, 16961, 16961, '"Boleh."', 16962, 16962, NULL, 0, 0, 0, 0, 'ms3_ea_dua', 'ms3_ea_dua', 1, 1, '', '', ''),
(16922, 16961, 16961, '"Nggak usah, serius."', 16968, 16968, NULL, 0, 0, 0, 0, 'ms3_ea_tiga', 'ms3_ea_tiga', 1, 1, '', '', ''),

-- Pilihan 4 — Meminta (node 16964)
(16931, 16964, 16964, '[Hubungi Yang Mei — pinjam ruang studio yang tenang]', 16965, 16965, NULL, 0, 0, 0, 0, 'ms3_minta_ym', 'ms3_minta_ym', 1, 1, '', 'FLAG:ms3_ada_ym', ''),
(16932, 16964, 16964, '[Hubungi Li Haoran — tanya soal pemulihan basis data]', 16966, 16966, NULL, 0, 0, 0, 0, 'ms3_minta_lh', 'ms3_minta_lh', 1, 1, '', 'FLAG:ms3_ada_lh', ''),
(16933, 16964, 16964, '[Tidak meminta siapa pun]', 16967, 16967, NULL, 0, 0, 0, 0, '', '', 1, 1, '', '', 'IF:!FLAG:ms3_ada_ea => SET_FLAG:ms3_menolak_semua=1'),

-- Pilihan 4b — Prompt kedua tanpa Edelweiss (node 16975)
(16934, 16975, 16975, '[Hubungi Yang Mei juga]', 16945, 16945, NULL, 0, 0, 0, 0, 'ms3_minta_ym', 'ms3_minta_ym', 1, 1, '', 'FLAG:ms3_ada_ym && !FLAG:ms3_minta_ym', ''),
(16935, 16975, 16975, '[Hubungi Li Haoran juga]', 16946, 16946, NULL, 0, 0, 0, 0, 'ms3_minta_lh', 'ms3_minta_lh', 1, 1, '', 'FLAG:ms3_ada_lh && !FLAG:ms3_minta_lh', ''),
(16936, 16975, 16975, '[Cukup satu orang saja]', 16976, 16976, NULL, 0, 0, 0, 0, '', '', 1, 1, '', '', ''),

-- Pilihan 5 — Titik Abu-abu (node 17026)
(17001, 17026, 17026, '[Menyerahkan apa adanya — tunjukkan daftar titik abu-abu]', 17027, 17027, NULL, 0, 0, 0, 0, 'ms3_tandai_abu', 'ms3_tandai_abu', 1, 1, '', '', ''),
(17002, 17026, 17026, '[Menyerahkan seolah lengkap — tautkan ke laporan tahunan umum]', 17029, 17029, NULL, 0, 0, 0, 0, 'ms3_samarkan', 'ms3_samarkan', 1, 1, '', '', ''),

-- Pilihan 6 — Halaman Bantuan (node 17034)
(17011, 17034, 17034, '[Menulis semua nama dan peran mereka]', 17035, 17035, NULL, 0, 0, 0, 0, 'ms3_nama_lengkap', 'ms3_nama_lengkap', 1, 1, '', '', ''),
(17012, 17034, 17034, '[Menulis "teman-teman", tanpa nama]', 17036, 17036, NULL, 0, 0, 0, 0, 'ms3_nama_samar', 'ms3_nama_samar', 1, 1, '', '', ''),
(17013, 17034, 17034, '[Menulis semua nama, kecuali Edelweiss — dia sendiri bilang tidak usah]', 17037, 17037, NULL, 0, 0, 0, 0, 'ms3_nama_kecuali_ea', 'ms3_nama_kecuali_ea', 1, 1, '', 'FLAG:ms3_bantu_ea', ''),

-- Pilihan 6b — Satu Baris Kosong (node 17038)
(17014, 17038, 17038, '[Menambahkan nama Edelweiss]', 17039, 17039, NULL, 0, 0, 0, 0, 'ms3_ea_ditambahkan', 'ms3_ea_ditambahkan', 1, 1, '', '', ''),
(17015, 17038, 17038, '[Membiarkannya kosong — "Dia bilang tidak perlu, Laoshi."]', 17078, 17078, NULL, 0, 0, 0, 0, 'ms3_ea_tak_ditulis', 'ms3_ea_tak_ditulis', 1, 1, '', '', '');

-- ============================================================================
-- REGISTRASI 3 EVENT ST-MS3 (1502 Bab A, 1520 Bab B, 1521 Bab C)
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
(1502, 'ST-MS3A: Krisis Tengah (Sabtu)', 101, 34, 34, 'Malam', 'Any',
 0, 0, 0, 100, 0, 100, 0, 0, 0, 0, 0, NULL, NULL, 1, 88, 16900, 0, 0,
 0, 0,
 'BLOCK_START', '', 'ONCE', 0, NULL, NULL, NULL, 0,
 'DAY == 34 && FLAG:ms2_selesai',
 'MS3_JALUR',
 'SET_FLAG:ms3_data_hilang=1; SET_FLAG:ms3a_selesai=1; IF:FLAG:ms3_jalur_solo => ADD_STAT:MH:@ms3_mh_solo; IF:FLAG:ms3_jalur_dibantu => ADD_STAT:MH:@ms3_mh_dibantu',
 1),

(1520, 'ST-MS3B: Krisis Tengah (Minggu)', 104, 35, 35, 'Pagi', 'Any',
 0, 0, 0, 100, 0, 100, 0, 0, 0, 0, 0, NULL, NULL, 1, 88, 16950, 0, 0,
 0, 0,
 'BLOCK_START', '', 'ONCE', 0, NULL, NULL, NULL, 0,
 'DAY == 35 && FLAG:ms3a_selesai',
 '',
 'IF:FLAG:ms3_jalur_solo && !FLAG:ms3_ada_ea && FLAG:ms3_n_beat == 1 => SET_FLAG:ms3_hampir_meminta=1; IF:FLAG:ms3_jalur_dibantu && FLAG:ms3_ada_ea => SET_FLAG:ms3_bantu_ea=1; IF:FLAG:ms3_jalur_dibantu && FLAG:ms3_ada_ea => SET_FLAG:ms3_janji_ea=1; IF:FLAG:ms3_jalur_dibantu && FLAG:ms3_ada_ea => ADD_STAT:MH:@ms3_mh_bantu; IF:FLAG:ms3_minta_ym => SET_FLAG:ms3_bantu_ym=1; IF:FLAG:ms3_minta_ym => SET_FLAG:ms3_janji_ym=1; IF:FLAG:ms3_minta_ym => ADD_STAT:MH:@ms3_mh_bantu; IF:FLAG:ms3_minta_lh => SET_FLAG:ms3_bantu_lh=1; IF:FLAG:ms3_minta_lh => SET_FLAG:ms3_janji_lh=1; IF:FLAG:ms3_minta_lh => ADD_STAT:MH:@ms3_mh_bantu; SET_FLAG:ms3_n_bantu=0; IF:FLAG:ms3_bantu_ea || FLAG:ms3_bantu_ym || FLAG:ms3_bantu_lh => SET_FLAG:ms3_n_bantu=1; IF:(FLAG:ms3_bantu_ea && FLAG:ms3_bantu_ym) || (FLAG:ms3_bantu_ea && FLAG:ms3_bantu_lh) || (FLAG:ms3_bantu_ym && FLAG:ms3_bantu_lh) => SET_FLAG:ms3_n_bantu=2; SET_FLAG:ms3b_selesai=1; ADVANCE_TO:Malam',
 1),

(1521, 'ST-MS3C: Krisis Tengah (Senin)', 101, 36, 36, 'Siang', 'Any',
 0, 0, 0, 100, 0, 100, 0, 0, 0, 0, 0, NULL, NULL, 1, 88, 17010, 0, 0,
 0, 0,
 'BLOCK_START', '', 'ONCE', 0, NULL, NULL, NULL, 0,
 'DAY == 36 && FLAG:ms3b_selesai',
 '',
 'IF:FLAG:ms3_n_bantu == 0 => SET_FLAG:ms3_nama_kosong=1; IF:FLAG:ms3_tandai_abu && (FLAG:ms3_n_bantu >= 2 || (FLAG:ms3_n_bantu >= 1 && FLAG:ms3_ada_xb && FLAG:ms3_lapor_jujur)) => SET_FLAG:ms3_hasil_pulih=1; IF:!FLAG:ms3_hasil_pulih && (FLAG:ms3_tandai_abu || (FLAG:ms3_samarkan && (FLAG:ms3_n_bantu >= 2 || (FLAG:ms3_n_bantu >= 1 && FLAG:ms3_ada_xb && FLAG:ms3_lapor_jujur)))) => SET_FLAG:ms3_hasil_sebagian=1; IF:!FLAG:ms3_hasil_pulih && !FLAG:ms3_hasil_sebagian => SET_FLAG:ms3_hasil_goyah=1; IF:FLAG:ms3_bantu_ea && (FLAG:ms3_nama_lengkap || FLAG:ms3_ea_ditambahkan) => ADD_GX:104:@promise_kept_gx; IF:FLAG:ms3_bantu_ea && (FLAG:ms3_nama_lengkap || FLAG:ms3_ea_ditambahkan) => SET_FLAG:ms3_janji_ea_ditepati=1; IF:FLAG:ms3_bantu_ea && (FLAG:ms3_nama_samar || FLAG:ms3_ea_tak_ditulis) => ADD_GX:104:@promise_broken_gx; IF:FLAG:ms3_bantu_ea && (FLAG:ms3_nama_samar || FLAG:ms3_ea_tak_ditulis) => SET_FLAG:ms3_janji_ea_ingkar=1; IF:FLAG:ms3_bantu_ym && (FLAG:ms3_nama_lengkap || FLAG:ms3_nama_kecuali_ea) => ADD_GX:103:@promise_kept_gx; IF:FLAG:ms3_bantu_ym && (FLAG:ms3_nama_lengkap || FLAG:ms3_nama_kecuali_ea) => SET_FLAG:ms3_janji_ym_ditepati=1; IF:FLAG:ms3_bantu_ym && FLAG:ms3_nama_samar => ADD_GX:103:@promise_broken_gx; IF:FLAG:ms3_bantu_ym && FLAG:ms3_nama_samar => SET_FLAG:ms3_janji_ym_ingkar=1; IF:FLAG:ms3_bantu_lh && (FLAG:ms3_nama_lengkap || FLAG:ms3_nama_kecuali_ea) => ADD_GX:102:@promise_kept_gx; IF:FLAG:ms3_bantu_lh && (FLAG:ms3_nama_lengkap || FLAG:ms3_nama_kecuali_ea) => SET_FLAG:ms3_janji_lh_ditepati=1; IF:FLAG:ms3_bantu_lh && FLAG:ms3_nama_samar => ADD_GX:102:@promise_broken_gx; IF:FLAG:ms3_bantu_lh && FLAG:ms3_nama_samar => SET_FLAG:ms3_janji_lh_ingkar=1; SET_FLAG:ms3_selesai=1',
 1);
