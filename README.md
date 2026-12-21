# SiagaGempa VR — Simulasi Edukasi Mitigasi & Evakuasi Gempa Bumi (Unity VR)

![Rancangan 6 Interaksi VR — SiagaGempa VR](Design/storyboard_6_interaksi_kelompok.jpg)

**SiagaGempa VR** adalah aplikasi simulasi Virtual Reality (VR) edukatif berbasis **Unity** dan **XR Interaction Toolkit (OpenXR)** yang melatih masyarakat umum menghadapi situasi darurat gempa bumi secara interaktif, aman, dan terukur. Pengguna ditempatkan di dalam lingkungan rumah 3D skala 1:1 (Kamar Tidur, Ruang Keluarga, Dapur, dan Halaman Titik Kumpul Aman) untuk mempraktikkan langkah mitigasi hingga evakuasi dengan sistem *Mission Checklist* dan evaluasi skor otomatis.

---

## Informasi Mata Kuliah & Kelompok 1

- **Mata Kuliah:** Augmented & Virtual Reality
- **Dosen Pengampu:** Hendi Suhendi, ST., M.Kom.
- **Program Studi:** Teknik Informatika — Universitas Teknologi Bandung (2026)

| No | Nama Anggota Kelompok 1 |
|---|---|
| 1 | Rifky Abdul Hanan |
| 2 | Nurin Hidayatullah |
| 3 | Imelda Maryani |
| 4 | Rohaeni Nurmalasari |
| 5 | Tasya Nur Agustina |

---

## Rancangan Lingkungan Virtual 3D

![Desain Lingkungan 3D SiagaGempa VR](Design/desain_lingkungan_3d.jpg)

Lingkungan rumah (`13 m × 8 m`) terbagi menjadi empat zona fungsional yang saling terhubung:
1. **Kamar Tidur (`Zona_Kamar_Tidur`)**: Tempat tidur lengkap (rangka kayu, kasur, selimut, bantal), meja nakas & lampu tidur, lemari pakaian, jendela, lantai kayu (`TeleportationArea`), serta **Karakter 3D Ibu** yang sedang beristirahat.
2. **Ruang Keluarga**: Sofa, karpet, **Smart TV 65"** yang menampilkan menu utama VR, meja kayu pelindung dengan **Kotak P3K** & **Tas Siaga Bencana**, rak buku + buku & vas dinamis (`Rigidbody`), serta lampu gantung berengsel (`HingeJoint`) yang berayun saat gempa.
3. **Zona Dapur & Utilitas (`Zona_Dapur`)**: Meja dapur granit, bak cuci piring, **Kompor Gas 2 tungku** (tatakan besi, knob, panci, api biru-oranye, selang gas, & Tabung LPG 3 kg), serta **Panel Listrik MCB** (4 modul saklar bertuas biru, DIN rail, indikator LED, badge tegangan tinggi, & pipa kabel).
4. **Halaman & Titik Kumpul Aman (`Halaman_TitikKumpul`)**: Area luar ruangan berumput dengan beton berkotak kuning **TITIK KUMPUL AMAN**, rambu penanda, dan papan evaluasi skor akhir.

---

## 6 Interaksi VR yang Diimplementasikan

Seluruh interaksi terkunci sebelum tombol **`MULAI SIMULASI`** ditekan agar alur skenario tetap konsisten:

| No | Jenis Interaksi VR | Implementasi pada SiagaGempa VR | Skrip Utama |
|---|---|---|---|
| 1 | **Memilih Menu VR** | Menu interaktif tertanam di layar **Smart TV 65"** (`MULAI SIMULASI`, pilih `Skala Gempa: Ringan / Sedang / Kuat`, dan `ULANGI SIMULASI` di papan skor). | `SimulationUIController.cs` |
| 2 | **Mengambil & Memindahkan Objek** | Mengambil **`Kotak_P3K`** (`XRGrabInteractable`) lalu memindahkannya masuk ke **`Tas_Siaga_Bencana`**, kemudian mengambil & memakai Tas Siaga ke punggung/inventaris. | `GrabbableItemInteractable.cs`, `FirstAidPackingDetector.cs` |
| 3 | **Berinteraksi dengan Karakter 3D** | Membangunkan **Karakter 3D Ibu** di Kamar Tidur. Ibu bangun, berjalan ke dekat pintu evakuasi, menunggu pengguna mematikan kompor & MCB serta membuka pintu, lalu ikut keluar ke Titik Kumpul Aman. | `MotherCharacterInteractable.cs` |
| 4 | **Menekan Tombol Virtual** | Menekan tombol virtual / saklar pada **`Kompor_Gas`** (mematikan api kompor) dan **`Panel_Listrik_MCB`** (mematikan aliran listrik) dengan animasi tekan & perubahan warna indikator merah → hijau. | `VirtualButtonInteractable.cs`, `HazardSwitchInteractable.cs` |
| 5 | **Membuka Pintu Virtual** | Membuka **`Pintu_Evakuasi`** bertanda `EXIT / EVAKUASI` dengan animasi rotasi engsel halus 95°. | `VirtualDoorInteractable.cs` |
| 6 | **Berpindah Tempat (Locomotion)** | Berjalan & teleportasi (`TeleportationArea`) antar ruangan (Ruang Keluarga ↔ Kamar Tidur ↔ Dapur → Halaman Titik Kumpul Aman). | XR Interaction Toolkit (`Locomotion`, `TeleportationArea`) |

---

## Alur 7 Misi & Sistem Evaluasi Skor

Pengguna dipandu secara *real-time* oleh **Mission Checklist HUD** di pojok kanan atas layar (dilengkapi *progress bar* hijau, simbol ceklis `✓`, dan kartu **KELOMPOK 1**) serta **Panah Petunjuk 3D Dinamis** (`ObjectivePointerGuide.cs`):

1. **Mulai Simulasi di Menu** *(Smart TV)* — memulai timer & memicu guncangan gempa visual (getaran rumah, kedipan lampu, buku/vas jatuh).
2. **Masukkan Kotak P3K ke Tas** *(+15 poin)*
3. **Ambil & Pakai Tas Siaga** *(+15 poin — menampilkan badge `✓ TAS SIAGA DIPAKAI`)*
4. **Bangunkan Ibu di Kamar** *(+20 poin — Ibu berjalan menunggu di dekat pintu)*
5. **Matikan Kompor Gas** *(+15 poin)*
6. **Matikan Saklar Panel MCB** *(+15 poin)*
7. **Buka Pintu & Ke Titik Kumpul Aman** *(+20 poin — Ibu ikut keluar, papan skor `100 / 100` & waktu evakuasi tampil)*

---

## Struktur Direktori Proyek

```text
SiagaGempaVR/
├── Assets/
│   ├── Editor/
│   │   └── SiagaGempaSceneBuilder.cs      # Generator scene 3D 1-klik (menu SiagaGempa VR)
│   ├── Scenes/
│   │   └── MainSimulation.unity           # Scene utama siap pakai
│   └── Scripts/
│       ├── AssemblyPointTrigger.cs        # Deteksi pengguna tiba di Titik Kumpul Aman
│       ├── EarthquakeSimulator.cs         # Simulasi getaran struktur rumah, lampu & Rigidbody
│       ├── EvacuationManager.cs           # Pengelola fase simulasi, status misi & skor (100)
│       ├── FirstAidPackingDetector.cs     # Deteksi pemindahan Kotak P3K ke Tas Siaga
│       ├── GrabbableItemInteractable.cs   # Interaksi grab, highlight & equip Tas Siaga
│       ├── HazardSwitchInteractable.cs    # Pengelola status aman Kompor Gas & Panel MCB
│       ├── MissionChecklistHUD.cs         # HUD checklist 7 misi + progress bar + Kelompok 1
│       ├── MotherCharacterInteractable.cs # AI karakter Ibu (bangun, tunggu pintu, evakuasi)
│       ├── ObjectivePointerGuide.cs       # Panah petunjuk 3D dinamis di atas target aktif
│       ├── ShelterZoneDetector.cs         # Utilitas deteksi zona pelindung
│       ├── SimulationUIController.cs      # Kontrol menu Smart TV & papan skor akhir
│       ├── VirtualButtonInteractable.cs   # Tombol virtual 3D (merespons Trigger & Grip)
│       └── VirtualDoorInteractable.cs     # Pintu virtual berengsel rotasi halus 95°
├── Design/
│   ├── desain_lingkungan_3d.jpg           # Rancangan 3D isometrik lingkungan virtual
│   ├── storyboard_siagagempa_vr.jpg       # Storyboard monokrom (laporan tugas)
│   └── storyboard_6_interaksi_kelompok.jpg# Infografis 6 interaksi VR kelompok
├── Docs/
│   ├── 21552011052_RIFKY_ABDUL_HANAN_Tugas9_SiagaGempaVR.docx
│   └── 21552011052_RIFKY_ABDUL_HANAN_Tugas9_SiagaGempaVR.pdf
├── Packages/
│   └── manifest.json                      # Dependensi Unity XR (OpenXR, XRI, URP, Input System)
└── ProjectSettings/                       # Pengaturan proyek Unity
```

---

## Cara Menjalankan Proyek

### Prasyarat
- **Unity Hub** dan **Unity 6** (disarankan `6000.6.x` atau versi Unity 6 LTS).
- Tidak wajib memiliki headset VR fisik — proyek mendukung **`XR Device Simulator`** (keyboard + mouse).

### Langkah Menjalankan
1. **Clone repository**:
   ```bash
   git clone https://github.com/rinansy/Siaga-Gempa-VR.git
   ```
2. Buka **Unity Hub → Add → Add project from disk** → pilih folder `Siaga-Gempa-VR`.
3. Tunggu Unity selesai mengimpor paket dan membangun folder `Library/`.
4. Buka scene utama **`Assets/Scenes/MainSimulation.unity`**.
5. Pastikan simulator aktif *(untuk testing tanpa headset VR)*:
   - Buka **Edit → Project Settings → XR Plug-in Management → XR Interaction Toolkit** → centang **`Use XR Device Simulator in scenes`**.
6. Klik tombol **▶ Play**, lalu klik sekali di dalam jendela **Game**.

*(Catatan: jika ingin men-generate ulang seluruh tata letak 3D dari nol, matikan Play Mode lalu klik menu atas **`SiagaGempa VR → Generate Prototype Scene`**).*

---

## Kontrol Demo (`XR Device Simulator` — Keyboard & Mouse)

| Aksi | Kontrol |
|---|---|
| **Menoleh / Lihat Sekitar** | Tahan **Klik Kanan Mouse** + geser mouse |
| **Berjalan / Berpindah Tempat** | **`W` `A` `S` `D`** |
| **Turun / Naik Ketinggian Kamera** | **`Q`** (turun) / **`E`** (naik) |
| **Gerakkan Tangan Kanan / Kiri** | Tahan **`Spasi`** (kanan) atau **`Shift Kiri`** (kiri) + geser mouse |
| **Klik Menu / Tombol / Ibu / Pintu** | Tahan **`Spasi`** + arahkan sinar + **Klik Kiri Mouse** |
| **Ambil & Pindahkan P3K / Tas Siaga** | Tahan **`Spasi`** + arahkan ke objek + tekan **`G`** *(tekan **`G`** lagi untuk melepas)* |

---

## Build Aplikasi
- **PCVR / Windows (`.exe`)**: Buka **File → Build Profiles (atau Build Settings) → Windows → Add Open Scenes → Build**. *(Jika ingin mengontrol `.exe` tanpa headset VR, pastikan prefab `XR Device Simulator` ditambahkan ke Hierarchy sebelum build).*
- **Standalone VR (Meta Quest / Android)**: Switch Platform ke **Android**, aktifkan **OpenXR** pada tab Android di *XR Plug-in Management*, atur *Texture Compression* ke **ASTC**, lalu **Build and Run**.
