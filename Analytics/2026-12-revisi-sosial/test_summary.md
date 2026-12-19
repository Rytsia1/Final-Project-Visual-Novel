# Ringkasan Tes EditMode — Revisi Aturan Sosial 15 Des 2026

Dijalankan 20 Des 2026 dengan Unity 6000.3.16f1 batchmode (`-runTests -testPlatform EditMode`), setelah migrasi `ApplySocialRules15DesMigration`.
Hasil mentah: `test_results_editmode.xml`, log: `test_log.txt`.

| Total | Lolos | Gagal | Durasi |
|---|---|---|---|
| 237 | 235 | 2 | 27,4 dtk |

Tes BVA baru `AturanSosial15DesBvaTests`: 33/33 lolos (termasuk skenario regresi 60 hari, hasilnya di `regresi_skenario_60hari.txt`).

## Tes yang gagal (dibiarkan gagal; perlu keputusan)

Kedua kegagalan punya penyebab yang sama dan **bukan** kesalahan hitung aturan sosial. Tesnya tidak diubah karena kegagalan ini memperlihatkan perilaku nyata, bukan aturan lama yang sudah diganti.

1. `Fase7iMinorEventsBvaTests.Ev146xCase15_And_Ev147x_T16_T17_T18_Full60DaySimulation_Pass`.
   T17 [PureSocial]: AT H60 dengan minor event = 11, tanpa minor event = 13.
2. `Fase7jPintuArcBvaTests.Simulation60Days_AllFourArchetypes_ZeroStatDriftAndZeroSoftlock_Case14`.
   [PureSocial]: AT H60 dengan event pintu = 11, tanpa = 13.

**Penyebab** (dilacak hari demi hari dengan skrip diagnosa sementara, yang sudah dihapus):

- Pada H17 Siang ada tiga event BLOCK_START yang memenuhi syarat sekaligus:
  - minor 1463 "Besok Libur" (prioritas 62);
  - pintu 1491 "Ruang Latihan" (50);
  - EVT-8 "Belajar Bersama Li Haoran" (40, syarat GX Haoran ≥ 40, ONCE).
- `event_max_per_trigger = 2`, jadi salah satu tergeser. Bila 1463 dan 1491 ada, EVT-8 tidak jalan hari itu. Bila salah satunya dibuang, EVT-8 jalan.
- EVT-8 mengubah PH/AT/AP dan alur hari berikutnya.
- Dengan aturan baru, Guanxi Haoran mencapai 40 tepat di H17. Di versi 9 Des, hari itu tidak bertabrakan dengan event lain. Invarian "minor event/pintu tidak mengubah stat" selama ini lolos karena kebetulan jadwal, bukan karena dijamin.

**Pilihan:**
- (a) Minor event dan event pintu tidak memakan jatah `event_max_per_trigger`.
- (b) Event ber-stat (seperti EVT-8) diberi prioritas di atas minor/pintu.
- (c) Invarian tes dilonggarkan menjadi "tanpa softlock dan tanpa event ganda".

## Tes lama yang diperbarui (gagal karena aturannya memang berubah)

| Tes | Sebelumnya | Sekarang | Dasar |
|---|---|---|---|
| `SurveyActivitySimulationTests.ThresholdRules…` (SO-04 CE 39/40) | LN reduction 30 vs 50 | RC reduction 0 vs `rc_reduce_help` (50) | Tabel 3.7, keputusan #4; `loneliness_reduction` tidak dipakai lagi |
| `BalancingTargetVerificationTests.Balancing60Days…` | PureSocial rumor maks = 0 | ≤ 1 | Level dari RC tertinggi (RC 1–39 = L1); PureSocial bolos H16 → RC +5 ke semua NPC (keputusan #3) |
| `Fase7hLiburNasionalBvaTests` T20 | SO-02 1452-A menaikkan GX > 30 | SO-02 tercatat jalan (kuota WeChat), GX tetap 30 | SO-02 tidak menaikkan GX di atas `so02_guanxi_cap` = 25 |
| `Fase7eScriptBvaTests` Kasus 10 (1202-A) | SO-02 kedua di hari yang sama mereset DS | Tanpa efek: DS tetap, bukan tatap muka | SO-02 maksimal 1×/NPC/hari; SO-02 tidak efektif tidak mereset DS |

## Bug yang ditemukan dan diperbaiki saat menjalankan tes

- `SimEventRunner.ExecuteApplyActivity` dan `EventActionRunner` (APPLY_ACTIVITY dari event) tidak mengikuti aturan SO-02:
  - pesan kedua di hari yang sama mereset DS dan menandai tatap muka;
  - fallback (saat `Resolve` tidak valid) memberi Guanxi penuh tanpa batas 25 dan tanpa cek DS ≥ 3.
- Keduanya kini memakai `SocialRules.So02Delta` yang sama.
- Seed `aturan_sosial_15des_v1.sql`: node ending E1–E3 memakai `npc_id = 0`, karena `tbl_dialogue_nodes.npc_id` NOT NULL. Percobaan migrasi pertama di-rollback tanpa mengubah DB.
