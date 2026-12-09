# ST-MS3 — KRISIS TENGAH (Main Story, Hari 34–36)

**Konvensi naskah** sama dengan `day4_dua_wajah_v2.md`, `st_ms1_penugasan.md`, dan `st_ms2_presentasi_proposal.md`. Narasi orang pertama, lampau, oleh Devano. Dialog `NAMA:`; Mandarin ditulis *(pinyin — terjemahan)*; bahasa Inggris Devano–Haoran tidak diterjemahkan. Gerbang memakai nama kunci config. Efek sosial memakai kode respons dan mekanisme janji yang sudah ada; angka baru hanya tiga kunci config (Lampiran B).

**Jenis event:** main story, ukuran **L** (7 adegan dalam tiga bab: A = H34, B = H35, C = H36), wajib dilalui, tanpa gate Guanxi dan tanpa aturan rumor/loneliness (`story_bible_dan_tabel_gate.md` §3, §6). Prioritas 88, sama dengan MS1 dan MS2.

**Fungsi cerita:** titik terendah cerita. Tiga hari berurutan: kehilangan (Sabtu), meminta atau tidak meminta (Minggu), menyerahkan apa adanya (Senin). Tiga hal ditanam dan dipanen sekaligus.
1. **Kèqi dari sisi peminta.** EA1 mengajarkan menerima (hitungan tiga), EA2 mengajarkan membaca "nggak usah" yang sungguhan. MS3 memaksa pemain meminta. Jalur `dibantu` bukan bonus acak: itu bunga dari hubungan yang sudah dibangun di H1–33.
2. **Klaim tanpa data hanyalah opini** (MS1). Setelah data hilang, yang diuji bukan apakah pemain bisa memulihkan semuanya, tetapi apakah dia berani menyerahkan titik abu-abu **sebagai abu-abu**.
3. **Sebut siapa yang membantu** (MS1, butir ketiga). Setiap bantuan yang diterima menjadi janji kecil: namanya ditulis di halaman Bantuan, atau tidak.

**Motif visual:** graf di slide kelima MS2: titik bersumber gelap, tanpa sumber abu-abu. Di MS3 seluruh graf menjadi abu-abu pada Sabtu malam, dan kembali gelap sedikit demi sedikit. Jangan dijelaskan sebagai metafora.

**Dasar data survei:** Q7 (78% Brain Fog, 59% homesick), Q9 (44% sulit mengikuti penjelasan cepat; di MS3 itu terjadi pada laporan berbahasa Mandarin), Q12 (53% makan bersama, 47% berbagi camilan sebagai cara membangun keakraban), Q6 (puncak burnout di bulan-bulan awal).

**Romansa:** tersirat, hanya Edelweiss dan Yang Mei, hanya lewat jeda dan pilihan kata. Haoran dan Xiang Bai tidak diberi lapisan itu.

---

## METADATA EVENT

MS3 terdiri dari **tiga baris event** karena memotong tiga hari. Satu hari hanya boleh memuat satu event cerita (README), jadi tiap bab memakai hari berbeda.

| Field | Bab A | Bab B | Bab C |
|---|---|---|---|
| ID (usulan) | `ST-MS3A`, alias `1502` | `ST-MS3B`, alias `1520` | `ST-MS3C`, alias `1521` |
| Isi | Adegan 1–3 | Adegan 4–5 | Adegan 6–7 |
| Hari / trigger | `BLOCK_START`, **Malam**, **H34 (Sabtu)** | `BLOCK_START`, Pagi, **H35 (Minggu)**, `chain` tidak dipakai | `BLOCK_START`, Siang, **H36 (Senin)** |
| Prioritas / ulang | 88 / `ONCE` | 88 / `ONCE` | 88 / `ONCE` |
| Syarat | `FLAG:ms2_selesai` | `FLAG:ms3a_selesai` | `FLAG:ms3b_selesai` |
| Node | 16900–16949 | 16950–17009 | 17010–17049 |
| `on_start_action` | `MS3_JALUR` (Lampiran B) | — | — |
| `on_complete_action` | `ADD_STAT:MH:@ms3_mh_solo` atau `@ms3_mh_dibantu` (satu, menurut jalur) | `ADVANCE_TO:Malam` (lihat bawah) | lihat Lampiran B |
| NPC | Xiang Bai (101, hanya pesan), Edelweiss (104, hanya pesan) | Edelweiss, Yang Mei, Li Haoran, sesuai jalur | Xiang Bai |
| Lokasi | Kamar asrama | Kamar asrama; ruang kerja Yang Mei; ruang lab | Ruang kerja Xiang Bai, lantai tiga |
| `blocked_by_status` | `Burnout` tidak menghapus event (lihat bawah) | sama | sama |

**Aturan Burnout:** Burnout menghapus slot aktivitas, bukan event cerita. Semua bab tetap terjadi; adegan memuat baris keadaan.

**Fallback:** tidak ada. MS3 wajib, tanpa gate Guanxi, dan tidak membaca rumor. Bab A pasti terjadi pada blok Malam H34 (syarat `ms2_selesai` dijamin oleh MS2).

**Rentang node:** MS1 16400–16499, MS2 16500–16599, EA1 16600–16699, EA2 16700–16799, EA3 16800–16899. MS3 memakai **16900–17099** (200 node dicadangkan; naskah ini memakai kira-kira 140). Rentang graf di `EventScheduleTests` perlu diperluas ke 17099.

**Bab B memakai `ADVANCE_TO:Malam`** (hook yang sudah ada): hari Minggu menjadi hari proyek. Itu biaya peluang yang disengaja: satu hari akhir pekan utuh. Konsekuensi untuk event minor: event 1478 (Peta Dituyun, H35 Siang) bentrok; usulan pindah (Lampiran E, S2).

**Kenapa Bab A di blok Malam:** Pagi dan Siang H34 tetap milik pemain (aktivitas apa pun yang dia pilih). Naskah hanya menyatakan satu hal tentang Sabtu itu: Devano tidak menyentuh laptop. Dengan begitu tidak ada pilihan pemain yang dibantah naskah, dan penemuan kerusakan terjadi saat dia akhirnya membuka laptop.

**Kenapa H34–36 persis:** H33 Pagi badai (event 1470) dan gardu belum pulih; H34 hari pertama setelah UTS (H30) dan XB1 (H31–33) yang pemain mungkin sudah lalui; H36 hari kerja pertama setelah akhir pekan. H37 Rabu adalah awal rentang pintu EA3/LH2, jadi MS3 harus selesai sebelumnya.

**Yang dibaca saat Bab A mulai (dibekukan):** `ea1_done`, `ea2_done`, `ym1_done`, `lh1_done`, `xb1_done`; `ms2_hasil_*`; `ms2_bantuan_tak_disebut`; `ms1_aturan_bantuan`; status aktif (Burnout/Homesick/Brain Fog) untuk baris keadaan.

**Aturan jalur (dihitung sekali di `on_start_action` Bab A):**

| Jumlah beat selesai dari {EA1, EA2, YM1, LH1, XB1} | Jalur | Flag |
|---|---|---|
| ≥ 2 | dibantu | `ms3_jalur_dibantu` |
| ≤ 1 | solo | `ms3_jalur_solo` |

Selain itu aksi menyetel flag ketersediaan per orang, dipakai sebagai teks cabang: `ms3_ada_ea` (EA1 atau EA2 selesai), `ms3_ada_ym` (YM1), `ms3_ada_lh` (LH1), `ms3_ada_xb` (XB1), dan `ms3_n_beat` (0–5).

---

# BAB A — SABTU (H34)

## ADEGAN 1 — FOLDER YANG KOSONG

*Kamar asrama. Sabtu malam, pukul tujuh lewat. Lampu belum kunyalakan.*

Sepanjang Sabtu aku tidak menyentuh laptop. UTS sudah selesai, dan hari itu kuberikan kepada diriku sendiri.

Jumat malam aku menyuruh skripnya berjalan semalaman, membangun ulang indeks bukti, lalu menutup layar dan tidur. Aku tidak tahu bahwa badai pagi itu meninggalkan gardu di belakang asrama dalam keadaan setengah pulih. Aku baru mendengarnya kemudian: lampu lorong berkedip tiga kali sekitar pukul sebelas.

Laptopku tua. Baterainya hanya hidup bila dicolok.

Layar menyala setelah kutekan dua kali.

**[JIKA BURNOUT atau STATUS aktif apa pun]**
> Aku duduk di kursi tanpa melepas jaket. Tubuhku sudah lebih dulu lelah sebelum aku tahu apa yang membuatku lelah.

Folder `churn_graph` masih ada. Isinya tidak.

Folder `mentah/` utuh: data publik, yang bisa diunduh siapa pun, kapan pun. Folder `bukti/`, tempat empat puluh satu laporan dan makalah yang kuberi catatan, menolak terbuka. `graf.db`, tempat setiap titik terhubung ke sumbernya, berukuran nol byte.

Aku membuka tampilan graf. Titik-titik pelanggan, peristiwa, keluhan, garis di antaranya, semuanya masih termuat dari data mentah.

Tidak satu pun yang gelap. Semuanya abu-abu.

Aku menatapnya sampai layar meredup sendiri, lalu menggerakkan tetikus supaya ia menyala lagi.

Cadangan terakhirku ada di Zhixuetong. Draf pertama, diunggah 30 September, sehari sebelum libur. Tujuh belas hari yang lalu. Bagian pertama dan kedua ada di sana. Bagian ketiga, dua minggu terakhir, tautan setiap peringatan ke sumbernya, tidak.

Setiap Jumat aku berniat menyalinnya ke sana. Jumat kemarin aku berniat melakukannya setelah hujan reda.

> `flag: ms3_data_hilang`

---

## ADEGAN 2 — PESAN PUKUL TUJUH LEWAT

*Kamar asrama. 19.48.*

Ponselku bergetar saat aku masih menatap `graf.db`. Notifikasi Tongxin, dari satu nama yang sudah kuhafal letaknya di daftar.

XIANG BAI (Tongxin): "学院把进度检查提前了。第二稿和数据，周一十二点半交到我办公室。" *(Xuéyuàn bǎ jìndù jiǎnchá tíqián le. Dì-èr gǎo hé shùjù, zhōuyī shí'èr diǎn bàn jiāo dào wǒ bàngōngshì. — "Fakultas memajukan pemeriksaan kemajuan. Draf kedua dan data, kumpulkan ke kantor saya Senin pukul dua belas tiga puluh.")*

Senin pukul dua belas tiga puluh. Empat puluh jam lebih sedikit dari sekarang, dikurangi tidur, dikurangi kelas pagi hari Senin.

**[JIKA FLAG:ms2_hasil_baik]**
> Satu kalimat lagi di bawahnya.
> XIANG BAI (Tongxin): "你的进度没有问题，所以我不担心提前。" *(Nǐ de jìndù méiyǒu wèntí, suǒyǐ wǒ bù dānxīn tíqián. — "Kemajuanmu tidak bermasalah, jadi aku tidak khawatir soal pemajuan ini.")*
> Kalimat itu pasti ditulis dengan niat baik. Aku membacanya sekali dan tidak membacanya lagi.

**[JIKA FLAG:ms2_hasil_cukup]**
> Satu kalimat lagi di bawahnya.
> XIANG BAI (Tongxin): "上次说的第二部分，一并改好。" *(Shàng cì shuō de dì-èr bùfen, yìbìng gǎi hǎo. — "Bagian kedua yang kusebut waktu itu, sekalian diperbaiki.")*

**[JIKA FLAG:ms2_hasil_buruk]**
> Satu kalimat lagi di bawahnya.
> XIANG BAI (Tongxin): "重做的部分，我要看修改记录。" *(Chóngzuò de bùfen, wǒ yào kàn xiūgǎi jìlù. — "Bagian yang dikerjakan ulang, saya ingin melihat catatan perubahannya.")*
> Catatan perubahan. Itu juga ada di `graf.db`.

**[JIKA FLAG:ms2_bantuan_tak_disebut]**
> Dan satu baris lagi, terpisah, seperti catatan kaki.
> XIANG BAI (Tongxin): "第二稿请写明谁帮了你。我已经知道答案，但这不是不写的理由。" *(Dì-èr gǎo qǐng xiěmíng shéi bāng le nǐ. Wǒ yǐjīng zhīdào dá'àn, dàn zhè bú shì bù xiě de lǐyóu. — "Pada draf kedua tuliskan siapa yang membantumu. Aku sudah tahu jawabannya, tapi itu bukan alasan untuk tidak menuliskannya.")*
> Dia sudah tahu. Aku juga tahu bahwa dia tahu. Itu tidak mengubah apa pun, dan itulah maksudnya.

Pesan itu menunggu dibalas. Sekarang belum pukul sepuluh malam. Itu satu-satunya hal yang tidak perlu kukhawatirkan hari ini.

### ▸ PILIHAN 1 — Membalas Xiang Bai

**A. "收到，老师。" saja.**
> Aku mengetik tiga karakter itu, menambahkan 老师, menekan kirim. Aku tidak menulis soal `graf.db`.
> Dia tidak membalas. Itu caranya menyatakan bahwa pesan sudah dibaca dan tidak ada yang perlu ditambahkan.
> `flag: ms3_lapor_diam`

**B. Melaporkan kerusakan apa adanya, dalam bahasa Inggris.**
> Bahasa Inggris boleh, dia pernah bilang. Aku menulis perlahan.
> AKU (Tongxin): "Good evening, Laoshi. This evening I found that a power fault corrupted my project database. I will try to recover it. On Monday I will state exactly what is missing."
> Dua menit kemudian:
> XIANG BAI (Tongxin): "知道了。周一带来你能带来的。" *(Zhīdào le. Zhōuyī dàilái nǐ néng dàilái de. — "Aku tahu. Senin bawa apa yang bisa kamu bawa.")*
> Tidak ada perpanjangan. Aku tidak memintanya, dan aku mengerti kenapa dia tidak menawarkannya.
>
> **[JIKA FLAG:xb1_done]**
> > Lalu pesan kedua, lebih pendek.
> > XIANG BAI (Tongxin): "哪里没有来源，标出来。" *(Nǎlǐ méiyǒu láiyuán, biāo chūlái. — "Di mana tidak ada sumber, tandai.")*
> > Dia mengirimnya seolah itu hal yang sudah kutahu. Aku menyalin tiga kata terakhir ke catatan ponselku tanpa diminta.
>
> `flag: ms3_lapor_jujur`

**C. Belum membalas. Menunggu sampai ada sesuatu yang bisa kukatakan.**
> Aku meletakkan ponsel menghadap ke bawah. Aku akan membalas begitu data ini kembali.
> Pukul 21.30, ponsel bergetar.
> XIANG BAI (Tongxin): "收到请回复。" *(Shōudào qǐng huífù. — "Setelah menerima, mohon dibalas.")*
> Aku mengetik 收到 dengan jari yang dingin dan mengirimnya tanpa salam. Baru setelah terkirim aku sadar apa yang kulewatkan.
> `flag: ms3_tak_balas`

### ⤷ GABUNG

Aku menghitung sekali lagi. Empat puluh jam.

---

## ADEGAN 3 — MALAM YANG HABIS

*Kamar asrama. Sabtu, pukul delapan sampai lewat tengah malam.*

Aku mencoba tiga cara.

Alat pemulihan berkas menemukan nol berkas. Pemeriksa basis data menjawab dengan satu kalimat yang kubaca tiga kali: bahwa berkas itu bukan basis data. Forum yang memuat kasus serupa ada di Souyun, dan hasilnya kubaca lewat penerjemah yang tidak mengerti kata-kata yang paling kubutuhkan.

Cara keempat adalah yang tidak bisa dihindari: mulai dari cadangan, dan membuat ulang semua tautan dengan tangan.

Satu tautan membutuhkan empat menit. Buka laporan, temukan kalimat yang kupakai, salin, tautkan. Laporan-laporan itu berbahasa Mandarin; kalimat yang kucari tidak pernah di tempat yang kuingat. Aku butuh tiga ratus enam puluh tautan. Aku menghitungnya dua kali, supaya yakin itu bukan salah hitung.

Aku membagi: dua puluh empat jam, kalau tidak ada yang salah. Aku punya empat puluh, dan harus mengurangi tidur, makan, dan kelas pagi hari Senin.

Angkanya tidak pernah keluar sebagai angka yang kuinginkan.

**[JIKA STATUS:Homesick]**
> Menjelang pukul sepuluh aku berhenti sebentar dan memikirkan rumah. Tidak ada gunanya, dan aku melakukannya juga.

**[JIKA STATUS:Brain Fog]**
> Pukul sepuluh, aku membaca satu kalimat yang sama sebanyak empat kali dan tidak mengingat satu kata pun. Aku menutup laporan itu dan membukanya lagi seolah itu akan membuatnya lebih mudah.

Aku melewatkan makan malam. Menjelang pukul sebelas, tanganku masih mengetik tapi kepalaku sudah pergi duluan.

Pukul 23.40, aku membuka tampilan graf lagi. Tiga jam bekerja menjadi tiga puluh satu titik gelap di tengah ratusan titik abu-abu. Aku menatapnya.

Ia tidak berbohong. Ia hanya tidak punya apa pun untuk ditunjukkan. Aku mengenali keadaannya.

**[JIKA FLAG:ms3_jalur_dibantu]**
> Ponselku tergeletak di samping bantal. Ada nama-nama di daftar kontak yang bisa kupanggil. Aku tahu itu. Beberapa dari mereka pernah memberiku sesuatu tanpa kuminta, atau menerima sesuatu dariku dengan cara yang tidak bisa dihitung.
> Aku tidak memakainya. Belum.

**[JIKA FLAG:ms3_jalur_solo]**
> Aku mencoba memikirkan siapa yang bisa kuhubungi. Aku membuka daftar kontak dan menggulirnya sampai ke bawah, dua kali.
> Nama-nama itu ada. Hubunganku dengan mereka belum cukup untuk jam seperti ini, dan aku tidak tahu cara mengubah itu dalam satu malam.

**[JIKA FLAG:ms3_jalur_dibantu && FLAG:ms3_ada_ea]**
> Satu pesan masuk pukul 23.52.
> EDELWEISS (Tongxin): "Dev, lampu kamarmu masih nyala. Udah makan? Mau kubawain sesuatu?"
> Dia pasti melihatnya dari halaman asrama. Aku bisa membayangkan posisinya: berdiri di pinggir, ponsel di satu tangan, kepala sedikit mendongak ke arah jendelaku.

### ▸ PILIHAN 2 — Tawaran Pertama *(hanya `ms3_jalur_dibantu` dan `ms3_ada_ea`)*

**A. "Nggak usah, aku baik-baik aja."**
> Aku mengetiknya tanpa berpikir. Itu jawaban yang selalu kuberikan. Aku mengirimnya sebelum sempat membaca ulang.
> Tiga titik muncul, hilang, muncul lagi. Lalu: "Oke." Hanya itu.
> Aku mengenal hitungan itu. Aku tidak menghitungnya malam ini.
> `flag: ms3_ea_tolak1`

**B. "Boleh. Besok pagi."**
> Aku mengetik dua kata, menghapus tanda tanya yang kutambahkan karena masih ragu, lalu mengirim: "Boleh. Besok pagi."
> Balasannya datang hampir seketika: "Oke. Kamu lompat dua." Lalu satu emoji tangan terangkat. Tidak lebih.
> `flag: ms3_ea_langsung`

**C. Membaca pesan itu, dan tidak membalas.**
> Aku membacanya. Aku meletakkan ponsel. Pesannya menunggu di layar kunci sampai layar itu sendiri mati.
> `flag: ms3_ea_diam`

### ⤷ GABUNG — AKHIR BAB A

Aku tidur setelah pukul dua. Aku tidak ingat kapan tepatnya.

`flag: ms3a_selesai`
`efek: ADD_STAT:MH:@ms3_mh_solo (jalur solo) / @ms3_mh_dibantu (jalur dibantu)`
`efek: HUD tugas "Proyek Bimbingan": tenggat Senin 12.30 (diubah dari semula)`

*(Event selesai. Hari H34 berakhir; Bab A mengambil seluruh blok Malam.)*

---
# BAB B — MINGGU (H35)

*Trigger: Pagi H35. Bab ini mengambil hari Minggu sampai sore (`ADVANCE_TO:Malam`); blok Malam kembali milik pemain.*

## ADEGAN 4 — DAFTAR KONTAK

*Kamar asrama. Minggu pagi, 06.40.*

Aku tidur kurang dari empat jam. Cahaya di jendela putih, bukan abu-abu; hari ini cerah. Itu tidak membantu.

**[JIKA BURNOUT atau STATUS aktif apa pun]**
> Kepalaku terasa seperti sesuatu yang kupinjam dan harus kukembalikan hari ini. Aku duduk di tepi kasur dan menunggu tubuhku setuju untuk berdiri.

Layar laptop masih menyala di meja, dengan graf yang kutinggalkan semalam. Tiga puluh satu titik gelap. Aku melihatnya sekali, lalu mengalihkan pandangan.

### Jalur dibantu

**[JIKA FLAG:ms3_jalur_dibantu && FLAG:ms3_ada_ea]**

> **[JIKA FLAG:ms3_ea_langsung]**
> > Pukul 07.31, ponselku bergetar.
> > EDELWEISS (Tongxin): "Aku di bawah. Bubur."
> > *(→ langsung ke ADEGAN 5, bagian Edelweiss)*
>
> **[JIKA FLAG:ms3_ea_tolak1 atau FLAG:ms3_ea_diam]**
> > Pukul 07.05, ponselku bergetar.
> > **[JIKA FLAG:ms3_ea_tolak1]** EDELWEISS (Tongxin): "Dev. Itu satu."
> > **[JIKA FLAG:ms3_ea_diam]** EDELWEISS (Tongxin): "Dev. Aku anggap diam itu satu."
> > EDELWEISS (Tongxin): "Aku nanya lagi ya. Aku boleh naik?"
> >
> > ### ▸ PILIHAN 3 — Tawaran Kedua
> >
> > **A. "Boleh."**
> > > Satu kata. Aku mengirimnya sebelum bagian diriku yang terbiasa menolak sempat bangun.
> > > EDELWEISS: "Dua. Cepet juga kamu." Lalu: "Lima menit."
> > > `flag: ms3_ea_dua`
> >
> > **B. "Nggak usah, serius."**
> > > Aku mengetiknya dan tahu persis apa yang sedang kulakukan. Itu hitungan yang kuhafal dari ruang santai, dari tiga jari yang diangkat seperti guru TK.
> > > EDELWEISS (Tongxin): "Dua."
> > > Pukul 07.22:
> > > EDELWEISS (Tongxin): "Tiga. Aku naik, Dev."
> > > Tidak ada tanda tanya di akhir kalimatnya. Itu aturannya: yang ketiga bukan lagi pertanyaan.
> > > `flag: ms3_ea_tiga`

Setelah itu aku membuka daftar kontak, bukan karena aku berniat, tapi karena itu hal berikutnya yang kulakukan dengan tangan yang tidak tahu harus diapakan.

Nama-nama itu ada di sana. Beberapa dari mereka pernah memberiku sesuatu tanpa kuminta. Hari ini, untuk pertama kalinya sejak aku datang, yang kubutuhkan bukan sesuatu yang bisa kuambil dari kantin atau kuurus lewat Tongxin Pay. Yang kubutuhkan harus diminta.

### ▸ PILIHAN 4 — Meminta *(hanya `ms3_jalur_dibantu`)*

*Aturan pilihan:* paling banyak **dua** penolong hari ini, termasuk Edelweiss bila dia datang (`ms3_ada_ea`). Bila Edelweiss datang, pemain memilih **satu** dari A/B atau C. Bila tidak, pemain memilih A/B dan boleh memilih satu lagi (prompt kedua: "Dan satu lagi?"). Pilihan A/B hanya muncul bila flag `ms3_ada_ym` / `ms3_ada_lh` ada.

**A. Yang Mei** *(hanya `ms3_ada_ym`)*
> Aku mengetik pesan itu tiga kali. Pesan yang akhirnya kukirim:
> AKU (Tongxin): "Mei, proyek bimbinganku bermasalah dan aku butuh tempat yang tenang. Boleh pinjam ruangmu hari ini? Aku akan bertanya dulu sebelum menyentuh apa pun."
> Balasannya datang dalam semenit.
> YANG MEI (Tongxin): "Boleh. Jam dua. Jangan bawa makanan berminyak."
> Dia menjawab permintaan dengan aturan. Dari Yang Mei, itu berarti ya.
> `flag: ms3_minta_ym`

**B. Li Haoran** *(hanya `ms3_ada_lh`)*
> AKU (Tongxin): "Hey Haoran, I lost my project database in the power cut. Do you know how to recover files, or know someone who does? No pressure."
> HAORAN (Tongxin): "Dude."
> HAORAN (Tongxin): "Lab. Now. Bring your laptop AND your charger. The dorm one is probably what killed it."
> Aku belum bilang bahwa laptopku hanya hidup bila dicolok. Dia sudah menebak.
> `flag: ms3_minta_lh`

**C. Tidak meminta siapa pun** *(atau tidak meminta yang lain lagi)*
> Aku menutup daftar itu. Bukan karena aku tidak membutuhkan. Karena aku tidak tahu bagaimana meminta tanpa terdengar seperti meminta.
> `flag: ms3_menolak_semua` *(hanya bila C dipilih sebagai pilihan **pertama**; tanpa Edelweiss)*

### Jalur solo

**[JIKA FLAG:ms3_jalur_solo && FLAG:ms3_ada_ea]**
> Pukul 07.10, ada bunyi pelan di gagang pintu. Bukan ketukan.
> Ketika kubuka, sebuah kantong plastik tergantung di sana. Di dalamnya, bubur dalam wadah yang masih hangat, dan selembar kertas dilipat dua.
> *"Nggak usah dibales. —E."*
> Dia tahu aku sedang tidak ingin ada yang melihatku. Aku makan semuanya, berdiri, dengan pintu setengah terbuka.

**[JIKA FLAG:ms3_jalur_solo && NOT FLAG:ms3_ada_ea && FLAG:ms3_n_beat == 1]**
> Ada satu nama di daftar kontak yang bisa kuminta. Aku mengetik pesan, menghapusnya, mengetik lagi, menghapusnya. Tidak ada satu pun kalimat yang tidak terdengar seperti meminta, dan aku belum tahu bagaimana caranya meminta.
> `flag: ms3_hampir_meminta`

**[JIKA FLAG:ms3_jalur_solo && FLAG:ms3_n_beat == 0]**
> Aku membuka daftar kontak. Aku menggulirnya sekali. Aku menutupnya.

---

## ADEGAN 5 — YANG DATANG *(jalur dibantu)*

*Satu sampai dua bagian, sesuai pilihan. Urutan tetap: Edelweiss (bila datang, pagi), Li Haoran (siang), Yang Mei (pukul dua dan seterusnya). Hari ditutup oleh `ADVANCE_TO:Malam`. Efek per bagian ada di baris `efek` masing-masing.*

### Bagian Edelweiss — *Bubur dan Dua Jam*

*Ruang santai asrama, lantai tiga. Minggu, pukul delapan.*

Aku membawa laptop dan pengisi dayanya turun ke ruang santai. Dia berdiri di ambang pintu dengan kantong plastik di satu tangan, dan stabilo kuning di tangan lain. Stabilo itu tidak ada hubungannya dengan bubur. Dia hanya selalu membawanya.

**[JIKA FLAG:ms3_ea_langsung]**
> EDELWEISS: "Aku nggak nyangka kamu beneran bilang boleh."
> AKU: "Aku nggak punya tenaga buat tiga."
> EDELWEISS: "Aku tau." Dia tersenyum tipis, seperti orang yang menyetujui sesuatu yang bukan miliknya untuk disetujui. "Biasanya orang butuh tiga."

**[JIKA FLAG:ms3_ea_dua]**
> EDELWEISS: "Dua. Itu cepet buat kamu."
> AKU: "Kemarin aku tolak yang pertama."
> EDELWEISS: "Aku inget."

**[JIKA FLAG:ms3_ea_tiga]**
> Dia mengangkat tiga jari tanpa bicara, lalu menurunkannya.
> EDELWEISS: "Tiga." Dia melangkah masuk. "Itu yang aku tunggu."

Dia tidak bertanya apa yang terjadi. Dia melihat laptopku di meja panjang, lalu graf di layar, lalu aku. Itu cukup.

**[JIKA FLAG:ea2_duduk]**
> EDELWEISS: "Waktu itu kamu duduk di bawah aku. Nggak nawarin apa-apa." Dia meletakkan bubur di meja. "Sekarang giliranku duduk."

**[JIKA FLAG:ea2_pergi]**
> EDELWEISS: "Waktu itu kamu naik lagi." Dia tidak mengatakannya dengan nada menuduh. "Aku nggak nyalahin."

**[JIKA FLAG:ea2_desak atau FLAG:ea2_berhenti]**
> Dia melihatku sebentar lebih lama dari yang perlu, lalu menggeser kursi.

Cara dia bekerja sederhana. Dia membaca laporan berbahasa Mandarin langsung dari layar, jari kiri di bawah baris, stabilo di tangan kanan diklik-klik tanpa menyentuh apa pun, dan setiap kali dia menemukan kalimat yang kubutuhkan dia berkata: "Yang ini?" Aku menautkannya. Empat menit menjadi dua.

**[JIKA FLAG:ea1_konkret]**
> EDELWEISS: "Kamu selalu nawarin yang spesifik. Itu enak, tau. Kebalikannya capek." Dia tidak menoleh dari layar. "Sekarang aku yang bawain."

Pukul sebelas, aku berhenti menautkan dan hanya melihat jarinya bergerak di bawah garis. Titik-titik di tampilan graf mulai berubah gelap satu per satu, seperti lampu rumah yang dinyalakan dari jauh.

AKU: "Aku utang."

EDELWEISS: "Utang kecil." Dia masih melihat layar. "Itu bagus. Artinya masih hidup."

Dia tidak tinggal sampai selesai. Pukul dua belas dia berdiri, melihat jam, dan berkata bahwa ada tiga orang di grup yang menunggu dia membalas. Aku tidak menahannya. Dia meletakkan stabilo di samping laptopku.

EDELWEISS: "Pinjem. Balikin nanti."

Lalu, di ambang pintu, hampir seperti pikiran terlambat:

EDELWEISS: "Soal siapa yang bantu itu. Aku nggak usah ditulis."

Aku tidak menjawab. Aku tahu hitungan itu. Itu baru yang pertama.

`flag: ms3_bantu_ea`
`flag: ms3_janji_ea`
`efek: ADD_STAT:MH:@ms3_mh_bantu`

### Bagian Yang Mei — *Ruang di Lantai Empat*

*Studio seni, gedung belakang kampus Lanwan. Minggu, pukul dua.*

Ruangan itu lebih besar dari yang kubayangkan, dengan jendela yang menghadap ke arah teluk dan lantai linoleum yang masih menyimpan noda cat dari angkatan-angkatan sebelumnya. Baunya terpentin dan kertas.

Yang Mei berdiri di dekat pintu, bukan di dalam. Dia menyebutkan aturannya satu per satu, seperti orang yang sudah menyusunnya jauh sebelum aku datang.

YANG MEI: "Satu. Yang ditutup kain, jangan disentuh. Dua. Kalau mau memotret, tanya dulu. Tiga." Dia berhenti. "Kalau aku pakai headphone, aku bukan sengaja tidak mendengar. Aku memang tidak mendengar."

AKU: "Aku mau tanya dulu kalau perlu apa pun."

Dia mengangguk sekali, dan sesuatu di bahunya turun beberapa milimeter.

Mejanya di dekat jendela. Ada colokan di dinding, di jalur listrik yang berbeda dari asrama. Dia menunjukkannya tanpa bicara.

Aku menjelaskan secara singkat apa yang terjadi. Dia mendengarkan sampai selesai, lalu:

YANG MEI: "Semuanya hilang?!" Suaranya naik setengah oktaf, dan dia menutup mulutnya dengan telapak tangan seolah itu bukan suaranya. "Maaf. Maaf, aku, bukan kamu yang salah, aku..."

Dia menghela napas dan mengulang kalimatnya dengan nada yang lebih rendah.

YANG MEI: "Bukan semuanya. Kamu masih punya data mentah."

Itu benar. Aku belum pernah melihatnya seperti itu. Tangannya bergerak seperti panik, tapi suaranya mencari pegangan, dan menemukannya pada fakta.

Dia kembali ke kanvasnya. Aku bekerja di mejaku. Kuasnya membuat bunyi pelan yang teratur, seperti seseorang yang bernapas dengan sengaja, dan setelah satu jam aku sadar aku sudah berhenti mendengarnya.

Pukul empat, dia meletakkan gelas di sebelah laptopku tanpa bicara. Teh krisan, masih mengepul. Aku mengucapkan terima kasih dengan suara yang terlalu rendah, dan dia hanya berkata:

YANG MEI: "Kalau mau bicara, bilang. Kalau nggak, aku nggak akan nanya."

Itu hadiah yang tidak kuduga: izin untuk diam.

Menjelang pukul lima dia berdiri di belakangku, bukan untuk melihat layar, tapi untuk melihat sesuatu di luar jendela.

YANG MEI: "Kamu punya salinan di tempat lain sekarang?"

AKU: "Belum."

YANG MEI: "Kalau cuma satu tempat, itu bukan cadangan." Dia mengeluarkan sebuah flashdisk dari lacinya, sebesar kotak korek api. "Pakai punyaku. Dua tempat."

Aku menyalin berkasnya. Dua menit. Dia menunggu sampai bilah kemajuannya penuh sebelum kembali ke kanvasnya.

**[JIKA FLAG:ym1_done]**
> Di ambang jendela dia berhenti, kuasnya di udara.
> YANG MEI: "Kamu bisa ke sini lagi." Jeda. "Kalau minta dulu."
> Aku mengerti bahwa kalimat kedua bukan syarat. Itu cara dia mengatakan bahwa pintu itu ada.

Sebelum aku pergi dia menambahkan satu hal, tanpa menoleh dari kanvas.

YANG MEI: "Kalau kamu menulis siapa yang membantu... tulis namaku. Jangan tulis ruangannya."

Itu batas yang jelas, dan batas itu justru membuat permintaannya terdengar seperti kepercayaan.

`flag: ms3_bantu_ym`
`flag: ms3_janji_ym`
`efek: ADD_STAT:MH:@ms3_mh_bantu`

### Bagian Li Haoran — *Lab, Hari Minggu*

*Ruang lab, lantai dua gedung IT. Minggu, siang.*

Ruang lab kosong, kecuali dengung server yang tidak pernah berhenti dan Haoran, duduk di depan dua layar dengan kaus kaki yang berbeda warna.

HAORAN: "Okay. Show me."

Aku menunjukkan `graf.db` berukuran nol byte. Dia menatapnya cukup lama, lalu menggulir ke kanan di jendela folder.

HAORAN: "See this? The little one next to it."

Ada berkas kecil di sebelah `graf.db`, yang tidak pernah kuperhatikan. Dia menyebutnya "the leftovers": catatan yang belum sempat digabung ke berkas utama ketika listrik padam.

HAORAN: "It's not dead. It's just... unfinished."

**[JIKA FLAG:ms2_haoran_dicantumkan]**
> HAORAN: "You put my name on that slide, last time. Most people forget." Dia tidak menoleh. "I noticed."

**[JIKA FLAG:ms2_haoran_tak_disebut]**
> Dia tidak menyebut soal slide itu. Dia hanya sedikit lebih lama menunggu sebelum menjawab, seolah menunggu apakah aku akan mengingatnya sendiri.

**[JIKA FLAG:e1401_bantah_grup]**
> HAORAN: "After the group chat thing, I figured you'd never ask me for anything." Dia tertawa pendek. "I'm glad I was wrong."

**[JIKA FLAG:e1401_iyakan_privat atau FLAG:e1401_diam_perbaiki atau FLAG:e1401_lewat_haoran]**
> HAORAN: "You handled that group chat thing right. I remember." Dia mengangkat bahu. "So. Of course."

Dia bekerja dengan cepat dan tidak tenang: mengetik, menghapus, mencari kopi kalengnya, menemukannya di tempat yang sama dengan semalam, lupa di mana ia meletakkannya semenit kemudian. Di layar kedua ada jendela terminal yang bukan milikku, dengan tulisan yang bergerak cepat. Dia menutupnya setiap kali aku melirik.

Dua jam kemudian, dia memutar layar ke arahku.

HAORAN: "Seventy percent. The links, not the structure. The structure's fine."

Tujuh puluh persen dari tautan itu kembali. Dia menunjukkan skrip kecil yang mencocokkan judul sumber dengan baris di indeks: tidak sempurna, tapi cukup untuk dua pertiga sisanya, kata dia, dan sisanya harus dikerjakan dengan tangan.

AKU: "Aku bisa mengerjakan sisanya."

HAORAN: "Sure, sure. Of course you can."

Dia menjawab terlalu cepat, dan aku mendengar apa yang tidak dia katakan. Aku tidak tahu apa yang dia tunda untuk duduk di sini.

AKU: "Haoran. Terima kasih."

HAORAN: "No, no, it's nothing, really." Lalu dia berhenti, karena aku tidak berhenti menatapnya, dan menambahkan lebih pelan. "...Put my name on it. Okay? Like, in the thing."

AKU: "Pasti."

Dia mengangguk. Dia mencari kopinya lagi.

`flag: ms3_bantu_lh`
`flag: ms3_janji_lh`
`efek: ADD_STAT:MH:@ms3_mh_bantu`

### ⤷ GABUNG — PENUTUP ADEGAN 5 (dibantu)

*Kamar asrama. Minggu, menjelang pukul enam.*

Aku duduk di tepi kasur dengan laptop di pangkuan. Tampilan graf terbuka.

**[JIKA FLAG:ms3_bantu_lh]**
> Hampir semuanya gelap. Yang abu-abu bisa kuhitung satu per satu, dan aku tahu persis di mana mereka berada. Itu perbedaannya.

**[JIKA ms3_n_bantu = 2 dan NOT FLAG:ms3_bantu_lh]**
> Sebagian besar gelap. Yang abu-abu masih banyak, tapi aku tahu persis di mana mereka berada, dan sekarang tidak ada yang kukerjakan sendirian.

**[JIKA ms3_n_bantu = 1 dan NOT FLAG:ms3_bantu_lh]**
> Lebih dari separuhnya gelap. Sisanya abu-abu, dan aku tidak tahu apakah aku akan sampai ke semuanya sebelum Senin. Tapi hari ini ada yang duduk di sampingku.

**[JIKA ms3_n_bantu = 0 (menolak semua)]**
> Aku sendirian di kamar dengan tiga puluh satu titik gelap dan sisanya abu-abu. Aku menatapnya sampai layar meredup.

*(→ ⤷ GABUNG — AKHIR BAB B)*

---

## ADEGAN 5s — SENDIRI *(jalur solo)*

*Kamar asrama. Minggu, sepanjang hari.*

Aku bekerja.

Empat menit per tautan. Aku sudah tidak menghitungnya lagi; aku hanya melakukannya. Buka laporan, temukan kalimat, salin, tautkan. Pukul sepuluh, pukul dua belas, pukul dua. Kamar menjadi terlalu terang di siang hari dan terlalu gelap di sore hari, dan aku tidak ingat kapan aku menyalakan lampu.

**[JIKA STATUS:Brain Fog]**
> Pukul satu aku membaca dua laporan yang sama, berturut-turut, tanpa menyadarinya sampai tautan keduanya gagal.

**[JIKA STATUS:Homesick]**
> Pukul tiga ponselku menampilkan satu notifikasi dari grup keluarga. Aku tidak membukanya. Itu satu-satunya keputusan hari itu yang kubuat dengan jelas.

Menjelang pukul enam, aku berdiri dan kakiku tidak mau mengikuti. Aku belum makan sejak pagi.

Aku membuka tampilan graf. Sekitar separuh titik sudah gelap. Separuh lagi abu-abu.

Aku akan berdiri di depan Xiang Bai Senin siang dengan sesuatu yang separuh. Aku menerimanya dengan jelas, tanpa dramatis. Itu bukan penyerahan diri. Itu perhitungan.

*(→ ⤷ GABUNG — AKHIR BAB B)*

> `efek: tidak ada pemulihan MH (jalur solo)`

---

## ⤷ GABUNG — AKHIR BAB B

Aku membuat daftar kecil di catatan ponsel: titik mana yang masih abu-abu, dan kenapa. Itu satu-satunya hal hari itu yang terasa seperti kemajuan.

`flag: ms3b_selesai`
`efek: ADVANCE_TO:Malam`

*(Event selesai. Pemain lanjut ke blok Malam H35 seperti biasa.)*

---
# BAB C — SENIN (H36)

*Trigger: `BLOCK_START` Siang H36, setelah kuliah pagi AK-01 berjalan seperti biasa. Syarat: `FLAG:ms3b_selesai`.*

## ADEGAN 6 — PUKUL DUA BELAS TIGA PULUH

*Lorong dosen, lantai tiga. Senin, 12.25.*

Kuliah pagi lewat seperti pesan yang tidak kubaca. Aku ingat papan tulisnya, bukan kalimat-kalimat di atasnya.

Pintu ujung lorong dosen terbuka, seperti selalu pada jam kerja. Cangkir porselen putih di sudut meja, uapnya tipis. Xiang Bai sudah di sana. Tentu saja dia sudah di sana.

**[JIKA FLAG:ms1_aturan_bantuan]**
> Halaman Bantuan sudah kusiapkan Minggu malam, di bagian paling akhir draf. Aku belum tahu apa isinya waktu menyiapkannya, tapi aku tahu bahwa halaman itu harus ada.

**[JIKA CE ≥ @gate_d4_ce_high]**
> Aku berhenti di ambang pintu dan menunggu sampai dia mengangkat kepala. Aku menyapanya dengan 您, sebelum kata apa pun yang lain.

**[SELAIN ITU]**
> Aku sudah melangkah masuk sebelum sadar bahwa aku belum menyapanya. Aku mundur setengah langkah dan memperbaikinya, dengan 您, terlambat dua detik.

XIANG BAI: "坐。" *(Zuò. — "Duduk.")*

**[JIKA FLAG:ms3_lapor_jujur]**
> Dia tidak bertanya kenapa. Dia sudah tahu kenapa. Dia membuka halaman Zhixuetong yang kuunggah pukul 11.50, dan menggulirnya sampai ke tampilan graf.

**[JIKA FLAG:ms3_lapor_diam]**
> XIANG BAI: "周六你没说数据坏了。" *(Zhōuliù nǐ méi shuō shùjù huài le. — "Sabtu kamu tidak bilang bahwa datanya rusak.")*
> Dia mengatakannya tanpa menaikkan nada. Aku tidak punya jawaban yang cukup pendek untuk dikatakan.
> Dia membuka halaman Zhixuetong dan menggulirnya ke tampilan graf.

**[JIKA FLAG:ms3_tak_balas]**
> XIANG BAI: "周六的消息，你晚上九点半才回。" *(Zhōuliù de xiāoxi, nǐ wǎnshang jiǔ diǎn bàn cái huí. — "Pesan hari Sabtu, kamu baru membalas pukul sembilan lewat tiga puluh.")*
> Dia tidak menambahkan apa-apa. Itu cukup.
> Dia membuka halaman Zhixuetong dan menggulirnya ke tampilan graf.

Layar laptopnya menghadap setengah ke arahku. Aku melihat titik-titik itu dari sisi yang salah, tapi cukup untuk tahu apa yang dia lihat.

**[JIKA FLAG:ms3_bantu_lh]**
> Hampir semuanya gelap. Di sebelah kanan bawah ada sekelompok kecil abu-abu, seperti sisa kabut.

**[JIKA ms3_n_bantu = 2 dan NOT FLAG:ms3_bantu_lh]**
> Sebagian besar gelap. Abu-abu tersebar di beberapa tempat, bukan menumpuk.

**[JIKA ms3_n_bantu = 1 dan NOT FLAG:ms3_bantu_lh]**
> Lebih dari separuhnya gelap. Abu-abu menumpuk di bagian ketiga, di tempat yang paling kubutuhkan.

**[JIKA ms3_jalur_solo atau ms3_n_bantu = 0]**
> Sekitar separuh gelap. Separuh lagi abu-abu, merata, seperti hujan yang belum memutuskan.

Dia menggulir lebih lambat. Lalu berhenti pada sebuah titik, mengkliknya, dan menunggu tautannya terbuka.

### ▸ PILIHAN 5 — Titik Abu-abu

*Pilihan ini berlaku di semua jalur. Isi daftar abu-abu pemain berasal dari catatan ponsel yang dia buat di Adegan akhir Bab B.*

**A. Menyerahkan apa adanya. Aku menunjukkan daftarku.**
> AKU: "Laoshi, ini daftar titik yang belum punya sumber. Saya mencatat sendiri di mana dan kenapa."
> Aku menyodorkan ponselku, bukan karena itu rapi, tapi karena itu satu-satunya yang kubawa yang jujur.
> Dia membacanya dengan cara yang sama dia membaca semua hal: tanpa ekspresi, tanpa melewatkan satu baris pun.
> XIANG BAI: "这个，是你自己列的？" *(Zhège, shì nǐ zìjǐ liè de? — "Ini, kamu sendiri yang membuat daftarnya?")*
> AKU: "Ya, Laoshi."
> Dia diam sebentar.
> XIANG BAI: "标出来的灰色，我能评。藏起来的，我不能。" *(Biāo chūlái de huīsè, wǒ néng píng. Cáng qǐlái de, wǒ bù néng. — "Abu-abu yang ditandai, bisa kuperiksa. Yang disembunyikan, tidak bisa.")*
>
> **[JIKA FLAG:ms3_lapor_jujur dan FLAG:ms3_ada_xb]**
> > Dia menulis sesuatu di buku catatannya. Aku tidak melihat apa yang dia tulis, tapi aku tahu bagian halaman mana yang dipakai. Itu halaman milikku.
>
> `flag: ms3_tandai_abu`

**B. Menyerahkan seolah lengkap. Titik abu-abu kutautkan ke sumber umum supaya tampak bersumber.**
> Aku sudah melakukannya Minggu malam, pukul sebelas, ketika titik-titik terakhir tidak mau kutemukan. Tautan ke laporan tahunan yang membahas topik yang sama. Cukup dekat. Cukup mirip. Kupikir.
> Titik yang dia klik terbuka ke sebuah halaman laporan tahunan, empat puluh halaman, tanpa satu pun kalimat yang menyebut hal yang diklaim titik itu.
> XIANG BAI: "这条链接，是哪里来的？" *(Zhè tiáo liànjiē, shì nǎlǐ lái de? — "Tautan ini dari mana?")*
> Aku membuka mulut. Tidak ada kalimat yang datang.
> Dia menutup laptopnya, pelan, seperti seseorang yang menutup pintu tanpa suara.
> XIANG BAI: "不完整，可以。不诚实，不行。" *(Bù wánzhěng, kěyǐ. Bù chéngshí, bù xíng. — "Tidak lengkap, boleh. Tidak jujur, tidak boleh.")*
> Dia tidak menaikkan suaranya, sekali pun. Itu yang membuatnya sulit ditanggung.
> `flag: ms3_samarkan`

### ⤷ GABUNG

Dia membuka halaman terakhir draf: Halaman Bantuan.

XIANG BAI: "谁帮了你？写名字。" *(Shéi bāng le nǐ? Xiě míngzi. — "Siapa yang membantumu? Tulis namanya.")*

Itu pertanyaan yang sama seperti di ruang kuliah.

**[JIKA FLAG:ms2_bantuan_tak_disebut]**
> Dia tidak mengingatkanku soal waktu itu. Dia hanya meletakkan penanya di sebelah halaman kosong itu, mengarah ke aku.

**[JIKA ms3_n_bantu = 0]**
> AKU: "Tidak ada, Laoshi. Hanya saya."
> XIANG BAI: "好。" *(Hǎo. — "Baik.")* Dia menulis satu baris di halaman itu, dan aku melihatnya: *tidak ada*. "我记住了。" *(Wǒ jìzhù le. — "Saya catat.")*
> Itu bukan teguran. Itu cara dia mencatat bahwa suatu hari halaman ini akan berbeda.
> `flag: ms3_nama_kosong`
> *(→ ⤷ GABUNG — HASIL)*

### ▸ PILIHAN 6 — Halaman Bantuan *(hanya bila `ms3_n_bantu ≥ 1`)*

**A. Menulis semua nama, dan peran mereka.**
> Aku menuliskannya satu per satu. Jenis bantuannya, bukan hanya namanya: siapa yang membaca laporan di sebelahku, siapa yang meminjamkan ruang, siapa yang mengembalikan struktur yang kukira mati.
>
> **[JIKA FLAG:ms3_bantu_ym]**
> > Aku menulis namanya, dan tidak menulis di mana. Xiang Bai membacanya tanpa bertanya, seolah itu keterangan yang sudah lengkap.
>
> **[JIKA FLAG:ms3_bantu_ea]**
> > Aku menulis nama Edelweiss dengan huruf yang sama besar dengan yang lain. Dia bilang tidak usah. Aku tahu itu hitungan pertama.
>
> XIANG BAI: "……" Dia membaca. Lama. "名字写全了。" *(Míngzi xiě quán le. — "Namanya lengkap.")*
> Itu hampir pujian. Dari dia, itu hampir tidak ada bedanya.
> `flag: ms3_nama_lengkap`
> `efek: setiap janji penolong ditepati (Lampiran B)`

**B. Menulis "teman-teman", tanpa nama.**
> Aku menulis satu kata. Itu terasa seperti rasa terima kasih yang tidak mau memberatkan siapa pun.
> Dia membacanya, mengangkat kepala, lalu menatapku.
> XIANG BAI: "朋友不是名字。" *(Péngyou bú shì míngzi. — "Teman bukan nama.")*
> Dia mendorong penanya kembali. Aku mengerti bahwa aku tidak diminta menulis ulang; aku diminta menyadari apa yang baru saja kulakukan.
> `flag: ms3_nama_samar`
> `efek: setiap janji penolong diingkari (Lampiran B)`

**C. Menulis semua nama, kecuali Edelweiss. Dia sendiri bilang tidak usah.** *(hanya `ms3_bantu_ea`)*
> Aku menulis nama-nama yang lain. Aku sampai pada satu baris kosong di antara dua baris yang terisi, dan membiarkannya.
> Xiang Bai membaca dari atas. Dia berhenti di baris kosong itu, tidak mengetuknya, tidak bertanya. Dia hanya menunggu cukup lama sampai aku mendengar kipas AC.
> XIANG BAI: "还有一个人吧？" *(Hái yǒu yí ge rén ba? — "Masih ada satu orang lagi, kan?")*
>
> ### ▸ PILIHAN 6b — Satu Baris Kosong
>
> **1. Menambahkan namanya.**
> > Aku menulisnya. Tangan yang menulis lebih lambat dari tangan yang menulis nama-nama lain, dan aku tahu persis kenapa.
> > Xiang Bai mengangguk sekali, tanpa komentar.
> > `flag: ms3_ea_ditambahkan`
>
> **2. Membiarkannya kosong.**
> > AKU: "Dia bilang tidak perlu, Laoshi."
> > XIANG BAI: "她说不用，是客气。" *(Tā shuō bú yòng, shì kèqi. — "Dia bilang tidak perlu, itu sopan santun.")*
> > Dia tidak menambahkan apa-apa lagi. Aku sendiri yang menutup halaman itu.
> > `flag: ms3_ea_tak_ditulis`
>
> `flag: ms3_nama_kecuali_ea`
> `efek: janji Edelweiss ditepati bila 6b = 1; diingkari bila 6b = 2. Janji penolong lain ditepati (Lampiran B)`

### ⤷ GABUNG — HASIL

*Event menghitung hasil dari dua masukan: `s` (jumlah bantuan) dan `tandai` (PILIHAN 5). Rumus ada di Lampiran B.*

`s = ms3_n_bantu + (1 bila ms3_ada_xb dan ms3_lapor_jujur)`

**[HASIL: pulih → `ms3_hasil_pulih`]**
> XIANG BAI: "第二稿可以。下周一前，把剩下的灰点补齐。" *(Dì-èr gǎo kěyǐ. Xià zhōuyī qián, bǎ shèngxià de huī diǎn bǔqí. — "Draf kedua bisa. Sebelum Senin depan, lengkapi sisa titik abu-abu.")*
> Dia menyebut sebuah hari, bukan sekadar "nanti". Itu berarti masih ada tempat untukku di jadwalnya.

**[HASIL: sebagian → `ms3_hasil_sebagian`]**
> XIANG BAI: "第二稿，一部分可以。灰点太多，下次检查前补齐。" *(Dì-èr gǎo, yí bùfen kěyǐ. Huī diǎn tài duō, xià cì jiǎnchá qián bǔqí. — "Draf kedua, sebagian bisa. Titik abu-abu terlalu banyak; lengkapi sebelum pemeriksaan berikutnya.")*
> Dia memisahkan yang bisa dan yang belum. Itu lebih dari yang kuharapkan, dan kurang dari yang kuinginkan.

**[HASIL: goyah → `ms3_hasil_goyah`]**
> XIANG BAI: "第二稿暂不通过。下次检查前重新提交。" *(Dì-èr gǎo zàn bù tōngguò. Xià cì jiǎnchá qián chóngxīn tíjiāo. — "Draf kedua belum diluluskan. Kumpulkan ulang sebelum pemeriksaan berikutnya.")*
> Dia mengatakannya dengan nada yang sama seperti kalimat-kalimat lain. Aku tahu itu pemisah. Bukan hukuman.

`flag: ms3_hasil_*` *(satu)*

---

## ADEGAN 7 — KORIDOR

*Lorong lantai tiga, lalu tangga. Senin, 13.15.*

Dia menutup draf. Aku berdiri, menunduk, mengucapkan terima kasih dengan 您 sekali lagi.

Aku sudah sampai di pintu ketika dia berkata, tanpa mengangkat kepala:

**[JIKA FLAG:ms3_samarkan]**
> XIANG BAI: "去吃饭。" *(Qù chīfàn. — "Pergi makan.")*
> Satu perintah. Tidak ada pertanyaan. Dia tidak sedang hangat padaku, dan dia tidak sedang dingin.

**[SELAIN ITU]**
> XIANG BAI: "你吃饭了吗？" *(Nǐ chīfàn le ma? — "Sudah makan?")*
> Pertanyaan yang diajukan semua orang di sini, setiap hari, kepada setiap orang. Aku tidak pernah mengira aku akan mendengarnya dari dia.
> AKU: "Belum, Laoshi."
> XIANG BAI: "去吃。" *(Qù chī. — "Makan sana.")*
> Itu satu-satunya perintah hari itu yang tidak punya tenggat.

Aku turun ke kantin dengan langkah yang terlalu pelan. Di tangga, aku membuka tampilan graf di ponsel.

Beberapa titik masih abu-abu. Sebagian gelap. Tidak ada yang sepenuhnya terang, dan tidak ada yang sepenuhnya kosong.

Aku tidak menutupnya.

**[JIKA FLAG:ms3_bantu_ea atau FLAG:ms3_bantu_ym atau FLAG:ms3_bantu_lh]**
> Ponselku bergetar saat aku menunggu pesanan. Hanya satu pesan, dari salah satu orang yang duduk di sampingku akhir pekan ini.
> **[JIKA FLAG:ms3_bantu_ea]** EDELWEISS (Tongxin): "Udah selesai? Udah makan?"
> **[SELAIN ITU, JIKA FLAG:ms3_bantu_ym]** YANG MEI (Tongxin): "Sudah selesai? Aku mau tahu hasilnya, kalau kamu mau cerita."
> **[SELAIN ITU, JIKA FLAG:ms3_bantu_lh]** HAORAN (Tongxin): "Dude. Report. Did the grey dots survive?"
> Aku menatap layar itu cukup lama, lalu menjawab dengan jujur.

> `flag: ms3_selesai`
> `efek: HUD tugas "Proyek Bimbingan": status (hasil MS3); tidak ada perubahan stat`

*(Event selesai. Pemain lanjut ke blok berikutnya seperti biasa.)*

---
## LAMPIRAN A — DAFTAR FLAG

| Flag | Disetel di | Dibaca oleh |
|---|---|---|
| `ms3_jalur_dibantu` / `ms3_jalur_solo` | `on_start_action` Bab A (`MS3_JALUR`) | Teks Bab A–C; ST-MS4 (varian); ST-MS5 (nada epilog) |
| `ms3_n_beat` (0–5), `ms3_ada_ea` / `_ym` / `_lh` / `_xb` | `MS3_JALUR` | Teks cabang Bab A–C |
| `ms3_data_hilang` | Adegan 1 | ST-MS4, ST-MS5 (rujukan kejadian) |
| `ms3_lapor_diam` / `ms3_lapor_jujur` / `ms3_tak_balas` | Pilihan 1 | Bab C (teks Xiang Bai); ST-XB2, ST-MS5 |
| `ms3_ea_tolak1` / `ms3_ea_langsung` / `ms3_ea_diam` | Pilihan 2 (hanya dibantu + `ms3_ada_ea`) | Bab B |
| `ms3_ea_dua` / `ms3_ea_tiga` | Pilihan 3 | Bab B (teks); ST-EA3 (satu baris) |
| `ms3_minta_ym` / `ms3_minta_lh` / `ms3_menolak_semua` | Pilihan 4 | Bab B; ST-MS5 |
| `ms3_hampir_meminta` | Adegan 4 (solo, `ms3_n_beat == 1` tanpa Edelweiss) | ST-MS5 (satu kalimat Devano) |
| `ms3_bantu_ea` / `_ym` / `_lh` | Adegan 5 | Bab C; ST-MS4; ST-MS5; ST-EA3, ST-YM2, ST-LH2 |
| `ms3_n_bantu` (0–2, **turunan**) | hitung dari tiga flag di atas | Bab C, rumus hasil |
| `ms3_janji_ea` / `_ym` / `_lh` | Adegan 5 | Resolusi janji akhir Bab C |
| `ms3a_selesai`, `ms3b_selesai`, `ms3_selesai` | Akhir tiap bab | Syarat bab berikutnya; ST-MS4 (`ms3_selesai`) |
| `ms3_tandai_abu` / `ms3_samarkan` | Pilihan 5 | Rumus hasil; ST-MS4; ST-XB2; ST-MS5 |
| `ms3_nama_lengkap` / `ms3_nama_samar` / `ms3_nama_kosong` / `ms3_nama_kecuali_ea` | Pilihan 6 | ST-MS5 (satu baris per nilai) |
| `ms3_ea_ditambahkan` / `ms3_ea_tak_ditulis` | Pilihan 6b | ST-EA3 (satu baris); ST-MS5 |
| `ms3_hasil_pulih` / `_sebagian` / `_goyah` | Penentuan hasil | ST-MS4 (`ms4_telat` risiko), ST-MS5 |

Tidak ada flag yang dipakai sebagai gate arc. Semuanya hanya varian teks atau input rumus hasil.

---

## LAMPIRAN B — EFEK, RUMUS, KUNCI CONFIG, AKSI BARU

### B.1 Kunci config baru (tiga)

| Kunci | Default | Dasar |
|---|---|---|
| `ms3_mh_solo` | **−15** | Skala aktivitas: AK-01 −10, AK-06 −20, UR-01 gagal −10. Jalur solo hampir setara satu ujian penuh |
| `ms3_mh_dibantu` | **−5** | Kerugian yang sama, tetapi pemain tahu ada orang yang bisa diminta (tidak ada bantuan yang benar-benar datang pada titik ini) |
| `ms3_mh_bantu` | **+6** per penolong (maks 2) | Setara separuh PU-04; dua penolong menyisakan bersih **+7** terhadap sebelum Bab A di jalur dibantu |

Angka naskah, bukan hasil simulasi. Kalibrasi lewat `05`. Pemain yang masuk H34 dengan MH 40 turun ke 25 di jalur solo (tepat di atas ambang Homesick `< 25`); itu disengaja: titik terendah, bukan jurang. Pemain yang masuk dengan MH 15 atau kurang menyentuh 0 dan masuk Burnout menurut aturan sistem; event tetap berjalan (aturan Burnout di metadata). Test T14 menjaga agar MH tidak turun di bawah 0.

### B.2 Aksi baru: `MS3_JALUR` (`on_start_action` Bab A)

```
n = jumlah flag di {ea1_done, ea2_done, ym1_done, lh1_done, xb1_done} yang bernilai 1
SET_FLAG ms3_n_beat = n
SET_FLAG ms3_ada_ea = (ea1_done || ea2_done)
SET_FLAG ms3_ada_ym = ym1_done ; ms3_ada_lh = lh1_done ; ms3_ada_xb = xb1_done
jika n >= 2 : SET_FLAG ms3_jalur_dibantu = 1
selain itu  : SET_FLAG ms3_jalur_solo    = 1
```

Satu pemanggilan, sekali, di awal Bab A. Bab B dan C hanya membaca flag.
**Alternatif tanpa aksi baru** bila Dio tidak ingin menambah aksi: tulis `jalur_dibantu` sebagai ekspresi kondisi pasangan (`(ea1_done && ea2_done) || ((ea1_done || ea2_done) && (ym1_done || lh1_done || xb1_done)) || (ym1_done && (lh1_done || xb1_done)) || (lh1_done && xb1_done)`). Berhasil, tetapi sulit dibaca; usulan: tambah aksi (S4).

`ms3_n_bantu` dihitung ulang saat dibaca: jumlah `ms3_bantu_ea` + `ms3_bantu_ym` + `ms3_bantu_lh`.

### B.3 Efek angka per bab

| Titik | Efek |
|---|---|
| Akhir Bab A | `ADD_STAT:MH:@ms3_mh_solo` bila `ms3_jalur_solo`; `@ms3_mh_dibantu` bila `ms3_jalur_dibantu` (satu, bukan keduanya) |
| Akhir tiap bagian Adegan 5 | `ADD_STAT:MH:@ms3_mh_bantu` (per penolong yang datang) |
| Bab B | `ADVANCE_TO:Malam` di akhir bab (hook yang sudah ada). Tidak ada slot Siang H35 |
| Akhir Bab C | Resolusi janji (B.5). Tidak ada perubahan stat lain |
| Pilihan 1, 2, 3, 4, 5 | Tidak ada angka. Flag saja |
| Pilihan 6, 6b | Hanya lewat resolusi janji |

### B.4 Rumus hasil

`s = ms3_n_bantu + (1 bila ms3_ada_xb dan ms3_lapor_jujur)`  *(s antara 0 dan 3)*

| `tandai` | `s ≥ 2` | `s = 1` | `s = 0` |
|---|---|---|---|
| `ms3_tandai_abu` (A) | `ms3_hasil_pulih` | `ms3_hasil_sebagian` | `ms3_hasil_sebagian` |
| `ms3_samarkan` (B) | `ms3_hasil_sebagian` | `ms3_hasil_goyah` | `ms3_hasil_goyah` |

Artinya: **jujur tentang titik abu-abu menyelamatkan satu tingkat** (pemain solo yang menandai tetap `sebagian`); **menyamarkan data membatasi hasil** setinggi `sebagian`, bagaimanapun banyaknya bantuan. Itu paralel dengan MS2, tempat membantah di depan umum membatasi hasil setinggi `cukup`.

### B.5 Resolusi janji (akhir Bab C)

Setiap penolong yang datang meninggalkan satu janji: **namanya ditulis**. Edelweiss tidak menyatakannya; itu kèqi, dan janjinya implisit.

| Pilihan | Janji Edelweiss | Janji Yang Mei | Janji Haoran |
|---|---|---|---|
| 6 A (semua nama) | ditepati | ditepati | ditepati |
| 6 B ("teman-teman") | diingkari | diingkari | diingkari |
| 6 C lalu 6b = 1 (ditambahkan) | ditepati | ditepati | ditepati |
| 6 C lalu 6b = 2 (dibiarkan) | **diingkari** | ditepati | ditepati |
| `ms3_n_bantu = 0` | — | — | — |

Memakai mekanisme janji yang sudah ada: ditepati ≤ 3 hari → Guanxi +5; diingkari → −10. Semua dihitung hari itu juga, jadi selalu dalam batas tiga hari. Bila `tbl_promises` belum bisa menampung janji untuk NPC 102, 103, atau 104, simpan sebagai flag (`ms3_janji_*`) dan terapkan Δ Guanxi lewat action code yang sama dengan `FULFILL_PROMISE` (pola yang sama dengan `ms2_janji_ditepati` di MS2). Janji ikut J untuk penentuan ending (bible §8).

### B.6 Kelayakan waktu (dasar naskah, bukan kunci config)

Asumsi naskah: 360 tautan × 4 menit = 24 jam kerja. Sisa waktu Sabtu 20.00 sampai Senin 12.30 adalah sekitar 40 jam; dikurangi tidur, makan, dan kuliah Senin pagi, kira-kira 20 jam kerja efektif. **Jalur solo tidak bisa menyelesaikan semuanya**, dan pemain yang memaksa diri hanya memperoleh separuh (sekitar 180 tautan, kecepatan turun saat Brain Fog). Edelweiss memangkas waktu per tautan jadi dua menit. Haoran memulihkan sekitar 90% tautan lewat skrip. Yang Mei tidak mempercepat; dia memberi ruang, jalur listrik terpisah, dan cadangan kedua.

---

## LAMPIRAN C — CALLBACK UNTUK ST BERIKUTNYA

Arah baris, bukan teks final.

| Beat | Flag | Callback |
|---|---|---|
| ST-MS4 | `ms3_hasil_goyah` | Risiko `ms4_telat` naik satu tingkat (varian teks; tanpa angka baru) |
| ST-MS4 | `ms3_hasil_pulih` | Xiang Bai: satu baris, dia ingat sisa titik abu-abu dan menanyakannya langsung |
| ST-MS4 | `ms3_samarkan` | Xiang Bai membuka tautan sebelum bertanya apa pun |
| ST-MS4 | `ms3_data_hilang` | Pemain boleh menyebut "cadangan dua tempat" sebagai jawaban atas pertanyaan proses (bila `ms3_bantu_ym`) |
| ST-MS5 | `ms3_hasil_*` | Nada pengantar presentasi akhir: apa yang Xiang Bai ingat dari Senin itu |
| ST-MS5 | `ms3_nama_*` | Satu baris epilog per nilai (lengkap / samar / kosong / kecuali Edelweiss) |
| ST-MS5 | `ms3_hampir_meminta` | Satu kalimat Devano: dia nyaris meminta, dan tidak jadi |
| ST-EA3 | `ms3_bantu_ea`, `ms3_ea_tiga` | Edelweiss mengingat bahwa dia menghitung sampai tiga untuk Devano; EA3 membaliknya, Devano datang tanpa hitungan |
| ST-EA3 | `ms3_ea_ditambahkan` / `ms3_ea_tak_ditulis` | Satu baris: namanya ada atau tidak di halaman itu; dia tahu |
| ST-YM2 | `ms3_bantu_ym` | Yang Mei mengingat bahwa Devano bertanya dulu; di hari badai dia menawarkan ruang yang sama |
| ST-LH2 | `ms3_bantu_lh`, `ms3_nama_lengkap` | Haoran mengingat namanya ditulis; adegan "tiga permintaan" memberi Devano kalimat balasan |
| ST-XB2 | `ms3_tandai_abu` / `ms3_samarkan` | Umpan balik jujur Xiang Bai: kalimat tentang kejujuran data |

---

## LAMPIRAN D — KASUS UJI (BVA)

| # | Kasus | Hasil yang diharapkan |
|---|---|---|
| T1 | Jumlah beat 0, 1, 2, 5 | 0, 1 → solo; 2, 5 → dibantu |
| T2 | Hanya `ea1_done` (n = 1) | Solo; Bab B memuat kantong di gagang pintu; tidak ada pesan Sabtu malam |
| T3 | `ea1_done` dan `ea2_done` saja (n = 2) | Dibantu; hanya bagian Edelweiss; Pilihan 4 hanya menampilkan opsi C |
| T4 | `ym1_done` dan `xb1_done` saja (n = 2) | Dibantu; Pilihan 4 hanya menampilkan Yang Mei; tidak ada pesan Edelweiss |
| T5 | Dibantu tanpa Edelweiss, Yang Mei dan Haoran tersedia | Dua pilihan berturut-turut (A lalu B atau sebaliknya); urutan adegan Haoran lalu Yang Mei |
| T6 | Dibantu dengan Edelweiss, Yang Mei dan Haoran tersedia | Satu pilihan saja (total dua penolong) |
| T7 | Pilihan 4 = C pertama, tanpa Edelweiss | `ms3_menolak_semua`; `ms3_n_bantu = 0`; Bab C memakai teks solo |
| T8 | Pilihan 2 A, lalu Pilihan 3 B | `ms3_ea_tolak1` lalu `ms3_ea_tiga`; Edelweiss datang; flag `ms3_bantu_ea` set |
| T9 | Pilihan 2 B | `ms3_ea_langsung`; tidak ada Pilihan 3 |
| T10 | Pilihan 2 C | `ms3_ea_diam`; Pilihan 3 muncul dengan baris "Aku anggap diam itu satu" |
| T11 | Delapan kombinasi (`s` = 0..3) × (`tandai` = A atau B) | Tabel B.4 persis |
| T12 | Pilihan 6 A, B, C-1, C-2 | Tabel B.5 persis; tidak ada Guanxi yang berubah bila `ms3_n_bantu = 0` |
| T13 | Burnout di H34, H35, H36 | Bab tetap terjadi; baris keadaan muncul; slot aktivitas hilang |
| T14 | MH awal 10 dengan jalur solo | `ADD_STAT` memotong di 0; tidak negatif; status Burnout menyala sesuai aturan sistem, event Bab B dan C tetap berjalan |
| T15 | Save/load di tengah Bab B (setelah Pilihan 4) | Flag `ms3_minta_*` dan `ms3_bantu_*` terjaga; adegan tidak diulang |
| T16 | `ADVANCE_TO:Malam` di Bab B | Blok Siang H35 hilang; event 1478 tidak terpicu (lihat S2) |
| T17 | `ms3_lapor_jujur` dengan `xb1_done` | Baris tambahan Xiang Bai; `s` bertambah satu |
| T18 | Waktu: balasan Pilihan 1 sebelum 22.00 | Tidak ada penalti etika; aturan 22.00 tidak berlaku di naskah ini |

---

## LAMPIRAN E — KEPUTUSAN DIO

| # | Keputusan | Usulan penyusun |
|---|---|---|
| S1 | **Tiga ID event** (1502 Bab A, 1520 Bab B, 1521 Bab C) karena MS3 memotong tiga hari dan satu hari hanya memuat satu event cerita. `chain_after` tidak bisa lintas hari. ID 1520–1529 dicadangkan untuk bab lanjutan main story (MS5 d58 dan d60 akan butuh dua ID juga) | Setuju. Alternatif: satu ID dengan tiga `trigger_param` (tidak didukung skema sekarang) |
| S2 | Event 1478 (Peta Dituyun, H35 Siang) bentrok dengan `ADVANCE_TO:Malam` di Bab B | **Dikunci Dio (9 Des 2026):** Event 1478 dipindah ke **H40 Siang (Jumat)**, pembuka node `16120` diubah `"Minggu siang."` → `"Jumat siang."` (flag `mn35_*` dipertahankan), Bab B tetap memakai `ADVANCE_TO:Malam` |
| S3 | Tiga kunci config baru (`ms3_mh_solo` −15, `ms3_mh_dibantu` −5, `ms3_mh_bantu` +6) | Setuju; kalibrasi lewat simulasi `05` |
| S4 | Aksi baru `MS3_JALUR` (B.2) | Setuju; alternatif ekspresi tersedia |
| S5 | Apakah `ms3_samarkan` perlu penalti Guanxi ke Xiang Bai (usulan −8 lewat `ADD_GX:101:@ms3_gx_samarkan`)? Sekarang hanya membatasi hasil dan memengaruhi MS4/MS5 | **Dikunci Dio (9 Des 2026):** Tanpa penalti Guanxi ke Xiang Bai (`101`); hanya membatasi hasil setinggi `sebagian` (Tabel B.4), mengubah Adegan 7 (`"去吃饭。"`), dan menjadi callback untuk ST-MS4/XB2/MS5 (konsisten dengan MS2) |
| S6 | Janji lewat `tbl_promises` untuk NPC non-101 | Pakai flag bila belum bisa (pola MS2) |
| S7 | `ms3_hampir_meminta` dipakai di MS5 | Ya, satu kalimat |
| S8 | Jebakan kèqi Edelweiss: janji dianggap diingkari bila 6b = 2 (−10 Guanxi) | **Dikunci Dio (9 Des 2026):** Dipertahankan — 6b = 2 (`ms3_ea_tak_ditulis`) dihitung ingkar janji (`−10` Guanxi ke 104 lewat `@promise_broken_gx` + `ms3_janji_ea_ingkar = 1`) |
| S9 | Nama flag beat arc yang belum ditulis (`ym1_done`, `lh1_done`, `xb1_done`) mengikuti pola `ea1_done` | Ya; `lh1_done` harus diset oleh ST-LH1, bukan oleh event 1401 |
| S10 | Edelweiss di jalur solo (hanya `ea1_done`) meninggalkan kantong di gagang pintu; itu bukan penolong | Ya; tidak menambah `ms3_n_bantu` dan tidak mengubah MH |
| S11 | Bahasa pesan Devano ke Xiang Bai | Bahasa Inggris (konsisten dengan MS2 dan aturan Xiang Bai); tidak memakai komposer Tongxin di naskah ini |
| S12 | Kota, kampus, dan aplikasi memakai nama fiksi (README) | Dipatuhi sepenuhnya |
| S13 | Rentang node 16900–17099 untuk MS3 (MS1–EA3 sudah memakai 16400–16899). MS4 dan MS5 mulai dari 17100 | Setuju |
| S14 | Pilihan default simulasi 60 hari (`SimEventRunner`, pola dari `1511` di `LAPORAN_IMPLEMENTASI.md`): Pilihan 1 = B (lapor jujur), 2 = A, 3 = B, 4 = pilihan pertama yang tersedia, 5 = A, 6 = A | Pemain seimbang yang bertindak jujur; supaya simulasi tidak mendapat hasil `goyah` secara kebetulan |

---

## LAMPIRAN F — ASUMSI DUNIA YANG DITETAPKAN

Bukan data survei dan bukan kebijakan kampus nyata mana pun yang diverifikasi.

| Elemen | Ketetapan |
|---|---|
| Pemajuan tenggat | Fakultas (学院) memajukan pemeriksaan kemajuan pembimbing; draf kedua dan data diserahkan ke kantor dosen pada jam kerja (12.30–13.30) |
| Pesan akhir pekan | Xiang Bai mengirim pesan hari Sabtu pukul 19.48, sebelum batas 22.00 dari MS1 |
| Cadangan | Zhixuetong dipakai sebagai tempat unggah draf; ini bukan klaim tentang fitur platform nyata |
| Kerusakan | Gardu di belakang asrama belum stabil setelah badai H33; kedipan tiga kali sekitar pukul 23.00 Jumat |
| Berkas | `mentah/` (data publik), `bukti/` (41 laporan dan makalah), `graf.db` (graf dan tautan sumber). Detail teknis sengaja tidak dijelaskan |
| Pemulihan | Berkas catatan kecil di samping `graf.db` yang belum sempat digabung ("the leftovers") memungkinkan sebagian besar tautan pulih. Deskripsi awam, bukan klaim teknis presisi |
| Studio seni | Gedung belakang kampus Lanwan, lantai empat, jalur listrik terpisah dari asrama |
| Lab | Ruang lab IT di lantai dua gedung IT, terbuka hari Minggu tanpa jadwal praktikum |
| 吃了吗 | Pertanyaan sehari-hari yang berfungsi sebagai sapaan perhatian; dipakai satu kali oleh Xiang Bai di Adegan 7 |
