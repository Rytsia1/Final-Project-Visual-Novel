# ST-YM1 — RUANG LATIHAN (Arc Yang Mei, beat 1, Hari 26–29)

**Konvensi naskah** sama dengan `st_ea2_kabar_dari_rumah.md`, `ev148x_pintu_arc.md`, `day6_kota_lama.md`, dan
`st_ms3_krisis_tengah.md`. Teks biasa = narasi Devano (orang pertama, lampau); `NAMA:` = dialog; `*(…)*` = pinyin +
terjemahan; **▸ PILIHAN**; **[JIKA …]**; **⤷ GABUNG**; `flag:`; `efek:`. Yang Mei berbicara bahasa Indonesia yang rapi
dan agak baku (aku/kamu), dengan serpihan Mandarin; bahasa Inggrisnya tertata seperti buku pelajaran. Hanya dua baris
yang punya varian LP (lihat Lampiran E, S13); selebihnya Mandarin selalu diberi subtitle. Gerbang memakai nama kunci
config. Angka mengikuti rentang dialog Hari 6 dan EA1–EA2 (Guanxi −2 s.d. +5).

**Jenis event:** story event arc, ukuran **M** (4 adegan + 1 adegan fallback), beat pertama arc Yang Mei
(`story_bible_dan_tabel_gate.md` §4). Romansa hanya **tersirat**: lewat jeda, kata yang dipilih, dan hal yang tidak
dikatakan; tidak pernah dilabeli dan tidak pernah diberi skor.

**Judul dan lokasi berbeda dari bible.** Bible menamai beat ini "Studio" dan menaruhnya di ruang kerja Yang Mei.
ST-MS3 sudah memakai studio lukis di lantai empat sebagai tempat yang **baru pertama kali** dilihat Devano. Maka YM1
dipindahkan ke **ruang latihan musik** (pintu 1491 sudah menaruh Devano di koridornya). Studio tetap utuh untuk MS3.
Ini keputusan penyusun yang diterima Dio secara garis besar (9 Des); lihat Lampiran E, S5.

**Fungsi cerita:** Arc Yang Mei tidak bertanya apakah ia bisa ditolong. Ia bertanya **siapa yang boleh melihatnya dan
siapa yang memutuskan**. Arc Edelweiss mengajarkan menerima; arc ini mengajarkan sebaliknya: ada orang yang tidak bisa
ditonton. Aturannya satu: *jangan menjawab atas namanya, tanyakan padanya.* YM1 memberi Devano satu gambar tentang
Yang Mei (tawanya) yang bisa ia perlakukan sebagai miliknya atau sebagai milik Yang Mei. Bila `d6_foto_yangmei`, gambar
itu ada di kameranya. Bila tidak, gambar itu ada di buku sketsa Yang Mei dan jatuh terbuka di depan matanya.

**Keputusan Dio yang dipakai:** romansa hanya tersirat dan hanya untuk Yang Mei dan Edelweiss; dunia sepenuhnya
fiktif (Canghai, kampus Lanwan); aturan *narrative restraint* (motif tidak dijelaskan; ketakutan Yang Mei pada petir
**tidak disebut sama sekali** di beat ini). Tiga keputusan penyusun diterima dengan "oke" tetapi belum dikonfirmasi
satu per satu: lokasi ruang latihan, janji foto berumur panjang, dan isi karya YM3 (instalasi rekaman badai; YM1 tidak
menyentuhnya). Semuanya ada di Lampiran E.

**Motif yang ditanam untuk beat berikutnya:** (1) *"Kalau minta dulu."* (kalimat penutup; ST-MS3 mengulangnya);
(2) frasa viola yang **belum punya ujung**; di akhir ia berhenti satu nada lebih jauh; (3) ruang latihan **kedap suara**
("tidak ada suara dari luar"), disebut sebagai alasan pilihan ruangan, tanpa alasan lain; (4) **janji foto** berumur
panjang (ditagih YM3); (5) **tangan di tiang** pada halaman sketsa; (6) pintu yang tidak ditutup sampai berbunyi klik;
(7) lelucon "biola yang kebanyakan makan" sebagai milik berdua.

**Dasar data survei:** tidak ada butir survei baru. Dasar budayanya adalah norma foto di Lampiran C Hari 6 (memotret
orang perlu izin, walaupun subjeknya teman) dan Hari 4 (nama). Konsep yang diajarkan: *izin dan batas*.

---

## METADATA EVENT

| Field | Nilai |
|---|---|
| ID | `ST-YM1` (alias numerik sementara `1530`; fallback `1535`; lihat Lampiran E, S3) |
| Trigger | `BLOCK_START`, blok **Siang** pada **H26** (hari kerja; Siang H25 sering terkunci AK-02). Cadangan: Siang **H28** dan **H29**, lalu jendela cadangan bible §6: Siang **H31–H32**. Naskah ditulis untuk sore hari kerja tanpa menyebut nama hari |
| Prioritas / ulang | 60 / `ONCE`. Di bawah main story. Maksimal satu story event per hari. Bila EA2 (cadangan Malam H25–28) atau LH1 memenuhi syarat di hari yang sama, yang jendelanya lebih dulu habis maju lebih dulu (EA2 H28, YM1 H29 → H32) |
| Syarat (gate) | `KNOWN:103` **dan** `GX:103 >= @ym1_min_gx` (= 30) **dan** `rumor_level < 2` **dan** `LN:103 < 40` **dan** `MH >= @withdrawn_mh_below` **dan** `PRESENT:103`. Tanpa `prereq` |
| NPC | Yang Mei (103) |
| Lokasi | Gedung Seni, lantai dua: percabangan tangga, koridor buntu, ruang latihan paling ujung |
| Node | 17600–17799 (fallback di 17790) |
| Saat event mulai | membaca `dr_ym1_diam` / `dr_ym1_pujian_keras` / `dr_ym1_pergi`, `d6_foto_yangmei`, `d6_biarkan_momen`, `helped_yang_mei_art`, `lb24_oleh_yangmei`, `d6_nama_*`, dan LP; tidak ada perubahan stat |
| Saat event selesai | `SET_FLAG ym1_done = 1` dan `ym1_pintu_celah = 1` (bila hanya fallback: `ym1_missed = 1`, tanpa `ym1_done`) |
| Blok | Event memakai satu blok. Efek aktivitas tidak diterapkan; hanya efek di Lampiran B |
| Aturan Burnout | `blocked_by_status = Burnout`; event ditunda ke blok berikutnya di dalam jendela. Jika jendela habis, jalur fallback |
| Bila terlewat | `fb_ST-YM1` menyetel `ym1_missed`; arc **tertutup** (YM2 dan YM3 tidak terpicu; tidak ada fallback untuk keduanya). Pintu 1491 tidak diperlukan: bila ketiga flag `dr_ym1_*` kosong, Adegan 1 memakai varian "tanpa pintu" |

**Kenapa H26 Siang:** Yang Mei kembali pada H24 Malam (1455) dan tidak ada kuliah yang menahannya di akhir minggu
kerja. Event 1464 ("kembali ke kelas") baru berlangsung pada H25 Pagi, jadi YM1 jatuh setelahnya. H29 Malam (1466,
malam sebelum UTS) sengaja **tidak** dipakai sebagai cadangan: ruang latihan di malam sebelum ujian akan terbaca salah.

---

## ADEGAN 1 — FRASA YANG BERHENTI

*Gedung Seni, lantai dua. Sore.*

Jalan pintas dari kantin ke perpustakaan lewat Gedung Seni: masuk dari pintu samping, naik satu tangga, keluar lewat jembatan penghubung di lantai dua. Di puncak tangga itu ada satu koridor yang bercabang ke kiri dan berakhir di tembok. Tidak ada kelas di sana, hanya deretan pintu ruang latihan, dan hampir tidak ada yang berbelok ke arah itu.

Aku tidak berniat berbelok. Lalu aku mendengarnya.

Satu frasa viola, dimainkan pelan. Naik, naik, turun, lalu berhenti di satu titik seperti ada yang menahan bahunya. Diulang dari awal. Berhenti di titik yang sama.

Aku berbelok.

**[JIKA `dr_ym1_diam`]**
> Pintu di ujung koridor sekarang terbuka selebar bahu, lebih lebar dari terakhir kali. Dia melihatku sebelum aku mengetuk dan tidak menurunkan busurnya. Hanya matanya yang pindah, dari aku ke not di dudukan, lalu kembali ke aku.
>
> **[JIKA LP ≥ 10]** YANG MEI: "先别说好听。还没写完呢。" *(Xiān bié shuō hǎotīng. Hái méi xiě wán ne. — "Jangan bilang bagus dulu. Belum selesai ditulis.")*
> **[JIKA LP < 10]** YANG MEI: "Please don't say it's good yet. It isn't finished."
>
> Aku bahkan belum membuka mulut.

**[JIKA `dr_ym1_pujian_keras`]**
> Pintunya tinggal sejengkal. Sebelum aku sempat mengangkat tangan, daun pintu bergeser dan separuh wajahnya muncul di celah. Matanya tidak ke arahku. Matanya ke belakangku: koridor ke kiri, koridor ke kanan, mulut tangga. Kosong. Baru setelah itu pintunya dibuka.
>
> YANG MEI: "就你一个人？" *(Jiù nǐ yí ge rén? — "Cuma kamu sendiri?")*
> AKU: "Cuma aku."
> YANG MEI: "Aku tahu. Aku tetap harus memeriksa."
>
> Nadanya biasa saja, seperti orang yang membaca denah evakuasi di dinding hotel.

**[JIKA `dr_ym1_pergi`]**
> Pintunya setengah terbuka, persis seperti terakhir kali. Dia tidak berhenti main. Frasa itu dimainkan sampai titiknya, baru dia menurunkan busur dan menoleh, bukan ke aku, hanya ke arah pintu.
>
> YANG MEI: "Waktu itu kamu menutup pintunya sendiri." Jeda. "Biasanya orang tidak melakukan itu."

**[SELAIN ITU: tidak ada satu pun flag `dr_ym1_*`]**
> Pintunya setengah terbuka. Dari celah itu aku bisa melihat sebagian bahu, ujung busur, rambut merah yang diikat tinggi, dan pita putih gading yang miring sedikit karena kepalanya menunduk ke dudukan not. Dia belum melihatku. Frasa itu mulai lagi dari awal.
>
> Aku mengetuk kusen. Satu kali, dengan buku jari.
>
> Busurnya terlepas dari senar dengan bunyi seperti benang yang tertarik.
>
> YANG MEI: "啊——你。" *(Ā — nǐ. — "Ah — kamu.")* "Ini ruang latihan. Tidak ada yang lewat sini. Ujungnya buntu."
> AKU: "Aku mau ke perpustakaan."
> YANG MEI: "Lewat sini tidak ke perpustakaan."
> AKU: "Aku baru tahu."
> Telinganya memerah. Dia tidak menyuruhku pergi.

### ⤷ GABUNG

YANG MEI: "Tutup pintunya." Dia sudah mengangkat viola ke bahu lagi. "Kalau terbuka aku tidak bisa main."

---

## ADEGAN 2 — BIOLA YANG KEBANYAKAN MAKAN

*Ruang latihan. Beberapa menit kemudian.*

Aku menutup pintu dari dalam. Bunyi koridor hilang: langkah di tangga, seseorang tertawa di jembatan penghubung, mesin penjual minuman di lantai bawah. Hilangnya seperti kedua telinga disumbat kain.

Ruangannya sempit. Piano tegak yang tutupnya sudah pudar di bagian tepi, dua kursi lipat, satu standar not, dan di meja di bawah jendela sebuah buku sketsa dengan sampul tertutup. Dinding dilapisi panel kain berwarna krem sampai setinggi bahu.

AKU: "Sepi sekali di sini."

YANG MEI: "Itu alasanku memilih ruangan ini." Dia memeriksa sesuatu di leher viola yang kelihatannya tidak perlu diperiksa. "Tidak ada suara dari luar."

Dia mendorong sebuah kursi lipat setengah meter ke arahku dengan ujung sepatu, tanpa melihat kursinya. Aku duduk.

**[JIKA `lb24_oleh_yangmei`]**
> YANG MEI: "Kue keringnya... ada masalah?"
> AKU: "Habis dalam sehari."
> YANG MEI: "Itu bukan jawaban untuk pertanyaanku."
> AKU: "Tidak ada masalah."
> Dia mengangguk satu kali, seperti mencentang sesuatu.

**[JIKA `helped_yang_mei_art`]**
> YANG MEI: "Kamu pernah melihat sesuatu yang kubuat sebelum selesai."
> AKU: "Iya."
> YANG MEI: "Dan itu tidak ke mana-mana."
> Itu bukan pertanyaan. Aku tidak menjawabnya, dan dia tidak kelihatan menunggu jawaban.

Dia menurunkan busur ke pangkuan. Frasa tadi masih menggantung di ruangan, atau begitulah rasanya, walaupun tidak ada lagi yang memainkannya.

AKU: "Itu biola?"

YANG MEI: "Viola." *(中提琴 — zhōngtíqín)* Dia mengangkatnya setengah dari pangkuan supaya aku melihat lekuk badannya. "Lebih besar sedikit. Suaranya lebih rendah. Orang jarang membedakannya sampai mereka mendengarnya sendiri."

AKU: "Jadi viola itu biola yang... kebanyakan makan?"

Dia tidak langsung bereaksi. Wajahnya melakukan sesuatu yang tidak kuduga: satu sisi pipinya naik, bibirnya mengeras seperti orang yang menahan bersin, dan sesudah setengah detik yang kelihatan sangat lama, tahanan itu menyerah.

Dia tertawa.

Bukan tawa yang dipakainya di gerbang pagi itu, yang rapi dan berhenti di tempat yang tepat. Yang ini tidak punya tempat berhenti. Kepalanya terlempar ke belakang, matanya terpejam, busur di tangan kanannya terangkat sampai hampir menyentuh lampu langit-langit, dan suaranya naik jauh lebih tinggi dari suara mana pun yang pernah kudengar darinya.

YANG MEI: "Maaf — maaf, aku —" Telapak tangannya menutup mulut. Bahunya masih berguncang. "Biola yang kebanyakan makan." Dia mengulang kalimat itu dengan suara yang sudah menyerah, dan tertawa lagi.

Lalu dia menarik napas, mengangkat busur, dan menurunkan satu nada dari senar yang paling rendah: panjang, tebal, melorot di ujungnya, seperti seseorang yang duduk terlalu cepat setelah makan malam.

YANG MEI: "Begini bunyinya." Wajahnya serius. Selama dua detik. Lalu tidak.

Aku tertawa juga. Tidak ada yang memutuskan itu.

Waktu akhirnya reda, dia menyeka sudut matanya dengan buku jari dan menurunkan busur, sedikit malu pada tangannya sendiri.

`flag: ym1_tertawa`

---

## ADEGAN 3A — DI KERETA *(hanya jika `d6_foto_yangmei`)*

*Ruang latihan.*

Keheningan sesudah tawa itu tidak canggung, tapi ia punya tepi.

Kameraku ada di tas, di bawah kursi, ritsletingnya tertutup. Tanganku di lutut. Aku baru sadar bahwa aku sudah memeriksa keduanya, dan dari caranya matanya mengikuti mataku ke arah tas, dia sudah lebih dulu menyadarinya.

YANG MEI: "Kamu tidak memotret."

AKU: "Tidak."

Dia mengangguk pelan dan meletakkan busur melintang di pangkuan.

YANG MEI: "Di kereta, kamu memotret. Aku dengar."

Itu bukan pertanyaan.

AKU: "Iya."

YANG MEI: "Aku tidak marah." Jeda. "Sejak itu aku sudah memikirkannya, dan aku belum tahu apakah seharusnya aku marah."

Dia memandang busurnya, bukan aku.

**[JIKA LP ≥ 10]** YANG MEI: "我想看看。可以吗？" *(Wǒ xiǎng kànkan. Kěyǐ ma? — "Aku mau lihat. Boleh?")*
**[JIKA LP < 10]** YANG MEI: "I'd like to see it. If that's all right."

Tangannya tidak naik ke pita. Aku memperhatikan itu.

`flag: ym1_jalur_foto`

### ▸ PILIHAN 1 — Kamera

**A. [Ambil kamera, buka fotonya, serahkan]**
> Aku mengambil kamera dari tas, menyalakannya, dan menggeser galeri sampai ke foto itu. Hanya sampai foto itu. Jempolku tidak berhenti di foto lain, dan aku tahu dia memperhatikan itu juga. Lalu aku menyerahkan kamera dengan layar menghadapnya.
> `flag: ym1_foto_serah`
> `efek: Guanxi(103) +1`

**B. ["Aku hapus saja. Sekarang."]**
> AKU: "Aku hapus saja. Sekarang."
> Aku sudah menekan tombolnya sebelum dia menjawab. Layar bertanya apakah aku yakin. Aku yakin. Dua detik.
> Dia tidak bergerak.
> YANG MEI: "Aku tadi bilang... aku mau lihat."
> AKU: "Maaf, aku —"
> YANG MEI: "Tidak apa-apa." Senyum itu muncul: tenang, dewasa, tanpa celah, senyum yang kulihat di gerbang pagi itu. Belum pernah kulihat dia memakainya di ruangan ini. "Terima kasih sudah bertanggung jawab."
> Dia mengangkat violanya ke bahu lagi. Aku memasukkan kamera ke tas, dan ritsletingnya berbunyi lebih keras dari seharusnya.
> `flag: ym1_hapus`
> `efek: Guanxi(103) −2`
> *(Pilihan 2 dilewati; lanjut ke Adegan 4.)*

**C. ["Boleh. Kalau setelah lihat kamu mau aku hapus, bilang saja. Saat itu juga."]**
> Dia menatapku sebentar, seperti orang yang menemukan satu anak tangga lebih banyak daripada yang dia kira. Aku mengambil kamera, membuka fotonya hanya sampai foto itu, dan menyerahkannya.
> `flag: ym1_foto_tawar`
> `efek: Guanxi(103) +2`

### ⤷ GABUNG *(A dan C; B melewati bagian ini)*

Dia memegang kamera dengan dua tangan, hati-hati, seperti memegang gelas yang terlalu penuh. Layar kecilnya memantulkan sedikit cahaya ke dagunya. Dia tidak menggeser ke foto lain. Dia tidak memperbesar. Dia hanya melihat, terlalu lama untuk satu foto.

Aku tahu isi foto itu tanpa perlu melihatnya. Kepalanya terlempar ke belakang. Matanya setengah terpejam. Tidak ada yang ia atur.

Dia memiringkan kepalanya sendiri, sedikit, mencocokkan sudutnya dengan layar.

YANG MEI: "Kepalaku seperti mau lepas." Napasnya keluar pendek, hampir tawa, tapi bukan yang tadi. Lalu dia diam.

YANG MEI: "Aku tidak tahu aku bisa kelihatan begini."

Dia mengembalikan kamera dengan dua tangan, layar masih menyala.

YANG MEI: "Jangan dihapus."

**[JIKA `ym1_foto_tawar`]**
> AKU: "Kamu boleh bilang hapus. Aku sudah bilang tadi."
> YANG MEI: "Aku ingat. Aku tidak mau."

YANG MEI: "Tapi jangan ditunjukkan. Ke siapa pun. Walaupun mereka minta. Walaupun mereka bilang bagus." Jeda. "Walaupun kamu sendiri merasa itu bagus."

Aku tidak pernah mengatakan apa pun soal foto itu kepada siapa pun. Dia tetap tahu.

### ▸ PILIHAN 2 — Yang Kujanjikan

**A. ["Aku janji."]**
> AKU: "Aku janji."
> Dia mengangguk satu kali.
> **[JIKA salah satu dari `d6_nama_ucap`, `d6_nama_tanya`, `d6_nama_canda`, `d6_nama_duatangan`, `d6_nama_perbaiki`]**
> > YANG MEI: "诺。" *(Nuò. — "Janji.")* Dia mengucapkannya pelan, hampir tidak kepadaku. Aku tidak menjawab. Tidak ada yang perlu dijawab.
> `flag: ym1_foto_janji`
> `efek: Guanxi(103) +1`

**B. ["Tidak akan ada yang lihat kecuali kamu yang bilang boleh. Dan kalau kamu berubah pikiran, bilang saja hapus."]**
> Dia menatapku lama.
> YANG MEI: "Kalau aku berubah pikiran."
> AKU: "Iya."
> YANG MEI: "Aku tidak memintamu menambahkan bagian itu." Jeda. "Aku ingat."
> `flag: ym1_foto_janji`, `flag: ym1_foto_hak_dia`
> `efek: Guanxi(103) +2`

**C. ["Aku simpan saja. Aku tidak mau janji."]**
> Dia menatapku sebentar.
> YANG MEI: "Itu bukan janji."
> AKU: "Bukan."
> YANG MEI: "Kenapa?"
> AKU: "Aku tidak tahu apa yang akan kulakukan kalau ada yang memaksa. Aku tidak mau mengucapkan sesuatu yang belum tentu bisa kupegang."
> Dia diam cukup lama.
> YANG MEI: "...Itu jujur." Kepalanya miring sedikit. "Aku lebih suka itu daripada janji yang gampang. Tapi kamu tahu apa yang kuminta."
> AKU: "Tahu."
> `flag: ym1_foto_tanpa_janji`
> `efek: Guanxi(103) +1`

### ⤷ GABUNG

Kamera kembali ke tas. Aku menutup ritsletingnya pelan-pelan, dan dia memperhatikan sampai selesai.

---

## ADEGAN 3B — SATU HALAMAN *(jika bukan `d6_foto_yangmei`)*

*Ruang latihan.*

Dia berbalik untuk menaruh viola di atas meja. Sikunya mengenai ujung buku sketsa. Buku itu meluncur, jatuh dari tepi meja, dan mendarat terbuka di lantai, kira-kira satu langkah dari kakiku.

Kami berdua tidak bergerak.

Halaman yang terbuka tidak berisi pemandangan, tidak berisi apa pun yang bisa diberi nama dari jauh. Garis-garis kuning yang tipis dan sejajar, miring, melintang di atas dua wajah. Wajah-wajahnya hanya dua bentuk oval dengan sedikit bayangan. Salah satunya menengadah, mulutnya terbuka. Tidak ada garis pensil untuk mata. Di tepi kanan ada satu tangan yang menggenggam sebuah tiang. Hanya tangannya, dan itu satu-satunya bagian di halaman itu yang digambar dengan teliti sampai ke ruas-ruas jarinya.

Aku tahu kereta mana itu.

Dia tidak membungkuk untuk mengambilnya. Matanya pindah dari halaman itu ke aku, lalu ke halaman itu lagi.

`flag: ym1_jalur_sketsa`

### ▸ PILIHAN 1S — Halaman yang Terbuka

**A. ["Boleh aku lihat?"]**
> AKU: "Boleh aku lihat?"
> Dia diam sebentar.
> YANG MEI: "Satu halaman itu saja."
> Dia yang mengambil buku itu dari lantai, membalikkannya, dan memegangnya dengan dua tangan, memutarnya sedikit ke arahku supaya garis kuning itu menghadap dengan benar. Tidak diserahkan. Hanya diperlihatkan.
> `flag: ym1_sketsa_tanya`
> `efek: Guanxi(103) +2`

**B. [Mengalihkan mata ke jendela]**
> Aku mengalihkan mata ke jendela. Dari sini atap perpustakaan kelihatan, dengan satu antena yang miring. Aku menghitung jendela di lantai paling atas gedung di seberang. Delapan. Aku sudah sampai di delapan untuk kedua kalinya ketika aku mendengar kertas bergeser.
> Suaranya tidak datang dari lantai. Dia sudah mengangkat bukunya.
> YANG MEI: "Kamu tidak melihat."
> AKU: "Belum ada yang bilang boleh."
> Jeda yang panjang. Antena di atap perpustakaan tetap miring.
> YANG MEI: "...Boleh."
> Dia memegang buku itu dengan dua tangan dan memutar halamannya ke arahku. Tidak diserahkan. Hanya diperlihatkan.
> `flag: ym1_sketsa_biar`
> `efek: Guanxi(103) +4`

**C. ["Ini bagus. Kamu harus tunjukkan ke orang-orang."]**
> Dia sudah membungkuk dan mengambil bukunya sebelum aku selesai bicara. Halamannya terlipat ke arahnya dan bukunya menutup.
> YANG MEI: "Itu cuma coretan." Suaranya rata. "Bukan untuk ditunjukkan."
> Dia memasukkan buku itu ke tasnya, bukan menaruhnya di meja.
> `flag: ym1_sketsa_tutup`
> `efek: Guanxi(103) −1`
> *(Sisa Adegan 3B dilewati; lanjut ke Adegan 4.)*

### ⤷ GABUNG *(A dan B; C melewati bagian ini)*

YANG MEI: "Kereta. Di terowongan." Dia memandang halaman itu, bukan aku. "Aku tidak punya fotonya. Jadi aku menggambarnya sebelum lupa."

AKU: "Aku juga tidak memotret."

YANG MEI: "Aku tahu." Jeda. "Tanganmu di tiang."

Itu saja. Dia tidak menjelaskan kenapa tangan itu digambar lebih teliti daripada wajah-wajahnya, dan aku tidak bertanya.

Dia menutup buku itu sendiri, pelan. Telapak tangannya tetap di sampulnya lebih lama dari yang perlu.

---

## ADEGAN 4 — KALAU MINTA DULU

*Ruang latihan. Menjelang petang.*

Cahaya di jendela sudah bergeser ke dinding sebelah.

**[JIKA bukan `ym1_hapus` dan bukan `ym1_sketsa_tutup`]**
> Dia memainkan frasa itu sekali lagi sebelum aku pergi. Aku tidak memintanya dan dia tidak bilang kenapa. Naik, naik, turun, lalu titik berhenti itu. Busurnya tinggal di senar. Dia menunggu sesuatu yang tidak datang, dan setelah beberapa detik dia mengangkatnya.

**[JIKA `ym1_hapus` atau `ym1_sketsa_tutup`]**
> Dia mengangkat violanya ke bahu, tapi tidak memainkan apa-apa. Busurnya diletakkan di atas senar dan dibiarkan di sana.

Aku berdiri. Kursi lipatnya berderit di lantai.

### ▸ PILIHAN 3 — Pamit

**A. ["Boleh aku ke sini lagi?"]**
> AKU: "Boleh aku ke sini lagi?"
> Dia memandangku sebentar, seperti orang yang diberi soal yang dia kira sudah hafal jawabannya.
> YANG MEI: "Kamu bisa ke sini lagi." Jeda. "Kalau minta dulu."
> `flag: ym1_minta`
> `efek: Guanxi(103) +1`

**B. [Mengangguk, mengambil tas, pergi]**
> Aku mengangguk padanya, mengambil tasku, dan sudah memegang gagang pintu ketika dia bicara tanpa menoleh.
> YANG MEI: "Kamu bisa ke sini lagi." Jeda. "Kalau minta dulu."
> `flag: ym1_pamit_diam`

**C. ["Aku tidak akan mampir lagi, kecuali kamu yang minta."]**
> AKU: "Aku tidak akan mampir lagi, kecuali kamu yang minta."
> YANG MEI: "Aku tidak bilang begitu." Dia terdengar sedikit terganggu, tapi bukan kepadaku. "Kamu bisa ke sini lagi." Jeda. "Kalau minta dulu."
> `flag: ym1_mundur`
> `efek: CE +1`

### ⤷ GABUNG

**[JIKA `ym1_hapus`]** Dia mengatakannya dengan nada orang yang membacakan peraturan gedung.

Aku tidak tahu apakah kalimat kedua itu syarat atau izin. Mungkin keduanya.

### Lorong

Aku menarik pintu dari luar. Tanganku berhenti sebelum bunyi klik. Aku tidak memutuskan itu; tanganku saja yang berhenti. Celahnya selebar jari, dan dari dalam tidak ada yang menyuruhku menutupnya.

Pintu itu memang kelihatannya sudah lama tidak menutup rapat. Mungkin kusennya.

**[JIKA bukan `ym1_hapus` dan bukan `ym1_sketsa_tutup`]**
> Aku baru sampai di mulut jembatan penghubung ketika suara viola mulai lagi. Karena celah itu, suaranya sampai ke sini, tipis, seperti datang dari ruangan yang jauh lebih besar. Naik, naik, turun. Aku berhenti untuk mendengarnya, dan frasa itu melewati titik tempat dia selalu berhenti. Satu nada. Mungkin dua. Lalu berhenti lagi, di tempat yang baru.

**[JIKA `ym1_hapus` atau `ym1_sketsa_tutup`]**
> Aku tidak mendengar apa-apa sampai aku sudah di mulut jembatan penghubung. Lalu viola itu mulai, dari awal, sampai titik yang sama. Berhenti di tempat yang sama.

Perpustakaan yang sebenarnya masih menungguku, di seberang jembatan.

`flag: ym1_done`
`flag: ym1_pintu_celah`

---

## FALLBACK — `fb_ST-YM1` (jika jendela habis tanpa memenuhi syarat)

*Perpustakaan, lantai satu. Sore. Satu paragraf.*

Hari itu aku sampai di perpustakaan lewat jalan biasa, bukan lewat Gedung Seni. Dari kaca pintu aku melihat dua orang di meja dekat jendela: Edelweiss dengan setumpuk stabilo, dan Yang Mei di seberangnya. Yang Mei sedang tertawa. Kepalanya terlempar ke belakang dan satu tangannya menepuk meja pelan-pelan supaya tidak bersuara; Edelweiss memutar matanya dengan wajah orang yang sudah terlalu sering menyaksikan itu. Aku berdiri terlalu lama di depan pintu. Seseorang mendorongnya dari dalam dan aku minggir. Waktu aku masuk, mereka sudah serius lagi, dan Yang Mei mengangguk kepadaku dengan senyum yang benar: tenang, rapi, pantas untuk seorang kenalan.

Tidak ada yang salah. Tawa itu ada. Hanya saja bukan di depanku.

`flag: ym1_missed` *(tanpa `ym1_done`; arc Yang Mei tertutup)*
`efek: tidak ada`

---

## LAMPIRAN A — DAFTAR FLAG

| Flag | Disetel di | Dibaca oleh |
|---|---|---|
| `ym1_done` | Penutup Adegan 4 | Gate ST-YM2 (`prereq`), ST-MS3 (echo "Kalau minta dulu", sudah ada), ST-MS5A (A1, A2, A5, A6), status arc |
| `ym1_missed` | Fallback | Status arc `terlewat`/`sebagian`; YM2 dan YM3 tertutup; epilog ST-MS5B |
| `ym1_pintu_celah` | Penutup Adegan 4 | ST-YM2 (satu baris tentang celah; kode "satu senti" baru dibentuk di YM2) |
| `ym1_tertawa` | Adegan 2 | ST-YM2, ST-YM3 (lelucon "biola yang kebanyakan makan") |
| `ym1_jalur_foto` | Adegan 3A | ST-YM3 (penagihan janji foto) |
| `ym1_jalur_sketsa` | Adegan 3B | ST-YM3 (halaman sketsa, tangan di tiang) |
| `ym1_foto_serah` | Pilihan 1 A | ST-YM3 (nada, bukan jalur) |
| `ym1_foto_tawar` | Pilihan 1 C | ST-YM3 (nada) |
| `ym1_hapus` | Pilihan 1 B | ST-YM2 (Yang Mei lebih formal), ST-YM3 (foto tidak ada; ia tidak pernah melihatnya) |
| `ym1_foto_janji` | Pilihan 2 A / 2 B | **ST-YM3**: janji lisan berumur panjang yang ditagih (lihat Lampiran E, S6) |
| `ym1_foto_hak_dia` | Pilihan 2 B | ST-YM3 (Yang Mei boleh mengubah keputusan, mis. mengizinkan satu foto) |
| `ym1_foto_tanpa_janji` | Pilihan 2 C | ST-YM3 (tekanan yang sama, tanpa janji; ia tahu apa yang diminta) |
| `ym1_sketsa_tanya` | Pilihan 1S A | ST-YM3 |
| `ym1_sketsa_biar` | Pilihan 1S B | ST-YM3 (ia sendiri yang membuka halamannya) |
| `ym1_sketsa_tutup` | Pilihan 1S C | ST-YM2 (Yang Mei lebih formal), ST-YM3 |
| `ym1_minta` | Pilihan 3 A | ST-YM2 (nada pembuka) |
| `ym1_pamit_diam` | Pilihan 3 B | ST-YM2 |
| `ym1_mundur` | Pilihan 3 C | ST-YM2 |

**Dibaca dari event lain (hanya varian teks):** `dr_ym1_diam`, `dr_ym1_pujian_keras`, `dr_ym1_pergi` (pembuka Adegan 1;
bila ketiganya kosong, varian "tanpa pintu"); `d6_foto_yangmei` (memilih Adegan 3A atau 3B); `d6_nama_ucap`,
`d6_nama_tanya`, `d6_nama_canda`, `d6_nama_duatangan`, `d6_nama_perbaiki` (satu baris "诺" di Pilihan 2 A);
`lb24_oleh_yangmei` (kue kering, Adegan 2); `helped_yang_mei_art` (satu pertukaran di Adegan 2); LP (dua baris).
`d6_biarkan_momen` tidak dibaca sebagai syarat: jalur sketsa dipilih dengan `d6_foto_yangmei` **tidak** ada, supaya
pemain yang melewati Hari 6 tanpa kedua flag tetap mendapat adegan utuh. Pintu hanya referensi, bukan syarat.

**Tidak boleh bersamaan:** `ym1_jalur_foto` dan `ym1_jalur_sketsa`; `ym1_foto_janji` dan `ym1_foto_tanpa_janji`;
`ym1_hapus` dan salah satu flag `ym1_foto_janji` / `_tanpa_janji` / `_hak_dia`.

---

## LAMPIRAN B — EFEK

| Titik | Δ Guanxi(Yang Mei) | Lain |
|---|---|---|
| Jalur foto, Pilihan 1 A (serahkan kamera) | +1 | — |
| Jalur foto, Pilihan 1 B (hapus sebelum ia menjawab) | −2 | Pilihan 2 dilewati |
| Jalur foto, Pilihan 1 C (tawarkan jalan keluar dulu) | +2 | — |
| Jalur foto, Pilihan 2 A (janji) | +1 | `ym1_foto_janji` |
| Jalur foto, Pilihan 2 B (janji, hak ubah padanya) | +2 | `ym1_foto_janji` + `ym1_foto_hak_dia` |
| Jalur foto, Pilihan 2 C (jujur, tanpa janji) | +1 | `ym1_foto_tanpa_janji` |
| Jalur sketsa, Pilihan 1S A (bertanya) | +2 | — |
| Jalur sketsa, Pilihan 1S B (menunggu ia yang membuka) | +4 | — |
| Jalur sketsa, Pilihan 1S C (memuji dan menyuruh menunjukkan) | −1 | halaman ditutup |
| Pilihan 3 A (bertanya boleh datang lagi) | +1 | — |
| Pilihan 3 B / C | 0 | C: CE +1 |

**Rentang total dialog:** jalur foto −2 s.d. +5 (1 C + 2 B + 3 A); jalur sketsa −1 s.d. +5 (1S B + 3 A). Selaras dengan
EA1 (+1 s.d. +5), EA2 (−2 s.d. +5), dan Hari 6 (−2 s.d. +10), dan jauh di bawah satu aktivitas penuh (SO-01: +10).
Penalti terbesar (−2) hanya pada keputusan yang mengambil pilihan dari tangannya sebelum ia sempat memilih. Selain CE di Pilihan 3 C, tidak ada
stat lain yang berubah. Tidak ada kunci config baru selain `ym1_min_gx` (= 30, tabel gate bible §4).

**Janji tidak dicatat di `tbl_promises`.** Tabel itu bertenggat tiga hari (`SET_PROMISE_DEADLINE`). Janji foto
berlaku sampai H55–56. Lihat Lampiran E, S6.

---

## LAMPIRAN C — CATATAN BUDAYA YANG PERLU DIVALIDASI

| Elemen | Klaim | Status |
|---|---|---|
| Ruang latihan musik di Gedung Seni, lantai dua, berpanel kain dan "tidak ada suara dari luar" | Universitas biasanya punya ruang latihan yang bisa dipakai mahasiswa; kedap suara adalah alasan umum musisi memilih ruangan | Asumsi dunia (fiktif); lantai empat = studio MS3 |
| 中提琴 (zhōngtíqín) = viola; 小提琴 = biola | Benar | Aman |
| Meminta izin sebelum melihat buku sketsa pribadi | Norma umum, bukan khas budaya tertentu | Aman |
| Memotret orang tanpa izin, walaupun teman | Mengikuti Lampiran C Hari 6 | Mengikuti Hari 6 |
| "诺" (nuò) = janji; satu baris hanya bila salah satu flag nama Hari 6 ada | Arti "janji" sudah dipakai Hari 6 (`名字是希望`, "Seseorang yang kata-katanya bisa dipegang") | Aman |
| Mengecek koridor sebelum membuka pintu (varian `dr_ym1_pujian_keras`) | Kebiasaan pribadi Yang Mei setelah dipuji keras, bukan norma | Tidak perlu validasi |
| "Kamu pernah melihat sesuatu yang kubuat sebelum selesai" (`helped_yang_mei_art`) | Mengasumsikan event 10 (instalasi seni) membuat Devano melihat karya yang belum selesai; teks event 10 belum diperiksa untuk naskah ini | **Perlu cek event 10**; bila tidak cocok, ganti kalimatnya |
| Kalimat "Kalau minta dulu." | Dalam game diucapkan dalam bahasa Mandarin/Inggris sesuai LP; di naskah ditulis sebagai terjemahan Indonesia dan **harus identik** dengan baris ST-MS3 | Konsistensi teks |

---

## LAMPIRAN D — KASUS UJI (BVA)

| No | Input | Hasil yang diharapkan |
|---|---|---|
| T1 | `GX:103 = 29` vs `30` pada H26 Siang | Tidak terpicu vs terpicu |
| T2 | `rumor_level = 1` vs `2` | Terpicu vs tidak (fallback bila jendela habis) |
| T3 | `LN:103 = 39` vs `40` | Terpicu vs tidak |
| T4 | `MH = 14` vs `15` | Tidak terpicu (Menarik Diri) vs terpicu |
| T5 | H25 Siang atau Malam; H26 Siang; H30 | Tidak terpicu; terpicu; tidak terpicu (UTS, di luar jendela) |
| T6 | Burnout aktif pada H26 | Ditunda ke Siang H28; bila jendela habis, fallback |
| T7 | EA2 (cadangan Malam H28) dan YM1 memenuhi syarat di H28 | Satu story event per hari: EA2 maju; YM1 bergeser ke H29 |
| T8 | LH1 dan YM1 memenuhi syarat di H29 | Aturan penentu belum ditetapkan (Lampiran E, S16) |
| T9 | Tiga flag pintu vs tidak ada satu pun | Empat pembuka Adegan 1 berbeda; alur sesudah GABUNG sama |
| T10 | `d6_foto_yangmei` ada vs tidak ada | Adegan 3A vs 3B; hanya satu yang dimainkan |
| T11 | Jalur foto: Pilihan 1 A / 1 B / 1 C | +1 / −2 (dan Pilihan 2 dilewati) / +2; flag berbeda |
| T12 | Jalur foto: Pilihan 2 A / 2 B / 2 C | +1 / +2 / +1; `ym1_foto_janji` pada A dan B, `ym1_foto_hak_dia` hanya pada B, `ym1_foto_tanpa_janji` hanya pada C |
| T13 | Jalur foto, kombinasi maksimum dan minimum | 1 C + 2 B + 3 A = +5; 1 B + 3 mana pun = −2 atau −1 |
| T14 | Jalur sketsa: Pilihan 1S A / B / C | +2 / +4 / −1; pada C adegan 3B berhenti sebelum "Kereta. Di terowongan." |
| T15 | Jalur sketsa, kombinasi maksimum | 1S B + 3 A = +5 |
| T16 | `d6_nama_*` salah satu vs tidak ada | Baris "诺" hanya pada Pilihan 2 A, hanya bila flag ada |
| T17 | LP `= 9` vs `10` pada baris "Jangan bilang bagus dulu" dan "Aku mau lihat" | Inggris vs Mandarin; tidak ada perbedaan alur |
| T18 | `lb24_oleh_yangmei` dan `helped_yang_mei_art` masing-masing ada atau tidak | Masing-masing satu pertukaran di Adegan 2; tidak ada perbedaan alur |
| T19 | `ym1_hapus` | Adegan 4 tanpa frasa viola; baris "peraturan gedung"; Lorong tanpa nada tambahan |
| T20 | `ym1_sketsa_tutup` | Adegan 4 dan Lorong seperti T19, tanpa baris "peraturan gedung" |
| T21 | Pilihan 3 A / B / C | A: +1; B dan C: 0; kalimat penutup identik pada ketiganya |
| T22 | Event dimainkan dua kali (kembali ke save lama) | `ONCE`; tidak terpicu lagi |
| T23 | Jendela habis tanpa syarat terpenuhi | Fallback satu paragraf; `ym1_missed`; YM2 dan YM3 tidak terpicu; tanpa fallback untuk keduanya |
| T24 | Pemeriksa flag eksklusif | `ym1_jalur_foto` dan `ym1_jalur_sketsa` tidak pernah bersamaan; `ym1_foto_janji` dan `ym1_foto_tanpa_janji` tidak pernah bersamaan |
| T25 | Simulasi 60 hari, empat arketipe | Periksa apakah `PureSocial` dan arketipe seimbang mencapai Guanxi(YM) 30 pada H26; arketipe yang tidak mencapainya masuk fallback (diharapkan dan sengaja). Target `05` tidak berubah |

---

## LAMPIRAN E — KEPUTUSAN DIO

| # | Hal | Default |
|---|---|---|
| S1 | Blok dan hari | Utama: Siang **H26**. Cadangan: Siang H28, H29, lalu jendela cadangan bible §6 (Siang H31–32). Malam H29 sengaja dihindari (malam sebelum UTS). Bible §4 menulis jendela H25–29; H25 dilepas karena Siang H25 sering terkunci AK-02 |
| S2 | Angka Guanxi | −2 s.d. +5. Kunci config baru hanya `ym1_min_gx` = 30 (tabel gate bible §4). LAPORAN_IMPLEMENTASI menyarankan ambang aman 50–65 untuk YM2/YM3 dibanding bible 45/60; itu kalibrasi, bukan keputusan cerita, dan tidak menyentuh YM1 |
| S3 | ID dan node | Alias `1530` (fallback `1535`); node 17600–17799, fallback 17790. Mengikuti klasifikasi Character Arc `1530–1549` di LAPORAN dan pola EA (`1510`–`1512`, fallback `1515`–`1517`). MS5B tetap memegang 17400–17599. Usulan penyusun; sesuaikan bila `07_EVENT.md` memutuskan lain |
| S4 | Lokasi: ruang latihan, bukan studio | **Diterima secara garis besar, belum dikonfirmasi.** Alasan: ST-MS3 menampilkan studio lukis lantai empat sebagai tempat yang baru pertama kali dilihat Devano; pintu 1491 sudah menaruhnya di koridor ruang latihan. Judul bible "Studio" diganti "Ruang Latihan" |
| S5 | Jalur tanpa foto | Bible §4 menulis "bila tidak ada foto, dia bertanya soal kamera". Naskah menggantinya dengan **halaman sketsa** yang jatuh terbuka: kamera bukan masalah bila tidak ada fotonya, dan halaman itu membawa tema yang sama (gambar tentangnya di tangan orang lain). Usulan penyusun; perlu persetujuan, dan bible §4 diperbarui bila disetujui |
| S6 | Janji foto berumur panjang | **Diterima secara garis besar, belum dikonfirmasi.** Pilihan 2 A/B mencatat `ym1_foto_janji` sampai H55–56. Tidak masuk `tbl_promises` karena tabel itu bertenggat tiga hari. Dua opsi: (a) hanya flag, YM3 membaca tanpa efek ke J; (b) YM3 menulis satu janji ditepati/diingkari ke J (perubahan kecil di perhitungan J; E1 butuh J ≥ 3, dan janji ini satu-satunya yang diucapkan pemain tanpa tenggat). Penyusun condong ke (b); perlu keputusan sebelum YM3 |
| S7 | Isi karya YM3 | **Usulan penyusun, belum dikunci:** instalasi rekaman badai. YM1 sengaja tidak menyentuhnya. Frasa viola yang belum berujung bebas dipakai YM3 atau dibiarkan |
| S8 | Penalti | −2 (hapus sebelum ia menjawab) dan −1 (memuji dan menyuruh menunjukkan). Sengaja kecil dan hanya untuk niat baik yang mengambil keputusan darinya; bertanya tidak pernah dihukum (selaras EA1 S9 dan EA2 S12). Jalur hapus tetap membuka Adegan 4 dan arc berlanjut |
| S9 | Lelucon "biola yang kebanyakan makan" | Milik penyusun, bukan canon. Dasarnya sifat "konyol dan jahil" di depan orang yang dipercaya (lembar karakter). Adegan 2 adalah satu-satunya tempat Devano mendengar sisi itu sebelum YM2. Bisa diganti lelucon lain asalkan Yang Mei tertawa tanpa tempat berhenti |
| S10 | Benih petir | **Tidak ada ketakutan yang disebut.** Satu-satunya benih: ruangan kedap suara ("alasanku memilih ruangan ini"), dan celah pintu yang membuat suara dari dalam sampai ke luar. Bila terlalu terang bagi Dio, hapus dua baris di Adegan 2 dan satu kalimat di Lorong |
| S11 | Romansa tersirat | Penanda: tangan di tiang yang digambar paling teliti, "Walaupun kamu sendiri merasa itu bagus" (ia tahu apa yang dirasakan Devano), dan "Aku lebih suka itu daripada janji yang gampang". Tanpa label dan tanpa skor |
| S12 | Pintu yang tidak menutup | Tangan Devano berhenti sebelum klik; ia tidak memutuskannya; kusen yang rusak menjadi penjelasan yang bisa dipercaya. ST-MS5A (A1) mengandaikan kode "satu senti" sudah ada; kode itu dibentuk di YM2/YM3, YM1 hanya menanam celahnya |
| S13 | Varian LP | Dua baris saja ("Jangan bilang bagus dulu", "Aku mau lihat"): Mandarin untuk LP ≥ 10, Inggris untuk LP < 10. Sisanya Indonesia dengan serpihan Mandarin dan subtitle, mengikuti 1491 dan MS3 |
| S14 | Adaptasi cadangan | Teks ditulis netral ("sore", "menjelang petang") tanpa nama hari. Untuk H31–32 (setelah UTS), agen boleh menambah satu baris di Adegan 2: Yang Mei tidak menyebut ujian sama sekali |
| S15 | Fallback | Yang Mei tertawa bersama Edelweiss di perpustakaan; Devano melihat dari kaca pintu. Konsekuensi, bukan bug; tanpa NPC baru. Tawa itu ada, hanya tidak di depannya |
| S16 | Pemutus seri LH1 vs YM1 | Keduanya H25–29 dan sama-sama berprioritas 60. Belum ditetapkan. Usul: pilih yang `window_end` lebih awal; bila sama, ID numerik lebih kecil |
| S17 | Asumsi dunia | Gedung Seni lantai dua, jembatan penghubung ke perpustakaan, antena miring di atap perpustakaan, kantin. Tidak menyebut nama kota baru. Tidak ada nama tempat yang belum ada di peta nama fiksi selain "Gedung Seni" yang sudah dipakai 1491 |
| S18 | "Kalau minta dulu." | Diucapkan identik pada ketiga pilihan dan pada jalur hapus (dengan nada peraturan gedung). Devano tidak menafsirkannya di sini; ST-MS3 yang menafsirkan ("bukan syarat") |

---

## LAMPIRAN F — CALLBACK UNTUK BEAT BERIKUTNYA

Arah baris, bukan teks final.

| Beat | Flag | Callback |
|---|---|---|
| ST-YM2 | `ym1_pintu_celah` | Satu baris tentang celah di pintu ruang latihan. Kode "satu senti" (aku di sini, boleh diketuk) dibentuk di YM2, bukan di sini |
| ST-YM2 | `ym1_hapus` / `ym1_sketsa_tutup` | Yang Mei lebih formal di awal; pemulihannya bergantung pada Devano bertanya, bukan menebak |
| ST-YM2 | `ym1_minta` / `ym1_pamit_diam` / `ym1_mundur` | Nada pembuka: ia ditanya dulu, tidak ditanya, atau sudah dikoreksi |
| ST-YM2, ST-YM3 | `ym1_tertawa` | Lelucon "kebanyakan makan" sebagai milik berdua; satu baris, tidak lebih |
| ST-YM3 | `ym1_foto_janji` | **Tagihan utama.** Tekanan publik (permintaan foto di pameran, pujian peringkat, pertanyaan soal ketakutannya) menguji apakah janji dipegang. Ditepati atau diingkari ditulis sebagai satu entri janji (Lampiran E, S6) |
| ST-YM3 | `ym1_foto_hak_dia` | Yang Mei sendiri bisa mengubah keputusan, mis. mengizinkan satu foto |
| ST-YM3 | `ym1_foto_tanpa_janji` | Tekanan yang sama tanpa janji; yang diuji adalah apakah ia mengingat permintaannya |
| ST-YM3 | `ym1_sketsa_biar` / `ym1_sketsa_tanya` | Halaman sketsa dan tangan di tiang; nama 戴文诺 di dinding pameran boleh menyambungnya |
| ST-MS3 | `ym1_done` | Echo "Kamu bisa ke sini lagi. Kalau minta dulu." (sudah ada di MS3; teks harus identik) |
| ST-MS5A | `ym1_done` | A1, A2, A5, A6 sudah membacanya. Kode "satu senti" belum ada sampai YM2/YM3 selesai |
| 1475 (H57 Malam) | `ym3_done` | Tidak membaca YM1 |

