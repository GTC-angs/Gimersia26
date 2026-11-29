# TASK — Throw Aim Visual

## Goal

Pemain tidak lempar ngasal — ada trajectory preview yang akurat.

## User behavior

Garis bidikan (LineRenderer) aktif saat hold G/Numpad2, mengikuti kalkulasi gravitasi & berhenti di tembok.

## Evidence

- Pretelan §1.4 Throw/Pass
- PlayerThrowController.DrawPreview
- Art Direction palet Aqua

## Scope

### In scope

- LineRenderer di-author di player (bukan runtime), warna aqua, material M_AimLine.
- PlayerThrowController._line di-assign di scene; DrawPreview sudah menghitung gravitasi + Linecast ke obstacle.
- Aim hanya tampil saat charge aktif & item tidak Heavy.

### Out of scope

Perubahan di luar file yang tercantum; scene/prefab selain `testing_placement_lvl1_agent`.

## Files expected to change

- `Assets/Script/CCC/PlayerThrowController.cs`
- `Assets/ShaderGraph/M_AimLine.mat`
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

- Jika material pink, cek shader URP Unlit pada M_AimLine.

## Approval gate

- Required: Yes
- Reason: diminta eksplisit user.
- Approval: Approved by User, 2026-11-29.

## Acceptance criteria

- [ ] Hold G → garis muncul dari tangan ke arah bidikan.
- [ ] Garis berakhir tepat di dinding/objek yang menghalangi.
- [ ] Lepas G → garis hilang & barang terlempar sesuai garis.
