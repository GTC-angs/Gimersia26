# Compile Checking & Manual Setup — TASK-0010 (Toon Fullscreen Shader)

## Goal

Panduan lengkap memasang `ToonShader_Fullscreen` sebagai post-process fullscreen di URP.

## Prasyarat

- Unity 6000.1.7f1, project compile bersih.
- URP package ter-*resolve* (`com.unity.render-pipelines.universal` 17.x — sudah di manifest).
- Backup graph: `C:\Users\ASUS\AppData\Local\Temp\opencode\ToonShader_Fullscreen.shadergraph.bak`.

## Langkah cek shadergraph

1. Di Project window, double-klik `Assets/ShaderGraph/ToonShader_Fullscreen.shadergraph`.
2. Graph Editor harus terbuka tanpa error merah di Console.
3. Node yang terhubung:
   `URP Sample Buffer (Blit Source)` → `Saturation` → `Posterize` → `Contrast` → `Lerp` → `Base Color`.
   `_Steps` → `Posterize.Steps`, `_Intensity` → `Lerp.T`, `_Saturation` → `Saturation`, `_Contrast` → `Contrast`.
4. Kalau graph kosong/rusak: tutup Unity, restore backup, buka lagi.

## Cara pasang (Full Screen Pass Renderer Feature)

1. Buat material: klik kanan di Project window → `Create > Material`, beri nama mis. `M_ToonFullscreen`.
2. Di Inspector material, set **Shader** = `Shader Graphs/ToonShader_Fullscreen` (path `Shader Graphs`).
3. Buka **URP Renderer asset** yang dipakai kamera (umumnya `Assets/Settings/` — cari `UniversalRendererData` / renderer yang dirujuk URP Asset di `GraphicsSettings` / Quality Settings).
4. Di Inspector renderer asset, klik **Add Renderer Feature** → pilih **Full Screen Pass Renderer Feature**.
   - Name: mis. `Toon Fullscreen`.
   - **Injection Point**: `After Rendering Transparents` (atau `After Rendering Post-processing` kalau efek harus menimpa post FX lain).
   - **Requirements**: `None`.
   - **Pass Material**: drag `M_ToonFullscreen`.
5. Pastikan camera memakai renderer asset tersebut (Camera Inspector → **Rendering** → **Renderer** = renderer asset itu, jika tidak pakai default).
6. Play/lihat Game view.

## Tuning di material

- `_Steps` (2–16, default 4): jumlah gradasi cel. Lebih kecil = lebih "kartun".
- `_Intensity` (0–1, default 1): 0 = gambar original; 1 = posterize penuh. Set 0.5–0.8 untuk efek halus.
- `_Saturation` (0–3, default 1.25): >1 membuat warna lebih "pop"; 0 = grayscale.
- `_Contrast` (0.5–2, default 1.1): >1 mempertajam; 1 = netral; <1 memudarkan.

## Output yang diharapkan

- Game view menampilkan gradasi warna diskrit (posterized), bukan gradient halus.
- `_Intensity = 0` → tidak ada perubahan visual sama sekali.
- Tidak ada error di Console (shader compile OK).

## Jika gagal

- **Console: shader error / graph tidak bisa dibuka:** restore backup (`.before-enhance.bak` = versi v2, `.bak` = template kosong); lalu buat ulang manual di graph editor: `Input > Universal > URP Sample Buffer` (Source Buffer = Blit Source) → `Artistic > Adjustment > Saturation` → `Math > Advanced > Posterize` → `Artistic > Adjustment > Contrast` → `Math > Interpolation > Lerp` → connect `Lerp.Out` ke `Base Color`; tambah property `Float Saturation/Steps/Contrast/Intensity` via `+` di Blackboard.
- **Layar gelap/merah atau tidak ada efek:** feature belum terpasang / kamera tidak pakai renderer asset itu; cek langkah 4–5.
- **Error "shader not found" di material:** cek `.meta` tidak berubah & nama shader path tetap `Shader Graphs/ToonShader_Fullscreen`.
- **Efek aneh di build:** pastikan URP Asset & Renderer di Quality Settings menunjuk renderer asset yang sama.
- **Full Screen Pass tidak muncul di Add Renderer Feature:** URP version terlalu lama — cek `Packages/manifest.json` (wajib `com.unity.render-pipelines.universal`).
