// CleanlinessMeterUI.cs — In-game HUD cleanliness progress meter with 3-star milestone badges.
// Fitur: Integrasi event CleaningSystemManager, animasi smooth slider DOTween, gradasi warna dinamis, pop scale bintang (70%, 85%, 100%).
using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;

public class CleanlinessMeterUI : MonoBehaviour
{
    [Serializable]
    public class StarBadge
    {
        [Tooltip("Transform ikon bintang untuk animasi pop scale.")]
        [SerializeField] private RectTransform _badgeTransform;

        [Tooltip("Visual / GameObject saat bintang aktif / tercapai.")]
        [SerializeField] private GameObject _activeVisual;

        [Tooltip("Visual / GameObject saat bintang belum tercapai.")]
        [SerializeField] private GameObject _inactiveVisual;

        [Tooltip("Komponen Image bintang (opsional untuk perubahan warna/tint).")]
        [SerializeField] private Image _badgeImage;

        [Tooltip("Warna bintang saat aktif (Default: Star Yellow #FFD166).")]
        [SerializeField] private Color _activeColor = new Color32(0xFF, 0xD1, 0x66, 0xFF);

        [Tooltip("Warna bintang saat inaktif.")]
        [SerializeField] private Color _inactiveColor = new Color32(0x8E, 0x7A, 0x5F, 0x80);

        public RectTransform BadgeTransform => _badgeTransform;
        public GameObject ActiveVisual => _activeVisual;
        public GameObject InactiveVisual => _inactiveVisual;
        public Image BadgeImage => _badgeImage;
        public Color ActiveColor => _activeColor;
        public Color InactiveColor => _inactiveColor;
    }

    [Header("UI Slider Components")]
    [Tooltip("Komponen Slider kebersihan utama.")]
    [SerializeField] private Slider _cleanlinessSlider;

    [Tooltip("Komponen Image fill dari slider untuk gradasi warna dinamis.")]
    [SerializeField] private Image _fillImage;

    [Tooltip("Label teks persentase kebersihan (opsional).")]
    [SerializeField] private TextMeshProUGUI _percentageText;

    [Header("Milestone Badges")]
    [Tooltip("Badge bintang untuk threshold 70%.")]
    [SerializeField] private StarBadge _star70Badge = new StarBadge();

    [Tooltip("Badge bintang untuk threshold 85%.")]
    [SerializeField] private StarBadge _star85Badge = new StarBadge();

    [Tooltip("Badge bintang untuk threshold 100%.")]
    [SerializeField] private StarBadge _star100Badge = new StarBadge();

    [Header("Threshold Settings")]
    [Range(0f, 1f)]
    [SerializeField] private float _thresholdStar1 = 0.70f;

    [Range(0f, 1f)]
    [SerializeField] private float _thresholdStar2 = 0.85f;

    [Range(0f, 1f)]
    [SerializeField] private float _thresholdStar3 = 1.00f;

    [Header("Color Palette (Art Direction)")]
    [Tooltip("0% - 69%: Grime Brown (#8E7A5F)")]
    [SerializeField] private Color _colorGrime = new Color32(0x8E, 0x7A, 0x5F, 0xFF);

    [Tooltip("70% - 84%: Pastel Aqua (#A8D8DF)")]
    [SerializeField] private Color _colorAqua = new Color32(0xA8, 0xD8, 0xDF, 0xFF);

    [Tooltip("85% - 99%: Coral Blush (#E38382)")]
    [SerializeField] private Color _colorCoral = new Color32(0xE3, 0x83, 0x82, 0xFF);

    [Tooltip("100%: Golden Cream (#FFF9F2)")]
    [SerializeField] private Color _colorCream = new Color32(0xFF, 0xF9, 0xF2, 0xFF);

    [Header("Animation Settings")]
    [SerializeField] private float _sliderTweenDuration = 0.3f;
    [SerializeField] private Ease _sliderEase = Ease.OutQuad;
    [SerializeField] private float _colorTweenDuration = 0.3f;
    [SerializeField] private float _starPopScale = 1.4f;
    [SerializeField] private float _starPopDuration = 0.25f;

    [Header("Juice & Feedback (Optional)")]
    [SerializeField] private ParticleSystem _sparkleEffect;
    [SerializeField] private AudioSource _audioSource;
    [SerializeField] private AudioClip _starPopSound;
    [SerializeField] private AudioClip _fullCleanSound;

    private Tween _sliderTween;
    private Tween _colorTween;
    private bool _star1Unlocked;
    private bool _star2Unlocked;
    private bool _star3Unlocked;
    private bool _isSubscribed;

    private void OnEnable()
    {
        subscribeToManager();
        syncWithCurrentManagerRatio(instant: true);
    }

    private void Start()
    {
        if (!_isSubscribed)
        {
            subscribeToManager();
            syncWithCurrentManagerRatio(instant: true);
        }
    }

    private void OnDisable()
    {
        unsubscribeFromManager();
        killAllTweens();
    }

    private void OnDestroy()
    {
        unsubscribeFromManager();
        killAllTweens();
    }

    /// <summary>
    /// Update rasio kebersihan secara manual atau eksternal (0.0f - 1.0f).
    /// </summary>
    public void SetRatio(float ratio01, bool instant = false)
    {
        float clampedRatio = Mathf.Clamp01(ratio01);

        updateSlider(clampedRatio, instant);
        updateFillColor(clampedRatio, instant);
        updatePercentageText(clampedRatio);
        evaluateMilestones(clampedRatio, instant);
    }

    /// <summary>
    /// Reset seluruh status meteran dan bintang ke kondisi 0.
    /// </summary>
    public void ResetMeter()
    {
        _star1Unlocked = false;
        _star2Unlocked = false;
        _star3Unlocked = false;

        resetStarVisual(_star70Badge);
        resetStarVisual(_star85Badge);
        resetStarVisual(_star100Badge);

        SetRatio(0f, instant: true);
    }

    private void subscribeToManager()
    {
        if (_isSubscribed) return;

        if (CleaningSystemManager.Instance != null)
        {
            CleaningSystemManager.Instance.OnCleanlinessRatioChanged += handleCleanlinessChanged;
            _isSubscribed = true;
        }
    }

    private void unsubscribeFromManager()
    {
        if (!_isSubscribed) return;

        if (CleaningSystemManager.Instance != null)
        {
            CleaningSystemManager.Instance.OnCleanlinessRatioChanged -= handleCleanlinessChanged;
        }
        _isSubscribed = false;
    }

    private void syncWithCurrentManagerRatio(bool instant)
    {
        if (CleaningSystemManager.Instance != null)
        {
            SetRatio(CleaningSystemManager.Instance.CleanlinessRatio, instant);
        }
        else
        {
            SetRatio(0f, instant);
        }
    }

    private void handleCleanlinessChanged(float ratio01)
    {
        SetRatio(ratio01, instant: false);
    }

    private void updateSlider(float ratio, bool instant)
    {
        if (_cleanlinessSlider == null) return;

        _sliderTween?.Kill();

        if (instant)
        {
            _cleanlinessSlider.value = ratio;
        }
        else
        {
            _sliderTween = _cleanlinessSlider.DOValue(ratio, _sliderTweenDuration)
                .SetEase(_sliderEase)
                .SetLink(gameObject);
        }
    }

    private void updateFillColor(float ratio, bool instant)
    {
        if (_fillImage == null) return;

        Color targetColor = determineColorForRatio(ratio);
        _colorTween?.Kill();

        if (instant)
        {
            _fillImage.color = targetColor;
        }
        else
        {
            _colorTween = _fillImage.DOColor(targetColor, _colorTweenDuration)
                .SetLink(gameObject);
        }
    }

    private Color determineColorForRatio(float ratio)
    {
        if (ratio >= _thresholdStar3 - 1e-4f) return _colorCream;
        if (ratio >= _thresholdStar2 - 1e-4f) return _colorCoral;
        if (ratio >= _thresholdStar1 - 1e-4f) return _colorAqua;
        return _colorGrime;
    }

    private void updatePercentageText(float ratio)
    {
        if (_percentageText == null) return;
        _percentageText.text = $"{Mathf.RoundToInt(ratio * 100f)}%";
    }

    private void evaluateMilestones(float ratio, bool instant)
    {
        // Milestone Bintang 1 (70%)
        if (ratio >= _thresholdStar1 - 1e-4f)
        {
            if (!_star1Unlocked)
            {
                _star1Unlocked = true;
                triggerStarPop(_star70Badge, instant);
            }
        }
        else if (_star1Unlocked)
        {
            _star1Unlocked = false;
            resetStarVisual(_star70Badge);
        }

        // Milestone Bintang 2 (85%)
        if (ratio >= _thresholdStar2 - 1e-4f)
        {
            if (!_star2Unlocked)
            {
                _star2Unlocked = true;
                triggerStarPop(_star85Badge, instant);
            }
        }
        else if (_star2Unlocked)
        {
            _star2Unlocked = false;
            resetStarVisual(_star85Badge);
        }

        // Milestone Bintang 3 (100%)
        if (ratio >= _thresholdStar3 - 1e-4f)
        {
            if (!_star3Unlocked)
            {
                _star3Unlocked = true;
                triggerStarPop(_star100Badge, instant);
                triggerFullCleanJuice(instant);
            }
        }
        else if (_star3Unlocked)
        {
            _star3Unlocked = false;
            resetStarVisual(_star100Badge);
        }
    }

    private void triggerStarPop(StarBadge badge, bool instant)
    {
        if (badge == null) return;

        if (badge.ActiveVisual != null) badge.ActiveVisual.SetActive(true);
        if (badge.InactiveVisual != null) badge.InactiveVisual.SetActive(false);
        if (badge.BadgeImage != null) badge.BadgeImage.color = badge.ActiveColor;

        if (!instant)
        {
            if (badge.BadgeTransform != null)
            {
                badge.BadgeTransform.DOKill();
                badge.BadgeTransform.localScale = Vector3.one;

                float halfDuration = Mathf.Max(0.05f, _starPopDuration * 0.5f);
                badge.BadgeTransform.DOScale(_starPopScale, halfDuration)
                    .SetEase(Ease.OutBack)
                    .SetLink(badge.BadgeTransform.gameObject)
                    .OnComplete(() =>
                    {
                        if (badge.BadgeTransform != null)
                        {
                            badge.BadgeTransform.DOScale(1f, halfDuration)
                                .SetEase(Ease.InQuad)
                                .SetLink(badge.BadgeTransform.gameObject);
                        }
                    });
            }

            playAudioClip(_starPopSound);
        }
        else
        {
            if (badge.BadgeTransform != null)
            {
                badge.BadgeTransform.DOKill();
                badge.BadgeTransform.localScale = Vector3.one;
            }
        }
    }

    private void resetStarVisual(StarBadge badge)
    {
        if (badge == null) return;

        if (badge.ActiveVisual != null) badge.ActiveVisual.SetActive(false);
        if (badge.InactiveVisual != null) badge.InactiveVisual.SetActive(true);
        if (badge.BadgeImage != null) badge.BadgeImage.color = badge.InactiveColor;

        if (badge.BadgeTransform != null)
        {
            badge.BadgeTransform.DOKill();
            badge.BadgeTransform.localScale = Vector3.one;
        }
    }

    private void triggerFullCleanJuice(bool instant)
    {
        if (instant) return;

        if (_sparkleEffect != null)
        {
            _sparkleEffect.Play();
        }

        playAudioClip(_fullCleanSound != null ? _fullCleanSound : _starPopSound);
    }

    private void playAudioClip(AudioClip clip)
    {
        if (_audioSource != null && clip != null)
        {
            _audioSource.PlayOneShot(clip);
        }
    }

    private void killAllTweens()
    {
        _sliderTween?.Kill();
        _colorTween?.Kill();

        if (_star70Badge?.BadgeTransform != null) _star70Badge.BadgeTransform.DOKill();
        if (_star85Badge?.BadgeTransform != null) _star85Badge.BadgeTransform.DOKill();
        if (_star100Badge?.BadgeTransform != null) _star100Badge.BadgeTransform.DOKill();
    }
}
