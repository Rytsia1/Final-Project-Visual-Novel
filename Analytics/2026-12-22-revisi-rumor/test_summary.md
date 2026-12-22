# Ringkasan Tes EditMode: Revisi Rumor dan E1, 22 Des 2026

Dijalankan 22 Des 2026 dengan Unity 6000.3.16f1 batchmode (`-runTests -testPlatform EditMode`), setelah migrasi `ApplySocialRules15DesMigration`.
Hasil mentah: `test_results_editmode.xml`, log: `test_log.txt`.

| Total | Lolos | Gagal | Durasi |
|---|---|---|---|
| 272 | 272 | 0 | 29.5 detik |

`AturanSosial15DesBvaTests`: 68/68 lolos. Kasus baru dibanding 20 Des: 35.

## Kasus baru

| Tes | Yang diperiksa |
|---|---|
| `Rumor_DailyEffectPerLevel_Table36` | Level 0/1/2/3: Guanxi 0/-1/-1/-15, PH 0/0/-1/0, MH 0/0/-1/-10 |
| `Rumor_Level1_GuanxiFloorZero_UnknownNpcUntouched` | Guanxi 0 tetap 0; NPC belum dikenal tidak berubah |
| `Rumor_SocialCeGain_HalvedOnlyAtLevel2` | CE sosial penuh di level 1, setengah di level 2; nonsosial penuh di level 2 |
| `Rumor_SocialCeGain_NonPositiveUnchanged_MinOne` | CE nol atau negatif tidak diubah; gain minimum 1 |
| `Rumor_EventGuanxiLock_RuntimeAndSimulationAgree` | `min_guanxi` 19/20/21 di level 1 dan 2, ST-MS dan `fb_` tidak terkunci; runtime dan simulasi sama |
| `Rumor_ToastOnlyWhenLevelRises` | Teks toast hanya saat level naik ke 1 atau 2 |
| `Ending_E1RequiresNoExplosion` | Tanpa ledakan E1; pernah meledak E2; pernah meledak dan R=2 E3 |
| `SaveLoad_KeepsRumorExplodedFlag_AndEndingReadsIt` | `SaveManager` asli di atas salinan DB sementara: flag pulih dan dibaca ending |

Aktivitas nonsosial di katalog tidak ada yang memberi CE, jadi tes memberi AK-03 CE +5 khusus di dalam tes.

## Tes lama yang diperbarui

Run pertama: 270 lolos, 2 gagal (`Guanxi_Min50` untuk Guanxi 50 dan 51). Penyebabnya memang aturan baru.

| Tes | Sebelumnya | Sekarang | Alasan |
|---|---|---|---|
| `EventManagerConditionTests.Guanxi_Min50` | Konteks uji memakai rumor level 3 (default) | Rumor level 1 | Event `min_guanxi` 50 kini terkunci di level >= 2 (Tabel 3.6). Tes ini hanya menguji ambang Guanxi; ekspektasinya tidak diubah |
| `EventConditionTestRunner` kasus "Global Rumor N+1" (alat menu, bukan NUnit) | Level 2 diharapkan lolos | Level 2 diharapkan terkunci | Event uji punya `min_guanxi` 60. **Alat ini belum dijalankan ulang** |

## Belum diuji

Toast di layar belum dilihat di Play Mode. Yang diuji otomatis hanya teks dan kapan toast itu muncul.
