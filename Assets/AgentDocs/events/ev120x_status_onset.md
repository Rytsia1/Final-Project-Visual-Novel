# EVENT 1201–1203 — STATUS ONSET (Sakit, Homesick, Menarik Diri)

**Konvensi naskah** sama dengan `day4_dua_wajah_v2.md`. Gerbang dan angka memakai nama kunci config.

Ketiga event ini memakai `repeat_mode = FIRST_FULL_THEN_TOAST` (07 bagian 4): kemunculan pertama status
memutar adegan penuh, kemunculan berikutnya hanya menampilkan teks `toast_text`. Efek mekanik status
(pengali, kunci aktivitas, prompt izin) **sudah** dijalankan oleh `StatusEffects` / `ActivityRules`. Event
ini hanya membuat status itu terlihat dan terasa. Karena itu adegan tidak menambah efek stat sendiri,
kecuali opsi yang memang menjalankan aktivitas katalog.

Dasar data: Q7 (dampak begadang tanpa istirahat): sulit fokus 78%, cemas/stres/homesick 59%, jatuh sakit
41%, mengisolasi diri 38%. Q8 (prosedur izin sakit).

Node: 15100–15199 (1203: 15100–15119, 1201: 15120–15139, 1202: 15140–15159).

---

## 1203 — SAKIT

| Field | Nilai |
|---|---|
| Trigger | `STATUS_ONSET Sick` (PH < `@sick_ph_below`) |
| Prioritas / ulang | 75 / `FIRST_FULL_THEN_TOAST` |
| Lokasi | Tangga asrama, lalu kamar |
| `toast_text` | `Badanmu drop lagi (Sakit). Besok pagi pilih cara izin kuliah, atau berobat ke klinik.` |

Status bisa muncul di blok mana pun (setelah aktivitas yang menurunkan PH). Baris pembuka punya varian blok.

**[JIKA blok = Pagi atau Siang]**
> Di tangga lantai tiga asrama, kakiku berhenti sendiri. Satu lantai lagi. Aku berdiri berpegangan pada pagar besi yang dingin dan menunggu tanganku berhenti gemetar.

**[JIKA blok = Malam]**
> Aku baru sadar sedang menggigil waktu sendok di tanganku berdenting ke pinggir mangkuk. Mi di depanku sudah dingin. Aku belum memakannya separuh.

Tenggorokanku seperti diampelas. Kepala berat di bagian belakang, berat yang tidak hilang kalau aku menunduk atau mendongak.

Di kamar, aku membuka koper. Di kantong samping ada plastik kecil berisi obat-obatan yang dimasukkan Ibu tanpa bertanya. Ada tulisan tangannya di selotip: *kalau meriang*.

### ▸ PILIHAN — Sebelum Tidur

**A. [Minum obat dari rumah, langsung tidur]**
> Rasanya pahit dan jahe. Rasanya rumah.
> Aku menarik selimut sampai ke dagu dan tidak sempat berpikir apa-apa lagi.
> `flag: s1203_obat_rumah`

**B. [Cari tahu cara izin kuliah besok]**
> Aku membuka grup kelas dan menggulir ke atas, mencari pesan apa pun tentang izin. Ada satu dari minggu lalu, panjang, penuh hanzi, dengan satu kata yang kukenali: 请假.
> Aku menyalinnya ke aplikasi terjemahan. *Mengajukan izin.*
> Di bawahnya ada tiga cara. Aku membacanya dua kali, lalu tertidur dengan ponsel di dada.
> `flag: s1203_cari_izin`

**[JIKA GX:104 ≥ @companion_min_guanxi]**
**C. [Kabari Edelweiss]**
> Aku mengetik *aku kayaknya sakit*, menghapusnya, lalu mengetiknya lagi dan menekan kirim sebelum sempat berubah pikiran.
> Balasannya datang dalam waktu kurang dari semenit.
> EDELWEISS (Tongxin): "Demam? Minum air anget. Kalau besok masih, ke klinik kampus. Aku temenin."
> EDELWEISS (Tongxin): "Jangan cuma dibaca. Bales 'oke'."
> Aku membalas *oke*.
> `flag: s1203_kabari_edelweiss`

### ⤷ GABUNG

*(Pagi berikutnya, `ShowSickIzinPrompt` muncul seperti biasa. Jika `s1203_cari_izin`, prompt menampilkan
ketiga pilihan dengan label lengkap. Jika tidak, label tetap muncul, tetapi Devano tidak berkomentar apa-apa.
Jika `s1203_kabari_edelweiss`, Edelweiss dianggap sebagai pendamping yang tersedia untuk UR-04 hari itu
selama syarat Guanxi terpenuhi; ini aturan yang sudah ada, flag hanya untuk baris tambahan di event 1303.)*

`efek: tidak ada efek stat dari event. Opsi C dihitung sebagai interaksi dengan Edelweiss (DS direset), tanpa Guanxi.`

---

## 1201 — HOMESICK

| Field | Nilai |
|---|---|
| Trigger | `STATUS_ONSET Homesick` (MH < `@homesick_mh_below`), dicek di blok Malam |
| Syarat tambahan | `DAY != 5` (Hari 5 malam ditangani EV-02f, yang sudah punya opsi video call) |
| Prioritas / ulang | 74 / `FIRST_FULL_THEN_TOAST` |
| Lokasi | Kamar asrama |
| `toast_text` | `Rindu rumah (Homesick). Video Call Keluarga bisa memulihkan Mental malam ini.` |

Ponselku bergetar sekali. Grup keluarga. Bukan foto kali ini. Pesan suara dari Ibu, 0:47.

Aku menekannya.

IBU (pesan suara): "Dek. Udah makan belum? Di sana udah dingin belum? Ibu tadi masak sayur asem, Bapak nanya terus, 'Devano di sana makan apa.' Ibu bilang ya makan, masa nggak makan."
IBU (pesan suara): (jeda, suara panci di belakang) "Udah, gitu aja. Telepon kalau sempat. Nggak usah lama-lama."

Aku memutarnya sekali lagi. Bagian "masa nggak makan" kudengar tiga kali.

### ▸ PILIHAN — Pesan Suara Ibu

**A. [Video call sekarang]**
> Ibu mengangkat di dering kedua. Layarnya penuh dagu dan langit-langit dapur sebelum dia menemukan cara memegang ponsel yang benar.
> IBU: "Lho, kok pucat?"
> DEVANO: "Lampunya, Bu."
> Dia tidak percaya, dan aku tahu dia tidak percaya, dan kami berdua membiarkannya. Bapak muncul di belakang bahunya dan bertanya soal cuaca. Aku menjawab soal cuaca selama dua puluh menit.
> `flag: s1201_videocall`
> `efek: APPLY_ACTIVITY PU-04 (memakai slot Malam; dengan status Homesick, MH +@pu04_homesick_mh dan status Homesick hilang)`

**B. [Balas teks]**
> Aku mengetik *Udah, Bu. Di sini belum dingin. Salam buat Bapak.*
> Dua kalimat pertama tidak sepenuhnya benar. Aku tetap mengirimnya.
> Centang dua. Lalu: *Ibu sedang mengetik…* Lalu berhenti. Lalu tidak ada apa-apa.
> `flag: s1201_teks`

**C. [Taruh ponsel]**
> Aku meletakkan ponsel menghadap ke bawah di samping bantal. Bunyi panci di pesan suara tadi masih terdengar di kepalaku, lebih jelas daripada suara Ibu sendiri.
> `flag: s1201_diam`

### ⤷ GABUNG

`efek: hanya opsi A yang mengubah stat, lewat aktivitas PU-04 dari katalog.`

---

## 1202 — MENARIK DIRI

| Field | Nilai |
|---|---|
| Trigger | `STATUS_ONSET Withdrawn` (MH < `@withdrawn_mh_below`) |
| Prioritas / ulang | 73 / `FIRST_FULL_THEN_TOAST` |
| Lokasi | Kamar asrama |
| `toast_text` | `Kamu menarik diri. Aktivitas sosial terkunci kecuali Sapa Duluan via Tongxin.` |

Ponselku menyala di meja. Aku melihat cahayanya dari tempat tidur dan tidak bergerak.

Menyala lagi.

Waktu akhirnya kuambil, ada angka merah di ikon Tongxin. Grup kelas: 99+. Di bawahnya, pesan pribadi yang belum kubuka. Aku membaca pratinjaunya tanpa membukanya, supaya tanda "dibaca" tidak muncul di layar mereka.

Pratinjau yang tampil: satu baris dari setiap NPC yang **sudah dikenal** (`affection_state ≥ 0`), kecuali Xiang Bai, diurutkan dari Guanxi tertinggi. Paling banyak tiga baris.

| NPC | Baris pratinjau |
|---|---|
| Edelweiss (104) | `Devanoooo kamu masih hidup?? 🍬` |
| Yang Mei (103) | `Hello, Devano. Edelweiss says you have been quiet. Are you well?` |
| Li Haoran (102) | `yo u alive? lab's open till 10 if u need anything` |

**[JIKA hanya Edelweiss yang dikenal]**
> Satu nama. Pesannya dikirim empat jam lalu. Ada pesan lain di bawahnya, dikirim satu jam lalu, isinya hanya stiker kucing yang mengintip dari balik tembok.

### ▸ PILIHAN — Pesan yang Belum Dibuka

**A. [Balas satu pesan]**
> Aku membuka pesan teratas. Mengetik, menghapus, mengetik lagi. Yang akhirnya terkirim pendek sekali.
> DEVANO (Tongxin): "masih. cuma capek."
> Aku menaruh ponsel sebelum balasannya datang. Tapi aku tidak membaliknya.
> `flag: s1202_balas`
> `efek: APPLY_ACTIVITY SO-02 ke NPC teratas (aksi cepat; satu-satunya aktivitas sosial yang tidak dikunci status Menarik Diri). Bila SO-02 ke NPC itu sudah dipakai hari ini, efek Guanxi tidak diberikan, DS tetap direset.`

**B. [Balikkan ponsel]**
> Layar menghadap meja. Cahayanya masih terlihat di sela-sela, setiap kali ada yang masuk. Aku menghitungnya sampai berhenti peduli berapa.
> `flag: s1202_balik`

### ⤷ GABUNG

`efek: hanya opsi A yang mengubah stat, lewat SO-02 dari katalog. Loneliness tambahan karena status
Menarik Diri (withdrawn_extra_loneliness) tetap berjalan dari aturan akhir hari, terlepas dari pilihan ini.`

---

## LAMPIRAN A — TEKS TOAST BRAIN FOG (bukan event)

Brain Fog tidak punya adegan (07 bagian 6.3, keputusan K10). Teks badge dan toast:

- Badge HUD: `Brain Fog`
- Toast saat pertama aktif: `Kepalamu berat (Brain Fog). Hasil belajar berkurang sampai Mental pulih.`
- Toast berikutnya: `Brain Fog lagi.`

## LAMPIRAN B — DAFTAR FLAG

| Event | Flag |
|---|---|
| 1203 | `s1203_obat_rumah` · `s1203_cari_izin` · `s1203_kabari_edelweiss` |
| 1201 | `s1201_videocall` · `s1201_teks` · `s1201_diam` |
| 1202 | `s1202_balas` · `s1202_balik` |

## LAMPIRAN C — CATATAN BUDAYA DAN DATA

| Elemen | Klaim / dasar | Perlu dicek |
|---|---|---|
| 请假 (qǐngjià) | Kata kunci untuk izin; muncul di grup kelas | Konfirmasi |
| Tiga cara izin | Tongxin ke Laoshi 50%, formulir portal 19%, bolos 6% (Q8). Surat dokter 16% tidak dijadikan pilihan terpisah | Apakah kampus ini mewajibkan surat dokter untuk izin lebih dari satu hari |
| Obat dari rumah | Mahasiswa Indonesia biasa membawa obat sendiri dari rumah | Konfirmasi ke responden |
| Membaca pratinjau tanpa membuka pesan | Menghindari tanda "dibaca" adalah perilaku isolasi yang umum | — |
| Ibu mengirim pesan suara | Pola komunikasi keluarga Indonesia di grup WhatsApp/Tongxin | — |

## LAMPIRAN D — KASUS UJI (BVA)

| No | Input | Hasil yang diharapkan |
|---|---|---|
| 1 | PH turun ke @sick_ph_below − 1 untuk pertama kali | 1203 diputar penuh |
| 2 | PH turun ke @sick_ph_below | 1203 tidak terpicu |
| 3 | Onset Sakit kedua kalinya | Hanya toast, `mode_played = TOAST` |
| 4 | Onset Sakit di blok Malam vs Siang | Baris pembuka mangkuk mi vs tangga |
| 5 | 1203, GX:104 = @companion_min_guanxi − 1 vs @companion_min_guanxi | Opsi C tidak muncul vs muncul |
| 6 | MH turun di bawah @homesick_mh_below pada Hari 5 malam | 1201 tidak diputar (EV-02f yang menangani) |
| 7 | Sama, Hari 9 malam | 1201 diputar penuh |
| 8 | 1201 opsi A | PU-04 jalan, Homesick hilang, slot Malam terpakai |
| 9 | 1202 hanya Edelweiss dikenal | Satu baris pratinjau + baris stiker kucing |
| 10 | 1202 opsi A, SO-02 ke NPC teratas sudah dipakai hari itu | Tanpa Guanxi, DS direset |
