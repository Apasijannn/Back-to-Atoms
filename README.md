# Back to Atoms

Panduan pengembangan proyek Unity/C#. Nama `Urai` masih dipakai pada menu, skrip editor, dan template Web.

## Jalankan proyek

1. Pasang **Unity 6000.3.23f1** melalui Unity Hub. Versi proyek tercatat di [`ProjectVersion.txt`](ProjectSettings/ProjectVersion.txt).
2. Clone repo, lalu buka folder yang berisi `Assets/`, `Packages/`, dan `ProjectSettings/` di Unity Hub. Tunggu impor paket selesai. Daftar dependensi ada di [`Packages/manifest.json`](Packages/manifest.json).
3. Buka [`MainMenu.unity`](Assets/Scenes/MainMenu.unity), tekan **Play** di editor, lalu klik **Main**. Untuk langsung memeriksa gameplay tanpa lewat menu, buka [`Gameplay.unity`](Assets/Scenes/Gameplay.unity).

## Peta kode

Alur utama saat scene `Gameplay` dijalankan: `LevelFlow` memuat data dan menyiapkan Box 1. `DragController` meneruskan input ke `InteractionResolver`, yang membaca aturan dari `RecipeBook` dan menerapkan hasilnya lewat `TableManager`. Saat barang muncul, `ElementTracker` memeriksa unsur target dan `SaveSystem` menyimpan penemuannya lewat `PlayerPrefs`.

| Kalau mau mengubah… | Buka file ini |
| --- | --- |
| Inisialisasi level | [`LevelFlow.cs`](Assets/Scripts/LevelFlow.cs) menghubungkan komponen dan memuat data scene. |
| Barang, resep, target, atau isi box | [`level1.json`](Assets/Data/level1.json). Skema datanya ada di [`GameData.cs`](Assets/Scripts/GameData.cs). |
| Hasil interaksi tanpa resep | [`trash_rules.json`](Assets/Data/trash_rules.json) untuk data; [`RecipeBook.cs`](Assets/Scripts/RecipeBook.cs) untuk urutan aturan. |
| Cara klik, seret, atau pilih alat | [`DragController.cs`](Assets/Scripts/DragController.cs) dan [`ToolBar.cs`](Assets/Scripts/ToolBar.cs). |
| Petunjuk dan kiriman pengganti | [`Reachability.cs`](Assets/Scripts/Reachability.cs) menghitung rute yang masih bisa dijalankan. Hasilnya dipakai oleh [`HintSystem.cs`](Assets/Scripts/HintSystem.cs) dan [`BoxSpawner.cs`](Assets/Scripts/BoxSpawner.cs). |
| Model barang | [`ItemVisualLibrary.asset`](Assets/Data/ItemVisualLibrary.asset) memetakan ID barang ke prefab, dengan cadangan berdasarkan kategori. |
| Layout dan wiring scene | [`UraiSceneFactory.cs`](Assets/Editor/UraiSceneFactory.cs) membuat scene, HUD, dan referensi komponen. |
| Audio dan pengaturan volume | [`AudioManager.cs`](Assets/Scripts/AudioManager.cs) memutar klip; [`SaveSystem.cs`](Assets/Scripts/SaveSystem.cs) menyimpan volume. |

## Ubah data atau scene

- Saat menambah barang atau resep, pastikan ID bahan dan hasil menunjuk ke barang yang terdaftar; ID alat mengikuti `ToolBar.cs`. Kalau resepnya bagian dari jalur penemuan unsur, sesuaikan juga `routes` supaya petunjuk dan kiriman ulang membaca jalur yang benar.
- [`generate_data.py`](generate_data.py) menulis ulang `level1.json` **dan** `trash_rules.json`. Kalau generator akan dijalankan lagi, ubah definisi di skrip juga supaya edit JSON tidak hilang. Python tidak dibutuhkan untuk menjalankan game dari editor.
- **Tools → Urai → Build Project** menjalankan [`UraiSetup.cs`](Assets/Editor/UraiSetup.cs) untuk membuat ulang tiga scene dan mengatur setelan Web. Ini bukan perintah ekspor dan bisa menimpa edit manual pada scene. Tidak perlu dijalankan untuk membuka proyek.

## Jalankan tes

Buka **Window → General → Test Runner**, pilih **EditMode**, lalu klik **Run All**. Tes ada di [`LogicTests.cs`](Assets/Tests/EditMode/LogicTests.cs) dan mencakup resep, pelacakan unsur, kelayakan rute, serta konfigurasi scene. Untuk perubahan input atau animasi, cek juga scene `Gameplay` dalam Play Mode.

## Build Web

1. Pasang modul **Web Build Support** untuk versi Unity proyek lewat Unity Hub.
2. Buka **File → Build Profiles**, tambahkan profil **Web**, lalu aktifkan dengan **Switch Profile**.
3. Pastikan daftar scene dimulai dari `MainMenu`, diikuti `LevelSelect` dan `Gameplay`. Urutan bawaan tercatat di [`EditorBuildSettings.asset`](ProjectSettings/EditorBuildSettings.asset).
4. Klik **Build And Run** untuk menguji hasilnya di browser. Template proyek ada di [`Assets/WebGLTemplates/UraiResponsive/`](Assets/WebGLTemplates/UraiResponsive/).
