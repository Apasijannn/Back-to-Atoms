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

## 2. Arti pengaturan shader

| Pengaturan | Nama di kode | Fungsi |
|---|---|---|
| Warna | `_BaseColor` | Warna dasar. Nilai alpha dipakai di mode transparan. |
| Texture | `_BaseMap` | Gambar, misalnya logo atau label. Dikalikan dengan Warna. |
| Kekuatan bayangan | `_Shade` | Seberapa gelap sisi yang tidak kena lampu. 0 = rata tanpa bayangan, 1 = hitam. Bawaan 0,38. |
| Kegelapan sisi dalam | `_Inside` | Seberapa gelap bagian dalam benda terbuka (kardus, kap, kaleng terpotong). |
| Highlight | `_Highlight` | Membuat barang lebih terang. Dipakai saat barang disorot kursor. |
| Warna gosong | `_CharColor` | Warna bagian yang terbakar. |
| Warna panas | `_HeatColor` | Warna bara di pinggir bagian yang terbakar. |
| Gosong | `_Char` | 0 sampai 1. Seberapa kuat warna gosong. |
| Panas | `_Heat` | 0 sampai 1. Seberapa terang bara. |
| Titik api | `_BurnCenter` | Pusat bagian yang terbakar, dalam koordinat model (object space). |
| Radius bakar | `_BurnRadius` | Seberapa luas bagian yang terbakar dari titik api. |
| Warna nyala | `_GlowColor` | Warna cahaya dari dalam (gas yang disetrum, lampu indikator). |
| Nyala | `_Glow` | 0 sampai 4. Kekuatan cahaya dari dalam. |
| Source/Destination Blend, ZWrite | `_SrcBlend` `_DstBlend` `_ZWrite` | Mode permukaan. Lihat bagian 4. |
| Sisi yang disembunyikan | `_Cull` | Off = dua sisi (bawaan). Back = hanya sisi luar, dipakai kaca. |

Gosong, Panas, dan Nyala biasanya diatur kode saat game berjalan. Mengubahnya di material hanya untuk mencoba.

## 3. Memasang dan mengubah material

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

## 4. Material transparan (kaca, air)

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

## 5. Mengubah kode shader

Buka `ItemToon.shader` dengan VS Code. Setiap kali file disimpan, Unity mengompilasi ulang shader.

### Mengubah batas terang dan gelap

Gaya toon berasal dari baris ini di fungsi `Frag`:

```hlsl
half band = 0.5 * smoothstep(0.0, 0.04, facing) + 0.5 * smoothstep(0.62, 0.66, facing);
```

- `facing` bernilai 1 di bagian yang menghadap lampu, 0 di pinggir, dan negatif di bagian belakang.
- Ada dua batas: di `0.0` (gelap ke tengah) dan di `0.62` (tengah ke terang). Jadi ada tiga tingkat warna.
- **Menggeser batas**: ubah `0.62, 0.66` menjadi misalnya `0.4, 0.44`, maka bagian terang jadi lebih luas.
- **Pinggiran lebih halus**: perlebar jarak dua angka di `smoothstep`, misalnya `0.0, 0.2`.
- **Hanya dua tingkat warna**: ganti seluruh baris menjadi `half band = smoothstep(0.0, 0.04, facing);`.

### Menambah pengaturan baru

Contoh: menambah warna untuk bagian bayangan.

1. Di blok `Properties`, tambahkan:
   ```hlsl
   _ShadeColor("Warna bayangan", Color) = (0.6,0.65,0.8,1)
   ```
2. Di dalam `CBUFFER_START(UnityPerMaterial)`, tambahkan `half4 _ShadeColor;`.
   Semua pengaturan harus didaftarkan di sini, kalau tidak, SRP Batcher akan mati.
3. Pakai di `Frag`. Misalnya, ganti baris `half3 color = base.rgb * shade;` menjadi:
   ```hlsl
   half3 color = lerp(base.rgb * _ShadeColor.rgb, base.rgb, band * light.shadowAttenuation);
   ```
4. Simpan. Pengaturan baru muncul di Inspector semua material toon.

### Latihan: outline

Outline biasanya dibuat dengan pass tambahan yang menggambar model sedikit lebih besar dengan sisi depan disembunyikan
(inverted hull). Langkah singkatnya:

1. Tambahkan pengaturan `_OutlineWidth` dan `_OutlineColor` (ikuti langkah di atas).
2. Salin blok `Pass { Name "Forward" ... }`, beri nama `"Outline"` dan `Tags { "LightMode"="SRPDefaultUnlit" }`.
3. Di pass itu, pakai `Cull Front`. Di vertex shader, geser posisi ke arah normal:
   `positionOS.xyz += normalOS * _OutlineWidth;`.
4. Fragment shader cukup mengembalikan `_OutlineColor`.

Model dengan normal yang terpisah (sudut tajam) bisa membuat outline terputus. Ini wajar untuk latihan.

## 6. Kalau ada masalah

| Gejala | Penyebab dan solusi |
|---|---|
| Barang berwarna pink | Shader gagal dikompilasi. Lihat Console (Window > General > Console) untuk baris yang salah. |
| Perubahan material tidak muncul di game | Jalankan Build Game. Material yang di-drag ke scene perlu disimpan dulu lewat menu Simpan material. |
| Model di scene tes tidak terkena lampu | Nyalakan tombol lampu di toolbar Scene view. |
| Label kaleng hilang | File `boba-bola-label.png` belum ada di project. Taruh di `Assets/Art/Models/Team/Barang/`, lalu drag gambarnya ke slot Texture di material `team_boba_bola___printed_aluminum`. |
| State tidak berubah | Pastikan yang dipilih objek induknya, lalu klik **Terapkan lagi**. |
