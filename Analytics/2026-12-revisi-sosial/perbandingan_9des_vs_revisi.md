# Perbandingan Simulasi 60 Hari: 9 Des vs Revisi Aturan Sosial 15 Des 2026

**Sumber.** "9 Des" diambil dari file di `Analytics/` versi commit `2414252` (`telemetry_survey_*.csv`, `balancing_60d_summary.txt`, `arc_gate_and_e1_audit.txt`). "Revisi" diambil dari file di folder ini, hasil `RevisiSosialSimulationExport.Run`, dengan setup yang sama persis dengan dua tes asalnya. Kedua setup memuat dataset event dari DB: di Editor, `Run60Days` tanpa argumen dataset memakai dataset default dari `SimEventDatasetEditorRegistrar`.

**Kolom.**
- **n/a:** angka tidak tersedia di file 9 Des. Audit 9 Des tidak mencatat MH/PH, CE, atau hari pertama burnout/rumor.
- **Ending:** baru ada di revisi (Tabel 3.11). Versi 9 Des hanya punya kriteria "E1 lama" (G ≥ 2 NPC dengan GX ≥ 50).
- **Tabel A:** angka LP/CE/AT/AP adalah snapshot CSV hari ke-60.
- **Tabel B:** LP/AT/AP adalah nilai `day60*` dari audit, sama dengan file 9 Des. Kedua sumber ini memang berbeda sejak versi lama, misalnya PureAcademic 98/100 vs 89/91.

### A. Empat arketipe, setup `BalancingTargetVerificationTests` (sumber lama: `telemetry_survey_*.csv` 9 Des)

| Arketipe | Versi | Avg GX H31 | Avg GX H60 | MH terendah | PH terendah | Burnout pertama | Rumor maks (hari pertama) | UTS | LP/CE/AT/AP H60 | Ending |
|---|---|---|---|---|---|---|---|---|---|---|
| Balanced | 9 Des | 99.00 | 100.00 | 43 | 48 | - | L0 (-) | LULUS | 35/100/100/100 | belum ada |
| | Revisi | 82.0 | 88.8 | 51 | 48 | - | L0 (-) | LULUS | 35/100/100/100 | END_E1 (G=4, J=13, R=0, UAS LULUS) |
| PureAcademic | 9 Des | 4.50 | 0.00 | 6 | 12 | H2 | L3 (H15) | LULUS | 57/0/98/100 | belum ada |
| | Revisi | 7.3 | 0.0 | 5 | 9 | H2 | L3 (H33) | LULUS | 57/0/98/100 | END_E3 (G=0, J=1, R=2, UAS LULUS) |
| PureSocial | 9 Des | 86.75 | 100.00 | 33 | 9 | H7 | L0 (-) | GAGAL | 34/84/13/66 | belum ada |
| | Revisi | 75.0 | 80.0 | 33 | 9 | H7 | L1 (H16) | GAGAL | 34/78/13/66 | END_E2 (G=3, J=5, R=1, UAS GAGAL) |
| Penyendiri | 9 Des | 4.50 | 0.00 | 6 | 52 | H25 | L3 (H26) | LULUS | 32/12/100/100 | belum ada |
| | Revisi | 9.5 | 0.0 | 6 | 52 | H25 | L3 (H38) | LULUS | 32/12/100/100 | END_E3 (G=0, J=1, R=2, UAS LULUS) |

### B. Tujuh profil, setup `ArcGateAndEndingE1ReachabilityTests` (sumber lama: `arc_gate_and_e1_audit.txt` 9 Des)

| Profil | Versi | Avg GX H31 | Avg GX H60 | MH/PH terendah | Burnout (hari pertama / jumlah) | Rumor maks (hari pertama) | UTS | LP/CE/AT/AP H60 | Softlock | Beat EA selesai | Ending |
|---|---|---|---|---|---|---|---|---|---|---|---|
| Balanced | 9 Des | 99.0 | 100.0 | n/a | n/a / 0 | L0 (n/a) | PASS | 35/n/a/100/100 | 0 | 3/3 | belum ada (E1 lama G≥2: YA (4/4)) |
| | Revisi | 82.0 | 88.8 | 51/48 | - / 0 | L0 (-) | PASS | 35/100/100/100 | 0 | 3/3 | END_E1 (G=4, J=13, R=0, UAS LULUS) |
| PureAcademic | 9 Des | 4.5 | 0.0 | n/a | n/a / 42 | L3 (n/a) | PASS | 57/n/a/89/91 | 0 | 0/3 | belum ada (E1 lama G≥2: TIDAK (0/4)) |
| | Revisi | 7.3 | 0.0 | 5/9 | H2 / 41 | L3 (H33) | PASS | 57/0/89/91 | 0 | 0/3 | END_E3 (G=0, J=1, R=2, UAS LULUS) |
| PureSocial | 9 Des | 86.8 | 100.0 | n/a | n/a / 34 | L0 (n/a) | FAIL | 34/n/a/13/66 | 0 | 3/3 | belum ada (E1 lama G≥2: YA (4/4)) |
| | Revisi | 75.0 | 80.0 | 33/9 | H7 / 34 | L1 (H16) | FAIL | 34/78/13/66 | 0 | 3/3 | END_E2 (G=3, J=5, R=1, UAS GAGAL) |
| Penyendiri | 9 Des | 4.5 | 0.0 | n/a | n/a / 1 | L3 (n/a) | PASS | 32/n/a/91/91 | 0 | 0/3 | belum ada (E1 lama G≥2: TIDAK (0/4)) |
| | Revisi | 9.5 | 0.0 | 6/52 | H25 / 1 | L3 (H38) | PASS | 32/12/91/91 | 0 | 0/3 | END_E3 (G=0, J=1, R=2, UAS LULUS) |
| CasualBalanced | 9 Des | 79.3 | 92.8 | n/a | n/a / 0 | L0 (n/a) | PASS | 41/n/a/100/100 | 0 | 3/3 | belum ada (E1 lama G≥2: YA (4/4)) |
| | Revisi | 76.3 | 88.8 | 51/48 | - / 0 | L0 (-) | PASS | 41/96/100/100 | 0 | 3/3 | END_E1 (G=4, J=16, R=0, UAS LULUS) |
| FocusNpc_104_Edelweiss | 9 Des | 45.5 | 25.0 | n/a | n/a / 0 | L3 (n/a) | PASS | 43/n/a/94/94 | 0 | 2/3 | belum ada (E1 lama G≥2: TIDAK (1/4)) |
| | Revisi | 46.5 | 26.8 | 23/45 | - / 0 | L3 (H56) | PASS | 42/85/94/94 | 0 | 3/3 | END_E2 (G=1, J=6, R=1, UAS LULUS) |
| FocusNpc_102_Haoran | 9 Des | 57.5 | 31.0 | n/a | n/a / 0 | L3 (n/a) | PASS | 42/n/a/94/94 | 0 | 2/3 | belum ada (E1 lama G≥2: TIDAK (1/4)) |
| | Revisi | 46.8 | 29.3 | 23/45 | - / 0 | L3 (H56) | PASS | 42/78/94/94 | 0 | 2/3 | END_E2 (G=1, J=1, R=1, UAS LULUS) |

## Temuan

1. **Profil sosial tetap mencapai E1, tetapi Guanxi lebih rendah.** Balanced dan CasualBalanced mendapat END_E1 dengan G = 4 dan rumor 0, tetapi rata-rata GX H31 turun dari 99 ke 82 (Balanced). Penyebabnya, SO-02 kini hanya efektif bila DS ≥ 3 dan dibatasi Guanxi 25, sehingga spam pesan harian tidak lagi menaikkan GX.
2. **Rumor profil penyendiri meledak lebih lambat.** PureAcademic dan Penyendiri tetap sampai level 3 dan mendapat END_E3 (G = 0), tetapi puncaknya mundur dari H15/H26 ke H33/H38. Ini karena level kini dihitung dari RC tertinggi yang naik +5/hari setelah LN ≥ 90, bukan langsung dari LN. Ledakan hanya terjadi sekali, sesuai Tabel 3.6.
3. **PureSocial kini punya rumor level 1** (H16, akibat bolos IZ-03 yang memberi RC +5 ke semua NPC). PureSocial juga turun ke G = 3 dan mendapat END_E2 karena gagal UAS (AT 11). Stat akademik dan burnout sama dengan versi 9 Des (AT/AP H60 13/66, burnout 34), setelah minor event tidak lagi memakan jatah event per pemicu.
4. **Dua profil fokus satu NPC kena ledakan rumor di H56.** NPC yang tidak pernah ditemui menumpuk RC, sehingga keduanya berakhir E2 (G = 1). Karena RC di-nol-kan setelah ledakan, R di H60 kembali 1. Akibatnya pemain yang sempat kena ledakan masih bisa memenuhi syarat R ≤ 1 untuk E1, dan ini perlu dikonfirmasi.
5. **Tidak ada softlock di semua profil, dan beat arc Edelweiss tidak berkurang.** FocusNpc_104 justru naik dari 2/3 ke 3/3 (EA3 kini terpenuhi di H41).
