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
