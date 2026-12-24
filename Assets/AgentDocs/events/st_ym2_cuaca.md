# ST-YM2 — CUACA (Arc Yang Mei, beat 2, Hari 38 atau 44, hanya hari badai)

**Konvensi naskah** sama dengan `st_ym1_ruang_latihan.md`. Teks biasa = narasi Devano (orang pertama, lampau);
`NAMA:` = dialog; `*(…)*` = pinyin + terjemahan; **▸ PILIHAN**; **[JIKA …]**; **⤷ GABUNG**; `flag:`; `efek:`.
Yang Mei berbicara bahasa Indonesia yang rapi dan agak baku (aku/kamu), dengan serpihan Mandarin. Gerbang memakai nama
kunci config.

**Jenis event:** story event arc, ukuran **M** (4 adegan + 1 adegan fallback), beat kedua arc Yang Mei
(`story_bible_dan_tabel_gate.md` §4). Romansa hanya **tersirat**; tidak dilabeli dan tidak diberi skor.

**Fungsi cerita:** YM1 bertanya siapa yang boleh melihat tawanya. YM2 bertanya siapa yang boleh melihatnya ketika
topengnya tidak bisa dipasang. Aturan arc tetap satu: *jangan menjawab atas namanya, tanyakan padanya*, dan di beat
ini pertanyaannya harus bisa dijawab tanpa suara. Di ST-MS3 dia memberi Devano izin untuk diam. Di sini Devano bisa
mengembalikannya.

**Yang sengaja tidak dijelaskan:** *kenapa* dia takut petir. Tidak ada asal-usul, tidak ada kenangan masa kecil. Kalau
pemain bertanya (Pilihan 3 A), yang keluar adalah senyumnya, bukan jawabannya.

**Yang dibangun untuk beat berikutnya:** (1) kode **pintu terbuka satu senti** ("aku di dalam, boleh diketuk"), yang
sudah dibaca ST-MS5A; (2) **rekaman badai** dan suara Devano di dalamnya, yang dimintakan izin di YM3; (3) satu
ketukan sebagai pertanyaan.

**Beda dengan event 1003:** di 1003 pemain langsung bertindak (memasangkan headphone, lalu menggenggam tangan). Di YM2 semua
tindakan itu hanya terbuka lewat bertanya. Adegan 3 memuat satu koreksi halus untuk itu.

---

## METADATA EVENT

| Field | Nilai |
|---|---|
| ID | `ST-YM2` (alias numerik `1531`; fallback `1536`; lihat Lampiran E, S1) |
| Trigger | `BLOCK_START`, blok **Siang** pada **H38** (Rabu, badai). Cadangan: Siang **H44** (Selasa, badai). Tidak ada hari lain |
| Prioritas / ulang | 60 / `ONCE` |
| Syarat (gate) | `(DAY == 38 \|\| DAY == 44) && FLAG:ym1_done && GX:103 >= @ym2_min_gx && RUMOR < 2 && LN:103 < 40 && MH >= @withdrawn_mh_below && PRESENT:103` |
| NPC | Yang Mei (103). Paduan suara kampus hanya terdengar |
| Lokasi | Kamar asrama (pesan) → Gedung Seni lantai dua: koridor ruang latihan, ruang alat → studio lantai empat (hanya Pilihan 4 A, atau Adegan 4) |
| Node | 17800–17999 (fallback di 17990) |
| Saat event selesai | `SET_FLAG:ym2_done=1; SET_FLAG:ym2_satu_senti=1; CONSUME_SLOT_ON_COMPLETE` |
| Blok | Satu blok. Tanpa efek aktivitas; hanya efek di Lampiran B |
| Aturan Burnout | `blocked_by_status = Burnout`; ditunda ke H44. Bila H44 juga gagal, fallback |
| Bila terlewat | `fb_ST-YM2` menyetel `ym2_missed`; YM3 tidak terpicu dan tidak punya fallback |

**Kenapa Siang:** badai diramalkan pukul empat, sehingga ada waktu untuk sebuah rencana dan waktu untuk rencana itu
gagal. H44 Malam tetap bebas untuk event 1472, dan badai yang sama masih terdengar di ST-MS4 keesokan paginya.

---

## ADEGAN 1 — JAM EMPAT

*Kamar asrama, lalu Gedung Seni, lantai dua. Siang.*

Aplikasi cuaca memasang ikon petir di angka 16.00. Di luar jendela langit masih putih, rata, seperti kertas yang belum dipakai.

Pesannya masuk pukul satu lewat sepuluh.

**[JIKA `ym1_hapus` atau `ym1_sketsa_tutup`]**
> YANG MEI (Tongxin): "Selamat siang. Kalau kamu tidak sibuk, aku di ruang latihan jam setengah tiga. Sampai jam empat. Kalau sibuk tidak apa-apa."
>
> Tiga kalimat, tiga titik. Dia menulis kepadaku seperti menulis kepada bagian administrasi. Tapi dia menulis.

**[SELAIN ITU, JIKA `ym1_minta`]**
> Semalam aku yang bertanya lebih dulu: boleh mampir atau tidak. Jawabannya baru datang sekarang.
>
> YANG MEI (Tongxin): "Boleh. Setengah tiga. Sampai jam empat."

**[SELAIN ITU, JIKA `ym1_mundur`]**
> YANG MEI (Tongxin): "Kamu bilang tidak akan mampir kecuali aku yang minta."
> YANG MEI (Tongxin): "Ini aku minta. Setengah tiga. Sampai jam empat."

**[SELAIN ITU]**
> YANG MEI (Tongxin): "Kamu tidak pernah minta."
> YANG MEI (Tongxin): "Jadi aku yang bilang. Setengah tiga. Sampai jam empat."

**[JIKA `ms3_bantu_ym`]**
> YANG MEI (Tongxin): "Ruang latihan, ya. Jangan studio atas. Jendelanya terlalu besar."

AKU (Tongxin): "Oke."

Aku melihat angka empat itu lagi, lalu ikon di aplikasi cuaca. Aku tidak menulis apa-apa soal itu.

### Koridor

Pukul setengah tiga kurang sedikit, langit tidak putih lagi. Warnanya turun sampai seperti air bekas mencuci kuas. Angin sudah sampai lebih dulu dan menggeser daun-daun platanus dari satu sisi jalan ke sisi lain.

Dari tangga Gedung Seni aku sudah bisa mendengar bahwa ada yang salah. Bukan viola. Dua puluh orang, barangkali lebih, menyanyikan satu suku kata panjang bersama-sama, berhenti, lalu ditegur seseorang dan mengulanginya.

Di pintu ruang latihan paling ujung ada kertas baru.

> 合唱团排练 · 借用至 18:00
> *(Héchàngtuán páiliàn · Jièyòng zhì shíbā diǎn — "Latihan paduan suara · Dipakai sampai pukul 18.00.")*

**[JIKA LP ≥ @lp_tier1]**
> Aku membacanya sampai selesai. Di bawahnya ada kertas lama yang tertutup separuh, jadwal pemakaian ruangan, tulisan tangan. Di kotak hari ini, pukul 14.00 sampai 18.00, ada satu nama yang sudah kuhafal bentuknya: 杨梅. Dicoret dengan penggaris.

**[SELAIN ITU]**
> Yang bisa kubaca cuma angkanya. Delapan belas. Di bawah kertas itu masih ada kertas lama yang tertutup separuh, dan di salah satu kotaknya ada dua karakter yang bentuknya kukenal, 杨梅. Dicoret dengan penggaris.

Ponselku bergetar.

YANG MEI (Tongxin): "Ruangannya dipakai. Maaf. Lain kali saja."

Aku sedang mengetik balasan ketika jendela di ujung koridor menjadi putih. Hanya sekejap. Aku sempat menunggu, dan berpikir mungkin tidak akan ada bunyinya, dan lalu bunyi itu datang dan kaca di seluruh koridor ikut menjawab.

Paduan suaranya pecah jadi jeritan kecil, lalu tawa.

Pukul setengah tiga lewat dua. Bukan pukul empat.

### ▸ PILIHAN 1 — Lain Kali Saja

**A. [Tulis: "Aku di lantai dua. Kalau kamu mau sendiri, aku pulang. Kalau nggak, bilang di mana."]**
> Tiga titik muncul di layar. Hilang. Muncul lagi. Tidak ada orang yang butuh selama itu untuk menulis "pulang saja".
> YANG MEI (Tongxin): "器材室"
> YANG MEI (Tongxin): "sebelah tangga"
> Tanpa titik. Tanpa huruf besar. *(Qìcáishì — "Ruang alat.")*
> `flag: ym2_tanya_posisi`
> `efek: Guanxi(103) +1`

**B. [Telepon dia]**
> Nada sambung di telingaku, dan hampir bersamaan, dering yang teredam dari balik dinding di dekat tangga. Satu kali. Terputus.
> Dua orang dari paduan suara yang keluar untuk melihat hujan menoleh ke arah dinding itu. Aku pura-pura sedang mencari sinyal sampai mereka masuk lagi.
> `flag: ym2_telepon`

**C. [Cari sendiri, pelan-pelan]**
> Aku berjalan balik menyusuri koridor. Pintu, pintu, pintu, semuanya tertutup rapat. Lalu satu, di sebelah tangga, dengan papan kecil 器材室 *(Qìcáishì — "Ruang Alat")*. Yang ini tidak.
> `flag: ym2_cari`

### ⤷ GABUNG

Pintu ruang alat itu lebih tua dari pintu-pintu lain, kayu tebal, gagangnya kuningan. Terbuka selebar jari. Di dalam gelap.

**[JIKA `ym1_pintu_celah`]**
> Celah yang sama dengan yang pernah kutinggalkan di pintu ruang latihan. Waktu itu tanganku yang berhenti. Kali ini bukan tanganku.

---

## ADEGAN 2 — RUANG ALAT

*Gedung Seni, lantai dua, di depan pintu ruang alat.*

Kilat lagi. Lewat celah itu, selama setengah detik, aku melihat isi ruangannya: rak besi, dudukan not yang dilipat dan ditumpuk, kotak-kotak selo berdiri berjajar seperti orang yang sedang antre. Di bawah meja panjang di tengah, di antara dua kotak, ada pita putih gading.

Lalu gelap lagi, dan bunyinya menyusul.

Dari dalam tidak ada suara apa pun. Itu yang membuatku tahu dia mendengarku datang.

### ▸ PILIHAN 2 — Celah Selebar Jari

**A. [Ketuk satu kali. "Ini aku. Boleh masuk? Ketuk sekali kalau boleh."]**
> Lama. Hujan mulai jatuh di atap jembatan penghubung, besar-besar, satu per satu.
> *Tok.*
> Dari bawah, dekat lantai. Seperti buku jari pada kaki meja.
> `flag: ym2_ketuk_pintu`
> `efek: Guanxi(103) +1`

**B. [Masuk dan duduk di sebelahnya]**
> Aku mendorong pintunya. Cahaya koridor masuk lebih dulu dariku, sampai ke bawah meja, sampai ke wajahnya, dan dia memalingkan wajah itu ke kotak selo.
> YANG MEI: "Pintunya."
> Hanya itu. Aku mundur sampai ke koridor lagi dan menarik pintu itu ke tempatnya semula. Tanganku di gagang. Aku mengetuk, terlambat.
> AKU: "Maaf. Boleh?"
> Dua petir lewat sebelum ada jawaban.
> YANG MEI: "...Sekarang boleh."
> `flag: ym2_masuk`
> `efek: Guanxi(103) −1`

**C. [Duduk di lantai koridor, punggung ke dinding di samping pintu]**
> Lantainya dingin. Aku duduk di sisi yang tidak kelihatan dari celah dan meletakkan tas di pangkuan. Paduan suara di ujung koridor sudah mulai lagi. Aku tidak mengatakan apa-apa. Rasanya bodoh, dan aku tetap di situ.
> Tiga petir kemudian:
> YANG MEI: "Kamu di luar?"
> AKU: "Di luar."
> YANG MEI: "Lantainya dingin."
> AKU: "Iya."
> Hening.
> YANG MEI: "...Di dalam ada karpet."
> `flag: ym2_luar`
> `efek: Guanxi(103) +1`

### ⤷ GABUNG

Aku masuk menyamping, sesempit yang aku bisa, dan meraih gagang di belakangku.

YANG MEI: "Jangan ditutup."

Aku berhenti.

YANG MEI: "Jangan dibuka."

Dalam gelap itu aku melihat tangannya terangkat dari telinganya, hanya sebentar. Ibu jari dan telunjuk, dengan jarak kecil di antaranya. Satu senti.

Aku menggeser pintunya sampai tinggal sebanyak itu.

---

## ADEGAN 3 — SATU KETUK, DUA KETUK

*Ruang alat. Badai tepat di atas gedung.*

Karpetnya potongan sisa, berbau debu dan minyak kayu. Aku duduk di depan meja, bukan di bawahnya, dengan jarak satu kotak selo di antara kami. Dari sini aku hanya melihat lututnya yang ditekuk, sepatunya yang rapi, dan dua telapak tangan yang menekan telinga sampai siku-sikunya bergetar.

**[JIKA `dr_ym2_headphone`]**
> Ada headphone di kepalanya. Satu sisi menutup telinga kiri, satu sisi digeser ke belakang supaya telinga kanannya bebas.
> YANG MEI: "Sekarang aku bawa sendiri." Suaranya datar karena dia memegangnya erat-erat supaya datar. "Tapi kalau dua-duanya kupasang, aku tidak tahu ada orang datang."
> Dari sisi yang terbuka merembes bunyi yang kukenal. Logam, pelan, berlapis-lapis.
> AKU: "Itu gamelan."
> YANG MEI: "Yang waktu itu." Jeda. "Aku mencarinya dua jam."

**[JIKA `dr_ym2_genggam`]**
> Petir berikutnya tidak memberi jarak antara cahaya dan bunyi. Tanganku sudah bergerak sebelum aku memikirkannya. Aku menghentikannya di atas kotak selo.
> Dia melihat tangan itu.
> YANG MEI: "Waktu di perpustakaan kamu langsung pegang."
> AKU: "Iya."
> YANG MEI: "Aku tidak keberatan." Napasnya pendek-pendek. "Tapi tanya dulu."
> AKU: "Boleh?"
> Dia tidak menjawab. Satu tangannya turun dari telinga dan memegang ujung lengan jaketku. Kainnya saja.

### ▸ PILIHAN 3 — Yang Bisa Dijawab

**A. ["Kenapa bisa setakut ini?"]**
> Dia menurunkan kedua tangannya. Dalam cahaya kilat berikutnya aku melihatnya memasang senyum itu, yang tenang dan dewasa, yang dari gerbang, di bawah meja, dengan rambut lepas dari pitanya.
> YANG MEI: "我没事。" *(Wǒ méi shì. — "Aku tidak apa-apa.")* "Maaf kamu jadi repot. Sebentar lagi juga lewat."
> Bunyinya datang. Senyum itu tidak bergerak sedikit pun. Hanya buku-buku jarinya.
> Aku ingin menarik pertanyaanku. Yang bisa kulakukan cuma tidak menambahnya.
> `flag: ym2_desak`
> `efek: Guanxi(103) −1`

**B. ["Satu ketuk iya, dua ketuk nggak. Mau aku ngomong?"]**
> *Tok, tok.*
> AKU: "Mau aku diam?"
> *Tok.*
> AKU: "Mau aku di sini?"
> Yang ini lebih lama.
> *Tok.*
> Jadi aku diam, dan di situ. Setiap beberapa menit, tanpa ditanya, ada satu ketukan lagi dari bawah meja. Aku membalasnya di lantai. Kurasa kami tidak sedang membicarakan apa-apa.
> `flag: ym2_ketukan`
> `efek: Guanxi(103) +2`

**C. [Tunggu kilat, lalu hitung pelan: "Satu… dua… tiga…"]**
> Aku sampai di empat waktu bunyinya datang. Kilat lagi. Satu, dua, tiga, empat, lima.
> YANG MEI: "Terlalu cepat."
> AKU: "Petirnya?"
> YANG MEI: "Kamu." Satu tangannya sudah turun ke lantai. Telunjuknya mengetuk karpet, rata sekali. "Satu detik itu segini. Enam puluh per menit. Yang kamu hitung tadi hampir sembilan puluh."
> Kilat.
> YANG MEI: "Satu. Dua. Tiga. Empat. Lima. Enam." Bunyi. "Dibagi tiga. Dua kilometer."
> Kilat berikutnya dia sampai sembilan. Yang sesudahnya, dua belas. Setiap kali, dia membaginya dengan tiga dan melaporkan hasilnya ke kaki meja.
> `flag: ym2_hitung`
> `efek: Guanxi(103) +2`

### ⤷ GABUNG

Di ujung koridor paduan suara masih menyanyi. Tidak ada yang memberi tahu mereka bahwa ini bukan sore yang biasa.

YANG MEI: "Di atas."

AKU: "Apa?"

YANG MEI: "Studio. Di jendela." Dia menelan ludah. Kata-katanya keluar satu-satu, seperti dikeluarkan dari saku. "Alat perekamku. Kutaruh di luar kusen. Rencananya... kupasang jam dua, turun, lalu sampai jam enam di ruangan yang tidak ada suaranya. Besok baru kuambil."

Kilat. Dia menunggu bunyinya lewat.

YANG MEI: "Kalau airnya masuk, rusak."

Aku mencoba menyusun kalimat itu dari ujung ke ujung. Orang ini, setiap kali ada badai, menaruh alat perekam di jendela.

### ▸ PILIHAN 4 — Lantai Empat

**A. ["Mau aku ambil?"]**
> Dia mengangguk. Lalu matanya pindah ke pintu.
> AKU: "Kutinggal segini." Aku menunjukkan satu senti dengan jariku. "Aku lari."
>
> Studio di lantai empat isinya cahaya. Jendela besar itu memperlihatkan semuanya: teluk, hujan yang datang miring, garis putih yang turun ke air dan tetap tinggal di mata sesudah hilang. Tidak ada tempat di ruangan ini untuk tidak melihatnya.
>
> Alat itu sebesar kotak kacamata, dibungkus plastik dan diikat ke kusen dengan pita gading. Lampu merahnya menyala. Aku membawanya masuk, menarik jendela sampai terkunci, dan berdiri di sana dengan lengan basah sampai siku.
>
> AKU: "Oke. Jangan rusak, ya."
>
> Baru di tangga aku sadar aku mengatakannya kepada alat yang sedang merekam.
>
> Aku mengetuk pintu ruang alat satu kali sebelum masuk.
> `flag: ym2_rekam_langkah`
> `efek: Guanxi(103) +1`

**B. ["Biar di sana dulu. Aku di sini."]**
> YANG MEI: "Itu punyaku."
> Tidak keras. Aku baru mendengar kalimatku sendiri sesudah dia menjawabnya.
> AKU: "Iya. Maaf. Mau kamu gimana?"
> Dia berpikir selama dua petir.
> YANG MEI: "...Di sini dulu. Nanti kita ambil."
> `flag: ym2_rekam_sesudah`

**C. ["Mana yang lebih kamu mau? Aku ambil, atau aku di sini?"]**
> Dia menatapku dari bawah meja. Kelihatannya tidak ada yang pernah menyuruhnya memilih di tengah hal seperti ini.
> YANG MEI: "Boleh memilih?"
> AKU: "Boleh."
> YANG MEI: "Di sini." Lalu, lebih pelan, "Alatnya bisa beli lagi."
> `flag: ym2_rekam_sesudah`
> `efek: Guanxi(103) +1`

### ⤷ GABUNG

---

## ADEGAN 4 — KALAU PINTUNYA BEGINI

*Ruang alat, lalu koridor. Menjelang pukul lima.*

Jaraknya makin jauh. Bunyinya lama-lama tinggal gumam di seberang teluk, lalu tinggal hujan, lalu tinggal talang air.

Dia keluar dari bawah meja dengan urutan yang teratur: tas, sepatu, pita. Pitanya dilepas, dirapikan di pangkuan, dan diikat lagi tanpa cermin. Aku melihat ke kotak-kotak selo selama dia melakukannya.

**[JIKA `ym1_tertawa`]**
> AKU: "Kalau yang ini, kebanyakan makannya sudah berapa lama?"
> Dia melihat kotak selo di sebelahnya, yang tingginya hampir sebahunya.
> YANG MEI: "Yang ini," katanya, serak, "makan berdua."
> Tawanya kecil dan habis di tengah. Dia kelihatan kaget karena masih punya.

YANG MEI: "Biasanya Edel yang datang. Dia bawa bantal." Dia memasukkan tali tasnya yang keluar. "Hari ini aku bilang padanya ruangannya dapat."

AKU: "Kenapa?"

YANG MEI: "Urusannya sudah banyak."

Dia mengatakannya dengan nada yang sangat mirip dengan nada orang lain yang kukenal. Aku tidak memberitahunya.

**[JIKA `ym2_rekam_langkah`]**
> Alat perekam itu ada di atas meja, masih terbungkus plastik. Lampu merahnya masih menyala. Dia menekan tombolnya, mengeringkannya dengan ujung lengan baju, dan menulis tanggal di selembar stiker kecil.

**[JIKA `ym2_rekam_sesudah`]**
> Kami naik bersama. Dia berhenti di ambang studio, melihat jendela besar itu, langit yang sudah robek di sebelah barat, dan baru sesudah itu masuk. Alat perekamnya masih terikat di kusen dengan pita gading, basah kuyup di dalam plastiknya. Lampu merahnya menyala.
> AKU: "Masih nyala."
> YANG MEI: "Masih merekam." Dia menekan tombolnya, dan menulis tanggal di selembar stiker kecil.

AKU: "Kamu punya banyak?"

YANG MEI: "Satu folder." Dia menempelkan stiker itu lurus-lurus. "Belum pernah kudengarkan. Satu pun."

Aku menunggu apakah ada lanjutannya. Tidak ada, jadi aku tidak mencarinya.

### Koridor

Paduan suara sudah pulang. Di pintu ruang alat dia berhenti, melihat celah itu dari luar, lalu menarik daun pintunya sampai tersisa selebar yang tadi.

YANG MEI: "Kalau pintuku begini, berarti aku di dalam." Dia memeriksa jaraknya dengan jari. "Boleh diketuk."

AKU: "Kalau tertutup?"

YANG MEI: "Aku juga di dalam."

Dia memikirkannya sebentar.

YANG MEI: "Tapi jangan."

**[JIKA `ym2_desak`]**
> AKU: "Soal yang kutanya tadi —"
> YANG MEI: "Aku tidak punya jawabannya." Dia mengatakannya kepada gagang pintu. "Kalau punya, sudah kuperbaiki dari dulu."

Di jembatan penghubung lantainya penuh genangan. Dia berjalan mengitari semuanya, satu per satu, dengan teliti. Aku menginjak dua.

`flag: ym2_done`
`flag: ym2_satu_senti`

---

## FALLBACK — `fb_ST-YM2` (jika H38 dan H44 lewat tanpa memenuhi syarat)

*Lobi asrama. Malam, H45 atau H46. Satu paragraf.*

Edelweiss masuk lewat pintu lobi dengan bantal di bawah lengan. Bantal tidur sungguhan, bersarung garis-garis, dengan satu sudut yang basah. Di belakangnya Yang Mei, tasnya rapi, pitanya rapi. "Habis nginep?" tanyaku. Edelweiss membuka mulut, dan aku melihat Yang Mei menggeleng, sedikit sekali, tidak kepadaku. "Laundry," kata Edelweiss. Yang Mei mengangguk padaku dengan sopan dan menanyakan proyekku, dan aku menjawab, dan percakapan itu lancar sampai mereka berdua naik tangga.

`flag: ym2_missed` *(tanpa `ym2_done`; YM3 tidak terpicu)*
`efek: tidak ada`

---

## LAMPIRAN A — DAFTAR FLAG

| Flag | Disetel di | Dibaca oleh |
|---|---|---|
| `ym2_done` | Akhir event | Gate ST-YM3; status arc (`EndingRules.ArcBeatFlags`, sudah ada di kode) |
| `ym2_missed` | Fallback | Status arc; YM3 tertutup |
| `ym2_satu_senti` | Akhir event | ST-YM3 (Adegan 1, 6). ST-MS5A membaca `ym3_done`, yang selalu mengandaikan flag ini |
| `ym2_tanya_posisi` / `ym2_telepon` / `ym2_cari` | Pilihan 1 A / B / C | Penanda; tidak dibaca event lain |
| `ym2_ketuk_pintu` / `ym2_masuk` / `ym2_luar` | Pilihan 2 A / B / C | Penanda; bebas dipakai epilog |
| `ym2_desak` | Pilihan 3 A | Adegan 4 (dua baris) |
| `ym2_ketukan` / `ym2_hitung` | Pilihan 3 B / C | ST-YM3 (Adegan 4, satu baris varian) |
| `ym2_rekam_langkah` | Pilihan 4 A | Adegan 4; ST-YM3 (suara Devano di rekaman) |
| `ym2_rekam_sesudah` | Pilihan 4 B / C | Adegan 4; ST-YM3 (suara Devano di rekaman) |

**Dibaca dari event lain (hanya varian teks):** `ym1_hapus`, `ym1_sketsa_tutup`, `ym1_minta`, `ym1_mundur` (pesan
pembuka; `ym1_pamit_diam` jatuh ke SELAIN ITU), `ym1_pintu_celah`, `ym1_tertawa`, `ms3_bantu_ym`,
`dr_ym2_headphone`, `dr_ym2_genggam`, LP.

**Eksklusif:** `ym2_rekam_langkah` dan `ym2_rekam_sesudah`; **tepat satu** harus terset di akhir event, karena YM3
bergantung padanya. `dr_ym2_headphone` dan `dr_ym2_genggam` **tidak** eksklusif: di database 1003 berurutan (headphone di
node 7301, lalu genggam di node 7302), jadi pemain yang menyelesaikan 1003 selalu punya keduanya. Kedua blok di Adegan 3
ditampilkan berurutan, headphone dulu.

---

## LAMPIRAN B — EFEK

| Titik | Δ Guanxi(Yang Mei) |
|---|---|
| Pilihan 1 A / B / C | +1 / 0 / 0 |
| Pilihan 2 A / B / C | +1 / −1 / +1 |
| Pilihan 3 A / B / C | −1 / +2 / +2 |
| Pilihan 4 A / B / C | +1 / 0 / +1 |

**Rentang total:** −2 s.d. +5, sama dengan YM1 (jalur foto) dan EA2. Tidak ada stat lain yang berubah. Tidak ada
janji di `tbl_promises`. Kunci config baru: `ym2_min_gx` = 45 (tabel gate bible §4).

---

## LAMPIRAN C — CATATAN BUDAYA DAN FAKTA YANG PERLU DIVALIDASI

| Elemen | Klaim | Status |
|---|---|---|
| 合唱团排练 · 借用至 18:00 | Bentuk pengumuman pemakaian ruangan | Cek penutur asli |
| 器材室 (*qìcáishì*) | Ruang penyimpanan alat; untuk alat musik bisa juga 乐器室 | Cek penutur asli mana yang lebih wajar di gedung seni |
| 我没事 (*wǒ méi shì*) | "Aku tidak apa-apa"; dipakai juga sebagai penutup percakapan | Umum; konsisten dengan 1475 |
| Jeda kilat ke bunyi dibagi tiga = jarak dalam km | Kecepatan bunyi di udara ± 340 m/detik, jadi ± 3 detik per km | Benar sebagai perkiraan |
| Berada di dekat jendela besar saat badai (Pilihan 4 A) | Anjuran keselamatan umum: jauhi jendela dan benda di luar ruangan saat petir | **Perlu sadar:** Devano menarik alat dari luar kusen saat badai. Lihat Lampiran E, S6 |
| "Aku tidak punya jawabannya" | Ketakutan tanpa sebab yang bisa diceritakan | Pilihan penulisan; tidak mengklaim apa pun secara klinis |

---

## LAMPIRAN D — KASUS UJI (BVA)

| No | Input | Hasil yang diharapkan |
|---|---|---|
| T1 | `GX:103 = 44` vs `45` pada H38 Siang | Tidak terpicu vs terpicu |
| T2 | `RUMOR = 1` vs `2` | Terpicu vs tidak |
| T3 | `LN:103 = 39` vs `40` | Terpicu vs tidak |
| T4 | `MH = 14` vs `15` | Tidak terpicu vs terpicu |
| T5 | H37, H38, H39, H43, H44, H45 Siang | Hanya H38 dan H44 |
| T6 | H38 Pagi dan H38 Malam | Tidak terpicu |
| T7 | `ym1_done` tidak ada | YM2 dan fallback-nya tidak terpicu |
| T8 | Burnout pada H38 | Ditunda ke H44 |
| T9 | YM2 vs 1471 (H38 Siang, prioritas 50) | YM2 menang; 1471 hilang |
| T10 | YM2 vs pintu 1492 / 1493 di H38 | YM2 menang; keduanya masih punya H39–40 / H39–41 |
| T11 | 1003 belum pernah terpicu sampai H38 (misal MH > 70 di H11 dan H33) | **Setelah tambal** Lampiran F: 1003 tidak terpicu lagi di H38. Tanpa tambal: 1003 bisa muncul di Pagi H38, beberapa jam sebelum YM2 |
| T12 | Kedua flag `dr_ym2_*` kosong | Adegan 3 langsung ke Pilihan 3; alur utuh |
| T13 | `ym1_hapus`, `ym1_minta`, `ym1_mundur`, `ym1_pamit_diam` | Empat pembuka berbeda; `ym1_hapus` menang bila bersamaan dengan flag pamit |
| T14 | Semua kombinasi pilihan (81) | Total di antara −2 dan +5 |
| T15 | Pilihan 4 A / B / C | Tepat satu dari `ym2_rekam_langkah` / `ym2_rekam_sesudah` |
| T16 | H38 dan H44 lewat tanpa terpicu, `ym1_done` ada | Fallback H45 Malam (atau H46 Malam); `ym2_missed` |

---

## LAMPIRAN E — KEPUTUSAN DIO

| # | Hal | Default |
|---|---|---|
| S1 | ID dan node | Alias `1531`, fallback `1536`; node 17800–17999 (dilebarkan supaya teks tidak perlu dipotong). Melanjutkan pola YM1 (`1530`/`1535`). Belum dikonfirmasi |
| S2 | Gate 45 vs 50–65 | Naskah memakai 45 (bible). LAPORAN §24.3 menyarankan 50–65, tapi angka itu dari sebelum aturan sosial 15 Des. Kalibrasi ulang sebelum diubah |
| S3 | Alasan takut petir | Tidak pernah diungkap, juga di YM3 dan epilog. Kalau kamu punya canon asal-usulnya, simpan di lembar karakter saja |
| S4 | Rekaman badai | Dari rencana 9 Des (kamu setuju secara garis besar). Di sini baru benihnya: dia merekam, belum pernah mendengarkan, tidak bilang untuk apa |
| S5 | Romansa tersirat | Satu penanda: ujung lengan jaket (`dr_ym2_genggam`). Pemain yang tidak pernah mendapat event 1003 tidak melihat penanda ini, dan itu sengaja |
| S6 | Pilihan 4 A | Naik ke jendela saat badai tidak bijak secara keselamatan. Alternatif: alatnya di sisi dalam kusen, jadi Devano hanya menutup jendela. Usul: pakai alternatif itu bila pembimbing mempermasalahkan |
| S7 | Edelweiss dibohongi | Yang Mei bilang "ruangannya dapat" supaya Edel tidak datang. Cocok sebelum maupun sesudah EA3 |
| S8 | H44 sebagai cadangan | Teks tidak menyebut hari atau berapa kali ada badai, jadi berlaku untuk kedua tanggal |

---

## LAMPIRAN F — CALLBACK DAN TAMBAL

| Sasaran | Flag | Isi |
|---|---|---|
| ST-YM3 | `ym2_rekam_langkah` / `_sesudah` | Suara Devano ada di karya; Yang Mei meminta izinnya |
| ST-YM3 | `ym2_satu_senti` | Pintu ruang persiapan, dan baris terakhir arc |
| ST-YM3 | `ym2_ketukan` / `ym2_hitung` | Satu baris varian di puncak Adegan 4 |
| ST-MS4 (H45 Pagi) | `ym2_done` | Tidak perlu apa-apa. "Dia tidak menyebut semalam. Aku juga tidak." sudah bekerja sendiri |
| **Event 1003 (wajib)** | — | Batasi ke badai sebelum YM2: tambahkan `&& DAY <= 33` pada `condition_expr`. Tanpa ini, 1003 yang tertunda bisa muncul di hari yang sama dengan YM2 atau sesudahnya, dan "pertama kali melihatnya takut" jadi salah urut |
| **Event 1003 (disarankan)** | — | Node 7302 tampil tepat sesudah headphone dipasang, tapi teksnya sudah berterima kasih atas "kehangatan tanganmu", padahal pilihan menggenggam baru muncul di node itu. Usul teks 7302: *"Dia tidak mengatakan apa-apa sampai lagunya hampir habis. 'Ini apa?' 'Gamelan.' Dia mengangguk, lalu memutarnya lagi dari awal. Kilat berikutnya tetap membuat bahunya naik."* Opsi, angka, dan urutannya tidak berubah |
