# ST-MS2 — PRESENTASI PROPOSAL (Main Story, Hari 16–17)

**Konvensi naskah** sama dengan `day4_dua_wajah_v2.md` dan `st_ms1_penugasan.md`. Gerbang memakai nama kunci config.
Pilihan sosial memakai kode respons yang sudah ada (kunci `*_pct` di `03`), bukan angka baru.

**Jenis event:** main story, ukuran **M** (3 adegan), wajib dilalui, tanpa gate Guanxi dan tanpa aturan
rumor/loneliness (`story_bible_dan_tabel_gate.md` §3, §6).

**Fungsi cerita:** ujian Mianzi pertama di depan kelas. Pemain melihat satu contoh yang benar (teman sekelas
menerima kritik dengan satu kalimat), lalu mengalami kritik yang sama untuk dirinya. Proyek Churn Graph hanya latar;
yang diuji adalah cara Devano menjawab, bukan isi teknisnya. Motif "bukti" (MS1: klaim tanpa data hanyalah opini;
sebut siapa yang membantu) dipanen di sini lewat dua hal: kritik atas sumber data, dan pertanyaan penutup
"siapa yang membantu?".

**Dasar data survei:** Q10 (37,5% menganggap membantah koreksi dosen di depan umum itu tabu), Q11 (halus + janji 41%,
lugas 28%, iyakan lalu bahas privat 25%), Q9 (44% sulit memahami penjelasan cepat dosen; ada jalur Inggris).

---

## METADATA EVENT

| Field | Nilai |
|---|---|
| ID | `ST-MS2` (alias numerik sementara `1501`, lihat Lampiran E) |
| Trigger | `BLOCK_START`, blok Pagi, **hari kerja pertama di dalam H16–H17** |
| Prioritas / ulang | 88 / `ONCE` |
| Syarat | `FLAG:ms_proyek_aktif` (keluaran ST-MS1, dijamin oleh batas keras H14). Tanpa gate lain |
| NPC | Xiang Bai (101). Li Haoran (102) opsional (`DONE:1130 && KNOWN:102 && PRESENT:102`). Teman sekelas Wang Siyuan sebagai figuran |
| Lokasi | Ruang kuliah teori (semua adegan); ruang kerja Xiang Bai, lantai tiga (Adegan 3, hanya cabang B) |
| Node | 16500–16599 |
| Kelas Pagi | AK-01 tetap berjalan normal setelah event (tidak ada efek stat tambahan dari event ini) |
| Saat event mulai | membaca dan **membekukan** `AT`, `AP`, `CE` pemain (dipakai untuk hasil) |
| Saat event selesai | `SET_FLAG ms2_selesai = 1`; satu dari `ms2_hasil_baik` / `_cukup` / `_buruk` |
| Efek angka | kode respons ke 101 (Pilihan 2); selebihnya tidak ada |
| Aturan Burnout | Burnout menghapus slot aktivitas, bukan event cerita. Event tetap terjadi; Devano hadir dengan baris keadaan (lihat Adegan 1) |

**Kenapa H16, bukan H15:** H15 Siang dipakai festival (event 6) dan baru enam hari kerja setelah MS1. H16 memberi
waktu persiapan terbanyak di dalam jendela bible (H15–17). H17 hanya cadangan; setelahnya libur Hari Nasional.

---

## ADEGAN 1 — URUTAN MAJU

*Ruang kuliah teori. Pagi.*

Proyektor sudah menyala sebelum Xiang Bai masuk. Di layar: daftar nama, tanpa nomor urut. Di meja dosen: satu kotak kayu kecil berisi potongan kertas terlipat.

Dia menggulung lengan kemejanya setengah, mengambil satu kertas, dan membacanya tanpa ekspresi.

XIANG BAI: "抽签。第一位：王思远。" *(Chōuqiān. Dì-yī wèi: Wáng Sīyuǎn. — "Undian. Yang pertama: Wang Siyuan.")*

Namaku diambil di urutan ketiga.

**[JIKA FLAG:ms1_tanya_publik]**
> XIANG BAI: "上次，有人当着全班问了问题。今天也一样，当着全班。" *(Shàng cì, yǒu rén dāngzhe quán bān wèn le wèntí. Jīntiān yě yíyàng, dāngzhe quán bān. — "Kali lalu ada yang bertanya di depan seluruh kelas. Hari ini sama saja, di depan seluruh kelas.")*
> Dia tidak melihat siapa pun saat mengatakannya. Itu cukup untuk membuat leherku panas.

**[JIKA FLAG:ms1_tanya_privat]**
> XIANG BAI: "有人先读了简报，再来问。今天看看读得有多细。" *(Yǒu rén xiān dú le jiǎnbào, zài lái wèn. Jīntiān kànkan dú de yǒu duō xì. — "Ada yang membaca brief dulu, baru bertanya. Hari ini kita lihat seberapa teliti membacanya.")*
> Dia tidak melihat siapa pun saat mengatakannya. Itu cukup untuk membuat telapak tanganku dingin.

**[JIKA BURNOUT atau STATUS aktif apa pun]**
> Aku bangun dengan kepala yang terasa dipinjam dari orang lain. Slideku sudah selesai sejak semalam, itu satu-satunya yang kupegang.

Wang Siyuan berdiri. Dia berbicara empat menit tentang jaringan distribusi, dengan suara yang pelan dan rata. Aku tidak mengikuti semuanya. Aku mengikuti Xiang Bai: tangan di belakang punggung, mata tidak lepas dari layar.

Siyuan selesai. Ruangan menunggu.

XIANG BAI: "图表的纵轴没有单位。" *(Túbiǎo de zòngzhóu méiyǒu dānwèi. — "Sumbu vertikal grafik tidak punya satuan.")*

WANG SIYUAN: "老师说得对，我回去改。" *(Lǎoshī shuō de duì, wǒ huíqù gǎi. — "Laoshi benar, saya perbaiki.")*

Itu saja. Satu kritik di depan dua puluh orang, satu kalimat balasan, dan Xiang Bai menulis sesuatu di buku catatannya. Tidak ada yang bernapas lebih keras. Siyuan duduk dengan punggung tegak.

**[JIKA DONE:1130 && KNOWN:102 && PRESENT:102]**
> Dari dua baris di depan, sebuah tangan mundur ke belakang kursi dan mengetuk meja dua kali. Haoran. Dia berbisik tanpa menoleh sepenuhnya.
>
> **[JIKA FLAG:e1401_lewat_haoran]**
> > HAORAN: "ok i'm checking the template BEFORE u ask this time 😅 slide 4. refs. two minutes?"
>
> **[JIKA FLAG:e1401_bantah_grup]**
> > HAORAN: "no pressure, but, uh, maybe we don't argue today lol. slide 4. refs. two minutes?"
>
> **[JIKA TIDAK ADA e1401_lewat_haoran / e1401_bantah_grup]**
> > HAORAN: "hey. slide 4. your refs. want me to look? two minutes."
>
> Aku ingat butir ketiga brief. Bantuan boleh. Dengan syarat.

> **▸ PILIHAN 1 — Dua Menit** *(hanya tampil bila blok di atas muncul)*
>
> **A. [Terima tawarannya]**
> > Aku menggeser ponselku ke belakang. Haoran memindai slide dengan jari di layar, tiga detik, lima detik.
> > HAORAN: "ok. figure numbers are off by one. fixed. that's it."
> > Dia mengembalikan ponselku. Dia tidak menunggu terima kasih.
> > HAORAN: "don't put my name on it. it's like a two-minute thing."
> > `flag: ms2_haoran_cek`
> > *(→ PILIHAN 1b)*
>
> **B. [Tolak dengan sopan]**
> > DEVANO: "I'm good. But thanks, really." *(dalam bahasa Inggris)*
> > Haoran mengangkat jempol tanpa menoleh.
> > *(→ ⤷ GABUNG ke Adegan 2)*

> **▸ PILIHAN 1b — Slide Terakhir** *(hanya bila `ms2_haoran_cek`)*
>
> Slide terakhirku bertuliskan 参考文献. *(Cānkǎo wénxiàn. — "Daftar pustaka.")* Di bawahnya ada ruang kosong.
>
> **A. [Tulis nama Haoran di slide terakhir]**
> > Aku mengetik: 感谢李浩然核对格式。 *(Gǎnxiè Lǐ Hàorán héduì géshì. — "Terima kasih kepada Li Haoran atas pemeriksaan format.")*
> > `flag: ms2_haoran_dicantumkan`
>
> **B. [Biarkan, sesuai permintaannya]**
> > Aku menutup laptopku. Itu permintaannya, dan itu urusan dua menit.
> > `flag: ms2_haoran_tak_disebut`

---

## ADEGAN 2 — GILIRANMU

*Ruang kuliah teori. Masih Pagi.*

Giliran kedua selesai. Xiang Bai menyebut namaku tanpa mengangkat kepala.

XIANG BAI: "Devano." *(dipanggil dengan nama Latin, satu kali)*

**[JIKA LP ≥ @lp_tier1]**
> Kakiku sudah bergerak sebelum perintahnya selesai. Aku berdiri di depan layar dengan pointer di tangan.

**[JIKA LP < @lp_tier1]**
> XIANG BAI: "英文可以。内容不能含糊。" *(Yīngwén kěyǐ. Nèiróng bù néng hánhú. — "Bahasa Inggris boleh. Isinya tidak boleh kabur.")*
> Aku tidak yakin itu pelonggaran atau peringatan. Mungkin dua-duanya.

Slide pertama hanya satu kalimat. Aku sengaja membuatnya begitu.

> *Setiap peringatan harus bisa menunjukkan dari mana ia berasal.*

Aku bicara empat menit. Tentang pelanggan yang pergi diam-diam, tentang sistem yang melihat tanda-tandanya lebih dulu, tentang jawaban yang selalu membawa sumbernya. Di slide kelima ada graf: titik-titik pelanggan, peristiwa, keluhan, dengan garis di antaranya. Titik yang punya sumber berwarna gelap. Yang tidak punya, abu-abu.

Aku selesai. Tidak ada tepuk tangan, karena memang tidak ada yang mengharapkannya.

Xiang Bai mengangkat kepalanya untuk pertama kali sejak aku berdiri.

### Pertanyaan pertama

**[JIKA LP < @lp_tier1]**
> *(Xiang Bai menanyakan setiap pertanyaan dua kali: bahasa Mandarin dulu, lalu bahasa Inggris, tanpa nada berbeda.)*

XIANG BAI: "为什么用图，而不是普通的表格？" *(Wèishénme yòng tú, ér bú shì pǔtōng de biǎogé? — "Mengapa memakai graf, bukan tabel biasa?")*

**[JIKA AT ≥ @ms2_at_min]**
> Aku sudah menyiapkan jawaban ini sejak hari penugasan. Hubungan antara pelanggan, peristiwa, dan keluhan itulah isinya. Di tabel, hubungan itu harus ditebak. Di graf, ia terlihat.
> Xiang Bai mengangguk. Setengah senti.
> XIANG BAI: "继续。" *(Jìxù. — "Lanjutkan.")*
> `(hasil sementara: at_ok = 1)`

**[JIKA AT < @ms2_at_min]**
> Aku berkata bahwa graf lebih jelas dilihat. Lebih bagus.
> Xiang Bai menunggu dua detik, seolah kalimatku masih berjalan.
> XIANG BAI: "好看不是理由。" *(Hǎokàn bú shì lǐyóu. — "Bagus dilihat bukan alasan.")*
> Dia menulis sesuatu. Aku tidak melihat apa.
> `(hasil sementara: at_ok = 0)`

### Pertanyaan kedua

XIANG BAI: "这个预警，你自己跑过吗？" *(Zhège yùjǐng, nǐ zìjǐ pǎo guò ma? — "Peringatan ini, sudah kamu jalankan sendiri?")*

**[JIKA AP ≥ @ms2_ap_min]**
> AKU: "跑过。用样本数据，结果在第六页。" *(Pǎo guò. Yòng yàngběn shùjù, jiéguǒ zài dì-liù yè. — "Sudah. Dengan data sampel, hasilnya di halaman enam.")*
> Aku menunjuk layar. Xiang Bai melihat halaman enam lebih lama daripada halaman mana pun.
> XIANG BAI: "嗯。" *(Èn. — "Hm.")*
> `(hasil sementara: ap_ok = 1)`

**[JIKA AP < @ms2_ap_min]**
> Aku berkata bahwa bagian itu belum sempat dijalankan penuh.
> XIANG BAI: "没跑过的，叫设想。" *(Méi pǎo guò de, jiào shèxiǎng. — "Yang belum dijalankan namanya gagasan.")*
> Itu bukan kalimat marah. Itu kalimat klasifikasi. Entah kenapa itu lebih menyakitkan.
> `(hasil sementara: ap_ok = 0)`

### Kritik

Xiang Bai memutar laptop kecilnya sedikit, melihat slide keenam, lalu menatapku.

XIANG BAI: "第二个数据来源是一篇博客。博客不是证据。" *(Dì-èr ge shùjù láiyuán shì yì piān bókè. Bókè bú shì zhèngjù. — "Sumber data kedua adalah sebuah blog. Blog bukan bukti.")*

Dia mengatakannya dengan nada yang sama dengan semua kalimat tadi. Aku sadar bahwa itu justru yang membuatnya berat. Dua puluh kepala di belakangku sedang menunggu apa yang akan kulakukan dengan kalimat itu.

Blog itu memang mengutip laporan resmi. Aku tahu itu. Laporannya ada di tabku, entah di mana.

### ▸ PILIHAN 2 — Di Depan Dua Puluh Orang

**A. [Jelaskan bahwa blog itu mengutip laporan resmi]**
> AKU: "老师，这篇博客引用的是官方报告。" *(Lǎoshī, zhè piān bókè yǐnyòng de shì guānfāng bàogào. — "Laoshi, blog ini mengutip laporan resmi.")*
>
> **[JIKA FLAG:e1401_bantah_grup]**
> > XIANG BAI: "我上次说过。" *(Wǒ shàng cì shuō guò. — "Sudah saya katakan kali lalu.")*
> > Aku tidak perlu bertanya apa yang dia maksud. Kalimat tentang "hubungi saya secara pribadi" kembali di kepalaku dengan sendirinya.
>
> **[SELAIN ITU]**
> > XIANG BAI: "报告在哪里？" *(Bàogào zài nǎlǐ? — "Laporannya di mana?")*
> > Aku menggeser trackpad. Tab itu ada, tapi tidak bisa kutemukan dalam waktu yang pantas.
>
> XIANG BAI: "下次带着原件来。" *(Xià cì dàizhe yuánjiàn lái. — "Lain kali bawa aslinya.")*
> Kalimat itu tidak keras. Tidak ada yang menoleh. Tapi sepasang bahu di barisan depan turun sedikit, seperti orang yang lega bukan dirinya.
> `flag: ms2_mianzi_bantah`
> `efek: response_code GROUP_ARGUE_PUBLIC ke 101 (kunci wechat_group_argue_pct; lihat Lampiran E, S3). mianzi_ok = 0`

**B. [Terima di depan, tanyakan setelah kelas]**
> AKU: "谢谢老师。我会更换。课后可以请教您吗？" *(Xièxie lǎoshī. Wǒ huì gēnghuàn. Kèhòu kěyǐ qǐngjiào nín ma? — "Terima kasih, Laoshi. Saya akan menggantinya. Bolehkah saya bertanya kepada Anda setelah kelas?")*
> XIANG BAI: "十二点半。" *(Shí'èr diǎn bàn. — "Setengah satu.")*
> Itu jam kerjanya. Aku tidak perlu bertanya di mana.
> `flag: ms2_mianzi_terima`
> `efek: response_code DECLINE_PUBLIC_YES ke 101 (kunci decline_public_yes_laoshi_pct). mianzi_ok = 1. Adegan 3 membuka cabang kunjungan jam kerja`

**C. [Terima, dan sebut janji]**
> AKU: "谢谢老师。放假前我补上替代来源，发到智学通。" *(Xièxie lǎoshī. Fàngjià qián wǒ bǔshàng tìdài láiyuán, fā dào Zhìxuétōng. — "Terima kasih, Laoshi. Sebelum libur saya lengkapi sumber penggantinya dan kirim ke Zhixuetong.")*
> Xiang Bai menulis sesuatu. Kali ini aku melihat tulisannya: satu garis, lalu sebuah angka. Tanggal.
> XIANG BAI: "好。" *(Hǎo. — "Baik.")*
> Aku baru sadar bahwa aku baru saja membuat janji, dan bahwa "sebelum libur" tinggal dua hari.
> `flag: ms2_mianzi_janji`, `flag: ms2_janji_sumber`
> `efek: response_code DECLINE_SOFT_PROMISE ke 101 (kunci decline_soft_promise_laoshi_pct). mianzi_ok = 1. Janji aktif sampai akhir H17; lihat Lampiran B (pemenuhan)`

### Pertanyaan penutup

Xiang Bai menutup buku catatannya. Itu pertanda bahwa semua yang tadi bisa dihitung, dan satu hal lagi tidak.

XIANG BAI: "有谁协助了你？请说出名字。" *(Yǒu shéi xiézhù le nǐ? Qǐng shuōchū míngzi. — "Siapa yang membantumu? Sebutkan namanya.")*

Itu pertanyaan yang sama untuk semua orang. Aku tahu itu karena Siyuan tadi menjawab dengan satu nama, dan Zhang Yue juga.

**[JIKA ms2_haoran_dicantumkan]**
> AKU: "李浩然，他核对了格式。" *(Lǐ Hàorán, tā héduì le géshì. — "Li Haoran, dia memeriksa formatnya.")*
> Slide terakhirku sudah mengatakannya. Xiang Bai melirik layar, lalu kembali padaku.
> XIANG BAI: "很好。" *(Hěn hǎo. — "Bagus.")*
> Dua baris di depan, seorang laki-laki menyembunyikan wajahnya di balik kerah kemejanya yang tidak rata.

**[JIKA ms2_haoran_tak_disebut]**
> *(→ PILIHAN 3)*

**[SELAIN ITU]**
> AKU: "没有。" *(Méiyǒu. — "Tidak ada.")*
> Xiang Bai mengangguk dan menulis satu kata.

> **▸ PILIHAN 3 — Nama yang Tidak Ada di Slide** *(hanya bila `ms2_haoran_tak_disebut`)*
>
> **A. [Sebut Haoran sekarang]**
> > AKU: "李浩然，他看过格式。我没有写在幻灯片上。" *(Lǐ Hàorán, tā kàn guò géshì. Wǒ méiyǒu xiě zài huàndēngpiàn shàng. — "Li Haoran, dia memeriksa formatnya. Saya tidak menuliskannya di slide.")*
> > XIANG BAI: "下次写在幻灯片上。" *(Xià cì xiě zài huàndēngpiàn shàng. — "Lain kali tulis di slide.")*
> > Dua baris di depan, Haoran menoleh setengah, matanya lebar. Dia tidak mengucapkan apa-apa, tapi mulutnya berbentuk "dude".
> > `flag: ms2_bantuan_disebut_terlambat`
>
> **B. [Diam]**
> > AKU: "没有。" *(Méiyǒu. — "Tidak ada.")*
> > Xiang Bai menatapku dua detik. Aku tidak berani membaca arti dua detik itu.
> > XIANG BAI: "好。" *(Hǎo. — "Baik.")*
> > Itu "baik" yang paling sulit kudengar hari itu.
> > `flag: ms2_bantuan_tak_disebut`

---

## ADEGAN 3 — SETELAH KELAS

*Ruang kuliah, lalu lorong. Siang.*

**[JIKA CE ≥ @gate_d4_ce_high]**
> Aku merapikan slide, menutup laptop, dan berdiri sampai Xiang Bai selesai membereskan mejanya. Aku menunduk sedikit saat dia lewat. Hal kecil, dan seisi ruangan melakukannya tanpa dipikirkan.
> `(hasil sementara: ce_ok = 1)`

**[SELAIN ITU]**
> Aku sudah memasukkan laptop ke tas sebelum Xiang Bai selesai berbicara pada Zhang Yue. Dia tidak berkata apa-apa. Tapi tangan yang memegang spidol berhenti sepersekian detik, dan aku baru sadar itu karena aku.
> `(hasil sementara: ce_ok = 0)`

**[JIKA FLAG:ms2_mianzi_terima]**
> *(→ cabang jam kerja, di bawah)*

**[SELAIN ITU]**
> *(→ ⤷ GABUNG: PENENTUAN HASIL)*

### Cabang jam kerja — hanya `ms2_mianzi_terima`

Pukul dua belas empat puluh. Pintu ujung lorong dosen masih terbuka. Cangkir porselen putih di sudut meja, uapnya sudah hampir habis.

**[JIKA FLAG:e1401_iyakan_privat]**
> XIANG BAI: "你上次也是私下来的。" *(Nǐ shàng cì yě shì sīxià lái de. — "Kali lalu kamu juga datang secara pribadi.")*
> Dia tidak menambahkan apa-apa. Aku memutuskan itu pujian.

AKU: "老师，请问什么样的来源可以用？" *(Lǎoshī, qǐngwèn shénme yàng de láiyuán kěyǐ yòng? — "Laoshi, sumber seperti apa yang bisa dipakai?")*

XIANG BAI: "论文。官方报告。可复核的数据。" *(Lùnwén. Guānfāng bàogào. Kě fùhé de shùjù. — "Makalah. Laporan resmi. Data yang bisa diperiksa ulang.")*

Tiga hal, tiga kata. Aku menuliskannya di ponsel tanpa diminta.

**[JIKA FLAG:ms1_teh]**
> Dia menuang teh ke dua cangkir tanpa menoleh. Cangkir kedua sudah ada di sana, seolah-olah memang disiapkan.

XIANG BAI: "还有一点。" *(Hái yǒu yì diǎn. — "Satu lagi.")*

XIANG BAI: "你当着全班说'我会更换'。很好。" *(Nǐ dāngzhe quán bān shuō 'wǒ huì gēnghuàn'. Hěn hǎo. — "Kamu bilang 'saya akan menggantinya' di depan seluruh kelas. Bagus.")*

`flag: ms2_jam_kerja`

### ⤷ GABUNG — PENENTUAN HASIL

*Event menghitung hasil dari empat pemeriksaan:*
*`at_ok`, `ap_ok`, `ce_ok`, dan `mianzi_ok` (B atau C = 1, A = 0). Rumus ada di Lampiran B.*

**[HASIL: baik → `ms2_hasil_baik`]**
> Aku keluar dari ruang kuliah dengan perasaan bahwa tidak ada yang runtuh. Itu bukan perasaan menang. Itu perasaan sesuatu yang bisa dipertahankan.
> Satu pesan masuk saat aku menuruni tangga.
> XIANG BAI (Tongxin): "反馈已发到智学通。周三前读完。" *(Fǎnkuì yǐ fā dào Zhìxuétōng. Zhōusān qián dú wán. — "Umpan balik sudah diunggah di Zhixuetong. Baca sebelum Rabu.")*
> Tidak ada kata pujian. Tapi dia menulis "baca sebelum Rabu", bukan "baca". Itu berarti dia menunggu aku membacanya.

**[HASIL: cukup → `ms2_hasil_cukup`]**
> Aku keluar dari ruang kuliah dengan kepala yang terasa dua ukuran lebih besar. Bukan gagal. Tapi bukan juga yang kuharapkan.
> XIANG BAI (Tongxin): "有基础，但不稳。放假前把第二部分改好。" *(Yǒu jīchǔ, dàn bù wěn. Fàngjià qián bǎ dì-èr bùfen gǎi hǎo. — "Ada dasarnya, tapi belum stabil. Perbaiki bagian kedua sebelum libur.")*
> Dua kalimat, tanpa tanda seru. Tapi ada tenggat, dan tenggat berarti dia masih menganggap ini layak diperbaiki.

**[HASIL: buruk → `ms2_hasil_buruk`]**
> Aku berdiri di tangga lama sekali. Orang-orang melewatiku. Tidak ada yang menyentuhku, dan itu pun kebaikan kecil.
> XIANG BAI (Tongxin): "第二、第三部分重做。放假前提交。" *(Dì-èr, dì-sān bùfen chóngzuò. Fàngjià qián tíjiāo. — "Bagian kedua dan ketiga dikerjakan ulang. Kumpulkan sebelum libur.")*
> Dia menulisnya dengan kalimat yang sama pendek seperti biasa. Aku memutuskan bahwa ketenangan itu lebih mudah ditanggung daripada kemarahan.

**[SEMUA HASIL]**
> Ponselku bergetar sekali lagi. Notifikasi 智学通: satu halaman baru, dengan judul proyekku di bagian atas dan sebuah kolom komentar di bawahnya. Kosong, belum ada isi.
> Aku membukanya, melihat judul yang kuketik di brief itu, lalu menutupnya.

`flag: ms2_selesai`
`efek: HUD tugas "Proyek Bimbingan": pembaruan status (hasil proposal); tidak ada perubahan stat`

*(Event selesai. Pemain lanjut ke blok berikutnya seperti biasa.)*

---

## LAMPIRAN A — DAFTAR FLAG

| Flag | Disetel di | Dibaca oleh |
|---|---|---|
| `ms2_selesai` | Penutup | Gate ST-MS3 (aman: pasti ada) |
| `ms2_hasil_baik` / `_cukup` / `_buruk` | Penentuan hasil | ST-MS3 (baris pembuka), ST-MS4 (`ms4_telat` risiko), ST-MS5 (nada epilog) |
| `ms2_mianzi_bantah` / `_terima` / `_janji` | Pilihan 2 | ST-MS3, ST-MS5 (satu baris per nilai), ST-XB1 |
| `ms2_janji_sumber` | Pilihan 2 C | Pemenuhan janji (Lampiran B) |
| `ms2_haoran_cek` | Pilihan 1 A | ST-LH2 (satu baris: Haoran ingat) |
| `ms2_haoran_dicantumkan` | Pilihan 1b A | ST-LH2, ST-MS5 (epilog Haoran: namanya disebut) |
| `ms2_haoran_tak_disebut` | Pilihan 1b B | ST-LH2 (sama dengan `ms2_bantuan_tak_disebut`, bila tidak disebut kemudian) |
| `ms2_bantuan_disebut_terlambat` | Pilihan 3 A | ST-MS5 (satu baris: disebut walau terlambat) |
| `ms2_bantuan_tak_disebut` | Pilihan 3 B | ST-MS3, ST-MS5 (Xiang Bai "akhirnya tahu"; lihat Lampiran C) |
| `ms2_jam_kerja` | Adegan 3 (cabang B) | ST-XB1 (satu baris) |

Tidak ada flag yang dipakai sebagai gate. Semuanya hanya dibaca sebagai varian teks.

## LAMPIRAN B — EFEK DAN RUMUS HASIL

**Kunci config baru (dua, dengan rumus, bukan angka mentah):**

| Kunci | Default | Dasar |
|---|---|---|
| `ms2_at_min` | `AT` yang dicapai pemain pada H16 dengan asumsi: AK-01 setiap hari kerja Pagi (9 hari kerja sejak H1; nilai pasti dari simulasi) dan **tanpa** AK-03 | Angka naskah. Targetnya: sekitar 60% pemain dari empat arketipe lulus pemeriksaan ini. Kalibrasi lewat `05`, bukan di naskah |
| `ms2_ap_min` | `AP` yang dicapai pemain pada H16 dengan asumsi: AK-02 setiap Selasa dan Kamis Siang (3 sesi sejak H1) dan **tanpa** AK-05 | Sama dengan di atas |
| `CE` | memakai `gate_d4_ce_high` (= 25) yang sudah ada | tidak ada kunci baru |

**Rumus hasil** (dihitung di akhir Adegan 3):

| `mianzi_ok` | Jumlah dari {`at_ok`, `ap_ok`, `ce_ok`} | Hasil |
|---|---|---|
| 1 (B atau C) | ≥ 2 | `ms2_hasil_baik` |
| 1 | 1 | `ms2_hasil_cukup` |
| 1 | 0 | `ms2_hasil_buruk` |
| 0 (A) | ≥ 2 | `ms2_hasil_cukup` |
| 0 | ≤ 1 | `ms2_hasil_buruk` |

Artinya: **menerima kritik dengan baik** bisa menyelamatkan hasil satu tingkat; **membantah di depan umum** membatasi hasil paling tinggi `cukup`, bagaimanapun nilai teori dan prakteknya. Itu sengaja: Q10 menjadikan pelanggaran Mianzi sebagai kegagalan sosial, bukan akademik.

**Efek angka event ini:**

| Titik | Efek |
|---|---|
| Pilihan 2 A | `GROUP_ARGUE_PUBLIC` ke 101 (penalti dari `wechat_group_argue_pct`) |
| Pilihan 2 B | `DECLINE_PUBLIC_YES` ke 101 |
| Pilihan 2 C | `DECLINE_SOFT_PROMISE` ke 101, ditambah janji aktif (di bawah) |
| Lain-lain | tidak ada perubahan angka |

**Pemenuhan janji (hanya `ms2_janji_sumber`):** janji dianggap **ditepati** jika pemain menjalankan AK-03 (belajar mandiri) minimal satu kali antara akhir event dan akhir H17. Janji dicek di `END_OF_DAY` H17. Hasil memakai mekanisme janji yang sudah ada: ditepati (≤ 3 hari) → Guanxi Xiang Bai +5; diingkari → −10. Jika `tbl_promises` belum bisa menampung janji untuk NPC 101, simpan sebagai flag (`ms2_janji_ditepati` / `ms2_janji_ingkar`) dan terapkan Δ Guanxi lewat action code yang sama dengan `FULFILL_PROMISE`.

## LAMPIRAN C — CALLBACK UNTUK ST BERIKUTNYA

Arah baris, bukan teks final.

| Beat | Flag | Callback |
|---|---|---|
| ST-MS3 | `ms2_hasil_*` | Baris pembuka: nada Xiang Bai saat menjadwalkan ulang pemeriksaan |
| ST-MS3 | `ms2_bantuan_tak_disebut` | Satu baris: Xiang Bai menanyakan siapa yang membantu pada draf kedua; dia sudah tahu jawabannya |
| ST-MS4 | `ms2_hasil_buruk` | Risiko `ms4_telat` naik satu tingkat (varian teks; tanpa angka baru) |
| ST-MS5 | `ms2_mianzi_*` | Epilog Xiang Bai: satu baris tentang bagaimana pemain menerima kritik pertama |
| ST-XB1 | `ms2_jam_kerja` | Pemain yang datang jam kerja disebut "sudah tahu jalannya" |
| ST-LH2 | `ms2_haoran_cek`, `ms2_haoran_dicantumkan` | Haoran mengingat dua menit itu; yang namanya disebut dibalas dengan senyum yang bukan senyum biasa |

## LAMPIRAN D — KASUS UJI (BVA)

| No | Input | Hasil yang diharapkan |
|---|---|---|
| T1 | Hari 15 vs 16 vs 17 vs 18 | Tidak terpicu di H15 (tidak di jendela); terpicu H16 Pagi; hanya cadangan di H17; tidak terpicu di H18 (libur) |
| T2 | Pemain izin sakit H16 | Event terpicu di H17 Pagi (hari kerja pertama berikutnya di dalam jendela) |
| T3 | `AT = ms2_at_min − 1` vs `ms2_at_min` | at_ok = 0 vs 1; baris pertanyaan pertama berbeda |
| T4 | `AP = ms2_ap_min − 1` vs `ms2_ap_min` | ap_ok = 0 vs 1; baris pertanyaan kedua berbeda |
| T5 | `CE = gate_d4_ce_high − 1` vs `gate_d4_ce_high` | ce_ok = 0 vs 1; varian Adegan 3 berbeda |
| T6 | LP < `lp_tier1` | Xiang Bai mengulang setiap pertanyaan dalam bahasa Inggris, satu kali |
| T7 | Pilihan 2 A, `e1401_bantah_grup` vs tidak | Baris "我上次说过" vs "报告在哪里？" |
| T8 | Pilihan 2 B, `e1401_iyakan_privat` vs tidak | Baris "你上次也是私下来的" muncul vs tidak |
| T9 | Pilihan 2 C | Janji aktif; `ms2_janji_sumber` set |
| T10 | Pilihan 2 C, AK-03 dijalankan sebelum akhir H17 | Janji ditepati; Guanxi 101 +5 |
| T11 | Pilihan 2 C, AK-03 tidak dijalankan | Janji ingkar; Guanxi 101 −10 |
| T12 | `DONE:1130` tetapi Haoran AWAY (tidak ada pada H16) | Tidak ada tawaran Haoran; pertanyaan penutup selalu "没有" |
| T13 | Pilihan 1 B (tolak) | Tidak ada Pilihan 1b; pertanyaan penutup "没有" |
| T14 | Pilihan 1 A, 1b B, 3 A vs 3 B | `ms2_haoran_tak_disebut` + `ms2_bantuan_disebut_terlambat` vs `ms2_bantuan_tak_disebut` |
| T15 | mianzi_ok=1, jumlah {at,ap,ce} = 2 | `ms2_hasil_baik` |
| T16 | mianzi_ok=0, jumlah = 3 | `ms2_hasil_cukup` (batas atas) |
| T17 | mianzi_ok=1, jumlah = 0 | `ms2_hasil_buruk` |
| T18 | Event dimainkan dua kali (kembali ke save lama) | `ONCE`; tidak terpicu lagi |
| T19 | Burnout aktif pada H16 | Event terpicu; baris keadaan muncul; tidak ada efek angka |
| T20 | Simulasi 60 hari, empat arketipe | Target `05` tidak berubah; distribusi hasil: tidak ada arketipe yang selalu `buruk` atau selalu `baik` |

## LAMPIRAN E — KEPUTUSAN DIO

| # | Hal | Default |
|---|---|---|
| S1 | Jendela dan hari pemicu | H16 Pagi (hari kerja pertama di dalam H16–17). H15 dilewati agar pemain punya waktu persiapan; H17 hanya cadangan |
| S2 | `ms2_at_min` dan `ms2_ap_min` | Dua kunci config baru, bernilai angka naskah sampai ada simulasi. Target ~60% pemain lulus tiap pemeriksaan. Ini **satu-satunya angka baru** di event ini. Alternatif tanpa angka baru: pakai tier `lp_tier*` yang ada sebagai pembanding relatif, tetapi itu mencampur bahasa dengan akademik |
| S3 | Kode respons | Memakai `GROUP_ARGUE_PUBLIC`, `DECLINE_PUBLIC_YES`, `DECLINE_SOFT_PROMISE` dari event 1401. `GROUP_ARGUE_PUBLIC` bernama "grup" padahal ini kelas; sebaiknya agent mengganti nama kunci menjadi `ARGUE_PUBLIC` bila itu tidak merusak data lama |
| S4 | Janji dan jumlah janji | Pilihan 2 C menambah satu janji untuk Xiang Bai (menyuplai keputusan terbuka #4 bible: E1 butuh J ≥ 3). Pemenuhannya diperiksa lewat AK-03; bila `tbl_promises` belum bisa menampung NPC 101, simpan sebagai flag |
| S5 | ID | Alias `1501` (seri 15xx dipesan untuk ST-*). Mengikuti keputusan #5 bible |
| S6 | Haoran sebagai "bantuan" | Haoran hanya menolong memeriksa format, bukan isi (bantuan kecil). Isi proyek tetap milik Devano |
| S7 | Isi teknis | Churn Graph hanya latar. Ada satu kalimat tentang graf, dua pertanyaan Xiang Bai, satu kritik sumber. Tidak ada penjelasan teknis di naskah |
| S8 | Pilihan 2 A tidak berbiaya tambahan | Konsekuensinya hanya kode respons, batas hasil `cukup`, dan baris callback. Tidak ada penalti Guanxi tambahan |

## LAMPIRAN F — ASUMSI DUNIA YANG DITETAPKAN

Mengikuti kebiasaan kampus Tiongkok. Bukan data survei dan bukan kebijakan kampus nyata mana pun yang diverifikasi.

| Elemen | Ketetapan |
|---|---|
| Urutan presentasi | Diundi di kelas (抽签) dari kotak di meja dosen |
| Kritik terbuka | Xiang Bai mengkritik di depan kelas dengan nada datar; mahasiswa menjawab dengan satu kalimat penerimaan |
| Pertanyaan penutup | Selalu sama untuk semua: "Siapa yang membantumu? Sebutkan namanya." (konsekuensi butir ketiga brief) |
| Jam kerja | 12.30–13.30 hari kerja (sama dengan ST-MS1) |
| Bahasa | Xiang Bai mengizinkan bahasa Inggris untuk mahasiswa pertukaran, dan mengulang pertanyaan dalam dua bahasa |
