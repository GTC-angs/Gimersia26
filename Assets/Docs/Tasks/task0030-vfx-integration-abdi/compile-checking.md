# Compile Checking & Manual Test — TASK-0030

## Prasyarat

- Scene `testing_placement_lvl1_agent` terbuka; backup: `Temp/opencode/testing_placement_lvl1_agent.before-vfx.unity`.
- Prefab VFX ada di `Assets/Resources/Prefab/Vfx/Prefab/`.

## Langkah tes

1. Play, cek Inspector `VFXManager.LoadedPrefabCount` = 6.
2. Dash (Space di udara) → MovementDust.
3. Sapu noda debu → DustNyapu; pel noda basah → BubbleBlupBlup.
4. Letakkan barang → PlacementDust; snap ke drop-zone → DropSnap + ClingCling.
5. Menang → ClingCling di depan kamera.
6. Cek Console tidak ada error.

## Output yang diharapkan

- VFX muncul tepat pada event, tidak error.

## Jika gagal

- `LoadedPrefabCount` < 6 → cek path Resources & nama prefab masih dikenali di `Classify()`.
- VFX tidak muncul → cek `GameVfxBridge` aktif di Managers & event source aktif.
- Partikel macet → cek durasi di prefab; naive fallback 1.5 s.
- Compile: `dotnet build Assembly-CSharp.csproj --no-restore`.
