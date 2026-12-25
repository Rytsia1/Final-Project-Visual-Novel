# ST-EA2 — KABAR DARI RUMAH (Arc Edelweiss, beat 2, Hari 24–28)

**Konvensi naskah** sama dengan `st_ea1_yang_selalu_hadir.md`, `day6_kota_lama.md`, dan `st_ms2_presentasi_proposal.md`.
Edelweiss berbicara bahasa Indonesia santai (aku/kamu, "nggak", memanggil Devano "Dev"), dengan serpihan bahasa
Mandarin. Gerbang memakai nama kunci config. Angka mengikuti rentang dialog Hari 6 dan EA1 (Guanxi −2 s.d. +5).

**Jenis event:** story event arc, ukuran **M** (3 adegan + 1 adegan fallback), beat kedua arc Edelweiss
(`story_bible_dan_tabel_gate.md` §4). Romansa hanya **tersirat**: lewat jeda, kata yang dipilih, dan hal yang tidak
ditanyakan; tidak pernah dilabeli dan tidak pernah diberi skor.

**Fungsi cerita:** Di EA1 Devano belajar bahwa "nggak usah" pertama dan kedua adalah ritual. Di EA2 ia belajar
bahwa tidak semua "nggak usah" bisa diketuk: ada yang berarti persis seperti bunyinya. Edelweiss menarik diri setelah
izin dari Mama ("nggak apa-apa nggak pulang"). Yang diuji adalah apakah pemain memakai hitungan tiga dari EA1 pada
penolakan yang sungguhan. Jawaban yang benar bukan tawaran ketiga dan bukan pergi, melainkan **tinggal tanpa
membawa tugas**.

**Keputusan Dio yang dipakai (2 Des 2026):** (1) Edelweiss belum pernah pulang dalam dua tahun di Canghai;
(2) kabar dari rumah berupa **izin** dari Mama, bukan masalah di rumah. Penjabaran di dalam naskah (empat belas pesan
yang belum dibuka = pertanyaan "kapan pulang", dan Mama yang berhenti bertanya) adalah usulan penyusun; lihat
Lampiran E.

**Motif yang ditanam untuk beat berikutnya:** (1) dia ingin *ditanya*, tapi tidak akan pulang walau ditanya; jadi untuk
EA3 yang berhasil adalah **datang tanpa bertanya**; (2) topeng "kan aku senior" kembali di akhir (dibaca pintu 1492,
H37–40); (3) utang kecil yang sengaja dibiarkan terbuka.

**Dasar data survei:** Q7 (59% mengalami homesick; dari `ev145x_libur_nasional.md`), Q11 (sikap saat menolak/berbeda
pendapat; halus + janji 41%), Q12 (47% berbagi camilan sebagai cara membangun keakraban).

---

## METADATA EVENT

| Field | Nilai |
|---|---|
| ID | `ST-EA2` (alias numerik sementara `1511`, lihat Lampiran E) |
| Trigger | `BLOCK_START`, blok **Siang** pada H24 (hari terakhir libur, tanpa kuliah). Cadangan: blok **Malam** H25–H28 (Siang hari kerja bisa terkunci aktivitas, mis. AK-02 Selasa/Kamis) |
| Prioritas / ulang | 60 / `ONCE`. Di bawah main story. Maksimal satu story event per hari. Bila LH1 atau YM1 (jendela H25–29) memenuhi syarat di hari yang sama, EA2 maju lebih dulu karena jendelanya habis lebih awal (H28) |
| Syarat (gate) | `FLAG:ea1_done` **dan** `GX:104 >= @ea2_min_gx` (= 45) **dan** `rumor_level < 2` **dan** `LN:104 < 40` **dan** `MH >= @withdrawn_mh_below` **dan** `PRESENT:104` |
| NPC | Edelweiss (104) |
| Lokasi | Ruang santai lantai satu (hanya dilewati), lalu tangga dalam asrama internasional, di antara lantai satu dan dua |
| Node | 16700–16799 |
| Saat event mulai | membaca flag `ea1_*`, `lb20_belajar`, dan LP; tidak ada perubahan stat |
| Saat event selesai | `SET_FLAG ea2_done = 1` (bila hanya fallback: `ea2_missed = 1`, tanpa `ea2_done`) |
| Blok | Event memakai satu blok. Efek aktivitas tidak diterapkan; hanya efek di Lampiran B |
| Aturan Burnout | `blocked_by_status = Burnout`; event ditunda ke blok berikutnya di dalam jendela. Jika jendela habis, jalur fallback |
| Bila EA1 terlewat | `ea1_missed` menutup arc: EA2 tidak terpicu dan **tidak ada** fallback EA2 (fallback hanya untuk beat yang sempat memenuhi `prereq`) |

**Kenapa H24 Siang:** Edelweiss tidak pernah AWAY (`ev145x`), dan Hari 24 adalah hari terakhir ia sendirian di
asrama yang kosong. Malam harinya event 1455 ("Semua Pulang") menyalakan lagi lampu-lampu lantai. Pesan "(bohong)"
Edelweiss di 1455 terbaca dua kali bila EA2 sudah terjadi (lihat Lampiran F).

---

## ADEGAN 1 — DUA JAM SEPULUH MENIT

*Asrama internasional. Siang.*

Aku membuka bisuan grup *Anak Indo Lanwan (38)* sehari setelah ruang santai. Aku tidak menuliskan alasannya di mana pun.

Siang ini grup itu bergerak pelan, dengan pertanyaan-pertanyaan kecil yang menunggu seseorang.

> RIZKY (11.52): "kak Edel, isi ulang kartu bus di mana ya?"
> NADIA (12.40): "kak edel masih di kampus? mau nanya jadwal bus 🙏"
> BAYU (13.35): "kak edel kok nggak bales ya. biasanya cepet 😭"
> RIZKY (14.02): "yaudah, aku tanya anak lain deh"

Tiga detik. Itu satu-satunya angka yang kutahu tentang Edelweiss. Pesan pertama itu sudah dua jam sepuluh menit tanpa jawaban.

Aku membaca pesan terakhir dua kali. Grup sudah menemukan jalan lain. Jalannya akan bekerja.

Ruang santai kosong. Dispenser menyala hijau. Printer diam, dengan selembar kertas miring di nampannya.

**[JIKA FLAG:ea1_tukar]**
> Aku mengisi satu gelas kertas dari dispenser tanpa memutuskan untuk melakukannya, dan membawanya.

Aku hampir naik ke lantai tiga ketika aku mendengarnya, dari arah tangga dalam: *klik. Klik.* Tutup stabilo, dibuka dan ditutup, dibuka dan ditutup.

Lampu sensor di tangga menyala karena aku datang.

Dia duduk di anak tangga yang (aku menghitungnya tanpa sengaja) ketujuh dari bawah. Cukup tinggi untuk tidak terlihat dari pintu lobi, cukup rendah untuk terdengar kalau ada yang memanggil. Catatan terbuka di lututnya. Tote bag di kakinya. Kerah Peter Pan-nya miring, dan dia tidak membetulkannya.

Stabilonya bergerak di atas satu baris catatan. Baris itu sudah kuning. Dia mengulanginya.

EDELWEISS: "Aku nggak apa-apa."

Dia belum menoleh. Aku belum mengatakan apa-apa.

AKU: "Aku belum nanya."

Satu detik. Senyumnya datang terlambat, setengah detik sesudah kalimatnya, seperti teks terjemahan yang tidak sinkron dengan filmnya.

EDELWEISS: "Oh. Iya." Stabilonya tidak berhenti. "Kamu nyari buku? Perpus buka sampai setengah lima. Lantai dua sama tiga doang yang dibuka."

*(Hanya untuk H25–H28, ganti baris perpustakaan dengan:)* "Perpus rame banget hari ini, UTS. Cari yang lantai tiga aja."

Ponselnya tergeletak di anak tangga di sebelahnya, layarnya masih menyala dengan satu notifikasi yang belum dibuang. *Mama 🌷.* Satu baris pratinjau, terpotong di tengah kata:

> *Nggak apa-apa nggak pulang, Nak. Mama ngerti, tiketnya pasti maha…*

Waktu itu, di ruang santai, dia membalik ponselnya untuk empat belas pesan. Untuk yang satu ini, dia tidak membaliknya.

**[JIKA FLAG:ea1_tanya_mama]**
> EDELWEISS (tanpa menoleh): "Kamu udah nanya sekali."
> Dia tidak menambahkan apa-apa lagi. Itu sudah jelas.

**[JIKA FLAG:ea1_biarkan_mama]**
> EDELWEISS (tanpa menoleh): "Waktu itu kamu nggak nanya."
> Aku tidak tahu apakah itu terima kasih atau bukan. Dia juga tidak menjelaskan.

### ▸ PILIHAN 1 — Di Anak Tangga

**A. [Tawarkan sesuatu yang spesifik]** "Aku ke minimarket sebentar. Kamu mau titip apa?"
> EDELWEISS: "Nggak usah."
> Satu kata. Tidak ada 不用不用. Tidak ada "dikit kok", tidak ada alasan sopan, tidak ada senyum yang datang lebih dulu dari jawabannya. Stabilonya tidak berhenti.
> **[JIKA FLAG:ea1_konkret atau FLAG:ea1_ulang]** Yang di ruang santai punya engsel. Yang ini tidak.
> *(→ PILIHAN 1b)*

**B. [Duduk satu anak tangga di bawahnya, tanpa menawarkan apa pun]**
> *(→ ADEGAN 2B)*
> `flag: ea2_duduk`

**C. [Bilang "Oke" dan naik lagi]**
> *(→ ADEGAN 2C)*
> `flag: ea2_pergi`

### ▸ PILIHAN 1b — Setelah "Nggak Usah" *(hanya dari 1A)*

**A. [Tawar lagi]** "Beneran, lima menit aja. Kamu belum makan dari tadi, kan."
> *(→ ADEGAN 2A)*
> `flag: ea2_desak`

**B. [Berhenti menawar. Duduk satu anak tangga di bawahnya]**
> *(→ ADEGAN 2B, dengan satu baris tambahan)*
> `flag: ea2_duduk`, `flag: ea2_berhenti`

**C. ["Oke."]**
> *(→ ADEGAN 2C)*
> `flag: ea2_pergi`

---

## ADEGAN 2B — SATU ANAK TANGGA DI BAWAH

*Cabang duduk. Tangga dalam, antara lantai satu dan dua.*

**[JIKA FLAG:ea2_berhenti]**
> Dia melirikku sekali, seperti memeriksa apakah tawaran kedua akan datang. Tidak datang.

Aku naik ke anak tangga keenam dan duduk. Aku membuka catatan UTS-ku di lutut. Aku tidak membacanya.

EDELWEISS: "Dev. Nggak usah."

Bukan "nggak usah" yang di ruang santai. Tidak ada tawa di dalamnya dan tidak ada yang bisa kuketuk. Yang ini tidak memberi ruang untuk tawaran kedua.

AKU: "Aku nggak nawarin apa-apa."

Dia menoleh. Pertama kalinya sejak aku turun.

AKU: "Aku cuma duduk."

`efek: Guanxi(Edelweiss) +1; CE +1`

Dia menatapku sebentar, lalu kembali ke catatannya. Tapi bahunya turun dua senti.

**[JIKA LP ≥ @lp_tier1]**
> 陪. Menemani. Bukan 帮, membantu. Dua kata yang sudah kukenal, dan baru sekarang kutahu bedanya. Aku tidak mengatakannya.

**[JIKA FLAG:lb20_belajar]**
> EDELWEISS: "Kayak di perpus waktu libur." Pelan. "Kamu juga nggak nanya waktu itu."

Lampu sensor padam setelah beberapa menit. Tidak ada dari kami yang bergerak cukup untuk menyalakannya lagi. Yang tersisa hanya cahaya dari jendela berkawat, abu-abu dan tipis, dan bunyi stabilo yang dibuka dan ditutup, makin jarang.

Tangannya masuk ke tote bag dengan gerakan yang pasti sudah dilakukannya ratusan kali: mengaduk, mencari. Berhenti. Kotak permennya kosong. Dia menutup tote bag pelan-pelan.

EDELWEISS: "Permenku abis." Dia mengatakannya ringan. Ringannya salah.

**[JIKA FLAG:ea1_tukar]**
> Aku mengulurkan gelas kertas. Air panas dari dispenser, sekarang tinggal hangat-hangat kuku. Dia menerimanya dengan dua tangan, seperti di ruang santai.
> EDELWEISS: "Aku nggak punya yang buat bales."
> AKU: "Nggak usah dibales."
> EDELWEISS: "Itu kalimatku."
> AKU: "Kalau dibales, selesai. Kata kamu."
> Dia menatap gelas itu. Tidak meminumnya. Tidak mengembalikannya.

Lama tidak ada yang berbicara. Lalu, ke dinding di depannya, bukan ke aku:

EDELWEISS: "Aku bilang Indo kejauhan. Waktu libur."

Dia memutar tutup stabilo di antara jarinya.

EDELWEISS: "Itu bener. Cuma bukan itu alasannya."

EDELWEISS: "Dua tahun, Dev. Tiap mau beli tiket, selalu ada yang lebih penting. Anak baru dateng. UTS. Visa orang."

EDELWEISS: "Selalu ada."

Ponselnya masih menyala di anak tangga. *…tiketnya pasti maha…*

EDELWEISS: "Empat belas pesan yang waktu itu semuanya nanya. 'Libur Oktober pulang, kan?' 'Tiketnya udah?' 'Kapan pulang, Nak?'" Dia mengucapkannya datar, seperti membaca daftar belanja. "Dua tahun Mama nanya terus. Aku jawabnya selalu 'nanti, Ma, lagi banyak.'"

EDELWEISS: "Kali ini aku nggak jawab."

Stabilonya mengetuk lututnya, dua kali.

EDELWEISS: "Terus Mama berhenti nanya."

EDELWEISS: "Tiap tahun aku ngajarin anak baru bedanya. Yang beneran sama yang sopan."

EDELWEISS: "Aku nggak bisa baca yang ini."

### ▸ PILIHAN 2 — Yang Tidak Bisa Dibaca

**A. [Jujur]** "Aku juga nggak bisa baca. Aku bahkan belum bisa baca kamu."
> Dia tertawa, pendek, tanpa suara.
> EDELWEISS: "Jujur banget."
> EDELWEISS: "Semua orang bakal bilang 'pasti beneran kok'. Kamu nggak."
> `efek: Guanxi(Edelweiss) +3; MH +3`
> `flag: ea2_jujur`

**B. [Meyakinkan]** "Mama kamu pasti pengen kamu pulang. Beneran."
> EDELWEISS: "…Iya." Dia mengangguk sekali, seperti orang yang menambah satu baris di daftar. "Mungkin."
> Stabilonya klik. Kalimatku masuk ke tumpukan yang sama dengan empat belas pesan itu.
> `efek: tidak ada perubahan angka`
> `flag: ea2_yakinkan`

**C. [Bertanya]** "Kamu maunya Mama bilang apa?"
> Lama. Aku mendengar napasnya, dan bunyi pipa di dinding.
> EDELWEISS: "…'Pulang, Nak.'" Suaranya sangat kecil. "Itu aja."
> EDELWEISS: "Terus aku tetep nggak bakal pulang." Tawa pendek, tidak ada isinya. "Gila ya."
> Aku tidak mengatakan apa-apa. Menurutku itu bukan pertanyaan.
> `efek: Guanxi(Edelweiss) +4`
> `flag: ea2_tanya_maunya`

*(→ ⤷ GABUNG ke ADEGAN 3)*

---

## ADEGAN 2C — ANAK TANGGA KESEMBILAN

*Cabang pergi. Tangga dalam.*

AKU: "Oke."

Dia mengangguk, ke catatannya. Aku naik. Di belakangku: *klik. Klik.* Berhenti. *Klik.*

Di anak tangga kesembilan aku berhenti. Dia tidak memanggil. Aku tidak berbalik.

**[JIKA FLAG:ea1_mundur]**
> Di ruang santai, mundur pada yang pertama ternyata keliru. Aku tidak tahu apakah sekarang benar.

Lampu sensor padam di belakangku, dan aku tidak tahu apakah itu karena dia sudah pergi atau karena dia tidak bergerak.

*(→ ⤷ GABUNG ke ADEGAN 3)*

`efek: Guanxi(Edelweiss) +1`

---

## ADEGAN 2A — DUA

*Cabang desak. Tangga dalam.*

Stabilonya berhenti. Tutupnya dipasang: *klik.*

EDELWEISS: "Dev."

Dia mengangkat kepala. Wajahnya tidak marah. Wajahnya tidak ada apa-apanya, dan itu lebih buruk.

EDELWEISS: "Aku bilang nggak usah."

Tidak keras. Aku tahu cara menjawab orang yang marah. Aku tidak tahu cara menjawab ini.

Dia mengumpulkan catatannya, tote bag-nya, ponselnya. Layar ponsel itu dibalik menghadap bawah. Baru sekarang.

EDELWEISS: "Aku mau ke atas. Belajar."

Dia naik. Di lantai dua dia menutup pintu dengan tangan, pelan-pelan, sampai bunyi klik terakhir. Tidak ada yang dibanting. Aku lebih suka kalau ada.

*(→ ⤷ GABUNG ke ADEGAN 3)*

`efek: Guanxi(Edelweiss) −2`

---

## ⤷ GABUNG — ADEGAN 3: SORE

*Sore. Lokasi tergantung cabang.*

**[JIKA FLAG:ea2_duduk]**
> Dari lantai bawah, pintu kaca lobi dibanting. Angin, atau seseorang yang terburu-buru. Bunyinya naik sepanjang tangga.
> Edelweiss melonjak. Catatannya jatuh dua anak tangga, dan stabilonya menggelinding sampai ke kakiku.
> EDELWEISS: "Aduh—" Dia tertawa, terlalu cepat. "Senior kok kagetan."
> Aku memungut catatannya dan stabilonya. Dia tidak bilang nggak usah. Tidak ada yang menawarkan.
> EDELWEISS: "Makasih." Nadanya sudah naik satu nada, ke nada yang dia pakai untuk grup. "Udah ah. Grup pasti udah ribut."
> Dia berdiri, menepuk-nepuk rok, dan memasukkan ponselnya ke saku. Layarnya tidak dibalik. Tidak juga dibuka.
> EDELWEISS: "Yang soal tangga, nggak usah bilang siapa-siapa ya. Kan aku senior."
> Kalimatnya bercanda. Aku tidak tertawa, dan dia tidak menunggu aku tertawa.
> Dia naik. Lampu sensor menyala di atas kepalanya, dan dia berjalan di dalamnya.
> **[JIKA FLAG:ea1_tukar]** Gelas kertas itu ikut naik bersamanya. Tidak dikembalikan. Belum impas.
> **[SELAIN ITU]** Aku duduk di anak tangga keenam sampai lampu itu padam lagi.

**[SELAIN ITU]**
> Kamar. Ponselku bergetar pukul 17.05.
> EDELWEISS (di grup, membalas Rizky): "Maaf baru bales!! Isi ulang kartu bus di mesin dekat gerbang timur, bawa KTP 🐱👍"
> RIZKY: "makasih kak!! 🙏"
> BAYU: "kak edel hidup lagi 😂"
> Tiga detik setelah pesan Rizky yang terakhir. Seolah dua jam sepuluh menit itu tidak pernah ada.
> **[JIKA FLAG:ea2_desak]** Aku tidak mengirim apa-apa. Aku sudah tahu bunyi pintu lantai dua yang ditutup pelan.
> **[JIKA FLAG:ea2_pergi]** Aku masih memikirkan anak tangga kesembilan, dan apakah seharusnya aku berbalik.

`flag: ea2_done`
`efek: HUD karakter Edelweiss: penanda arc "2/3"; tidak ada perubahan stat lain`

*(Event selesai. Pemain lanjut ke blok berikutnya seperti biasa.)*

---

## FALLBACK — `fb_ST-EA2` (jika jendela habis tanpa memenuhi syarat)

*Adegan S, satu paragraf, memakai blok Malam H28 atau blok pertama setelah jendela habis. Memicu `ea2_missed`.*

Aku melihatnya dari ujung lorong lantai dua: bibi penjaga asrama duduk dua anak tangga di bawah Edelweiss, sapunya bersandar di dinding. Tidak ada percakapan yang bisa kudengar. Bibi itu mengupas apel dengan pisau lipat, lalu menyodorkan potongan pertama tanpa menoleh. Edelweiss menerimanya dengan dua tangan, tanpa menolak sekali pun. Lampu sensor padam tanpa ada yang menyalakannya lagi. Aku tidak naik, dan tidak turun.

`flag: ea2_missed`
`efek: arc Edelweiss tertutup untuk beat berikutnya (EA3); tidak ada efek angka`

---

## LAMPIRAN A — DAFTAR FLAG

| Flag | Disetel di | Dibaca oleh |
|---|---|---|
| `ea2_done` | Penutup Adegan 3 | Gate ST-EA3 (`prereq`), ST-MS3, ST-MS5 |
| `ea2_missed` | Fallback | Status arc `terlewat`/`sebagian`, ST-MS5; EA3 tertutup |
| `ea2_duduk` | Pilihan 1 B / 1b B | ST-EA3 (Devano tahu caranya), Adegan 3 |
| `ea2_berhenti` | Pilihan 1b B | Varian teks Adegan 2B |
| `ea2_pergi` | Pilihan 1 C / 1b C | ST-EA3 (nada pembuka), Adegan 3 |
| `ea2_desak` | Pilihan 1b A | ST-EA3 (Edelweiss lebih waspada), Adegan 3 |
| `ea2_jujur` | Pilihan 2 A | ST-EA3 |
| `ea2_yakinkan` | Pilihan 2 B | ST-EA3 |
| `ea2_tanya_maunya` | Pilihan 2 C | **ST-EA3** (isi "Pulang, Nak" jadi bahan penjemputan) |

**Dibaca dari event lain (hanya varian teks):** `ea1_tanya_mama`, `ea1_biarkan_mama` (pembuka Adegan 1); `ea1_konkret`,
`ea1_ulang` (satu baris setelah penolakan 1A); `ea1_tukar` (gelas air panas); `ea1_mundur` (satu baris di 2C);
`lb20_belajar` (pintu 1453; satu baris di 2B); LP (baris 陪/帮). Pintu hanya referensi, bukan syarat. Tidak ada flag
`lb19_*` yang dibaca; `lb18_pesan_edel` ("Indo kejauhan") dipakai sebagai kalimat yang dikoreksi Edelweiss sendiri,
tanpa membaca flag-nya.

## LAMPIRAN B — EFEK

| Titik | Δ Guanxi(Edelweiss) | Lain |
|---|---|---|
| Pilihan 1 A (tawar spesifik, ditolak) | 0 | — |
| Pilihan 1b A (desak) | −2 | — |
| Pilihan 1 B / 1b B (duduk) | +1 | CE +1 |
| Pilihan 1 C / 1b C (pergi) | +1 | — |
| Pilihan 2 A (jujur) | +3 | MH +3; total jalur duduk +4 |
| Pilihan 2 B (meyakinkan) | 0 | total jalur duduk +1 |
| Pilihan 2 C (bertanya) | +4 | total jalur duduk +5 |

**Rentang total dialog:** −2 s.d. +5. Sebanding dengan EA1 (+1 s.d. +5) dan Hari 6 (−2 s.d. +10), dan jauh di bawah
satu aktivitas penuh (SO-01: +10). Penalti −2 satu-satunya nilai negatif di arc ini, setara penalti foto diam-diam
di Hari 6. **Gate ST-EA3 = Guanxi ≥ 60**; selisih dari gate EA2 (45) harus datang dari aktivitas sosial biasa.

Tidak ada kunci config baru selain `ea2_min_gx` (= 45, dari tabel gate bible §4). Tidak ada janji yang dicatat di
`tbl_promises` (Edelweiss sengaja tidak meminta apa pun, lihat Lampiran E S7).

## LAMPIRAN C — CATATAN BUDAYA YANG PERLU DIVALIDASI

| Elemen | Klaim | Status |
|---|---|---|
| Penolakan sungguhan vs ritual | Petunjuknya: tidak ada pengulangan (不用不用), tidak ada alasan sopan, tidak ada senyum, mengganti topik, tidak menatap | **Belum divalidasi.** Generalisasi desain untuk keperluan cerita, bukan klaim dari data survei. Tanyakan ke responden apakah petunjuk ini terasa nyata; jangan ditampilkan sebagai aturan |
| 陪 (*péi*) vs 帮 (*bāng*) | 陪 = menemani; 帮 = membantu. Dibedakan sebagai dua cara hadir untuk orang | Umum; muncul hanya sebagai baris narasi bila LP ≥ `lp_tier1`, tidak diucapkan |
| "Nggak apa-apa" yang ambigu | Dalam budaya Indonesia, "nggak apa-apa"/"nggak usah" dari orang tua juga bisa berarti sungkan. Naskah memakainya sebagai cermin kèqi, **bukan** klaim tentang Tiongkok | Pandangan karakter; padanan sungkan perlu dicek di sumber akademik bila dipakai di laporan |
| Homesick pada perantau jangka panjang | 59% responden survei mengalami homesick (Q7). Edelweiss mewakili kasus ekstrem (dua tahun tanpa pulang) | Dari `ev145x`; kasus Edelweiss adalah keputusan naratif Dio |
| Tangga dalam dengan lampu sensor | Tangga asrama memakai lampu sensor gerak yang padam bila tidak ada yang bergerak | **Asumsi dunia** (Lampiran E S9) |
| Menerima dengan dua tangan | Sama dengan Hari 6, 1431, dan EA1 | Sudah dipakai |
| Phonophobia ringan | Edelweiss melonjak oleh pintu kaca yang dibanting; menutup pintu tanpa suara bila marah | Dari lembar karakter (phonophobia ringan); "menutup tanpa suara" adalah pilihan penulisan |

## LAMPIRAN D — KASUS UJI (BVA)

| No | Input | Hasil yang diharapkan |
|---|---|---|
| T1 | `GX:104 = 44` vs `45` pada H24 Siang | Tidak terpicu vs terpicu |
| T2 | `rumor_level = 1` vs `2` | Terpicu vs tidak (fallback bila jendela habis) |
| T3 | `LN:104 = 39` vs `40` | Terpicu vs tidak |
| T4 | `MH = 14` vs `15` | Tidak terpicu vs terpicu (Menarik Diri) |
| T5 | H24 Siang vs H25 Malam | Terpicu H24 Siang; H25 Malam hanya cadangan |
| T6 | `ea1_done` tidak ada (`ea1_missed`) | EA2 tidak terpicu; tidak ada fallback EA2 |
| T7 | Burnout aktif H24 | Ditunda ke blok Malam H25 di dalam jendela; bila jendela habis, fallback |
| T8 | LH1 dan YM1 memenuhi syarat di H25 Malam bersama EA2 | Satu story event per hari: EA2 maju; yang lain bergeser ke hari berikutnya |
| T9 | EA2 H24 Siang, lalu 1455 H24 Malam | Keduanya terpicu; tidak ada konflik (1455 `npc_id = NULL`) |
| T10 | Pilihan 1 A lalu 1b A | `ea2_desak` set; Guanxi −2; Adegan 2A; ponsel dibalik |
| T11 | Pilihan 1 B | `ea2_duduk` set; Guanxi +1; CE +1; Adegan 2B tanpa baris `ea2_berhenti` |
| T12 | Pilihan 1 A lalu 1b B | `ea2_duduk` dan `ea2_berhenti` set; total sama dengan T11; baris "melirik" muncul |
| T13 | Pilihan 1 C, atau 1 A lalu 1b C | `ea2_pergi` set; Guanxi +1 |
| T14 | Pilihan 2 A / B / C | Guanxi +3 / 0 / +4 (total jalur +4 / +1 / +5); MH +3 pada A; flag berbeda |
| T15 | `ea1_tanya_mama` vs `ea1_biarkan_mama` | Dua baris pembuka berbeda; alur sama |
| T16 | `ea1_tukar` vs tidak | Gelas air panas dan dialog "belum impas" hanya ada pada yang pertama |
| T17 | `ea1_konkret` atau `ea1_ulang` pada Pilihan 1 A | Baris "engsel" muncul; tidak ada perbedaan alur |
| T18 | `lb20_belajar` vs tidak | Baris "Kayak di perpus waktu libur" hanya pada yang pertama |
| T19 | LP `= @lp_tier1 − 1` vs `@lp_tier1` | Baris 陪/帮 tidak muncul vs muncul; tidak ada perbedaan alur |
| T20 | Cadangan H25–28 | Baris perpustakaan memakai varian "rame banget hari ini"; waktu pesan grup mengikuti Lampiran E S10 |
| T21 | Event dimainkan dua kali (kembali ke save lama) | `ONCE`; tidak terpicu lagi |
| T22 | Jendela habis tanpa syarat terpenuhi | Fallback satu paragraf (bibi dan apel); `ea2_missed`; EA3 tidak bisa dimainkan |
| T23 | Simulasi 60 hari, empat arketipe | Tidak ada arketipe yang melewati EA2 hanya dengan dialog (gate 45 tetap butuh aktivitas sosial); target `05` tidak berubah. **Periksa khusus** bahwa `PureSocial` dan arketipe seimbang mencapai Guanxi 45 pada H24 |

## LAMPIRAN E — KEPUTUSAN DIO

| # | Hal | Default |
|---|---|---|
| S1 | Blok dan hari | Utama: Siang H24 (libur, tanpa kuliah). Cadangan: **Malam** H25–28, karena Siang hari kerja bisa terkunci aktivitas. Event memakai satu blok tanpa efek aktivitas |
| S2 | Angka Guanxi | −2 s.d. +5. Kunci config baru hanya `ea2_min_gx` = 45 (tabel gate bible §4) |
| S3 | ID | Alias `1511` untuk EA2; node 16700–16799. Mengikuti keputusan K15 di `07_EVENT.md` |
| S4 | Isi kabar dari rumah | **Dikunci Dio:** izin dari Mama ("nggak apa-apa nggak pulang"). **Usulan penyusun, belum dikunci:** empat belas pesan di EA1 adalah pertanyaan "kapan pulang" yang tidak pernah ia jawab, lalu Mama berhenti bertanya; Mama menyebut tiket pasti mahal. Kalau Dio tidak ingin Mama "berhenti bertanya", ganti dua baris di Adegan 2B |
| S5 | Alasan tidak pulang | **Dikunci Dio:** belum pernah pulang dalam dua tahun. **Usulan penyusun:** alasan dinyatakan sebagai "selalu ada yang lebih penting" (anak baru, UTS, visa orang), yaitu sibuk buatan sendiri; biaya tiket hanya disinggung lewat pesan Mama, tidak dijelaskan Edelweiss |
| S6 | Anak tangga ketujuh | Gema disengaja dari Hari 6: ia duduk di anak tangga ketujuh dari bawah. Bisa dibuang dengan menghapus satu klausa di Adegan 1 |
| S7 | Edelweiss tidak meminta apa pun | Sengaja. Pintu 1492 (H37–40) menampilkan "Aku nggak pernah butuh bantuan, Dev. Aku kan senior." Maka EA2 hanya retak: ia membiarkan Devano duduk dan bercerita, tanpa meminta bantuan. Topengnya kembali di akhir Adegan 3 ("Kan aku senior") |
| S8 | Romansa tersirat | Tiga penanda saja: "Aku cuma duduk", "Kamu juga nggak nanya waktu itu" (hanya bila `lb20_belajar`), dan "belum impas" (hanya bila `ea1_tukar`). Tidak ada label dan tidak ada skor |
| S9 | Asumsi dunia | Tangga dalam dengan lampu sensor dan jendela berkawat; stabilo dan tote bag Edelweiss; jam buka perpustakaan H24 (09.00–16.30, lantai 2–3) mengikuti Lampiran D `ev145x`. Tidak menyebut nama kota atau kampung halaman |
| S10 | Adaptasi blok Malam (cadangan H25–28) | Teks ditulis untuk Siang. Untuk cadangan Malam, agent menggeser stempel waktu pesan grup ke 17.52–20.02 (pesan pertama tetap dua jam sepuluh menit sebelum pesan terakhir), mengganti "cahaya dari jendela berkawat" dengan "lampu jalan dari jendela berkawat", dan menjalankan Adegan 3 apa adanya. Tidak mengubah alur |
| S11 | Fallback | Memakai bibi penjaga asrama yang sudah ada di 1450; tidak ada NPC baru bernama. Bibi memberi apel, Edelweiss menerima pada tawaran pertama. Itu sengaja: ia bisa menerima kalau tidak ditanya |
| S12 | Penalti −2 | Menekan penolakan sungguhan dihukum kecil; pertanyaan pertama tidak dihukum (konsisten dengan EA1 S9) |

## LAMPIRAN F — CALLBACK UNTUK BEAT BERIKUTNYA

Arah baris, bukan teks final.

| Beat | Flag | Callback |
|---|---|---|
| ST-EA3 | `ea2_tanya_maunya` | Devano datang tanpa bertanya; yang ia bawa adalah "pulang" dalam bentuk lain (isi final di EA3) |
| ST-EA3 | `ea2_duduk` (semua) | Devano tahu caranya: hadir tanpa tugas. EA3 menjadikannya datang, bukan menawar |
| ST-EA3 | `ea2_desak` | Edelweiss waspada terhadap tawaran; Devano harus tidak menawar sama sekali |
| ST-EA3 | `ea2_pergi` | Edelweiss mengingat bahwa Devano pergi pada "nggak usah" yang serius; satu baris |
| ST-EA3 | `ea1_*` dan `ea2_*` | Satu baris tentang "hitungan" yang akhirnya genap |
| Pintu 1492 (H37–40) | `ea2_done` | Topengnya sudah kembali penuh; "Kan aku senior" di 1492 adalah kalimat yang sama dengan penutup Adegan 3 |
| Event 1455 (H24 Malam) | `ea2_done` | Pesan "(bohong)" Edelweiss terbaca dua kali; tidak perlu tambalan |
| ST-MS3 | `ea2_done` | Satu opsi pertolongan (bantuan Edelweiss) |
| ST-MS5 | `ea1_done`, `ea2_done`, `ea3_done` | Status arc `tuntas`/`sebagian`/`terlewat` dibaca epilog Edelweiss; `ea2_duduk` boleh memilih varian teks |
