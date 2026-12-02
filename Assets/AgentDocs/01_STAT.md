# 01 — Parameter Stat

Semua stat pemain ada di `tbl_player_stats` dan di-cache runtime oleh `PlayerStats`. Relasi per NPC ada di
`tbl_npc_relations` dan di-cache oleh `SocialManager.relations`.

## Stat pemain

| Kode | Kolom | Rentang | Nilai awal (BARU) | Nilai awal (DB sekarang) | Ambang & efek |
|---|---|---|---|---|---|
| PH | `physical_health` | 0–100 | 100 | 100 | `< 15` → status **Sakit**. `0` → Burnout (perilaku lama tetap). |
| MH | `mental_health` | 0–100 | **70** | 80 | `< 40` Brain Fog · `< 25` Homesick · `< 15` Menarik Diri · `0` Burnout. |
| LP | `language_proficiency` | 0–100 | **5** | 20 | Tier HSK + gerbang urusan harian (lihat bawah). |
| CE | `cultural_etiquette` | 0–100 | **10** | 15 | Gerbang kedua cek Mianzi. `≥ 40` syarat Membantu Tugas NPC (proposal). |
| AT | `academic_theoretical` | lihat `06` | **20** | 30 | Dicek UTS (hari 30) dan evaluasi akhir. |
| AP | `academic_practical` | lihat `06` | **20** | 40 | Dicek UTS (hari 30) dan evaluasi akhir. |
| AL | `app_literacy` (**kolom baru**) | 0–4 | 0 | — | `≥ 1` membuka UR-03 Kuaidi dan IZ-02 Portal. |

Alasan nilai awal:
- **MH 70**: 47% responden menyebut bulan-bulan awal kedatangan sebagai puncak burnout (Q6).
- **LP 5**: 44% responden tiba di HSK 0; Devano mahasiswa pertukaran dengan Mandarin tingkat survival.
- **AL**: 69% responden menyebut penguasaan aplikasi lokal (chat, pembayaran, belanja, peta; di gim diberi nama fiksi: Tongxin, Huipay, Xiaoshi, Peta Dituyun) sebagai
  persiapan terpenting nomor dua (Q14). Tidak ada di proposal — lihat `06_KEPUTUSAN_TERBUKA.md` #1.

Nilai awal disimpan di `tbl_balance_config` (`start_ph`, `start_mh`, …) dan dipakai oleh: new game,
reset `BalancingSimulator`, dan preset debug yang relevan. Jangan ubah DEFAULT kolom tabel lama; set nilainya
saat new game.

## Tier bahasa (LP → HSK)

| LP | Setara | Dasar |
|---|---|---|
| 0–24 | HSK 0 | Data HSK dikelompokkan 4 level (kode 0–3) di survei |
| 25–49 | HSK 1–2 | |
| 50–74 | HSK 3–4 | |
| 75–100 | HSK 5–6 | |

Tampilkan tier di HUD (teks pendek, mis. "HSK 1–2") bila ada slot UI yang wajar; kalau tidak, cukup tooltip.

## Gerbang bahasa (urutan WAJIB dipertahankan)

Urutan diturunkan dari Q9 (situasi yang paling sering memicu kesulitan bahasa), dengan satu penyesuaian
realisme (klinik dinaikkan). Nilai absolut boleh disetel ulang saat balancing; **urutannya tidak**.

| Gerbang | LP v1 | Dipakai oleh |
|---|---|---|
| Ambil paket kuaidi | 15 | UR-03 |
| Pesan makanan halal | 20 | UR-02 |
| Formulir portal kampus | 25 | IZ-02 (alternatif dari AL ≥ 1) |
| Penjelasan cepat dosen di lab | 30 | AK-02 (di bawahnya gain AP ×0,5) |
| Berobat di klinik | 35 | UR-04 |
| Administrasi / imigrasi | 45 | UR-01 |

## Status efek (turunan, TIDAK disimpan sebagai kolom)

Dihitung ulang dari PH/MH setiap kali stat berubah. Aturan urutan: **status yang lebih sering dialami
responden (Q7) terpicu lebih dulu** (ambang lebih ringan).

| Status | % Q7 | Pemicu | Efek |
|---|---|---|---|
| Brain Fog | 78% | MH < 40 | Semua **gain positif** LP/CE/AT/AP/Guanxi ×0,5. Tidak memengaruhi pemulihan PH/MH. (Proposal: "efisiensi penalti".) |
| Homesick | 59% | MH < 25 | Gain MH dari aktivitas sosial ×0,5. Membuka PU-04 dengan bonus. |
| Sakit | 41% | PH < 15 | Besok Pagi: kelas wajib diganti pilihan izin (IZ-01/02/03). UR-04 terbuka. |
| Menarik Diri | 38% | MH < 15 | Semua aktivitas kategori Sosial terkunci kecuali SO-02. Loneliness semua NPC +5 tambahan per hari. |
| Burnout | — | MH = 0 atau PH = 0 | Perilaku lama `PlayerStats.TriggerBurnoutState` + `GameManager.EksekusiBurnoutLock` tetap. |

Status bisa bertumpuk (MH 20 = Brain Fog + Homesick). Pengali gain tidak dikalikan berulang: Brain Fog ×0,5
berlaku sekali untuk stat non-MH; Homesick ×0,5 hanya untuk gain MH sosial.

Tampilkan status aktif di HUD sebagai label/ikon kecil dengan tooltip yang menyebut efeknya.

## Relasi NPC (`tbl_npc_relations`)

| Kolom | Rentang | Awal | Aturan |
|---|---|---|---|
| `guanxi_score` | 0–100 | dari seed yang ada | `≥ 30` NPC mau menemani UR-01/UR-04. Affection state lama (30/60/80) **tetap**. |
| `loneliness_meter` | 0–100 | 0 | +`base_decay_rate` (5) per hari tanpa interaksi — Persamaan 3.2, kode lama tetap. |
| `rumor_contribution` | 0–100 | 0 | Lihat ambang loneliness di `03`. +5 saat IZ-03 Bolos. |
| `days_since_last_interaction` | 0–∞ | 0 | Direset oleh aktivitas sosial apa pun dengan NPC itu, termasuk SO-02. |

NPC ID yang ada: 101 Xiang Bai (dosen), 102 Li Haoran, 103 Yang Mei, Edelweiss (cek ID di `tbl_npc_list`).

## Kolom baru lain

| Tabel | Kolom | Default | Untuk |
|---|---|---|---|
| `tbl_player_stats` | `app_literacy INTEGER` | 0 | AL |
| `tbl_player_profile` | `snack_stock INTEGER` | 5 | SO-03 Berbagi Camilan |
| `tbl_player_profile` | `apps_learned TEXT` | `''` | daftar kode aplikasi yang sudah dipelajari (UR-05), dipisah koma |

"Hari tanpa sosial" (aturan MH −5 di `03`) **tidak** butuh kolom: turunkan dari `SocialManager.relations`
— benar bila tidak satu pun relasi punya `interactedToday == true` saat evaluasi akhir hari. Hitung sebelum
`SocialManager.ProsesAkhirHari()` me-reset flag tersebut.

Semua kolom ini wajib ditambahkan juga ke tabel save paralelnya dan ke `SaveManager`.
