# BAB 3
# METODOLOGI DAN PERANCANGAN SISTEM

## 3.1 Metodologi Penelitian dan Pengumpulan Data Survei

Penelitian ini menggunakan pendekatan rekayasa perangkat lunak berbasis data empiris (*data-driven serious game engineering*) yang terdiri atas empat tahapan berurutan: (1) pengumpulan dan pembersihan data survei adaptasi mahasiswa Indonesia di Tiongkok, (2) penurunan matematis parameter permainan beserta penetapan invarian metodologis, (3) implementasi arsitektur modular *data-driven* pada Unity 6 dengan lapisan simulasi murni C# (*Pure C# Simulation Layer*) dan basis data SQLite tertanam, serta (4) kalibrasi *balancing* 60 hari dan verifikasi pengujian otomatis.

Data empiris dikumpulkan melalui kuesioner Google Form bertajuk *"Survei Adaptasi Sosiokultural & Manajemen Waktu Mahasiswa Indonesia di China"* pada 5–6 November 2026 dengan jumlah responden $n = 32$ mahasiswa Indonesia yang sedang atau pernah menempuh studi di *Shandong University of Science and Technology* (SDUST), Qingdao. Seluruh data mentah diaudit dan dibersihkan ke dalam berkas [Survei_Adaptasi_Data_Bersih.xlsx](file:///d:/Folder%20dio/Porto/My%20project%20(1)/Assets/Claude%20outputs/Survei_Adaptasi_Data_Bersih.xlsx) dengan enam aturan pembersihan yang terdokumentasi pada sheet `Log_Pembersihan` (23 catatan perubahan):

1. **Pemecahan Checkbox Berbasis Teks Penuh:** Jawaban pilihan jamak (*checkbox*) dipecah berdasarkan teks opsi lengkap, bukan tanda koma, karena sebagian opsi mengandung tanda koma internal (mis. *"Mudah cemas, stres, atau rindu rumah"*).
2. **Penggabungan Kategori "Lainnya":** Jawaban terbuka bermakna sama digabung ke kategori bertanda `Lainnya:` (mis. *"tidak izin resmi (bolos/pakai jatah absen)"* pada Q8 untuk R02 dan R10; *"berkomunikasi dengan warga/teman lokal"* pada Q9 untuk R04, R14, dan R18).
3. **Penghapusan Jawaban Tidak Bermakna dan Data Pribadi (PII):** Jawaban tidak bermakna pada Q10 (`"idk"` pada R22 dan `"."` pada R23) dihapus, serta data pribadi berupa nomor kontak pada Q15 (R02) dihapus sebelum pengolahan.
4. **Standardisasi Entitas dan Koreksi Rujukan Responden:** Penamaan universitas dan jurusan diseragamkan, sedangkan cerita salah pesan menu makanan halal (*dua rice bowl ayam, mendapat satu ayam dan satu braised pork*) diverifikasi berasal dari responden **R10** (dikoreksi dari catatan awal R01 pada perbaikan prioritas P5).
5. **Transparansi Jawaban Kontradiktif:** Empat responden (R13, R17, R18, R20) memilih opsi *"Tidak berdampak apa-apa"* bersamaan dengan dampak isolasi lain pada Q13; data dibiarkan apa adanya tanpa manipulasi dan dicatat untuk kehati-hatian interpretasi.
6. **Perhitungan Persentase:** Pada soal *checkbox*, persentase dihitung terhadap jumlah responden ($n = 32$), sehingga total persentase dalam satu soal dapat melebihi 100%.

---

## 3.2 Rekapitulasi Hasil Survei Empiris ($n = 32$)

### 3.2.1 Profil Responden dan Progresi Kemahiran Bahasa Mandarin (HSK)

Komposisi jenis program dan lama tinggal responden (Q2) didominasi oleh mahasiswa program gelar lebih dari 1 tahun sebanyak 15 responden (46,9%), diikuti program bahasa (*Language Course*) 10 responden (31,3%), program gelar kurang dari 1 tahun 4 responden (12,5%), pertukaran pelajar (*Student Exchange*) 2 responden (6,3%), dan program *double degree* 2+2 sebanyak 1 responden (3,1%).

Tabulasi silang kemampuan Mandarin saat pertama tiba dibandingkan saat survei dilakukan (sheet `HSK`) disajikan pada **Tabel 3.1**.

**Tabel 3.1** Matriks Transisi Kemampuan Bahasa Mandarin (HSK) Responden ($n = 32$)

| Saat Tiba \ Saat Ini | HSK 0 (Belum Bisa) | HSK 1–2 (Dasar) | HSK 3–4 (Menengah) | HSK 5–6 (Lancar) | Total |
| :--- | :---: | :---: | :---: | :---: | :---: |
| **HSK 0 (Belum Bisa)** | 4 | 7 | 3 | 0 | **14 (43,8%)** |
| **HSK 1–2 (Dasar)** | 0 | 5 | 5 | 1 | **11 (34,4%)** |
| **HSK 3–4 (Menengah)** | 0 | 0 | 5 | 1 | **6 (18,8%)** |
| **HSK 5–6 (Lancar)** | 0 | 0 | 0 | 1 | **1 (3,1%)** |
| **Total** | **4 (12,5%)** | **12 (37,5%)** | **13 (40,6%)** | **3 (9,4%)** | **32 (100%)** |

Dari **Tabel 3.1**, sebanyak **43,8% (14/32)** responden tiba pada level HSK 0, dan **53,1% (17/32)** mengalami kenaikan kelompok level HSK (sementara 46,9% tetap dan 0% turun). Temuan ini menjadi dasar penetapan nilai awal kemahiran bahasa (*Language Proficiency* / `LP = 5`, tier HSK 0) dan target kalibrasi progresi bahasa selama 60 hari ke kisaran HSK 1–2 untuk pemain seimbang (*Balanced*) serta HSK 3–4 untuk pemain yang berfokus penuh pada studi (*PureAcademic*).

### 3.2.2 Rekapitulasi Frekuensi Rutinitas, Tekanan, Etika, dan Sosialisasi (Q4–Q14)

Ringkasan frekuensi jawaban pada butir-butir utama survei disajikan pada **Tabel 3.2** dan divisualisasikan pada **Gambar 3.1**.

**Tabel 3.2** Rekapitulasi Frekuensi Empiris Survei Adaptasi Mahasiswa Indonesia di Tiongkok ($n = 32$)

| Dimensi & Kode Soal | Kategori / Opsi Jawaban | Jumlah ($f$) | Persentase (%) | Pemanfaatan pada Gim |
| :--- | :--- | :---: | :---: | :--- |
| **Q4a–c Rutinitas Harian** | Pagi: Kuliah/Lab · Belajar · Sosial · Istirahat | 32 · 11 · 10 · 2 | 100,0 · 34,4 · 31,3 · 6,3 | Pagi hari kerja terkunci `AK-01` |
| | Siang: Kuliah/Lab · Sosial · Belajar · Istirahat | 26 · 20 · 14 · 6 | 81,3 · 62,5 · 43,8 · 18,8 | Lab wajib Sel/Kam (`AK-02`), slot bebas |
| | Malam: Istirahat · Sosial · Belajar · Kuliah | 24 · 19 · 18 · 12 | 75,0 · 59,4 · 56,3 · 37,5 | Tidur awal (`PU-01`) vs begadang |
| **Q5 Prioritas Akhir Pekan** | Seimbang · Outing · Riset/Lab · Istirahat Total | 10 · 8 · 7 · 7 | 31,3 · 25,0 · 21,9 · 21,9 | `SO-07`, `AK-05`, `PU-03` |
| **Q6 Puncak Burnout** | UAS / Evaluasi Proyek Lab | 22 | 68,8 | Modifier MH Akademik $\times 1,69$ (H54–60) |
| | Bulan Awal Kedatangan | 15 | 46,9 | Modifier MH Semua $\times 1,47$ (H1–7) |
| | Periode UTS | 10 | 31,3 | Modifier MH Akademik $\times 1,31$ (H25–30) |
| | Musim Dingin / Cuaca Ekstrem | 7 | 21,9 | Modifier PH Semua $\times 1,22$ (H50–60) |
| | Beban Konstan Tiap Minggu | 7 | 21,9 | Penalti hari tanpa sosial: `MH −5` |
| **Q7 Dampak Begadang** | Sulit Fokus (*Brain Fog*) | 25 | 78,1 | Ambang paling ringan (`MH < 40`) |
| | Cemas / Stres / *Homesick* | 19 | 59,4 | Ambang kedua (`MH < 25`) |
| | Fisik Drop / Jatuh Sakit | 13 | 40,6 | Status Sakit (`PH < 15`) |
| | Mengisolasi Diri (*Withdrawn*) | 12 | 37,5 | Ambang terberat (`MH < 15`) |
| **Q8 Prosedur Izin Sakit** | Chat WeChat ke *Laoshi* | 16 | 50,0 | `IZ-01` (dengan cek etika Q10) |
| | Formulir Portal Kampus (+ Surat Dokter 5) | 6 (+5) | 18,8 (+15,6) | `IZ-02` (syarat `AL >= 1` atau `LP >= 25`) |
| | Tidak Izin Resmi / Bolos* | 2 | 6,3 | `IZ-03` (`AT −5`, `GX −10`, `Rumor +5`) |
| **Q9 Kesulitan Bahasa** | Administrasi / Imigrasi | 15 | 46,9 | `UR-01` (gerbang tertinggi: `LP >= 45`) |
| | Pesan Makanan Halal | 14 | 43,8 | `UR-02` (`LP >= 20`, event salah menu R10) |
| | Penjelasan Cepat Dosen di Lab | 14 | 43,8 | `AK-02` (`LP < 30` $\rightarrow$ gain AP $\times 0,5$) |
| | Ambil Paket *Kuaidi* | 13 | 40,6 | `UR-03` (`LP >= 15` dan `AL >= 1`) |
| | Berobat di Klinik / RS | 13 | 40,6 | `UR-04` (`LP >= 35` atau pendamping) |
| **Q10 Tabu WeChat *Laoshi*** | Chat Larut Malam (> 21.00/22.00) | 19 | 59,4 | Penalti `GX −6` |
| | Sapaan Santai *nǐ* (你) bukan *nín* (您) | 16 | 50,0 | Penalti `GX −5` |
| | Langsung ke Inti Tanpa Salam & Identitas | 13 | 40,6 | Penalti `GX −4` |
| | Membantah Koreksi Dosen di Grup Kelas | 12 | 37,5 | Penalti `GX −4` (Event `1401`) |
| | Mengirim Pesan Suara (*Voice Note*) | 8 | 25,0 | Penalti `GX −3` |
| **Q11 Menolak Ajakan** | Menolak Halus + Janji Waktu Pengganti | 13 | 40,6 | `DECLINE_SOFT_PROMISE` (`ΔGX 0` + janji 3 hari) |
| | Lugas & Terbuka Saat Itu Juga | 9 | 28,1 | `DECLINE_BLUNT` (`ΔGX −3`) |
| | Iyakan di Depan Umum, Bahas Privat | 8 | 25,0 | `DECLINE_PUBLIC_YES` (`ΔGX −4`) |
| | Diam / Pakai Teman Penengah | 2 | 6,3 | `DECLINE_SILENT` (`ΔGX −8`, `LN +5`) |
| **Q12 Membangun Keakraban** | Makan Bersama / *Milk Tea* | 17 | 53,1 | `SO-01` (`GX +10`, patokan bobot 1,00) |
| | Menyapa Duluan via WeChat | 16 | 50,0 | `SO-02` (`GX +5`, aksi cepat tanpa slot) |
| | Berbagi Camilan Indonesia | 15 | 46,9 | `SO-03` (`GX +9`, stok awal 5) |
| | Belajar Bersama · Game / Olahraga Malam | 13 · 13 | 40,6 · 40,6 | `SO-04`, `SO-05`, `SO-06` (`GX +8`) |
| **Q13 Dampak Isolasi Diri** | Rekan Berhenti Mengajak | 15 | 46,9 | Ambang `LN >= 40` (hentikan inisiatif NPC) |
| | Tidak Berdampak Apa-Apa | 14 | 43,8 | Laju *decay* dibuat pelan (5/hari) |
| | Hubungan Terasa Canggung | 13 | 40,6 | Ambang `LN >= 60` (gain GX $\times 0,5$) |
| | Ketinggalan Info Tugas/Lab | 11 | 34,4 | Ambang `LN >= 75` (`AT/AP −3` per NPC saat ujian) |
| | Dianggap Tertutup / Gosip | 7 | 21,9 | Ambang `LN >= 90` (`rumor_contribution +5/hari`) |
| **Q14 Persiapan Terpenting** | *Survival Mandarin* · Aplikasi Lokal · Mental | 23 · 22 · 20 | 71,9 · 68,8 · 62,5 | Stat `LP`, stat baru `AL` (`UR-05`), `MH` awal 70 |

![Gambar 3.1 Ringkasan Empiris Survei Adaptasi Mahasiswa Indonesia di Tiongkok (n = 32)](figures/fig_3_1_survei_empiris.png)

*Gambar 3.1 Ringkasan empiris hasil survei adaptasi ($n = 32$) untuk puncak burnout (Q6), dampak begadang (Q7), pelanggaran etika WeChat ke Laoshi (Q10), dan matriks transisi kemampuan Mandarin HSK.*

---

## 3.3 Pemodelan Parameter, Rumus Turunan Survei, dan Tujuh Invarian Metodologis

Untuk menghilangkan penetapan angka yang bersifat arbitrer, penelitian ini menyimpan persentase mentah survei (`*_pct = f / 32`) di tabel `tbl_balance_config` dan menghitung nilai penalti maupun pengalinya secara langsung melalui kelas murni C# `BalanceConfig.cs` menggunakan **tiga rumus turunan matematis**:

1. **Pengali Biaya Kalender (Q6):**
   $$\text{Pengali} = 1 + p_i$$
   Contoh: periode UAS ($p = 22/32 = 0,6875$) menghasilkan pengali $\times 1,6875$; awal kedatangan ($15/32 = 0,46875$) menghasilkan $\times 1,46875$. Jika dua jendela tumpang tindih pada stat yang sama, sistem mengambil nilai pengali terbesar (`Math.Max`) agar biaya tidak meledak secara eksponensial.
2. **Penalti Pelanggaran Etika WeChat ke *Laoshi* (Q10):**
   $$\Delta \text{GX}_{\text{tabu}} = -\operatorname{RoundHalfAwayFromZero}(10 \times p_i)$$
   Contoh: chat larut malam ($19/32 = 59,4\%$) $\rightarrow -6$; pakai *nǐ* ($16/32 = 50,0\%$) $\rightarrow -5$; tanpa salam/identitas ($13/32 = 40,6\%$) $\rightarrow -4$; membantah di grup ($12/32 = 37,5\%$) $\rightarrow -4$; *voice note* ($8/32 = 25,0\%$) $\rightarrow -3$.
3. **Konsekuensi Respons Menolak Ajakan (Q11):**
   $$\Delta \text{GX}_{\text{tolak}} = -\operatorname{RoundHalfAwayFromZero}\!\left(10 \times \left(1 - \frac{p_i}{p_{\max}}\right)\right)$$
   Dengan $p_{\max} = 13/32$ (menolak halus + janji $\rightarrow 0$ langsung, disertai mekanisme janji 3 hari `+5` bila ditepati atau `-10` bila diingkari), respons lugas menghasilkan $-3$, mengiyakan lalu bahas privat $-4$, dan diam/menghindar $-8$ disertai `loneliness +5`.

Aturan pembulatan didefinisikan secara eksplisit untuk menghindari *banker's rounding*: pembulatan penalti memakai `MidpointRounding.AwayFromZero`, biaya yang terkena pengali dibulatkan ke atas (`CeilCost`), sedangkan perolehan (*gain*) yang terkena pengali $< 1$ (seperti *Brain Fog* $\times 0,5$) dibulatkan ke bawah dengan batas minimum 1 (`FloorGainMin1`).

### Tujuh Invarian Metodologis Survei

Selama proses kalibrasi *balancing* 60 hari, besaran absolut perolehan stat (*gain*), pemulihan tidur, dan ambang lulus ujian boleh disetel ulang, **tetapi tujuh invarian berikut wajib dipertahankan** (diverifikasi otomatis oleh `BalancingTargetVerificationTests.Invariants_AllSevenSurveyInvariantsHold`):

1. Ketiga rumus turunan Q6, Q10, dan Q11 tidak diubah.
2. Urutan bobot *Guanxi* aktivitas sosial mengikuti Q12: `SO-01 (10) ≥ SO-03 (9) ≥ SO-04 (8) = SO-05 (8) = SO-06 (8)`, dengan `SO-02 (5)` sebagai aksi cepat tanpa slot.
3. Urutan ambang status efek mengikuti Q7: *Brain Fog* (`MH < 40`) terpicu paling dulu, disusul *Homesick* (`MH < 25`), lalu *Menarik Diri* (`MH < 15`).
4. Urutan ambang *loneliness* mengikuti Q13: berhenti mengajak (`40`) < canggung (`60`) < ketinggalan info (`75`) < rumor NPC (`90`).
5. Urutan gerbang bahasa mengikuti Q9: *kuaidi* (`15`) < makanan halal (`20`) < portal kampus (`25`) < praktikum lab (`30`) < klinik (`35`) < administrasi imigrasi (`45`).
6. Rasio relatif biaya antaraktivitas dalam kategori yang sama tetap konsisten (mis. `AK-02` lebih berat fisik daripada `AK-01`; `SO-06` olahraga lebih berat fisik daripada `SO-05` gim).
7. Arah efek terjaga: tidak ada aktivitas kategori Sosial yang menurunkan `MH` kecuali `SO-04` (belajar bersama), dan tidak ada aktivitas Pemulihan yang memberikan perolehan akademik (`AT`/`AP`).

### Parameter Stat Pemain dan Katalog Aktivitas

Permainan melacak tujuh stat pemain pada `tbl_player_stats` (seluruhnya dibatasi `0–100`, kecuali `AL` `0–4`): `PH` (awal 100), `MH` (awal 70), `LP` (awal 5, dipetakan ke 4 tier HSK: `0–24 HSK 0`, `25–49 HSK 1–2`, `50–74 HSK 3–4`, `75–100 HSK 5–6`), `CE` (awal 10), `AT` (awal 20), `AP` (awal 20), serta kolom baru `app_literacy` / `AL` (awal 0, melacak 4 aplikasi lokal: WeChat Pay, Alipay, Taobao, Baidu Maps). Katalog `tbl_activities` memuat **27 baris** yang terdiri atas 25 aktivitas turunan survei (6 Akademik `AK-01..06`, 7 Sosial `SO-01..07`, 4 Pemulihan `PU-01..04`, 5 Urusan Harian `UR-01..05`, 3 Izin `IZ-01..03`) dan 2 aktivitas sistem (`SO-90` laporan progres dosen serta `UR-06` pengambilan kartu izin tinggal 14 hari pasca `UR-01`).

---

## 3.4 Arsitektur Perangkat Lunak, Skema Basis Data, dan Sistem Event Terkondisi

### 3.4.1 Arsitektur Modular dan Lapisan Simulasi Murni C#

Untuk menjamin kesetaraan penuh antara permainan waktu nyata dan simulator *headless*, sistem memisahkan logika inti ke dalam direktori `Assets/Scripts/Core/Simulation/` yang murni C# (tanpa ketergantungan `MonoBehaviour`):

- **`BalanceConfig` & `ActivityDefinition`:** Membaca dan melakukan *cache* atas `tbl_balance_config` (103 kunci) serta `tbl_activities` (27 baris), sekaligus menghitung gerbang naskah dinamis (`gate_d4_lp = start_lp + 2 × AK-04.delta_lang = 9`, `gate_d4_ce = start_ce + SO-01.delta_etiq = 15`).
- **`SimState`, `StatusEffects`, `CalendarModifiers`, `CalendarDays`, `NpcPresence`, `EtiquetteRules`, & `ActivityRules`:** Mengevaluasi ketersediaan aksi (`Check`), menghitung delta akhir setelah status/kalender/gerbang (`Resolve`), menerapkan hasil (`ApplyOutcome`), dan memproses akhir hari (`AdvanceEndOfDay`).
- **`SimConditionEvaluator`, `EventEngineModels`, & `SimEventRunner`:** Menyatukan evaluasi ekspresi kondisi deklaratif (`@kunci`, `FLAG:`, `PROMISE:`, `STATUS:`, `DONE:`, `BLOCK:`, `KNOWN:`, `AWAY:`, `PRESENT:`, `APP:`, `TAHU_INFO_GRUP`, dan ekspresi kurung bersarang) serta pemrosesan aksi *event* baik di *runtime* (`EventManager`, `EventActionRunner`) maupun di `HeadlessSimulationRunner`.

### 3.4.2 Skema Basis Data SQLite dan Perapian Fase B

Basis data tertanam (`Assets/StreamingAssets/game_database.db`) terdiri atas **35 tabel** yang dikelola oleh `DatabaseManager.cs` dengan mekanisme penyegaran otomatis berbasis hash MD5 template saat aplikasi dibuka (sambil mempertahankan tabel simpanan dan telemetri di `persistentDataPath`). Tabel-tabel kunci meliputi:

1. **Konfigurasi & Katalog Konten:** `tbl_activities` (27 baris), `tbl_balance_config` (103 kunci), `tbl_calendar_days` (60 hari kalender dengan 40 hari kerja, libur *Zhongqiu* H12, *Guoqing* H18–24, serta masuk pengganti *调休* H7 & H27), `tbl_weather_calendar` (60 hari cuaca tetap: 36 Cerah, 15 Berawan, 9 HujanBadai), dan `tbl_npc_presence` (ketidakhadiran pulang kampung saat Libur Nasional: Yang Mei H18–24, Li Haoran H18–21).
2. **Naratif & Event Engine:** `tbl_events` (**80 *event***: 76 aktif, 4 *event* lama yang bentrok dinonaktifkan via `is_enabled = 0`), `tbl_dialogue_nodes` (**1.460 node**), `tbl_dialogue_options` (**311 opsi**), `tbl_event_log`, `tbl_promises`, `tbl_venues`, `tbl_npc_preferences`, dan `tbl_morning_greetings`.
3. **Penyimpanan Multi-Slot Paralel:** `tbl_save_metadata`, `tbl_save_player_stats`, `tbl_save_npc_relations`, `tbl_save_story_flags`, `tbl_save_promises`, `tbl_save_event_log`, serta `tbl_telemetry_snapshots`.

Pada tahap perapian skema (Fase B), 28 kolom ganda warisan pada `tbl_events` (49 $\rightarrow$ 39 kolom) dan `tbl_dialogue_options` (47 $\rightarrow$ 29 kolom) dilipat dan dibersihkan secara idempoten melalui `DatabaseManager.CleanupLegacySchemaColumns`, serta penulisan ganda ke tabel cermin lama `tbl_game_events` dipensiunkan.

### 3.4.3 Mesin Event Terkondisi dan Determinisme Penuh

Mesin *event* (`EventManager.cs`) mengeksekusi empat titik pemicu (*trigger point*) deklaratif: `BLOCK_START`, `AFTER_ACTIVITY`, `STATUS_ONSET`, dan `END_OF_DAY`, dengan mode pengulangan (`ONCE`, `ONCE_PER_DAY`, `ONCE_PER_ONSET`, `FIRST_FULL_THEN_TOAST`) dan pita prioritas **P40 hingga P100** (P100 darurat Burnout, P90–96 wajib/kedatangan/rumor, P80–88 cerita utama & debut NPC, P70–78 onset status & gagal bahasa, P60–66 adaptasi & kalender, P40–55 sosial & opsional).

Untuk memenuhi klaim metodologis bahwa hasil simulasi dapat direproduksi secara ilmiah, seluruh pemakaian `UnityEngine.Random` / `System.Random` di kode *runtime* dihapus total (**0 kemunculan**). Cuaca harian dibaca dari `tbl_weather_calendar`, sapaan pagi (`MorningGreetingManager`) memilih NPC dengan *Guanxi* tertinggi (seri dipecahkan oleh `npc_id` terkecil) dan baris modulo hari, sedangkan dialog kasual (`RelationshipProgressionManager`) memakai indeks deterministik `(currentDay + npcId) % count`. Selain itu, NPC yang belum dikenal secara naratif—Yang Mei (`103`, debut Hari 4) dan Li Haoran (`102`, debut Hari 8)—diinisialisasi dengan `affection_state = -1` sehingga dikecualikan dari menu sosial, kontak ponsel, peluruhan *loneliness*, dan sapaan pagi hingga *event* debutnya selesai.

### 3.4.4 Ringkasan Keputusan Desain Terbuka

Seluruh 10 butir pada `06_KEPUTUSAN_TERBUKA.md` dan 5 keputusan pada `08_PERBAIKAN_PRIORITAS.md` diterapkan menggunakan konfigurasi agar mudah diubah tanpa mengubah logika inti: kolom `app_literacy` (0–4), kunci terpisah `decline_*_laoshi_pct` untuk dosen, pemisahan skala `globalRumorLevel` (50/80/100) dengan efek individu Q13 (40/60/75/90), pembatasan clamp stat `0–100`, pemisahan jendela musim dingin (H50–60) dari cuaca harian, jadwal lab wajib Selasa/Kamis Siang via `locked_slot_rule`, serta penghapusan seluruh penanda `[TODO-NARASI]` pada antarmuka `WeChatComposerUI` dan node *fallback* pra-demo.
