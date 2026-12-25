# ST-LH2 — MALAM DI LAB (Arc Li Haoran, beat 2, Hari 43 atau 46)

**Konvensi naskah** sama dengan `st_lh1_grup_kelas.md`. Devano dan Haoran berbicara bahasa Inggris santai dan tidak
diterjemahkan. Gerbang memakai nama kunci config.

**Jenis event:** story event arc, ukuran **M** (4 adegan + 1 adegan fallback), beat penutup arc Li Haoran
(`story_bible_dan_tabel_gate.md` §4). Tanpa romansa.

**Fungsi cerita:** LH1 menunjukkan kenapa Haoran selalu bilang iya. LH2 menunjukkan apa yang tidak dia kerjakan karena
itu. Yang diuji bukan apakah Devano bisa menolongnya, tetapi apakah Devano bisa berhenti menjadi satu orang lagi yang
harus dilayani, atau satu orang lagi yang memutuskan untuknya.

**Yang dibayar di sini:** jendela yang dia tutup setiap kali Devano melirik (ST-MS3), tiga permintaan sekaligus (pintu
1493), dan nama yang ditulis atau tidak ditulis (ST-MS2, ST-MS3).

**Yang harus ditegakkan untuk ST-MS4:** catatan lab Haoran berisi satu tabel dengan kolom *kalimat, sumber, dicek oleh,
kapan* (`st_ms4_pemeriksaan_ii.md`, Lampiran C).

**Dasar data survei:** Q11, cara menolak ajakan atau berbeda pendapat. Empat jawaban di Pilihan 2 memakai pola yang
sama dengan pilihan pemain sepanjang game: lugas (28%), halus dengan pengganti (41%), diam (6%), dan satu yang tidak ada
di survei, yaitu mengambil alih.

---

## METADATA EVENT

| Field | Nilai |
|---|---|
| ID | `ST-LH2` (alias numerik `1541`; fallback `1546`; lihat Lampiran E, S1) |
| Trigger | `BLOCK_START`, blok **Malam** pada **H43** (Senin). Cadangan: Malam **H46** (Kamis) |
| Prioritas / ulang | 60 / `ONCE` |
| Syarat (gate) | `(DAY == 43 \|\| DAY == 46) && FLAG:lh1_done && GX:102 >= @lh2_min_gx && RUMOR < 2 && LN:102 < 40 && MH >= @withdrawn_mh_below && PRESENT:102` |
| NPC | Li Haoran (102). Chen Rui (陈睿, kakak tingkat) dan seorang adik tingkat hanya sebagai pesan |
| Lokasi | Ruang lab, lantai dua gedung IT; penutup di kamar asrama |
| Node | 18500–18699 (fallback di 18690) |
| Saat event selesai | `SET_FLAG:lh2_done=1; CONSUME_SLOT_ON_COMPLETE` |
| Blok | Satu blok. Tanpa efek aktivitas; hanya efek di Lampiran B |
| Aturan Burnout | `blocked_by_status = Burnout`; ditunda ke H46. Bila gagal, fallback |
| Bila LH1 terlewat | LH2 tidak terpicu dan tidak ada fallback |

**Kenapa H43 dan H46:** H45 dipakai ST-MS4 (Pagi), dan engine tidak mengizinkan arc di hari main story. H44 adalah hari
badai dan cadangan ST-YM2. H43 sengaja didahulukan supaya `lh2_done` sudah ada ketika ST-MS4 membacanya.

---

## ADEGAN 1 — TIGA JENDELA

*Ruang lab, lantai dua gedung IT. Pukul delapan malam.*

> HAORAN (Tongxin): "u busy? lab. no reason"
> HAORAN (Tongxin): "theres a reason"

Pintu labnya diganjal kaleng kopi supaya tidak menutup. Di dalam hanya ada dia, dengung server, dan dua layar dengan tiga jendela yang terbuka berdampingan.

**[JIKA DAY == 43]**
> Di dinding ada spanduk yang baru setengah terpasang. 实验室开放日. *(Shíyànshì kāifàngrì — "Hari Buka Lab.")* Lusa.

**[SELAIN ITU]**
> Spanduk 实验室开放日 *(Shíyànshì kāifàngrì — "Hari Buka Lab")* dari kemarin sudah dilepas dan digulung di sudut, dengan selotip yang masih menempel.

Kaus kakinya satu hijau, satu bergambar pizza. Di tepi monitor kertas tempelnya bertambah satu lapis. *Ask D before posting?* masih di atas, sendirian.

HAORAN: "Okay so. It's not a big thing. I just kind of work better if somebody's in the room." Dia sudah memindahkan ransel dari kursi sebelah. "You can do your own stuff."

**[JIKA LP < @gate_lp_lab]**
> Di mejaku sudah ada selembar kertas prosedur lab yang penuh hanzi, dan di sela tiap barisnya, tulisan tangan dalam bahasa Inggris, miring, kecil, dengan satu gambar kucing di margin. Dia menerjemahkannya sebelum aku datang. Dia tidak menyebutnya.

Aku membuka laptop. Daftar sumber Churn Graph-ku panjangnya tiga layar, dan aku sudah dua kali memeriksa baris yang sama tanpa sadar.

Haoran melihatnya dari samping.

HAORAN: "You're checking stuff twice."

AKU: "I keep losing track."

HAORAN: "Oh, dude. Same. All the time." Dia menarik satu berkas dari laptopnya sendiri dan memutar layarnya ke arahku. Isinya satu tabel, empat kolom. *Sentence. Source. Checked by. When.* Ratusan baris. "I forget literally everything, right? So I write down who looked at it, and when. Otherwise I look at it four times and I'm surprised every time."

**[JIKA `ms3_bantu_lh`]**
> Aku mengenali kolom terakhirnya. Catatan perubahan yang dia tempelkan di sebelah grafku, Minggu itu, bentuknya sama.

AKU: "This is really good."

HAORAN: "It's a list of things I'd forget." Dia memutar layarnya kembali, dan mulai mengetik lagi di jendela yang di tengah.

**[JIKA `lh1_pribadi`]**
> HAORAN: "Also my phone's on. Look. Forty percent." Dia mengangkatnya. "In case you wanna text me *first*."

Satu jam lewat. Dia berpindah dari jendela kiri ke tengah, ke kanan, ke kiri lagi. Setiap kali pindah, dia berhenti sebentar, dengan jari di atas papan ketik, seperti orang yang masuk ke kamar dan lupa mau mengambil apa.

### ▸ PILIHAN 1 — Kiri, Tengah, Kanan

**A. ["Give me one. Which one's the smallest?"]**
> HAORAN: "Oh, no, I'm good. I got it." Dia mengetik beberapa detik. "Actually. Slide nine. The font's weird."
> Aku membetulkan huruf di slide sembilan. Butuh empat puluh detik. Dia mengucapkan terima kasih seolah aku baru saja memindahkan servernya.
> `flag: lh2_minta_satu`
> `efek: Guanxi(102) +1`

**B. [Taruh kantong baozi di atas papan ketiknya]**
> Baozi-nya masih hangat. Aku membelinya di gerbang timur dalam perjalanan ke sini, karena aku belum pernah melihat Haoran makan pada jam orang makan.
> Dia mengangkat kantong itu dan memandangi deretan huruf yang sekarang ada di layar.
> HAORAN: "You just wrote 'gggggggg' in a senior's code."
> Dia sudah menghabiskan yang pertama sebelum selesai menghapusnya.
> `flag: lh2_baozi`
> `efek: Guanxi(102) +1; MH +3`

**C. ["Which one of these is yours?"]**
> HAORAN: "What, like, my part?"
> AKU: "No. Which one's yours."
> Dia melihat jendela kiri. "That's a bug for a first-year." Tengah. "Group project. Not my group." Kanan. "That's Chen Rui's module."
> Dia melihat ketiganya sekali lagi, dari kanan ke kiri, seperti orang yang yakin tadi menaruh kuncinya di sini.
> HAORAN: "...Huh."
> `flag: lh2_punya_siapa`
> `efek: Guanxi(102) +2`

### ⤷ GABUNG

---

## ADEGAN 2 — PALING BISA DIANDALKAN

*Ruang lab. Sebelas lewat sepuluh.*

Ponselnya bergetar. Dia membacanya, dan aku melihat senyum itu muncul, untuk layar, tanpa siapa pun di depannya.

> 陈睿 (Tongxin): "浩然，那个模块明早八点前能给我吗？你最靠谱了👍" *(Hàorán, nàge mókuài míngzǎo bā diǎn qián néng gěi wǒ ma? Nǐ zuì kàopǔ le. — "Haoran, modul itu bisa kuterima sebelum jam delapan besok pagi? Kamu yang paling bisa diandalkan.")*

HAORAN: "Chen Rui. He's a xuézhǎng. Two years up." *(学长 — kakak tingkat.)* Ibu jarinya sudah mengetik 没问题. *(Méi wèntí. — "Nggak masalah.")*

AKU: "How long does it take?"

HAORAN: "Like, six hours."

Kami berdua melihat jam di dinding.

Ibu jarinya tidak jadi menekan kirim. Tidak juga menghapus. Dia meletakkan ponsel itu di antara kami, dengan kalimatnya masih menunggu di kolom.

HAORAN: "What do you do? When it's, like, somebody above you. And you can't."

**[JIKA `dr_lh2_tanya`]**
> HAORAN: "You told me I could say no. Remember? With the three guys." Dia menggaruk kepala. "I thought about that a lot. I just don't know what the *sentence* is."

**[JIKA `dr_lh2_ambil`]**
> HAORAN: "Last time you just took one. The group thing." Dia hampir tersenyum. "I didn't know you could do that. Just, like, reach over."

### ▸ PILIHAN 2 — Kalimatnya

**A. [Lugas: "不行，来不及。"]**
> *(Bùxíng, láibují. — "Nggak bisa, nggak keburu.")*
>
> Dia mengetiknya. Empat karakter, satu koma. Dia memandanginya seperti memandangi binatang yang mungkin menggigit.
> HAORAN: "I can't send that to a xuézhǎng."
> AKU: "It's true, though."
> HAORAN: "Yeah, that's what's wrong with it."
> Tapi dia tidak menghapusnya. Dia menambahkan 学长 di depan, menggeser 不行 keluar, dan menyambung ujungnya.
> `flag: lh2_lugas`

**B. [Halus, dengan pengganti: "学长，今晚来不及。周末可以吗？"]**
> *(Xuézhǎng, jīnwǎn láibují. Zhōumò kěyǐ ma? — "Kak, malam ini nggak keburu. Akhir pekan boleh?")*
>
> HAORAN: "Oh. You just give him a different day."
> AKU: "I learned it here. People do it to me all the time."
> **[JIKA `lh1_satu_baris`]**
> > HAORAN: "And it's one line."
> > AKU: "And it's one line."
> `flag: lh2_halus`
> `efek: Guanxi(102) +2`

**C. ["Don't answer. Not tonight."]**
> Dia membalik ponselnya, layar ke bawah, dan menepuknya sekali. "Okay. Not tonight."
> Empat menit. Dia mengetik satu baris di jendela tengah, menghapusnya, mengetiknya lagi. Matanya tidak pernah jauh dari punggung ponsel itu.
> HAORAN: "He can see that I saw it."
> AKU: "I know."
> HAORAN: "It's so *quiet*," katanya, dan membaliknya lagi.
> `flag: lh2_jangan_jawab`

**D. ["I'll do it. Send me the module."]**
> HAORAN: "No."
> Kata itu keluar dari mulutnya sebelum dia sempat memutuskan apa pun. Kami berdua menunggu sesuatu yang biasanya menyusul: *no worries*, *no, I mean*, *no, it's fine*.
> HAORAN: "No. You've got your own thing. It's, like, a whole graph." Dia mengernyit. "That's not... I'm not gonna give it to *you*."
> AKU: "Okay."
> HAORAN: "Was that rude?"
> AKU: "No."
> HAORAN: "It felt kinda great."
> `flag: lh2_tidak_pertama`
> `efek: Guanxi(102) +2`

### ⤷ GABUNG

Yang akhirnya ada di kolom itu satu baris saja.

> HAORAN (Tongxin): "学长，今晚来不及，周末给你可以吗？" *(Xuézhǎng, jīnwǎn láibují, zhōumò gěi nǐ kěyǐ ma? — "Kak, malam ini nggak keburu, akhir pekan kukasih boleh?")*

Dia menekan kirim dengan mata terpejam sebelah. Lalu meletakkan ponsel itu di lantai, agak jauh, seperti petasan.

Sebelas detik.

> 陈睿 (Tongxin): "哦哦不急，下周都行" *(Ò ò bù jí, xià zhōu dōu xíng — "Oh, oh, nggak buru-buru kok, minggu depan juga boleh.")*

Haoran membacanya. Dia membacanya lagi.

HAORAN: "He said no rush."

AKU: "He did."

HAORAN: "I was gonna do it *tonight*."

Dahinya turun pelan-pelan sampai menyentuh papan ketik, dan tinggal di situ. Bahunya berguncang. Aku butuh sebentar untuk memastikan bahwa itu tertawa. Di layar, satu baris huruf J berjalan terus ke kanan sampai habis tempatnya.

---

## ADEGAN 3 — TIDAK PERNAH KETEMU

*Ruang lab. Lewat tengah malam.*

Dia menutup jendela kanan. Lalu yang kiri. Lalu, sesudah menatapnya sebentar, yang tengah.

Di belakang ketiganya ternyata masih ada satu.

**[JIKA `ms3_bantu_lh`]**
> Aku mengenalinya. Latar hitam, tulisan hijau, bergerak cepat. Minggu itu, di ruangan ini, dia menutupnya setiap kali aku melirik.
>
> AKU: "That was open when you were fixing my graph."
> HAORAN: "Oh. Yeah."
> AKU: "What is it?"
> HAORAN: "It was due that Monday." Dia mengatakannya dengan ringan. Lalu dia melihat wajahku. "No, no, hey. It's fine. It wasn't, like, *due* due. It was just mine."
>
> Aku memikirkan berapa jam dia duduk di sebelahku hari itu. Dia tidak pernah menyebutkannya, dan aku yakin dia tidak bermaksud menyebutkannya sekarang.

**[SELAIN ITU]**
> Latar hitam, tulisan hijau. Tanggal perubahan terakhirnya sembilan hari yang lalu.
>
> AKU: "What's that one?"
> HAORAN: "Oh, that's nothing. That's just mine."

HAORAN: "Okay, don't laugh."

Dia menekan satu tombol. Di layar muncul gambar dari sebuah kamera kecil: pintu belakang gedung lab, tempat sampah, lampu jalan. Seekor kucing belang masuk dari kiri, dan sebuah kotak hijau tipis langsung mengikutinya. Di atas kotak itu ada tulisan. *502. Fed: 18:40.*

HAORAN: "So there's four of them. And everybody feeds them, but nobody knows if somebody already did. So 502 gets, like, five dinners." Tangannya mulai bergerak waktu bicara, dan tidak ada kabel atau kaleng di dalamnya. "That's 502. That one's 200, 'cause she's always okay. 418's the fat one."

AKU: "And the fourth?"

HAORAN: "404."

AKU: "Why?"

HAORAN: "We can never find her."

Dia menunggu. Aku berusaha, dan gagal.

HAORAN: "*Right?*" Wajahnya terang sekali. "I've been waiting to tell somebody that for a *month*."

**[JIKA DAY == 43]**
> AKU: "Is this for Wednesday? The Open House?"
> HAORAN: "It was." Dia memperbesar gambarnya. "I had the last table. But the first-years didn't get one, and they asked, so."

**[SELAIN ITU]**
> AKU: "Why wasn't this at the Open House?"
> HAORAN: "I had the last table. But the first-years didn't get one, and they asked, so." Dia memperbesar gambarnya.

502 duduk di bawah lampu jalan dan menjilati kakinya, menunggu makan malam keenam.

**[JIKA `ms2_haoran_dicantumkan` atau `ms3_nama_lengkap` atau `ms4_nama_diperbaiki`]**
> AKU: "Who's on it? Whose name?"
> HAORAN: "What do you mean?"
> AKU: "On the project. You keep telling me to write down who helped."
> Dia menggulir ke baris paling atas berkasnya. Kosong. Kursornya berkedip di sana.
> HAORAN: "Huh," katanya. Dia mengetik namanya sendiri, lengkap, dan memandanginya sebentar. "Looks weird."

Sesudah itu kami bekerja. Aku menyalin empat kolomnya ke berkasku sendiri dan mulai dari baris pertama. Dia mengajari komputernya membedakan kucing belang dan bayangan tempat sampah. Tidak ada yang bicara. Kurasa dia tidak menyadarinya.

---

## ADEGAN 4 — BARIS TERAKHIR

*Ruang lab, lalu kamar asrama. Menjelang pukul satu.*

Waktu aku menoleh lagi, dia sudah tertidur dengan pipi di atas lengan. Di layarnya kotak hijau itu masih mengikuti seekor kucing yang tidak ke mana-mana.

Ponselnya menyala di lantai.

> 学弟 (Tongxin): "学长，那个 bug 好了吗？🥺" *(Xuézhǎng, nàge bug hǎo le ma? — "Kak, bug-nya sudah beres?")*

Layarnya terang di ruangan yang gelap. Dia menggerakkan bahu.

### ▸ PILIHAN 3 — Yang Menyala di Lantai

**A. [Balik ponselnya, layar ke bawah]**
> Ruangan itu gelap lagi. Napasnya kembali teratur.
> Aku menyambungkan kabel pengisi dayanya, lalu memeriksa ujung yang satu lagi. Dua kali.
> `flag: lh2_balik_ponsel`
> `efek: Guanxi(102) +1`

**B. [Bangunkan dia, pelan]**
> HAORAN: "'M awake," katanya, dengan mata tertutup.
> AKU: "It's the first-year. Do you want to get it?"
> Dia membuka satu mata, membaca layarnya, dan memikirkannya lebih lama dari yang kukira sanggup dia lakukan pada jam itu.
> HAORAN: "Tomorrow," katanya kepada ponsel itu, dan tidur lagi.
> `flag: lh2_bangunkan`
> `efek: CE +1`

**C. [Balas dari ponselnya: "明天。" ("Besok.")]**
> Ponselnya tidak dikunci. Tentu saja tidak dikunci. Satu kata, terkirim, selesai.
> Aku sudah meletakkannya kembali ketika terpikir olehku bahwa sekarang ada satu kalimat di sana yang memakai namanya, dan dia tidak tahu.
> `flag: lh2_balas_untuknya`
> `efek: Guanxi(102) −1`

### ⤷ GABUNG

Aku menutup laptop, mengambil jaketnya yang jatuh, dan menaruhnya di punggung kursi, tempat dia akan menemukannya kalau dia ingat punya jaket. Kaleng kopi di pintu kubiarkan mengganjal.

### Pagi

Pesannya masuk pukul 07.58.

**[JIKA `lh2_balas_untuknya`]**
> HAORAN (Tongxin): "did i text the first year last night?? i dont remember that"
> AKU (Tongxin): "That was me. Sorry. I should've woken you up."
> HAORAN (Tongxin): "ohh ok"
> HAORAN (Tongxin): "next time wake me up. id rather say it myself"
> HAORAN (Tongxin): "wow ok who am i"

**[JIKA `lh2_balik_ponsel`]**
> HAORAN (Tongxin): "100%"
> HAORAN (Tongxin): "ONE HUNDRED PERCENT. what did u do to my phone"

**[JIKA `lh2_bangunkan`]**
> HAORAN (Tongxin): "did i say tomorrow to the first year out loud or in the chat"
> AKU (Tongxin): "Out loud."
> HAORAN (Tongxin): "ok sending it for real now"

Lalu sebuah gambar. Tabelnya, empat kolom, digulir sampai ke baris paling bawah. Baris itu baru.

| Sentence | Source | Checked by | When |
|---|---|---|---|
| 今晚来不及 *(Jīnwǎn láibují — "Malam ini nggak keburu.")* | Devano | me | 23:21 |

> HAORAN (Tongxin): "so i dont forget"

`flag: lh2_done`

---

## FALLBACK — `fb_ST-LH2` (jika H43 dan H46 lewat tanpa memenuhi syarat)

*Koridor gedung IT. Malam, H47 atau H49. Satu paragraf.*

Lampu lab masih menyala. Dari kaca pintunya aku melihat Haoran di depan dua layar, dan tiga orang berdiri di belakang kursinya, yang satu memegang laptop, yang satu menunjuk layar, yang satu hanya menunggu giliran. Dia mengangguk kepada ketiganya dengan senyum yang sama. Di balik jendela-jendela di layarnya ada satu lagi, hitam dengan tulisan hijau, yang tertutup hampir seluruhnya. Dia melihatku di balik kaca dan mengangkat kaleng kopinya. Aku mengangkat tangan. Orang keempat datang dari tangga, bertanya apakah aku juga mengantre, dan aku bilang tidak, lalu memberinya jalan.

`flag: lh2_missed` *(tanpa `lh2_done`)*
`efek: tidak ada`

---

## LAMPIRAN A — DAFTAR FLAG

| Flag | Disetel di | Dibaca oleh |
|---|---|---|
| `lh2_done` | Akhir event | `MS4_INIT` (hanya bila LH2 di H43), `MS5_INIT`, status arc `tuntas`; semuanya sudah ada di kode |
| `lh2_missed` | Fallback | Status arc `sebagian` |
| `lh2_minta_satu` / `lh2_baozi` / `lh2_punya_siapa` | Pilihan 1 A / B / C | Epilog (opsional) |
| `lh2_lugas` / `lh2_halus` / `lh2_jangan_jawab` / `lh2_tidak_pertama` | Pilihan 2 A / B / C / D | Epilog (opsional) |
| `lh2_balik_ponsel` / `lh2_bangunkan` / `lh2_balas_untuknya` | Pilihan 3 A / B / C | Adegan 4 (Pagi); epilog |

**Dibaca dari event lain (hanya varian teks):** `lh1_pribadi`, `lh1_satu_baris`, `dr_lh2_tanya`, `dr_lh2_ambil`
(`dr_lh2_pergi` sengaja tidak dibaca), `ms2_haoran_dicantumkan`, `ms3_bantu_lh`, `ms3_nama_lengkap`,
`ms4_nama_diperbaiki` (hanya mungkin di H46), LP (`@gate_lp_lab`), dan hari (43 atau 46).

**Eksklusif:** ketiga flag Pilihan 1; keempat flag Pilihan 2; ketiga flag Pilihan 3.

---

## LAMPIRAN B — EFEK

| Titik | Δ Guanxi(Li Haoran) |
|---|---|
| Pilihan 1 A / B / C | +1 / +1 / +2. B juga MH +3 |
| Pilihan 2 A / B / C / D | 0 / +2 / 0 / +2 |
| Pilihan 3 A / B / C | +1 / 0 / −1. B juga CE +1 |

**Rentang total:** 0 s.d. +5. Tanpa stat lain di luar tabel dan tanpa `tbl_promises`. Kunci config baru: `lh2_min_gx` = 45 (tabel
gate bible §4).

**Kenapa Pilihan 2 A tidak dihukum:** menolak dengan lugas dipilih 28% responden dan tidak salah. Yang membuat
kalimatnya diubah adalah posisi Chen Rui sebagai kakak tingkat, dan Haoran sendiri yang mengubahnya.

---

## LAMPIRAN C — CATATAN BUDAYA DAN FAKTA YANG PERLU DIVALIDASI

| Elemen | Klaim | Status |
|---|---|---|
| 学长 / 学弟 (*xuézhǎng / xuédì*) | Sapaan kakak dan adik tingkat laki-laki; permintaan dari 学长 lebih sulit ditolak | Sapaannya umum; bagian "lebih sulit ditolak" perlu konfirmasi responden |
| 你最靠谱了 (*nǐ zuì kàopǔ le*) | Pujian yang sekaligus menjadi tekanan halus | Cek penutur asli |
| Menolak dengan menawarkan waktu lain | Pola Q11 terbanyak (41%), dari responden Indonesia | Jangan ditulis sebagai norma Tiongkok tanpa sumber lain |
| 哦哦不急 | Balasan santai yang wajar dari kakak tingkat | Cek penutur asli |
| Kode 200, 404, 418, 502 | Kode status HTTP: berhasil, tidak ditemukan, "aku teko", gateway bermasalah | Benar |
| Kamera kecil di pintu belakang gedung lab | Asumsi dunia: lab mengizinkannya; hanya mengarah ke tempat sampah | Bila pembimbing mempermasalahkan privasi, ganti dengan foto yang diambil tangan |
| Prosedur lab yang diterjemahkan | Q9: 44% kesulitan mengikuti penjelasan cepat dosen | Data survei |

---

## LAMPIRAN D — KASUS UJI (BVA)

| No | Input | Hasil yang diharapkan |
|---|---|---|
| T1 | `GX:102 = 44` vs `45` pada H43 Malam | Tidak terpicu vs terpicu |
| T2 | `RUMOR = 1` vs `2` | Terpicu vs tidak |
| T3 | `LN:102 = 39` vs `40` | Terpicu vs tidak |
| T4 | `MH = 14` vs `15` | Tidak terpicu vs terpicu |
| T5 | H42 sampai H47 Malam | Hanya H43 dan H46 |
| T6 | `lh1_done` tidak ada | LH2 dan fallback-nya tidak terpicu |
| T7 | LH2 vs pintu 1495 di H43 Malam (prioritas 50) | LH2 menang; 1495 hilang bila belum terpicu di H41–42 (Lampiran E, S4) |
| T8 | LH2 di H46 vs fallback YM2 (1536) di H46 Malam | LH2 menang; 1536 sudah punya kesempatan di H45 |
| T9 | LH2 selesai H43, lalu ST-MS4 H45 | Pesan "My lab-night notes" dan Pilihan 1 MS4 muncul |
| T10 | LH2 selesai H46, sesudah ST-MS4 | Pilihan 1 MS4 tidak muncul; `ms4_ta` tidak dihitung ulang |
| T11 | `LP = @gate_lp_lab − 1` vs `@gate_lp_lab` | Baris prosedur terjemahan muncul vs tidak; alur sama |
| T12 | `ms3_bantu_lh` ada vs tidak | Varian "It was due that Monday" vs "That's just mine" |
| T13 | H43 vs H46 | Varian spanduk dan Open House yang sesuai |
| T14 | Tidak ada satu pun flag nama | Pertukaran "Whose name?" dilewati; alur utuh |
| T15 | Semua kombinasi pilihan (36) | Total di antara 0 dan +5 |
| T16 | Jendela habis | Fallback H47 Malam (atau H49 Malam); `lh2_missed` |

---

## LAMPIRAN E — KEPUTUSAN DIO

| # | Hal | Default |
|---|---|---|
| S1 | ID dan node | Alias `1541`, fallback `1546`; node 18500–18699 |
| S2 | Gate 45 vs 50–60 | Naskah memakai 45 (bible). LAPORAN §24.3 menyarankan 50–60, dari sebelum aturan sosial 15 Des. Kalibrasi bersama YM2 dan YM3 |
| S3 | Proyek pribadi Haoran | Penghitung kucing kampus, usulan penyusun. Dialog lama di database (node 7251) menyebut "engine visual open-source". Pilih satu; kalau yang lama dipertahankan, Adegan 3 perlu ditulis ulang |
| S4 | Pintu 1495 di H43 | Bisa hilang bila belum muncul di H41–42. Itu pintu ST-XB2, jadi usul: lebarkan jendelanya ke H40–44 saat arc Xiang Bai ditulis |
| S5 | Tabel bergambar di penutup | Di engine ditampilkan sebagai teks node biasa, empat baris. Tidak butuh UI baru |
| S6 | Begadang | Tanpa penalti PH, mengikuti EA3. Kalau mau ada harga, pakai aktivitas yang sudah ada, bukan angka baru |
| S7 | Haoran tidak berubah total | Dia belajar satu kalimat, bukan kepribadian baru. Jangan menulis epilog di mana dia selalu bisa menolak |

---

## LAMPIRAN F — CALLBACK

| Sasaran | Flag | Isi |
|---|---|---|
| ST-MS4 | `lh2_done` | Sudah ditulis dan sekarang punya asal-usul: tabel empat kolom |
| ST-MS5A | `lh2_done` | Sudah ditulis ("Back row, second seat from the aisle") |
| ST-MS5B, epilog Haoran | `lh2_done` + flag Pilihan 2 | Tabelnya bertambah satu baris lagi, kali ini dengan kolom *Source* berisi namanya sendiri |
| ST-MS4 Lampiran F | `ms4_haoran_catatan` | Callback "Haoran memeriksa layar dua kali" tidak bisa dipakai di LH2: flag itu hanya ada bila LH2 sudah selesai lebih dulu. Pindahkan ke epilog |
