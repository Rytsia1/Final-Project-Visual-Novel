# EVENT 1440–1441 — 调休: KULIAH DI HARI LIBUR (Hari 7 dan Hari 27)

**Konvensi naskah** sama dengan `day4_dua_wajah_v2.md`. Gerbang dan angka memakai nama kunci config.

**Jenis event:** event terjadwal tersembunyi. Tanggalnya pasti dan sama di setiap permainan, tapi kalender
gim tidak menandainya. HUD tetap menampilkan "Minggu" / "Sabtu". Yang menentukan hasilnya adalah hal yang
sudah dilakukan pemain sebelumnya: membaca grup kelas, punya teman yang memberi tahu, atau bisa menerjemahkan.

**Dasar tanggal:** Pengumuman Kantor Dewan Negara tentang hari libur 2026 (4 Nov 2025): Hari Nasional libur
1–7 Oktober, dengan **Minggu 20 September** dan **Sabtu 10 Oktober** sebagai hari masuk pengganti. Dengan Hari 1
= Senin 14 September 2026, keduanya jatuh di **Hari 7** dan **Hari 27**.

**Dasar data survei:** Q13: 34% responden menyebut "sering ketinggalan informasi penting terkait tugas, lab,
atau info kampus". Q9: 44% kesulitan memahami penjelasan cepat dosen. Q14: 69% menganggap penguasaan aplikasi
lokal sebagai persiapan terpenting kedua.

---

## 0. Prasyarat teknis: kalender hari

Sekarang `GameManager.IsWorkday()` memakai rumus `(currentDay − 1) % 7 < 5`. Rumus itu tidak bisa menyatakan
hari libur nasional atau hari masuk pengganti. Ganti dengan tabel data konten (tanpa tabel save):

```sql
CREATE TABLE IF NOT EXISTS tbl_calendar_days (
  day INTEGER PRIMARY KEY,          -- 1..60
  date TEXT NOT NULL,               -- '2026-09-14'
  weekday TEXT NOT NULL,            -- 'Senin'..'Minggu' (yang tampil di HUD)
  is_workday INTEGER NOT NULL,      -- 1 = ada kuliah wajib Pagi (AK-01)
  day_kind TEXT NOT NULL,           -- 'normal' | 'libur_nasional' | 'masuk_pengganti'
  note TEXT                         -- tidak ditampilkan ke pemain
);
```

Seed `Scripts/Editor/Seeds/calendar_days_v1.sql`. Semua hari mengikuti rumus lama, **kecuali**:

| Hari | Tanggal | HUD | `is_workday` | `day_kind` | Catatan |
|---|---|---|---|---|---|
| 7 | 2026-09-20 | Minggu | 1 | masuk_pengganti | Ganti libur Hari Nasional |
| 12 | 2026-09-25 | Jumat | 0 | libur_nasional | Zhongqiu, libur 25–27 Sep (13–14 memang akhir pekan) |
| 18–22 | 2026-10-01 … 05 | Kamis … Senin | 0 | libur_nasional | Hari Nasional (hari kerja yang jadi libur: 18, 19, 22) |
| 23–24 | 2026-10-06 … 07 | Selasa, Rabu | 0 | libur_nasional | Hari Nasional |
| 27 | 2026-10-10 | Sabtu | 1 | masuk_pengganti | Ganti libur Hari Nasional |

`IsWorkday()` membaca `is_workday`. Hari di luar tabel → rumus lama + warning. Logika murni C# (mis.
`CalendarDays.IsWorkday(day)`) dipakai bersama `GameManager`, `ActivityRules`, `EventManager`
(`day_type`), dan `HeadlessSimulationRunner`.

**Kenapa libur Hari Nasional ikut masuk tabel:** kedua hari masuk pengganti itu ada **karena** libur 1–7
Oktober. Kalau gim memakai hari masuk pengganti tanpa liburnya, Devano kuliah di hari Minggu tanpa alasan, dan
penguji yang tahu kalender Tiongkok akan menanyakannya. Isi cerita untuk minggu libur itu (kampus kosong) belum
ditulis; untuk sekarang hari-hari itu cukup tanpa kuliah wajib.

**Dampak yang wajib diperiksa agent:**
- Event lama 107 (evaluasi mingguan, Hari 7 Siang) memakai `day_type = 'Weekend'`. Hari 7 sekarang hari kerja,
  jadi ubah ke `'Any'`. Kalau tidak, event 107 tidak akan pernah jalan.
- Minggu UTS di config mulai Hari 24 (`cal_uts_start`), yang sekarang hari libur terakhir. **Diputuskan
  menjadi 25** (keputusan T1; rincian di `ev145x_libur_nasional.md` bagian 0.3).
- Enam hari kerja hilang (12, 18, 19, 22, 23, 24) dan dua hari libur menjadi hari kerja (7, 27). Hitungan
  bersih: dari 44 hari kerja menjadi 40. Jalankan ulang balancing 60 hari dan laporkan perubahan target `05`.
- SO-07 Outing (`day_type Weekend`) tidak tersedia di Hari 7 dan 27, dan tersedia di hari libur nasional bila
  `day_type` dibaca sebagai "bukan hari kerja". Default: hari libur nasional dianggap akhir pekan untuk
  aktivitas.

---

## Pengetahuan pemain (gerbang bersama)

Event di file ini dan di `ev143x_zhongqiu.md` memakai satu syarat yang sama: apakah Devano tahu pengumuman
di grup kelas.

`TAHU_INFO_GRUP` = `LP >= @lp_tier1 || AL >= 1 || FLAG:tx_cek_grup || GX:104 >= @companion_min_guanxi`

Artinya Devano tahu kalau dia bisa membaca hanzi pengumumannya, bisa memakai fitur terjemahan Tongxin, sudah
terbiasa memeriksa grup (pelajaran dari Hari 7), atau cukup dekat dengan Edelweiss sampai Edelweiss
memberi tahu. Simpan sebagai kunci ekspresi bernama di config atau konstanta evaluator, supaya tidak ditulis
ulang di setiap node.

---

## 1440 — HARI 7: MINGGU YANG BUKAN MINGGU

| Field | Nilai |
|---|---|
| Trigger | `BLOCK_START` Pagi, `DAY == 7` |
| Prioritas / ulang | 93 / `ONCE` (sebelum kuliah wajib Pagi dijalankan) |
| Lokasi | Kamar asrama |
| Node | 15650–15699 |
| Catatan | Masih minggu culture shock (pengali ×1,47). EV-02h tetap menutup hari ini di akhir Malam |

### CABANG A — [JIKA TAHU_INFO_GRUP]

**[JIKA GX:104 ≥ @companion_min_guanxi, dan bukan LP ≥ @lp_tier1]**
> Pesan Edelweiss dari semalam masih di layar kunci: *Besok Minggu masuk ya!! 调休. Jangan bangun siang.*

**[SELAIN ITU]**
> Pengumuman di grup kelas dua hari lalu: 9月20日（周日）正常上课. Tanggal 20, hari Minggu, kuliah seperti biasa. Waktu pertama membacanya, kupikir aku salah menerjemahkan.

Aku berangkat jam tujuh empat puluh. Jalan ke gedung kuliah sama ramainya dengan hari Senin. Toko-toko di luar gerbang buka seperti biasa. Hanya kalender di ponselku yang masih mewarnai hari ini dengan merah.

`flag: tx7_tahu`
*(Event selesai. Kuliah wajib Pagi berjalan normal.)*

### CABANG B — [JIKA bukan TAHU_INFO_GRUP]

Aku bangun karena matahari, bukan alarm. Hari Minggu. Alarm memang tidak kupasang.

Ponselku penuh notifikasi. Grup kelas: 34 pesan baru. Yang paling atas, dari nomor yang tidak kukenal, dikirim jam delapan lewat lima:

TEMAN SEKELAS (grup): "老师点名了，没来的同学请说明情况。" *(Lǎoshī diǎnmíng le, méi lái de tóngxué qǐng shuōmíng qíngkuàng. — "Dosen sudah absen. Yang tidak datang, tolong beri penjelasan.")*

Aku menggulir ke atas sampai menemukan pesan dua hari lalu. 9月20日（周日）正常上课. Aplikasi terjemahan menerjemahkannya dengan jelas: *20 September (Minggu) kuliah seperti biasa.*

Jam di layar: 09.40. Kuliahnya mulai jam delapan.

### ▸ PILIHAN 1 — Jam 09.40

**A. [Lari ke kelas]**
> Aku sampai di pintu kelas dengan napas terputus-putus, kaus yang kupakai tidur masih di balik jaket. Xiang Bai berhenti bicara. Dia melihat jam di dinding, lalu melihatku, lalu menunjuk kursi kosong di barisan paling belakang dengan dagunya. Dia melanjutkan kalimatnya dari kata yang tadi terputus.
> `flag: tx7_terlambat`
> `efek: APPLY_ACTIVITY AK-01 varian terlambat (biaya normal; gain AT × @late_class_gain_mult; Guanxi Xiang Bai @late_class_gx_penalty)`

**B. [Kirim pesan izin ke Xiang Bai]**
> *(→ Penyusun pesan Tongxin, sama dengan IZ-01. Isi alasan: tidak tahu ada kuliah pengganti.)*
>
> **[JIKA pesan lolos semua cek etika]**
> > XIANG BAI (Tongxin): "调休。以后注意看群通知。" *(Tiáoxiū. Yǐhòu zhùyì kàn qún tōngzhī. — "Hari masuk pengganti. Lain kali perhatikan pengumuman di grup.")*
>
> **[JIKA ada pelanggaran etika]**
> > XIANG BAI (Tongxin): "知道了。" *(Zhīdào le. — "Baik.")*
>
> Aku mencari 调休 di aplikasi terjemahan. *Penyesuaian hari kerja dan libur.* Lalu artikel panjang soal libur Hari Nasional yang kubaca sampai habis.
> `flag: tx7_izin`
> `efek: APPLY_ACTIVITY IZ-01 (penyusun pesan; tanpa gain AT)`

**C. [Tidak masuk, tidak memberi kabar]**
> Kuliahnya tinggal satu jam. Aku menaruh ponsel dan menatap langit-langit. Notifikasi grup masih masuk satu per satu.
> `flag: tx7_bolos`
> `efek: APPLY_ACTIVITY IZ-03 Bolos Tanpa Izin (aturan yang sudah ada)`

### ⤷ GABUNG

### ▸ PILIHAN 2 — Grup Kelas

Siangnya, aku membuka grup kelas lagi. Pengumuman soal hari Minggu itu ada di sana sejak dua hari lalu, di antara stiker dan foto makanan.

**A. [Pin grup kelas dan nyalakan notifikasinya]**
> Aku menyematkan grup kelas di urutan paling atas dan mematikan mode senyap. Ponselku akan lebih berisik mulai sekarang.
> `flag: tx_cek_grup`

**B. [Biarkan]**
> Grupnya terlalu ramai. Kalau semua notifikasi dinyalakan, ponselku tidak akan berhenti bergetar.
> `flag: tx7_biarkan`

### ⤷ GABUNG

---

## 1441 — HARI 27: SABTU YANG BUKAN SABTU

| Field | Nilai |
|---|---|
| Trigger | `BLOCK_START` Pagi, `DAY == 27` |
| Prioritas / ulang | 93 / `ONCE` |
| Lokasi | Kamar asrama |
| Node | 15700–15749 |
| Catatan | Jatuh di minggu UTS. Pengali UTS berlaku untuk biaya akademik |

Ini ujian dari Hari 7. Gerbangnya `TAHU_INFO_GRUP` yang sama, ditambah satu sumber: kalau Devano sudah
mengalami Hari 7 dengan cara yang membuatnya belajar.

`TAHU_HARI_27` = `TAHU_INFO_GRUP || FLAG:tx7_izin || FLAG:lb18_baca`

`tx7_izin` ikut dihitung karena di cabang itu Devano mencari arti 调休 dan membaca soal libur Hari Nasional
sampai habis. `lb18_baca` ikut dihitung karena pengumuman libur Hari 18 (event 1450 di
`ev145x_libur_nasional.md`) memuat juga kuliah Sabtu 10 Oktober; yang menerjemahkannya sampai habis sudah tahu. `tx7_terlambat` dan `tx7_bolos` tidak otomatis dihitung. Pemain yang memilih P2-B
("biarkan") di Hari 7 bisa kena lagi.

### CABANG A — [JIKA TAHU_HARI_27]

**[JIKA flag `tx7_terlambat` atau `tx7_bolos` atau `tx7_izin`]**
> Sabtu, tanggal 10. Kali ini alarmku sudah menyala sejak semalam. Pengumumannya sudah kubaca di pagi pertama libur, lalu kubaca sekali lagi hari Jumat, untuk jaga-jaga.

**[JIKA flag `tx7_tahu`]**
> Sabtu, tanggal 10. Hari masuk kedua. Yang ini tidak mengejutkan lagi.

**[JIKA `DONE:1130`]**
> Di tangga gedung kuliah, Haoran berjalan di depanku dengan gelas kopi di tangan dan mata setengah tertutup. Dia menoleh, mengangkat gelasnya sedikit.
> HAORAN: "Saturday class. Welcome to 调休. Nobody likes it. Not even the teachers."

`flag: tx27_tahu`
*(Event selesai. Kuliah wajib Pagi berjalan normal.)*

### CABANG B — [JIKA bukan TAHU_HARI_27]

Aku bangun jam sembilan. Sabtu, minggu UTS, dan aku sudah merencanakan belajar seharian di perpustakaan.

Grup kelas: 51 pesan baru.

Butuh beberapa detik sampai aku sadar. Ini bukan pertama kalinya.

Pilihan dan efek **sama dengan P1 Hari 7** (A lari ke kelas / B izin lewat Tongxin / C tidak masuk), dengan
teks berikut:

| Opsi | Teks pengganti |
|---|---|
| A | Xiang Bai tidak berhenti bicara kali ini. Dia hanya melihat jam di dinding, lalu kembali ke papan tulis. Itu lebih buruk. |
| B | Balasan Xiang Bai satu kata: "知道了。" *(Zhīdào le. — "Baik.")* Tidak ada penjelasan soal 调休 kali ini. |
| C | (sama dengan Hari 7) |

Flag: `tx27_terlambat` · `tx27_izin` · `tx27_bolos`. Tanpa P2. Pelajarannya sudah ditawarkan di Hari 7.

---

## LAMPIRAN A — DAFTAR FLAG

| Event | Flag |
|---|---|
| 1440 | `tx7_tahu` · `tx7_terlambat` · `tx7_izin` · `tx7_bolos` · `tx_cek_grup` · `tx7_biarkan` |
| 1441 | `tx27_tahu` · `tx27_terlambat` · `tx27_izin` · `tx27_bolos` |
| dibaca dari 1450 | `lb18_baca` (lihat `TAHU_HARI_27`) |

`tx_cek_grup` juga dibaca oleh `ev143x_zhongqiu.md` lewat `TAHU_INFO_GRUP`.

## LAMPIRAN B — KUNCI CONFIG BARU

| Kunci | Nilai | Sumber |
|---|---|---|
| `late_class_gain_mult` | 0.5 | Desain, bukan survei: datang di separuh kuliah, dapat separuh materi |
| `late_class_gx_penalty` | −3 | Desain, bukan survei. Dasar karakter: Xiang Bai membenci keterlambatan tanpa alasan (lembar karakter) |

Tandai keduanya `is_survey_derived = 0` di kolom `source` supaya tidak ikut invarian survei.

## LAMPIRAN C — EFEK

| Event | Opsi | Efek |
|---|---|---|
| 1440 / 1441 | Cabang A (tahu) | — (AK-01 normal) |
| 1440 / 1441 | B-A Lari | AK-01, gain AT × 0,5, Guanxi Xiang Bai −3 |
| 1440 / 1441 | B-B Izin | IZ-01 lewat penyusun pesan (Q10) |
| 1440 / 1441 | B-C Tidak masuk | IZ-03 (AT −5, Guanxi Xiang Bai −10, rumor +5; aturan yang sudah ada) |
| 1440 | P2 | Flag saja |

## LAMPIRAN D — CATATAN BUDAYA DAN DATA

| Elemen | Klaim | Perlu dicek |
|---|---|---|
| 调休 | Hari libur nasional digabung dengan akhir pekan, lalu "dibayar" dengan masuk di hari Sabtu/Minggu. Tanggal 2026 dari pengumuman resmi | — |
| Jadwal kuliah di hari pengganti | Naskah memakai kuliah Xiang Bai seperti hari Senin. Kampus biasanya mengumumkan jadwal hari mana yang dipakai | Bagaimana kampus rujukan mengumumkannya, dan apakah lewat grup kelas |
| Absen oleh dosen dan permintaan penjelasan di grup | Umum di kelas Tiongkok | Konfirmasi |
| Toko di luar kampus tetap buka hari Minggu | Wajar, toko memang buka hari Minggu; dipakai hanya sebagai suasana | — |

## LAMPIRAN E — KASUS UJI (BVA)

| No | Input | Hasil yang diharapkan |
|---|---|---|
| 1 | `IsWorkday(7)`, `IsWorkday(27)` | true |
| 2 | `IsWorkday(12)`, `IsWorkday(18)`, `IsWorkday(24)` | false |
| 3 | Event 107 di Hari 7 | Tetap terpicu (`day_type` sudah `Any`) |
| 4 | Hari 7, LP = @lp_tier1 − 1, AL 0, GX:104 = @companion_min_guanxi − 1 | Cabang B |
| 5 | Sama, tapi LP = @lp_tier1 | Cabang A, varian pengumuman |
| 6 | Sama, tapi GX:104 = @companion_min_guanxi | Cabang A, varian pesan Edelweiss |
| 7 | Hari 7 cabang B, opsi A | AT naik setengah dari gain AK-01; Guanxi 101 −3 |
| 8 | Hari 7 P2-A, lalu Hari 27 dengan LP rendah | Hari 27 cabang A |
| 9 | Hari 7 opsi B (izin) + P2-B, lalu Hari 27 dengan LP rendah | Hari 27 cabang A (lewat `tx7_izin`) |
| 10 | Hari 7 opsi A + P2-B, lalu Hari 27 dengan LP rendah | Hari 27 cabang B |
| 10b | Sama seperti 10, tapi `lb18_baca` ada | Hari 27 cabang A |
| 11 | Simulasi 60 hari, semua arketipe | Jumlah hari kerja 40; target `05` dilaporkan ulang |

## LAMPIRAN F — KEPUTUSAN DIO

| # | Hal | Default |
|---|---|---|
| T1 | Minggu UTS mulai Hari 24 yang sekarang libur | **Diputuskan: geser ke `cal_uts_start = 25`** (lihat `ev145x_libur_nasional.md` bagian 0.3 dan keputusan L1) |
| T2 | Isi cerita minggu libur Hari Nasional (Hari 18–24) | **Sudah ditulis**: `events/ev145x_libur_nasional.md` (event 1450–1455) |
| T3 | Hari libur nasional dianggap akhir pekan untuk aktivitas (SO-07, AK-05, PU-03) | Ya |
