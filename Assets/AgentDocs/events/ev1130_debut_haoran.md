# EVENT 1130 — DEBUT LI HAORAN (Hari 8)

**Konvensi naskah** sama dengan `day4_dua_wajah_v2.md`: teks biasa = narasi/monolog Devano; `NAMA:` = dialog;
`*(…)*` = subtitle pinyin + terjemahan; **▸ PILIHAN**; **[JIKA …]**; **⤷ GABUNG**; `flag:`; `efek:`.

Bahasa Inggris Li Haoran santai dan berlogat Amerika (dia SMA di Amerika). Bedakan dengan Yang Mei yang
rapi dan formal. Devano bicara bahasa Inggris ke Haoran.

Gerbang ditulis dengan nama kunci config (`@gate_d4_lp`, `@gate_d4_ce`, `@lp_tier1`), bukan angka.

---

## METADATA EVENT

| Field | Nilai |
|---|---|
| `event_id` | 1130 |
| Trigger | `AFTER_ACTIVITY AK-01`, jendela Hari 8–12, hari kerja (07 bagian 6.1). Kalau Hari 8 pemain izin sakit, event jalan setelah AK-01 berikutnya |
| Prioritas / ulang | 85 / `ONCE` |
| Lokasi | Ruang kuliah Gedung B, setelah kelas Xiang Bai, lalu koridor |
| NPC | Li Haoran (102). Xiang Bai muncul hanya di cabang `residence_late` |
| Saat event mulai | `EnsureOrInitNpcRelation(102, guanxi 10, loneliness 0, DS 0)`, sama seperti Yang Mei di Hari 4. Set flag `npc_known_102 = 1` |
| Node | 15000–15099 |
| Data survei | Q9: 44% kesulitan memahami penjelasan cepat dosen di kelas. Q12: 41% belajar bersama sebagai cara membangun keakraban. Q11: 25% "iyakan di depan umum, bahas secara privat" |

**Kenapa Hari 8:** di EV-02c (Hari 2) Haoran sudah muncul sebagai nama di grup kelas, tapi Devano belum
pernah bicara dengannya. Event ini mengubah nama di grup menjadi orang.

---

## ADEGAN 1 — KALIMAT TERAKHIR

Kelas Xiang Bai selesai seperti biasanya: tepat waktu, tanpa basa-basi. Dia menutup laptop, lalu mengucapkan satu kalimat terakhir sambil memasukkan kabel ke tas.

XIANG BAI: "作业周三之前交到智学通，格式和上次一样。" *(Zuòyè zhōusān zhīqián jiāo dào Zhìxuétōng, géshì hé shàng cì yíyàng. — "Tugas dikumpulkan di Zhixuetong sebelum Rabu, formatnya sama seperti kemarin.")*

**[JIKA LP ≥ @lp_tier1]**
> 周三. Rabu. 智学通. Sisanya terlalu cepat, tapi dua kata itu cukup untuk tahu apa yang harus kucari.

**[JIKA LP < @lp_tier1]**
> Satu-satunya kata yang kutangkap: 智学通. Aku hafal kata itu sejak Xiang Bai menulisnya di Tongxin malam itu. Kalimat sebelum dan sesudahnya lewat begitu saja.

Ruangan mulai bergerak. Kursi bergeser, ritsleting tas, seseorang tertawa di barisan belakang.

Dua baris di depanku, seorang laki-laki memutar badan sambil memegang gelas kopi kertas. Rambutnya bergelombang dan tidak rapi dengan cara yang kelihatan disengaja. Kemejanya dikancingkan meleset satu lubang. Kerah kirinya lebih tinggi daripada kanannya.

Wajahnya kukenal dari foto profil di grup kelas. Orang yang menulis @全体成员 malam itu.

**[JIKA flag `residence_late`]**
> Di pintu, Xiang Bai berdiri dengan tas di bahu. Dia tidak memanggil. Dia menunggu. *(→ lanjut ke CABANG SINGKAT di bawah, lewati Adegan 2–4)*

---

## CABANG SINGKAT — `residence_late`

Laki-laki itu mengikuti arah pandanganku ke pintu, lalu kembali menatapku.

HAORAN: "你就是那个……" *(Nǐ jiù shì nàge… — "Kamu yang…")*
HAORAN: "Oh. You're the residence permit guy. Laoshi told me. Go, go, don't make him wait."

Dia merobek pinggiran kertas pembungkus gelas kopinya, menulis sesuatu dengan pulpen yang dia temukan di saku kedua yang dia periksa, lalu menyelipkannya ke tanganku.

HAORAN: "Tongxin. Add me later. I'm Haoran."

Tulisannya: `lihaoran_0211`.

Aku mengikuti Xiang Bai keluar. Waktu menoleh, Haoran sedang menepuk-nepuk saku celananya, mencari pulpen yang baru saja dia pegang.

`flag: d8_wechat_haoran` (sistem, tanpa pilihan)
`flag: d8_hr_singkat`

*(Event selesai. Tidak ada efek Guanxi selain nilai awal.)*

---

## ADEGAN 2 — NAMA DI GRUP

HAORAN: "你是印尼来的交换生吧？" *(Nǐ shì Yìnní lái de jiāohuànshēng ba? — "Kamu exchange student dari Indonesia, kan?")*

**[JIKA LP ≥ @gate_d4_lp]**
> 印尼, 交换生. Dua kata itu ada di halaman pertama aplikasiku.
> DEVANO: "对，我是 Devano。" *(Duì, wǒ shì Devano. — "Iya, aku Devano.")*
> HAORAN: "Nice! 你好你好。"
> (Dia mengulang 你好 dua kali dengan nada senang, seperti menyambut tamu yang datang lebih cepat dari dugaan.)

**[JIKA LP < @gate_d4_lp]**
> Aku menangkap 印尼. Hanya itu. Wajahku pasti cukup jelas, karena dia langsung mengganti bahasa.

HAORAN: "Sorry, sorry. Devano, right? I'm Haoran. I'm the guy who keeps spamming the class group."

**[JIKA flag `missed_lab_report`]**
> HAORAN: "Wait. You're the one who didn't turn in the lab report Thursday."
> (Dia tidak menunggu jawaban.)
> HAORAN: "That's on me. I posted the deadline in, like, four separate messages and a PDF. Nobody can read that. Not even locals."

### ▸ PILIHAN 1 — Kalimat Terakhir Tadi

HAORAN: "So. Did you catch the last thing Laoshi said? He talks fast when he's packing up."

**A. [Jujur]** "Honestly? I got 智学通. That's it."
> HAORAN: "Okay, that's actually the most important word."
> (Dia menarik buku catatanku, menulis 周三 dan sebuah angka di pojok halaman, lalu menggambar panah dari 周三 ke 智学通.)
> HAORAN: "Homework. Due Wednesday. Same format as last time. That's the whole sentence."
> `flag: d8_hr_jujur`

**B. [Mengangguk]** "Yeah, I got it."
> HAORAN: "Cool, cool."
> (Dia mengangguk juga. Lalu dia menyesap kopinya dan berkata ke arah gelas, tidak ke arahku.)
> HAORAN: "Wednesday, by the way. People always miss the 'Wednesday' part."
> `flag: d8_hr_angguk`

**C. [Mencoba dalam Mandarin] [HANYA JIKA LP ≥ @gate_d4_lp]** "老师说……周三？" *(Lǎoshī shuō… zhōusān? — "Laoshi bilang… Rabu?")*
> HAORAN: "对对对！周三！"
> (Dia mengangkat gelas kopinya seperti bersulang, dan sedikit kopinya tumpah ke punggung tangannya. Dia tidak memperhatikannya.)
> HAORAN: "Dude. Your tones are legit. Wednesday, Zhixuetong, same format. You got it."
> `flag: d8_hr_mandarin`

### ⤷ GABUNG

---

## ADEGAN 3 — SATU PERSEN

HAORAN: "Here, I'll show you where the homework thing is on the app—"

Dia mengangkat ponselnya. Layarnya menyala sebentar, menampilkan ikon baterai merah, lalu mati.

Haoran menatap layar hitam itu cukup lama.

HAORAN: "...It was at one percent this morning. I thought, 'one percent is a number.'"

Dia memasukkan ponsel ke saku, lalu mengulurkan tangan ke arahku. Aku butuh sedetik untuk paham bahwa yang dia minta adalah ponselku. Dia membuka Zhixuetong di ponselku, menekan tiga kali, dan berhenti di halaman tugas. Lalu dia mengembalikannya dengan layar menghadapku.

**[JIKA CE ≥ @gate_d4_ce]**
> Di dekat pintu, dua mahasiswi belum pergi. Mereka tidak sedang berbicara satu sama lain. Mereka sedang melihat Haoran, lalu melihat kerahnya, lalu saling melihat.

Kancing kemejanya masih meleset satu lubang.

### ▸ PILIHAN 2 — Kancing

**A. [Bilang pelan, hanya ke dia]** (Aku menurunkan suara.) "Hey. Your shirt. It's off by one button."
> (Dia menunduk. Diam sebentar. Lalu tertawa tanpa suara, bahunya yang bergerak.)
> HAORAN: "Since eight a.m.? And nobody said anything?"
> (Dia membetulkannya sambil membelakangi pintu, satu kancing demi satu kancing, dari bawah ke atas.)
> HAORAN: "Thanks, man. For real."
> `flag: d8_hr_kancing_pelan`

**B. [Bercanda keras]** "Nice look. Is that a Canghai thing or an American thing?"
> (Salah satu mahasiswi di pintu tertawa. Haoran ikut tertawa, sedikit terlalu cepat.)
> HAORAN: "Haha. Yeah. Fashion."
> (Dia membetulkan kancingnya dengan cepat sambil tetap tersenyum. Telinganya merah. Dia tidak melihat ke arah pintu lagi.)
> `flag: d8_hr_kancing_keras`

**C. [Diam saja]**
> (Aku tidak mengatakan apa-apa. Bukan urusanku, dan kami baru kenal tiga menit.)
> `flag: d8_hr_kancing_diam`

### ⤷ GABUNG

---

## ADEGAN 4 — GELAS KOPI

HAORAN: "Okay, add me on Tongxin. If the group's too much, just ping me. I'll translate. I like translating, honestly. It's like debugging but for people."

**[JIKA bukan `d8_wechat_haoran`]**
> Ponselnya mati. Dia melihat sekeliling, lalu merobek pinggiran kertas pembungkus gelas kopinya dan menulis ID Tongxin-nya dengan pulpen yang dia temukan di saku kedua yang dia periksa.
> Tulisannya: `lihaoran_0211`.
> Aku menambahkannya saat itu juga. Permintaan pertemanan menunggu di ponsel yang sedang mati.
> `flag: d8_wechat_haoran` (sistem, tanpa pilihan)

HAORAN: "And if you ever want to go through the lab stuff together, I'm usually in the lab after five. I'm serious. I'd rather explain stuff than debug alone."

### ▸ PILIHAN 3 — Tawaran

**A. [Terima]** "That'd help a lot. 谢谢."
> HAORAN: "No worries."
> (Dia mengatakannya sambil sudah setengah berbalik, seperti urusan ini selesai dan tidak perlu dibicarakan lagi.)
> `flag: d8_hr_tawaran_terima`

**B. [Menolak sopan]** "No, it's fine. I don't want to take your time."
> HAORAN: "You're not taking it. I'm offering it."
> (Dia mengangkat bahu.)
> HAORAN: "Offer stands. Whenever."
> `flag: d8_hr_tawaran_tolak`

**C. [Balas dengan tawaran]** "Only if I get to buy the coffee next time."
> HAORAN: "Deal. Iced Americano. Large. I'm very cheap to bribe."
> `flag: d8_hr_tawaran_kopi`
> `efek: membuat janji ke 102 (aturan janji Q11, tenggat promise_window_days)`

### ⤷ GABUNG

Haoran berjalan ke pintu, berhenti, berbalik, kembali ke mejanya, dan mengambil gelas kopi yang dia tinggalkan di sana. Sambil lewat, dia mengangkat gelas itu sedikit ke arahku.

Kertas pembungkusnya sudah sobek di satu sisi, tempat ID Tongxin-nya tadi ditulis.

---

## LAMPIRAN A — DAFTAR FLAG

| Titik | Flag |
|---|---|
| Sistem | `npc_known_102`, `d8_wechat_haoran`, `d8_hr_singkat` (cabang `residence_late`) |
| P1 Kalimat terakhir | `d8_hr_jujur` · `d8_hr_angguk` · `d8_hr_mandarin` |
| P2 Kancing | `d8_hr_kancing_pelan` · `d8_hr_kancing_keras` · `d8_hr_kancing_diam` |
| P3 Tawaran | `d8_hr_tawaran_terima` · `d8_hr_tawaran_tolak` · `d8_hr_tawaran_kopi` |

**Flag dari sebelum event yang dibaca:** `residence_late` (EV-01c), `missed_lab_report` (EV-02c).

`d8_wechat_haoran` membuka SO-02 Sapa Duluan ke Haoran. `d8_hr_tawaran_terima` dan `d8_hr_tawaran_kopi`
cocok dirujuk oleh ajakan Haoran (event 1412) dan event lama 8 "Belajar Bersama Li Haoran".

## LAMPIRAN B — MATRIKS EFEK

Patokan sama dengan Hari 4: satu opsi dialog jauh di bawah satu aktivitas penuh (SO-01 = Guanxi +10).
Guanxi awal Haoran 10.

| Titik | Opsi | Syarat | Guanxi Haoran | CE |
|---|---|---|---|---|
| P1 | A Jujur | — | +4 | — |
| P1 | B Mengangguk | — | +0 | — |
| P1 | C Mandarin (LP +1) | LP ≥ @gate_d4_lp | +3 | — |
| P2 | A Bilang pelan | — | +3 | +1 |
| P2 | B Bercanda keras | — | −2 | — |
| P2 | C Diam | — | +0 | — |
| P3 | A Terima | — | +2 | — |
| P3 | B Menolak sopan | — | +0 | — |
| P3 | C Balas tawaran | — | +2 + janji (+5 / −10) | — |

**Rentang Guanxi Haoran di akhir event:** 8 sampai 19 (sebelum janji). Di bawah `companion_min_guanxi`,
sama seperti Yang Mei setelah Hari 4.

**Rentang CE:** +0 sampai +1.

**Kenapa P1-B tidak dihukum:** Haoran tetap memberikan informasinya. Yang hilang hanya kesempatan
membangun kedekatan. Naskah tidak menghukum pemain karena menjaga muka, karena Q11 menunjukkan itu respons
yang umum.

## LAMPIRAN C — CATATAN BUDAYA (untuk validasi pakar)

| Elemen | Klaim di naskah | Perlu dicek ke responden |
|---|---|---|
| 智学通 (Zhixuetong) | Platform tugas yang umum dipakai kampus di Tiongkok, sudah muncul di EV-02e | Apakah kampus ini memakai Zhixuetong atau platform lain |
| Mahasiswa lokal membuka dengan Mandarin lalu beralih ke Inggris | Sama dengan Yang Mei di Hari 4 | Konfirmasi |
| Memberi tahu kesalahan penampilan secara pribadi | Menegur pelan berdua menjaga muka; bercanda di depan orang lain membuat malu, meski yang bersangkutan ikut tertawa | Apakah reaksi "ikut tertawa tapi malu" ini umum |
| Mahasiswa yang mengelola grup kelas | Ada mahasiswa yang dipercaya dosen meneruskan pengumuman di grup kelas | Apakah di kampus ini peran 班长 (ketua kelas) atau asisten lab |
| Membalas bantuan dengan mentraktir kopi | Wajar di antara teman sebaya; pihak yang dibantu menawarkan balasan kecil | Konfirmasi |
| Menulis ID Tongxin di kertas | Biasanya bertukar lewat scan QR; ditulis tangan hanya karena ponsel Haoran mati | — |

## LAMPIRAN D — KASUS UJI (BVA)

| No | Input | Hasil yang diharapkan |
|---|---|---|
| 1 | Hari 8, `residence_late = 1` | Cabang singkat; `d8_wechat_haoran = 1`; GX Haoran 10 |
| 2 | Hari 8, `residence_late = 0` | Adegan 2–4 penuh |
| 3 | LP = @gate_d4_lp − 1 | Opsi P1-C tidak muncul; sapaan Adegan 2 jalur Inggris |
| 4 | LP = @gate_d4_lp | Opsi P1-C muncul; sapaan Adegan 2 jalur Mandarin |
| 5 | LP = @lp_tier1 − 1 vs @lp_tier1 | Adegan 1: hanya 智学通 vs 周三 + 智学通 |
| 6 | `missed_lab_report = 1` | Tiga baris Haoran soal laporan muncul |
| 7 | CE = @gate_d4_ce − 1 vs @gate_d4_ce | Baris dua mahasiswi di pintu tidak muncul vs muncul |
| 8 | Hari 8 izin sakit (tanpa AK-01) | Event tidak jalan Hari 8; jalan setelah AK-01 berikutnya, paling lambat Hari 12 |
| 9 | Sebelum event | Haoran tidak ada di pemilih NPC (perlakuan "belum dikenal" seperti Yang Mei di `08` P3.2) |
| 10 | Setelah event | Haoran muncul di pemilih NPC; SO-02 ke Haoran tersedia |
