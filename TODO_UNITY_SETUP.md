# TODO Singkat — Proyek Unity SiagaGempa VR (6 Interaksi VR Lengkap)

## 1. Semua yang Sudah Jadi Otomatis (Tinggal Pakai)
Seluruh 6 interaksi VR tugas sudah dibuatkan skripnya dan otomatis terpasang saat kamu klik 1 tombol generator di Unity:

| No | Syarat Interaksi VR | Implementasi Otomatis di Scene | Skrip |
|---|---|---|---|
| 1 | **Mengambil & memindahkan objek** | `Tas_Siaga_Bencana` & `Senter_Darurat` (`XRGrabInteractable` + highlight) | `GrabbableItemInteractable.cs` |
| 2 | **Menekan tombol virtual** | `Tombol_Matikan_Kompor`, `Tombol_Matikan_MCB`, & `Tombol_Alarm_Gempa` (animasi tekan + lampu indikator) | `VirtualButtonInteractable.cs` |
| 3 | **Membuka pintu virtual** | `Pintu_Evakuasi` & `Gagang_Pintu` (buka-tutup rotasi engsel halus 95°) | `VirtualDoorInteractable.cs` |
| 4 | **Memilih menu** | World Space Canvas `Menu_Utama_VR` (`MULAI SIMULASI`, `Pilih Skala Gempa`, `ULANGI`) | `SimulationUIController.cs` |
| 5 | **Berpindah tempat (Locomotion)** | `Lantai_Rumah` & `Halaman_TitikKumpul` sudah terpasang `TeleportationArea` | Bawaan XR Interaction Toolkit |
| 6 | **Berinteraksi dengan karakter / objek 3D** | `NPC_Petugas_Siaga` (menghadap user + dialog panduan sesuai fase gempa) + `Meja_Pelindung` | `NPCGuideInteractable.cs` |

---

## 2. Yang Tinggal Kamu Lakukan di Unity (Cuma 4 Langkah!)
1. [ ] **Buka proyek di Unity Hub**  
   Klik **Add → Add project from disk** → pilih folder `D:\Development\Unity\SiagaGempaVR` (Unity 6 LTS / 2022.3 LTS). Jika muncul popup *TMP Essential Resources*, klik **Import TMP Essentials**.
2. [ ] **Generate Scene 1-Klik**  
   Di menu bar paling atas Unity, klik **`SiagaGempa VR → Generate Prototype Scene`**.  
   *(Otomatis membuat `Assets/Scenes/MainSimulation.unity` lengkap dengan ruangan, 6 interaksi VR, menu, NPC, & `GameManager` yang sudah terhubung semua!)*
3. [ ] **Masukkan XR Origin (Player) & Simulator**  
   - Buka **Window → Package Manager → XR Interaction Toolkit → Samples**, klik **Import** pada **Starter Assets** dan **XR Device Simulator**.
   - Hapus `Main Camera` bawaan di Hierarchy.
   - Seret prefab **`XR Origin (XR Rig)`** (dari *Starter Assets*) ke Hierarchy pada posisi `(0, 0, -2)`, lalu ubah **Tag**-nya menjadi **`Player`**.
   - Pilih `Meja_Pelindung → ShelterTrigger`, lalu drag **`Main Camera`** (anak dari `XR Origin`) ke slot **`Vr Head Camera`** di Inspector.
   - *(Jika testing di laptop tanpa headset VR)* Seret prefab **`XR Device Simulator`** ke Hierarchy.
4. [ ] **Tekan Play & Demo Semua 6 Interaksi!**  
   - Arahkan ray ke **`Menu_Utama_VR`** → ubah skala gempa & klik **MULAI SIMULASI**.
   - Klik **`NPC_Petugas_Siaga`** → muncul dialog panduan.
   - Ambil & pindahkan **`Tas_Siaga_Bencana`** / **`Senter_Darurat`**.
   - Gunakan **Teleport / Move** di lantai untuk merunduk di bawah **`Meja_Pelindung`** saat gempa.
   - Tekan **`Tombol_Matikan_Kompor`** & **`Tombol_Matikan_MCB`**.
   - Klik **`Pintu_Evakuasi`** untuk membuka pintu, lalu teleport ke **`Halaman_TitikKumpul`** hingga muncul papan skor!
