# EVENT 1401, 1410–1412, 1420–1422 — SOSIAL DAN KALENDER

**Konvensi naskah** sama dengan `day4_dua_wajah_v2.md`. Gerbang dan angka memakai nama kunci config.
Efek Guanxi dari pilihan sosial **tidak** ditulis sebagai angka di opsi. Opsi diberi `response_code`, dan
`DialogueManager` menghitung deltanya dari `tbl_balance_config` (03 bagian E, `EtiquetteRules`).

Node: 1401 → 15300–15349; 1410–1412 → 15350–15499; 1420–1422 → 15500–15549.

---

## 1401 — KOREKSI DOSEN DI GRUP KELAS

| Field | Nilai |
|---|---|
| Trigger | `BLOCK_START`, blok Malam, hari kerja, Hari 10–15 |
| Syarat | `DONE:1130` (Haoran sudah dikenal; template di grup adalah kiriman dia) |
| Prioritas / ulang | 55 / `ONCE` |
| NPC | Xiang Bai (101), Li Haoran (102) |
| Dasar data | Q10: 37,5% menganggap membantah koreksi dosen di grup kelas itu tabu. Q11: sikap saat berbeda pendapat (halus + janji 41%, lugas 28%, iyakan lalu bahas privat 25%, diam/penengah 6%) |
| Hubungan | Melanjutkan tugas "sebelum Rabu, format sama seperti kemarin" dari event 1130 |

### ADEGAN 1 — TIGA NAMA

Grup kelas berbunyi sekali. Bukan rentetan pesan seperti biasanya. Satu pesan saja, dari Xiang Bai.

XIANG BAI (grup): "以下同学作业的参考文献格式不对，请按 GB/T 7714 修改，周五前重新提交：王思远、张悦、Devano。" *(Yǐxià tóngxué zuòyè de cānkǎo wénxiàn géshì bú duì, qǐng àn GB/T 7714 xiūgǎi, zhōuwǔ qián chóngxīn tíjiāo. — "Format daftar pustaka tugas mahasiswa berikut salah. Perbaiki sesuai GB/T 7714 dan kumpulkan ulang sebelum Jumat: Wang Siyuan, Zhang Yue, Devano.")*

**[JIKA LP ≥ @lp_tier1]**
> 格式, 不对, 周五. Format, salah, Jumat. Dan namaku sendiri, satu-satunya yang ditulis dengan huruf Latin.

**[JIKA LP < @lp_tier1]**
> Pesannya penuh hanzi, kecuali satu kata di ujung: Devano. Aplikasi terjemahan memberiku sisanya.

Aku membuka tugasku. Format daftar pustakanya mengikuti template yang di-pin di grup. Aku menggulir ke pesan yang di-pin itu.

Pengirimnya Li Haoran. Nama filenya: `模板_2025.docx`.

Tahun lalu.

**[JIKA CE ≥ @gate_d4_ce]**
> Wang Siyuan dan Zhang Yue belum membalas apa pun. Di bawah pesan Xiang Bai hanya ada satu reaksi: jempol dari akun yang tidak kukenal.

### ▸ PILIHAN — Membalas Koreksi

**A. [Jelaskan di grup]** "老师，我用的是群里的模板。" *(Lǎoshī, wǒ yòng de shì qún lǐ de múbǎn. — "Laoshi, saya memakai template yang ada di grup.")*
> Pesanku muncul di bawah pesan Xiang Bai. Lalu tidak ada apa-apa selama empat menit.
> XIANG BAI (grup): "模板已更新。以后有问题私下联系我。" *(Múbǎn yǐ gēngxīn. Yǐhòu yǒu wèntí sīxià liánxì wǒ. — "Template sudah diperbarui. Lain kali kalau ada masalah, hubungi saya secara pribadi.")*
> File baru muncul di pin. Pengirimnya Xiang Bai.
> Beberapa menit kemudian, pesan pribadi dari Haoran.
> HAORAN (Tongxin): "dude. my bad on the template. u could've just pinged me tho 😅"
> `flag: e1401_bantah_grup`
> `efek: response_code GROUP_ARGUE_PUBLIC ke 101 (penalti dari wechat_group_argue_pct). Guanxi Haoran −2 (namanya ikut tersorot di depan kelas)`

**B. [Iyakan di grup, jelaskan lewat chat pribadi]**
> DEVANO (grup): "收到，谢谢老师。" *(Shōudào, xièxie lǎoshī. — "Diterima, terima kasih, Laoshi.")*
> Lalu aku membuka chat pribadi dengan Xiang Bai.
> *(→ Penyusun pesan Tongxin terbuka, sama dengan SO-02 ke Laoshi. Karena blok Malam, pilihan waktu kirim "sekarang" vs "besok pagi" ikut muncul.)*
>
> **[JIKA pesan lolos semua cek etika]**
> > XIANG BAI (Tongxin): "模板是去年的。我会更新。谢谢你告诉我。" *(Múbǎn shì qùnián de. Wǒ huì gēngxīn. Xièxie nǐ gàosu wǒ. — "Templatenya memang yang tahun lalu. Akan saya perbarui. Terima kasih sudah memberi tahu.")*
>
> **[JIKA ada pelanggaran etika]**
> > XIANG BAI (Tongxin): "知道了。" *(Zhīdào le. — "Baik.")*
>
> Pagi berikutnya, template baru ada di pin grup. Tidak ada penjelasan siapa yang memberi tahu.
> `flag: e1401_iyakan_privat`
> `efek: response_code DECLINE_PUBLIC_YES ke 101 (kunci decline_public_yes_laoshi_pct) + penalti/bonus penyusun pesan (03 bagian D)`

**C. [Iyakan, perbaiki diam-diam]**
> DEVANO (grup): "收到，谢谢老师。"
> Aku mencari GB/T 7714 di internet, membaca tiga contoh, dan memperbaiki daftar pustakaku satu per satu. Butuh satu jam.
> Pagi berikutnya, template baru ada di pin grup. Formatnya persis seperti yang kubuat semalam.
> `flag: e1401_diam_perbaiki`
> `efek: tanpa response_code (menerima koreksi bukan "berbeda pendapat"). Tanpa perubahan Guanxi`

**D. [Tanya Haoran dulu lewat chat pribadi]**
> DEVANO (Tongxin): "The template in the group, is it last year's?"
> Balasan datang tiga detik kemudian. Lalu satu lagi. Lalu satu lagi.
> HAORAN (Tongxin): "wait"
> HAORAN (Tongxin): "OH NO"
> HAORAN (Tongxin): "yeah that's 2025. my bad. i'll tell laoshi rn, don't worry about it"
> Dua puluh menit kemudian, template baru muncul di pin grup. Di bawahnya, Xiang Bai menulis: "@李浩然 谢谢。"
> `flag: e1401_lewat_haoran`
> `efek: response_code DECLINE_SILENT ke 101 (kunci decline_silent_laoshi_pct; Q11 "diam atau meminta bantuan teman sebagai penengah"). Guanxi Haoran +2. Dihitung sebagai interaksi dengan Haoran (DS direset)`

### ⤷ GABUNG

Di semua cabang, Devano tetap harus mengumpulkan ulang sebelum Jumat. Tidak ada efek akademik tambahan dari
event ini; tugas itu bagian dari AK-01/AK-03 yang sudah berjalan.

### Catatan desain untuk Dio — ini titik keputusan `06` #2

Dengan default sekarang (nilai Laoshi disamakan dengan peer), hasilnya:

| Opsi | Δ Guanxi Xiang Bai (default) |
|---|---|
| A Jelaskan di grup | −4 (Q10, 37,5%) |
| B Iyakan, jelaskan privat | −4 (Q11 "iyakan dulu", 25%) ± hasil penyusun pesan |
| C Perbaiki diam-diam | 0 |
| D Lewat Haoran | −8 dan loneliness Xiang Bai +5 (Q11 "diam/penengah", 6%) |

Artinya opsi B, yang paling sesuai narasi Mianzi di proposal, dihukum sama dengan membantah di depan kelas,
dan opsi D dihukum paling berat. Ini akibat rumus Q11 yang memberi nilai 0 hanya pada jawaban terbanyak
responden, sementara respondennya mahasiswa Indonesia, bukan dosen Tiongkok. Event ini membuat konflik itu
terlihat oleh pemain. Sebelum event ini dipakai untuk uji pengguna, isi kunci `decline_*_laoshi_pct` dengan
nilai yang kamu dasarkan pada literatur, lalu catat sumbernya di laporan.

---

## 1410–1412 — AJAKAN NPC (Q11)

| Field | Nilai |
|---|---|
| Event | 1410 Edelweiss (104) · 1411 Yang Mei (103) · 1412 Li Haoran (102) |
| Trigger | `BLOCK_START`, blok Siang, Hari 8–59 |
| Syarat | `GX:<npc> >= @companion_min_guanxi`, NPC dikenal, `is_npc_initiative = 1` (otomatis berhenti saat loneliness NPC ≥ `@ln_stop_invite`) |
| Prioritas / ulang | 50 / `ONCE_PER_DAY`, `cooldown_days 7` |
| Bentuk | Pesan Tongxin. Tidak terikat lokasi |
| Dasar data | Q11 (respons menolak ajakan), Q12 (makan/milk tea 53%, game/olahraga 41%), Q13 (rekan berhenti mengajak 47%) |

**Variasi teks:** setiap NPC punya dua ajakan untuk tiap pita kedekatan. Pita "Teman" = `affection_state ≤ 1`,
pita "Akrab" = `affection_state ≥ 2`. Pilih varian dengan `(jumlah_pemicu_event_ini − 1) mod 2`, dihitung dari
`tbl_event_log`. Deterministik, dan pemain tidak membaca ajakan yang sama dua kali berturut-turut.

**Aktivitas bila diterima:**

| Event | Aktivitas | Kapan |
|---|---|---|
| 1410 Edelweiss | SO-01 Makan Bersama / Milk Tea, target 104 | Sekarang, memakai slot Siang (`APPLY_ACTIVITY`) |
| 1411 Yang Mei | SO-06 Olahraga Malam, target 103 | Blok Malam hari ini (`FORCE_ACTIVITY_NEXT_BLOCK`) |
| 1412 Li Haoran | SO-05 Main Game Bersama, target 102 | Blok Malam hari ini (`FORCE_ACTIVITY_NEXT_BLOCK`) |

Bila aktivitasnya tidak tersedia saat dijalankan (mis. status Sakit), aktivitas batal tanpa penalti dan NPC
mengirim satu baris "batal" (lihat tabel reaksi).

**Opsi (sama untuk ketiga NPC):**

| Opsi | Teks Devano | `response_code` |
|---|---|---|
| Terima | (lihat per NPC) | — |
| Tolak halus + janji | (lihat per NPC) | `DECLINE_SOFT_PROMISE` |
| Tolak lugas | (lihat per NPC) | `DECLINE_BLUNT` |
| Iyakan, lalu batalkan | (lihat per NPC) | `DECLINE_PUBLIC_YES` |
| Tidak dibalas | `[Tidak membalas]` | `DECLINE_SILENT` |

"Iyakan, lalu batalkan" adalah bentuk ajakan dari Q11 "mengiyakan dulu di depan umum, lalu membahas secara
privat": Devano mengiyakan, lalu satu blok kemudian mengirim pembatalan. Narasinya berupa dua pesan.

### 1410 — Edelweiss

**Ajakan, pita Teman**
1. EDELWEISS (Tongxin): "Aku lagi di toko boba deket gerbang timur. Mau nggak? Yang pertama aku traktir, yang kedua kamu."
2. EDELWEISS (Tongxin): "Devano, kamu udah makan siang belum? Kantin lantai dua ada menu baru. Temenin aku nyobain dong."

**Ajakan, pita Akrab**
1. EDELWEISS (Tongxin): "Turun. Sekarang. Aku udah pesenin brown sugar buat kamu. Kalau nggak dateng, aku minum dua-duanya."
2. EDELWEISS (Tongxin): "Aku butuh orang buat dengerin aku ngeluh soal tugas. Bayarannya milk tea. Lima menit lagi di depan perpus."

| Opsi | Teks Devano | Reaksi Edelweiss |
|---|---|---|
| Terima | "Otw." | "Yay! Cepetan, esnya keburu cair." |
| Tolak halus + janji | "Siang ini ada tugas. Minggu ini kita ke sana ya, aku yang traktir." | "Oke! Janji ya. Aku catet." (stiker kelingking) |
| Tolak lugas | "Nggak dulu." | "...oh. Oke." |
| Iyakan, lalu batalkan | "Boleh, bentar ya." → *(satu blok kemudian)* "Eh maaf, nggak jadi, ada urusan." | "Lho. Ya udah deh." |
| Tidak dibalas | — | *(satu jam kemudian)* "Devano?" |
| Aktivitas batal | — | "Nggak apa-apa, istirahat aja. Lain kali." |

### 1411 — Yang Mei

Bahasa Inggrisnya rapi dan formal. Di pita Akrab, sisi jahilnya mulai terlihat, tapi kalimatnya tetap rapi.

**Ajakan, pita Teman**
1. YANG MEI (Tongxin): "Good afternoon, Devano. Edelweiss and I will play badminton at the north gym tonight. We need a fourth player. Would you like to join us?"
2. YANG MEI (Tongxin): "Hello. I am going running at the track at seven tonight. It is good for the mind before exams. You are welcome to come."

**Ajakan, pita Akrab**
1. YANG MEI (Tongxin): "Badminton again tonight? I promise I will not aim at your face this time. Probably."
2. YANG MEI (Tongxin): "Seven o'clock, the track. If you are late, you run one extra lap. Those are the rules. I made them just now."

| Opsi | Teks Devano | Reaksi Yang Mei |
|---|---|---|
| Terima | "I'm in. See you tonight." | "Wonderful. Please wear proper shoes." |
| Tolak halus + janji | "I have an assignment tonight. Next week, I promise." | "Of course. Next week, then. I will remember." |
| Tolak lugas | "Not tonight, sorry." | "I understand. Have a good evening." |
| Iyakan, lalu batalkan | "Sure, I'll come." → *(satu blok kemudian)* "Sorry, something came up. I can't make it." | "Oh. It is alright. Perhaps another time." |
| Tidak dibalas | — | *(tidak ada pesan lanjutan; status "dibaca" tetap terlihat di sisinya)* |
| Aktivitas batal | — | "Please rest well. The court will still be there." |

### 1412 — Li Haoran

Bahasa Inggris santai, huruf kecil, singkatan. Dia tidak pernah menunjukkan kecewa secara langsung (people pleaser).

**Ajakan, pita Teman**
1. HAORAN (Tongxin): "yo, 5v5 tonight? we're one short. Golden Arena. u play?"
2. HAORAN (Tongxin): "lab crew is doing a game night at 8. no skill required, i'm proof"

**Ajakan, pita Akrab**
1. HAORAN (Tongxin): "squad needs u tonight. bring snacks (that's a joke) (unless?)"
2. HAORAN (Tongxin): "tonight. 8pm. i saved u the support role bc u're the only one who actually listens to calls"

**[JIKA flag `d8_hr_tawaran_kopi` dan janji kopi masih aktif]** tambahkan satu baris setelah ajakan:
> HAORAN (Tongxin): "also u still owe me an iced americano. large. not that i'm counting. (i'm counting)"

| Opsi | Teks Devano | Reaksi Haoran |
|---|---|---|
| Terima | "I'm in." | "LET'S GO. i'll send the room code at 8" |
| Tolak halus + janji | "Got an assignment tonight. Next week for sure." | "bet. next week, holding u to it" |
| Tolak lugas | "Not tonight." | "all good man" |
| Iyakan, lalu batalkan | "Sure." → *(satu blok kemudian)* "Sorry man, can't make it tonight." | "np np" |
| Tidak dibalas | — | *(dua jam kemudian)* "👀" |
| Aktivitas batal | — | "no worries, rest up. we'll carry. badly. but we'll carry" |

`efek (semua NPC): Terima → aktivitas katalog sesuai tabel. Opsi tolak → Δ Guanxi, loneliness, dan janji dari
response_code (03 bagian E). Tidak ada angka di opsi.`

---

## 1420–1422 — PENANDA KALENDER

Setiap pengali kalender (Q6) mendapat satu pembuka yang terlihat pemain, dengan alasan yang sama seperti
EV-02a: pengali yang bekerja diam-diam di belakang angka tidak terasa sebagai "minggu ujian" atau "musim
dingin". Tidak ada pilihan dan tidak ada efek stat. Efeknya ada di pengali yang sudah berjalan.

| Event | Trigger | Prioritas / ulang | Aksi |
|---|---|---|---|
| 1420 Minggu UTS | `BLOCK_START` Pagi, `DAY == @cal_uts_start` | 66 / `ONCE` | `on_start: HUD_STATUS:UTS:on`; badge dimatikan di akhir hari `@cal_uts_end` |
| 1421 Musim dingin | `BLOCK_START` Pagi, `DAY == @cal_winter_start` | 66 / `ONCE` | `on_start: HUD_STATUS:WINTER:on` (tetap menyala sampai hari 60) |
| 1422 Minggu UAS | `BLOCK_START` Pagi, `DAY == @cal_uas_start` | 66 / `ONCE` | `on_start: HUD_STATUS:UAS:on` (tetap menyala sampai hari 60) |

Tooltip badge (teks UI):
- UTS: `Minggu UTS. Biaya Mental aktivitas akademik ×(1 + cal_uts_pct).`
- Musim dingin: `Musim dingin. Biaya Fisik semua aktivitas ×(1 + cal_winter_pct).`
- UAS: `Minggu UAS. Biaya Mental aktivitas akademik ×(1 + cal_uas_pct).`

Tampilkan angka pengali hasil hitungan config (mis. ×1,31), bukan rumusnya.

### 1420 — Minggu UTS

Grup kelas tidak seramai biasanya. Hanya satu pesan yang di-pin pagi ini: jadwal ujian dalam bentuk tabel, nama mata kuliah, tanggal, nomor ruangan.

Di perpustakaan, kursi di dekat stopkontak sudah terisi sebelum jam delapan. Tas-tas diletakkan di kursi kosong sebagai tanda. Pemiliknya entah di mana.

Aku menemukan satu kursi di ujung, di bawah lampu yang berkedip setiap beberapa menit, dan membuka catatan minggu pertama. Tulisanku sendiri di halaman awal terlihat seperti tulisan orang lain.

### 1421 — Musim Dingin

Angin dari arah laut berubah dalam satu malam.

Pagi ini napasku terlihat waktu keluar asrama. Mahasiswa lain sudah memakai jaket tebal yang entah kapan mereka keluarkan. Aku masih memakai jaket yang kubawa dari Indonesia, yang kupikir sudah tebal.

Radiator di kamar asrama masih dingin waktu kusentuh. Kata papan pengumuman di lantai satu, pemanas baru menyala pertengahan bulan.

**[JIKA GX:104 ≥ @companion_min_guanxi]**
> EDELWEISS (Tongxin): "Udah liat ramalan cuaca? Pake dua lapis. Serius. Tahun pertamaku aku cuma pake satu, terus seminggu flu."

### 1422 — Minggu UAS

Lampu perpustakaan sudah menyala waktu aku datang, padahal langit di luar masih gelap.

Di meja panjang lantai tiga, catatan orang-orang bertumpuk lebih tinggi daripada minggu UTS. Seseorang tertidur dengan kepala di atas lengan, pulpen masih di tangan.

**[JIKA `DONE:1130`]**
> Di meja seberang, Haoran melambai kecil tanpa mengangkat kepala dari laptopnya. Gelas kopinya ada tiga, dan dua di antaranya kosong.

**[JIKA GX:104 ≥ @companion_min_guanxi]**
> Di meja sebelahnya, Edelweiss sedang menggarisbawahi buku dengan tiga warna stabilo berbeda. Dia tidak melihatku. Dia tidak melihat apa pun selain halaman di depannya.

Ujian pertama hari ini.

---

## LAMPIRAN A — DAFTAR FLAG DAN RESPONSE CODE BARU

| Event | Flag |
|---|---|
| 1401 | `e1401_bantah_grup` · `e1401_iyakan_privat` · `e1401_diam_perbaiki` · `e1401_lewat_haoran` |
| 1410–1412 | Tidak ada flag cerita. Riwayat pilihan tercatat di `tbl_event_log` dan `tbl_promises` |
| 1420–1422 | — |

**`response_code` baru:** `GROUP_ARGUE_PUBLIC`. Dihitung `EtiquetteRules` dari `wechat_group_argue_pct`
dengan rumus Q10 yang sama (`−round(10 × pct)`). Kunci sudah ada di config; yang baru hanya pemetaan kodenya.

**Flag dari event lain yang dibaca:** `DONE:1130`, `d8_hr_tawaran_kopi`.

## LAMPIRAN B — EFEK EVENT

| Event | Opsi | Efek |
|---|---|---|
| 1401 | A | `GROUP_ARGUE_PUBLIC` ke 101; Guanxi Haoran −2 |
| 1401 | B | `DECLINE_PUBLIC_YES` ke 101 + penyusun pesan Tongxin |
| 1401 | C | — |
| 1401 | D | `DECLINE_SILENT` ke 101; Guanxi Haoran +2; DS Haoran direset |
| 1410–1412 | Terima | Aktivitas katalog (SO-01 / SO-06 / SO-05), dan satu janji ditepati saat aktivitasnya dijalani (25 Des 2026) |
| 1410–1412 | Tolak | Dari `response_code` |
| 1420–1422 | — | Badge HUD saja |

## LAMPIRAN C — CATATAN BUDAYA DAN DATA

| Elemen | Klaim | Perlu dicek |
|---|---|---|
| GB/T 7714 | Standar nasional Tiongkok untuk format daftar pustaka, umum dipakai di tugas kuliah | Apakah jurusan IT kampus ini memakai GB/T 7714 atau gaya lain |
| Koreksi dosen di grup | Dosen menyebut beberapa nama sekaligus, bukan satu nama, untuk mengurangi rasa malu | Konfirmasi |
| Template tahun lalu di pin grup | Kejadian yang umum di grup kelas | — |
| Jawaban 收到 | Cara standar membalas pengumuman dosen di grup | Konfirmasi |
| Q10 hanya 37,5% | 62,5% responden **tidak** memilih "membantah di grup" sebagai tabu. Event tetap memberi penalti karena tabu itu dicatat sepertiga lebih responden; sebutkan angka ini apa adanya di laporan | — |
| Golden Arena | Game MOBA populer yang disebut responden di Q12 (nama diganti fiksi) | — |
| Badminton / lari malam | Olahraga malam umum di kampus Tiongkok | — |
| Pemanas menyala pertengahan bulan | Pemanas kota Canghai (fiksi) mengikuti jadwal kota rujukan: menyala 16 November. Di kalender gim, hari 50 jatuh pada 2 November, jadi radiator masih dingin | Konfirmasi apakah asrama kampus rujukan mengikuti jadwal kota |
| "Musim dingin" di hari 50 | Responden menulis "pergantian cuaca / musim dingin ekstrem". Awal November di kota rujukan baru mulai dingin, belum ekstrem. Naskah menggambarkannya sebagai pergantian cuaca | Sebut sebagai penyederhanaan di laporan |

## LAMPIRAN D — KASUS UJI (BVA)

| No | Input | Hasil yang diharapkan |
|---|---|---|
| 1 | Hari 10 Malam, `DONE:1130 = 0` | 1401 tidak terpicu |
| 2 | Hari 10 Malam, `DONE:1130 = 1` | 1401 terpicu |
| 3 | 1401 opsi A | Δ GX 101 = −round(10 × wechat_group_argue_pct); GX 102 −2 |
| 4 | 1401 opsi B, kirim "sekarang" | Penalti chat larut malam ikut dihitung |
| 5 | 1410, GX:104 = @companion_min_guanxi − 1 | Tidak terpicu |
| 6 | 1410, GX:104 = @companion_min_guanxi, LN:104 = @ln_stop_invite | Tidak terpicu (Q13) |
| 7 | 1410 terpicu Hari 9, lalu dicek Hari 15 vs Hari 16 | Tidak terpicu vs terpicu (cooldown 7) |
| 8 | 1410, pemicu ke-1 vs ke-2 | Teks ajakan varian 1 vs varian 2 |
| 9 | 1411 diterima, pemain Sakit di Malam | Aktivitas batal tanpa penalti; baris "Please rest well" |
| 10 | 1412 dengan janji kopi aktif | Baris "u still owe me" muncul |
| 11 | Hari @cal_uts_start Pagi | 1420 terpicu, badge UTS menyala |
| 12 | Hari @cal_uts_end + 1 | Badge UTS mati |
