# Compile Checking & Manual Test — TASK-0029

## Prasyarat

- Scene `testing_placement_lvl1_agent` terbuka; backup: `Temp/opencode/testing_placement_lvl1_agent.before-audio.unity`.
- Folder `Assets/Resources/Audio/sound gimersia 2026-20261129T100451Z-1-001/` masih utuh.

## Langkah tes

1. Play. Dengar BGM peaceful.
2. Dash (Space/Numpad0 di udara) → SFX dash.
3. Ambil barang → grab contact; drop → drop; snap ke drop zone → snap.
4. Bersihkan debu → sweep; noda basah → wet mop.
5. Lempar dengan G/Numpad2 → throw.
6. Emote hug/high-five → SFX sesuai; slap → grunts.
7. Saat timer <30 detik → BGM rush_...30dtk; timeout → doorbell + fail music.
8. Menang → win SFX + win music.

## Output yang diharapkan

Semua SFX terdengar, tidak ada error Console.

## Jika gagal

- Cek `AudioManager.Instance.LoadedClipCount` di Inspector (harus > 0).
- Jika 0, cek path folder masih di dalam `Assets/Resources/Audio` & file wav ter-import sebagai AudioClip.
- Jika SFX tertentu hilang, cek `Classify()` cocok dengan nama file.
- Compile: `dotnet build Assembly-CSharp.csproj --no-restore`.
