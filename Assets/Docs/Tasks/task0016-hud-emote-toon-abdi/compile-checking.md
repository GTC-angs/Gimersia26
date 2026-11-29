# Compile Checking & Manual Test — TASK-0016

## Goal

Verifikasi emote input, timer HUD, dan fullscreen toon di Editor.

## Prasyarat

- Scene `testing_placement_lvl1_agent` terbuka; backup: `Temp/opencode/testing_placement_lvl1_agent.before-features4.unity`.
- PC_Renderer aktif (PC_RPAsset) & FullScreenPassRendererFeature dengan `Shader Graphs_ToonShader_Fullscreen` aktif.
- Console terbuka.

## Langkah tes

1. Play. Lihat `03 : 00` di tengah atas. Setelah < 30 s, teks berubah merah & berdenyut.
2. P1 dekat P2. Tahan `Q`, tekan `D` sekali → pilih HighFive, lepas `Q` → mood keduanya +25 (cek Inspector `MoodChemistrySystem.CurrentMood`).
3. Ulangi dengan `A` → Hug (+50), atau `Q` saja → Hug default.
4. P2: tahan `Numpad .`, `Numpad2` → HighFive, lepas.
5. Perhatikan layar: gradasi warna lebih tegas (Steps 6) dibanding sebelumnya.
6. Cek Console tidak ada error `PartnerEmoteController`/`WallClockTimerUI`/shader.

## Output yang diharapkan

- Emote menaikkan mood & (jika VFX diisi) partikel muncul.
- Timer tampil & merah saat kritis.
- Toon terlihat lebih jelas.

## Jika gagal

- **Emote tidak jalan:** cek `PartnerEmoteController` aktif di player, `MoodChemistrySystem` ada, jarak pasangan < 2 m, cooldown hug/high-five belum aktif.
- **Timer kosong:** cek `HUD_Timer > TMP Text` `_timerText` tidak null & font asset `LiberationSans SDF` terbaca.
- **Toon tidak berubah:** cek material `Shader Graphs_ToonShader_Fullscreen` di `PC_Renderer.asset`, Injection Point `AfterRenderingPostProcessing`, `fetchColorBuffer = 1`, `_Intensity` > 0.
- **Scene gagal load:** restore backup di atas.
