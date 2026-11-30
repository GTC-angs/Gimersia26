// LevelOutcomeManager.cs — Win when ruangan bersih & semua furnitur tertata sebelum waktu habis.
// Lose (soft) saat timer 00:00 -> tamu datang. Hitung bintang & koin sesuai GDD §15.9.
using System;
using UnityEngine;

namespace Gimersia.System
{
    public class LevelOutcomeManager : MonoBehaviour
    {
        public static LevelOutcomeManager Instance { get; private set; }

        [Header("Win Rules")]
        [SerializeField, Range(0f, 1f)] private float _cleanlinessWinThreshold = 0.999f;
        [SerializeField] private bool _requireAllDropZones = true;

        public event Action<int, int> OnLevelWon;   // stars, coins
        public event Action OnLevelLost;            // timeout (tamu datang)
        public event Action<string> OnOutcomeText;  // teks ringkas untuk UI/debug

        private bool _finished;
        private float _cleanliness;
        private int _stars;
        private int _coins;

        public bool IsFinished => _finished;
        public int Stars => _stars;
        public int Coins => _coins;
        public float Cleanliness => _cleanliness;

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(this); return; }
            Instance = this;
        }

        private void OnEnable()
        {
            if (CleaningSystemManager.Instance != null)
                CleaningSystemManager.Instance.OnCleanlinessRatioChanged += HandleCleanliness;
            if (DropZoneManager.Instance != null)
                DropZoneManager.Instance.OnItemSnapped += HandleSnap;
            if (LevelTimeManager.Instance != null)
            {
                LevelTimeManager.Instance.OnTimeOut += HandleTimeout;
                LevelTimeManager.Instance.OnTimeUpdated += HandleTimeUpdated;
            }
        }

        private void OnDisable()
        {
            if (CleaningSystemManager.Instance != null)
                CleaningSystemManager.Instance.OnCleanlinessRatioChanged -= HandleCleanliness;
            if (DropZoneManager.Instance != null)
                DropZoneManager.Instance.OnItemSnapped -= HandleSnap;
            if (LevelTimeManager.Instance != null)
            {
                LevelTimeManager.Instance.OnTimeOut -= HandleTimeout;
                LevelTimeManager.Instance.OnTimeUpdated -= HandleTimeUpdated;
            }
        }

        private void Start()
        {
            if (CleaningSystemManager.Instance != null)
                _cleanliness = CleaningSystemManager.Instance.CleanlinessRatio;
        }

        private void HandleCleanliness(float ratio)
        {
            _cleanliness = ratio;
            EvaluateWin();
        }

        private void HandleSnap(Rigidbody item, DropZone zone)
        {
            EvaluateWin();
        }

        private void HandleTimeUpdated(float remaining, float total)
        {
            EvaluateWin();
        }

        private void HandleTimeout()
        {
            if (_finished) return;
            _finished = true;
            _stars = 0;
            _coins = 0;
            OnOutcomeText?.Invoke("Waktu habis! Tamu sudah di depan pintu.");
            OnLevelLost?.Invoke();
        }

        private void EvaluateWin()
        {
            if (_finished) return;
            if (_cleanliness < _cleanlinessWinThreshold) return;
            if (_requireAllDropZones && DropZoneManager.Instance != null && !DropZoneManager.Instance.AllZonesOccupied)
                return;

            _finished = true;

            LevelTimeManager time = LevelTimeManager.Instance;
            float timeRatio = time != null && time.TotalDuration > 0f
                ? Mathf.Clamp01(time.RemainingTime / time.TotalDuration)
                : 0f;
            float mood = AverageMood();

            _stars = ComputeStars(timeRatio, mood);
            _coins = 50 + (25 * _stars) + Mathf.RoundToInt(mood / 100f * 30f);
            if (BothPartnersHappy()) _coins += 10;

            string message = $"Rumah rapi! Bintang {_stars}, koin {_coins}.";
            OnOutcomeText?.Invoke(message);
            OnLevelWon?.Invoke(_stars, _coins);

            time?.StopTimer();
        }

        private int ComputeStars(float timeRatio, float mood)
        {
            if (_cleanliness >= 0.999f && timeRatio >= 0.3f && mood >= 70f) return 3;
            if (_cleanliness >= 0.85f && timeRatio >= 0.1f && mood >= 50f) return 2;
            return 1;
        }

        private float AverageMood()
        {
            MoodChemistrySystem[] moods = FindObjectsByType<MoodChemistrySystem>(FindObjectsSortMode.None);
            if (moods.Length == 0) return 60f;
            float sum = 0f;
            for (int i = 0; i < moods.Length; i++) sum += moods[i].CurrentMood;
            return sum / moods.Length;
        }

        private static bool BothPartnersHappy()
        {
            MoodChemistrySystem[] moods = FindObjectsByType<MoodChemistrySystem>(FindObjectsSortMode.None);
            if (moods.Length < 2) return false;
            return moods[0].CurrentMood >= 80f && moods[1].CurrentMood >= 80f;
        }
    }
}
