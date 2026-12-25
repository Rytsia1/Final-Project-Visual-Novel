-- ============================================================================
-- Event Cerita Hari 4 — DUA WAJAH (v2)
-- Digenerate dari Assets/AgentDocs/day4_dua_wajah_v2.md via Tools/gen_day4_dua_wajah.py
-- Rentang ID: node 12001-12999, option 12001-12999, event_id = 104
-- Idempoten: aman dijalankan berulang kali.
-- ============================================================================

DELETE FROM tbl_dialogue_options WHERE option_id BETWEEN 12001 AND 12999 OR node_id BETWEEN 12001 AND 12999;
DELETE FROM tbl_dialogue_nodes WHERE node_id BETWEEN 12001 AND 12999;

INSERT INTO tbl_dialogue_nodes (
    node_id, dialogue_id, dialogue_code, speaker_name, dialogue_text, character_sprite_path,
    next_dialogue_id, has_options, npc_id, req_language, req_etiquette, priority,
    condition_expr, alt_next_node_id, bg_texture
) VALUES
(12001, 12001, 'D_DAY4_01', '', '', '', 12062, 0, 0, 0, 0, 10, 'FLAG:d4_ditunda', 12063, ''),
(12002, 12002, 'D_DAY4_12002', '', '', '', 12064, 0, 0, 0, 0, 10, 'MH < @brainfog_mh_below', 12065, ''),
(12003, 12003, 'D_DAY4_12003', '', 'Lampu minimarket di depan Gedung C sudah menyala. Dari kejauhan aku melihat dua orang keluar dari pintunya.', '', 12004, 0, 0, 0, 0, 10, '', 0, ''),
(12004, 12004, 'D_DAY4_12004', '', 'Yang satu kukenali dari kuncir dua bergelombangnya, dan dari cara jalannya yang selalu sedikit terlalu cepat. Dia menenteng dua kantong belanja yang kelihatan terlalu berat untuk tangannya.', 'Assets/Character/Edelweiss/Edelweiss.png', 12005, 0, 0, 0, 0, 10, '', 0, ''),
(12005, 12005, 'D_DAY4_12005', '', 'Yang satu lagi lebih tinggi. Rambut merah yang diikat tinggi, pita putih besar, punggung tegak seperti sedang difoto meski tidak ada yang memotret. Di bahunya ada tas kanvas besar, jenis yang dipakai untuk membawa papan lukis.', 'Assets/Character/Yang Mei/Yang Mei.png', 12006, 0, 0, 0, 0, 10, '', 0, ''),
(12006, 12006, 'D_DAY4_12006', '', 'Komposisinya bagus. Dua siluet di depan lampu putih minimarket, satu bergerak, satu diam. Aku tidak mengangkat kamera. Belum sempat.', '', 12007, 0, 0, 0, 0, 10, '', 0, ''),
(12007, 12007, 'D_DAY4_12007', '', 'Edelweiss melihatku duluan.', 'Assets/Character/Edelweiss/Edelweiss.png', 12008, 0, 0, 0, 0, 10, '', 0, ''),
(12008, 12008, 'D_DAY4_12008', '', '', '', 12066, 0, 0, 0, 0, 10, 'FLAG:d0_tolak_canda', 12067, ''),
(12009, 12009, 'D_DAY4_12009', '', 'Dia setengah berlari ke arahku, lalu berhenti, berbalik, dan menyerahkan dua kantong belanjanya ke gadis berambut merah itu tanpa bertanya. Gadis itu menerimanya begitu saja, seperti sudah ratusan kali terjadi.', 'Assets/Character/Edelweiss/Edelweiss.png', 12010, 0, 0, 0, 0, 10, '', 0, ''),
(12010, 12010, 'D_DAY4_12010', '', 'Waktu menjemputku dulu, dia tidak seperti ini. Hari itu dia ramah dengan hati-hati. Sekarang dia ramah seperti orang yang sedang di rumah sendiri.', 'Assets/Character/Edelweiss/Edelweiss.png', 12011, 0, 0, 0, 0, 10, '', 0, ''),
(12011, 12011, 'D_DAY4_12011', '', '', '', 12070, 0, 0, 0, 0, 10, 'FLAG:d4_edelweiss_chat', 12071, ''),
(12012, 12012, 'D_DAY4_12012', '', '', '', 12072, 0, 0, 0, 0, 10, 'FLAG:d0_excited_antusias', 12013, ''),
(12013, 12013, 'D_DAY4_12013', '', '', 'Assets/Character/Edelweiss/Edelweiss.png', 0, 1, 104, 0, 0, 10, '', 0, ''),
(12014, 12014, 'D_DAY4_12014', '', 'Di belakangnya, gadis berambut merah itu masih memegang dua kantong belanja dan tas kanvasnya sendiri, menunggu dengan sabar. Edelweiss sepertinya baru ingat dia ada.', 'Assets/Character/Yang Mei/Yang Mei.png', 12015, 0, 0, 0, 0, 10, '', 0, ''),
(12015, 12015, 'D_DAY4_12015', '', 'Edelweiss menarik lengan gadis itu sampai dia berdiri di sebelahnya.', 'Assets/Character/Edelweiss/Edelweiss.png', 12016, 0, 0, 0, 0, 10, '', 0, ''),
(12016, 12016, 'D_DAY4_12016', 'Edelweiss', '他就是我说的那个印尼交换生。
<size=80%><i>Tā jiù shì wǒ shuō de nàge Yìnní jiāohuànshēng. — "Ini exchange student Indonesia yang kuceritain."</i></size>', 'Assets/Character/Edelweiss/Edelweiss.png', 12017, 0, 104, 0, 0, 10, '', 0, ''),
(12017, 12017, 'D_DAY4_12017', '', 'Lalu dia berbalik padaku, dan suaranya naik satu oktaf.', 'Assets/Character/Edelweiss/Edelweiss.png', 12018, 0, 0, 0, 0, 10, '', 0, ''),
(12018, 12018, 'D_DAY4_12018', 'Edelweiss', 'Dev, ini Yang Mei! Sahabatku. Ranking satu angkatan, tiap semester. Jago piano, jago viola, jago masak, jago lari, jago melukis juga! Bahasa Inggrisnya lancar banget, kayak orang bule. Pokoknya kalau ada lomba apa pun di kampus, tanya dia aja.', 'Assets/Character/Edelweiss/Edelweiss.png', 12019, 0, 104, 0, 0, 10, '', 0, ''),
(12019, 12019, 'D_DAY4_12019', '', 'Gadis itu tersenyum. Senyum yang rapi, tenang, seperti sudah diatur sebelum keluar rumah.', 'Assets/Character/Yang Mei/Yang Mei.png', 12020, 0, 0, 0, 0, 10, '', 0, ''),
(12020, 12020, 'D_DAY4_12020', '', '', '', 12083, 0, 0, 0, 0, 10, 'CE >= @gate_d4_ce', 12084, ''),
(12021, 12021, 'D_DAY4_12021', '', '', 'Assets/Character/Yang Mei/Yang Mei.png', 0, 1, 103, 0, 0, 10, '', 0, ''),
(12022, 12022, 'D_DAY4_12022', '', 'Yang Mei memindahkan kantong belanja ke satu tangan dan mengulurkan tangan yang lain.', 'Assets/Character/Yang Mei/Yang Mei.png', 12023, 0, 0, 0, 0, 10, '', 0, ''),
(12023, 12023, 'D_DAY4_12023', '', '', '', 12111, 0, 0, 0, 0, 10, 'LP >= @gate_d4_lp', 12116, ''),
(12024, 12024, 'D_DAY4_12024', 'Edelweiss', 'Buah merah kecil, asem-manis. Musimnya pas awal musim panas.', 'Assets/Character/Edelweiss/Edelweiss.png', 12025, 0, 104, 0, 0, 10, '', 0, ''),
(12025, 12025, 'D_DAY4_12025', '', '', 'Assets/Character/Yang Mei/Yang Mei.png', 0, 1, 103, 0, 0, 10, '', 0, ''),
(12026, 12026, 'D_DAY4_12026', '', 'Dia mencoba namaku perlahan, seperti mencicipi sesuatu.', 'Assets/Character/Yang Mei/Yang Mei.png', 12027, 0, 0, 0, 0, 10, '', 0, ''),
(12027, 12027, 'D_DAY4_12027', 'Yang Mei', 'Devano…… De… wa… nuo?', 'Assets/Character/Yang Mei/Yang Mei.png', 12028, 0, 103, 0, 0, 10, '', 0, ''),
(12028, 12028, 'D_DAY4_12028', '', 'Edelweiss tertawa keras. Yang Mei meliriknya dengan tatapan yang jelas berarti <i>diam</i>.', 'Assets/Character/Yang Mei/Yang Mei.png', 12029, 0, 0, 0, 0, 10, '', 0, ''),
(12029, 12029, 'D_DAY4_12029', '', '', '', 12141, 0, 0, 0, 0, 10, 'LP >= @gate_d4_lp', 12145, ''),
(12030, 12030, 'D_DAY4_12030', '', '', 'Assets/Character/Yang Mei/Yang Mei.png', 0, 1, 103, 0, 0, 10, '', 0, ''),
(12031, 12031, 'D_DAY4_12031', '', 'Yang Mei memiringkan kepala, memandangku seperti sedang mengukur sesuatu. Seperti pelukis yang melihat kanvas kosong.', 'Assets/Character/Yang Mei/Yang Mei.png', 12032, 0, 0, 0, 0, 10, '', 0, ''),
(12032, 12032, 'D_DAY4_12032', '', '', '', 12163, 0, 0, 0, 0, 10, 'LP >= @gate_d4_lp', 12166, ''),
(12033, 12033, 'D_DAY4_12033', '', 'Di sebelahnya, Edelweiss tersenyum. Tapi ada sesuatu yang tertahan di wajahnya, seperti dia sendiri tidak menyangka tawaran itu.', 'Assets/Character/Edelweiss/Edelweiss.png', 12034, 0, 0, 0, 0, 10, '', 0, ''),
(12034, 12034, 'D_DAY4_12034', '', '', 'Assets/Character/Yang Mei/Yang Mei.png', 0, 1, 103, 0, 0, 10, '', 0, ''),
(12035, 12035, 'D_DAY4_12035', '', '', '', 12191, 0, 0, 0, 0, 10, 'FLAG:d4_nama_terima_langsung || FLAG:d4_nama_terima_kedua', 12192, ''),
(12036, 12036, 'D_DAY4_12036', '', 'Edelweiss mengambil kembali satu kantong dari tangan Yang Mei, lalu menyenggolnya dengan siku.', 'Assets/Character/Edelweiss/Edelweiss.png', 12037, 0, 0, 0, 0, 10, '', 0, ''),
(12037, 12037, 'D_DAY4_12037', 'Edelweiss', 'Eh, Dev, tahu nggak. Mei lagi belajar bahasa Indonesia, lho. Kemarin dia mau bilang terima kasih ke aku, yang keluar malah ''terima kasur''.', 'Assets/Character/Edelweiss/Edelweiss.png', 12038, 0, 104, 0, 0, 10, '', 0, ''),
(12038, 12038, 'D_DAY4_12038', '', 'Yang Mei mungkin tidak mengerti seluruh kalimatnya. Tapi dia jelas mengerti dua kata terakhir.', 'Assets/Character/Yang Mei/Yang Mei.png', 12039, 0, 0, 0, 0, 10, '', 0, ''),
(12039, 12039, 'D_DAY4_12039', 'Yang Mei', 'Wei!', 'Assets/Character/Yang Mei/Yang Mei.png', 12040, 0, 103, 0, 0, 10, '', 0, ''),
(12040, 12040, 'D_DAY4_12040', '', 'Dia mencubit lengan Edelweiss, lalu memasang suara tinggi dan cempreng, menirukan gaya bicara sahabatnya dengan sangat mirip:', 'Assets/Character/Yang Mei/Yang Mei.png', 12041, 0, 0, 0, 0, 10, '', 0, ''),
(12041, 12041, 'D_DAY4_12041', 'Yang Mei', 'Ih, Mei! Kasur itu tempat tidur!', 'Assets/Character/Yang Mei/Yang Mei.png', 12042, 0, 103, 0, 0, 10, '', 0, ''),
(12042, 12042, 'D_DAY4_12042', '', 'Edelweiss tertawa sampai membungkuk. Yang Mei ikut tertawa, kepalanya terlempar ke belakang, pita putihnya miring, satu tangan memegangi perut. Tidak ada yang rapi dari tawa itu sama sekali.', 'Assets/Character/Yang Mei/Yang Mei.png', 12043, 0, 0, 0, 0, 10, '', 0, ''),
(12043, 12043, 'D_DAY4_12043', '', 'Lalu matanya bertemu mataku.', 'Assets/Character/Yang Mei/Yang Mei.png', 12044, 0, 0, 0, 0, 10, '', 0, ''),
(12044, 12044, 'D_DAY4_12044', '', 'Dalam satu detik, punggungnya kembali tegak. Tangannya merapikan pita. Senyumnya kembali ke posisi semula, tenang dan tertata, seperti tidak pernah ke mana-mana.', 'Assets/Character/Yang Mei/Yang Mei.png', 12045, 0, 0, 0, 0, 10, '', 0, ''),
(12045, 12045, 'D_DAY4_12045', '', 'Tapi aku sudah melihatnya. Dan mataku, yang sejak awal bekerja sendiri, sudah tahu: <i>momen tadi</i> itulah yang seharusnya dipotret. Bukan wajah yang sekarang.', 'Assets/Character/Yang Mei/Yang Mei.png', 12046, 0, 0, 0, 0, 10, '', 0, ''),
(12046, 12046, 'D_DAY4_12046', '', 'Langit sudah gelap. Lampu minimarket terasa lebih terang sekarang.', '', 12047, 0, 0, 0, 0, 10, '', 0, ''),
(12047, 12047, 'D_DAY4_12047', 'Edelweiss', 'Udah ah, es krimnya meleleh beneran nanti.', 'Assets/Character/Edelweiss/Edelweiss.png', 12048, 0, 104, 0, 0, 10, '', 0, ''),
(12048, 12048, 'D_DAY4_12048', '', 'Dia mulai melangkah, lalu berhenti dan berbalik.', 'Assets/Character/Edelweiss/Edelweiss.png', 12049, 0, 0, 0, 0, 10, '', 0, ''),
(12049, 12049, 'D_DAY4_12049', 'Edelweiss', 'Spot fotonya Sabtu, ya! Janji! Kali ini beneran!', 'Assets/Character/Edelweiss/Edelweiss.png', 12050, 0, 104, 0, 0, 10, '', 0, ''),
(12050, 12050, 'D_DAY4_12050', '', '', '', 12193, 0, 0, 0, 0, 10, 'LP >= @gate_d4_lp', 12195, ''),
(12051, 12051, 'D_DAY4_12051', '', 'Dia mengangguk kecil padaku. Sopan. Tapi sudut bibirnya masih sedikit naik, sisa dari tadi.', 'Assets/Character/Yang Mei/Yang Mei.png', 12052, 0, 0, 0, 0, 10, '', 0, ''),
(12052, 12052, 'D_DAY4_12052', '', 'Edelweiss sudah hampir berbalik ketika matanya jatuh ke tanganku. Ke plester baru di jari tengahku.', 'Assets/Character/Edelweiss/Edelweiss.png', 12053, 0, 0, 0, 0, 10, '', 0, ''),
(12053, 12053, 'D_DAY4_12053', '', 'Mulutnya terbuka sedikit.', 'Assets/Character/Edelweiss/Edelweiss.png', 12054, 0, 0, 0, 0, 10, '', 0, ''),
(12054, 12054, 'D_DAY4_12054', '', 'Lalu menutup lagi.', 'Assets/Character/Edelweiss/Edelweiss.png', 12055, 0, 0, 0, 0, 10, '', 0, ''),
(12055, 12055, 'D_DAY4_12055', 'Edelweiss', '…Dadah!', 'Assets/Character/Edelweiss/Edelweiss.png', 12056, 0, 104, 0, 0, 10, '', 0, ''),
(12056, 12056, 'D_DAY4_12056', '', 'Dia menarik lengan Yang Mei dan berjalan pergi dengan langkah cepatnya yang biasa.', '', 12057, 0, 0, 0, 0, 10, '', 0, ''),
(12057, 12057, 'D_DAY4_12057', '', 'Aku berdiri di depan minimarket lebih lama dari yang perlu.', '', 12058, 0, 0, 0, 0, 10, '', 0, ''),
(12058, 12058, 'D_DAY4_12058', '', '', '', 12196, 0, 0, 0, 0, 10, 'FLAG:d4_nama_terima_langsung || FLAG:d4_nama_terima_kedua', 12197, ''),
(12059, 12059, 'D_DAY4_12059', '', 'Aku melihat plester di jariku. Kutempel sendiri, dengan satu tangan. Seperti biasa.', '', 12060, 0, 0, 0, 0, 10, '', 0, ''),
(12060, 12060, 'D_DAY4_12060', '', 'Kenapa dia tidak menawarkan apa-apa kali ini?', '', 12061, 0, 0, 0, 0, 10, '', 0, ''),
(12061, 12061, 'D_DAY4_12061', '', 'Aku tahu jawabannya. Aku cuma tidak mau mengatakannya, bahkan di kepalaku sendiri.', '', 0, 0, 0, 0, 0, 10, '', 0, ''),
(12062, 12062, 'D_DAY4_12062', '', 'Kemarin aku tidak keluar kamar sama sekali. Tubuhku menolak bangun, dan aku tidak punya cukup tenaga untuk membantahnya. Sore ini aku memaksakan diri keluar membeli makan. Jari tengahku berdenyut di balik plester baru. Laci meja asrama menjepitnya tadi pagi, waktu aku mencari sesuatu yang bisa dimakan.', '', 12002, 0, 0, 0, 0, 10, '', 0, ''),
(12063, 12063, 'D_DAY4_12063', '', 'Langit sudah berwarna oranye kotor waktu aku keluar dari gedung lab. Jari tengahku berdenyut di balik plester baru. Pintu lab tadi siang menutup sendiri tepat saat tanganku masih di kusennya. Tiga orang di ruangan itu, dan pintunya memilih jariku.', '', 12002, 0, 0, 0, 0, 10, '', 0, ''),
(12064, 12064, 'D_DAY4_12064', '', 'Kepalaku terasa seperti diisi kapas basah. Aku lupa rasanya bangun tanpa alarm. Aku berjalan mengikuti kaki, bukan arah.', '', 12003, 0, 0, 0, 0, 10, '', 0, ''),
(12065, 12065, 'D_DAY4_12065', '', 'Capek, tapi jenis capek yang wajar. Jenis capek yang hilang setelah mie instan dan tidur delapan jam.', '', 12003, 0, 0, 0, 0, 10, '', 0, ''),
(12066, 12066, 'D_DAY4_12066', 'Edelweiss', 'Eh! Pak Apoteker!', 'Assets/Character/Edelweiss/Edelweiss.png', 12009, 0, 104, 0, 0, 10, '', 0, ''),
(12067, 12067, 'D_DAY4_12067', '', '', '', 12068, 0, 0, 0, 0, 10, 'FLAG:d0_sapa_formal && !FLAG:d0_tolak_canda', 12069, ''),
(12068, 12068, 'D_DAY4_12068', 'Edelweiss', '(memasang suara berat yang dibuat-buat) Devano Baskara Pratama, peserta program pertukaran!', 'Assets/Character/Edelweiss/Edelweiss.png', 12009, 0, 104, 0, 0, 10, '', 0, ''),
(12069, 12069, 'D_DAY4_12069', 'Edelweiss', 'DEVANO!', 'Assets/Character/Edelweiss/Edelweiss.png', 12009, 0, 104, 0, 0, 10, '', 0, ''),
(12070, 12070, 'D_DAY4_12070', 'Edelweiss', 'Akhirnya ketemu juga! Chat doang nggak cukup, tahu. Mukamu aja aku udah lupa.', 'Assets/Character/Edelweiss/Edelweiss.png', 12012, 0, 104, 0, 0, 10, '', 0, ''),
(12071, 12071, 'D_DAY4_12071', 'Edelweiss', 'Kamu ke mana aja? Nggak kelihatan, chat juga nggak. Kukira kamu udah pulang ke Indonesia!', 'Assets/Character/Edelweiss/Edelweiss.png', 12012, 0, 104, 0, 0, 10, '', 0, ''),
(12072, 12072, 'D_DAY4_12072', 'Edelweiss', 'Katanya punya daftar tempat foto. Udah berapa yang dicoret?', 'Assets/Character/Edelweiss/Edelweiss.png', 12013, 0, 104, 0, 0, 10, '', 0, ''),
(12073, 12073, 'D_DAY4_12073', 'Devano', 'Kelas. Tiap hari kelas, pulang, tidur.', '', 12074, 0, 0, 0, 0, 10, '', 0, ''),
(12074, 12074, 'D_DAY4_12074', 'Edelweiss', 'Ih, kayak mahasiswa beneran.', 'Assets/Character/Edelweiss/Edelweiss.png', 12075, 0, 104, 0, 0, 10, '', 0, ''),
(12075, 12075, 'D_DAY4_12075', '', 'Dia menepuk bahuku dua kali, seperti guru TK memuji muridnya.', 'Assets/Character/Edelweiss/Edelweiss.png', 12014, 0, 0, 0, 0, 10, '', 0, ''),
(12076, 12076, 'D_DAY4_12076', 'Devano', 'Nyari spot foto sendiri. Soalnya ada yang janji mau nunjukin, tapi nggak muncul-muncul.', '', 12077, 0, 0, 0, 0, 10, '', 0, ''),
(12077, 12077, 'D_DAY4_12077', 'Edelweiss', 'Heh! Aku yang nggak muncul? Kamu yang nggak pernah keluar kamar!', 'Assets/Character/Edelweiss/Edelweiss.png', 12078, 0, 104, 0, 0, 10, '', 0, ''),
(12078, 12078, 'D_DAY4_12078', '', 'Dia menunjuk dadaku dengan telunjuk. Nada bossy-nya keluar penuh, dan kali ini dia tidak menariknya kembali.', 'Assets/Character/Edelweiss/Edelweiss.png', 12014, 0, 0, 0, 0, 10, '', 0, ''),
(12079, 12079, 'D_DAY4_12079', 'Devano', 'Kamu sendiri ke mana aja?', '', 12080, 0, 0, 0, 0, 10, '', 0, ''),
(12080, 12080, 'D_DAY4_12080', 'Edelweiss', 'Deadline. Tiga. Barengan.', 'Assets/Character/Edelweiss/Edelweiss.png', 12081, 0, 104, 0, 0, 10, '', 0, ''),
(12081, 12081, 'D_DAY4_12081', '', 'Untuk sedetik bahunya turun, dan aku melihat lingkar tipis di bawah matanya. Lalu dia mengangkat dagu lagi.', 'Assets/Character/Edelweiss/Edelweiss.png', 12082, 0, 0, 0, 0, 10, '', 0, ''),
(12082, 12082, 'D_DAY4_12082', 'Edelweiss', 'Tapi udah beres semua dong!', 'Assets/Character/Edelweiss/Edelweiss.png', 12014, 0, 104, 0, 0, 10, '', 0, ''),
(12083, 12083, 'D_DAY4_12083', '', 'Tapi bahunya naik sedikit setiap kali Edelweiss menyebut kata "jago". Tangannya mengeratkan pegangan di tali tas kanvas. Dia tersenyum seperti orang yang sedang menunggu sesuatu cepat selesai.', 'Assets/Character/Yang Mei/Yang Mei.png', 12021, 0, 0, 0, 0, 10, '', 0, ''),
(12084, 12084, 'D_DAY4_12084', '', 'Sempurna, persis seperti kata Edelweiss. Sulit membayangkan orang seperti dia pernah salah tingkah.', 'Assets/Character/Yang Mei/Yang Mei.png', 12021, 0, 0, 0, 0, 10, '', 0, ''),
(12085, 12085, 'D_DAY4_12085', 'Devano', 'Serius ranking satu tiap semester? Keren banget!', '', 12086, 0, 0, 0, 0, 10, '', 0, ''),
(12086, 12086, 'D_DAY4_12086', '', '', '', 12091, 0, 0, 0, 0, 10, 'LP >= @gate_d4_lp', 12087, ''),
(12087, 12087, 'D_DAY4_12087', '', 'Senyum Yang Mei bertahan, tapi jadi sedikit lebih kaku di ujungnya. Dia menggeleng cepat.', 'Assets/Character/Yang Mei/Yang Mei.png', 12088, 0, 0, 0, 0, 10, '', 0, ''),
(12088, 12088, 'D_DAY4_12088', 'Yang Mei', '没有没有。
<size=80%><i>Méiyǒu méiyǒu. — "Nggak, nggak."</i></size>
She is exaggerating. Really.', 'Assets/Character/Yang Mei/Yang Mei.png', 12089, 0, 103, 0, 0, 10, '', 0, ''),
(12089, 12089, 'D_DAY4_12089', 'Edelweiss', 'Nggak lebay! Dia juga pernah—', 'Assets/Character/Edelweiss/Edelweiss.png', 12090, 0, 104, 0, 0, 10, '', 0, ''),
(12090, 12090, 'D_DAY4_12090', '', 'Yang Mei menaruh tangan di lengan Edelweiss. Pelan, tapi cukup. Edelweiss berhenti.', 'Assets/Character/Yang Mei/Yang Mei.png', 12022, 0, 0, 0, 0, 10, '', 0, ''),
(12091, 12091, 'D_DAY4_12091', '', 'Aku menambahkan satu-satunya pujian Mandarin yang kuhafal dari aplikasi:', 'Assets/Character/Yang Mei/Yang Mei.png', 12092, 0, 0, 0, 0, 10, '', 0, ''),
(12092, 12092, 'D_DAY4_12092', 'Devano', '好厉害！
<size=80%><i>Hǎo lìhai! — "Hebat!"</i></size>', '', 12087, 0, 0, 0, 0, 10, '', 0, ''),
(12093, 12093, 'D_DAY4_12093', 'Devano', 'Kamu ngenalin dia kayak lagi jualan.', '', 12094, 0, 0, 0, 0, 10, '', 0, ''),
(12094, 12094, 'D_DAY4_12094', 'Edelweiss', 'Apaan sih!', 'Assets/Character/Edelweiss/Edelweiss.png', 12095, 0, 104, 0, 0, 10, '', 0, ''),
(12095, 12095, 'D_DAY4_12095', '', 'Dia memukul lenganku, lalu menoleh ke Yang Mei dan menerjemahkan dengan nada protes:', 'Assets/Character/Edelweiss/Edelweiss.png', 12096, 0, 0, 0, 0, 10, '', 0, ''),
(12096, 12096, 'D_DAY4_12096', 'Edelweiss', '他说我像在卖东西！
<size=80%><i>Tā shuō wǒ xiàng zài mài dōngxi! — "Katanya aku kayak lagi jualan!"</i></size>', 'Assets/Character/Edelweiss/Edelweiss.png', 12097, 0, 104, 0, 0, 10, '', 0, ''),
(12097, 12097, 'D_DAY4_12097', '', 'Yang Mei menutup mulut dengan punggung tangan. Matanya menyipit. Dia menahan tawa, dan untuk sesaat bahunya turun.', 'Assets/Character/Yang Mei/Yang Mei.png', 12022, 0, 0, 0, 0, 10, '', 0, ''),
(12098, 12098, 'D_DAY4_12098', '', '', '', 12101, 0, 0, 0, 0, 10, 'LP >= @gate_d4_lp', 12103, ''),
(12099, 12099, 'D_DAY4_12099', '', 'Yang Mei mengangguk sopan. Tangannya di tali tas sedikit mengendur.', 'Assets/Character/Yang Mei/Yang Mei.png', 12100, 0, 0, 0, 0, 10, '', 0, ''),
(12100, 12100, 'D_DAY4_12100', '', '', '', 12104, 0, 0, 0, 0, 10, 'LP >= @gate_d4_lp', 12105, ''),
(12101, 12101, 'D_DAY4_12101', 'Devano', '你好，我叫 Devano。
<size=80%><i>Nǐ hǎo, wǒ jiào Devano. — "Halo, namaku Devano."</i></size>', '', 12102, 0, 0, 0, 0, 10, '', 0, ''),
(12102, 12102, 'D_DAY4_12102', '', 'Kalimat pertama di aplikasiku. Aku sudah mengulangnya sampai bosan di kamar.', 'Assets/Character/Yang Mei/Yang Mei.png', 12099, 0, 0, 0, 0, 10, '', 0, ''),
(12103, 12103, 'D_DAY4_12103', 'Devano', 'Hi. I''m Devano.', '', 12099, 0, 0, 0, 0, 10, '', 0, ''),
(12104, 12104, 'D_DAY4_12104', 'Yang Mei', '你好！
<size=80%><i>Nǐ hǎo! — "Halo!"</i></size>', 'Assets/Character/Yang Mei/Yang Mei.png', 12022, 0, 103, 0, 0, 10, '', 0, ''),
(12105, 12105, 'D_DAY4_12105', 'Yang Mei', 'Nice to meet you, Devano.', 'Assets/Character/Yang Mei/Yang Mei.png', 12022, 0, 103, 0, 0, 10, '', 0, ''),
(12106, 12106, 'D_DAY4_12106', '', '', '', 12110, 0, 0, 0, 0, 10, 'LP >= @gate_d4_lp', 12107, ''),
(12107, 12107, 'D_DAY4_12107', 'Devano', 'Do you paint?', '', 12108, 0, 0, 0, 0, 10, '', 0, ''),
(12108, 12108, 'D_DAY4_12108', '', 'Mata Yang Mei bergerak ke tasnya sendiri, lalu kembali padaku. Ada yang berubah di wajahnya. Senyumnya tidak lagi diatur.', 'Assets/Character/Yang Mei/Yang Mei.png', 12109, 0, 0, 0, 0, 10, '', 0, ''),
(12109, 12109, 'D_DAY4_12109', 'Yang Mei', 'Yes. I just came back from the studio.', 'Assets/Character/Yang Mei/Yang Mei.png', 12022, 0, 103, 0, 0, 10, '', 0, ''),
(12110, 12110, 'D_DAY4_12110', '', 'Kata Mandarin untuk <i>melukis</i> belum ada di daftar hafalanku, jadi aku memakai bahasa Inggris.', 'Assets/Character/Yang Mei/Yang Mei.png', 12107, 0, 0, 0, 0, 10, '', 0, ''),
(12111, 12111, 'D_DAY4_12111', 'Yang Mei', '你好。我……叫……杨梅。
<size=80%><i>Nǐ hǎo. Wǒ… jiào… Yáng Méi. — "Halo. Namaku… Yang Mei."</i></size>', 'Assets/Character/Yang Mei/Yang Mei.png', 12112, 0, 103, 0, 0, 10, '', 0, ''),
(12112, 12112, 'D_DAY4_12112', '', 'Dia mengucapkannya pelan, dengan jeda di antara kata. Kata-kata itu ada di halaman pertama aplikasiku, dan aku menangkap semuanya.', 'Assets/Character/Yang Mei/Yang Mei.png', 12113, 0, 0, 0, 0, 10, '', 0, ''),
(12113, 12113, 'D_DAY4_12113', '', 'Baru untuk kalimat berikutnya dia pindah ke bahasa Inggris.', 'Assets/Character/Yang Mei/Yang Mei.png', 12114, 0, 0, 0, 0, 10, '', 0, ''),
(12114, 12114, 'D_DAY4_12114', 'Yang Mei', 'Like the fruit, <i>yangmei</i>. Chinese bayberry.', 'Assets/Character/Yang Mei/Yang Mei.png', 12115, 0, 103, 0, 0, 10, '', 0, ''),
(12115, 12115, 'D_DAY4_12115', '', 'Kata Edelweiss tadi, bahasa Inggrisnya lancar. Dia bisa saja memakai bahasa Inggris sejak awal. Tapi kalimat pertama sengaja dia berikan dalam Mandarin yang bisa kupahami, lalu dia menungguku.', 'Assets/Character/Yang Mei/Yang Mei.png', 12024, 0, 0, 0, 0, 10, '', 0, ''),
(12116, 12116, 'D_DAY4_12116', 'Yang Mei', 'Hi. I''m Yang Mei. Like the fruit, <i>yangmei</i>. Chinese bayberry.', 'Assets/Character/Yang Mei/Yang Mei.png', 12117, 0, 103, 0, 0, 10, '', 0, ''),
(12117, 12117, 'D_DAY4_12117', '', 'Bahasa Inggrisnya rapi. Setiap kata di tempatnya, tanpa ragu, seperti sudah disusun sebelum keluar dari mulutnya. Lebih rapi dari punyaku.', 'Assets/Character/Yang Mei/Yang Mei.png', 12024, 0, 0, 0, 0, 10, '', 0, ''),
(12118, 12118, 'D_DAY4_12118', 'Devano', 'So if I forget your name, I just remember the fruit?', '', 12119, 0, 0, 0, 0, 10, '', 0, ''),
(12119, 12119, 'D_DAY4_12119', '', 'Aku mengatakannya pelan, dengan senyum. Dia sendiri yang membuka pintunya; aku cuma ikut masuk.', 'Assets/Character/Yang Mei/Yang Mei.png', 12120, 0, 0, 0, 0, 10, '', 0, ''),
(12120, 12120, 'D_DAY4_12120', 'Yang Mei', '对！
<size=80%><i>Duì! — "Betul!"</i></size>
That is how most people remember it.', 'Assets/Character/Yang Mei/Yang Mei.png', 12121, 0, 103, 0, 0, 10, '', 0, ''),
(12121, 12121, 'D_DAY4_12121', '', 'Dia tertawa kecil. Tawa sungguhan, bukan sopan santun.', 'Assets/Character/Yang Mei/Yang Mei.png', 12026, 0, 0, 0, 0, 10, '', 0, ''),
(12122, 12122, 'D_DAY4_12122', 'Devano', 'Like a fruit? That''s a funny name.', '', 12123, 0, 0, 0, 0, 10, '', 0, ''),
(12123, 12123, 'D_DAY4_12123', '', 'Tawaku keluar sedikit lebih panjang dari yang seharusnya. Aku tidak bermaksud apa-apa.', 'Assets/Character/Yang Mei/Yang Mei.png', 12124, 0, 0, 0, 0, 10, '', 0, ''),
(12124, 12124, 'D_DAY4_12124', 'Yang Mei', '…Yes. People say that a lot.', 'Assets/Character/Yang Mei/Yang Mei.png', 12125, 0, 103, 0, 0, 10, '', 0, ''),
(12125, 12125, 'D_DAY4_12125', '', 'Senyumnya tetap di tempat, tapi suaranya datar. Edelweiss melirikku sekilas.', 'Assets/Character/Yang Mei/Yang Mei.png', 12026, 0, 0, 0, 0, 10, '', 0, ''),
(12126, 12126, 'D_DAY4_12126', 'Devano', 'Why did your parents choose that name?', '', 12127, 0, 0, 0, 0, 10, '', 0, ''),
(12127, 12127, 'D_DAY4_12127', '', 'Yang Mei kelihatan sedikit kaget ditanya. Lalu wajahnya melunak.', 'Assets/Character/Yang Mei/Yang Mei.png', 12128, 0, 0, 0, 0, 10, '', 0, ''),
(12128, 12128, 'D_DAY4_12128', '', '', '', 12131, 0, 0, 0, 0, 10, 'LP >= @gate_d4_lp', 12129, ''),
(12129, 12129, 'D_DAY4_12129', 'Yang Mei', 'My grandmother has a yangmei tree in her yard. My father said that when I was born, it was the only thing he could think of.', 'Assets/Character/Yang Mei/Yang Mei.png', 12130, 0, 103, 0, 0, 10, '', 0, ''),
(12130, 12130, 'D_DAY4_12130', 'Edelweiss', 'Aku baru tahu ceritanya, lho. Dua tahun temenan.', 'Assets/Character/Edelweiss/Edelweiss.png', 12026, 0, 104, 0, 0, 10, '', 0, ''),
(12131, 12131, 'D_DAY4_12131', '', 'Untuk cerita ini dia langsung memakai bahasa Inggris. Terlalu panjang untuk halaman pertama aplikasiku.', 'Assets/Character/Yang Mei/Yang Mei.png', 12129, 0, 0, 0, 0, 10, '', 0, ''),
(12132, 12132, 'D_DAY4_12132', 'Devano', 'Yáng Méi.', '', 12133, 0, 0, 0, 0, 10, '', 0, ''),
(12133, 12133, 'D_DAY4_12133', '', 'Dua nada naik. Latihan nada adalah bab yang paling sering kuulang di aplikasi. Yang Mei mengangkat alis, lalu mengangguk.', 'Assets/Character/Yang Mei/Yang Mei.png', 12134, 0, 0, 0, 0, 10, '', 0, ''),
(12134, 12134, 'D_DAY4_12134', 'Yang Mei', '对！很好！
<size=80%><i>Duì! Hěn hǎo! — "Betul! Bagus!"</i></size>', 'Assets/Character/Yang Mei/Yang Mei.png', 12026, 0, 103, 0, 0, 10, '', 0, ''),
(12135, 12135, 'D_DAY4_12135', 'Devano', 'Yāng… Mèi?', '', 12136, 0, 0, 0, 0, 10, '', 0, ''),
(12136, 12136, 'D_DAY4_12136', '', 'Edelweiss cekikikan di balik tangannya. Yang Mei tidak ikut tertawa. Dia mengulang pelan, menggambar dua garis naik di udara dengan jarinya.', 'Assets/Character/Yang Mei/Yang Mei.png', 12137, 0, 0, 0, 0, 10, '', 0, ''),
(12137, 12137, 'D_DAY4_12137', 'Yang Mei', 'Yáng. Méi. Both are second tone. Like you are asking a question.', 'Assets/Character/Yang Mei/Yang Mei.png', 12138, 0, 103, 0, 0, 10, '', 0, ''),
(12138, 12138, 'D_DAY4_12138', 'Devano', 'Yáng… Méi.', '', 12139, 0, 0, 0, 0, 10, '', 0, ''),
(12139, 12139, 'D_DAY4_12139', 'Yang Mei', 'There you go!', 'Assets/Character/Yang Mei/Yang Mei.png', 12140, 0, 103, 0, 0, 10, '', 0, ''),
(12140, 12140, 'D_DAY4_12140', '', 'Yang malu di sini aku, bukan dia. Rasanya tidak terlalu buruk.', 'Assets/Character/Yang Mei/Yang Mei.png', 12026, 0, 0, 0, 0, 10, '', 0, ''),
(12141, 12141, 'D_DAY4_12141', '', 'Selama perkenalan tadi aku sudah memakai lebih banyak Mandarin daripada yang kupakai tiga hari terakhir digabung. Yang Mei tampaknya memperhatikan.', 'Assets/Character/Yang Mei/Yang Mei.png', 12142, 0, 0, 0, 0, 10, '', 0, ''),
(12142, 12142, 'D_DAY4_12142', 'Yang Mei', '你的中文很好！
<size=80%><i>Nǐ de Zhōngwén hěn hǎo! — "Mandarinmu bagus!"</i></size>', 'Assets/Character/Yang Mei/Yang Mei.png', 12143, 0, 103, 0, 0, 10, '', 0, ''),
(12143, 12143, 'D_DAY4_12143', '', '', '', 12144, 0, 0, 0, 0, 10, 'CE >= @gate_d4_ce', 12030, ''),
(12144, 12144, 'D_DAY4_12144', '', 'Aku baru mengucapkan tiga kalimat, dan semuanya dari halaman pertama aplikasi. Entah kenapa aku curiga semua orang asing yang bisa bilang <i>nǐ hǎo</i> pernah mendengar kalimat ini.', 'Assets/Character/Yang Mei/Yang Mei.png', 12030, 0, 0, 0, 0, 10, '', 0, ''),
(12145, 12145, 'D_DAY4_12145', 'Edelweiss', '梅，他是摄影师哦，走到哪儿都带着相机。
<size=80%><i>Méi, tā shì shèyǐngshī o, zǒu dào nǎr dōu dàizhe xiàngjī. — "Mei, dia fotografer lho, bawa kamera ke mana-mana."</i></size>', 'Assets/Character/Edelweiss/Edelweiss.png', 12146, 0, 104, 0, 0, 10, '', 0, ''),
(12146, 12146, 'D_DAY4_12146', 'Yang Mei', 'Really? A photographer? That is amazing.', 'Assets/Character/Yang Mei/Yang Mei.png', 12030, 0, 103, 0, 0, 10, '', 0, ''),
(12147, 12147, 'D_DAY4_12147', '', '', '', 12149, 0, 0, 0, 0, 10, 'LP >= @gate_d4_lp', 12150, ''),
(12148, 12148, 'D_DAY4_12148', '', 'Yang Mei mengangguk. Wajar, ringan, tidak ada yang aneh.', 'Assets/Character/Yang Mei/Yang Mei.png', 12031, 0, 0, 0, 0, 10, '', 0, ''),
(12149, 12149, 'D_DAY4_12149', 'Devano', '谢谢！
<size=80%><i>Xièxie! — "Makasih!"</i></size>', '', 12148, 0, 0, 0, 0, 10, '', 0, ''),
(12150, 12150, 'D_DAY4_12150', 'Devano', 'Thanks.', '', 12148, 0, 0, 0, 0, 10, '', 0, ''),
(12151, 12151, 'D_DAY4_12151', '', '', '', 12152, 0, 0, 0, 0, 10, 'LP >= @gate_d4_lp', 12157, ''),
(12152, 12152, 'D_DAY4_12152', 'Devano', '哪里哪里。
<size=80%><i>Nǎlǐ nǎlǐ. — "Ah, nggak juga."</i></size>', '', 12153, 0, 0, 0, 0, 10, '', 0, ''),
(12153, 12153, 'D_DAY4_12153', '', 'Ungkapan itu ada di bab "Sopan Santun" di aplikasi. Aku tidak pernah menyangka akan memakainya secepat ini.', 'Assets/Character/Yang Mei/Yang Mei.png', 12154, 0, 0, 0, 0, 10, '', 0, ''),
(12154, 12154, 'D_DAY4_12154', '', 'Yang Mei berkedip. Lalu tertawa, sungguhan. Edelweiss menatapku seperti aku baru saja menumbuhkan kepala kedua.', 'Assets/Character/Yang Mei/Yang Mei.png', 12155, 0, 0, 0, 0, 10, '', 0, ''),
(12155, 12155, 'D_DAY4_12155', 'Edelweiss', 'Kamu ngomong kayak buku pelajaran!', 'Assets/Character/Edelweiss/Edelweiss.png', 12156, 0, 104, 0, 0, 10, '', 0, ''),
(12156, 12156, 'D_DAY4_12156', 'Yang Mei', '(masih tertawa) Very polite!', 'Assets/Character/Yang Mei/Yang Mei.png', 12031, 0, 103, 0, 0, 10, '', 0, ''),
(12157, 12157, 'D_DAY4_12157', 'Devano', 'I''m still an amateur. I just like it.', '', 12158, 0, 0, 0, 0, 10, '', 0, ''),
(12158, 12158, 'D_DAY4_12158', '', 'Yang Mei tersenyum, kali ini sampai ke matanya, dan mengangguk pelan seperti sedang menyetujui sesuatu.', 'Assets/Character/Yang Mei/Yang Mei.png', 12031, 0, 0, 0, 0, 10, '', 0, ''),
(12159, 12159, 'D_DAY4_12159', '', '', '', 12161, 0, 0, 0, 0, 10, 'LP >= @gate_d4_lp', 12162, ''),
(12160, 12160, 'D_DAY4_12160', '', 'Yang Mei mengangguk dengan senyum sopan. Tidak ada yang salah. Tapi juga tidak ada yang terbuka.', 'Assets/Character/Yang Mei/Yang Mei.png', 12031, 0, 0, 0, 0, 10, '', 0, ''),
(12161, 12161, 'D_DAY4_12161', 'Devano', '对！我……每天……学。
<size=80%><i>Duì! Wǒ… měitiān… xué. — "Iya! Aku… tiap hari… belajar."</i></size>', '', 12160, 0, 0, 0, 0, 10, '', 0, ''),
(12162, 12162, 'D_DAY4_12162', 'Devano', 'Yeah, I''ve been shooting since junior high.', '', 12160, 0, 0, 0, 0, 10, '', 0, ''),
(12163, 12163, 'D_DAY4_12163', 'Yang Mei', '中文名字……
<size=80%><i>Zhōngwén míngzi… — "Nama Mandarin…"</i></size>', 'Assets/Character/Yang Mei/Yang Mei.png', 12164, 0, 103, 0, 0, 10, '', 0, ''),
(12164, 12164, 'D_DAY4_12164', '', 'Aku menangkap <i>míngzi</i>. Nama. Dia mencari kata berikutnya, lalu menyerah dan tersenyum.', 'Assets/Character/Yang Mei/Yang Mei.png', 12165, 0, 0, 0, 0, 10, '', 0, ''),
(12165, 12165, 'D_DAY4_12165', 'Yang Mei', 'Would you like a Chinese name? I could think of one for you.', 'Assets/Character/Yang Mei/Yang Mei.png', 12033, 0, 103, 0, 0, 10, '', 0, ''),
(12166, 12166, 'D_DAY4_12166', 'Yang Mei', 'Would you like a Chinese name? I could think of one for you.', 'Assets/Character/Yang Mei/Yang Mei.png', 12033, 0, 103, 0, 0, 10, '', 0, ''),
(12167, 12167, 'D_DAY4_12167', '', '', '', 12169, 0, 0, 0, 0, 10, 'LP >= @gate_d4_lp', 12170, ''),
(12168, 12168, 'D_DAY4_12168', 'Yang Mei', 'Okay. I will give it proper thought.', 'Assets/Character/Yang Mei/Yang Mei.png', 12035, 0, 103, 0, 0, 10, '', 0, ''),
(12169, 12169, 'D_DAY4_12169', 'Devano', '好！谢谢！
<size=80%><i>Hǎo! Xièxie! — "Boleh! Makasih!"</i></size>', '', 12168, 0, 0, 0, 0, 10, '', 0, ''),
(12170, 12170, 'D_DAY4_12170', 'Devano', 'Sure! Thank you.', '', 12168, 0, 0, 0, 0, 10, '', 0, ''),
(12171, 12171, 'D_DAY4_12171', '', '', '', 12176, 0, 0, 0, 0, 10, 'LP >= @gate_d4_lp', 12177, ''),
(12172, 12172, 'D_DAY4_12172', '', 'Yang Mei menggeleng, seperti sudah menduga jawaban itu.', 'Assets/Character/Yang Mei/Yang Mei.png', 12173, 0, 0, 0, 0, 10, '', 0, ''),
(12173, 12173, 'D_DAY4_12173', 'Yang Mei', '没事没事。
<size=80%><i>Méi shì méi shì. — "Nggak apa-apa."</i></size>
It is no trouble at all. I enjoy thinking of names.', 'Assets/Character/Yang Mei/Yang Mei.png', 12174, 0, 103, 0, 0, 10, '', 0, ''),
(12174, 12174, 'D_DAY4_12174', '', '', '', 12178, 0, 0, 0, 0, 10, 'CE >= @gate_d4_ce', 12179, ''),
(12175, 12175, 'D_DAY4_12175', '', '', 'Assets/Character/Yang Mei/Yang Mei.png', 0, 1, 103, 0, 0, 10, '', 0, ''),
(12176, 12176, 'D_DAY4_12176', 'Devano', '不用，不用……
<size=80%><i>Búyòng, búyòng… — "Nggak usah, nggak usah…"</i></size>
I don''t want to trouble you.', '', 12172, 0, 0, 0, 0, 10, '', 0, ''),
(12177, 12177, 'D_DAY4_12177', 'Devano', 'Oh, no, it''s okay. I don''t want to trouble you.', '', 12172, 0, 0, 0, 0, 10, '', 0, ''),
(12178, 12178, 'D_DAY4_12178', '', 'Dia menawarkan untuk kedua kalinya. Tawaran kedua biasanya bukan basa-basi lagi.', 'Assets/Character/Yang Mei/Yang Mei.png', 12175, 0, 0, 0, 0, 10, '', 0, ''),
(12179, 12179, 'D_DAY4_12179', '', 'Dia menawarkan lagi. Aku masih merasa tidak enak.', 'Assets/Character/Yang Mei/Yang Mei.png', 12175, 0, 0, 0, 0, 10, '', 0, ''),
(12180, 12180, 'D_DAY4_12180', '', '', '', 12183, 0, 0, 0, 0, 10, 'LP >= @gate_d4_lp', 12184, ''),
(12181, 12181, 'D_DAY4_12181', '', 'Yang Mei tersenyum, puas, seperti satu langkah dalam sebuah tarian yang baru saja diselesaikan dengan benar.', 'Assets/Character/Yang Mei/Yang Mei.png', 12182, 0, 0, 0, 0, 10, '', 0, ''),
(12182, 12182, 'D_DAY4_12182', 'Yang Mei', '好！
<size=80%><i>Hǎo! — "Sip!"</i></size>', 'Assets/Character/Yang Mei/Yang Mei.png', 12035, 0, 103, 0, 0, 10, '', 0, ''),
(12183, 12183, 'D_DAY4_12183', 'Devano', '那……谢谢。
<size=80%><i>Nà… xièxie. — "Kalau gitu… makasih."</i></size>
Sorry for the trouble.', '', 12181, 0, 0, 0, 0, 10, '', 0, ''),
(12184, 12184, 'D_DAY4_12184', 'Devano', 'Then… okay. Sorry for the trouble, and thank you.', '', 12181, 0, 0, 0, 0, 10, '', 0, ''),
(12185, 12185, 'D_DAY4_12185', '', '', '', 12189, 0, 0, 0, 0, 10, 'LP >= @gate_d4_lp', 12190, ''),
(12186, 12186, 'D_DAY4_12186', '', 'Yang Mei diam satu detik.', 'Assets/Character/Yang Mei/Yang Mei.png', 12187, 0, 0, 0, 0, 10, '', 0, ''),
(12187, 12187, 'D_DAY4_12187', 'Yang Mei', '…Okay, then.', 'Assets/Character/Yang Mei/Yang Mei.png', 12188, 0, 103, 0, 0, 10, '', 0, ''),
(12188, 12188, 'D_DAY4_12188', '', 'Senyumnya kembali rapi. Rapi seperti di awal tadi, sebelum aku membuatnya tertawa.', 'Assets/Character/Yang Mei/Yang Mei.png', 12035, 0, 0, 0, 0, 10, '', 0, ''),
(12189, 12189, 'D_DAY4_12189', 'Devano', '不用。真的。
<size=80%><i>Búyòng. Zhēn de. — "Nggak usah. Beneran."</i></size>', '', 12186, 0, 0, 0, 0, 10, '', 0, ''),
(12190, 12190, 'D_DAY4_12190', 'Devano', 'Really, it''s fine. Thank you.', '', 12186, 0, 0, 0, 0, 10, '', 0, ''),
(12191, 12191, 'D_DAY4_12191', '', 'Aku menoleh ke Edelweiss, setengah berharap dia ikut senang. Dia memang tersenyum. Tapi dia menatapku sedetik lebih lama dari biasanya, dengan ekspresi yang tidak bisa kubaca. Lalu dia mengalihkan pandangan ke kantong belanja di tangan Yang Mei dan mulai mengecek isinya, padahal tidak ada yang perlu dicek.', 'Assets/Character/Edelweiss/Edelweiss.png', 12036, 0, 0, 0, 0, 10, '', 0, ''),
(12192, 12192, 'D_DAY4_12192', '', 'Edelweiss tidak bilang apa-apa. Tapi aku melihatnya. Jeda kecil itu. Persis seperti di kaki tangga waktu itu. Sepersekian detik, lalu senyumnya kembali, lalu dia bilang sesuatu tentang es krim yang mulai meleleh di kantong belanja.', 'Assets/Character/Edelweiss/Edelweiss.png', 12036, 0, 0, 0, 0, 10, '', 0, ''),
(12193, 12193, 'D_DAY4_12193', 'Yang Mei', '下次见！
<size=80%><i>Xià cì jiàn! — "Sampai ketemu lagi!"</i></size>', 'Assets/Character/Yang Mei/Yang Mei.png', 12194, 0, 103, 0, 0, 10, '', 0, ''),
(12194, 12194, 'D_DAY4_12194', '', 'Aku tidak tahu persis artinya. Lambaian tangannya menerjemahkan sisanya.', 'Assets/Character/Yang Mei/Yang Mei.png', 12051, 0, 0, 0, 0, 10, '', 0, ''),
(12195, 12195, 'D_DAY4_12195', 'Yang Mei', 'See you next time.', 'Assets/Character/Yang Mei/Yang Mei.png', 12051, 0, 103, 0, 0, 10, '', 0, ''),
(12196, 12196, 'D_DAY4_12196', '', 'Seseorang akan memikirkan nama untukku. Aku tidak tahu kenapa itu terasa lebih berat daripada kedengarannya.', '', 12059, 0, 0, 0, 0, 10, '', 0, ''),
(12197, 12197, 'D_DAY4_12197', '', 'Aku menolak dua kali. Waktu itu rasanya sopan.', '', 12059, 0, 0, 0, 0, 10, '', 0, '');

INSERT INTO tbl_dialogue_options (
    option_id, dialogue_id, node_id, option_text, next_dialogue_id, next_node_id,
    target_npc_id, delta_guanxi, delta_etiq, delta_lang, set_flag_key, set_flag_name, set_flag_value, set_flag_val,
    condition_expr, action_code
) VALUES
(12001, 12013, 12013, '[Jujur] "Kelas. Tiap hari kelas, pulang, tidur."', 12073, 12073, 104, 5, 0, 0, 'd4_sapa_jujur', 'd4_sapa_jujur', 1, 1, '', ''),
(12002, 12013, 12013, '[Bercanda] "Nyari spot foto sendiri. Soalnya ada yang janji mau nunjukin, tapi nggak muncul-muncul."', 12076, 12076, 104, 5, 0, 0, 'd4_sapa_canda', 'd4_sapa_canda', 1, 1, '', ''),
(12003, 12013, 12013, '[Balik bertanya] "Kamu sendiri ke mana aja?"', 12079, 12079, 104, 5, 0, 0, 'd4_sapa_tanya', 'd4_sapa_tanya', 1, 1, '', ''),
(12004, 12021, 12021, '[Kagum] "Serius ranking satu tiap semester? Keren banget!"', 12085, 12085, 103, -2, 0, 0, 'd4_puji_kagum', 'd4_puji_kagum', 1, 1, '', ''),
(12005, 12021, 12021, '[Bercanda ke Edelweiss] "Kamu ngenalin dia kayak lagi jualan."', 12093, 12093, 103, 4, 0, 0, 'd4_puji_canda', 'd4_puji_canda', 1, 1, '', ''),
(12006, 12021, 12021, '[Netral] Langsung memperkenalkan diri.', 12098, 12098, 103, 1, 1, 0, 'd4_puji_netral', 'd4_puji_netral', 1, 1, '', ''),
(12007, 12021, 12021, '[Mengalihkan ke minatnya] Tunjuk tas kanvasnya. "Do you paint?"', 12106, 12106, 103, 3, 1, 0, 'd4_puji_alih', 'd4_puji_alih', 1, 1, 'CE >= @gate_d4_ce', ''),
(12008, 12025, 12025, '[Bercanda soal buah] Menanggapi soal buah yangmei.', 12118, 12118, 103, 2, 0, 0, 'd4_nama_canda', 'd4_nama_canda', 1, 1, 'CE >= @gate_d4_ce', ''),
(12009, 12025, 12025, '[Bercanda soal buah] Menanggapi soal buah yangmei.', 12122, 12122, 103, -2, 0, 0, 'd4_nama_canda', 'd4_nama_canda', 1, 1, 'CE < @gate_d4_ce', ''),
(12010, 12025, 12025, '[Tanya artinya] "Why did your parents choose that name?"', 12126, 12126, 103, 3, 0, 0, 'd4_nama_tanya', 'd4_nama_tanya', 1, 1, '', ''),
(12011, 12025, 12025, '[Mengulang namanya] Coba mengucapkan namanya.', 12132, 12132, 103, 2, 0, 1, 'd4_nama_ulang', 'd4_nama_ulang', 1, 1, 'LP >= @gate_d4_lp', ''),
(12012, 12025, 12025, '[Mengulang namanya] Coba mengucapkan namanya.', 12135, 12135, 103, 1, 0, 0, 'd4_nama_ulang', 'd4_nama_ulang', 1, 1, 'LP < @gate_d4_lp', ''),
(12013, 12030, 12030, '[Berterima kasih] Terima pujiannya dengan santai.', 12147, 12147, 103, 1, 0, 0, 'd4_pujian_terima', 'd4_pujian_terima', 1, 1, '', ''),
(12014, 12030, 12030, '[Merendah] Menangkis pujiannya dengan rendah hati.', 12151, 12151, 103, 2, 1, 0, 'd4_pujian_rendah', 'd4_pujian_rendah', 1, 1, '', ''),
(12015, 12030, 12030, '[Bangga] Mengiyakan pujiannya dengan percaya diri.', 12159, 12159, 103, 0, 0, 0, 'd4_pujian_bangga', 'd4_pujian_bangga', 1, 1, '', ''),
(12016, 12034, 12034, '[Terima] Langsung menerima tawarannya.', 12167, 12167, 103, 2, 0, 0, 'd4_nama_terima_langsung', 'd4_nama_terima_langsung', 1, 1, '', ''),
(12017, 12175, 12175, '[Terima] Menerima tawarannya kali ini.', 12180, 12180, 103, 4, 1, 0, 'd4_nama_terima_kedua', 'd4_nama_terima_kedua', 1, 1, '', ''),
(12018, 12175, 12175, '[Menolak lagi] "Beneran nggak usah, makasih."', 12185, 12185, 103, -2, 0, 0, 'd4_nama_tolak', 'd4_nama_tolak', 1, 1, '', ''),
(12019, 12034, 12034, '[Menolak sopan] "Nggak usah, nggak mau merepotkan."', 12171, 12171, NULL, 0, 0, 0, NULL, NULL, 1, 1, '', '');

-- Registrasi Event 104 (Hari 4: Dua Wajah) di tbl_events
INSERT OR REPLACE INTO tbl_events (
    event_id, event_title, npc_id, min_day, max_day, time_block, day_type,
    min_lang, min_etiq, min_mh, max_mh, min_ph, max_ph, min_theory, min_practice,
    min_guanxi, min_affection_state, min_rumor_level, prereq_event_id,
    req_flag_name, req_flag_val, priority, start_node_id, is_repeatable, is_completed,
    fail_language_node_id, fail_mianzi_node_id,
    trigger_point, trigger_param, repeat_mode, cooldown_days, toast_text, chain_after,
    blocked_by_status, is_npc_initiative, condition_expr, on_start_action, on_complete_action, is_enabled
) VALUES (
    104, 'Hari 4: Dua Wajah', NULL, 4, 60, 'Malam', 'Any',
    0, 0, 0, 100, 0, 100, 0, 0,
    0, 0, 0, NULL,
    NULL, 1, 88, 12001, 0, 0,
    0, 0,
    'BLOCK_START', NULL, 'ONCE', 0, NULL, NULL,
    'Burnout', 0, '', 'PREP_D4; SET_BG:Textures/Backgrounds/bg_minimarket_evening', 'BG_BEDROOM', 1
);


-- Efek yang kolomnya tidak ada di INSERT di atas (LAPORAN 39)
UPDATE tbl_dialogue_options SET delta_mh = 3 WHERE option_id = 12012;
UPDATE tbl_dialogue_options SET delta_mh = 3 WHERE option_id = 12013;
