# BAB 4
# IMPLEMENTASI, HASIL PENGUJIAN, DAN PEMBAHASAN

## 4.1 Hasil Implementasi Sistem dan Build *Standalone*

Sistem *Under the Same Sky* telah diimplementasikan secara penuh pada **Unity 6 (`6000.3.16f1`)** dengan basis data SQLite tertanam dan seluruh subsistem terhubung ke lapisan simulasi murni C#:

1. **Antarmuka Dinamis Berbasis Katalog (`DynamicActivityMenuUI`, `HUDController`, `WeChatComposerUI`, `PhoneUIController`):**
   - Menu aktivitas merender 27 baris dari `tbl_activities` per tab kategori (*Semua*, *Akademik*, *Sosial*, *Pemulihan*, *Urusan*, *Izin*) beserta *tooltip* prediktif yang sudah menerapkan modifier kalender dan status efek aktif, serta menampilkan alasan terkunci secara eksplisit (mis. NPC sedang pulang kampung atau status *Menarik Diri*).
   - `HUDController` menampilkan strip lencana status efek (*Brain Fog*, *Homesick*, *Sakit*, *Menarik Diri*, *Burnout*), penanda tier HSK (`HSK 0` s.d. `HSK 5–6`), serta lencana periode kalender (seperti *Libur Hari Nasional* pada Hari 18–24 dan *UTS* pada Hari 25–30).
   - `WeChatComposerUI` menyediakan penyusun pesan 4 parameter etika ke Dosen Xiang Bai (waktu kirim, sapaan `您`/`你`, salam+identitas, format teks/*voice note*) yang seluruh tag placeholder `[TODO-NARASI]`-nya telah dibersihkan pada audit pra-demo.
2. **Katalog Event Naratif (76 Aktif, 4 Nonaktif):**
   - Mencakup alur lengkap Prolog (`D_PROLOGUE_01`), rangkaian *EV-01 Urus Izin Tinggal* (`1110–1114`), *EV-02 Minggu Culture Shock* (`1120–1127`), cerita utama *Hari 4: Dua Wajah* (`104`, debut Yang Mei), *Hari 6: Kota Lama* (`106`), *Debut Li Haoran* Hari 8 (`1130`), *Onset Status* (`1201–1203`), *Gagal Bahasa Harian* (`1301–1303`), *Festival Zhongqiu* (`1430–1432`), *Tiaoxiu* (`1440–1441`), *Libur Hari Nasional* (`1450–1455`), serta *event* minor Hari 1–60 (`1460–1483`).
   - Empat *event* lama yang bentrok dengan naskah kanonik (`101`, `102`, `105`, `1101`) dinonaktifkan tanpa menghapus baris.
3. **Build *Standalone* Windows 64-bit Pertama (`UnderTheSameSky.exe`):**
   - Dikompilasi menggunakan `unity build "." --target StandaloneWindows64 --output "./Build/Windows/UnderTheSameSky.exe"` dengan **0 error kompilasi** dan ukuran total build **219,3 MB** (*User Assets* 98,9 MB).
   - Seluruh artefak wajib terverifikasi lengkap: `UnderTheSameSky.exe` (`667.648` byte), `StreamingAssets/game_database.db` (`602.112` byte, **0 `[TODO-NARASI]`**), `Plugins/x86_64/SQLite.Interop.dll` (`2.005.688` byte), dan `Managed/System.Data.SQLite.dll` (`446.136` byte).
   - *Smoke test* eksekusi `.exe` pada lingkungan Windows 11 (Direct3D 12) mengonfirmasi *MainMenuScene* termuat stabil tanpa *exception* maupun `DllNotFoundException`, serta `DatabaseManager` secara otomatis menyegarkan basis data *runtime* dari template terbaru sambil mempertahankan slot simpanan dan telemetri.

---

## 4.2 Kalibrasi Keseimbangan (*Balancing*) 60 Hari dan Verifikasi Invarian

Nilai v1 awal sebelumnya dikalibrasi secara kasar untuk rentang 28 hari sehingga meluap ketika dijalankan pada siklus penuh 60 hari (40 hari kerja). Kalibrasi ulang dilakukan secara bertahap (Fase 6, Perbaikan Prioritas 08, dan Fase 7f–7g) dengan **hanya menyetel parameter yang diizinkan** (besaran absolut *gain*, pemulihan tidur, ambang lulus UTS, serta penskalaan hadiah *event* lama) tanpa mengubah satu pun dari 7 invarian survei. Rekap perubahan parameter akhir tersaji pada **Tabel 4.1**.

**Tabel 4.1** Ringkasan Perubahan Parameter Kalibrasi Balancing 60 Hari

| Kunci / Aktivitas | Nilai v1 | Nilai Final | Alasan Penyesuaian & Dampak Simulasi 60 Hari |
| :--- | :---: | :---: | :--- |
| `AK-01.delta_theory` | `10` | `2` | Mencegah inflasi AT akibat ~21× kuliah wajib pra-UTS; membuat `PureSocial` gagal UTS (`AT 21`) sedangkan `Balanced` lulus tipis (`AT 60`). |
| `AK-02.delta_practice` | `10` | `4` | Menyelaraskan skala 60 hari dan gerbang `LP < 30` ($\times 0,5 \rightarrow +2$) agar `PureAcademic` unggul jelas di praktikum (`AP 89`). |
| `AK-04.delta_lang` | `5` | `2` | Mengalibrasi progresi bahasa ke data HSK survei: `Balanced` mencapai `LP 41` (HSK 1–2) dan `PureAcademic` menembus `LP 53` (HSK 3–4). |
| `AK-05.delta_theory / practice` | `0 / 12` | `3 / 6` | Mengimbangi hilangnya aksi riset `PureAcademic` saat *Burnout*/*Brain Fog* tanpa menjenuhkan AP terlalu dini. |
| `SO-04.delta_theory / practice / lang` | `5 / 5 / 2` | `1 / 2 / 0` | Menjaga peran utama belajar bersama pada reduksi *loneliness* Q12 agar `Balanced` tidak melampaui margin lulus tipis UTS. |
| `SO-05, SO-06, SO-07.delta_lang` | `1, 1, 2` | `0, 0, 0` | Memusatkan paparan bahasa sosial pada `SO-01` (`+1`) & urusan harian agar `PureSocial` tetap di rentang `LP 25–40` (`36`). |
| `rest_recover_mh` (`PU-01`) | `20` | `25` | Menyeimbangkan beban MH 5 hari kerja + penalti *no-social* sehingga `Balanced` 0 *Burnout* dan `Penyendiri` 1 *Burnout*. |
| `late_recover_ph / mh` | `10 / 0` | `8 / 1` | Mempertahankan ritme *Sakit*/*Burnout* realistis pada gaya hidup begadang dan menjaga `Brain Fog` `Penyendiri` di 21 hari ($\ge 18$ hari). |
| `burnout_recover_ph / mh` & `penalty_at` | `50 / 50`, `-5` | `25 / 45`, `-2` | Menjaga pemulihan darurat moderat (memicu *Sakit* berulang jika terus begadang) tanpa menghapus keunggulan akademik `PureAcademic`. |
| `pass_theory / pass_practice` | `50 / 45` | `54 / 52` | Menempatkan `Balanced` lulus tipis (`+6/+9`), `PureAcademic` lulus jelas (`+23/+37`), `Penyendiri` lulus (`+24/+26`), dan `PureSocial` gagal (`-33/-16`). |
| `cal_uts_start` | `24` | `25` | Menyesuaikan kalender libur nasional *Guoqing* (H18–24) sehingga minggu UTS dimulai pada hari masuk pertama (Kamis 8 Okt). |

Pengujian `BalancingTargetVerificationTests.Invariants_AllSevenSurveyInvariantsHold` membuktikan seluruh **7/7 invarian metodologis survei** serta 2 invarian gerbang dinamis (`gate_d4_lp`, `gate_d4_ce`) tetap **100% utuh** pascakalibrasi.

---

## 4.3 Hasil Simulasi 60 Hari dan Perbandingan Visual Empat Arketipe

Simulasi *headless* dijalankan secara deterministik selama 60 hari penuh (40 hari kerja, 20 hari non-kerja) dengan `SimEventRunner` aktif pada keempat arketipe pemain. Ringkasan capaian terhadap seluruh target `05_BALANCING_DAN_VERIFIKASI.md` (dari `Analytics/balancing_60d_summary.txt`) tersaji pada **Tabel 4.2**, sedangkan snapshot harian kunci Hari 30 dan Hari 60 (dari keempat berkas `Analytics/telemetry_survey_*.csv`) tersaji pada **Tabel 4.3**.

**Tabel 4.2** Perbandingan Hasil Simulasi Balancing 60 Hari Empat Arketipe vs Target Metodologis

| Metrik Evaluasi | Balanced (Target $\rightarrow$ **Hasil**) | PureAcademic (Target $\rightarrow$ **Hasil**) | PureSocial (Target $\rightarrow$ **Hasil**) | Penyendiri (Target $\rightarrow$ **Hasil**) | Status |
| :--- | :--- | :--- | :--- | :--- | :---: |
| **Jumlah Burnout** | `0` $\rightarrow$ **0** (MH:0, PH:0) | `≥ 2` $\rightarrow$ **41** (MH:23, PH:18) | `0 dari MH` $\rightarrow$ **38** (MH:0, PH:38) | `0–1` $\rightarrow$ **1** (MH:0, PH:0) | **LULUS** |
| **Hari Brain Fog** | `≤ 10` $\rightarrow$ **1 hari** (jendela: 1d) | `≥ 24` (40%) $\rightarrow$ **49 hari** (81,7%) | `≤ 5` $\rightarrow$ **4 hari** (6,7%) | `≥ 18` (30%) $\rightarrow$ **21 hari** (35,0%) | **LULUS** |
| **Frekuensi Sakit** | `≤ 1` $\rightarrow$ **0 hari** | `≥ 2` $\rightarrow$ **32 hari** | `≥ 2` $\rightarrow$ **46 hari** | `≤ 1` $\rightarrow$ **0 hari** | **LULUS** |
| **UTS Hari 30** (Ambang `54/52`) | Lulus tipis $\rightarrow$ **LULUS** (`60/61`) | Lulus jelas $\rightarrow$ **LULUS** (`77/89`) | Gagal $\rightarrow$ **GAGAL** (`21/36`) | Lulus $\rightarrow$ **LULUS** (`78/78`) | **LULUS** |
| **LP Hari 60 (Tier HSK)** | `30–45` $\rightarrow$ **41** (`HSK 1–2`) | `≥ 50` $\rightarrow$ **53** (`HSK 3–4`) | `25–40` $\rightarrow$ **36** (`HSK 1–2`) | `30–45` $\rightarrow$ **34** (`HSK 1–2`) | **LULUS** |
| **AT / AP Akhir Hari 60*** | **100 / 100** | **89* / 91*** | **12 / 68** | **91* / 91*** | **LULUS** |
| **Rata-Rata Guanxi H60** | `≥ 50` $\rightarrow$ **100,0** | `≤ 25` $\rightarrow$ **0,0** | `≥ 70` $\rightarrow$ **100,0** | `≤ 20` $\rightarrow$ **0,0** | **LULUS** |
| **NPC `LN ≥ 75` Hari 60** | `0` $\rightarrow$ **0** | `≥ 1` $\rightarrow$ **4** | `0` $\rightarrow$ **0** | `≥ 2` $\rightarrow$ **4** | **LULUS** |
| **Puncak `GlobalRumor`** | `≤ 1` $\rightarrow$ **0** | `≥ 2` $\rightarrow$ **3** | `0` $\rightarrow$ **0** | `≥ 2` $\rightarrow$ **3** | **LULUS** |
| **`UR-01` Tuntas `≤ H7`** | Ya $\rightarrow$ **Ya** | Tidak $\rightarrow$ **Tidak** (H8 via EV-01c) | Ya $\rightarrow$ **Ya** | Tidak $\rightarrow$ **Tidak** (H8 via EV-01c) | **LULUS** |
| **Softlock (`≥ 2` Hari)** | `0` $\rightarrow$ **0** | `0` $\rightarrow$ **0** | `0` $\rightarrow$ **0** | `0` $\rightarrow$ **0** | **LULUS** |

*\*Catatan: Pada evaluasi akhir semester setelah snapshot CSV Hari 60, `PureAcademic` (CSV: `AT=98, AP=100`) dan `Penyendiri` (CSV: `AT=100, AP=100`) menerima potongan penalti ketinggalan informasi Q13 sebesar $3 \text{ rekan dengan LN} \ge 75 \times (-3) = -9$ poin, sehingga skor final menjadi `89/91` dan `91/91`.*

**Tabel 4.3** Snapshot Harian Telemetri CSV (Hari 30 dan Hari 60) Empat Arketipe

| Arketipe | Titik | PH | MH | LP | CE | AT (CSV) | AP (CSV) | AL | Avg GX | Max LN | Rumor |
| :--- | :---: | :---: | :---: | :---: | :---: | :---: | :---: | :---: | :---: | :---: | :---: |
| **Balanced** | Hari 30 | 90 | 82 | 23 | 59 | 60 | 63 | 1 | 100,0 | 6 | 0 |
| | Hari 60 | 69 | 62 | 41 | 100 | 100 | 100 | 1 | 100,0 | 10 | 0 |
| **PureAcademic** | Hari 30 | 31 | 45 | 28 | 0 | 75 | 90 | 0 | 6,0 | 100 | 3 |
| | Hari 60 | 25 | 84 | 53 | 0 | 98 | 100 | 0 | 0,0 | 100 | 3 |
| **PureSocial** | Hari 30 | 25 | 79 | 21 | 54 | 19 | 36 | 0 | 95,0 | 6 | 0 |
| | Hari 60 | 25 | 100 | 36 | 83 | 12 | 68 | 0 | 100,0 | 6 | 0 |
| **Penyendiri** | Hari 30 | 99 | 59 | 17 | 12 | 76 | 78 | 2 | 6,0 | 100 | 3 |
| | Hari 60 | 74 | 17 | 34 | 12 | 100 | 100 | 2 | 0,0 | 100 | 3 |

### 4.3.1 Trajektori Vitalitas Fisik (PH) dan Mental (MH)

![Gambar 4.1 Perbandingan Trajektori Vitalitas 60 Hari: PH dan MH Empat Arketipe](figures/fig_4_1_vitalitas_ph_mh.png)

*Gambar 4.1 Trajektori Physical Health (PH) dan Mental Health (MH) selama 60 hari melintasi 4 arketipe dengan arsir jendela kalender dan garis ambang status efek Q7.*

Berdasarkan **Gambar 4.1**, mekanika *opportunity cost* dan jendela kalender bekerja sesuai prediksi empiris:
- **`Balanced` (*Golden Path*):** Menjaga `PH` selalu di atas 48 dan `MH` hampir selalu di atas ambang *Brain Fog* (40), hanya mengalami **1 hari** *Brain Fog* pada puncak adaptasi minggu pertama (Hari 3, `MH = 43` turun sesaat saat jendela *Awal Kedatangan* $\times 1,47$) serta **0** *Burnout* dan **0** *Sakit*.
- **`PureAcademic`:** Pola begadang tanpa tidur awal (`PU-01`) memicu osilasi tajam `MH` menembus ambang *Brain Fog* (49 hari), *Homesick* (41 hari), hingga *Menarik Diri* (25 hari), disertai penurunan bertahap `PH` hingga memicu **41 insiden** *Burnout* (23 MH, 18 PH) dan **32 hari** *Sakit*.
- **`PureSocial`:** Menunjukkan kontras analitis yang kuat: `MH` hampir selalu bertahan mendekati 100 (**0** *Burnout* MH, hanya 4 hari *Brain Fog*) berkat intensitas aktivitas sosial, **tetapi** kebiasaan begadang sosial tanpa `PU-01` membuat `PH` merosot ke titik krisis sejak minggu kedua dan menghasilkan **38** *Burnout* fisik serta **46 hari** *Sakit*.
- **`Penyendiri`:** Menjaga `PH` sangat prima (**0 hari** *Sakit*) karena tetap rutin tidur awal, namun absennya interaksi sosial memicu penalti harian `MH −5` secara terus-menerus sehingga `MH` turun di bawah 40 pada **21 hari** *Brain Fog* (10 hari *Homesick*), terutama pada jendela UTS dan UAS.

### 4.3.2 Progresi Akademik (`AT`, `AP`) dan Kemahiran Bahasa (`LP` / Tier HSK)

![Gambar 4.2 Progresi Akademik (AT, AP) dan Bahasa Mandarin (LP / Tier HSK) Hari 1–60](figures/fig_4_2_akademik_at_ap_lp.png)

*Gambar 4.2 Kurva pertumbuhan Academic Theory (AT), Academic Practice (AP), dan Language Proficiency (LP) selama 60 hari terhadap ambang kelulusan UTS Hari 30 dan pita Tier HSK.*

Pada **Gambar 4.2**, terlihat pembedaan performa akademik dan bahasa yang tajam antarstrategi:
- **Evaluasi UTS Hari 30:** `Balanced` lulus tipis (`AT 60/54`, `AP 61/52`, margin `+6/+9`), `PureAcademic` (`77/89`) dan `Penyendiri` (`78/78`) lulus jauh di atas ambang, sementara `PureSocial` **gagal UTS** (`AT 21`, `AP 36`) akibat sering melewatkan/bolos kuliah saat jatuh sakit fisik dan tidak pernah mengambil studi mandiri.
- **Kesesuaian Kurva Bahasa (LP) dengan Data HSK:** Seluruh arketipe mulai dari `LP = 5` (HSK 0). Pada Hari 60, `Balanced` (`41`), `PureSocial` (`36`), dan `Penyendiri` (`34`) berada di pita **HSK 1–2**, selaras dengan data survei bahwa 53,1% responden naik satu kelompok level; hanya `PureAcademic` yang menembus **HSK 3–4** (`LP = 53`) dengan mengorbankan seluruh kesehatan dan relasi sosialnya.

### 4.3.3 Dinamika Relasi Sosial (`AvgGuanxi`, `MaxLoneliness`, dan `GlobalRumorLevel`)

![Gambar 4.3 Dinamika Relasi Sosial 60 Hari: Guanxi, MaxLoneliness, dan Rumor Global](figures/fig_4_3_sosial_guanxi_loneliness_rumor.png)

*Gambar 4.3 Perkembangan rata-rata skor Guanxi, puncak kesepian NPC (MaxLoneliness) terhadap 4 ambang Q13, dan eskalasi Level Rumor Global selama 60 hari.*

**Gambar 4.3** membuktikan bekerjanya mekanika *Guanxi*, *Loneliness Decay*, *Rumor Bomb*, dan pembekuan *loneliness* saat Libur Nasional (Hari 18–24, ketika Yang Mei dan Li Haoran pulang kampung):
- `Balanced` dan `PureSocial` cepat melampaui ambang pendamping `GX >= 30` sebelum Hari 7 sehingga menuntaskan izin tinggal `UR-01` tepat waktu, mempertahankan `MaxLoneliness ≤ 10`, dan menjaga `GlobalRumorLevel = 0` sepanjang semester.
- Sebaliknya, `PureAcademic` dan `Penyendiri` mengalami akumulasi *loneliness* melewati seluruh empat ambang Q13 (`40 → 60 → 75 → 90`), memicu eskalasi **Rumor Level 3**, menurunkan `AvgGuanxi` ke `0,0`, terlambat mengurus izin tinggal (sehingga dipaksa menuntaskannya di Hari 8 lewat *EV-01c*), serta menerima potongan penalti ketinggalan info `-9` poin pada akhir semester. Pada `Penyendiri`, efek pembekuan *loneliness* terlihat jelas berupa dataran mendatar (*plateau*) selama Libur Nasional Hari 18–24 sebelum kembali naik ke 100.

### 4.3.4 Beban Status Negatif dan Ringkasan Trade-Off Multidimensi

![Gambar 4.4 Perbandingan Beban Status Negatif 60 Hari pada Empat Arketipe Pemain](figures/fig_4_4_beban_status_negatif.png)

*Gambar 4.4 Akumulasi hari/insiden lima status negatif (Burnout, Brain Fog, Sakit, Homesick, dan Menarik Diri) selama 60 hari untuk empat arketipe.*

![Gambar 4.5 Ringkasan Multidimensi Trade-Off 4 Arketipe dan Kelulusan UTS Hari 30](figures/fig_4_5_radar_ringkasan_4_arketipe.png)

*Gambar 4.5 (a) Profil keseimbangan 6 dimensi terstandarisasi pada Hari 60 dan (b) perbandingan pencapaian UTS Hari 30 terhadap ambang kelulusan.*

Secara visual, **Gambar 4.4** dan **Gambar 4.5** merangkum esensi *game balancing* proyek ini: **tidak ada strategi ekstrem yang mendominasi secara gratis**. Poligon `Balanced` membentuk cakupan terluas dan paling seimbang pada keenam dimensi (akademik 100, relasi 100, bebas sakit 100, bebas burnout 100, bebas rumor 100, bahasa 41), sedangkan `PureAcademic`, `PureSocial`, dan `Penyendiri` masing-masing menunjukkan lekukan tajam yang mencerminkan biaya peluang nyata dari strategi timpang.

---

## 4.4 Hasil Pengujian Perangkat Lunak (Otomatis EditMode & BVA)

Verifikasi kualitas perangkat lunak dilaksanakan melalui rangkaian pengujian otomatis **Unity Test Framework (EditMode)** via `unity test "." --mode EditMode` dengan hasil akhir **156 / 156 PASSED (100%)**, **0 Failed**, **0 Skipped** dalam waktu **16,10 detik** melintasi seluruh 14 *test fixture* (**Tabel 4.4**).

**Tabel 4.4** Rekapitulasi Hasil Pengujian Otomatis Unity EditMode (14 Fixture, 156 Kasus Uji)

| No | Test Fixture | Lulus / Total | Cakupan Pengujian Utama |
|:--:|---|:---:|---|
| 1 | `EventManagerConditionTests` | **69 / 69** | Regresi kondisi *event* (termasuk 44 kasus BVA $N-1, N, N+1$ pada stat, relasi, rumor, hari, blok, dan *story flags*) |
| 2 | `RuntimeResourcesTests` | **18 / 18** | Keterbacaan seluruh 11 latar & 4 sprite karakter di `Resources`, resolusi latar malam, validitas `bg_texture` DB, serta guard 0 `[TODO-NARASI]` |
| 3 | `PriorityFixes08Tests` | **15 / 15** | Perbaikan prioritas P0–P5: evaluator `@kunci`, 0 rujukan R01, determinisme 2× run, kalender cuaca 36/15/9, Yang Mei belum dikenal H1–3, & EV-01c |
| 4 | `EventEngineAndDeterminismTests` | **10 / 10** | Skema 7a–7b, determinisme cuaca/sapaan/kasual/harian (T5), integritas referensial node/chain/prereq/`@kunci` (T7) |
| 5 | `SurveyActivitySimulationTests` | **10 / 10** | Rumus Q6/Q10/Q11, pembulatan, status efek, gerbang bahasa, janji Q11, debut Haoran H8, & migrasi DB idempoten 2× |
| 6 | `EventScheduleTests` | **8 / 8** | Jadwal Minggu 1 ($\le$ cap 2), pemicuan EV-01/02/UTS, UR-01 $\le$ H8, `FIRST_FULL_THEN_TOAST`, 0 *orphan flag* (T6), integritas graf 14000–16209 |
| 7 | `Day4AndDay6NarrativeTests` | **6 / 6** | Graf & traversal jalur terbaik/terburuk naskah Hari 4 & Hari 6 berbasis `@kunci` config |
| 8 | `DatabaseRefreshTests` | **4 / 4** | Penyegaran template MD5, reset New Game, & perapian 28 kolom ganda warisan Fase B secara idempoten |
| 9 | `Fase7eScriptBvaTests` | **4 / 4** | 42 kasus BVA naskah Fase 7e (`ev1130`, `ev120x`, `ev130x`, `ev14xx`) |
| 10 | `Fase7iMinorEventsBvaTests` | **4 / 4** | Evaluator `APP:<kode>` & BVA 21 *event* minor Hari 1–60 (`1460–1483`) |
| 11 | `BalancingTargetVerificationTests` | **2 / 2** | 7 invarian survei + 2 invarian gerbang dinamis + verifikasi 44 target simulasi 60 hari 4 arketipe & ekspor CSV |
| 12 | `Fase7fT10BvaTests` | **2 / 2** | 25 kasus Black-Box BVA T10 (`EV-01` 15 kasus & `EV-02` 10 kasus) |
| 13 | `Fase7gZhongqiuTiaoxiuBvaTests` | **2 / 2** | 22 kasus BVA *Zhongqiu* (`1430–1432`) & *Tiaoxiu* (`1440–1441`) |
| 14 | `Fase7hLiburNasionalBvaTests` | **2 / 2** | 26 kasus BVA Libur Nasional (`1450–1455`) & kehadiran NPC `AWAY`/`PRESENT` |
| | **Total Keseluruhan** | **156 / 156** | **100% Lulus (0 Gagal, 0 Dilewati)** |

Selain suite EditMode di atas, verifikasi tambahan yang lolos mencakup:
- **Validasi Integritas Basis Data (`TokimekiIntegrityValidator`):** **3/3 PASS** (`PRAGMA integrity_check = ok`, 0 *broken links* graf dialog, 0 *orphan flags*).
- **Verifikasi Determinisme (T5):** Eksekusi `HeadlessSimulationRunner` dua kali berturut-turut untuk arketipe identik menghasilkan berkas CSV telemetri dan `eventLog` 60 hari yang **identik byte-per-byte**.
- **Audit Pra-Demo Teks Mentah:** **0 kemunculan** `[TODO-NARASI]` atau `PLACEHOLDER` pada `Assets/Scripts/` (di luar kueri tes) maupun seluruh tabel `Assets/StreamingAssets/game_database.db`.

---

## 4.5 Pembahasan Kritis dan Keterbatasan

Hasil simulasi dan pengujian di atas menunjukkan bahwa penurunan parameter gim secara langsung dari data survei ($n = 32$) mampu menghasilkan dinamika permainan yang realistis sekaligus teruji secara matematis:

1. **Validasi Fenomena Nyata melalui Mekanika *Trade-Off*:** Dua temuan paling informatif dari simulasi adalah (a) arketipe `PureSocial` tetap mengalami 38 *burnout* fisik dan gagal UTS meskipun kesehatan mentalnya 100—mencerminkan bahwa aktivitas sosial intens tanpa pengelolaan tidur dan studi tetap merugikan performa akademik; dan (b) arketipe `Penyendiri` membuktikan bahwa menjaga tidur tanpa interaksi sosial memang mencegah *Sakit*, tetapi memicu 21 hari *Brain Fog*, isolasi sosial penuh (Rumor Level 3), serta penalti ketinggalan info `-9` poin pada evaluasi akhir.
2. **Dampak Kalender Nyata Tiongkok (*Zhongqiu*, *Guoqing*, dan *Tiaoxiu*):** Pengintegrasian kalender 40 hari kerja nyata dengan 7 hari libur nasional (`H18–24`) dan dua hari masuk pengganti (`H7`, `H27`) memengaruhi ritme persiapan UTS secara organik, sehingga menggeser awal jendela UTS ke Hari 25 dan mendorong arketipe *Balanced* memanfaatkan hari libur untuk pemulihan serta *outing* sosial secara terukur.
3. **Keterbatasan yang Perlu Dicatat:**
   - Survei berasal dari sampel *convenience* ($n = 32$) di satu universitas (SDUST Qingdao), sehingga bobot persentase tidak dapat digeneralisasikan ke seluruh kota di Tiongkok tanpa survei lanjutan berskala lebih besar.
   - Evaluasi *gameplay* pada tahap ini berfokus pada verifikasi teknis, determinisme, BVA, dan simulasi *headless* 60 hari; pengujian *user playtesting* langsung dengan responden mahasiswa calon pertukaran pelajar (*pre-test/post-test* pemahaman budaya) menjadi agenda penelitian lanjutan.
   - Beberapa node dialog lama warisan prototipe awal (Hari 3 node `10304` dan Hari 7 node `10702–10703`) masih menyimpan ringkasan teknis di akhir teks dialog dan dapat dipoles secara editorial tanpa memengaruhi logika sistem.
