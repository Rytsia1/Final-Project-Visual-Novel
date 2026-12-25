# EVENT 1301–1303 — GAGAL URUSAN HARIAN KARENA BAHASA

**Konvensi naskah** sama dengan `day4_dua_wajah_v2.md`. Gerbang dan angka memakai nama kunci config.

Ketiga event terpicu lewat `AFTER_ACTIVITY <kode>:FAIL` dengan `repeat_mode = FIRST_FULL_THEN_TOAST`
(07 bagian 6.4). Kegagalannya sendiri, beserta efek statnya, sudah dihitung `ActivityRules` sebelum event
jalan. Event **tidak boleh** mengubah hasil menjadi berhasil. Event menunjukkan apa yang terjadi dan
memberi pemain sesuatu untuk dibawa pulang: kata kunci, cara, atau orang yang bisa ditanya.

Node pembuka memakai placeholder yang sudah ada, teksnya diganti: 11010 (salah menu), 11011 (kuaidi),
11012 (klinik). Node lanjutan: 15200–15299.

Dasar data: Q9 (situasi harian yang paling sering memicu kesulitan bahasa): administrasi 47%, pesan makanan
halal 44%, penjelasan dosen 44%, ambil paket 41%, berobat 41%. Q15 cerita responden **R10**.

---

## 1301 — SALAH MENU (UR-02 gagal)

| Field | Nilai |
|---|---|
| Trigger | `AFTER_ACTIVITY UR-02:FAIL` (LP < `@gate_lp_food`) |
| Prioritas / ulang | 70 / `FIRST_FULL_THEN_TOAST` |
| Node pembuka | 11010 |
| `toast_text` | `Pesanan tertukar lagi. Cari tanda 清真 (qīngzhēn, halal) di jendela kantin.` |
| Dasar | Cerita responden R10: membeli dua rice bowl ayam, diberi satu rice bowl ayam dan satu braised pork |

Aku membeli dua porsi sekaligus. Satu untuk sekarang, satu untuk malam, supaya tidak perlu antre dua kali.

Di jendela kantin aku menunjuk foto nasi dengan potongan ayam di papan menu, lalu mengangkat dua jari.

PENJUAL: "两个？" *(Liǎng gè? — "Dua?")*

Aku mengangguk. Dia mengangguk. Dua kotak masuk ke kantong plastik.

Kotak pertama kumakan di meja dekat jendela. Ayam, nasi, sayur hijau yang kulihat di foto.

Kotak kedua kubuka di kamar.

Kuahnya cokelat gelap dan mengilap. Potongan dagingnya persegi, dengan lapisan lemak putih di antara dagingnya. Bukan ayam.

Aku menutup kotaknya lagi pelan-pelan, seperti isinya bisa berubah kalau aku tidak melihat.

### ▸ PILIHAN — Kotak Kedua

**A. [Kembali ke kantin]**
> Antrean sudah habis. Penjualnya sedang mengelap meja. Aku menunjuk foto ayam di papan menu, lalu membuka tutup kotak dan menunjuk isinya.
> Dia melihat isinya. Melihat foto. Melihatku.
> PENJUAL: "哦！红烧肉！不好意思。" *(Ó! Hóngshāoròu! Bù hǎoyìsi. — "Oh! Babi kecap! Maaf.")*
> Dia mengambil kotakku dan menyendokkan ayam ke kotak baru. Porsinya lebih banyak daripada yang pertama.
> `flag: s1301_kembali`
> `efek: MH +3`

**B. [Berikan ke tetangga kamar]**
> Pintu kamar sebelah terbuka. Penghuninya sedang menggoreng sesuatu di kompor listrik kecil yang mungkin tidak boleh ada di asrama.
> Aku menyodorkan kotaknya dan berkata satu-satunya kata yang cocok.
> DEVANO: "送你。" *(Sòng nǐ. — "Buat kamu.")*
> Dia membuka tutupnya, matanya membesar.
> TETANGGA: "红烧肉！谢谢谢谢！"
> Dia tidak bertanya kenapa. Aku tidak menjelaskan.
> `flag: s1301_tetangga`
> `efek: CE +1`

**C. [Cari tahu kata-katanya]**
> Aku membuka foto papan menu yang kuambil waktu antre, lalu memasukkan hanzinya ke aplikasi terjemahan satu per satu.
> 鸡 *(jī)* — ayam. 猪 *(zhū)* — babi. 牛 *(niú)* — sapi.
>
> **[JIKA `DONE:106`]** Lalu satu kata yang tidak ada di papan itu. Aku pernah melihatnya di pojok papan nama hijau restoran mi Lanzhou di kota lama: 清真 *(qīngzhēn)*.
>
> **[JIKA bukan `DONE:106`]** Lalu satu kata yang tidak ada di papan itu, tapi muncul di hasil pencarian waktu aku mengetik "halal": 清真 *(qīngzhēn)*.
>
> Aku menulis keempat kata itu di belakang kartu mahasiswaku.
> `flag: s1301_catat_kata`
> `efek: LP +1`

### ⤷ GABUNG

*(Kotak kedua tidak dimakan di cabang mana pun.)*

---

## 1302 — PAKET KUAIDI TERTAHAN (UR-03 gagal)

| Field | Nilai |
|---|---|
| Trigger | `AFTER_ACTIVITY UR-03:FAIL` (LP < `@gate_lp_kuaidi` atau app_literacy < `req_min_app`) |
| Prioritas / ulang | 70 / `FIRST_FULL_THEN_TOAST` |
| Node pembuka | 11011 |
| `toast_text` | `Paket belum bisa diambil. Siapkan 取件码 (kode ambil) atau empat digit terakhir nomor ponselmu.` |

Pos pengambilan paket di belakang kantin lebih mirip gudang daripada kantor. Rak besi sampai ke langit-langit, kardus bertumpuk tanpa urutan yang bisa kutebak, dan satu meja kecil dengan pemindai.

**[JIKA app_literacy < req_min_app]**
> Pemberitahuan paketnya ternyata masuk lewat aplikasi yang belum kupasang. Yang kupunya hanya pesan dari Edelweiss: *paketmu udah sampai di 驿站 ya*.

**[JIKA LP < @gate_lp_kuaidi]**
> Ada SMS dari nomor tak dikenal pagi tadi, penuh hanzi, dengan deretan angka di tengahnya. Aku tidak tahu angka mana yang penting, jadi aku menyimpan semuanya.

PETUGAS: "取件码？" *(Qǔjiànmǎ? — "Kode ambil?")*

Aku menyodorkan ponsel. Dia melihatnya sekilas, menggeleng, lalu bicara lagi, lebih cepat.

PETUGAS: "手机尾号多少？" *(Shǒujī wěihào duōshǎo? — "Empat angka terakhir nomor HP-mu berapa?")*

Aku menangkap 手机. Ponsel. Aku mengangkat ponselku lebih tinggi, seolah itu jawabannya.

Di belakangku, seseorang menghela napas. Petugas melihat melewati bahuku.

PETUGAS: "下一个。" *(Xià yí gè. — "Berikutnya.")*

### ▸ PILIHAN — Di Luar Pos Paket

**A. [Foto papan petunjuk di dinding]**
> Di dinding dekat pintu ada papan berisi empat baris hanzi dan gambar ponsel dengan angka yang dilingkari. Aku memotretnya. Nanti.
> `flag: s1302_foto_papan`

**B. [Tanya teman lewat Tongxin]**
> Aku memotret papan petunjuk di dinding dan mengirimnya ke orang pertama di daftar chat yang bukan grup.
>
> Balasan datang dari NPC dikenal dengan Guanxi tertinggi (104 / 102 / 103):
>
> | NPC | Balasan |
> |---|---|
> | Edelweiss | "取件码 = kode ambil, biasanya angka kayak 8-2-3-1. 尾号 = 4 angka terakhir nomor HP-mu. Besok bawa dua-duanya. Mau aku temenin?" |
> | Li Haoran | "取件码 is the pickup code, 尾号 is the last 4 digits of your phone number. If you don't have the app, just tell them the 4 digits. Ez." |
> | Yang Mei | "取件码 means pickup code. 尾号 means the last four digits of your phone number. You may tell them only the four digits. Good luck tomorrow." |
>
> `flag: s1302_tanya_teman`
> `efek: dihitung sebagai interaksi dengan NPC itu (DS direset), tanpa Guanxi`

**C. [Pulang]**
> Paketnya akan menunggu. Aku tidak tahu berapa lama.
> `flag: s1302_pulang`

### ⤷ GABUNG

---

## 1303 — GAGAL DI KLINIK (UR-04 gagal)

| Field | Nilai |
|---|---|
| Trigger | `AFTER_ACTIVITY UR-04:FAIL` (LP < `@gate_lp_clinic` tanpa pendamping) |
| Prioritas / ulang | 72 / `FIRST_FULL_THEN_TOAST` |
| Node pembuka | 11012 |
| `toast_text` | `Berobat tanpa pendamping sulit dengan Mandarin terbatas. Sakit bertahan satu hari lagi.` |
| Efek dari aktivitas | Hasil gagal UR-04: PH +`fail_delta_ph`, status Sakit bertahan satu hari (`06` keputusan #5) |

Klinik kampus berbau alkohol dan teh. Dokternya perempuan setengah baya dengan masker turun di bawah dagu. Dia menulis sambil bicara, dan tidak berhenti menulis.

DOKTER: "哪里不舒服？" *(Nǎlǐ bù shūfu? — "Yang tidak enak di mana?")*

Aku menunjuk tenggorokan, lalu kepala.

DOKTER: "发烧吗？多少度？咳不咳嗽？" *(Fāshāo ma? Duōshǎo dù? Ké bu késou? — "Demam? Berapa derajat? Batuk tidak?")*

Aku membuka aplikasi terjemahan dan mengangkatnya ke arahnya. Dia mengulang pertanyaannya ke ponselku dengan suara lebih keras. Aplikasinya menerjemahkan tiga pertanyaan sebagai satu kalimat yang tidak masuk akal.

Dia menunggu. Lalu berhenti menunggu, menulis sesuatu, dan menyodorkan dua kotak obat dan selembar kertas resep.

**[JIKA flag `s1203_kabari_edelweiss`]**
> Di Tongxin, pesan Edelweiss masih paling atas sejak semalam. *Aku temenin.* Aku datang sendiri.

Di kotak obat tertulis 一日三次，一次两片. Aku mengenali 一, 三, 两. Angka. Tapi angka yang mana untuk apa?

### ▸ PILIHAN — Sebelum Keluar

**A. [Tanya sekali lagi dengan isyarat]**
> Aku menunjuk kotak obat, lalu mengangkat jari dengan wajah bertanya.
> Dokter mengangkat tiga jari. "一天三次。" Lalu dua jari. "一次两片。" Lalu dia menepuk perutnya dan menunjuk jam di dinding.
> Tiga kali sehari. Dua tablet. Setelah makan. Isyarat lebih cepat daripada aplikasi mana pun.
> `flag: s1303_isyarat`
> `efek: CE +1`

**B. [Foto petunjuk obat, terjemahkan di kamar]**
> Di kamar, aplikasi terjemahan membaca kotaknya dengan benar: *tiga kali sehari, sekali dua tablet.* Kertas resepnya tidak terbaca sama sekali.
> `flag: s1303_foto`
> `efek: LP +1`

**[JIKA GX:104 ≥ @companion_min_guanxi]**
**C. [Kirim foto ke Edelweiss]**
> EDELWEISS (Tongxin): "3x sehari, 2 tablet, abis makan. Itu obat flu biasa kok."
> EDELWEISS (Tongxin): "Lain kali bilang. Aku kan udah bilang aku temenin."
> `flag: s1303_tanya_edelweiss`
> `efek: dihitung sebagai interaksi dengan Edelweiss (DS direset), tanpa Guanxi`

### ⤷ GABUNG

*(Naskah sengaja tidak membiarkan Devano menebak dosis. Ketiga cabang berakhir dengan informasi dosis yang benar.)*

---

## LAMPIRAN A — DAFTAR FLAG

| Event | Flag |
|---|---|
| 1301 | `s1301_kembali` · `s1301_tetangga` · `s1301_catat_kata` |
| 1302 | `s1302_foto_papan` · `s1302_tanya_teman` · `s1302_pulang` |
| 1303 | `s1303_isyarat` · `s1303_foto` · `s1303_tanya_edelweiss` |

**Flag dari event lain yang dibaca:** `s1203_kabari_edelweiss` (event 1203).

## LAMPIRAN B — EFEK EVENT (di luar efek gagal aktivitas)

| Event | Opsi | Efek |
|---|---|---|
| 1301 | A Kembali ke kantin | MH +3 |
| 1301 | B Berikan ke tetangga | CE +1 |
| 1301 | C Cari kata | LP +1 |
| 1302 | B Tanya teman | DS NPC direset, tanpa Guanxi |
| 1303 | A Isyarat | CE +1 |
| 1303 | B Foto petunjuk obat | LP +1 |
| 1303 | C Edelweiss | DS Edelweiss direset, tanpa Guanxi |

Semua opsi lain tanpa efek stat. Efek ini hanya berlaku saat adegan penuh diputar (kemunculan pertama).

## LAMPIRAN C — CATATAN BUDAYA DAN DATA

| Elemen | Klaim | Perlu dicek |
|---|---|---|
| 清真 (qīngzhēn) | Penanda makanan halal di kantin dan restoran | Apakah kantin kampus ini punya jendela 清真 terpisah |
| 红烧肉 | Babi masak kecap, menu kantin yang umum dan berwarna mirip ayam kecap dari jauh | Konfirmasi |
| R10 | Membeli dua porsi ayam, satu tertukar dengan braised pork. Naskah menambahkan alasan beli dua porsi dan reaksi Devano; inti kejadiannya dari responden | Bila responden R10 bersedia diwawancara (Q15), tanyakan apa yang dia lakukan setelahnya |
| 驿站 dan 取件码 | Paket kampus diambil di pos pengambilan dengan kode ambil atau empat digit terakhir nomor ponsel | Konfirmasi prosedur di kampus rujukan |
| Klinik kampus | Dokter bertanya cepat dan menulis resep dalam hanzi; petunjuk obat 一日三次，一次两片 | Konfirmasi |
| Kompor listrik kecil di asrama | Banyak asrama melarangnya, tapi mahasiswa tetap memakainya | Bila dianggap menyinggung pihak kampus, ganti dengan ketel listrik |

## LAMPIRAN D — KASUS UJI (BVA)

| No | Input | Hasil yang diharapkan |
|---|---|---|
| 1 | UR-02, LP = @gate_lp_food − 1, kegagalan pertama | 1301 penuh |
| 2 | UR-02, LP = @gate_lp_food | Berhasil, 1301 tidak terpicu |
| 3 | UR-02 gagal kedua kalinya | Hanya toast |
| 4 | 1301 opsi C | LP +1 sekali |
| 5 | UR-03 gagal karena app_literacy 0 (LP cukup) | Baris pembuka varian aplikasi |
| 6 | UR-03 gagal karena LP < @gate_lp_kuaidi (AL cukup) | Baris pembuka varian SMS |
| 7 | 1302 opsi B, NPC dikenal hanya Edelweiss | Balasan Edelweiss |
| 8 | UR-04 gagal, `s1203_kabari_edelweiss = 1` | Baris "Aku datang sendiri" muncul |
| 9 | 1303, GX:104 = @companion_min_guanxi − 1 | Opsi C tidak muncul |
| 10 | 1303 opsi A | CE +1 sekali |
