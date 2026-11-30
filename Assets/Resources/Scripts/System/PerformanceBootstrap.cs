// PerformanceBootstrap.cs — Setting runtime ringan untuk target 60 FPS (PC, split-screen).
// Fitur: targetFrameRate, vSync, sleep timeout, dynamic occlusion hint untuk renderer.
using UnityEngine;

namespace Gimersia.System
{
    public class PerformanceBootstrap : MonoBehaviour
    {
        [SerializeField] private int _targetFrameRate = 60;
        [SerializeField] private bool _disableVSync = true;
        [SerializeField] private bool _dynamicOcclusion = true;

        private void Awake()
        {
            Application.targetFrameRate = _targetFrameRate;
            Screen.sleepTimeout = SleepTimeout.NeverSleep;
            if (_disableVSync) QualitySettings.vSyncCount = 0;

            if (_dynamicOcclusion)
            {
                Renderer[] renderers = FindObjectsByType<Renderer>(FindObjectsInactive.Include, FindObjectsSortMode.None);
                for (int i = 0; i < renderers.Length; i++)
                    renderers[i].allowOcclusionWhenDynamic = true;
            }
        }
    }
}
