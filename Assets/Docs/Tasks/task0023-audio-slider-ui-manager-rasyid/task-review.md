# Review — TASK-0023

## Result

PASS

## What changed

- Membuat `AudioManager.cs` sebagai singleton sederhana untuk mengelola volume Music dan SFX, sinkronisasi AudioMixer logaritmik, dan penyimpanan `PlayerPrefs`.
- Menambahkan referensi `musicSlider` dan `sfxSlider` di `UIManager.cs` (Option Panel).
- Menambahkan method public `SetMusicVolume(float)` dan `SetSFXVolume(float)`.
- Menginisialisasi nilai slider dari PlayerPrefs / AudioManager secara otomatis pada `Start()`.

## Acceptance criteria

- [x] Script dummy `AudioManager.cs` (singleton) dibuat secara bersih dan bebas error.
- [x] `UIManager.cs` memiliki serialized field untuk `musicSlider` dan `sfxSlider`.
- [x] Slider memanggil fungsi `SetMusicVolume` dan `SetSFXVolume`.
- [x] Nilai volume tersimpan di `PlayerPrefs`.
- [x] Bebas compile error (`0 Error`).
