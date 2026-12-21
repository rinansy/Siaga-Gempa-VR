# SiagaGempa VR — Aplikasi Simulasi Mitigasi & Evakuasi Gempa Bumi (Unity VR)

**Mata Kuliah:** Augmented & Virtual Reality  
**Universitas Teknologi Bandung — Tahun 2026**

## Anggota Kelompok 1
- Rifky Abdul Hanan
- Nurin Hidayatullah
- Imelda Maryani
- Rohaeni Nurmalasari
- Tasya Nur Agustina

## 6 Interaksi VR yang Diimplementasikan
1. **Memilih Menu VR**: Menu interaktif di dalam layar Smart TV (`MULAI SIMULASI` & pilih Skala Gempa).
2. **Mengambil & Memindahkan Objek**: Mengambil `Kotak P3K` lalu memasukkannya ke `Tas Siaga Bencana`, serta memakai Tas Siaga.
3. **Berinteraksi dengan Karakter 3D**: Membangunkan karakter **Ibu** di Kamar Tidur yang kemudian berjalan menunggu di dekat pintu dan ikut keluar saat evakuasi.
4. **Menekan Tombol Virtual**: Mematikan `Kompor Gas` dan `Panel Listrik MCB` di dapur.
5. **Membuka Pintu Virtual**: Membuka `Pintu Evakuasi` bertanda EXIT (rotasi engsel 95°).
6. **Berpindah Tempat (Locomotion)**: Berjalan/teleportasi antar ruangan (Ruang Keluarga, Kamar Tidur, Dapur) hingga keluar ke `Titik Kumpul Aman` dengan Mission Checklist 7/7 & Skor otomatis.

## Cara Menjalankan Proyek (Clone dari GitHub)
1. Clone repository ini:
   ```bash
   git clone <URL_REPO_GITHUB>
   ```
2. Buka **Unity Hub → Add → Add project from disk** → pilih folder `SiagaGempaVR` (Unity 6).
3. Tunggu Unity mengimpor ulang `Library/`.
4. Buka scene `Assets/Scenes/MainSimulation.unity`.
5. Pastikan **Edit → Project Settings → XR Plug-in Management → XR Interaction Toolkit → Use XR Device Simulator in scenes** aktif, lalu klik **▶ Play**.
