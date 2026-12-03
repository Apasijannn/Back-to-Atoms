# Panduan shader toon dan scene tes visual

Semua barang di game memakai satu shader: **`Urai/Item Toon`** (file `ItemToon.shader` di folder ini).
Panduan ini menjelaskan cara mencoba, mengubah, dan memasang materialnya.

## 1. Scene tes visual

Buka `Assets/Scenes/VisualTest.unity`. Isinya:

- **Contoh shader**: baris bola dan kerucut di depan. Tiap bola memperlihatkan satu pengaturan shader.
  Materialnya ada di `Assets/Art/Materials/Tes/`, jadi boleh diutak-atik tanpa mengubah game.
- **Alat, Barang, Hasil**: semua FBX di `Assets/Art/Models/Team/`, satu baris per file.
  Model pertama di tiap baris memakai state awal, lalu di sebelahnya ada salinan untuk tiap state.
- Scene ini tidak ikut Build Game dan tidak masuk build WebGL. Kamu boleh menggeser, menambah, dan menghapus isinya.
- Kalau mau dibuat ulang dari awal: **Tools > Back to Atoms > Buat Scene Tes Visual**. Perubahanmu di scene akan hilang, tapi material tidak.

Lampu, warna latar, dan sudut kamera sama dengan scene Gameplay, jadi tampilan di sini sama dengan di game.
Supaya Scene view ikut memakai lampu itu, pastikan tombol **lampu** di toolbar Scene view menyala.

### Mengganti state model

1. Klik model di Hierarchy atau Scene view. Yang dipilih harus objek induknya, misalnya `camera - Semua`.
2. Di Inspector, cari komponen **State Preview**.
3. Pilih state di dropdown **Tampilkan**. Bagian lain dari FBX langsung disembunyikan.
4. Daftar state bisa diubah di bagian **States**: tulis nama objek dari Blender di **Parts**.
   Nama grup ikut menampilkan semua isinya. Klik **Terapkan lagi** kalau tampilan belum berubah.

File FBX baru yang ditaruh di folder `Team` tetap muncul kalau scene dibuat ulang, dengan state otomatis per bagian.

## 2. Pengaturan untuk semua barang: ToonSettings

Klik file **`Assets/Art/Shaders/ToonSettings.asset`**, lalu geser nilainya di Inspector.
Semua barang di semua scene langsung berubah, tanpa Play dan tanpa Build Game. Build Game tidak menimpa nilainya.

| Pengaturan | Fungsi |
|---|---|
| Shade Color | Dikalikan dengan Warna bayangan di tiap material. Putih = netral (bawaan). Pakai untuk menggeser semua bayangan sekaligus, misalnya sedikit lebih gelap. |
| Light Color | Seberapa kuat warna dan intensity lampu memengaruhi barang. 0 = diabaikan, 1 = penuh. |
| Cast Shadow | Seberapa gelap bayangan yang jatuh ke benda lain. 1 = sama gelap dengan sisi paling gelap barang. Shadow Strength di lampu diabaikan. |
| Band Dark | Batas antara tingkat gelap dan tengah. |
| Band Light | Batas antara tingkat tengah dan terang. Makin kecil, makin luas bagian terang. |
| Softness | Lebar pinggiran antar tingkat. Kecil = tegas, besar = halus. |
| Middle | Seberapa terang tingkat tengah. 0 = hanya dua tingkat warna. |
| Char Color, Char Spot Color | Warna arang dan bercak di arang pada bagian yang gosong. |
| Ember Color | Warna bara merah oranye di belakang garis api, dan bintik bara di dalam arang. |
| Ember Core Color | Warna garis api yang paling terang (kuning). |
| Pattern Size | Ukuran bercak. Kecil = bercak besar, besar = bercak kecil dan rapat. |
| Ember Width | Lebar pita bara di belakang garis api. |
| Char Spots, Ember Spots | Banyaknya bercak di arang dan bintik bara. |

Pola gosong dibuat shader dari noise, bukan dari gambar. Semua batasnya tajam (fungsi `Sharp` di `ItemToon.shader`), jadi gayanya sama dengan bagian toon lain.
Untuk melihat hasilnya, lihat bola **Gosong** dan **Panas** di scene tes, atau bakar barang di Gameplay.

Cara kerjanya: `ToonSettings` mengirim nilainya ke shader sebagai variabel global (`Shader.SetGlobalVector`).
Di `ItemToon.shader`, variabel itu (`_ToonShadeColor`, `_ToonBands`, `_ToonLight`) sengaja ditaruh di luar `Properties` dan CBUFFER.
Kalau ditaruh di dalam, tiap material menyimpan nilainya sendiri dan pengaturan global tidak berlaku.

Bedanya dengan pengaturan di material (bagian 3): ToonSettings untuk suasana keseluruhan, material untuk hal yang beda per barang.
Gelap dan warna bayangan sekarang diatur di **tiap material** lewat `Warna bayangan`, dan `Kekuatan bayangan` dibiarkan 0.
Rumusnya: terang di bayangan = (1 − Kekuatan bayangan) × Warna bayangan (material) × Shade Color (ToonSettings).
Dengan Kekuatan bayangan 0, sisi gelap barang dan bayangan yang jatuh ke barang itu sama gelapnya, karena dua-duanya hanya dari Warna bayangan.
Ingat: shader menghitung dalam ruang warna linear, jadi warna di color picker terlihat lebih terang daripada efeknya. Nilai 0,66 bekerja seperti 0,40.

### Suasana: post-processing, berkas cahaya, dan debu

Tiap scene punya grup **Suasana** di Hierarchy. Isinya:

| Objek | Diatur di | Keterangan |
|---|---|---|
| Post processing | `Assets/Art/PostProcess/Suasana.asset` | Bloom (pendar), Vignette (pinggir gelap), Color Adjustments (kontras, saturasi), Tonemapping None. Build Game tidak menimpa nilainya. |
| Berkas cahaya | Material `Assets/Art/Materials/berkas_cahaya.mat` | Warna, Kekuatan, Kehalusan pinggir, Kilau. Geser objek **Berkas** untuk memindah ujung bawahnya. Arahnya selalu mengikuti lampu. |
| Debu | Komponen Particle System di objek **Debu**, material `debu.mat` | Jumlah (Max Particles), ukuran, dan kecepatan. |

Semua efek dipilih yang ringan untuk WebGL. Bloom memakai Downscale Quarter tanpa High Quality Filtering.
Hindari Depth of Field, Motion Blur, Film Grain, dan SSAO karena berat di browser.
Untuk scene yang tidak dibuat Build Game, pakai **Tools > Back to Atoms > Pasang suasana ke scene ini**.
Untuk melihat barang dari kamera game di scene tes: pilih barangnya, lalu tekan **Ctrl+Alt+F**.

## 3. Arti pengaturan shader

| Pengaturan | Nama di kode | Fungsi |
|---|---|---|
| Warna | `_BaseColor` | Warna dasar. Nilai alpha dipakai di mode transparan. |
| Texture | `_BaseMap` | Gambar, misalnya logo atau label. Dikalikan dengan Warna. |
| Kekuatan bayangan | `_Shade` | Penggelap tambahan untuk sisi yang tidak kena lampu dan bayangan dari barang lain. Bawaan 0, sehingga bayangan hanya dari Warna bayangan. 1 = hitam. |
| Warna bayangan | `_ShadeColor` | Warna dan gelap bayangan barang ini. Bawaan `#A9A6D6` (biru keunguan). Makin gelap, makin gelap bayangannya. Putih = tanpa bayangan. |
| Kegelapan sisi dalam | `_Inside` | Seberapa gelap bagian dalam benda terbuka (kardus, kap, kaleng terpotong). |
| Highlight | `_Highlight` | Membuat barang lebih terang. Dipakai saat barang disorot kursor. |
| Gosong | `_Char` | 0 sampai 1. Seberapa kuat warna gosong. |
| Panas | `_Heat` | 0 sampai 1. Seberapa terang bara. |
| Titik api | `_BurnCenter` | Pusat bagian yang terbakar, dalam koordinat model (object space). |
| Radius bakar | `_BurnRadius` | Seberapa luas bagian yang terbakar dari titik api. |
| Warna nyala | `_GlowColor` | Warna cahaya dari dalam (gas yang disetrum, lampu indikator). |
| Nyala | `_Glow` | 0 sampai 4. Kekuatan cahaya dari dalam. |
| Source/Destination Blend, ZWrite | `_SrcBlend` `_DstBlend` `_ZWrite` | Mode permukaan. Lihat bagian 5. |
| Sisi yang disembunyikan | `_Cull` | Off = dua sisi (bawaan). Back = hanya sisi luar, dipakai kaca. |

Gosong, Panas, dan Nyala biasanya diatur kode saat game berjalan. Mengubahnya di material hanya untuk mencoba.

## 4. Memasang dan mengubah material

Model di scene tes memakai **material yang sama dengan game**.

- **Mengubah warna atau slider** di material (misalnya `team_m_pisang_kulit` di `Assets/Art/Materials/Generated/`)
  langsung berlaku di game. Build Game tidak menimpa warna material yang sudah ada.
- **Mengganti material sebuah bagian**: drag material dari Project ke bagian model di Scene view.
  Perubahan ini baru berlaku di scene. Supaya ikut ke game:
  1. Pilih **Tools > Back to Atoms > Simpan material scene ke FBX**.
  2. Jendela hasil menunjukkan slot mana yang berubah.
  3. Jalankan **Tools > Back to Atoms > Build Game**.
- Satu slot material di Blender dipakai semua objek yang memakai slot itu. Contohnya 20 batang korek memakai `M_Korek_Batang`,
  jadi mengganti satu batang berarti mengganti semuanya.
- **Baterai setrum dan kardus** dikecualikan, karena warnanya diatur kode (`Assets/Editor/GameBuilderTools.cs`).
  Ubah warnanya lewat material `setrum_*.mat`, `kardus.mat`, dan `selotip.mat`.
- Nama slot yang umum (`Material`, `Material.001`) dipakai bersama oleh beberapa file. Sebaiknya beri nama slot yang jelas di Blender.

### Membuat material baru

1. Di Project, klik kanan folder `Assets/Art/Materials/Tes/` > **Create > Material**.
2. Di Inspector, ganti Shader menjadi **Urai > Item Toon**.
3. Atur warnanya, lalu drag ke model di scene untuk dicoba.
4. Kalau sudah cocok, pakai menu **Simpan material scene ke FBX** seperti di atas.

## 5. Material transparan (kaca, air)

Atur di Inspector material:

| Pengaturan | Nilai |
|---|---|
| Warna | Alpha diturunkan, misalnya 0,3 sampai 0,5 |
| Source Blend | SrcAlpha |
| Destination Blend | OneMinusSrcAlpha |
| ZWrite | Off |
| Sisi yang disembunyikan | Back |
| Render Queue (paling bawah Inspector) | 3000 (Transparent) |

Contohnya ada di material `tes_transparan`.

## 6. Mengubah kode shader

Buka `ItemToon.shader` dengan VS Code. Setiap kali file disimpan, Unity mengompilasi ulang shader.

### Mengubah batas terang dan gelap

Batas terang dan gelap sekarang diatur di **ToonSettings** (bagian 2), jadi tidak perlu mengubah kode. Di fungsi `Frag`, barisnya:

```hlsl
half band = bands.w * smoothstep(bands.x, bands.x + bands.z, facing) +
    (1.0 - bands.w) * smoothstep(bands.y, bands.y + bands.z, facing);
```

- `facing` bernilai 1 di bagian yang menghadap lampu, 0 di pinggir, dan negatif di bagian belakang.
- `bands.x` adalah Band Dark, `bands.y` Band Light, `bands.z` Softness, dan `bands.w` Middle.
- Ada dua batas, jadi ada tiga tingkat warna. `smoothstep(a, b, facing)` berubah dari 0 ke 1 antara `a` dan `b`.

### Menambah pengaturan baru

Contoh yang sudah ada di shader: `_ShadeColor` (Warna bayangan). Untuk menambah pengaturan per material yang lain,
misalnya warna pinggiran (rim):

1. Di blok `Properties`, tambahkan:
   ```hlsl
   _RimColor("Warna pinggiran", Color) = (0,0,0,1)
   ```
2. Di dalam `CBUFFER_START(UnityPerMaterial)`, tambahkan `half4 _RimColor;`.
   Semua pengaturan per material harus didaftarkan di sini, kalau tidak, SRP Batcher akan mati.
3. Pakai di `Frag`, setelah baris `half3 color = ...`. Misalnya:
   ```hlsl
   color += _RimColor.rgb * pow(1.0 - saturate(dot(normal, GetWorldSpaceNormalizeViewDir(input.positionWS))), 3.0);
   ```
4. Simpan. Pengaturan baru muncul di Inspector semua material toon.

Kalau pengaturannya untuk **semua barang sekaligus**, jangan taruh di `Properties` dan CBUFFER.
Tambahkan variabelnya di bawah `_ToonLight`, lalu tambahkan field-nya di `Assets/Scripts/Game/ToonSettings.cs` dan kirim lewat `Shader.SetGlobalFloat` di fungsi `Apply`.

### Latihan: outline

Outline biasanya dibuat dengan pass tambahan yang menggambar model sedikit lebih besar dengan sisi depan disembunyikan
(inverted hull). Langkah singkatnya:

1. Tambahkan pengaturan `_OutlineWidth` dan `_OutlineColor` (ikuti langkah di atas).
2. Salin blok `Pass { Name "Forward" ... }`, beri nama `"Outline"` dan `Tags { "LightMode"="SRPDefaultUnlit" }`.
3. Di pass itu, pakai `Cull Front`. Di vertex shader, geser posisi ke arah normal:
   `positionOS.xyz += normalOS * _OutlineWidth;`.
4. Fragment shader cukup mengembalikan `_OutlineColor`.

Model dengan normal yang terpisah (sudut tajam) bisa membuat outline terputus. Ini wajar untuk latihan.

## 7. Kalau ada masalah

| Gejala | Penyebab dan solusi |
|---|---|
| Bayangan satu barang terlalu terang atau gelap | Ubah Warna bayangan di material barang itu. |
| Bayangan semua barang terlalu terang atau gelap | Atur Shade Color dan Cast Shadow di `ToonSettings.asset`, atau pilih banyak material sekaligus lalu ubah Warna bayangan. |
| Barang berwarna pink | Shader gagal dikompilasi. Lihat Console (Window > General > Console) untuk baris yang salah. |
| Perubahan material tidak muncul di game | Jalankan Build Game. Material yang di-drag ke scene perlu disimpan dulu lewat menu Simpan material. |
| Model di scene tes tidak terkena lampu | Nyalakan tombol lampu di toolbar Scene view. |
| Label kaleng hilang | File `boba-bola-label.png` belum ada di project. Taruh di `Assets/Art/Models/Team/Barang/`, lalu drag gambarnya ke slot Texture di material `team_boba_bola___printed_aluminum`. |
| State tidak berubah | Pastikan yang dipilih objek induknya, lalu klik **Terapkan lagi**. |
