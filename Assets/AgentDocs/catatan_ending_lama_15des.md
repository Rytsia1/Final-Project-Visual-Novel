# Catatan ending lama (sebelum revisi 15 Des 2026)

Disalin apa adanya dari `tbl_endings` dan `tbl_dialogue_nodes` (cadangan `DbBackups/game_database.backup_20261220_pre_sosial.db`) sebelum `tbl_endings` diganti menjadi `END_E1`, `END_E2`, `END_E3` (Tabel 3.11, Opsi A).

- Empat ending per NPC kini menjadi **sumber epilog** (`tbl_epilogues`, kolom `source_ending_code`). Node aslinya (8101-8402) masih ada di `tbl_dialogue_nodes`.
- `END_SOLO_ACADEMIC` dan `END_DEFAULT_RETURN` dihapus dari `tbl_endings`. Node 8501-8602 masih ada di `tbl_dialogue_nodes` tetapi tidak dirujuk lagi; teksnya disimpan di bawah untuk dipakai ulang di E2 atau E3.

## END_XIANG_BAI — Ikatan Akademik & Mentor Sejati

- npc_id: 101
- start_node_id: 8101
- description: Xiang Bai menawarkan rekomendasi beasiswa riset jangka panjang untuk Devano.

**Node 8101 (Xiang Bai)**

> Hari ke-60. Di aula keberangkatan bandara internasional, Dosen Xiang Bai hadir mengenakan mantel resminya. Ia menyerahkan sebuah map bersampul emas. "Devano, ini surat rekomendasi beasiswa riset gabungan ke jenjang doktoral yang telah saya tandatangani. Kamu adalah mahasiswa paling berbakat dan beretika yang pernah saya bimbing. Pintu laboratorium saya akan selalu terbuka lebar untuk kepulanganmu."

**Node 8102 (Narator)**

> [ENDING: IKATAN AKADEMIK & MENTOR SEJATI]
> Devano menyelesaikan program pertukaran dengan pencapaian riset luar biasa di bawah bimbingan Dosen Xiang Bai. Hubungan mentor dan anak didik ini membuka gerbang karier akademik bertaraf internasional.

## END_LI_HAORAN — Duo Pengembang Perangkat Lunak

- npc_id: 102
- start_node_id: 8201
- description: Haoran dan Devano sepakat merintis proyek teknologi lintas negara.

**Node 8201 (Li Haoran)**

> Di peron stasiun kereta cepat, Li Haoran memelukmu erat sambil menahan haru. "Devano! Repository proyek kita semalam tembus 1.000 bintang di GitHub! Jangan lupa tiket pesawat liburan musim panas nanti ya, aku pasti datang ke Jakarta untuk makan sate bareng kamu!"

**Node 8202 (Narator)**

> [ENDING: DUO PENGEMBANG PERANGKAT LUNAK]
> Persahabatan kental antara Devano dan Li Haoran berkembang menjadi kolaborasi startup teknologi lintas negara. Jarak antarnegara tak memudarkan ikatan kokoh mereka.

## END_YANG_MEI — Resonansi Hati di Kota Asing

- npc_id: 103
- start_node_id: 8301
- description: Yang Mei melepas kepulangan Devano dengan janji saling mengunjungi.

**Node 8301 (Yang Mei)**

> Yang Mei menyerahkan sebuah gulungan sutra lukisan tangan yang ia buat semalaman. Lukisan itu menggambarkan siluet Devano memandangi lampion musim gugur di taman kampus. "Simpan ini, Devano... Setiap kali kamu melihat warna merah lampion ini, ingatlah bahwa ada seseorang di sini yang selalu mendoakan dan merindukanmu."

**Node 8302 (Narator)**

> [ENDING: RESONANSI HATI DI KOTA ASING]
> Kisah kasih dan resonansi jiwa antara Devano dan Yang Mei terukir indah melintasi samudera. Keduanya berjanji menjaga rasa yang bersemi selama musim pertukaran.

## END_EDELWEISS — Kemitraan Hangat Dua Perantau

- npc_id: 104
- start_node_id: 8401
- description: Edelweiss berjanji menemui Devano saat liburan semester di Indonesia.

**Node 8401 (Edelweiss)**

> Edelweiss tersenyum manis di pintu gerbang asrama, mengacungkan sebuah tiket penerbangan ke Indonesia. "Kamu kira kamu bisa kabur begitu saja, Devano Baskara? Dua minggu lagi aku libur semester, dan tugasku sebagai intel pribadimu akan berlanjut di Jakarta! Siapkan tour keliling kotamu ya!"

**Node 8402 (Narator)**

> [ENDING: KEMITRAAN HANGAT DUA PERANTAU]
> Keceriaan dan kehangatan Edelweiss melengkapi perjalanan Devano. Dua perantau tangguh ini saling menguatkan dalam ikatan yang penuh tawa dan masa depan cerah.

## END_SOLO_ACADEMIC — Penyelesaian Studi Cum Laude

- npc_id: -
- start_node_id: 8501
- description: Devano menyelesaikan program pertukaran dengan nilai akademik sempurna.

**Node 8501 (Devano Baskara Pratama)**

> Di podium auditorium utama kampus, nama Devano Baskara Pratama dipanggil sebagai lulusan program pertukaran berpredikat Cum Laude Tertinggi. Dengan nilai teori dan praktikum sempurna, seluruh dedikasi dan jam belajar larut malam terbayar lunas dalam lembar piagam kehormatan dekanat.

**Node 8502 (Narator)**

> [ENDING: PENYELESAIAN STUDI CUM LAUDE]
> Devano menuntaskan program pertukaran dengan keunggulan intelektual yang memukau seluruh dewan penguji. Reputasi kampusnya di tanah air terangkat tinggi.

## END_DEFAULT_RETURN — Akhir Masa Pertukaran Pelajar

- npc_id: -
- start_node_id: 8601
- description: Devano kembali ke tanah air dengan berbagai pengalaman adaptasi budaya.

**Node 8601 (Devano Baskara Pratama)**

> Koper hitam telah terkunci rapat di sudut kamar asrama. Menatap jendela kamar untuk terakhir kalinya, Devano merenungkan dua bulan penuh warna, adaptasi budaya, serta suka duka di negeri seberang. Sebuah lembaran hidup yang telah membentuknya menjadi pribadi yang lebih matang.

**Node 8602 (Narator)**

> [ENDING: AKHIR MASA PERTUKARAN PELAJAR]
> Devano melangkah mantap menuju pintu keberangkatan, membawa pulang sejuta kenangan, pengalaman hidup berharga, dan kedewasaan diri ke tanah air.
