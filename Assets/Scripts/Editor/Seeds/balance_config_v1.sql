-- ============================================================================
-- Seed Konfigurasi Balancing v1 (tbl_balance_config)
-- Sumber: Assets/AgentDocs/01_STAT.md, 03_MODIFIER_DAN_ATURAN.md, 06_KEPUTUSAN_TERBUKA.md
-- Persentase mentah (*_pct) disimpan sebagai rasio responden / 32; nilai turunan
-- dihitung langsung oleh BalanceConfig di C# mengikuti rumus metodologi Bab 3.
-- Idempoten: menggunakan INSERT OR REPLACE.
-- ============================================================================

INSERT OR REPLACE INTO tbl_balance_config (config_key, value, source, notes) VALUES
-- 1. Nilai awal stat (New Game & Simulator)
('start_ph', 100, '01_STAT.md', 'Physical Health awal pemain'),
('start_mh', 70, 'Q6 47% (15/32)', 'Mental Health awal pemain (tekanan awal kedatangan)'),
('start_lp', 5, 'Q2 44% HSK 0', 'Language Proficiency awal pemain (survival Mandarin)'),
('start_ce', 10, '01_STAT.md', 'Cultural Etiquette awal pemain'),
('start_at', 20, '01_STAT.md', 'Academic Theoretical awal pemain'),
('start_ap', 20, '01_STAT.md', 'Academic Practical awal pemain'),
('start_snack_stock', 5, 'Q12 47% (SO-03)', 'Stok awal camilan Indonesia untuk SO-03'),

-- 2. Pemulihan tidur & istirahat
('rest_recover_ph', 30, 'Q4c 75% (PU-01)', 'Pemulihan PH saat Tidur Lebih Awal (PU-01)'),
('rest_recover_mh', 25, 'Q4c 75% (PU-01) / Rebalance 60d', 'Pemulihan MH saat Tidur Lebih Awal (PU-01)'),
('late_recover_ph', 8, 'Q7 begadang / Rebalance 60d', 'Pemulihan PH saat begadang (blok Malam dipakai aktivitas lain)'),
('late_recover_mh', 1, 'Q7 begadang / Rebalance 60d (Fase 7f)', 'Pemulihan MH saat begadang (blok Malam dipakai aktivitas lain)'),
('sleep_recover_cap', 90, 'Penyeimbangan tidur 25 Des 2026', 'Batas atas PH/MH dari pemulihan tidur malam (awal maupun larut)'),
('nap_recover_ph', 15, 'Q4b 19% (PU-02)', 'Pemulihan PH saat Istirahat di Asrama (PU-02)'),
('nap_recover_mh', 5, 'Q4b 19% (PU-02)', 'Pemulihan MH saat Istirahat di Asrama (PU-02)'),
('burnout_recover_ph', 25, 'BurnoutSystem / Rebalance 60d', 'Pemulihan darurat PH pasca Burnout'),
('burnout_recover_mh', 45, 'BurnoutSystem / Rebalance 60d', 'Pemulihan darurat MH pasca Burnout'),
('burnout_penalty_ce', -5, 'BurnoutSystem lama', 'Penalti CE pasca Burnout'),
('burnout_penalty_at', -2, 'BurnoutSystem / Rebalance 60d', 'Penalti AT pasca Burnout'),
('pu04_homesick_mh', 20, 'Q7 59% (PU-04)', 'Pemulihan MH bonus PU-04 saat status Homesick aktif'),

-- 3. Beban konstan harian
('no_social_day_mh_penalty', -5, 'Q6 22% (7/32)', 'Penalti MH di akhir hari bila 0 interaksi sosial hari itu'),

-- 4. Modifier kalender (Q6: pengali biaya = 1 + pct, n = 32)
('cal_uas_pct', 0.6875, 'Q6 UAS 22/32', 'Persentase responden menyebut UAS/proyek lab sebagai puncak burnout'),
('cal_uas_start', 54, '03_MODIFIER_DAN_ATURAN.md', 'Hari mulai jendela UAS'),
('cal_uas_end', 60, '03_MODIFIER_DAN_ATURAN.md', 'Hari selesai jendela UAS'),
('cal_arrival_pct', 0.46875, 'Q6 Bulan awal 15/32', 'Persentase responden menyebut bulan awal kedatangan'),
('cal_arrival_start', 1, '03_MODIFIER_DAN_ATURAN.md', 'Hari mulai jendela kedatangan'),
('cal_arrival_end', 7, '03_MODIFIER_DAN_ATURAN.md', 'Hari selesai jendela kedatangan'),
('cal_uts_pct', 0.3125, 'Q6 UTS 10/32', 'Persentase responden menyebut UTS'),
('cal_uts_start', 25, '03_MODIFIER_DAN_ATURAN.md / ev145x 0.3(b)', 'Hari mulai jendela UTS (Kamis 8 Okt pasca Libur Hari Nasional)'),
('cal_uts_end', 30, '03_MODIFIER_DAN_ATURAN.md', 'Hari selesai jendela UTS'),
('cal_winter_pct', 0.21875, 'Q6 Musim dingin 7/32', 'Persentase responden menyebut musim dingin/cuaca ekstrem'),
('cal_winter_start', 50, '03_MODIFIER_DAN_ATURAN.md', 'Hari mulai jendela musim dingin'),
('cal_winter_end', 60, '03_MODIFIER_DAN_ATURAN.md', 'Hari selesai jendela musim dingin'),

-- 5. Ambang & efek status efek (Q7)
('brainfog_mh_below', 40, 'Q7 78% (25/32)', 'MH < 40 memicu Brain Fog'),
('homesick_mh_below', 25, 'Q7 59% (19/32)', 'MH < 25 memicu Homesick'),
('withdrawn_mh_below', 15, 'Q7 38% (12/32)', 'MH < 15 memicu Menarik Diri'),
('sick_ph_below', 15, 'Q7 41% (13/32)', 'PH < 15 memicu Sakit'),
('brainfog_gain_mult', 0.5, 'Q7 / Proposal', 'Pengali semua gain positif non-PH/MH saat Brain Fog'),
('homesick_social_mh_mult', 0.5, 'Q7 Homesick', 'Pengali gain MH dari aktivitas sosial saat Homesick'),
('withdrawn_extra_loneliness', 5, 'Q7 Menarik Diri', 'Tambahan loneliness harian semua NPC saat Menarik Diri'),
('lab_low_lp_ap_mult', 0.5, 'Q9 44% (AK-02)', 'Pengali gain AP pada AK-02 bila LP < gate_lp_lab'),
('sick_izin_ph_recover', 10, '02_AKTIVITAS.md (IZ-*)', 'Pemulihan PH istirahat pagi pada seluruh pilihan IZ-*'),
('so04_high_ce_threshold', 40, 'Proposal Tabel 3.5 (SO-04)', 'Ambang CE agar SO-04 memberi pengurangan loneliness tinggi'),
('so04_high_ce_ln_reduce', 50, 'Proposal Tabel 3.5 (SO-04)', 'Nilai reduksi loneliness SO-04 saat CE >= 40'),

-- 6. Gerbang bahasa (Q9: urutan wajib kuaidi < food < portal < lab < clinic < admin)
('gate_lp_kuaidi', 15, 'Q9 41% (UR-03)', 'Gerbang LP ambil paket kuaidi'),
('gate_lp_food', 20, 'Q9 44% (UR-02)', 'Gerbang LP pesan makanan halal'),
('gate_lp_portal', 25, 'Q8 19% (IZ-02)', 'Gerbang LP formulir izin portal kampus (alternatif AL >= 1)'),
('gate_lp_lab', 30, 'Q9 44% (AK-02)', 'Gerbang LP memahami penjelasan dosen di lab'),
('gate_lp_clinic', 35, 'Q9 41% (UR-04)', 'Gerbang LP berobat ke klinik (penyesuaian realisme)'),
('gate_lp_admin', 45, 'Q9 47% (UR-01)', 'Gerbang LP administrasi / imigrasi'),
('companion_min_guanxi', 30, '01_STAT.md (UR-01/04)', 'Guanxi minimum NPC pendamping untuk melewati gerbang bahasa'),

-- 7. Dampak isolasi NPC (Q13) & ambang rumor
('ln_stop_invite', 40, 'Q13 47% (15/32)', 'Loneliness >= 40: NPC berhenti mengajak / event inisiatif'),
('ln_awkward', 60, 'Q13 41% (13/32)', 'Loneliness >= 60: Hubungan canggung (gain GX x0.5)'),
('ln_miss_info', 75, 'Q13 34% (11/32)', 'Loneliness >= 75: Ketinggalan info tugas/lab saat UTS/UAS'),
('ln_rumor', 90, 'Q13 22% (7/32)', 'Loneliness >= 90: rumor_contribution +5/hari'),
('ln_awkward_gain_mult', 0.5, 'Q13 Hubungan canggung', 'Pengali gain Guanxi saat hubungan canggung'),
('ln_miss_info_acad_penalty', -3, 'Q13 Ketinggalan info', 'Penalti AT & AP per rekan sekelas di ambang >= 75 saat UTS/UAS'),
('ln_rumor_per_day', 5, 'Q13 / SocialManager', 'Penambahan rumor_contribution harian bila loneliness >= ln_rumor'),
('rumor_level1_ln', 50, '06 #3 (SocialManager lama)', 'Ambang loneliness untuk globalRumorLevel 1'),
('rumor_level2_ln', 80, '06 #3 (SocialManager lama)', 'Ambang loneliness untuk globalRumorLevel 2'),
('rumor_level3_value', 100, '06 #3 (SocialManager lama)', 'Ambang loneliness / rumor_contribution untuk Ledakan Rumor Level 3'),

-- 8. Etika chat Tongxin ke Laoshi (Q10: penalti = -round(10 * pct), n = 32)
('wechat_late_pct', 0.59375, 'Q10 19/32', 'Pelanggaran: chat larut malam -> penalti -6'),
('wechat_ni_pct', 0.5, 'Q10 16/32', 'Pelanggaran: pakai ni bukan nin -> penalti -5'),
('wechat_no_greeting_pct', 0.40625, 'Q10 13/32', 'Pelanggaran: tanpa salam & identitas -> penalti -4'),
('wechat_voice_pct', 0.25, 'Q10 8/32', 'Pelanggaran: kirim voice note -> penalti -3'),
('wechat_group_argue_pct', 0.375, 'Q10 12/32', 'Pelanggaran: membantah koreksi di grup -> penalti -4'),
('wechat_pass_ce_greet', 1, '03 bagian D (SO-02)', 'Bonus CE saat SO-02 ke Laoshi lolos semua cek etika'),
('wechat_pass_ce_izin', 2, '03 bagian D (IZ-01)', 'Bonus CE saat IZ-01 ke Laoshi lolos semua cek etika'),

-- 9. Respons menolak ajakan / beda pendapat (Q11: kehilangan = -round(10 * (1 - pct/max_pct)))
('decline_soft_pct', 0.40625, 'Q11 13/32', 'Menolak halus + janji waktu pengganti (max pct -> 0)'),
('decline_blunt_pct', 0.28125, 'Q11 9/32', 'Lugas & terbuka saat itu juga -> -3'),
('decline_public_yes_pct', 0.25, 'Q11 8/32', 'Iyakan di depan umum, bahas privat -> -4'),
('decline_silent_pct', 0.0625, 'Q11 2/32', 'Diam / pakai teman penengah -> -8'),
('decline_silent_loneliness', 5, '03 bagian E', 'Tambahan loneliness NPC saat respons DECLINE_SILENT'),
('decline_soft_laoshi_pct', 0.40625, '06 #2 (default = peer)', 'Persentase menolak halus ke dosen (mudah diganti literatur Mianzi)'),
('decline_blunt_laoshi_pct', 0.28125, '06 #2 (default = peer)', 'Persentase lugas ke dosen (mudah diganti literatur Mianzi)'),
('decline_public_yes_laoshi_pct', 0.25, '06 #2 (default = peer)', 'Persentase iyakan depan umum ke dosen (mudah diganti literatur Mianzi)'),
('decline_silent_laoshi_pct', 0.0625, '06 #2 (default = peer)', 'Persentase diam ke dosen (mudah diganti literatur Mianzi)'),
('promise_window_days', 3, '03 bagian E', 'Tenggat hari menepati janji DECLINE_SOFT_PROMISE'),
('promise_kept_gx', 5, '03 bagian E', 'Bonus GX saat janji ditepati sebelum tenggat'),
('promise_broken_gx', -10, '03 bagian E', 'Penalti GX saat janji lewat tenggat'),

-- 10. Bolos & Administrasi wajib minggu 1
('bolos_at_penalty', -5, '02_AKTIVITAS.md (IZ-03)', 'Penalti AT saat Bolos Tanpa Izin'),
('bolos_gx_penalty', -10, '02_AKTIVITAS.md (IZ-03)', 'Penalti GX Xiang Bai saat Bolos Tanpa Izin'),
('bolos_rumor', 5, '02_AKTIVITAS.md (IZ-03)', 'Tambahan rumor_contribution semua relasi saat Bolos'),
('admin_deadline_day', 7, '02_AKTIVITAS.md (UR-01)', 'Batas hari wajib penyelesaian UR-01 izin tinggal'),
('admin_late_gx_penalty', -5, '02_AKTIVITAS.md (UR-01)', 'Penalti GX Xiang Bai bila UR-01 belum selesai lewat hari 7'),
('admin_late_mh_penalty', -10, 'EV-01c (teguran Xiang Bai)', 'Penalti MH saat teguran keterlambatan izin tinggal EV-01c'),
('admin_reminder_every_days', 3, '02_AKTIVITAS.md (UR-01)', 'Interval hari pengingat ulang UR-01 bila belum selesai (legacy, diganti EV-01c)'),

-- 11. Tier HSK & Ambang Kelulusan Akademik
('lp_tier1', 25, '01_STAT.md (HSK 1-2)', 'Batas bawah LP untuk HSK 1-2'),
('lp_tier2', 50, '01_STAT.md (HSK 3-4)', 'Batas bawah LP untuk HSK 3-4'),
('lp_tier3', 75, '01_STAT.md (HSK 5-6)', 'Batas bawah LP untuk HSK 5-6'),
('pass_theory', 54, '05_BALANCING / Rebalance 60d (57->54 pasca EV-01c Hari 8)', 'Ambang kelulusan AT saat UTS Hari 30'),
('pass_practice', 52, '05_BALANCING / Rebalance 60d (Fase 7f pasca event)', 'Ambang kelulusan AP saat UTS Hari 30'),
('uas_pass_theory', 85, 'Playtest 24 Des 2026', 'Ambang kelulusan AT saat UAS Hari 60'),
('uas_pass_practice', 83, 'Playtest 24 Des 2026', 'Ambang kelulusan AP saat UAS Hari 60'),

-- 12. Gerbang Naskah & Engine Event Terkondisi (07_EVENT.md 5.1)
('gate_d4_lp', 9, 'Naskah Hari 4: start_lp + 2 * delta_lang(AK-04)', 'Fallback rumus dinamis gerbang Mandarin Hari 4 & 6 (Keputusan K7)'),
('gate_d4_ce', 15, 'Naskah Hari 4: start_ce + delta_etiq(SO-01)', 'Fallback rumus dinamis gerbang Etika Hari 4'),
('gate_d4_ce_high', 25, '07_EVENT.md 5.1 / Naskah Hari 6', 'Gerbang CE tinggi pada naskah Hari 6'),
('gate_d6_ce_high', 25, '08_PERBAIKAN_PRIORITAS.md P2.1 (alias gate_d4_ce_high)', 'Alias kompatibilitas gerbang CE tinggi Hari 6'),
('gate_hanzi_read', 25, '07_EVENT.md 5.1 (lp_tier1)', 'Ambang baca hanzi tanpa terjemahan (EV-01, EV-02c)'),
('gate_ev01d_read', 15, '07_EVENT.md 5.1 (gate_lp_kuaidi)', 'Ambang baca nama dokumen pada EV-01d'),
('card_late_gx_penalty', -5, '07_EVENT.md 5.1 (Naskah EV-01d)', 'Penalti Guanxi saat terlambat ambil kartu izin tinggal'),
('card_due_offset_days', 14, '07_EVENT.md 5.1 (Naskah EV-01d)', 'Jarak hari dari UR-01 selesai hingga jadwal ambil kartu izin'),
('event_max_per_trigger', 2, '07_EVENT.md 3.2', 'Maksimal jumlah event VN berantai dalam satu titik cek'),
('ev_status_cooldown_days', 0, '07_EVENT.md 5.1', 'Jeda minimal hari antar pemicu ulang event STATUS_ONSET'),
('late_class_gain_mult', 0.5, 'Desain (bukan survei, is_survey_derived = 0)', 'Pengali gain AT saat terlambat hadir kuliah pengganti 调休 (Event 1440/1441)'),
('late_class_gx_penalty', -3, 'Desain (bukan survei, is_survey_derived = 0)', 'Penalti Guanxi Dosen Xiang Bai saat terlambat hadir kuliah pengganti 调休'),
('lib_candy_gx', 3, 'Desain (bukan survei, is_survey_derived = 0)', 'Hadiah kecil permen Edelweiss pada 1453 cabang belum akrab'),
('ms2_at_min', 38, 'ST-MS2 (bukan survei, is_survey_derived = 0)', 'Ambang AT proposal ST-MS2 (start_at + 9x AK-01 tanpa AK-03)'),
('ms2_ap_min', 36, 'ST-MS2 (bukan survei, is_survey_derived = 0)', 'Ambang AP proposal ST-MS2 (start_ap + 4x AK-02 Sel/Kam tanpa AK-05)'),
('ea1_min_gx', 30, 'ST-EA1 (story_bible §4, is_survey_derived = 0)', 'Gate Guanxi minimum Edelweiss untuk ST-EA1'),
('ea2_min_gx', 45, 'ST-EA2 (story_bible §4, is_survey_derived = 0)', 'Gate Guanxi minimum Edelweiss untuk ST-EA2'),
('ea3_min_gx', 60, 'ST-EA3 (story_bible §4, is_survey_derived = 0)', 'Gate Guanxi minimum Edelweiss untuk ST-EA3'),
('ym1_min_gx', 30, 'ST-YM1 (story_bible §4, is_survey_derived = 0)', 'Gate Guanxi minimum Yang Mei untuk ST-YM1'),
('ym2_min_gx', 45, 'ST-YM2 (story_bible §4, is_survey_derived = 0)', 'Gate Guanxi minimum Yang Mei untuk ST-YM2'),
('ym3_min_gx', 60, 'ST-YM3 (story_bible §4, is_survey_derived = 0)', 'Gate Guanxi minimum Yang Mei untuk ST-YM3'),
('lh1_min_gx', 30, 'ST-LH1 (story_bible §4, is_survey_derived = 0)', 'Gate Guanxi minimum Li Haoran untuk ST-LH1'),
('lh2_min_gx', 45, 'ST-LH2 (story_bible §4, is_survey_derived = 0)', 'Gate Guanxi minimum Li Haoran untuk ST-LH2'),
('xb1_min_gx', 20, 'ST-XB1 (story_bible §4, is_survey_derived = 0)', 'Gate Guanxi minimum Xiang Bai untuk ST-XB1'),
('xb2_min_gx', 35, 'ST-XB2 (story_bible §4, is_survey_derived = 0)', 'Gate Guanxi minimum Xiang Bai untuk ST-XB2'),
('ms3_mh_solo', -15, 'ST-MS3 (bukan survei, is_survey_derived = 0)', 'Penalti MH akhir Bab A MS3 pada jalur solo'),
('ms3_mh_dibantu', -5, 'ST-MS3 (bukan survei, is_survey_derived = 0)', 'Penalti MH akhir Bab A MS3 pada jalur dibantu'),
('ms3_mh_bantu', 6, 'ST-MS3 (bukan survei, is_survey_derived = 0)', 'Pemulihan MH per penolong di Bab B MS3 (maks 2)'),
('ms4_slot_penuh', 3, 'ST-MS4 (bukan survei, is_survey_derived = 0)', 'Jumlah blok dasar rencana Lengkap pada ST-MS4'),
('ms4_slot_inti', 1, 'ST-MS4 (bukan survei, is_survey_derived = 0)', 'Jumlah blok dasar rencana Inti pada ST-MS4'),
('ms5_at_min', 70, 'ST-MS5A (bukan survei, is_survey_derived = 0)', 'Ambang AT Presentasi Akhir H58 (dikalibrasi telemetri H58)'),
('ms5_ap_min', 70, 'ST-MS5A (bukan survei, is_survey_derived = 0)', 'Ambang AP Presentasi Akhir H58 (dikalibrasi telemetri H58)');
