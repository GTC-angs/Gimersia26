# Compile Checking & Manual Setup — TASK-0012 (ToonShader_Obj)

## Goal

Memverifikasi `ToonShader_Obj` dan memasangnya ke objek 3D.

## Prasyarat

- Unity 6000.1.7f1, project compile bersih.
- Scene dengan Directional Light (shadows aktif).
- `Assets/ShaderGraph/ToonRamp.hlsl` ada (dipakai custom function; jangan dipindah tanpa update GUID di node).

## Langkah tes

1. Project window → `Assets/ShaderGraph/ToonShader_Obj.shadergraph` → double-klik.
2. Graph terbuka tanpa error Console. Node: Position → ToonRamp, Normal Vector → ToonRamp & Fresnel, BaseColor block terhubung dari Add node.
3. Buat material: `Create > Material` → Shader = `Shader Graphs/ToonShader_Obj` (path `Shader Graphs`). Isi slot **Base Map** dengan texture.
4. Assign ke objek 3D (capsule/sphere/karakter). Cocokkan look:
   - Lit/shadow band diskrit (default threshold 0.5).
   - Shadow berwarna plum.
   - Rim emas di tepi.
5. Tweak di material: `_ShadowThreshold`, `_Softness`, `_RimPower`, `_RimStrength`, `_ShadowTint`.

## Output yang diharapkan

- 2-band lighting; shadow berwarna; rim tipis di silhouette.
- Preview graph berjalan (bukan merah) berkat guard `SHADERGRAPH_PREVIEW` di `ToonRamp.hlsl`.
- Tidak ada error di Console.

## Jika gagal

- **Custom Function error "file does not exist":** cek `ToonRamp.hlsl` ada di `Assets/ShaderGraph/` dan GUID-nya cocok; jika GUID beda, update field `Source` node ToonRamp ke `ToonRamp.hlsl` via Inspector graph.
- **Error `undeclared identifier 'ToonRamp_float'`:** pastikan `ToonRamp.hlsl` mendefinisikan `ToonRamp_float`/`ToonRamp_half`, bukan `ToonRamp`.
- **Compile error GetMainLight/TransformWorldToShadowCoord:** pastikan pakai `ToonRamp.hlsl` asli (include ada di dalamnya); jangan inline fungsi di node.
- **Graph preview merah tapi game jalan:** abaikan preview atau set `_ShadowThreshold` extreme; preview sudah di-guard.
- **Sprite-like render (objek tidak benar):** subtarget masih Sprite Unlit; buka graph → Graph Settings → cek target = **URP > Unlit** (bukan Sprite Unlit).
- **Tidak ada rim:** `_RimStrength` 0? set 1; `_RimPower` 3–5.
- **Shadow salah arah:** cek Normal Vector node memakai space **World**.
- **Restore:** backup lama ada di `Temp/opencode/ToonShader_Obj.shadergraph.bak`.
