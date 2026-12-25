# ST-LH1 — GRUP KELAS (Arc Li Haoran, beat 1, Hari 25–28)

**Konvensi naskah** sama dengan `ev1130_debut_haoran.md` dan `st_ym1_ruang_latihan.md`. Teks biasa = narasi Devano
(orang pertama, lampau); `NAMA:` = dialog; `*(…)*` = pinyin + terjemahan; **▸ PILIHAN**; **[JIKA …]**; **⤷ GABUNG**;
`flag:`; `efek:`. Devano dan Haoran berbicara bahasa Inggris santai dan tidak diterjemahkan (keputusan `ev1130`).
Gerbang memakai nama kunci config.

**Jenis event:** story event arc, ukuran **M** (4 adegan + 1 adegan fallback), beat pertama arc Li Haoran
(`story_bible_dan_tabel_gate.md` §4). Tanpa romansa.

**Fungsi cerita:** di pintu 1401 Devano adalah orang yang dikoreksi di grup kelas. Di sini posisinya terbalik: dia yang
memegang koreksinya, dan yang salah adalah temannya. Informasinya penting untuk empat puluh orang, jalur pribadinya
mati, dan setiap menit bertambah orang yang menjawab "diterima". Pertanyaannya: **bagaimana membetulkan seseorang
tanpa menjadikannya tontonan.**

**Benang arc Haoran (LH1–LH2):** dia mengurus semua orang karena tidak tahan pada keheningan sesudah sebuah
permintaan. LH1 menunjukkan dari mana asalnya. LH2 menunjukkan harganya. Kata "people pleaser" tidak pernah muncul di
naskah.

**Dasar data survei:** Q10 (37,5% menganggap membantah koreksi di grup kelas itu tabu), Q11 (cara berbeda pendapat:
halus 41%, lugas 28%, iyakan lalu bahas privat 25%, diam/lewat penengah 6%). Pilihan 1 memakai keempat pola itu.

---

## METADATA EVENT

| Field | Nilai |
|---|---|
| ID | `ST-LH1` (alias numerik `1540`; fallback `1545`; lihat Lampiran E, S1) |
| Trigger | `BLOCK_START`, blok **Malam** pada **H25**. Cadangan: Malam **H27** dan **H28** |
| Prioritas / ulang | 60 / `ONCE` |
| Syarat (gate) | `(DAY == 25 \|\| DAY == 27 \|\| DAY == 28) && KNOWN:102 && GX:102 >= @lh1_min_gx && RUMOR < 2 && LN:102 < 40 && MH >= @withdrawn_mh_below && PRESENT:102` |
| NPC | Li Haoran (102). Wang Siyuan dan Zhang Yue hanya sebagai pesan. Seorang adik tingkat di lab (figuran) |
| Lokasi | Kamar asrama → ruang lab, lantai dua gedung IT |
| Node | 18300–18499 (fallback di 18490) |
| Saat event selesai | `SET_FLAG:lh1_done=1; CONSUME_SLOT_ON_COMPLETE` |
| Blok | Satu blok. Tanpa efek aktivitas; hanya efek di Lampiran B |
| Aturan Burnout | `blocked_by_status = Burnout`; ditunda ke hari cadangan. Bila jendela habis, fallback |
| Bila terlewat | `fb_ST-LH1` menyetel `lh1_missed`; LH2 tidak terpicu dan tidak punya fallback |

**Kenapa H25, H27, H28 dan bukan H26 atau H29:** Siang H26 adalah hari utama ST-YM1, jadi H26 dilewati supaya dua
arc tidak jatuh di hari yang sama. Malam H29 dipakai event 1466 (malam sebelum UTS). UTS sendiri H30, Selasa pagi.

---

## ADEGAN 1 — DITERIMA

*Kamar asrama. Malam.*

Grup kelas berbunyi pukul delapan lewat dua puluh, dan sesudah itu tidak berhenti.

> HAORAN (grup): "@全体成员 期中考试安排：周二上午九点，B302。请大家确认后回复收到。" *(Qīzhōng kǎoshì ānpái: zhōu'èr shàngwǔ jiǔ diǎn, B302. Qǐng dàjiā quèrèn hòu huífù shōudào. — "Jadwal ujian tengah semester: Selasa pukul sembilan pagi, B302. Mohon semua konfirmasi, lalu balas 'diterima'.")*
> HAORAN (grup): [gambar: tabel nama dan nomor kursi]
> ZHANG YUE (grup): "收到" *(Shōudào — "Diterima.")*
> WANG SIYUAN (grup): "收到"

Lalu yang lain, satu demi satu, kata yang sama turun di layar seperti orang memberi cap.

**[JIKA LP ≥ @lp_tier1]**
> Aku membaca pengumumannya sampai habis tanpa aplikasi terjemahan, dan jempolku sudah di atas 收 ketika aku berhenti di angka terakhir.

**[SELAIN ITU]**
> Aplikasi terjemahan memberiku kalimat utuhnya. Aku sudah menyalin 收到 untuk kutempel, dan berhenti di angka terakhir.

B302.

Aku membuka galeri. Minggu ini ada kertas baru di pintu ruang kuliah, dan aku memotretnya, karena sekarang aku memotret semua kertas yang ditempel di pintu.

> 期中考试 · 周二 09:00 · A302

Aku memperbesar foto itu, lalu memperbesar gambar dari Haoran. Di pojok kanan atas tabelnya ada tulisan kecil, abu-abu, yang tidak akan dilihat orang yang hanya mencari namanya sendiri: 2025–2026.

Sekarang sudah 2026–2027.

Dua puluh tiga orang sudah menjawab 收到. Dua puluh empat.

### ▸ PILIHAN 1 — Dua Puluh Empat Orang

**A. [Lugas, di grup: kirim foto pintunya. "教室是 A302。这个是去年的。"]**
> *(Jiàoshì shì A302. Zhège shì qùnián de. — "Ruangannya A302. Yang ini punya tahun lalu.")*
>
> Barisan 收到 itu putus. Selama satu menit tidak ada yang menulis apa pun, dan aku bisa melihat bahwa ada dua belas orang yang sedang membaca.
> ZHANG YUE (grup): "又是去年的？😂" *(Yòu shì qùnián de? — "Tahun lalu lagi?")*
> Empat stiker tertawa muncul di bawahnya. Tidak ada yang jahat. Dari Haoran tidak ada apa-apa.
> `flag: lh1_koreksi_grup`
> `efek: Guanxi(102) −1`

**B. [Pribadi, ke Haoran: "Hey. I think the list is last year's. The door says A302."]**
> Aku melampirkan fotonya. Terkirim. Satu tanda centang.
> Dua puluh sembilan orang. Tiga puluh. Centangnya tetap satu.
> `flag: lh1_pribadi`
> `efek: Guanxi(102) +1; CE +1`

**C. [Bertanya di grup: "请问是 A302 还是 B302？门口贴的好像是 A302。"]**
> *(Qǐngwèn shì A302 háishi B302? Ménkǒu tiē de hǎoxiàng shì A302. — "Maaf, A302 atau B302 ya? Yang ditempel di pintu sepertinya A302.")*
>
> Aku membacanya tiga kali sebelum mengirim. Tidak ada kata "salah" di dalamnya.
> ZHANG YUE (grup): "诶？" *(Éi? — "Eh?")*
> ZHANG YUE (grup): "等浩然确认吧" *(Děng Hàorán quèrèn ba — "Tunggu konfirmasi Haoran saja.")*
> Jadi semua orang menunggu Haoran.
> `flag: lh1_tanya_grup`
> `efek: Guanxi(102) +1; LP +1`

**D. [Tulis "收到" seperti yang lain. Pasti ada yang sadar.]**
> 收到.
> Kataku masuk ke barisan dan langsung terdorong ke atas oleh kata yang sama milik orang lain.
> `flag: lh1_diam`

### ⤷ GABUNG

Pesan pribadi masuk. Bukan dari Haoran.

**[JIKA `lh1_koreksi_grup`]**
> WANG SIYUAN (Tongxin): "你直接说了啊。" *(Nǐ zhíjiē shuō le a. — "Kamu langsung bilang, ya.")*
> WANG SIYUAN (Tongxin): "我也看到了。没敢说。" *(Wǒ yě kàndào le. Méi gǎn shuō. — "Aku juga lihat. Nggak berani bilang.")*

**[SELAIN ITU]**
> WANG SIYUAN (Tongxin): "教室不对吧？" *(Jiàoshì bú duì ba? — "Ruangannya salah, kan?")*
> WANG SIYUAN (Tongxin): "你跟浩然熟，你跟他说一声？" *(Nǐ gēn Hàorán shú, nǐ gēn tā shuō yì shēng? — "Kamu kan dekat sama Haoran. Kamu yang bilang?")*

Jadi sudah ada dua orang yang tahu. Mungkin lebih. Mungkin separuh dari yang menulis 收到.

Aku menelepon Haoran. Suara perempuan yang sopan memberitahuku bahwa nomor itu sedang tidak aktif.

Dia pernah bilang dia biasanya di lab sesudah pukul lima. Aku mengambil jaket.

---

## ADEGAN 2 — UJUNG KABEL

*Ruang lab, lantai dua gedung IT. Pukul sembilan lewat.*

Ruangannya terang dan berbau kopi. Seorang adik tingkat berkacamata duduk di meja dekat pintu dengan headphone di leher. Di ujung sana Haoran menghadap dua layar, punggungnya bulat, bergumam kepada sesuatu yang belum mau jalan.

Tepi monitornya penuh kertas tempel. Kuning, merah muda, hijau. *Slide-nya Lin. Printer lt. 3. Kunci Pak Wu. Balikin payung siapa??* Tidak satu pun tulisan itu untuk dirinya sendiri.

HAORAN: "Devano! Dude. Did you see? I posted the exam thing. Like, *days* early." Dia menunjuk dirinya sendiri dengan dua ibu jari. "I remembered."

Ponselnya ada di sebelah papan ketik, layarnya hitam, tersambung ke kabel pengisi daya. Aku mengikuti kabel itu dengan mata. Turun dari meja, melewati kakinya, melingkar satu kali di lantai.

Ujungnya tidak tersambung ke mana-mana.

### ▸ PILIHAN 2 — Dua Ibu Jari

**A. [Tidak berkata apa-apa. Letakkan ponselku di depannya, fotonya terbuka]**
> Dia melihat foto pintu itu dengan ramah, menunggu bagian yang menarik.
> HAORAN: "Yeah, that's the..."
> Matanya pindah ke layarnya sendiri. Kembali ke ponselku.
> HAORAN: "...That's an A."
> `flag: lh1_tunjuk_foto`
> `efek: Guanxi(102) +2`

**B. ["You posted the wrong room. Again."]**
> Adik tingkat di dekat pintu mengangkat kepala, lalu menurunkannya lagi dengan sangat hati-hati.
> HAORAN: "Haha. What? No." Tawanya keluar sebelum dia selesai mendengar. "Wait. What do you mean, again?"
> Aku menyesali kata yang terakhir itu. Dia sudah memeriksanya sendiri di layar, dan telinganya sudah merah.
> `flag: lh1_tegur_keras`
> `efek: Guanxi(102) −1`

**C. ["Can I borrow you for a sec? Outside."]**
> **[JIKA `d8_hr_kancing_pelan` atau `d8_hr_kancing_keras`]**
> > HAORAN: "Oh no. Is it my shirt again?" Dia sudah menunduk memeriksa kancingnya sambil berjalan.
> Di koridor aku menunjukkan fotonya. Mesin penjual minuman berdengung di antara kami.
> HAORAN: "A302," bacanya. Lalu, jauh lebih pelan, "Oh, you're kidding me."
> Dia melirik ke pintu lab yang tertutup, ke arah adik tingkat itu, lalu ke aku. Bahunya turun sedikit.
> `flag: lh1_ajak_keluar`
> `efek: Guanxi(102) +2`

### ⤷ GABUNG

Dia meraih ponselnya dan menekan tombolnya. Menekan lagi, lebih lama.

HAORAN: "It's been charging since four."

Aku memungut ujung kabel itu dari lantai dan mengangkatnya supaya dia bisa melihat.

Dia memandangi ujung kabel itu cukup lama, seperti memandangi baris kode yang ditulis orang lain dengan namanya.

HAORAN: "Huh."

---

## ADEGAN 3 — ENAM PULUH TIGA PESAN

*Ruang lab.*

Butuh tiga menit sampai ponselnya punya cukup daya untuk menyala. Begitu menyala, benda itu bergetar tanpa jeda, bergeser sendiri di atas meja, sedikit demi sedikit, sampai jatuh dari tepinya. Haoran menangkapnya dengan lutut.

Enam puluh tiga pesan. Dia menggulir.

**[JIKA `lh1_koreksi_grup`]**
> Dia sampai di fotoku. Lalu di pesan sesudahnya. Lalu di empat stiker.
> HAORAN: "Oh. You said it in there."
> AKU: "Yeah."
> HAORAN: "No, it's fine. It's faster." Dia mengangguk beberapa kali. "It's honestly faster."

**[JIKA `lh1_pribadi`]**
> Dia sampai di chat kami. Satu foto, satu kalimat, pukul 20.31.
> HAORAN: "You texted me first."
> AKU: "You didn't answer."
> HAORAN: "You texted me *first*," katanya lagi, seolah aku yang tidak mengerti.

**[JIKA `lh1_tanya_grup`]**
> Dia membaca pertanyaanku di grup dengan bibir bergerak.
> HAORAN: "请问…… 好像……" *(Qǐngwèn… hǎoxiàng… — "Maaf… sepertinya…")* Dia menoleh. "Dude. You wrote that so nobody would know."
> AKU: "I wrote it because I wasn't sure."
> HAORAN: "You had a *photo*."

**[JIKA `lh1_diam`]**
> Dia menggulir sampai ke barisan itu, dan berhenti di satu nama yang ditulis dengan huruf Latin. 收到.
> Dia tidak mengatakan apa-apa tentang itu. Aku juga tidak.

HAORAN: "Forty people. If they'd gone to B302. On *Tuesday*." Dia sudah mengetik. "Okay. Okay, okay."

Aku melihat pesannya memanjang di layar. Satu paragraf. Dua. *Aku benar-benar minta maaf kepada semuanya, ini sepenuhnya salahku, aku seharusnya memeriksa.* Di paragraf ketiga dia mulai menawarkan kopi. Untuk semua orang.

### ▸ PILIHAN 3 — Paragraf Ketiga

**A. ["Just the room, man. One line."]**
> Jarinya berhenti.
> HAORAN: "That's rude, though."
> AKU: "It's forty people trying to find a room."
> Dia menghapus paragraf ketiga. Lalu yang kedua, lebih lambat. Yang pertama dia pandangi dulu.
> > HAORAN (grup): "更正：A302，以门口通知为准。" *(Gēngzhèng: A302, yǐ ménkǒu tōngzhī wéi zhǔn. — "Koreksi: A302, sesuai pengumuman di pintu.")*
> `flag: lh1_satu_baris`
> `efek: Guanxi(102) +2`

**B. ["Say we checked it. Both of us."]**
> HAORAN: "But you found it."
> AKU: "So put that."
> Dia berpikir. Lalu menghapus semuanya dan menulis dua baris.
> > HAORAN (grup): "更正：A302，以门口通知为准。" *(Gēngzhèng: A302, yǐ ménkǒu tōngzhī wéi zhǔn. — "Koreksi: A302, sesuai pengumuman di pintu.")*
> > HAORAN (grup): "感谢 Devano 核对。" *(Gǎnxiè Devano héduì. — "Terima kasih kepada Devano yang memeriksa.")*
> Dia menambahkan nama orang lain semudah menambahkan titik. Kata maafnya dia simpan di catatan, "just in case".
> `flag: lh1_nama_devano`
> `efek: Guanxi(102) +1; CE +1`

**C. [Biarkan dia mengirim semuanya]**
> Tiga paragraf itu terkirim. Di layarku pesannya memenuhi dua layar penuh, dan nomor ruangannya ada di baris kesebelas.
> ZHANG YUE (grup): "所以是哪个教室？" *(Suǒyǐ shì nǎge jiàoshì? — "Jadi ruangannya yang mana?")*
> Dia mengirim nomornya sekali lagi, sendirian. Sesudah itu seseorang memesan es Americano ukuran besar.
> `flag: lh1_maaf_panjang`

### ⤷ GABUNG

> WANG SIYUAN (grup): "收到"

Lalu barisan itu mulai lagi dari awal. 收到. 收到. 收到. Tidak ada yang menyebut B302. Dalam lima menit pengumuman yang salah itu sudah terdorong ke atas sampai harus dicari.

**[JIKA `lh1_koreksi_grup`]**
> Di tengah barisan itu muncul satu tulisan abu-abu kecil.
> > 张悦撤回了一条消息
> > *(Zhāng Yuè chèhuí le yì tiáo xiāoxi — "Zhang Yue menarik satu pesan.")*
> HAORAN: "Aw," katanya. "She didn't have to do that."
> Aku melihat pesanku sendiri di atasnya. Fotonya, kalimatnya, *punya tahun lalu*. Batas waktu untuk menariknya sudah lewat.

---

## ADEGAN 4 — AKU TIDAK TAHAN SEPI

*Ruang lab. Menjelang pukul sebelas.*

Adik tingkat itu pulang. Dia mengucapkan selamat malam kepada Haoran, menitipkan satu pertanyaan, dan Haoran menuliskannya di kertas tempel hijau.

AKU: "Why do you even run the group?"

Dia menggulung kabel, membukanya lagi, memeriksa ujungnya.

HAORAN: "First week. Laoshi asks who wants to do it. And nobody says anything." Dia mengangkat bahu. "Like, *nobody*. It got so quiet. I can't do quiet."

AKU: "So you said yes."

HAORAN: "I said yes to make it stop."

Dia mengatakannya sambil tertawa, dan tawanya selesai sedikit sesudah lucunya.

**[JIKA `e1401_bantah_grup`]**
> HAORAN: "You know the template thing? When you told Laoshi in front of everybody?" Dia menggaruk lehernya. "I fixed the pin that night. Then I checked every other pin. Took me till three."
> AKU: "I didn't know that."
> HAORAN: "Yeah, no, I didn't say."

**[JIKA `e1401_iyakan_privat` atau `e1401_diam_perbaiki`]**
> HAORAN: "The template thing. You just fixed yours, right? You didn't say it was my file."
> AKU: "It didn't seem important."
> HAORAN: "I only found out 'cause the new one had a different name on it." Dia mengangguk pada dirinya sendiri. "I noticed, though."

**[JIKA `e1401_lewat_haoran`]**
> HAORAN: "You did this last time, too. The template. You asked me before you asked anybody."
> AKU: "It was your file."
> HAORAN: "Yeah. That's not usually what people do with that."

Di luar jendela lampu-lampu koridor mati bergantian. Dia mencabut satu kertas tempel kuning yang kosong, menulis sesuatu, lalu tidak menempelkannya. Dia menggesernya di atas meja ke arahku dengan satu jari.

Di situ tertulis: *ask D before posting?*

HAORAN: "Like, two minutes. Before I send stuff to forty people. If that's... you can totally say no."

**[JIKA `ms2_haoran_cek`]**
> AKU: "You did two minutes for me already."
> HAORAN: "That was figure numbers."
> AKU: "Two minutes is two minutes."

AKU: "Okay."

Dia menempelkannya di tepi monitor, di antara payung siapa dan kunci Pak Wu. Lalu mencabutnya lagi dan memindahkannya ke atas, sendirian, di tempat yang tidak tertutup apa-apa.

Waktu aku sampai di asrama, ponselku bergetar.

> HAORAN (Tongxin): "quick check. is tuesday the 13th"
> AKU (Tongxin): "Yes."
> HAORAN (Tongxin): "ok good. thats the exam right"

`flag: lh1_done`

---

## FALLBACK — `fb_ST-LH1` (jika H25, H27, dan H28 lewat tanpa memenuhi syarat)

*Ruang kuliah. H29. Satu paragraf.*

Pengumuman ujiannya salah ruangan selama hampir satu hari penuh. Aku melihatnya di malam pertama, punya fotonya, dan ikut menulis 收到. Pagi ini Xiang Bai sendiri yang membetulkannya di grup, dengan satu baris dan tanpa nama. Haoran membalas dengan tiga paragraf. Dua baris di depanku, punggungnya bulat, dan dia menoleh ke setiap orang yang lewat sambil berkata "sorry, sorry, my bad" dengan senyum yang sama, termasuk kepadaku. Aku bilang tidak apa-apa. Dia bilang terima kasih. Kancing kemejanya meleset satu lubang, dan itu juga tidak kukatakan.

`flag: lh1_missed` *(tanpa `lh1_done`; LH2 tidak terpicu)*
`efek: tidak ada`

---

## LAMPIRAN A — DAFTAR FLAG

| Flag | Disetel di | Dibaca oleh |
|---|---|---|
| `lh1_done` | Akhir event | Gate ST-LH2; `MS3_JALUR`; `MS5_INIT`; status arc (`EndingRules`), semuanya sudah ada di kode |
| `lh1_missed` | Fallback | Status arc; LH2 tertutup |
| `lh1_koreksi_grup` / `lh1_pribadi` / `lh1_tanya_grup` / `lh1_diam` | Pilihan 1 A / B / C / D | Adegan 1 (pesan Wang Siyuan), Adegan 3; ST-LH2 (satu baris untuk `lh1_pribadi`) |
| `lh1_tunjuk_foto` / `lh1_tegur_keras` / `lh1_ajak_keluar` | Pilihan 2 A / B / C | Epilog (opsional) |
| `lh1_satu_baris` / `lh1_nama_devano` / `lh1_maaf_panjang` | Pilihan 3 A / B / C | ST-LH2 (Pilihan 2, satu baris untuk `lh1_satu_baris`) |

**Dibaca dari event lain (hanya varian teks):** `e1401_bantah_grup`, `e1401_iyakan_privat`, `e1401_diam_perbaiki`,
`e1401_lewat_haoran` (bila semuanya kosong, Adegan 4 langsung ke kertas tempel), `d8_hr_kancing_pelan`,
`d8_hr_kancing_keras`, `ms2_haoran_cek`, LP.

**Eksklusif:** keempat flag Pilihan 1; ketiga flag Pilihan 2; ketiga flag Pilihan 3.

---

## LAMPIRAN B — EFEK

| Titik | Δ Guanxi(Li Haoran) |
|---|---|
| Pilihan 1 A / B / C / D | −1 / +1 / +1 / 0. B juga CE +1, C juga LP +1 |
| Pilihan 2 A / B / C | +2 / −1 / +2 |
| Pilihan 3 A / B / C | +2 / +1 / 0. B juga CE +1 |

**Rentang total:** −2 s.d. +5, sama dengan YM1, YM2, dan EA2. Tanpa stat lain di luar tabel, tanpa `tbl_promises`, dan tanpa
`response_code` Q10 (kode itu khusus untuk Laoshi). Kunci config baru: `lh1_min_gx` = 30 (tabel gate bible §4).

**Kenapa Pilihan 1 D tidak dihukum:** ikut menulis 收到 adalah yang dilakukan hampir semua orang, termasuk Wang
Siyuan yang juga tahu. Biayanya ada di Adegan 3, bukan di angka.

---

## LAMPIRAN C — CATATAN BUDAYA YANG PERLU DIVALIDASI

| Elemen | Klaim | Status |
|---|---|---|
| Rantai 收到 di grup kelas | Mahasiswa membalas pengumuman dengan "diterima" satu per satu | Umum dikenal; konfirmasi ke responden |
| Orang yang tahu ada kesalahan memilih memberi tahu secara pribadi atau diam | Sejalan dengan Q10 dan Q11, tapi respondennya mahasiswa Indonesia | Jangan ditulis di laporan sebagai perilaku mahasiswa Tiongkok |
| 撤回 (*chèhuí*), pesan yang ditarik meninggalkan jejak | Fitur umum aplikasi chat; ada batas waktu | Tongxin fiktif, jadi aturannya bebas |
| 更正 / 以……为准 | Bentuk koreksi resmi yang singkat | Cek penutur asli |
| 没敢说 (*méi gǎn shuō*) | "Tidak berani bilang", ragam percakapan | Cek penutur asli |
| Mahasiswa yang mengurus grup kelas | Sama dengan catatan `ev1130` (班长 atau asisten lab) | Masih terbuka di `ev1130` |

---

## LAMPIRAN D — KASUS UJI (BVA)

| No | Input | Hasil yang diharapkan |
|---|---|---|
| T1 | `GX:102 = 29` vs `30` pada H25 Malam | Tidak terpicu vs terpicu |
| T2 | `RUMOR = 1` vs `2` | Terpicu vs tidak |
| T3 | `LN:102 = 39` vs `40` | Terpicu vs tidak |
| T4 | `MH = 14` vs `15` | Tidak terpicu vs terpicu |
| T5 | H24, H25, H26, H27, H28, H29 Malam | Hanya H25, H27, H28 |
| T6 | H25 Siang | Tidak terpicu |
| T7 | `KNOWN:102` tidak terpenuhi | LH1 tidak terpicu; fallback juga tidak |
| T8 | EA2 (1511, cadangan Malam) dan LH1 memenuhi syarat di H25 | Prioritas sama; ID lebih kecil menang (EA2). LH1 maju ke H27 |
| T9 | YM1 di H28 Siang dan LH1 di H28 Malam | Keduanya bisa jatuh di hari yang sama; engine tidak mencegahnya (Lampiran E, S3) |
| T10 | Burnout pada H25 | Ditunda ke H27 |
| T11 | Pilihan 1 A / B / C / D | Varian Adegan 3 yang sesuai; baris "Zhang Yue menarik satu pesan" hanya pada A |
| T12 | Tidak ada flag `e1401_*` | Adegan 4 langsung ke kertas tempel; alur utuh |
| T13 | Semua kombinasi pilihan (36) | Total di antara −2 dan +5 |
| T14 | LH1 selesai, lalu `MS3_JALUR` | `ms3_ada_lh = 1`; `ms3_n_beat` bertambah satu |
| T15 | Jendela habis | Fallback H29; `lh1_missed`; LH2 tidak terpicu |

---

## LAMPIRAN E — KEPUTUSAN DIO

| # | Hal | Default |
|---|---|---|
| S1 | ID dan node | Alias `1540`, fallback `1545`; node 18300–18499. Masih di dalam rentang Character Arc (`1530–1549`) yang sudah dikenal kode |
| S2 | Isi beat | Bible §4: "koreksi publik, pemain memilih cara menanggapi". Di sini Devano yang memegang koreksi, bukan yang dikoreksi, supaya tidak mengulang pintu 1401 |
| S3 | Dua arc di hari yang sama | Engine hanya mencegah arc berbagi hari dengan main story. Default: diterima. H26 dilewati supaya kasus yang paling mungkin tidak terjadi |
| S4 | Bahasa Haoran | Inggris santai, sesuai `ev1130` |
| S5 | Kesalahan Haoran lagi-lagi "punya tahun lalu" | Disengaja; satu pola dengan `模板_2025.docx` di 1401 |
| S6 | 1466 (H29 Malam) | "Wait. Exam's TOMORROW?" tetap cocok: dia mengurus jadwalnya, tapi tidak menghitung harinya. Baris terakhir LH1 menanam itu |

---

## LAMPIRAN F — CALLBACK UNTUK BEAT BERIKUTNYA

| Sasaran | Flag | Isi |
|---|---|---|
| ST-LH2 | `lh1_pribadi`, `lh1_satu_baris` | Satu baris masing-masing |
| ST-LH2 | `lh1_done` | Kertas tempel *ask D before posting?* masih di tempatnya |
| ST-MS3 | `lh1_done` | Sudah ditulis. Haoran yang menutup jendela terminalnya di MS3 dibayar di LH2 |
| ST-MS5A | `lh1_done` | Sudah ditulis ("Read the room.") |
