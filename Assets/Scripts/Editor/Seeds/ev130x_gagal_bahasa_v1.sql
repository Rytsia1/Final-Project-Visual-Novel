-- ============================================================================
-- Seed Event GAGAL BAHASA HARIAN: SALAH MENU (1301), KUAIDI (1302), KLINIK (1303)
-- Naskah verbatim dari Assets/AgentDocs/events/ev130x_gagal_bahasa.md
-- Node pembuka: 11010, 11011, 11012 (mengganti teks placeholder) + lanjutan 15200-15299
-- Event ID: 1301-1303. Idempoten: aman dijalankan berulang kali.
-- ============================================================================

DELETE FROM tbl_dialogue_options WHERE option_id BETWEEN 15200 AND 15299 OR node_id BETWEEN 15200 AND 15299;
DELETE FROM tbl_dialogue_nodes WHERE node_id BETWEEN 15200 AND 15299;

INSERT OR REPLACE INTO tbl_dialogue_nodes (
    node_id, dialogue_id, dialogue_code, speaker_name, dialogue_text, character_sprite_path,
    next_dialogue_id, has_options, npc_id, req_language, req_etiquette, priority,
    condition_expr, alt_next_node_id, bg_texture
) VALUES
-- ==================== 1301 SALAH MENU (11010 + 15200-15229) ====================
(11010, 11010, 'EVT_SALAH_MENU', '', 'Aku membeli dua porsi sekaligus. Satu untuk sekarang, satu untuk malam, supaya tidak perlu antre dua kali.', '', 15200, 0, 0, 0, 0, 10, '', 0, ''),
(15200, 15200, 'EV1301_02', '', 'Di jendela kantin aku menunjuk foto nasi dengan potongan ayam di papan menu, lalu mengangkat dua jari.', '', 15201, 0, 0, 0, 0, 10, '', 0, ''),
(15201, 15201, 'EV1301_03', 'Penjual', '两个？
<size=80%><i>Liǎng gè? — "Dua?"</i></size>', 'Assets/Character/Minor/Bibi_Kantin.png', 15202, 0, 0, 0, 0, 10, '', 0, ''),
(15202, 15202, 'EV1301_04', '', 'Aku mengangguk. Dia mengangguk. Dua kotak masuk ke kantong plastik.', '', 15203, 0, 0, 0, 0, 10, '', 0, ''),
(15203, 15203, 'EV1301_05', '', 'Kotak pertama kumakan di meja dekat jendela. Ayam, nasi, sayur hijau yang kulihat di foto.', '', 15204, 0, 0, 0, 0, 10, '', 0, ''),
(15204, 15204, 'EV1301_06', '', 'Kotak kedua kubuka di kamar.', '', 15205, 0, 0, 0, 0, 10, '', 0, ''),
(15205, 15205, 'EV1301_07', '', 'Kuahnya cokelat gelap dan mengilap. Potongan dagingnya persegi, dengan lapisan lemak putih di antara dagingnya. Bukan ayam.', '', 15206, 0, 0, 0, 0, 10, '', 0, ''),
(15206, 15206, 'EV1301_08', '', 'Aku menutup kotaknya lagi pelan-pelan, seperti isinya bisa berubah kalau aku tidak melihat.', '', 15207, 0, 0, 0, 0, 10, '', 0, ''),
(15207, 15207, 'EV1301_CH', '', '', '', 0, 1, 0, 0, 0, 10, '', 0, ''),
-- Cabang A: Kembali ke kantin
(15208, 15208, 'EV1301_A1', '', 'Antrean sudah habis. Penjualnya sedang mengelap meja. Aku menunjuk foto ayam di papan menu, lalu membuka tutup kotak dan menunjuk isinya.', 'Assets/Character/Minor/Bibi_Kantin.png', 15209, 0, 0, 0, 0, 10, '', 0, ''),
(15209, 15209, 'EV1301_A2', '', 'Dia melihat isinya. Melihat foto. Melihatku.', 'Assets/Character/Minor/Bibi_Kantin.png', 15210, 0, 0, 0, 0, 10, '', 0, ''),
(15210, 15210, 'EV1301_A3', 'Penjual', '哦！红烧肉！不好意思。
<size=80%><i>Ó! Hóngshāoròu! Bù hǎoyìsi. — "Oh! Babi kecap! Maaf."</i></size>', 'Assets/Character/Minor/Bibi_Kantin.png', 15211, 0, 0, 0, 0, 10, '', 0, ''),
(15211, 15211, 'EV1301_A4', '', 'Dia mengambil kotakku dan menyendokkan ayam ke kotak baru. Porsinya lebih banyak daripada yang pertama.', 'Assets/Character/Minor/Bibi_Kantin.png', 0, 0, 0, 0, 0, 10, '', 0, ''),
-- Cabang B: Berikan ke tetangga kamar
(15212, 15212, 'EV1301_B1', '', 'Pintu kamar sebelah terbuka. Penghuninya sedang menggoreng sesuatu di kompor listrik kecil yang mungkin tidak boleh ada di asrama.', '', 15213, 0, 0, 0, 0, 10, '', 0, ''),
(15213, 15213, 'EV1301_B2', '', 'Aku menyodorkan kotaknya dan berkata satu-satunya kata yang cocok.', '', 15214, 0, 0, 0, 0, 10, '', 0, ''),
(15214, 15214, 'EV1301_B3', 'Devano', '送你。
<size=80%><i>Sòng nǐ. — "Buat kamu."</i></size>', '', 15215, 0, 0, 0, 0, 10, '', 0, ''),
(15215, 15215, 'EV1301_B4', '', 'Dia membuka tutupnya, matanya membesar.', '', 15216, 0, 0, 0, 0, 10, '', 0, ''),
(15216, 15216, 'EV1301_B5', 'Tetangga', '红烧肉！谢谢谢谢！', '', 15217, 0, 0, 0, 0, 10, '', 0, ''),
(15217, 15217, 'EV1301_B6', '', 'Dia tidak bertanya kenapa. Aku tidak menjelaskan.', '', 0, 0, 0, 0, 0, 10, '', 0, ''),
-- Cabang C: Cari tahu kata-katanya
(15218, 15218, 'EV1301_C1', '', 'Aku membuka foto papan menu yang kuambil waktu antre, lalu memasukkan hanzinya ke aplikasi terjemahan satu per satu.', '', 15219, 0, 0, 0, 0, 10, '', 0, ''),
(15219, 15219, 'EV1301_C2', '', '鸡 <i>(jī)</i> — ayam. 猪 <i>(zhū)</i> — babi. 牛 <i>(niú)</i> — sapi.', '', 15220, 0, 0, 0, 0, 10, '', 0, ''),
(15220, 15220, 'EV1301_C_R1', '', '', '', 15221, 0, 0, 0, 0, 10, 'DONE:106', 15222, ''),
(15221, 15221, 'EV1301_C3_D6', '', 'Lalu satu kata yang tidak ada di papan itu. Aku pernah melihatnya di pojok papan nama hijau restoran mi Lanzhou di kota lama: 清真 <i>(qīngzhēn)</i>.', '', 15223, 0, 0, 0, 0, 10, '', 0, ''),
(15222, 15222, 'EV1301_C3_NO', '', 'Lalu satu kata yang tidak ada di papan itu, tapi muncul di hasil pencarian waktu aku mengetik "halal": 清真 <i>(qīngzhēn)</i>.', '', 15223, 0, 0, 0, 0, 10, '', 0, ''),
(15223, 15223, 'EV1301_C4', '', 'Aku menulis keempat kata itu di belakang kartu mahasiswaku.', '', 0, 0, 0, 0, 0, 10, '', 0, ''),

-- ==================== 1302 PAKET KUAIDI TERTAHAN (11011 + 15230-15259) ====================
(11011, 11011, 'EVT_UR03_FAIL', '', 'Pos pengambilan paket di belakang kantin lebih mirip gudang daripada kantor. Rak besi sampai ke langit-langit, kardus bertumpuk tanpa urutan yang bisa kutebak, dan satu meja kecil dengan pemindai.', '', 15230, 0, 0, 0, 0, 10, '', 0, ''),
(15230, 15230, 'EV1302_R1', '', '', '', 15231, 0, 0, 0, 0, 10, 'AL < 1', 15232, ''),
(15231, 15231, 'EV1302_APP', '', 'Pemberitahuan paketnya ternyata masuk lewat aplikasi yang belum kupasang. Yang kupunya hanya pesan dari Edelweiss: <i>paketmu udah sampai di 驿站 ya</i>.', '', 15233, 0, 0, 0, 0, 10, '', 0, ''),
(15232, 15232, 'EV1302_LP', '', 'Ada SMS dari nomor tak dikenal pagi tadi, penuh hanzi, dengan deretan angka di tengahnya. Aku tidak tahu angka mana yang penting, jadi aku menyimpan semuanya.', '', 15233, 0, 0, 0, 0, 10, '', 0, ''),
(15233, 15233, 'EV1302_02', 'Petugas', '取件码？
<size=80%><i>Qǔjiànmǎ? — "Kode ambil?"</i></size>', '', 15234, 0, 0, 0, 0, 10, '', 0, ''),
(15234, 15234, 'EV1302_03', '', 'Aku menyodorkan ponsel. Dia melihatnya sekilas, menggeleng, lalu bicara lagi, lebih cepat.', '', 15235, 0, 0, 0, 0, 10, '', 0, ''),
(15235, 15235, 'EV1302_04', 'Petugas', '手机尾号多少？
<size=80%><i>Shǒujī wěihào duōshǎo? — "Empat angka terakhir nomor HP-mu berapa?"</i></size>', '', 15236, 0, 0, 0, 0, 10, '', 0, ''),
(15236, 15236, 'EV1302_05', '', 'Aku menangkap 手机. Ponsel. Aku mengangkat ponselku lebih tinggi, seolah itu jawabannya.', '', 15237, 0, 0, 0, 0, 10, '', 0, ''),
(15237, 15237, 'EV1302_06', '', 'Di belakangku, seseorang menghela napas. Petugas melihat melewati bahuku.', '', 15238, 0, 0, 0, 0, 10, '', 0, ''),
(15238, 15238, 'EV1302_07', 'Petugas', '下一个。
<size=80%><i>Xià yí gè. — "Berikutnya."</i></size>', '', 15239, 0, 0, 0, 0, 10, '', 0, ''),
(15239, 15239, 'EV1302_CH', '', '', '', 0, 1, 0, 0, 0, 10, '', 0, ''),
-- Cabang A: Foto papan petunjuk
(15240, 15240, 'EV1302_A1', '', 'Di dinding dekat pintu ada papan berisi empat baris hanzi dan gambar ponsel dengan angka yang dilingkari. Aku memotretnya. Nanti.', '', 0, 0, 0, 0, 0, 10, '', 0, ''),
-- Cabang B: Tanya teman lewat WeChat (NPC dikenal dengan Guanxi tertinggi: 104 / 102 / 103)
(15241, 15241, 'EV1302_B1', '', 'Aku memotret papan petunjuk di dinding dan mengirimnya ke orang pertama di daftar chat yang bukan grup.', '', 15242, 0, 0, 0, 0, 10, '', 0, ''),
(15242, 15242, 'EV1302_B_R1', '', '', '', 15245, 0, 0, 0, 0, 10, 'KNOWN:102 && GX:102 > GX:104 && (!KNOWN:103 || GX:102 >= GX:103)', 15243, ''),
(15243, 15243, 'EV1302_B_R2', '', '', '', 15246, 0, 0, 0, 0, 10, 'KNOWN:103 && GX:103 > GX:104', 15244, ''),
(15244, 15244, 'EV1302_B_104', 'Edelweiss (WeChat)', '取件码 = kode ambil, biasanya angka kayak 8-2-3-1. 尾号 = 4 angka terakhir nomor HP-mu. Besok bawa dua-duanya. Mau aku temenin?', 'Assets/Character/Edelweiss/Edelweiss.png', 0, 0, 104, 0, 0, 10, '', 0, ''),
(15245, 15245, 'EV1302_B_102', 'Li Haoran (WeChat)', '取件码 is the pickup code, 尾号 is the last 4 digits of your phone number. If you don''t have the app, just tell them the 4 digits. Ez.', 'Assets/Character/Li Haoran/Li Haoran.png', 0, 0, 102, 0, 0, 10, '', 0, ''),
(15246, 15246, 'EV1302_B_103', 'Yang Mei (WeChat)', '取件码 means pickup code. 尾号 means the last four digits of your phone number. You may tell them only the four digits. Good luck tomorrow.', 'Assets/Character/Yang Mei/Yang Mei.png', 0, 0, 103, 0, 0, 10, '', 0, ''),
-- Cabang C: Pulang
(15247, 15247, 'EV1302_C1', '', 'Paketnya akan menunggu. Aku tidak tahu berapa lama.', '', 0, 0, 0, 0, 0, 10, '', 0, ''),

-- ==================== 1303 GAGAL DI KLINIK (11012 + 15260-15289) ====================
(11012, 11012, 'EVT_UR04_FAIL', '', 'Klinik kampus berbau alkohol dan teh. Dokternya perempuan setengah baya dengan masker turun di bawah dagu. Dia menulis sambil bicara, dan tidak berhenti menulis.', 'Assets/Character/Minor/Petugas_Medis.png', 15260, 0, 0, 0, 0, 10, '', 0, ''),
(15260, 15260, 'EV1303_02', 'Dokter', '哪里不舒服？
<size=80%><i>Nǎlǐ bù shūfu? — "Yang tidak enak di mana?"</i></size>', 'Assets/Character/Minor/Petugas_Medis.png', 15261, 0, 0, 0, 0, 10, '', 0, ''),
(15261, 15261, 'EV1303_03', '', 'Aku menunjuk tenggorokan, lalu kepala.', 'Assets/Character/Minor/Petugas_Medis.png', 15262, 0, 0, 0, 0, 10, '', 0, ''),
(15262, 15262, 'EV1303_04', 'Dokter', '发烧吗？多少度？咳不咳嗽？
<size=80%><i>Fāshāo ma? Duōshǎo dù? Ké bu késou? — "Demam? Berapa derajat? Batuk tidak?"</i></size>', 'Assets/Character/Minor/Petugas_Medis.png', 15263, 0, 0, 0, 0, 10, '', 0, ''),
(15263, 15263, 'EV1303_05', '', 'Aku membuka aplikasi terjemahan dan mengangkatnya ke arahnya. Dia mengulang pertanyaannya ke ponselku dengan suara lebih keras. Aplikasinya menerjemahkan tiga pertanyaan sebagai satu kalimat yang tidak masuk akal.', 'Assets/Character/Minor/Petugas_Medis.png', 15264, 0, 0, 0, 0, 10, '', 0, ''),
(15264, 15264, 'EV1303_06', '', 'Dia menunggu. Lalu berhenti menunggu, menulis sesuatu, dan menyodorkan dua kotak obat dan selembar kertas resep.', 'Assets/Character/Minor/Petugas_Medis.png', 15265, 0, 0, 0, 0, 10, '', 0, ''),
(15265, 15265, 'EV1303_R1', '', '', '', 15266, 0, 0, 0, 0, 10, 'FLAG:s1203_kabari_edelweiss', 15267, ''),
(15266, 15266, 'EV1303_EDEL_CALL', '', 'Di WeChat, pesan Edelweiss masih paling atas sejak semalam. <i>Aku temenin.</i> Aku datang sendiri.', '', 15267, 0, 0, 0, 0, 10, '', 0, ''),
(15267, 15267, 'EV1303_07', '', 'Di kotak obat tertulis 一日三次，一次两片. Aku mengenali 一, 三, 两. Angka. Tapi angka yang mana untuk apa?', '', 15268, 0, 0, 0, 0, 10, '', 0, ''),
(15268, 15268, 'EV1303_CH', '', '', '', 0, 1, 0, 0, 0, 10, '', 0, ''),
-- Cabang A: Tanya sekali lagi dengan isyarat
(15269, 15269, 'EV1303_A1', '', 'Aku menunjuk kotak obat, lalu mengangkat jari dengan wajah bertanya.', 'Assets/Character/Minor/Petugas_Medis.png', 15270, 0, 0, 0, 0, 10, '', 0, ''),
(15270, 15270, 'EV1303_A2', '', 'Dokter mengangkat tiga jari. "一天三次。" Lalu dua jari. "一次两片。" Lalu dia menepuk perutnya dan menunjuk jam di dinding.', 'Assets/Character/Minor/Petugas_Medis.png', 15271, 0, 0, 0, 0, 10, '', 0, ''),
(15271, 15271, 'EV1303_A3', '', 'Tiga kali sehari. Dua tablet. Setelah makan. Isyarat lebih cepat daripada aplikasi mana pun.', '', 0, 0, 0, 0, 0, 10, '', 0, ''),
-- Cabang B: Foto petunjuk obat
(15272, 15272, 'EV1303_B1', '', 'Di kamar, aplikasi terjemahan membaca kotaknya dengan benar: <i>tiga kali sehari, sekali dua tablet.</i> Kertas resepnya tidak terbaca sama sekali.', '', 0, 0, 0, 0, 0, 10, '', 0, ''),
-- Cabang C: Kirim foto ke Edelweiss
(15273, 15273, 'EV1303_C1', 'Edelweiss (WeChat)', '3x sehari, 2 tablet, abis makan. Itu obat flu biasa kok.', 'Assets/Character/Edelweiss/Edelweiss.png', 15274, 0, 104, 0, 0, 10, '', 0, ''),
(15274, 15274, 'EV1303_C2', 'Edelweiss (WeChat)', 'Lain kali bilang. Aku kan udah bilang aku temenin.', 'Assets/Character/Edelweiss/Edelweiss.png', 0, 0, 104, 0, 0, 10, '', 0, '');

INSERT INTO tbl_dialogue_options (
    option_id, dialogue_id, node_id, option_text, next_dialogue_id, next_node_id,
    target_npc_id, stat_gain_guanxi_npc_id, delta_guanxi, effect_guanxi, stat_gain_guanxi_amount,
    delta_etiq, effect_etiquette, stat_gain_etiquette,
    delta_lang, effect_language, stat_gain_language,
    delta_mh, effect_mental,
    set_flag_key, set_flag_name, set_flag_value, set_flag_val, condition_expr, action_code
) VALUES
-- Pilihan 1301 Salah Menu (node 15207)
(15201, 15207, 15207, 'Kembali ke kantin', 15208, 15208, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 's1301_kembali', 's1301_kembali', 1, 1, '', ''),
(15202, 15207, 15207, 'Berikan ke tetangga kamar', 15212, 15212, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 's1301_tetangga', 's1301_tetangga', 1, 1, '', ''),
(15203, 15207, 15207, 'Cari tahu kata-katanya', 15218, 15218, 0, 0, 0, 0, 0, 0, 0, 0, 1, 1, 1, 0, 0, 's1301_catat_kata', 's1301_catat_kata', 1, 1, '', ''),

-- Pilihan 1302 Paket Kuaidi (node 15239)
(15231, 15239, 15239, 'Foto papan petunjuk di dinding', 15240, 15240, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 's1302_foto_papan', 's1302_foto_papan', 1, 1, '', ''),
(15232, 15239, 15239, 'Tanya teman lewat WeChat', 15241, 15241, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 's1302_tanya_teman', 's1302_tanya_teman', 1, 1, '', 'RESET_DS:TOP_KNOWN_PEER'),
(15233, 15239, 15239, 'Pulang', 15247, 15247, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 's1302_pulang', 's1302_pulang', 1, 1, '', ''),

-- Pilihan 1303 Gagal di Klinik (node 15268)
(15261, 15268, 15268, 'Tanya sekali lagi dengan isyarat', 15269, 15269, 0, 0, 0, 0, 0, 1, 1, 1, 0, 0, 0, 0, 0, 's1303_isyarat', 's1303_isyarat', 1, 1, '', ''),
(15262, 15268, 15268, 'Foto petunjuk obat, terjemahkan di kamar', 15272, 15272, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 's1303_foto', 's1303_foto', 1, 1, '', ''),
(15263, 15268, 15268, 'Kirim foto ke Edelweiss', 15273, 15273, 104, 104, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 's1303_tanya_edelweiss', 's1303_tanya_edelweiss', 1, 1, 'GX:104 >= @companion_min_guanxi', 'RESET_DS:104');

-- ==================== REGISTRASI EVENT 1301-1303 DI tbl_events ====================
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
(1301, 'Salah Menu Kantin (R10)', NULL, 1, 60, 'Any', 'Any',
 0, 0, 0, 100, 0, 100, 0, 0,
 0, 0, 0, NULL,
 NULL, 1, 70, 11010, 1, 0,
 'EV1301_SALAH_MENU', 1, 60, 'Any', 0,
 0, 0, NULL, 1,
 11010, 0, 0,
 'AFTER_ACTIVITY', 'UR-02:FAIL', 'FIRST_FULL_THEN_TOAST', 0,
 'Pesanan tertukar lagi. Cari tanda 清真 (qīngzhēn, halal) di jendela kantin.',
 NULL, '', 0, '',
 '', '', 1),

(1302, 'Paket Kuaidi Tertahan', NULL, 1, 60, 'Any', 'Any',
 0, 0, 0, 100, 0, 100, 0, 0,
 0, 0, 0, NULL,
 NULL, 1, 70, 11011, 1, 0,
 'EV1302_KUAIDI_TERTAHAN', 1, 60, 'Any', 0,
 0, 0, NULL, 1,
 11011, 0, 0,
 'AFTER_ACTIVITY', 'UR-03:FAIL', 'FIRST_FULL_THEN_TOAST', 0,
 'Paket belum bisa diambil. Siapkan 取件码 (kode ambil) atau empat digit terakhir nomor ponselmu.',
 NULL, '', 0, '',
 '', '', 1),

(1303, 'Gagal di Klinik Kampus', NULL, 1, 60, 'Any', 'Any',
 0, 0, 0, 100, 0, 100, 0, 0,
 0, 0, 0, NULL,
 NULL, 1, 72, 11012, 1, 0,
 'EV1303_GAGAL_KLINIK', 1, 60, 'Any', 0,
 0, 0, NULL, 1,
 11012, 0, 0,
 'AFTER_ACTIVITY', 'UR-04:FAIL', 'FIRST_FULL_THEN_TOAST', 0,
 'Berobat tanpa pendamping sulit dengan Mandarin terbatas. Sakit bertahan satu hari lagi.',
 NULL, '', 0, '',
 '', '', 1);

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
(1301, 'EV1301_SALAH_MENU', 'Salah Menu Kantin (R10)', 70, 1, 60, 'Any', 0,
 0, 0, 0, 0, 100, 0, 100, 0, 0, 0, 0, -1, NULL, NULL,
 11010, 0, 1, 0, 0,
 'AFTER_ACTIVITY', 'UR-02:FAIL', 'FIRST_FULL_THEN_TOAST', 0,
 'Pesanan tertukar lagi. Cari tanda 清真 (qīngzhēn, halal) di jendela kantin.',
 NULL, '', 0, '', '', '', 1),

(1302, 'EV1302_KUAIDI_TERTAHAN', 'Paket Kuaidi Tertahan', 70, 1, 60, 'Any', 0,
 0, 0, 0, 0, 100, 0, 100, 0, 0, 0, 0, -1, NULL, NULL,
 11011, 0, 1, 0, 0,
 'AFTER_ACTIVITY', 'UR-03:FAIL', 'FIRST_FULL_THEN_TOAST', 0,
 'Paket belum bisa diambil. Siapkan 取件码 (kode ambil) atau empat digit terakhir nomor ponselmu.',
 NULL, '', 0, '', '', '', 1),

(1303, 'EV1303_GAGAL_KLINIK', 'Gagal di Klinik Kampus', 72, 1, 60, 'Any', 0,
 0, 0, 0, 0, 100, 0, 100, 0, 0, 0, 0, -1, NULL, NULL,
 11012, 0, 1, 0, 0,
 'AFTER_ACTIVITY', 'UR-04:FAIL', 'FIRST_FULL_THEN_TOAST', 0,
 'Berobat tanpa pendamping sulit dengan Mandarin terbatas. Sakit bertahan satu hari lagi.',
 NULL, '', 0, '', '', '', 1);
