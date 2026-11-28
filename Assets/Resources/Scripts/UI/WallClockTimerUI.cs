// WallClockTimerUI.cs — In-game HUD wall clock countdown timer with digital text and optional analog needle.
// Fitur: Format digital MM : SS, rotasi jarum jam, animasi denyut DOTween saat waktu kritis (<30s), unscaled time.
using UnityEngine;
using TMPro;
using DG.Tweening;

public class WallClockTimerUI : MonoBehaviour
{
    [Header("UI Components")]
    [Tooltip("Komponen TextMeshPro untuk menampilkan format MM : SS")]
    [SerializeField] private TextMeshProUGUI _timerText;

    [Tooltip("Transform jarum jam analog (opsional).")]
    [SerializeField] private RectTransform _clockHand;

    [Header("Timer Settings")]
    [Tooltip("Total durasi awal level dalam detik.")]
    [SerializeField] private float _initialDuration = 180f;

    [Tooltip("Batas waktu kritis saat timer mulai berdenyut dan berganti warna.")]
    [SerializeField] private float _criticalThreshold = 30f;

    [Tooltip("Apakah timer langsung berjalan saat game dimulai.")]
    [SerializeField] private bool _autoStart = true;

    [Header("Visual Feedback (Art Direction)")]
    [Tooltip("Warna teks timer normal (Deep Plum #251F44).")]
    [SerializeField] private Color _normalColor = new Color32(0x25, 0x1F, 0x44, 0xFF);

    [Tooltip("Warna teks timer kritis (Critical Red #C94F4F).")]
    [SerializeField] private Color _criticalColor = new Color32(0xC9, 0x4F, 0x4F, 0xFF);

    [Tooltip("Skala pembesaran saat efek denyut waktu kritis.")]
    [SerializeField] private float _pulseScale = 1.15f;

    [Tooltip("Durasi satu siklus denyut.")]
    [SerializeField] private float _pulseDuration = 0.5f;

    private float _currentTimer;
    private bool _isPaused;
    private bool _isWarningActive;
    private Tween _pulseTween;

    public float RemainingTime => _currentTimer;
    public bool IsPaused => _isPaused;

    private void Start()
    {
        _currentTimer = _initialDuration;
        _isPaused = !_autoStart;
        updateDisplay(_currentTimer);
    }

    private void Update()
    {
        if (_isPaused) return;

        if (_currentTimer > 0f)
        {
            _currentTimer -= Time.deltaTime;
            if (_currentTimer < 0f) _currentTimer = 0f;

            updateDisplay(_currentTimer);
        }
    }

    private void OnDisable()
    {
        stopPulseAnimation();
    }

    private void OnDestroy()
    {
        stopPulseAnimation();
    }

    /// <summary>
    /// Mengatur sisa waktu secara langsung (misal disinkronkan dari LevelTimeManager).
    /// </summary>
    public void SetTime(float remainingSeconds, bool isPaused = false)
    {
        _currentTimer = Mathf.Max(0f, remainingSeconds);
        _isPaused = isPaused;
        updateDisplay(_currentTimer);
    }

    /// <summary>
    /// Menghentikan atau melanjutkan jalannya timer.
    /// </summary>
    public void SetPaused(bool paused)
    {
        _isPaused = paused;
    }

    /// <summary>
    /// Mengatur ulang timer ke durasi awal.
    /// </summary>
    public void ResetTimer()
    {
        stopPulseAnimation();
        _currentTimer = _initialDuration;
        _isPaused = !_autoStart;
        updateDisplay(_currentTimer);
    }

    private void updateDisplay(float timeInSeconds)
    {
        int minutes = Mathf.FloorToInt(timeInSeconds / 60f);
        int seconds = Mathf.FloorToInt(timeInSeconds % 60f);

        if (_timerText != null)
        {
            _timerText.text = $"{minutes:00} : {seconds:00}";
        }

        // Putar jarum jam analog (6 derajat per detik) jika ada
        if (_clockHand != null)
        {
            float handAngle = -(timeInSeconds % 60f) * 6f;
            _clockHand.localRotation = Quaternion.Euler(0f, 0f, handAngle);
        }

        // Cek kondisi waktu kritis (<= 30 detik)
        if (timeInSeconds <= _criticalThreshold && timeInSeconds > 0f)
        {
            if (!_isWarningActive)
            {
                startPulseAnimation();
            }
        }
        else if (_isWarningActive)
        {
            stopPulseAnimation();
        }
    }

    private void startPulseAnimation()
    {
        _isWarningActive = true;

        if (_timerText != null)
        {
            _timerText.color = _criticalColor;
        }

        _pulseTween?.Kill();
        _pulseTween = transform.DOScale(_pulseScale, _pulseDuration)
            .SetLoops(-1, LoopType.Yoyo)
            .SetEase(Ease.InOutSine)
            .SetUpdate(true)
            .SetLink(gameObject);
    }

    private void stopPulseAnimation()
    {
        _isWarningActive = false;

        _pulseTween?.Kill();
        _pulseTween = null;

        transform.localScale = Vector3.one;

        if (_timerText != null)
        {
            _timerText.color = _normalColor;
        }
    }
}
