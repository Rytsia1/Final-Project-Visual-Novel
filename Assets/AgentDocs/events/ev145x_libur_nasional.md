# EVENT 1450–1455 — LIBUR HARI NASIONAL: KAMPUS KOSONG (Hari 18–24)

**Konvensi naskah** sama dengan `day4_dua_wajah_v2.md`. Gerbang dan angka memakai nama kunci config.
Efek Guanxi dari pilihan sosial memakai `response_code` / aktivitas yang sudah ada (03 bagian E), bukan angka
di opsi.

**Jenis event:** rangkaian enam event kecil di minggu libur. Berbeda dari 调休 dan Zhongqiu: libur ini
**tidak tersembunyi**. Hari-harinya sudah tidak punya kuliah wajib (`tbl_calendar_days`), dan HUD menampilkan
lencana "Libur Hari Nasional" dari `day_kind = 'libur_nasional'`. Yang tidak diberi tahu gim adalah bahwa
kampus kosong, siapa yang pergi, dan apa yang tutup. Pemain mengetahuinya lewat tindakannya sendiri.

**Dasar tanggal:** Hari 18–24 = Kamis 1 Oktober sampai Rabu 7 Oktober 2026 (libur 1–7 Oktober, pengumuman
Kantor Dewan Negara 4 Nov 2025). Hari 25 (Kamis 8 Oktober) kuliah normal. Hari 27 (Sabtu 10 Oktober) hari masuk
pengganti, lihat `ev144x_tiaoxiu.md`. Hari 20 dan 21 memang akhir pekan; lima hari kerja yang hilang adalah
Hari 18, 19, 22, 23, 24.

**Dasar data survei:** Q7: 59% mengalami homesick. Q13: 34% sering ketinggalan informasi penting. Q12: 53%
menyebut makan bersama sebagai cara membangun keakraban. Q9: 44% kesulitan memesan makanan halal. Q14: 69%
menganggap penguasaan aplikasi lokal persiapan terpenting kedua.

**Inti ceritanya:** libur panjang adalah ujian bagi pemain yang membangun hubungan hanya lewat tatap muka.
Teman lokal pulang. Yang tersisa hanya orang yang sengaja dijaga hubungannya, dan satu perantau yang
tidak punya tempat pulang sedekat itu.

Node: 15750–15899. Event 1450–1455 semuanya `npc_id = NULL` (lihat bagian 0.3).

---

## 0. Prasyarat teknis

### 0.1 Kehadiran NPC (`tbl_npc_presence`)

Tabel data konten (tanpa tabel save), seed `Scripts/Editor/Seeds/npc_presence_v1.sql`:

```sql
CREATE TABLE IF NOT EXISTS tbl_npc_presence (
  npc_id INTEGER NOT NULL,
  day_from INTEGER NOT NULL,
  day_to INTEGER NOT NULL,           -- inklusif
  state TEXT NOT NULL,               -- 'AWAY'
  note TEXT,
  PRIMARY KEY (npc_id, day_from)
);
```

| NPC | Hari | State | Alasan (tidak ditampilkan) |
|---|---|---|---|
| 103 Yang Mei | 18–24 | AWAY | Mahasiswi lokal, pulang ke rumah orang tuanya. Kembali Hari 24 Malam (1455) |
| 102 Li Haoran | 18–21 | AWAY | Pulang. Kembali Hari 22 untuk server lab (1454) |
| 104 Edelweiss | — | tidak pernah | Perantau dari Indonesia ke Tiongkok seperti Devano; Indonesia terlalu jauh untuk libur tujuh hari (dikonfirmasi Dio) |
| 101 Xiang Bai | — | tidak diatur | Dosen; tidak ada aktivitas sosial dengannya di Hari 18–24 yang butuh kehadirannya |

**Atom evaluator baru:** `AWAY:<npcId>` dan `PRESENT:<npcId>` (= `!AWAY`), dibaca dari tabel ini dengan `DAY`
sekarang. Tambahkan juga ke `SimConditionEvaluator` supaya simulator ikut.

**Aturan `ActivityRules.Check`:** aktivitas yang butuh pertemuan tatap muka dengan NPC target (`SO-01`,
`SO-03`, `SO-04`, `SO-05`, `SO-06`, dan peserta `SO-07`) **ditolak** untuk NPC AWAY, dengan alasan
"sedang pulang kampung". `SO-02` (sapa lewat Tongxin) **tetap boleh** untuk NPC AWAY. Jadi pemain sosial
tetap punya jalan, tapi tidak bisa makan bersama.

**Aturan loneliness:** loneliness NPC AWAY **tidak naik** selama Hari 18–24 (ambang Q13 tidak boleh terpicu
karena NPC-nya sendiri sedang di rumah). Hitung normal lagi mulai hari pertama dia hadir.

**Event NPC yang harus diblokir saat AWAY.** Tambahkan aturan umum di `EventManager`: event dengan
`npc_id` yang sedang AWAY tidak memenuhi syarat. Event 1450–1455 memakai `npc_id = NULL`, jadi tidak terkena.
Aturan umum itu mencakup 1411 (Yang Mei), 1412 (Haoran), 1002 (Baozi Haoran, 5–25), 1003 (Badai
Perpustakaan, Yang Mei) tanpa mengubah satu per satu. Bila agent lebih suka eksplisit, tambahkan
`!AWAY:103` ke `condition_expr` 1411 dan 1003, dan `!AWAY:102` ke 1412 dan 1002. Event 1050 (ingatan
Haoran) tetap boleh karena itu kenangan, bukan pertemuan.

### 0.2 Kunci config baru

| Kunci | Nilai | Sumber |
|---|---|---|
| `lib_candy_gx` | 3 | Desain, bukan survei. Hadiah kecil permen Edelweiss di 1453 (cabang belum akrab). Setara kira-kira sepertiga `SO-01` |

Tandai `is_survey_derived = 0`. Tidak ada kunci lain: efek memakai aktivitas yang sudah ada
(`UR-02`, `SO-01`, `SO-02`, `SO-04`, `PU-04`) dan nilai gagal `UR-02`.

### 0.3 Dua perbaikan kalender yang wajib sebelum event ini diseed

**(a) Badai Hari 12 bentrok dengan Zhongqiu dan Event 1003.** `tbl_weather_calendar` menandai Hari 12 sebagai
`HujanBadai`. Akibatnya (1) Event 1003 (Badai di Perpustakaan, `ONCE`, tanpa syarat hari) terpicu di Hari
12, di perpustakaan, pada hari libur Zhongqiu; dan (2) adegan menatap bulan di 1432 jatuh pada malam badai.
Perbaikan: **pindahkan badai Hari 12 ke Hari 11** (Kamis, hari kuliah). Hari 12 menjadi `Cerah`. Proporsi
36/15/9 tidak berubah. Hari 1–10 tetap bebas badai.

**(b) UTS jangan mulai di hari libur.** `cal_uts_start = 24` jatuh di hari libur terakhir. Ubah ke
**`25`** (Kamis 8 Oktober, hari kuliah pertama setelah libur). `cal_uts_end = 30` tetap. Pengali UTS
(`cal_uts_pct = 0,3125` → ×1,3125) jadi berlaku 6 hari, bukan 7. Event 1420 (penanda minggu UTS) ikut
terpicu di Hari 25 karena syaratnya `DAY == @cal_uts_start`.

**Ketergantungan cuaca yang harus dijaga tes:** 1452 ditulis untuk malam badai Hari 19. Seed cuaca harus
menjamin Hari 19 = `HujanBadai`. Kalau Dio mengedit tabel cuaca, tes T7 gagal dan mengingatkan.

### 0.4 Gerbang bersama

`TAHU_INFO_GRUP` didefinisikan di `ev144x_tiaoxiu.md`. Event 1450 menambah satu flag, `lb18_baca`, yang
ikut dibaca oleh 1441 (lihat bagian 0.5).

### 0.5 Perubahan pada `ev144x_tiaoxiu.md`

Pengumuman libur resmi universitas biasanya memuat hari masuk pengganti sekaligus. Jadi pemain yang
membaca pengumuman Hari 18 tahu soal Sabtu 10 Oktober:

`TAHU_HARI_27` = `TAHU_INFO_GRUP || FLAG:tx7_izin || FLAG:lb18_baca`

File `ev144x_tiaoxiu.md` sudah diubah (bagian "Hari 27" dan Lampiran A, E, F).

---

## 1450 — HARI 18 PAGI: YANG TERSISA HANYA RODA KOPER

| Field | Nilai |
|---|---|
| Trigger | `BLOCK_START` Pagi, `DAY == 18` |
| Prioritas / ulang | 92 / `ONCE` |
| Lokasi | Kamar dan tangga asrama |
| Node | 15750–15779 |
| Catatan | Tidak ada kuliah wajib (`is_workday = 0`). Event ini tidak memakai blok Pagi; pemain memilih aktivitas setelahnya |

### ADEGAN 1 — SUNYI

Aku terbangun karena sunyi. Sudah beberapa minggu aku terbiasa dengan pintu yang dibanting di lantai atas
dan keran yang menyala di ujung koridor sebelum aku sempat membuka mata.

Pagi ini hanya ada suara roda koper. Satu, lalu satu lagi, menggelinding di keramik koridor dan menjauh ke
arah tangga. Lalu tidak ada apa-apa.

Di tangga, bibi penjaga asrama sedang menyapu. Bendera merah kecil sudah dipasang di dekat pintu masuk, dan
spanduk merah di pagar kampus bertuliskan 欢度国庆. *(Huāndù Guóqìng — "Rayakan Hari Nasional dengan
gembira.")*

BIBI ASRAMA: "国庆你不回家吗？" *(Guóqìng nǐ bù huí jiā ma? — "Hari Nasional kamu tidak pulang?")*

**[JIKA LP ≥ @lp_tier1]**
> Aku mengerti semuanya. 国庆, 回家. Pulang.
> AKU: "太远了。" *(Tài yuǎn le. — "Terlalu jauh.")*
> BIBI ASRAMA: "哦，印尼啊，是远。食堂这几天不一定开门，你自己想办法啊。" *(Ó, Yìnní a, shì yuǎn. Shítáng zhè jǐ tiān bù yídìng kāimén, nǐ zìjǐ xiǎng bànfǎ a. — "Oh, Indonesia, memang jauh. Kantin beberapa hari ini belum tentu buka. Cari akal sendiri ya.")*
> `flag: lb18_tahu_kantin`

**[SELAIN ITU]**
> Aku menangkap 国庆 dan 家, tidak lebih. Kujawab dengan satu-satunya yang kuyakini.
> AKU: "Indonesia." *(dengan menunjuk ke arah yang kuduga adalah selatan)*
> Bibi itu mengangguk lama, seperti menghitung sesuatu. Dia mengatakan beberapa kalimat lagi yang tidak
> kutangkap, lalu menepuk bahuku dua kali dan kembali menyapu.

### ADEGAN 2 — PONSEL

Ponselku bergetar di saku.

**[JIKA KNOWN:104 && !FLAG:lb17_edel]**
> EDELWEISS (Tongxin): "Aku nggak pulang, Indo kejauhan. Tapi kantin biasanya tutup pas libur. Kamu stok makanan ya, jangan nunggu laper."
> `flag: lb18_pesan_edel`

**[JIKA KNOWN:104 && FLAG:lb17_edel]**
> *(Edelweiss sudah memberi peringatan kantin di Hari 17 lewat 1463, jadi pesannya tidak diulang.)*
> EDELWEISS (Tongxin): "Aku nggak pulang, Indo kejauhan. Semoga stokmu cukup ya 🥹"
> `flag: lb18_pesan_edel`

**[JIKA KNOWN:103]**
> Di Lingkaran Teman, foto dari Yang Mei: sepiring tumis telur dan tomat di atas meja kayu yang bukan meja asrama.
> Keterangannya cuma dua huruf: 回家了。 *(Huí jiā le. — "Sudah pulang.")*

**[JIKA KNOWN:102]**
> Status Tongxin Haoran berubah: satu emoji pesawat, tanpa kata-kata.

Grup kelas ikut berbunyi. Satu pengumuman panjang dari ketua kelas, dengan tanda 【放假通知】 di depannya.
*(Fàngjià tōngzhī — "Pemberitahuan libur.")*

### CABANG A — [JIKA TAHU_INFO_GRUP]

Aku membacanya sampai habis. 10月1日至10月7日放假，10月8日正常上课。10月10日（周六）上课，按周一课表。
*(10 Oktober sampai 7 Oktober libur; 8 Oktober kuliah seperti biasa; 10 Oktober (Sabtu) kuliah, mengikuti jadwal hari Senin.)*

Tanggal sepuluh, Sabtu. Aku memasukkannya ke catatan sebelum sempat lupa.

`flag: lb18_baca`
*(Event selesai.)*

### CABANG B — [JIKA bukan TAHU_INFO_GRUP]

Tulisannya panjang, rapat, dan semuanya hanzi. Yang kukenali hanya 放假 di baris pertama.

### ▸ PILIHAN 1 — Pengumuman

**A. [Terjemahkan seluruhnya dengan fitur terjemahan Tongxin]**
> Aku menahan jari di pesan itu sampai menu muncul, lalu memilih terjemahkan. Hasilnya canggung tapi
> jelas: *1–7 Oktober libur. 8 Oktober kuliah seperti biasa. 10 Oktober (Sabtu) kuliah mengikuti jadwal hari
> Senin.*
> Sabtu, tanggal sepuluh. Aku mengetiknya di catatan.
> `flag: lb18_baca`

**B. [Cukup tahu bahwa libur]**
> 放假. Libur. Itu yang kutangkap. Tujuh hari tanpa alarm. Aku menaruh ponsel dan tidak membuka grup itu lagi.
> `flag: lb18_lewati`

### ⤷ GABUNG

Tujuh hari. Gedung kuliah di seberang jalan sudah gelap dari luar.

*(Event selesai. Pemain memilih aktivitas Pagi seperti biasa.)*

---

## 1451 — HARI 18 SIANG: KANTIN TUTUP

| Field | Nilai |
|---|---|
| Trigger | `BLOCK_START` Siang, `DAY == 18` |
| Prioritas / ulang | 80 / `ONCE` |
| Lokasi | Kantin kampus |
| Node | 15780–15799 |
| Catatan | Pilihan A dan C memakai blok Siang. Pilihan B dan D tidak; pemain tetap memilih aktivitas setelahnya |

### ADEGAN 1 — GULUNGAN BESI

Gulungan besi kantin di lantai bawah gedung asrama sudah turun sampai hampir menyentuh lantai. Selembar kertas merah
ditempel dengan selotip di tengahnya.

*国庆期间食堂营业时间调整，详见通知。* *(Guóqìng qījiān shítáng yíngyè shíjiān tiáozhěng, xiángjiàn
tōngzhī. — "Selama Hari Nasional jam buka kantin disesuaikan; lihat pengumuman.")*

**[JIKA LP ≥ @lp_tier1]**
> 调整. Disesuaikan. Cara sopan untuk mengatakan "hari ini tutup".

**[SELAIN ITU]**
> Aku hanya mengerti 食堂, kantin. Gulungannya hampir menyentuh lantai, dan dari celahnya tidak ada bau
> masakan sama sekali.

Perutku sudah menunggu sejak tadi.

### ▸ PILIHAN 1 — Makan Siang

**A. [Pesan lewat aplikasi]**
> Aku membuka aplikasi pesan antar. Hampir setiap restoran memasang label 休息中. *(Xiūxi zhōng —
> "Sedang tutup/istirahat.")* Aku menggulir sampai menemukan satu yang masih buka.
> `efek: APPLY_ACTIVITY UR-02 (gerbang LP ≥ 20; bila gagal, berlaku nilai gagal UR-02 yang sudah ada)`

**B. [HANYA JIKA snack_stock ≥ 1 || FLAG:lb17_bekal] [Makan camilan atau bekal]**
> **[JIKA FLAG:lb17_bekal]**
> > Aku membuka kantong dari minimarket kemarin: roti, susu, dan sebungkus kacang. Aku memilih kacang lebih
> > dulu. Tidak mengenyangkan, tapi cukup.
> **[SELAIN ITU]**
> > Aku membuka kaleng camilan dari koper. Makan siangku: biskuit, teh hangat dari termos, dan satu bungkus
> > kacang. Tidak mengenyangkan, tapi cukup.
>
> `flag: lb18_camilan`
> `efek: bila FLAG:lb17_bekal, tidak ada pengurangan stok (bekal dari 1463 sudah dibeli di luar `snack_stock`); selain itu snack_stock −1. Tidak memakai blok`

**C. [HANYA JIKA GX:104 ≥ @companion_min_guanxi] [Terima ajakan Edelweiss]**
> Ponselku bergetar sebelum aku sempat memutuskan.
> EDELWEISS (Tongxin): "Kantinnya tutup kan?? Aku di gerbang belakang. Ada warung yang buka. Ayo, aku traktir permen penutup."
> Gerbang belakang, lima menit jalan kaki. Di luar, jalanan Canghai penuh orang yang tidak tinggal di sini:
> koper, topi wisata, bendera kecil.
> EDELWEISS: "Libur Hari Nasional, kota ini isinya turis. Kampus kosong, kota penuh. Aneh, kan?"
> `flag: lb18_edel_makan`
> `efek: APPLY_ACTIVITY SO-01 dengan NPC 104 (Siang)`

**D. [Lewati makan siang]**
> Aku kembali ke kamar dan berbaring. Itu bukan keputusan; itu hanya yang tersisa.
> `flag: lb18_lapar`
> `efek: MH −5 (nilai gagal UR-02: kunci `fail_delta_mh`), tidak memakai blok`

### ⤷ GABUNG

*(Event selesai.)*

---

## 1452 — HARI 19 MALAM: PETIR DI ASRAMA KOSONG

| Field | Nilai |
|---|---|
| Trigger | `BLOCK_START` Malam, `DAY == 19` |
| Prioritas / ulang | 80 / `ONCE` |
| Lokasi | Kamar asrama |
| Node | 15800–15829 |
| Catatan | **Bergantung cuaca**: Hari 19 harus `HujanBadai` (bagian 0.3, tes T7) |

### ADEGAN 1 — KORIDOR

Hujan sudah turun sejak sore, dan malam ini hujannya bukan hujan biasa. Kaca jendela bergetar setiap
kali langit berderak.

Aku membuka pintu kamar sedikit untuk melihat koridor. Dari bawah pintu-pintu lain tidak ada garis cahaya.
Hanya lampu kamarku, dan satu di ujung koridor yang entah milik siapa.

**[JIKA STATUS:Homesick || MH < @homesick_mh_below]**
> Petir kedua datang lebih dekat dari yang pertama. Aku tidak tahu kenapa, tapi yang kupikirkan adalah
> rumah. Di sana sekarang satu jam lebih awal. Mungkin ruang tengah masih menyala, mungkin ada yang sedang
> menonton sesuatu dengan suara terlalu keras.
> Kamar ini tiba-tiba terlalu besar untuk satu orang.

**[SELAIN ITU]**
> Petirnya tidak menakutiku. Yang mengusikku adalah gemanya di koridor: suaranya terdengar sendirian.

**[JIKA KNOWN:104 && GX:104 ≥ @companion_min_guanxi]**
> Ponselku bergetar.
> EDELWEISS (Tongxin): "KAMU DENGER ITU??😭 aku loncat dari kursi. jangan bilang siapa2, aku kan senior."
> `flag: lb19_pesan_edel`

### ▸ PILIHAN 1 — Malam Petir

**A. [HANYA JIKA GX:104 ≥ @companion_min_guanxi] [Balas Edelweiss]**
> *(→ Penyusun pesan Tongxin, sama dengan SO-02. Versi teman: hanya pembuka dan format, tanpa penalti GX, lihat `03` D.)*
>
> **[JIKA pesan lolos semua cek etika]**
> > EDELWEISS (Tongxin): "Besok ke perpus bareng, ya? Aku takut lewat lorong sendirian kalau gelap. 🥺"
> > Aku membacanya dua kali. Entah kenapa itu yang paling menenangkan dari semuanya.
> > `flag: lb19_edel_ajak`
>
> **[JIKA ada pelanggaran etika]**
> > EDELWEISS (Tongxin): "Hehe iya 😭" *(dan hanya itu)*
>
> `efek: APPLY_ACTIVITY SO-02 dengan NPC 104 (aksi cepat, tidak memakai blok)`

**B. [Video call keluarga]**
> Sinyal wifi asrama putus-putus karena badai, tapi cukup untuk melihat wajah-wajah di sofa rumah. Mereka
> bertanya apakah aku sudah makan. Aku bilang sudah, bahkan sebelum mereka selesai bertanya.
> `flag: lb19_videocall`
> `efek: APPLY_ACTIVITY PU-04 (Malam; saat Homesick MH +20 dan status Homesick hilang)`

**C. [Tahan sendiri]**
> Aku menarik selimut sampai ke dagu dan menghitung jeda antara kilat dan gemuruh, seperti yang diajarkan
> orang waktu aku kecil. Satu, dua, tiga. Jaraknya makin jauh.
> `flag: lb19_sendiri`
> `efek: — (status Homesick bila ada tidak berubah)`

### ⤷ GABUNG

*(Event selesai. Hari berlanjut sesuai pilihan; B memakai blok Malam.)*

---

## 1453 — HARI 20 SIANG: PERPUSTAKAAN SETENGAH TERANG

| Field | Nilai |
|---|---|
| Trigger | `BLOCK_START` Siang, `DAY == 20` |
| Syarat | `KNOWN:104` |
| Prioritas / ulang | 70 / `ONCE` |
| Lokasi | Perpustakaan |
| Node | 15830–15859 |
| Catatan | Hari Sabtu libur. Edelweiss "tidak pernah bolos" (lembar karakter) dan UTS tinggal 10 hari |

### ADEGAN 1 — DI MANA ORANG-ORANG

Siang di hari Sabtu yang seharusnya sudah biasa. Hanya saja sekarang tidak ada suara di kamar sebelah, tidak
ada tawa di tangga, dan jam dindingku terdengar terlalu jelas.

### ▸ PILIHAN 1 — Siang Sabtu

**A. [Ke perpustakaan]**
> Perpustakaan buka, tapi hanya separuh lampunya yang menyala. Lantai dua kosong. Di dekat jendela, satu
> meja penuh stabilo warna-warni.
>
> *(→ Adegan 2)*

**B. [Tetap di kamar]**
> Aku memutuskan satu hari saja tidak keluar. Sore datang lebih lambat dari biasanya.
> `flag: lb20_kamar`
> *(Event selesai.)*

### ADEGAN 2 — MEJA DEKAT JENDELA

**[JIKA GX:104 ≥ @companion_min_guanxi]**
> Edelweiss mengangkat kepala dan wajahnya langsung cerah, seperti seseorang yang baru dijemput.
> EDELWEISS: "Kamu datang! Duduk sini. Aku lagi bikin ringkasan Bab 3. UTS tinggal sepuluh hari dan aku mulai panik."
>
> **[JIKA FLAG:lb19_edel_ajak]**
> > EDELWEISS: "Makasih ya semalam. Lorongnya masih serem sih, tapi siang gini lebih berani."
>
> ### ▸ PILIHAN 2 — Meja Dekat Jendela
>
> **A. [Belajar bersama]**
> > Dia menggeser setengah tumpukan catatannya ke arahku tanpa ditanya. Kami bekerja sampai cahaya di
> > jendela berubah warna.
> > `flag: lb20_belajar`
> > `efek: APPLY_ACTIVITY SO-04 dengan NPC 104 (Siang; pilih AT atau AP; bila CE ≥ 40 maka LN↓ 50)`
>
> **B. [Mampir sebentar saja]**
> > Aku duduk lima belas menit, mengambil satu permen karamel, dan pamit sebelum dia sempat menambah
> > tumpukan lagi.
> > `flag: lb20_mampir`

**[SELAIN ITU]**
> Gadis berkuncir dua itu mengangkat kepala, melihatku, dan tersenyum canggung. Kami baru bertukar beberapa
> kalimat sejak minggu pertama, dan belum pernah benar-benar mengobrol.
> EDELWEISS: "Eh. Kamu juga nggak pulang?"
> Dia mendorong sebungkus kecil permen karamel susu ke tepi mejanya, ragu-ragu, seperti ini kebiasaan lama
> yang masih dia coba.
> EDELWEISS: "Libur gini semuanya pulang, ya. Perpustakaan sepi banget."
> Aku mengambil satu. Rasanya terlalu manis dan entah kenapa pas sekali.
> `flag: lb20_permen`
> `efek: Guanxi NPC 104 +@lib_candy_gx`

### ⤷ GABUNG

*(Event selesai.)*

---

## 1454 — HARI 22 SIANG: HAORAN LUPA KARTU

| Field | Nilai |
|---|---|
| Trigger | `BLOCK_START` Siang, `DAY == 22` |
| Syarat | `DONE:1130` |
| Prioritas / ulang | 60 / `ONCE` |
| Lokasi | Gedung lab IT |
| Node | 15860–15879 |
| Catatan | Haoran kembali hadir Hari 22 (tabel 0.1). Dia berbahasa Inggris dengan Devano (keputusan di `ev1130`). Penjaga hanya mengizinkan masuk bila satu mahasiswa yang membawa kartu menandatangani untuk keduanya (Lampiran D) |

### ADEGAN 1 — PESAN

Ponselku bergetar saat aku sedang menatap langit-langit.

HAORAN (Tongxin): "Hey Devano. Are you on campus? Please say yes. I'm locked out of my own lab."

### ▸ PILIHAN 1 — Pesan Haoran

**A. [Datang]**
> Di depan pintu gedung lab, Li Haoran berdiri dengan gelas kopi kaleng di satu tangan dan ransel laptop di
> bahu. Kancing bajunya meleset satu lubang. Penjaga gedung menunggu dengan buku catatan.
> HAORAN: "My card's in my other jacket. At home. Probably."
> Aku menulis namaku di buku tamu, dan penjaga itu mengetuk garis kosong di sebelahnya sampai aku
> menambahkan nomor kartu mahasiswaku.
> HAORAN: "Server's down for maintenance. Three days. I only need to restart one script." *(tersenyum
> minta maaf)* "Okay, maybe two scripts."
>
> ### ▸ PILIHAN 2 — Dua Skrip
>
> **A1. [Bantu dia]**
> > Kami berdua duduk di depan satu layar. Dia mengetik cepat dan menjelaskan lebih cepat lagi. Dua jam
> > kemudian, skripnya berjalan, dan dia hampir lupa kopinya.
> > `flag: lb22_bantu_haoran`
> > `efek: APPLY_ACTIVITY SO-04 dengan NPC 102 (Siang; pilih AT atau AP; bila CE ≥ 40 maka LN↓ 50)`
>
> **A2. [Antar dia masuk, lalu pergi]**
> > Aku menunggu sampai pintu lab terbuka dan dia melambai dari dalam. Di lorong tidak ada siapa-siapa selain
> > aku dan suara lampu neon.
> > `flag: lb22_antar_haoran`

**B. [Abaikan pesannya]**
> Aku menaruh ponsel. Notifikasi baru masuk beberapa menit kemudian dengan emoji kucing, tanpa teks. Aku
> tidak tahu apakah itu berarti dia sudah menemukan jalan masuk.
> `flag: lb22_abaikan_haoran`

### ⤷ GABUNG

*(Event selesai.)*

---

## 1455 — HARI 24 MALAM: SEMUA PULANG

| Field | Nilai |
|---|---|
| Trigger | `BLOCK_START` Malam, `DAY == 24` |
| Prioritas / ulang | 85 / `ONCE` |
| Lokasi | Koridor asrama |
| Node | 15880–15899 |
| Catatan | Penutup minggu libur. UTS dimulai besok (`cal_uts_start = 25`) |

### ADEGAN 1 — RODA KOPER

Suara roda koper lagi. Kali ini ke arah sebaliknya: masuk, bukan keluar. Lampu di ujung koridor menyala satu
per satu. Pintu dibanting di lantai atas. Seseorang tertawa terlalu keras di tangga.

Aku tidak sadar aku tersenyum sampai aku menyentuh wajahku.

**[JIKA KNOWN:103]**
> Ketukan di pintu. Yang Mei berdiri di luar dengan ransel di punggung dan sebuah kotak di tangan,
> seperti seseorang yang masih belum yakin ini tindakan yang pantas.
> YANG MEI: "Aku baru sampai. Ini buatan ibuku. Kue kering. Jangan bilang yang lain, nanti mereka minta semua."
>
> **[JIKA FLAG:zq_tahu_minyak]**
> > YANG MEI: "这次我问过了，没有猪油。" *(Zhè cì wǒ wèn guo le, méiyǒu zhūyóu. — "Kali ini aku sudah tanya, tidak pakai minyak babi.")*
> > Dia berusaha tampak biasa saja. Telinganya merah.
>
> **[SELAIN ITU]**
> > YANG MEI: "Tidak ada daging di dalamnya. Aku sudah cek ke ibuku."
>
> Dia pergi sebelum aku sempat berterima kasih dengan benar.
> `flag: lb24_oleh_yangmei`

**[JIKA KNOWN:104]**
> EDELWEISS (Tongxin): "Libur selesai! UTS mulai besok, aku udah siap mental. (bohong)"
>
> **[JIKA FLAG:lb18_baca]**
> > EDELWEISS: "Oh iya, Sabtu tanggal 10 masuk lagi ya. Jadwal Senin. Jangan lupa."
> > `flag: lb24_ingatkan_sabtu`

**[JIKA DONE:1130 && FLAG:lb22_bantu_haoran]**
> HAORAN (Tongxin): "Thanks again for the lab thing. Server's back. I owe you coffee. Real coffee, not canned."

### PENUTUP

Tujuh hari. Aku menghitungnya dari jendela: bendera merah kecil di pintu masuk, spanduk yang sudah mulai
pudar, dan bangunan kuliah yang malam ini dinyalakan lagi lampunya satu per satu.

**[JIKA FLAG:lb19_sendiri && FLAG:lb20_kamar]**
> Dalam tujuh hari, yang paling banyak kuajak bicara adalah bibi penjaga asrama. Aku tidak tahu apakah itu
> lucu atau tidak.

**[SELAIN ITU]**
> Besok pagi alarm berbunyi lagi. Anehnya aku tidak keberatan.

`flag: lb_libur_selesai`
*(Event selesai.)*

---

## LAMPIRAN A — DAFTAR FLAG

| Event | Flag |
|---|---|
| 1463 (di `ev146x_minor_hari01_30.md`) | `lb17_edel` · `lb17_bekal` · `lb17_abaikan` (dibaca oleh 1450 dan 1451) |
| 1450 | `lb18_tahu_kantin` · `lb18_pesan_edel` · `lb18_baca` · `lb18_lewati` |
| 1451 | `lb18_camilan` · `lb18_edel_makan` · `lb18_lapar` |
| 1452 | `lb19_pesan_edel` · `lb19_edel_ajak` · `lb19_videocall` · `lb19_sendiri` |
| 1453 | `lb20_kamar` · `lb20_belajar` · `lb20_mampir` · `lb20_permen` |
| 1454 | `lb22_bantu_haoran` · `lb22_antar_haoran` · `lb22_abaikan_haoran` |
| 1455 | `lb24_oleh_yangmei` · `lb24_ingatkan_sabtu` · `lb_libur_selesai` |

`lb18_baca` dibaca oleh `1441` lewat `TAHU_HARI_27`. `lb17_edel` dan `lb17_bekal` ditulis oleh event 1463 dan dibaca di sini. Flag lain hanya dipakai di dalam file ini.

## LAMPIRAN B — EFEK

| Event | Opsi | Efek |
|---|---|---|
| 1450 | Cabang A / P1-A | Flag `lb18_baca` (tidak ada angka) |
| 1450 | P1-B | Flag `lb18_lewati` (konsekuensinya di Hari 27) |
| 1451 | A | `UR-02` (gerbang LP ≥ 20; bila gagal, berlaku nilai gagal UR-02 yang sudah ada) |
| 1451 | B | `snack_stock −1`, kecuali bila `FLAG:lb17_bekal` (tanpa pengurangan) |
| 1451 | C | `SO-01` dengan 104 |
| 1451 | D | MH −5 (nilai gagal `UR-02`) |
| 1452 | A | `SO-02` dengan 104 |
| 1452 | B | `PU-04` |
| 1452 | C | — |
| 1453 | P2-A (akrab) | `SO-04` dengan 104 |
| 1453 | belum akrab | GX 104 +`lib_candy_gx` |
| 1454 | A1 | `SO-04` dengan 102 |
| 1455 | — | Tidak ada angka; hanya flag dan teks |

## LAMPIRAN C — DAMPAK KE BALANCING

Yang sudah dibayar: 6 hari kerja libur dan 2 hari masuk pengganti sudah dimasukkan ke simulasi (40 hari kerja).

Yang baru dari file ini, dan wajib diuji ulang:
1. **NPC AWAY** (`tbl_npc_presence`): Yang Mei Hari 18–24, Haoran Hari 18–21. Aktivitas tatap muka ke mereka
   ditolak; kebijakan arketipe di `HeadlessSimulationRunner` / `SimEventRunner` harus memilih target hadir
   (Edelweiss) atau `SO-02`. Perkiraan, belum dijalankan: `PureSocial` kehilangan sebagian `SO-01` di minggu itu,
   jadi `AvgGX` bisa turun beberapa poin dari 97,5 tapi target (≥ 70) seharusnya aman. `Penyendiri` tidak
   berubah banyak.
2. **Pembekuan loneliness AWAY**: tanpa ini, `Penyendiri` dan `PureAcademic` akan menembus ambang Q13 karena
   NPC-nya sendiri sedang pulang. Dengan pembekuan, hitungan `LN≥75` bisa turun (target `Penyendiri` ≥ 2,
   `PureAcademic` ≥ 1). Periksa, jangan asumsikan.
3. **`cal_uts_start = 25`**: pengali UTS kehilangan satu hari (Hari 24, hari libur). Pengaruhnya kecil,
   tapi tes `CalendarModifiers` yang menyebut Hari 24 harus diganti (`05`).
4. **Badai Hari 12 → 11**: tidak mengubah angka stat, tapi 1003 bergeser dari Hari 12 ke Hari 11; periksa
   bahwa simulasi masih memicunya sekali.

Invarian 1–7 di `05` tidak disentuh. Bila target arketipe tidak bisa dicapai, **berhenti**, laporkan konflik
dengan angka, dan tawarkan dua opsi (aturan `05`).

## LAMPIRAN D — ASUMSI DUNIA YANG DITETAPKAN

Dio memutuskan (1 Des 2026) bahwa hal-hal di bawah ini disusun mengikuti kebiasaan umum universitas di
Tiongkok, **bukan** kebijakan kampus nyata mana pun yang diverifikasi. Naskah dan seed memakai ketetapan ini; agent tidak
perlu mencari data lain. Kalau penguji bertanya, jawabannya: "disusun mengikuti kebiasaan umum kampus
Tiongkok untuk keperluan cerita; bukan klaim dari data survei".

| Elemen | Ketetapan di gim | Dipakai di |
|---|---|---|
| Tanggal libur | 1–7 Oktober 2026, kuliah normal 8 Oktober, hari masuk pengganti Sabtu 10 Oktober (pengumuman Dewan Negara, bukan asumsi) | semua |
| Dekorasi | Spanduk merah 欢度国庆 di pagar kampus, bendera kecil di pintu asrama | 1450 |
| Bibi penjaga asrama (宿管阿姨) | Tetap bertugas selama libur dan menyapa penghuni yang tinggal | 1450 |
| Kantin utama (lantai bawah asrama) | **Tutup penuh Hari 18–19.** Buka terbatas mulai Hari 20 sampai Hari 24: satu jendela makan siang (11.00–13.00) dan satu makan malam (17.00–19.00), menu terbatas. Normal lagi Hari 25. Selalu ada pengumuman kertas merah di gulungan besi: 国庆期间食堂营业时间调整 | 1451 |
| Warung dan restoran di luar kampus | Sebagian tutup, sebagian buka dengan jam pendek; aplikasi pesan antar menampilkan 休息中 pada yang tutup | 1451 |
| Kota di luar kampus | Penuh wisatawan (Canghai tujuan wisata). Kampus kosong, kota penuh | 1451 |
| Perpustakaan | Buka **09.00–16.30** Hari 18–24, tanpa jam malam. Hanya lantai 2 dan 3 yang dibuka. Lampu dinyalakan sebagian untuk menghemat listrik. Normal lagi Hari 25 | 1453 |
| Gedung lab IT | Pintu dikunci dengan akses kartu mahasiswa. Penjaga di meja depan mencatat tamu di buku tamu (nama, nomor kartu mahasiswa, jam masuk). **Mahasiswa yang lupa kartu hanya boleh masuk bila ada satu mahasiswa lain yang membawa kartu dan menandatangani untuk keduanya** (alasan Haoran butuh Devano) | 1454 |
| Bentuk pengumuman libur | Diteruskan ketua kelas (班长) dari pembimbing akademik (辅导员) ke grup kelas, berjudul 【放假通知】. Isinya berurutan: tanggal libur, tanggal masuk, hari masuk pengganti dan jadwal yang dipakai ("按周一课表"), lalu satu baris imbauan keselamatan. Hanya baris tanggal dan jadwal yang dipakai naskah | 1450 |
| Edelweiss tidak pulang | **Dikonfirmasi Dio.** Dia perantau dari Indonesia ke Tiongkok, sama seperti Devano; Indonesia terlalu jauh untuk libur tujuh hari | 1450–1453, 1455 |
| Kampung halaman Yang Mei dan Haoran | **Sengaja tidak disebut** (keputusan Dio) | 1450, 1455 |

Catatan agar tidak ada yang menambahkan sendiri: naskah tidak menyebut nama kota asal, jam kereta, atau
kampus tertentu. Bila agent ingin menambah detail, jangan; biarkan tidak disebut.

## LAMPIRAN E — KASUS UJI (BVA)

| No | Input | Hasil yang diharapkan |
|---|---|---|
| T1 | `IsWorkday(17)`, `IsWorkday(25)` | true |
| T2 | `IsWorkday(18)`, `IsWorkday(24)` | false |
| T3 | `AWAY:103` di Hari 17, 18, 24, 25 | false, true, true, false |
| T4 | `AWAY:102` di Hari 21, 22 | true, false |
| T5 | SO-01 ke 103 di Hari 19 | Ditolak ("sedang pulang kampung") |
| T6 | SO-02 ke 103 di Hari 19 | Boleh |
| T7 | Seed cuaca: Hari 11, 12, 19 | `HujanBadai`, `Cerah`, `HujanBadai` |
| T8 | Loneliness 103 di Hari 18–24 | Tidak naik; normal lagi mulai Hari 25 |
| T9 | 1411 di Hari 18–24, `GX:103 ≥ 30` | Tidak terpicu; terpicu normal di Hari 25 |
| T10 | 1412 di Hari 21 vs Hari 22, `GX:102 ≥ 30` | Tidak terpicu vs terpicu |
| T11 | 1003 di Hari 11 | Terpicu sekali; tidak terpicu lagi di Hari 19 dan 23 |
| T12 | 1450, `TAHU_INFO_GRUP` true | Cabang A, `lb18_baca` tanpa pilihan |
| T13 | 1450, `TAHU_INFO_GRUP` false, P1-A | `lb18_baca` |
| T14 | 1450, `TAHU_INFO_GRUP` false, P1-B | `lb18_lewati` |
| T15 | Hari 27, LP rendah, `lb18_baca` ada, `tx7_izin` tidak | 1441 cabang A |
| T16 | Hari 27, LP rendah, `lb18_lewati`, `tx7_izin` tidak | 1441 cabang B |
| T17 | 1451, `snack_stock = 0` | Opsi B tidak muncul |
| T18 | 1451, `GX:104 = @companion_min_guanxi − 1` | Opsi C tidak muncul |
| T19 | 1452, `STATUS:Homesick` vs `MH ≥ 25` tanpa Homesick | Paragraf rumah vs paragraf gema |
| T20 | 1452, `GX:104 = @companion_min_guanxi − 1` | Opsi A dan pesan Edelweiss tidak muncul |
| T21 | 1453 tanpa `KNOWN:104` | Tidak terpicu |
| T22 | 1453, `GX:104 = @companion_min_guanxi` vs `−1` | Cabang akrab vs cabang permen |
| T23 | 1454 tanpa `DONE:1130` | Tidak terpicu |
| T24 | 1455, `FLAG:zq_tahu_minyak` vs tidak | Baris 猪油 vs baris "tidak ada daging" |
| T25 | `cal_uts_start = 25` | 1420 terpicu di Hari 25, bukan Hari 24; pengali UTS Hari 24 = 1,0 |
| T27 | 1451, `snack_stock = 0` dan `FLAG:lb17_bekal` ada | Opsi B muncul, stok tetap 0 |
| T28 | 1451, `snack_stock = 2` dan `FLAG:lb17_bekal` ada | Opsi B memakai bekal; stok tetap 2 |
| T29 | 1450, `KNOWN:104` dengan dan tanpa `lb17_edel` | Dua versi pesan Edelweiss; `lb18_pesan_edel` set di keduanya |
| T26 | Simulasi 60 hari, empat arketipe | Hari kerja = 40, Softlock 0, target `05` dilaporkan ulang |

## LAMPIRAN F — KEPUTUSAN DIO

| # | Hal | Default |
|---|---|---|
| L1 | UTS mulai Hari 24 (hari libur) | Geser ke 25 |
| L2 | Badai Hari 12 | Pindah ke Hari 11 |
| L3 | Siapa yang pergi dan berapa lama | Yang Mei 18–24, Haoran 18–21, Edelweiss tidak pergi. **Dikonfirmasi Dio** |
| L4 | Penalti "sunyi" harian di hari libur (mis. MH −5 tanpa interaksi) | **Tidak ada.** Cerita dan NPC yang pergi sudah cukup; penalti akan memaksa `Penyendiri` ke Burnout dan melanggar target `05` |
| L5 | `TAHU_HARI_27` ikut membaca `lb18_baca` | Ya. **Dikonfirmasi Dio** |
| L6 | Kampung halaman Yang Mei dan Haoran | Tidak disebut, sengaja. **Dikonfirmasi Dio** |
| L7 | Detail kantin, perpustakaan, akses lab, dan bentuk pengumuman | Ditetapkan di Lampiran D sesuai kebiasaan umum. **Diserahkan ke penyusun oleh Dio** |
