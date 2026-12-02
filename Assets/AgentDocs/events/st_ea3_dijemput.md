# ST-EA3 — DIJEMPUT (Arc Edelweiss, beat 3, Hari 41–48, akhir pekan)

**Konvensi naskah** sama dengan `st_ea1_yang_selalu_hadir.md`, `st_ea2_kabar_dari_rumah.md`, dan `day6_kota_lama.md`.
Edelweiss berbicara bahasa Indonesia santai (aku/kamu, "nggak", memanggil Devano "Dev"), dengan serpihan bahasa
Mandarin. Gerbang memakai nama kunci config. Angka mengikuti rentang Hari 6, EA1, dan EA2, dengan batas atas sedikit
lebih tinggi karena ini beat penutup arc.

**Jenis event:** story event arc, ukuran **L** (7 adegan di jalur datang: 1, 2, 3, 3B, 4, 5, 6; ditambah satu adegan
cabang tidak datang 1X dan satu adegan fallback), beat ketiga arc
Edelweiss (`story_bible_dan_tabel_gate.md` §4). Romansa hanya **tersirat**: lewat jarak satu senti, tangan yang
menahan pintu, dan hal yang tidak ditanyakan; tidak pernah dilabeli dan tidak pernah diberi skor.

**Fungsi cerita:** Edelweiss selalu menjadi orang yang menjemput. Dua tahun lalu tidak ada yang menjemputnya (Hari 6,
anak tangga ketujuh). Di EA3 Devano datang tanpa diminta. **Edelweiss tetap di Canghai dan tidak pulang ke
Indonesia**; yang "dijemput" adalah dirinya dari anak tangga itu, kembali ke asrama. Pelajaran kèqi yang ditutup:
EA1 mengajarkan menawar sampai hitungan tiga pada penolakan ritual, EA2 mengajarkan tinggal pada penolakan
sungguhan, EA3 mengajarkan bahwa orang yang tidak bisa meminta tidak perlu ditanya: **datang, dan jangan minta dia
menjawab.**

**Keputusan Dio yang dipakai (2 Des 2026):** (1) Edelweiss belum pernah pulang dalam dua tahun; (2) kabar dari rumah
berupa izin dari Mama; (3) **Edelweiss tetap stay, tidak pulang** (EA3); (4) romansa hanya tersirat. Segala
penjabaran lain (isyarat lokasi, pesan ke Mama yang tidak ditampilkan, balasan Mama, permen, "utang jemput")
adalah usulan penyusun; lihat Lampiran E.

**Dasar data survei:** Q7 (59% mengalami homesick), Q11 (sikap saat menolak; halus + janji 41%), Q12 (47% berbagi
camilan sebagai cara membangun keakraban).

---

## METADATA EVENT

| Field | Nilai |
|---|---|
| ID | `ST-EA3` (alias numerik sementara `1512`, lihat Lampiran E) |
| Trigger | `BLOCK_START`, blok **Siang** pada H41 (Sab). Cadangan berurutan: Siang H42 (Min), Siang H48 (Sab). Hari kerja H43–47 tidak dipakai |
| Prioritas / ulang | 60 / `ONCE`. Di bawah main story. Maksimal satu story event per hari. Bila MS3/MS4 atau arc lain memenuhi syarat di hari yang sama, main story maju lebih dulu dan EA3 bergeser ke cadangan berikutnya |
| Syarat (gate) | `FLAG:ea2_done` **dan** `GX:104 >= @ea3_min_gx` (= 60) **dan** `rumor_level < 2` **dan** `LN:104 < 40` **dan** `MH >= @withdrawn_mh_below` **dan** `PRESENT:104` **dan** hari ∈ {41, 42, 48} |
| NPC | Edelweiss (104). Bibi penjaga asrama (宿管阿姨, NPC tanpa nama dari 1450) sebagai figuran |
| Lokasi | Ruang santai dan lobi asrama → metro → anak tangga di bukit kota lama (tanpa nama, sama dengan Hari 6) → restoran mi Lanzhou 清真 (enam meja, papan hijau; sama dengan Hari 6) → metro → lobi asrama |
| Node | 16800–16899 |
| Saat event mulai | membaca flag `ea1_*`, `ea2_*`, `dr_ea3_*`, `d6_*`, LP; tidak ada perubahan stat |
| Saat event selesai | `SET_FLAG ea3_done = 1` pada jalur datang. Jalur tidak datang atau fallback: `ea3_missed = 1`, tanpa `ea3_done` |
| Blok | Event memakai **dua blok**: Siang dan Malam di hari yang sama (±12.40–20.40 dalam cerita). Efek aktivitas kedua blok tidak diterapkan; hanya efek di Lampiran B. Alternatif: `APPLY_ACTIVITY:SO-07` (Lampiran E S1) |
| Aturan Burnout | `blocked_by_status = Burnout`; event ditunda ke hari cadangan berikutnya. Jika jendela habis, jalur fallback |
| Bila EA2 terlewat | `ea2_missed` menutup arc: EA3 tidak terpicu dan **tidak ada** fallback EA3 |

**Kenapa H41 Siang:** akhir pekan pertama setelah pintu 1492 (H37–40) dan sebelum hari kerja padat H43–47. Matahari
terbenam di Canghai akhir Oktober sekitar 17.05–17.15, jadi anak tangga sudah teduh pukul tiga dan gelap sebelum
makan malam. Event 1479 "Pesan Antar" (H41 Siang, prioritas 48) kalah dan hilang; itu dapat diterima (Lampiran E S9).

---

## ADEGAN 1 — JANGAN NYARIIN

*Asrama internasional. Siang, sedikit lewat pukul dua belas.*

Grup *Anak Indo Lanwan (38)* sudah ramai waktu aku membukanya, dan butuh dua menit untuk menemukan kenapa itu terasa aneh.

> EDELWEISS (08.41): "Hari ini aku off ya guys 🐱 Kalau darurat DM Bayu dulu. Jangan ada yang nyariin aku 🙏"
> NADIA (08.41): "siap kak!!"
> RIZKY (08.43): "have fun kak 🥰"
> BAYU (08.44): "oke kak, aman 👍"

Sepuluh balasan. Tidak ada yang bertanya ke mana.

Sejak itu grup berjalan sendiri: jadwal bus Senin, siapa yang punya charger, satu foto mi yang dipotret terlalu dekat. Rapi dan cepat. Aku mencari satu pesan yang menyebut namanya setelah pukul sembilan. Tidak ada.

Aku turun ke ruang santai. Dispenser menyala hijau. Printer diam. Tidak ada bunyi *klik, klik* dari arah tangga dalam, dan aku baru sadar sejak kapan aku mendengarkan itu.

**[JIKA FLAG:ea2_duduk]**
> Aku melewati tangga dalam dan tidak berhenti. Anak tangga ketujuh dari bawah kosong. Lampu sensor menyala karena aku lewat, lalu padam.

**[JIKA FLAG:ea2_pergi]**
> Aku melewati tangga dalam tanpa melihat anak tangga kesembilan. Aku tetap tahu persis di mana letaknya.

Di lobi, bibi penjaga asrama duduk di balik mejanya dengan termos dan buku catatan tebal bersampul plastik. Dia mengangkat kepala waktu pintu kaca di belakangku menutup, dan melihatku lebih lama dari yang diperlukan.

**[JIKA LP ≥ @lp_tier1]**
> BIBI: "那个小姑娘,一早就出去了。" *(Nà ge xiǎo gūniang, yī zǎo jiù chūqù le. — "Gadis kecil itu keluar pagi-pagi sekali.")*

**[SELAIN ITU]**
> Bibi mengatakan sesuatu dengan nada yang jelas ditujukan padaku. Aku menangkap satu kata, *一早*, pagi-pagi sekali. Sisanya kutebak dari mana arah dagunya menunjuk: pintu, dan seseorang yang sudah lewat dari pintu itu.

Dia tidak menyuruhku apa-apa. Dia mengambil ponselnya dari samping termos, mengetuk layarnya, lalu memutarnya ke arahku seperti orang menunjukkan foto cucu.

Bukan foto. Sebuah peta, dengan satu titik biru di tepi laut, di atas kontur bukit kecil. Di bawahnya, balon pesan hijau: lokasi yang dikirim, pukul 12.04. Pengirimnya: *Edel 🐱*.

**[JIKA LP ≥ @lp_tier1]**
> BIBI: "她每次出去都发给我。就给我一个人。" *(Tā měi cì chūqù dōu fā gěi wǒ. Jiù gěi wǒ yí ge rén. — "Tiap kali keluar dia kirim ke saya. Cuma ke saya.")*

**[SELAIN ITU]**
> Bibi mengetuk balon itu, lalu mengetuk dadanya sendiri, lalu mengangkat satu jari. Satu orang. Aku mengerti itu tanpa perlu kamus.

Aku tidak perlu bertanya titik itu di mana. Satu hal yang kutahu tentang Canghai: ada satu bukit di sana yang sudutnya membulat dimakan kaki orang.

**[JIKA FLAG:d6_outing_accepted]**
> Aku mengenali garis kontur itu sebelum mengenali jalannya. Atap-atap merah turun sampai ke air. Anak tangga ketujuh.

**[SELAIN ITU]**
> Di peta ada nama jalan dalam huruf Mandarin yang tidak sanggup kubaca, dan satu ikon stasiun metro di ujung bawah layar. Cukup.

Bibi menarik ponselnya kembali. Dia membuka termosnya, meniup uap, dan menatap pintu kaca seakan aku sudah tidak ada di depan mejanya.

Aku berdiri di lobi dengan ponsel di tangan. Pesan di grup itu masih terbuka. *Jangan ada yang nyariin aku.*

### ▸ PILIHAN 1 — Yang Dilarang

**A. [Pergi sekarang, tanpa mengirim pesan]**
> Aku memasukkan ponsel ke saku dan mengambil jaket dari kamar. Kamera tetap di rak.
> `flag: ea3_pergi`
> *(→ ADEGAN 2)*

**B. [Kirim pesan dulu]** "Kamu di mana?"
> Balasan datang sebelum aku sempat menurunkan ponsel.
> EDELWEISS (12.51): "Di perpus 🐱 kenapa Dev?"
> Tiga detik. Aku menghitungnya lagi.
> Di meja bibi, layar ponselnya belum padam. Titik biru itu masih di bukit.
> *(→ PILIHAN 1b)*
> `flag: ea3_tanya_dulu`

**C. [Tidak pergi. Dia sudah bilang jangan]**
> *(→ ADEGAN 1X)*
> `flag: ea3_tidak_datang`

### ▸ PILIHAN 1b — Perpus *(hanya dari 1B)*

**A. [Pergi juga]**
> Aku tidak membalas. Aku mengambil jaket.
> `flag: ea3_pergi`
> *(→ ADEGAN 2)*

**B. [Percaya]** "Oke. Semangat belajarnya."
> Tiga detik lagi. EDELWEISS: "Makasih Dev 🐱"
> *(→ ADEGAN 1X)*
> `flag: ea3_tidak_datang`, `flag: ea3_percaya`

---

## ADEGAN 1X — YANG TIDAK DATANG

*Cabang tidak pergi. Sore sampai malam.*

Aku belajar. Atau aku membuka buku di meja dan membalik halaman dengan interval yang masuk akal.

**[JIKA FLAG:ea3_percaya]**
> Pukul 12.51 itu masih di layar chat kami. *Di perpus.* Perpustakaan tutup pukul setengah lima di akhir pekan, dan aku tahu itu karena dia sendiri yang pernah memberitahuku.

Matahari terbenam pukul lima lewat sedikit. Dari jendela kamar aku melihat langit di atas atap asrama berganti warna, dari putih ke abu-abu ke sesuatu yang lebih dekat ke tinta.

Malamnya, sekitar pukul sembilan, pintu kaca lobi terbuka di bawah, perlahan, dan seseorang masuk tanpa tergesa. Aku mendengar langkahnya di tangga dalam. Satu-satu. Tidak ada *klik*.

Di grup, pukul 21.06:

> EDELWEISS: "Udah balik guys 🐱 ada yang butuh apa-apa? Bus Senin jadwalnya berubah, cek pengumuman ya."
> NADIA: "makasih kak edel!! 🙏"

Tiga detik setelah pesan Nadia, jawaban Edelweiss sudah terkirim. Aku tidak tahu apakah dia benar-benar menunggu pesan itu.

Aku tidak menulis apa-apa.

`flag: ea3_missed` *(menutup arc Edelweiss; tidak ada `ea3_done`)*
`efek: Guanxi(Edelweiss) 0; tidak ada efek angka lain`

*(Event selesai. Pemain lanjut ke blok berikutnya seperti biasa.)*

---
## ADEGAN 2 — TEROWONGAN

*Metro, lalu jalan kaki. Siang menjelang sore.*

Aku sampai di stasiun pukul 13.40. Kereta pertama sepi, kereta kedua penuh orang tua dengan troli belanja, seperti hari itu.

Aku berdiri berpegangan di tiang yang sama, atau tiang yang tampak sama. Di bawah teluk, lampu-lampu dinding lewat satu per satu dan menyapu kaca dengan garis kuning.

Ponselku menyala di tangan. Aku membuka obrolan kami. Jariku mengetik *Aku* dan berhenti di situ.

**[JIKA FLAG:ea3_tanya_dulu]**
> Pukul 12.51. *Di perpus 🐱.* Aku menutup layarnya dengan ibu jari.

**[SELAIN ITU]**
> Aku menghapus huruf-huruf itu satu per satu sampai kolomnya kosong lagi. Apa pun yang kutulis akan menjadi pertanyaan, dan aku sudah tahu bagaimana dia menjawab pertanyaan.

Di Hari 0 aku bilang *nggak usah, aku bisa sendiri kok*, dengan nada yang menurutku sopan. Aku mengingat nada itu sekarang karena aku sedang berjalan ke arah seseorang yang tidak akan mengatakan hal itu dengan keras. Dia hanya akan tersenyum lebih dulu.

Kereta keluar dari terowongan. Di jendela, laut dan langit sama-sama abu-abu terang.

Dari stasiun ujung, aku mengikuti titik biru di layar. Jalan batu menanjak. Atap-atap genteng merah. Toko teh berdampingan dengan toko ponsel. Dua kali aku salah belok, dan satu kali seorang kakek di mulut gang menunjuk tanpa ditanya, ke arah yang benar.

Pukul 15.10, aku sampai di kaki undakan.

---

## ADEGAN 3 — ANAK TANGGA KETUJUH

*Bukit kecil di kota lama. Sore, cahaya sudah miring.*

Tangga itu tua, sudut-sudutnya membulat. Daun platanus menempel di anak tangga yang lembap, kuning dan cokelat, sebagian sudah diinjak sampai jadi serpihan. Angin naik dari arah laut dengan bau asin dan sesuatu yang sudah mulai dingin.

Tidak ada orang lain di sini.

Kecuali satu.

Dia duduk di anak tangga ketujuh, memeluk lutut. Jaket krem, rok pinafore, kerah Peter Pan yang sedikit miring. Dua ikatan rambutnya dibiarkan jatuh ke depan, tertiup angin lalu dibiarkan lagi. Ponselnya tergeletak menghadap bawah di sebelahnya. Di pangkuannya, kotak permen kecil dengan tutup terbuka. Kosong.

Aku sudah di anak tangga kedua sebelum kusadari kakiku tidak berhenti, dan sekarang di anak tangga keempat.

Dia mendengar langkahku. Aku tahu dia mendengarnya karena bahunya naik, sedikit, dan tidak turun lagi sampai aku berhenti.

**[JIKA FLAG:dr_ea3_tawar]**
> EDELWEISS (tanpa menoleh): "Aku nggak bilang, lho."
> AKU: "Aku tahu."
> *(Di kantin, aku pernah bilang kalau dia butuh, bilang saja. Kalimat itu tidak dihitung sebagai janji. Dia tidak menagihnya. Dia hanya mencatat bahwa dia tidak memakainya.)*

Dia menoleh.

Wajahnya tidak ada apa-apanya selama satu detik penuh. Lalu senyumnya datang, terlambat setengah detik, seperti teks terjemahan yang tidak sinkron dengan filmnya. Aku sudah mengenali senyum itu.

**[JIKA FLAG:ea3_tanya_dulu]**
> EDELWEISS: "Aku bilang di perpus."
> Aku tidak mengatakan apa-apa.
> EDELWEISS: "…Bibi."

**[SELAIN ITU]**
> EDELWEISS: "Kok…"
> Dia menghentikan dirinya sendiri. Aku melihat dia menjawab pertanyaannya sendiri.
> EDELWEISS: "…Bibi."

**[JIKA FLAG:ea2_desak]**
> Matanya turun ke tanganku, memeriksa apakah aku membawa sesuatu: kantong, tawaran, daftar. Tidak ada.

**[JIKA FLAG:ea2_pergi]**
> Dia melihat ke arah kakiku, anak tangga keempat, bukan kesembilan, lalu ke wajahku. Aku tidak tahu apakah dia sedang menghitung.

### ▸ PILIHAN 3 — Di Anak Tangga Keempat

**A. [Tawarkan]** "Mau pulang bareng?"
> EDELWEISS: "不用不用, ntar aku balik sendiri." Senyumnya sudah ada sebelum kalimatnya. "Bentar lagi kok. Kamu duluan aja, pasti capek."
> Kalimatnya rapi dan selesai, dan tidak ada yang tersisa untuk ditawar. Dia tidak menolak tumpangan. Dia menolak harus menjawab.
> *(→ PILIHAN 3b)*

**B. [Katakan, jangan tanya]** "Aku jemput."
> **[JIKA LP ≥ @lp_tier1]** Aku mengatakannya dalam Mandarin tanpa memutuskan untuk melakukannya: "我来接你。" *(Wǒ lái jiē nǐ. — "Aku datang menjemputmu.")*
> *(→ ADEGAN 3B, jalur "jemput")*
> `flag: ea3_jemput`

**C. [Naik dan duduk satu anak tangga di bawahnya. Diam.]**
> *(→ ADEGAN 3B, jalur "duduk")*
> `flag: ea3_duduk`

**D. [Katakan satu kata]** "Ayo pulang." *(hanya jika `FLAG:ea2_tanya_maunya`)*
> *(→ ADEGAN 3B, jalur "pulang")*
> `flag: ea3_pulang`

### ▸ PILIHAN 3b — Setelah "Nggak Usah" *(hanya dari 3A)*

**B. [Katakan, jangan tanya]** "Aku jemput." *(sama dengan B di atas)*
> `flag: ea3_jemput`, `flag: ea3_tawar_dulu`

**C. [Berhenti menawar. Duduk satu anak tangga di bawahnya]**
> `flag: ea3_duduk`, `flag: ea3_tawar_dulu`

**D.** "Ayo pulang." *(hanya jika `FLAG:ea2_tanya_maunya`)*
> `flag: ea3_pulang`, `flag: ea3_tawar_dulu`

*(Tidak ada pilihan "tawar lagi": menawar untuk kedua kalinya di sini bukan hitungan kedua, tapi hanya pertanyaan yang sama.)*

---

## ADEGAN 3B — SAMPAI GELAP

*Cabang datang. Anak tangga ketujuh.*

**[JALUR "jemput"]**
> EDELWEISS: "Aku nggak minta."
> AKU: "Iya."
> Dia menatapku lebih lama dari yang nyaman. Senyumnya sudah hilang, dan dia tidak memasangnya lagi.
> EDELWEISS: "Kamu telat."
> AKU: "Iya."
> EDELWEISS: "Dua tahun."
> Aku tidak mengatakan "iya" yang ketiga. Aku naik satu anak tangga lagi, ke anak tangga kelima.
> `efek: Guanxi(Edelweiss) +4`

**[JALUR "duduk"]**
> Aku naik ke anak tangga keenam dan duduk. Dari sini yang kulihat hanya bagian belakang kepalanya, dua ikatan rambut, dan kerah yang miring. Aku tidak membuka ponsel. Aku tidak membuka apa pun.
> Lama.
> EDELWEISS: "Aku bilang jangan nyariin."
> AKU: "Iya."
> EDELWEISS: "Terus kenapa…"
> Dia tidak menyelesaikan kalimatnya. Aku tidak menjawab kalimat yang belum selesai.
> Lalu, ke arah atap-atap: "Kamu telat."
> AKU: "Iya."
> `efek: Guanxi(Edelweiss) +3`

**[JALUR "pulang"]**
> Dia tidak bergerak. Bahunya naik, dan tidak turun. Satu menit seperti itu.
> EDELWEISS: "Itu bukan pulang."
> AKU: "Iya."
> EDELWEISS: "Itu asrama. Ada tangganya."
> AKU: "Iya."
> EDELWEISS: "…Curang kamu."
> Suaranya sangat kecil. Aku tidak menyahut. Aku menunggu, dan dia membiarkanku menunggu.
> `efek: Guanxi(Edelweiss) +5`

**[JIKA FLAG:ea3_tawar_dulu]**
> *(Tambahkan satu baris sebelum jalur apa pun:)* EDELWEISS: "Tadi kamu nawarin." Dia mengatakannya tanpa menuduh. "Sekarang nggak."
> `efek: Guanxi(Edelweiss) −1` *(menggantikan sebagian bonus; lihat Lampiran B)*

Matahari turun. Cahayanya miring dan jatuh di atas kami berdua dalam garis lurus, melewati celah antara dua atap.

**[JIKA FLAG:d6_outing_accepted]**
> EDELWEISS: "Dulu aku duduk di sini sampai gelap."
> Dia mengatakannya biasa. Seperti mengatakan di mana letak toko. Aku mengangguk, dan tidak berkata bahwa aku ingat.

**[SELAIN ITU]**
> EDELWEISS: "Aku pernah duduk di sini dari jam tiga sampai gelap. Hari pertama." Dia menunjuk ke bawah, ke arah jalan yang tadi kutempuh. "Pesawatnya telat, yang mestinya jemput udah pulang. Naik bus salah, turun di sini. Nggak punya Tongxin. Nggak bisa baca apa-apa."
> Dia diam sebentar.
> EDELWEISS: "Nunggu ada yang nemuin aku. Nggak ada."

Angin. Dia menarik ritsleting jaketnya sampai dagu.

EDELWEISS: "Tiap ada anak baru, aku yang jemput."

AKU: "Aku tahu."

Dia tidak melihatku waktu aku mengatakannya. Dia melihat atap-atap, dan garis laut yang sudah mulai kabur.

Setelah beberapa menit dia memutar kotak permennya, membuka dan menutup tutupnya. Kosong. Dia menutupnya sampai berbunyi.

EDELWEISS: "Aku laper."

Itu bukan permintaan. Dia mengatakannya kepada anak tangga ketujuh, dan aku tidak punya kewajiban menjawabnya.

AKU: "Di bawah ada yang buka."

EDELWEISS: "…Mi Lanzhou."

AKU: "Iya."

Dia berdiri, menepuk-nepuk rok, dan menarik ponselnya dari anak tangga. Dia tidak membaliknya. Dia memasukkannya ke saku, layar masih menghadap bawah.

EDELWEISS: "Ya udah. Yuk."

Dia sudah turun dua anak tangga sebelum aku sadar aku belum bergerak.

`flag: ea3_turun`

---
## ADEGAN 4 — ENAM MEJA

*Restoran mi Lanzhou 清真. Matahari sudah terbenam; kira-kira pukul setengah enam.*

Papan nama hijau dengan 清真 di pojoknya, enam meja, uap yang naik dari balik kaca dapur. Laki-laki berpeci putih menarik adonan sampai jadi puluhan helai dalam beberapa ayunan. Di meja pojok, dua pekerja pabrik makan tanpa bicara. Selain mereka, tidak ada orang.

**[JIKA FLAG:d6_outing_accepted]**
> Aku sudah pernah di sini. Hari itu dia memesan untuk kami bertiga tanpa melihat menu. Sekarang dia duduk, menaruh tangan di meja, dan menunggu.

**[SELAIN ITU]**
> Dia memilih meja paling dekat dapur seperti orang yang hafal restoran ini, lalu duduk, menaruh tangan di meja, dan menunggu. Orang yang selalu memesankan untuk orang lain sedang menunggu dipesankan.

Aku berdiri ke arah kasir.

**[JIKA LP ≥ @lp_tier1]**
> AKU: "两碗牛肉面。" *(Liǎng wǎn niúròu miàn. — "Dua mangkuk mi daging sapi.")*
> Laki-laki berpeci itu mengangguk tanpa menoleh dari adonannya. Dari belakangku, pelan: "多放点辣。" *(Duō fàng diǎn là. — "Tambah pedasnya.")* Aku belum sempat menerjemahkan. Dia mengatakannya sendiri.

**[SELAIN ITU]**
> Aku menunjuk gambar di papan menu, dua jari, lalu menunjuk meja. Laki-laki berpeci itu mengangguk. Dari belakangku, pelan, dalam bahasa yang tidak kupahami: dua kata tentang cabai. Dia tidak menunggu kepastianku.

EDELWEISS: "Kamu nunjuk."

AKU: "Iya."

EDELWEISS: "Biasanya aku yang mesenin." Dia memutar sumpit di antara jarinya. "Nggak apa-apa. Bagus."

Dua mangkuk sebesar kepalaku. Dia memakan miannya dengan tempo orang yang baru ingat bahwa dia belum makan sejak pagi. Aku menghitung: sejak pukul sembilan. Aku tidak mengatakannya.

Tidak ada yang berbicara selama sepuluh menit, dan tidak ada yang canggung.

Setelah mangkuknya kosong, dia membalik ponselnya.

Menghadap atas. Di meja, di antara mangkuk dan botol cuka. Pertama kalinya hari ini.

Ibu jarinya mengetik. Berhenti. Menghapus. Mengetik lagi. Ibu jarinya berhenti di atas tombol kirim, dan di situ lama sekali. Aku melihat ke dasar mangkukku.

*Bip.* Terkirim.

Dia menaruh ponselnya telungkup di meja, lalu membaliknya lagi, lalu menaruhnya begitu saja. Aku tidak tahu apa isi pesannya. Aku tidak akan pernah tahu, dan itu tidak apa-apa.

Layar ponsel menyala dua puluh detik kemudian.

> *Mama 🌷 — Udah makan, Nak?*

Dia membacanya. Matanya tidak bergerak untuk waktu yang terasa lebih lama dari dua puluh detik. Lalu ibu jarinya mengetik tiga kata: *Udah, Ma.* Terkirim.

Mangkuknya kosong sampai ke dasar.

### ▸ PILIHAN 4 — Layar yang Menyala

**A. [Tidak bertanya. Menggeser botol cuka agar tidak tersenggol]**
> Dia melihat tanganku bergerak, lalu melihat botol cuka, lalu tertawa pendek, tanpa suara.
> EDELWEISS: "Makasih."
> Hanya itu.
> `efek: Guanxi(Edelweiss) +2`
> `flag: ea3_mama_diam`

**B. [Bertanya]** "Mama bilang apa?"
> EDELWEISS (menarik ponselnya ke pangkuan): "Rahasia."
> Dia tersenyum, kecil dan jujur, bukan senyum grup. Aku tidak menanyakannya lagi.
> `efek: Guanxi(Edelweiss) 0`
> `flag: ea3_mama_tanya`

### ⤷ GABUNG

Laki-laki berpeci mulai membereskan meja pekerja pabrik. Uap dari dapur mengaburkan kaca depan.

Dia mengangkat ponselnya dengan satu tangan, ke arah kode QR yang ditempel di dinding dekat kasir. Jempolnya sudah di atas layar.

### ▸ PILIHAN 5 — Tagihan

**A. [Berdiri duluan, membayar tanpa menanyakan apa-apa]**
> Aku sudah di kasir sebelum dia selesai berdiri. Kode terbaca dalam dua detik. *Bip.*
> EDELWEISS: "Dev—"
> AKU: "Udah."
> Dia berdiri setengah, satu tangan di tepi meja. Lalu duduk lagi. Pelan.
> Tidak ada tarikan lengan baju. Tidak ada *nggak usah, ah.* Dia menaruh ponselnya, dan tidak memasukkannya ke saku, dan tidak mengatakan apa-apa.
> `efek: Guanxi(Edelweiss) +3`
> `flag: ea3_bayar`

**B. [Mengeluarkan ponsel bersamaan]** "Aku yang bayar."
> Dia sudah bergerak sebelum aku selesai bicara. Tangannya di lenganku, ponsel kami berdua saling dorong ke arah kode QR.
> EDELWEISS: "Nggak usah, ah! Kan kamu—"
> AKU: "Aku."
> EDELWEISS: "Aku senior!"
> AKU: "Aku yang jemput."
> Dia berhenti di tengah dorongannya. Menatap kode QR. Menatapku. Melepaskan lenganku.
> EDELWEISS: "…Dua kali. Aku kalah."
> `efek: Guanxi(Edelweiss) +2`
> `flag: ea3_bayar`, `flag: ea3_rebut`

**C. [Membiarkan dia membayar]**
> Dia bangkit dan sudah di kasir sebelum aku berpikir. *Bip.* Dia berbalik dengan senyum yang sudah terpasang.
> EDELWEISS: "Udah. Impas ya."
> Aku tidak tahu apa yang kurasakan. Tapi aku tahu kata itu. *Impas.* Kalau dibalas, selesai. Itu kalimatnya sendiri.
> `efek: Guanxi(Edelweiss) 0`
> `flag: ea3_impas`

*(→ ⤷ GABUNG ke ADEGAN 5)*

---

## ADEGAN 5 — SATU SENTI

*Metro menuju kampus, malam. Sekitar pukul tujuh.*

Di stasiun, dia berhenti di minimarket kecil dekat pintu masuk dan keluar dengan kantong plastik tipis. Isinya: sebungkus permen susu karamel, kecil, kemasannya sudah agak lecek di sudut. Dia tidak memamerkannya. Dia memasukkan kantongnya ke tas.

Kereta tidak terlalu penuh. Kami mendapat dua kursi bersebelahan di dekat pintu.

Dia mengeluarkan kotak permennya dan menuang isi bungkus itu ke dalamnya dengan hati-hati, satu per satu, menghitung diam-diam dengan gerak bibir. Dua puluh dua. Menutup tutupnya. Memasukkannya kembali ke tas.

Kereta masuk terowongan.

Lampu-lampu dinding lewat satu per satu, kuning, menyapu jendela hitam dan wajah kami berdua di dalamnya. Gerbong bergoyang.

Dia diam sepanjang terowongan. Kepalanya mulai miring ke arahku di antara lampu keempat dan kelima, pelan, seperti jam yang melambat. Matanya setengah terpejam.

Aku tidak tahu apakah dia tidur.

Kepalanya berhenti satu senti dari bahuku.

Aku mengukurnya dengan sudut mataku. Satu senti, bukan dua, bukan nol. Dia tidak mendekat. Aku tidak bergeser. Dua orang di kursi yang sama bergoyang bersama gerbong, dan jarak itu tidak berubah dari satu lampu ke lampu berikutnya.

**[JIKA FLAG:d6_foto_edelweiss]**
> Aku memikirkan foto di kameraku: wajah yang tidak tersenyum, menghadap atap-atap. Kameraku masih di rak kamar. Aku tidak merasa kehilangan apa-apa.

Kereta keluar dari terowongan. Cahaya kuning terakhir lewat di wajahnya.

Dia membuka mata. Kepalanya tegak. Dia tidak melihatku, dan aku tidak melihatnya.

EDELWEISS: "Stasiun kita berapa lagi?"

AKU: "Empat."

EDELWEISS: "Oh."

Dia memegang tali tasnya, dan tidak mengatakan apa-apa lagi sampai kami turun.

---

## ADEGAN 6 — PINTU KACA

*Asrama internasional, lobi. Pukul 20.20.*

Pintu kaca lobi berat, dan engselnya memakai pegas hidrolik yang sudah tua. Kalau dilepaskan, dia menutup dengan keras. Aku sudah tahu itu sejak Hari 0.

Edelweiss lebih tahu. Dia berjalan lebih dulu, tangannya sudah terangkat dengan setengah niat, menahan pintu dari dalam.

Aku menahannya dari luar.

Satu tangan di kaca, ibu jari di tepi logam, aku membiarkan pintu itu menutup pelan, sangat pelan, sampai pegas terakhir menyentuh kusen tanpa bunyi.

Dia berdiri di dalam lobi dan tidak berbalik. Bahunya tidak naik.

Di balik meja, bibi tidak mengangkat kepalanya dari buku catatan. Pulpennya berhenti, lalu menarik satu garis pendek, seperti mencentang sesuatu, lalu menutup bukunya.

Edelweiss berhenti di kaki tangga dalam. Lampu sensor menyala karena dia datang. Dia menaruh tote bag di anak tangga pertama, mengaduk di dalamnya, dan mengeluarkan kotak permen.

Dia membukanya dengan dua jari. Mengambil satu butir. Menggenggamnya dengan kedua tangan dan mengulurkannya padaku.

**[JIKA FLAG:dr_ea3_permen]**
> AKU: "Itu kan punyamu."
> EDELWEISS: "Sekarang punyamu."
> Dia mengatakannya terlalu cepat, seperti kalimat yang sudah disimpan lama.

**[SELAIN ITU]**
> Dua tangan, seperti orang yang menyerahkan sesuatu yang bisa pecah.

EDELWEISS: "Ini bukan bales."

AKU: "Iya."

**[JIKA FLAG:ea3_impas]**
> Dia tidak jadi melanjutkan. Dia menatap permen di tangannya.
> EDELWEISS: "…Ya udah. Ini bukan bales." Dia menarik tangannya setengah, lalu mengulurkannya lagi. "Tapi aku nggak tahu mau ngomong apa lagi."
> Aku menerimanya dengan dua tangan. Dia tidak mengatakan "utang" apa pun. Kata itu sudah dia pakai di restoran, dan sudah ditutup.
> *(→ langsung ke penutup)*

**[SELAIN ITU]**
> EDELWEISS: "Utang jemput. Aku catat." Dia mengetuk pelipisnya, dua kali. "Jangan harap lunas."
> Aku menerima permennya dengan dua tangan juga. Telapak kami hampir bersentuhan. Hampir.
> AKU: "Oke."

Dia mengambil tote bag-nya. Naik satu anak tangga, dua. Lalu berhenti dan berbicara ke dinding, bukan ke aku.

EDELWEISS: "Yang tadi. Yang soal tangga, jangan bilang siapa-siapa. Kan aku—"

Dia berhenti. Aku mendengar kalimatnya mencoba menemukan ujungnya.

EDELWEISS: "…Terserah."

Dia naik. Lampu sensor menyala di atas kepalanya, dan dia berjalan di dalamnya.

Dia melewati anak tangga ketujuh tanpa berhenti.

Permen itu masih hangat dari tangannya. Aku tidak memakannya sampai di kamar.

`flag: ea3_done`
`efek: HUD karakter Edelweiss: penanda arc "3/3"; arc Edelweiss ditandai tuntas; tidak ada perubahan stat lain`

*(Event selesai. Pemain lanjut ke blok berikutnya seperti biasa.)*

---

## FALLBACK — `fb_ST-EA3` (jika jendela H41–48 habis tanpa memenuhi syarat)

*Adegan S, satu paragraf, memakai blok Malam H48 atau blok pertama setelah jendela habis. Memicu `ea3_missed`.*

Pukul sembilan malam, dari jendela lantai tiga, aku melihatnya masuk lewat gerbang sendirian dengan kantong plastik dari restoran mi, langkahnya santai. Bibi di pos jaga mengangkat satu tangan, tanpa menoleh, dan Edelweiss mengangguk padanya seperti sesuatu yang sudah dilakukannya ribuan kali. Pintu kaca lobi menutup di belakangnya dengan keras. Dia tidak melonjak. Dia memegang pintu itu sebentar, lalu melepaskannya. Aku tidak turun.

`flag: ea3_missed`
`efek: arc Edelweiss ditutup sebagai terlewat untuk ST-MS5; tidak ada efek angka`

---
## LAMPIRAN A — DAFTAR FLAG

| Flag | Disetel di | Dibaca oleh |
|---|---|---|
| `ea3_done` | Penutup Adegan 6 (semua jalur datang) | ST-MS5 (status arc `tuntas`), epilog Edelweiss |
| `ea3_missed` | Adegan 1X, atau fallback | Status arc `sebagian`/`terlewat`, ST-MS5 |
| `ea3_tidak_datang` | Pilihan 1 C, atau 1b B | Adegan 1X; ST-MS5 (varian satu baris) |
| `ea3_percaya` | Pilihan 1b B | Adegan 1X (satu baris tambahan) |
| `ea3_tanya_dulu` | Pilihan 1 B | Adegan 2 dan 3 (varian teks "perpus"/"Bibi") |
| `ea3_pergi` | Pilihan 1 A, 1b A | Penanda perjalanan; tidak dibaca event lain |
| `ea3_jemput` | Pilihan 3 B / 3b B | ST-MS5 (varian epilog) |
| `ea3_duduk` | Pilihan 3 C / 3b C | ST-MS5 (varian epilog) |
| `ea3_pulang` | Pilihan 3 D / 3b D (hanya jika `ea2_tanya_maunya`) | ST-MS5 (varian epilog) |
| `ea3_tawar_dulu` | Pilihan 3 A, lalu 3b | Adegan 3B (satu baris "Tadi kamu nawarin") |
| `ea3_turun` | Akhir Adegan 3B | Penanda; tidak dibaca event lain |
| `ea3_mama_diam` / `ea3_mama_tanya` | Pilihan 4 A / B | ST-MS5 (opsional, Lampiran E S7) |
| `ea3_bayar` | Pilihan 5 A, B | Adegan 6 (jalur "utang jemput") |
| `ea3_rebut` | Pilihan 5 B | Varian satu baris di epilog (opsional) |
| `ea3_impas` | Pilihan 5 C | Adegan 6 (tanpa "utang jemput"); ST-MS5 |

**Dibaca dari event lain (hanya varian teks):** `ea2_duduk`, `ea2_pergi`, `ea2_desak` (Adegan 1, 3), `ea2_tanya_maunya`
(**membuka Pilihan 3 D**), `dr_ea3_tawar` (Adegan 3, baris pembuka), `dr_ea3_permen` (Adegan 6), `d6_outing_accepted`
(Adegan 1, 3B, 4), `d6_foto_edelweiss` (Adegan 5), LP (Adegan 1, 3, 4). Pintu hanya referensi, bukan syarat.
`dr_ea3_senyum` sengaja tidak dipakai (Lampiran E S11). Tidak ada flag `ea1_*` yang dibaca di sini; EA1 sudah
diserap oleh EA2.

## LAMPIRAN B — EFEK

| Titik | Δ Guanxi(Edelweiss) | Lain |
|---|---|---|
| Pilihan 1 (semua) | 0 | — |
| Pilihan 1 C / 1b B (tidak pergi) | 0 | `ea3_missed`; tidak ada efek angka |
| Pilihan 3 A (tawar, ditolak) | 0 | diikuti 3b |
| Pilihan 3 / 3b B (jemput) | +4 | — |
| Pilihan 3 / 3b C (duduk) | +3 | — |
| Pilihan 3 / 3b D (pulang; hanya jika `ea2_tanya_maunya`) | +5 | — |
| Setelah Pilihan 3 A (`ea3_tawar_dulu`) | −1 | bobot satu kali, di atas B/C/D |
| Pilihan 4 A (diam) / B (tanya) | +2 / 0 | — |
| Pilihan 5 A (bayar duluan) / B (rebut) / C (biarkan) | +3 / +2 / 0 | — |

**Rentang total dialog jalur datang:** +2 s.d. +10. Terendah: C duduk (+3), 3A lalu duduk (−1), Mama B (0), bayar C
(0) = +2. Tertinggi: D pulang (+5), Mama A (+2), bayar A (+3) = +10; tanpa `ea2_tanya_maunya` tertinggi = +9
(jemput 4 + 2 + 3). Sebanding dengan Hari 6 (−2 s.d. +10) dan sedikit di atas EA1/EA2 (≤ +5), wajar untuk beat
penutup. Satu aktivitas penuh (SO-01: +10) tetap setara satu event ini.

**Kunci config baru:** `ea3_min_gx` = 60 (tabel gate bible §4). Tidak ada kunci lain. Tidak ada janji yang dicatat di
`tbl_promises`; "utang jemput" adalah candaan karakter, bukan janji terjadwal (Lampiran E S10).

## LAMPIRAN C — CATATAN BUDAYA YANG PERLU DIVALIDASI

| Elemen | Klaim | Status |
|---|---|---|
| 接风 (*jiēfēng*) | Perjamuan untuk menyambut orang yang tiba dari jauh. Dalam EA3 dipakai terbalik: Devano "menyambut" Edelweiss yang baru "tiba" dari anak tangga; **kata 接风 tidak muncul di naskah**, hanya 我来接你 | Dasar umum (sumber pendidikan bahasa: [italki](https://www.italki.com/en/post/Ki4c2hgWJqguLCbsfSOvvx)). Penggunaan terbalik adalah pilihan penulisan; cek ke penutur asli |
| 请客 dan 抢单 (*qǐngkè*, *qiǎng dān*) | Tuan rumah yang mengundang membayar; pada pertemuan teman sering terjadi rebutan tagihan; menjamu menciptakan ikatan 人情 yang dibalas dengan menjamu balik di lain waktu ([elon.io](https://elon.io/grammar/chinese-mandarin/culture/food-culture-language), [Yoyo Chinese](https://www.yoyochinese.com/blog/learn-mandarin-chinese-dining-etiquette-chopstick-manners-paying-the-bill-toast-phrases-seating-arrangement)) | Pilihan 5 A/B/C memakai tiga pola: tuan rumah membayar cepat tanpa mengecek tagihan (sejalan dengan [Marketplace](https://www.marketplace.org/2005/12/13/lunch-sidewalk-how-embarassing/), sumber lama dan tidak akademik), rebutan ritual, dan tamu yang membayar sehingga "impas". Naskah bukan klaim bahwa tiap orang Tiongkok bertindak begitu. Q11 survei tidak mengukurnya |
| 人情/"utang jemput" | Kebaikan menciptakan utang sosial yang hidup selama belum dibalas; membalas terlalu cepat menutup hubungan. Edelweiss: "Kalau dibales, selesai" (EA2) dan "Jangan harap lunas" (EA3) | Tafsir penulis atas 人情 dari bacaan di atas; **belum divalidasi** ke responden. Jangan disajikan sebagai aturan |
| 我来接你 (*wǒ lái jiē nǐ*) | "Aku datang menjemputmu"; 接 = menjemput | Umum; cek apakah bentuk ini wajar untuk menjemput teman sebaya (bukan tamu resmi) |
| 两碗牛肉面 / 多放点辣 | "Dua mangkuk mi daging sapi" / "tambah pedasnya"; pemesanan di restoran mi Lanzhou | Perlu cek penutur asli (terutama apakah pemilik kedai biasa menambahkan komentar tak diminta). Rujukan halal 清真: lihat Hari 6 Lampiran C (Q9: 44%) |
| 不用不用 vs penolakan yang tidak bisa dijawab | Penolakan Edelweiss di Pilihan 3 A berbentuk ritual, tetapi yang ditolak bukan tawaran, melainkan keharusan menjawab. Pernyataan ("Aku jemput") menghindari keharusan itu | **Generalisasi desain.** Belum divalidasi; jangan ditampilkan sebagai aturan. Lanjutan dari Lampiran C EA2 |
| Bagikan lokasi ke satu orang | Edelweiss mengirim lokasi hanya ke bibi penjaga asrama; bibi memperlihatkan layarnya | **Asumsi dunia.** Fitur berbagi lokasi Tongxin dipakai tanpa verifikasi; kebijakan privasi asrama tidak diperiksa (Lampiran E S5) |
| Matahari terbenam akhir Oktober | ±17.05–17.15 untuk lintang kota rujukan; Canghai fiktif memakai angka yang sama (17.22 pada 16 Okt, 17.04 pada 31 Okt) | Dicek ke [weather2travel](https://weather2travel.com/china/qingdao/october/); H41 = Sab 24 Okt ≈ 17.13 |
| Perbedaan waktu Canghai–Indonesia | Pesan Mama sekitar pukul 16.50 WIB | Perhitungan sederhana (UTC+8 vs UTC+7); tidak disebut di naskah |
| Menerima pemberian dengan dua tangan | Sama dengan Hari 6, 1431, EA1, EA2 | Sudah dipakai |
| Phonophobia ringan | Pintu kaca ditahan agar tidak membanting | Dari lembar karakter; satu-satunya ritus kecil yang dipakai sebagai penanda romansa tersirat |

Fitur Lingkaran Teman di Tongxin (komentar dan suka hanya terlihat teman bersama; terinspirasi fitur aplikasi chat nyata) **tidak dipakai** di EA3; riset sudah
dilakukan ([Wikipedia](https://en.wikipedia.org/wiki/Moments_(social_networking))) bila ingin dipakai di beat lain.

## LAMPIRAN D — KASUS UJI (BVA)

| No | Input | Hasil yang diharapkan |
|---|---|---|
| T1 | `GX:104 = 59` vs `60` pada H41 Siang | Tidak terpicu vs terpicu |
| T2 | `rumor_level = 1` vs `2` | Terpicu vs tidak (fallback bila jendela habis) |
| T3 | `LN:104 = 39` vs `40` | Terpicu vs tidak |
| T4 | `MH = 14` vs `15` | Tidak terpicu vs terpicu (Menarik Diri) |
| T5 | H41 Siang vs H42 Siang vs H48 Siang vs H43 Siang | Terpicu H41; H42 dan H48 cadangan; H43 tidak terpicu (hari kerja) |
| T6 | `ea2_done` tidak ada (`ea2_missed`) | EA3 tidak terpicu; tidak ada fallback EA3 |
| T7 | Burnout aktif H41 | Ditunda ke H42 Siang; bila Burnout bertahan sampai H48 dan lewat, fallback |
| T8 | MS3/MS4 dan EA3 memenuhi syarat di hari yang sama | Satu story event per hari: main story (88) maju; EA3 bergeser ke cadangan |
| T9 | EA3 H41 Siang bersama event 1479 "Pesan Antar" (prioritas 48) | EA3 menang; 1479 tidak terpicu hari itu (`mn41_*` tidak diset) |
| T10 | EA3 H41 Malam dipakai event ini; pintu 1495 (H41–43 Malam) | 1495 bergeser ke Malam H42 atau H43 (hari mana pun yang bebas); bila EA3 di H42, 1495 H41 atau H43 |
| T11 | Pilihan 1 A | `ea3_pergi`; Adegan 2 tanpa baris "Di perpus" |
| T12 | Pilihan 1 B lalu 1b A | `ea3_tanya_dulu` + `ea3_pergi`; baris "Aku bilang di perpus… Bibi." muncul |
| T13 | Pilihan 1 B lalu 1b B | `ea3_tidak_datang` + `ea3_percaya`; Adegan 1X; `ea3_missed`; tanpa `ea3_done` |
| T14 | Pilihan 1 C | `ea3_tidak_datang`; Adegan 1X tanpa baris `ea3_percaya`; `ea3_missed` |
| T15 | Pilihan 3 A lalu B | `ea3_tawar_dulu` + `ea3_jemput`; Guanxi +4 −1 = +3 |
| T16 | Pilihan 3 B langsung | `ea3_jemput`; Guanxi +4; tanpa baris "Tadi kamu nawarin" |
| T17 | `ea2_tanya_maunya` ada vs tidak ada | Opsi D "Ayo pulang." muncul vs tidak muncul di Pilihan 3 dan 3b |
| T18 | Pilihan 3 D | `ea3_pulang`; Guanxi +5; jalur "pulang" |
| T19 | `dr_ea3_tawar` vs tidak | Baris "Aku nggak bilang, lho." / "Aku tahu." hanya pada yang pertama |
| T20 | `d6_outing_accepted` vs tidak | Adegan 1, 3B, 4: varian yang mengakui Hari 6 vs varian yang menjelaskan sendiri; alur sama |
| T21 | `LP = @lp_tier1 − 1` vs `@lp_tier1` | Bibi, pesanan mi, dan 我来接你: versi Mandarin vs versi parafrasa; tanpa perbedaan alur |
| T22 | Pilihan 4 A / B | +2 / 0; flag berbeda; tanpa perbedaan alur |
| T23 | Pilihan 5 A / B / C | +3 / +2 / 0; C menyetel `ea3_impas` dan menghapus "Utang jemput" di Adegan 6 |
| T24 | `dr_ea3_permen` vs tidak | Dialog "Itu kan punyamu." / "Sekarang punyamu." hanya pada yang pertama |
| T25 | Jalur tertinggi dan terendah | Total +10 (dengan `ea2_tanya_maunya`) / +9 (tanpa) dan +2; di luar itu bug |
| T26 | Event dimainkan dua kali (kembali ke save lama) | `ONCE`; tidak terpicu lagi |
| T27 | Jendela habis tanpa syarat terpenuhi | Fallback satu paragraf (bibi di pos jaga, kantong plastik, pintu); `ea3_missed` |
| T28 | Simulasi 60 hari, empat arketipe | **Periksa khusus:** apakah `PureSocial` dan arketipe seimbang mencapai Guanxi 60 pada H41 hanya dengan aktivitas biasa. Bila hanya `PureSocial` yang sampai, turunkan `ea3_min_gx` atau perpanjang jendela |

## LAMPIRAN E — KEPUTUSAN DIO

| # | Hal | Default |
|---|---|---|
| S1 | Blok dan slot | Event memakai dua blok (Siang dan Malam) di hari yang sama tanpa efek aktivitas. Alternatif: menerapkan `APPLY_ACTIVITY:SO-07` (Outing) ke dua blok itu (PH −10, MH +15, LP +2, CE +5, Guanxi +10 per slot, sesuai Hari 6). Usulan: **tanpa SO-07**, supaya +10 Guanxi gratis tidak ikut menaikkan hitungan G ending. Putuskan |
| S2 | Angka dan gate | +2 s.d. +10. Kunci config baru `ea3_min_gx` = 60 (tabel gate bible §4). Guanxi 60 pada H41 dari 45 pada H24 berarti selisih 15 harus datang dari aktivitas biasa; lihat T28 |
| S3 | ID dan node | Alias `1512`, node 16800–16899. Mengikuti K15 di `07_EVENT.md`; K17 baru |
| S4 | "Dijemput" tanpa pulang | **Dikunci Dio:** Edelweiss tetap di Canghai. **Usulan penyusun:** yang "dijemput" adalah Edelweiss dari anak tangga ketujuh ke asrama; kata *pulang* dipakai dua arti (pulang ke Indonesia yang tidak terjadi, pulang ke asrama yang terjadi). Opsi D "Ayo pulang." (`ea3_pulang`) hanya muncul bila `ea2_tanya_maunya`, dan memberi bonus tertinggi. Bisa dibuang bila terasa terlalu rapi |
| S5 | Isyarat lokasi (usulan) | Edelweiss menulis "Jangan ada yang nyariin aku" di grup (semua patuh), tapi berbagi lokasi hanya ke bibi. Pemain yang melewati Hari 6 mengenali bukit; yang lain mengikuti titik biru di peta. Alternatif bila Dio tidak mau ada fitur lokasi: bibi menyebut "老城" saja |
| S6 | Jalur tidak datang | Pilihan 1 C atau percaya setelah ditanya: Adegan 1X, `ea3_missed`, tanpa `ea3_done`, tanpa angka. Arc berstatus `sebagian` (EA1, EA2 selesai). Edelweiss tidak dihukum, hanya dibiarkan sendirian. Putuskan apakah ini harus menghitung sebagai `terlewat` penuh |
| S7 | Pesan ke Mama (usulan) | Isi pesan Edelweiss **tidak ditampilkan**; Mama membalas "Udah makan, Nak?" dan Edelweiss menjawab "Udah, Ma." Tidak ada janji pulang. Dengan ini EA2 ("Mama berhenti nanya") ditutup tanpa memutuskan apakah dia akan pulang. Dio bisa mengungkap isi pesan di epilog MS5 atau tidak sama sekali |
| S8 | Romansa tersirat | Tiga penanda: satu senti di metro, tangan yang menahan pintu kaca, "telapak hampir bersentuhan" saat permen. Tidak ada label dan tidak ada skor |
| S9 | Tabrakan jadwal | 1479 "Pesan Antar" (H41 Siang) hilang bila EA3 H41; dapat diterima karena itu event rasa. Pintu 1495 (H41–43 Malam) bergeser, tidak hilang |
| S10 | "Utang jemput" | Pilihan 5 C (biarkan dia membayar) menutup hutang secara sosial: "Impas ya." Itu sengaja, bukan hukuman angka; hanya adegan 6 yang berubah. Tidak ada janji di `tbl_promises` |
| S11 | `dr_ea3_senyum` | Tidak dipakai. Hanya `dr_ea3_tawar` (Adegan 3) dan `dr_ea3_permen` (Adegan 6) yang dibaca. Bisa ditambah satu baris bila mau |
| S12 | Fallback | `fb_ST-EA3`: Edelweiss masuk lewat gerbang sendirian, tidak melonjak pada pintu. Itu kebalikan EA2 (sengaja: dia sudah baik-baik saja sendirian, dan itu pahit) |
| S13 | Sintaks hari | Gate memakai "hari ∈ {41, 42, 48}"; agent memakai sintaks yang sudah didukung parser (`DAY` dengan `>=`, `<=`, `!=` terbukti dipakai; operator `==` atau daftar harus dicek) |
| S14 | Dua baris yang mungkin dipangkas | "Dua tahun." (Adegan 3B) dan "Itu asrama. Ada tangganya." (jalur "pulang") adalah baris paling eksplisit. Keduanya bisa dihapus tanpa merusak alur |
| S15 | Akhir "Kan aku—" | Edelweiss berhenti sebelum menyebut "senior" dan mengatakan "Terserah". Topengnya tidak kembali penuh seperti di EA2. Selaras dengan pintu 1492 (H37–40), yang menampilkan topeng sebelum EA3 |
| S16 | Pemain yang melewati Hari 6 | EA3 tidak mengasumsikan Hari 6: anak tangga ketujuh dan cerita dua tahun lalu diceritakan ulang singkat di Adegan 3B bila `d6_outing_accepted` tidak ada |

## LAMPIRAN F — CALLBACK UNTUK BEAT BERIKUTNYA

Arah baris, bukan teks final.

| Beat | Flag | Callback |
|---|---|---|
| ST-MS5 (epilog) | `ea3_done` | Status arc `tuntas`; epilog Edelweiss (dari tiga varian: `ea3_pulang`, `ea3_jemput`, `ea3_duduk`) |
| ST-MS5 (epilog) | `ea3_impas` | Edelweiss menghitung ulang: "impas" menjadi catatan; kontras dengan "utang jemput" |
| ST-MS5 (epilog) | `ea3_mama_*` | Opsional: baris tentang isi pesan ke Mama, atau tetap tertutup |
| ST-MS5 (epilog) | `ea3_missed` | Edelweiss yang kembali sendirian; satu baris tanpa penjelasan |
| Ending E1/E2/E3 | Guanxi(104) ≥ 50 | Edelweiss berkontribusi pada G; EA3 bukan syarat langsung tapi menaikkan Guanxi |
| ST-LH2, XB2, UAS | — | Tidak ada coupling; EA3 tidak membuka atau menutup beat lain |
| Event 1455 (H24 Malam) | `ea2_done` | Pesan "(bohong)" tidak ditambal; EA3 melengkapi alasannya |
| Pintu 1492 (H37–40) | `dr_ea3_tawar`, `dr_ea3_permen` | Dibaca di Adegan 3 dan 6 |
