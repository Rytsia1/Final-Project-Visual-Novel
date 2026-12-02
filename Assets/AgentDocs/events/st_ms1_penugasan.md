# ST-MS1 — PENUGASAN (Main Story, Hari 9–11)

**Konvensi naskah** sama dengan `day4_dua_wajah_v2.md`. Gerbang dan angka memakai nama kunci config.
Efek Guanxi dari pilihan sosial **tidak** ditulis sebagai angka di opsi. Event ini tidak menulis angka sama sekali;
pilihan hanya menulis flag, dan callback dibaca oleh ST-MS2 sampai ST-MS5.

**Jenis event:** main story, ukuran **M** (3 adegan), wajib dilalui semua pemain, tanpa gate Guanxi dan tanpa aturan
rumor/loneliness (`story_bible_dan_tabel_gate.md` §3, §6). Satu pilihan, dua cabang yang bertemu kembali.

**Fungsi cerita:** memperkenalkan *Proyek Bimbingan*, menanam tiga aturan yang akan diuji sepanjang game
(baca sebelum bertanya, sapa dengan hormat, sebut siapa yang membantu), dan menunjukkan sisi Xiang Bai yang
tidak diucapkan. Pemain memilih bertanya di depan kelas atau menemuinya secara privat. Tidak ada pilihan yang
salah; keduanya memberi informasi inti yang sama, dengan biaya dan hasil yang berbeda.

**Dasar data survei:** Q10 (etika ke Laoshi: 您/你, salam, jam kirim pesan), Q13 (34% sering ketinggalan
informasi penting; brief sengaja diunggah di platform yang sama dengan EV-02e), Q9 (44% kesulitan memahami
penjelasan cepat dosen; ada jalur Inggris di cabang privat).

---

## METADATA EVENT

| Field | Nilai |
|---|---|
| ID | `ST-MS1` (alias numerik sementara `1500`, lihat Lampiran E) |
| Trigger | `BLOCK_START`, blok Pagi, hari kerja pertama di dalam `DAY >= 9 && DAY <= 11` |
| Prioritas / ulang | 88 / `ONCE` |
| NPC | Xiang Bai (101). Li Haoran (102) hanya baris opsional |
| Lokasi | Ruang kuliah teori (Adegan 1 dan 2A); ruang kerja Xiang Bai, lantai tiga (Adegan 2B) |
| Node | 16400–16499 |
| Syarat | tidak ada (main story) |
| Aturan Burnout | Burnout menghapus slot aktivitas, bukan event cerita. Jika Burnout aktif, event **ditunda** ke blok Pagi pertama setelah Burnout berakhir (sama dengan Hari 4). Event tidak boleh lewat Hari 14 (lihat Lampiran E, S3) |
| Saat event mulai | tidak ada perubahan stat. Waktu cabang 2B melompat ke tengah hari tanpa memakai blok |
| Saat event selesai | `SET_FLAG ms_proyek_aktif = 1`; HUD tugas "Proyek Bimbingan" ditambahkan |
| Gerbang bahasa | `LP >= @lp_tier1` (Adegan 1 dan 2B) |
| Gerbang etika | `CE >= @gate_d4_ce` (Adegan 2B, hanya varian baris) |
| Efek angka | **Tidak ada** |

---

## ADEGAN 1 — SEPULUH MENIT TERAKHIR

*Ruang kuliah teori. Pagi.*

Sepuluh menit sebelum kuliah selesai, Xiang Bai menutup spidolnya. Bunyi tutupnya kecil, tapi seisi ruangan
ikut menutup sesuatu: buku, tas, mulut.

Dia tidak memberi aba-aba. Dia berdiri di samping papan dengan kedua tangan di belakang punggung dan menunggu
sampai kepala terakhir terangkat.

XIANG BAI: "最后十分钟，说一件事。" *(Zuìhòu shí fēnzhōng, shuō yí jiàn shì. — "Sepuluh menit terakhir, satu hal.")*

**[JIKA LP ≥ @lp_tier1]**
> Sepuluh menit terakhir, satu hal. Aku menegakkan punggung lebih cepat daripada yang kuinginkan.

**[SELAIN ITU]**
> Aku menangkap 十分钟 dan 一. Itu cukup untuk tahu bahwa ini bukan pengumuman nilai.

XIANG BAI: "这学期有一个项目。选一个真实存在的问题，收集数据，提出方案，期末汇报。题目自己定。"
*(Zhè xuéqī yǒu yí ge xiàngmù. Xuǎn yí ge zhēnshí cúnzài de wèntí, shōují shùjù, tíchū fāng'àn, qīmò huìbào.
Tímù zìjǐ dìng. — "Semester ini ada satu proyek. Pilih satu masalah yang nyata, kumpulkan data, ajukan solusi,
presentasi di akhir semester. Judul tentukan sendiri.")*

XIANG BAI: "提案汇报在中秋假期之后。" *(Tí'àn huìbào zài Zhōngqiū jiàqī zhīhòu. — "Presentasi proposal
setelah libur Zhongqiu.")*

Dia berhenti sejenak. Matanya tidak mencari siapa pun, tapi arahnya jelas.

XIANG BAI: "交换生的项目，由我直接指导。" *(Jiāohuànshēng de xiàngmù, yóu wǒ zhíjiē zhǐdǎo. — "Proyek mahasiswa
pertukaran, saya bimbing langsung.")*

Beberapa kepala menoleh ke arahku. Sisanya pura-pura tidak. Aku baru ingat bahwa di ruangan ini, aku satu-satunya
yang dimaksud.

Dari baris belakang, sebuah ponsel berdering.

Bukan dering biasa. Itu lagu pop dengan volume penuh, dengan bagian reff yang paling keras. Pemiliknya menyambar
tasnya dengan dua tangan, seperti memadamkan api.

Xiang Bai berhenti di tengah napas. Hanya setengah detik. Tangan yang memegang spidol mengencang, dan buku
jarinya memutih. Lalu bahunya turun lagi.

XIANG BAI: "手机。" *(Shǒujī. — "Ponsel.")*

Dering itu mati. Dia melanjutkan tepat dari kata yang tadi terputus, dengan nada yang sama persis. Hanya spidolnya
yang belum dia lepas.

XIANG BAI: "简报已经发到智学通上。有问题，现在问。" *(Jiǎnbào yǐjīng fā dào Zhìxuétōng shàng. Yǒu wèntí,
xiànzài wèn. — "Brief sudah diunggah di Zhixuetong. Ada pertanyaan, tanyakan sekarang.")*

Ponselku bergetar sekali. Notifikasi dari 智学通, satu berkas baru. Aku belum membukanya.

Tidak ada yang mengangkat tangan. Ruangan menahan napas, lima detik, enam. Xiang Bai menunggu. Dia tidak melihat
jam.

Aku punya satu pertanyaan, dan belum satu baris pun dari brief itu kubaca.

### ▸ PILIHAN 1 — Lima Detik

**A. [Angkat tangan dan bertanya sekarang]**
> *(→ Adegan 2A)*
> `flag: ms1_tanya_publik`

**B. [Tahan dulu. Baca brief, temui dia di jam kerja]**
> *(→ Adegan 2B)*
> `flag: ms1_tanya_privat`

---

## ADEGAN 2A — DI DEPAN KELAS

*Cabang A. Ruang kuliah teori, masih Pagi.*

Tanganku sudah di atas sebelum aku selesai memutuskannya.

XIANG BAI: "请说。" *(Qǐng shuō. — "Silakan.")*

**[JIKA LP ≥ @lp_tier1]**
> AKU: "老师，我可以请同学帮忙吗？" *(Lǎoshī, wǒ kěyǐ qǐng tóngxué bāngmáng ma? — "Laoshi, bolehkah saya
> meminta bantuan teman?")*
> Kalimatnya pendek dan tidak ada yang salah dengannya. Itu lebih dari yang kuharapkan dari pagi ini.

**[SELAIN ITU]**
> AKU: "Laoshi, sorry, may I ask in English? Can I get help from my classmates?"
> XIANG BAI: "Please." *(dalam bahasa Inggris)*
> Dia mengatakannya dengan tenang. Seisi ruangan menoleh sedikit, lalu menunduk lagi seperti orang yang sedang
> mendengar sesuatu yang tidak ingin ketahuan mereka dengar.

Xiang Bai tidak langsung menjawab. Dua detik. Di ruangan sebesar ini, dua detik terasa seperti bagian dari kalimatnya.

XIANG BAI: "简报第三条。" *(Jiǎnbào dì-sān tiáo. — "Butir ketiga brief.")*

XIANG BAI: "Item three. Assistance is permitted, if it is stated in your report." *(dalam bahasa Inggris, satu
kali, tanpa diulang)*

XIANG BAI: "下次，课后来问。" *(Xià cì, kèhòu lái wèn. — "Lain kali, tanyakan setelah kelas.")*

Dia menulis sesuatu di buku catatannya yang bersih. Aku tidak bisa melihat apa. Dia tidak terlihat marah. Dia
terlihat seperti seseorang yang menambahkan satu baris data.

Aku membuka brief di bawah meja. Butir ketiga memang ada. Panjangnya dua baris.

**[JIKA KNOWN:102]**
> Layar ponselku menyala satu kali sebelum kelas bubar.
> HAORAN (Tongxin): "relax. he once wrote 'this variable name is a cry for help' on my code. that means he read it. welcome to the club"

*(→ ⤷ GABUNG)*

---

## ADEGAN 2B — JAM KERJA

*Cabang B. Lorong dosen, lantai tiga. Tengah hari.*

Aku membaca brief itu dua kali sebelum kelas bubar, dan sekali lagi sambil makan. Butir ketiga tidak menjawab
pertanyaanku. Itu justru yang kuperlukan.

Pukul dua belas empat puluh. Lorong dosen lebih dingin daripada lantai lain. Mungkin hanya perasaanku. Di pintu ujung
tertempel selembar kertas dengan huruf tegak yang rapi: *办公室时间：工作日 12:30–13:30.* *(Bàngōngshì shíjiān:
gōngzuòrì shí'èr diǎn bàn dào shísān diǎn bàn. — "Jam kerja: hari kerja 12.30 sampai 13.30.")*

Aku mengetuk dua kali, lalu menunggu.

XIANG BAI: "请进。" *(Qǐng jìn. — "Silakan masuk.")*

Ruangannya lebih kecil daripada yang kubayangkan. Meja, rak, laptop, tumpukan berkas yang disusun menurut tinggi.
Di sudut meja ada cangkir kecil dari porselen putih, dengan teh hijau di dalamnya yang masih mengepul tipis.

Dia tidak mengangkat kepala. Dia menyelesaikan satu baris di layar, menekan satu tombol, dan baru menoleh.

**[JIKA CE ≥ @gate_d4_ce]**
> AKU: "老师好。" *(Lǎoshī hǎo. — "Selamat siang, Laoshi.")*
> Aku tetap berdiri sampai dia menyuruhku duduk. Itu hal kecil yang kuamati dari cara mahasiswa lain berdiri di
> depan pintu ini.
> XIANG BAI: "坐。" *(Zuò. — "Duduk.")*

**[SELAIN ITU]**
> AKU: "老师好。" *(Lǎoshī hǎo. — "Selamat siang, Laoshi.")*
> Aku sudah duduk sebelum dia menyuruhku. Alisnya naik, setengah milimeter, lalu kembali. Dia tidak berkata
> apa-apa.

**[JIKA LP ≥ @lp_tier1]**
> Aku mengucapkan pertanyaanku dalam bahasa Mandarin yang kupilih kata demi kata. Dia mendengarkan sampai habis dan
> menjawab dengan kecepatan yang disesuaikan, sedikit lebih lambat daripada di kelas.

**[SELAIN ITU]**
> Aku sampai di kalimat kedua sebelum kehabisan kata.
> XIANG BAI: "English is fine. Be specific." *(dalam bahasa Inggris, tanpa nada apa pun)*

AKU: "Laoshi, what would make a proposal good, in your view?"

Dia menyandarkan punggung. Jari-jarinya bertaut di atas meja.

XIANG BAI: "Data. A claim without data is an opinion, and I do not grade opinions."

XIANG BAI: "When you write to me, use 您, and greet first. Not after ten at night. I will answer tomorrow either
way."

XIANG BAI: "Item three of the brief. People will help you. Write their names down. Whoever helps you and is not
named, I will hear about eventually."

Aku mengangguk. Itu sebuah daftar, dan daftar adalah sesuatu yang bisa kuikuti.

Dia berdiri tanpa suara, mengambil cangkir kedua dari rak di belakangnya, dan menuang dari teko kecil di meja.
Tidak bertanya apakah aku mau. Dia meletakkannya di depanku dan kembali duduk, dan kembali ke layarnya, seolah-olah
tidak ada yang terjadi.

**[JIKA CE ≥ @gate_d4_ce]**
> Aku menerimanya dengan dua tangan, seperti yang kulihat orang lain lakukan. Teh itu pahit dan wangi, seperti
> daun yang pernah hidup di tempat yang lebih tinggi.

**[SELAIN ITU]**
> Aku mengambilnya dengan satu tangan. Dia melirik tanganku sebentar, dan tidak berkata apa-apa. Teh itu pahit dan
> wangi.

`flag: ms1_teh`

Aku menghabiskannya dalam tiga tegukan, karena tidak tahu cara lain menolak dengan sopan.

Saat aku berdiri untuk pergi, dia tidak menoleh.

XIANG BAI: "问得好。" *(Wèn de hǎo. — "Pertanyaan yang bagus.")*

Hanya itu. Aku menutup pintu pelan sampai bunyi kliknya hampir tidak terdengar.

*(→ ⤷ GABUNG)*

---

## ⤷ GABUNG — BARIS KOSONG

*Kedua cabang bertemu. Waktu bebas.*

Aku membuka 智学通 lagi. Berkas itu bernama *项目简报 / Project Brief*, dan hanya satu halaman.

> 1. 题目自定。 *(Tímù zìdìng. — "Judul ditentukan sendiri.")*
> 2. 至少三个数据来源。 *(Zhìshǎo sān ge shùjù láiyuán. — "Minimal tiga sumber data.")*
> 3. 可请他人协助，须在报告中注明。 *(Kě qǐng tārén xiézhù, xū zài bàogào zhōng zhùmíng. — "Boleh meminta
>    bantuan orang lain; wajib dicantumkan dalam laporan.")*
> 4. 提案汇报：中秋假期后。 *(Tí'àn huìbào: Zhōngqiū jiàqī hòu. — "Presentasi proposal: setelah libur Zhongqiu.")*
> 5. 期末汇报。 *(Qīmò huìbào. — "Presentasi akhir.")*

Di bawahnya ada satu baris lagi, dengan garis di tempat jawaban:

> 题目：______________ *(Tímù: — "Judul:")*

Garis kosong itu tidak menunggu lama. Ada satu masalah yang sudah lama tidak mau pergi dari kepalaku, dan sekarang ia punya tempat.

Aku mengetik pelan-pelan, karena judulnya panjang dan aku tidak mau salah huruf.

> 题目：*Churn Early-Warning Context Graph with Evidence-Cited AI Answers*

Perusahaan kehilangan pelanggan diam-diam, dan baru sadar setelah angkanya turun. Sistem yang bisa memperingatkan lebih awal sudah ada. Yang jarang ada adalah sistem yang menunjukkan dari mana jawabannya berasal.

**[JIKA FLAG:ms1_tanya_privat]**
> *A claim without data is an opinion.* Judul ini sudah memuat jawabannya sendiri, di bagian akhir.

Judulnya terlalu panjang untuk satu napas. Aku membiarkannya begitu, menyimpan berkasnya, dan menutup laptop.

`flag: ms_proyek_aktif`
`flag: ms1_aturan_bantuan`
`efek: HUD tugas "Proyek Bimbingan" ditambahkan dengan judul proyek (tanpa tenggat tampilan sampai ST-MS2 dijadwalkan); tidak ada perubahan stat`

*(Event selesai. Pemain lanjut ke blok berikutnya seperti biasa.)*

---

## LAMPIRAN A — DAFTAR FLAG

| Flag | Disetel di | Dibaca oleh |
|---|---|---|
| `ms_proyek_aktif` | Penutup (kedua cabang) | Gate ST-MS2 |
| `ms1_tanya_publik` | Pilihan A | ST-MS2, ST-MS5 (varian baris) |
| `ms1_tanya_privat` | Pilihan B | ST-MS2, ST-MS5, ST-XB1 (varian baris) |
| `ms1_teh` | Cabang 2B | ST-XB1, ST-XB2 (satu referensi halus) |
| `ms1_aturan_bantuan` | Penutup (kedua cabang) | ST-MS3 (baris pembuka: pemain tahu bahwa bantuan harus dicantumkan), ST-MS5 |

Flag pintu (`dr_*`) tidak dibaca di sini. Tidak ada flag yang dipakai sebagai gate.

## LAMPIRAN B — EFEK

| Titik | Efek |
|---|---|
| Pilihan 1 A / B | Flag saja |
| Penutup | `ms_proyek_aktif`, `ms1_aturan_bantuan`; HUD tugas "Proyek Bimbingan" |
| Cabang 2B | `ms1_teh` |

**Tidak ada angka di event ini.** Tidak ada perubahan Guanxi, stat, inventori, atau janji. Tidak ada kunci config baru
(memakai `lp_tier1` dan `gate_d4_ce` yang sudah ada).

## LAMPIRAN C — CALLBACK UNTUK ST BERIKUTNYA

Arah baris, bukan teks final. Teks akhir ditulis bersama naskah masing-masing.

| Beat | Flag | Callback |
|---|---|---|
| ST-MS2 | `ms1_tanya_publik` | Xiang Bai memulai sesi tanya-jawab dengan "课后问" lagi, tanpa nada; pemain bisa menjawab dengan benar karena sudah membaca |
| ST-MS2 | `ms1_tanya_privat` | Xiang Bai langsung ke data, tanpa pembukaan. Satu baris: dia sudah tahu pemain bisa membaca dulu |
| ST-MS3 | `ms1_aturan_bantuan` | Ketika pemain menerima bantuan teman, pemain sudah tahu harus mencantumkan nama |
| ST-XB1 | `ms1_teh` | Cangkir kedua muncul lagi, tanpa komentar |
| ST-MS5 | `ms1_tanya_*` | Satu baris dalam epilog Xiang Bai: bagaimana pemain bertanya di awal |

## LAMPIRAN D — KASUS UJI (BVA)

| No | Input | Hasil yang diharapkan |
|---|---|---|
| T1 | Hari 8 Pagi vs Hari 9 Pagi vs Hari 11 Pagi vs Hari 12 Pagi | Tidak terpicu vs terpicu vs terpicu vs tidak terpicu (H12 libur) |
| T2 | Burnout aktif di H9–H10 | Event ditunda ke Pagi pertama setelah Burnout, di dalam atau setelah jendela |
| T3 | `LP = @lp_tier1 − 1` vs `@lp_tier1`, Adegan 1 | Dua varian baris pertama; alur sama |
| T4 | `LP = @lp_tier1 − 1`, Pilihan A | Pertanyaan dalam bahasa Inggris |
| T5 | `LP = @lp_tier1 − 1`, Pilihan B | Xiang Bai pindah ke bahasa Inggris di kalimat kedua |
| T6 | `CE = @gate_d4_ce − 1` vs `@gate_d4_ce`, Cabang 2B | Varian duduk-sebelum-disuruh vs berdiri; varian satu tangan vs dua tangan |
| T7 | Pilihan A | `ms1_tanya_publik` set; `ms1_tanya_privat` tidak set |
| T8 | Pilihan B | `ms1_tanya_privat` dan `ms1_teh` set; `ms1_tanya_publik` tidak set |
| T9 | Kedua cabang | `ms_proyek_aktif` dan `ms1_aturan_bantuan` set; HUD tugas muncul |
| T10 | `KNOWN:102` saat Pilihan A vs tidak | Baris Tongxin Haoran muncul vs tidak |
| T11 | Event dimainkan dua kali (kembali ke save lama) | `ONCE`; tidak terpicu lagi |
| T12 | Event 9 (Xiang Bai: tawaran asisten penelitian) aktif di Pagi yang sama | Event 9 sudah dinonaktifkan; tidak ada dua tawaran proyek yang bertumpuk (lihat Lampiran E, S2) |
| T13 | 1130 (debut Haoran) terjadi sebelum atau sesudah MS1 | MS1 jalan benar dengan atau tanpa `KNOWN:102` |
| T14 | Simulasi 60 hari, empat arketipe | Target `05` tidak berubah; tidak ada angka baru |
| T15 | Penutup, jalur A vs jalur B | Judul proyek tampil di kedua jalur; baris "A claim without data is an opinion" hanya di jalur B (`ms1_tanya_privat`) |
| T16 | Judul proyek di HUD tugas | Judul penuh tampil tanpa terpotong atau pindah baris merusak tata letak (panjang 65 karakter; uji dengan font CJK dan Latin) |

## LAMPIRAN E — KEPUTUSAN DIO

| # | Hal | Default |
|---|---|---|
| S1 | Topik proyek | **Diputuskan Dio (2 Des): tetap.** Judul = *Churn Early-Warning Context Graph with Evidence-Cited AI Answers* ("Churn Graph"). Brief tetap menulis `题目自己定`; Devano mengisi judul itu sendiri di penutup, untuk semua pemain. Asal-usul ide hanya satu kalimat ("masalah yang sudah lama tidak mau pergi dari kepalaku"), tanpa backstory hackathon. Bila Dio ingin mengaitkannya ke pengalaman tertentu Devano, ubah satu kalimat itu saja. Baris varian "opini" hanya muncul jika pemain memilih jalur privat, karena kalimat Xiang Bai itu hanya diucapkan di Cabang 2B |
| S2 | Event 9 (tawaran asisten penelitian) | Nonaktifkan begitu `ST-MS1` diseed (tumpang tindih dengan proyek bimbingan) |
| S3 | Jendela dan Burnout | Jika Burnout menutup H9–H11 penuh, MS1 dimainkan pada Pagi pertama setelahnya; batas keras H14 (menjelang MS2 di H15). Bila belum, dimainkan paksa di Pagi pertama yang tersedia |
| S4 | ID | Bible §9 mengusulkan `tbl_story_events` dengan ID teks (`ST-MS1`). Bila agent memakai `tbl_events` yang ada, pakai alias numerik `1500` (seri 15xx dipesan untuk ST-*). Mengikuti keputusan #5 di bible |
| S5 | Opsi A tidak berbiaya angka | Konsekuensi hanya lewat flag dan baris callback. Bila Dio ingin penalti Guanxi kecil untuk bertanya sebelum membaca, tambahkan satu `response_code` baru; tidak ditulis di sini supaya balancing tidak berubah |
| S6 | Lagu pada ponsel | Tidak disebut judulnya, dan tidak ada lirik |

## LAMPIRAN F — ASUMSI DUNIA YANG DITETAPKAN

Disusun mengikuti kebiasaan umum kampus Tiongkok. Bukan data survei dan bukan kebijakan kampus nyata mana pun yang diverifikasi.

| Elemen | Ketetapan |
|---|---|
| 智学通 | Platform pengumpulan tugas dan unggahan brief (sama dengan EV-02e) |
| Jam kerja dosen | 12.30–13.30 pada hari kerja, tertempel di pintu ruang kerja |
| Ruang kerja | Lorong dosen di lantai tiga gedung kuliah |
| Teh | Dosen menyuguhkan teh tanpa bertanya; tamu menerima dengan dua tangan. Longjing sesuai lembar karakter |
| Bahasa | Xiang Bai mengajar dalam bahasa Mandarin; memakai bahasa Inggris secara individual (tidak di depan kelas) dengan mahasiswa pertukaran |
| Dering ponsel di kelas | Xiang Bai goyah sepersekian detik (fobia suara mendadak, lembar karakter), lalu pulih. Tidak dikomentari oleh siapa pun |
