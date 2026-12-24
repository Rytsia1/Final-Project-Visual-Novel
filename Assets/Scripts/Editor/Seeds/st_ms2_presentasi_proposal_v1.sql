-- ============================================================================
-- Seed Event MAIN STORY ST-MS2: PRESENTASI PROPOSAL (Event 1501 — Hari 16-17)
-- Naskah verbatim dari Assets/AgentDocs/events/st_ms2_presentasi_proposal.md
-- Rentang ID: node 16500-16599, option 16500-16599, event_id 1501
-- Idempoten: aman dijalankan berulang kali.
-- ============================================================================

DELETE FROM tbl_dialogue_options WHERE option_id BETWEEN 16500 AND 16599 OR node_id BETWEEN 16500 AND 16599;
DELETE FROM tbl_dialogue_nodes WHERE node_id BETWEEN 16500 AND 16599;

INSERT INTO tbl_dialogue_nodes (
    node_id, dialogue_id, dialogue_code, speaker_name, dialogue_text, character_sprite_path,
    next_dialogue_id, has_options, npc_id, req_language, req_etiquette, priority,
    condition_expr, alt_next_node_id, bg_texture
) VALUES
-- ==================== ADEGAN 1 — URUTAN MAJU (16500-16520, 16580-16586) ====================
(16500, 16500, 'STMS2_01', '', 'Proyektor sudah menyala sebelum Xiang Bai masuk. Di layar: daftar nama, tanpa nomor urut. Di meja dosen: satu kotak kayu kecil berisi potongan kertas terlipat. Dia menggulung lengan kemejanya setengah, mengambil satu kertas, dan membacanya tanpa ekspresi.', '', 16501, 0, 0, 0, 0, 10, '', 0, 'Textures/Backgrounds/bg_classroom_lecture'),
(16501, 16501, 'STMS2_02', 'Xiang Bai', '抽签。第一位：王思远。 *(Chōuqiān. Dì-yī wèi: Wáng Sīyuǎn. — "Undian. Yang pertama: Wang Siyuan.")* — Namaku diambil di urutan ketiga.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 16502, 0, 101, 0, 0, 10, '', 0, ''),
(16502, 16502, 'STMS2_R_MS1PUB', '', '', '', 16503, 0, 0, 0, 0, 10, 'FLAG:ms1_tanya_publik', 16504, ''),
(16503, 16503, 'STMS2_MS1PUB', 'Xiang Bai', '上次，有人当着全班问了问题。今天也一样，当着全班。 *(Shàng cì, yǒu rén dāngzhe quán bān wèn le wèntí. Jīntiān yě yíyàng, dāngzhe quán bān. — "Kali lalu ada yang bertanya di depan seluruh kelas. Hari ini sama saja, di depan seluruh kelas.")* — Dia tidak melihat siapa pun saat mengatakannya. Itu cukup untuk membuat leherku panas.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 16506, 0, 101, 0, 0, 10, '', 0, ''),
(16504, 16504, 'STMS2_R_MS1PRIV', '', '', '', 16505, 0, 0, 0, 0, 10, 'FLAG:ms1_tanya_privat', 16506, ''),
(16505, 16505, 'STMS2_MS1PRIV', 'Xiang Bai', '有人先读了简报，再来问。今天看看读得有多细。 *(Yǒu rén xiān dú le jiǎnbào, zài lái wèn. Jīntiān kànkan dú de yǒu duō xì. — "Ada yang membaca brief dulu, baru bertanya. Hari ini kita lihat seberapa teliti membacanya.")* — Dia tidak melihat siapa pun saat mengatakannya. Itu cukup untuk membuat telapak tanganku dingin.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 16506, 0, 101, 0, 0, 10, '', 0, ''),
(16506, 16506, 'STMS2_R_STAT', '', '', '', 16507, 0, 0, 0, 0, 10, 'BURNOUT || STATUS:Sick || STATUS:BrainFog || STATUS:Homesick || STATUS:Withdrawn', 16508, ''),
(16507, 16507, 'STMS2_STAT', '', 'Aku bangun dengan kepala yang terasa dipinjam dari orang lain. Slideku sudah selesai sejak semalam, itu satu-satunya yang kupegang.', '', 16508, 0, 0, 0, 0, 10, '', 0, ''),
(16508, 16508, 'STMS2_03', '', 'Wang Siyuan berdiri. Dia berbicara empat menit tentang jaringan distribusi, dengan suara yang pelan dan rata. Aku tidak mengikuti semuanya. Aku mengikuti Xiang Bai: tangan di belakang punggung, mata tidak lepas dari layar. Siyuan selesai. Ruangan menunggu.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 16509, 0, 101, 0, 0, 10, '', 0, ''),
(16509, 16509, 'STMS2_04', 'Xiang Bai', '图表的纵轴没有单位。 *(Túbiǎo de zòngzhóu méiyǒu dānwèi. — "Sumbu vertikal grafik tidak punya satuan.")*', 'Assets/Character/Xiang Bai/Xiang Bai.png', 16510, 0, 101, 0, 0, 10, '', 0, ''),
(16510, 16510, 'STMS2_05', 'Wang Siyuan', '老师说得对，我回去改。 *(Lǎoshī shuō de duì, wǒ huíqù gǎi. — "Laoshi benar, saya perbaiki.")*', '', 16511, 0, 0, 0, 0, 10, '', 0, ''),
(16511, 16511, 'STMS2_06', '', 'Itu saja. Satu kritik di depan dua puluh orang, satu kalimat balasan, dan Xiang Bai menulis sesuatu di buku catatannya. Tidak ada yang bernapas lebih keras. Siyuan duduk dengan punggung tegak.', '', 16512, 0, 0, 0, 0, 10, '', 0, ''),
(16512, 16512, 'STMS2_R_HR', '', '', '', 16513, 0, 0, 0, 0, 10, 'DONE:1130 && KNOWN:102 && PRESENT:102', 16521, ''),
(16513, 16513, 'STMS2_HR_01', '', 'Dari dua baris di depan, sebuah tangan mundur ke belakang kursi dan mengetuk meja dua kali. Haoran. Dia berbisik tanpa menoleh sepenuhnya.', 'Assets/Character/Li Haoran/Li Haoran.png', 16514, 0, 102, 0, 0, 10, '', 0, ''),
(16514, 16514, 'STMS2_R_HR_1401A', '', '', '', 16515, 0, 0, 0, 0, 10, 'FLAG:e1401_lewat_haoran', 16516, ''),
(16515, 16515, 'STMS2_HR_LEWAT', 'Li Haoran', 'ok i''m checking the template BEFORE u ask this time 😅 slide 4. refs. two minutes?', 'Assets/Character/Li Haoran/Li Haoran.png', 16519, 0, 102, 0, 0, 10, '', 0, ''),
(16516, 16516, 'STMS2_R_HR_1401B', '', '', '', 16517, 0, 0, 0, 0, 10, 'FLAG:e1401_bantah_grup', 16518, ''),
(16517, 16517, 'STMS2_HR_BANTAH', 'Li Haoran', 'no pressure, but, uh, maybe we don''t argue today lol. slide 4. refs. two minutes?', 'Assets/Character/Li Haoran/Li Haoran.png', 16519, 0, 102, 0, 0, 10, '', 0, ''),
(16518, 16518, 'STMS2_HR_DEF', 'Li Haoran', 'hey. slide 4. your refs. want me to look? two minutes.', 'Assets/Character/Li Haoran/Li Haoran.png', 16519, 0, 102, 0, 0, 10, '', 0, ''),
(16519, 16519, 'STMS2_HR_02', '', 'Aku ingat butir ketiga brief. Bantuan boleh. Dengan syarat.', '', 16520, 0, 0, 0, 0, 10, '', 0, ''),
(16520, 16520, 'STMS2_CH1', '', '', '', 0, 1, 0, 0, 0, 10, '', 0, ''),
(16580, 16580, 'STMS2_1A_01', '', 'Aku menggeser ponselku ke belakang. Haoran memindai slide dengan jari di layar, tiga detik, lima detik.', 'Assets/Character/Li Haoran/Li Haoran.png', 16581, 0, 102, 0, 0, 10, '', 0, ''),
(16581, 16581, 'STMS2_1A_02', 'Li Haoran', 'ok. figure numbers are off by one. fixed. that''s it.', 'Assets/Character/Li Haoran/Li Haoran.png', 16582, 0, 102, 0, 0, 10, '', 0, ''),
(16582, 16582, 'STMS2_1A_03', 'Li Haoran', 'don''t put my name on it. it''s like a two-minute thing. *(Dia mengembalikan ponselku. Slide terakhirku bertuliskan 参考文献 — Daftar pustaka. Di bawahnya ada ruang kosong.)*', 'Assets/Character/Li Haoran/Li Haoran.png', 16583, 0, 102, 0, 0, 10, '', 0, ''),
(16583, 16583, 'STMS2_CH1B', '', '', '', 0, 1, 0, 0, 0, 10, '', 0, ''),
(16584, 16584, 'STMS2_1B_01', 'Devano', 'I''m good. But thanks, really. *(Haoran mengangkat jempol tanpa menoleh.)*', 'Assets/Character/Li Haoran/Li Haoran.png', 16521, 0, 102, 0, 0, 10, '', 0, ''),
(16585, 16585, 'STMS2_1BA_01', '', 'Aku mengetik: 感谢李浩然核对格式。 *(Gǎnxiè Lǐ Hàorán héduì géshì. — "Terima kasih kepada Li Haoran atas pemeriksaan format.")*', '', 16521, 0, 0, 0, 0, 10, '', 0, ''),
(16586, 16586, 'STMS2_1BB_01', '', 'Aku menutup laptopku. Itu permintaannya, dan itu urusan dua menit.', '', 16521, 0, 0, 0, 0, 10, '', 0, ''),

-- ==================== ADEGAN 2 — GILIRANMU (16521-16552) ====================
(16521, 16521, 'STMS2_2_01', 'Xiang Bai', 'Giliran kedua selesai. Xiang Bai menyebut namaku tanpa mengangkat kepala. "Devano."', 'Assets/Character/Xiang Bai/Xiang Bai.png', 16522, 0, 101, 0, 0, 10, '', 0, ''),
(16522, 16522, 'STMS2_2_RLP', '', '', '', 16523, 0, 0, 0, 0, 10, 'LP >= @lp_tier1', 16524, ''),
(16523, 16523, 'STMS2_2_LPY', '', 'Kakiku sudah bergerak sebelum perintahnya selesai. Aku berdiri di depan layar dengan pointer di tangan.', '', 16525, 0, 0, 0, 0, 10, '', 0, ''),
(16524, 16524, 'STMS2_2_LPN', 'Xiang Bai', '英文可以。内容不能含糊。 *(Yīngwén kěyǐ. Nèiróng bù néng hánhú. — "Bahasa Inggris boleh. Isinya tidak boleh kabur.")* — Aku tidak yakin itu pelonggaran atau peringatan. Mungkin dua-duanya.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 16525, 0, 101, 0, 0, 10, '', 0, ''),
(16525, 16525, 'STMS2_2_02', '', 'Slide pertama hanya satu kalimat: *Setiap peringatan harus bisa menunjukkan dari mana ia berasal.* Aku bicara empat menit tentang pelanggan yang pergi diam-diam, sistem yang melihat tanda-tandanya lebih dulu, dan graf pada slide kelima. Aku selesai. Xiang Bai mengangkat kepalanya untuk pertama kali sejak aku berdiri.', '', 16526, 0, 0, 0, 0, 10, '', 0, ''),
(16526, 16526, 'STMS2_2_RLP2', '', '', '', 16529, 0, 0, 0, 0, 10, 'LP >= @lp_tier1', 16527, ''),
(16527, 16527, 'STMS2_2_LP2N', '', '*(Xiang Bai menanyakan setiap pertanyaan dua kali: bahasa Mandarin dulu, lalu bahasa Inggris, tanpa nada berbeda.)*', 'Assets/Character/Xiang Bai/Xiang Bai.png', 16529, 0, 101, 0, 0, 10, '', 0, ''),
(16529, 16529, 'STMS2_2_Q1', 'Xiang Bai', '为什么用图，而不是普通的表格？ *(Wèishénme yòng tú, ér bú shì pǔtōng de biǎogé? — "Mengapa memakai graf, bukan tabel biasa?")*', 'Assets/Character/Xiang Bai/Xiang Bai.png', 16530, 0, 101, 0, 0, 10, '', 0, ''),
(16530, 16530, 'STMS2_2_RAT', '', '', '', 16531, 0, 0, 0, 0, 10, 'AT >= @ms2_at_min', 16532, ''),
(16531, 16531, 'STMS2_2_ATY', 'Xiang Bai', 'Aku sudah menyiapkan jawaban ini sejak hari penugasan. Hubungan antara pelanggan, peristiwa, dan keluhan terlihat jelas di graf. Xiang Bai mengangguk setengah senti. "继续。" *(Jìxù. — "Lanjutkan.")*', 'Assets/Character/Xiang Bai/Xiang Bai.png', 16533, 0, 101, 0, 0, 10, '', 0, ''),
(16532, 16532, 'STMS2_2_ATN', 'Xiang Bai', 'Aku berkata bahwa graf lebih jelas dilihat dan lebih bagus. Xiang Bai menunggu dua detik. "好看不是理由。" *(Hǎokàn bú shì lǐyóu. — "Bagus dilihat bukan alasan.")* Dia menulis sesuatu.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 16533, 0, 101, 0, 0, 10, '', 0, ''),
(16533, 16533, 'STMS2_2_Q2', 'Xiang Bai', '这个预警，你自己跑过吗？ *(Zhège yùjǐng, nǐ zìjǐ pǎo guò ma? — "Peringatan ini, sudah kamu jalankan sendiri?")*', 'Assets/Character/Xiang Bai/Xiang Bai.png', 16534, 0, 101, 0, 0, 10, '', 0, ''),
(16534, 16534, 'STMS2_2_RAP', '', '', '', 16535, 0, 0, 0, 0, 10, 'AP >= @ms2_ap_min', 16536, ''),
(16535, 16535, 'STMS2_2_APY', 'Xiang Bai', '"跑过。用样本数据，结果在第六页。" *(Sudah. Dengan data sampel, hasilnya di halaman enam.)* Xiang Bai melihat halaman enam lebih lama daripada halaman mana pun. "嗯。" *(Èn. — "Hm.")*', 'Assets/Character/Xiang Bai/Xiang Bai.png', 16537, 0, 101, 0, 0, 10, '', 0, ''),
(16536, 16536, 'STMS2_2_APN', 'Xiang Bai', 'Aku berkata bahwa bagian itu belum sempat dijalankan penuh. "没跑过的，叫设想。" *(Méi pǎo guò de, jiào shèxiǎng. — "Yang belum dijalankan namanya gagasan.")* Itu kalimat klasifikasi, dan itu lebih menyakitkan.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 16537, 0, 101, 0, 0, 10, '', 0, ''),
(16537, 16537, 'STMS2_2_KRITIK', 'Xiang Bai', '第二个数据来源是一篇博客。博客不是证据。 *(Dì-èr ge shùjù láiyuán shì yì piān bókè. Bókè bú shì zhèngjù. — "Sumber data kedua adalah sebuah blog. Blog bukan bukti.")* — Dua puluh kepala di belakangku menunggu apa yang akan kulakukan. Blog itu memang mengutip laporan resmi, tapi laporannya ada di tabku, entah di mana.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 16528, 0, 101, 0, 0, 10, '', 0, ''),
(16528, 16528, 'STMS2_CH2', '', '', '', 0, 1, 101, 0, 0, 10, '', 0, ''),
(16538, 16538, 'STMS2_2A_01', 'Devano', '老师，这篇博客引用的是官方报告。 *(Lǎoshī, zhè piān bókè yǐnyòng de shì guānfāng bàogào. — "Laoshi, blog ini mengutip laporan resmi.")*', '', 16539, 0, 0, 0, 0, 10, '', 0, ''),
(16539, 16539, 'STMS2_2A_R1401', '', '', '', 16540, 0, 0, 0, 0, 10, 'FLAG:e1401_bantah_grup', 16541, ''),
(16540, 16540, 'STMS2_2A_1401Y', 'Xiang Bai', '我上次说过。 *(Wǒ shàng cì shuō guò. — "Sudah saya katakan kali lalu.")* — Kalimat tentang "hubungi saya secara pribadi" kembali di kepalaku dengan sendirinya.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 16542, 0, 101, 0, 0, 10, '', 0, ''),
(16541, 16541, 'STMS2_2A_1401N', 'Xiang Bai', '报告在哪里？ *(Bàogào zài nǎlǐ? — "Laporannya di mana?")* — Aku menggeser trackpad. Tab itu ada, tapi tidak bisa kutemukan dalam waktu yang pantas.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 16542, 0, 101, 0, 0, 10, '', 0, ''),
(16542, 16542, 'STMS2_2A_02', 'Xiang Bai', '下次带着原件来。 *(Xià cì dàizhe yuánjiàn lái. — "Lain kali bawa aslinya.")* — Kalimat itu tidak keras. Tidak ada yang menoleh.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 16545, 0, 101, 0, 0, 10, '', 0, ''),
(16543, 16543, 'STMS2_2B_01', 'Xiang Bai', '"谢谢老师。我会更换。课后可以请教您吗？" *(Terima kasih, Laoshi. Saya akan menggantinya. Bolehkah saya bertanya setelah kelas?)* — XIANG BAI: "十二点半。" *(Shí''èr diǎn bàn. — "Setengah satu.")* Itu jam kerjanya.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 16545, 0, 101, 0, 0, 10, '', 0, ''),
(16544, 16544, 'STMS2_2C_01', 'Xiang Bai', '"谢谢老师。放假前我补上替代来源，发到智学通。" *(Sebelum libur saya lengkapi sumber penggantinya dan kirim ke Zhixuetong.)* — Xiang Bai menulis satu garis dan tanggal. "好。" *(Hǎo. — "Baik.")* Aku baru sadar "sebelum libur" tinggal dua hari.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 16545, 0, 101, 0, 0, 10, '', 0, ''),
(16545, 16545, 'STMS2_2_CLOSE', 'Xiang Bai', '有谁协助了你？请说出名字。 *(Yǒu shéi xiézhù le nǐ? Qǐng shuōchū míngzi. — "Siapa yang membantumu? Sebutkan namanya.")*', 'Assets/Character/Xiang Bai/Xiang Bai.png', 16546, 0, 101, 0, 0, 10, '', 0, ''),
(16546, 16546, 'STMS2_2_R_DIC', '', '', '', 16547, 0, 0, 0, 0, 10, 'FLAG:ms2_haoran_dicantumkan', 16548, ''),
(16547, 16547, 'STMS2_2_DIC', 'Xiang Bai', '"李浩然，他核对了格式。" *(Li Haoran, dia memeriksa formatnya.)* Xiang Bai melirik slide terakhirku. "很好。" *(Hěn hǎo. — "Bagus.")* Dua baris di depan, Haoran menyembunyikan wajahnya di balik kerah kemejanya.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 16555, 0, 101, 0, 0, 10, '', 0, ''),
(16548, 16548, 'STMS2_2_R_TAK', '', '', '', 16550, 0, 0, 0, 0, 10, 'FLAG:ms2_haoran_tak_disebut', 16549, ''),
(16549, 16549, 'STMS2_2_NOHELP', 'Devano', '没有。 *(Méiyǒu. — "Tidak ada.")* — Xiang Bai mengangguk dan menulis satu kata.', '', 16555, 0, 0, 0, 0, 10, '', 0, ''),
(16550, 16550, 'STMS2_CH3', '', '', '', 0, 1, 101, 0, 0, 10, '', 0, ''),
(16551, 16551, 'STMS2_3A_01', 'Xiang Bai', '"李浩然，他看过格式。我没有写在幻灯片上。" — XIANG BAI: "下次写在幻灯片上。" *(Lain kali tulis di slide.)* Dua baris di depan, Haoran menoleh setengah, mulutnya berbentuk "dude".', 'Assets/Character/Xiang Bai/Xiang Bai.png', 16555, 0, 101, 0, 0, 10, '', 0, ''),
(16552, 16552, 'STMS2_3B_01', 'Xiang Bai', '"没有。" *(Tidak ada.)* Xiang Bai menatapku dua detik. "好。" *(Hǎo. — "Baik.")* Itu "baik" yang paling sulit kudengar hari itu.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 16555, 0, 101, 0, 0, 10, '', 0, ''),

-- ==================== ADEGAN 3 — SETELAH KELAS (16555-16576) ====================
(16555, 16555, 'STMS2_3_RCE', '', '', '', 16556, 0, 0, 0, 0, 10, 'CE >= @gate_d4_ce_high', 16557, ''),
(16556, 16556, 'STMS2_3_CEY', '', 'Aku merapikan slide, menutup laptop, dan berdiri sampai Xiang Bai selesai membereskan mejanya. Aku menunduk sedikit saat dia lewat. Hal kecil, dan seisi ruangan melakukannya tanpa dipikirkan.', '', 16558, 0, 0, 0, 0, 10, '', 0, ''),
(16557, 16557, 'STMS2_3_CEN', '', 'Aku sudah memasukkan laptop ke tas sebelum Xiang Bai selesai berbicara pada Zhang Yue. Dia tidak berkata apa-apa. Tapi tangan yang memegang spidol berhenti sepersekian detik, dan aku baru sadar itu karena aku.', '', 16558, 0, 0, 0, 0, 10, '', 0, ''),
(16558, 16558, 'STMS2_3_RTERIMA', '', '', '', 16559, 0, 0, 0, 0, 10, 'FLAG:ms2_mianzi_terima', 16568, ''),
(16559, 16559, 'STMS2_3B_01', '', 'Pukul dua belas empat puluh. Pintu ujung lorong dosen masih terbuka. Cangkir porselen putih di sudut meja, uapnya sudah hampir habis.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 16560, 0, 101, 0, 0, 10, '', 0, 'Textures/Backgrounds/bg_professor_office'),
(16560, 16560, 'STMS2_3B_R1401', '', '', '', 16561, 0, 0, 0, 0, 10, 'FLAG:e1401_iyakan_privat', 16562, ''),
(16561, 16561, 'STMS2_3B_1401Y', 'Xiang Bai', '你上次也是私下来的。 *(Nǐ shàng cì yě shì sīxià lái de. — "Kali lalu kamu juga datang secara pribadi.")* — Dia tidak menambahkan apa-apa. Aku memutuskan itu pujian.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 16562, 0, 101, 0, 0, 10, '', 0, ''),
(16562, 16562, 'STMS2_3B_02', 'Devano', '老师，请问什么样的来源可以用？ *(Lǎoshī, qǐngwèn shénme yàng de láiyuán kěyǐ yòng? — "Laoshi, sumber seperti apa yang bisa dipakai?")*', '', 16563, 0, 0, 0, 0, 10, '', 0, ''),
(16563, 16563, 'STMS2_3B_03', 'Xiang Bai', '论文。官方报告。可复核的数据。 *(Lùnwén. Guānfāng bàogào. Kě fùhé de shùjù. — "Makalah. Laporan resmi. Data yang bisa diperiksa ulang.")* — Tiga hal, tiga kata. Aku menuliskannya di ponsel tanpa diminta.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 16564, 0, 101, 0, 0, 10, '', 0, ''),
(16564, 16564, 'STMS2_3B_RTEH', '', '', '', 16565, 0, 0, 0, 0, 10, 'FLAG:ms1_teh', 16566, ''),
(16565, 16565, 'STMS2_3B_TEH', '', 'Dia menuang teh ke dua cangkir tanpa menoleh. Cangkir kedua sudah ada di sana, seolah-olah memang disiapkan.', 'Assets/Character/Xiang Bai/Xiang Bai.png', 16566, 0, 101, 0, 0, 10, '', 0, ''),
(16566, 16566, 'STMS2_3B_04', 'Xiang Bai', '还有一点。你当着全班说''我会更换''。很好。 *(Hái yǒu yì diǎn. Nǐ dāngzhe quán bān shuō ''wǒ huì gēnghuàn''. Hěn hǎo. — "Satu lagi. Kamu bilang ''saya akan menggantinya'' di depan seluruh kelas. Bagus.")*', 'Assets/Character/Xiang Bai/Xiang Bai.png', 16568, 0, 101, 0, 0, 10, '', 0, ''),

-- ==================== PENENTUAN HASIL (16568-16576) ====================
(16568, 16568, 'STMS2_R_BAIK', '', '', '', 16570, 0, 0, 0, 0, 10, '(FLAG:ms2_mianzi_terima || FLAG:ms2_mianzi_janji) && ((AT >= @ms2_at_min && AP >= @ms2_ap_min) || (AT >= @ms2_at_min && CE >= @gate_d4_ce_high) || (AP >= @ms2_ap_min && CE >= @gate_d4_ce_high))', 16569, ''),
(16569, 16569, 'STMS2_R_CUKUP', '', '', '', 16572, 0, 0, 0, 0, 10, '((FLAG:ms2_mianzi_terima || FLAG:ms2_mianzi_janji) && (AT >= @ms2_at_min || AP >= @ms2_ap_min || CE >= @gate_d4_ce_high)) || (FLAG:ms2_mianzi_bantah && ((AT >= @ms2_at_min && AP >= @ms2_ap_min) || (AT >= @ms2_at_min && CE >= @gate_d4_ce_high) || (AP >= @ms2_ap_min && CE >= @gate_d4_ce_high)))', 16574, ''),
(16570, 16570, 'STMS2_H_BAIK1', '', 'Aku keluar dari ruang kuliah dengan perasaan bahwa tidak ada yang runtuh. Itu bukan perasaan menang. Itu perasaan sesuatu yang bisa dipertahankan. Satu pesan masuk saat aku menuruni tangga.', '', 16571, 0, 0, 0, 0, 10, '', 0, ''),
(16571, 16571, 'STMS2_H_BAIK2', 'Xiang Bai (Tongxin)', '反馈已发到智学通。周三前读完。 *(Fǎnkuì yǐ fā dào Zhìxuétōng. Zhōusān qián dú wán. — "Umpan balik sudah diunggah di Zhixuetong. Baca sebelum Rabu.")*', 'Assets/Character/Xiang Bai/Xiang Bai.png', 16576, 0, 101, 0, 0, 10, '', 0, ''),
(16572, 16572, 'STMS2_H_CUKUP1', '', 'Aku keluar dari ruang kuliah dengan kepala yang terasa dua ukuran lebih besar. Bukan gagal. Tapi bukan juga yang kuharapkan.', '', 16573, 0, 0, 0, 0, 10, '', 0, ''),
(16573, 16573, 'STMS2_H_CUKUP2', 'Xiang Bai (Tongxin)', '有基础，但不稳。放假前把第二部分改好。 *(Yǒu jīchǔ, dàn bù wěn. Fàngjià qián bǎ dì-èr bùfen gǎi hǎo. — "Ada dasarnya, tapi belum stabil. Perbaiki bagian kedua sebelum libur.")*', 'Assets/Character/Xiang Bai/Xiang Bai.png', 16576, 0, 101, 0, 0, 10, '', 0, ''),
(16574, 16574, 'STMS2_H_BURUK1', '', 'Aku berdiri di tangga lama sekali. Orang-orang melewatiku. Tidak ada yang menyentuhku, dan itu pun kebaikan kecil.', '', 16575, 0, 0, 0, 0, 10, '', 0, ''),
(16575, 16575, 'STMS2_H_BURUK2', 'Xiang Bai (Tongxin)', '第二、第三部分重做。放假前提交。 *(Dì-èr, dì-sān bùfen chóngzuò. Fàngjià qián tíjiāo. — "Bagian kedua dan ketiga dikerjakan ulang. Kumpulkan sebelum libur.")*', 'Assets/Character/Xiang Bai/Xiang Bai.png', 16576, 0, 101, 0, 0, 10, '', 0, ''),
(16576, 16576, 'STMS2_END', '', 'Ponselku bergetar sekali lagi. Notifikasi 智学通: satu halaman baru, dengan judul proyekku di bagian atas dan sebuah kolom komentar di bawahnya. Kosong, belum ada isi. Aku membukanya, melihat judul yang kuketik di brief itu, lalu menutupnya.', '', 0, 0, 0, 0, 0, 10, '', 0, '');

INSERT INTO tbl_dialogue_options (
    option_id, dialogue_id, node_id, option_text, next_dialogue_id, next_node_id,
    target_npc_id, delta_guanxi, delta_etiq, delta_lang, delta_mh, set_flag_key, set_flag_name, set_flag_value, set_flag_val,
    response_code, condition_expr, action_code
) VALUES
-- Pilihan 1 — Dua Menit (node 16520)
(16501, 16520, 16520, '[Terima tawarannya]', 16580, 16580, 102, 0, 0, 0, 0, 'ms2_haoran_cek', 'ms2_haoran_cek', 1, 1, '', '', ''),
(16502, 16520, 16520, '[Tolak dengan sopan]', 16584, 16584, 102, 0, 0, 0, 0, '', '', 1, 1, '', '', ''),

-- Pilihan 1b — Slide Terakhir (node 16583)
(16511, 16583, 16583, '[Tulis nama Haoran di slide terakhir]', 16585, 16585, NULL, 0, 0, 0, 0, 'ms2_haoran_dicantumkan', 'ms2_haoran_dicantumkan', 1, 1, '', '', ''),
(16512, 16583, 16583, '[Biarkan, sesuai permintaannya]', 16586, 16586, NULL, 0, 0, 0, 0, 'ms2_haoran_tak_disebut', 'ms2_haoran_tak_disebut', 1, 1, '', '', ''),

-- Pilihan 2 — Di Depan Dua Puluh Orang (node 16528)
(16521, 16528, 16528, '[Jelaskan bahwa blog itu mengutip laporan resmi]', 16538, 16538, 101, 0, 0, 0, 0, 'ms2_mianzi_bantah', 'ms2_mianzi_bantah', 1, 1, 'ARGUE_PUBLIC', '', ''),
(16522, 16528, 16528, '[Terima di depan, tanyakan setelah kelas]', 16543, 16543, 101, 0, 0, 0, 0, 'ms2_mianzi_terima', 'ms2_mianzi_terima', 1, 1, 'DECLINE_PUBLIC_YES', '', ''),
(16523, 16528, 16528, '[Terima, dan sebut janji]', 16544, 16544, 101, 0, 0, 0, 0, 'ms2_mianzi_janji', 'ms2_mianzi_janji', 1, 1, 'DECLINE_SOFT_PROMISE', '', 'SET_FLAG:ms2_janji_sumber=1; SET_PROMISE_DEADLINE:101:17'),

-- Pilihan 3 — Nama yang Tidak Ada di Slide (node 16550)
(16531, 16550, 16550, '[Sebut Haoran sekarang]', 16551, 16551, 101, 0, 0, 0, 0, 'ms2_bantuan_disebut_terlambat', 'ms2_bantuan_disebut_terlambat', 1, 1, '', '', ''),
(16532, 16550, 16550, '[Diam]', 16552, 16552, 101, 0, 0, 0, 0, 'ms2_bantuan_tak_disebut', 'ms2_bantuan_tak_disebut', 1, 1, '', '', '');

-- ==================== REGISTRASI EVENT 1501 (ST-MS2) ====================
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
(1501, 'ST-MS2: Presentasi Proposal', 101, 16, 17, 'Pagi', 'Workday',
 0, 0, 0, 100, 0, 100, 0, 0, 0, 0, 0, NULL, NULL, 1, 88, 16500, 0, 0,
 0, 0,
 'BLOCK_START', '', 'ONCE', 0, NULL, NULL, NULL, 0,
 'DAY >= 16 && DAY <= 17 && FLAG:ms_proyek_aktif',
 '',
 'SET_FLAG:ms2_selesai=1; IF:FLAG:ms2_mianzi_terima => SET_FLAG:ms2_jam_kerja=1; IF:(FLAG:ms2_mianzi_terima || FLAG:ms2_mianzi_janji) && ((AT >= @ms2_at_min && AP >= @ms2_ap_min) || (AT >= @ms2_at_min && CE >= @gate_d4_ce_high) || (AP >= @ms2_ap_min && CE >= @gate_d4_ce_high)) => SET_FLAG:ms2_hasil_baik=1; IF:!FLAG:ms2_hasil_baik && (((FLAG:ms2_mianzi_terima || FLAG:ms2_mianzi_janji) && (AT >= @ms2_at_min || AP >= @ms2_ap_min || CE >= @gate_d4_ce_high)) || (FLAG:ms2_mianzi_bantah && ((AT >= @ms2_at_min && AP >= @ms2_ap_min) || (AT >= @ms2_at_min && CE >= @gate_d4_ce_high) || (AP >= @ms2_ap_min && CE >= @gate_d4_ce_high)))) => SET_FLAG:ms2_hasil_cukup=1; IF:!FLAG:ms2_hasil_baik && !FLAG:ms2_hasil_cukup => SET_FLAG:ms2_hasil_buruk=1',
 1);
