# TUGAS: Implementasi arc Yang Mei (ST-YM1, ST-YM2, ST-YM3) dan tambal event terkait

Kamu bekerja di proyek Unity 6 (6000.3.16f1) "Under the Same Sky". Naskah tiga beat arc Yang Mei sudah selesai, tetapi belum ada satu pun di database. Tugasmu memasukkannya ke database dan simulator, menambal tiga event lama, lalu membuktikannya lewat tes.

## Keputusan Dio (baca dulu)

```
HITUNG_JANJI_CERITA = TIDAK     # ubah ke YA hanya bila Dio menulisnya; lihat Tahap 5
YM3_SAAT_JANJI_INGKAR = SELESAI # ym3_done tetap terset walau janji foto diingkari
```

## Baca sebelum menulis kode

1. `Assets/AgentDocs/README.md`
2. `Assets/AgentDocs/events/st_ym1_ruang_latihan.md`, `st_ym2_cuaca.md`, `st_ym3_pameran.md` (naskah, metadata, Lampiran A–F)
3. `Assets/AgentDocs/07_EVENT.md`: baris 1530–1532, K21, K22
4. `Assets/AgentDocs/LAPORAN_IMPLEMENTASI.md` bagian 21–23 dan 27. Pola arc Edelweiss (EA1–EA3) adalah acuan
5. Contoh kode: `Seeds/st_ea3_dijemput_v1.sql`, `Fase7oStEa3EdelweissBvaTests.cs`

Bila naskah dan kode bertentangan, jangan menebak. Pilih opsi yang tidak mengubah perilaku lama, lalu catat di laporan.

## Aturan keras

- **Salin teks naskah apa adanya.** Jangan meringkas, memparafrasakan, atau menggabungkan dialog dua orang dalam satu node. Paragraf panjang boleh dipecah jadi beberapa node.
- Jangan mengubah angka, gate, atau aturan yang tidak disebut di sini.
- Semua angka gate lewat `tbl_balance_config`, tidak di-hardcode di C#.
- Seed idempoten. Jangan menyunting `game_database.db` langsung; ubah lewat seed dan migrasi.
- Jangan menimpa hasil lama di `Analytics/2026-12-*`. Folder itu bukti untuk buku progres.
- Jangan menyentuh `Documents/Laporan_Skripsi/`.
- Jangan memakai nama nyata. Dunia game fiktif (Canghai, Lanwan, Tongxin).
- Kerjakan di branch `feat/arc-yang-mei`, commit per tahap. **Jangan push dan jangan merge.**

## Tahap 0: Persiapan

1. Jalankan `git status`. Perubahan yang sudah ada: `07_EVENT.md`, `st_ym1_ruang_latihan.md`, `st_ym2_cuaca.md`, `st_ym3_pameran.md`, dan file prompt ini. Commit sebagai docs. `.claude/` dan `Audio Source/` jangan ikut.
2. Pastikan Unity Editor tertutup sebelum batchmode. Kalau terbuka, minta Dio menutupnya; jangan mematikan prosesnya sendiri.
3. Cadangkan database StreamingAssets dan database persistent (`%USERPROFILE%/AppData/LocalLow/DefaultCompany/Under the Same Sky/`) ke `DbBackups/` dengan akhiran `_pre_arc_ym`.
4. Jalankan seluruh tes EditMode sebagai baseline. Terakhir tercatat 301/301. Bila baseline tidak hijau, berhenti dan laporkan.

## Tahap 1: Config dan seed

**Config baru** di `balance_config_v1.sql` dan `BalanceConfig.cs`: `ym1_min_gx` = 30, `ym2_min_gx` = 45, `ym3_min_gx` = 60.

**Tiga seed baru** di `Assets/Scripts/Editor/Seeds/`:

| File | Event | Fallback | Node dan opsi |
|---|---|---|---|
| `st_ym1_ruang_latihan_v1.sql` | 1530 | 1535 (node 17790) | 17600–17799 |
| `st_ym2_cuaca_v1.sql` | 1531 | 1536 (node 17990) | 17800–17999 |
| `st_ym3_pameran_v1.sql` | 1532 | 1537 (node 18290) | 18000–18299 |

Rentang itu kosong di database per 24 Des. `17400–17599` milik ST-MS5B, jangan dipakai.

**Event utama:** `BLOCK_START`, `ONCE`, prioritas 60, blok `Siang`, `blocked_by_status = Burnout`, `npc_id = 103`, `min_guanxi = 0` (gate ada di `condition_expr`, seperti EA).

Gate bersama (`GATE`): `RUMOR < 2 && LN:103 < 40 && MH >= @withdrawn_mh_below && PRESENT:103`

| Event | Hari | `condition_expr` |
|---|---|---|
| 1530 | 26–32 | `(DAY == 26 \|\| DAY == 28 \|\| DAY == 29 \|\| DAY == 31 \|\| DAY == 32) && KNOWN:103 && GX:103 >= @ym1_min_gx && GATE` |
| 1531 | 38–44 | `(DAY == 38 \|\| DAY == 44) && FLAG:ym1_done && GX:103 >= @ym2_min_gx && GATE` |
| 1532 | 55–56 | `(DAY == 55 \|\| DAY == 56) && FLAG:ym2_done && GX:103 >= @ym3_min_gx && GATE` |

(Tulis `||` tanpa garis miring; garis miring di atas hanya untuk tabel Markdown. Ganti `GATE` dengan teks lengkapnya.)

**`on_complete_action`:**
- 1530: `SET_FLAG:ym1_done=1; SET_FLAG:ym1_pintu_celah=1; CONSUME_SLOT_ON_COMPLETE`
- 1531: `SET_FLAG:ym2_done=1; SET_FLAG:ym2_satu_senti=1; CONSUME_SLOT_ON_COMPLETE`
- 1532: `IF:FLAG:ym3_janji_ditepati => ADD_GX:103:@promise_kept_gx; IF:FLAG:ym3_janji_ingkar => ADD_GX:103:@promise_broken_gx; SET_FLAG:ym3_done=1; CONSUME_SLOT_ON_COMPLETE`

**Fallback:** prioritas 55, `ONCE`, tanpa efek angka. Judul wajib diawali `fb_ST-YM…` karena awalan itu mengecualikannya dari kunci rumor level 2.

| Event | `condition_expr` | Aksi |
|---|---|---|
| 1535 | `!FLAG:ym1_done && !FLAG:ym1_missed && !DONE:1530 && ((DAY == 32 && BLOCK:Malam) \|\| (DAY == 34 && !BLOCK:Malam))` | `SET_FLAG:ym1_missed=1` |
| 1536 | `FLAG:ym1_done && !FLAG:ym2_done && !FLAG:ym2_missed && !DONE:1531 && (DAY == 45 \|\| DAY == 46) && BLOCK:Malam` | `SET_FLAG:ym2_missed=1` |
| 1537 | `FLAG:ym2_done && !FLAG:ym3_done && !FLAG:ym3_missed && !DONE:1532 && DAY == 57 && !BLOCK:Malam` | `SET_FLAG:ym3_missed=1` |

H33 sengaja dilewati di 1535: hari itu badai, dan adegannya menampilkan Yang Mei tertawa santai.

**Catatan per naskah:**
- **YM1:** 3A dan 3B saling eksklusif lewat `d6_foto_yangmei`. Pilihan 1 B (`ym1_hapus`) melompati Pilihan 2. Pilihan 1S C melompati sisa 3B. Pilihan 2 B menyetel dua flag.
- **YM2:** event 1003 berurutan (opsi 7301 di node 7301, lalu opsi 7302 di node 7302), jadi `dr_ym2_headphone` dan `dr_ym2_genggam` bisa sama-sama terset. Tampilkan kedua blok Adegan 3 berurutan. Di akhir event, tepat satu dari `ym2_rekam_langkah` / `ym2_rekam_sesudah` harus terset.
- **YM3:** jalur FOTO = `FLAG:ym1_jalur_foto && !FLAG:ym1_hapus`. Untuk Pilihan 3F, buat dua baris opsi per huruf dengan `condition_expr` `FLAG:ym1_foto_janji` dan `!FLAG:ym1_foto_janji`. Versi dengan janji memakai `delta_guanxi = 0` dan menyetel `ym3_janji_ditepati` atau `ym3_janji_ingkar`; angkanya datang dari `on_complete_action`. Versi tanpa janji memakai −4 / +1 / +3.
- Flag kedua per opsi ditulis di `action_code` (`SET_FLAG:…=1`), seperti EA3.

**Gambar:** hanya delapan latar yang ada di `Assets/Resources/Textures/Backgrounds/`. `bg_art_studio` disebut di database, tetapi filenya tidak ada. Pakai latar terdekat yang ada, dan daftar gambar yang masih dibutuhkan di laporan. Potret Yang Mei: `Assets/Character/Yang Mei/Yang Mei.png`.

**Registrasi:** tambahkan ketiga seed ke **kedua** daftar di `DatabaseMigrationEditor.cs`, sesudah `st_ea3_dijemput_v1.sql` dan sebelum `event_engine_v1.sql`.

## Tahap 2: Tambal event lama

1. **1003** (`event_engine_v1.sql`): `condition_expr` menjadi `!AWAY:103 && DAY <= 33`. Alasannya, 1003 yang tertunda sekarang bisa muncul di hari yang sama dengan YM2 atau sesudahnya.
2. **1003, teks node 7302:** ganti dengan usulan di Lampiran F YM2. Teks sekarang berterima kasih atas genggaman tangan sebelum pemain memilihnya. Opsi, flag, dan Guanxi (+15, +10) tetap.
3. **Event 10** (`event_engine_v1.sql`): `max_day` menjadi 54, supaya "sebelum tim kurator tiba" tidak muncul sesudah pameran.
4. **1475** (`ev147x_minor_hari31_60_v1.sql`): bila `ym3_done`, tampilkan varian pesan dari Lampiran F YM3 sebagai pengganti node 16078–16079, lalu kembali ke pilihan 16080. Pakai node kosong 16086–16089. Tanpa `ym3_done`, alur lama tidak berubah.

## Tahap 3: Simulator dan HUD

1. **`SimEventRunner.cs`:** tambahkan kebijakan pilihan default untuk 1530–1532, dengan pola yang sama seperti 1512:
   - YM1: 1 C, 2 A, 3 A; jalur sketsa 1S B
   - YM2: 1 A, 2 A, 3 B, 4 C
   - YM3: 1 A, 2 C, 3F C atau 3S C, 4 C, 5 A
2. **`NPCRelationCardUI.cs`:** `FormatArcBadge` sekarang hanya melayani NPC 104. Perluas ke 103 dengan flag `ym*_done` / `ym*_missed` dan teks yang sama. NPC lain tetap `null`, karena ada tes yang memeriksanya.
3. **Laporan audit** (`ArcGateAndEndingE1ReachabilityTests.cs`, `RevisiSosialSimulationExport.cs`): tambah kolom YM1 / YM2 / YM3. Ubah `OutFolder` ke folder baru `Analytics/<tanggal hari ini>-arc-yang-mei` **sebelum** menjalankan ekspor.
4. Periksa bahwa aksi yang sudah membaca flag ini bekerja tanpa diubah: `MS3_JALUR` (`ym1_done`), `MS5_INIT` (`ym1_done`, `ym3_done`), `EndingRules.ArcBeatFlags[103]`.

## Tahap 4: Migrasi dan tes

1. Jalankan migrasi `ApplySurveyActivitiesMigrationV1` **dua kali** lewat batchmode. Hasil kedua harus identik.
2. Buat satu fixture tes per beat, mencakup semua kasus Lampiran D (YM1 T1–T25, YM2 T1–T16, YM3 T1–T19), ditambah:
   - rentang total Guanxi per jalur, lewat enumerasi semua kombinasi: YM1 foto −2..+5 dan sketsa −1..+5; YM2 −2..+5; YM3 −12..+10 (janji), −6..+8 (foto tanpa janji), −4..+8 (tanpa foto)
   - rantai penuh YM1 → YM2 → YM3 → pesan dan celah pintu di ST-MS5A
   - 1003 terpicu di H33 dan tidak di H38; event 10 terpicu di H54 dan tidak di H55
   - 1475 dengan dan tanpa `ym3_done`
3. **YM1 T7 dan T8:** engine hanya mencegah arc berbagi hari dengan main story, tidak mencegah dua arc di hari yang sama. LH1 juga belum ada. Jangan menambah aturan baru; uji perilaku yang ada dan catat bedanya dengan naskah.
4. Jalankan seluruh tes EditMode, `TokimekiIntegrityValidator`, dan `PRAGMA integrity_check`. Tidak boleh ada tautan node putus atau `[TODO-NARASI]`.
5. Jangan melonggarkan tes lama supaya lolos. Tes lama boleh diubah hanya bila aturannya memang berubah di Tahap 2; catat alasannya.
6. Jalankan ekspor tujuh profil. Bandingkan dengan `Analytics/2026-12-22-so08-so09/`: Guanxi Yang Mei, G, J, R, ending H60, burnout, softlock, dan hari terpicunya YM1–YM3.
7. Menjalankan tes menulis ulang beberapa file terlacak di `Analytics/`. Periksa `git status`, dan pastikan folder bertanggal lama tidak berubah.

## Tahap 5: Janji cerita masuk J (hanya bila `HITUNG_JANJI_CERITA = YA`)

Sekarang `EndingRules.PromiseBalance` hanya menghitung `tbl_promises`, sedangkan janji MS3 dan YM3 cuma mengubah Guanxi dan flag. Bila YA:
1. Tambah aksi `RECORD_PROMISE:<npc>:kept|broken` di parser, runtime, dan simulator. Aksi ini menulis satu baris berstatus 1 atau 2 ke `tbl_promises`, tanpa mengubah Guanxi, supaya tidak dobel dengan `ADD_GX`.
2. Pakai di `on_complete_action` 1521 (tiap `ms3_janji_*_ditepati` / `_ingkar`) dan 1532.
3. Uji: J berubah tepat satu per janji, Guanxi tidak dobel, dan save/load mempertahankannya. Ulangi simulasi tujuh profil.

Bila TIDAK, lewati tahap ini.

## Selesai bila

- [ ] Event 1530–1532 dan 1535–1537 aktif di kedua database
- [ ] Semua tes lama dan baru lolos, 0 dilewati
- [ ] Migrasi kedua tidak mengubah apa pun
- [ ] Hasil tersimpan di folder `Analytics` baru; folder lama utuh
- [ ] `LAPORAN_IMPLEMENTASI.md` punya bagian baru, dan K21–K22 di `07_EVENT.md` diperbarui sesuai status akhir

## Laporan akhir ke Dio

Tulis singkat dalam bahasa Indonesia:
1. Jumlah tes (total, lolos, gagal) dan apa yang berubah dari 301.
2. Hari terpicunya YM1–YM3 per profil, dan apakah ada ending yang berubah.
3. Angka di Bab 4 buku progres yang jadi usang karena perubahan ini. Sebutkan saja, jangan diubah.
4. Tempat naskah dan kode tidak cocok, dan pilihan yang kamu ambil.
5. Yang belum diuji, terutama Play Mode, dan gambar yang masih kurang.
