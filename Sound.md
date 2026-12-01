# Sound — Back to Atoms

Checklist aset audio untuk desain permainan di [DESIGN_SYSTEM.md](DESIGN_SYSTEM.md#92-efek-ui-dan-audio). Fokus pertama: **satu loop BGM dan SFX Package 1**. Musik menjaga suasana santai; suara benda, alat, dan kartu harus tetap jelas di atasnya.

**Sudah ada:** ubah `☐` menjadi `☑` kalau klip sudah masuk ke `Assets/Audio/` dan asal serta izin pakainya sudah dicatat. Satu klip boleh dipakai untuk beberapa kebutuhan.

## BGM — prioritas

| Buat apa | Sound | Sudah ada | Deskripsi kebutuhan |
| --- | --- | :---: | --- |
| Menu, koleksi, dan gameplay | Instrumental akustik hangat: gitar lembut, piano, atau marimba | ☐ | Pakai satu loop tanpa vokal, jeda, atau lonjakan volume yang menutupi SFX. Jangan mulai ulang saat pindah layar. |

**Kandidat untuk didengar** — pilih satu, bukan tiga aset wajib:

| Kandidat | Cocok buat apa | Catatan |
| --- | --- | --- |
| [Easy Lemon — Kevin MacLeod](https://incompetech.com/music/royalty-free/index.html?Search=Search&isrc=USUAN1200076) | Pilihan pertama untuk gameplay | Gitar dan marimba, 82 BPM. Coba dulu sambil memainkan jalur pisang. |
| [Dream Culture — Kevin MacLeod](https://remote.incompetech.com/music/royalty-free/index.html?Search=Search&isrc=USUAN1300046) | Alternatif yang lebih tenang, terutama menu atau koleksi | Piano dan perkusi, 70 BPM. |
| [Pleasant Porridge — Kevin MacLeod](https://wwww.incompetech.com/music/royalty-free/index.html?Search=Search&isrc=USUAN2100004) | Alternatif kalau meja ingin terasa lebih hidup | Nuansa kafe; cek apakah drum menutupi bunyi benda yang kecil. |

## SFX — prioritas Package 1

### Kardus dan benda

| Buat apa | Sound | Sudah ada | Deskripsi kebutuhan |
| --- | --- | :---: | --- |
| Kardus datang | `duk` empuk di atas meja | ☐ | Mainkan saat kardus menyentuh meja. Pakai ulang untuk kiriman pengganti; jangan terdengar seperti alarm. |
| Kardus dibuka | Gesekan karton dan bunyi lipatan terbuka | ☐ | Sinkronkan dengan tutup kardus. Tambahkan suara selotip hanya kalau terlihat di animasi. |
| Barang lunak ditaruh | `tup` lembut | ☐ | Bunyi saat barang seperti pisang dilepas di meja, bukan saat diseret. |
| Barang keras ditaruh | `tik` pendek dari gelas atau benda keras | ☐ | Bedakan dari barang lunak. Bisa dipakai untuk gelas kosong dan gelas beker. |
| Pisang dibuka dengan Tangan | Robekan kulit lembut dan sedikit basah | ☐ | Mainkan saat kulit mulai lepas. Satu klip cukup meski animasinya punya beberapa sisi. |

### Empat alat

| Buat apa | Sound | Sudah ada | Deskripsi kebutuhan |
| --- | --- | :---: | --- |
| Pisau memotong | `srek-tak` pendek, bukan desing pedang | ☐ | Bunyikan tepat saat potongan terpisah atau model berganti. Satu klip dasar dulu. |
| Blender berputar | Motor naik → stabil → melambat | ☐ | Sesuaikan dengan animasi sekitar 1,6 detik. Jangan mulai ulang kalau tombol ditekan lagi saat proses berjalan. |
| Blowtorch menyala | Klik penyalaan kecil | ☐ | Mainkan sekali saat mulai memanaskan, bukan berulang selama klik ditahan. |
| Blowtorch memanaskan | Loop desis api lembut | ☐ | Hentikan saat klik dilepas atau tahap pemanasan selesai. Pisahkan dari suara benda yang bereaksi. |
| Baterai Setrum dipakai | `zzt` pendek, tidak melengking | ☐ | Sinkronkan dengan efek zap. Setrum tanpa perubahan boleh berbunyi, tapi tanpa SFX hasil atau chime. |

### Reaksi, UI, dan progres

| Buat apa | Sound | Sudah ada | Deskripsi kebutuhan |
| --- | --- | :---: | --- |
| Es mencair / air bergerak | Es beradu ringan atau riak pendek | ☐ | Bedakan dari desis alat. Utamakan momen es berubah menjadi segelas air. |
| Gelembung atau gas keluar | Beberapa `blup` kecil dengan embusan lembut | ☐ | Pakai satu bunyi reaksi per kejadian, termasuk saat H dan O muncul bersamaan. |
| Serbuk keluar dari blender | `fsh` kering dan pendek | ☐ | Bunyikan saat hasil keluar, terpisah dari motor. Pakai ulang untuk serbuk arang dan kaca. |
| Tombol UI ditekan | `tok` kecil dan netral | ☐ | Satu klip untuk Play, pilih paket, pengaturan, dan tutup kartu. Tidak perlu suara saat hover. |
| Kartu unsur baru tampil | Chime naik dua atau tiga nada | ☐ | Pakai satu motif untuk semua unsur. Mainkan saat masing-masing kartu tampil, bukan bersamaan saat beberapa unsur ditemukan. |
| Paket selesai | Jingle pendek dari motif penemuan | ☐ | Mainkan saat layar selesai muncul, setelah chime kartu terakhir. |

## Tambahan — setelah audio inti beres

| Buat apa | Sound | Sudah ada | Deskripsi kebutuhan |
| --- | --- | :---: | --- |
| Barang ditolak / aksi tanpa hasil | `tuk` tumpul | ☐ | Untuk barang yang tidak muat di blender atau respons netral. Jangan terdengar seperti hukuman. |
| Unsur yang sudah ditemukan muncul lagi | Kilau satu nada, lebih pelan dari chime | ☐ | Temani kilau visual tanpa memberi kesan ada kartu baru. |
| Tutup blender dan hasil jatuh | Klik tutup plastik dan ketukan lembut | ☐ | Ikuti momen tutup terpasang dan hasil tiba di meja. Pakai ulang ketukan benda kalau cocok. |
| Capit Baterai Setrum menempel | Klik logam kecil | ☐ | Mainkan sebelum zap kalau capit terlihat menempel. |
| Ambience ruangan | Suara latar ruangan yang lembut | ☐ | Tambah hanya kalau meja terasa terlalu hening saat tidak ada aksi. Jangan sampai bersaing dengan BGM. |

## Tambahan — Package 2 dan 3

Cari hanya untuk jalur yang jadi dipakai; gunakan ulang suara alat, gas, dan kartu dari Package 1.

| Buat apa | Sound | Sudah ada | Deskripsi kebutuhan |
| --- | --- | :---: | --- |
| Package 2 · Telur dikupas | Retak cangkang tipis | ☐ | Mainkan saat cangkang pertama terlepas. |
| Package 2 · Kotak korek dibuka | Gesekan karton kecil | ☐ | Tekankan awal gerakan kotak. Bedakan dari kardus kiriman yang lebih berat. |
| Package 2 · Pasta gigi dipencet | `squish` pendek | ☐ | Sinkronkan dengan pasta yang keluar dari tube. |
| Package 2 · Kaleng dipotong / fragmen keluar | Kerisik logam tipis | ☐ | Lapis dengan SFX pisau atau pakai sendiri saat fragmen keluar. Jangan terlalu keras. |
| Package 2 · Percikan atau nyala muncul | Kresek halus | ☐ | Mainkan saat efek visual mulai, tanpa bunyi ledakan besar. |
| Package 3 · Lampu atau komponen dibuka | Klik klip plastik atau logam kecil | ☐ | Bunyikan ketika bagian terlepas. Bisa dipakai ulang untuk casing. |
| Package 3 · Gas balon keluar | Desis udara singkat | ☐ | Mainkan saat balon dipotong. Pakai `pop` lembut hanya kalau animasinya menunjukkan letusan. |
| Package 3 · Butiran pupuk keluar | Gemerisik butiran kering | ☐ | Mainkan saat karung dibuka atau isinya tumpah. |
| Package 3 · Gas atau lampu menyala | Dengung pendek dan lembut | ☐ | Sinkronkan dengan nyala visual tanpa menutupi chime kartu. |

## Sumber dan cek di game

| Topik | Catatan |
| --- | --- |
| Rekam sendiri | Mulai dari kardus, kulit pisang, gelas, air, dan ketukan meja. Audio buatan AI tidak diizinkan menurut desain proyek. |
| Aset pihak ketiga | Cek aturan jam dan lisensi sebelum dipakai. Catat judul, pembuat, sumber, lisensi, dan perubahan seperti pemotongan loop. [Kenney Interface Sounds](https://kenney.nl/assets/interface-sounds) bisa jadi kandidat untuk klik UI. |
| Tes pertama | Mainkan jalur pisang dengan BGM aktif. Pastikan kulit terbuka, alat bekerja, hasil keluar, dan kartu Karbon terdengar sebagai empat momen berbeda. Cek juga sambungan loop dan berhentinya desis blowtorch saat klik dilepas. |
