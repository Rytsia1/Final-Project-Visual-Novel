# Laporan Playtest: Under the Same Sky

Tanggal 24 Desember 2026 · Unity 6000.3.16f1 · branch `feat/ms5b-epilog` (786453c) · Play Mode di Editor

## Pembaruan: B1–B11, T1–T4, dan T7–T10 sudah diperbaiki

| Bug | Sekarang | Hasil uji ulang di Play Mode |
|---|---|---|
| B1 | Memuat simpanan menghapus penanda "Cerita Baru" yang tertinggal dan menganggap prolog selesai. Berlaku juga untuk simpanan lama. | Simpanan Hari 12 tanpa flag prolog, dengan penanda tertinggal: langsung lanjut di Hari 12 Pagi |
| B2 | Hari baru berganti setelah dialog status malam ditutup | Homesick tampil di H1 Malam (dulu H2 Siang), lalu H2 Pagi berjalan normal |
| B3 | Waktu baru maju setelah dialog Makan Bersama ditutup. Dialog gagal cadangan (dipakai bila event gagalnya tidak terpicu) ikut diamankan. | 14 dari 14 kali tampil di blok yang benar, Siang maupun Malam |
| T1 | Kartu tugas pindah ke celah di kiri panel aktivitas, rata bawah, dan digambar di belakang popup, Ponsel, serta Relasi | Tidak menutupi panel, tooltip, atau toast pada 16:9, 16:10, dan 2,04:1, juga dengan judul terpanjang (gambar 09) |
| T2 | Teks panjang mengecil otomatis sampai muat; teks biasa tetap 38 | Semua 3.153 teks dialog diukur di Play Mode 16:9: 56 mengecil (terkecil 29), 0 keluar kotak (gambar 10) |
| T3 | `*teks*` ditampilkan sebagai huruf miring di kotak dialog dan Riwayat; naskah di database tidak diubah | Tidak ada bintang tersisa di 3.153 teks |
| T4 | Judul event, alasan aktivitas terkunci, dan penjelasan status tampil tanpa kode; tujuh baris dialog dirapikan di database (1002, 1003, 1004, 3001, 10304, 10703, 16531) | Semua judul event diperiksa lewat tes; notifikasi dan daftar aktivitas dilihat di Play Mode (gambar 11) |
| T7 | Status yang banyak turun baris dan panel ikut memanjang | Diuji dengan tujuh status sekaligus (gambar 12) |
| T8 | Lebar notifikasi dibatasi agar tidak melewati panel aktivitas; pesan panjang turun baris | Berjarak 24 piksel dari panel pada 16:9 (gambar 12) |
| T9 | Huruf ǎ, ǐ, ǒ, ǔ, ǚ diambil dari LiberationSans, bukan MS Gothic yang lebarnya dua kali lipat; teks tombol pilihan boleh mengecil sampai 15 | Pinyin rapat (gambar 13); 515 tombol pilihan diukur, 0 keluar tombol |
| T10 | 37 baris dialog diberi latar sesuai lokasinya, dicatat di `background_textures_v1.sql` | 36 titik latar dicek di Play Mode (gambar 14). Loket izin dan pos paket memakai lobi asrama karena belum punya gambar sendiri. Tiga dialog ujian (17100, 17196, 17240) yang tampil di jalan kampus kini di ruang kelas |
| B4 | Keenam belas dialog Makan Bersama kini berlatar kantin; sebelumnya latar lab, studio, atau ruang dosen menimpa latar kantin. Enam dialog dan tiga jawaban ditulis ulang, dicatat di `dialog_makan_bersama_v1.sql` | Dicoba dengan Li Haoran dan Yang Mei di Play Mode (gambar 21). Tes baru `Playtest_B4` |
| B5 | Judul dan isi pesan mengikuti adegan dan penerimanya, termasuk balasan ke Edelweiss dan Yang Mei; kotak pratinjau diperbesar | 8 adegan diukur siang dan malam di Play Mode, 0 teks keluar kotak (gambar 15). Tes baru `Playtest_B5` |
| B6 | Notifikasi janji proyek menyebut aktivitas yang dihitung dan tenggat yang benar (H17, H53, H59) | Dicoba lewat pilihan aslinya di Play Mode (gambar 16). Tes baru `Playtest_B6` |
| B7 | Tekanan pertama pada Menu memperingatkan bahwa progres akan hilang; keluar hanya bila ditekan lagi dalam 4 detik. Klik ganda tidak langsung keluar | Dicoba di Play Mode (gambar 17) |
| B8 | Daftar tempat outing menampilkan biaya yang benar-benar dipotong. Menu tidak lagi menjanjikan Mental +30 dan Guanxi +10 untuk outing. Sapa Duluan menulis "hingga +5", dan daftar temannya menunjukkan hasil per orang | Outing ditulis Fisik −20, hasilnya 57 menjadi 37. Sapaan ke Li Haoran: 8 menjadi 13 bila sudah 5 hari, tetap 8 bila baru dihubungi (gambar 19, 20). Tes baru `Playtest_B8` |
| B9 | Latar kamar mengikuti blok waktu setiap kali simpanan dimuat | Simpanan Pagi dimuat saat Malam: latar kembali ke siang |
| B10 | Jeda ketik teks dipakai di dialog; baris efek suara disembunyikan sampai game punya efek suara; dialog "ambruk" yang selalu tertimpa dihapus karena event 2 dan 3 sudah memberi kabar; F8 hanya aktif di Editor; pintasan Editor 1, 2, D, dan Spasi kini harus bersama Shift; catatan pilihan tidak lagi muncul sebagai peringatan | Pengaturan, jeda teks, kabar burnout, serta Spasi dan Shift+Spasi dicoba di Play Mode. F8 dan catatan pilihan hanya diperiksa lewat kode |
| B11 | Akibat pilihan baru dicatat setelah Kirim; Batal mengembalikan pilihan seperti semula. Pesan ke teman tidak lagi mengurangi Guanxi, sesuai `03_MODIFIER_DAN_ATURAN.md` bagian D | Dicoba di Play Mode: Batal, Kirim, dan dua macam balasan ke Edelweiss (gambar 18). Tes baru `Playtest_B11` |

Tes EditMode terakhir, setelah B4, B8–B10, dan batas harian: 408 lulus, termasuk delapan tes baru (`Playtest_BatasHarianIkutSimpanan`, `Playtest_T3`, `Playtest_T4`, `Playtest_B4`, `Playtest_B5`, `Playtest_B6`, `Playtest_B8`, `Playtest_B11`). Permainan penuh tidak diulang setelah perubahan ini.

Dua permainan penuh tambahan (gaya "memaksakan diri" dan "seimbang") tamat di Hari 60 tanpa macet dan tanpa error. 400 tes EditMode lulus, termasuk tiga tes baru untuk B1, B2, dan B3 di `Fase7zStMs5bEpilogBvaTests.cs`. Tes dijalankan lewat runner NUnit buatanku di Editor yang terbuka, bukan lewat jendela Test Runner, karena SampleScene punya perubahan yang belum disimpan.

Dialog gagal lewat event (salah menu, paket tertahan) tampil benar 10 dari 10 kali, sama seperti sebelumnya. Jalur cadangannya tidak pernah terpicu, jadi belum terlihat berjalan di Play Mode. Yang tersisa dari laporan ini hanya T5, yang butuh gambar baru. Satu temuan baru saat menguji B8, yaitu batas harian (sekali sapa per orang, UR-02, UR-03) yang tidak mengikuti simpanan, juga sudah diperbaiki: catatannya kini tersimpan di setiap slot. Dicoba di Play Mode dengan simpan dan muat sungguhan. Nomor baris kode di bawah merujuk ke kode sebelum perbaikan.

## Ringkasan

Game bisa dimainkan dari menu utama sampai tamat dan kembali ke menu utama. Tiga putaran penuh Hari 0 sampai Hari 60 selesai tanpa macet, tanpa error, dan tanpa exception di Console.

Saat playtest ada tiga masalah yang sebaiknya dibereskan sebelum game dipakai untuk uji responden:

1. **Memuat simpanan bisa melempar pemain kembali ke Hari 1** (B1, sudah diperbaiki).
2. **Dialog hilang atau tertunda saat hari berganti** (B2 dan B3, sudah diperbaiki).
3. **Kartu "Tugas · Proyek Bimbingan" menutupi daftar aktivitas** sejak Hari 9 sampai tamat (T1, sudah diperbaiki).

## Cara pengujian

Sebagian besar permainan dijalankan oleh bot buatanku yang mengklik tombol UI yang sebenarnya, dan hanya bila tombol itu tidak tertutup elemen lain. Bot memilih aktivitas dan jawaban, lalu mencatat semua teks, stat, dan log. Menu, ponsel, simpan/muat, Relasi, Riwayat, Auto, Lewati, dan penyusun pesan kuuji satu per satu.

| Putaran | Gaya main | Layar | Hasil di Hari 60 | Blok Burnout |
|---|---|---|---|---|
| A | Seimbang, selalu opsi pertama | 2,04:1 | END_E2 Tamu yang Sopan (G=4, J=0, R=0) | 1 dari 96 |
| B | Memaksakan diri, selalu opsi terakhir | 1920×1080 | END_E3 Orang Asing (G=0, J=-2, R=2, rumor meledak) | 32 dari 133 |
| C | Acak | 1920×1080 | END_E2 Tamu yang Sopan (G=3, J=-3, R=0) | 7 dari 108 |

Ketiga putaran menampilkan 2.300 dari 3.785 node dialog (61%). Seluruh rangkaian ST-MS1 sampai ST-MS5 dan UTS muncul di ketiganya.

## Bug alur permainan

### B1. [Sudah diperbaiki · Kritis] Memuat simpanan memutar prolog, lalu kembali ke Hari 1

**Yang terjadi:** aku memuat simpanan Hari 12 Pagi, tetapi yang diputar adalah prolog. Setelah prolog selesai, kalender kembali ke Hari 1 sementara stat dan Guanxi tetap milik Hari 12.

**Cara mengulang:**
1. Punya simpanan, misalnya Hari 12.
2. Pilih *Cerita Baru*, lalu tutup game saat prolog masih berjalan.
3. Buka lagi, pilih *Muat Cerita*, lalu muat simpanan tadi.

Pada tesku, "tutup game" kulakukan dengan kembali ke scene menu utama lewat Editor. Penanda yang tertinggal di PlayerPrefs sama.

**Penyebab:** `IsNewGamePrologue` baru dihapus saat prolog tamat. `GameManager.Start()` (`GameManager.cs:128-134`) memeriksanya tanpa peduli bahwa pemain baru saja memuat simpanan.

**Kasus kedua:** dua simpanan milikmu sekarang (Simpan Cepat dan Slot 1, keduanya Hari 1 Siang) juga selalu memutar prolog, karena tidak menyimpan flag `prologue_completed`.

**Saran:** hapus `IsNewGamePrologue` saat *Muat* atau *Lanjutkan* berhasil. Untuk simpanan lama, anggap prolog selesai bila data berasal dari slot.

Bukti: `playtest_2026-12-24/01_muat_hari12_jadi_prolog.png`

### B2. [Sudah diperbaiki · Tinggi] Dialog status di malam hari menimpa pagi berikutnya

**Yang terjadi:** bila Mental turun melewati ambang saat evaluasi malam, dialog Homesick atau Menarik Diri terbuka. Game tidak menunggu dialog itu selesai: hari sudah berganti dan Kuliah Teori sudah dijalankan di belakangnya. Pemain baru memegang kendali lagi di blok Siang.

**Bukti:** terlihat tiga kali, yaitu putaran A pada malam H1 dan H2, serta putaran B pada malam H1.

**Risiko:** selama dialog itu terbuka, pengecekan event Pagi dan Siang dilewati. Event satu hari seperti UTS (H30 Pagi), ST-MS3B (H35 Pagi), ST-MS3C (H36 Siang), atau ST-MS5A (H58 Pagi) bisa hilang. Ini kesimpulan dari membaca kode; pada tiga putaranku tidak ada event inti yang benar-benar hilang.

**Penyebab:** `ContinueEvaluasiAkhirHari` (`GameManager.cs:761-847`) memanggil `ModifyStats` di baris 786, lalu langsung lanjut ke `currentDay++` dan `MulaiHari()`.

### B3. [Sudah diperbaiki · Tinggi] Dialog "Makan Bersama" di blok Malam tertunda atau hilang

**Yang terjadi:** pada putaran A, makan bersama di Malam H8, H16, dan H24 tidak menampilkan dialog sama sekali, karena langsung tertimpa kejadian pagi. Pada H4 Malam, dialognya baru muncul di H5 Siang dengan latar kamar.

**Penyebab:** `ActivityExecutor.cs:537-540` memulai dialog, lalu langsung memanggil `finishActivity()` yang memajukan waktu. Milestone karakter memakai jalur yang sama, jadi bisa ikut tertimpa.

**Saran:** jalankan `finishActivity` setelah dialog selesai, seperti yang sudah dilakukan untuk event AFTER_ACTIVITY.

### B4. [Sedang, sudah diperbaiki] Isi dialog "Makan Bersama" tidak cocok dengan aktivitasnya

Saat diajak makan (Guanxi 31), Li Haoran muncul di lab dan berkata, "Tolong jangan sentuh kabel server di sudut lab itu ya" (node 1200). Yang Mei berkata studio seni sedang dibersihkan (node 1300).

### B5. [Sedang, sudah diperbaiki] Penyusun pesan ke Xiang Bai selalu bertema izin sakit

Judulnya selalu "Pesan Tongxin: izin sakit ke Laoshi" dan isinya "Mohon izin tidak dapat mengikuti kelas". Padahal di node 14573 dan 15322 ceritanya bukan soal sakit.

**Penyebab:** `EventActionRunner.cs:289` menganggap semua pesan sebagai izin kecuali diberi argumen `sapa`.

Bukti: `05_composer_izin_sakit.png`

### B6. [Sedang, sudah diperbaiki] Notifikasi janji Pemeriksaan II menyesatkan

Pada H45 muncul "Tepati dengan aktivitas sosial sebelum Hari 48". Yang dihitung sebenarnya blok kerja dengan tenggat H53. Di putaran A janji itu akhirnya diingkari.

### B7. [Sedang, sudah diperbaiki] Tombol Menu keluar tanpa konfirmasi

Sekali tekan langsung kembali ke menu utama, tanpa peringatan dan tanpa menyimpan. *Lanjutkan* hanya memuat slot terakhir, jadi progres sejak simpanan terakhir hilang (`HUDController.cs:574`).

### B8. [Sedang, sudah diperbaiki] Angka pratinjau tidak sesuai hasil

- **Outing:** daftar tempat menulis Fisik -10, tetapi yang terpotong 20.
- **Sapa Duluan:** ditulis Guanxi +5, padahal hasilnya bisa 0 bila orang itu baru dihubungi.

### B9. [Rendah, sudah diperbaiki] Latar tidak ikut berubah setelah memuat dari ponsel

Memuat simpanan Pagi saat sedang Malam tetap menampilkan kamar malam. Bukti: `06_pagi_latar_malam.png`

### B10. [Rendah, sudah diperbaiki] Lainnya

- Slider kecepatan teks dan volume SFX tersimpan, tetapi tidak dibaca kode mana pun di luar menu.
- Dialog "Devano ambruk" langsung ditimpa event Krisis Burnout, jadi tidak sempat terbaca.
- Tombol F8 (paksa evaluasi event) tidak dibatasi untuk Editor, jadi akan ikut aktif di build. Pintasan debug lain sudah dibatasi.
- Di Editor, Spasi saat tidak ada dialog melompati satu blok waktu. Hati-hati bila demo dilakukan dari Editor.
- Pilihan jawaban biasa dicatat sebagai Warning di Console, sehingga warning yang penting tenggelam.

### B11. [Sedang, sudah diperbaiki] Batal di penyusun pesan tidak membatalkan akibatnya

Ditemukan saat menguji B5. Akibat pilihan dicatat sebelum pesan terkirim. Di node 15666, memilih "Kirim pesan izin" lalu menekan Batal tetap menyetel `tx7_izin`, padahal pemain masih bisa memilih opsi lain.

Penilaian pesan ke teman juga masih memakai aturan untuk dosen: menyapa Edelweiss dengan 你 atau membalas malam itu juga mengurangi Guanxi.

## Masalah tampilan

| Kode | Tingkat | Masalah | Bukti |
|---|---|---|---|
| T1 | Tinggi, sudah diperbaiki | Kartu "Tugas · Proyek Bimbingan" menutupi baris teratas panel aktivitas, termasuk angka hasil dan biayanya. Berlangsung dari H9 sampai tamat. | 02, 03 |
| T2 | Sedang, sudah diperbaiki | Teks dialog lebih tinggi dari kotaknya. 12 node berisi lima baris atau lebih, sehingga menimpa Riwayat/Auto/Lewati dan keluar dari kotak: 16471, 16690, 16895, 16900, 16904, 16910, 16930, 17100, 17103, 17142, 17160, 17200. | 04 |
| T3 | Sedang, sudah diperbaiki | Tanda bintang Markdown tampil mentah, misalnya `*(Tímù zìdìng. ...)*`. Ada di 534 node. | 04 |
| T4 | Sedang, sudah diperbaiki | Kode pengembang terlihat pemain: `[EVENT] ST-MS1: Penugasan`, `Minor: Bayar QR`, `fb_... (Terlewat)`, `[Rute C]`, `(AK-02)`. | 03, 08 |
| T5 | Sedang | Potret Āyí, Bibi Kantin, dan Petugas Medis belum ada, padahal dipakai 74 node. Belum diperbaiki: butuh gambar. Selama kosong, dialog tampil tanpa potret dan tidak error. | - |
| T6 | Sedang | Gerbang kampus memuat nama universitas asli, 山东科技大学. Skripsi memang mengambil konteks SDUST Qingdao, jadi gambarnya tidak diubah. | 01 |
| T7 | Rendah, sudah diperbaiki | Badge status keluar dari panel kiri bila statusnya banyak. | 02 |
| T8 | Rendah, sudah diperbaiki | Toast yang panjang menutupi judul panel aktivitas. | 02 |
| T9 | Rendah, sudah diperbaiki | Huruf ǔ, ǎ, dan ǐ tampil renggang. Opsi kedua di node 9038 keluar dari tombolnya. | 07 |
| T10 | Rendah, sudah diperbaiki | Latar tidak cocok: loket imigrasi dan lobi asrama memakai kamar tidur, kafe memakai kantin. | - |

Semua bukti ada di folder `playtest_2026-12-24`, dengan nomor di awal nama berkas.

### Gambar yang masih perlu dibuat

Taruh potret (PNG transparan) di `Assets/Character/Minor/` dan salinannya di `Assets/Resources/Character/Minor/`: `Ayi_Dorm.png`, `Bibi_Kantin.png`, `Petugas_Medis.png`.

Taruh latar (JPG 1920×1080) di `Assets/Resources/Textures/Backgrounds/`. Tanpa gambar ini game memakai latar terdekat: `bg_minimarket_evening`, `bg_qingdao_oldtown_street`, `bg_qingdao_noodle_shop`, `bg_qingdao_hill_stairs`, `bg_teahouse_traditional`, `bg_electronics_market`, `bg_cafe_boba`, `bg_art_studio`, `bg_campus_clinic`, `bg_autumn_festival`, `bg_airport_departure`, `bg_highspeed_station`, `bg_campus_auditorium`.

## Keseimbangan

- **Minggu pertama berat.** Gaya main seimbang pun sudah Burnout di H3. Sekarang ada petunjuk singkat di Hari 1–3 tentang blok waktu, istirahat, dan burnout; angkanya tidak diubah.
- **Paruh kedua tanpa tekanan.** Di putaran A, Guanxi Yang Mei 100 pada H15, Teori dan Praktik 100 pada H29, dan semua Guanxi 100 pada H45. Sejak 25 Des, hari yang tadinya kosong (21, 42, 43, 48, 52) berisi dua hal yang berebut satu blok; laju stat belum diubah. Tidur malam juga hanya memulihkan sampai 90, jadi Fisik dan Mental tidak lagi penuh berhari-hari.
- **Akademik terlalu mudah.** Putaran B, dengan seperempat blok Burnout dan Fisik sering 0, tetap punya Teori dan Praktik 100 dan lulus UAS. Ambang UAS sekarang dinaikkan dari 54/52 menjadi 85/83; laju kenaikan statnya belum diubah.
- **Ending terbaik sulit ditebak.** END_E1 butuh selisih minimal tiga janji ditepati (J ≥ 3), dan saat playtest J tidak ditampilkan ke pemain. Jendela Relasi sekarang menampilkan jumlah janji yang ditepati dan diingkari, serta janji aktif beserta tenggatnya di kartu tiap karakter; syaratnya sendiri tidak disebut. Sejak 25 Des, menerima ajakan lalu datang juga menambah satu janji yang ditepati; sebelumnya hanya menolak halus sambil berjanji yang bisa menambah. Tiga putaranku menghasilkan J = 0, -2, dan -3.

## Yang sudah berfungsi baik

- Lima tombol menu utama aktif dan tidak tertutup. Pengaturan bisa dibuka dan ditutup.
- Simpan, konfirmasi timpa slot, muat dari ponsel, dan *Lanjutkan*. Stat, Guanxi, dan kalender kembali persis sama (diuji di H12).
- Riwayat, Auto, dan Lewati. Lewati berhenti di pilihan.
- Jendela Relasi, kalender ponsel, daftar Tongxin, dan ajakan akhir pekan beserta syarat Etika.
- Tombol Batal di penyusun pesan tidak membuat macet.
- HUD tidak pernah bocor ke layar dialog.
- Epilog, judul ending, dan kembali ke menu utama.

## Yang belum teruji

- Ending END_E1.
- Build di luar Editor.
- Kualitas audio.
- Obrolan tanya kabar dengan Edelweiss dan tooltip HUD.
- Simpan dan muat di tengah arc selain di H12.
- Kenyamanan tempo baca, karena bot membaca jauh lebih cepat dari manusia.
- Skenario outing khusus. Yang kucoba hanya versi umum, dengan Etika kunaikkan manual untuk tes.

## Urutan perbaikan yang kusarankan

1. ~~B1, karena bisa merusak progres pemain.~~ Selesai.
2. ~~B2 dan B3 bersama, karena akarnya sama: waktu maju sebelum dialog selesai.~~ Selesai.
3. ~~T1, karena terlihat hampir sepanjang permainan.~~ Selesai.
4. ~~T2–T4 dan T7–T10.~~ Selesai.
5. ~~B4–B11.~~ Selesai.

## Kondisi proyek setelah tes

Selama playtest tidak ada kode, scene, atau konten yang kuubah. Perbaikan setelahnya tercantum di bagian Pembaruan di atas. Simpanan dan data telemetri dikembalikan dari cadangan (hash sama dengan sebelum tes), begitu juga setelan Editor. Empat font SDF sempat berubah karena cache huruf, dan sudah kembali ke versi git. `SampleScene` memang sudah berstatus belum disimpan sebelum aku mulai, dan kubiarkan apa adanya.
