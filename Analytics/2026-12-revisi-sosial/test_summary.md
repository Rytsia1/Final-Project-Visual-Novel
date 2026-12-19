# Ringkasan Tes EditMode — Revisi Aturan Sosial 15 Des 2026

Dijalankan 20 Des 2026 dengan Unity 6000.3.16f1 batchmode (`-runTests -testPlatform EditMode`), setelah migrasi `ApplySocialRules15DesMigration`.
Hasil mentah: `test_results_editmode.xml`, log: `test_log.txt`.

| Total | Lolos | Gagal | Durasi |
|---|---|---|---|
| 237 | 237 | 0 | lihat `test_results_editmode.xml` |

Tes BVA baru `AturanSosial15DesBvaTests`: 33/33 lolos (termasuk skenario regresi 60 hari, hasilnya di `regresi_skenario_60hari.txt`).

## Kegagalan Fase 7i/7j: diselesaikan (keputusan 20 Des 2026: "Minor tak makan jatah")

Run pertama gagal di dua tes:
- `Fase7iMinorEventsBvaTests…T17`;
- `Fase7jPintuArcBvaTests…Case14`.

Keduanya karena drift AT PureSocial (11 vs 13).

Penyebabnya, pada H17 Siang ada tiga event yang memenuhi syarat sekaligus:
- minor 1463 "Besok Libur" (prioritas 62);
- pintu 1491 (50);
- EVT-8 "Belajar Bersama Li Haoran" (40, GX Haoran ≥ 40).

Dengan `event_max_per_trigger = 2`, EVT-8 tergeser. Dengan aturan baru, GX Haoran baru mencapai 40 tepat di H17.

**Perbaikan:**
- Kolom baru `tbl_events.counts_toward_cap` (default 1). Seed mengisi 0 untuk 21 minor event (1460–1466, 1470–1483).
- Simulator (`SimEventRunner`): minor event tetap tunduk pada pengecekan jatah (masih bisa ditunda bila blok sudah penuh, T16 tetap lolos), tetapi tidak menambah hitungan slot.
- Runtime (`EventManager`): setelah minor event selesai tanpa rantai, titik cek yang sama dievaluasi ulang untuk event berikutnya.
- Event pintu (1490–1495) tetap memakan jatah.

**Hasil:** tes tidak diubah dan sekarang lolos. AT/AP H60 PureSocial kembali 13/66, sama dengan 9 Des.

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
