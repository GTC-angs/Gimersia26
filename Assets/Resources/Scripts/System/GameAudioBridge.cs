// GameAudioBridge.cs — Menghubungkan event gameplay ke AudioManager.
using UnityEngine;
using data.gameplay;

namespace Gimersia.System
{
    public class GameAudioBridge : MonoBehaviour
    {
        private void OnEnable()
        {
            if (CleaningSystemManager.Instance != null)
                CleaningSystemManager.Instance.OnSpotCleaned += HandleSpotCleaned;
            if (DropZoneManager.Instance != null)
                DropZoneManager.Instance.OnItemSnapped += HandleSnap;
            if (LevelTimeManager.Instance != null)
            {
                LevelTimeManager.Instance.OnCriticalTimeEntered += HandleCritical;
                LevelTimeManager.Instance.OnTimeOut += HandleTimeout;
            }
            if (LevelOutcomeManager.Instance != null)
            {
                LevelOutcomeManager.Instance.OnLevelWon += HandleWin;
                LevelOutcomeManager.Instance.OnLevelLost += HandleLost;
            }

            PlayerStaminaController[] staminas = FindObjectsByType<PlayerStaminaController>(FindObjectsSortMode.None);
            for (int i = 0; i < staminas.Length; i++) staminas[i].OnDashStarted += HandleDash;

            PlayerThrowController[] throws = FindObjectsByType<PlayerThrowController>(FindObjectsSortMode.None);
            for (int i = 0; i < throws.Length; i++) throws[i].Thrown += HandleThrow;

            PlayerCarryController[] carries = FindObjectsByType<PlayerCarryController>(FindObjectsSortMode.None);
            for (int i = 0; i < carries.Length; i++)
            {
                carries[i].OnItemGrabbed += HandleGrab;
                carries[i].OnItemDropped += HandleDrop;
            }

            PlayerCleaner[] cleaners = FindObjectsByType<PlayerCleaner>(FindObjectsSortMode.None);
            for (int i = 0; i < cleaners.Length; i++) cleaners[i].OnSpotCleanedByPlayer += HandleCleanTick;

            MoodChemistrySystem[] moods = FindObjectsByType<MoodChemistrySystem>(FindObjectsSortMode.None);
            for (int i = 0; i < moods.Length; i++)
            {
                moods[i].OnHugExecuted += HandleHug;
                moods[i].OnHighFiveExecuted += HandleHighFive;
            }

            PlayerSlapController[] slaps = FindObjectsByType<PlayerSlapController>(FindObjectsSortMode.None);
            for (int i = 0; i < slaps.Length; i++) slaps[i].OnSlapExecuted += HandleSlap;
        }

        private void HandleSlap() => Audio?.Play(SoundKey.MaleGrunt);

        private void OnDisable()
        {
            if (CleaningSystemManager.Instance != null)
                CleaningSystemManager.Instance.OnSpotCleaned -= HandleSpotCleaned;
            if (DropZoneManager.Instance != null)
                DropZoneManager.Instance.OnItemSnapped -= HandleSnap;
            if (LevelTimeManager.Instance != null)
            {
                LevelTimeManager.Instance.OnCriticalTimeEntered -= HandleCritical;
                LevelTimeManager.Instance.OnTimeOut -= HandleTimeout;
            }
            if (LevelOutcomeManager.Instance != null)
            {
                LevelOutcomeManager.Instance.OnLevelWon -= HandleWin;
                LevelOutcomeManager.Instance.OnLevelLost -= HandleLost;
            }

            PlayerStaminaController[] staminas = FindObjectsByType<PlayerStaminaController>(FindObjectsSortMode.None);
            for (int i = 0; i < staminas.Length; i++) staminas[i].OnDashStarted -= HandleDash;

            PlayerThrowController[] throws = FindObjectsByType<PlayerThrowController>(FindObjectsSortMode.None);
            for (int i = 0; i < throws.Length; i++) throws[i].Thrown -= HandleThrow;

            PlayerCarryController[] carries = FindObjectsByType<PlayerCarryController>(FindObjectsSortMode.None);
            for (int i = 0; i < carries.Length; i++)
            {
                carries[i].OnItemGrabbed -= HandleGrab;
                carries[i].OnItemDropped -= HandleDrop;
            }

            PlayerCleaner[] cleaners = FindObjectsByType<PlayerCleaner>(FindObjectsSortMode.None);
            for (int i = 0; i < cleaners.Length; i++) cleaners[i].OnSpotCleanedByPlayer -= HandleCleanTick;

            MoodChemistrySystem[] moods = FindObjectsByType<MoodChemistrySystem>(FindObjectsSortMode.None);
            for (int i = 0; i < moods.Length; i++)
            {
                moods[i].OnHugExecuted -= HandleHug;
                moods[i].OnHighFiveExecuted -= HandleHighFive;
            }

            PlayerSlapController[] slaps = FindObjectsByType<PlayerSlapController>(FindObjectsSortMode.None);
            for (int i = 0; i < slaps.Length; i++) slaps[i].OnSlapExecuted -= HandleSlap;
        }

        private AudioManager Audio => AudioManager.Instance;

        private void HandleDash() => Audio?.Play(SoundKey.Dash);
        private void HandleThrow() => Audio?.Play(SoundKey.Throw);
        private void HandleGrab() => Audio?.Play(SoundKey.GrabContact);
        private void HandleDrop() => Audio?.Play(SoundKey.Drop);
        private void HandleSnap(Rigidbody item, DropZone zone) => Audio?.Play(SoundKey.Snap);
        private void HandleCleanTick(GrimeLevel level)
        {
            Audio?.Play(level == GrimeLevel.Dust ? SoundKey.Sweep : SoundKey.WetMop);
        }
        private void HandleSpotCleaned(GrimeSpot spot)
        {
            Audio?.Play(spot.Level == GrimeLevel.Dust ? SoundKey.Sweep : SoundKey.WetMop);
        }
        private void HandleHug() => Audio?.Play(SoundKey.Hug);
        private void HandleHighFive() => Audio?.Play(SoundKey.HighFive);

        private void HandleCritical()
        {
            Audio?.PlayMusic(SoundKey.MusicRushCritical);
        }

        private void HandleTimeout()
        {
            Audio?.Play(SoundKey.Doorbell);
            Audio?.PlayMusic(SoundKey.MusicFail);
        }

        private void HandleWin(int stars, int coins)
        {
            Audio?.Play(SoundKey.Win);
            Audio?.PlayMusic(SoundKey.MusicWin);
        }

        private void HandleLost()
        {
            Audio?.Play(SoundKey.Fail);
        }
    }
}
