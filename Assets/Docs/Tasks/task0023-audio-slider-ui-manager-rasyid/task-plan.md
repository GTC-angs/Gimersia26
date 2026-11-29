# TASK-0023 — Audio Sliders (Music & SFX) di UIManager & Dummy AudioManager

## Goal

Menambahkan slider volume untuk Musik dan SFX pada UIManager (Option Panel) yang terhubung ke singleton `AudioManager` (atau dummy AudioManager jika belum ada sistem audio penuh), serta sinkronisasi dengan AudioMixer dan penyimpanan PlayerPrefs.

## User behavior

- Pemain dapat membuka panel Option dan melihat slider volume Musik dan SFX.
- Menggeser slider akan mengubah volume Musik dan SFX secara realtime.
- Nilai volume tersimpan di `PlayerPrefs` ("MusicVolume", "SFXVolume") sehingga pengaturan tetap tersimpan saat game dimulai kembali.

## Evidence

- Code/asset: Belum ada script `AudioManager` di project (`Assets/Resources/Scripts/System/` atau `Assets/Script/`). Asset `AudioMixerProject.mixer` sudah tersedia di `Assets/Resources/Audio/`.
- Technical design: `Assets/Docs/Pretelan Seluruh System Mekanik.md` §4.4.6 (`SettingsMenuUI` & Audio Sliders).

## Scope

### In scope

- Membuat script dummy `AudioManager.cs` sederhana (Singleton) di `Assets/Resources/Scripts/System/` yang menangani `MusicVolume`, `SFXVolume`, dan integrasi opsional ke `AudioMixer`.
- Menambahkan serialized field `musicSlider` dan `sfxSlider` di `UIManager.cs`.
- Menambahkan method public `SetMusicVolume(float value)` dan `SetSFXVolume(float value)` di `UIManager.cs`.
- Inisialisasi awal nilai slider dari `PlayerPrefs` saat `Start()`.
- Tetap mematuhi prinsip KISS dan no overengineering.

### Out of scope

- Mengubah file `.unity` atau prefab langsung via teks.
- Sound effect library lengkap / audio clip assets (akan dipasang bertahap).

## Technical approach

1. Buat `AudioManager.cs` minimalis (KISS) dengan Singleton pattern, properti `MusicVolume` dan `SFXVolume`, serta penyimpanan ke `PlayerPrefs`.
2. Di `UIManager.cs`, tambahkan referensi `Slider _musicSlider` dan `Slider _sfxSlider`. Saat `Start()`, inisialisasi value slider dari `AudioManager.Instance` / `PlayerPrefs`, dan daftarkan listener `SetMusicVolume` dan `SetSFXVolume`.

## Files expected to change

- `Assets/Resources/Scripts/System/AudioManager.cs` (file baru)
- `Assets/Resources/Scripts/UI/UIManager.cs`

## Approval gate

- Required: Yes
- Approval: Approved by User, 2026-11-29.

## Acceptance criteria

- [ ] Script dummy `AudioManager.cs` (singleton) dibuat secara bersih dan bebas error.
- [ ] `UIManager.cs` memiliki serialized field untuk `musicSlider` dan `sfxSlider`.
- [ ] Slider memanggil fungsi `SetMusicVolume` dan `SetSFXVolume`.
- [ ] Nilai volume tersimpan di `PlayerPrefs`.
- [ ] Bebas compile error (`0 Error`).
