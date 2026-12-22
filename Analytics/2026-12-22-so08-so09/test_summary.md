# Ringkasan Tes dan Simulasi: SO-08, SO-09, dan Label Sumber Rumor, 22 Des 2026

Unity 6000.3.16f1 batchmode, setelah migrasi `ApplySocialRules15DesMigration` di dua database.

| Total | Lolos | Gagal | Durasi |
|---|---|---|---|
| 301 | 301 | 0 | 28.4 detik |

`AturanSosial15DesBvaTests`: 97/97 lolos. Kasus baru: 29 (sebelumnya total 272).

## Kasus baru

| Tes | Yang diperiksa |
|---|---|
| `So08_ReducesRc15_AlsoForXiangBai` | RC 0/14/15/16/100 menjadi 0/0/0/1/85, untuk Xiang Bai dan Li Haoran; 1 slot |
| `So08_XiangBai35_ThreeTalksClearRumorToLevel0` | RC 35 menjadi 20, 5, 0; level rumor 0 |
| `So08_IsFaceToFace_LnZeroAndDsReset_OnlyRumorAndSlotCost` | LN 0 dan DS 0 di akhir hari; PH, MH, CE, Guanxi tidak berubah |
| `So09_ReducesRc20` | RC 0/19/20/21/100 menjadi 0/0/0/1/80; 1 slot |
| `So09_LnAndDsSameAsNoContact_AndRcRisesAgainAtLn90` | LN dan DS sama dengan hari tanpa kontak; RC naik lagi selama LN >= 90 |
| `So09_RejectedForLecturer_AllowedForEveryFriend` | Ditolak untuk Xiang Bai, boleh untuk tiga teman |
| `So08So09_TimeBlock` | SO-08 hanya Siang, SO-09 hanya Malam |
| `So08So09_AwayNpc_PhoneWorksTalkDoesNot` | Saat Yang Mei AWAY: SO-08 terkunci, SO-09 bisa |
| `So08So09_LockedWhenUnknownWithdrawnOrExploded` | Terkunci bila belum kenal, Menarik Diri, atau 3 hari setelah ledakan |
| `So08FulfillsPromise_So09DoesNot` | Janji bertemu ditepati lewat SO-08, tidak lewat SO-09 |
| `RumorBadge_OnlyWhenNpcContributes` | Label tidak ada di RC 0, ada di RC 1 dan 100 |
| `So08So09_DatabaseMatchesCodeCatalog` | Baris database sama dengan katalog di kode |

Run pertama: 300 lolos, 1 gagal (`So08So09_AwayNpc_PhoneWorksTalkDoesNot`). Penyebabnya penyiapan tes itu sendiri:
hari uji bergeser ke Hari 26, di luar masa AWAY Yang Mei (Hari 18-24). Hari uji ditetapkan ke Hari 20; pemeriksaannya tetap.

## Tes lama yang diperbarui

| Tes | Sebelumnya | Sekarang | Alasan |
|---|---|---|---|
| `SurveyActivitySimulationTests.DatabaseMigration_IdempotentAndNewSaveColumnsRoundTrip` | 27 baris aktivitas | 29 baris | SO-08 dan SO-09 masuk katalog. Aktivitas turunan survei tetap 25 |

## Tujuh profil simulasi

`metrics_revisi.csv`, semua telemetri, audit gerbang arc, dan regresi 60 hari identik byte demi byte dengan
`Analytics/2026-12-22-revisi-rumor/`. Profil simulasi memang tidak memakai SO-08 atau SO-09, jadi angka ini
**tidak** menunjukkan dampak kedua aktivitas itu pada pemain.

## Tampilan

`kartu_relasi_sumber_rumor.png`: render kartu relasi asli dengan data contoh. Alur klik di Play Mode belum dicoba.
