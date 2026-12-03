# Design System: Back to Atoms (Versi 2D Vektor)

Acuan tim untuk aturan main, isi package, tools, teknik, dan aset. Di versi ini, **semua gambar dibuat dengan vektor, lalu diekspor ke PNG**. Sudutnya top-down miring. Judul yang tampil di game saat ini masih "Urai".

- **Versi lain:** [versi 3D](DESIGN_SYSTEM.md). Tim belum memilih salah satunya, jadi status **Fix** untuk tampilan, gambar, dan teknik 2D hanya berlaku kalau versi 2D yang dipilih.
- **Package, aturan main, dan resepnya sama dengan versi 3D.** Kalau salah satunya diubah, ubah juga di dokumen satunya.
- **Untuk artist:** lihat [panduan sudut pandang](#82-sudut-pandang--fix), [animasi](#711-animasi-dari-gambar-vektor), dan [daftar gambar](#91-gambar).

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

**Tampilan | Fix:** 2D vektor dengan sudut **top-down miring (¾ view)**. Barang terlihat berdiri ke atas, dengan sisi depan dan sisi atas sama-sama terlihat. Kameranya tetap dan tidak bergerak.

| Prinsip | Penerapannya |
|---|---|
| Tanpa tekanan | Tidak ada timer, skor, nyawa, atau layar gagal. Hint disembunyikan dulu. |
| Interaksi hanya lewat alat | Pemain memakai Tangan, Pisau, Blender, Blowtorch, dan Baterai Setrum. Barang tidak bisa dicampur. |
| Semua aksi direspons | Barang berubah atau memberi respons visual. Hasilnya tidak harus unsur. |
| Tidak bisa buntu | Kalau unsur tidak bisa didapat lagi, barang sumbernya dikirim ulang. |
| Tidak makin sulit | Tiap package berisi 6 unsur, dan jalur utamanya 1–4 langkah. |
| Satisfying dulu | Realisme boleh dikurangi. Penjelasannya bisa ditaruh di catatan kecil pada kartu. |

**Aturan game jam:** aset tidak boleh dibuat dengan AI, tetapi kode boleh. Karena itu, perubahan tampilan dibuat lewat script dan shader sebanyak mungkin. Prefab prototipe dibuat dari bentuk dasar Unity lewat script, jadi ganti dengan gambar buatan tim.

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

**Hampir semua gambar bisa mulai dibuat sebelum jalur final dipilih**, karena perbedaan jalurnya bisa memakai aset bersama. Baterai untuk Li sudah diputuskan, yaitu baterai dari kamera sekali pakai.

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

Barang yang sudah memunculkan kartu unsurnya bertahan di meja dan hanya memberi respons visual. Contohnya, serbuk arang dan natrium mengilap. Gas hasil akhir hilang sendiri (lihat [bagian 7.8](#78-gas)).

---

## 6. Tools

### 6.1 Kontrol | Fix

Tombol alat di layar dipakai untuk **memunculkan alat di meja**. Tangan tidak punya tombol.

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
- Tangan tidak perlu digambar sebagai alat. Cukup ikon kursor.

### 6.3 Pisau | Fix

1. Titik pegang pisau ada di gagang. Pisau mengikuti kursor dan sedikit miring saat digerakkan.
2. Saat diklik, gambar pisau berputar sekitar 12° selama kira-kira 0,2 detik.
3. Garis putih muncul, dan **gambar barang diganti saat garisnya paling terang**.
4. Potongan bergeser sedikit, lalu berhenti.

Kalau pisau dipakai untuk membuka, garis putihnya muncul di sambungan barang.

### 6.4 Blender | Fix

| Tahap | Tampilan |
|---|---|
| 1. Barang didekatkan | Tutup terbuka. Barang yang terlalu besar ditolak dan kembali ke meja. |
| 2. Barang dilepas | Barang mengecil sedikit dan masuk di antara `wadah_belakang` dan `wadah_depan`, lalu tutup terpasang. |
| 3. Tombol ditekan | Dua frame mata pisau bergantian dan blender bergetar selama sekitar 1,6 detik. |
| 4. Di tengah putaran | Barang berubah menjadi bubur, serbuk, atau fragmen. |
| 5. Selesai | **Barang hasilnya keluar.** Kartu hanya muncul kalau hasilnya ditandai sebagai unsur. |

| Hasil | Berasal dari | Tampilan |
|---|---|---|
| Bubur | Makanan | Dalam gelas beker kecil |
| Serbuk | Arang, kaca, garam, zamrud, sabun, pupuk, pasta kering, dan kertas gosok | Dalam gelas beker kecil |
| Fragmen | Logam, kertas, karet, plastik, dan barang komponen | Satu kelompok berisi 10 potongan |

- Blender memproses satu barang dalam satu waktu.
- Selama di dalam blender, barang menjadi child Sorting Group blender supaya tampil di antara kedua layer wadah.
- Barang yang ditolak ada di [bagian 3.2](#32-aturan-per-jenis-barang--usulan-gabungan).

### 6.5 Blowtorch | Fix

**Semua efek blowtorch dibuat lewat script, shader, dan partikel.** Kalau bentuk barang berubah total, gambarnya diganti saat tertutup efek.

| Reaksi | Barang | Cara membuat |
|---|---|---|
| Gosong dan jadi arang | Pisang, telur | Warna menggelap dan pola gosong muncul. Gambarnya tetap sama |
| Berpijar | Kaca, batu, logam | Warna pijar dan gambar `cahaya` muncul, lalu memudar |
| Cat hilang | Kaleng soda | Layer cat memudar sampai logamnya terlihat |
| Meleleh di meja | Garam kubus, pasta kering | Barang mengecil dan genangan membesar |
| Meleleh di gelas beker | Serbuk kaca, zamrud, garam, dan pasta gigi | Isi serbuk diganti isi cairan |
| Mencair atau habis | Es batu, air | Ukuran es dan posisi air diubah |
| Terbakar | Korek, kembang api, kertas | Partikel api atau percikan. Barang mengecil atau diganti |
| Meletus | Balon | Balon membesar sedikit, hilang, lalu karetnya muncul |

- Gambar blowtorch dibalik kiri-kanan kalau perlu, supaya apinya mengarah ke barang.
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

### 7.1 Scene dan urutan gambar

Game tetap memakai **scene dan kamera yang sekarang**. Model 3D diganti dengan Sprite Renderer, sedangkan collider 3D dan sistem geser tetap dipakai. Tidak perlu pindah ke scene 2D.

```text
pisang                ItemView, rotasi (0, 0, 0)
├─ Bayangan           rotasi X 38°, Sorting Layer Bayangan
├─ Gambar             rotasi X 38°, Sorting Layer Barang, Sorting Group, Box Collider 3D
│  └─ semua layer barang
└─ Nama               rotasi X 38°, Sorting Layer Label
```

- **Putar child-nya, bukan root.** Rotasi root selalu 0 saat barang muncul ([TableManager.cs](Assets/Scripts/TableManager.cs#L26)).
- **Sorting Layer**, dari belakang ke depan: `Meja`, `Bayangan`, `Barang`, `Alat`, `Efek`, `Label`.
- **Sorting Group** membuat semua layer satu barang tampil bersama. Semua barang memakai Order in Layer yang sama, jadi barang yang lebih depan menutupi barang di belakangnya. Naikkan urutannya hanya saat barang digeser.
- Blender memakai Sorting Layer `Barang` karena berdiri di meja. Pisau, blowtorch, dan capit pindah ke `Alat` saat dipakai.
- Sesuaikan ukuran Box Collider dengan bagian barang yang terlihat, bukan seluruh canvas.
- Background `meja` ada di posisi (0, 0, 0) dengan rotasi X 38° dan pivot Center. Mesh meja dan alas lama boleh dihapus, karena sistem geser memakai bidang hitungan di kode.

### 7.2 Menyeret barang | Fix

- Pemain bebas menggeser barang ke mana saja di atas meja. Barang **selalu menempel di meja**, jadi tidak bisa terlempar, memantul, atau jatuh.
- Saat mulai digeser, simpan jarak antara kursor dan barang supaya barang tidak meloncat ke kursor.
- Saat dilepas, kecepatannya langsung nol dan barang tetap di posisi itu.
- Posisi barang dibatasi oleh tepi meja. Batas belakangnya juga memperhitungkan tinggi gambar supaya barang tidak tertutup Panel status.
- Barang tidak memakai Rigidbody dinamis. Satu barang punya satu `ItemView` dan satu collider sederhana.

### 7.3 Fragmen: satu pilihan, banyak potongan

Secara logika, fragmen adalah **satu barang dengan 10 potongan**. Potongannya memakai 3 gambar yang diputar dan dibalik.

- **Saat digeser:** tiap potongan mengikuti posisi tujuannya dengan jeda yang sedikit berbeda. Gerakan pegasnya dibuat lewat kode.
- **Saat keluar dari blender:** potongan menyebar selama sekitar 0,3 detik, lalu diam. Tidak perlu fisika.

### 7.4 Serbuk, bubur, dan cairan | Fix

Serbuk dan bubur memakai **gelas beker kecil**, bukan mangkuk. Tidak ada simulasi cairan.

| Bentuk | Cara membuat |
|---|---|
| Serbuk, bubur, atau cairan di gelas beker | `beker_belakang` → isi → `beker_depan`. Isinya diwarnai lewat kode |
| Kaca cair dan lelehan hijau | `isi_cairan` ditambah gambar `cahaya` |
| Air di gelas | `air` dan `permukaan_air` di dalam Sprite Mask ([bagian 7.5](#75-es-batu-mencair)) |
| Lelehan di meja | `genangan` membesar dari skala 0 |

**Aturan warna:** gambar yang diwarnai lewat kode harus **putih sampai abu-abu muda**, karena `SpriteRenderer.color` mengalikan warna gambar. Highlight-nya juga ikut berubah warna. Kalau harus tetap putih, buat sebagai layer terpisah.

**Aturan lelehan:** barang padat meleleh di meja, sedangkan serbuk meleleh di dalam gelas bekernya. Lelehan tidak mengeras sendiri, jadi tidak ada batas waktu tersembunyi.

### 7.5 Es batu mencair

**Urutan layer:** `gelas_belakang` → `air` → `permukaan_air` → `es` (dipakai 3 kali) → `gelas_depan`.

- `mask_gelas` mengikuti bentuk bagian dalam gelas. Untuk `air`, `permukaan_air`, dan `es`, atur Mask Interaction ke **Visible Inside Mask**. Masukkan mask ke Sorting Group yang sama supaya barang lain tidak ikut terpotong.
- Buat sisi gelas hampir lurus supaya lebar `permukaan_air` tetap pas saat airnya naik.
- Simpan progres `cair` dari 0 sampai 1. Progres naik saat dipanaskan dan tidak turun saat klik dilepas.
- Tiap es mengecil bergiliran: es 1 pada 0–0,7, es 2 pada 0,15–0,85, dan es 3 pada 0,3–1.
- `air` dan `permukaan_air` naik bersamaan. Es yang tersisa mengikuti permukaannya.
- Di akhir, ganti ke `segelas_air` dengan posisi gelas dan tinggi air yang sama.
- Saat disetrum, turunkan air sampai habis, lalu ganti ke `gelas_kosong`.
- Pakai Sprite Mask **hanya untuk gelas ini**, karena tidak kompatibel dengan SRP Batcher. Kalau bermasalah di WebGL, pakai shader yang memotong gambar air sesuai ketinggiannya.

### 7.6 Efek panas

Gunakan satu Shader Graph **Sprite Unlit** untuk barang yang dipanaskan.

| Properti | Fungsi |
|---|---|
| `_Char` (0–1) | Menggelapkan warna dan menambah pola gosong |
| `_Heat` (0–1) | Menambah warna merah ke oranye. Tambahkan gambar `cahaya` untuk pijarnya |

- Arang dan bagian yang gosong memakai gambar asal. Contohnya, arang daging pisang memakai `daging_pisang` dengan `_Char = 1`.
- Pola gosong dibuat dengan node noise, jadi tidak perlu gambar tambahan. Cek lagi polanya setelah Sprite Atlas dipasang, karena UV gambar bisa berubah.
- **Cat kaleng:** buat `cat_atas` dan `cat_bawah` memudar lewat alpha.
- Aluminium cukup dibuat mengilap, **jangan dibuat berpijar merah terang**.
- Gunakan instance material hanya saat barang dipanaskan, lalu hapus bersama barangnya. `MaterialPropertyBlock` membuat objek tidak kompatibel dengan SRP Batcher.
- **Opsional:** gosong menyebar dari titik api.

**Tes shader ini dulu di scene Gameplay.** Di kode sumber URP, Shader Graph Sprite Unlit punya pass `UniversalForward`, jadi seharusnya bisa tampil di renderer project. Kode yang dicek berasal dari branch `master`, bukan khusus Unity 6000.3.

### 7.7 Pisang dan barang yang bisa dibuka

1. Barang membesar sedikit selama sekitar 0,1 detik.
2. Gambar diganti saat tertutup efek kecil.
3. Hasil muncul dari posisi asalnya, lalu bergeser sedikit.

- **Pisang:** `pisang_utuh` diganti dengan `kulit_terbuka` dan `daging_pisang`. Dua frame tambahan di antaranya opsional. Caranya ada di [bagian 7.11](#711-animasi-dari-gambar-vektor).
- **Kaleng:** `kaleng_bawah` digambar lengkap dengan tepi dan bagian dalamnya. Saat kaleng masih utuh, bagian itu tertutup `kaleng_atas`.
- Sebelum dibuka, semua layer masih satu barang. Setelah dibuka, setiap hasil menjadi barang sendiri.
- Semua potongan digambar tim. Jangan memotong gambar saat game berjalan.

### 7.8 Gas

**Gas tidak memakai tabung.** Gunakan Particle System mode **Billboard** dengan gambar `gas_1` dan `gas_2`.

| Jenis gas | Contoh | Perilaku |
|---|---|---|
| **Hasil akhir** | H, O, Cl, gas bau telur, F, N | Gas keluar, kartu muncul, lalu gas hilang setelah sekitar 3 detik |
| **Masih bisa diproses** | Gas balon, gas bohlam, gas pesing | Tetap menjadi barang, punya collider, dan bisa digeser |

- Mulai dari 10–15 partikel per gas, lalu cek performanya.
- Gas **memudar sambil mengecil** lewat Color over Lifetime dan Size over Lifetime.
- Supaya tetap bergaya toon, buat tepi gumpalannya jelas dan pakai maksimal dua warna.
- Cl berwarna kuning kehijauan, sedangkan F kuning pucat. H, O, N, He, Ar, gas bau telur, dan gas pesing sebenarnya tidak berwarna, jadi warnanya di game hanya penanda.
- Setelah He atau Ar disetrum, gasnya menyala, kartunya muncul, lalu gasnya menghilang.

### 7.9 Urutan satu transisi

1. Input barang dikunci sebentar.
2. Alat dan efek dijalankan.
3. Gambar diganti saat tertutup efek.
4. Barang hasil muncul, bergerak sedikit, lalu diam.
5. Kalau hasilnya ditandai sebagai unsur, kartunya masuk ke antrean.

Transisi satu barang tidak boleh menghalangi pemain menggeser barang lain.

### 7.10 Target performa awal

Project belum pernah di-build ke WebGL. Tes dengan **30 barang di meja** sambil menjalankan efek gas dan api.

| Bagian | Target |
|---|---|
| Unduhan | Di bawah 15 MB |
| Memori tab browser | Di bawah 250 MB |
| FPS | Stabil 60 di laptop dengan GPU integrated |
| Partikel gas | Sekitar 60 di seluruh layar |
| Gambar transparan besar | Sesedikit mungkin yang bertumpuk |

**Setting yang disarankan | Usulan**

WebGL memakai kualitas **Mobile**, sedangkan Editor sekarang memakai **PC**. Pilih Mobile di Editor saat mengetes.

| Setting | Sekarang | Saran |
|---|---|---|
| HDR, bayangan, dan Additional Lights di [Mobile_RPAsset](Assets/Settings/Mobile_RPAsset.asset#L26) | Aktif | Matikan setelah semua placeholder 3D diganti |
| [Render Scale](Assets/Settings/Mobile_RPAsset.asset#L29) | 0,8 | 1, supaya outline tajam |
| `devicePixelRatio` di [template web](Assets/WebGLTemplates/UraiResponsive/index.html#L22) | Belum dibatasi | 1 paling hemat, 1,5 lebih tajam |
| Musik | Belum ada | Compressed In Memory |
| Efek suara pendek | Belum ada | Decompress On Load, mono |

### 7.11 Animasi dari gambar vektor

Vektor hanya dipakai saat menggambar. Di Unity, gambarnya sudah menjadi **PNG dan digerakkan lewat kode**. Pakai cara 1 dan 2 sebanyak mungkin.

| Cara | Contoh | Yang disiapkan di aplikasi vektor |
|---|---|---|
| **1. Gerakkan bagiannya** | Pisau, tutup blender, pelatuk, es, air, genangan | Setiap bagian yang bergerak menjadi layer dan PNG terpisah |
| **2. Ganti gambar** | Telur dikupas, kardus terbuka, balon meletus | Gambar sebelum dan sesudahnya |
| **3. Pakai beberapa frame** | Mata pisau blender. Opsional: pisang, kardus, api, telur, dan balon | Satu PNG untuk tiap frame |

Api dan gas juga memakai Particle System. Efek gosong memakai shader.

**Membuat frame tambahan, contohnya pisang**

1. Salin frame atau artboard `pisang_utuh`. Ukuran canvas dan posisi dasar pisangnya tidak berubah.
2. Beri nama `pisang_buka_1`, lalu geser titik bentuknya sampai kulit mulai terbuka. Gambar juga daging yang mulai terlihat.
3. Salin lagi menjadi `pisang_buka_2`, lalu buka kulitnya lebih lebar. Frame sebelumnya bisa dibuat transparan sebagai acuan, tetapi sembunyikan saat ekspor.
4. Samakan posisi `kulit_terbuka` dan `daging_pisang` dengan frame terakhir.
5. Di Unity, tampilkan tiap frame tambahan sekitar 0,08 detik: `pisang_utuh` → `pisang_buka_1` → `pisang_buka_2` → `kulit_terbuka` + `daging_pisang`.

**Opsional:** di Inkscape, buka menu Extensions → Generate from Path, lalu pilih Interpolate atau Interpolate Between Paths. Namanya bisa berbeda di tiap versi. Fitur ini menghitung bentuk di antara dua path, jadi ubah objeknya menjadi path dulu dan rapikan hasilnya. Hasil biasanya lebih rapi kalau kedua bentuknya mirip.

**Aturan animasi**

- **Gambar juga bagian yang tertutup** kalau bagian di depannya bisa bergerak. Contohnya, bibir wadah di bawah tutup blender.
- Bagian yang berputar ditaruh di dalam GameObject kosong yang posisinya di engsel.
- Ganti frame mata pisau blender setiap sekitar 0,05 detik.
- Untuk efek memantul, ubah ukuran gambar sekitar **5–10%** dalam waktu singkat, karena outline ikut menebal atau menipis. Es dan genangan boleh berubah lebih banyak. Outline genangan harus pas di ukuran akhirnya.
- Titik vektor tidak bisa diubah lagi di Unity. Kalau lengkungannya perlu berubah, buat frame baru.
- Animasi di Figma hanya untuk mencoba gerakan, karena PNG tidak membawa animasinya.
- Rigging atau animasi tulang tidak diperlukan.

---

## 8. Aturan membuat aset

### 8.1 Gaya visual

Bentuknya **semi-realistis, sederhana, dan membulat**. Barang harus bisa dikenali dari siluetnya.

| Bagian | Aturan | Status |
|---|---|---|
| Warna barang | Warna dasar, satu bayangan, dan satu highlight | Usulan |
| Outline | Warna `#2F3A40`, tebal **6 px** di PNG akhir. Di layar 1080p, tebalnya sekitar 3 px | Usulan |
| Cahaya | Dari **kiri atas**. Bayangan jatuh ke kanan bawah | Usulan |
| Cara menggambar | **Semua gambar dibuat dengan vektor**, lalu diekspor ke PNG | Fix |
| Kesan cozy | Sudut membulat, bentuk yang tidak terlalu simetris, dan warna hangat | Usulan |
| Cahaya dan bayangan lembut | Gradasi transparan di aplikasi vektor | Usulan |
| Api dan gas | Bentuk vektor sederhana dengan tepi yang jelas | Usulan |

**Palet warna**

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

### 8.2 Sudut pandang | Fix

Game memakai **top-down miring (¾ view)**. Barang terlihat berdiri ke atas, dengan **sisi depan dan sisi atas sama-sama terlihat**. Semua gambar mengikuti kamera game yang tetap di **38°**.

![Panduan perspektif: rumus ukuran, bentuk dasar, contoh benar dan salah, arah cahaya, dan urutan layer](Referensi_Perspektif/panduan_perspektif.png)

| Bagian barang | Ukuran di gambar |
|---|---|
| Lebar kiri-kanan | 100% |
| Kedalaman, yaitu sisi atas, alas, dan permukaan meja | **62%** |
| Tinggi, yaitu sisi depan | **79%** |
| Lingkaran di meja atau di sisi atas, misalnya mulut gelas | Elips. Tingginya 62% dari lebar |
| Lingkaran di sisi depan, misalnya tombol blender | Elips. Tingginya 79% dari lebar |
| Bola | Tetap bulat |
| Silinder rebah kiri-kanan | Tebalnya tetap 100% dan ujungnya lurus |
| Garis miring 45° di meja | Menjadi 32° di gambar, dengan panjang 83% |

**Contoh:** kubus garam selebar 128 px punya sisi depan 128 × 101 px dan sisi atas 128 × 79 px. Tinggi totalnya 180 px.

- **Barang menghadap pemain.** Sisi kiri dan kanan kotak tidak terlihat.
- **Tidak ada titik hilang.** Garis yang sejajar tetap sejajar. Ukuran barang di depan dan belakang juga sama.
- Pada satu barang, semua elips mendatar harus sama gepengnya. Contohnya, mulut, permukaan air, dan dasar gelas.
- Pisang, batang korek, dan barang rebah lainnya juga digambar dari sudut ini, bukan lurus dari atas.
- Tulisan di sisi depan juga dipendekkan menjadi 79%. Contohnya, GARAM.
- Saat dipegang, pisau dan blowtorch boleh diputar atau dibalik lewat kode.

**File panduan** di folder [Referensi_Perspektif](Referensi_Perspektif/)

| Kegunaan | Template SVG | PNG cadangan, ukuran 2× |
|---|---|---|
| Contoh sudut dan bentuk dasar | – | [panduan_perspektif.png](Referensi_Perspektif/panduan_perspektif.png) (hanya untuk dilihat) |
| Barang kecil | [kanvas_256.svg](Referensi_Perspektif/kanvas_256.svg) | [kanvas_256_2x.png](Referensi_Perspektif/kanvas_256_2x.png) |
| Barang sedang, barang besar, dan alat | [kanvas_512.svg](Referensi_Perspektif/kanvas_512.svg) | [kanvas_512_2x.png](Referensi_Perspektif/kanvas_512_2x.png) |
| Background meja, lengkap dengan area UI dan usulan posisi barang | [kanvas_meja.svg](Referensi_Perspektif/kanvas_meja.svg) | [kanvas_meja_2x.png](Referensi_Perspektif/kanvas_meja_2x.png) |

**Cara memakai template**

1. Buka template SVG sesuai ukuran barang. Taruh di layer paling atas, lalu kunci. Kalau aplikasinya tidak bisa membuka SVG, pakai PNG cadangan dan kecilkan menjadi 50%.
2. Letakkan **bagian paling bawah barang di garis hitam** dekat tepi bawah canvas.
3. Untuk barang bulat, pilih elips yang lebarnya sesuai sebagai dasar. Pakai elips dengan bentuk yang sama untuk mulut dan permukaan airnya.
4. Untuk kotak, ikuti garis biru. Garis itu menunjukkan kotak persegi di meja yang terlihat dari kamera game.
5. Sembunyikan template sebelum ekspor.

Panduan ini dibuat **AI lewat kode**. Isinya hanya bentuk geometri dan garis bantu.

- **Tanyakan dulu ke panitia** apakah alat bantu buatan AI boleh dipakai. Kalau tidak, jangan pakai filenya. Tim bisa membuat garis bantu sendiri dari tabel ukuran di atas.
- **Jangan menyalin bentuk contohnya ke gambar final.**
- **Jangan masukkan file panduan ke `Assets/`** supaya tidak ikut masuk ke game.

### 8.3 File dan ekspor

- Satu file sumber berisi satu keluarga barang. Daftarnya ada di [bagian 9.1](#91-gambar).
- Semua layer yang ditumpuk menjadi satu barang memakai **ukuran canvas yang sama dan tidak di-crop**. Dengan begitu, posisinya langsung pas di Unity.
- Ekspor satu PNG transparan per layer pada skala **1×**. Ekspor **seluruh canvas**, bukan hanya objek yang dipilih. Di Figma, ekspor frame-nya. Di Inkscape, pakai area Page.
- Simpan warna dan outline sebagai style atau swatch bersama supaya semua artist memakai gaya yang sama.
- Saat mengubah ukuran objek di aplikasi vektor, pastikan outline-nya tetap **6 px**.
- Simpan file vektor asli di luar `Assets/`. **Yang masuk ke Unity hanya PNG.**
- Jangan mengimpor SVG ke Unity. Untuk Sprite Renderer, SVG membutuhkan package Vector Graphics tambahan yang masih preview dan belum ada di project.
- Jangan mengubah ukuran dasar barang di Unity supaya tebal outline tetap sama. Animasi membesar dan mengecil tetap boleh.
- Pakai huruf kecil dan `_` untuk nama, misalnya `daging_pisang`.
- Jangan memakai fitur gambar AI, seperti teks ke vektor atau generative fill.

### 8.4 Ukuran dan pivot

| Jenis | Sisi terpanjang di PNG | Canvas | Ukuran di layar 1080p |
|---|---|---|---|
| Kecil | 120–180 px | 256 × 256 | 64–95 px |
| Sedang | 200–260 px | 512 × 512 | 106–138 px |
| Besar dan alat | 320–440 px | 512 × 512 | 169–233 px |
| Background meja | Seluruh canvas | 2400 × 1080 | 1920 × 1080 px di tengahnya yang terlihat di layar 16:9 |

- **Pixels Per Unit:** 200 untuk semua barang, alat, dan efek. Background memakai **105,88**, yaitu 1080 px dibagi tinggi kamera 10,2 unit.
- **Pivot Bottom:** barang, blender, baterai setrum, dan kardus. Semua layer satu barang memakai pivot yang sama.
- **Pivot Center:** background, bayangan, dan efek.
- **Pivot Custom:** pisau dan blowtorch di gagang, capit di tempat kabelnya tersambung. Badan dan pelatuk blowtorch memakai titik pivot yang sama.
- Bagian yang berputar, seperti tutup blender, ditaruh di dalam GameObject kosong yang posisinya di engsel.
- Jarak antarbaris di layar hanya sekitar **108 px**. Barang tinggi bisa menutupi baris di belakangnya, jadi barang besar ditaruh di belakang.

### 8.5 Layer dan bentuk terbuka

- **Bentuk utuh dan terbuka biasanya butuh gambar terpisah**, karena sisi dalamnya baru terlihat setelah dibuka. Contohnya pisang, telur, kotak korek, kamera, dan kardus. Kaleng bisa disusun dari dua bagiannya.
- **Barang kaca** memakai urutan belakang → isi → depan.
- **Gambar yang dibalik atau diputar**, seperti cangkang, putih telur, natrium, dan fragmen, dibuat tanpa arah cahaya yang jelas. Kalau tidak, highlight-nya bisa pindah ke sisi yang salah.
- **Bagian yang tertutup** tetap digambar kalau bisa terlihat saat dianimasikan ([bagian 7.11](#711-animasi-dari-gambar-vektor)).
- **Bayangan di meja** memakai satu gambar `bayangan` untuk semua barang. Jangan digambar langsung di barangnya.

### 8.6 Setting impor Unity

Pasang package **2D Sprite** dulu. Package ini belum ada di project dan dibutuhkan untuk membuka Sprite Editor.

| Setting | Nilai |
|---|---|
| Texture Type | Sprite (2D and UI) |
| Sprite Mode | Single |
| Pixels Per Unit dan pivot | Sesuai [bagian 8.4](#84-ukuran-dan-pivot) |
| Mesh Type | Tight |
| Generate Mipmap dan Read/Write | Mati |
| Compression | DXT5 untuk browser desktop. Matikan hanya untuk gambar yang outline-nya menjadi kotor |
| Sprite Atlas | Satu untuk alat, hasil bersama, kardus, dan efek, lalu satu untuk tiap package. Background tidak dimasukkan |

### 8.7 Folder

```text
Assets/
├─ Art/
│  ├─ Sprites/    PNG
│  ├─ Atlas/      Sprite Atlas
│  ├─ Materials/
│  └─ VFX/
└─ Prefabs/
   └─ Final/      prefab final
Referensi_Perspektif/    panduan gambar, di luar Assets
Sumber_Vektor/           file vektor asli kalau tidak disimpan di Figma, di luar Assets
```

**Jangan menyimpan prefab final langsung di `Assets/Prefabs/`.** Menu `Tools → Urai → Build Project` akan menimpa prefab dengan nama yang sama. Simpan di `Assets/Prefabs/Final/`, lalu pasang ke `ItemVisualLibrary`.

### 8.8 Checklist sebelum aset diterima

- [ ] Dibuat tim tanpa AI.
- [ ] Sudutnya sesuai template, dengan sisi depan dan atas terlihat.
- [ ] Semua elips mendatar punya tinggi 62% dari lebarnya.
- [ ] Arah cahaya, outline 6 px, dan ukurannya sesuai aturan.
- [ ] Bagian tertutup yang bisa terlihat saat bergerak sudah digambar.
- [ ] Template sudah disembunyikan dan background-nya transparan, kecuali gambar `meja`.
- [ ] Nama, canvas, dan pivotnya benar.
- [ ] Bentuk asal dan hasilnya tidak melompat saat diganti.
- [ ] Barang mudah dikenali di layar 1080p.

---

## 9. Daftar aset

### 9.1 Gambar

Totalnya **83 gambar dalam 23 file sumber**. Setiap nama di kolom Gambar menjadi satu PNG. Aset untuk jalur opsional belum dihitung.

| Kelompok | File | Gambar |
|---|---:|---:|
| Package 1 | 3 | 11 |
| Package 2 | 6 | 21 |
| Package 3 | 5 | 14 |
| Hasil bersama | 2 | 13 |
| Tools | 4 | 13 |
| Meja dan kardus | 2 | 3 |
| Efek | 1 | 8 |
| **Total** | **23** | **83** |

**Package 1 membutuhkan 48 gambar**, termasuk semua hasil bersama, alat, meja, kardus, dan efek. Setelah itu, Package 2 menambah 21 gambar dan Package 3 menambah 14 gambar.

**Barang**

| Package | File | Unsur | Gambar | Canvas | Jumlah |
|---:|---|---|---|---|---:|
| 1 | `gelas` | H, O, Si | `gelas_belakang`, `gelas_depan`, `es`, `air`, `permukaan_air`, `mask_gelas` | 512 | 6 |
| 1 | `pisang` | C | `pisang_utuh`, `daging_pisang`, `kulit_terbuka` | 512 | 3 |
| 1 | `garam` | Na, Cl | `kubus_garam`, `natrium_terpotong` | 256 | 2 |
| 2 | `telur` | S | `telur_utuh`, `telur_kupas`, `cangkang`, `putih_telur`, `kuning_telur` | 256 | 5 |
| 2 | `korek` | P | `kotak_korek`, `bungkus_korek`, `batang_korek`, `kertas_gosok`, `kertas_bungkus` | 256 | 5 |
| 2 | `kembang_api` | Mg | `kawat`, `lapisan_kembang_api` | 512 | 2 |
| 2 | `pasta_gigi` | F | `tube_isi`, `tube_kosong`, `tutup_tube`, `pasta` | 512, `pasta` 256 | 4 |
| 2 | `kaleng` | Al | `kaleng_atas`, `kaleng_bawah`, `cat_atas`, `cat_bawah` | 512 | 4 |
| 2 | `sabun` | B | `sabun_batang` | 256 | 1 |
| 3 | `kamera` | Li, Ne | `kamera_utuh`, `rangka_kamera`, `lampu_indikator`, `baterai_kamera`, `cangkang_baterai`, `lembaran_litium` | `kamera_utuh` dan `rangka_kamera` 512, sisanya 256 | 6 |
| 3 | `bohlam` | Ar | `kaca_bohlam`, `dudukan_filamen` | 256 | 2 |
| 3 | `balon` | He | `balon`, `tali_pemberat`, `karet_balon` | 512 | 3 |
| 3 | `pupuk` | N | `karung_tertutup`, `karung_kosong` | 512 | 2 |
| 3 | `zamrud` | Be | `batu_zamrud` | 256 | 1 |

**Hasil bersama, tools, meja, dan efek**

| File | Gambar | Canvas | Jumlah |
|---|---|---|---:|
| `beker` | `beker_belakang`, `beker_depan`, `isi_serbuk`, `isi_bubur`, `isi_cairan`, `kerak` | 256 | 6 |
| `hasil` | `abu`, `genangan`, `butiran`, `fragmen_1`, `fragmen_2`, `fragmen_3`, `bayangan` | 256 | 7 |
| `pisau` | `pisau` | 512 | 1 |
| `blender` | `badan_blender`, `wadah_belakang`, `wadah_depan`, `tutup_blender`, `tombol_blender`, `mata_pisau_1`, `mata_pisau_2` | 512 | 7 |
| `blowtorch` | `badan_blowtorch`, `pelatuk` | 512 | 2 |
| `baterai_setrum` | `badan_baterai`, `capit_merah`, `capit_hitam` | 512 | 3 |
| `kardus` | `kardus_tertutup`, `kardus_terbuka` | 512 | 2 |
| `meja` | `meja` | 2400 × 1080 | 1 |
| `efek` | `gas_1`, `gas_2`, `gelembung`, `api`, `percikan`, `cahaya`, `garis_irisan`, `kilau` | 256 | 8 |

- **Digambar putih sampai abu-abu muda, lalu diwarnai lewat kode:** semua isi beker, `genangan`, `butiran`, semua fragmen, dan semua efek. `kerak` langsung digambar putih.
- **Dipakai berulang:** `es` 3 kali, `batang_korek` 6 kali, `butiran` 5 kali, dan 3 gambar fragmen untuk 10 potongan. `cangkang`, `putih_telur`, dan `natrium_terpotong` dibalik untuk bagian satunya.
- **Tidak perlu gambar baru:** telur matang, arang, bagian gosong, kaca cair, dan perubahan warna lainnya.

**Frame tambahan | Opsional**

| Urutan | Animasi | Gambar tambahan | Jumlah |
|---:|---|---|---:|
| 1 | Pisang terbuka | `pisang_buka_1`, `pisang_buka_2` | 2 |
| 2 | Kardus terbuka | `kardus_buka_1`, `kardus_buka_2` | 2 |
| 3 | Api blowtorch | `api_2`, `api_3`, `api_4` | 3 |
| 4 | Telur pecah | `telur_pecah_1`, `telur_pecah_2` | 2 |
| 5 | Balon meletus | `balon_meletus_1`, `balon_meletus_2` | 2 |

Kalau semuanya dibuat, totalnya menjadi **94 gambar**. Mulai dari tiga animasi pertama, yang menambah 7 gambar.

[Daftar_Aset_Blender.xlsx](Daftar_Aset_Blender.xlsx) berisi daftar untuk [versi 3D](DESIGN_SYSTEM.md), jadi **jangan dipakai untuk versi 2D**.

### 9.2 Efek, UI, dan audio

Gambar, ikon, dan audio juga tidak boleh dibuat dengan AI. Gambar UI juga dibuat dengan vektor, tetapi belum termasuk dalam 83 gambar di atas.

**Efek di Unity**

- [ ] Garis irisan
- [ ] Zap dan kabel capit dengan Line Renderer, tanpa gambar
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

1. **Tes gaya:** gambar `pisang_utuh` dan semua layer gelas dengan template, lalu cek sudut dan outline-nya di kamera game. Setelah cocok, pakai keduanya sebagai contoh untuk aset lain.
2. **Prototipe Package 1:** segelas es batu, pisang, gelas beker, dan keempat alat untuk jalur C, H, dan O.
3. Coba prototipe di build WebGL, lalu cocokkan dengan [target performa](#710-target-performa-awal).
4. Tambahkan garam kubus serta jalur Na, Cl, dan Si. **Di tahap ini, Package 1 sudah bisa dimainkan.**
5. Buat Package 2, lalu Package 3.
6. Kerjakan bagian Opsional kalau masih ada waktu.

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

Halaman bertanda **(dibaca)** sudah dibuka. Sumber lainnya baru dicek lewat ringkasan hasil pencarian. Angka memori dan ukuran build berasal dari tes pengguna dengan Unity 6.0, sedangkan target di [bagian 7.10](#710-target-performa-awal) adalah perkiraan untuk game ini.

- [Unity: urutan tampilan 2D](https://docs.unity.com/en-us/engine/6000.3/manual/unity2d/sprite/sort-sprites/2d-renderer-sorting) **(dibaca)**
- [Unity: Sorting Group dan urutan sprite](https://docs.unity.com/en-us/engine/6000.3/manual/unity2d/sprite/sort-sprites/sort-sprites) **(dibaca)**
- [Unity: Sprite Mask](https://docs.unity.com/en-us/engine/6000.0/manual/unity2d/sprite/mask/hide-reveal-parts-sprite-mask) **(dibaca)**. Halaman ini meminta Depth/Stencil Buffer aktif di 2D Renderer. Project ini memakai Universal Renderer, jadi Sprite Mask tetap harus dites
- [Kode sumber URP: Shader Graph Sprite Unlit](https://raw.githubusercontent.com/Unity-Technologies/Graphics/master/Packages/com.unity.render-pipelines.universal/Editor/2D/ShaderGraph/Targets/UniversalSpriteUnlitSubTarget.cs) **(dibaca, branch `master`)**
- [Unity: audio di web](https://docs.unity.com/en-us/engine/6000.3/manual/platform-specific/webgl/develop/audio) **(dibaca)**
- [Ukuran build web Unity 6](https://gist.github.com/aras-p/740c2d4f9977ce92b7de72b1394dd365) **(dibaca)**
- [Memori build web Unity 6](https://discussions.unity.com/t/web-build-memory-consumption-on-unity-6/1613334) **(dibaca)**
- [Unity: setting impor sprite](https://docs.unity3d.com/6000.0/Documentation/Manual/texture-type-sprite.html)
- [Unity: package Vector Graphics untuk SVG](https://docs.unity3d.com/Packages/com.unity.vectorgraphics@3.0/manual/index.html)
- [Inkscape: Interpolate](https://inkscape-manuals.readthedocs.io/en/1.3/extensions.html) dan [nama menunya yang berbeda](https://inkscape.org/forums/questions/interpolate-extension-missing)
- [Forum Figma: ekspor animasi](https://forum.figma.com/suggest-a-feature-11/video-gif-export-for-animated-frames-57090)
- [Unity: Sprite Atlas](https://docs.unity.com/en-us/engine/6000.5/manual/unity2d/sprite/atlas/atlas-introduction)
- [Unity: kompresi tekstur web](https://docs.unity3d.com/Manual/webgl-texture-compression.html)
- [Unity: objek yang tidak kompatibel dengan SRP Batcher](https://docs.unity3d.com/Manual/SRPBatcher-Incompatible.html)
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

Kode game **belum diubah**.

| Bagian | Kondisi sekarang | Yang diperlukan |
|---|---|---|
| [DragController.cs](Assets/Scripts/DragController.cs#L39) | Menaruh barang di atas barang lain langsung mencampur keduanya | Hapus interaksi antarbarang |
| [DragController.cs](Assets/Scripts/DragController.cs#L40) | Barang kembali ke posisi awal kalau dilepas di tempat kosong | Barang tetap di posisi terakhir |
| [DragController.cs](Assets/Scripts/DragController.cs#L24) | Alat terlepas setelah sekali dipakai | Alat tetap aktif sampai pemain melepasnya |
| [HintSystem.cs](Assets/Scripts/HintSystem.cs#L36) | Setiap aksi menjalankan `ResetTimer()`, yang juga melepas alat. Semua jalur juga diperiksa [setiap frame](Assets/Scripts/HintSystem.cs#L45) | **Jangan hanya menyembunyikan panelnya.** Lewati pemanggilan `Configure()` di [LevelFlow.cs](Assets/Scripts/LevelFlow.cs#L38), lalu sembunyikan panel hint dan tombol "?" yang dibuat di [UraiSceneFactory.cs](Assets/Editor/UraiSceneFactory.cs#L313) |
| [RecipeBook.cs](Assets/Scripts/RecipeBook.cs#L46) | Campuran tanpa resep menghasilkan campuran kotor | Hapus bagian campuran, termasuk `combineWithoutRecipe` dan resep antarbarang |
| [trash_rules.json](Assets/Data/trash_rules.json) | Berisi 5 jenis barang, dan beberapa aturan menghilangkan barang tanpa hasil | Pakai aturan gabungan di bagian 3.2 |
| [ToolBar.cs](Assets/Scripts/ToolBar.cs#L40) | Tombol langsung memilih alat | Tombol memunculkan alat di meja. Tambahkan highlight, klik dua kali, dan Tangan sebagai kondisi awal |
| [BoxSpawner.cs](Assets/Scripts/BoxSpawner.cs#L42) | Barang dijumlahkan untuk setiap unsur. Kalau H, O, dan Si hilang, tiga gelas bisa dikirim | Kirim satu barang untuk unsur dengan sumber yang sama |
| [LevelFlow.cs](Assets/Scripts/LevelFlow.cs#L27) | Unsur dicek saat barang muncul | **Sudah sesuai dengan aturan kartu.** Gas dan nyala juga perlu punya data unsur |
| [ElementCardPopup.cs](Assets/Scripts/ElementCardPopup.cs#L10) | Kartu baru menimpa kartu sebelumnya dan tertutup setelah 3 detik | Tambahkan antrean dan tombol tutup |
| [ElementTracker.cs](Assets/Scripts/ElementTracker.cs#L23), [SaveSystem.cs](Assets/Scripts/SaveSystem.cs#L10) | Unsur dicatat dan disimpan per level | Simpan dalam satu koleksi |
| [InteractionResolver.cs](Assets/Scripts/InteractionResolver.cs#L18) | Barang langsung diganti | Tambahkan transisi |
| [ItemView.cs](Assets/Scripts/ItemView.cs#L10) | Hanya mendukung satu `Renderer`, dan efek kedip [mengubah warna materialnya](Assets/Scripts/ItemView.cs#L46) | Dukung beberapa `SpriteRenderer`. Ubah `SpriteRenderer.color` di semua layer, lalu kembalikan warna asli tiap layer |
| [Reachability.cs](Assets/Scripts/Reachability.cs#L43) | Hanya memeriksa rute yang didaftarkan. Satu barang bisa dihitung untuk beberapa unsur | Daftarkan jalur alternatif dan hitung sumber yang dipakai bersama |
| `level1.json` | Memakai jalur dari prototipe dan barang lama, seperti lemon, gula, dan daun | Ganti dengan data Package 1 |
| UI dan scene | Masih memakai kata level dan 4 pilihan | Ubah menjadi 3 package |

**Khusus versi 2D**

| Bagian | Kondisi sekarang | Yang diperlukan |
|---|---|---|
| [UraiSetup.cs](Assets/Editor/UraiSetup.cs#L20) | Menu Build Project membuat ulang semua scene | **Pasang background dan setup 2D lewat `World()` di [UraiSceneFactory.cs](Assets/Editor/UraiSceneFactory.cs#L147).** Kalau hanya dipasang di scene, setup-nya hilang saat menu dijalankan lagi |
| [UraiSceneFactory.cs](Assets/Editor/UraiSceneFactory.cs#L155) | Membuat cahaya, meja, dan alas potong 3D | Ganti meja dan alas dengan background `meja`. Hapus cahaya setelah semua placeholder 3D diganti |
| [TableManager.cs](Assets/Scripts/TableManager.cs#L26) | Barang selalu muncul dengan rotasi 0 | Tidak perlu diubah. Putar child `Gambar`, `Bayangan`, dan `Nama` 38° di prefab |
| [TableManager.cs](Assets/Scripts/TableManager.cs#L75) | Barang besar di dua baris paling belakang bisa tertutup Panel status. Posisi dihitung dari jumlah barang, jadi bisa menimpa barang lain | **Usulan:** ubah posisi awal z dari −1,5 menjadi **−4,2**. Cari tempat kosong, lalu taruh barang besar di baris belakang |
| [DragController.cs](Assets/Scripts/DragController.cs#L34) | Barang langsung pindah ke posisi kursor | Simpan jarak awal antara kursor dan barang supaya gambar dengan pivot bawah tidak meloncat |
| [LogicTests.cs](Assets/Tests/EditMode/LogicTests.cs#L54) | Tes menjaga sudut kamera di 36–40° dan ukurannya di 5–5,2 | Pertahankan sudut **38°** dan ukuran **5,1**. Kalau sudutnya berubah, gambar dan panduan harus dibuat ulang. Kalau ukurannya berubah, hitung ulang Pixels Per Unit background dan `kanvas_meja` |
| `Packages/manifest.json` | Belum ada package 2D Sprite | Pasang lewat Package Manager |
| Sorting Layer | Belum dibuat | Tambahkan urutan di [bagian 7.1](#71-scene-dan-urutan-gambar) |
| Setting WebGL | Belum disesuaikan untuk 2D | Ikuti saran di [bagian 7.10](#710-target-performa-awal) |

Perubahan data juga perlu diterapkan pada prefab dan `LogicTests.cs`.

---

## 13. Keputusan terbuka

| # | Keputusan | Rekomendasi |
|---:|---|---|
| 1 | Setuju dengan isi Package 2 dan 3? | Ya. Tiap package tetap berisi 6 unsur. |
| 2 | Jalur mana yang dipakai untuk 10 unsur di bagian 4.4? | Pakai usulan gabungan. |
| 3 | Pakai baterai apa untuk Li? | **Sudah diputuskan:** baterai dari kamera sekali pakai. |
| 4 | Pakai aturan gabungan per jenis barang di bagian 3.2? | Ya. Strukturnya mengikuti aturan teman. |
| 5 | Kartu Na muncul saat butiran keluar atau setelah dipotong? | Setelah dipotong, sesuai alur saat ini. |
| 6 | Bagaimana cara membersihkan abu, fragmen, dan barang sisa? | Tambahkan satu tombol untuk menghapus abu dan fragmen yang tidak bisa dilanjutkan. Tanpa campuran, sisa barang tetap bisa menumpuk di meja. |
| 7 | Setuju dengan bentuk Baterai Setrum? | Ya, berupa baterai kotak besar dengan capit merah dan hitam. |
| 8 | Apa judul finalnya? | Pilih **Back to Atoms** atau **Urai**, lalu pakai di semua bagian. |
| 9 | Pakai versi [3D](DESIGN_SYSTEM.md) atau 2D vektor? | Pilih 2D vektor kalau ada artist yang lancar memakai pen tool. Pilih 3D kalau tim jauh lebih lancar memakai Blender. Putuskan sebelum membuat aset, selain untuk tes. |
| 10 | Apakah panitia mengizinkan panduan perspektif buatan AI? | Tanyakan sebelum panduannya dipakai. Kalau tidak boleh, jangan pakai filenya. Tim bisa membuat garis bantu sendiri dari tabel ukuran di [bagian 8.2](#82-sudut-pandang--fix). |
