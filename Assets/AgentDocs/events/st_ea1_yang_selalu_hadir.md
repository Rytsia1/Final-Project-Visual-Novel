# ST-EA1 — YANG SELALU HADIR (Arc Edelweiss, beat 1, Hari 13–16)

**Konvensi naskah** sama dengan `day4_dua_wajah_v2.md`, `day6_kota_lama.md`, dan `st_ms1_penugasan.md`.
Edelweiss berbicara bahasa Indonesia santai (aku/kamu, "nggak", "dong", memanggil Devano "Dev"), dengan serpihan
bahasa Mandarin. Gerbang memakai nama kunci config. Angka mengikuti rentang dialog Hari 6 (Guanxi +1 s.d. +5).

**Jenis event:** story event arc, ukuran **M** (3 adegan + 1 adegan fallback), beat pertama arc Edelweiss
(`story_bible_dan_tabel_gate.md` §4). Romansa hanya **tersirat**: lewat jeda, hitungan, dan pilihan kata; tidak
pernah dilabeli dan tidak pernah diberi skor.

**Fungsi cerita:** Devano melihat Edelweiss mengurus logistik semua orang dan tidak pernah menerima balasan, lalu
mencoba menawarkan bantuan. Yang diajarkan adalah **kèqi dari sisi penerima**: di Hari 0 Devano sendiri menolak
bantuan kopernya sekali dan Edelweiss langsung mundur. Kini posisinya terbalik. Pemain belajar bahwa tawaran
pertama dan kedua sering bukan jawaban, bahwa bantuan yang spesifik lebih mudah diterima daripada pertanyaan
terbuka, dan bahwa "utang kecil" di sini adalah tanda hubungan yang masih hidup.

**Motif yang ditanam untuk beat berikutnya:** **hitungan tiga** (tawar, tawar, baru boleh) dan **pesan dari rumah**
yang dibalik menghadap meja. EA2 membuat penolakannya sungguhan; EA3 menjadikan Devano yang datang.

**Dasar data survei:** Q11 (sikap saat menolak/berbeda pendapat; halus + janji 41%), Q12 (47% berbagi camilan sebagai
cara membangun keakraban; Edelweiss memakai permen), Q9 (44% kesulitan memahami penjelasan cepat).

---

## METADATA EVENT

| Field | Nilai |
|---|---|
| ID | `ST-EA1` (alias numerik sementara `1510`, lihat Lampiran E) |
| Trigger | `BLOCK_START`, blok **Siang** pada H13 atau H14 (akhir pekan). Cadangan: H15 Malam; H16 Malam hanya bila MS2 belum terjadi pada H16 (maksimal satu story event per hari) |
| Prioritas / ulang | 60 / `ONCE`. Di bawah main story (MS2 H16 Pagi). Maksimal satu story event per hari |
| Syarat (gate) | `KNOWN:104` **dan** `GX:104 >= @ea1_min_gx` (= 30) **dan** `rumor_level < 2` **dan** `LN:104 < 40` **dan** `MH >= @withdrawn_mh_below` **dan** `PRESENT:104` |
| NPC | Edelweiss (104) |
| Lokasi | Ruang santai lantai satu asrama internasional (Adegan 1–2). Lift dan lorong lantai tiga (Adegan 2 cabang konkret). Tangga dan lobi (cabang mundur) |
| Node | 16600–16699 |
| Saat event mulai | membaca flag pintu `dr_ea1_*` dan `d6_*` yang relevan; tidak ada perubahan stat |
| Saat event selesai | `SET_FLAG ea1_done = 1` (juga bila hanya fallback: `ea1_missed = 1`, tanpa `ea1_done`) |
| Blok | Event memakai satu blok Siang (atau Malam di cadangan). Efek aktivitas tidak diterapkan; hanya efek di Lampiran B |
| Aturan Burnout | `blocked_by_status = Burnout`; event ditunda ke blok berikutnya di dalam jendela. Jika jendela habis, jalur fallback |

**Kenapa akhir pekan:** Selasa Siang terkunci ke AK-02 (lab) dan Senin Siang dipakai festival (event 6). Akhir pekan
juga membuat ruang santai sepi sehingga Edelweiss terlihat sendirian dengan bebannya.

---

## ADEGAN 1 — GETARAN

*Ruang santai lantai satu asrama internasional. Siang.*

Lantai satu sepi sejak Jumat. Separuh penghuninya pulang untuk libur Zhongqiu, separuh lagi tidur. Ruang santai di sebelah lobi hanya berisi satu meja panjang, dan satu orang di ujungnya.

Aku datang untuk printer. Draf presentasiku harus dicetak sebelum maju.

Edelweiss tidak mendongak. Di depannya: laptop terbuka, dua kardus kecil yang sudah diselotip, tumpukan amplop putih bertuliskan nama tangan, selembar peta kampus yang dilaminasi sendiri dan dicoret stabilo, dan ponselnya, yang bergetar di meja seperti serangga terbalik. Bergetar, berhenti, bergetar lagi.

EDELWEISS: "Dev! Hai. Printernya macet kalau kertasnya miring. Tendang aja sisi kirinya."

Dia mengatakannya sambil mengetik, tanpa melihat. Aku menendang sisi kirinya. Printer itu berbunyi, lalu bekerja.

**[JIKA FLAG:dr_ea1_ambil]**
> Dia merogoh tote bag di kakinya, mengeluarkan satu butir permen karamel susu, dan melemparnya ke arahku tanpa menatap. Aku menangkapnya dengan dua tangan, hampir tidak sempat.
> EDELWEISS: "Utang lorong. Jangan nolak."

**[JIKA FLAG:dr_ea1_tawar_lagi]**
> EDELWEISS: "Kamu keras kepala, tahu nggak, minggu lalu. Nawarin dua kali. Cuma botol, lagi."
> Dia tersenyum ke layar, bukan ke aku.

**[JIKA FLAG:dr_ea1_biarkan]**
> EDELWEISS: "Minggu lalu kamu bilang 'oke' terus jalan." Dia tertawa. "Nggak apa-apa, kok. Aku yang bilang nggak usah, kan."
> Jawabannya terlalu cepat. Aku baru sadar bahwa aku sedang menunggu yang lain.

Ponselnya bergetar lagi. Aku tidak sengaja melihat layarnya, karena kursi printer memang menghadap ke sana. Nama grup di bagian atas: *Anak Indo Lanwan (38)*. Aku ada di grup itu. Aku membisukan notifikasinya sejak minggu pertama.

Edelweiss tidak.

> RIZKY: "Kak Edel, password wifi asrama apa ya?"

Dia membalas dalam tiga detik, dengan stiker kucing mengacungkan jempol.

> NADIA: "kak, adaptor colokan beli di mana?"

Tiga detik lagi. Stiker lain, kali ini dengan alamat toko dan satu kalimat petunjuk jalan.

> BAYU: "kak besok bisa temenin ke kantor imigrasi? kalo kakak sibuk gpp kok. tapi kalo bisa 🙏"

Dia berhenti sebentar di pesan itu. Jarinya mengambang di atas layar, setengah detik, lalu mengetik: *Bisa dong!!* dan stiker yang sama.

Aku menggulir ingatanku ke belakang, mencari pesan yang bukan permintaan. Tidak ada. Dari semua yang bisa kulihat dari kursi ini, tidak ada satu pun pesan yang menanyakan sesuatu tentang dirinya.

Di sebelah laptopnya ada plastik putih berisi sebuah bakpao. Uapnya sudah lama habis. Plastiknya masih terikat.

Dua kardus itu berisi, kalau aku tidak salah baca label spidolnya: *ember, bantal, colokan*. Dua orang yang visanya terlambat baru tiba hari Rabu, dan dua kamar kosong di lantai tiga harus siap sebelum itu.

Dia akan membawa semuanya sendiri. Empat kali naik, kalau kardusnya dipisah.

### ▸ PILIHAN 1 — Cara Menawarkan

**A. [Tanya terbuka]** "Ada yang bisa kubantu?"
> EDELWEISS: "Hm? 不用不用，没事的！" *(Bú yòng bú yòng, méi shì de! — "Tidak usah, tidak apa-apa!")* "Aman! Dikit kok."
> Dia tidak mengangkat kepala. Jawabannya keluar secepat jawaban-jawaban di grup. Aku sadar bahwa itu bukan jawaban. Itu refleks.
> *(→ PILIHAN 1b)*

**B. [Tawarkan bagian yang spesifik]** "Dua kardus itu ke lantai tiga, biar aku yang bawa. Kamu duduk dulu."
> *(→ ADEGAN 2B)*
> `flag: ea1_konkret`

**C. [Isi cangkir dengan air panas, taruh di mejanya, tanpa bicara]**
> *(→ ADEGAN 2C)*
> `flag: ea1_tukar`

### ▸ PILIHAN 1b — Setelah "Tidak Usah" *(hanya dari 1A)*

**A. [Ulangi, kali ini lebih konkret]** "Dua kardus itu, aku yang bawa ke lantai tiga."
> *(→ ADEGAN 2B, dengan baris pembuka "kedua")*
> `flag: ea1_ulang`, `flag: ea1_konkret`

**B. [Terima penolakannya]** "Oke."
> *(→ ADEGAN 2A)*
> `flag: ea1_mundur`

---

## ADEGAN 2B — TIGA

*Cabang konkret. Ruang santai, lalu lift.*

**[JIKA FLAG:ea1_ulang]**
> Dia mengangkat kepala untuk pertama kali. Tatapannya berhenti di wajahku seperti seseorang yang baru menyadari bahwa aku belum pergi.

EDELWEISS: "Eh, nggak usah, Dev. Itu berat."

AKU: "Kardusnya kecil."

EDELWEISS: "Tapi tetap ... nggak usah, beneran, nanti kamu juga ada urusan."

AKU: "Printernya masih dua puluh menit."

Dia membuka mulut, menutupnya, lalu berhenti. Jari-jarinya berhenti di atas keyboard.

EDELWEISS: "…Itu tiga."

AKU: "Tiga apa?"

EDELWEISS: "Tiga kali. Aturannya: yang pertama ditolak. Yang kedua ditolak juga. Yang ketiga baru boleh." Dia mengangkat tiga jari seperti guru TK. "Itu 客气, *kèqi*. Kayak sungkan, tapi ada hitungannya."

**[JIKA LP ≥ @lp_tier1]**
> Aku mengenal kata itu. Aku belum pernah tahu bahwa ia punya hitungan.

**[SELAIN ITU]**
> Aku mencatat kata itu di kepalaku, dengan nada yang tadi dia pakai.

AKU: "Itu bukan aturan. Itu jebakan."

EDELWEISS: "Makanya orang sini kelihatan ribet." Dia tertawa, lalu tawanya melambat. "Hari pertama. Kamu nolak koper sekali, dan aku langsung mundur. Aku pikir kamu beneran nggak mau."

Dia tidak menyalahkanku. Dia hanya mengucapkannya, seperti menuliskan hitungan.

EDELWEISS: "Sekarang kebalikannya. Dan kamu nggak mundur."

Aku mengangkat kardus pertama. Tangannya sudah ada di kardus kedua. Kami tidak bicara tentang itu, tapi dia menggeser plastik bakpao ke tepi meja dan menahannya dengan botol stabilo.

Di lift, kardus-kardus itu menyisakan satu ruang sempit di antara kami, cukup untuk satu tarikan napas. Lampu angka naik satu per satu. 2. 3.

EDELWEISS: "Dev."

AKU: "Ya?"

EDELWEISS: "Makasih."

Pintu lift terbuka. Dia keluar duluan, memunggungiku.

EDELWEISS: "Bukan 客气."

*(→ ⤷ GABUNG ke ADEGAN 3)*

`efek: Guanxi(Edelweiss) +5; CE +1`

---

## ADEGAN 2C — AIR PANAS

*Cabang tukar. Ruang santai.*

Dispenser di sudut ruang santai menyala hijau. Aku mengambil gelas kertas, mengisinya sampai tiga perempat, dan menaruhnya di meja, di samping bakpao yang dingin. Aku tidak berkata apa-apa. Aku kembali ke printer.

Sepuluh detik. Aku tidak melihat, tapi aku mendengar: jari-jarinya berhenti mengetik.

EDELWEISS: "Apaan ini?"

AKU: "Air panas."

EDELWEISS: "Aku nggak minta air panas."

AKU: "Makanya."

Dia tertawa, pendek dan lepas, dan bahunya turun dua senti. Dia mengambil gelas itu dengan dua tangan, seperti menerima sesuatu yang lebih mahal daripada air.

Dia meminumnya pelan-pelan. Itu hal pertama yang kulihat dia lakukan sejak aku datang yang tidak ada hubungannya dengan orang lain.

EDELWEISS: "Aku harus bales ini."

AKU: "Itu air panas."

EDELWEISS: "Tetep." Dia mengaduk tote bag-nya, mengeluarkan satu permen karamel susu, dan meletakkannya di pinggir mejaku. "Nih."

EDELWEISS: "Bukan impas, ya. Di sini, utang kecil itu tanda orangnya masih dianggap teman. Kalau impas, ya… selesai."

Dia tidak menatapku saat mengatakannya. Dia menatap peta berlaminasi, dan menggambar garis stabilo yang tidak perlu di atas gedung yang sama dua kali.

**[JIKA FLAG:dr_ea1_ambil]**
> Dia melirik permen itu, lalu aku. "Yang ini bukan yang lorong. Yang itu udah lunas."

*(→ ⤷ GABUNG ke ADEGAN 3)*

`efek: Guanxi(Edelweiss) +4; MH +3`

---

## ADEGAN 2A — NGGAK USAH

*Cabang mundur. Ruang santai, lalu lobi.*

Aku kembali ke printer. Kertas keluar satu per satu. Edelweiss terus mengetik. Ponselnya bergetar dan dijawab, bergetar dan dijawab. Cahaya di jendela bergeser dari putih ke kuning.

Dua jam. Aku tidak tahu kapan tepatnya aku berhenti membaca draf yang kucetak.

Pukul lima, dia menutup laptop. Dia mengangkat kardus pertama dengan dua tangan dan membawanya ke lobi. Lalu kembali, mengangkat yang kedua. Bakpao yang dingin itu tertinggal di meja.

Aku sudah setengah berdiri ketika pintu kaca lobi dibanting angin.

Bunyinya seperti tembakan kecil. Edelweiss melonjak, kedua tangannya terangkat, dan kardus itu jatuh. Amplop-amplop putih menyebar di lantai seperti burung yang terkejut.

EDELWEISS: "A—aduh! Maaf, maaf, aku—nggak usah, Dev, biar aku—"

Aku sudah berlutut. Tanganku memungut amplop pertama sebelum kalimatnya selesai.

Dia berhenti.

EDELWEISS: "…Ya udah."

Kami memungut amplop-amplop itu dalam diam. Dia memegang tumpukan, aku menyerahkan satu per satu. Tangan kami tidak bersentuhan. Aku memikirkannya agak terlalu lama.

Aku baru mengerti sesuatu yang kecil dan aneh: bantuan yang datang dari kecelakaan tidak perlu ditolak. Tidak ada yang menawarkan, jadi tidak ada yang perlu menolak.

EDELWEISS: "Makasih, Dev." Nadanya cerah, seperti nada yang dia pakai untuk semua orang di grup itu.

Dia membawa kedua kardus itu naik, satu per satu, sendirian. Aku mendengar langkahnya sampai lantai dua, lalu tidak lagi.

*(→ ⤷ GABUNG ke ADEGAN 3)*

`efek: Guanxi(Edelweiss) +1`

---

## ⤷ GABUNG — ADEGAN 3: YANG DIBALIK

*Menjelang sore. Lokasi tergantung cabang.*

**[JIKA FLAG:ea1_konkret]**
> Lorong lantai tiga. Dia berdiri di depan pintu kamar kosong dengan satu tangan memegang kunci dan tangan lainnya memegang ponsel. Kardus-kardus sudah di dalam.

**[JIKA FLAG:ea1_tukar]**
> Ruang santai. Dia menutup laptopnya dan merapikan amplop-amplop menjadi satu tumpukan sambil memegang ponsel dengan tangan satunya.

**[JIKA FLAG:ea1_mundur]**
> Ruang santai. Dia turun lagi, hanya untuk mengambil bakpao yang tertinggal. Dia berdiri di ambang pintu dengan plastik itu di satu tangan dan ponsel di tangan lainnya.

Ponsel itu bergetar. Bukan grup. Layarnya menunjukkan satu nama lain: *Mama 🌷*. Di bawahnya, angka merah. Empat belas.

Dia menatapnya sebentar. Hanya sebentar. Lalu, dengan satu gerakan yang halus dan terlatih, dia membalik ponselnya menghadap meja atau pahanya.

EDELWEISS: "Spam." Dia tersenyum. "Provider."

Tidak ada provider yang memakai emoji bunga tulip.

### ▸ PILIHAN 2 — Angka Merah

**A. [Tanya sekali]** "Itu dari Mama kamu, kan? Nggak dibuka?"
> Senyumnya tidak hilang. Hanya berhenti di tempat, seperti gambar yang berhenti di tengah pemutaran.
> EDELWEISS: "Nggak usah dipikirin, Dev."
> Itu bukan "tidak usah" yang tadi. Yang tadi adalah ritual. Yang ini lebih tipis, dan lebih dingin, dan lebih sungguh-sungguh daripada seharusnya.
> Aku tidak mendesak. Aku baru menghitung satu.
> `flag: ea1_tanya_mama`
> `efek: tidak ada perubahan angka`

**B. [Biarkan]**
> Aku tidak berkata apa-apa. Itu juga jawaban, tetapi aku tidak tahu jawaban macam apa.
> EDELWEISS: "Yuk. Bakpaoku pasti udah jadi batu."
> `flag: ea1_biarkan_mama`
> `efek: tidak ada perubahan angka`

**[SEMUA CABANG]**
> **[JIKA FLAG:ea1_tukar atau FLAG:dr_ea1_ambil]** Permen karamel itu masih di genggamanku, hangat dari tanganku.
> Dari jendela, aku melihat lapangan yang sepi. Sepeda-sepeda parkir miring. Seseorang di kejauhan mendorong gerobak sampah ke arah gerbang timur.
> Edelweiss berjalan duluan ke arah tangga, dua langkah di depanku. Di anak tangga pertama, dia menoleh sekali, hanya untuk memastikan aku mengikuti.

`flag: ea1_done`
`efek: HUD karakter Edelweiss: penanda arc "1/3"; tidak ada perubahan stat lain`

*(Event selesai. Pemain lanjut ke blok berikutnya seperti biasa.)*

---

## FALLBACK — `fb_ST-EA1` (jika jendela habis tanpa memenuhi syarat)

*Adegan S, satu paragraf, memakai blok Malam H16 atau blok pertama setelah jendela habis. Memicu `ea1_missed`.*

Aku melihatnya dari seberang lobi: Edelweiss mendorong dua kardus kecil dengan lututnya, ponsel terjepit di bahu, dan satu kantong plastik berisi bakpao bergelantung di jarinya. Seseorang dari grup itu berlari mengambil pintu kaca untuknya. Dia berterima kasih dengan senyum yang rapi. Aku tidak sempat menyeberang, dan tidak yakin aku akan diterima kalau sempat. Dia menghilang ke arah tangga, dan pintu kaca menutup perlahan di belakangnya, tanpa bunyi.

`flag: ea1_missed`
`efek: arc Edelweiss tertutup untuk beat berikutnya (EA2, EA3); tidak ada efek angka`

---

## LAMPIRAN A — DAFTAR FLAG

| Flag | Disetel di | Dibaca oleh |
|---|---|---|
| `ea1_done` | Penutup Adegan 3 | Gate ST-EA2 (`prereq`) |
| `ea1_missed` | Fallback | Status arc `terlewat`, ST-MS3, ST-MS5 |
| `ea1_konkret` | Pilihan 1 B / 1b A | ST-EA2 (nada Edelweiss: dia ingat "tiga") |
| `ea1_ulang` | Pilihan 1b A | ST-EA2 (baris: "kamu nawarin dua kali, waktu itu") |
| `ea1_tukar` | Pilihan 1 C | ST-EA2 (baris: air panas, utang kecil) |
| `ea1_mundur` | Pilihan 1b B | ST-EA2 (baris: dia tidak menyalahkanmu, tapi dia menghitung) |
| `ea1_tanya_mama` | Pilihan 2 A | **ST-EA2** (pembuka: "kamu udah nanya sekali"); ST-EA3 |
| `ea1_biarkan_mama` | Pilihan 2 B | **ST-EA2** (pembuka: "waktu itu kamu nggak nanya") |

**Dibaca dari event lain (hanya varian teks):** `dr_ea1_ambil`, `dr_ea1_tawar_lagi`, `dr_ea1_biarkan` (pintu 1490). Pintu hanya referensi, bukan syarat.

## LAMPIRAN B — EFEK

| Titik | Δ Guanxi(Edelweiss) | Lain |
|---|---|---|
| Pilihan 1 B (konkret) / 1b A (ulangi konkret) | +5 | CE +1 |
| Pilihan 1 C (air panas) | +4 | MH +3 |
| Pilihan 1b B (mundur) | +1 | — |
| Pilihan 2 A / B | 0 | — |

**Rentang total dialog:** +1 s.d. +5. Sebanding dengan Hari 6 (+3 s.d. +10) dan jauh di bawah satu aktivitas penuh
(SO-01: +10), jadi tidak mengganggu balancing. **Gate ST-EA2 = Guanxi ≥ 45**; pilihan terbaik di sini menambah
+5, dan sisanya harus datang dari aktivitas sosial biasa.

Tidak ada kunci config baru selain `ea1_min_gx` (= 30, dari tabel gate bible §4). Selain tabel di atas, tidak ada stat lain yang berubah.

## LAMPIRAN C — CATATAN BUDAYA YANG PERLU DIVALIDASI

| Elemen | Klaim | Status |
|---|---|---|
| 客气 (*kèqi*) | Sopan santun yang menolak dulu sebelum menerima; sering diterjemahkan "sungkan" atau "basa-basi sopan" | Umum; tetap tanyakan ke responden |
| "Tiga kali" | Tawaran ditolak dua kali dan baru diterima pada tawaran ketiga | **Belum divalidasi.** Pola ini dikenal luas untuk makan, hadiah, dan bayar tagihan (推辞), tetapi angka "tiga" adalah penyederhanaan karakter. Tanyakan ke responden apakah angkanya terasa pas |
| Utang kecil sebagai tanda hubungan hidup | Hubungan dipelihara lewat saling berutang budi kecil (人情 *rénqíng*), bukan lewat impas | Konsep umum; dipakai sebagai pandangan Edelweiss, bukan klaim naskah |
| Menerima dengan dua tangan | Sama dengan Hari 6 dan 1431 | Sudah dipakai |
| Permen karamel susu | Edelweiss memakai permen sebagai pembuka percakapan | Dari lembar karakter |
| Phonophobia ringan | Edelweiss terkejut oleh pintu yang dibanting | Dari lembar karakter |

## LAMPIRAN D — KASUS UJI (BVA)

| No | Input | Hasil yang diharapkan |
|---|---|---|
| T1 | `GX:104 = 29` vs `30` pada H13 Siang | Tidak terpicu vs terpicu |
| T2 | `rumor_level = 1` vs `2` | Terpicu vs tidak (fallback bila jendela habis) |
| T3 | `LN:104 = 39` vs `40` | Terpicu vs tidak |
| T4 | `MH = 14` vs `15` | Tidak terpicu vs terpicu (Menarik Diri) |
| T5 | H13 Siang vs H15 Malam | Terpicu H13; H15 Malam hanya cadangan |
| T6 | Burnout aktif H13–H14 | Ditunda; bila jendela habis, fallback |
| T7 | `PRESENT:104` benar sepanjang jendela (Edelweiss tidak pernah AWAY) | Selalu lolos aturan 6 |
| T8 | MS2 jatuh H16 Pagi, EA1 belum terjadi | Satu story event per hari: MS2 menang di H16; EA1 tidak boleh jatuh H16 Malam. Cadangan terakhir tinggal H15 Malam |
| T9 | `dr_ea1_ambil` / `_tawar_lagi` / `_biarkan` / tidak ada | Baris pembuka berbeda; alur sama |
| T10 | Pilihan 1 A lalu 1b A | `ea1_ulang` dan `ea1_konkret` set; Adegan 2B dengan baris pembuka "kedua" |
| T11 | Pilihan 1 A lalu 1b B | `ea1_mundur` set; Adegan 2A; pintu kaca terbanting |
| T12 | Pilihan 1 C | `ea1_tukar` set; Guanxi +4; MH +3; tidak ada pengurangan `snack_stock` |
| T13 | LP < `lp_tier1` di Adegan 2B | Baris "mencatat kata itu" muncul; tidak ada perbedaan alur |
| T14 | Pilihan 2 A vs B | `ea1_tanya_mama` vs `ea1_biarkan_mama`; tidak ada efek angka |
| T15 | Event dimainkan dua kali (kembali ke save lama) | `ONCE`; tidak terpicu lagi |
| T16 | Jendela habis tanpa syarat terpenuhi | Fallback satu paragraf; `ea1_missed`; EA2 dan EA3 tidak bisa dimainkan |
| T17 | Simulasi 60 hari, empat arketipe | Tidak ada arketipe yang melewati EA1 hanya dengan dialog (gate 30 tetap butuh aktivitas sosial); target `05` tidak berubah |

## LAMPIRAN E — KEPUTUSAN DIO

| # | Hal | Default |
|---|---|---|
| S1 | Blok yang dipakai | Event memakai satu blok Siang (akhir pekan) tanpa menerapkan efek aktivitas. Alternatif: terapkan SO-01 dengan Edelweiss sebagai efek blok (Guanxi +10 gratis), tetapi itu mengubah balancing minggu 2 |
| S2 | Angka Guanxi | +1 s.d. +5 mengikuti rentang Hari 6. Naskah ini satu-satunya "angka baru" di EA1; tidak ada kunci config baru selain `ea1_min_gx` |
| S3 | ID | Alias `1510` (EA1), `1511` (EA2), `1512` (EA3) disarankan; seri 15xx dipesan untuk ST-*. Mengikuti keputusan #5 bible |
| S4 | Hitungan tiga | Motif untuk seluruh arc: EA1 = tawaran pertama dan kedua, EA2 = penolakan serius, EA3 = Devano yang datang. Jika Dio tidak ingin "tiga" menjadi motif, ganti kalimat aturan di Adegan 2B |
| S5 | Pesan dari rumah | Satu penanda ("Mama 🌷", angka merah 14) sebagai benih untuk EA2 "Kabar dari Rumah". Isi pesan sengaja tidak diungkap. Dio perlu memutuskan isi kabar sebelum EA2 ditulis |
| S6 | Dua mahasiswa baru yang visanya terlambat, tiba Rabu | **Asumsi dunia.** Tidak muncul di layar; hanya sebagai alasan logistik. Jika Dio ingin menghubungkannya dengan UR-01 (urusan izin tinggal), tinggal ganti satu kalimat di Adegan 1 |
| S7 | Printer dan dispenser di ruang santai | **Asumsi dunia.** Cek apakah konsisten dengan event 1460 (air panas, Hari 9 Malam) |
| S8 | Romansa tersirat | Tiga penanda saja: hitungan ("tiga"), "Bukan 客气" (lift), dan "kalau impas, selesai" (air panas). Tidak ada label dan tidak ada skor |
| S10 | Cadangan Malam | Teks Adegan 1 dan 2A ditulis untuk Siang akhir pekan ("cahaya bergeser dari putih ke kuning", "sepi sejak Jumat"). Untuk cadangan Malam, agent memakai satu baris pengganti (lampu menyala, jendela gelap); tidak mengubah alur |
| S9 | Pilihan 1 A tidak berbiaya | Penolakan pertama tidak mengurangi Guanxi; pemain tidak dihukum karena bertanya secara terbuka. Hanya mendapat bonus lebih kecil bila berhenti di situ |

## LAMPIRAN F — CALLBACK UNTUK BEAT BERIKUTNYA

Arah baris, bukan teks final.

| Beat | Flag | Callback |
|---|---|---|
| ST-EA2 | `ea1_tanya_mama` | Pembuka: Edelweiss: "Kamu udah nanya sekali." Itu hitungan yang dia simpan |
| ST-EA2 | `ea1_biarkan_mama` | Pembuka: dia menunggu pertanyaan yang tidak datang; "nggak usah" kali ini tanpa senyum |
| ST-EA2 | `ea1_konkret` | Devano tahu bahwa tawaran harus spesifik; opsi spesifik tersedia dari awal |
| ST-EA2 | `ea1_tukar` | Devano membawa air panas lagi, tanpa kata; dia bisa menerima karena sudah pernah |
| ST-EA2 | `ea1_mundur` | Opsi spesifik tidak tersedia pada percobaan pertama; pemain belajar dari penolakan |
| ST-EA3 | `ea1_*` semua | Satu baris tentang "hitungan" yang akhirnya genap |
| ST-MS3 | `ea1_done` | Satu opsi pertolongan (bantuan Edelweiss) |
| ST-MS5 | `ea1_done` | Status arc `tuntas`/`sebagian`/`terlewat` dibaca epilog Edelweiss |
