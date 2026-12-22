# Perbandingan Simulasi 60 Hari: 9 Des, 20 Des, dan 22 Des 2026 (revisi rumor)

**Versi yang dibandingkan**
- **9 Des:** sebelum revisi aturan sosial (`Analytics/` pada commit `2414252`).
- **20 Des:** revisi aturan sosial 15 Des (`Analytics/2026-12-revisi-sosial/`).
- **22 Des:** folder ini. Tambahannya: rumor level 1 dan 2 menurunkan Guanxi 1 per hari, level 2 memotong gain CE sosial 50% dan mengunci event `min_guanxi` >= 20, dan E1 menuntut rumor tidak pernah meledak.

**Cara membaca**
- Setup simulasi ketiga versi sama. Baris 9 Des dan 20 Des disalin dari `perbandingan_9des_vs_revisi.md`; baris 22 Des dari `metrics_revisi.csv` dan `arc_gate_and_e1_audit.txt`.
- **Hari di L1/L2/L3** dihitung dari kolom `GlobalRumorLevel` di telemetri (level pada akhir hari). Di aturan 9 Des level 3 bisa bertahan berhari-hari; sejak 20 Des level 3 hanya terjadi pada hari ledakan.
- **n/a:** tidak tersimpan di file 9 Des. Angka hari 9 Des di Tabel B untuk empat arketipe pertama diambil dari `telemetry_survey_*.csv`.

## A. Empat arketipe (setup `BalancingTargetVerificationTests`)

| Arketipe | Versi | Avg GX H31 | Avg GX H60 | MH terendah | PH terendah | Burnout pertama | Rumor maks (hari pertama) | UTS | LP/CE/AT/AP H60 | Ending | Hari di L1/L2/L3 | Pernah meledak |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| Balanced | 9 Des | 99.00 | 100.00 | 43 | 48 | - | L0 (-) | LULUS | 35/100/100/100 | belum ada | 0/0/0 | aturan belum ada |
|  | 20 Des | 82.0 | 88.8 | 51 | 48 | - | L0 (-) | LULUS | 35/100/100/100 | END_E1 (G=4, J=13, R=0, UAS LULUS) | 0/0/0 | TIDAK |
|  | **22 Des** | 82.0 | 88.8 | 51 | 48 | - | L0 (-) | LULUS | 35/100/100/100 | END_E1 (G=4, J=13, R=0, UAS LULUS) | 0/0/0 | TIDAK |
| PureAcademic | 9 Des | 4.50 | 0.00 | 6 | 12 | H2 | L3 (H15) | LULUS | 57/0/98/100 | belum ada | 4/2/46 | aturan belum ada |
|  | 20 Des | 7.3 | 0.0 | 5 | 9 | H2 | L3 (H33) | LULUS | 57/0/98/100 | END_E3 (G=0, J=1, R=2, UAS LULUS) | 14/32/1 | YA |
|  | **22 Des** | 5.5 | 0.0 | 5 | 9 | H2 | L3 (H33) | LULUS | 57/0/98/100 | END_E3 (G=0, J=1, R=2, UAS LULUS) | 14/32/1 | YA |
| PureSocial | 9 Des | 86.75 | 100.00 | 33 | 9 | H7 | L0 (-) | GAGAL | 34/84/13/66 | belum ada | 0/0/0 | aturan belum ada |
|  | 20 Des | 75.0 | 80.0 | 33 | 9 | H7 | L1 (H16) | GAGAL | 34/78/13/66 | END_E2 (G=3, J=5, R=1, UAS GAGAL) | 45/0/0 | TIDAK |
|  | **22 Des** | 73.0 | 72.3 | 33 | 9 | H7 | L1 (H16) | GAGAL | 34/78/13/66 | END_E2 (G=3, J=5, R=1, UAS GAGAL) | 45/0/0 | TIDAK |
| Penyendiri | 9 Des | 4.50 | 0.00 | 6 | 52 | H25 | L3 (H26) | LULUS | 32/12/100/100 | belum ada | 10/3/35 | aturan belum ada |
|  | 20 Des | 9.5 | 0.0 | 6 | 52 | H25 | L3 (H38) | LULUS | 32/12/100/100 | END_E3 (G=0, J=1, R=2, UAS LULUS) | 14/27/1 | YA |
|  | **22 Des** | 5.5 | 0.0 | 6 | 52 | H25 | L3 (H38) | LULUS | 32/12/100/100 | END_E3 (G=0, J=1, R=2, UAS LULUS) | 14/27/1 | YA |

## B. Tujuh profil (setup `ArcGateAndEndingE1ReachabilityTests`)

| Profil | Versi | Avg GX H31 | Avg GX H60 | MH/PH terendah | Burnout (hari pertama / jumlah) | Rumor maks (hari pertama) | UTS | LP/CE/AT/AP H60 | Softlock | Beat EA selesai | Ending | Hari di L1/L2/L3 | Pernah meledak |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| Balanced | 9 Des | 99.0 | 100.0 | n/a | n/a / 0 | L0 (n/a) | PASS | 35/n/a/100/100 | 0 | 3/3 | belum ada (E1 lama G≥2: YA (4/4)) | 0/0/0 | aturan belum ada |
|  | 20 Des | 82.0 | 88.8 | 51/48 | - / 0 | L0 (-) | PASS | 35/100/100/100 | 0 | 3/3 | END_E1 (G=4, J=13, R=0, UAS LULUS) | 0/0/0 | TIDAK |
|  | **22 Des** | 82.0 | 88.8 | 51/48 | - / 0 | L0 (-) | PASS | 35/100/100/100 | 0 | 3/3 | END_E1 (G=4, J=13, R=0, UAS LULUS) | 0/0/0 | TIDAK |
| PureAcademic | 9 Des | 4.5 | 0.0 | n/a | n/a / 42 | L3 (n/a) | PASS | 57/n/a/89/91 | 0 | 0/3 | belum ada (E1 lama G≥2: TIDAK (0/4)) | 4/2/46 | aturan belum ada |
|  | 20 Des | 7.3 | 0.0 | 5/9 | H2 / 41 | L3 (H33) | PASS | 57/0/89/91 | 0 | 0/3 | END_E3 (G=0, J=1, R=2, UAS LULUS) | 14/32/1 | YA |
|  | **22 Des** | 5.5 | 0.0 | 5/9 | H2 / 41 | L3 (H33) | PASS | 57/0/89/91 | 0 | 0/3 | END_E3 (G=0, J=1, R=2, UAS LULUS) | 14/32/1 | YA |
| PureSocial | 9 Des | 86.8 | 100.0 | n/a | n/a / 34 | L0 (n/a) | FAIL | 34/n/a/13/66 | 0 | 3/3 | belum ada (E1 lama G≥2: YA (4/4)) | 0/0/0 | aturan belum ada |
|  | 20 Des | 75.0 | 80.0 | 33/9 | H7 / 34 | L1 (H16) | FAIL | 34/78/13/66 | 0 | 3/3 | END_E2 (G=3, J=5, R=1, UAS GAGAL) | 45/0/0 | TIDAK |
|  | **22 Des** | 73.0 | 72.3 | 33/9 | H7 / 34 | L1 (H16) | FAIL | 34/78/13/66 | 0 | 3/3 | END_E2 (G=3, J=5, R=1, UAS GAGAL) | 45/0/0 | TIDAK |
| Penyendiri | 9 Des | 4.5 | 0.0 | n/a | n/a / 1 | L3 (n/a) | PASS | 32/n/a/91/91 | 0 | 0/3 | belum ada (E1 lama G≥2: TIDAK (0/4)) | 10/3/35 | aturan belum ada |
|  | 20 Des | 9.5 | 0.0 | 6/52 | H25 / 1 | L3 (H38) | PASS | 32/12/91/91 | 0 | 0/3 | END_E3 (G=0, J=1, R=2, UAS LULUS) | 14/27/1 | YA |
|  | **22 Des** | 5.5 | 0.0 | 6/52 | H25 / 1 | L3 (H38) | PASS | 32/12/91/91 | 0 | 0/3 | END_E3 (G=0, J=1, R=2, UAS LULUS) | 14/27/1 | YA |
| CasualBalanced | 9 Des | 79.3 | 92.8 | n/a | n/a / 0 | L0 (n/a) | PASS | 41/n/a/100/100 | 0 | 3/3 | belum ada (E1 lama G≥2: YA (4/4)) | n/a | aturan belum ada |
|  | 20 Des | 76.3 | 88.8 | 51/48 | - / 0 | L0 (-) | PASS | 41/96/100/100 | 0 | 3/3 | END_E1 (G=4, J=16, R=0, UAS LULUS) | 0/0/0 | TIDAK |
|  | **22 Des** | 76.3 | 88.8 | 51/48 | - / 0 | L0 (-) | PASS | 41/96/100/100 | 0 | 3/3 | END_E1 (G=4, J=16, R=0, UAS LULUS) | 0/0/0 | TIDAK |
| FocusNpc_104_Edelweiss | 9 Des | 45.5 | 25.0 | n/a | n/a / 0 | L3 (n/a) | PASS | 43/n/a/94/94 | 0 | 2/3 | belum ada (E1 lama G≥2: TIDAK (1/4)) | n/a | aturan belum ada |
|  | 20 Des | 46.5 | 26.8 | 23/45 | - / 0 | L3 (H56) | PASS | 42/85/94/94 | 0 | 3/3 | END_E2 (G=1, J=6, R=1, UAS LULUS) | 11/12/1 | YA |
|  | **22 Des** | 46.5 | 23.0 | 23/45 | - / 0 | L3 (H56) | PASS | 42/75/94/94 | 0 | 3/3 | END_E2 (G=1, J=7, R=1, UAS LULUS) | 11/12/1 | YA |
| FocusNpc_102_Haoran | 9 Des | 57.5 | 31.0 | n/a | n/a / 0 | L3 (n/a) | PASS | 42/n/a/94/94 | 0 | 2/3 | belum ada (E1 lama G≥2: TIDAK (1/4)) | n/a | aturan belum ada |
|  | 20 Des | 46.8 | 29.3 | 23/45 | - / 0 | L3 (H56) | PASS | 42/78/94/94 | 0 | 2/3 | END_E2 (G=1, J=1, R=1, UAS LULUS) | 11/12/1 | YA |
|  | **22 Des** | 46.8 | 23.0 | 23/45 | - / 0 | L3 (H56) | PASS | 42/68/94/94 | 0 | 2/3 | END_E2 (G=1, J=1, R=1, UAS LULUS) | 11/12/1 | YA |

## Jawaban

### 1. PureSocial: seberapa besar pengaruh Guanxi -1 per hari?

Rumornya tetap level 1 dari H16 sampai H60 (45 hari), sama seperti 20 Des.

| Hari | Versi | Xiang Bai | Li Haoran | Yang Mei | Edelweiss | Rata-rata | RC Xiang Bai |
|---|---|---|---|---|---|---|---|
| H15 | 20 Des | 19 | 98 | 100 | 100 | 79.25 | 0 |
| H15 | 22 Des | 19 | 98 | 100 | 100 | 79.25 | 0 |
| H24 | 20 Des | 10 | 100 | 100 | 100 | 77.50 | 10 |
| H24 | 22 Des | 3 | 99 | 92 | 99 | 73.25 | 10 |
| H31 | 20 Des | 0 | 100 | 100 | 100 | 75.00 | 35 |
| H31 | 22 Des | 0 | 99 | 96 | 97 | 73.00 | 35 |
| H41 | 20 Des | 5 | 100 | 100 | 100 | 76.25 | 35 |
| H41 | 22 Des | 0 | 99 | 99 | 99 | 74.25 | 35 |
| H60 | 20 Des | 20 | 100 | 100 | 100 | 80.00 | 35 |
| H60 | 22 Des | 0 | 96 | 98 | 95 | 72.25 | 35 |

- **Guanxi:** rata-rata H31 turun dari 75,0 ke 73,0, dan H60 dari 80,0 ke 72,3. Penurunan terbesar ada pada Xiang Bai: 20 menjadi 0 di H60. Tiga teman lain hanya turun 2 sampai 5 poin karena PureSocial terus menemui mereka.
- **Beat arc:** tidak berubah. EA1 H14, EA2 H26, EA3 H42 (3/3).
- **Ending:** tidak berubah, END_E2 (G=3, J=5, R=1). Penyebab E2 adalah gagal UAS, bukan rumor. Syarat E1 lainnya terpenuhi.

### 2. Apakah pemain punya cara wajar menurunkan RC Xiang Bai?

**Cara itu ada di game, tetapi UI tidak memberi tahu bahwa Xiang Bai sumber rumornya, dan profil PureSocial tidak pernah memakainya.** RC per NPC tidak ditampilkan di layar mana pun; yang terlihat hanya angka "Rumor -30" pada keterangan aktivitas.

Asal RC Xiang Bai di PureSocial:

| Hari | Penyebab | RC Xiang Bai |
|---|---|---|
| H16, H17 | bolos (IZ-03), +5 ke semua NPC | 10 |
| H29 | bolos (IZ-03), +5 | 15 |
| H30 | gagal UTS, +20 ke semua NPC | 35 |
| H30 sampai H60 | tidak ada yang menurunkan | 35 |

- Hadir kuliah (AK-01) dan pesan WeChat (SO-02) menurunkan Loneliness, tetapi tidak menurunkan RC.
- Yang menurunkan RC saat ini hanya SO-01 makan bersama (-30) dan SO-04 bantu tugas (-50 bila CE >= 40). Di UI, Xiang Bai muncul sebagai pilihan untuk keduanya.
- Hitungan dari telemetri (bukan hasil simulasi): RC 35 habis dengan satu kali SO-04 (CE PureSocial 76 di H31) atau dua kali SO-01. RC tiga teman lain sudah 0 sejak H36, jadi sesudah itu level rumor kembali 0.
- Di simulasi hal ini tidak terjadi karena `PickSocialTarget` sengaja hanya memilih teman, bukan dosen.
- Tabel 3.7 juga menyebut bicara singkat (-15) dan telepon (-20). Keduanya, yang paling wajar untuk dosen, belum ada di game (SO-08/SO-09).

### 3. Apakah Balanced dan CasualBalanced masih mendapat E1?

Ya. Keduanya END_E1 dengan G=4 dan rumor 0 selama 60 hari, dan semua angkanya sama dengan 20 Des.

### 4. Apakah ada beat arc Edelweiss yang jadi tidak tercapai?

Tidak. Jumlah beat dan harinya sama dengan 20 Des di semua profil. FocusNpc_102 tetap 2/3; EA3 sudah tidak tercapai sejak 9 Des.

## Temuan lain

1. **Level rumor tidak berubah di profil mana pun.** RC tidak bergantung pada Guanxi, jadi aturan baru hanya mengubah akibat rumor, bukan kapan rumor muncul.
2. **Syarat "tidak pernah meledak" belum menentukan ending di tujuh profil ini.** Empat profil meledak, tetapi tidak ada yang memenuhi syarat E1 lainnya: PureAcademic dan Penyendiri G=0 (E3), kedua FocusNpc G=1 (E2). Kasus "semua terpenuhi tetapi pernah meledak menjadi E2" hanya terbukti lewat tes BVA.
3. **FocusNpc paling terdampak.** Rata-rata Guanxi H60 turun dari 26,8 dan 29,3 menjadi 23,0. CE H60 turun 10 poin (85 ke 75, dan 78 ke 68) karena gain CE sosial dipotong di level 2. NPC yang jarang ditemui turun ke 0 sampai 3.
4. **Satu event hilang di FocusNpc_104:** EVT-1412 (ajakan Haoran, H46). Guanxi Haoran turun dari 33 ke 26, di bawah syarat 30. Ini akibat -1 per hari, bukan kunci event. J naik dari 6 ke 7, sesuai dengan satu janji yang tidak lagi dibuat lalu diingkari (disimpulkan dari angka, tidak ditelusuri per janji).
5. **Tidak ada softlock.** Burnout, UTS, UAS, LP, AT, dan AP sama dengan 20 Des di semua profil.
