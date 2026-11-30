// GameVfxBridge.cs — Menghubungkan event gameplay ke VFXManager.
using System;
using System.Collections.Generic;
using UnityEngine;
using data.gameplay;

namespace Gimersia.System
{
    public class GameVfxBridge : MonoBehaviour
    {
        private readonly List<Action> _unsubscribers = new List<Action>();

        private void OnEnable()
        {
            _unsubscribers.Clear();

            PlayerStaminaController[] staminas = FindObjectsByType<PlayerStaminaController>(FindObjectsSortMode.None);
            for (int i = 0; i < staminas.Length; i++)
            {
                PlayerStaminaController p = staminas[i];
                Action h = () => Spawn(VfxKey.MovementDust, p.transform.position + Vector3.up * 0.15f);
                p.OnDashStarted += h;
                _unsubscribers.Add(() => p.OnDashStarted -= h);
            }

            PlayerCleaner[] cleaners = FindObjectsByType<PlayerCleaner>(FindObjectsSortMode.None);
            for (int i = 0; i < cleaners.Length; i++)
            {
                PlayerCleaner c = cleaners[i];
                Action<GrimeLevel> h = level => Spawn(
                    level == GrimeLevel.Dust ? VfxKey.DustNyapu : VfxKey.BubbleBlupBlup,
                    c.CleanPoint);
                c.OnSpotCleanedByPlayer += h;
                _unsubscribers.Add(() => c.OnSpotCleanedByPlayer -= h);
            }

            PlayerCarryController[] carries = FindObjectsByType<PlayerCarryController>(FindObjectsSortMode.None);
            for (int i = 0; i < carries.Length; i++)
            {
                PlayerCarryController c = carries[i];
                Action h = () => Spawn(VfxKey.PlacementDust, c.transform.position + Vector3.up * 0.2f);
                c.OnItemDropped += h;
                _unsubscribers.Add(() => c.OnItemDropped -= h);
            }

            if (DropZoneManager.Instance != null)
                DropZoneManager.Instance.OnItemSnapped += HandleSnap;

            if (LevelOutcomeManager.Instance != null)
                LevelOutcomeManager.Instance.OnLevelWon += HandleWin;
        }

        private void OnDisable()
        {
            for (int i = 0; i < _unsubscribers.Count; i++) _unsubscribers[i]?.Invoke();
            _unsubscribers.Clear();

            if (DropZoneManager.Instance != null)
                DropZoneManager.Instance.OnItemSnapped -= HandleSnap;
            if (LevelOutcomeManager.Instance != null)
                LevelOutcomeManager.Instance.OnLevelWon -= HandleWin;
        }

        private static void Spawn(VfxKey key, Vector3 position)
        {
            VFXManager.Instance?.Play(key, position, Quaternion.identity);
        }

        private void HandleSnap(Rigidbody item, DropZone zone)
        {
            Spawn(VfxKey.DropSnap, zone.SnapPosition);
            Spawn(VfxKey.ClingCling, zone.SnapPosition + Vector3.up * 0.2f);
            Spawn(VfxKey.PlacementDust, zone.SnapPosition);
        }

        private void HandleWin(int stars, int coins)
        {
            Camera cam = Camera.main;
            if (cam != null)
                Spawn(VfxKey.ClingCling, cam.transform.position + cam.transform.forward * 3f);
        }
    }
}
