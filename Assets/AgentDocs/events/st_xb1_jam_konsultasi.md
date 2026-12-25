# ST-XB1 — JAM KONSULTASI (Arc Xiang Bai, beat 1, Hari 31–33)

**Konvensi naskah** sama dengan `st_ms1_penugasan.md` dan `st_ms4_pemeriksaan_ii.md`. Teks biasa = narasi Devano
(orang pertama, lampau); `NAMA:` = dialog; `*(…)*` = pinyin + terjemahan; **▸ PILIHAN**; **[JIKA …]**; **⤷ GABUNG**;
`flag:`; `efek:`. Xiang Bai berbicara Mandarin pendek. Ucapan Devano kepadanya ditulis dalam bahasa Indonesia, sama
seperti di ST-MS3 dan ST-MS4. Gerbang memakai nama kunci config.

**Jenis event:** story event arc, ukuran **M** (4 adegan + 1 adegan fallback), beat pertama arc Xiang Bai
(`story_bible_dan_tabel_gate.md` §4). **Bukan arc pertemanan dan tanpa romansa.** Jarak dosen dan mahasiswa tidak
pernah hilang; yang berubah adalah apa yang bisa dikatakan di dalam jarak itu.

**Fungsi cerita:** kepada Laoshi, kebanyakan orang mengangguk. Beat ini tentang tiga kata yang paling sulit diucapkan
kepada orang yang dihormati: *saya tidak mengerti.* Xiang Bai tidak menghukum ketidaktahuan. Dia hanya tidak bisa
bekerja dengan yang disembunyikan.

**Benda kunci:** sebatang **pensil**. Yang diketahui ditulis dengan pena, yang belum ditulis dengan pensil. Itu yang
membuat pesannya di ST-MS3 ("Di mana tidak ada sumber, tandai") terdengar "seolah itu hal yang sudah kutahu", dan yang
membuka ST-XB2.

**Dasar data survei:** Q9 (44% kesulitan mengikuti penjelasan cepat dosen), Q10 (etika pesan ke Laoshi: larut malam,
你/您, tanpa salam).

---

## METADATA EVENT

| Field | Nilai |
|---|---|
| ID | `ST-XB1` (alias numerik `1542`; fallback `1547`; lihat Lampiran E, S1) |
| Trigger | `BLOCK_START`, blok **Siang** pada **H31** (Rabu). Cadangan: Siang **H32** dan **H33** |
| Prioritas / ulang | 60 / `ONCE` |
| Syarat (gate) | `(DAY >= 31 && DAY <= 33) && KNOWN:101 && GX:101 >= @xb1_min_gx && RUMOR < 2 && LN:101 < 40 && MH >= @withdrawn_mh_below && PRESENT:101` |
| NPC | Xiang Bai (101) |
| Lokasi | Ruang kuliah → lorong dosen, lantai tiga → ruang kerja Xiang Bai |
| Node | 18700–18899 (fallback di 18890) |
| Saat event selesai | `SET_FLAG:xb1_done=1; SET_FLAG:xb1_pensil=1; CONSUME_SLOT_ON_COMPLETE` |
| Blok | Satu blok. Tanpa efek aktivitas; hanya efek di Lampiran B |
| Aturan Burnout | `blocked_by_status = Burnout`; ditunda ke hari cadangan. Bila jendela habis, fallback |
| Bila terlewat | `fb_ST-XB1` menyetel `xb1_missed`; XB2 tidak terpicu dan tidak punya fallback |

**Kenapa H31:** sehari sesudah UTS. Jam kerjanya 12.30–13.30 di hari kerja (`st_ms1`, Adegan 2B), jadi event ini hanya
bisa terjadi di Siang.

---

## ADEGAN 1 — SATU KATA DI POJOK

*Ruang kuliah, akhir pelajaran.*

Kertas ujian dibagikan terbalik. Xiang Bai berjalan di antara bangku dan meletakkannya satu per satu, sejajar dengan tepi meja, tanpa menyebut nama siapa pun.

**[JIKA `uts_lulus`; simpanan lama tanpa catatan UTS: AT ≥ @pass_theory && AP ≥ @pass_practice]**
> Nilaiku di pojok kanan atas, tinta hitam. Cukup. Aku membacanya dua kali untuk memastikan itu punyaku.

**[SELAIN ITU]**
> Nilaiku di pojok kanan atas, tinta hitam. Aku sudah tahu angkanya. Melihatnya ditulis tangan ternyata lain.

Di halaman ketiga ada dua kotak jawaban yang kubiarkan kosong. Dia tidak mencoretnya. Di sebelah masing-masing hanya ada satu garis pendek, dan di bawah keduanya, kecil sekali, satu kata yang ditulis dengan pensil.

> 来。
> *(Lái. — "Datang.")*

### ▸ PILIHAN 1 — Datang

**A. [Kirim pesan dulu: "向老师您好，我是 Devano。今天十二点四十，方便吗？"]**
> *(Xiàng lǎoshī nín hǎo, wǒ shì Devano. Jīntiān shí'èr diǎn sìshí, fāngbiàn ma? — "Selamat siang, Laoshi Xiang. Saya Devano. Hari ini pukul 12.40, apakah Anda berkenan?")*
>
> Satu menit.
> XIANG BAI (Tongxin): "可以。" *(Kěyǐ. — "Bisa.")*
> `flag: xb1_pesan_lengkap`
> `efek: Guanxi(101) +1`

**B. [Datang saja pada jam kerjanya, ketuk dua kali, tunggu]**
> Jamnya tertempel di pintu. 12:30–13:30. Itu undangan yang sudah ditulis untuk semua orang, dan aku memutuskan bahwa "semua orang" termasuk aku.
> `flag: xb1_langsung`
> `efek: Guanxi(101) +1`

**C. [Kirim: "老师在吗？"]**
> *(Lǎoshī zài ma? — "Laoshi, ada?")*
>
> Empat menit.
> XIANG BAI (Tongxin): "在。请说事。" *(Zài. Qǐng shuō shì. — "Ada. Silakan sebutkan keperluannya.")*
> Aku membaca ulang pesanku. Tidak ada salam, tidak ada nama, tidak ada keperluan. Aku mengetuk pintu seseorang lalu bertanya apakah pintunya ada.
> `flag: xb1_zaima`
> `efek: Guanxi(101) −1`

### ⤷ GABUNG

---

## ADEGAN 2 — MENGERTI?

*Ruang kerja Xiang Bai. 12.40.*

XIANG BAI: "进。" *(Jìn. — "Masuk.")*

**[JIKA `dr_xb1_catatan`]**
> Kertas kecil yang kutinggalkan sebelum ujian masih ada di sudut mejanya. Sekarang ia menjadi alas cangkir. Alas yang dipasang lurus, dengan tulisannya menghadap ke atas.
> XIANG BAI: "纸条，看到了。" *(Zhǐtiáo, kàndào le. — "Catatannya, sudah saya lihat.")*
> Hanya itu yang dia katakan tentang hari itu.

**[JIKA `dr_xb1_bangunkan`]**
> Dia sudah berdiri ketika aku masuk. Punggungnya lurus, laptopnya tertutup, dan tidak ada satu pun di ruangan itu yang kelihatan seperti baru dipakai. Rasanya seperti masuk ke ruangan yang sudah diberi tahu bahwa aku akan datang.

**[JIKA `dr_xb1_pergi`]**
> Kantong kertas di luar pintunya sudah kosong. Lembar tugas yang kutinggalkan di sana sebelum ujian ada di tumpukan sebelah kiri, yang paling atas.

Dia menungguku menyapa. Aku menyapa, dengan 您. Dia menunjuk kursi.

Dia membuka halaman ketiga dan mulai dari kotak kosong yang pertama. Suaranya rata dan cepat, seperti di kelas: *langkah pertama, lalu dari sini, karena syaratnya ini, maka*. Penanya bergerak lebih cepat dari kalimatnya. Aku mengikuti langkah pertama. Aku mengikuti sebagian besar langkah kedua. Di suatu tempat sesudah itu kalimatnya terus berjalan dan aku tertinggal di pinggir jalan.

Penanya berhenti.

XIANG BAI: "懂了吗？" *(Dǒng le ma? — "Mengerti?")*

Kepalaku sudah mulai turun sebelum aku memutuskan apa pun. Leherku melakukannya sendiri. Leher itu sudah dilatih dua belas tahun di sekolah untuk pertanyaan yang satu ini.

### ▸ PILIHAN 2 — Leher

**A. ["懂了，谢谢老师。"]**
> *(Dǒng le, xièxie lǎoshī. — "Mengerti, terima kasih, Laoshi.")*
>
> XIANG BAI: "好。你讲一遍。" *(Hǎo. Nǐ jiǎng yí biàn. — "Baik. Kamu jelaskan ulang.")*
> Dia menggeser penanya ke arahku.
> Aku menjelaskan langkah pertama. Aku menjelaskan sebagian besar langkah kedua. Lalu aku mendengar jam dinding.
> Dia tidak membantu, dan dia tidak kelihatan kecewa. Dia menunggu seperti orang menunggu air mendidih.
> AKU: "...Dari sini, Laoshi. Dari sini saya tidak mengerti."
> `flag: xb1_pura_paham`
> `efek: Guanxi(101) −1`

**B. ["Langkah kedua ke ketiga, Laoshi. Kenapa syaratnya berubah?"]**
> Dia melihat ujung jariku di kertas, tepat di tempat aku tertinggal.
> XIANG BAI: "这里。" *(Zhèlǐ. — "Di sini.")*
> Dia mengulangi langkah itu, dan sekarang kecepatannya separuh. Dia tidak mengulangi yang lain. Rupanya selama ini kecepatannya bisa diubah, asal ada yang memberi tahu di mana.
> `flag: xb1_tanya_langkah`
> `efek: Guanxi(101) +2; AT +1`

**C. ["Maaf, Laoshi. Saya tertinggal hampir dari awal."]**
> Kalimat itu terdengar jauh lebih buruk di ruangan daripada di kepalaku.
> XIANG BAI: "从哪一句开始？" *(Cóng nǎ yí jù kāishǐ? — "Dari kalimat yang mana?")*
> Dia menanyakannya seperti menanyakan nomor halaman. Aku mencari kalimat itu. Ada. Ternyata bukan dari awal.
> `flag: xb1_dari_awal`
> `efek: Guanxi(101) +1; MH +3`

### ⤷ GABUNG

Dia menyelesaikannya. Lalu dia kembali ke dua kotak kosong itu dan mengetuknya, satu kali masing-masing, dengan ujung pena.

XIANG BAI: "这两题，为什么空着？" *(Zhè liǎng tí, wèishénme kòng zhe? — "Dua soal ini, kenapa kosong?")*

AKU: "Saya tidak tahu jawabannya, Laoshi."

XIANG BAI: "空着，我分不出：是不会，还是没看到，还是没时间。" *(Kòng zhe, wǒ fēn bù chū: shì bú huì, háishi méi kàndào, háishi méi shíjiān. — "Kalau kosong, saya tidak bisa membedakan: tidak bisa, tidak melihat soalnya, atau tidak sempat.")*

Dia membuka laci, mengambil sebatang pensil, dan meletakkannya di sebelah penanya. Sejajar.

XIANG BAI: "知道的，用钢笔。" *(Zhīdào de, yòng gāngbǐ. — "Yang kamu tahu, pakai pena.")*

Dia menyentuh pensilnya.

XIANG BAI: "不知道的，用铅笔。写'不知道'，写猜的，都可以。" *(Bù zhīdào de, yòng qiānbǐ. Xiě 'bù zhīdào', xiě cāi de, dōu kěyǐ. — "Yang tidak kamu tahu, pakai pensil. Tulis 'tidak tahu', tulis tebakanmu, semuanya boleh.")* "不要空着。" *(Bú yào kòng zhe. — "Jangan dikosongkan.")*

**[JIKA LP < @lp_tier1]**
> Lalu, melihat wajahku, dia mengulanginya. "Pen: what you know. Pencil: what you do not know." Bahasa Inggrisnya datar dan sangat benar. "Not blank."

Aku mengambil pensil itu. Di kotak pertama aku menulis *tidak tahu langkah ketiga.* Di kotak kedua aku menulis sebuah tebakan, dan menggarisbawahinya karena itu tebakan.

Dia membaca keduanya.

XIANG BAI: "这个猜得不差。" *(Zhège cāi de bú chà. — "Tebakan yang ini tidak buruk.")*

---

## ADEGAN 3 — PINTU DI LORONG

*Ruang kerja Xiang Bai.*

Dia sedang menunjukkan kenapa tebakanku tidak buruk ketika sebuah pintu di ujung lorong dibanting.

Bukan orang marah. Hanya angin, dan jendela yang lupa ditutup. Tapi bunyinya masuk sampai ke dinding, dan cangkir di atas mejanya bergetar di alasnya.

Kalimatnya putus di tengah kata.

Penanya masih menyentuh kertas. Di bawah ujungnya sebuah titik tinta membesar, pelan sekali. Matanya ada di titik itu, tapi aku tidak yakin dia sedang melihatnya. Buku jarinya putih.

Aku pernah melihat ini. Di kelas, waktu ponsel seseorang berdering. Waktu itu setengah detik. Sekarang tidak ada dua puluh orang yang menonton, dan ini lebih lama.

Di lorong pintu yang sama berayun terbuka lagi. Engselnya berderit, mengumpulkan jarak.

### ▸ PILIHAN 3 — Engsel

**A. [Berdiri, keluar, tahan pintu itu sebelum membanting lagi]**
> Aku sampai di sana waktu daun pintunya sudah setengah jalan. Aku menahannya dengan telapak tangan, menutupnya dengan dua tangan, lalu menutup jendela yang bersalah.
> Waktu aku kembali, dia sudah duduk tegak dan titik tinta itu sudah menjadi ujung dari sebuah garis yang rapi.
> AKU: "Jendelanya terbuka, Laoshi."
> XIANG BAI: "嗯。" *(Ǹg. — "Hm.")*
> Dia melanjutkan tepat dari kata yang tadi terputus.
> `flag: xb1_tutup_pintu`
> `efek: Guanxi(101) +2`

**B. ["Laoshi, Anda tidak apa-apa?"]**
> Dia mengangkat kepala. Wajahnya kembali ke tempatnya dalam satu gerakan, seperti laci yang didorong masuk.
> XIANG BAI: "继续。" *(Jìxù. — "Lanjutkan.")*
> Aku tidak sedang mengatakan apa pun yang bisa dilanjutkan. Aku mengangguk dan melihat ke kertasku.
> `flag: xb1_tanya_kabar`

**C. [Tidak melihat apa-apa. Terus menulis]**
> Aku menunduk dan menyalin langkah ketiga, huruf demi huruf, lebih pelan dari yang perlu. Waktu aku sampai di ujungnya, penanya sudah bergerak lagi.
> Dia melihat salinanku. Rapi sekali. Terlalu rapi untuk orang yang tidak sedang menunggu.
> Dia tidak mengatakan apa-apa tentang itu.
> `flag: xb1_tidak_lihat`
> `efek: Guanxi(101) +1; CE +1`

### ⤷ GABUNG

---

## ADEGAN 4 — BUKAN SOAL MAKAN

*Ruang kerja Xiang Bai. 13.20.*

Dia menutup kertas ujianku dan mengembalikannya. Lalu dia mengambil cangkir kedua dari rak, menuang teh, dan meletakkannya di depanku. Dia tidak kembali ke layarnya.

XIANG BAI: "你来了一个月。" *(Nǐ lái le yí ge yuè. — "Kamu sudah sebulan di sini.")*

AKU: "Ya, Laoshi."

XIANG BAI: "课以外，有什么不懂的？" *(Kè yǐwài, yǒu shénme bù dǒng de? — "Di luar pelajaran, apa yang tidak kamu mengerti?")*

Kukira itu basa-basi. Lalu aku melihat dia sudah membuka buku catatannya yang bersih itu, dan yang dia pegang adalah pensil.

Aku mencari sesuatu yang pantas ditanyakan kepada seorang dosen. Tidak ada. Yang ada cuma satu hal yang sudah mengganggu sejak minggu pertama.

AKU: "Kenapa semua orang bertanya apakah saya sudah makan, Laoshi? Bibi asrama. Penjaga perpustakaan. Orang yang tidak kenal saya. Setiap saya jawab belum, mereka juga tidak memberi saya makan."

Dia mempertimbangkannya. Dia betul-betul mempertimbangkannya, dengan alis yang turun sedikit, seperti di hadapan sebuah grafik yang tidak punya satuan.

XIANG BAI: "不是在问吃饭。" *(Bú shì zài wèn chīfàn. — "Yang ditanyakan bukan soal makan.")*

AKU: "Lalu apa?"

Dia membuka mulut, dan menutupnya lagi.

XIANG BAI: "……没有人教过我怎么解释。" *(…Méiyǒu rén jiāo guo wǒ zěnme jiěshì. — "…Tidak pernah ada yang mengajari saya cara menjelaskannya.")*

Dia menulis satu baris pendek di buku itu. Dari seberang meja aku tidak bisa membacanya. Aku hanya bisa melihat warnanya: abu-abu.

Pukul 13.29 dia berdiri. Aku berdiri. Tehku sudah habis. Baru di dasar cangkirnya aku sadar bahwa rasanya enak.

Aku meletakkan pensil itu di sebelah penanya, sejajar.

XIANG BAI: "带走。" *(Dài zǒu. — "Bawa.")*

AKU: "Laoshi, ini punya —"

XIANG BAI: "我还有。" *(Wǒ hái yǒu. — "Saya masih punya.")* Dia membuka lacinya untuk memasukkan kertas, dan sebelum tertutup lagi aku sempat melihat isinya. Selusin, mungkin lebih. Semuanya sudah pendek.

`flag: xb1_done`
`flag: xb1_pensil`

---

## FALLBACK — `fb_ST-XB1` (jika H31–33 lewat tanpa memenuhi syarat)

*Lorong dosen, lantai tiga. Satu paragraf.*

Pintu di ujung lorong itu terbuka, seperti selalu pada jam kerja. Dari tangga aku bisa melihat sudut mejanya: cangkir porselen putih yang masih mengepul, dan di sebelahnya cangkir kedua, terbalik di atas alasnya, menunggu. Di tasku ada kertas ujian dengan satu kata berpensil di pojoknya. Aku berdiri di anak tangga paling atas dan menyusun kalimat pembuka, lalu memperbaikinya, lalu memperbaikinya lagi. Pukul setengah dua tepat, sebuah tangan menarik pintu itu sampai menutup, pelan sekali, tanpa bunyi klik.

`flag: xb1_missed` *(tanpa `xb1_done`; XB2 tidak terpicu)*
`efek: tidak ada`

---

## LAMPIRAN A — DAFTAR FLAG

| Flag | Disetel di | Dibaca oleh |
|---|---|---|
| `xb1_done` | Akhir event | Gate ST-XB2; `MS3_JALUR`; `MS4_INIT`; status arc. Semuanya sudah ada di kode |
| `xb1_missed` | Fallback | Status arc; XB2 tertutup |
| `xb1_pensil` | Akhir event | ST-XB2 |
| `xb1_pesan_lengkap` / `xb1_langsung` / `xb1_zaima` | Pilihan 1 A / B / C | Penanda; epilog (opsional) |
| `xb1_pura_paham` / `xb1_tanya_langkah` / `xb1_dari_awal` | Pilihan 2 A / B / C | **ST-XB2** (satu baris di buku catatan) |
| `xb1_tutup_pintu` / `xb1_tanya_kabar` / `xb1_tidak_lihat` | Pilihan 3 A / B / C | Epilog (opsional) |

**Dibaca dari event lain (hanya varian teks):** `dr_xb1_catatan`, `dr_xb1_bangunkan`, `dr_xb1_pergi` (bila ketiganya
kosong, Adegan 2 langsung ke sapaan), LP, serta `uts_lulus` / `uts_gagal` untuk satu baris nilai (AT dan AP bila belum tercatat).

**Eksklusif:** flag di dalam tiap pilihan.

---

## LAMPIRAN B — EFEK

| Titik | Δ Guanxi(Xiang Bai) |
|---|---|
| Pilihan 1 A / B / C | +1 / +1 / −1 |
| Pilihan 2 A / B / C | −1 / +2 / +1. B juga AT +1, C juga MH +3 |
| Pilihan 3 A / B / C | +2 / 0 / +1. C juga CE +1 |

**Rentang total:** −2 s.d. +5. Tanpa stat lain di luar tabel, tanpa `tbl_promises`. Kunci config baru: `xb1_min_gx` = 20 (tabel gate
bible §4).

**Pesan di Pilihan 1 memakai teks tetap**, bukan penyusun pesan Tongxin, supaya penalti Q10 tidak dihitung dua kali
(lihat Lampiran E, S4).

---

## LAMPIRAN C — CATATAN BUDAYA YANG PERLU DIVALIDASI

| Elemen | Klaim | Status |
|---|---|---|
| Mengangguk dan bilang "mengerti" kepada dosen padahal belum | Ditulis sebagai kebiasaan **Devano** dari sekolahnya, bukan kebiasaan mahasiswa Tiongkok | Bisa ditanyakan ke responden playtest |
| "老师在吗？" tanpa keperluan dianggap kurang baik | Keluhan umum tentang etika chat; Q10 mendukung bagian "tanpa salam" (−4) | Cek penutur asli untuk bagian "tanpa menyebut keperluan" |
| 向老师您好 + nama + keperluan + waktu | Bentuk pesan sopan kepada dosen | Cek penutur asli |
| 吃了吗 sebagai sapaan, bukan pertanyaan soal makan | Umum dikenal | Aman; sengaja tidak dijelaskan tuntas di naskah |
| Jam kerja dosen yang ditempel di pintu | Mengikuti ST-MS1 | Asumsi dunia |

---

## LAMPIRAN D — KASUS UJI (BVA)

| No | Input | Hasil yang diharapkan |
|---|---|---|
| T1 | `GX:101 = 19` vs `20` pada H31 Siang | Tidak terpicu vs terpicu |
| T2 | `RUMOR = 1` vs `2` | Terpicu vs tidak |
| T3 | `LN:101 = 39` vs `40` | Terpicu vs tidak |
| T4 | `MH = 14` vs `15` | Tidak terpicu vs terpicu |
| T5 | H30, H31, H32, H33, H34 Siang | Hanya H31–H33 |
| T6 | Pemain yang hanya mengirim pesan sopan (SO-02, batas GX 25) | Bisa mencapai gate 20; tidak bisa mencapai gate XB2 (35) |
| T7 | YM1 (1530, cadangan H31–32) dan XB1 memenuhi syarat di Siang yang sama | ID lebih kecil menang (YM1); XB1 maju ke hari berikutnya |
| T8 | Burnout pada H31 | Ditunda |
| T9 | `AT = 53` vs `54`, `AP = 51` vs `52` | Baris nilai yang sesuai; alur sama |
| T10 | Tidak ada flag `dr_xb1_*` | Adegan 2 langsung ke sapaan |
| T11 | Semua kombinasi pilihan (27) | Total di antara −2 dan +5 |
| T12 | XB1 selesai, `ms3_lapor_jujur` di H34 | Baris tambahan Xiang Bai muncul; `s` bertambah satu |
| T13 | XB1 selesai, ST-MS4 | "Kamu pernah datang menemui saya" dan Pilihan 4 MS4 muncul |
| T14 | Jendela habis | Fallback H33 Malam atau H34 Pagi/Siang; `xb1_missed` |

---

## LAMPIRAN E — KEPUTUSAN DIO

| # | Hal | Default |
|---|---|---|
| S1 | ID dan node | Alias `1542`, fallback `1547`; node 18700–18899 |
| S2 | Gate 20 vs 35–45 | Naskah memakai 20 (bible), supaya jalur chat sopan bisa membukanya. LAPORAN §24.3 menyarankan 35–45, dari sebelum aturan sosial 15 Des |
| S3 | Hasil UTS | Baris nilai membaca hasil UTS yang tercatat (`uts_lulus` / `uts_gagal`, sejak 25 Des 2026). AT/AP saat itu hanya dipakai untuk simpanan lama yang belum punya catatan ini |
| S4 | Pesan di Pilihan 1 | Teks tetap, tanpa composer. Alternatif: pakai `OPEN_WECHAT_COMPOSER`, tapi efek Q10 lalu ikut dihitung |
| S5 | Fobia suara | Hanya diperlihatkan. Tidak pernah disebut, termasuk oleh Devano. ST-MS5A yang memakainya paling besar |
| S6 | Lembar karakter Xiang Bai | **Aku menulis ini tanpa membaca ulang file aslinya** (ada di laptopmu). Dasarnya rangkuman di `ev148x`, MS1–MS5, dan obrolan lama. Cek sekali lagi, terutama usia, asal, dan topik tabunya |

---

## LAMPIRAN F — CALLBACK UNTUK BEAT BERIKUTNYA

| Sasaran | Flag | Isi |
|---|---|---|
| ST-MS3 | `xb1_done` | Sudah ditulis: "Di mana tidak ada sumber, tandai" |
| ST-MS3, Adegan 7 | — | "你吃饭了吗？" sudah ada di sana, dan sekarang punya asal-usul |
| ST-MS4 | `xb1_done` | Sudah ditulis: tawaran yang hanya diucapkan satu kali |
| ST-XB2 | `xb1_pensil`, flag Pilihan 2 | Buku catatan dan baris-baris abu-abunya |
