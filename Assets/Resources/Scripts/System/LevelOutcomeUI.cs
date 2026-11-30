// LevelOutcomeUI.cs — Panel hasil Win/Lose (bintang, koin, pesan tamu datang).
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace Gimersia.System
{
    public class LevelOutcomeUI : MonoBehaviour
    {
        [SerializeField] private GameObject _panel;
        [SerializeField] private TextMeshProUGUI _titleText;
        [SerializeField] private TextMeshProUGUI _detailText;

        private void OnEnable()
        {
            LevelOutcomeManager outcome = GetComponent<LevelOutcomeManager>();
            Debug.Log("test");
            if (outcome == null) return;
            outcome.OnLevelWon += HandleWin;
            outcome.OnLevelLost += HandleLose;
            outcome.OnOutcomeText += HandleText;
        }

        private void OnDisable()
        {
            LevelOutcomeManager outcome = GetComponent<LevelOutcomeManager>();
            if (outcome == null) return;
            outcome.OnLevelWon -= HandleWin;
            outcome.OnLevelLost -= HandleLose;
            outcome.OnOutcomeText -= HandleText;
        }

        private void HandleWin(int stars, int coins)
        {
            if (_titleText != null) _titleText.text = "RUMAH RAPI!";
            if (_detailText != null)
                _detailText.text = new string('*', stars) + "\nKoin: " + coins;
            if (_panel != null) _panel.SetActive(true);
        }

        private void HandleLose()
        {
            if (_titleText != null) _titleText.text = "TAMU DATANG!";
            if (_detailText != null) _detailText.text = "Waktu habis — coba lagi.";
            if (_panel != null) _panel.SetActive(true);
        }

        private void HandleText(string message)
        {
            Debug.Log("[LevelOutcome] " + message);
        }
    }
}
