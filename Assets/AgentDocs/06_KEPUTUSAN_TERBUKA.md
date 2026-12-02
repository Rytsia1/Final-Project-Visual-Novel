# 06 — Keputusan Terbuka

Hal-hal yang belum diputuskan Dio. **Pakai default-nya**, buat agar mudah diganti (config/flag), dan sebut di
laporan mana yang kamu pakai. Jangan bertanya dan berhenti hanya karena poin di sini.

| # | Pertanyaan | Default yang dipakai agen | Catatan untuk Dio |
|---|---|---|---|
| 1 | `app_literacy` jadi kolom stat baru atau cukup flag? | Kolom `tbl_player_stats.app_literacy` (0–4). | Didukung Q14 (69%), tapi mengubah skema Tabel 3.2 proposal. Kalau tidak mau mengubah skema, ganti ke flag `tbl_story_flags` per aplikasi. |
| 2 | Nilai respons menolak ajakan untuk **dosen** (Q11). | Sama dengan peer (kunci `decline_*_laoshi` sudah disediakan). | Data survei menilai "lugas" (28%) sedikit lebih tepat daripada "iyakan dulu, bahas privat" (25%). Itu persepsi mahasiswa Indonesia, bukan norma Tiongkok, dan bertentangan dengan narasi Mianzi di proposal. Untuk Laoshi sebaiknya pakai literatur Mianzi + sitasi, lalu isi kuncinya. |
| 3 | Ambang rumor lama (loneliness 50/80/100, rumor ≥ 80) vs ambang Q13 (40/60/75/90). | Efek per-NPC pakai Q13; rumor per-NPC mulai di ≥ 90; `globalRumorLevel` 0–3 tetap memakai 50/80/100 tapi dipindah ke config. | Dua skala ini bisa disatukan nanti. Hanya 22% responden menyebut "dianggap tertutup" dan 44% bilang mengurung diri tidak berdampak — rumor adalah mekanik dengan dukungan data paling lemah. |
| 4 | AT/AP: dibatasi 0–100 atau akumulasi tanpa batas (seperti kode sekarang)? | Batasi 0–100 (clamp di `ModifyStats`), lalu setel gain agar target `05` tercapai. | Proposal menyebutnya "akumulasi", kode tidak membatasi, sheet menulis 0–100. Batas 0–100 membuat ambang lulus bermakna dan seragam dengan stat lain. |
| 5 | Penghapusan AP +5 dari kelas wajib. | Ikuti sheet: AK-01 hanya AT. AP datang dari AK-02 (Sel & Kam) + AK-03/SO-04. | Bila AP jadi terlalu lambat untuk UTS, balancing boleh mengembalikan AP kecil di AK-01 — catat. |
| 6 | Musim dingin vs `WeatherSystem`. | Terpisah: jendela musim dingin hari 50–60 berbasis kalender; cuaca harian tidak diubah. | Alternatif: pengali PH hanya di hari `HujanBadai` selama jendela itu. |
| 7 | Jadwal lab Selasa & Kamis Siang wajib. | Ya. | Dasar: Q4b 81% kuliah/lab di siang hari. Bisa diganti jadwal lain lewat `locked_slot_rule`. |
| 8 | Pemilih NPC untuk aktivitas sosial. | Fase 3: tombol lama tetap ke Li Haoran (102). Fase 4: popup pemilih dari NPC yang sudah dikenal (relasi ada & `affection_state ≥ 0`). | Edelweiss & Yang Mei punya sprite; cek siapa yang sudah "dikenal" di hari tertentu lewat flag prolog. |
| 9 | Respons survei mayoritas mahasiswa gelar > 1 tahun; Devano mahasiswa pertukaran (2 dari 32 responden). | Tidak memengaruhi kode. | Masukkan ke batasan penelitian Bab 1/Bab 4. |
| 10 | Panjang teks penyusun pesan Tongxin. | Label pilihan saja + contoh pesan `[TODO-NARASI]`. | Dio menulis versi final. |
