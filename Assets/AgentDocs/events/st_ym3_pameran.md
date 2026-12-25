# ST-YM3 — PAMERAN (Arc Yang Mei, beat 3, Hari 55–56, akhir pekan)

**Konvensi naskah** sama dengan `st_ym1_ruang_latihan.md` dan `st_ym2_cuaca.md`. Yang Mei berbicara bahasa Indonesia
yang rapi dan agak baku (aku/kamu); Edelweiss santai ("nggak", "Dev"). Dialog orang lain di lobi ditulis dalam
Mandarin dengan terjemahan. Gerbang memakai nama kunci config.

**Jenis event:** story event arc, ukuran **L** (6 adegan + 1 adegan fallback), beat penutup arc Yang Mei
(`story_bible_dan_tabel_gate.md` §4). Romansa hanya **tersirat**; tidak dilabeli dan tidak diberi skor.

**Fungsi cerita:** penontonnya sekarang semua orang. Tiga tekanan datang berurutan: pujian yang membandingkan,
permintaan foto, dan pertanyaan tentang ketakutannya. Di tiap tekanan Devano bisa menjawab atas namanya, atau menoleh
kepadanya. Beat ini juga membalik arah izin: untuk pertama kalinya **Yang Mei yang harus meminta** kepada Devano,
karena suara Devano ada di dalam karyanya.

**Yang dibayar di sini:** janji foto (YM1), frasa viola yang belum punya ujung (YM1), rekaman badai dan pintu satu senti
(YM2), nama 戴文诺 (Hari 6), dan "tulis namaku, jangan tulis ruangannya" (ST-MS3).

**Tanpa listrik padam dan tanpa bunyi mendadak.** ST-MS5A memakainya tiga hari kemudian. Tekanan di sini berupa tatapan
dan pertanyaan.

**Isi karya** (instalasi rekaman badai) berasal dari rencana arc 9 Des yang disetujui Dio secara garis besar; lihat
Lampiran E, S2.

---

## METADATA EVENT

| Field | Nilai |
|---|---|
| ID | `ST-YM3` (alias numerik `1532`; fallback `1537`; lihat Lampiran E, S1) |
| Trigger | `BLOCK_START`, blok **Siang** pada **H55** (Sabtu). Cadangan: Siang **H56** (Minggu) |
| Prioritas / ulang | 60 / `ONCE` |
| Syarat (gate) | `(DAY == 55 \|\| DAY == 56) && FLAG:ym2_done && GX:103 >= @ym3_min_gx && RUMOR < 2 && LN:103 < 40 && MH >= @withdrawn_mh_below && PRESENT:103` |
| NPC | Yang Mei (103), Edelweiss (104, Adegan 5). Figuran: Tang Laoshi (dosen pembina pameran), Lin Yue (reporter media kampus), seorang mahasiswa berjaket hijau |
| Lokasi | Gedung Seni: ruang persiapan di belakang lobi, lalu lobi |
| Node | 18000–18299 (fallback di 18290) |
| Saat event selesai | `SET_FLAG:ym3_done=1; CONSUME_SLOT_ON_COMPLETE`, ditambah resolusi janji foto (Lampiran B) |
| Blok | Satu blok (±13.00–17.30 dalam cerita). Tanpa efek aktivitas. Malam H55 tetap bebas untuk event 1482, Malam H56 untuk 1477 |
| Aturan Burnout | `blocked_by_status = Burnout`; ditunda ke H56. Bila gagal, fallback |
| Bila YM2 terlewat | YM3 tidak terpicu dan **tidak ada** fallback |

**Jalur foto di event ini** ditentukan satu kali di awal:
- **FOTO** = `FLAG:ym1_jalur_foto && !FLAG:ym1_hapus` (foto kereta masih ada di kamera Devano).
- **TANPA FOTO** = selain itu (jalur sketsa, atau foto sudah dihapus).

---

## ADEGAN 1 — BELUM KUMINTA

*Gedung Seni, ruang persiapan di belakang lobi. Satu jam sebelum dibuka.*

Undangannya datang semalam, empat baris.

> YANG MEI (Tongxin): "Besok ada pameran di lobi Gedung Seni. Mulai jam dua."
> YANG MEI (Tongxin): "Ini minggu ujian. Kamu tidak harus datang."
> YANG MEI (Tongxin): "Kalau datang, datang jam satu."
> YANG MEI (Tongxin): "Ada yang harus kuminta dulu."

**[JIKA `ms4_cadangan_dua`]**
> Lalu yang kelima, sesudah aku mengira dia sudah selesai: "Berkasnya kusimpan di dua tempat. Kamu pasti akan tanya."

Di belakang lobi ada satu lorong pendek dengan tiga pintu. Dua tertutup. Yang ketiga terbuka satu senti.

Aku mengetuk satu kali.

YANG MEI: "Masuk."

Ruangannya penuh kardus dan gulungan kabel. Dia duduk bersila di lantai di depan laptop, dengan kemeja putih yang jelas sudah disetrika dan kaus kaki yang jelas tidak dia pikirkan: yang kiri bergambar kucing. Sepatunya berdiri rapi di sebelah pintu, menunggu dipakai di depan orang.

Dia menyodorkan headphone kepadaku dengan dua tangan.

YANG MEI: "Menit kedua sampai menit keempat. Dengarkan dulu. Baru aku bicara."

Awalnya kukira rusak. Yang ada hanya dengung, sangat rendah, lebih terasa di tulang pipi daripada di telinga. Lalu dengung itu bergerak. Ia naik, pelan sekali, membuka, dan di puncaknya ada retakan yang seharusnya tajam, tapi di sini lebarnya seperti pintu yang didorong seseorang yang punya banyak waktu.

Di atasnya, viola. Naik, naik, turun, lalu berhenti di tempatnya yang biasa.

Kali ini dari bawah ada yang menyambung. Dengung itu sampai di nada berikutnya, dan tinggal di sana.

AKU: "Itu petir."

YANG MEI: "Tiga detik. Kuulur empat puluh kali, jadi dua menit." Matanya di layar laptop. "Semua yang di folder itu. Aku mulai mendengarkannya sesudah hari itu. Pakai volume satu, lalu dua. Kemarin baru sampai enam."

Lalu, di telingaku, ada orang.

**[JIKA `ym2_rekam_langkah`]**
> Langkah kaki di lantai linoleum. Jendela yang ditarik sampai terkunci, dan mendadak hujannya jauh. Napas orang yang habis naik tangga. *Oke. Jangan rusak, ya.*

**[JIKA `ym2_rekam_sesudah`]**
> Pintu. Dua pasang langkah di lantai linoleum, satu cepat, satu berhenti di ambang. Lalu suara yang dekat sekali dengan alatnya. *Masih nyala.*

Aku melepas satu sisi headphone.

YANG MEI: "Itu kamu." Dia sudah menegakkan punggungnya. "Waktu itu aku tidak minta izin, karena tidak ada yang tahu akan kupakai. Sekarang aku tahu. Jadi sekarang aku minta."

Di layar, bagian itu sudah ditandai dengan warna kuning. Kursornya ada di ujungnya.

YANG MEI: "Boleh dipakai? Kalau tidak, kuhapus sekarang. Masih ada lima puluh menit."

### ▸ PILIHAN 1 — Suaraku

**A. ["Boleh."]**
> AKU: "Boleh."
> YANG MEI: "Kamu bahkan tidak berpikir."
> AKU: "Kamu yang bikin. Aku percaya."
> Dia membuka mulut, menutupnya, dan menghabiskan beberapa detik merapikan kabel yang sudah rapi.
> `flag: ym3_suara_boleh`
> `efek: Guanxi(103) +1`

**B. ["Boleh kudengar sekali lagi dulu?"]**
> Dia memutar ulang bagian itu tanpa berkata apa-apa dan memandang ke arah lain selama aku mendengarkan, ke tumpukan kardus, dengan sungguh-sungguh, seperti orang yang sedang menghitung jendela.
> Suaraku kedengaran lebih muda dari yang kukira.
> AKU: "Aku nggak tahu aku kedengaran begitu."
> YANG MEI: "Orang memang tidak tahu."
> AKU: "...Boleh. Jangan dihapus."
> `flag: ym3_suara_boleh`
> `efek: Guanxi(103) +1`

**C. ["Jangan. Aku nggak mau suaraku ada di sana."]**
> Dia menekan satu tombol. Warna kuning itu hilang, dan garis di layarnya menjadi lurus.
> Tidak sampai dua detik.
> AKU: "Kamu nggak nanya kenapa?"
> YANG MEI: "Kamu sudah menjawab yang kutanya."
> Dia memutar bagian itu sekali lagi, dengan lubang di tengahnya. Hujan, lalu tidak ada apa-apa, lalu hujan.
> YANG MEI: "Ini juga bagus," katanya, dan sepertinya dia memang berpikir begitu.
> `flag: ym3_suara_tolak`
> `efek: Guanxi(103) +1`

### ⤷ GABUNG

Dia menyimpan berkasnya, mencabut kabel, dan memakai sepatu. Kucing di kaki kirinya menghilang. Waktu dia berdiri, bahunya sudah berbeda.

YANG MEI: "Di luar nanti aku akan agak..." Dia mencari katanya, lalu menunjuk wajahnya sendiri. "Begini."

AKU: "Aku tahu."

YANG MEI: "Iya. Aku cuma ingin bilang duluan."

---

## ADEGAN 2 — NOMOR SATU

*Lobi Gedung Seni. Pukul dua lebih.*

Dua belas lembar kertas tipis tergantung dari langit-langit lobi, setinggi pintu, dalam dua baris yang tidak sejajar. Di belakang tiap lembar ada pengeras suara sebesar piring. Dari jauh kertas-kertas itu diam. Kalau nada rendahnya datang, mereka bergetar, satu demi satu, dan bayangannya di lantai ikut bergerak.

Orang masuk sambil berbicara, lalu berhenti berbicara sekitar tiga langkah kemudian tanpa menyadarinya.

Di dinding ada papan judul.

> 《还没写完》
> *(Hái méi xiě wán — "Belum Selesai Ditulis.")*

Di bawahnya nama 杨梅. Di bawah nama itu ada satu baris lagi yang ditutup selotip kertas.

**[JIKA `helped_yang_mei_art`]**
> Di dinding seberang, proyeksi yang dulu kubantu perbaiki berputar tanpa cacat. Seorang anak kecil sedang mencoba menginjak bayangannya.

Yang Mei berdiri di dekat papan itu dengan dua tangan terlipat di depan, menjawab pertanyaan, mengangguk, mengucapkan terima kasih. Semuanya pas. Aku berdiri di dekat pilar, tempat dia bisa melihatku kalau mau dan tidak harus kalau tidak.

Seorang perempuan berselendang abu-abu menepuk tangan dua kali. Dosen pembina pameran, 唐老师, Tang Laoshi. Suaranya sampai ke pintu masuk.

TANG LAOSHI: "各位，这位就是杨梅。连续三个学期年级第一！" *(Gèwèi, zhè wèi jiù shì Yáng Méi. Liánxù sān ge xuéqī niánjí dì-yī! — "Semuanya, inilah Yang Mei. Tiga semester berturut-turut peringkat satu seangkatan!")* Dia menoleh ke dua mahasiswa di sebelahnya, yang karyanya tergantung di dinding belakang. "你们啊，要多跟她学学。" *(Nǐmen a, yào duō gēn tā xuéxue. — "Kalian ini, banyak-banyaklah belajar dari dia.")*

Dua mahasiswa itu tersenyum dengan sangat baik. Yang Mei juga. Dari ketiganya, hanya aku yang bisa melihat ibu jarinya menekan buku jari telunjuk sampai pucat.

Lalu Tang Laoshi melihatku.

TANG LAOSHI: "你是她朋友吧？你说，她是不是天才？" *(Nǐ shì tā péngyou ba? Nǐ shuō, tā shì bu shì tiāncái? — "Kamu temannya, kan? Coba bilang, dia jenius, bukan?")*

### ▸ PILIHAN 2 — Coba Bilang

**A. ["Iya, Laoshi. Dia memang jenius."]**
> Tang Laoshi tertawa puas. Beberapa orang bertepuk tangan, dan yang lain ikut karena sudah ada yang mulai.
> YANG MEI: "哪里哪里。" *(Nǎlǐ nǎlǐ. — "Ah, tidak juga.")*
> Senyumnya sempurna. Kepadaku dia memberikan senyum yang sama dengan yang dia berikan kepada semua orang.
> `flag: ym3_puji`
> `efek: Guanxi(103) −2`

**B. ["Laoshi, sudah dengar bagian yang di tengah? Berdirinya harus di antara kertasnya."]**
> Tang Laoshi mengangkat alis, melangkah ke antara dua baris kertas, dan berhenti berbicara sekitar tiga langkah kemudian.
> Kedua mahasiswa itu menghilang ke arah minuman dengan rasa syukur yang tidak mereka sembunyikan.
> Yang Mei tidak menoleh kepadaku. Ibu jarinya sudah lepas dari telunjuknya.
> `flag: ym3_alihkan`
> `efek: Guanxi(103) +1; CE +1`

**C. [Menoleh padanya, pelan: "Kamu mau aku yang jawab, atau kamu?"]**
> Dia berkedip. Pertanyaan itu kelihatannya tidak ada di daftar hal yang sudah dia siapkan untuk hari ini.
> YANG MEI: "Aku."
> Dia berbalik ke Tang Laoshi.
> YANG MEI: "老师，他们俩的作品我上周看了三遍。" *(Lǎoshī, tāmen liǎ de zuòpǐn wǒ shàng zhōu kàn le sān biàn. — "Laoshi, karya mereka berdua kulihat tiga kali minggu lalu.")* "第二遍才看懂。" *(Dì-èr biàn cái kàn dǒng. — "Baru yang kedua aku mengerti.")*
> Salah satu dari dua mahasiswa itu lupa tersenyum dengan baik dan malah kelihatan senang.
> `flag: ym3_tanya_dia`
> `efek: Guanxi(103) +2`

### ⤷ GABUNG

---

## ADEGAN 3 — YANG LEBIH ALAMI

*Lobi. Pukul tiga.*

Reporter media kampus itu bernama Lin Yue. Kartu persnya bergantung di leher, dan kameranya lebih mahal dari punyaku. Dia sudah memotret kertasnya, bayangannya, papan judulnya. Dia juga sudah memotret Yang Mei di sebelah papan itu enam kali, dan setiap kali melihat layarnya, dia menghela napas.

LIN YUE: "都太端庄了。" *(Dōu tài duānzhuāng le. — "Semuanya terlalu anggun.")* "像证件照。" *(Xiàng zhèngjiànzhào. — "Seperti foto KTP.")*

Dia melihat tali kamera di bahuku.

### [JIKA FOTO] — Pilihan 3F

LIN YUE: "你也拍照？你们是朋友？那你有没有她笑的照片？自然一点的。" *(Nǐ yě pāizhào? Nǐmen shì péngyou? Nà nǐ yǒu méiyǒu tā xiào de zhàopiàn? Zìrán yìdiǎn de. — "Kamu juga motret? Kalian teman? Kamu punya foto dia tertawa, nggak? Yang lebih alami.")*

Foto itu ada di kartu memoriku. Tinggal menggeser galeri. Kepalanya terlempar ke belakang, garis cahaya kuning di kedua wajah. Foto terbaik yang kuambil tahun ini.

**[JIKA `d6_galeri_yangmei`]**
> Sepulang dari Kota Lama, malam itu juga, ibu jariku berhenti di foto ini.

Yang Mei berdiri tiga langkah dari kami, sedang berbicara dengan orang lain. Kalimatnya melambat.

**A. [Buka galeri, tunjukkan]**
> Aku cuma bermaksud memperlihatkannya. Hanya layar, hanya sebentar.
> LIN YUE: "哇——这张！" *(Wā — zhè zhāng! — "Wah, yang ini!")*
> Dua orang di sebelahnya mendekat untuk melihat. Seseorang tertawa, bukan tawa yang jahat. "这是杨梅？真的假的？" *(Zhè shì Yáng Méi? Zhēn de jiǎ de? — "Ini Yang Mei? Serius?")*
> Lin Yue sudah mengeluarkan ponselnya. "Boleh kirim?"
> AKU: "Nggak. Maaf. Nggak bisa."
> Aku mematikan layarnya. Empat orang sudah melihat.
> Yang Mei tidak mendekat. Dia menyelesaikan kalimatnya dengan orang itu, sampai titik, dan mengangguk, dan mengucapkan terima kasih.
> **[JIKA `ym1_foto_tanpa_janji`]**
> > Dulu aku tidak mau berjanji karena tidak tahu apa yang akan kulakukan kalau ada yang memaksa. Lin Yue tidak memaksa. Dia cuma bertanya.
> `flag: ym3_foto_ditunjukkan`
> **[JIKA `ym1_foto_janji`]** `flag: ym3_janji_ingkar` · `efek: Guanxi(103) @promise_broken_gx`
> **[SELAIN ITU]** `efek: Guanxi(103) −4`

**B. ["Nggak ada."]**
> AKU: "没有。" *(Méiyǒu. — "Nggak ada.")*
> LIN YUE: "一张都没有？" *(Yì zhāng dōu méiyǒu? — "Satu pun nggak ada?")*
> AKU: "Nggak ada."
> Dia mengangkat bahu dan pergi mencari sudut lain. Yang Mei kembali berbicara dengan kecepatan yang biasa.
> Waktu dia lewat di dekatku beberapa menit kemudian, membawa dua gelas air, dia menaruh satu di tanganku.
> YANG MEI: "Kamu bohong."
> AKU: "Iya."
> YANG MEI: "Jelek sekali bohongnya." Dia minum airnya. "Terima kasih."
> **[JIKA `ym1_foto_hak_dia`]**
> > YANG MEI: "Kalau aku mau foto itu dihapus, kubilang."
> > AKU: "Iya."
> > YANG MEI: "Belum."
> **[SELAIN ITU, JIKA `ym1_foto_tanpa_janji`]**
> > YANG MEI: "Kamu tidak pernah berjanji."
> > AKU: "Tidak."
> > YANG MEI: "Aku ingat. Makanya dari tadi kuperhatikan."
> `flag: ym3_foto_bohong`
> **[JIKA `ym1_foto_janji`]** `flag: ym3_janji_ditepati` · `efek: Guanxi(103) @promise_kept_gx`
> **[SELAIN ITU]** `efek: Guanxi(103) +1`

**C. ["Ada. Tapi bukan aku yang boleh nunjukin."]**
> Lin Yue mengikuti arah mataku.
> LIN YUE: "杨梅，可以吗？" *(Yáng Méi, kěyǐ ma? — "Yang Mei, boleh?")*
> Dua, tiga orang ikut menoleh. Senyum itu mulai terpasang. Aku melihatnya naik dari sudut kiri, seperti biasa, dan aku menunggu 可以 yang akan datang sesudahnya.
> Senyumnya berhenti di tengah jalan.
> YANG MEI: "不行。" *(Bùxíng. — "Tidak boleh.")*
> Dia mengatakannya tanpa minta maaf sesudahnya. Kelihatannya dia sendiri menunggu apakah permintaan maaf itu akan keluar.
> LIN YUE: "哦，好。" *(Ò, hǎo. — "Oh, oke.")*
> Hanya itu. Lin Yue memotret kertasnya lagi. Lobi tetap berdiri.
> **[JIKA `ym1_foto_hak_dia` atau `ym1_foto_tanpa_janji`]**
> > Beberapa menit kemudian Yang Mei lewat di dekatku.
> **[JIKA `ym1_foto_hak_dia`]**
> > YANG MEI: "Kalau aku mau foto itu dihapus, kubilang."
> > AKU: "Iya."
> > YANG MEI: "Belum."
> **[SELAIN ITU, JIKA `ym1_foto_tanpa_janji`]**
> > YANG MEI: "Kamu tidak pernah berjanji."
> > AKU: "Tidak."
> > YANG MEI: "Aku ingat. Makanya dari tadi kuperhatikan."
> `flag: ym3_foto_tanya`
> **[JIKA `ym1_foto_janji`]** `flag: ym3_janji_ditepati` · `efek: Guanxi(103) @promise_kept_gx`
> **[SELAIN ITU]** `efek: Guanxi(103) +3`

### [JIKA TANPA FOTO] — Pilihan 3S

LIN YUE: "你们是朋友吧？你让她笑一个，自然一点的。" *(Nǐmen shì péngyou ba? Nǐ ràng tā xiào yí ge, zìrán yìdiǎn de. — "Kalian teman, kan? Suruh dia senyum, dong. Yang lebih alami.")*

**A. ["Mei, senyum dikit! Yang biasa aja!"]**
> Dia tersenyum. Tentu saja dia tersenyum. Klik.
> Lin Yue melihat layarnya dan menghela napas untuk ketujuh kalinya.
> `flag: ym3_suruh_senyum`
> `efek: Guanxi(103) −2`

**B. ["Dia nggak suka difoto."]**
> LIN YUE: "啊，不好意思。" *(À, bù hǎoyìsi. — "Ah, maaf.")*
> Dia menurunkan kameranya. Yang Mei menunggu sampai dia pergi.
> YANG MEI: "Itu benar." Dia meluruskan papan judul yang tidak miring. "Tapi aku bisa mengatakannya sendiri."
> AKU: "...Iya."
> YANG MEI: "Lain kali aku mau mencoba."
> `flag: ym3_jawab_untuknya`

**C. ["Tanya orangnya."]**
> LIN YUE: "杨梅，再来一张？笑一笑？" *(Yáng Méi, zài lái yì zhāng? Xiào yi xiào? — "Yang Mei, satu lagi? Senyum?")*
> Senyum itu mulai terpasang, dari sudut kiri, seperti biasa. Lalu berhenti di tengah jalan.
> YANG MEI: "作品可以拍。" *(Zuòpǐn kěyǐ pāi. — "Karyanya boleh difoto.")* Jeda. "我，不行。" *(Wǒ, bùxíng. — "Aku, tidak.")*
> LIN YUE: "哦，好。" *(Ò, hǎo. — "Oh, oke.")*
> Hanya itu. Lin Yue berbalik memotret kertas. Yang Mei memandangi punggungnya, menunggu kelanjutan yang tidak datang.
> `flag: ym3_foto_tanya`
> `efek: Guanxi(103) +3`

### ⤷ GABUNG

---

## ADEGAN 4 — NADANYA

*Lobi. Pukul empat. Sesi tanya jawab.*

Tang Laoshi menyuruh semua orang membentuk setengah lingkaran. Mungkin tiga puluh orang. Yang Mei berdiri di tengahnya, di depan kertas-kertas yang sedang diam, dan menjawab tentang bahan, tentang durasi, tentang jenis pengeras suara. Jawabannya pendek dan lengkap.

Lalu seorang mahasiswa berjaket hijau di baris kedua mengangkat tangan. Dia sudah tersenyum kepada temannya sebelum bicara.

MAHASISWA: "听说你怕打雷？真的假的？" *(Tīngshuō nǐ pà dǎléi? Zhēn de jiǎ de? — "Katanya kamu takut petir? Beneran?")*

Ada yang tertawa. Pendek, tanpa niat apa-apa, jenis tawa yang terjadi kalau tiga puluh orang berdiri terlalu lama.

Tangan Yang Mei naik ke pitanya, dan tinggal di situ.

Tidak ada yang menyelamatkan keheningan itu. Tang Laoshi masih tersenyum, menunggu, seolah itu pertanyaan tentang pengeras suara.

**[JIKA `ym3_foto_ditunjukkan`]**
> Dia melihat ke lantai, ke papan judul, ke pintu. Ke arahku tidak.

**[SELAIN ITU]**
> Dia melihat ke pilar. Ke arahku.

### ▸ PILIHAN 4 — Beneran?

**A. ["Nggak, itu cuma gosip."]**
> Suaraku lebih keras dari yang kurencanakan. Tiga puluh kepala menoleh, lalu kembali ke Yang Mei, dan sekarang dia punya dua hal untuk dijawab.
> YANG MEI: "Bukan gosip."
> Dia mengatakannya kepadaku, dalam bahasa Indonesia, pelan. Baru sesudah itu dia menghadap ke depan.
> `flag: ym3_menyangkal`
> `efek: Guanxi(103) −1`

**B. [Ketuk pilar, satu kali]**
> *Tok.*
> Tidak ada yang menoleh. Untuk mereka itu cuma bunyi gedung.
> Tangannya turun dari pita. Di sisi roknya, tempat hanya orang yang tahu yang akan melihat, ibu jari dan telunjuknya bertemu, hampir. Satu senti.
> **[JIKA `ym2_ketukan`]**
> > Lalu telunjuknya mengetuk kain itu. Satu kali. *Iya.*
> **[JIKA `ym2_hitung`]**
> > Bibirnya bergerak tanpa suara. Satu. Dua. Tiga. Enam puluh per menit.
> `flag: ym3_ketuk`
> `efek: Guanxi(103) +2`

**C. ["Mei. Mau dijawab, atau lanjut ke pertanyaan berikutnya?"]**
> Aku mengucapkannya dengan suara biasa, seperti menanyakan mau teh atau air. Mahasiswa berjaket hijau itu menurunkan tangannya sedikit. Rupanya sampai tadi dia tidak terpikir bahwa ada pilihan kedua.
> YANG MEI: "Mau kujawab."
> `flag: ym3_beri_pilihan`
> `efek: Guanxi(103) +2`

### ⤷ GABUNG

YANG MEI: "真的。我怕。" *(Zhēn de. Wǒ pà. — "Benar. Aku takut.")*

Tidak ada yang tertawa kali ini. Barangkali karena dia tidak memberi tahu mereka harus bagaimana.

MAHASISWA: "那你还做这个？" *(Nà nǐ hái zuò zhège? — "Terus kenapa malah bikin ini?")* Nadanya sudah berubah. Dia benar-benar ingin tahu.

Yang Mei menoleh ke kertas-kertas itu. Nada rendahnya sedang datang; lembar yang paling ujung sudah mulai bergetar.

YANG MEI: "这个是 D。" *(Zhège shì D. — "Yang ini nadanya D.")*

Dia mendengarkannya sampai lewat.

YANG MEI: "有点儿不准。" *(Yǒudiǎnr bù zhǔn. — "Agak sumbang.")*

Seseorang tertawa, lalu mahasiswa berjaket hijau itu, lalu hampir semua orang, dan Yang Mei menunggu mereka selesai dengan wajah yang sepenuhnya serius.

MAHASISWA: "所以现在不怕了？" *(Suǒyǐ xiànzài bú pà le? — "Jadi sekarang sudah nggak takut?")*

YANG MEI: "怕。" *(Pà. — "Takut.")*

Tang Laoshi menanyakan apakah ada pertanyaan lain.

---

## ADEGAN 5 — SELOTIP

*Lobi. Setengah enam kurang.*

Edelweiss datang waktu orang-orang sudah pulang, berlari dari pintu samping dengan ransel terbuka dan kartu ujian masih tergantung di leher.

EDELWEISS: "MEI! 恭喜恭喜! Aku telat, aku tahu, jangan ngomong dulu —" *(Gōngxǐ gōngxǐ! — "Selamat, selamat!")*

Dia berhenti di antara dua baris kertas. Nada rendahnya datang. Dia mendongak, mendengarkan, dengan kening berkerut yang sangat bersungguh-sungguh.

EDELWEISS: "...Kok kayak perut orang laper?"

Wajah Yang Mei melakukan sesuatu yang pernah kulihat di ruang latihan. Satu sisi pipinya naik. Bibirnya mengeras. Setengah detik.

Lalu dia tertawa. Kepalanya terlempar ke belakang, dan suaranya naik sampai ke langit-langit lobi, dan memantul, dan dua orang yang sedang menggulung kabel di dekat pintu menoleh. Tang Laoshi menoleh. Tangannya tidak naik ke mulut.

**[JIKA `ym1_tertawa`]**
> YANG MEI: "Bukan lapar," katanya, kalau sudah bisa. "Kebanyakan —"
> Dia tidak sampai ke kata berikutnya. Edelweiss melihatku, lalu dia, lalu aku lagi.
> EDELWEISS: "Apaan sih? Kasih tahu dong. Woi."

Aku membawa kamera dari jam satu siang. Aku tidak mengangkatnya.

### Baris yang ditutup

Edelweiss pergi mencari makanan. Lobi tinggal kami dan dua belas lembar kertas yang sudah dimatikan.

Yang Mei berdiri di depan papan judul dan menggaruk ujung selotip dengan kuku.

YANG MEI: "Ini kututup dari pagi. Satu lagi yang belum kuminta."

Selotipnya lepas dalam satu tarikan panjang.

**[JIKA salah satu dari `d6_nama_ucap`, `d6_nama_tanya`, `d6_nama_canda`, `d6_nama_duatangan`, `d6_nama_perbaiki`]**
> > 鸣谢：戴文诺
> > *(Míngxiè: Dài Wénnuò — "Terima kasih kepada: Dài Wénnuò.")*
>
> Tiga karakter. Aku pernah melihatnya di selembar kertas yang dilipat, tebal di awal goresan, menipis di ujungnya. Di dinding, dicetak, kelihatannya seperti nama orang.

**[SELAIN ITU]**
> > 鸣谢：Devano
> > *(Míngxiè — "Terima kasih kepada.")*
>
> Di bawah namaku ada ruang kosong selebar tiga karakter.
> YANG MEI: "Itu kukosongkan." Dia mengeluarkan pulpen dari sakunya, tapi tidak membukanya. "Aku punya satu usul. Sudah lama."
> AKU: "Tulis saja."
> YANG MEI: "Kamu belum lihat."
> AKU: "Tulis dulu. Nanti aku lihat."
> Dia menulisnya berdiri, dengan tangan kiri menahan papan. Tiga karakter, cepat, seperti sudah lama ada di kepalanya. 戴文诺.
> YANG MEI: "Dài Wénnuò." Telunjuknya berhenti di yang terakhir. "Yang ini 'janji'."
> `flag: ym3_nama_baru`

**[JIKA `ms3_bantu_ym`]**
> YANG MEI: "Namamu kutulis." Dia melipat selotip itu jadi persegi kecil. "Ruangannya tidak."

**[JIKA `ym3_suara_tolak`]**
> AKU: "Suaraku kan nggak dipakai."
> YANG MEI: "Aku tahu. Aku yang menghapusnya." Dia menoleh. "Ini bukan untuk suaranya."

YANG MEI: "Papannya tetap di sini sesudah pameran selesai. Boleh?"

**[JIKA `ym3_foto_ditunjukkan`]** *(lanjut ke Pilihan 5X)*
**[SELAIN ITU]** *(lanjut ke Pilihan 5)*

### ▸ PILIHAN 5 — Kalau Minta Dulu

AKU: "Boleh."

Dia mengangguk. Lalu matanya turun ke tali di bahuku.

YANG MEI: "Kameramu dari tadi di situ."

AKU: "Iya."

YANG MEI: "Kamu tidak pernah mengangkatnya."

**A. ["Boleh aku foto kamu? Satu."]**
> Dia memikirkannya. Sungguh memikirkannya; aku bisa melihatnya menimbang.
> YANG MEI: "Satu."
> Aku mengangkat kamera. Tangannya bergerak ke pita, sampai di setengah jalan, lalu turun lagi. Pitanya miring sedikit ke kiri.
> Klik.
> Aku menyerahkan kameranya sebelum melihat layarnya sendiri. Dia memegangnya dengan dua tangan.
> **[JIKA FOTO]**
> > Dia menggeser satu kali ke belakang, lalu berhenti. Jarinya di atas tombol. "Yang di kereta masih ada?"
> > AKU: "Masih."
> > YANG MEI: "Bagus."
> **[SELAIN ITU]**
> > YANG MEI: "Pitanya miring."
> > AKU: "Mau diulang?"
> > YANG MEI: "Tidak."
> `flag: ym3_foto_izin`

**B. ["Aku lihat saja."]**
> Dia menatapku agak lama.
> YANG MEI: "Nanti lupa."
> AKU: "Mungkin."
> Dia berdiri di sana, di depan papan itu, dan tidak mengatur apa-apa. Pitanya miring sedikit ke kiri. Di belakangnya lampu lobi dipadamkan orang satu baris, lalu satu baris lagi.
> Aku melihatnya.
> `flag: ym3_tanpa_foto`

**C. [Lepaskan talinya, sodorkan kameranya: "Kamu yang pegang."]**
> Dia menerimanya seperti menerima gelas yang terlalu penuh. Lalu mengangkatnya, menemukan jendela bidiknya, dan mengarahkannya kepadaku.
> Aku mendadak tidak tahu harus menaruh tangan di mana.
> YANG MEI: "Boleh?"
> Dari balik kamera itu suaranya terdengar sangat senang.
> AKU: "...Boleh."
> Klik. Dia melihat layarnya, dan bahunya mulai berguncang.
> AKU: "Jelek?"
> YANG MEI: "Seperti foto KTP."
> `flag: ym3_foto_dibalik`

*(lanjut ke Adegan 6)*

### ▸ PILIHAN 5X — Yang Sudah Terpasang *(hanya jika `ym3_foto_ditunjukkan`)*

AKU: "Kamu masih mau namaku di situ?"

Dia tidak langsung menjawab. Selotipnya masih di antara jarinya, digulung, dibuka, digulung.

YANG MEI: "Empat orang." Suaranya biasa. "Aku menghitungnya."

**A. ["Kamu sudah bilang jangan. Aku tetap buka. Itu salahku."]**
> YANG MEI: "Iya."
> Dia tidak menambahkan "tidak apa-apa". Aku menunggunya, karena biasanya itu yang datang, dan yang tidak datang itu lebih berat dan entah bagaimana lebih baik.
> `flag: ym3_minta_maaf`
> `efek: Guanxi(103) +1`

**B. ["Mereka bilang fotonya bagus."]**
> YANG MEI: "Aku ingat pernah bilang sesuatu soal itu."
> *Walaupun mereka bilang bagus.* Aku juga ingat.
> `flag: ym3_membela_diri`

### ⤷ GABUNG

> Dia menempelkan gulungan selotip itu ke sakunya sendiri. Papan namanya dia biarkan terbuka.
> YANG MEI: "Ini kucetak kemarin." Dia membaca baris terakhir itu, atau hanya karakter terakhirnya. "Tidak kuganti. Kamu lewat sini setiap mau ke perpustakaan."

---

## ADEGAN 6 — SATU SENTI

*Lorong di belakang lobi. Hampir gelap.*

Dia harus mengambil tasnya. Aku menunggu di lobi, menahan pintu samping dengan kaki supaya tidak terkunci, mendengar Edelweiss di luar berdebat dengan seseorang lewat telepon tentang jumlah sumpit.

Lima menit. Tujuh.

Aku masuk ke lorong. Tiga pintu. Dua tertutup.

**[JIKA `ym3_foto_ditunjukkan`]**
> Yang ketiga juga.
>
> Aku berdiri di sana cukup lama untuk merasa bodoh. Lalu ada bunyi kecil dari gagangnya, kuningan pada kuningan, dan daun pintu itu bergeser. Tidak banyak.

**[SELAIN ITU]**
> Yang ketiga terbuka satu senti. Cahayanya jatuh di lantai lorong, tipis dan lurus. Dari dalam, tanpa viola, tanpa siapa pun untuk mendengarnya, dia menggumamkan frasa itu. Naik, naik, turun. Dia tidak berhenti di tempat yang biasa.

Aku mengetuk. Satu kali.

`flag: ym3_done`

---

## FALLBACK — `fb_ST-YM3` (jika H55–56 lewat tanpa memenuhi syarat)

*Lobi Gedung Seni. Senin, H57. Satu paragraf.*

Pamerannya sudah selesai hari Minggu. Dua orang sedang menurunkan lembar-lembar kertas dari langit-langit dan menggulungnya, dan tiap kali satu lembar lepas, ia bergetar sebentar seperti masih mendengar sesuatu. Papan judulnya masih di dinding. 《还没写完》. Nama Yang Mei di bawahnya, lalu satu baris lagi yang ditutup selotip kertas, rapi, dari ujung ke ujung. Aku bisa saja menarik ujungnya. Seorang petugas bertanya apakah aku mencari sesuatu, dan aku bilang aku cuma lewat.

`flag: ym3_missed` *(tanpa `ym3_done`)*
`efek: tidak ada`

---

## LAMPIRAN A — DAFTAR FLAG

| Flag | Disetel di | Dibaca oleh |
|---|---|---|
| `ym3_done` | Akhir Adegan 6, semua jalur | ST-MS5A (sudah ada di kode dan naskah), status arc `tuntas`, event 1475 (Lampiran F) |
| `ym3_missed` | Fallback | Status arc `sebagian` |
| `ym3_suara_boleh` / `ym3_suara_tolak` | Pilihan 1 A, B / C | Adegan 5; epilog |
| `ym3_puji` / `ym3_alihkan` / `ym3_tanya_dia` | Pilihan 2 A / B / C | Epilog (opsional) |
| `ym3_foto_ditunjukkan` | Pilihan 3F A | Adegan 4, 5 (Pilihan 5X), 6; epilog |
| `ym3_foto_bohong` | Pilihan 3F B | Epilog (opsional) |
| `ym3_foto_tanya` | Pilihan 3F C, 3S C | Epilog |
| `ym3_janji_ditepati` / `ym3_janji_ingkar` | Pilihan 3F, hanya bila `ym1_foto_janji` | Perhitungan J (Lampiran E, S3); epilog |
| `ym3_suruh_senyum` / `ym3_jawab_untuknya` | Pilihan 3S A / B | Epilog (opsional) |
| `ym3_menyangkal` / `ym3_ketuk` / `ym3_beri_pilihan` | Pilihan 4 A / B / C | Epilog (opsional) |
| `ym3_nama_baru` | Adegan 5, bila nama belum pernah diterima | Epilog: pemain ini baru punya nama Mandarin di H55 |
| `ym3_foto_izin` / `ym3_tanpa_foto` / `ym3_foto_dibalik` | Pilihan 5 A / B / C | Epilog Yang Mei (tiga gambar penutup berbeda) |
| `ym3_minta_maaf` / `ym3_membela_diri` | Pilihan 5X A / B | Epilog |

**Dibaca dari event lain (hanya varian teks, kecuali yang ditebalkan):** **`ym1_jalur_foto`, `ym1_hapus`** (menentukan
FOTO / TANPA FOTO), **`ym1_foto_janji`** (menentukan angka), **`ym2_rekam_langkah` / `ym2_rekam_sesudah`** (tepat satu
harus ada), `ym1_tertawa`, `ym2_ketukan`, `ym2_hitung`, `ms3_bantu_ym`, `ms4_cadangan_dua`, `helped_yang_mei_art`,
`d6_nama_ucap` / `_tanya` / `_canda` / `_duatangan` / `_perbaiki`, `d6_galeri_yangmei`, `ym1_foto_hak_dia`,
`ym1_foto_tanpa_janji`.

**Eksklusif:** Pilihan 3F dan 3S; Pilihan 5 dan 5X; `ym3_janji_ditepati` dan `ym3_janji_ingkar`.

---

## LAMPIRAN B — EFEK

| Titik | Δ Guanxi(Yang Mei) | Lain |
|---|---|---|
| Pilihan 1 A / B / C | +1 / +1 / +1 | Menolak tidak dihukum. Itu inti beat ini |
| Pilihan 2 A / B / C | −2 / +1 / +2 | B: CE +1 |
| Pilihan 3F A / B / C, dengan `ym1_foto_janji` | −10 / +5 / +5 | `@promise_broken_gx` / `@promise_kept_gx`, pola yang sama dengan ST-MS3 |
| Pilihan 3F A / B / C, tanpa janji | −4 / +1 / +3 | — |
| Pilihan 3S A / B / C | −2 / 0 / +3 | — |
| Pilihan 4 A / B / C | −1 / +2 / +2 | — |
| Pilihan 5 A / B / C | 0 / 0 / 0 | Hanya flag. Penutup tidak diberi skor |
| Pilihan 5X A / B | +1 / 0 | — |

**Rentang total:**

| Jalur | Terendah | Tertinggi |
|---|---|---|
| FOTO, dengan janji | −12 | +10 |
| FOTO, tanpa janji | −6 | +8 |
| TANPA FOTO | −4 | +8 |

Batas atas +10 sama dengan EA3 dan Hari 6. Angka −12 hanya bisa dicapai pemain yang mengingkari janji yang ia ucapkan
sendiri di YM1; −10 di antaranya adalah penalti janji standar, bukan angka baru.

**Kunci config baru:** `ym3_min_gx` = 60 (tabel gate bible §4).

---

## LAMPIRAN C — CATATAN BUDAYA DAN FAKTA YANG PERLU DIVALIDASI

| Elemen | Klaim | Status |
|---|---|---|
| Dosen memuji satu mahasiswa dan membandingkannya dengan yang lain di depan umum | Terjadi di banyak budaya akademik; di sini dipakai sebagai pelanggaran topik tabu Yang Mei | Generalisasi; jangan ditulis di laporan sebagai "kebiasaan dosen Tiongkok" |
| 哪里哪里 (*nǎlǐ nǎlǐ*) | Bentuk merendah saat dipuji; kini terasa agak formal | Umum; cek apakah wajar untuk mahasiswa |
| 作品可以拍。我，不行。 | Menolak difoto dengan sopan tapi tegas | Cek penutur asli: apakah 不行 terlalu keras di depan umum. Kalau iya, 不太方便 lebih halus, tapi adegannya butuh penolakan yang jelas |
| Izin memotret orang | Mengikuti Lampiran C Hari 6 (Pasal 1018–1019 Civil Code RRT) | Mengikuti Hari 6 |
| Izin memakai rekaman suara orang | Pasal 1023 Civil Code RRT menyebut perlindungan suara dirujuk ke ketentuan hak potret | **Belum kucek ke teks resmi.** Cek sebelum masuk laporan |
| 鸣谢 (*míngxiè*) | "Terima kasih kepada", lazim di papan pameran dan kredit | Umum |
| Petir 3 detik diulur 40 kali = 2 menit | 3 × 40 = 120 detik | Benar |
| "Nadanya D, agak sumbang" | Gemuruh petir tidak punya nada tunggal yang jelas; setelah diulur dan diolah, satu frekuensi bisa ditonjolkan | Kebebasan artistik; masuk akal untuk karya olahan |

---

## LAMPIRAN D — KASUS UJI (BVA)

| No | Input | Hasil yang diharapkan |
|---|---|---|
| T1 | `GX:103 = 59` vs `60` pada H55 Siang | Tidak terpicu vs terpicu |
| T2 | `RUMOR = 1` vs `2` | Terpicu vs tidak |
| T3 | `LN:103 = 39` vs `40` | Terpicu vs tidak |
| T4 | `MH = 14` vs `15` | Tidak terpicu vs terpicu |
| T5 | H54, H55, H56, H57 Siang | Hanya H55 dan H56 |
| T6 | `ym2_done` tidak ada | YM3 dan fallback-nya tidak terpicu |
| T7 | YM3 vs 1482 di H55 (prioritas 55, bukan Pagi) | YM3 di Siang, 1482 di Malam |
| T8 | YM3 vs event 10 di H55 Siang (prioritas 40) | YM3 menang. **Setelah tambal** Lampiran F, event 10 tidak muncul lagi sesudah H54 |
| T9 | `ym1_jalur_foto` saja / + `ym1_hapus` / `ym1_jalur_sketsa` | 3F / 3S / 3S |
| T10 | 3F A dengan dan tanpa `ym1_foto_janji` | −10 dan `ym3_janji_ingkar` / −4 tanpa flag janji |
| T11 | 3F B dan C dengan dan tanpa `ym1_foto_janji` | +5 dan `ym3_janji_ditepati` / +1 dan +3 |
| T12 | `ym1_foto_tanpa_janji` + 3F A | −4; tidak pernah menyetel `ym3_janji_ingkar` |
| T13 | `ym3_foto_ditunjukkan` | 5X, bukan 5; Adegan 6 varian pintu tertutup; `ym3_done` tetap terset |
| T14 | `ym3_suara_tolak` | Baris "Ini bukan untuk suaranya" muncul; nama tetap di papan |
| T15 | Tidak ada satu pun flag nama Hari 6 (termasuk `d6_nama_diam` dan pemain yang melewati Hari 6) | Varian ruang kosong; `ym3_nama_baru` |
| T16 | `ym2_ketukan` / `ym2_hitung` / `ym2_desak`, lalu Pilihan 4 B | Baris telunjuk / baris hitungan / tanpa baris tambahan |
| T17 | Semua kombinasi pilihan per jalur | Total sesuai tabel rentang Lampiran B |
| T18 | H55–56 lewat, `ym2_done` ada | Fallback H57 (Pagi atau Siang); `ym3_missed` |
| T19 | YM3 selesai, lalu ST-MS5A H58 | Pesan "terbuka satu senti" dan celah pintu muncul |
| T20 | `d6_galeri_yangmei`, `ym1_foto_hak_dia`, `ym1_foto_tanpa_janji`, dengan dan tanpa catatannya | Barisnya muncul hanya di jalur FOTO dan hanya bila ada catatannya; angka tidak berubah |

---

## LAMPIRAN E — KEPUTUSAN DIO

| # | Hal | Default |
|---|---|---|
| S1 | ID dan node | Alias `1532`, fallback `1537`; node 18000–18299. Belum dikonfirmasi |
| S2 | Isi karya | Rekaman badai yang diulur, dengan frasa viola YM1 yang akhirnya punya sambungan. Judul 《还没写完》 mengulang kalimat pembuka YM1 ("Belum selesai ditulis"). Kalau mau karya lain, Adegan 1 dan 4 harus ditulis ulang |
| S3 | **Janji foto dan J** | Naskah memakai pola MS3: flag + `@promise_kept_gx` / `@promise_broken_gx`. **Di kode sekarang pola itu mengubah Guanxi, tapi tidak masuk J**, karena `EndingRules.PromiseBalance` hanya menghitung `tbl_promises`. Akibatnya janji MS3 pun saat ini tidak terhitung untuk E1. Dua pilihan: (a) biarkan, janji cerita hanya mengubah Guanxi; (b) tambah aksi `RECORD_PROMISE:<npc>:kept\|broken` yang menulis baris berstatus 1/2 langsung ke `tbl_promises`, lalu pakai di MS3 dan YM3. Aku condong ke (b). Di simulasi 22 Des profil yang mencapai E1 sudah punya J 13 dan 16, jadi ambang 3 hampir tidak terpengaruh; yang bertambah adalah bobot janji yang diingkari. Tetap perlu simulasi ulang |
| S4 | `ym3_done` saat janji diingkari | Tetap terset. Arc selesai, dengan luka. Karena itu pesan hangat di MS5A tetap muncul; Adegan 6 varian "pintu bergeser" dibuat supaya pesan itu masih masuk akal. Alternatif: buat varian pesan MS5A untuk `ym3_foto_ditunjukkan` |
| S5 | Gate 60 | Dari bible. Kalibrasi ulang bersama YM2 (S2 di sana) |
| S6 | Figuran baru | Tang Laoshi dan Lin Yue. Hanya muncul di sini, tanpa ID NPC |
| S7 | Romansa tersirat | Tiga penanda: "Aku melihatnya" (5 B), kamera yang dibalik (5 C), dan ketukan terakhir. Tanpa label |
| S8 | Ia masih takut | Karyanya tidak menyembuhkan apa pun ("怕。"). Kalau ini diubah jadi sembuh, event 1475 di H57 ikut rusak |

---

## LAMPIRAN F — CALLBACK DAN TAMBAL

| Sasaran | Flag | Isi |
|---|---|---|
| **Event 1475** (H57 Malam, dua hari sesudah YM3) | `ym3_done` | Tanpa tambal, event ini terasa seperti YM3 tidak pernah terjadi. Usul: ganti pesan node 16078 menjadi "打雷了。" *(Dǎ léi le. — "Petir.")* lalu "这个是 E。" *(Zhège shì E. — "Yang ini E.")*, dan node 16079 menjadi *"Beberapa detik kemudian: '也不准。' (Yě bù zhǔn. — 'Sumbang juga.')"* |
| **Event 10** (Glitch Seni) | — | Batasi `max_day` ke 54. Sekarang jendelanya H1–60, jadi "sebelum tim kurator tiba" bisa muncul sesudah pameran selesai |
| ST-MS5A | `ym3_done` | Sudah ditulis. Tidak perlu perubahan |
| ST-MS5B, epilog Yang Mei | `ym3_foto_izin` / `_tanpa_foto` / `_dibalik`; `ym3_foto_ditunjukkan`; `ym3_nama_baru` | Tiga gambar penutup untuk varian `tuntas`, satu varian luka, satu varian "nama yang datang terlambat" |
