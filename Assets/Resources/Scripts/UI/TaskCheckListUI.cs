// TaskCheckListUI.cs — In-game room mission task checklist display on HUD.
// Fitur: Menampilkan daftar tugas ruangan, status checkbox [ ], dan strikethrough/fade saat tugas selesai [✔].
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class TaskCheckListUI : MonoBehaviour
{
    [Serializable]
    public class TaskRow
    {
        [Tooltip("Root GameObject dari baris tugas ini.")]
        [SerializeField] private GameObject _rowRoot;

        [Tooltip("Komponen TextMeshPro untuk menampilkan deskripsi tugas.")]
        [SerializeField] private TextMeshProUGUI _taskText;

        [Tooltip("Komponen Image untuk ikon centang.")]
        [SerializeField] private Image _checkIcon;

        [Tooltip("Sprite untuk kondisi tugas belum selesai.")]
        [SerializeField] private Sprite _uncheckedSprite;

        [Tooltip("Sprite untuk kondisi tugas selesai.")]
        [SerializeField] private Sprite _checkedSprite;

        private string _originalDescription = "";

        public void SetTask(string text, bool isDone)
        {
            if (_rowRoot != null) _rowRoot.SetActive(true);

            if (!string.IsNullOrEmpty(text))
            {
                _originalDescription = text;
            }

            string displayText = string.IsNullOrEmpty(_originalDescription) ? text : _originalDescription;

            if (_taskText != null)
            {
                _taskText.text = isDone ? $"<s>{displayText}</s>" : displayText;
                _taskText.alpha = isDone ? 0.6f : 1.0f;
            }

            if (_checkIcon != null)
            {
                if (_checkedSprite != null && _uncheckedSprite != null)
                {
                    _checkIcon.sprite = isDone ? _checkedSprite : _uncheckedSprite;
                }
                else
                {
                    _checkIcon.enabled = isDone;
                }
            }
        }

        public void SetDone(bool isDone)
        {
            SetTask(_originalDescription, isDone);
        }

        public void SetActive(bool active)
        {
            if (_rowRoot != null) _rowRoot.SetActive(active);
        }
    }

    [Header("Task Rows")]
    [Tooltip("Daftar baris checklist tugas ruangan.")]
    [SerializeField] private List<TaskRow> _taskRows = new List<TaskRow>();

    [Header("Audio Feedback (Optional)")]
    [SerializeField] private AudioSource _audioSource;
    [SerializeField] private AudioClip _taskCompleteSound;

    /// <summary>
    /// Memperbarui isi dan status tugas pada indeks tertentu.
    /// </summary>
    public void UpdateTask(int index, string taskDescription, bool isDone)
    {
        if (index < 0 || index >= _taskRows.Count) return;

        _taskRows[index].SetTask(taskDescription, isDone);

        if (isDone && _audioSource != null && _taskCompleteSound != null)
        {
            _audioSource.PlayOneShot(_taskCompleteSound);
        }
    }

    /// <summary>
    /// Mengatur status selesai pada indeks tertentu.
    /// </summary>
    public void SetTaskDone(int index, bool isDone)
    {
        if (index < 0 || index >= _taskRows.Count) return;

        _taskRows[index].SetDone(isDone);

        if (isDone && _audioSource != null && _taskCompleteSound != null)
        {
            _audioSource.PlayOneShot(_taskCompleteSound);
        }
    }

    /// <summary>
    /// Menyembunyikan seluruh baris tugas.
    /// </summary>
    public void ClearAllTasks()
    {
        for (int i = 0; i < _taskRows.Count; i++)
        {
            _taskRows[i].SetActive(false);
        }
    }
}
