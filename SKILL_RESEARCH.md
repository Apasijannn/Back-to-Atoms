# Riset skill untuk Back to Atoms

## Yang paling berguna dan sudah diterapkan

| Prioritas | Skill | Alasan untuk game ini | Penerapan |
|---|---|---|---|
| 1 | `impeccable` | Menu, pilihan level, dan HUD perlu hierarki yang terbaca serta perilaku yang konsisten di beberapa ukuran layar. | Tombol **Mainkan** menjadi aksi utama; aksi sekunder dikelompokkan; kartu Dapur pagi ditonjolkan. Layout tetap memakai Canvas Scaler dan anchor Unity. |
| 2 | `blender-core` | Barang inti perlu siluet yang jelas dan source asset yang bisa diedit. | Source Blender untuk pisang dan lemon disimpan di `Tools/Blender/back_to_atoms_props.blend`. |
| 3 | `blender-game-optimization` | Target WebGL dan batas 50 segitiga menuntut geometri serta material terukur. | Pisang dan lemon masing-masing 46 segitiga dan dua material. Mesh placeholder Unity diganti versi low poly; setiap prefab item dibatasi 50 segitiga terlihat. |
| 4 | `blender-asset-qa` | Model sederhana pun bisa punya normal terbalik, UV bertumpuk, atau posisi dasar salah. | Kedua model lulus pemeriksaan geometri, UV, skala, dan titik dasar tanpa error atau warning. Contact sheet material dan wire disimpan di `Tools/Blender`. |
| 5 | `blender-export-pipelines` | FBX adalah alur impor stabil untuk Unity tanpa paket tambahan. | Dua FBX diekspor dengan preset Unity, lalu material URP dipasang di prefab lewat `UraiSceneFactory`. |

`imagegen` telah dipakai pada pembaruan sebelumnya untuk ilustrasi menu. Pengguna menyatakan proyek ini tidak lagi untuk Gamevidia, sehingga batasan lama tentang aset AI tidak berlaku untuk versi ini. Data Level 1, resep, dan alur mekanik tetap mengacu pada `execute.md`.

## Skill yang berguna untuk tahap berikutnya

- `blender-hardsurface-modeling`: bentuk alat (pisau, blender, blowtorch, baterai) dan box yang lebih khas, tetap di bawah batas segitiga.
- `blender-lighting-lookdev`: penyatuan cahaya ruang dan warna material saat visual Game View bisa ditinjau langsung.
- `impeccable` untuk audit/polish lintas layar setelah Game View dapat diuji pada resolusi sempit, 16:9, dan ultra wide.
- `improve-animations` hanya untuk audit ide motion; petunjuknya berfokus pada web/CSS dan bersifat read-only, jadi implementasi Unity perlu dinilai terpisah.

## Dasar riset teknis

- [Unity: Designing UI for Multiple Resolutions](https://docs.unity3d.com/cn/2018.3/Manual/HOWTO-UIMultiResolution.html): anchor dan Canvas Scaler perlu bekerja bersama; ukuran acuan saja tidak menjamin layout aman pada rasio berbeda.
- [Unity: Importing Models](https://docs.unity3d.com/es/2021.1/Manual/ImportingModelFiles.html): model diimpor sebagai prefab dan material dapat diatur saat impor; untuk proyek ini material URP ditetapkan ulang oleh editor script.
- [Unity: Building and running a WebGL project](https://docs.unity3d.com/ru/current/Manual/webgl-building.html): ukuran unduhan penting untuk pengalaman mulai bermain; model dan tekstur perlu dijaga ringan.
- [Unity: Profiler](https://docs.unity3d.com/es/2021.1/Manual/ProfilerWindow.html): pengukuran performa final perlu dilakukan pada build target, bukan hanya Play Mode Editor.

## Bukti verifikasi

- Blender `blender-asset-qa`: pisang 46 segitiga, lemon 46 segitiga; keduanya lulus tanpa warning.
- `blender-game-optimization`: masing-masing dua material dan di bawah anggaran prop web.
- Unity `UraiSetup.BuildProject`: berhasil berulang kali; log terakhir `Logs/skills_final_setup.log` tanpa `error CS`.
- Unity EditMode terakhir: 12 lulus, 0 gagal, 0 dilewati di `Logs/skills_final_tests.xml`, termasuk pemeriksaan **total segitiga terlihat per prefab item ≤ 50** dan warna material tahap pisang.
- Render Game View dan build WebGL belum diverifikasi, sehingga kualitas visual akhir dan frame rate browser belum bisa dinyatakan lulus.
