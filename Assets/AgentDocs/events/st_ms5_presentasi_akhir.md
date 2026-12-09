# ST-MS5A — PRESENTASI AKHIR (Main Story, Hari 58)

**Konvensi naskah** sama dengan `day4_dua_wajah_v2.md` dan `st_ms1_penugasan.md` sampai `st_ms4_pemeriksaan_ii.md`. Narasi orang pertama, lampau, oleh Devano. Dialog `NAMA:`; Mandarin ditulis *(pinyin — terjemahan)*; bahasa Inggris Devano–Haoran tidak diterjemahkan. Gerbang dan angka memakai nama kunci config. Efek sosial memakai kode respons dan mekanisme janji yang sudah ada.

**Cakupan.** Dokumen ini hanya **presentasi akhir** (H58). **Epilog dan penentuan ending (H60) tidak ada di sini.** Keduanya dicadangkan sebagai `ST-MS5B` (ID `1523`, node 17400–17599) dan akan ditulis terpisah; dokumen ini hanya menyerahkan flag (Lampiran C). Keputusan itu mengubah satu hal dari bible: ending **tidak dihitung di awal d58**, melainkan di awal epilog, setelah hasil UAS tahu (Lampiran E, S1).

**Jenis event:** main story, ukuran **L** (6 adegan), wajib dilalui, tanpa gate Guanxi dan tanpa aturan rumor/loneliness (`story_bible_dan_tabel_gate.md` §3, §6). Prioritas 88.

**Fungsi cerita:** MS1–MS4 menanam empat hal. MS5A mempertemukannya di satu ruangan, di depan seseorang yang tidak ikut menanamnya.
1. **Bukti dan abu-abu** (MS1–MS4). Seorang penguji tamu mengajukan satu pertanyaan yang tidak dilatih. Sistem, atau Devano sendiri, tidak punya sumber untuk menjawabnya. Pilihannya: berpura-pura, mengatakan batasnya, menyerahkan kepada Laoshi, atau berjanji menjawab tertulis.
2. **Cadangan** (MS3 → MS4). Listrik ruang seminar turun mendadak di tengah presentasi. Yang menentukan seberapa cepat layar kembali adalah apa yang dikerjakan sebelumnya: berapa tempat penyimpanan, ada tidaknya catatan perubahan.
3. **Mianzi di depan umum** (MS2). Kritik datang dari tamu, bukan dari Xiang Bai. Pemain memilih membantah, menerima, atau bertanya balik.
4. **Nama** (MS1, MS3, MS4). Xiang Bai mengajukan satu pertanyaan penutup: siapa yang membantu. Jawabannya dibaca dari halaman Bantuan, dan dari apa yang sudah diperbaiki atau belum.

Tidak ada pilihan baru yang menghukum kejujuran. Ketiga pilihan yang bisa merusak hasil (berpura-pura, membantah, mengabaikan tautan) adalah pilihan yang sudah diperingatkan teks sebelumnya.

**Motif visual:** garis bawah gelap berarti kalimat itu punya sumber; garis bawah abu-abu putus-putus berarti belum. Sampai di MS5A motif itu berpindah dari graf ke papan layar di depan orang yang tidak pernah belajar membacanya. Jangan dijelaskan sebagai metafora.

**Detail yang sudah ditanam dan dibayar di sini:** Xiang Bai tersentak oleh bunyi mendadak (pintu menutup keras di MS4; penahan karet di engsel; "ponsel dalam mode senyap"). Proyektor mati mendadak adalah salah satu pemicu di lembar karakternya. Teks tidak menjelaskannya.

**Dasar data survei:** Q10 (37,5% menganggap membantah koreksi dosen di depan umum itu tabu), Q11 (menolak halus + janji pengganti 41%), Q9 (44% kesulitan memahami penjelasan cepat; ada jalur Inggris), Q6 (UAS 69% sebagai puncak tekanan; MS5A jatuh di tengah minggu UAS).

**Romansa:** tidak ada. Kehadiran Edelweiss dan Yang Mei di sekitar ruang (Adegan 1 dan 6) hanya tersirat lewat jeda dan pilihan kata.

---

## METADATA EVENT

| Field | Nilai |
|---|---|
| ID (usulan) | `ST-MS5A`, alias numerik `1522` (blok main story `1520–1529`; `1520–1521` sudah dipakai MS3; `1523` dicadangkan untuk `ST-MS5B`) |
| Trigger | `BLOCK_START`, blok **Pagi**, **nominal H58 (Selasa)**. Naskah mengunci hari Selasa dan janji "Rabu malam", sehingga H59 sebagai cadangan hanya aman bila ada varian teks (Lampiran E, S7) |
| Prioritas / ulang | 88 / `ONCE` |
| Syarat | `FLAG:ms4_selesai` (dijamin MS4). Tanpa gate lain |
| NPC | Xiang Bai (101). Dr. Shen (figuran bernama, baru). Wang Siyuan (figuran dari MS2, MS4). Li Haoran, Edelweiss, Yang Mei hanya sebagai pesan dan sekilas di lorong (varian status arc), tanpa percakapan |
| Lokasi | Lorong lantai tiga; Ruang Seminar 3 (Adegan 2–5); lorong lagi (Adegan 6) |
| Node | 17200–17399 (200 node dicadangkan; naskah ini memakai kira-kira 130–150). `ST-MS5B` dimulai dari 17400 |
| Kelas Pagi | AK-01 tetap berjalan normal setelah event; tidak ada efek stat tambahan dari event ini |
| Saat event mulai | membaca dan **membekukan** `AT`, `AP`, `CE` (dipakai untuk hasil), dan membaca status arc empat NPC |
| `on_start_action` | — |
| Aksi baru | `MS5_HASIL` di akhir Adegan 5 (menghitung `ms5_hasil_*`); satu penghubung janji `SET_PROMISE_DEADLINE:101:59` pada Pilihan 3 D (Lampiran B) |
| Saat selesai | `SET_FLAG ms5a_selesai = 1`; satu dari `ms5_hasil_baik` / `_cukup` / `_buruk`; HUD tugas "Proyek Bimbingan" menampilkan hasil |
| Efek angka dalam event | Pilihan 4 A: `GROUP_ARGUE_PUBLIC` ke 101. Pilihan 3 D: janji aktif (+5 / −10 GX ke 101). Selebihnya tidak ada |
| Aturan Burnout | Burnout menghapus slot aktivitas, bukan event cerita. Event tetap terjadi; Devano hadir dengan baris keadaan (Adegan 1) |
| Fallback | Tidak ada di naskah ini. Event wajib dan tidak membaca rumor. Bila slot Pagi H58 bisa diambil event lain, lihat Lampiran E, S7 |

**Kenapa H58 Pagi:** bible menempatkan presentasi akhir di H58 (Selasa), di tengah minggu UAS (H54–H60). H57 Malam adalah petir (1475, prioritas 58) dan H59 Siang adalah 双十一 (1483, prioritas 59); H58 bersih dari minor event. Presentasi diadakan di jam kelas teori dan AK-01 berjalan seperti biasa setelahnya. H58 Siang tetap bebas (Selasa: AK-02 terkunci) dan H58 Malam tetap bebas untuk aktivitas, yang penting bagi janji di Pilihan 3 D. Naskah ditulis untuk H58 dan menyebut hari dalam seminggu di keterangan adegan dan dalam ucapan Xiang Bai ("Rabu malam", "Kamis malam"); tidak ada teks narasi yang menyebut nomor hari. Bila event berprioritas lebih tinggi (mis. rumor, prioritas 90) bisa mengambil Pagi H58, tim harus memilih antara mencadangkan slot itu atau menulis varian H59 (Lampiran E, S7).

**Yang dibaca saat event berjalan (dibekukan di awal):**
- Persiapan: `AT`, `AP`, `CE`, `ms4_on_track`, `ms4_rencana_tunda`, `ms4_demo_siap`, `ms4_tautan_diam`, `ms4_janji_ditepati`.
- Cadangan: `ms4_cadangan_dua`, `ms4_catatan_perubahan`.
- Nama: `ms3_n_bantu`, `ms3_bantu_ea` / `_ym` / `_lh`, `ms2_bantuan_tak_disebut`, `ms3_nama_lengkap`, `ms3_nama_samar`, `ms3_ea_tak_ditulis`, `ms4_nama_diperbaiki`.
- Nuansa dan arc: `LP` (baris Mandarin pengulangan), `ea1_done`, `ea3_done`, `ym1_done`, `ym3_done`, `lh1_done`, `lh2_done`.
- **Tidak dibaca (tanpa varian di MS5A):** `ms1_tanya_*`, `ms2_mianzi_*`, `ms3_hasil_*`, `ms3_hampir_meminta`, `xb1_done`, `xb2_done`. Daftar lengkap flag yang dibaca ada di Lampiran A.2.

---

## ADEGAN 1 — DAFTAR YANG HAMPIR HABIS

*Lorong lantai tiga, depan Ruang Seminar 3. Selasa, 07.40. Cerah. Dingin yang bersih; pemanas belum menyala.*

Napasku terlihat di udara. Itu hal pertama yang kulihat, dan satu-satunya yang bisa kukendalikan.

Pintu Ruang Seminar 3 tertutup. Di atasnya, selembar kertas ditempel dengan selotip biru, sama seperti kertas yang dulu menempel di pintu ruang kerja:

> 期末项目答辩 · 周二 · 第三研讨室 · 每人十二分钟，问答八分钟 · 请带电脑 · 手机静音
> *(Qīmò xiàngmù dábiàn · Zhōu'èr · Dì-sān yántǎo shì · Měi rén shí'èr fēnzhōng, wèndá bā fēnzhōng · Qǐng dài diànnǎo · Shǒujī jìngyīn — "Sidang proyek akhir semester · Selasa · Ruang Seminar 3 · Dua belas menit per orang, tanya-jawab delapan menit · Bawa laptop · Ponsel dalam mode senyap.")*

**[JIKA LP ≥ @lp_tier1]**
> Aku membaca kertas itu sampai selesai, termasuk angka-angka kecil di bawahnya. Dua belas dan delapan. Dua puluh menit untuk setiap orang, dan aku orang kelima.

**[SELAIN ITU]**
> Aku mengenali 十二 dan 八, dan 静音 yang sudah kupelajari. Aku menghitung sisanya dari urutan nama di bawahnya. Dua puluh menit untuk setiap orang, dan namaku kelima.

Di bawah jadwal ada daftar nama dengan pena biru, rapi, dari atas ke bawah. Tiga nama di atasku sudah dicoret garis tipis. Satu nama di atasku belum: Wang Siyuan.

**[JIKA STATUS aktif apa pun (Brain Fog, Homesick, Burnout)]**
> Aku datang dengan tubuh yang terasa setengah langkah di belakang dirinya sendiri. Laptopku sudah terbuka di tangan. Itu satu-satunya yang kupegang dengan yakin.

Dari balik pintu terdengar suara seseorang menjawab, tenang, dua kalimat, jeda, lalu satu kalimat lagi. Tidak ada tepuk tangan. Di ruang itu tidak ada yang bertepuk tangan sejak awal semester.

**[JIKA ada pesan di bawah]**
> Ponselku bergetar di saku, satu kali, lalu lagi. Aku mengeluarkannya dengan satu tangan.

**[JIKA ea3_done]**
> EDELWEISS (Tongxin): "Sarapan dulu. Roti, bukan cuma kopi."
> EDELWEISS (Tongxin): "Aku nggak masuk ruangannya. Aku di ujung lorong aja. Kalau kamu butuh lihat muka yang kamu kenal, nengok ke kiri pas keluar."

**[JIKA ea1_done dan NOT ea3_done]**
> EDELWEISS (Tongxin): "Semangat ya hari ini. Jangan lupa sarapan."

**[JIKA ym3_done]**
> YANG MEI (Tongxin): "Ruang seminar tiga, kan? Aku lewat sana kalau kelasku selesai. Kalau pintunya terbuka satu senti, itu bukan angin."

**[JIKA ym1_done dan NOT ym3_done]**
> YANG MEI (Tongxin): "Semoga lancar. Aku ada kelas pagi, nggak bisa datang."

**[JIKA lh2_done]**
> HAORAN (Tongxin): "Back row, second seat from the aisle. I'm taking notes. (I'm not taking notes.) You got this."

**[JIKA lh1_done dan NOT lh2_done]**
> HAORAN (Tongxin): "Good luck today. Don't read the slides. Read the room."

**[JIKA tidak satu pun pesan di atas menyala]**
> Tidak ada pesan. Ponselku hanya menampilkan jam, dan itu tidak cukup untuk dibaca sebagai apa-apa.

Aku menyalakan mode senyap, dan memeriksanya dua kali.

Wang Siyuan duduk di bangku panjang di bawah jendela, tepat di depan pintu. Dia orang keempat. Laptopnya terbuka di pangkuannya dan jari-jarinya bergerak sedikit di atas papan ketik tanpa mengetik apa pun. Ketika aku mendekat, dia mengangkat kepala.

WANG SIYUAN: "我的手在抖。" *(Wǒ de shǒu zài dǒu. — "Tanganku gemetar.")*

Dia mengatakannya tanpa bercanda. Dia mengangkat tangan kanannya sebentar untuk menunjukkan, lalu menurunkannya lagi.

Giliranku masih satu orang lagi, dua puluh menit. Waktu yang kupunya cukup untuk satu hal.

### ▸ PILIHAN 1 — Dua Puluh Menit

**A. Memeriksa tautan terakhir.**
> Aku duduk di ujung bangku dan membuka Zhixuetong. Tampilan graf, lalu satu per satu titik yang akan kutunjukkan hari ini.
>
> **[JIKA ms4_tautan_diam dan NOT ms4_janji_ditepati]**
> > Titik keenam terbuka ke laporan tahunan. Empat puluh halaman. Aku mengenal halaman itu.
> > Aku tidak ingat kapan terakhir kali aku memeriksa semuanya. Aku mengingat kata-kata dari ruang kerja itu, 全部，重新核对, dan aku menandainya abu-abu dengan tangan yang tidak gemetar karena tidak punya waktu untuk gemetar. Tiga titik lain di dekatnya punya tautan yang sama. Aku menandainya juga.
> > Selesai pukul 07.52.
> > `flag: ms5_cek_tautan`, `ms5_tautan_dibereskan`
>
> **[SELAIN ITU]**
> > Semua titik terbuka ke tempat yang seharusnya. Aku menutup laptop dengan perasaan orang yang memeriksa kunci yang sudah dikunci.
> > `flag: ms5_cek_tautan`

**B. Duduk di sebelah Wang Siyuan.**
> Aku tidak mengatakan apa pun tentang tangannya. Aku mengatakan sesuatu yang bisa kukatakan.
> AKU: "Lihat satu orang saja. Jangan lihat semuanya."
> Dia menatapku sebentar, lalu mengangguk.
> WANG SIYUAN: "谁？" *(Shéi? — "Siapa?")*
> Aku tidak punya jawaban untuk itu. Aku hanya menunjuk, tanpa banyak gerakan, ke pintu.
> Dia tertawa pendek, satu kali, dan tangannya berhenti bergerak sejenak.
> `flag: ms5_siyuan_ditemani`

**C. Berdiri di dekat jendela, menarik napas.**
> Aku tidak melakukan apa pun yang berguna. Aku menarik napas tiga kali dan menghitung uap yang keluar. Dingin di wajahku terasa jujur.
> `flag: ms5_diam_dulu`

### ⤷ GABUNG

Pintu terbuka sedikit. Xiang Bai tidak keluar. Dia hanya menggerakkan satu jari dari dalam ruangan, ke arah Wang Siyuan.

XIANG BAI: "下一位。" *(Xià yí wèi. — "Berikutnya.")*

Wang Siyuan berdiri. Laptopnya terlalu erat di pelukannya. Dia melewati pintu tanpa menoleh, dan pintu itu menutup di belakangnya dengan klik yang sangat pelan, seperti ruangan itu sudah dilatih untuk menutup tanpa bunyi.

Aku tinggal sendirian di lorong.

**[JIKA ea3_done]**
> Di ujung lorong yang paling jauh dari jendela, seseorang berdiri dengan membelakangi dinding, pura-pura membaca papan pengumuman. Sekotak kecil permen ada di tangannya, dan matanya tidak pada papan itu.
> Dia mengangkat tangan, setengah. Tidak melambai. Hanya mengangkat.
> Aku mengangkat tanganku juga, dengan cara yang sama.

**[SELAIN ITU]**
> Lorong itu kosong sampai ujungnya.

Wang Siyuan keluar dua puluh menit kemudian, dengan wajah orang yang baru saja selesai berlari. Dia tidak mengatakan apa-apa. Dia hanya mengangguk padaku sekali.

Xiang Bai membuka pintu lebih lebar kali ini.

XIANG BAI: "下一位。" *(Xià yí wèi. — "Berikutnya.")*

---
## ADEGAN 2 — RUANG SEMINAR 3

*Ruang Seminar 3. Selasa, 08.00.*

Ruangan itu lebih kecil dari ruang kuliah teori, dan itu membuat segalanya terasa lebih dekat. Satu meja panjang membentuk huruf U yang terbuka ke arah layar. Di tengah huruf U itu duduk satu orang yang belum pernah kulihat.

Dia perempuan, sekitar tiga puluhan, dengan mantel abu-abu yang tidak dilepas dan kacamata baca tergantung di tali tipis di lehernya. Di depannya ada sebuah buku catatan, sebuah pena, dan sebuah ponsel yang diletakkan menghadap ke bawah. Dia tidak melihatku ketika aku masuk. Dia sedang melihat layar proyektor yang masih kosong, dengan perhatian orang yang sudah memeriksa sebuah ruangan sebelum benar-benar masuk ke dalamnya.

Xiang Bai duduk di sisi kiri huruf U, sedikit di belakang, dengan buku catatannya yang bersih dan penanya sejajar di tepinya. Cangkir porselen putihnya ada di sudut meja. Dua belas teman sekelas duduk di sepanjang dinding. Wang Siyuan di kursi paling depan, dengan wajah yang sudah tidak gemetar.

**[JIKA lh2_done]**
> Di barisan belakang, kursi kedua dari lorong. Haoran menatap buku catatan di pangkuannya dengan sungguh-sungguh. Dia tidak menulis apa pun. Aku melihat itu dari jarak sepuluh langkah, dan aku merasa sedikit lebih tenang.

**[JIKA lh1_done dan NOT lh2_done]**
> Haoran duduk di barisan belakang, dengan kopi kaleng di tangan. Dia mengangkat kaleng itu setengah senti ketika mataku lewat.

**[JIKA ym3_done]**
> Pintu di belakangku belum menutup rapat. Ada celah sempit, satu senti, di antara daun pintu dan kusennya. Aku tidak menoleh. Aku sengaja tidak menoleh.

XIANG BAI: "这位是沈博士，外聘专家。" *(Zhè wèi shì Shěn bóshì, wàipìn zhuānjiā. — "Ini Dr. Shen, pakar undangan dari luar.")*

Dr. Shen mengangkat kepala untuk pertama kalinya. Dia menatapku dengan cara yang sama seperti dia menatap layar: sebentar, lengkap, tanpa nada.

**[JIKA CE ≥ @gate_d4_ce_high]**
> Aku berdiri tegak sebelum bicara dan menyapa dengan 您. Aku menyebut gelarnya lebih dulu, baru namaku.
> AKU: "沈博士，您好。向老师，各位同学，早上好。" *(Shěn bóshì, nín hǎo. Xiàng lǎoshī, gèwèi tóngxué, zǎoshang hǎo. — "Dr. Shen, selamat pagi. Laoshi Xiang, teman-teman sekalian, selamat pagi.")*
> Dr. Shen mengangguk sekali, dengan jenis anggukan yang tidak berniat diberikan sebagai pujian. Di sisi kiri huruf U, pena Xiang Bai tidak bergerak. Itu bukan hal buruk.

**[SELAIN ITU]**
> Aku mulai bicara sebelum aku selesai berdiri, dalam bahasa Inggris, dengan "Good morning, everyone" yang keluar lebih cepat dari niatku untuk menyebut siapa yang harus kusapa lebih dulu.
> Dr. Shen menaikkan satu alis, kecil sekali. Di sisi kiri, pena Xiang Bai bergerak dua kali di atas kertas, dan goresnya terdengar sampai ke meja. Aku mengoreksi diri dengan satu kalimat, "沈博士，您好。" *(Shěn bóshì, nín hǎo. — "Dr. Shen, selamat pagi.")*, dan itu cukup untuk menahan keadaan, bukan untuk memperbaikinya.

Aku menghubungkan laptopku ke kabel proyektor. Lampu neon di atas kepalaku berkedip sekali, sangat singkat, ketika konektor itu masuk. Tidak ada yang berkomentar. Aku juga tidak.

Layar menyala. Slide pertamaku muncul dengan judul proyek di tengahnya: *Churn Early-Warning Context Graph with Evidence-Cited AI Answers*.

**[JIKA ms4_demo_siap]**
> Di kiri bawah layar, satu tombol kecil: *Demo Langsung*. Aku sudah memeriksanya tiga kali pagi ini.

**[JIKA ms4_on_track dan NOT ms4_demo_siap]**
> Di kiri bawah layar, satu tombol kecil: *Jawaban Tersimpan*. Satu pertanyaan, bersumber, dari bukti yang kukumpulkan sebelum Kamis. Aku tidak berjanji lebih dari itu pada diriku sendiri.

**[JIKA NOT ms4_on_track]**
> Di kiri bawah layar, satu tombol kecil: *Tangkapan Layar*. Aku sudah membuat tangkapan layar jawaban itu dan menyimpannya. Itu bukan sistemnya. Itu gambar dari sistemnya.

Xiang Bai mengangkat satu tangan, telapak terbuka ke arah ruangan, sebagai tanda bahwa aku boleh mulai. Dia tidak mengatakan apa-apa.

Di meja, Dr. Shen membalik ponselnya, menyalakan pencatat waktu tanpa suara, dan meletakkannya kembali menghadap ke atas.

DR. SHEN: "Please begin. Twelve minutes." *(Dia mengucapkannya dengan aksen yang bersih; kalimatnya sengaja pendek.)*

**[JIKA LP ≥ @lp_tier1]**
> Lalu dia mengulangnya dalam bahasa Mandarin, kepada ruangan, bukan kepadaku. "请开始。十二分钟。" *(Qǐng kāishǐ. Shí'èr fēnzhōng. — "Silakan mulai. Dua belas menit.")* Aku mengerti kedua versinya, dan baru kemudian sadar bahwa itu pengujian kecil yang tidak dia umumkan.

---
## ADEGAN 3 — DUA BELAS MENIT

*Ruang Seminar 3. Selasa, 08.02.*

*Event membekukan `AT`, `AP`, `CE` pada awal adegan ini. `at_ok`, `ap_ok`, `ce_ok` dihitung dari nilai beku (Lampiran B.2).*

Aku sudah menghafal dua kalimat pembuka dan melupakan sisanya, dan itu ternyata cukup.

AKU: "Customers leave quietly. Usually they stop doing something thirty days earlier. This project tries to see that thirty days in advance, and to show *why* it thinks so, with a source for every sentence."

Kalimat terakhir kuucapkan sambil melihat ke arah Xiang Bai. Dia tidak bergerak, dan itu berarti kalimatnya tidak salah.

### Isi

Slide kedua sampai keempat adalah isi: kenapa graf, bukan tabel biasa. Aku membuat tiga slide yang masing-masing punya satu gagasan. Slide kedua tentang bagaimana pelanggan, tagihan, keluhan, dan penggunaan menjadi titik-titik yang saling terhubung. Slide ketiga tentang bagaimana pertanyaan "kenapa" berjalan sepanjang garis yang menghubungkan titik-titik itu. Slide keempat tentang apa yang terjadi bila sebuah garis tidak punya bukti.

**[JIKA at_ok]**
> Aku menjelaskannya tanpa melihat catatan. Dr. Shen menulis dua baris di buku catatannya pada slide ketiga, dan satu baris lagi pada slide keempat. Aku tidak melihat apa yang dia tulis. Aku hanya melihat pena itu bergerak, dan terus bergerak.

**[SELAIN ITU]**
> Pada slide ketiga aku kehilangan kalimat di tengah penjelasan. Aku mengulang satu frasa dua kali, mencari kata berikutnya, dan menemukannya terlambat. Dr. Shen berhenti menulis. Dia tidak mengangkat kepala, tapi pena itu tidak bergerak lagi sampai slide kelima.

### Praktik

Slide kelima adalah bagaimana sistem itu bekerja di dalam: bagaimana satu kalimat jawaban mendapat penanda sumber, dan bagaimana penanda itu berubah menjadi garis bawah.

**[JIKA ap_ok]**
> Aku menunjukkan satu jalur dari kalimat ke bukti: kalimat itu, angkanya, halaman dua belas dari laporan, dan satu kalimat berwarna kuning di halaman itu. Aku menjelaskan tiap loncatannya dengan satu kalimat. Dr. Shen mengangguk tanpa sadar, dan menyadarinya sendiri sepersekian detik kemudian.

**[SELAIN ITU]**
> Aku mengklik titik pertama dan menunggu dua detik lebih lama dari yang kuinginkan. Terbuka, tapi aku mengklik sebelum aku tahu persis ke mana arahnya, dan harus mengoreksi diri sambil bicara. Dr. Shen melihat ke layar, bukan padaku.

### Jawaban Bertanda

Slide keenam adalah demonstrasinya.

**[JIKA ms4_demo_siap]**
> Aku menekan *Demo Langsung*. Kursor berkedip di kolom tanya. Aku mengetik pertanyaan yang dulu diketikkan Xiang Bai sendiri di ruang kerjanya, dalam bahasa Mandarin, dengan satu jari yang tidak gemetar karena aku tidak membiarkannya.
> > 合同到期前三十天，哪类客户最容易流失？为什么？ *(Hétong dàoqī qián sānshí tiān, nǎ lèi kèhù zuì róngyì liúshī? Wèishénme? — "Dalam tiga puluh hari sebelum kontrak berakhir, jenis pelanggan mana yang paling mudah berhenti? Kenapa?")*
> Jawaban muncul kalimat demi kalimat, dan setiap kalimat berakhir dengan angka kecil dalam kurung siku. Garis bawah gelap di bawah semuanya. Dr. Shen mencondongkan badan ke depan sedikit, cukup untuk membaca.

**[JIKA ms4_on_track dan NOT ms4_demo_siap]**
> Aku menekan *Jawaban Tersimpan*. Layar menampilkan jawaban yang sama yang pernah ditanyakan Xiang Bai di ruang kerjanya, dengan setiap kalimat bergaris bawah gelap dan angka kecil di ujungnya. Sistem itu tidak berjalan di depan mereka; yang berjalan adalah rekaman dari sistem itu.
> AKU: "This is a saved answer. The live system only covers this one question."
> Aku mengatakannya sebelum ada yang bertanya, dan Dr. Shen menulis satu kata.

**[JIKA NOT ms4_on_track]**
> Aku menekan *Tangkapan Layar*. Layar menampilkan gambar jawaban itu: kalimat-kalimat, angka kecil di ujungnya, garis bawah. Sebagian garis bawahnya gelap; sebagian abu-abu putus-putus, tanpa penjelasan.
> AKU: "This is a screenshot, not the live system. I'd rather tell you that now."
> Dr. Shen tidak menjawab. Dia menulis satu baris, lebih panjang dari yang sebelumnya.

Dr. Shen mengangkat satu jari tanpa mengangkat kepala.

DR. SHEN: "Open source three, please."

Aku tidak mempersiapkan itu. Aku sudah mempersiapkan sumber pertama dan kedua, dan sudah mengingat angka ketiga hanya sebagai angka. Aku mengklik.

**[JIKA ms4_tautan_diam dan NOT ms4_janji_ditepati dan NOT ms5_tautan_dibereskan]**
> Sebuah halaman terbuka. Halaman itu terlalu panjang, dengan lampiran dan nomor halaman di sudut. Laporan tahunan. Empat puluh halaman. Aku tidak perlu melihat sampulnya.
> Kalimat yang seharusnya kuning di halaman dua belas itu tidak ada di sana.
> DR. SHEN: "Where is the sentence?"
> Aku menggulir ke bawah. Aku menggulir ke atas. Tiga detik yang panjang berlalu di ruang kecil itu, dan di sisi kiri huruf U tidak ada pena yang bergerak.
> DR. SHEN: "Next."
> Dia tidak marah. Dia hanya menulis sesuatu, dan aku tahu persis apa itu.
> `flag: ms5_tautan_terbuka`

**[SELAIN ITU]**
> Halaman terbuka ke tempat yang seharusnya: halaman dua belas dari sebuah laporan pendek, dengan satu kalimat berwarna kuning. Dr. Shen membandingkannya dengan kalimat di layar, dengan cara orang yang membaca sampai selesai.
> DR. SHEN: "Okay."
> Itu bukan "good". Itu juga bukan tanda tanya.

Aku sudah menarik napas untuk melanjutkan ke slide ketujuh ketika lampu neon di atas kepalaku berkedip.

Sekali. Kemudian sekali lagi, lebih lama.

Lalu seluruh ruangan turun satu tingkat dalam gelap-setengah, dan proyektor mati dengan satu bunyi *klak* yang keras sekali, seperti buku tebal dibanting ke meja dari ketinggian satu meter. Kipas di dalamnya berhenti dengan satu desah panjang. Layar di belakangku menjadi putih kusam, lalu hitam.

Seseorang menarik napas. Bukan seseorang. Xiang Bai.

Dia tidak bersuara. Itu bagian yang paling jelas. Tangannya, yang sedetik lalu memegang pena, berhenti di tengah kalimat. Kacamatanya turun setengah senti. Dia menutup mata satu detik, dan membukanya lagi, dan tangannya tidak bergerak. Bahunya naik sedikit, lalu tidak turun.

Dr. Shen menoleh ke arahnya. Dia melihat apa yang kulihat, tanpa tahu apa yang dia lihat.

Layar laptopku tetap hidup; baterainya penuh pagi ini. Tapi jendela Zhixuetong di atasnya menunjukkan lingkaran kecil yang berputar, dan di sudut layar ikon Wi-Fi-ku berubah menjadi tanda seru. Aku mendengar seseorang di belakang berbisik, "断电了。" *(Duàn diàn le. — "Listrik padam.")* Gardu lagi.

Ruangan menunggu. Dua belas teman sekelas, satu penguji tamu, satu dosen yang menggenggam tepi mejanya, dan aku.

### ▸ PILIHAN 2 — Dalam Gelap-Setengah

**A. Diam. Menunggu sampai ruangan tenang, lalu bicara pelan.**
> Aku tidak bergerak. Aku menurunkan tanganku dari tetikus dan menaruhnya di meja, telapak ke bawah, seperti orang yang meminta sebuah ruangan untuk berhenti bergetar.
> Sepuluh detik. Aku tidak menghitungnya; aku mendengar jam di dinding.
> Di sisi kiri huruf U, tangan Xiang Bai pelan-pelan melonggar. Dia memakai kacamatanya kembali dan mengangkat pena. Dia tidak menoleh padaku. Tapi ada sesuatu yang tidak kuperhatikan sampai sekarang: sudut matanya mengarah ke arahku selama satu detik, dan pena itu bergerak sekali di atas kertas.
> DR. SHEN: "Take your time."
> AKU: "Terima kasih, Bóshì." Aku mengatakannya dalam bahasa Inggris, dengan suara yang jauh lebih pelan dari tadi. "Let me tell you what you would have seen."
> `flag: ms5_tenang`

**B. Langsung membuka salinan offline, sambil terus bicara.**
> Aku menarik laptopku ke depan dan mengetuk pelan, sepelan yang kubisa. Aku terus berbicara, lebih cepat dari sebelumnya, supaya keheningan itu tidak menjadi milik siapa pun.
> AKU: "I'm opening a local copy. One moment."
> Di sudut mataku, pena Xiang Bai tidak bergerak. Bahunya tetap naik.
> `flag: ms5_langsung`

**C. Meminta maaf kepada Dr. Shen, berulang kali, sambil menunggu listrik kembali.**
> AKU: "I'm so sorry, Bóshì. I'm very sorry. It's the building, the substation is not stable, I'm sorry."
> Aku mengatakannya tiga kali, dengan kata yang berbeda tiap kali. Dr. Shen mendengarkan dengan sabar yang bukan sabar.
> DR. SHEN: "It's fine."
> Itu bukan kata yang kuharapkan. Itu jenis "fine" yang berarti: lanjutkan.
> `flag: ms5_maaf_berulang`

### ⤷ GABUNG — PEMULIHAN

*Pemulihan tidak dipilih pemain. Ia dibaca dari apa yang sudah dikerjakan di MS3–MS4 (Lampiran B.4). Rumus: `cepat` bila `ms4_cadangan_dua`; `lambat` bila `ms4_catatan_perubahan` tanpa `ms4_cadangan_dua`; selain itu `gagal` (termasuk pemain tanpa `ms3_bantu_ym` dan `ms3_bantu_lh`). Pada Pilihan 2 C, pemulihan baru dijalankan setelah listrik kembali, dan teksnya ditandai.*

**[JIKA ms4_cadangan_dua]**
> Di saku depan ranselku ada sebuah flashdisk sebesar kotak korek api. Aku tidak pernah mengembalikannya, dan tidak pernah ditagih. Di dalamnya ada salinan kedua: bukan graf hidup, tapi ekspor yang bisa dibuka tanpa jaringan. Aku menancapkannya ke laptop dengan satu tangan dan membuka berkasnya.
> Dua puluh detik.
> Ketika proyektor menyala kembali, dengan dengung kipas yang pelan, aku sudah siap. Slide ketujuh muncul tepat di tempat aku berhenti.
> Kalimat tentang dua tempat, yang dulu kudengar dari orang lain, tidak kuucapkan keras-keras. Aku hanya menjalankannya.
> `flag: ms5_pulih_cepat`

**[JIKA ms4_catatan_perubahan dan NOT ms4_cadangan_dua]**
> Tidak ada salinan kedua. Tapi ada catatan perubahan, tabel yang dulu kuterima dari seorang teman dan kusalin ke laptopku: kolom perubahan, kolom berkas, kolom kapan. Aku membukanya tanpa jaringan dan mencari baris terakhir yang menyebut *ekspor stabil*.
> Satu menit, mungkin satu setengah. Aku menemukannya, membuka berkas ekspor di folder lokal, dan menunggu proyektor.
> Ketika proyektor menyala kembali, aku belum sepenuhnya siap, tapi aku tahu persis harus mulai dari mana.
> `flag: ms5_pulih_lambat`

**[SELAIN ITU]**
> Hanya ada satu salinan, dan salinan itu ada di Zhixuetong, dan Zhixuetong butuh jaringan.
> Aku menunggu jaringan dengan jari di atas papan ketik. Proyektor menyala kembali dengan layar kosong. Aku membuka folder lokal dan menemukan sebelas berkas dengan nama yang hampir sama, tanpa catatan tentang mana yang terakhir.
> Aku membuka tiga, dan semuanya bukan yang kucari.
> `flag: ms5_pulih_gagal`

**[JIKA ms5_maaf_berulang]**
> *(Pemulihan di atas baru berjalan setelah listrik kembali, tiga menit kemudian. Waktu yang tersisa dipotong dengan jumlah yang sama.)*

**[JIKA ms5_pulih_cepat atau ms5_pulih_lambat]**
> Aku melanjutkan dengan dua slide terakhir dan menutup sebelum Xiang Bai mengangkat satu tangan sebagai tanda dua belas menit.

**[JIKA ms5_pulih_gagal]**
> Aku melanjutkan tanpa layar. Aku menjelaskan slide ketujuh dan kedelapan dari ingatan, kata demi kata, seperti pembaca yang sedang membacakan sesuatu yang tidak ada di depannya. Itu cukup untuk menutup. Itu tidak cukup untuk meyakinkan.

XIANG BAI: "时间到。" *(Shíjiān dào. — "Waktu habis.")*

Dia mengatakannya pelan, lebih pelan dari biasa, dan tanpa mengangkat tangan.

---
## ADEGAN 4 — YANG TIDAK DILATIH

*Ruang Seminar 3. Selasa, 08.14. Delapan menit tanya-jawab.*

Dr. Shen menurunkan penanya. Dia melepas kacamata baca dari hidungnya dan membiarkannya tergantung di tali, lalu menyatukan kedua tangannya di atas buku catatan, dengan cara orang yang baru saja memutuskan sesuatu.

DR. SHEN: "Two questions. The first one you did not rehearse."

**[JIKA LP ≥ @lp_tier1]**
> Dia mengatakannya lagi dalam bahasa Mandarin, kepada ruangan, bukan kepadaku. "第一个问题，你没有准备过。" *(Dì-yī ge wèntí, nǐ méiyǒu zhǔnbèi guo. — "Pertanyaan pertama, tidak kamu persiapkan.")*

Aku melihat ke Xiang Bai. Dia tidak menatapku. Dia menatap buku catatannya, dengan penanya sejajar di tepinya.

DR. SHEN: "If a customer upgraded their plan last month, would your system still warn you about them? Why, or why not?"

**[JIKA LP ≥ @lp_tier1]**
> Dia mengulangnya sekali lagi, kali ini dalam bahasa Mandarin, lebih lambat. "如果一个客户上个月刚升级了套餐，系统还会提醒你吗？" *(Rúguǒ yí ge kèhù shàng ge yuè gāng shēngjí le tàocān, xìtǒng hái huì tíxǐng nǐ ma? — "Kalau seorang pelanggan baru saja meningkatkan paketnya bulan lalu, apakah sistem masih akan memperingatkanmu?")*

Itu pertanyaan yang tidak ada di slide mana pun. Itu juga pertanyaan yang tidak ada di folder `bukti/` mana pun.

**[JIKA ms4_demo_siap dan NOT ms5_pulih_gagal]**
> Aku membuka kolom tanya di layar yang sudah kembali hidup, dan mengetik pertanyaannya persis seperti yang dia ucapkan. Dr. Shen tidak memintaku. Aku melakukannya karena menurutku itu satu-satunya hal yang jujur untuk dilakukan di depan sebuah sistem yang sudah kuajarkan untuk menunjukkan sumbernya.
> Jawaban muncul dua kalimat:
> > Plan upgrades are recorded in the billing events table. <u>[2]</u>
> > ~~Customers who upgrade are generally less likely to leave soon after.~~
> Kalimat pertama bergaris bawah gelap. Kalimat kedua bergaris bawah abu-abu putus-putus, tanpa angka.
> Ruangan sunyi. Layar menunjukkan apa yang kuajarkan padanya untuk ditunjukkan.

**[SELAIN ITU]**
> Aku tidak bisa mengetikkan pertanyaan itu ke sistem. Layar di belakangku menunjukkan jawaban yang tersimpan, atau gambar dari jawaban itu, atau tidak ada apa pun. Apa pun yang kujawab sekarang, kujawab dari kepalaku.
> Aku mencari di dalam kepalaku untuk bukti yang pernah kukumpulkan tentang pelanggan yang meningkatkan paketnya. Aku menemukan satu tabel di folder `bukti/` yang mencatat peningkatan paket, dan tidak menemukan apa pun yang menghubungkannya dengan keputusan berhenti.

Dr. Shen menunggu. Dia tidak melihat jam. Di sisi kiri, Xiang Bai juga tidak.

### ▸ PILIHAN 3 — Pertanyaan Tamu

**A. Menjawab dengan yakin, seolah buktinya ada.**
> AKU: "Customers who upgrade are less likely to leave, Bóshì. Usually they've just committed to something. The system would deprioritize them."
> Aku mengatakannya dengan nada orang yang sudah tahu jawabannya. Kalimatnya keluar rapi, sebersih kalimat pembuka tadi.
>
> **[JIKA ms4_demo_siap dan NOT ms5_pulih_gagal]**
> > Dr. Shen tidak menatapku. Dia mengangkat satu jari ke arah layar, ke kalimat kedua, ke garis bawah putus-putus.
> > DR. SHEN: "That sentence is gray. What does gray mean on your slide four?"
> > Aku menjelaskan slide keempat sendiri tiga menit yang lalu. Aku tahu jawabannya. Aku tidak ingin mengucapkannya.
> > AKU: "No source yet."
> > DR. SHEN: "And you said it as a fact."
> > Dia tidak menaikkan nada. Dia menulis satu baris di buku catatannya. Pena Xiang Bai tidak bergerak sama sekali.
>
> **[SELAIN ITU]**
> > DR. SHEN: "What is the source?"
> > Aku membuka mulut dan tidak punya apa pun untuk ditutup dengannya. Tiga detik yang panjang berlalu di ruangan kecil itu.
> > DR. SHEN: "I see."
> > Dia menulis satu baris di buku catatannya. Pena Xiang Bai tidak bergerak sama sekali.
>
> `flag: ms5_bluff`

**B. Mengatakan batasnya.**
>
> **[JIKA ms4_demo_siap dan NOT ms5_pulih_gagal]**
> > AKU: "Bóshì, the second sentence is gray. That means the system is telling you it doesn't know. The data I collected records upgrades, but it has nothing that connects them to leaving. I won't present that sentence as a finding."
>
> **[SELAIN ITU]**
> > AKU: "Bóshì, I don't have evidence for that. The data I collected records plan upgrades, but nothing that connects them to leaving. I won't present a guess as a finding."
>
> Dr. Shen mengangkat kepala untuk pertama kalinya sejak aku mulai bicara. Dia menatapku lebih lama dari yang dia lakukan ketika aku masuk.
> DR. SHEN: "Then what would you collect?"
> AKU: "Whether they cancelled within the next billing cycle. And whether they contacted support in between."
> Dia menulis satu baris. Lalu, setelah jeda yang cukup panjang untuk terasa disengaja, satu baris lagi.
> `flag: ms5_jujur`

**C. Menoleh ke Xiang Bai.**
> Aku menoleh, setengah badan. Itu dilakukan sebelum aku sempat memikirkannya.
> Xiang Bai tidak mengangkat kepala.
> XIANG BAI: "你回答。" *(Nǐ huídá. — "Kamu yang menjawab.")*
> DR. SHEN: "He's not on the stage."
> Dia mengatakannya tanpa senyum, tanpa kejam, hanya sebagai fakta. Beberapa teman sekelas menunduk. Aku merasakan wajahku menghangat sampai ke telinga.
> AKU: "I don't have that evidence, Bóshì. I should have said so first."
> `flag: ms5_serahkan`

**D. Berjanji menjawab tertulis.**
> AKU: "Bóshì, I don't have the evidence for that yet. I'd like to check the data, and send a written answer through Zhixuetong to Laoshi Xiang before Wednesday evening."
> Dr. Shen menimbang kalimat itu, seperti menimbang sesuatu yang berat dan tidak perlu dibuang.
> DR. SHEN: "Send it to Teacher Xiang."
> Dia menoleh ke Xiang Bai, yang mengangguk sekali dan menulis sesuatu di tepi halamannya. Itu adalah janji, dan sekarang ada saksi.
> `flag: ms5_janji_tertulis`
> `efek: SET_PROMISE_DEADLINE:101:59 (Lampiran B.5)`

### ⤷ GABUNG

Dr. Shen membalik halaman di buku catatannya. Dia melihat ke bawah sebentar, dan ketika dia kembali menatapku, ada sesuatu di wajahnya yang bukan lagi pertanyaan.

DR. SHEN: "Second. Let me be direct."

Dia menyatukan jari-jarinya.

DR. SHEN: "What you showed is an explanation system. It tells me why a customer left. That is useful. But early warning means telling me *before* it is too late. I don't see that yet. Why should I call this early warning?"

Itu bukan pertanyaan. Itu kritik yang ditulis sebagai pertanyaan, dan semua orang di ruangan tahu bedanya.

Dua belas teman sekelas menahan napas bersama-sama, dengan kekompakan orang yang pernah mengalami kritik di depan umum dan tidak ingin menjadi saksi kedua kalinya. Wang Siyuan menunduk. Di barisan belakang, seseorang mengubah posisi duduknya, dan kursinya berderit pelan.

Di sisi kiri huruf U, Xiang Bai mengangkat satu jari dari meja. Hanya satu. Itu bukan perintah. Itu cara dia berkata, tanpa kata: *jawab sebagai dirimu sendiri.*

### ▸ PILIHAN 4 — Di Depan Dua Belas Orang

**A. Membantah.**
> AKU: "With respect, Bóshì, that's not correct. The graph connects signals thirty days before a contract ends. Slide six is an example of exactly that."
> Aku mengatakannya dengan tegas. Aku mengatakannya di depan dua belas orang.
> DR. SHEN: "Is it? Slide six is a customer who already left."
> Ruangan hening. Dia tidak mengangkat suara. Dia tidak perlu. Di sisi kiri, Xiang Bai meletakkan penanya sejajar dengan tepi buku catatannya, dengan satu gerakan lambat, seperti seseorang yang menutup pintu tanpa bunyi.
> `flag: ms5_mianzi_bantah`
> `efek: GROUP_ARGUE_PUBLIC ke 101`

**B. Menerima, dan menyebut batasnya.**
> AKU: "You're right, Bóshì. What I've shown is the evidence trail in one direction, from a customer who left back to the signals. Warning someone in advance is the next step, and I can't claim it yet."
> Dr. Shen tidak langsung menjawab. Aku mendengar jam di dinding, dan sesuatu yang lebih kecil: pena Xiang Bai, bergerak sekali.
> DR. SHEN: "That's honest."
> Itu bukan "good". Itu bukan "well done". Itu kata yang tidak kudengar dari banyak orang di tempat ini, dan aku tidak tahu bagaimana menyimpannya.
> `flag: ms5_mianzi_terima`

**C. Bertanya balik, dengan hormat.**
> AKU: "That's a fair point, Bóshì. Could you describe a case where you'd expect a warning that this system would miss? I'd like to add it as the next test."
> Dr. Shen menatapku dua detik.
> DR. SHEN: "A customer who goes quiet for six weeks and then cancels. No complaint. No billing issue."
> AKU: "Thank you. I'll add it."
> Dia menulis sesuatu, dan merobek sehelai kecil kertas dari buku catatannya. Dia tidak memberikannya padaku. Dia meletakkannya di tepi meja, di tempat yang bisa kujangkau.
> `flag: ms5_mianzi_tanya`

### ⤷ GABUNG

Xiang Bai mengangkat satu tangan, telapak terbuka ke arah ruangan. Waktu delapan menit sudah habis.

---
## ADEGAN 5 — PERTANYAAN TERAKHIR

*Ruang Seminar 3. Selasa, 08.22.*

Xiang Bai tidak membuka buku catatan. Dia menaruh kedua tangannya di atas meja, telapak ke bawah, dan itu sudah cukup untuk membuat ruangan diam kembali.

XIANG BAI: "最后一个问题。" *(Zuìhòu yí ge wèntí. — "Pertanyaan terakhir.")*

Dr. Shen menoleh padanya, setengah terkejut. Penguji tamu biasanya yang menutup.

XIANG BAI: "It is a rule of this class, Doctor Shen. Every student, the same one." Dia mengatakannya dalam bahasa Inggris yang datar dan sangat benar, dan Dr. Shen mengangguk, mempersilakan.

Dia menatapku. Bukan ke layar, bukan ke slide, bukan ke jawaban yang baru kuberikan.

XIANG BAI: "谁帮了你？" *(Shéi bāng le nǐ? — "Siapa yang membantumu?")*

Ini ketiga kalinya. Yang pertama di ruang kuliah, ketika aku tidak punya jawaban. Yang kedua di ruang kerjanya, di depan sebuah halaman kosong. Sekarang ada dua belas orang yang mendengar, dan seorang tamu yang tidak tahu bahwa pertanyaan ini sudah dua kali ditanyakan.

**[JIKA FLAG:ms2_bantuan_tak_disebut]**
> Dia tidak menyebut waktu itu. Dia tidak perlu. Penanya di tepi bukunya sejajar, dan tidak bergerak.

**[JIKA ms3_n_bantu = 0]**
> Aku tidak butuh waktu untuk memutuskan, karena tidak ada yang perlu diputuskan.
> AKU: "Tidak ada, Laoshi. Hanya saya."
> Xiang Bai menatapku lama, bukan dengan curiga. Dengan cara orang yang membaca sebuah halaman dan sudah tahu apa yang tertulis di bagian yang tidak dia buka.
> XIANG BAI: "好。我记着。" *(Hǎo. Wǒ jìzhe. — "Baik. Saya ingat.")*
> Dr. Shen menulis sesuatu, singkat. Mungkin hanya *no collaborators*.
> `flag: ms5_nama_kosong`
> *(→ ⤷ GABUNG — SLIDE TERAKHIR)*

### ▸ PILIHAN 5 — Nama-nama *(hanya bila `ms3_n_bantu ≥ 1`)*

*Slide terakhir proyekku bernama* Bantuan. *Isinya ditentukan oleh apa yang kutulis di halaman Xiang Bai pada MS3 dan oleh apa yang kuperbaiki di MS4: lengkap bila `ms3_nama_lengkap`, atau `ms3_nama_samar` dengan `ms4_nama_diperbaiki`; berlubang bila `ms3_nama_samar` tanpa `ms4_nama_diperbaiki`, atau bila `ms3_ea_tak_ditulis`. Slide itu tidak berubah menurut pilihan di sini.*

**A. Menyebut semua nama dengan peran masing-masing, dengan suara sendiri.**
> Aku tidak menoleh ke slide. Aku mengatakannya satu per satu, dan setiap nama kutambah dengan apa yang dia kerjakan, bukan hanya siapa dia.
>
> **[JIKA FLAG:ms3_bantu_ym]**
> > AKU: "Yang Mei. Dia memberi saya tempat kedua untuk menyimpan semuanya, supaya tidak hilang dua kali."
> >
> > **[JIKA ym3_done]**
> > > Celah satu senti di pintu di belakangku tidak berubah. Tapi di lantai lorong ada sesuatu yang bergeser, bunyi sepatu yang terlalu cepat berpindah, lalu langkah yang menjauh dengan tergesa. Aku tidak menoleh. Aku tahu siapa yang tidak mau berdiri di depan sebuah ruangan yang sedang menyebut namanya.
> >
> > **[SELAIN ITU]**
> > > Dia tidak ada di ruangan itu. Aku tetap mengatakan namanya, pada ruang kosong di antara dua kursi.
>
> **[JIKA FLAG:ms3_bantu_lh]**
> > AKU: "Li Haoran. Dia membaca laporan bersama saya sampai selesai, dan menunjukkan titik yang saya kira sudah mati."
> > Di barisan belakang, kursi berderit sekali, dan seseorang berkata sangat pelan, dalam bahasa Inggris, "Dude." Beberapa orang tertawa pendek. Xiang Bai tidak menegur.
>
> **[JIKA FLAG:ms3_bantu_ea]**
> > AKU: "Edelweiss. Dia memastikan saya makan, dan menemani saya duduk ketika saya tidak bisa melakukan apa pun."
> > Aku mengatakannya dengan nada yang sama seperti nama yang lain. Itu tidak mudah. Ruangan tidak punya cara untuk mengetahui bahwa itu tidak mudah, dan itu adalah kebaikannya.
>
> **[JIKA FLAG:ms3_ea_tak_ditulis]**
> > Xiang Bai mengangkat kepala sedikit, hanya pada nama terakhir itu.
> > XIANG BAI: "这次说出来了。" *(Zhè cì shuō chūlái le. — "Kali ini disebut.")*
> > Dia tidak menambahkan apa pun.
>
> Dr. Shen menulis tiga baris pendek dan tidak berkomentar. Xiang Bai mengangguk sekali, kecil, seperti orang menutup sebuah buku besar.
> `flag: ms5_nama_lisan`

**B. Menunjuk ke slide Bantuan.** *(disembunyikan bila `ms5_pulih_gagal`: layar tetap kosong dan tidak ada slide yang bisa ditunjuk)*
> Aku menoleh ke slide terakhir, yang sudah terpasang sejak tadi. Aku tidak bergerak dari tempatku.
> AKU: "It's on the last slide, Laoshi."
>
> **[JIKA slide lengkap]**
> > Nama-nama itu ada di sana, dengan peran masing-masing, dan tidak ada yang kutambahkan dengan suara. Xiang Bai membaca layar dari atas ke bawah.
> > XIANG BAI: "写了。" *(Xiěle. — "Sudah tertulis.")*
> > Itu bukan "bagus". Itu hanya konfirmasi bahwa jawabannya ada di tempat aku bilang.
> > `flag: ms5_nama_slide`
>
> **[JIKA slide berlubang]**
> > Layar menunjukkan apa yang kutulis dulu: satu kata yang bukan nama, atau daftar dengan satu baris kosong di tengahnya.
> > Xiang Bai membacanya dari atas, dan berhenti pada bagian yang berlubang.
> > XIANG BAI: "这里，缺一个。" *(Zhèlǐ, quē yí ge. — "Di sini, kurang satu.")*
> > Dia tidak bertanya siapa. Dia hanya menunggu. Dua belas orang di ruangan itu menunggu bersamanya, dan aku mengerti bahwa kesempatan untuk menyebut nama itu hanya berlaku sekali.
> > AKU: "Saya akan memperbaikinya, Laoshi."
> > XIANG BAI: "什么时候？" *(Shénme shíhou? — "Kapan?")*
> > AKU: "Setelah ini."
> > Dia mengangguk dan menulis satu baris. Dr. Shen melihat dari buku catatannya ke wajahku, lalu ke wajah Xiang Bai, tanpa bertanya apa yang baru saja terjadi.
> > `flag: ms5_nama_slide`
> > `flag: ms5_nama_belum`

**C. Mengucapkan terima kasih kepada semua orang yang membantu, tanpa nama.**
> AKU: "Terima kasih untuk semua yang membantu, Laoshi. Saya tidak akan bisa menyelesaikan ini sendiri."
> Kalimat itu benar. Kalimat itu juga tidak mengatakan apa-apa.
> Xiang Bai menatapku, dan ini yang paling lama.
> XIANG BAI: "朋友不是名字。" *(Péngyou bú shì míngzi. — "Teman bukan nama.")*
> Dia mengatakannya persis seperti dulu, kata demi kata, dengan penanya yang sama, di tempat yang sama. Aku tahu aku seharusnya sudah belajar. Dua belas orang di ruangan itu tidak tahu bahwa ini adalah kalimat yang sudah pernah didengar seseorang.
> Dr. Shen menulis satu baris pendek.
> `flag: ms5_nama_samar`

### ⤷ GABUNG — SLIDE TERAKHIR

Dr. Shen menutup buku catatannya. Dia mengangkat kacamata baca dari talinya dan memakainya kembali, tanda bahwa dia sudah selesai menilai.

DR. SHEN: "Thank you, Mr. Pratama."

Dia mengatakan nama keluargaku dengan benar, dengan penekanan yang tidak lazim bagi orang yang tidak pernah mendengar nama seperti itu. Dia pasti sudah membacanya dua kali di daftar.

XIANG BAI: "下一位。" *(Xià yí wèi. — "Berikutnya.")*

Aku mencabut kabel dari laptop, menutup layarnya setengah, dan berdiri. Ruang Seminar 3 terasa jauh lebih besar dari waktu aku masuk.

*Sistem menjalankan `MS5_HASIL` di akhir adegan ini (Lampiran B). Hasilnya tidak ditampilkan pada pemain di adegan ini.*

---
## ADEGAN 6 — LORONG

*Lorong lantai 3. Selasa, 08.26.*

Pintu menutup di belakangku dengan klik yang sama seperti tadi.

Lorong itu sama dengan yang kutinggalkan dua puluh menit lalu: dingin, tanpa pemanas, dengan papan pengumuman yang sama dan pelat nama di atas pintu yang sama. Yang berbeda hanya aku. Telapak tanganku basah, dan baru sekarang aku merasakannya.

Aku duduk di bangku di bawah jendela, dan menyadari bahwa lututku tidak mau diam.

Dari balik pintu terdengar suara seseorang memulai, dalam bahasa Inggris, dengan kalimat pembuka yang belum berani. Itu orang keenam. Aku tidak mengenal suaranya.

### ⤷ HASIL

Pintu terbuka sekali lagi, empat menit kemudian. Xiang Bai keluar, hanya satu langkah, dengan cangkir porselen putih di tangan kiri. Dia menutup pintu di belakangnya dengan pelan, dan berdiri di depanku, dan aku langsung berdiri.

Dia tidak menyuruhku duduk lagi. Dia hanya menunggu aku selesai berdiri.

**[JIKA ms5_hasil_baik]**
> XIANG BAI: "做得对。" *(Zuò de duì. — "Dikerjakan dengan benar.")*
> Dia menyesap isi cangkirnya.
> XIANG BAI: "沈博士写了很多。" *(Shěn bóshì xiě le hěn duō. — "Dr. Shen menulis banyak.")*
> Itu kalimat paling panjang yang pernah dia ucapkan tentang pekerjaanku. Dia tidak mengatakan apa isinya, dan aku mengerti bahwa isinya bukan urusanku sampai Zhixuetong membukanya.

**[JIKA ms5_hasil_cukup]**
> XIANG BAI: "还可以。" *(Hái kěyǐ. — "Lumayan.")*
> Dia menyesap isi cangkirnya.
> XIANG BAI: "不够的地方，你自己知道。" *(Bú gòu de dìfang, nǐ zìjǐ zhīdào. — "Bagian yang kurang, kamu sendiri tahu.")*
> Aku tahu. Itu bagian yang paling tidak enak: dia tidak perlu menyebutkan apa-apanya.

**[JIKA ms5_hasil_buruk]**
> XIANG BAI: "这次不行。" *(Zhè cì bù xíng. — "Kali ini tidak.")*
> Dia mengatakannya tanpa menaikkan atau menurunkan suara, seperti membaca angka di sebuah papan.
> Dia tidak menambahkan apa pun. Dia hanya menatapku sampai aku mengerti bahwa kalimat itu sudah selesai, bukan menggantung.

**[JIKA ms4_rencana_tunda]**
> XIANG BAI: "没有现场演示，我降了一档。" *(Méiyǒu xiànchǎng yǎnshì, wǒ jiàng le yì dǎng. — "Tidak ada demo langsung. Saya turunkan satu tingkat.")*
> Itu bukan hukuman. Itu hitungan yang dia sebutkan keras-keras karena dia tidak suka hitungan yang tidak diumumkan. Aku mengingat sebuah pagi di ruang kerjanya, ketika aku menyebut hari Senin sebagai awal dan dia menulis kalimat pendek, *saya catat, bukan sebagai rencana*.

**[JIKA ms5_bluff]**
> XIANG BAI: "有一句话，你当成了事实。" *(Yǒu yí jù huà, nǐ dāngchéng le shìshí. — "Ada satu kalimat yang kamu ucapkan sebagai fakta.")*
> Aku tidak perlu bertanya kalimat yang mana.

**[SELAIN ITU, JIKA ms5_tautan_terbuka]**
> XIANG BAI: "第三个来源，你没有打开过。" *(Dì-sān ge láiyuán, nǐ méiyǒu dǎkāi guo. — "Sumber ketiga, kamu belum pernah membukanya.")*
> Aku tidak membantah. Empat puluh halaman laporan tahunan itu masih ada di belakang mataku, dan di tengahnya tidak ada kalimat kuning di halaman dua belas.

**[SELAIN ITU, JIKA ms5_mianzi_bantah]**
> XIANG BAI: "和客人争，不对。" *(Hé kèrén zhēng, bú duì. — "Berdebat dengan tamu, itu tidak benar.")*
> Dia mengatakannya dengan kalimat yang sama pendeknya dengan semua kalimat lainnya. Itu justru yang membuatnya lebih berat.

**[JIKA ms5_janji_tertulis]**
> XIANG BAI: "周三晚上，智学通。" *(Zhōusān wǎnshang, Zhìxuétōng. — "Rabu malam, Zhixuetong.")*
> Dia tidak menanyakan apakah aku ingat. Dia menyebut tempat dan waktunya, seperti menulis alamat di amplop.

**[JIKA ms4_on_track]**
> XIANG BAI: "周四晚上，我还是要看。" *(Zhōusì wǎnshang, wǒ háishi yào kàn. — "Kamis malam, saya tetap mau lihat.")*

**[JIKA NOT ms4_on_track]**
> XIANG BAI: "周四晚上之前，补上。" *(Zhōusì wǎnshang zhīqián, bǔ shàng. — "Sebelum Kamis malam, lengkapi.")*

Dia menunggu aku mengangguk. Lalu dia berbalik, membuka pintu, dan masuk tanpa menoleh, dan pintu menutup dengan klik yang sama.

Nilai resminya akan muncul di Zhixuetong, dan aku tidak punya urusan menunggunya di lorong.

### ⤷ YANG DITINGGALKAN LORONG

Aku berdiri sebentar. Kakiku tidak tahu harus ke mana. Papan pengumuman di sebelahku masih menempel dengan pengumuman yang sama, hanya satu lembar baru di sudut kanan bawah, dengan ketebalan tinta yang berbeda: pemberitahuan gardu listrik, tanda tangan seseorang yang tidak kukenal, tanggal hari ini.

Ponselku bergetar sebelum aku sempat menyimpannya.

**[JIKA ea3_done]**
> Edelweiss tidak lagi di ujung lorong. Dia sudah berdiri di depanku, dengan kotak permen kecil yang tutupnya terbuka, dan itu terjadi tanpa bunyi langkah sama sekali.
> EDELWEISS: "Tadi ada bunyi *klak* keras banget dari dalam." Dia menunjuk pintu dengan dagu. "Aku kaget sampai permennya jatuh dua."
> Dia mengulurkan kotak itu. Aku mengambil satu.
> EDELWEISS: "Aku nggak tanya hasilnya." Dia berhenti sebentar. "Kamu cerita kalau mau."
> Aku tidak tahu harus mengatakan apa, jadi aku mengatakan hal yang benar: "Aku mau. Tapi nanti."
> EDELWEISS: "Nanti juga boleh."
> Dia tidak pergi, dan aku tidak memintanya pergi. Kami berdiri di lorong yang dingin, dan permen di mulutku rasa jeruk.

**[SELAIN ITU, JIKA ea1_done]**
> EDELWEISS (Tongxin): "Gedung tiga mati lampu ya? Kamu nggak apa-apa?"
> EDELWEISS (Tongxin): "Makan siang jangan dilewat."

**[JIKA ym3_done dan ms3_bantu_ym dan ms5_nama_lisan]**
> YANG MEI (Tongxin): "Aku dengar."
> YANG MEI (Tongxin): "Jangan bilang siapa-siapa aku dengar."

**[SELAIN ITU, JIKA ym3_done]**
> YANG MEI (Tongxin): "Kudengar listrik mati. Kamu baik-baik aja?"

**[SELAIN ITU, JIKA ym1_done]**
> YANG MEI (Tongxin): "Gedung tiga mati listrik. Semoga kamu sudah selesai."

**[JIKA lh2_done dan ms3_bantu_lh dan ms5_nama_lisan]**
> HAORAN (Tongxin): "Dude. That 'dude' in the back was not me."
> HAORAN (Tongxin): "(It was me.)"

**[SELAIN ITU, JIKA lh1_done atau lh2_done]**
> HAORAN (Tongxin): "That blackout. Bro. Did the grey dots survive?"

**[JIKA ms5_pulih_gagal]**
> Aku tidak menjawab satu pun dari pesan itu dengan benar. Aku mengetik, menghapus, mengetik, dan akhirnya mengirim satu kata yang sama ke semuanya: *selesai*.

Notifikasi baru muncul di bagian atas layar, dengan bunyi kecil yang tidak kuingat pernah kuaktifkan:

> **智学通 · Zhixuetong**
> 【期末评估通知】周四 · 学期总评 · 请查看详情
> *(Qīmò pínggū tōngzhī — "Pemberitahuan Evaluasi Akhir. Kamis. Penilaian semester. Silakan lihat rincian.")*

Itu bukan nilai presentasi. Itu hari berikutnya, yang sudah ada di kalender sebelum aku masuk ke ruangan itu.

Kelas Pagi mulai satu jam lagi. Aku memasukkan ponsel ke saku, dan berjalan menuruni tangga yang dingin, satu lantai demi satu lantai.

`flag: ms5a_selesai`
`flag: ms5_hasil_baik | ms5_hasil_cukup | ms5_hasil_buruk` *(salah satu, diatur oleh `MS5_HASIL`)*
`efek: HUD_STATUS (hasil presentasi akhir); AK-01 Pagi berjalan normal setelah adegan.`

---

# LAMPIRAN

## Lampiran A — Flag, Aksi, dan Peta Node

### A.1 Flag baru yang disetel ST-MS5A

| Flag | Disetel oleh | Dibaca oleh |
|---|---|---|
| `ms5_cek_tautan` | Adegan 1, Pilihan 1 A | Adegan 3 (kondisi paparan tautan) |
| `ms5_tautan_dibereskan` | Adegan 1, Pilihan 1 A, hanya bila `ms4_tautan_diam` dan NOT `ms4_janji_ditepati` | Adegan 3 (menghapus paparan) |
| `ms5_siyuan_ditemani` | Adegan 1, Pilihan 1 B | MS5B (satu baris epilog Wang Siyuan) |
| `ms5_diam_dulu` | Adegan 1, Pilihan 1 C | tidak dibaca; hanya penanda |
| `ms5_tenang` | Adegan 3, Pilihan 2 A | `gangguan_ok` (B.2) |
| `ms5_langsung` | Adegan 3, Pilihan 2 B | `gangguan_ok` (B.2) |
| `ms5_maaf_berulang` | Adegan 3, Pilihan 2 C | Adegan 3 (pemulihan tertunda tiga menit) |
| `ms5_pulih_cepat` / `_lambat` / `_gagal` | Adegan 3, ⤷ GABUNG — PEMULIHAN (dari flag MS3–MS4, B.4) | `gangguan_ok`; Adegan 4, 6; MS5B |
| `ms5_tautan_terbuka` | Adegan 3, sumber ketiga | Cap hasil (B.3); Adegan 6; MS5B |
| `ms5_bluff` | Adegan 4, Pilihan 3 A | Cap hasil (B.3); Adegan 6; MS5B |
| `ms5_jujur` | Adegan 4, Pilihan 3 B | `jujur_ok` (B.2) |
| `ms5_serahkan` | Adegan 4, Pilihan 3 C | MS5B |
| `ms5_janji_tertulis` | Adegan 4, Pilihan 3 D | `jujur_ok`; Adegan 6; resolusi janji (B.5) |
| `ms5_mianzi_bantah` | Adegan 4, Pilihan 4 A | Cap hasil (B.3); Adegan 6; MS5B |
| `ms5_mianzi_terima` / `_tanya` | Adegan 4, Pilihan 4 B / C | `mianzi_ok` (B.2) |
| `ms5_nama_kosong` | Adegan 5, bila `ms3_n_bantu = 0` | MS5B |
| `ms5_nama_lisan` | Adegan 5, Pilihan 5 A | Adegan 6 (pesan Yang Mei, Haoran); MS5B |
| `ms5_nama_slide` | Adegan 5, Pilihan 5 B | MS5B |
| `ms5_nama_belum` | Adegan 5, Pilihan 5 B, bila slide berlubang | MS5B (janji "memperbaiki setelah ini") |
| `ms5_nama_samar` | Adegan 5, Pilihan 5 C | MS5B |
| `ms5_hasil_baik` / `_cukup` / `_buruk` | `MS5_HASIL` (B.6) | Adegan 6; HUD; MS5B |
| `ms5a_selesai` | Akhir Adegan 6 | MS5B (syarat) |

**Definisi "slide lengkap" (Adegan 5, Pilihan 5 B):** `ms3_nama_lengkap`, atau `ms3_nama_samar` dengan `ms4_nama_diperbaiki`, dan NOT `ms3_ea_tak_ditulis`. Selain itu slide berlubang. Slide tidak berubah menurut pilihan pemain di MS5A. Pilihan 5 B disembunyikan bila `ms5_pulih_gagal` (layar kosong); pemain itu hanya punya A dan C.

### A.2 Flag dari event lain yang dibaca

| Flag | Asal | Dipakai di |
|---|---|---|
| `ms4_selesai` | MS4 | syarat event |
| `ms4_on_track`, `ms4_telat`, `ms4_demo_siap`, `ms4_rencana_tunda` | MS4 | Adegan 2, 3, 6; B.2, B.3 |
| `ms4_tautan_diam`, `ms4_janji_ditepati` | MS4 | Adegan 1, 3 |
| `ms4_cadangan_dua`, `ms4_catatan_perubahan` | MS4 | Adegan 3 (B.4) |
| `ms4_nama_diperbaiki` | MS4 | Adegan 5 (slide lengkap) |
| `ms3_n_bantu`, `ms3_bantu_ea` / `_ym` / `_lh` | MS3 | Adegan 5, 6 |
| `ms3_nama_lengkap` / `_samar`, `ms3_ea_tak_ditulis` | MS3 | Adegan 5 (slide) |
| `ms2_bantuan_tak_disebut` | MS2 | Adegan 5 (baris pembuka) |
| `ea1_done`, `ea3_done`, `ym1_done`, `ym3_done`, `lh1_done`, `lh2_done` | arc | Adegan 1, 2, 6 |
| `LP`, `CE`, `AT`, `AP` | stat | Adegan 1–4; B.2 |
| `lp_tier1`, `gate_d4_ce_high` | config | Adegan 2, 4 |

**Flag yang ada di Daftar Flag MS4 tetapi tidak dibaca MS5A:** `ms4_klaim_*` (klaim berlebih sudah memengaruhi `ms4_on_track`), `ms4_konsultasi`, `ms4_tawaran_ditolak`, `ms4_haoran_catatan` (efeknya sudah masuk target MS4), `ms4_tautan_diakui` (efeknya sudah masuk target MS4). Tidak ada baris MS5A yang bergantung padanya.

### A.3 Aksi

| Aksi | Siapa | Efek |
|---|---|---|
| `MS5_HASIL` | akhir Adegan 5 | menghitung `prep`, `live`, cap dan penurunan Tunda (B.6); menyetel tepat satu `ms5_hasil_*` |
| `SET_PROMISE_DEADLINE:101:59` | Pilihan 3 D | membuka janji kepada 101, batas hari 59 (B.5) |
| `GROUP_ARGUE_PUBLIC` | Pilihan 4 A | kode respons yang sudah ada |
| `HUD_STATUS` | akhir Adegan 6 | kartu HUD menampilkan hasil |

### A.4 Peta node (usulan)

| Adegan | Node |
|---|---|
| 1 Daftar yang Hampir Habis | 17200–17239 |
| 2 Ruang Seminar 3 | 17240–17269 |
| 3 Dua Belas Menit | 17270–17319 |
| 4 Yang Tidak Dilatih | 17320–17359 |
| 5 Pertanyaan Terakhir | 17360–17379 |
| 6 Lorong | 17380–17399 |

Rentang 17200–17399 tidak bertabrakan dengan MS4 (17100–17199). 17400–17599 dicadangkan untuk `ST-MS5B`.

---

## Lampiran B — Logika dan Rumus

### B.1 Pembekuan stat

Saat event mulai, `AT`, `AP`, `CE` dibekukan ke `ms5_at0`, `ms5_ap0`, `ms5_ce0`. Tidak ada efek stat dari event ini yang mengubah nilai beku. Aktivitas lain di H58 tidak memengaruhi hasil karena event berjalan di Pagi.

### B.2 Komponen hasil

```
at_ok     = ms5_at0 >= ms5_at_min
ap_ok     = ms5_ap0 >= ms5_ap_min
ce_ok     = ms5_ce0 >= @gate_d4_ce_high
graf_ok   = ms4_on_track

jujur_ok  = ms5_jujur OR ms5_janji_tertulis
mianzi_ok = ms5_mianzi_terima OR ms5_mianzi_tanya
gangguan_ok = ms5_tenang OR (ms5_langsung AND ms5_pulih_cepat)

prep   = at_ok + ap_ok + ce_ok + graf_ok        (0–4)
live   = jujur_ok + mianzi_ok + gangguan_ok      (0–3)
points = prep + live                             (0–7)
```

Pilihan yang tidak menghasilkan `ok`: Pilihan 2 C (meminta maaf berulang), Pilihan 2 B tanpa `ms5_pulih_cepat`, Pilihan 3 A dan C, Pilihan 4 A.

### B.3 Tingkat hasil dan batas

```
tier_dasar:  points >= 6 → baik
             points 3–5  → cukup
             points <= 2 → buruk

cap:  bila ms5_bluff ATAU ms5_tautan_terbuka ATAU ms5_mianzi_bantah
      → tier = min(tier, cukup)

tunda: bila ms4_rencana_tunda
      → tier turun satu tingkat (baik→cukup, cukup→buruk, buruk tetap)
```

**Mengapa tiga cap, bukan angka:** Berpura-pura, membuka sumber yang tidak pernah diperiksa, dan membantah penguji di depan umum adalah tiga kegagalan yang bisa dilihat oleh siapa pun di ruangan, bahkan oleh orang yang tidak membaca slide. Cap mengatakan itu tanpa mengurangi hitungan yang lain.

**Rencana Tunda (ketergantungan keras dari MS4 Lampiran C):** MS4 menjamin bahwa Tunda tidak berbiaya Guanxi. Biayanya muncul di sini dalam dua bentuk: `graf_ok = 0` (karena Tunda menyetel `ms4_telat`) dan penurunan satu tingkat. Lihat Lampiran E, S3 untuk keberatan tentang hukuman ganda.

### B.4 Pemulihan setelah gangguan listrik

| Syarat (dibaca dari MS3–MS4) | Hasil | Waktu |
|---|---|---|
| `ms4_cadangan_dua` | `ms5_pulih_cepat` | ± 20 detik |
| `ms4_catatan_perubahan` dan NOT `ms4_cadangan_dua` | `ms5_pulih_lambat` | ± 1–1,5 menit |
| selain itu | `ms5_pulih_gagal` | tidak pulih; presentasi lanjut tanpa layar |

Pemain tidak memilih pemulihan. Gangguan itu sama bagi semua pemain; yang berbeda adalah apa yang sudah dikerjakan sebelumnya. `ms4_cadangan_dua` dan `_satu` hanya ada bila `ms3_bantu_ym`; `ms4_catatan_perubahan` hanya bila `ms3_bantu_lh`. Pemain tanpa keduanya memang tidak pernah punya jalur ke pemulihan.

Pada Pilihan 2 C (`ms5_maaf_berulang`), pemulihan baru berjalan setelah listrik kembali, tiga menit kemudian, dan waktu presentasi yang tersisa dipotong dengan jumlah yang sama. Pemulihan berhasil tetap menghasilkan `_cepat` / `_lambat`; yang berubah hanya teksnya. Pilihan 2 C tidak pernah `gangguan_ok`.

### B.5 Janji tertulis (Pilihan 3 D)

Pemakaian ulang pola janji MS2 (LAPORAN §20.1; di MS2 syaratnya AK-03 minimal satu kali sebelum batas): `SET_PROMISE_DEADLINE:101:59` membuka janji dengan batas hari 59.

```
Pada END_OF_DAY hari 59:
  bila AK-03 (Belajar Mandiri / Tugas) dijalankan minimal satu kali
       antara akhir event dan akhir H59
     → ADD_GX:101:@promise_kept_gx    (+5)
        SET_FLAG ms5_janji_ditepati = 1
  selain itu
     → ADD_GX:101:@promise_broken_gx   (−10)
        SET_FLAG ms5_janji_ingkar = 1
```

Janji ini masuk hitungan `J` (kept − broken) untuk ending (§8 bible), sama seperti janji MS2–MS4. Janji ini tidak mengubah `ms5_hasil_*`: hasil presentasi sudah dihitung saat event selesai. Kesediaan Xiang Bai menerima janji tertulis adalah bagian dari `jujur_ok`; ingkarnya dibayar di Guanxi dan di `J`, bukan di hasil presentasi.

### B.6 `MS5_HASIL` (pseudokode)

```
at_ok = ms5_at0 >= ms5_at_min
ap_ok = ms5_ap0 >= ms5_ap_min
ce_ok = ms5_ce0 >= @gate_d4_ce_high
graf_ok = FLAG:ms4_on_track

prep = at_ok + ap_ok + ce_ok + graf_ok
live = jujur_ok + mianzi_ok + gangguan_ok
points = prep + live

if points >= 6: tier = 2
elif points >= 3: tier = 1
else: tier = 0

if ms5_bluff or ms5_tautan_terbuka or ms5_mianzi_bantah:
    tier = min(tier, 1)
if ms4_rencana_tunda:
    tier = max(tier - 1, 0)

SET_FLAG ms5_hasil_{buruk|cukup|baik}[tier] = 1
```

### B.7 Kunci config baru

| Kunci | Nilai awal (naskah) | Catatan |
|---|---|---|
| `ms5_at_min` | 70 | **belum dikalibrasi** (Lampiran E, S2) |
| `ms5_ap_min` | 70 | **belum dikalibrasi** (Lampiran E, S2) |

Kunci yang sudah ada dan dipakai: `lp_tier1`, `gate_d4_ce_high` (=25), `promise_kept_gx` (+5), `promise_broken_gx` (−10).

---

## Lampiran C — Serah Terima

### C.1 Ke `ST-MS5B` (epilog dan penentuan ending, H60)

| Flag | Dipakai MS5B untuk |
|---|---|
| `ms5_hasil_baik` / `_cukup` / `_buruk` | Satu baris Xiang Bai di awal epilog; masukan ke ending (lihat E, S1) |
| `ms5_janji_tertulis`, `ms5_janji_ditepati` / `_ingkar` | Janji ke Xiang Bai; masuk `J` |
| `ms5_nama_lisan` / `_slide` / `_samar` / `_kosong`, `ms5_nama_belum` | Satu baris per NPC penolong di epilog: namanya disebut, ada di slide, atau tidak |
| `ms5_siyuan_ditemani` | Satu baris Wang Siyuan |
| `ms5_pulih_cepat` / `_lambat` / `_gagal` | Satu baris Dr. Shen atau Yang Mei: apa yang bertahan setelah listrik padam |
| `ms5_bluff`, `ms5_tautan_terbuka`, `ms5_mianzi_bantah` | Satu baris Xiang Bai, tanpa pembelaan |
| `ms5a_selesai` | Syarat awal MS5B |

### C.2 Callback dari MS1–MS4 yang dibayar di MS5A

| Dari | Disebut di MS5A |
|---|---|
| MS1 | Pertanyaan "谁帮了你？" (kali pertama) |
| MS2 | `ms2_bantuan_tak_disebut` → baris pembuka Adegan 5; pertanyaan yang sama untuk ketiga kali |
| MS3 | Halaman Bantuan (nama-nama); catatan perubahan Haoran; flashdisk Yang Mei (dua tempat); Edelweiss yang menemani duduk |
| MS4 | `ms4_demo_siap` / `ms4_on_track` menentukan tombol layar; `ms4_tautan_diam` menentukan paparan sumber ketiga; `ms4_rencana_tunda` mengurangi tingkat; Xiang Bai menyebut "Kamis malam" |
| EA1/EA3 | Edelweiss di ujung lorong (`ea3_done`) dan permen yang jatuh; pesan lebih pendek bila hanya `ea1_done` |
| YM1/YM3 | Pintu terbuka satu senti (`ym3_done`); pesan "Aku dengar" (`ms5_nama_lisan`) |
| LH1/LH2 | Kursi kedua dari lorong (`lh2_done`); "Dude" dari barisan belakang |

### C.3 Yang tidak diserahkan

MS5A tidak menyetel `ending`, tidak menghitung `G`, `R`, atau `J`, dan tidak membaca hasil UAS. Semuanya dikerjakan MS5B setelah UAS selesai.

---

## Lampiran D — Tes (BVA dan Jalur)

Nilai config yang dipakai: `ms5_at_min = 70`, `ms5_ap_min = 70`, `gate_d4_ce_high = 25` (provisional untuk dua yang pertama; lihat E, S2). `prep` dan `live` mengikuti B.2.

### D.1 Rumus hasil

| # | Kondisi awal | Pilihan | Hasil yang diharapkan |
|---|---|---|---|
| T1 | `AT=80 AP=80 CE=30`, `ms4_on_track`, `ms4_cadangan_dua` | 2 A, 3 B, 4 B | `prep=4 live=3 points=7` → `ms5_hasil_baik` |
| T2 | seperti T1 | 2 A, **3 A (bluff)**, 4 B | `points=6` → baik, di-cap → `ms5_hasil_cukup` |
| T3 | seperti T1 | 2 A, 3 B, **4 A (bantah)** | `points=6` → baik, di-cap → `ms5_hasil_cukup`; `GROUP_ARGUE_PUBLIC` ke 101 |
| T4 | seperti T1 tetapi `ms4_rencana_tunda` (`ms4_telat`, bukan `ms4_on_track`) | 2 A, 3 B, 4 B | `prep=3 live=3 points=6` → baik; Tunda → `ms5_hasil_cukup` |
| T5 | `AT=70 AP=70 CE=25`, `ms4_on_track` | 2 A, 3 B, 4 B | batas bawah: `prep=4`, `points=7` → baik |
| T6 | `AT=69 AP=70 CE=25`, `ms4_on_track` | 2 A, 3 B, 4 B | `at_ok=0`, `points=6` → baik |
| T7 | `AT=69 AP=69 CE=25`, `ms4_on_track` | 2 A, 3 B, 4 B | `points=5` → `ms5_hasil_cukup` |
| T8 | `AT=69 AP=69 CE=24`, `ms4_on_track` | 2 A, 3 B, 4 B | `ce_ok=0`; `prep=1 live=3 points=4` → cukup |
| T9 | `AT=0 AP=61 CE=10`, bukan `ms4_on_track` (PureSocial) | 2 A, 3 B, 4 B | `prep=0 live=3 points=3` → `ms5_hasil_cukup` (jalur sosial tetap bisa lolos lewat sikap) |
| T10 | seperti T9 | 2 C, 3 C, 4 B | `live=1`, `points=1` → `ms5_hasil_buruk` |
| T11 | seperti T9, `ms4_rencana_tunda` | 2 A, 3 B, 4 B | `points=3` → cukup; Tunda → `ms5_hasil_buruk` |
| T12 | `prep=4`, tanpa `ms3_bantu_ym` dan `ms3_bantu_lh` | 2 B (langsung), 3 B, 4 B | `ms5_pulih_gagal`; `gangguan_ok=0`; `points=6` → baik |
| T13 | seperti T12 | 2 A, 3 B, 4 B | `ms5_pulih_gagal`; `gangguan_ok=1` (Pilihan A tetap sah); `points=7` → baik |
| T14 | `ms4_tautan_diam` dan NOT `ms4_janji_ditepati`, `ms5_cek_tautan` tanpa `ms5_tautan_dibereskan`, `prep=4` | 2 A, 3 B, 4 B | `ms5_tautan_terbuka`; `points=7` → baik, di-cap → `ms5_hasil_cukup` |
| T15 | seperti T14 tetapi Pilihan 1 A memunculkan `ms5_tautan_dibereskan` | 2 A, 3 B, 4 B | tidak ada paparan; `ms5_hasil_baik` |
| T16 | `prep=4` | 2 A, **3 D**, 4 B | `jujur_ok=1` (lewat `ms5_janji_tertulis`); `points=7` → baik |

### D.2 Janji dan efek lain

| # | Kondisi | Hasil yang diharapkan |
|---|---|---|
| T17 | `ms5_janji_tertulis` dan AK-03 dijalankan sebelum END_OF_DAY H59 | `ms5_janji_ditepati`, `+5` GX ke 101 |
| T18 | `ms5_janji_tertulis` dan AK-03 tidak dijalankan | `ms5_janji_ingkar`, `−10` GX ke 101 |
| T19 | `ms5_janji_tertulis` dan Burnout pada H58 Siang dan Malam (tanpa slot) | `ms5_janji_ingkar` pada H59; **ujilah apakah ini wajar** (E, S6) |
| T20 | Pilihan 3 B | tidak ada janji; tidak ada efek Guanxi |
| T21 | Pilihan 4 A | `GROUP_ARGUE_PUBLIC` ke 101 tepat satu kali |

### D.3 Cabang naskah

| # | Kondisi | Hasil yang diharapkan |
|---|---|---|
| T22 | `ms3_n_bantu = 0` | Adegan 5: tidak ada Pilihan 5; `ms5_nama_kosong` |
| T23 | `ms3_nama_samar` tanpa `ms4_nama_diperbaiki`, Pilihan 5 B | `ms5_nama_slide`, `ms5_nama_belum` |
| T24 | `ms3_nama_lengkap`, Pilihan 5 B | `ms5_nama_slide` saja |
| T25 | `ms3_nama_kecuali_ea` dengan `ms3_ea_tak_ditulis`, Pilihan 5 A | `ms5_nama_lisan`; Xiang Bai menyebut "Kali ini disebut" |
| T26 | `ms5_pulih_gagal` | Pilihan 5 B tidak muncul |
| T27 | Pilihan 2 C | `ms5_maaf_berulang`; baris catatan waktu terpotong tampil; `gangguan_ok=0` |
| T28 | `ms4_demo_siap`, Pilihan 3 A | cabang "kalimat abu-abu" |
| T29 | NOT `ms4_demo_siap`, Pilihan 3 A | cabang "apa sumbernya?" |
| T30 | `LP = lp_tier1 − 1` dan `LP = lp_tier1` | baris Mandarin pengulangan Dr. Shen tampil hanya pada nilai kedua (Adegan 2, 4) |
| T31 | `CE = gate_d4_ce_high` dan `CE = gate_d4_ce_high − 1` | sapaan formal 您 hanya pada nilai pertama |
| T32 | `ea3_done` | Edelweiss di ujung lorong (Adegan 1) dan di depan Devano (Adegan 6) |
| T33 | `ym3_done` dan `ms5_nama_lisan` dengan `ms3_bantu_ym` | celah pintu; pesan "Aku dengar" |
| T34 | Burnout aktif pada pagi H58 | event tetap berjalan; baris keadaan Adegan 1 tampil |
| T35 | `ms4_selesai` tidak ada | event tidak boleh terpicu |
| T36 | H58 Pagi sudah dipakai event lain | lihat E, S7 |

### D.4 Hal yang harus diuji dengan simulasi (bukan tes unit)

1. Persentase pemain yang lolos `at_ok` dan `ap_ok` pada nilai awal 70 per arketipe (Balanced, PureAcademic, PureSocial, Mixed).
2. Distribusi `ms5_hasil_*` per arketipe setelah cap dan Tunda. Target kasar: Balanced dan PureAcademic mayoritas baik/cukup; PureSocial mayoritas cukup/buruk; sedikit baik.
3. Dampak ke ending (E1 butuh `G≥2`, `J≥3`, `R≤1`, lulus UAS) bila `ms5_hasil_*` menjadi salah satu masukan (E, S1).

---

## Lampiran E — Keputusan yang Perlu Ditentukan Dio

| # | Keputusan | Pilihan saya | Alasan |
|---|---|---|---|
| **S1** | Naskah ini **tidak menghitung ending**. Bible (§3, §8) menaruhnya di awal d58; Dio meminta epilog ditunda, jadi saya memindahkannya ke awal `ST-MS5B` (H60), setelah UAS selesai. | **Dikunci Dio (9 Des 2026):** Pindahkan ke `ST-MS5B` (`1523`, H60, node `17400–17599`) setelah UAS selesai | UAS berakhir H60, jadi menghitung ending di H58 berarti memutuskannya sebelum nilai UAS ada. Dicatat di `07_EVENT.md` (`K20`). |
| **S2** | Ambang `ms5_at_min` dan `ms5_ap_min` | **Dikunci Dio (9 Des 2026):** **`70 / 70`** (terverifikasi dari telemetri H58 aktual: `Balanced`/`PureAcademic`/`Penyendiri` `98–100`, `PureSocial` `13/62`) | Memisahkan tegas arketipe yang menjaga akademik vs `PureSocial`, selaras `T5–T9`. |
| **S3** | **Hukuman ganda untuk Tunda.** `ms4_rencana_tunda` menyetel `ms4_telat`, sehingga `graf_ok = 0`, **lalu** hasil turun satu tingkat. | **Dikunci Dio (9 Des 2026):** Pertahankan aturan penuh (`graf_ok = 0` + turun 1 tingkat) | Tanpa penurunan 1 tingkat, `Balanced + Tunda` (`prep=3 + live=3 = 6`) tetap mendapat `baik` dan melanggar kontrak keras MS4. |
| **S4** | **Dr. Shen** (沈博士), penguji tamu, adalah figuran bernama baru, bukan NPC. | **Dikunci Dio (9 Des 2026):** Setuju, tanpa ID NPC | Figuran penguji tamu di MS5A (bisa disebut 1 baris di MS5B). |
| **S5** | **Listrik padam sama bagi semua pemain.** Hanya pemulihan yang berbeda. | **Dikunci Dio (9 Des 2026):** Pertahankan | Pilihan `2A` tetap membuka `gangguan_ok = 1` untuk semua pemain. |
| **S6** | **Janji tertulis (Pilihan 3 D)** memakai ulang hook janji MS2, dengan batas hari 59 dan syarat AK-03 minimal satu kali. | **Dikunci Dio (9 Des 2026):** Setuju — diimplementasikan via `MS5_JANJI_TERTULIS` + pengaman janji NPC 101 | Interaksi sosial biasa tidak melunasi janji tertulis; lunas hanya lewat `AK-03` sebelum akhir H59 (`+5` GX), ingkar di `END_OF_DAY` H59 (`−10` GX). |
| **S7** | **Slot Pagi H58.** Naskah mengunci "Selasa" dan "Rabu malam". Bila event prioritas > 88 (mis. rumor, 90) menggeser event ke H59, teks salah hari. | **Dikunci Dio (9 Des 2026):** Cadangkan slot H58 Pagi dengan pengecualian Event `1` (`!(DAY == 58 && BLOCK:Pagi)`) di `event_engine_v1.sql` | Menjamin `1522` selalu jalan di H58 Pagi bahkan saat `Rumor = 3` & cap `1` (`T36`). |
| **S8** | **Nama-nama tidak mengubah angka.** Pilihan 5 hanya menyetel flag untuk MS5B. | **Dikunci Dio (9 Des 2026):** Pertahankan (flag-only ke MS5B) | Dibayar di baris epilog `ST-MS5B`. |
| **S9** | Tafsir `ms4_cadangan_dua` sebagai **flashdisk Yang Mei** dan `ms4_catatan_perubahan` sebagai **tabel catatan Haoran**. | **Dikunci Dio (9 Des 2026):** `ms4_cadangan_dua` = flashdisk kotak korek api Yang Mei (konsisten MS3 `16997`/MS4 `17148`); `ms4_catatan_perubahan` diselaraskan di seed sebagai *"catatan perubahan di samping graf dari Haoran"* (MS3/MS4 `17150`) | Akurat 100% meski `lh2_done = 0`. |
| **S10** | **Kehadiran NPC arc.** Edelweiss hanya di lorong; Yang Mei hanya lewat celah pintu dan pesan; Haoran di barisan belakang. Tidak ada percakapan. | **Dikunci Dio (9 Des 2026):** Pertahankan | Romansa tersirat tetap tersirat. |
| **S11** | Nama Zhixuetong dalam bahasa Mandarin ditulis **智学通** (*Zhìxuétōng*) di baris Xiang Bai dan notifikasi. | **Dikunci Dio (9 Des 2026):** Pertahankan (`智学通 Zhixuetong`) | Selaras MS1–MS4 & README nama fiksi. |
| **S12** | `ms4_klaim_*`, `ms4_konsultasi`, `ms4_tawaran_ditolak` **tidak dibaca** di MS5A (A.2). | **Dikunci Dio (9 Des 2026):** Pertahankan | Menghindari hukuman ganda tersembunyi. |

---

## Lampiran F — Detail Dunia Baru

| Detail | Yang ditetapkan |
|---|---|
| **Ruang Seminar 3** (第三研讨室) | Meja berbentuk U; layar di belakang pemaparan; neon di langit-langit yang berkedip sekali ketika kabel proyektor disambung; jam dinding yang terdengar. Penggunaan: sidang proyek akhir, setiap peserta dua puluh menit (dua belas menit paparan, delapan menit tanya-jawab). |
| **Pintu** | Kertas jadwal dengan selotip biru: 期末项目答辩 · 周二 · 第三研讨室 · 每人十二分钟，问答八分钟 · 请带电脑 · 手机静音. Pintu menutup dengan klik yang sangat pelan. |
| **Dr. Shen** (沈博士) | Pakar undangan dari luar; mantel abu-abu; buku catatan kecil; kacamata baca di tali. Berbicara bahasa Inggris dan mengulangnya dalam bahasa Mandarin bila `LP ≥ lp_tier1`. Menulis tanpa mengangkat kepala. Menyobek secarik kertas bila ia benar-benar terkesan. |
| **Gangguan listrik** | Gardu bermasalah; lampu, Wi-Fi dan proyektor jatuh bersama bunyi *klak* keras sekitar menit kesembilan. Listrik kembali sekitar empat puluh detik kemudian; proyektor butuh sekitar dua menit; Zhixuetong tak tersedia sekitar tiga menit. Pemberitahuan gardu tertempel di papan pengumuman lorong. |
| **Xiang Bai dan bunyi** | Tersentak oleh *klak*; bahu naik dan tidak turun; pena berhenti. Tidak pernah disebut. Menjadi tenang kembali bila ruangan tenang lebih dahulu. |
| **Struktur paparan** | Delapan slide: judul; tiga slide isi (kenapa graf; "kenapa" mengikuti garis; garis tanpa bukti); satu slide cara kerja; satu slide demonstrasi; slide ketujuh dan kedelapan penutup, yang terakhir adalah *Bantuan*. |
| **Mekanik demonstrasi** | Tiga tombol di kiri bawah layar: *Demo Langsung*, *Jawaban Tersimpan*, *Tangkapan Layar*. Sumber ketiga memakai halaman dua belas: laporan pendek dengan kalimat kuning (tautan benar), atau laporan tahunan empat puluh halaman tanpa kalimat itu (tautan salah). |
| **Pertanyaan Dr. Shen** | "Open source three, please."; "if a customer upgraded their plan last month, would your system still warn you?"; kritik: "explanation system, not early warning". Kasus uji tambahan: pelanggan yang diam enam minggu lalu berhenti, tanpa keluhan. |
| **Pertanyaan Xiang Bai** | 谁帮了你？ untuk ketiga kalinya (MS1, MS3, MS5A). Jawaban "朋友不是名字" diulang persis bila Pilihan 5 C (dan di MS3 B). |
| **Edelweiss** | Permen dalam kotak kecil; kaget oleh *klak* hingga permennya jatuh dua; berdiri di ujung lorong yang jauh dari jendela. |
| **Yang Mei** | Tidak ada di ruangan; celah pintu satu senti (`ym3_done`); pesan "Aku dengar. Jangan bilang siapa-siapa aku dengar." |
| **Haoran** | Barisan belakang, kursi kedua dari lorong; "Dude" yang tertangkap telinga; "That 'dude' in the back was not me. (It was me.)" |
| **Wang Siyuan** | Presenter keempat; keluar dua puluh menit setelah masuk; berlari, bukan melangkah; mengangguk satu kali. |
| **Notifikasi Zhixuetong** | 【期末评估通知】 Pemberitahuan Evaluasi Akhir, Kamis. Hari berikutnya sudah ada di kalender sebelum event. |

*Akhir ST-MS5A.*
