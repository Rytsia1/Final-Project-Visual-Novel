# LAPORAN PENELITIAN / SKRIPSI (BAB 1 – BAB 4)

**Judul Proyek:** *Under the Same Sky (Tokimemo TA)* — Perancangan dan Implementasi *Serious Game* Simulasi Adaptasi Sosiokultural Mahasiswa Indonesia di Tiongkok Berbasis Data Survei dan SQLite pada Unity 6  
**Penulis:** Dio Stania Adinata (`[NIM]`)  
**Program Studi / Fakultas:** `[PROGRAM STUDI]` — `[NAMA UNIVERSITAS]`  
**Pembimbing:** `[NAMA DOSEN PEMBIMBING]`  
**Versi Dokumen:** 2 Desember 2026

---

# BAB 1
# PENDAHULUAN

## 1.1 Latar Belakang

Mobilitas mahasiswa Indonesia yang menempuh studi di Tiongkok—baik melalui program gelar (*degree*), kursus bahasa, maupun pertukaran pelajar (*student exchange*)—menghadirkan tantangan adaptasi sosiokultural yang kompleks. Mahasiswa internasional tidak hanya dituntut memenuhi capaian akademik dalam mata kuliah teori dan praktikum laboratorium, tetapi juga harus berhadapan dengan keterbatasan kemahiran Bahasa Mandarin (*survival Mandarin*), perbedaan norma kesantunan komunikasi akademik (*Mianzi* / 面子), dinamika pembangunan jejaring relasi sosial (*Guanxi* / 关系), penguasaan ekosistem aplikasi digital lokal (WeChat, Alipay, Taobao, Baidu Maps), serta tekanan psikologis pada masa awal kedatangan dan periode evaluasi akademik.

Hasil survei empiris terhadap mahasiswa Indonesia di *Shandong University of Science and Technology* (SDUST), Qingdao ($n = 32$ responden), memperlihatkan pola ketegangan yang nyata. Sebanyak 43,8% responden (14/32) tiba di Tiongkok dengan kemampuan Mandarin pada level HSK 0, sementara 71,9% (23/32) menilai kemahiran percakapan sehari-hari dan 68,8% (22/32) menilai penguasaan aplikasi lokal sebagai bekal terpenting sebelum keberangkatan. Dari sisi kesejahteraan, 68,8% responden mengalami puncak kelelahan (*burnout*) pada periode Ujian Akhir Semester (UAS)/evaluasi proyek lab, 46,9% pada bulan-bulan awal kedatangan, dan 78,1% merasakan penurunan daya tangkap (*brain fog*) ketika memaksakan diri begadang tanpa istirahat. Di ranah komunikasi budaya, 59,4% menganggap mengirim pesan WeChat larut malam kepada dosen (*Laoshi*) dan 50,0% menganggap penggunaan kata ganti santai *nǐ* (你) alih-alih bentuk hormat *nín* (您) sebagai pelanggaran etika yang serius.

Persiapan keberangkatan konvensional umumnya disampaikan melalui materi orientasi satu arah (buku panduan atau seminar singkat) yang kurang memberi ruang latihan pengambilan keputusan di bawah tekanan keterbatasan waktu (*opportunity cost*). Sebaliknya, pendekatan *serious game* bergenre simulasi kehidupan (*life simulation*)—seperti paradigma manajemen waktu dan relasi sosial pada *Tokimeki Memorial*—memungkinkan pembelajar mengalami langsung konsekuensi timbal balik antara keputusan akademik, istirahat, urusan harian, dan pemeliharaan relasi secara aman dan berulang.

Namun, perancangan *serious game* simulasi sosial sering kali mengandalkan angka parameter yang ditetapkan secara arbitrer (*hardcoded*) tanpa landasan data empiris, serta menggunakan pengacakan tak terkendali yang membuat perilaku sistem sulit diverifikasi secara ilmiah. Untuk mengatasi celah tersebut, penelitian ini merancang dan mengimplementasikan permainan simulasi adaptasi sosiokultural berjudul **Under the Same Sky (Tokimemo TA)** berbasis **Unity 6 (6000.3.16f1)** dan basis data relasional **SQLite** tertanam. Seluruh parameter biaya, perolehan, modifier kalender, ambang status efek, gerbang bahasa, etika komunikasi WeChat, dan dampak isolasi sosial diturunkan secara sistematis dari data survei empiris ($n = 32$) melalui rumus matematis yang dapat diaudit, dipisahkan sepenuhnya dari kode C# ke dalam konfigurasi data, serta diverifikasi menggunakan simulasi *headless* 60 hari melintasi empat arketipe pemain dan rangkaian pengujian otomatis *Boundary Value Analysis* (BVA).

---

## 1.2 Rumusan Masalah

Berdasarkan latar belakang di atas, rumusan masalah dalam penelitian ini adalah sebagai berikut:

1. Bagaimana mentransformasikan data survei empiris adaptasi mahasiswa Indonesia di Tiongkok ($n = 32$) ke dalam parameter mekanika *serious game* simulasi manajemen waktu, status efek, gerbang bahasa, dan etika sosiokultural secara objektif dan terukur?
2. Bagaimana merancang dan mengimplementasikan arsitektur *data-driven* berbasis SQLite tertanam serta mesin *event* terkondisi yang deterministik pada Unity 6 sehingga logika inti dapat dipakai bersama oleh *gameplay* waktu nyata dan simulator *headless*?
3. Bagaimana mengkalibrasi keseimbangan permainan (*game balancing*) pada siklus 60 hari kalender tanpa melanggar invarian metodologis survei, serta memvalidasi ketepatan fungsional sistem melalui pengujian otomatis *Boundary Value Analysis* (BVA) dan pengujian unit?

---

## 1.3 Batasan Masalah

Agar penelitian tetap terfokus dan terukur, ruang lingkup pengembangan dibatasi pada hal-hal berikut:

1. **Cakupan Skenario dan Kalender Permainan:** Simulasi berlangsung selama satu siklus 60 hari kalender (14 September s.d. 12 November 2026) yang terdiri atas 40 hari kerja (termasuk dua hari masuk pengganti *调休* pada Hari 7 dan Hari 27) serta 20 hari non-kerja (akhir pekan, Libur Pertengahan Musim Gugur/*Zhongqiu* Hari 12, dan Libur Hari Nasional/*Guoqing* Hari 18–24). Setiap hari dibagi menjadi tiga blok waktu: **Pagi**, **Siang**, dan **Malam**. Evaluasi Tengah Semester (UTS) berlangsung pada Hari ke-30 dan evaluasi akhir serta penentuan *ending* pada Hari ke-60.
2. **Entitas Karakter dan Aktivitas:** Protagonis adalah mahasiswa pertukaran pelajar Indonesia bernama Devano Baskara Pratama (jurusan *Software Engineering / IT*) dengan empat karakter non-pemain (NPC) utama: Dosen Xiang Bai (向白), Li Haoran (李浩然), Yang Mei (杨梅), dan Edelweiss Mayori Lenathea. Katalog aktivitas mencakup 25 aktivitas turunan survei dalam lima kategori (*Akademik*, *Sosial*, *Pemulihan*, *Urusan Harian*, *Izin*) ditambah dua aktivitas sistem (`SO-90` laporan dosen dan `UR-06` pengambilan kartu izin tinggal).
3. **Platform Target dan Arsitektur Penyimpanan:** Aplikasi dibangun untuk platform desktop **Windows 64-bit (`StandaloneWindows64`)** menggunakan Unity 6 (`6000.3.16f1`, URP 2D/3D) dan SQLite 3 lokal (`game_database.db`) tanpa ketergantungan server daring (*offline-first*).
4. **Keterbatasan Data Survei Empiris:**
   - Sampel survei berjumlah $n = 32$ responden yang dikumpulkan dengan metode *convenience sampling* di satu lingkungan kampus (SDUST Qingdao), sehingga hasil merepresentasikan konteks satu kampus dan dianalisis secara deskriptif, bukan inferensial populasi nasional.
   - Mayoritas responden merupakan mahasiswa program gelar $> 1$ tahun (46,9%) dan program bahasa (31,3%), sedangkan responden pertukaran pelajar berjumlah 2 orang (6,3%). Perbedaan durasi studi ini diakomodasi pada pemadatan jendela adaptasi awal menjadi 7 hari pertama dari kalender 60 hari.
   - Butir pertanyaan etika dan sosial (Q10–Q13) mengukur persepsi mahasiswa Indonesia di Tiongkok, bukan pengukuran normatif langsung terhadap penduduk lokal; oleh karena itu interpretasi etika (seperti norma *Mianzi* terhadap dosen) ditriangulasi dengan literatur budaya Tiongkok.

---

## 1.4 Tujuan Penelitian

Tujuan yang ingin dicapai melalui penelitian ini meliputi:

1. Menghasilkan model pemetaan kuantitatif yang transparan dari data survei adaptasi ($n = 32$) ke parameter *serious game* (25 aktivitas, 4 jendela kalender, 5 status efek, 6 gerbang bahasa, 5 aturan etika WeChat, 4 respons penolakan, dan 4 ambang dampak isolasi) dengan 7 invarian metodologis yang terjaga.
2. Membangun prototipe perangkat lunak *Under the Same Sky* berarsitektur *data-driven* (SQLite + *Pure C# Simulation Layer*) dengan mesin *event* terkondisi yang sepenuhnya deterministik (nol penggunaan RNG di *runtime*), sistem penyimpanan multi-slot transaksional, serta paket eksekusi mandiri (`UnderTheSameSky.exe`).
3. Membuktikan validitas keseimbangan permainan selama 60 hari melalui simulasi *headless* pada empat arketipe pemain (*Balanced*, *PureAcademic*, *PureSocial*, dan *Penyendiri*) serta membuktikan ketepatan logika batas kritis melalui pengujian otomatis EditMode dan *Boundary Value Analysis*.

---

## 1.5 Manfaat Penelitian

1. **Bagi Mahasiswa Calon Peserta Pertukaran / Studi ke Tiongkok:** Menyediakan media simulasi interaktif yang menggambarkan dinamika manajemen waktu, etika komunikasi dengan dosen, hambatan bahasa dalam urusan harian, serta dampak keseimbangan sosial terhadap kesehatan mental.
2. **Bagi Pengembangan *Serious Game* dan Akademisi:** Memberikan contoh konkret metodologi penurunan parameter gim dari data survei empiris beserta arsitektur lapisan simulasi murni (*shared pure C# simulation layer*) yang menjamin konsistensi antara hasil uji *headless* dan pengalaman bermain sesungguhnya.
3. **Bagi Pengujian Perangkat Lunak Gim:** Menunjukkan penerapan pengujian otomatis *Boundary Value Analysis* dan verifikasi determinisme *byte-per-byte* pada sistem naratif bercabang berbasis SQLite.

---

## 1.6 Sistematika Penulisan

Laporan penelitian ini disusun dalam empat bab utama:

- **Bab 1 Pendahuluan:** Menguraikan latar belakang masalah, rumusan masalah, batasan masalah (termasuk keterbatasan survei), tujuan, manfaat penelitian, serta sistematika penulisan.
- **Bab 2 Tinjauan Pustaka:** Memaparkan landasan teori mengenai *serious game* simulasi kehidupan, adaptasi sosiokultural dan norma komunikasi Tiongkok (*Guanxi* & *Mianzi*), arsitektur *data-driven* berbasis SQLite, *game balancing*, serta pengujian perangkat lunak berbasis BVA.
- **Bab 3 Metodologi dan Perancangan Sistem:** Menjelaskan pengolahan dan rekapitulasi survei empiris ($n = 32$), rumus matematis transformasi data ke parameter gim, 7 invarian metodologis, arsitektur perangkat lunak, skema basis data SQLite, mesin *event* terkondisi, serta keputusan desain terbuka.
- **Bab 4 Implementasi, Hasil Pengujian, dan Pembahasan:** Menyajikan hasil implementasi sistem dan build Windows `.exe`, log kalibrasi balancing 60 hari, perbandingan kuantitatif dan visual empat arketipe pemain berbasis telemetri CSV, hasil pengujian otomatis EditMode (`156/156 PASSED`) serta BVA, diikuti pembahasan kritis dan keterbatasan.

---

# BAB 2
# TINJAUAN PUSTAKA

## 2.1 *Serious Game* dan Simulasi Kehidupan (*Life Simulation*)

*Serious game* didefinisikan sebagai permainan digital yang dirancang tidak semata-mata untuk hiburan, melainkan untuk mencapai tujuan edukatif, pelatihan keterampilan, atau perubahan pemahaman terhadap fenomena dunia nyata melalui mekanika interaktif [PERLU SITASI: Abt, 1970 / Michael & Chen, 2005]. Dalam konteks pembelajaran lintas budaya, *serious game* memungkinkan pemain mempelajari sebab-akibat keputusan sosial dan manajemen diri secara eksperiensial tanpa menanggung risiko nyata di dunia fisik [PERLU SITASI: literatur serious game / experiential learning].

Salah satu subgenre yang relevan untuk memodelkan dilema kehidupan mahasiswa adalah simulasi kehidupan berbasis manajemen waktu (*time-management life simulation*) yang dipopulerkan oleh seri *Tokimeki Memorial* (Konami, 1994) [PERLU SITASI: rujukan Tokimeki Memorial / life-sim mechanics]. Karakteristik inti dari paradigma ini mencakup:

1. **Kelangkaan Waktu dan Biaya Peluang (*Opportunity Cost*):** Hari dibagi menjadi slot waktu terbatas sehingga peningkatan satu atribut (misalnya kemampuan akademik) secara inheren mengorbankan peluang meningkatkan atribut lain (misalnya kesehatan atau relasi sosial).
2. **Sistem Atribut Saling Terkait dan Kelelahan (*Burnout*):** Eksploitasi aktivitas produktif tanpa istirahat menurunkan vitalitas fisik maupun psikologis hingga memicu kondisi *burnout* yang melumpuhkan efisiensi pemain.
3. **Peluruhan Relasi dan Mekanika *Rumor Bomb*:** Hubungan sosial dengan NPC tidak bersifat statis; pengabaian berkepanjangan meningkatkan kebosanan atau rasa diabaikan (*loneliness decay*) yang pada ambang tertentu memicu rumor negatif di lingkungan sosial (*rumor bomb mechanic*), sehingga mendorong pemain menyeimbangkan interaksi secara berkala.

---

## 2.2 Adaptasi Sosiokultural Mahasiswa Internasional dan Budaya Tiongkok

Transisi mahasiswa internasional ke negara tujuan melibatkan dua dimensi utama, yakni penyesuaian psikologis (*psychological adaptation* — kesejahteraan mental, stres, rindu rumah/*homesick*) dan penyesuaian sosiokultural (*sociocultural adaptation* — kemampuan menavigasi interaksi harian, bahasa, dan norma lokal) [PERLU SITASI: Ward & Kennedy, 1999 / Berry, 2005]. Periode awal kedatangan kerap ditandai oleh gegar budaya (*culture shock*) akibat hambatan bahasa dalam urusan praktis seperti administrasi imigrasi, pemilihan makanan halal, pengambilan paket ekspedisi (*kuaidi* / 快递), serta akses layanan kesehatan [PERLU SITASI: Oberg, 1960 / studi mahasiswa Indonesia di Tiongkok].

Dalam konteks masyarakat dan lingkungan akademik Tiongkok, terdapat tiga konsep budaya utama yang diangkat ke dalam mekanika permainan ini:

1. ***Guanxi* (关系):** Konsep jaringan relasi interpersonal berbasis timbal balik, kepercayaan, dan keberlanjutan interaksi [PERLU SITASI: Hwang, 1987 / Gold et al., 2002]. Dalam permainan, *Guanxi* dimodelkan sebagai skor hubungan terukur (0–100) yang menentukan tingkat keakraban (*Affection State*) dan kesediaan rekan lokal mendampingi urusan birokrasi/klinik.
2. ***Mianzi* (面子):** Konsep kehormatan sosial atau "muka" yang sangat diperhatikan dalam interaksi hierarkis maupun publik, khususnya antara mahasiswa dan dosen (*Laoshi* / 老师) [PERLU SITASI: Ho, 1976 / Ting-Toomey, 1998]. Pelanggaran *Mianzi*—seperti mendebat koreksi dosen secara terbuka di grup kelas, menggunakan sapaan tidak formal *nǐ* (你) alih-alih bentuk hormat *nín* (您), mengirim pesan larut malam, atau langsung pada inti tanpa salam dan identitas—berpotensi menurunkan *Guanxi* secara signifikan.
3. **Kalender Akademik dan Sistem *Tiaoxiu* (调休):** Di Tiongkok, libur nasional panjang seperti Pertengahan Musim Gugur (*Zhongqiu* / 中秋节) dan Hari Nasional (*Guoqing* / 国庆节) sering disertai kebijakan *tiaoxiu*, yaitu pemindahan hari kerja ke hari Sabtu atau Minggu agar rangkaian libur menyatu. Fenomena ini memengaruhi jadwal kuliah wajib, kehadiran rekan kampus yang pulang kampung, serta ritme persiapan ujian.

---

## 2.3 Arsitektur *Data-Driven* dan Basis Data Relasional SQLite pada Unity 6

Arsitektur perangkat lunak *data-driven* memisahkan logika eksekusi (*engine* dan aturan pemrosesan) dari konten serta parameter numerik (tabel aktivitas, konstanta konfigurasi, graf dialog, dan syarat pemicu *event*) [PERLU SITASI: Gregory, *Game Engine Architecture*]. Pada pengembangan gim berbasis **Unity 6** dengan bahasa C#, pendekatan *data-driven* menggunakan **SQLite 3** tertanam memberikan sejumlah keunggulan strategis:

- **Auditabilitas dan Transparansi Parameter:** Seluruh angka biaya, perolehan stat, ambang batas, dan rujukan survei disimpan pada tabel relasional (`tbl_activities`, `tbl_balance_config`) sehingga perubahan kalibrasi tidak memerlukan kompilasi ulang kode C#.
- **Skalabilitas Naratif Deklaratif:** Ratusan node dialog, opsi bercabang, kondisi Boolean (`condition_expr`), dan katalog *event* dapat dikelola melalui berkas migrasi SQL yang idempoten (*safe to re-run*) serta diperiksa integritas referensialnya secara otomatis.
- **Penyimpanan Multi-Slot Transaksional:** Status permainan (*stats*, relasi NPC, *story flags*, janji sosial, dan log *event*) dapat direkam dan dipulihkan secara atomik melalui tabel penyimpanan paralel (`tbl_save_*`) menggunakan transaksi SQLite.

---

## 2.4 Keseimbangan Permainan (*Game Balancing*) dan Simulasi *Headless*

*Game balancing* merupakan proses kalibrasi parameter matematis permainan agar setiap strategi memiliki pertukaran (*trade-off*) yang adil, menghindari strategi dominan tunggal yang merusak tantangan, serta mencegah keadaan buntu (*softlock*) [PERLU SITASI: Schell, *The Art of Game Design* / Adams & Dormans, *Game Mechanics*].

Pengujian *balancing* secara manual pada gim berdurasi 60 hari memakan waktu tinggi dan rentan bias subjektif. Oleh karena itu, digunakan pendekatan **simulasi *headless*** berbasis agen arketipe pemain (*archetype bots*) yang mengeksekusi aturan inti gim secara deterministik dari Hari 1 hingga Hari 60 dalam hitungan milidetik. Agar hasil simulasi benar-benar merepresentasikan perilaku gim aktual, logika inti permainan diisolasi pada lapisan murni C# (*Pure C# Simulation Layer*) yang tidak bergantung pada *lifecycle* `MonoBehaviour` Unity, sehingga dipakai bersama (*single source of truth*) oleh *gameplay* waktu nyata maupun simulator *headless*.

---

## 2.5 Pengujian Perangkat Lunak: *Boundary Value Analysis* dan Pengujian Unit

Untuk menjamin kebenaran logika percabangan dan evaluasi kondisi pada mesin *event* serta aturan aktivitas, penelitian ini menerapkan dua lapisan pengujian otomatis:

1. ***Black-Box Testing* dengan *Boundary Value Analysis* (BVA):** BVA memusatkan pengujian pada nilai batas kritis suatu kondisi ($N-1$, $N$, dan $N+1$), karena kesalahan logika operator relasional (`<` vs `<=`, `>` vs `>=`) paling sering terjadi tepat pada titik perbatasan [PERLU SITASI: Pressman / Myers, *The Art of Software Testing*]. Dalam sistem ini, BVA diterapkan pada evaluasi 14+ syarat `EventManager`, gerbang bahasa (`UR-01` s.d. `UR-04`), ambang status efek (`PH < 15`, `MH < 40/25/15`), gerbang naskah berbasis `@kunci`, serta seluruh *event* cerita Fase 7e–7i.
2. **Pengujian Unit dan Integrasi Terotomatisasi (*Unity Test Framework — EditMode*):** Memungkinkan eksekusi ratusan kasus uji secara deterministik dari antarmuka Editor maupun *Command Line Interface* (`unity test`), mencakup pengujian rumus survei, 7 invarian metodologis, determinisme simulasi, idempotensi migrasi SQLite, hingga ketersediaan aset *runtime* di folder `Resources` untuk mencegah kegagalan diam-diam pada build *standalone*.

---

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

---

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
