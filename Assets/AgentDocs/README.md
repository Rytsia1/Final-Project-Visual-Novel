# Paket Kerja Agen — Sistem Aktivitas & Stat Berbasis Data Survei

Proyek: **Tokimemo TA** — serious game life simulation adaptasi budaya Indonesia–Tiongkok (Unity, C#, SQLite).
Pemilik & desainer: Dio Stania Adinata. Protagonis: Devano Baskara Pratama. Latar: Canghai, kota fiksi yang terinspirasi kota pesisir Tiongkok utara; kampus Lanwan fiktif. Tidak ada institusi, kota, atau merek nyata di teks dalam gim.

Folder ini adalah instruksi untuk AI agent (Claude Code atau sejenisnya) yang akan mengimplementasikan
daftar aktivitas dan parameter stat hasil olah data survei ke dalam proyek Unity yang **sudah berjalan**.

## Tugas dalam satu kalimat

Ganti aktivitas yang sekarang di-hardcode (4 tombol + kelas wajib) dengan **katalog aktivitas berbasis
database** (`tbl_activities` + `tbl_balance_config`), tambahkan **status efek, modifier kalender, gerbang
bahasa, dan aturan etika** dari data survei, lalu **seimbangkan ulang** untuk kalender 60 hari dan buktikan
lewat `BalancingSimulator`.

## Peta nama fiksi (wajib dipatuhi)

Semua teks yang dilihat pemain memakai nama fiksi. **Identifier kode tidak diganti** (nama kelas, nama file `.cs`, kode `APP:*`, kunci config, nama flag), supaya kode yang sudah berjalan tidak rusak. Kalau menemukan string nyata di kode, UI, atau database yang tampil ke pemain, ganti ke nama di kolom kanan.

| Nyata (jangan tampil ke pemain) | Fiksi | Catatan |
|---|---|---|
| Kota Qingdao | **Canghai** (沧海) | kota pesisir, bekas konsesi asing |
| Kawasan kota lama Dabaodao | **Hongyu** (红屿) | |
| Katedral Santo Mikael | **Katedral Santo Albertus** | |
| Kampus dan grup kampus | **Lanwan** (蓝湾); grup *Anak Indo Lanwan (38)* | |
| WeChat / WeChat Pay | **Tongxin** / **Tongxin Pay** | kode tetap `WECHATPAY`; kelas `WeChatComposerUI` tidak diganti |
| Alipay | **Huipay** | kode tetap `ALIPAY` |
| Taobao | **Xiaoshi** | kode tetap `TAOBAO` |
| Baidu Maps / Baidu (mesin cari) | **Peta Dituyun** / **Souyun** | kode tetap `BAIDUMAP` |
| Didi | **Yuehang** | |
| 12306 (tiket kereta) | **Tiěbǎo** (铁宝) | |
| 学习通 Xuexitong | **智学通 Zhixuetong** | |
| Honor of Kings | **Golden Arena** | |

Dibiarkan nyata karena berupa budaya umum, bukan merek atau tempat: Hari Pertengahan Musim Gugur, 双十一, 外卖, 快递驿站, mi Lanzhou 清真 (jenis kedai), kue bulan model Suzhou, etnis Hui.
Lampiran validasi menyimpan tautan sumber dari kota rujukan nyata. Itu dibiarkan agar klaimnya bisa dicek, tetapi nama kota rujukan tidak ditulis di naskah.

## Urutan baca (wajib, sebelum menulis kode apa pun)

1. `README.md` — file ini: aturan kerja dan definisi selesai.
2. `01_STAT.md` — parameter, nilai awal, ambang, status efek.
3. `02_AKTIVITAS.md` — 25 aktivitas beserta efek, slot, syarat, dan dasar surveinya.
4. `03_MODIFIER_DAN_ATURAN.md` — rumus turunan survei, modifier kalender, etika Tongxin, respons menolak ajakan.
5. `04_IMPLEMENTASI.md` — skema DB, kelas baru, titik integrasi dengan kode lama, fase kerja.
6. `05_BALANCING_DAN_VERIFIKASI.md` — target 60 hari per arketipe, invarian yang tidak boleh dilanggar, tes.
7. `06_KEPUTUSAN_TERBUKA.md` — hal yang belum diputuskan Dio, beserta default yang harus kamu pakai.
8. `08_PERBAIKAN_PRIORITAS.md` — **kerjakan sebelum Fase 7**: hapus unsur acak, gerbang naskah dari config,
   nonaktifkan event lama yang bentrok dengan naskah, izin tinggal selalu selesai (EV-01c), koreksi R01 → R10.
9. `07_EVENT.md` — **Fase 7** (setelah Fase 0–6 selesai): sistem event terkondisi — titik cek, prioritas,
   sekali/berulang, gerbang dari config, katalog event, determinisme, dan tes jadwal. Punya urutan subfase
   dan daftar keputusan sendiri. Naskah sumbernya di `events/`.

Lalu baca kode yang disebut di `04_IMPLEMENTASI.md` sebelum mengubahnya.

## Hierarki sumber kebenaran

Kalau dua sumber bertentangan, yang lebih atas menang:

1. **Instruksi langsung Dio** di percakapan.
2. **Invarian survei** di `05_BALANCING_DAN_VERIFIKASI.md` (urutan dan rumus yang diturunkan dari data — ini
   yang dipertahankan di sidang).
3. **Kode yang sudah ada** untuk arsitektur, penamaan, alur waktu (`GameManager`), dan pola database.
4. **Angka di dokumen ini** (nilai v1). Angka absolut BOLEH disetel ulang lewat balancing; urutan dan rumus TIDAK.
5. Proposal proyek akhir (Tabel 3.2–3.4, Persamaan 3.1–3.2). Beberapa angkanya sengaja diubah; alasannya ada di dokumen.

Sumber data asli: sheet *Tokimemo TA — Daftar Aktivitas & Parameter Stat* (salinan .xlsx ada di Project claude.ai
"Tokimemo TA") dan `Survei_Adaptasi_Data_Bersih.xlsx` (n = 32 responden, mahasiswa Indonesia di Tiongkok).

## Aturan kerja

- **Jangan hardcode angka gameplay di C#.** Semua biaya, gain, ambang, dan pengali dibaca dari
  `tbl_activities` / `tbl_balance_config`. Satu-satunya pengecualian: nilai fallback di `BalanceConfig`
  bila baris config hilang (harus sama dengan seed dan memberi `Debug.LogWarning`).
- **Logika inti harus murni C#** (tanpa `MonoBehaviour`, tanpa `UnityEngine` selain `Mathf` bila terpaksa)
  agar bisa diuji EditMode dan dipakai bersama oleh gameplay dan `BalancingSimulator`. Satu sumber logika,
  bukan dua salinan.
- **Ikuti gaya kode yang ada:** komentar dan log berbahasa Indonesia, singleton `Instance`, log berwarna
  `<color=...>[Tag]</color>`, akses DB lewat `DatabaseManager.Instance.ExecuteQuery/ExecuteNonQuery`.
- **Migrasi idempoten:** `CREATE TABLE IF NOT EXISTS`, `ALTER TABLE ... ADD COLUMN` dalam `try { } catch { }`
  (pola di `Scripts/Editor/DatabaseMigrationEditor.cs`), seed dengan `INSERT OR REPLACE`.
- **Setiap kolom baru di `tbl_player_stats` / `tbl_player_profile` / `tbl_npc_relations` wajib ikut ke tabel
  save paralelnya** (`tbl_save_player_stats`, `tbl_save_metadata`, `tbl_save_npc_relations`) dan ke
  `SaveManager` (simpan + muat + hapus slot). Kalau lupa, save/load diam-diam merusak progres.
- **Jangan ubah** `Scripts/Editor/Seeds/day0_prologue.sql`, isi dialog yang sudah ada, atau logika ending.
- **Jangan menulis teks narasi final.** Untuk event baru (salah menu, urus izin tinggal, dsb.) buat node
  placeholder berlabel `[TODO-NARASI]` dan daftarkan di laporan akhir. Narasi ditulis Dio.
- **Jangan menghapus file atau tabel.** Kode lama yang digantikan ditandai `[Obsolete]` atau dibiarkan
  tidak terpanggil, dan disebut di laporan.
- **Cadangkan database** sebelum menjalankan migrasi: salin `StreamingAssets/game_database.db` menjadi
  `DbBackups/game_database.backup_<yyyyMMdd>.db` (root repo, di luar `Assets` agar tidak ikut build; di-gitignore).
- Bila kamu tidak bisa menjalankan Unity, tulis tes EditMode tetap, jelaskan cara menjalankannya, dan
  **jangan mengklaim tes lulus** tanpa output yang membuktikannya.
- Bila menemukan konflik yang tidak tercakup di `06_KEPUTUSAN_TERBUKA.md`: pakai opsi yang paling tidak
  mengubah perilaku lama, catat di laporan, lanjutkan.

## Definisi selesai

1. Migrasi + seed `tbl_activities` (25 baris) dan `tbl_balance_config` berjalan tanpa error, dua kali berturut-turut.
2. `GameManager.EksekusiKelasWajib`, keempat tombol `ActivityButtonHandler`, dan `BurnoutSystem` memakai
   katalog/konfigurasi baru; tidak ada lagi angka gameplay hardcode di ketiganya.
3. Tooltip prediktif membaca angka dari katalog (proposal mewajibkan transparansi biaya peluang), termasuk
   efek modifier yang sedang aktif.
4. Status efek, modifier kalender, gerbang bahasa, dan ambang loneliness bekerja sesuai `01`–`03`.
5. `BalancingSimulator` memakai eksekutor aktivitas yang sama dengan gameplay, dan ketiga arketipe memenuhi
   target di `05`.
6. Tes EditMode untuk logika murni ada dan (jika bisa dijalankan) lulus.
7. Laporan akhir `AgentDocs/LAPORAN_IMPLEMENTASI.md` berisi: file yang diubah/dibuat, angka yang disetel ulang
   (lama → baru → alasan, dengan hasil simulasi), keputusan default yang dipakai, daftar `[TODO-NARASI]`,
   dan hal yang belum selesai.
