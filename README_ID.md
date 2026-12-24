# Under the Same Sky (同一片天空下)
### *Visual novel dan simulasi kehidupan 60 hari tentang mahasiswa pertukaran Indonesia di Tiongkok*

[![Unity](https://img.shields.io/badge/Unity-6000.3.16f1-black?logo=unity&style=flat-square)](https://unity.com/)
[![Render Pipeline](https://img.shields.io/badge/Render%20Pipeline-URP-blue?style=flat-square)](https://unity.com/srp/universal-render-pipeline)
[![Basis Data](https://img.shields.io/badge/Basis%20Data-SQLite%203-003B57?logo=sqlite&style=flat-square)](https://www.sqlite.org/)
[![Bahasa](https://img.shields.io/badge/Bahasa-C%23%209-239120?style=flat-square)](https://learn.microsoft.com/en-us/dotnet/csharp/)
[![Tes EditMode](https://img.shields.io/badge/Tes%20EditMode-301%2F301%20lolos-brightgreen?style=flat-square)](#-pengujian-dan-balancing)
[![English](https://img.shields.io/badge/README-English-blue?style=flat-square)](README.md)

---

## 📌 Ringkasan

**Under the Same Sky** (nama kode repositori *Tokimeki-TA*) adalah proyek tugas akhir yang dibuat dengan Unity 6. Pemain berperan sebagai **Devano Baskara Pratama**, mahasiswa Rekayasa Perangkat Lunak asal Indonesia yang mengikuti pertukaran di kampus Lanwan, kota pesisir Canghai, Tiongkok. Kota dan kampus itu fiktif. Selama 60 hari, pemain mengikuti kuliah, belajar Mandarin, menjaga kesehatan, dan merawat empat relasi.

Pola dasarnya terinspirasi *Tokimeki Memorial* karya Konami: orang yang diabaikan akan kesepian, dan kesepian berubah menjadi rumor. Efek aktivitas dan nilai stat diturunkan dari data survei yang dikumpulkan untuk skripsi.

| Isi basis data | Jumlah |
| :--- | :---: |
| Aktivitas | 29 (25 turunan survei) |
| Event cerita dan harian | 99 (94 aktif) |
| Node dialog / opsi | 2.327 / 422 |
| Parameter balancing | 140 |
| Ending | 3 |

### Status proyek (22 Desember 2026)

- **Sudah ada di gim:** kalender 60 hari, UTS dan UAS, sistem rumor, ponsel, simpanan multi-slot, dan penentuan ending.
- **Cerita yang sudah masuk:** prolog, Hari 4 dan Hari 6, cerita utama (`ST-MS1` sampai `ST-MS5`), dan arc Edelweiss (`ST-EA1` sampai `ST-EA3`).
- **Naskah selesai, belum masuk gim:** bagian pertama arc Yang Mei (`ST-YM1`).
- **Masih placeholder:** teks ending dan epilog.
- **Belum dicoba langsung di Play Mode:** alur klik dua aktivitas terbaru (`SO-08`, `SO-09`). Aturannya sudah tercakup tes otomatis.

---

## 🎮 Mekanika Inti

```mermaid
graph TD
    Pagi[Blok Pagi] --> Siang[Blok Siang]
    Siang --> Malam[Blok Malam]
    Malam --> Akhir[Akhir hari: kesepian, rumor, pemulihan]
    Akhir --> Cek{Hari ke berapa?}
    Cek -- Hari 30 --> UTS[UTS]
    Cek -- Hari 60 --> UAS[UAS dan ending]
    Cek -- Hari lain --> Pagi
    UTS --> Pagi
```

### Waktu dan aktivitas
Setiap hari terdiri dari tiga blok: Pagi, Siang, dan Malam. Aktivitas dibagi menjadi lima kategori: Akademik, Sosial, Pemulihan, Urusan, dan Izin. Periode kalender seperti minggu kedatangan, libur nasional, dan minggu ujian mengubah pilihan yang tersedia beserta biayanya.

### Stat

| Stat | Awal | Peran |
| :--- | :---: | :--- |
| Kesehatan fisik (PH) | 100 | Terpakai oleh sebagian besar aktivitas |
| Kesehatan mental (MH) | 70 | Menentukan sebagian besar status efek |
| Bahasa (LP) | 5 | Kemampuan Mandarin, ditampilkan sebagai tingkat HSK; menjadi syarat urusan, dan hasil praktikum dipotong setengah bila di bawah 30 |
| Etika (CE) | 10 | Etika budaya; menjadi syarat dialog dan hasil cerita |
| Teori (AT) / Praktik (AP) | 20 / 20 | UTS (Hari 30): AT ≥ 54 dan AP ≥ 52. UAS (Hari 60): AT ≥ 85 dan AP ≥ 83 |

| Status | Syarat | Efek utama |
| :--- | :---: | :--- |
| Brain Fog | MH < 40 | Kenaikan bahasa, etika, teori, praktik, dan Guanxi dipotong setengah |
| Homesick | MH < 25 | Pemulihan MH dari aktivitas sosial dipotong setengah |
| Sakit | PH < 15 | Kelas pagi diganti pilihan izin; klinik terbuka |
| Menarik Diri | MH < 15 | Aktivitas sosial terkunci, kecuali menyapa lewat Tongxin |
| Burnout | PH atau MH mencapai 0 | Semua terkunci sampai pemulihan darurat |

### Relasi, kesepian, dan rumor
Setiap NPC memiliki skor Guanxi (0 sampai 100), nilai kesepian (LN), dan kontribusi rumor (RC).

- Bertemu langsung mengembalikan LN ke 0. Sehari tanpa kontak menambah 5.
- Selama LN seorang NPC 90 atau lebih, RC-nya naik 5 per hari.
- Level rumor global mengikuti RC **tertinggi** di antara semua NPC:

| Level | RC tertinggi | Efek |
| :---: | :---: | :--- |
| 0 | 0 | Tidak ada |
| 1 | 1–39 | Guanxi −1 per hari dengan semua orang |
| 2 | 40–99 | Efek level 1, ditambah PH dan MH −1 per hari, kenaikan etika dari aktivitas sosial dipotong setengah, dan sebagian event relasi terkunci |
| 3 | 100 | Rumor meledak, sekali per permainan: Guanxi −15 dengan semua orang, MH −10, aktivitas sosial terkunci 3 hari |

Kartu relasi menampilkan label **"Sumber rumor"** pada setiap NPC yang sedang menyumbang rumor. Aktivitas berikut menurunkan RC:

| Aktivitas | RC | Catatan |
| :--- | :---: | :--- |
| `SO-08` Berbicara Singkat di Kampus | −15 | Siang, tatap muka; berlaku juga untuk Xiang Bai |
| `SO-09` Telepon Malam | −20 | Hanya untuk teman; tidak mengurangi kesepian |
| `SO-01` Makan Bersama | −30 | Tatap muka |
| `SO-04` Belajar Bersama NPC | −50 | Butuh etika ≥ 40 |

### Ponsel
Ponsel di dalam gim menjalankan *Tongxin*, aplikasi pesan fiktif. Pemain bisa menyapa teman, bertanya kepada Edelweiss tentang karakter lain, menulis izin ke dosen (sapaan, waktu, dan format pesan ikut dinilai), dan mengatur jalan-jalan akhir pekan di lima tempat.

---

## 👥 Karakter

| Karakter | Peran | Ulang tahun |
| :--- | :--- | :---: |
| **Devano Baskara Pratama** | Protagonis, mahasiswa pertukaran Rekayasa Perangkat Lunak dari Indonesia | 15 Mei |
| **Xiang Bai (向白)** | Dosen IT dan pembimbing akademik Devano | 18 Januari |
| **Li Haoran (李浩然)** | Teman sekelas dan mahasiswa senior Lab IT | 11 Februari |
| **Yang Mei (杨梅)** | Mahasiswi lokal berprestasi, sahabat Edelweiss | 19 September |
| **Edelweiss Mayori Lenathea** | Senior program double degree dan pialang informasi kampus | 12 Juli |

---

## 🎬 Ending

Ending ditentukan oleh **G** (jumlah NPC dengan Guanxi ≥ 50), **J** (janji ditepati dikurangi janji diingkari), dan **R** (level rumor akhir). Syarat diperiksa dari atas ke bawah.

| Ending | Syarat |
| :--- | :--- |
| `END_E3` Orang Asing | R ≥ 2 atau G = 0 |
| `END_E1` Dài Wénnuò | G ≥ 2, J ≥ 3, R ≤ 1, rumor tidak pernah meledak, dan lulus UAS |
| `END_E2` Tamu yang Sopan | Selain keduanya |

Setiap NPC juga memiliki epilog sesuai seberapa jauh arc-nya diselesaikan.

---

## 🏛️ Arsitektur

Aturan gim ditulis sebagai C# murni di namespace `Tokimemo.Simulation`. Gim dan simulator headless memanggil kelas aturan yang sama, sehingga hasil simulasi berasal dari aturan yang benar-benar dihadapi pemain. Konten dan nilai balancing disimpan di SQLite.

```mermaid
graph LR
    DB[(game_database.db)] --> Aturan[Tokimemo.Simulation: aturan murni]
    Aturan --> Runtime[Gim: manager dan UI]
    Aturan --> Sim[Simulator headless 60 hari]
    Aturan --> Tes[Tes EditMode NUnit]
```

| Folder | Isi |
| :--- | :--- |
| `Assets/Scripts/Core/Simulation/` | Aturan aktivitas, sosial, status, kalender, dan ending |
| `Assets/Scripts/Core/` | Manager runtime: alur gim, aktivitas, event, sosial, simpanan, musik |
| `Assets/Scripts/Database/` | Koneksi SQLite, migrasi, dan pemuatan dataset event |
| `Assets/Scripts/Dialogue/`, `Assets/Scripts/UI/` | Dialog visual novel, HUD, ponsel, menu aktivitas, kartu relasi |
| `Assets/Scripts/Editor/` | Tes, simulator, pembangun scene, dan seed SQL (`Seeds/`) |
| `Assets/StreamingAssets/` | Basis data utama (`game_database.db`) |
| `Assets/AgentDocs/` | Dokumen desain dan naskah cerita ([indeks](Assets/AgentDocs/README.md)) |
| `Analytics/` | Hasil tes dan simulasi, dengan folder bertanggal per revisi |
| `Documents/` | Bab skripsi dan laporan terdahulu |

---

## 🧪 Pengujian dan Balancing

**301 dari 301 tes EditMode lolos** pada 22 Desember 2026 ([ringkasan](Analytics/2026-12-22-so08-so09/test_summary.md)). Cakupannya antara lain boundary value analysis untuk aturan sosial, rumor, dan ending, jadwal event, serta migrasi basis data.

Simulator headless menjalankan tujuh profil selama 60 hari penuh ([metrik](Analytics/2026-12-22-so08-so09/metrics_revisi.csv)):

| Profil | UTS | UAS | Rata-rata Guanxi H31 / H60 | Level rumor tertinggi | Burnout | Ending |
| :--- | :---: | :---: | :---: | :---: | :---: | :---: |
| Balanced | Lulus | Lulus | 82,0 / 88,8 | 0 | 0 | E1 |
| CasualBalanced | Lulus | Lulus | 76,3 / 88,8 | 0 | 0 | E1 |
| PureSocial | Gagal | Gagal | 73,0 / 72,3 | 1 | 34 | E2 |
| FocusNpc (Li Haoran) | Lulus | Lulus | 46,8 / 23,0 | 3 | 0 | E2 |
| FocusNpc (Edelweiss) | Lulus | Lulus | 46,5 / 23,0 | 3 | 0 | E2 |
| PureAcademic | Lulus | Lulus | 5,5 / 0,0 | 3 | 41 | E3 |
| Penyendiri | Lulus | Lulus | 5,5 / 0,0 | 3 | 1 | E3 |

Profil simulasi tidak memakai `SO-08` atau `SO-09`, jadi angka ini tidak menunjukkan dampak kedua aktivitas tersebut.

> Laporan BVA (44 kasus) dan simulasi empat arketipe di [`Documents/`](Documents/README.md) menggambarkan versi aturan yang lebih lama. Keduanya disimpan sebagai arsip.

### Menjalankan tes
Di Unity Editor, pilih **Game Debug → Tes → Run All EditMode Tests**. Dari command line, tutup Editor lebih dulu dan sesuaikan path dengan lokasi instalasi Unity:

```powershell
& "C:\Program Files\Unity\Hub\Editor\6000.3.16f1\Editor\Unity.exe" -batchmode -projectPath . -runTests -testPlatform EditMode -testResults test-results.xml
```

Menjalankan tes menulis ulang beberapa berkas terlacak di `Analytics/`. Periksa `git status` sebelum commit.

### Alat Editor lainnya

| Menu | Kegunaan |
| :--- | :--- |
| Game Debug → Lompat Cerita | Melompat langsung ke event cerita atau hari mana pun; stat dan flag diisi oleh simulator. Basis data dikembalikan setelah Play berhenti, jadi simpan cepat selama lompatan ikut dibuang |
| Game Debug → Simulasi → Simulasi 60 Hari Revisi Sosial (15 Des) | Mengekspor simulasi tujuh profil |
| Game Debug → Tes → Event Condition Test Runner | Memeriksa syarat event lewat jendela Editor |
| Game Debug → Simulasi → Balancing Analytics Reporter | Melihat telemetri |
| Game Debug → Bangun UI → Semua UI | Membangun ulang seluruh UI |
| Game Debug → Data → Reset Local Database | Membuang basis data runtime lokal |

---

## 🚀 Menjalankan Proyek

**Kebutuhan:** Windows 10 atau 11, Unity `6000.3.16f1`, dan [Git LFS](https://git-lfs.com/). Gambar, font, audio, dan pustaka native disimpan di LFS, jadi pasang LFS sebelum clone.

```powershell
git lfs install
```

```powershell
git clone https://github.com/Rytsia1/Final-Project-Visual-Novel.git
```

1. Di Unity Hub, pilih **Add → Add project from disk**, lalu pilih folder hasil clone.
2. Buka `Assets/Scenes/MainMenuScene.unity`.
3. Tekan **Play**, lalu pilih **Cerita Baru**.

Saat pertama dijalankan, gim menyalin basis data utama ke `Application.persistentDataPath`. Simpanan pemain berada di salinan itu.

### Kontrol

| Input | Aksi |
| :--- | :--- |
| Klik kiri | Memilih aktivitas, opsi dialog, dan aplikasi ponsel |
| <kbd>Spasi</kbd> / <kbd>Enter</kbd> | Melanjutkan dialog |
| <kbd>1</kbd>, <kbd>2</kbd>, … | Memilih opsi dialog |
| <kbd>Esc</kbd> | Menutup ponsel, riwayat dialog, atau jendela status |
| <kbd>F5</kbd> / <kbd>F6</kbd> | Simpan cepat / muat cepat |

<details>
<summary>Pintasan debug (hanya di Unity Editor)</summary>

| Tombol | Aksi |
| :---: | :--- |
| <kbd>Shift</kbd>+<kbd>1</kbd> | Menjalankan `AK-04` (belajar kosakata Mandarin) |
| <kbd>Shift</kbd>+<kbd>2</kbd> | Menjalankan `SO-01` (makan bersama) dengan Li Haoran |
| <kbd>Shift</kbd>+<kbd>Spasi</kbd> | Melewati blok waktu |
| <kbd>F1</kbd> / <kbd>F2</kbd> / <kbd>F3</kbd> | Preset stat untuk rute dialog C / B / A |
| <kbd>F4</kbd> | Memicu burnout |
| <kbd>F8</kbd> | Mengevaluasi event sekarang |
| <kbd>F9</kbd> / <kbd>F10</kbd> / <kbd>F11</kbd> | Simulasi PureAcademic / PureSocial / Balanced |
| <kbd>F12</kbd> | Mengekspor telemetri ke CSV |

</details>

---

## 📚 Penulis

- **Penulis**: Dio ([@Rytsia1](https://github.com/Rytsia1))
- **Kontak**: `dioakazenith@gmail.com`
- **Repositori**: [Rytsia1/Final-Project-Visual-Novel](https://github.com/Rytsia1/Final-Project-Visual-Novel)
- **Konteks**: tugas akhir Teknik Informatika / Ilmu Komputer

## 📄 Lisensi

Lisensi MIT: bebas digunakan untuk studi akademik, riset, dan pengembangan gim nonkomersial.
