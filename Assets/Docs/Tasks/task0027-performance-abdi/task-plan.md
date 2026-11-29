# TASK — Performance Saving Setup

## Goal

Stabil 60 FPS di PC dengan split-screen tanpa mengorbankan cel shading.

## User behavior

Turunkan beban shadow/light URP, matikan SSAO, target 60 FPS & occlusion hint.

## Evidence

- Art Direction.md §15 (budget 60 FPS)
- GDD §10.4 Implementation
- Agentrule performa

## Scope

### In scope

- PC_RPAsset: shadowmap 2048→1024, shadow distance 50→35, cascade 4→2, additional lights 4→2, additional shadows/cookies off.
- PC_Renderer: SSAO renderer feature dinonaktifkan.
- PerformanceBootstrap di Managers: targetFrameRate 60, vSync 0, sleepTimeout NeverSleep, allowOcclusionWhenDynamic=true.
- OcclusionCullingSettings: smallestOccluder 5→2, smallestHole 0.25→0.15 (perlu bake manual di Editor).

### Out of scope

Perubahan di luar file yang tercantum; scene/prefab selain `testing_placement_lvl1_agent`.

## Files expected to change

- `Assets/Settings/PC_RPAsset.asset`
- `Assets/Settings/PC_Renderer.asset`
- `Assets/Resources/Scripts/System/PerformanceBootstrap.cs`
- `Assets/Scenes/testing_placement_lvl1_agent.unity`

## Interfaces and state

- Public API/type changes: sesuai perubahan script pada task ini.
- Runtime state changes: status tool/wheel/kaca/aim/performance.
- Save/load impact: none.
- Scene/Inspector impact: komponen & referensi baru di scene `_agent`.

## Invariants

- Hanya scene `_agent` & aset yang disebut yang diubah; `.meta` existing tidak disentuh.
- Strictly NO AI-generated assets.
- Compile bersih, YAML valid, `SceneRoots` tetap blok terakhir.

## Risks

- Occlusion culling butuh bake manual: Window > Rendering > Occlusion Culling > Bake.
- Menurunkan shadow cascade bisa mengurangi kualitas bayangan jauh.

## Approval gate

- Required: Yes
- Reason: diminta eksplisit user.
- Approval: Approved by User, 2026-11-29.

## Acceptance criteria

- [ ] Game berjalan 60 FPS di Editor/build.
- [ ] Tidak ada SSAO aktif di PC_Renderer.
- [ ] Compile 0 error & scene valid.
