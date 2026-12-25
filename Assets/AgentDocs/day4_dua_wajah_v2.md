# HARI 4 — DUA WAJAH (v2)

*Perubahan dari v1, berdasarkan sheet "Daftar Aktivitas & Parameter Stat" dan simulasi Hari 1–4:*
- *Gerbang stat diturunkan ke angka yang bisa dicapai: LP ≥ 10 (sebelumnya 30), CE ≥ 15 (sebelumnya 25).*
- *Jalur Mandarin ditulis ulang ke level HSK 0 ("Mandarin seadanya"): Devano hanya memakai kalimat hafalan, dan kalimat panjang Yang Mei tetap dalam bahasa Inggris.*
- *Angka efek diperkecil mengikuti patokan sheet (makan bersama = Guanxi +10, SO-02 = CE +1). Guanxi awal Yang Mei 10.*
- *Aturan baru untuk status Burnout, dan varian sapaan Edelweiss untuk pemain yang sudah chat via Tongxin.*

**Konvensi naskah** (lanjutan dari Hari 0)
- Teks biasa = narasi / monolog batin Devano
- `NAMA:` = baris dialog
- `*(…)*` setelah baris Mandarin = subtitle untuk pemain (pinyin + terjemahan)
- Baris Yang Mei dalam bahasa Inggris ditulis apa adanya. Bahasa Inggrisnya rapi dan agak formal, seperti bahasa Inggris yang dipelajari dengan tekun, bukan dari pergaulan
- Baris Devano tanpa aksara Mandarin diucapkan dalam bahasa yang paling masuk akal untuk lawan bicaranya: bahasa Indonesia ke Edelweiss, bahasa Inggris ke Yang Mei
- `(…)` di dalam cabang = narasi pendek khusus cabang itu
- **▸ PILIHAN** = titik pilihan pemain
- **[JIKA …]** = blok yang hanya tampil bila syarat stat/flag terpenuhi
- **⤷ GABUNG** = semua cabang kembali ke alur utama
- `flag:` = penanda untuk callback
- `efek:` = perubahan stat / Guanxi

**Singkatan stat:** LP = Language Proficiency, CE = Cultural Etiquette, MH = Mental Health, DS = days_since_last_interact

---

## METADATA EVENT

| Field | Nilai |
|---|---|
| Trigger | `current_day = 4` (Kamis) AND transisi blok `Siang → Malam`, setelah Praktikum Lab wajib |
| Tipe | Forced event (mode jadwal → mode VN) |
| Lokasi | Jalan depan minimarket, dekat Gedung C |
| NPC | Edelweiss, Yang Mei |
| Saat event mulai | INSERT baris `tbl_npc_relations` untuk Yang Mei (`guanxi_score = 10`, `loneliness_meter = 0`, `days_since_last_interact = 0`). Nilai awal 10 mengikuti sheet Stat |
| Saat event mulai | Edelweiss: `days_since_last_interact = 0`, reset decay |
| Gerbang bahasa | `LP ≥ 10` → Jalur Mandarin Seadanya · `LP < 10` → Jalur Inggris |
| Gerbang persepsi | `CE ≥ 15` → baris pengamatan tambahan + opsi ekstra terbuka |
| Aturan Burnout | Burnout menghapus slot aktivitas, bukan event cerita. Jika status Burnout aktif di Hari 4, event **ditunda** ke transisi Siang → Malam pertama setelah Burnout berakhir, dan flag `d4_ditunda` dipasang |
| Setelah event | Kembali ke mode jadwal, blok Malam |

**Dasar angka gerbang (simulasi Hari 1–4 dengan aturan sheet: MH awal 70, LP 5, CE 10, pengali culture shock ×1,47):**

| Strategi pemain | LP | CE | MH saat event |
|---|---|---|---|
| Kejar bahasa | 15 | 10 | 0 (burnout) |
| Seimbang | 12,5 | 10 | 0 (burnout) |
| Sosial | 7 | 20 | 57 |
| Campuran | 10,5 | 12,5 | 27 |

LP ≥ 10 bisa dicapai dengan dua sesi kosakata penuh. CE ≥ 15 butuh minimal satu aktivitas makan bersama. *Kalau pengali minggu pertama nanti dilunakkan, kedua ambang bisa dinaikkan lagi.*

---

## ADEGAN 1 — JALAN PULANG

**[JIKA bukan `d4_ditunda`]**
> Langit sudah berwarna oranye kotor waktu aku keluar dari gedung lab. Jari tengahku berdenyut di balik plester baru. Pintu lab tadi siang menutup sendiri tepat saat tanganku masih di kusennya. Tiga orang di ruangan itu, dan pintunya memilih jariku.

**[JIKA `d4_ditunda`]**
> Kemarin aku tidak keluar kamar sama sekali. Tubuhku menolak bangun, dan aku tidak punya cukup tenaga untuk membantahnya. Sore ini aku memaksakan diri keluar membeli makan. Jari tengahku berdenyut di balik plester baru. Laci meja asrama menjepitnya tadi pagi, waktu aku mencari sesuatu yang bisa dimakan.

**[JIKA MH < 40]**
> Kepalaku terasa seperti diisi kapas basah. Aku lupa rasanya bangun tanpa alarm. Aku berjalan mengikuti kaki, bukan arah.

**[JIKA MH ≥ 40]**
> Capek, tapi jenis capek yang wajar. Jenis capek yang hilang setelah mie instan dan tidur delapan jam.

Lampu minimarket di depan Gedung C sudah menyala. Dari kejauhan aku melihat dua orang keluar dari pintunya.

Yang satu kukenali dari kuncir dua bergelombangnya, dan dari cara jalannya yang selalu sedikit terlalu cepat. Dia menenteng dua kantong belanja yang kelihatan terlalu berat untuk tangannya.

Yang satu lagi lebih tinggi. Rambut merah yang diikat tinggi, pita putih besar, punggung tegak seperti sedang difoto meski tidak ada yang memotret. Di bahunya ada tas kanvas besar, jenis yang dipakai untuk membawa papan lukis.

Komposisinya bagus. Dua siluet di depan lampu putih minimarket, satu bergerak, satu diam. Aku tidak mengangkat kamera. Belum sempat.

Edelweiss melihatku duluan.

---

## ADEGAN 2 — EDELWEISS MENYAPA

**[JIKA flag `d0_tolak_canda`]**
> EDELWEISS: "Eh! Pak Apoteker!"

**[JIKA flag `d0_sapa_formal`, dan bukan `d0_tolak_canda`]**
> EDELWEISS: (memasang suara berat yang dibuat-buat) "Devano Baskara Pratama, peserta program pertukaran!"

**[SELAIN ITU]**
> EDELWEISS: "DEVANO!"

Dia setengah berlari ke arahku, lalu berhenti, berbalik, dan menyerahkan dua kantong belanjanya ke gadis berambut merah itu tanpa bertanya. Gadis itu menerimanya begitu saja, seperti sudah ratusan kali terjadi.

Waktu menjemputku dulu, dia tidak seperti ini. Hari itu dia ramah dengan hati-hati. Sekarang dia ramah seperti orang yang sedang di rumah sendiri.

**[JIKA DS(Edelweiss) < 4 sebelum event, artinya pemain sempat menyapa lewat Tongxin]**
> EDELWEISS: "Akhirnya ketemu juga! Chat doang nggak cukup, tahu. Mukamu aja aku udah lupa."

**[JIKA DS(Edelweiss) ≥ 4, artinya pemain tidak pernah menyapa]**
> EDELWEISS: "Kamu ke mana aja? Nggak kelihatan, chat juga nggak. Kukira kamu udah pulang ke Indonesia!"

**[JIKA flag `d0_excited_antusias`]**
> EDELWEISS: "Katanya punya daftar tempat foto. Udah berapa yang dicoret?"

### ▸ PILIHAN 1 — Beberapa Hari Ini

**A. [Jujur]** "Kelas. Tiap hari kelas, pulang, tidur."
> EDELWEISS: "Ih, kayak mahasiswa beneran."
> (Dia menepuk bahuku dua kali, seperti guru TK memuji muridnya.)
> `flag: d4_sapa_jujur`

**B. [Bercanda]** "Nyari spot foto sendiri. Soalnya ada yang janji mau nunjukin, tapi nggak muncul-muncul."
> EDELWEISS: "Heh! Aku yang nggak muncul? Kamu yang nggak pernah keluar kamar!"
> (Dia menunjuk dadaku dengan telunjuk. Nada bossy-nya keluar penuh, dan kali ini dia tidak menariknya kembali.)
> `flag: d4_sapa_canda`

**C. [Balik bertanya]** "Kamu sendiri ke mana aja?"
> EDELWEISS: "Deadline. Tiga. Barengan."
> (Untuk sedetik bahunya turun, dan aku melihat lingkar tipis di bawah matanya. Lalu dia mengangkat dagu lagi.)
> EDELWEISS: "Tapi udah beres semua dong!"
> `flag: d4_sapa_tanya`

`efek (semua opsi): Guanxi(Edelweiss) +5`

### ⤷ GABUNG

Di belakangnya, gadis berambut merah itu masih memegang dua kantong belanja dan tas kanvasnya sendiri, menunggu dengan sabar. Edelweiss sepertinya baru ingat dia ada.

---

## ADEGAN 3 — PERKENALAN

Edelweiss menarik lengan gadis itu sampai dia berdiri di sebelahnya.

EDELWEISS: "他就是我说的那个印尼交换生。" *(Tā jiù shì wǒ shuō de nàge Yìnní jiāohuànshēng. — "Ini exchange student Indonesia yang kuceritain.")*

Lalu dia berbalik padaku, dan suaranya naik satu oktaf.

EDELWEISS: "Dev, ini Yang Mei! Sahabatku. Ranking satu angkatan, tiap semester. Jago piano, jago viola, jago masak, jago lari, jago melukis juga! Bahasa Inggrisnya lancar banget, kayak orang bule. Pokoknya kalau ada lomba apa pun di kampus, tanya dia aja."

Gadis itu tersenyum. Senyum yang rapi, tenang, seperti sudah diatur sebelum keluar rumah.

**[JIKA CE ≥ 15]**
> Tapi bahunya naik sedikit setiap kali Edelweiss menyebut kata "jago". Tangannya mengeratkan pegangan di tali tas kanvas. Dia tersenyum seperti orang yang sedang menunggu sesuatu cepat selesai.

**[JIKA CE < 15]**
> Sempurna, persis seperti kata Edelweiss. Sulit membayangkan orang seperti dia pernah salah tingkah.

### ▸ PILIHAN 2 — Pujian untuk Yang Mei ★

**A. [Kagum]** "Serius ranking satu tiap semester? Keren banget!"
> **[JIKA LP ≥ 10]** (Aku menambahkan satu-satunya pujian Mandarin yang kuhafal dari aplikasi:) "好厉害！" *(Hǎo lìhai! — "Hebat!")*
> (Senyum Yang Mei bertahan, tapi jadi sedikit lebih kaku di ujungnya. Dia menggeleng cepat.)
> YANG MEI: "没有没有。" *(Méiyǒu méiyǒu. — "Nggak, nggak.")* "She is exaggerating. Really."
> EDELWEISS: "Nggak lebay! Dia juga pernah—"
> (Yang Mei menaruh tangan di lengan Edelweiss. Pelan, tapi cukup. Edelweiss berhenti.)
> `efek: Guanxi(Yang Mei) −2`
> `flag: d4_puji_kagum`

**B. [Bercanda ke Edelweiss]** "Kamu ngenalin dia kayak lagi jualan."
> EDELWEISS: "Apaan sih!"
> (Dia memukul lenganku, lalu menoleh ke Yang Mei dan menerjemahkan dengan nada protes:)
> EDELWEISS: "他说我像在卖东西！" *(Tā shuō wǒ xiàng zài mài dōngxi! — "Katanya aku kayak lagi jualan!")*
> (Yang Mei menutup mulut dengan punggung tangan. Matanya menyipit. Dia menahan tawa, dan untuk sesaat bahunya turun.)
> `efek: Guanxi(Yang Mei) +4`
> `flag: d4_puji_canda`

**C. [Netral]** Langsung memperkenalkan diri.
> **[JIKA LP ≥ 10]** "你好，我叫 Devano。" *(Nǐ hǎo, wǒ jiào Devano. — "Halo, namaku Devano.")*
> (Kalimat pertama di aplikasiku. Aku sudah mengulangnya sampai bosan di kamar.)
> **[JIKA LP < 10]** "Hi. I'm Devano."
> (Yang Mei mengangguk sopan. Tangannya di tali tas sedikit mengendur.)
> **[JIKA LP ≥ 10]** YANG MEI: "你好！" *(Nǐ hǎo! — "Halo!")*
> **[JIKA LP < 10]** YANG MEI: "Nice to meet you, Devano."
> `efek: Guanxi(Yang Mei) +1, CE +1`
> `flag: d4_puji_netral`

**D. [Mengalihkan ke minatnya] [HANYA JIKA CE ≥ 15]** Tunjuk tas kanvasnya. "Do you paint?"
> **[JIKA LP ≥ 10]** (Kata Mandarin untuk *melukis* belum ada di daftar hafalanku, jadi aku memakai bahasa Inggris.)
> (Mata Yang Mei bergerak ke tasnya sendiri, lalu kembali padaku. Ada yang berubah di wajahnya. Senyumnya tidak lagi diatur.)
> YANG MEI: "Yes. I just came back from the studio."
> `efek: Guanxi(Yang Mei) +3, CE +1`
> `flag: d4_puji_alih`

### ⤷ GABUNG

---

## ADEGAN 4 — NAMA

Yang Mei memindahkan kantong belanja ke satu tangan dan mengulurkan tangan yang lain.

**[JIKA LP ≥ 10]**
> YANG MEI: "你好。我……叫……杨梅。" *(Nǐ hǎo. Wǒ… jiào… Yáng Méi. — "Halo. Namaku… Yang Mei.")*
>
> Dia mengucapkannya pelan, dengan jeda di antara kata. Kata-kata itu ada di halaman pertama aplikasiku, dan aku menangkap semuanya.
>
> Baru untuk kalimat berikutnya dia pindah ke bahasa Inggris.
>
> YANG MEI: "Like the fruit, *yangmei*. Chinese bayberry."
>
> Kata Edelweiss tadi, bahasa Inggrisnya lancar. Dia bisa saja memakai bahasa Inggris sejak awal. Tapi kalimat pertama sengaja dia berikan dalam Mandarin yang bisa kupahami, lalu dia menungguku.

**[JIKA LP < 10]**
> YANG MEI: "Hi. I'm Yang Mei. Like the fruit, *yangmei*. Chinese bayberry."
>
> Bahasa Inggrisnya rapi. Setiap kata di tempatnya, tanpa ragu, seperti sudah disusun sebelum keluar dari mulutnya. Lebih rapi dari punyaku.

EDELWEISS: "Buah merah kecil, asem-manis. Musimnya pas awal musim panas."

### ▸ PILIHAN 3 — Menanggapi Nama ★

**A. [Bercanda soal buah]**
> **[JIKA CE ≥ 15]**
> DEVANO: "So if I forget your name, I just remember the fruit?"
> (Aku mengatakannya pelan, dengan senyum. Dia sendiri yang membuka pintunya; aku cuma ikut masuk.)
> YANG MEI: "对！" *(Duì! — "Betul!")* "That is how most people remember it."
> (Dia tertawa kecil. Tawa sungguhan, bukan sopan santun.)
> `efek: Guanxi(Yang Mei) +2`
>
> **[JIKA CE < 15]**
> DEVANO: "Like a fruit? That's a funny name."
> (Tawaku keluar sedikit lebih panjang dari yang seharusnya. Aku tidak bermaksud apa-apa.)
> YANG MEI: "…Yes. People say that a lot."
> (Senyumnya tetap di tempat, tapi suaranya datar. Edelweiss melirikku sekilas.)
> `efek: Guanxi(Yang Mei) −2`
>
> `flag: d4_nama_canda`

**B. [Tanya artinya]** "Why did your parents choose that name?"
> (Yang Mei kelihatan sedikit kaget ditanya. Lalu wajahnya melunak.)
> **[JIKA LP ≥ 10]** (Untuk cerita ini dia langsung memakai bahasa Inggris. Terlalu panjang untuk halaman pertama aplikasiku.)
> YANG MEI: "My grandmother has a yangmei tree in her yard. My father said that when I was born, it was the only thing he could think of."
> EDELWEISS: "Aku baru tahu ceritanya, lho. Dua tahun temenan."
> `efek: Guanxi(Yang Mei) +3`
> `flag: d4_nama_tanya`

**C. [Mengulang namanya]**
> **[JIKA LP ≥ 10]**
> DEVANO: "Yáng Méi."
> (Dua nada naik. Latihan nada adalah bab yang paling sering kuulang di aplikasi. Yang Mei mengangkat alis, lalu mengangguk.)
> YANG MEI: "对！很好！" *(Duì! Hěn hǎo! — "Betul! Bagus!")*
> `efek: Guanxi(Yang Mei) +2, LP +1`
>
> **[JIKA LP < 10]**
> DEVANO: "Yāng… Mèi?"
> (Edelweiss cekikikan di balik tangannya. Yang Mei tidak ikut tertawa. Dia mengulang pelan, menggambar dua garis naik di udara dengan jarinya.)
> YANG MEI: "Yáng. Méi. Both are second tone. Like you are asking a question."
> DEVANO: "Yáng… Méi."
> YANG MEI: "There you go!"
> (Yang malu di sini aku, bukan dia. Rasanya tidak terlalu buruk.)
> `efek: Guanxi(Yang Mei) +1, MH +3`
>
> `flag: d4_nama_ulang`

### ⤷ GABUNG

YANG MEI: "Devano……" (Dia mencoba namaku perlahan, seperti mencicipi sesuatu.) "De… wa… nuo?"

Edelweiss tertawa keras. Yang Mei meliriknya dengan tatapan yang jelas berarti *diam*.

---

## ADEGAN 5 — PUJIAN ★

**[JIKA LP ≥ 10]**
> Selama perkenalan tadi aku sudah memakai lebih banyak Mandarin daripada yang kupakai tiga hari terakhir digabung. Yang Mei tampaknya memperhatikan.
> YANG MEI: "你的中文很好！" *(Nǐ de Zhōngwén hěn hǎo! — "Mandarinmu bagus!")*
>
> **[JIKA CE ≥ 15]**
> > Aku baru mengucapkan tiga kalimat, dan semuanya dari halaman pertama aplikasi. Entah kenapa aku curiga semua orang asing yang bisa bilang *nǐ hǎo* pernah mendengar kalimat ini.

**[JIKA LP < 10]**
> EDELWEISS: "梅，他是摄影师哦，走到哪儿都带着相机。" *(Méi, tā shì shèyǐngshī o, zǒu dào nǎr dōu dàizhe xiàngjī. — "Mei, dia fotografer lho, bawa kamera ke mana-mana.")*
> YANG MEI: "Really? A photographer? That is amazing."

### ▸ PILIHAN 4 — Menerima Pujian ★

**A. [Berterima kasih]**
> **[JIKA LP ≥ 10]** "谢谢！" *(Xièxie! — "Makasih!")*
> **[JIKA LP < 10]** "Thanks."
> (Yang Mei mengangguk. Wajar, ringan, tidak ada yang aneh.)
> `efek: Guanxi(Yang Mei) +1, MH +3`
> `flag: d4_pujian_terima`

**B. [Merendah]**
> **[JIKA LP ≥ 10]** "哪里哪里。" *(Nǎlǐ nǎlǐ. — "Ah, nggak juga.")*
> (Ungkapan itu ada di bab "Sopan Santun" di aplikasi. Aku tidak pernah menyangka akan memakainya secepat ini.)
> (Yang Mei berkedip. Lalu tertawa, sungguhan. Edelweiss menatapku seperti aku baru saja menumbuhkan kepala kedua.)
> EDELWEISS: "Kamu ngomong kayak buku pelajaran!"
> YANG MEI: (masih tertawa) "Very polite!"
>
> **[JIKA LP < 10]** "I'm still an amateur. I just like it."
> (Yang Mei tersenyum, kali ini sampai ke matanya, dan mengangguk pelan seperti sedang menyetujui sesuatu.)
>
> `efek: Guanxi(Yang Mei) +2, CE +1`
> `flag: d4_pujian_rendah`

**C. [Bangga]**
> **[JIKA LP ≥ 10]** "对！我……每天……学。" *(Duì! Wǒ… měitiān… xué. — "Iya! Aku… tiap hari… belajar.")*
> **[JIKA LP < 10]** "Yeah, I've been shooting since junior high."
> (Yang Mei mengangguk dengan senyum sopan. Tidak ada yang salah. Tapi juga tidak ada yang terbuka.)
> `efek: Guanxi(Yang Mei) +0`
> `flag: d4_pujian_bangga`

### ⤷ GABUNG

---

## ADEGAN 6 — NAMA BARU ★ (Klimaks)

Yang Mei memiringkan kepala, memandangku seperti sedang mengukur sesuatu. Seperti pelukis yang melihat kanvas kosong.

**[JIKA LP ≥ 10]**
> YANG MEI: "中文名字……" *(Zhōngwén míngzi… — "Nama Mandarin…")*
>
> Aku menangkap *míngzi*. Nama. Dia mencari kata berikutnya, lalu menyerah dan tersenyum.
>
> YANG MEI: "Would you like a Chinese name? I could think of one for you."

**[JIKA LP < 10]**
> YANG MEI: "Would you like a Chinese name? I could think of one for you."

Di sebelahnya, Edelweiss tersenyum. Tapi ada sesuatu yang tertahan di wajahnya, seperti dia sendiri tidak menyangka tawaran itu.

### ▸ PILIHAN 5 — Ronde 1

**A. [Terima]**
> **[JIKA LP ≥ 10]** "好！谢谢！" *(Hǎo! Xièxie! — "Boleh! Makasih!")*
> **[JIKA LP < 10]** "Sure! Thank you."
> YANG MEI: "Okay. I will give it proper thought."
> `efek: Guanxi(Yang Mei) +2`
> `flag: d4_nama_terima_langsung`
> → lanjut ke **REAKSI EDELWEISS (Terima)**

**B. [Menolak sopan]**
> **[JIKA LP ≥ 10]** "不用，不用……" *(Búyòng, búyòng… — "Nggak usah, nggak usah…")* "I don't want to trouble you."
> **[JIKA LP < 10]** "Oh, no, it's okay. I don't want to trouble you."
> (Yang Mei menggeleng, seperti sudah menduga jawaban itu.)
> YANG MEI: "没事没事。" *(Méi shì méi shì. — "Nggak apa-apa.")* "It is no trouble at all. I enjoy thinking of names."
> → lanjut ke **PILIHAN 5 — Ronde 2**

### ▸ PILIHAN 5 — Ronde 2 (hanya jika menolak di Ronde 1)

**[JIKA CE ≥ 15]**
> Dia menawarkan untuk kedua kalinya. Tawaran kedua biasanya bukan basa-basi lagi.

**[JIKA CE < 15]**
> Dia menawarkan lagi. Aku masih merasa tidak enak.

**A. [Terima]**
> **[JIKA LP ≥ 10]** "那……谢谢。" *(Nà… xièxie. — "Kalau gitu… makasih.")* "Sorry for the trouble."
> **[JIKA LP < 10]** "Then… okay. Sorry for the trouble, and thank you."
> (Yang Mei tersenyum, puas, seperti satu langkah dalam sebuah tarian yang baru saja diselesaikan dengan benar.)
> YANG MEI: "好！" *(Hǎo! — "Sip!")*
> `efek: Guanxi(Yang Mei) +4, CE +1`
> `flag: d4_nama_terima_kedua`
> → lanjut ke **REAKSI EDELWEISS (Terima)**

**B. [Menolak lagi]**
> **[JIKA LP ≥ 10]** "不用。真的。" *(Búyòng. Zhēn de. — "Nggak usah. Beneran.")*
> **[JIKA LP < 10]** "Really, it's fine. Thank you."
> (Yang Mei diam satu detik.)
> YANG MEI: "…Okay, then."
> (Senyumnya kembali rapi. Rapi seperti di awal tadi, sebelum aku membuatnya tertawa.)
> `efek: Guanxi(Yang Mei) −2`
> `flag: d4_nama_tolak`
> → lanjut ke **REAKSI EDELWEISS (Tolak)**

### REAKSI EDELWEISS (otomatis)

**(Terima)** — `d4_nama_terima_langsung` atau `d4_nama_terima_kedua`
> Aku menoleh ke Edelweiss, setengah berharap dia ikut senang. Dia memang tersenyum. Tapi dia menatapku sedetik lebih lama dari biasanya, dengan ekspresi yang tidak bisa kubaca. Lalu dia mengalihkan pandangan ke kantong belanja di tangan Yang Mei dan mulai mengecek isinya, padahal tidak ada yang perlu dicek.

**(Tolak)** — `d4_nama_tolak`
> Edelweiss tidak bilang apa-apa. Tapi aku melihatnya. Jeda kecil itu. Persis seperti di kaki tangga waktu itu. Sepersekian detik, lalu senyumnya kembali, lalu dia bilang sesuatu tentang es krim yang mulai meleleh di kantong belanja.

### ⤷ GABUNG

---

## ADEGAN 7 — TOPENG

Edelweiss mengambil kembali satu kantong dari tangan Yang Mei, lalu menyenggolnya dengan siku.

EDELWEISS: "Eh, Dev, tahu nggak. Mei lagi belajar bahasa Indonesia, lho. Kemarin dia mau bilang terima kasih ke aku, yang keluar malah 'terima kasur'."

Yang Mei mungkin tidak mengerti seluruh kalimatnya. Tapi dia jelas mengerti dua kata terakhir.

YANG MEI: "Wei!"

Dia mencubit lengan Edelweiss, lalu memasang suara tinggi dan cempreng, menirukan gaya bicara sahabatnya dengan sangat mirip:

YANG MEI: "Ih, Mei! Kasur itu tempat tidur!"

Edelweiss tertawa sampai membungkuk. Yang Mei ikut tertawa, kepalanya terlempar ke belakang, pita putihnya miring, satu tangan memegangi perut. Tidak ada yang rapi dari tawa itu sama sekali.

Lalu matanya bertemu mataku.

Dalam satu detik, punggungnya kembali tegak. Tangannya merapikan pita. Senyumnya kembali ke posisi semula, tenang dan tertata, seperti tidak pernah ke mana-mana.

Tapi aku sudah melihatnya. Dan mataku, yang sejak awal bekerja sendiri, sudah tahu: *momen tadi* itulah yang seharusnya dipotret. Bukan wajah yang sekarang.

---

## ADEGAN 8 — PAMIT

Langit sudah gelap. Lampu minimarket terasa lebih terang sekarang.

EDELWEISS: "Udah ah, es krimnya meleleh beneran nanti."

Dia mulai melangkah, lalu berhenti dan berbalik.

EDELWEISS: "Spot fotonya Sabtu, ya! Janji! Kali ini beneran!"

**[JIKA LP ≥ 10]**
> YANG MEI: "下次见！" *(Xià cì jiàn! — "Sampai ketemu lagi!")*
>
> Aku tidak tahu persis artinya. Lambaian tangannya menerjemahkan sisanya.

**[JIKA LP < 10]**
> YANG MEI: "See you next time."

Dia mengangguk kecil padaku. Sopan. Tapi sudut bibirnya masih sedikit naik, sisa dari tadi.

Edelweiss sudah hampir berbalik ketika matanya jatuh ke tanganku. Ke plester baru di jari tengahku.

Mulutnya terbuka sedikit.

Lalu menutup lagi.

EDELWEISS: "…Dadah!"

Dia menarik lengan Yang Mei dan berjalan pergi dengan langkah cepatnya yang biasa.

---

Aku berdiri di depan minimarket lebih lama dari yang perlu.

**[JIKA flag `d4_nama_terima_langsung` atau `d4_nama_terima_kedua`]**
> Seseorang akan memikirkan nama untukku. Aku tidak tahu kenapa itu terasa lebih berat daripada kedengarannya.

**[JIKA flag `d4_nama_tolak`]**
> Aku menolak dua kali. Waktu itu rasanya sopan.

Aku melihat plester di jariku. Kutempel sendiri, dengan satu tangan. Seperti biasa.

Kenapa dia tidak menawarkan apa-apa kali ini?

Aku tahu jawabannya. Aku cuma tidak mau mengatakannya, bahkan di kepalaku sendiri.

---

**[AKHIR EVENT — kembali ke mode jadwal, blok Malam]**

---

## LAMPIRAN A — DAFTAR FLAG HARI 4

| Titik | Flag |
|---|---|
| Sistem | `d4_ditunda` (event bergeser karena Burnout) |
| P1 Beberapa Hari Ini | `d4_sapa_jujur` · `d4_sapa_canda` · `d4_sapa_tanya` |
| P2 Pujian untuk Yang Mei ★ | `d4_puji_kagum` · `d4_puji_canda` · `d4_puji_netral` · `d4_puji_alih` |
| P3 Menanggapi Nama ★ | `d4_nama_canda` · `d4_nama_tanya` · `d4_nama_ulang` |
| P4 Menerima Pujian ★ | `d4_pujian_terima` · `d4_pujian_rendah` · `d4_pujian_bangga` |
| P5 Nama Baru ★ | `d4_nama_terima_langsung` · `d4_nama_terima_kedua` · `d4_nama_tolak` |

**Data dari sebelum event yang dibaca:** flag `d0_tolak_canda`, `d0_sapa_formal`, `d0_excited_antusias`; nilai DS Edelweiss (ada/tidaknya sapaan Tongxin di Hari 1–3, yang terbuka lewat `d0_wechat_edelweiss`)

## LAMPIRAN B — MATRIKS EFEK

Patokan dari sheet: makan bersama (aktivitas sosial paling efektif) = Guanxi +10; SO-02 Sapa via Tongxin = Guanxi +5, CE +1. Satu opsi dialog dibuat jauh di bawah satu aktivitas penuh.

| Titik | Opsi | Syarat | Guanxi Yang Mei | CE | Guanxi Edelweiss |
|---|---|---|---|---|---|
| P1 | Semua | — | — | — | +5 |
| P2 | A Kagum | — | −2 | — | — |
| P2 | B Bercanda | — | +4 | — | — |
| P2 | C Netral | — | +1 | +1 | — |
| P2 | D Alihkan | CE ≥ 15 | +3 | +1 | — |
| P3 | A Canda buah | CE ≥ 15 | +2 | — | — |
| P3 | A Canda buah | CE < 15 | −2 | — | — |
| P3 | B Tanya arti | — | +3 | — | — |
| P3 | C Ulang nama (LP +1) | LP ≥ 10 | +2 | — | — |
| P3 | C Ulang nama (MH +3) | LP < 10 | +1 | — | — |
| P4 | A Terima kasih (MH +3) | — | +1 | — | — |
| P4 | B Merendah | — | +2 | +1 | — |
| P4 | C Bangga | — | +0 | — | — |
| P5 | Terima langsung | — | +2 | — | — |
| P5 | Tolak → Terima | — | +4 | +1 | — |
| P5 | Tolak → Tolak | — | −2 | — | — |

**Rentang Guanxi Yang Mei di akhir event:** 4 sampai 23 (dari nilai awal 10, perubahan −6 sampai +13). Batas atas sengaja di bawah GX ≥ 30, ambang NPC mau menemani urusan administrasi atau berobat, supaya satu percakapan pertama belum cukup untuk membuka bantuan itu.

**Rentang CE dari event ini:** +0 sampai +3.

## LAMPIRAN C — CATATAN BUDAYA (untuk validasi pakar)

| Elemen | Klaim di naskah | Perlu dicek ke responden |
|---|---|---|
| Menangkis pujian | 没有没有 / 哪里哪里 sebagai respons pujian yang merendah | Seberapa umum di kalangan mahasiswa sekarang |
| 哪里哪里 terdengar "buku pelajaran" | Anak muda lebih sering langsung bilang 谢谢; 哪里哪里 terdengar formal/kuno tapi tetap dianggap sopan | Konfirmasi nuansanya |
| "你的中文很好" | Pujian yang sangat sering diterima orang asing, bahkan dengan kemampuan minim | Konfirmasi |
| Menambah pujian di depan umum | Membuat orang yang dipuji tidak nyaman (sorotan publik) | Apakah reaksinya sekuat ini |
| Arti nama | Bertanya arti/asal nama dianggap bentuk perhatian | Konfirmasi |
| Bercanda soal nama | Boleh bila orangnya sendiri yang membuka topik; berisiko bila terdengar mengolok | Konfirmasi |
| 客气 (kèqi) dua tahap | Menolak sekali = basa-basi wajar; menolak tawaran kedua = penolakan sungguhan | Apakah urutan ini akurat untuk tawaran kecil seperti ini |
| Memulai dengan Mandarin sederhana lalu beralih | Penutur lokal yang fasih memakai Mandarin pelan untuk kalimat sederhana dan beralih ke bahasa Inggris untuk kalimat panjang; ini terasa sebagai bentuk menghargai usaha belajar | Apakah sesuai pengalaman responden, dan apakah mahasiswa Indonesia merasakannya sebagai bantuan atau justru bikin minder |
| Nada kedua "seperti bertanya" | Cara umum mengajarkan nada kedua ke pemula | Konfirmasi |
| Memberi nama Mandarin ke orang asing | Teman lokal menawarkan nama Mandarin adalah hal yang umum | Konfirmasi |
