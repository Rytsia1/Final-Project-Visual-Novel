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
