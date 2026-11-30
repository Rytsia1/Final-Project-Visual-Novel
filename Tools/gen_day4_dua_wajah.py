# Generates Assets/Scripts/Editor/Seeds/day4_dua_wajah.sql from Assets/AgentDocs/day4_dua_wajah_v2.md
# Usage: python Tools/gen_day4_dua_wajah.py Assets/Scripts/Editor/Seeds/day4_dua_wajah.sql
import sys

E = 'Assets/Character/Edelweiss/Edelweiss.png'
Y = 'Assets/Character/Yang Mei/Yang Mei.png'
NODE0 = 12001
OPT0 = 12001
MAX_ID = 12999


def sub(han, pinyin, arti):
    return f'{han}\n<size=80%><i>{pinyin} — "{arti}"</i></size>'


def n(text, sp='', bg=''):
    return ('n', text, sp, bg)


def ed(text, bg=''):
    return ('s', 'Edelweiss', text, E, 104, bg)


def ym(text, bg=''):
    return ('s', 'Yang Mei', text, Y, 103, bg)


def dv(text, sp='', bg=''):
    return ('s', 'Devano', text, sp, 0, bg)


def when(cond, then_items, else_items=None):
    return ('if', cond, then_items, else_items or [])


def opt(label, branch, flag='', gx_npc=0, gx=0, ce=0, lp=0, cond='', action=''):
    return {
        'label': label,
        'branch': branch,
        'flag': flag,
        'gx_npc': gx_npc,
        'gx': gx,
        'ce': ce,
        'lp': lp,
        'cond': cond,
        'action': action,
    }


def c(title, options, sp='', npc=0):
    return ('c', title, sp, npc, options)


SCRIPT = [
    # =========================================================================
    # ADEGAN 1 — JALAN PULANG
    # =========================================================================
    when('FLAG:d4_ditunda', [
        n('Kemarin aku tidak keluar kamar sama sekali. Tubuhku menolak bangun, dan aku tidak punya cukup tenaga untuk membantahnya. Sore ini aku memaksakan diri keluar membeli makan. Jari tengahku berdenyut di balik plester baru. Laci meja asrama menjepitnya tadi pagi, waktu aku mencari sesuatu yang bisa dimakan.'),
    ], [
        n('Langit sudah berwarna oranye kotor waktu aku keluar dari gedung lab. Jari tengahku berdenyut di balik plester baru. Pintu lab tadi siang menutup sendiri tepat saat tanganku masih di kusennya. Tiga orang di ruangan itu, dan pintunya memilih jariku.'),
    ]),
    when('MH < 40', [
        n('Kepalaku terasa seperti diisi kapas basah. Aku lupa rasanya bangun tanpa alarm. Aku berjalan mengikuti kaki, bukan arah.'),
    ], [
        n('Capek, tapi jenis capek yang wajar. Jenis capek yang hilang setelah mie instan dan tidur delapan jam.'),
    ]),
    n('Lampu minimarket di depan Gedung C sudah menyala. Dari kejauhan aku melihat dua orang keluar dari pintunya.'),
    n('Yang satu kukenali dari kuncir dua bergelombangnya, dan dari cara jalannya yang selalu sedikit terlalu cepat. Dia menenteng dua kantong belanja yang kelihatan terlalu berat untuk tangannya.', E),
    n('Yang satu lagi lebih tinggi. Rambut merah yang diikat tinggi, pita putih besar, punggung tegak seperti sedang difoto meski tidak ada yang memotret. Di bahunya ada tas kanvas besar, jenis yang dipakai untuk membawa papan lukis.', Y),
    n('Komposisinya bagus. Dua siluet di depan lampu putih minimarket, satu bergerak, satu diam. Aku tidak mengangkat kamera. Belum sempat.'),
    n('Edelweiss melihatku duluan.', E),

    # =========================================================================
    # ADEGAN 2 — EDELWEISS MENYAPA
    # =========================================================================
    when('FLAG:d0_tolak_canda', [
        ed('Eh! Pak Apoteker!'),
    ], [
        when('FLAG:d0_sapa_formal && !FLAG:d0_tolak_canda', [
            ed('(memasang suara berat yang dibuat-buat) Devano Baskara Pratama, peserta program pertukaran!'),
        ], [
            ed('DEVANO!'),
        ]),
    ]),
    n('Dia setengah berlari ke arahku, lalu berhenti, berbalik, dan menyerahkan dua kantong belanjanya ke gadis berambut merah itu tanpa bertanya. Gadis itu menerimanya begitu saja, seperti sudah ratusan kali terjadi.', E),
    n('Waktu menjemputku dulu, dia tidak seperti ini. Hari itu dia ramah dengan hati-hati. Sekarang dia ramah seperti orang yang sedang di rumah sendiri.', E),
    when('FLAG:d4_edelweiss_chat', [
        ed('Akhirnya ketemu juga! Chat doang nggak cukup, tahu. Mukamu aja aku udah lupa.'),
    ], [
        ed('Kamu ke mana aja? Nggak kelihatan, chat juga nggak. Kukira kamu udah pulang ke Indonesia!'),
    ]),
    when('FLAG:d0_excited_antusias', [
        ed('Katanya punya daftar tempat foto. Udah berapa yang dicoret?'),
    ]),

    # PILIHAN 1 — Beberapa Hari Ini (semua opsi: Guanxi Edelweiss +5)
    c('Beberapa Hari Ini', [
        opt('[Jujur] "Kelas. Tiap hari kelas, pulang, tidur."', [
            dv('Kelas. Tiap hari kelas, pulang, tidur.'),
            ed('Ih, kayak mahasiswa beneran.'),
            n('Dia menepuk bahuku dua kali, seperti guru TK memuji muridnya.', E),
        ], flag='d4_sapa_jujur', gx_npc=104, gx=5),
        opt('[Bercanda] "Nyari spot foto sendiri. Soalnya ada yang janji mau nunjukin, tapi nggak muncul-muncul."', [
            dv('Nyari spot foto sendiri. Soalnya ada yang janji mau nunjukin, tapi nggak muncul-muncul.'),
            ed('Heh! Aku yang nggak muncul? Kamu yang nggak pernah keluar kamar!'),
            n('Dia menunjuk dadaku dengan telunjuk. Nada bossy-nya keluar penuh, dan kali ini dia tidak menariknya kembali.', E),
        ], flag='d4_sapa_canda', gx_npc=104, gx=5),
        opt('[Balik bertanya] "Kamu sendiri ke mana aja?"', [
            dv('Kamu sendiri ke mana aja?'),
            ed('Deadline. Tiga. Barengan.'),
            n('Untuk sedetik bahunya turun, dan aku melihat lingkar tipis di bawah matanya. Lalu dia mengangkat dagu lagi.', E),
            ed('Tapi udah beres semua dong!'),
        ], flag='d4_sapa_tanya', gx_npc=104, gx=5),
    ], sp=E, npc=104),

    n('Di belakangnya, gadis berambut merah itu masih memegang dua kantong belanja dan tas kanvasnya sendiri, menunggu dengan sabar. Edelweiss sepertinya baru ingat dia ada.', Y),

    # =========================================================================
    # ADEGAN 3 — PERKENALAN
    # =========================================================================
    n('Edelweiss menarik lengan gadis itu sampai dia berdiri di sebelahnya.', E),
    ed(sub('他就是我说的那个印尼交换生。', 'Tā jiù shì wǒ shuō de nàge Yìnní jiāohuànshēng.', 'Ini exchange student Indonesia yang kuceritain.')),
    n('Lalu dia berbalik padaku, dan suaranya naik satu oktaf.', E),
    ed('Dev, ini Yang Mei! Sahabatku. Ranking satu angkatan, tiap semester. Jago piano, jago viola, jago masak, jago lari, jago melukis juga! Bahasa Inggrisnya lancar banget, kayak orang bule. Pokoknya kalau ada lomba apa pun di kampus, tanya dia aja.'),
    n('Gadis itu tersenyum. Senyum yang rapi, tenang, seperti sudah diatur sebelum keluar rumah.', Y),
    when('CE >= 15', [
        n('Tapi bahunya naik sedikit setiap kali Edelweiss menyebut kata "jago". Tangannya mengeratkan pegangan di tali tas kanvas. Dia tersenyum seperti orang yang sedang menunggu sesuatu cepat selesai.', Y),
    ], [
        n('Sempurna, persis seperti kata Edelweiss. Sulit membayangkan orang seperti dia pernah salah tingkah.', Y),
    ]),

    # PILIHAN 2 — Pujian untuk Yang Mei ★
    c('Pujian untuk Yang Mei', [
        opt('[Kagum] "Serius ranking satu tiap semester? Keren banget!"', [
            dv('Serius ranking satu tiap semester? Keren banget!'),
            when('LP >= 10', [
                n('Aku menambahkan satu-satunya pujian Mandarin yang kuhafal dari aplikasi:', Y),
                dv(sub('好厉害！', 'Hǎo lìhai!', 'Hebat!')),
            ]),
            n('Senyum Yang Mei bertahan, tapi jadi sedikit lebih kaku di ujungnya. Dia menggeleng cepat.', Y),
            ym(sub('没有没有。', 'Méiyǒu méiyǒu.', 'Nggak, nggak.') + '\nShe is exaggerating. Really.'),
            ed('Nggak lebay! Dia juga pernah—'),
            n('Yang Mei menaruh tangan di lengan Edelweiss. Pelan, tapi cukup. Edelweiss berhenti.', Y),
        ], flag='d4_puji_kagum', gx_npc=103, gx=-2),

        opt('[Bercanda ke Edelweiss] "Kamu ngenalin dia kayak lagi jualan."', [
            dv('Kamu ngenalin dia kayak lagi jualan.'),
            ed('Apaan sih!'),
            n('Dia memukul lenganku, lalu menoleh ke Yang Mei dan menerjemahkan dengan nada protes:', E),
            ed(sub('他说我像在卖东西！', 'Tā shuō wǒ xiàng zài mài dōngxi!', 'Katanya aku kayak lagi jualan!')),
            n('Yang Mei menutup mulut dengan punggung tangan. Matanya menyipit. Dia menahan tawa, dan untuk sesaat bahunya turun.', Y),
        ], flag='d4_puji_canda', gx_npc=103, gx=3),

        opt('[Netral] Langsung memperkenalkan diri.', [
            when('LP >= 10', [
                dv(sub('你好，我叫 Devano。', 'Nǐ hǎo, wǒ jiào Devano.', 'Halo, namaku Devano.')),
                n('Kalimat pertama di aplikasiku. Aku sudah mengulangnya sampai bosan di kamar.', Y),
            ], [
                dv("Hi. I'm Devano."),
            ]),
            n('Yang Mei mengangguk sopan. Tangannya di tali tas sedikit mengendur.', Y),
            when('LP >= 10', [
                ym(sub('你好！', 'Nǐ hǎo!', 'Halo!')),
            ], [
                ym('Nice to meet you, Devano.'),
            ]),
        ], flag='d4_puji_netral', gx_npc=103, gx=1),

        opt('[Mengalihkan ke minatnya] Tunjuk tas kanvasnya. "Do you paint?"', [
            when('LP >= 10', [
                n('Kata Mandarin untuk <i>melukis</i> belum ada di daftar hafalanku, jadi aku memakai bahasa Inggris.', Y),
            ]),
            dv('Do you paint?'),
            n('Mata Yang Mei bergerak ke tasnya sendiri, lalu kembali padaku. Ada yang berubah di wajahnya. Senyumnya tidak lagi diatur.', Y),
            ym('Yes. I just came back from the studio.'),
        ], flag='d4_puji_alih', gx_npc=103, gx=3, ce=1, cond='CE >= 15'),
    ], sp=Y, npc=103),

    # =========================================================================
    # ADEGAN 4 — NAMA
    # =========================================================================
    n('Yang Mei memindahkan kantong belanja ke satu tangan dan mengulurkan tangan yang lain.', Y),
    when('LP >= 10', [
        ym(sub('你好。我……叫……杨梅。', 'Nǐ hǎo. Wǒ… jiào… Yáng Méi.', 'Halo. Namaku… Yang Mei.')),
        n('Dia mengucapkannya pelan, dengan jeda di antara kata. Kata-kata itu ada di halaman pertama aplikasiku, dan aku menangkap semuanya.', Y),
        n('Baru untuk kalimat berikutnya dia pindah ke bahasa Inggris.', Y),
        ym('Like the fruit, <i>yangmei</i>. Chinese bayberry.'),
        n('Kata Edelweiss tadi, bahasa Inggrisnya lancar. Dia bisa saja memakai bahasa Inggris sejak awal. Tapi kalimat pertama sengaja dia berikan dalam Mandarin yang bisa kupahami, lalu dia menungguku.', Y),
    ], [
        ym("Hi. I'm Yang Mei. Like the fruit, <i>yangmei</i>. Chinese bayberry."),
        n('Bahasa Inggrisnya rapi. Setiap kata di tempatnya, tanpa ragu, seperti sudah disusun sebelum keluar dari mulutnya. Lebih rapi dari punyaku.', Y),
    ]),
    ed('Buah merah kecil, asem-manis. Musimnya pas awal musim panas.'),

    # PILIHAN 3 — Menanggapi Nama ★
    c('Menanggapi Nama', [
        # Varian A (CE >= 15 -> GX +2) vs A (CE < 15 -> GX -2): pemain hanya melihat 1 tombol A yang sesuai
        opt('[Bercanda soal buah] Menanggapi soal buah yangmei.', [
            dv('So if I forget your name, I just remember the fruit?'),
            n('Aku mengatakannya pelan, dengan senyum. Dia sendiri yang membuka pintunya; aku cuma ikut masuk.', Y),
            ym(sub('对！', 'Duì!', 'Betul!') + '\nThat is how most people remember it.'),
            n('Dia tertawa kecil. Tawa sungguhan, bukan sopan santun.', Y),
        ], flag='d4_nama_canda', gx_npc=103, gx=2, cond='CE >= 15'),

        opt('[Bercanda soal buah] Menanggapi soal buah yangmei.', [
            dv("Like a fruit? That's a funny name."),
            n('Tawaku keluar sedikit lebih panjang dari yang seharusnya. Aku tidak bermaksud apa-apa.', Y),
            ym('…Yes. People say that a lot.'),
            n('Senyumnya tetap di tempat, tapi suaranya datar. Edelweiss melirikku sekilas.', Y),
        ], flag='d4_nama_canda', gx_npc=103, gx=-2, cond='CE < 15'),

        opt('[Tanya artinya] "Why did your parents choose that name?"', [
            dv('Why did your parents choose that name?'),
            n('Yang Mei kelihatan sedikit kaget ditanya. Lalu wajahnya melunak.', Y),
            when('LP >= 10', [
                n('Untuk cerita ini dia langsung memakai bahasa Inggris. Terlalu panjang untuk halaman pertama aplikasiku.', Y),
            ]),
            ym('My grandmother has a yangmei tree in her yard. My father said that when I was born, it was the only thing he could think of.'),
            ed('Aku baru tahu ceritanya, lho. Dua tahun temenan.'),
        ], flag='d4_nama_tanya', gx_npc=103, gx=3),

        # Varian C (LP >= 10 -> GX +2) vs C (LP < 10 -> GX +1): pemain hanya melihat 1 tombol C yang sesuai
        opt('[Mengulang namanya] Coba mengucapkan namanya.', [
            dv('Yáng Méi.'),
            n('Dua nada naik. Latihan nada adalah bab yang paling sering kuulang di aplikasi. Yang Mei mengangkat alis, lalu mengangguk.', Y),
            ym(sub('对！很好！', 'Duì! Hěn hǎo!', 'Betul! Bagus!')),
        ], flag='d4_nama_ulang', gx_npc=103, gx=2, cond='LP >= 10'),

        opt('[Mengulang namanya] Coba mengucapkan namanya.', [
            dv('Yāng… Mèi?'),
            n('Edelweiss cekikikan di balik tangannya. Yang Mei tidak ikut tertawa. Dia mengulang pelan, menggambar dua garis naik di udara dengan jarinya.', Y),
            ym('Yáng. Méi. Both are second tone. Like you are asking a question.'),
            dv('Yáng… Méi.'),
            ym('There you go!'),
            n('Yang malu di sini aku, bukan dia. Rasanya tidak terlalu buruk.', Y),
        ], flag='d4_nama_ulang', gx_npc=103, gx=1, cond='LP < 10'),
    ], sp=Y, npc=103),

    n('Dia mencoba namaku perlahan, seperti mencicipi sesuatu.', Y),
    ym('Devano…… De… wa… nuo?'),
    n('Edelweiss tertawa keras. Yang Mei meliriknya dengan tatapan yang jelas berarti <i>diam</i>.', Y),

    # =========================================================================
    # ADEGAN 5 — PUJIAN ★
    # =========================================================================
    when('LP >= 10', [
        n('Selama perkenalan tadi aku sudah memakai lebih banyak Mandarin daripada yang kupakai tiga hari terakhir digabung. Yang Mei tampaknya memperhatikan.', Y),
        ym(sub('你的中文很好！', 'Nǐ de Zhōngwén hěn hǎo!', 'Mandarinmu bagus!')),
        when('CE >= 15', [
            n('Aku baru mengucapkan tiga kalimat, dan semuanya dari halaman pertama aplikasi. Entah kenapa aku curiga semua orang asing yang bisa bilang <i>nǐ hǎo</i> pernah mendengar kalimat ini.', Y),
        ]),
    ], [
        ed(sub('梅，他是摄影师哦，走到哪儿都带着相机。', 'Méi, tā shì shèyǐngshī o, zǒu dào nǎr dōu dàizhe xiàngjī.', 'Mei, dia fotografer lho, bawa kamera ke mana-mana.')),
        ym('Really? A photographer? That is amazing.'),
    ]),

    # PILIHAN 4 — Menerima Pujian ★
    c('Menerima Pujian', [
        opt('[Berterima kasih] Terima pujiannya dengan santai.', [
            when('LP >= 10', [
                dv(sub('谢谢！', 'Xièxie!', 'Makasih!')),
            ], [
                dv('Thanks.'),
            ]),
            n('Yang Mei mengangguk. Wajar, ringan, tidak ada yang aneh.', Y),
        ], flag='d4_pujian_terima', gx_npc=103, gx=1),

        opt('[Merendah] Menangkis pujiannya dengan rendah hati.', [
            when('LP >= 10', [
                dv(sub('哪里哪里。', 'Nǎlǐ nǎlǐ.', 'Ah, nggak juga.')),
                n('Ungkapan itu ada di bab "Sopan Santun" di aplikasi. Aku tidak pernah menyangka akan memakainya secepat ini.', Y),
                n('Yang Mei berkedip. Lalu tertawa, sungguhan. Edelweiss menatapku seperti aku baru saja menumbuhkan kepala kedua.', Y),
                ed('Kamu ngomong kayak buku pelajaran!'),
                ym('(masih tertawa) Very polite!'),
            ], [
                dv("I'm still an amateur. I just like it."),
                n('Yang Mei tersenyum, kali ini sampai ke matanya, dan mengangguk pelan seperti sedang menyetujui sesuatu.', Y),
            ]),
        ], flag='d4_pujian_rendah', gx_npc=103, gx=2, ce=1),

        opt('[Bangga] Mengiyakan pujiannya dengan percaya diri.', [
            when('LP >= 10', [
                dv(sub('对！我……每天……学。', 'Duì! Wǒ… měitiān… xué.', 'Iya! Aku… tiap hari… belajar.')),
            ], [
                dv("Yeah, I've been shooting since junior high."),
            ]),
            n('Yang Mei mengangguk dengan senyum sopan. Tidak ada yang salah. Tapi juga tidak ada yang terbuka.', Y),
        ], flag='d4_pujian_bangga', gx_npc=103, gx=0),
    ], sp=Y, npc=103),

    # =========================================================================
    # ADEGAN 6 — NAMA BARU ★ (Klimaks)
    # =========================================================================
    n('Yang Mei memiringkan kepala, memandangku seperti sedang mengukur sesuatu. Seperti pelukis yang melihat kanvas kosong.', Y),
    when('LP >= 10', [
        ym(sub('中文名字……', 'Zhōngwén míngzi…', 'Nama Mandarin…')),
        n('Aku menangkap <i>míngzi</i>. Nama. Dia mencari kata berikutnya, lalu menyerah dan tersenyum.', Y),
        ym('Would you like a Chinese name? I could think of one for you.'),
    ], [
        ym('Would you like a Chinese name? I could think of one for you.'),
    ]),
    n('Di sebelahnya, Edelweiss tersenyum. Tapi ada sesuatu yang tertahan di wajahnya, seperti dia sendiri tidak menyangka tawaran itu.', E),

    # PILIHAN 5 — Ronde 1 (dan Ronde 2 bila menolak sopan)
    c('Nama Baru — Ronde 1', [
        opt('[Terima] Langsung menerima tawarannya.', [
            when('LP >= 10', [
                dv(sub('好！谢谢！', 'Hǎo! Xièxie!', 'Boleh! Makasih!')),
            ], [
                dv('Sure! Thank you.'),
            ]),
            ym('Okay. I will give it proper thought.'),
        ], flag='d4_nama_terima_langsung', gx_npc=103, gx=2),

        opt('[Menolak sopan] "Nggak usah, nggak mau merepotkan."', [
            when('LP >= 10', [
                dv(sub('不用，不用……', 'Búyòng, búyòng…', 'Nggak usah, nggak usah…') + "\nI don't want to trouble you."),
            ], [
                dv("Oh, no, it's okay. I don't want to trouble you."),
            ]),
            n('Yang Mei menggeleng, seperti sudah menduga jawaban itu.', Y),
            ym(sub('没事没事。', 'Méi shì méi shì.', 'Nggak apa-apa.') + '\nIt is no trouble at all. I enjoy thinking of names.'),
            when('CE >= 15', [
                n('Dia menawarkan untuk kedua kalinya. Tawaran kedua biasanya bukan basa-basi lagi.', Y),
            ], [
                n('Dia menawarkan lagi. Aku masih merasa tidak enak.', Y),
            ]),
            # PILIHAN 5 — Ronde 2
            c('Nama Baru — Ronde 2', [
                opt('[Terima] Menerima tawarannya kali ini.', [
                    when('LP >= 10', [
                        dv(sub('那……谢谢。', 'Nà… xièxie.', 'Kalau gitu… makasih.') + '\nSorry for the trouble.'),
                    ], [
                        dv('Then… okay. Sorry for the trouble, and thank you.'),
                    ]),
                    n('Yang Mei tersenyum, puas, seperti satu langkah dalam sebuah tarian yang baru saja diselesaikan dengan benar.', Y),
                    ym(sub('好！', 'Hǎo!', 'Sip!')),
                ], flag='d4_nama_terima_kedua', gx_npc=103, gx=4, ce=1),

                opt('[Menolak lagi] "Beneran nggak usah, makasih."', [
                    when('LP >= 10', [
                        dv(sub('不用。真的。', 'Búyòng. Zhēn de.', 'Nggak usah. Beneran.')),
                    ], [
                        dv("Really, it's fine. Thank you."),
                    ]),
                    n('Yang Mei diam satu detik.', Y),
                    ym('…Okay, then.'),
                    n('Senyumnya kembali rapi. Rapi seperti di awal tadi, sebelum aku membuatnya tertawa.', Y),
                ], flag='d4_nama_tolak', gx_npc=103, gx=-2),
            ], sp=Y, npc=103),
        ]),
    ], sp=Y, npc=103),

    # REAKSI EDELWEISS (otomatis)
    when('FLAG:d4_nama_terima_langsung || FLAG:d4_nama_terima_kedua', [
        n('Aku menoleh ke Edelweiss, setengah berharap dia ikut senang. Dia memang tersenyum. Tapi dia menatapku sedetik lebih lama dari biasanya, dengan ekspresi yang tidak bisa kubaca. Lalu dia mengalihkan pandangan ke kantong belanja di tangan Yang Mei dan mulai mengecek isinya, padahal tidak ada yang perlu dicek.', E),
    ], [
        n('Edelweiss tidak bilang apa-apa. Tapi aku melihatnya. Jeda kecil itu. Persis seperti di kaki tangga waktu itu. Sepersekian detik, lalu senyumnya kembali, lalu dia bilang sesuatu tentang es krim yang mulai meleleh di kantong belanja.', E),
    ]),

    # =========================================================================
    # ADEGAN 7 — TOPENG
    # =========================================================================
    n('Edelweiss mengambil kembali satu kantong dari tangan Yang Mei, lalu menyenggolnya dengan siku.', E),
    ed("Eh, Dev, tahu nggak. Mei lagi belajar bahasa Indonesia, lho. Kemarin dia mau bilang terima kasih ke aku, yang keluar malah 'terima kasur'."),
    n('Yang Mei mungkin tidak mengerti seluruh kalimatnya. Tapi dia jelas mengerti dua kata terakhir.', Y),
    ym('Wei!'),
    n('Dia mencubit lengan Edelweiss, lalu memasang suara tinggi dan cempreng, menirukan gaya bicara sahabatnya dengan sangat mirip:', Y),
    ym('Ih, Mei! Kasur itu tempat tidur!'),
    n('Edelweiss tertawa sampai membungkuk. Yang Mei ikut tertawa, kepalanya terlempar ke belakang, pita putihnya miring, satu tangan memegangi perut. Tidak ada yang rapi dari tawa itu sama sekali.', Y),
    n('Lalu matanya bertemu mataku.', Y),
    n('Dalam satu detik, punggungnya kembali tegak. Tangannya merapikan pita. Senyumnya kembali ke posisi semula, tenang dan tertata, seperti tidak pernah ke mana-mana.', Y),
    n('Tapi aku sudah melihatnya. Dan mataku, yang sejak awal bekerja sendiri, sudah tahu: <i>momen tadi</i> itulah yang seharusnya dipotret. Bukan wajah yang sekarang.', Y),

    # =========================================================================
    # ADEGAN 8 — PAMIT
    # =========================================================================
    n('Langit sudah gelap. Lampu minimarket terasa lebih terang sekarang.'),
    ed('Udah ah, es krimnya meleleh beneran nanti.'),
    n('Dia mulai melangkah, lalu berhenti dan berbalik.', E),
    ed('Spot fotonya Sabtu, ya! Janji! Kali ini beneran!'),
    when('LP >= 10', [
        ym(sub('下次见！', 'Xià cì jiàn!', 'Sampai ketemu lagi!')),
        n('Aku tidak tahu persis artinya. Lambaian tangannya menerjemahkan sisanya.', Y),
    ], [
        ym('See you next time.'),
    ]),
    n('Dia mengangguk kecil padaku. Sopan. Tapi sudut bibirnya masih sedikit naik, sisa dari tadi.', Y),
    n('Edelweiss sudah hampir berbalik ketika matanya jatuh ke tanganku. Ke plester baru di jari tengahku.', E),
    n('Mulutnya terbuka sedikit.', E),
    n('Lalu menutup lagi.', E),
    ed('…Dadah!'),
    n('Dia menarik lengan Yang Mei dan berjalan pergi dengan langkah cepatnya yang biasa.'),
    n('Aku berdiri di depan minimarket lebih lama dari yang perlu.'),
    when('FLAG:d4_nama_terima_langsung || FLAG:d4_nama_terima_kedua', [
        n('Seseorang akan memikirkan nama untukku. Aku tidak tahu kenapa itu terasa lebih berat daripada kedengarannya.'),
    ], [
        n('Aku menolak dua kali. Waktu itu rasanya sopan.'),
    ]),
    n('Aku melihat plester di jariku. Kutempel sendiri, dengan satu tangan. Seperti biasa.'),
    n('Kenapa dia tidak menawarkan apa-apa kali ini?'),
    n('Aku tahu jawabannya. Aku cuma tidak mau mengatakannya, bahkan di kepalaku sendiri.'),
]


nodes, opts = [], []
nid, oid = [NODE0], [OPT0]


def alloc_node():
    v = nid[0]
    nid[0] += 1
    return v


def build(items, after):
    """Membangun graf node/opsi secara deterministik dan mengembalikan ID node pertama."""
    if not items:
        return after

    # Buat ID terlebih dahulu untuk item top-level agar urutan ID rapi dan dapat menautkan ke item berikutnya
    item_ids = [alloc_node() for _ in items]
    for i, it in enumerate(items):
        cur_id = item_ids[i]
        nxt = item_ids[i + 1] if i + 1 < len(items) else after
        kind = it[0]

        if kind == 'n':
            _, text, sp, bg = it
            nodes.append((cur_id, '', text, sp, nxt, 0, 0, '', 0, bg))
        elif kind == 's':
            _, speaker, text, sp, npc, bg = it
            nodes.append((cur_id, speaker, text, sp, nxt, 0, npc, '', 0, bg))
        elif kind == 'if':
            _, cond, then_items, else_items = it
            then_id = build(then_items, nxt) if then_items else nxt
            else_id = build(else_items, nxt) if else_items else nxt
            nodes.append((cur_id, '', '', '', then_id, 0, 0, cond, else_id, ''))
        elif kind == 'c':
            _, _title, sp, npc, options = it
            nodes.append((cur_id, '', '', sp, 0, 1, npc, '', 0, ''))
            for o in options:
                target_id = build(o['branch'], nxt) if o['branch'] else nxt
                opts.append((
                    oid[0], cur_id, o['label'], target_id,
                    o['gx_npc'], o['gx'], o['ce'], o['lp'],
                    o['flag'], o['cond'], o['action']
                ))
                oid[0] += 1
        else:
            raise ValueError(f'Unknown item kind: {kind}')

    return item_ids[0]


start_id = build(SCRIPT, 0)
nodes.sort(key=lambda r: r[0])

# Validasi bawaan: batas ID, referential integrity, & daftar flag Lampiran A
assert start_id == NODE0 and nid[0] - 1 <= MAX_ID and oid[0] - 1 <= MAX_ID, (start_id, nid[0], oid[0])
node_id_set = {r[0] for r in nodes}
for r in nodes:
    cur, spk, txt, sp, nxt, has_opt, npc, cond, alt_nxt, bg = r
    assert nxt == 0 or nxt in node_id_set, f'Broken next_dialogue_id {nxt} on node {cur}'
    assert alt_nxt == 0 or alt_nxt in node_id_set, f'Broken alt_next_node_id {alt_nxt} on node {cur}'
for o in opts:
    o_id, n_id, label, nxt = o[0], o[1], o[2], o[3]
    assert n_id in node_id_set, f'Option {o_id} points to missing node {n_id}'
    assert nxt == 0 or nxt in node_id_set, f'Option {o_id} points to missing next node {nxt}'

expected_flags = {
    'd4_sapa_jujur', 'd4_sapa_canda', 'd4_sapa_tanya',
    'd4_puji_kagum', 'd4_puji_canda', 'd4_puji_netral', 'd4_puji_alih',
    'd4_nama_canda', 'd4_nama_tanya', 'd4_nama_ulang',
    'd4_pujian_terima', 'd4_pujian_rendah', 'd4_pujian_bangga',
    'd4_nama_terima_langsung', 'd4_nama_terima_kedua', 'd4_nama_tolak',
}
actual_flags = {o[8] for o in opts if o[8]}
assert expected_flags == actual_flags, f'Flag mismatch! missing={expected_flags - actual_flags}, extra={actual_flags - expected_flags}'


def q(s):
    if s is None:
        return 'NULL'
    return "'" + s.replace("'", "''") + "'"


out = [
    '-- ============================================================================',
    '-- Event Cerita Hari 4 — DUA WAJAH (v2)',
    '-- Digenerate dari Assets/AgentDocs/day4_dua_wajah_v2.md via Tools/gen_day4_dua_wajah.py',
    '-- Rentang ID: node 12001-12999, option 12001-12999, event_id = 104',
    '-- Idempoten: aman dijalankan berulang kali.',
    '-- ============================================================================',
    '',
    'DELETE FROM tbl_dialogue_options WHERE option_id BETWEEN 12001 AND 12999 OR node_id BETWEEN 12001 AND 12999;',
    'DELETE FROM tbl_dialogue_nodes WHERE node_id BETWEEN 12001 AND 12999;',
    '',
    'INSERT INTO tbl_dialogue_nodes (',
    '    node_id, dialogue_id, dialogue_code, speaker_name, dialogue_text, character_sprite_path,',
    '    next_dialogue_id, has_options, npc_id, req_language, req_etiquette, priority,',
    '    condition_expr, alt_next_node_id, bg_texture',
    ') VALUES',
]

node_rows = []
for (i, spk, txt, sp, nxt, has_opt, npc, cond, alt_nxt, bg) in nodes:
    code = 'D_DAY4_01' if i == NODE0 else f'D_DAY4_{i}'
    node_rows.append(
        f'({i}, {i}, {q(code)}, {q(spk)}, {q(txt)}, {q(sp)}, {nxt}, {has_opt}, {npc}, 0, 0, 10, {q(cond)}, {alt_nxt}, {q(bg)})'
    )
out.append(',\n'.join(node_rows) + ';')
out.append('')
out.append('INSERT INTO tbl_dialogue_options (')
out.append('    option_id, dialogue_id, node_id, option_text, next_dialogue_id, next_node_id,')
out.append('    target_npc_id, stat_gain_guanxi_npc_id, delta_guanxi, effect_guanxi, stat_gain_guanxi_amount,')
out.append('    delta_etiq, effect_etiquette, stat_gain_etiquette,')
out.append('    delta_lang, effect_language, stat_gain_language,')
out.append('    set_flag_key, set_flag_name, set_flag_value, set_flag_val,')
out.append('    condition_expr, action_code')
out.append(') VALUES')

opt_rows = []
for (o_id, n_id, label, nxt, gx_npc, gx, ce, lp, flag, cond, action) in opts:
    npc_sql = str(gx_npc) if gx_npc > 0 else 'NULL'
    flag_sql = q(flag) if flag else 'NULL'
    opt_rows.append(
        f'({o_id}, {n_id}, {n_id}, {q(label)}, {nxt}, {nxt}, '
        f'{npc_sql}, {gx_npc}, {gx}, {gx}, {gx}, '
        f'{ce}, {ce}, {ce}, '
        f'{lp}, {lp}, {lp}, '
        f'{flag_sql}, {flag_sql}, 1, 1, '
        f'{q(cond)}, {q(action)})'
    )
out.append(',\n'.join(opt_rows) + ';')
out.append('')

# Event 104: Hari 4 — Dua Wajah (menggantikan EVT_DAY4_ROOMMATE_CHAT lama)
# min_day=4, max_day=60, time_block='Malam', day_type='Any' agar penundaan Burnout (d4_ditunda) bisa terpicu di hari berikutnya
out.append('''-- Registrasi Event 104 (Hari 4: Dua Wajah) di tbl_events (otoritatif) dan cermin tbl_game_events
INSERT OR REPLACE INTO tbl_events (
    event_id, event_title, npc_id, min_day, max_day, time_block, day_type,
    min_lang, min_etiq, min_mh, max_mh, min_ph, max_ph, min_theory, min_practice,
    min_guanxi, min_affection_state, min_rumor_level, prereq_event_id,
    req_flag_name, req_flag_val, priority, start_node_id, is_repeatable, is_completed,
    event_name, day_trigger, day_end, time_slot, is_workday,
    required_language, required_etiquette, required_flag_key, required_flag_value,
    start_dialogue_id, fail_language_node_id, fail_mianzi_node_id
) VALUES (
    104, 'Hari 4: Dua Wajah', NULL, 4, 60, 'Malam', 'Any',
    0, 0, 0, 100, 0, 100, 0, 0,
    0, 0, 0, NULL,
    NULL, 1, 88, 12001, 0, 0,
    'EVT_DAY4_DUA_WAJAH', 4, 60, 'Night', 1,
    0, 0, NULL, 1,
    12001, 0, 0
);

INSERT OR REPLACE INTO tbl_game_events (
    event_id, event_code, event_name, priority, start_day, end_day, time_block, day_type,
    req_npc_id, req_min_affection_state, req_min_guanxi, req_min_ph, req_max_ph,
    req_min_mh, req_max_mh, req_min_acad_theory, req_min_acad_practice,
    req_min_lang, req_min_etiquette, req_rumor_level, req_flags, set_flags,
    dialogue_node_id, prereq_event_id, is_repeatable, is_completed, cost_time_block
) VALUES (
    104, 'EVT_DAY4_DUA_WAJAH', 'Hari 4: Dua Wajah', 88, 4, 60, 'Malam', 0,
    NULL, 0, 0, 0, 100,
    0, 100, 0, 0,
    0, 0, -1, NULL, NULL,
    12001, 0, 0, 0, 0
);''')

out_path = sys.argv[1] if len(sys.argv) > 1 else 'Assets/Scripts/Editor/Seeds/day4_dua_wajah.sql'
with open(out_path, 'w', encoding='utf-8', newline='\n') as f:
    f.write('\n'.join(out) + '\n')

print(f'Day 4 OK: {len(nodes)} nodes ({NODE0}-{nid[0]-1}), {len(opts)} options ({OPT0}-{oid[0]-1}), {len(actual_flags)} flags verified.')
