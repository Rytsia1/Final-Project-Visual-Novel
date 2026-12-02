# Generates Assets/Scripts/Editor/Seeds/day6_kota_lama.sql from Assets/AgentDocs/day6_kota_lama.md
# Usage: python Tools/gen_day6_kota_lama.py Assets/Scripts/Editor/Seeds/day6_kota_lama.sql
import sys

E = 'Assets/Character/Edelweiss/Edelweiss.png'
Y = 'Assets/Character/Yang Mei/Yang Mei.png'
BG_BEDROOM = 'Textures/ingame_bedroom_bg'
NODE0 = 13001
OPT0 = 13001
MAX_ID = 13999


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


def kakek(text, bg=''):
    return ('s', 'Kakek', text, '', 0, bg)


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
    # ADEGAN 1 — GERBANG, JAM SEMBILAN
    # =========================================================================
    n('Yang Mei sudah ada di gerbang waktu aku datang. Berdiri di sisi pilar kiri, tas kanvas di bahu, pita putihnya rapi seperti baru diikat semenit yang lalu. Dari caranya berdiri, dia sudah di situ lebih dari lima menit dan tidak keberatan sama sekali.', Y),
    n('Edelweiss belum kelihatan.', Y),
    n('Kamera ada di bahuku. Bukan di dalam tas, di bahu, dengan tali yang sudah kulonggarkan semalam. Enam hari di sini dan ini pertama kalinya aku membawanya keluar dengan niat memakainya.', Y),
    when('MH < 40', [
        n('Mataku masih berat. Tapi pagi ini rasanya beda. Ada yang ditunggu.', Y),
    ], [
        n('Udara pagi dingin dan sedikit asin. Angin dari laut. Cahayanya miring, lembut, jenis cahaya yang bikin tembok bata kelihatan lebih tua dari umurnya.', Y),
    ]),
    n('Yang Mei melihatku dan mengangguk kecil.', Y),

    # PILIHAN 1 — Menyapa Yang Mei ★
    c('Menyapa Yang Mei', [
        opt('[Mandarin] "早上好。" (Zǎoshang hǎo.)', [
            dv(sub('早上好。', 'Zǎoshang hǎo.', 'Selamat pagi.')),
            ym(sub('早上好。你来得很准时。', 'Zǎoshang hǎo. Nǐ lái de hěn zhǔnshí.', 'Selamat pagi. Kamu tepat waktu.')),
            n('Dia bicara pelan, satu kata satu kata, seperti sedang meletakkan batu loncatan di sungai untukku.', Y),
        ], flag='d6_sapa_mandarin', gx_npc=103, gx=2, lp=1, cond='LP >= 10'),

        opt('[Inggris] "Morning. Sorry, have you been waiting long?"', [
            dv('Morning. Sorry, have you been waiting long?'),
            ym('Not at all. I arrived a little early. It is a habit.'),
        ], flag='d6_sapa_inggris', gx_npc=103, gx=1),

        opt('[Bahasa Indonesia, iseng] "Pagi, Mei."', [
            dv('Pagi, Mei.'),
            n('Yang Mei berkedip. Lalu, dengan hati-hati, seperti sedang mengangkat sesuatu yang mudah pecah:', Y),
            ym('Pa… gi. Selamat pagi.'),
            n('Dia kelihatan puas dengan dirinya sendiri, lalu buru-buru menyembunyikannya.', Y),
        ], flag='d6_sapa_indo', gx_npc=103, gx=2),
    ], sp=Y, npc=103),

    when('FLAG:d4_nama_terima_langsung || FLAG:d4_nama_terima_kedua', [
        n('Aku melihat ujung kertas terlipat menyembul dari saku tas kanvasnya. Dia melihatku melihatnya.', Y),
        when('LP >= 10', [
            ym(sub('名字……吃完饭再说。', 'Míngzi… chī wán fàn zài shuō.', 'Namanya… nanti setelah makan.')),
        ], [
            ym('The name. After lunch, please.'),
        ]),
        n('Dia menepuk saku itu sekali, lalu menutupnya dengan telapak tangan.', Y),
    ], [
        when('FLAG:d4_nama_tolak', [
            n('Dia tidak menyebut apa-apa soal Kamis. Senyumnya sopan dan pas, tidak kurang satu milimeter pun. Itu yang bikin aku sadar ada yang kurang.', Y),
        ]),
    ]),

    n('Lalu dari arah asrama, suara langkah cepat yang sudah kukenali.', E),
    ed('Maaf maaf maaf! Lift-nya penuh terus!'),
    n('Asrama Edelweiss tidak punya lift.', E),
    n('Yang Mei melirik jam tangannya, lalu melirik Edelweiss, lalu tidak mengatakan apa-apa dengan sangat jelas.', Y),

    # =========================================================================
    # ADEGAN 2 — PERJALANAN
    # =========================================================================
    n('Kota lama ada di seberang teluk. Sekitar satu jam, dengan ganti jalur di tengah jalan, dan sebagian rutenya lewat terowongan di bawah laut. Aku baru tahu itu waktu Edelweiss mengumumkannya dengan bangga, seolah dia yang menggali terowongannya.'),
    n('Gerbong penuh orang tua dengan troli belanja. Kami bertiga berdiri berpegangan di tiang yang sama.'),
    n('Edelweiss langsung masuk mode pemandu, membaca dari ponselnya dengan suara pembawa acara.', E),
    ed('Nanti kita lewat gereja katedral. Dua menara, atap merah. Dibangun Inggris, zaman dulu banget.'),
    ym('(pelan, tanpa menoleh) ' + sub('德国人设计的。', 'Déguó rén shèjì de.', 'Yang merancang orang Jerman.')),
    ed('…Jerman. Maksudku Jerman. Sama-sama Eropa.'),
    ym(sub('差得远。', 'Chà de yuǎn.', 'Jauh bedanya.')),
    n('Edelweiss menyikut lengannya. Yang Mei menahan senyum dengan cara menggigit bagian dalam pipinya, dan gagal. Bahunya bergetar. Edelweiss ikut tertawa, lalu mereka berdua tertawa, berpegangan di tiang yang bergoyang, dan untuk beberapa detik Yang Mei lupa memasang wajahnya.', Y),
    n('Kereta masuk terowongan. Lampu-lampu di dinding lewat satu per satu, menyapu wajah mereka berdua dengan garis cahaya kuning.', Y),
    n('Komposisinya ada di depanku. Cahaya yang bergerak, dua wajah, satu tangan di tiang.', Y),

    # PILIHAN 2 — Kamera
    c('Kamera', [
        opt('[Angkat kamera]', [
            n('Aku memotret. Satu kali.', Y),
            n('Bunyi rana kecil sekali. Tapi Yang Mei mendengarnya.', Y),
            n('Tawanya berhenti di tengah. Punggungnya tegak. Tangannya naik ke pita. Dalam satu detik dia kembali menjadi Yang Mei yang berdiri di pilar gerbang tadi pagi.', Y),
            n('Dia tidak bilang apa-apa. Tapi sisa perjalanan dia berdiri sedikit menghadap jendela.', Y),
            n('Di layar kamera, fotonya bagus. Mungkin foto terbaik yang kuambil tahun ini.', Y),
        ], flag='d6_foto_yangmei'),

        opt('[Biarkan]', [
            n('Tanganku tetap di tiang. Aku cuma melihat.', Y),
            n('Tawa mereka reda sendiri. Yang Mei merapikan pita, tapi pelan, tanpa terburu-buru.', Y),
        ], flag='d6_biarkan_momen'),
    ], sp=Y),

    # =========================================================================
    # ADEGAN 3 — PAPAN CATUR
    # =========================================================================
    n('Kota lama tidak seperti yang kubayangkan. Aku membayangkan Tiongkok dari film: atap melengkung, lampion merah. Yang ada malah jalan batu yang menanjak, bangunan bergaya Eropa dengan atap genteng merah dan jendela tinggi, dan di lantai dasarnya toko teh berdampingan dengan toko ponsel. Seperti dua kota yang ditumpuk jadi satu.'),
    n('Edelweiss jalan paling depan, menunjuk ini-itu.', E),
    n('Di mulut sebuah liyuan, rumah susun tua dengan halaman di tengahnya, dua kakek sedang main xiangqi di atas meja lipat. Satu memakai jaket kulit tua, rokok tidak menyala terselip di telinga. Satu lagi diam lama sekali sebelum menggeser bidak, lalu memukulkannya ke papan dengan bunyi keras, seperti sedang memenangkan perang.'),
    n('Beberapa orang berdiri menonton. Tidak ada yang bicara.'),
    n('Ada pohon platanus tua di atas mereka. Cahayanya tembus dari sela daun, jatuh berbintik di atas papan. Tangan kakek itu, keriput, menahan bidak merah di udara.'),
    n('Aku sudah mengangkat kamera setengah jalan.'),

    # PILIHAN 3 — Memotret Orang Asing ★
    c('Memotret Orang Asing', [
        opt('[Minta izin dulu]', [
            when('LP >= 10', [
                n('Aku mendekat dan menunjuk kamera.'),
                dv(sub('可以……拍吗？', 'Kěyǐ… pāi ma?', 'Boleh… difoto?')),
            ], [
                n('Aku menoleh ke Yang Mei. Dia mengerti tanpa kujelaskan, lalu bertanya ke kakek itu dengan suara rendah.', Y),
            ]),
            n('Kakek berjaket kulit melihatku dari atas ke bawah. Lalu dia melambai, menegakkan punggung, dan menatap lurus ke lensa dengan wajah seperti foto KTP.'),
            n('Aku memotret. Fotonya rapi, dan mati.'),
            n('Lalu dia kembali ke papan, lupa padaku dalam lima detik, dan wajahnya berubah lagi. Serius, mengerut, hidup. Aku memotret lagi. Yang ini benar.'),
            when('LP >= 10', [
                ym(sub('你很有礼貌。', 'Nǐ hěn yǒu lǐmào.', 'Kamu sopan.')),
            ], [
                ym('That was very polite of you.'),
            ]),
        ], flag='d6_catur_izin', gx_npc=103, gx=2, ce=1),

        opt('[Foto diam-diam]', [
            n('Aku memotret dari tempatku berdiri.'),
            n('Kakek berjaket kulit mengangkat kepala, persis ke arah bunyi rana. Dia mengibaskan tangan ke arahku, tidak marah, tapi tegas.'),
            kakek(sub('不要拍，不要拍。', 'Búyào pāi.', 'Jangan difoto.')),
            n('Sebelum aku sempat bereaksi, Yang Mei sudah maju setengah langkah dan membungkuk sedikit ke arahnya. Dia mengatakan sesuatu yang cepat dan lembut. Kakek itu menggerutu, lalu kembali ke papannya.', Y),
            n('Yang Mei kembali ke sampingku. Dia tidak menegurku. Dia cuma bilang, dengan nada orang yang menjelaskan cuaca:', Y),
            when('LP >= 10', [
                ym(sub('老人家……有的人不喜欢。', 'Lǎorénjiā… yǒu de rén bù xǐhuan.', 'Orang tua… ada yang tidak suka.')),
            ], [
                ym('Some older people do not like it. It is alright.'),
            ]),
            n('Tapi dia yang membungkuk tadi. Bukan aku.', Y),
            n('Kakek itu masih melirikku sesekali dari balik papannya. Fotonya ada di layar kameraku. Tajam.'),

            # PILIHAN 3b — Foto yang Tidak Diizinkan
            c('Foto yang Tidak Diizinkan', [
                opt('[Hapus di depannya]', [
                    n('Aku mendekat dua langkah, memutar layar kamera ke arahnya, lalu menekan tombol hapus sampai fotonya hilang.'),
                    when('LP >= 10', [
                        dv(sub('不好意思。删了。', 'Bù hǎoyìsi. Shān le.', 'Maaf. Sudah dihapus.')),
                    ], [
                        n('Aku menunjuk layar yang kosong, lalu mengangguk minta maaf. Yang Mei menambahkan satu kalimat pendek.', Y),
                    ]),
                    n('Kakek itu melihat layar, lalu melihatku. Dia mendengus, tapi tangannya melambai dengan cara yang berbeda dari tadi. Lalu dia kembali menggeser bidak.'),
                    n('Yang Mei tidak berkata apa-apa. Tapi waktu kami berjalan pergi, dia berjalan di sampingku lagi, bukan setengah langkah di depan.', Y),
                ], flag='d6_catur_hapus', gx_npc=103, gx=2, ce=1),

                opt('[Simpan]', [
                    n('Aku menurunkan kamera dan berbalik. Fotonya tetap di kartu memori.'),
                    n('Yang Mei berjalan setengah langkah di depanku sampai ujung gang.', Y),
                ], flag='d6_catur_simpan'),
            ]),
        ], flag='d6_catur_diam', gx_npc=103, gx=-2),

        opt('[Foto dari jauh, tanpa wajah]', [
            n('Aku mundur dua langkah dan menurunkan sudut kamera. Bingkainya hanya papan catur, bintik cahaya, dan dua pasang tangan. Bidak merah yang tertahan di udara.'),
            n('Tidak ada yang menoleh.'),
            n('Yang Mei melihat layar kameraku dari samping, lebih lama dari yang kukira.', Y),
            ym(sub('聪明。', 'Cōngming.', 'Pintar.')),
        ], flag='d6_catur_tangan', gx_npc=103, gx=1),
    ]),

    when('CE >= 25', [
        n('Di sebelah kakek itu, seorang perempuan muda mengangkat ponsel dan memotret papan dari atas. Tidak ada yang keberatan. Lalu seorang turis mengarahkan lensa panjang ke wajah salah satu penonton, dan orang itu langsung memalingkan muka.'),
        n('Kameranya sama. Bedanya cuma apa yang ada di tengah bingkai: papan catur, atau wajah seseorang.'),
    ]),

    n('Edelweiss sudah dua puluh meter di depan, melambai-lambai.', E),
    ed('Woi! Laper! Ayo!'),

    # =========================================================================
    # ADEGAN 4 — MAKAN SIANG
    # =========================================================================
    n('Restoran mi Lanzhou, enam meja, papan nama hijau dengan tulisan 清真 di pojoknya. Edelweiss bilang ini restoran pertama yang dia hafal di kota ini, karena di mana pun kamu tersesat di Canghai, selalu ada satu restoran mi Lanzhou dalam jarak lima menit.'),
    n('Dia memesan untuk kami bertiga tanpa melihat menu. Di balik kaca dapur, seorang laki-laki berpeci putih menarik adonan sampai jadi puluhan helai mi dalam beberapa ayunan.', E),
    n('Mi datang dalam mangkuk sebesar kepalaku.'),

    # CABANG JANJI TRAKTIR EV-02d (bila janji aktif ke Edelweiss 104)
    when('PROMISE:104', [
        n('Waktu kami selesai, Edelweiss sudah berdiri duluan ke kasir sambil mengeluarkan ponselnya.', E),
        n('Utangku hari Rabu. Hari ini batas terakhirnya.', E),
        c('Tagihan', [
            opt('[Mendahului ke kasir] "Eh, eh, aku. Utang kemarin."', [
                dv('Eh, eh, aku. Utang kemarin.'),
                ed('Nggak usah, ah. Kamu masih baru.'),
                n('<i>Nggak usah.</i> Kata yang sama yang kupakai di kaki tangga. Bedanya, dia tidak sungguh-sungguh.', E),
                c('Tagihan — Ronde 2', [
                    opt('[Bersikeras] "Udah dibilang aku. Minggir."', [
                        dv('Udah dibilang aku. Minggir.'),
                        n('Dia mundur dengan gaya kalah yang dibuat-buat.', E),
                        ed('Ya udah, ya udah. Galak.'),
                        n('Waktu dia memasukkan ponselnya kembali ke saku, dia masih senyum.', E),
                    ], flag='d6_traktir_tepati', action='FULFILL_PROMISE:104'),

                    opt('[Mengalah] "Oke deh, lain kali."', [
                        dv('Oke deh, lain kali.'),
                        n('Dia membayar. Sekilas wajahnya datar, lalu kembali ceria.', E),
                    ], flag='d6_traktir_mengalah'),
                ], sp=E, npc=104),
            ]),

            opt('[Diam saja]', [
                n('Edelweiss membayar. Aku pura-pura sibuk dengan tali kamera.', E),
            ], flag='d6_traktir_diam'),
        ], sp=E, npc=104),
    ]),

    n('Yang Mei menyeka tangannya dengan tisu, melipat tisu itu jadi persegi kecil, lalu menaruhnya di sisi mangkuk.', Y),

    # CABANG NAMA
    when('FLAG:d4_nama_terima_langsung || FLAG:d4_nama_terima_kedua', [
        n('Yang Mei mengeluarkan kertas terlipat dari sakunya dan membukanya di atas meja, menghadap ke arahku.', Y),
        n('Tiga karakter, ditulis dengan kuas. Tintanya tebal di awal tiap goresan, menipis di ujungnya.\n\n<b>戴文诺</b>', Y),
        ym('Dài Wénnuò.'),
        n('Dia menunjuk karakter pertama.', Y),
        when('LP >= 10', [
            ym(sub("戴，像你名字的'De'。文……你看东西的样子，像在读书。", "Dài, xiàng nǐ míngzi de 'De'. Wén… nǐ kàn dōngxi de yàngzi, xiàng zài dúshū.", 'Dài, seperti "De" di namamu. Wén… caramu melihat sesuatu, seperti sedang membaca buku.')),
        ], [
            ym('Dài, because it sounds like the beginning of your name. Wén, because of the way you look at things. As if you are reading them.'),
        ]),
        n('Lalu dia diam di karakter ketiga.', Y),
        ym(sub('诺……', 'Nuò…', 'Nuò…')),
        n('Dia melirik Edelweiss. Edelweiss sedang sibuk mengaduk sisa kuah yang sudah tidak perlu diaduk.', E),
        when('LP >= 10', [
            ym(sub('诺，是说话算数的意思。', 'Nuò, shì shuōhuà suànshù de yìsi.', 'Nuò artinya orang yang kata-katanya bisa dipegang.')),
        ], [
            ym('Nuò means a promise. Someone whose word can be trusted.'),
        ]),

        # PILIHAN 5 (Cabang Terima) — Menerima Nama ★
        c('Menerima Nama', [
            opt('[Mengucapkannya] "Dài… Wén… nuò."', [
                dv('Dài… Wén… nuò.'),
                when('LP >= 25', [
                    n('Nadanya pas. Yang Mei mengangguk sekali, tegas, seperti guru yang tidak mau terlihat terlalu senang.', Y),
                ], [
                    n('Nada ketiganya meleset jauh. Yang Mei menutup mulut dengan punggung tangan. Edelweiss tidak menutup apa-apa dan tertawa keras.', Y),
                ]),
            ], flag='d6_nama_ucap', gx_npc=103, gx=3),

            opt('[Bertanya kenapa "janji"] "Kenapa nuò?"', [
                dv('Kenapa nuò?'),
                n('Yang Mei menatap kertasnya, bukan aku.', Y),
                when('LP >= 10', [
                    ym(sub('名字是希望。', 'Míngzi shì xīwàng.', 'Nama itu harapan.')),
                ], [
                    ym('A name is a kind of hope.'),
                ]),
                n('Dia tidak menjelaskan harapan siapa.', Y),
            ], flag='d6_nama_tanya', gx_npc=103, gx=3, ce=1),

            opt('[Bercanda] "Berat juga ya, nama ini. Harus nepatin janji terus."', [
                dv('Berat juga ya, nama ini. Harus nepatin janji terus.'),
                ed('Nah. Mulai dari traktiran.'),
                n('Yang Mei tersenyum kecil. Tidak sepenuhnya rapi.', Y),
            ], flag='d6_nama_canda', gx_npc=103, gx=2),

            opt('[Menerima kertasnya dengan dua tangan]', [
                n('Aku tidak berkata apa-apa dulu. Aku mengangkat kertas itu dengan dua tangan, pelan, lalu menunduk sedikit.', Y),
                n('Yang Mei berhenti bergerak. Sepersekian detik. Lalu dia membalas anggukanku, lebih dalam dari yang perlu.', Y),
            ], flag='d6_nama_duatangan', gx_npc=103, gx=4, ce=1, cond='CE >= 25'),
        ], sp=Y, npc=103),

        n('Aku melipat kertas itu dan menyimpannya di saku dalam jaket. Bukan di tas.', Y),
    ], [
        # CABANG TOLAK (d4_nama_tolak atau belum menerima tawaran nama)
        n('Tidak ada kertas yang keluar. Yang Mei menyeka tangannya, merapikan tisu, dan bertanya pada Edelweiss soal tugas kelas minggu depan.', Y),
        n('Percakapannya sopan dan lancar. Aku ada di dalamnya. Tapi rasanya seperti berdiri di depan etalase toko.', Y),

        # PILIHAN 5 (Cabang Tolak) — Yang Tidak Disebut
        c('Yang Tidak Disebut', [
            opt('[Mengungkitnya duluan] "Mei. Soal nama waktu itu… aku nolak bukan karena nggak mau."', [
                dv('Mei. Soal nama waktu itu… aku nolak bukan karena nggak mau.'),
                n('Edelweiss berhenti bicara di tengah kalimat.', E),
                n('Yang Mei menatapku. Lalu, tanpa berkata apa-apa, dia mengambil pulpen dari tasnya, menarik tisu yang tadi dilipatnya, dan menulis tiga karakter. Cepat. Seperti sudah lama ada di kepalanya.\n\n<b>戴文诺</b>', Y),
                n('Dia melipat tisu itu dan menggesernya ke arahku.', Y),
                when('LP >= 10', [
                    ym(sub('万一你改变主意。', 'Wànyī nǐ gǎibiàn zhǔyì.', 'Kalau-kalau kamu berubah pikiran.')),
                ], [
                    ym('In case you change your mind.'),
                ]),
            ], flag='d6_nama_perbaiki', gx_npc=103, gx=4),

            opt('[Diam]', [
                n('Aku tidak mengatakan apa-apa. Mi di mangkukku sudah dingin.', Y),
            ], flag='d6_nama_diam'),
        ], sp=Y, npc=103),
    ]),

    # =========================================================================
    # ADEGAN 5 — MENDUNG
    # =========================================================================
    n('Waktu kami keluar, langit di atas laut sudah berubah warna. Abu-abu tebal, menggantung rendah di atas atap-atap merah.'),
    n('Dari jauh, petir. Pelan. Lebih mirip suara perut daripada suara langit.'),
    n('Yang Mei mengeluarkan ponsel, membuka aplikasi cuaca, lalu menutupnya. Sepuluh langkah kemudian, dia membukanya lagi.', Y),
    when('LP >= 10', [
        ym(sub('我……下午还有画要交。我先回去。', 'Wǒ… xiàwǔ hái yǒu huà yào jiāo. Wǒ xiān huíqù.', 'Aku… sore ini masih ada lukisan yang harus dikumpulkan. Aku pulang duluan.')),
    ], [
        ym('I have a painting due this afternoon. I should go back first.'),
    ]),
    n('Tangannya menggenggam tali tas kanvas sampai buku-buku jarinya putih.', Y),
    ed('Mau aku temenin?'),
    ym('(tersenyum, rapi sekali) ' + sub('不用，不用。下次见。', 'Búyòng, búyòng. Xià cì jiàn.', 'Nggak usah. Sampai ketemu lagi.')),
    n('Dia berjalan ke arah stasiun. Cepat, tapi tidak lari. Edelweiss memperhatikan punggungnya sampai hilang di belokan, dengan wajah yang tidak biasa kulihat di wajahnya. Bukan ceria. Bukan bossy. Khawatir, dan terbiasa khawatir.', E),
    n('Lalu dia berbalik ke arahku, dan wajah itu sudah hilang.', E),
    ed('Yuk. Spot fotonya belum.'),

    # =========================================================================
    # ADEGAN 6 — TANGGA
    # =========================================================================
    n('Aku mengira spot foto artinya dermaga dengan paviliun di ujungnya, atau depan katedral, atau tempat lain yang ada di kartu pos.'),
    n('Edelweiss membawaku keluar dari jalan utama, lewat gang yang makin sempit, lalu naik undakan batu yang menanjak ke salah satu bukit kecil di tengah kota lama. Tangga itu tua, sudut-sudutnya sudah membulat dimakan kaki orang. Dari atas, atap-atap genteng merah bertumpuk turun sampai ke tepi air, dengan dua menara katedral menyembul di antaranya. Di ujungnya, kabut laut sudah mulai menelan garis cakrawala.', E),
    n('Tidak ada orang lain di sini.'),
    n('Edelweiss duduk di anak tangga ketujuh. Tepat di anak tangga ketujuh, seperti dia sudah menghitungnya.', E),
    ed('Dua tahun lalu aku duduk di sini dari jam tiga sampai gelap.'),
    n('Aku tidak duduk. Aku tidak tahu harus duduk atau tidak.', E),
    ed('Hari pertama. Pesawatku telat, dan yang mestinya jemput udah pulang duluan. Aku nggak punya Tongxin, nggak bisa baca apa-apa. Naik bus yang salah, turun di sini. (Dia tertawa kecil.) Terus aku duduk aja. Nunggu ada yang nemuin aku.'),
    ed('Nggak ada.'),
    n('Angin naik dari arah laut. Dia menarik ritsleting jaketnya sampai dagu.', E),
    ed('Makanya tiap ada anak baru, aku yang jemput. Ngotot. Biarpun nggak ada yang nyuruh.'),
    n('Dia tidak melihat ke arahku waktu mengatakannya. Dan aku teringat kaki tangga asrama di Hari 0. Koperku. Suaraku sendiri, <i>nggak usah, aku bisa sendiri kok</i>, dengan nada yang menurutku sopan.', E),
    n('Lalu plester di jariku. Dan mulutnya yang terbuka, lalu tertutup lagi.', E),

    # PILIHAN 6 — Anak Tangga Ketujuh
    c('Anak Tangga Ketujuh', [
        opt('[Minta maaf] "Soal waktu itu, di tangga asrama. Aku nolak bukan karena nggak butuh."', [
            dv('Soal waktu itu, di tangga asrama. Aku nolak bukan karena nggak butuh.'),
            n('Edelweiss diam. Lalu menendang kerikil kecil dari anak tangga.', E),
            ed('Ih. Apaan sih. Udah lama.'),
            n('Tapi dia menggeser duduknya sedikit, memberi ruang di anak tangga yang sama.', E),
            n('Aku duduk.', E),
        ], flag='d6_maaf', gx_npc=104, gx=5),

        opt('[Bertanya langsung] "Kemarin di minimarket. Kamu lihat jariku. Kenapa nggak bilang apa-apa?"', [
            dv('Kemarin di minimarket. Kamu lihat jariku. Kenapa nggak bilang apa-apa?'),
            n('Dia lama tidak menjawab.', E),
            ed('Soalnya kamu kelihatan pengen bisa semuanya sendiri.'),
            n('Tidak ada nada menuduh di suaranya.', E),
            ed('Aku cuma… nggak mau jadi orang yang maksa.'),
        ], flag='d6_tanya', gx_npc=104, gx=3),

        opt('[Diam, lalu minta izin memotret] "Boleh aku foto kamu di situ?"', [
            dv('Boleh aku foto kamu di situ?'),
            ed('Hah? Jelek ah. Rambutku kena angin.'),
            n('Tapi dia tidak berdiri. Dia tidak merapikan rambutnya. Dia cuma menoleh ke arah atap-atap, ke arah yang dia lihat dua tahun lalu, dan menunggu.', E),
            n('Aku memotret. Di foto itu dia tidak tersenyum. Satu-satunya, hari ini.', E),
        ], flag='d6_foto_edelweiss', gx_npc=104, gx=4),
    ], sp=E, npc=104),

    n('Petir lagi. Lebih dekat.', E),
    n('Edelweiss berdiri, menepuk-nepuk celananya, dan dalam satu gerakan dia kembali menjadi Edelweiss yang lari dari pos satpam.', E),
    ed('Udah, mau hujan! Kalau kamera kamu basah, aku yang disalahin!'),
    n('Dia turun duluan, dua anak tangga sekaligus.'),

    # =========================================================================
    # ADEGAN 7 — GALERI (Awal Malam. Tidak memakai slot.)
    # =========================================================================
    n('Hujan turun tepat waktu kami keluar dari stasiun dekat kampus. Kami lari ke bawah atap halte, dan Edelweiss tertawa sepanjang jalan seperti hujan adalah lelucon yang dibuat khusus untuknya.'),
    n('Di kamar, aku mengeringkan kamera dengan kaus, lalu membuka galeri.', bg=BG_BEDROOM),
    n('Empat puluh tiga foto. Kebanyakan atap, gang, papan nama yang tidak bisa kubaca.'),
    n('Ibu jariku berhenti.'),

    # PILIHAN 7 — Foto yang Dilihat Paling Lama
    c('Foto yang Dilihat Paling Lama', [
        opt('[Papan catur]', [
            when('FLAG:d6_catur_izin', [
                n('Kakek itu, setelah dia lupa padaku. Kerutan di keningnya, bidak merah di tangannya.'),
            ], [
                when('FLAG:d6_catur_simpan', [
                    n('Kakek itu, menatap lurus ke lensa, tangannya setengah terangkat mengusir. Fotonya tajam. Aku tidak suka melihatnya.'),
                ], [
                    when('FLAG:d6_catur_hapus', [
                        n('Tidak ada foto kakek itu. Yang ada cuma papan catur dari kejauhan, kuambil setelah kami pergi. Kosong di tempat yang seharusnya ada wajahnya. Foto yang ini tidak kuhapus.'),
                    ], [
                        n('Dua pasang tangan dan satu bidak yang tertahan di udara. Tidak ada wajah. Aku menatapnya lebih lama dari foto mana pun.'),
                    ]),
                ]),
            ]),
        ], flag='d6_galeri_catur'),

        opt('[Yang Mei di kereta]', [
            n('Kepalanya sedikit terlempar ke belakang. Mata setengah terpejam. Tidak ada yang rapi di foto ini sama sekali.'),
            n('Aku tidak akan mengirimkannya ke siapa pun. Tapi aku juga tidak menghapusnya.'),
        ], flag='d6_galeri_yangmei', cond='FLAG:d6_foto_yangmei'),

        opt('[Edelweiss di tangga]', [
            n('Dia tidak tersenyum. Dia melihat ke arah atap-atap, ke dua tahun yang lalu.'),
            n('Aku memotret orang ratusan kali. Ini pertama kalinya aku merasa sedang memotret sesuatu yang bukan milikku.'),
        ], flag='d6_galeri_edelweiss', cond='FLAG:d6_foto_edelweiss'),

        opt('[Atap-atap dari tangga]', [
            n('Tidak ada orang di foto ini. Cuma atap merah sampai ke laut, lalu kabut, dari anak tangga ketujuh.'),
            n('Pemandangan yang dia lihat waktu menunggu ada yang menemukannya.'),
        ], flag='d6_galeri_atap', cond='!FLAG:d6_foto_edelweiss'),
    ]),

    when('FLAG:d6_nama_ucap || FLAG:d6_nama_tanya || FLAG:d6_nama_canda || FLAG:d6_nama_duatangan || FLAG:d6_nama_perbaiki', [
        n('Kertas itu masih di saku jaketku. Sedikit lembap di ujungnya.'),
        n('Dài Wénnuò. Seseorang yang kata-katanya bisa dipegang.'),
        n('Aku belum yakin itu aku.'),
    ], [
        n('Di luar, hujan makin deras. Aku memikirkan Yang Mei yang pulang duluan, dan tangannya di tali tas.'),
    ]),
    n('Aku mematikan lampu.'),
]


nodes, opts = [], []
nid, oid = [NODE0], [OPT0]


def alloc_node():
    v = nid[0]
    nid[0] += 1
    return v


def build(items, after):
    if not items:
        return after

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

# Validasi bawaan: batas ID, referential integrity, & seluruh 23 flag Lampiran A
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
    'd6_sapa_mandarin', 'd6_sapa_inggris', 'd6_sapa_indo',
    'd6_foto_yangmei', 'd6_biarkan_momen',
    'd6_catur_izin', 'd6_catur_diam', 'd6_catur_tangan',
    'd6_catur_hapus', 'd6_catur_simpan',
    'd6_traktir_tepati', 'd6_traktir_mengalah', 'd6_traktir_diam',
    'd6_nama_ucap', 'd6_nama_tanya', 'd6_nama_canda', 'd6_nama_duatangan',
    'd6_nama_perbaiki', 'd6_nama_diam',
    'd6_maaf', 'd6_tanya', 'd6_foto_edelweiss',
    'd6_galeri_catur', 'd6_galeri_yangmei', 'd6_galeri_edelweiss', 'd6_galeri_atap',
}
actual_flags = {o[8] for o in opts if o[8]}
assert expected_flags == actual_flags, f'Flag mismatch! missing={expected_flags - actual_flags}, extra={actual_flags - expected_flags}'


def q(s):
    if s is None:
        return 'NULL'
    return "'" + s.replace("'", "''") + "'"


out = [
    '-- ============================================================================',
    '-- Event Cerita Hari 6 — KOTA LAMA',
    '-- Digenerate dari Assets/AgentDocs/day6_kota_lama.md via Tools/gen_day6_kota_lama.py',
    '-- Rentang ID: node 13001-13999, option 13001-13999, event_id = 106',
    '-- Idempoten: aman dijalankan berulang kali.',
    '-- ============================================================================',
    '',
    'DELETE FROM tbl_dialogue_options WHERE option_id BETWEEN 13001 AND 13999 OR node_id BETWEEN 13001 AND 13999;',
    'DELETE FROM tbl_dialogue_nodes WHERE node_id BETWEEN 13001 AND 13999;',
    '',
    'INSERT INTO tbl_dialogue_nodes (',
    '    node_id, dialogue_id, dialogue_code, speaker_name, dialogue_text, character_sprite_path,',
    '    next_dialogue_id, has_options, npc_id, req_language, req_etiquette, priority,',
    '    condition_expr, alt_next_node_id, bg_texture',
    ') VALUES',
]

node_rows = []
for (i, spk, txt, sp, nxt, has_opt, npc, cond, alt_nxt, bg) in nodes:
    code = 'D_DAY6_01' if i == NODE0 else f'D_DAY6_{i}'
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

# Event 106: Hari 6 — Kota Lama (Sabtu Pagi + Siang = 2 slot SO-07; syarat flag d6_outing_accepted atau weekend_outing_accepted dicek EventManager)
out.append('''-- Registrasi Event 106 (Hari 6: Kota Lama) di tbl_events (otoritatif) dan cermin tbl_game_events
INSERT OR REPLACE INTO tbl_events (
    event_id, event_title, npc_id, min_day, max_day, time_block, day_type,
    min_lang, min_etiq, min_mh, max_mh, min_ph, max_ph, min_theory, min_practice,
    min_guanxi, min_affection_state, min_rumor_level, prereq_event_id,
    req_flag_name, req_flag_val, priority, start_node_id, is_repeatable, is_completed,
    event_name, day_trigger, day_end, time_slot, is_workday,
    required_language, required_etiquette, required_flag_key, required_flag_value,
    start_dialogue_id, fail_language_node_id, fail_mianzi_node_id
) VALUES (
    106, 'Hari 6: Kota Lama', NULL, 6, 6, 'Pagi', 'Weekend',
    0, 0, 0, 100, 0, 100, 0, 0,
    0, 0, 0, NULL,
    NULL, 1, 88, 13001, 0, 0,
    'EVT_DAY6_KOTA_LAMA', 6, 6, 'Morning', 0,
    0, 0, NULL, 1,
    13001, 0, 0
);

INSERT OR REPLACE INTO tbl_game_events (
    event_id, event_code, event_name, priority, start_day, end_day, time_block, day_type,
    req_npc_id, req_min_affection_state, req_min_guanxi, req_min_ph, req_max_ph,
    req_min_mh, req_max_mh, req_min_acad_theory, req_min_acad_practice,
    req_min_lang, req_min_etiquette, req_rumor_level, req_flags, set_flags,
    dialogue_node_id, prereq_event_id, is_repeatable, is_completed, cost_time_block
) VALUES (
    106, 'EVT_DAY6_KOTA_LAMA', 'Hari 6: Kota Lama', 88, 6, 6, 'Pagi', 0,
    NULL, 0, 0, 0, 100,
    0, 100, 0, 0,
    0, 0, -1, NULL, NULL,
    13001, 0, 0, 0, 0
);''')

out_path = sys.argv[1] if len(sys.argv) > 1 else 'Assets/Scripts/Editor/Seeds/day6_kota_lama.sql'
with open(out_path, 'w', encoding='utf-8', newline='\n') as f:
    f.write('\n'.join(out) + '\n')

print(f'Day 6 OK: {len(nodes)} nodes ({NODE0}-{nid[0]-1}), {len(opts)} options ({OPT0}-{oid[0]-1}), {len(actual_flags)} flags verified.')
