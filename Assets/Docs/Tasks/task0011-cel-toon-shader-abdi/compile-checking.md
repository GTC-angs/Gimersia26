# Compile Checking & Manual Setup — TASK-0011 (Cel Shading Toon)

## Goal

Memverifikasi `ToonShader_Cel` dan langkah setup material di scene.

## Prasyarat

- Unity 6000.1.7f1, project compile bersih.
- Scene dengan **Directional Light** (shadows aktif, Shadow Type = Soft/Hard) dan objek test (capsule/sphere/karakter).

## Langkah tes

1. Di Project window, file `Assets/ShaderGraph/ToonShader_Cel.shadergraph` — double-klik, graph terbuka tanpa error Console.
2. Buat material: `Create > Material` → Shader = `Shader Graphs/ToonShader_Cel`.
3. Assign material ke objek test.
4. Di material:
   - `_BaseColor` (default cream #FFF9F2)
   - `_ShadowTint` (default deep plum #4A4368)
   - `_ShadowThreshold` 0.5, `_Softness` 0.08
5. Lihat objek dari sisi lit vs shadow:
   - Transisi harus **step** (hard edge), bukan gradient.
   - Area shadow berwarna `_ShadowTint`.
6. Putar kamera/light → rim emas muncul di tepi (Fresnel). Atur `_RimPower` (lebih besar = pinggir lebih tipis) dan `_RimStrength`.
7. Nonaktifkan main light / set `_ShadowTint` ke merah → pastikan shadow area berubah sesuai.

## Output yang diharapkan

- 2-band lighting (lit/shadow) di semua permukaan.
- Rim glow di silhouette edge.
- Tidak ada error compile di Console; preview shader graph menampilkan karakter 3D (bukan quad).

## Jika gagal

- **Graph blank/error saat dibuka:** buat ulang manual node per node (daftar & koneksi di `task-plan.md`):
  `Position (World) → Custom Function ToonRamp.PositionWS`; `Normal Vector (World) → ToonRamp.NormalWS + Fresnel.Normal`;
  `ToonRamp.Ramp → Lerp.T`; `ShadowTint → Lerp.A`; `Color (white) → Lerp.B`; `BaseColor × Lerp.Out → BaseColor block`;
  `Fresnel(Power=_RimPower) × RimColor × RimStrength → Emission block`.
- **Compile error "GetMainLight not found":** pastikan target = URP Lit (bukan Unlit/Fullscreen); cek Graph Settings target.
- **Shadow tidak berubah:** `_ShadowThreshold` di luar 0..1? Pastikan directional light menerangi objek (bukan hanya ambient).
- **Rim selalu nyala penuh:** `_RimPower` terlalu kecil; set 3–5.
- **Puddle of black:** cek `_ShadowTint` bukan (0,0,0); ambient light memengaruhi base.
