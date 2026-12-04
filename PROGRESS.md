# Progres Back to Atoms — 2 Desember 2026

## Status

Game sekarang memakai mekanik 3D dari scene MechanicTest sebagai gameplay utama, mengikuti [DESIGN_SYSTEM.md](DESIGN_SYSTEM.md). Ketiga package (18 unsur) bisa dimainkan dari menu sampai panel "Kiriman selesai".

| Bagian | Status |
|---|---|
| Package 1 (C, H, O, Si, Na, Cl) | Bisa dimainkan, lulus tes otomatis |
| Package 2 (S, P, Mg, F, Al, B) | Bisa dimainkan memakai jalur "Usulan gabungan" bagian 4.4, lulus tes otomatis |
| Package 3 (Li, Ne, Ar, He, N, Be) | Bisa dimainkan memakai jalur "Usulan gabungan", lulus tes otomatis |
| Aturan per jenis barang (3.2) | Semua 9 jenis, dipakai kalau barang tidak punya resep khusus |
| Alat (6.1–6.6) | Tangan, Pisau, Blowtorch (tahan klik, progres tidak turun), Blender, Baterai Setrum (capit merah/hitam, kabel, zap) |
| Teknik (7.1–7.8) | Geser tanpa fisika, fragmen dengan pegas, kaca arloji untuk serbuk/bubur/lelehan, es mencair bertahap, efek gosong dan nyala lewat shader, gas mengapung lalu hilang, transisi berurutan |
| Kartu unsur dan koleksi | Antrean kartu, satu koleksi untuk semua package, unsur lama hanya berkilau |
| Kirim ulang (2.3) | Otomatis. Satu barang dikirim sekali untuk beberapa unsur |
| Keputusan terbuka #6 | Tombol **Bersihkan** menghapus abu, fragmen, dan sisa yang tidak bisa dilanjutkan |
| Keamanan konten (11) | Peringatan "fiktif, jangan ditiru" saat game pertama dibuka |
| Menu | Main/Lanjutkan, Pilih kiriman, Koleksi, Pengaturan (musik, efek, hapus progres), Keluar |

## Aturan aset (penting untuk lomba)

PROGRESS lama mencatat bahwa ilustrasi barang, ikon alat, dan latar menu dibuat dengan image generation. **Semua aset itu sudah dikeluarkan dari build** dan dipindah ke `Legacy/` (di luar `Assets`). Aset di build sekarang:

- Model buatan tim dari `GAMEVIDIA/ASSETS`: pisang, pisau, blowtorch, gelas dan es, zamrud, korek api, pupuk, balon, kaca arloji (serbuk, bubur, lelehan), abu, lelehan, butiran, fragmen, blender, kardus, garam, telur, kembang api, pasta gigi, kaleng, sabun, kamera sekali pakai, bohlam, Baterai Setrum.
- Bentuk dasar Unity yang disusun lewat kode untuk barang yang belum punya model (potongan kaleng, kawat sisa, pasta kering, karet balon, kertas bungkus, dan lainnya).
- Sprite UI (panel, lingkaran, ikon garis, logo atom) digambar lewat kode di `GameBuilderSprites.cs`. Ikon alat di toolbar dirender dari model 3D tim.
- Efek suara dan musik dibuat lewat sintesis kode: `Tools/generate_audio.py` dan `Tools/generate_sfx.py`.
- Font: LiberationSans SDF bawaan TextMeshPro.

## Cara memakai

1. Buka proyek di Unity **6000.3.23f1**.
2. Jalankan **Tools → Back to Atoms → Build Game**. Perintah ini membuat ulang prefab barang (`Assets/Prefabs/Items`), alat (`Assets/Prefabs/Tools`), sprite UI, dan scene `MainMenu`, `Gameplay`, `MechanicTest`. Aman dijalankan ulang.
3. Buka `Assets/Scenes/MainMenu.unity`, lalu tekan Play.
4. Scene `MechanicTest` adalah meja uji tanpa kardus. Tekan **F1/F2/F3** untuk memunculkan isi package 1/2/3.
5. Build untuk itch.io: **Tools → Back to Atoms → Build WebGL** atau **Build Windows**. Hasilnya ada di `C:\COMPE\ARKAVIDIA\Builds`.

Kontrol: klik untuk membuka, seret untuk memindahkan, tombol 1–4 untuk Pisau/Blowtorch/Blender/Setrum, klik kanan atau Esc untuk kembali ke Tangan, tombol **?** untuk petunjuk.

## Mengganti model dengan model final

- Simpan prefab final di `Assets/Prefabs/Final/`, lalu pasang di `Assets/Data/ItemLibrary.asset` dengan id yang sama. Build Game tidak menimpa entri yang menunjuk ke `Prefabs/Final`.
- Model tim baru taruh di `Assets/Art/Models/Team/` dan tambahkan namanya di `TeamModels` serta di `Model()` pada `Assets/Editor/GameBuilderItems.cs`.
- Barang dan resep ada di `Assets/Scripts/Game/CatalogItems.cs`. Satu baris per barang, dengan aturan per alat.

## Peta kode

| File | Isi |
|---|---|
| `Scripts/Game/Catalog*.cs` | Semua barang, resep, aturan per jenis barang, jangkauan unsur |
| `Scripts/Game/Elements.cs` | Data 18 unsur untuk kartu dan koleksi |
| `Scripts/Game/Interactions.cs` | Menjalankan hasil Tangan, Pisau, Blowtorch, dan Baterai Setrum |
| `Scripts/Game/GameSession.cs` | Kardus, penemuan unsur, kirim ulang, petunjuk, bersihkan |
| `Scripts/Mechanics/*` | Alat, blender, barang di meja, gosong, gas, es, capit baterai |
| `Scripts/UI/*` | HUD, kartu, koleksi, jeda, pengaturan, menu utama |
| `Editor/GameBuilder*.cs` | Pembuat prefab, sprite, scene, dan build |
| `Tests/EditMode/CatalogTests.cs` | Semua hasil resep ada, 6 unsur tiap package bisa dicapai, semua barang punya prefab |
| `Tests/PlayMode/PackagePlaythroughTests.cs` | Pemain otomatis menyelesaikan ketiga package dan menyimpan screenshot di `Logs/shots` |

## Verifikasi 2 Desember 2026

- EditMode: 5/5 lulus. PlayMode: 4/4 lulus (menu dan ketiga package selesai sampai panel "Kiriman selesai").
- Hasil dicek lewat screenshot otomatis, belum dimainkan manual dengan mouse. Rasa geser, kecepatan blowtorch, dan ukuran barang tetap perlu dicoba tim.

## Tutorial (4 Desember 2026)

- Scene terpisah `Assets/Scenes/Tutorial.unity` (Build Settings index 2). Dibuka otomatis saat pemain pertama kali menekan **Mulai main**, lalu lanjut ke Kiriman 1. Bisa dilewati lewat tombol di kanan bawah, dan bisa diulang lewat **Pengaturan → Ulangi tutorial**.
- Alur mengikuti tutorial *Cards Camera Action* (Gamevidia Arkavidia 10.0):
  1. **Panel pengenalan** di tengah layar, 3 halaman: konsep game, tujuan (3 kiriman, 18 unsur), dan cara belajar.
  2. **Tur UI dengan spotlight**: layar digelapkan dan satu elemen disorot bergantian, dengan teks di sebelahnya. Klik di mana saja, Spasi, atau Enter untuk lanjut. Yang disorot: toolbar, Pisau, Blowtorch, Blender, Baterai Setrum, Bersihkan, unsur target, tombol Koleksi, tabel unsur, contoh kartu unsur, Petunjuk, Menu, dan pesan alat.
  3. **Demo karbon dari pisang**: buka kardus → kupas pisang → Blowtorch pada kulit sampai jadi arang → kembali ke Tangan → panggil Blender → haluskan arang → kartu C. Lubang spotlight hanya terbuka di barang atau tombol yang harus dipakai, dan pemain melakukannya sendiri.
- Kode: `Scripts/Game/TutorialDirector.cs`, `Scripts/UI/SpotlightOverlay.cs`, `Editor/GameBuilderTutorial.cs`.
- Tes: `Tests/PlayMode/TutorialTests.cs` menjalankan semua langkah dan menyimpan screenshot di `Logs/shots/tutorial_*.png`.

## Model tim (4 Desember 2026)

- Semua barang memakai model tim seperti di scene `VisualTest.unity`: telur (`egg.fbx`), kembang api, pasta gigi (`Toothpaste.fbx`), kaleng (`can.fbx`), sabun (`soap.fbx`), bohlam, dan garam (`salt.fbx`) bertuliskan **SALT**.
- `camera.fbx` menggantikan lampu meja di Kiriman 3. Isinya rangka kamera, baterai kamera (lembaran litium), dan lampu indikator neon. Nama barang di game menjadi Kamera, Rangka kamera, dan Baterai kamera. Id barang tidak berubah.

## Belum dikerjakan

- Kursor Tangan 2D (6.2) masih memakai kursor sistem.
- Bentuk final untuk barang Package 2 dan 3 yang belum ada model timnya.
- Font khusus. Kalau ingin memakai font lain, pakai font berlisensi OFL dan cantumkan kreditnya.
