# TASK-0029 — Audio Manager & Event Wiring

## Goal

Semua file audio dari teman (di `Assets/Resources/Audio/...`) ter-load otomatis, dipetakan ke `SoundKey`, dan dipanggil dari event gameplay tanpadrag manual di Inspector.

## User behavior

- BGM peaceful saat level mulai; berubah ke `rush_1_30dtk` saat sisa 30 detik; win/fail music saat hasil.
- SFX: dash, grab, drop, snap, sweep, wet mop, throw, hug, high-five, slap, footsteps, doorbell, win/fail.

## Evidence

- Code/asset: `Assets/Resources/Audio/sound gimersia 2026-.../` (wav), `AudioMixerProject.mixer`
- Technical design: `GDD.md` §9 (Audio & Juice), `VFX List.md`, `Pretelan` §3.3
- Current gap: file audio ada tetapi belum ada manager/pemetaan/event.

## Scope

### In scope

- `AudioManager.cs`: singleton, `Resources.LoadAll<AudioClip>("Audio")`, klasifikasi nama → `SoundKey`, pool 4 AudioSource SFX + 1 BGM, volume.
- Event pada `PlayerStaminaController`, `PlayerThrowController`, `PlayerCarryController`, `PlayerCleaner`, `PlayerSlapController`, `LevelOutcomeManager`.
- `GameAudioBridge.cs` subscribe semua event → `AudioManager.Play/PlayMusic`.
- `PlayerFootstepAudio.cs`: footstep tile/wood saat jalan di ground.
- Komponen dipasang di `Managers` (AudioManager + Bridge) dan P1/P2 (Footstep).

### Out of scope

- AudioMixer parameter routing (mixer ada, belum dipakai), UI settings volume slider, voice acting baru.

## Files expected to change

- `Assets/Resources/Scripts/System/AudioManager.cs` + `.meta` (baru)
- `Assets/Resources/Scripts/System/GameAudioBridge.cs` + `.meta` (baru)
- `Assets/Resources/Scripts/System/PlayerFootstepAudio.cs` + `.meta` (baru)
- Script dengan event aditif: PlayerStaminaController, PlayerThrowController, PlayerCarryController, PlayerCleaner, PlayerSlapController, LevelOutcomeManager
- `Assets/Scenes/testing_placement_lvl1_agent.unity`, `Assembly-CSharp.csproj`
- `Assets/Docs/Tasks/task0029-audio-manager-abdi/*`

## Interfaces and state

- Public API: `AudioManager.Instance`, `Play(SoundKey)`, `PlayMusic(SoundKey)`, `SetVolumes(...)`.
- Runtime state: pool source & clip variants.
- Save/load: none.
- Scene impact: 3 komponen baru.

## Invariants

- Tanpa aset audio AI baru — hanya memakai file dari teman.
- Hanya scene `_agent` yang diubah; `.meta` existing utuh.
- Compile 0 error, YAML valid.

## Risks

- `Resources.LoadAll` memuat semua wav (banyak); loading awal bisa sedikit berat.
- Klasifikasi berdasarkan nama file: jika teman mengganti nama, mapping perlu update di `Classify()`.
- Footstep wood deteksi dari nama collider — fallback tile.

## Approval gate

- Required: Yes — diminta user eksplisit.
- Approval: Approved by User, 2026-11-29.

## Acceptance criteria

- [ ] Console tidak ada warning "clip not found" untuk event utama.
- [ ] BGM berubah saat 30 detik & saat win/lose.
- [ ] SFX terdengar saat dash/grab/snap/clean/throw/emote/footstep.
