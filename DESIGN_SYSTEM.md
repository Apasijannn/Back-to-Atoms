n# Design System: Back to Atoms

Acuan tim untuk aturan main, isi package, tools, dan teknik. Daftar model Blender ada di [Daftar_Aset_Blender.xlsx](Daftar_Aset_Blender.xlsx). Judul yang tampil di game saat ini masih "Urai".

**Arti status**

| Status | Arti |
|---|---|
| **Fix** | Sudah diputuskan. |
| **Usulan** | Belum diputuskan. |
| **Opsional** | Dikerjakan kalau masih ada waktu. |

**Daftar isi**

1. [Arah game](#1-arah-game)
2. [Package](#2-package)
3. [Aturan interaksi](#3-aturan-interaksi)
4. [Step tiap package](#4-step-tiap-package)
5. [Semua interaksi barang utama](#5-semua-interaksi-barang-utama)
6. [Tools](#6-tools)
7. [Teknik](#7-teknik)
8. [Aturan membuat aset](#8-aturan-membuat-aset)
9. [Daftar aset](#9-daftar-aset)
10. [Cek fakta](#10-cek-fakta)
11. [Keamanan konten](#11-keamanan-konten)
12. [Penyesuaian kode](#12-penyesuaian-kode)
13. [Keputusan terbuka](#13-keputusan-terbuka)

---

## 1. Arah game

Pemain menerima kiriman berisi benda sehari-hari, lalu mengutak-atiknya sampai menemukan unsur di dalamnya. Game harus terasa **cozy, santai, dan satisfying**.

Game ini dibuat untuk **game jam dengan waktu pengerjaan satu minggu**. Pemainnya minimal anak SMA.

| Prinsip | Penerapannya |
|---|---|
| Tanpa tekanan | Tidak ada timer, skor, nyawa, atau layar gagal. Hint disembunyikan dulu. |
| Interaksi hanya lewat alat | Pemain memakai Tangan, Pisau, Blender, Blowtorch, dan Baterai Setrum. Barang tidak bisa dicampur. |
| Semua aksi direspons | Barang berubah atau memberi respons visual. Hasilnya tidak harus unsur. |
| Tidak bisa buntu | Kalau unsur tidak bisa didapat lagi, barang sumbernya dikirim ulang. |
| Tidak makin sulit | Tiap package berisi 6 unsur, dan jalur utamanya 1–4 langkah. |
| Satisfying dulu | Realisme boleh dikurangi. Penjelasannya bisa ditaruh di catatan kecil pada kartu. |

**Aturan game jam:** aset tidak boleh dibuat dengan AI, tetapi kode boleh. Karena itu, perubahan tampilan dibuat lewat script dan shader sebanyak mungkin. Prefab prototipe dibuat dari bentuk dasar Unity lewat script, jadi ganti dengan model buatan tim.

---

## 2. Package

### 2.1 Isi package

Package hanya diberi nomor, tanpa nama tema. Setiap barang datang satu buah.

| Package | Barang yang datang | Unsur | Status |
|---|---|---|---|
| **Package 1** | Pisang, segelas es batu, garam kubus | C, H, O, Si, Na, Cl | Fix |
| **Package 2** | Telur, korek api kayu, kembang api kawat, pasta gigi, kaleng soda, sabun cuci | S, P, Mg, F, Al, B | Usulan |
| **Package 3** | Kamera sekali pakai, bohlam, balon, pupuk, batu zamrud | Li, Ne, Ar, He, N, Be | Usulan |

Jumlah package sudah diputuskan, yaitu **tiga dengan 6 unsur di tiap package**. Al dan B masuk ke Package 2, sedangkan Be digabung dengan isi Package 4 sebelumnya menjadi Package 3.

**Barang yang menghasilkan beberapa unsur**

| Barang | Unsur |
|---|---|
| Segelas es batu | H dan O dari airnya, lalu Si dari gelas kosongnya |
| Garam kubus | Na dan Cl |
| Kamera sekali pakai | Li dari baterai, Ne dari lampu indikator |

Segelas air tidak datang terpisah, karena berasal dari es batu yang mencair. Bohlam datang terpisah sebagai sumber Ar.

### 2.2 Alur package

1. Kardus datang ke meja, lalu dibuka.
2. Barang keluar ke tempat kosong di meja.
3. Setiap unsur baru menampilkan kartu.
4. Setelah keenam unsur ditemukan, tombol untuk lanjut muncul. Pemain tidak dipindahkan otomatis.
5. Package lama bisa dimainkan lagi.

Semua unsur masuk ke **satu koleksi**. Unsur yang sudah pernah ditemukan hanya menampilkan kilau kecil, tanpa kartu. Contohnya, hidrogen yang muncul lagi di jalur N.

### 2.3 Kirim ulang

Kalau unsur yang belum ditemukan tidak bisa didapat lagi, barangnya otomatis dikirim ulang. **Kalau satu barang menjadi sumber beberapa unsur, kirim satu saja.**

| Unsur yang belum ditemukan | Barang yang dikirim |
|---|---|
| H, O, Si | Segelas es batu |
| Na, Cl | Garam kubus |
| Li | Baterai kamera |
| Ne | Lampu indikator |
| Ar | Bohlam |
| Unsur lain | Barang asalnya |

---

## 3. Aturan interaksi

### 3.1 Urutan aturan

1. **Resep khusus** di bagian 4 atau 5.
2. **Aturan jenis barang** di bagian 3.2 kalau tidak ada resep khusus.
3. **Respons visual** kalau tidak ada perubahan. Barangnya tetap ada.

Arti simbol: **→** berubah menjadi barang lain, **~** hanya respons visual.

### 3.2 Aturan per jenis barang | Usulan gabungan

| Jenis | Tangan (klik) | Pisau | Blender | Blowtorch | Baterai Setrum |
|---|---|---|---|---|---|
| `makanan`: kulit pisang, telur matang | ~ goyang | → fragmen | → bubur | → abu | ~ zap |
| `kering`: kertas, kayu, karet, plastik | ~ goyang | → fragmen | → fragmen | → abu | ~ zap |
| `keras`: kaca, batu, cangkang telur | ~ berdenting | ~ pisau memantul | → serbuk | ~ memanas, lalu dingin | ~ zap |
| `logam` | ~ berdenting | ~ pisau memantul | → fragmen | ~ berpijar, lalu dingin | ~ percikan kecil |
| `komponen`: barang yang bisa dibuka | → bagian-bagiannya | → bagian-bagiannya | → fragmen | ~ bagian luar menghitam | ~ zap |
| `serbuk` dan kerak dalam gelas beker | ~ bergeser | ~ ada garis, lalu hilang | ~ berputar | ~ memanas, lalu dingin | ~ butiran bergetar |
| `cairan`: air, lelehan, bubur | ~ beriak | ~ terbelah, lalu menyatu | ~ kembali ke meja | Air → habis. Bubur → abu. Lelehan ~ bergelembung | ~ gelembung kecil |
| `gas` | ~ menyebar sedikit | ~ terbelah, lalu menyatu | ~ tidak bisa masuk | ~ bergerak karena panas | ~ kilau kecil |
| `sisa`: abu dan fragmen | ~ bergeser | ~ bergeser | ~ berputar | ~ membara, lalu padam | ~ percikan kecil |

- **Barang besar tidak muat di blender:** kamera sekali pakai, rangka kamera, balon, kaleng soda utuh, dan karung pupuk.
- Gelas yang masih berisi es atau air juga ditolak blender supaya H dan O tidak hilang.
- **Barang komponen harus dibuka dengan Tangan atau Pisau.** Kalau diblender, barangnya hancur menjadi fragmen. Unsur di dalamnya hilang, lalu barangnya dikirim ulang.
- Abu dan fragmen tidak punya kelanjutan, kecuali ada resep khusus. Contohnya, fragmen kaleng bercat.
- Wadah gelas beker hilang otomatis saat isinya habis. Gelas dari segelas es batu **tetap ada** karena dipakai untuk Si.

#### Bedanya dengan aturan teman

Tabel teman **sama dengan aturan di kode saat ini**, yaitu [trash_rules.json](Assets/Data/trash_rules.json). Isinya 18 aturan alat dan 1 aturan campuran.

| Bagian | Aturan teman | Versi sebelumnya di dokumen | Usulan gabungan |
|---|---|---|---|
| Jenis barang | 5 jenis, ditambah sampah dan efek | 12 jenis | 8 jenis, ditambah sisa |
| Barang tanpa resep | Menjadi sampah dan tidak bisa dilanjutkan | Banyak hasil masih bisa dilanjutkan | Menjadi bubur, serbuk, fragmen, atau abu. Umumnya tidak bisa dilanjutkan |
| Barang asal hilang | Pada 11 dari 18 aturan alat | Hanya kalau barangnya berubah | Hanya kalau barangnya berubah |
| Tidak ada efek | Pada 7 dari 18 aturan alat | Selalu ada respons visual | Selalu ada respons visual |
| Hilang tanpa hasil | Gas di blender dan cairan yang dibakar | Tidak ada | Gas tidak bisa masuk blender. Air yang habis menyisakan gelas |
| Blowtorch atau baterai pada gas | Belum diatur | Sudah diatur | Sudah diatur |
| Benda keras dan logam yang dibakar | Hangus dan barang asalnya hilang | Sebagian meleleh atau berubah, sisanya kembali seperti semula | Hanya berpijar, jadi gelas atau komponen tidak hilang |
| Barang yang bisa dibuka | Belum punya jenis sendiri | Terlepas menjadi komponen di blender | Dibuka dengan Tangan atau Pisau, dan hancur di blender |
| Campuran tanpa resep | Dua barang hilang menjadi campuran kotor | Barang hanya bergeser | Tidak ada campuran |
| Tangan | Belum ada | Tahan untuk membuka | Klik untuk membuka |

**Rekomendasi:** pakai struktur aturan teman karena sederhana dan sudah ada di kode. Tambahkan jenis `kering`, `komponen`, dan `serbuk`, lalu pastikan tidak ada barang yang hilang tanpa hasil.

### 3.3 Barang dengan barang | Fix

**Barang tidak bisa dicampur, jadi campuran kotor dihapus.** Barang yang bersentuhan hanya berhenti atau bergeser, dan tidak ada yang rusak.

Dengan aturan ini, **semua 18 unsur tetap bisa didapat**. Reaksi berikut dihapus atau diganti:

| Reaksi yang tidak dipakai | Unsur | Penggantinya |
|---|---|---|
| Garam + air | Cl | Garam leleh + Baterai Setrum |
| Serbuk kaca + arang | Si | Serbuk kaca dilelehkan, lalu disetrum |
| Cangkang telur + pasta gigi | F | Pasta gigi dilelehkan, lalu disetrum |
| Kembang api + korek api | Mg | Kembang api + Blowtorch |
| Serbuk sabun + air | B | Serbuk sabun langsung dibakar |
| Zamrud leleh + air | Be | Zamrud leleh + Baterai Setrum |
| Pupuk + air | N | Pupuk dibakar, lalu gasnya disetrum |
| Gas + mainan gelembung | He, Ar | Gas disetrum sampai menyala |
| Litium + air | Li | Tidak diperlukan, karena kartu Li muncul dari lembaran litium |
| Natrium + air | Na | Tidak diperlukan, karena kartu Na muncul setelah natrium dipotong |
| Batang korek digesek ke kertas gosok | P | Batang korek + Blowtorch. Efek kertas gosok yang aus tidak dipakai |

### 3.4 Kartu unsur | Fix

- **Kartu muncul saat hasil yang ditandai sebagai unsur keluar.** Hasil ini bisa berupa benda, gas, atau nyala.
- Ke-18 unsur memakai jenis kartu yang sama, termasuk yang hasilnya belum murni. Label Terpisah/Terdeteksi tidak dipakai.
- Kalau ada beberapa unsur baru, kartunya muncul bergantian dan ditutup oleh pemain.
- **Opsional:** catatan kecil di kartu, misalnya "Prosesnya disederhanakan" atau "Di kenyataannya berupa senyawa".

---

## 4. Step tiap package

**Klik** berarti memakai Tangan. Semua langkah Klik juga bisa dilakukan dengan Pisau.

### 4.1 Package 1 | Fix

| Unsur | Step | Kartu muncul saat |
|---|---|---|
| **C** | Pisang + Klik → daging + kulit. Daging atau kulit + Blowtorch → arang dengan bentuk yang sama. Arang + Blender → serbuk arang | Serbuk arang keluar dari blender |
| **H dan O** | Segelas es batu + Blowtorch → segelas air. Segelas air + Baterai Setrum → gas hidrogen + gas oksigen + gelas kosong | Kedua gas keluar |
| **Si** | Gelas kosong + Blender → serbuk kaca. Serbuk kaca + Blowtorch → kaca cair. Kaca cair + Baterai Setrum → butiran silikon + gelembung oksigen | Butiran silikon muncul |
| **Cl** | Garam kubus + Blowtorch → garam leleh. Garam leleh + Baterai Setrum → butiran natrium + gas klorin | Gas klorin keluar |
| **Na** | Lanjutan jalur Cl: butiran natrium + Pisau → natrium mengilap | Natrium mengilap muncul |

- **Gas klorin keluar saat garam leleh disetrum, bukan saat garam baru meleleh.** Melelehkan garam saja tidak memisahkan Na dan Cl.
- Kartu Cl muncul lebih dulu, lalu kartu Na muncul setelah butirannya dipotong. Kalau ingin keduanya muncul bersamaan, pindahkan pemicu Na ke butiran natrium.
- Garam berbentuk **kubus padat bertulisan GARAM**. Saat dibakar, kubusnya mengecil dan lelehannya muncul langsung di meja.
- H muncul di capit hitam (−) dan O di capit merah (+). Airnya memakai air biasa. Kebutuhan elektrolit tidak ditampilkan.
- Gelembung dari kaca cair adalah oksigen. Kalau O belum ditemukan, kartu O juga muncul.

### 4.2 Package 2

| Unsur | Status | Step | Kartu muncul saat |
|---|---|---|---|
| **S** | Fix | Telur + Blowtorch → telur matang. Telur matang + Klik → telur kupas + cangkang. Telur kupas + Pisau → putih telur + kuning telur. Putih telur + Blowtorch → putih telur gosong + gas bau telur | Gas keluar |
| **P** | Fix | Kotak korek + Klik → bungkus + batang korek. Bungkus + Pisau → kertas gosok + kertas bungkus. Kertas gosok + Blender → serbuk merah | Serbuk merah keluar dari blender |
| **Mg** | Usulan | Kembang api + Blowtorch → percikan putih + kawat sisa | Percikan putih muncul |
| **F** | Usulan | Pasta gigi + Klik → pasta + tube kosong. Pasta + Blowtorch → pasta kering. Pasta kering + Blowtorch → pasta leleh. Pasta leleh + Baterai Setrum → gas kuning pucat | Gas keluar |
| **Al** | Usulan | Kaleng soda + Pisau → dua potongan kaleng. Potongan + Blowtorch → catnya hilang. Potongan tanpa cat + Blender → fragmen aluminium | Fragmen aluminium keluar dari blender |
| **B** | Usulan | Sabun cuci + Blender → serbuk sabun. Serbuk sabun + Blowtorch → kerak putih. Kerak putih + Blowtorch → nyala hijau | Nyala hijau muncul |

- Gas bau telur adalah hidrogen sulfida (H₂S), tetapi tetap memunculkan kartu S.
- **Opsional:** jalur telur mentah (telur ceplok atau dadar), asap putih dari serbuk merah yang dibakar, dan percikan putih dari aluminium.
- Kaleng datang dalam keadaan kosong, jadi soda tidak perlu dibuat.

### 4.3 Package 3 | Usulan

**Langkah pembuka:** kamera sekali pakai + Klik → rangka kamera + lampu indikator + baterai kamera. Langkah ini cukup dilakukan sekali. Bohlam datang sendiri, jadi jalur Ar tidak perlu membuka kamera.

| Unsur | Step | Kartu muncul saat |
|---|---|---|
| **Li** | Baterai kamera + Klik → cangkang baterai + lembaran litium | Lembaran litium muncul |
| **Ne** | Lampu indikator + Baterai Setrum → menyala jingga | Lampu menyala |
| **Ar** | Bohlam + Klik → kaca + dudukan dan filamen + gas bohlam. Gas bohlam + Baterai Setrum → nyala ungu | Gas menyala |
| **He** | Balon + Pisau → karet balon + gas balon. Gas balon + Baterai Setrum → nyala merah muda keoranyean | Gas menyala |
| **N** | Pupuk + Klik → butiran pupuk + karung kosong. Butiran pupuk + Blowtorch → gas pesing. Gas pesing + Baterai Setrum → gas nitrogen + gas hidrogen | Gas nitrogen keluar |
| **Be** | Batu zamrud + Blender → serbuk zamrud. Serbuk zamrud + Blowtorch → lelehan hijau. Lelehan hijau + Baterai Setrum → butiran berilium abu-abu | Butiran berilium muncul |

- **Opsional:** lembaran litium + Blowtorch menghasilkan nyala merah tua.
- Saat dipecah, gas pesing juga menghasilkan hidrogen. Karena H sudah ditemukan di Package 1, hidrogen hanya menampilkan kilau kecil.

### 4.4 Perbandingan 10 jalur | Belum diputuskan

**K** = Klik, **P** = Pisau, **B** = Blender, **T** = Blowtorch, **S** = Baterai Setrum.

| Unsur | Versi teman | Versi sebelumnya di dokumen | Usulan gabungan | Alasan |
|---|---|---|---|---|
| **Mg** | P → kawat + lapisan abu-abu; B → serbuk; korek api → percikan putih | K → kembang api; T → percikan putih | T → percikan putih | Tidak memakai campuran dan paling cepat dibuat. Mengikis dan menggiling lapisannya juga berbahaya kalau ditiru |
| **F** | T → pasta kering; B → serbuk putih; S → gas kuning pucat | Cangkang telur yang dipanaskan + pasta gigi | K → pasta; T → kering; T → leleh; S → gas | Memakai hasil akhir versi teman. Pasta dilelehkan dulu supaya aturannya sama dengan garam |
| **Al** | P → kaleng + soda; T → tanpa cat; B → serbuk; T → percikan putih | P → potongan; B → serpihan; T → aluminium | P → potongan; T → tanpa cat; B → fragmen | Mengikuti versi teman, tetapi kartu muncul dari fragmen aluminium. Percikannya opsional |
| **B** | B → serbuk; air → air sabun; T → kerak; T → nyala hijau | Serbuk + air; T → kristal; T → nyala hijau | B → serbuk; T → kerak; T → nyala hijau | Sama dengan versi teman, tetapi tanpa air |
| **Li** | Baterai HP: S → menggembung; P → lembaran logam; air → desis; T → nyala merah tua | Baterai kancing: K → litium; P → litium mengilap | Baterai dari kamera sekali pakai: K → lembaran litium | **Baterai HP biasanya tidak berisi logam litium**, dan adegannya berbahaya. Nyala merah tua dari versi teman menjadi opsional |
| **Be** | B → serbuk; T → lelehan; S → butiran + kerak kaca | B → serbuk; T → lelehan; air → pecahan | B → serbuk; T → lelehan; S → butiran | Memakai versi teman tanpa kerak kaca. Hasilnya lebih jelas dan bisa memakai aset yang sama dengan Si |
| **He** | P → gas; T → tidak terbakar; gelembung sabun → melayang | K → gas; S → menyala | P → gas; S → menyala | Cara membukanya dari versi teman, dan nyalanya dari versi sebelumnya |
| **Ne** | S → menyala; P → gas; S → cahaya merah jingga | K → lampu indikator; S → menyala | K → lampu indikator; S → menyala | Lampu yang menyala sudah menunjukkan neon, jadi tidak perlu dipecahkan |
| **Ar** | S → bohlam menyala; P → gas; gelembung sabun → tenggelam | K → bohlam; K → gas; S → nyala ungu | K → bohlam; K → gas; S → nyala ungu | Bohlam yang menyala tetap jadi respons saat belum dibuka |
| **N** | B → serbuk; T → gas pesing; T → gas tak berbau + uap; T → api padam | Pupuk + air; S → nitrogen + hidrogen | K → butiran; T → gas pesing; S → nitrogen + hidrogen | Gas pesing dari versi teman digabung dengan Baterai Setrum. Membakar gas pesing bisa jadi jalur lain |

Langkah K untuk membuka kamera sekali pakai cukup dilakukan sekali. Jalur Li dan Ne sama-sama membutuhkannya.

**Hampir semua model bisa mulai dibuat sebelum jalur final dipilih**, karena perbedaan jalurnya bisa memakai aset bersama. Baterai untuk Li sudah diputuskan, yaitu baterai dari kamera sekali pakai.

---

## 5. Semua interaksi barang utama

**Tebal** berarti jalurnya masih bisa dilanjutkan ke unsur target. Barang yang tidak ada di tabel ini mengikuti bagian 3.2. Bagian untuk 10 unsur di [bagian 4.4](#44-perbandingan-10-jalur--belum-diputuskan) masih Usulan.

| Barang | Tangan | Pisau | Blender | Blowtorch | Baterai Setrum |
|---|---|---|---|---|---|
| Pisang | **Daging + kulit** | **Daging + kulit** | Bubur pisang | **Arang pisang utuh** | ~ zap |
| Daging atau kulit pisang | ~ goyang | Fragmen | Bubur pisang | **Arang** | ~ zap |
| Arang pisang | ~ debu tipis | ~ pisau memantul | **Serbuk arang** | ~ membara, lalu padam | ~ percikan kecil |
| Segelas es batu | ~ es berdenting | ~ goyang | ~ ditolak | **Segelas air** | ~ es berkilau |
| Segelas air | ~ beriak | ~ beriak | ~ ditolak | **Gelas kosong** untuk Si | **Hidrogen + oksigen + gelas kosong** |
| Gelas kosong | ~ berdenting | ~ pisau memantul | **Serbuk kaca** | ~ berpijar, lalu dingin | ~ zap |
| Serbuk kaca | ~ bergeser | ~ ada garis | ~ berputar | **Kaca cair** | ~ butiran bergetar |
| Kaca cair | ~ bergoyang | ~ terbelah, lalu menyatu | ~ kembali ke meja | ~ makin terang | **Butiran silikon + oksigen** |
| Garam kubus | ~ goyang | ~ pisau memantul | **Serbuk garam** | **Garam leleh** | ~ zap |
| Serbuk garam | ~ bergeser | ~ ada garis | ~ berputar | **Garam leleh dalam gelas beker** | ~ butiran bergetar |
| Garam leleh | ~ bergoyang | ~ terbelah, lalu menyatu | ~ kembali ke meja | ~ bergelembung | **Butiran natrium + gas klorin** |
| Butiran natrium | ~ bergeser | **Natrium mengilap** | ~ berputar | ~ nyala kuning singkat | ~ percikan kecil |
| Telur | ~ goyang | ~ goyang | Bubur telur | **Telur matang** | ~ zap |
| Telur matang | **Telur kupas + cangkang** | **Telur kupas + cangkang** | Bubur telur | ~ cangkang menghitam | ~ zap |
| Telur kupas | ~ memantul | **Putih telur + kuning telur** | Bubur telur | **Telur gosong + gas bau telur** | ~ zap |
| Putih telur | ~ memantul | Fragmen | Bubur telur | **Putih telur gosong + gas bau telur** | ~ zap |
| Kotak korek | **Bungkus + batang korek** | **Bungkus + batang korek** | Fragmen | ~ tepi menghitam | ~ zap |
| Bungkus korek | ~ goyang | **Kertas gosok + kertas bungkus** | Fragmen | Abu | ~ zap |
| Kertas gosok | ~ goyang | Fragmen | **Serbuk merah** | Abu | ~ zap |
| Batang korek | ~ bergeser | Fragmen | Fragmen | Menyala, lalu menjadi abu | ~ zap |
| Kembang api | ~ goyang | ~ goyang | ~ keluar lagi dalam keadaan utuh | **Percikan putih + kawat sisa** | ~ zap |
| Pasta gigi | **Pasta + tube kosong** | **Pasta + tube kosong** | Fragmen | ~ tube menghitam | ~ zap |
| Pasta | ~ goyang | ~ terbelah, lalu menyatu | ~ berputar | **Pasta kering** | ~ zap |
| Pasta kering | ~ goyang | ~ pisau memantul | **Serbuk pasta gigi** | **Pasta leleh** | ~ zap |
| Serbuk pasta gigi | ~ bergeser | ~ ada garis | ~ berputar | **Pasta leleh dalam gelas beker** | ~ butiran bergetar |
| Pasta leleh | ~ bergoyang | ~ terbelah, lalu menyatu | ~ kembali ke meja | ~ bergelembung | **Gas kuning pucat** |
| Kaleng soda | ~ berdenting | **Potongan kaleng** | ~ ditolak | **Kaleng tanpa cat** | ~ percikan kecil |
| Kaleng tanpa cat | ~ berdenting | **Potongan tanpa cat** | ~ ditolak | ~ memanas, lalu dingin | ~ percikan kecil |
| Potongan kaleng | ~ berdenting | ~ pisau memantul | **Fragmen kaleng bercat** | **Potongan tanpa cat** | ~ percikan kecil |
| Potongan tanpa cat | ~ berdenting | ~ pisau memantul | **Fragmen aluminium** | ~ memanas, lalu dingin | ~ percikan kecil |
| Fragmen kaleng bercat | ~ bergeser | ~ bergeser | ~ berputar | **Fragmen aluminium** | ~ percikan kecil |
| Sabun cuci | ~ busa kecil | **Fragmen sabun** | **Serbuk sabun** | ~ mengilap, lalu kembali | ~ zap |
| Fragmen sabun | ~ bergeser | ~ bergeser | **Serbuk sabun** | ~ mengilap, lalu kembali | ~ zap |
| Serbuk sabun | ~ bergeser | ~ ada garis | ~ berputar | **Kerak putih** | ~ butiran bergetar |
| Kerak putih | ~ bergeser | ~ ada garis | ~ berputar | **Nyala hijau** | ~ zap |
| Kamera sekali pakai | **Rangka + lampu indikator + baterai** | **Rangka + lampu indikator + baterai** | ~ ditolak | ~ bagian luar menghitam | ~ lampu kilat menyala sebentar |
| Rangka kamera | ~ berdenting | ~ pisau memantul | ~ ditolak | ~ memanas, lalu dingin | ~ zap |
| Baterai kamera | **Cangkang + lembaran litium** | **Cangkang + lembaran litium** | Fragmen | ~ bagian luar menghitam | ~ percikan kecil |
| Lampu indikator | ~ berdenting | ~ pisau memantul | Fragmen | ~ kaca memanas, lalu dingin | **Menyala jingga** |
| Bohlam | **Kaca + dudukan dan filamen + gas bohlam** | **Kaca + dudukan dan filamen + gas bohlam** | Fragmen | ~ kaca memanas, lalu dingin | ~ menyala sebentar |
| Gas bohlam | ~ menyebar sedikit | ~ terbelah, lalu menyatu | ~ tidak bisa masuk | ~ bergerak | **Nyala ungu** |
| Balon | ~ memantul | **Karet balon + gas balon** | ~ ditolak | **Karet balon + gas balon** | ~ debu menempel |
| Gas balon | ~ menyebar sedikit | ~ terbelah, lalu menyatu | ~ tidak bisa masuk | ~ tidak terbakar | **Nyala merah muda keoranyean** |
| Pupuk | **Butiran pupuk + karung kosong** | **Butiran pupuk + karung kosong** | ~ ditolak | ~ karung menghitam | ~ zap |
| Butiran pupuk | ~ bergeser | ~ ada garis | **Serbuk pupuk** | **Gas pesing** | ~ butiran bergetar |
| Serbuk pupuk | ~ bergeser | ~ ada garis | ~ berputar | **Gas pesing** | ~ butiran bergetar |
| Gas pesing | ~ menyebar sedikit | ~ terbelah, lalu menyatu | ~ tidak bisa masuk | **Gas nitrogen + uap air** | **Gas nitrogen + gas hidrogen** |
| Batu zamrud | ~ berkilau | ~ pisau memantul | **Serbuk zamrud** | ~ berpijar, lalu dingin | ~ kilau hijau |
| Serbuk zamrud | ~ bergeser | ~ ada garis | ~ berputar | **Lelehan hijau** | ~ butiran bergetar |
| Lelehan hijau | ~ bergoyang | ~ terbelah, lalu menyatu | ~ kembali ke meja | ~ bergelembung | **Butiran berilium** |

Barang yang sudah memunculkan kartu unsurnya bertahan di meja dan hanya memberi respons visual. Contohnya, serbuk arang dan natrium mengilap. Gas hasil akhir hilang sendiri (lihat [bagian 7.7](#77-gas)).

---

## 6. Tools

### 6.1 Kontrol | Fix

Tombol alat di layar dipakai untuk **memunculkan alat 3D di meja**. Tangan tidak punya tombol.

| Aksi | Hasil |
|---|---|
| Klik tombol alat | Alat muncul di meja |
| Klik alat di meja | Alat diberi highlight dan siap dipakai |
| Klik dua kali alat di meja | Alat hilang dari meja dan kembali ke tombolnya |
| Tidak ada alat yang aktif | Pemain memakai Tangan |
| Klik barang dengan Tangan | Barang yang bisa dibuka langsung terbuka |
| Tahan klik, lalu geser | Barang berpindah |
| Klik barang dengan Pisau atau Baterai Setrum | Alat dipakai pada barang itu |
| Tahan klik dengan Blowtorch | Barang dipanaskan |
| Geser barang ke Blender, lalu tekan tombolnya | Barang diblender |

**Usulan detail**

- Klik area kosong di meja untuk melepas alat dan kembali ke Tangan. Alat tetap aktif setelah dipakai.
- Bedakan klik dan geser dari jarak gerakan mouse. Kalau kurang dari sekitar 8 piksel, anggap sebagai klik.
- Klik dua kali hanya berlaku pada **alat di meja**, bukan tombolnya. Dengan begitu, alat tidak langsung hilang saat baru dimunculkan.

### 6.2 Tangan | Fix

- Tangan adalah **kondisi awal** dan aktif saat tidak ada alat lain yang dipilih.
- Barang dibuka dengan **satu klik**. Pisau juga bisa dipakai untuk membuka.
- Barang yang bisa dibuka bergerak sedikit saat disorot kursor.
- Tidak perlu model tangan 3D. Cukup ikon kursor 2D.

### 6.3 Pisau | Fix

1. Titik pegang pisau ada di gagang. Pisau mengikuti kursor dan sedikit miring saat digerakkan.
2. Saat diklik, pisau mengayun sekitar 12° selama kira-kira 0,2 detik.
3. Garis putih muncul, dan **model diganti saat garisnya paling terang**.
4. Potongan bergeser sedikit, lalu berhenti.

Kalau pisau dipakai untuk membuka, garis putihnya muncul di sambungan barang.

### 6.4 Blender | Fix

| Tahap | Tampilan |
|---|---|
| 1. Barang didekatkan | Tutup terbuka. Barang yang terlalu besar ditolak dan kembali ke meja. |
| 2. Barang dilepas | Barang masuk, lalu tutup terpasang. |
| 3. Tombol ditekan | Mata pisau berputar dan blender bergetar selama sekitar 1,6 detik. |
| 4. Di tengah putaran | Barang berubah menjadi bubur, serbuk, atau fragmen. |
| 5. Selesai | **Barang hasilnya keluar.** Kartu hanya muncul kalau hasilnya ditandai sebagai unsur. |

| Hasil | Berasal dari | Tampilan |
|---|---|---|
| Bubur | Makanan | Dalam gelas beker kecil |
| Serbuk | Arang, kaca, garam, zamrud, sabun, pupuk, pasta kering, dan kertas gosok | Dalam gelas beker kecil |
| Fragmen | Logam, kertas, karet, plastik, dan barang komponen | Satu kelompok berisi 10 potongan |

- Blender memproses satu barang dalam satu waktu.
- Barang yang ditolak ada di [bagian 3.2](#32-aturan-per-jenis-barang--usulan-gabungan).

### 6.5 Blowtorch | Fix

**Semua efek blowtorch dibuat lewat script, shader, dan partikel.** Kalau bentuk barang berubah total, modelnya diganti saat tertutup efek.

| Reaksi | Barang | Cara membuat |
|---|---|---|
| Gosong dan jadi arang | Pisang, telur | Warna menggelap dari titik api, dengan mesh yang sama |
| Berpijar | Kaca, batu, logam | Emission naik, lalu turun |
| Cat hilang | Kaleng soda | Warna cat berubah menjadi warna logam |
| Meleleh di meja | Garam kubus, pasta kering | Barang mengecil dan genangan membesar |
| Meleleh di gelas beker | Serbuk kaca, zamrud, garam, dan pasta gigi | Isi serbuk diganti isi cairan |
| Mencair atau habis | Es batu, air | Ukuran es dan tinggi air diubah |
| Terbakar | Korek, kembang api, kertas | Partikel api atau percikan. Barang mengecil atau diganti |
| Meletus | Balon | Balon membesar sedikit, hilang, lalu karetnya muncul |

- Pemain menahan klik selama 1–2 detik. Progresnya tidak turun saat klik dilepas.
- Setelah satu tahap selesai, pemanasan berhenti. Pemain harus melepas klik sebelum lanjut ke tahap berikutnya.

### 6.6 Baterai Setrum | Usulan bentuk

Bentuknya baterai kotak besar seperti mainan, dengan **capit merah (+)** dan **capit hitam (−)**. Saat barang diklik, capit otomatis menempel pada barang. Kabel dan zap dibuat dengan Line Renderer.

| Barang | Capit merah (+) | Capit hitam (−) |
|---|---|---|
| Air | Oksigen | Hidrogen |
| Garam leleh | Klorin | Natrium |
| Kaca cair | Oksigen | Silikon |
| Pasta leleh | Gas kuning pucat | Busa kecil |
| Lelehan hijau | Gelembung kecil | Berilium |

- Baris pasta leleh dan lelehan hijau disederhanakan supaya pola visualnya sama.
- Pada gas pesing, zap muncul di antara kedua capit. Gas nitrogen dan hidrogen keluar dari awan yang sama.
- **Garam, kaca, pasta, dan zamrud harus dilelehkan dulu sebelum dipisahkan dengan setrum.** Dalam bentuk padat, barang itu hanya terkena zap.
- Jangan membuat area besar berkedip lebih dari 3 kali per detik.

---

## 7. Teknik

Angka di bagian ini adalah **target awal** dan harus diuji di build WebGL.

### 7.1 Menyeret barang | Fix

- Pemain bebas menggeser barang ke mana saja di atas meja. Barang **selalu menempel di meja**, jadi tidak bisa terlempar, memantul, atau jatuh.
- Saat dilepas, kecepatannya langsung nol dan barang tetap di posisi itu. Posisinya dibatasi oleh tepi meja.
- Barang biasa tidak memakai Rigidbody dinamis. Satu barang punya satu `ItemView` dan satu collider sederhana.

### 7.2 Fragmen: satu pilihan, banyak potongan

Secara logika, fragmen adalah **satu barang dengan 10 mesh kecil**.

| Cara | Cara kerja | Pemakaian |
|---|---|---|
| **A. Pegas dari kode (disarankan)** | Tiap potongan punya posisi tujuan. Saat diseret, potongan mengikuti dengan jeda yang sedikit berbeda. | Semua fragmen |
| **B. Rigidbody sementara** | Fisika aktif kurang dari 1 detik saat fragmen keluar dari blender, lalu kembali memakai cara A. | Opsional, kalau cara A kurang natural |

Kalau memakai cara B, jangan jadikan Rigidbody yang masih aktif sebagai child dari objek yang sedang diseret. Posisi keduanya bisa tidak sinkron.

### 7.3 Serbuk, bubur, dan cairan | Fix

Serbuk dan bubur memakai **gelas beker kecil**, bukan mangkuk. Tidak ada simulasi cairan.

| Bentuk | Cara membuat |
|---|---|
| Serbuk | Satu mesh gundukan. Warnanya diganti lewat material. |
| Bubur | Satu permukaan tebal di gelas beker. |
| Cairan di gelas beker | Satu mesh isi cairan. Kaca cair dan lelehan hijau diberi emission. |
| Air di gelas | Mesh air mengikuti bagian dalam gelas. Tingginya diatur lewat skala. |
| Lelehan di meja | Mesh genangan membesar dari skala 0. |

**Aturan lelehan:** barang padat meleleh di meja, sedangkan serbuk meleleh di dalam gelas bekernya. Lelehan tidak mengeras sendiri, jadi tidak ada batas waktu tersembunyi.

### 7.4 Es batu mencair

**File Blender:** `gelas`, `es_1`, `es_2`, `es_3`, dan `air`.

- Buat sisi gelas hampir lurus. Pivot `air` ada di dasarnya, dan ukurannya sedikit lebih kecil dari bagian dalam gelas.
- Simpan progres `cair` dari 0 sampai 1. Progres naik saat dipanaskan dan tidak turun saat klik dilepas.
- Tiap es mengecil bergiliran: `es_1` pada 0–0,7, `es_2` pada 0,15–0,85, dan `es_3` pada 0,3–1.
- Air naik bersamaan, dan es yang tersisa mengikuti permukaannya.
- Di akhir, ganti ke `segelas_air` dengan posisi gelas dan tinggi air yang sama.
- Saat disetrum, turunkan air sampai habis, lalu ganti ke `gelas_kosong`.

### 7.5 Efek panas

Gunakan satu Shader Graph URP untuk barang padat.

| Properti | Fungsi |
|---|---|
| `_Char` (0–1) | Menggelapkan warna dan menambah pola hangus |
| `_Heat` (0–1) | Menambah emission merah ke oranye |
| `_BurnCenter`, `_BurnRadius` | Menyebarkan efek dari titik api, dalam object space |
| `_PaintOff` (0–1) | Mengubah warna cat kaleng menjadi warna logam |

- Arang dan bagian yang gosong memakai mesh asal. Contohnya, arang daging pisang memakai mesh daging dengan `_Char = 1`.
- Aluminium cukup dibuat mengilap, **jangan dibuat berpijar merah terang**.
- Gunakan instance material hanya saat barang dipanaskan, lalu hapus bersama barangnya. `MaterialPropertyBlock` membuat objek tidak kompatibel dengan SRP Batcher.

### 7.6 Pisang dan barang yang bisa dibuka

- `kulit_1` sampai `kulit_4` punya pivot di pangkal. Saat dibuka, tiap sisi berputar dengan jeda sekitar 0,08 detik.
- Sebelum dibuka, semua bagian masih satu barang. Setelah dibuka, setiap hasil menjadi barang sendiri.
- Hasil muncul dari posisi bagian aslinya, lalu bergeser sedikit.
- Semua potongan dibuat di Blender. Jangan memotong mesh saat game berjalan.

### 7.7 Gas

**Gas tidak memakai tabung dan tidak perlu model Blender.** Gunakan Particle System dengan toon shader opaque.

| Jenis gas | Contoh | Perilaku |
|---|---|---|
| **Hasil akhir** | H, O, Cl, gas bau telur, F, N | Gas keluar, kartu muncul, lalu gas hilang setelah sekitar 3 detik |
| **Masih bisa diproses** | Gas balon, gas bohlam, gas pesing | Tetap menjadi barang, punya collider, dan bisa digeser |

- Pakai **Render Mode: Mesh** dengan Sphere bawaan Unity untuk membuat gumpalan. Mulai dari 10–15 partikel per gas, lalu cek performanya.
- Material opaque tidak bisa memudar lewat transparansi. Jadi, **buat gumpalannya mengecil sampai hilang** dengan Size over Lifetime.
- Pilihan lainnya adalah sprite 2D buatan tim.
- Cl berwarna kuning kehijauan, sedangkan F kuning pucat. H, O, N, He, Ar, gas bau telur, dan gas pesing sebenarnya tidak berwarna, jadi warnanya di game hanya penanda.
- Setelah He atau Ar disetrum, gasnya menyala, kartunya muncul, lalu gasnya menghilang.

### 7.8 Urutan satu transisi

1. Input barang dikunci sebentar.
2. Alat dan efek dijalankan.
3. Model diganti saat tertutup efek.
4. Barang hasil muncul, bergerak sedikit, lalu diam.
5. Kalau hasilnya ditandai sebagai unsur, kartunya masuk ke antrean.

Transisi satu barang tidak boleh menghalangi pemain menggeser barang lain.

### 7.9 Target performa awal

| Bagian | Target |
|---|---|
| Barang di meja | Sekitar 30 |
| Barang kecil | 300–1.500 triangle |
| Barang besar dan alat | 2.000–6.000 triangle |
| Satu kelompok fragmen | Maksimal 1.500 triangle |
| Tekstur | 512 px untuk barang kecil, 1.024 px untuk barang besar dan alat |
| Partikel gas | Sekitar 60 partikel mesh di seluruh layar |

---

## 8. Aturan membuat aset

### 8.1 Gaya visual

Bentuknya **semi-realistis, sederhana, dan membulat**. Barang harus bisa dikenali dari siluetnya.

| Pemakaian | Warna | Status |
|---|---|---|
| Teks | `#2F3A40` | Sudah ada di game |
| Panel | `#F4F6F5`, `#FFFFFF` | Sudah ada di game |
| Garis | `#C7D8D3` | Sudah ada di game |
| Mint dan alas potong | `#CFE8DF` | Sudah ada di game |
| Meja | `#E8DCC8` | Sudah ada di game |
| Kardus | `#C8A27A` | Sudah ada di game |
| Kuning mentega | `#F3D58A` | Usulan aksen hangat |
| Terakota | `#D98B6A` | Usulan aksen hangat |

### 8.2 File Blender dan FBX

- Satu file `.blend` berisi satu keluarga barang. Daftarnya ada di [Daftar_Aset_Blender.xlsx](Daftar_Aset_Blender.xlsx).
- Barang utuh disusun dari bagian-bagiannya. Contohnya, kaleng utuh terdiri dari bagian atas dan bawah, jadi tidak perlu model kaleng utuh terpisah.
- Ekspor satu FBX untuk tiap bentuk yang butuh model. Kalau hanya warnanya yang berubah, buat prefab baru dengan mesh yang sama.
- Pakai huruf kecil dan `_` untuk nama, misalnya `daging_pisang`.
- Awali nama titik bantu dengan `titik_`, misalnya `titik_capit_plus` dan `titik_hasil_1`.

### 8.3 Ukuran, pivot, dan sisi depan

- Barang kecil berukuran 0,6–0,9 unit, barang sedang 1–1,3 unit, dan barang besar 1,6–2,2 unit.
- Area dasar barang biasa maksimal 1,5 × 1,4 unit, karena grid saat ini berjarak 1,8 × 1,65 unit.
- Pivot barang ada di tengah bawah. Pivot bagian bergerak ada di engsel, pangkal, atau porosnya, sedangkan pivot pisau dan blowtorch ada di gagang.
- Kamera melihat dari depan atas dengan sudut 38°. Di Unity, sisi depan barang menghadap **−Z**.
- Terapkan rotasi dan skala sebelum ekspor, lalu **tes satu FBX di Unity dulu**.

### 8.4 Bagian dalam

Barang yang bisa dibuka atau dipotong harus punya ketebalan dan sisi dalam. Contohnya kulit pisang, cangkang telur, kaleng, kotak korek, dan baterai kamera.

### 8.5 Folder Unity

```text
Assets/
├─ Art/
│  ├─ Models/     FBX
│  ├─ Textures/
│  ├─ Materials/
│  └─ VFX/
└─ Prefabs/
   └─ Final/      prefab final
```

**Jangan menyimpan prefab final langsung di `Assets/Prefabs/`.** Menu `Tools → Urai → Build Project` akan menimpa prefab dengan nama yang sama. Simpan di `Assets/Prefabs/Final/`, lalu pasang ke `ItemVisualLibrary`.

### 8.6 Checklist sebelum aset diterima

- [ ] Dibuat tim tanpa AI.
- [ ] Nama, pivot, skala, dan sisi depannya benar.
- [ ] Tidak ada celah saat semua bagian masih utuh.
- [ ] Bentuk asal dan hasilnya tidak melompat saat diganti.
- [ ] Barang mudah dikenali di kamera game.

---

## 9. Daftar aset

### 9.1 Model Blender

**Daftar lengkapnya ada di [Daftar_Aset_Blender.xlsx](Daftar_Aset_Blender.xlsx).** Daftar model tidak ditulis ulang di sini supaya hanya ada satu versi.

| Kelompok | Jumlah file `.blend` |
|---|---:|
| Barang sumber unsur | 13 |
| Barang hasil bersama | 2 |
| Tools | 4 |
| Meja dan kardus | 2 |
| **Total** | **21** |

Tab **Tanpa Blender** berisi tampilan yang dibuat dengan script, shader, atau partikel. Aset untuk jalur opsional belum dimasukkan.

### 9.2 Efek, UI, dan audio

Gambar, ikon, dan audio juga tidak boleh dibuat dengan AI.

**Efek di Unity**

- [ ] Garis irisan, zap, dan kabel capit
- [ ] Api, percikan, uap, dan gelembung
- [ ] Gas dengan beberapa warna
- [ ] Nyala hijau (B), jingga (Ne), ungu (Ar), dan merah muda keoranyean (He)
- [ ] Kilau untuk unsur baru dan unsur yang ditemukan lagi

**UI**

- [ ] Kartu unsur dan koleksi 18 unsur
- [ ] Pilihan untuk 3 package dan tombol lanjut
- [ ] Empat tombol alat, highlight, dan ikon kursor Tangan

**Audio**

- [ ] Pisau, blender, blowtorch, dan setrum
- [ ] Kardus, membuka barang, menaruh barang, dan kartu unsur
- [ ] Satu musik santai

### 9.3 Urutan pengerjaan

1. **Prototipe Package 1:** segelas es batu, pisang, gelas beker, dan keempat alat untuk jalur C, H, dan O.
2. Coba prototipe di build WebGL.
3. Tambahkan garam kubus serta jalur Na, Cl, dan Si. **Di tahap ini, Package 1 sudah bisa dimainkan.**
4. Buat Package 2, lalu Package 3.
5. Kerjakan bagian Opsional kalau masih ada waktu.

---

## 10. Cek fakta

**Sesuai** berarti konsep utamanya benar. **Disederhanakan** berarti ada syarat atau proses nyata yang dihilangkan. Kolom terakhir bisa dipakai sebagai bahan catatan kecil di kartu.

| Unsur | Hasil | Penjelasan | Sumber |
|---|---|---|---|
| C | Sesuai | Arang kaya karbon, tetapi bukan karbon murni. | [1] |
| H, O | Disederhanakan | Elektrolisis air menghasilkan H₂ di katode (−) dan O₂ di anode (+). Biasanya perlu elektrolit. | [2] |
| Na, Cl | Disederhanakan | Na dan Cl₂ terpisah saat **NaCl leleh dialiri listrik**. Melelehkan garam saja tidak menghasilkan Cl₂. Pada suhu itu, Na sebenarnya masih cair. | [3], [4] |
| Si | Disederhanakan | Penelitian elektrolisis lelehan batuan bulan menyebut oksigen serta terutama besi dan silikon sebagai hasilnya. Di eksperimen lain, silikon **tidak mudah tereduksi**. Keduanya tidak menguji kaca gelas biasa. | [5], [6] |
| S | Disederhanakan | Gas dari telur adalah H₂S, yaitu senyawa yang mengandung sulfur. | [7], [8] |
| P | Disederhanakan | Bidang gesek korek mengandung fosfor merah bersama bahan lain, jadi serbuknya tidak murni. | [9] |
| Mg | Disederhanakan | Lapisan kembang api kawat berisi bahan bakar logam, oksidator, dan perekat. Logamnya tidak selalu magnesium. | [10], [11] |
| F | Disederhanakan | Fluor memang gas kuning pucat. Moissan mendapatkannya dengan elektrolisis KHF₂ dalam HF tanpa air, **bukan dari pasta gigi**. | [12] |
| Al | Disederhanakan | Kaleng memakai paduan aluminium, jadi fragmennya bukan Al murni. | [13] |
| B | Disederhanakan | Boron bisa memberi nyala hijau, tetapi natrium bisa menutupinya dengan warna kuning. Tidak semua sabun cuci mengandung boron. | [14], [15] |
| Be | Disederhanakan | Zamrud mengandung berilium, tetapi menyetrum zamrud leleh bukan cara produksi yang ditemukan. Di industri, berilium dibuat lewat senyawa lain, misalnya dengan elektrolisis BeCl₂. | [16], [17] |
| Li | Disederhanakan | Baterai ion litium umumnya **tidak berisi logam litium**. Baterai litium primer, misalnya Li/MnO₂, memakai logam litium sebagai anode. Kamera sekali pakai biasanya memakai baterai alkalin, jadi di game baterainya dianggap baterai litium. | [18], [19] |
| He, Ar | Disederhanakan | Warna nyalanya terlihat pada gas bertekanan rendah dengan tegangan tinggi. Bohlam pijar biasa dapat berisi campuran Ar dan N₂. | [20], [21] |
| Ne | Disederhanakan | Lampu indikator neon menyala jingga, tetapi perlu tegangan jauh lebih tinggi daripada baterai biasa. | [22] |
| N | Disederhanakan | Urea yang dipanaskan menghasilkan amonia dan asam isosianat. Percikan listrik bisa memecah amonia menjadi N₂ dan H₂. Hasil lain dari pemanasan urea tidak ditampilkan. | [23], [24] |

**Cara mengecek**

- **Halamannya dibaca langsung:** [4], [5], [6], [10], [12], [17], dan [18]. Yang dibaca dari [5] dan [6] adalah abstraknya.
- Sumber lainnya baru dicek lewat ringkasan hasil pencarian.
- Halaman [23] dan [24] untuk jalur N **gagal dibuka**, jadi isinya juga baru dicek dari ringkasan. Begitu juga dengan pembakaran amonia menjadi nitrogen dan uap air, yang dipakai di jalur lain untuk N.

**Belum punya sumber pendukung**

- F₂ dari pasta gigi yang dilelehkan, B dari sabun batang, dan Be dari zamrud leleh yang disetrum.
- Silikon dari **kaca gelas biasa** yang dilelehkan dan disetrum.
- Kamera sekali pakai yang memakai baterai litium.

Jalur **F, B, Be, dan Si** perlu dicek guru atau dosen kimia kalau game akan dipakai untuk belajar.

### Sumber

1. [Britannica: Charcoal](https://www.britannica.com/science/charcoal)
2. [Wikipedia: Electrolysis of water](https://en.wikipedia.org/wiki/Electrolysis_of_water)
3. [Wikipedia: Downs cell](https://en.wikipedia.org/wiki/Downs_cell)
4. [Chemguide: elektrolisis lelehan](https://chemguide.co.uk/14to16/electrolysis/melts.html)
5. [MIT dan NASA: elektrolisis lelehan batuan bulan](https://ntrs.nasa.gov/api/citations/20110008535/downloads/20110008535.pdf)
6. [NASA: elektrolisis lelehan silikat (Keller)](https://ntrs.nasa.gov/citations/19930017490)
7. [University of Nebraska-Lincoln: cincin hijau pada telur](https://food.unl.edu/how-avoid-green-ring-hard-boiled-egg-yolks/)
8. [NIOSH: Hydrogen sulfide](https://www.cdc.gov/niosh/npg/npgd0337.html)
9. [Britannica: Match](https://www.britannica.com/science/match-tinder)
10. [Wikipedia: Sparkler](https://en.wikipedia.org/wiki/Sparkler)
11. [Compound Interest: The Chemistry of Sparklers](https://www.compoundchem.com/2014/11/04/sparklers/)
12. [RSC Education: Fluorine](https://edu.rsc.org/elements/fluorine/2020008.article)
13. [Taylor & Francis: Aluminium-magnesium alloys](https://taylorandfrancis.com/knowledge/Engineering_and_technology/Chemical_engineering/Aluminium-magnesium_alloys)
14. [Wikipedia: Flame test](https://en.wikipedia.org/wiki/Flame_test)
15. [Regulasi Uni Eropa No. 109/2012](https://www.legislation.gov.uk/eur/2012/109/introduction/data.html)
16. [US EPA: Beryllium](https://archive.epa.gov/epawaste/nonhaz/industrial/special/web/pdf/id4-ber.pdf)
17. [Paten US2041131A: elektrolisis berilium](https://patents.google.com/patent/US2041131)
18. [Wikipedia: Lithium metal battery](https://en.wikipedia.org/wiki/Lithium_metal_battery)
19. [Energizer: Lithium Coin Application Manual](https://data.energizer.com/pdfs/lithiumcoin_appman.pdf)
20. [LibreTexts: Gas Discharge Tubes](https://chem.libretexts.org/Ancillary_Materials/Demos_Techniques_and_Experiments/Lecture_Demonstrations/Additional_Demos/Gas_Discharge_Tubes)
21. [Lamptech: gas pada bohlam pijar](https://lamptech.co.uk/Documents/IN%20Gases.htm)
22. [Wikipedia: Neon lamp](https://en.wikipedia.org/wiki/Neon_lamp)
23. [RSC: penguraian urea karena panas](https://pubs.rsc.org/en/content/articlehtml/2019/cp/c9cp01529a)
24. [Tesis Caltech (Welge, 1936): penguraian amonia dengan percikan listrik](https://thesis.library.caltech.edu/16845/1/Welge_HJ_1936.pdf)

**Sumber teknis dan keamanan**

- [Unity: objek yang tidak kompatibel dengan SRP Batcher](https://docs.unity3d.com/Manual/SRPBatcher-Incompatible.html)
- [Unity Discussions: Rigidbody child dan parent](https://discussions.unity.com/t/how-to-move-a-rigidbody-child-along-with-a-rigidbody-parent/357740)
- [W3C: batas tiga kilatan](https://www.w3.org/WAI/WCAG22/Understanding/three-flashes-or-below-threshold.html)
- [Honor: baterai HP yang menggembung](https://www.honor.com/uk/blog/phone-battery-swelling-up/)

---

## 11. Keamanan konten

**Adegan ledakan dan kecelakaan dijadikan Opsional.** Adegan ini bisa mengajarkan bahwa suatu aksi berbahaya, asalkan akibatnya terlihat jelas.

| Boleh | Hindari |
|---|---|
| Aksi berbahaya → ledakan kartun → pesan singkat "Jangan ditiru" | Aksi berbahaya menjadi cara untuk mendapatkan kartu unsur |
| Barang yang rusak dikirim ulang tanpa hukuman | Menampilkan takaran, voltase, atau cara praktiknya |

**Intinya: kartu unsur adalah hadiah.** Kalau pemain mendapat kartu setelah merusak baterai HP atau menggiling kembang api, pesannya menjadi "cara ini berhasil", bukan "cara ini berbahaya". Karena itu, jalur Mg dan Li dari versi teman tidak dijadikan jalur utama.

- Tampilkan peringatan "Adegan fiktif, jangan ditiru" saat game pertama kali dibuka.
- Jangan menampilkan orang yang menghirup gas atau memakan hasil percobaan.
- Jangan memakai merek asli.

---

## 12. Penyesuaian kode

**Status 2 Desember 2026:** semua baris di tabel ini sudah dikerjakan di sistem baru (`Scripts/Game`, `Scripts/Mechanics`, `Scripts/UI`). Script lama yang disebut di tabel dipindah ke folder `Legacy/`. Rinciannya ada di [PROGRESS.md](PROGRESS.md).

| Bagian | Kondisi sekarang | Yang diperlukan |
|---|---|---|
| [DragController.cs](Assets/Scripts/DragController.cs#L39) | Menaruh barang di atas barang lain langsung mencampur keduanya | Hapus interaksi antarbarang |
| [DragController.cs](Assets/Scripts/DragController.cs#L40) | Barang kembali ke posisi awal kalau dilepas di tempat kosong | Barang tetap di posisi terakhir |
| [DragController.cs](Assets/Scripts/DragController.cs#L24) | Alat terlepas setelah sekali dipakai | Alat tetap aktif sampai pemain melepasnya |
| [HintSystem.cs](Assets/Scripts/HintSystem.cs#L36) | Setiap aksi menjalankan `ResetTimer()`, yang juga melepas alat | **Jangan hanya menyembunyikan panelnya.** Lewati pemanggilan `Configure()` di [LevelFlow.cs](Assets/Scripts/LevelFlow.cs#L38), lalu sembunyikan panel hint dan tombol "?" yang dibuat di [UraiSceneFactory.cs](Assets/Editor/UraiSceneFactory.cs#L313) |
| [RecipeBook.cs](Assets/Scripts/RecipeBook.cs#L46) | Campuran tanpa resep menghasilkan campuran kotor | Hapus bagian campuran, termasuk `combineWithoutRecipe` dan resep antarbarang |
| [trash_rules.json](Assets/Data/trash_rules.json) | Berisi 5 jenis barang, dan beberapa aturan menghilangkan barang tanpa hasil | Pakai aturan gabungan di bagian 3.2 |
| [ToolBar.cs](Assets/Scripts/ToolBar.cs#L40) | Tombol langsung memilih alat | Tombol memunculkan alat 3D. Tambahkan highlight, klik dua kali, dan Tangan sebagai kondisi awal |
| [BoxSpawner.cs](Assets/Scripts/BoxSpawner.cs#L42) | Barang dijumlahkan untuk setiap unsur. Kalau H, O, dan Si hilang, tiga gelas bisa dikirim | Kirim satu barang untuk unsur dengan sumber yang sama |
| [LevelFlow.cs](Assets/Scripts/LevelFlow.cs#L27) | Unsur dicek saat barang muncul | **Sudah sesuai dengan aturan kartu.** Gas dan nyala juga perlu punya data unsur |
| [ElementCardPopup.cs](Assets/Scripts/ElementCardPopup.cs#L10) | Kartu baru menimpa kartu sebelumnya dan tertutup setelah 3 detik | Tambahkan antrean dan tombol tutup |
| [ElementTracker.cs](Assets/Scripts/ElementTracker.cs#L23), [SaveSystem.cs](Assets/Scripts/SaveSystem.cs#L10) | Unsur dicatat dan disimpan per level | Simpan dalam satu koleksi |
| [InteractionResolver.cs](Assets/Scripts/InteractionResolver.cs#L18) | Barang langsung diganti | Tambahkan transisi |
| [ItemView.cs](Assets/Scripts/ItemView.cs#L10) | Hanya mendukung satu `Renderer` | Dukung barang yang terdiri dari beberapa mesh |
| [Reachability.cs](Assets/Scripts/Reachability.cs#L43) | Hanya memeriksa rute yang didaftarkan. Satu barang bisa dihitung untuk beberapa unsur | Daftarkan jalur alternatif dan hitung sumber yang dipakai bersama |
| `level1.json` | Memakai jalur dari prototipe dan barang lama, seperti lemon, gula, dan daun | Ganti dengan data Package 1 |
| UI dan scene | Masih memakai kata level dan 4 pilihan | Ubah menjadi 3 package |

Perubahan data juga perlu diterapkan pada prefab dan `LogicTests.cs`.

---

## 13. Keputusan terbuka

| # | Keputusan | Rekomendasi |
|---:|---|---|
| 1 | Setuju dengan isi Package 2 dan 3? | Ya. Tiap package tetap berisi 6 unsur. |
| 2 | Jalur mana yang dipakai untuk 10 unsur di bagian 4.4? | Pakai usulan gabungan. |
| 3 | Pakai baterai apa untuk Li? | **Sudah diputuskan:** baterai dari kamera sekali pakai (`camera.fbx`). |
| 4 | Pakai aturan gabungan per jenis barang di bagian 3.2? | Ya. Strukturnya mengikuti aturan teman. |
| 5 | Kartu Na muncul saat butiran keluar atau setelah dipotong? | Setelah dipotong, sesuai alur saat ini. |
| 6 | Bagaimana cara membersihkan abu, fragmen, dan barang sisa? | Tambahkan satu tombol untuk menghapus abu dan fragmen yang tidak bisa dilanjutkan. Tanpa campuran, sisa barang tetap bisa menumpuk di meja. |
| 7 | Setuju dengan bentuk Baterai Setrum? | Ya, berupa baterai kotak besar dengan capit merah dan hitam. |
| 8 | Apa judul finalnya? | Pilih **Back to Atoms** atau **Urai**, lalu pakai di semua bagian. |
