# Back to Atoms

Game cozy untuk Gamevidia Arkavidia 11.0: urai benda sehari-hari dengan Tangan, Pisau, Blowtorch, Blender, dan Baterai Setrum sampai menemukan 18 unsur dalam 3 kiriman. Aturan main dan isi kiriman ada di [DESIGN_SYSTEM.md](DESIGN_SYSTEM.md). Status terbaru ada di [PROGRESS.md](PROGRESS.md).

## Jalankan proyek

1. Pasang **Unity 6000.3.23f1** lewat Unity Hub, lalu buka folder ini.
2. Jalankan **Tools → Back to Atoms → Build Game** untuk membuat prefab, sprite UI, dan scene. Perintah ini aman dijalankan ulang.
3. Buka [`MainMenu.unity`](Assets/Scenes/MainMenu.unity), lalu tekan **Play**. Untuk langsung ke meja, buka [`Gameplay.unity`](Assets/Scenes/Gameplay.unity). Untuk meja uji, buka [`MechanicTest.unity`](Assets/Scenes/MechanicTest.unity) dan tekan F1/F2/F3.

## Ubah isi game

| Kalau mau mengubah… | Buka file ini |
| --- | --- |
| Barang, resep, dan hasil tiap alat | [`CatalogItems.cs`](Assets/Scripts/Game/CatalogItems.cs) |
| Aturan per jenis barang (makanan, keras, logam, dan lainnya) | [`Catalog.cs`](Assets/Scripts/Game/Catalog.cs), fungsi `Rule` |
| Kartu unsur dan catatannya | [`Elements.cs`](Assets/Scripts/Game/Elements.cs) |
| Model atau prefab barang | [`GameBuilderItems.cs`](Assets/Editor/GameBuilderItems.cs). Prefab final disimpan di `Assets/Prefabs/Final/` lalu dipasang di `Assets/Data/ItemLibrary.asset` |
| Cara alat bekerja | [`Interactions.cs`](Assets/Scripts/Game/Interactions.cs) dan [`ToolController.cs`](Assets/Scripts/Mechanics/ToolController.cs) |
| Layout UI dan scene | [`GameBuilderScenes.cs`](Assets/Editor/GameBuilderScenes.cs), lalu jalankan Build Game lagi |
| Suara dan musik | [`Tools/generate_audio.py`](Tools/generate_audio.py) |

Setelah mengubah resep, jalankan tes supaya ketiga kiriman tetap bisa diselesaikan.

## Jalankan tes

**Window → General → Test Runner**:

- **EditMode** mengecek katalog: semua hasil resep ada, keenam unsur tiap kiriman bisa dicapai, dan semua barang punya prefab.
- **PlayMode** menjalankan pemain otomatis yang menyelesaikan ketiga kiriman. Screenshot disimpan di `Logs/shots`.

## Build untuk itch.io

**Tools → Back to Atoms → Build WebGL** atau **Build Windows**. Hasilnya ada di `../Builds/`. Untuk WebGL, upload isi folder `Builds/WebGL` sebagai zip ke itch.io dan centang "This file will be played in the browser".

## Aturan aset

Lomba melarang aset dari Generative AI. Aset lama yang dibuat dengan AI ada di `Legacy/`, di luar `Assets`, jadi tidak ikut ter-build. **Jangan pindahkan kembali ke `Assets`.**
