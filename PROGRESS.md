# Progres prototipe Urai

## Status tahapan

| Tahap execute.md §11 | Status | Hasil |
|---|---|---|
| 1. Setup | Selesai | Proyek Unity 6000.3.23f1 dengan URP, folder kerja, tiga scene, dan Build Settings dibuat lewat `Tools/Urai/Build Project`. |
| 2. Data | Selesai | `level1.json` dan `trash_rules.json` di `Assets/Data`; loader memakai `TextAsset` dan `JsonUtility`. |
| 3. Meja dan barang | Selesai | Kamera orthographic, meja, cutting mat, box 1, `TableManager`, prefab primitive berlabel. |
| 4. Interaksi | Selesai | Drag barang, klik/drag alat, lookup resep tanpa urutan, aturan sampah, respons tanpa efek. |
| 5. Unsur | Selesai | Pencatatan target, slot HUD, penghitung, kartu unsur, panel level selesai. |
| 6. Reachability dan box 2 | Selesai | Algoritma multiset §4.5, box 2 adaptif dan pengiriman ulang ketika buntu lagi. |
| 7. Hint | Selesai | Durasi 30/60/90 detik dalam `HintTiming`; catatan, kedip barang, dan penanda alat/barang kedua. |
| 8. Menu | Selesai | Main menu, pilih level, koleksi, pengaturan, kredit, menu jeda, `PlayerPrefs`. |
| 9. Polish dasar | Selesai | Pop skala barang, kedip warna alat, `ItemVisualLibrary` dengan fallback kategori, hook audio tanpa klip. |
| 10. Build | **Belum dijalankan sesuai instruksi** | Tiga scene sudah terdaftar; WebGL Gzip, Decompression Fallback, 1920×1080, dan template responsif sudah disetel. Belum ada build WebGL atau Windows. |

Status “selesai” berarti implementasi dan kompilasi sudah ada. Interaksi visual dan alur penuh di Editor belum diuji manual.

## Script dan fungsi

| Script | Fungsi |
|---|---|
| `GameData.cs` | Model JSON dan loader `TextAsset`. |
| `RecipeBook.cs` | Lookup resep tanpa urutan dan aturan sampah. |
| `TableManager.cs` | Multiset barang, spawn, hapus, dan perubahan meja. |
| `ItemView.cs` | ID, label, pop, kilat, pantul, dan penanda hint. |
| `ItemVisualLibrary.cs` | Pemetaan ID ke prefab serta fallback per kategori. |
| `DragController.cs` | Raycast dan drag barang/alat. |
| `ToolBar.cs` | Rak alat, tombol, pilihan klik dan angka 1–4. |
| `InteractionResolver.cs` | Menjalankan hasil interaksi dan mengirim event. |
| `ElementTracker.cs` | Mencatat unsur target, menyimpan progres, dan memicu selesai. |
| `Reachability.cs` | Kebutuhan multiset rute dari belakang dan langkah hint berikutnya. |
| `BoxSpawner.cs` | Box 1, box 2 adaptif, animasi jatuh, dan restock. |
| `HintSystem.cs` | Timer diam dan bantuan bertingkat. |
| `HUDController.cs` | Slot unsur, penghitung, koleksi mini, jeda, pengaturan. |
| `ElementCardPopup.cs` | Kartu unsur dan tutup otomatis. |
| `LevelFlow.cs` | Memuat level dan mengelola layar selesai. |
| `SaveSystem.cs` | Progres, level terbuka, dan volume di `PlayerPrefs`. |
| `AudioManager.cs` | Hook SFX/musik yang aman saat klip kosong. |
| `MainMenuController.cs` | Tombol dan panel main menu. |
| `LevelSelectController.cs` | Status empat kartu level. |
| `CollectionPanel.cs` | Menampilkan 18 unsur dari progres tersimpan. |
| `PopupControls.cs` | Tutup panel dan layar penuh. |
| `UraiSetup.cs` | Menu setup idempotent, registrasi scene, dan Player Settings WebGL. |
| `UraiSceneFactory.cs` | Membuat prefab, material polos, Canvas/HUD, dan tiga scene melalui Unity Editor API. |
| `LogicTests.cs` | Sembilan tes EditMode untuk data, aturan, reachability, kelengkapan scene, kamera, dan jangkar HUD. |

## Membuka dan memainkan Level 1 di Editor

1. Buka `C:\COMPE\ARKAVIDIA\UraiUnity` dengan Unity **6000.3.23f1**.
2. Jalankan menu **Tools → Urai → Build Project**. Menu aman diulang dan mempertahankan referensi prefab final yang sudah dipasang dalam `ItemVisualLibrary`.
3. Buka `Assets/Scenes/MainMenu.unity`, lalu tekan **Play**. Pilih **Main** atau **Pilih level → Level 1**.
4. Seret tombol alat ke barang, atau tekan **1–4** lalu klik barang. Seret satu barang ke barang lain untuk menggabungkan. Barang box 1 muncul saat gameplay dimulai.

## Verifikasi yang sudah dijalankan

- Batch Unity pada salinan verifikasi proyek: **exit code 0**, `Logs/visual_batch.log` tanpa `error CS`. Proyek utama sedang terbuka di Unity sehingga proses batch langsung pada path utama keluar sebelum kompilasi; scene dan prefab hasil setup salinan sudah disalin kembali ke proyek utama.
- `UraiSetup.BuildProject` pada salinan verifikasi: **exit code 0**; tiga scene dan 53 prefab placeholder dibuat. Referensi font TextMeshPro pada scene tersimpan tidak kosong.
- Tes EditMode terakhir pada salinan verifikasi: **9 lulus, 0 gagal, 0 dilewati** (`Logs/visual_tests.xml`). Tes mencakup resep bolak-balik, sampah skenario 3–5, unsur di luar target, reachability skenario 1 dan 6, referensi scene Gameplay, sudut kamera, dan jangkar HUD.
- Build WebGL dan Windows **tidak dijalankan**.

## Pemeriksaan manual yang masih diperlukan (execute.md §12)

- Skenario 1: mainkan semua rute box 1 di Editor dan lihat kartu, HUD, serta layar selesai. Logika rute telah lulus tes; tampilan dan klik belum diuji.
- Skenario 2–5: lihat animasi dan hasil visual interaksi, termasuk pantul garam, abu, dan campuran kotor. Hasil logikanya sudah diuji untuk skenario 3–5.
- Skenario 6: lihat box 2 jatuh dan mengeluarkan gula, air laut, serta daun. Kondisi dan data box sudah diuji; animasinya belum.
- Skenario 7–8: diam 30/60/90 detik lalu lakukan aksi untuk memastikan hint dan reset tampil sesuai urutan.
- Skenario 9: temukan C, keluar ke menu, masuk lagi, dan cek persistensi dalam sesi Editor atau browser.
- Skenario 10: selesaikan Level 1 lalu cek kartu Level 2 terbuka. Data Level 2 belum ada, jadi tombolnya tetap tidak dapat dimainkan.
- Skenario 11: setelah tim menjalankan build, buka WebGL di browser dan cek pemuatan data serta `PlayerPrefs` setelah reload. Belum dapat diverifikasi karena build sengaja tidak dilakukan.

## Keputusan teknis di luar execute.md

- Folder `UraiUnity` tidak ada saat mulai. Proyek baru dibuat di path itu; konfigurasi URP bawaan disalin dari template Unity lokal `Urai`, lalu manifest dibatasi ke URP, UI/TextMeshPro, Input System, dan Test Framework.
- `box2` dalam JSON berupa daftar `{element, items}` agar dapat dibaca `JsonUtility` tanpa paket JSON tambahan; isi dan jumlahnya tetap sesuai §6.4.
- Aset font **LiberationSans SDF bawaan TMP Essential Resources Unity** disertakan agar teks TMP muncul di scene. Tidak ada font, model, gambar, audio, atau shader buatan proyek.
- Template WebGL `UraiResponsive` hanya HTML/CSS/JavaScript tanpa aset visual; kanvas menyesuaikan viewport.
- Level 2 menampilkan status terbuka setelah Level 1 selesai, tetapi tombol mainnya tetap nonaktif sampai data Level 2 tersedia.
- Penanda hint pada placeholder memakai kilat warna dan titik di sekitar label sebagai pengganti garis putus-putus geometris; ini perlu ditinjau saat playtest aksesibilitas.

## Pembaruan tampilan 30 November 2026

- Kamera gameplay diturunkan dari sudut X 60° menjadi 38° dan posisi/ukuran orthographic disesuaikan agar barang terlihat lebih menyamping.
- Bentuk barang dan label TextMeshPro diperbesar; barang awal disusun lima kolom agar tidak saling bertumpuk.
- HUD memakai panel status di atas, kartu target unsur yang jelas, rak alat yang dijangkar di bawah, serta panel hint dan koleksi yang dijangkar di sudut layar. Main menu, pilih level, dan popup memakai warna serta hierarki teks yang konsisten.
- Karena proyek utama terbuka saat verifikasi, setelah menghentikan Play di Unity buka ulang `Assets/Scenes/MainMenu.unity` atau jalankan `Tools → Urai → Build Project` dalam Edit Mode untuk menyegarkan scene yang sedang dimuat. Periksa tampilan langsung di Game View; rendering visual belum dapat ditangkap otomatis pada sesi ini.
- HUD gameplay disederhanakan lagi: judul hanya nama level, penghitung hanya angka, tombol bantuan `?`, tombol koleksi `18`, dan judul panel koleksi mini dikosongkan. Hasil setup ini kembali lulus kompilasi; sembilan tes EditMode lulus setelah satu percobaan tes awal terhenti sebelum berjalan karena Unity Package Manager tidak tersambung.
- Orthographic Size kamera diturunkan dari 5,9 ke 5,1 agar objek tampak sekitar 16% lebih besar tanpa mengubah proyeksi orthographic atau sudut 38°. Scene dibangun ulang pada salinan verifikasi, tanpa `error CS`; 9/9 tes EditMode lulus, lalu scene hasil Unity disalin kembali ke proyek utama.
