# EVENT 1430–1432 — ZHONGQIU: KUE BULAN (Hari 12)

**Konvensi naskah** sama dengan `day4_dua_wajah_v2.md`. Gerbang dan angka memakai nama kunci config.
Efek Guanxi dari menolak pemberian memakai `response_code` (03 bagian E), bukan angka di opsi.

**Jenis event:** event terjadwal tersembunyi. Libur Zhongqiu 2026 jatuh pada Jumat–Minggu, 25–27 September
(pengumuman Kantor Dewan Negara, 4 Nov 2025), yaitu **Hari 12–14**. Kalender gim tidak menandainya. Hari 12
tidak ada kuliah wajib karena `tbl_calendar_days` (lihat `ev144x_tiaoxiu.md` bagian 0).

**Dasar data survei:** Q9: 44% kesulitan memastikan menu halal saat memesan makanan. Q12: 47% berbagi
camilan/oleh-oleh sebagai cara membangun keakraban. Q11: sikap saat menolak. Q7: 59% cemas/homesick.

**Inti edukasinya:** bertanya "ada babinya?" belum cukup. Isi kue bulan tradisional bisa kacang merah, tapi
kulit pastri model Suzhou (酥皮) dibuat dengan lemak babi (猪油). Pemberinya tidak berbohong; dia tidak
menganggap lemak sebagai "daging babi". Pemain harus tahu kata yang tepat, lalu menolak tanpa membuat
pemberinya kehilangan muka.

Gerbang bersama `TAHU_INFO_GRUP` didefinisikan di `ev144x_tiaoxiu.md`.

**Cuaca Hari 12 harus `Cerah`.** Seed cuaca lama menandai Hari 12 sebagai `HujanBadai`, yang membuat Event
1003 (Badai di Perpustakaan) terpicu di hari libur ini dan membuat adegan menatap bulan (1432) jatuh di malam
badai. Badai dipindah ke Hari 11 (`ev145x_libur_nasional.md` bagian 0.3, keputusan L2).

Node: 15550–15649.

---

## 1430 — PAGI LIBUR

| Field | Nilai |
|---|---|
| Trigger | `BLOCK_START` Pagi, `DAY == 12` |
| Prioritas / ulang | 90 / `ONCE` |
| Efek | Tidak ada. Pagi tetap bebas dipakai |

**[JIKA TAHU_INFO_GRUP]**
> Tidak ada alarm pagi ini. Grup kelas sepi sejak semalam, kecuali satu pesan yang di-pin: 中秋节放假三天. Libur tiga hari.
> Dari jendela, separuh lapangan parkir asrama sudah kosong. Koper-koper kemarin sore sudah pergi.

**[JIKA bukan TAHU_INFO_GRUP]**
> Pintu gedung kuliah dikunci. Lampunya mati. Di kaca pintu ada kertas yang ditempel dengan selotip, hanzi besar berwarna merah. Satu-satunya yang kukenali: 中秋.
> Satpam di pos melambai ke arahku dari balik jendelanya.
> SATPAM: "放假了！放假！" *(Fàngjià le! Fàngjià! — "Libur! Libur!")*
> Dia membuat gerakan pulang dengan tangannya. Aku berjalan kembali ke asrama lewat lapangan parkir yang setengah kosong.
> `flag: zq_tidak_tahu`

---

## 1431 — KUE BULAN

| Field | Nilai |
|---|---|
| Trigger | `BLOCK_START` Siang, `DAY == 12` |
| Prioritas / ulang | 80 / `ONCE` |
| Varian | **V1 Yang Mei** bila `DONE:106` (sudah ikut outing Hari 6). **V2 Tetangga kamar** bila tidak |

Gerbang tambahan di event ini:

`BISA_TANYA_MINYAK` = `LP >= @lp_tier1 || FLAG:s1301_catat_kata`

(`s1301_catat_kata` = di event salah menu Devano sudah mencatat 猪 di balik kartu mahasiswanya.)

### V1 — YANG MEI

#### ADEGAN 1 — LOBI ASRAMA

YANG MEI (Tongxin): "Good afternoon. I am in the lobby of your dormitory. I brought something. It will only take one minute."

Dia berdiri di dekat papan pengumuman lobi, memegang kaleng biskuit bulat dengan dua tangan. Pitanya hari ini merah, bukan putih.

YANG MEI: "Happy Mid-Autumn Festival. These are mooncakes. My grandmother's recipe."

Dia membuka tutup kalengnya. Enam kue bundar, kulitnya berlapis-lapis tipis dan mengilap, dengan cap merah kecil di tengah masing-masing.

YANG MEI: "I made too many. Edelweiss already has six. Please, take these."

### ▸ PILIHAN 1 — Kaleng Kue

**A. [Terima dengan dua tangan]**
> DEVANO: "谢谢。Thank you, really."
> Aku menerima kalengnya dengan dua tangan. Dia mengangguk sekali, puas.
> `flag: zq_terima`
> `efek: CE +1`
> *(→ Adegan 2)*

**B. [Tanya isinya]** "What's inside? Is there any pork?"
> YANG MEI: "No, no pork. Red bean only. 豆沙."
> (Dia mengatakannya dengan yakin, karena itu memang benar untuk isinya.)
> Aku menerima kalengnya.
> `flag: zq_tanya_isi`
> *(→ Adegan 2)*

**C. [Tanya soal minyaknya] [HANYA JIKA BISA_TANYA_MINYAK]** "皮里……有猪油吗？" *(Pí lǐ… yǒu zhūyóu ma? — "Kulitnya… ada lemak babinya?")*
> Yang Mei berhenti. Tangannya masih memegang tutup kaleng.
> YANG MEI: "…The crust."
> YANG MEI: "Yes. Lard. My grandmother always uses— I did not think. I am so sorry. We ate at the halal noodle place together, and I still—"
> Kalimatnya pecah tiga kali. Tutup kaleng di tangannya miring, dan dua kue hampir tergelincir. Gadis yang berdiri setegak foto di gerbang kota lama sedang kehilangan pegangan di lobi asrama laki-laki.
> `flag: zq_tanya_minyak`
> `efek: LP +1`
> *(→ P2 versi langsung)*

### ADEGAN 2 — KAMAR

*(Untuk P1-A dan P1-B.)*

Di kamar, aku membuka kalengnya lagi. Kulitnya rapuh dan meninggalkan serpihan berkilap minyak di jariku.

**[JIKA AL ≥ 1]**
> Aku memotretnya dan mencari 酥皮月饼 di Souyun. Hasil pertama: resep. Baris kedua daftar bahannya: 低筋面粉、猪油.
> 猪. Babi.
> `flag: zq_tahu_minyak`

**[JIKA bukan AL ≥ 1, dan GX:104 ≥ @companion_min_guanxi]**
> EDELWEISS (Tongxin): "Yang Mei ngasih kamu kue bulan buatan neneknya ya?"
> EDELWEISS (Tongxin): "Jangan dimakan dulu. Kulit yang model gitu biasanya pake 猪油, lemak babi. Dia pasti lupa. Dia nggak bakal sengaja."
> `flag: zq_tahu_minyak`

**[SELAIN ITU]**
> Isinya kacang merah. Yang Mei bilang begitu, dan aku percaya. Tapi aku tidak tahu kulitnya dibuat dari apa, dan aku tidak tahu kata untuk menanyakannya.
> Aku menutup kalengnya dan menaruhnya di meja.

### ▸ PILIHAN 2 — Bila belum tahu soal minyak

*(Hanya untuk cabang [SELAIN ITU] di atas.)*

**A. [Tanya Yang Mei lewat Tongxin]** "Thank you again! Can I ask what the crust is made of? I have to be careful with some ingredients."
> YANG MEI (Tongxin): "Flour and lard. Lard is pig fat."
> YANG MEI (Tongxin): "Oh no."
> YANG MEI (Tongxin): "Devano, I am so sorry. I only thought about the filling."
> `flag: zq_tahu_minyak`
> *(→ P2 versi Tongxin)*

**B. [Simpan, tidak dimakan, tidak bertanya]**
> Kalengnya tetap di meja, tidak dibuka lagi.
> `flag: zq_simpan_diam`
> *(Tanpa response_code: Yang Mei tidak tahu ada yang ditolak. Lihat event 1432.)*

### ▸ P2 — Menanggapi (versi langsung di lobi / versi Tongxin)

*(Untuk P1-C, cabang Adegan 2 yang memberi `zq_tahu_minyak`, dan P2-A di atas. Bila tahu dari Souyun atau
Edelweiss, Devano yang memulai lewat Tongxin: "The mooncakes, I think the crust has lard. I can't eat pork,
including lard. I'm sorry." Yang Mei lalu membalas dengan permintaan maaf seperti di P2-A.)*

**A. [Jujur, lalu tawarkan ganti]** "It's okay, really. Teach me to make them with oil one day? And this weekend, tea? Edelweiss knows a place."
> **Langsung:** Yang Mei menatapku sebentar, lalu menutup kalengnya pelan-pelan dan memeluknya ke dada. "With oil. Yes. I will ask my grandmother how." Bahunya turun sedikit. "Tea. Yes."
> **Tongxin:** "With oil. Yes. I will ask my grandmother how." Lalu, semenit kemudian: "Tea, yes. Thank you for telling me."
> `flag: zq_jujur_janji`
> `efek: response_code DECLINE_SOFT_PROMISE ke 103 (janji; Hari 13–14 akhir pekan, SO-01 dengan 103 menepatinya)`

**B. [Jujur, singkat]** "Sorry, I can't eat lard."
> **Langsung:** "Of course. Of course." Dia menutup kalengnya dan mengangguk dua kali, terlalu cepat.
> **Tongxin:** "I understand. Sorry again."
> `flag: zq_jujur_singkat`
> `efek: response_code DECLINE_BLUNT ke 103`

**C. [Terima saja, bilang tidak apa-apa]** "No, no, it's fine. I'll keep them. Thank you."
> **Langsung:** Dia ragu, lalu menyerahkan kalengnya. "Are you sure?" Aku mengangguk.
> **Tongxin:** "Are you sure?" Aku membalas dengan stiker jempol.
> Kalengnya akan tetap di mejaku, tidak dimakan.
> `flag: zq_iyakan`
> `efek: response_code DECLINE_PUBLIC_YES ke 103`

### ⤷ GABUNG

### V2 — TETANGGA KAMAR

Pintu kamarku diketuk. Penghuni kamar sebelah, dengan kotak karton kecil di tangan.

**[JIKA flag `s1301_tetangga`]**
> TETANGGA: "红烧肉！" (Dia menunjuk dirinya, lalu menunjukku, lalu tertawa.) "回礼！" *(Huílǐ! — "Balasan!")*

**[SELAIN ITU]**
> TETANGGA: "中秋快乐！我妈寄的。" *(Zhōngqiū kuàilè! Wǒ mā jì de. — "Selamat Zhongqiu! Kiriman ibuku.")*

Dia membuka kotaknya. Empat kue bulan, masih sedikit hangat dari microwave, dengan tulisan merah di bungkusnya: 鲜肉月饼.

**[JIKA BISA_TANYA_MINYAK]**
> 肉. Daging. Aku tahu kata yang di depannya bukan 鸡.
> DEVANO: "猪肉？"
> TETANGGA: "对！猪肉！很香！"

**[SELAIN ITU]**
> Aku menunjuk isinya yang terlihat dari pinggir, lalu memasang wajah bertanya.
> TETANGGA: "肉！猪肉！" (Dia menempelkan jari ke ujung hidung dan mendorongnya ke atas.)

### ▸ PILIHAN — Kotak Tetangga

**A. [Jelaskan, balas dengan camilan Indonesia] [HANYA JIKA snack_stock ≥ 1]**
> Aku mengambil satu bungkus camilan dari koper dan menyerahkannya. "我不吃猪肉。这个给你。" *(Wǒ bù chī zhūròu. Zhège gěi nǐ. — "Aku tidak makan babi. Ini buat kamu.")*
> Dia melihat bungkusnya, membalik-baliknya, membaca tulisan yang tidak bisa dia baca.
> TETANGGA: "哦！清真！明白明白。" *(Ó! Qīngzhēn! Míngbai míngbai. — "Oh! Halal! Paham, paham.")*
> Dia membawa camilanku dan kue bulannya kembali ke kamarnya, dan lima menit kemudian aku mendengarnya tertawa sendiri di balik dinding sambil mengunyah.
> `flag: zq_tetangga_balas`
> `efek: CE +1; snack_stock −1 (bukan aktivitas SO-03, tidak ada Guanxi karena tetangga bukan NPC)`

**B. [Jelaskan, kembalikan]** "不好意思，我不吃猪肉。" *(Bù hǎoyìsi, wǒ bù chī zhūròu. — "Maaf, aku tidak makan babi.")*
> TETANGGA: "哦哦，没事没事！" *(Ó ó, méishì méishì! — "Oh, nggak apa-apa!")*
> Dia menutup kotaknya dan kembali ke kamarnya. Pintunya tertutup sedikit lebih cepat daripada waktu dia datang.
> `flag: zq_tetangga_tolak`

**C. [Terima, lalu berikan ke orang lain]**
> Aku menerimanya dan berterima kasih. Sorenya, kotak itu kutaruh di meja dapur bersama di lantai ini. Malam harinya sudah kosong.
> `flag: zq_tetangga_diam`

### ⤷ GABUNG

---

## 1432 — BULAN

| Field | Nilai |
|---|---|
| Trigger | `BLOCK_START` Malam, `DAY == 12` |
| Prioritas / ulang | 80 / `ONCE` (menang atas 1401 yang prioritasnya 55; 1401 bergeser ke Hari 13–15) |

Dari jendela kamar, bulannya terlihat di atas atap gedung seberang. Bulat, lebih kuning daripada yang kuingat.

Lantai asrama sepi. Kamar-kamar di kiri dan kananku gelap. Yang tidak pulang kampung sedang di luar, entah di mana.

**[JIKA GX:104 ≥ @companion_min_guanxi]**
> EDELWEISS (Tongxin): "Turun ke lapangan! Aku bawa kue bulan 清真, beli di toko roti deket restoran Lanzhou."
> EDELWEISS (Tongxin): "Zhongqiu tuh kayak Lebaran-nya mereka. Semua pulang. Yang nggak pulang, ya kumpul sama yang ada."
>
> **[JIKA `DONE:106`]**
> > EDELWEISS (Tongxin): "Yang Mei juga ikut."
> >
> > **[JIKA flag `zq_iyakan` atau `zq_simpan_diam`]**
> > > EDELWEISS (Tongxin): "Dia nanya kamu suka kuenya nggak. Aku bilang tanya sendiri."

### ▸ PILIHAN 3 — Malam Zhongqiu

**A. [Turun ke lapangan] [HANYA JIKA GX:104 ≥ @companion_min_guanxi]**
> Lapangan olahraga penuh mahasiswa yang tidak pulang. Duduk melingkar di atas rumput sintetis, ponsel menyala, kotak kue bulan dibuka di tengah. Edelweiss melambai dengan dua tangan dari lingkaran paling dekat dengan lampu.
>
> **[JIKA `DONE:106`, dan flag `zq_jujur_janji` atau `zq_jujur_singkat`]**
> > Yang Mei duduk di sebelahnya. Dia menggeser kotak kue bulan 清真 ke arahku sebelum aku duduk, lalu pura-pura sedang melihat bulan.
>
> **[JIKA `DONE:106`, dan flag `zq_iyakan` atau `zq_simpan_diam`]**
> > YANG MEI: "Did you try the mooncakes?"
> > Aku membuka mulut. Edelweiss menatapku dari samping.
> > DEVANO: "Not yet."
> > YANG MEI: "Oh. Please do, before they become dry."
>
> Kue bulan Edelweiss isinya biji teratai. Terlalu manis. Aku makan dua.
> `flag: zq_lapangan`
> `efek: APPLY_ACTIVITY SO-01 dengan party (104, dan 103 bila DONE:106), memakai slot Malam`

**B. [Foto bulan, kirim ke grup keluarga]**
> Aku memotret bulan dari jendela. Lensaku tidak cukup panjang; hasilnya titik putih di langit hitam. Aku tetap mengirimnya.
> Satu jam kemudian Ibu membalas dengan foto juga. Bulan di atas genteng rumah, sama kecilnya, sama putihnya, dengan kabel listrik melintang di depannya.
> IBU (Tongxin): "Di sini juga bulat."
> `flag: zq_foto_bulan`

**C. [Video call keluarga] [HANYA JIKA STATUS:Homesick]**
> `flag: zq_videocall`
> `efek: APPLY_ACTIVITY PU-04 (aturan Homesick yang sudah ada)`

### ⤷ GABUNG

---

## LAMPIRAN A — DAFTAR FLAG

| Event | Flag |
|---|---|
| 1430 | `zq_tidak_tahu` |
| 1431 V1 | `zq_terima` · `zq_tanya_isi` · `zq_tanya_minyak` · `zq_tahu_minyak` · `zq_simpan_diam` · `zq_jujur_janji` · `zq_jujur_singkat` · `zq_iyakan` |
| 1431 V2 | `zq_tetangga_balas` · `zq_tetangga_tolak` · `zq_tetangga_diam` |
| 1432 | `zq_lapangan` · `zq_foto_bulan` · `zq_videocall` |

**Dibaca dari event lain:** `DONE:106`, `s1301_catat_kata`, `s1301_tetangga`, `tx_cek_grup` (lewat
`TAHU_INFO_GRUP`).

## LAMPIRAN B — EFEK

| Event | Opsi | Efek |
|---|---|---|
| 1431 V1 | P1-A Terima dua tangan | CE +1 |
| 1431 V1 | P1-C Tanya minyaknya | LP +1 |
| 1431 V1 | P2-A Jujur + tawaran | `DECLINE_SOFT_PROMISE` ke 103 (janji) |
| 1431 V1 | P2-B Jujur singkat | `DECLINE_BLUNT` ke 103 |
| 1431 V1 | P2-C Iyakan | `DECLINE_PUBLIC_YES` ke 103 |
| 1431 V1 | Simpan diam | — |
| 1431 V2 | A Balas camilan | CE +1, snack_stock −1 |
| 1432 | A Lapangan | SO-01 dengan party |
| 1432 | C Video call | PU-04 |

Dengan default Q11 sekarang (peer): halus + janji 0, lugas −3, iyakan −4. Untuk teman sebaya, urutan ini
masuk akal: jujur sambil menawarkan ganti paling baik, mengiyakan lalu tidak memakan paling buruk karena
akhirnya ketahuan (1432).

## LAMPIRAN C — CATATAN BUDAYA DAN DATA

| Elemen | Klaim | Status |
|---|---|---|
| Tanggal libur | Zhongqiu 25–27 Sep 2026 | Dari pengumuman resmi |
| Kulit 酥皮 dengan 猪油 | Bahan utama kulit kue bulan model Suzhou adalah tepung terigu protein rendah dan lemak babi | Sudah dicek dari sumber resep dan standar produk; tetap tanyakan ke responden apakah ini yang biasa diberikan teman di kota kampus mereka |
| 鲜肉月饼 | Kue bulan isi daging babi segar, dijual dalam kemasan | Sudah dicek dari resep |
| 清真月饼 | Kue bulan halal dijual di toko roti/restoran milik Muslim Hui | **Belum dicek** untuk kota rujukan. Bila tidak ada, ganti dengan kue bulan isi kacang dari toko yang jelas memakai minyak nabati |
| Zhongqiu sebagai hari kumpul keluarga (团圆) | Disampaikan lewat analogi Edelweiss dengan Lebaran | Analogi milik karakter, bukan klaim naskah. Cek ke responden apakah terasa pas |
| Menerima pemberian dengan dua tangan | Sama dengan Hari 6 | — |
| Mahasiswi masuk lobi asrama laki-laki | Lobi biasanya boleh, kamar tidak | Cek aturan kampus rujukan |
| 回礼 (huílǐ) | Membalas pemberian adalah kebiasaan yang kuat | — |

## LAMPIRAN D — KASUS UJI (BVA)

| No | Input | Hasil yang diharapkan |
|---|---|---|
| 1 | Hari 12 Pagi, tidak TAHU_INFO_GRUP | Varian gedung terkunci; tidak ada AK-01 |
| 2 | Hari 12, `DONE:106 = 1` vs `0` | V1 Yang Mei vs V2 Tetangga |
| 3 | V1, LP = @lp_tier1 − 1, tanpa `s1301_catat_kata` | P1-C tidak muncul |
| 4 | V1, LP = @lp_tier1 − 1, dengan `s1301_catat_kata` | P1-C muncul |
| 5 | V1 P1-B, AL 0, GX:104 = @companion_min_guanxi − 1 | Cabang [SELAIN ITU] di Adegan 2, lalu P2 "belum tahu" |
| 6 | V1 P2-A | Janji ke 103 aktif; SO-01 dengan 103 di Hari 13 atau 14 menepatinya |
| 7 | V2, snack_stock 0 | Opsi A tidak muncul |
| 8 | V2 dengan `s1301_tetangga` | Baris "红烧肉！回礼！" |
| 9 | 1432, GX:104 = @companion_min_guanxi − 1 | Opsi A tidak muncul; tidak ada pesan Edelweiss |
| 10 | 1432 opsi A dengan `DONE:106` dan `zq_iyakan` | Baris "Did you try the mooncakes?" |
| 11 | Hari 12 Malam, 1401 juga memenuhi syarat | 1432 jalan; 1401 tidak (jendela 1401 masih Hari 13–15) |
| 12 | Seed cuaca Hari 12 | `Cerah`; Event 1003 tidak terpicu di Hari 12 |
