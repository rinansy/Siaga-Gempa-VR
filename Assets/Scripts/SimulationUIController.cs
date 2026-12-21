using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace SiagaGempaVR
{
    /// <summary>
    /// Interaksi 4: Memilih menu di VR (MULAI, Pilih Skala Gempa, ULANGI)
    /// serta mengatur Panel Briefing, Peringatan Gempa HUD, dan Papan Evaluasi Skor.
    /// </summary>
    public class SimulationUIController : MonoBehaviour
    {
        [Header("Referensi Manager")]
        [SerializeField] private EvacuationManager evacuationManager;
        [SerializeField] private EarthquakeSimulator earthquakeSimulator;
        [SerializeField] private float delayBeforeQuakeSeconds = 2f;

        [Header("Panel UI")]
        [SerializeField] private GameObject briefingPanel;
        [SerializeField] private GameObject quakeWarningPanel;
        [SerializeField] private GameObject scoreboardPanel;

        [Header("Teks Menu & Evaluasi")]
        [SerializeField] private TMP_Text difficultyText;
        [SerializeField] private TMP_Text scoreText;
        [SerializeField] private TMP_Text timeText;

        private int difficultyIndex = 1; // 0 = Ringan, 1 = Sedang, 2 = Kuat
        private readonly string[] difficultyLabels = { "Skala: Ringan (4.5 SR)", "Skala: Sedang (6.0 SR)", "Skala: Kuat (7.2 SR)" };
        private readonly float[] difficultyIntensities = { 1.4f, 2.5f, 4.2f };

        private void Start()
        {
            // Pastikan semua World Space Canvas terhubung ke Main Camera milik XR Origin agar ray VR & klik UI selalu responsif
            Camera xrCam = Camera.main;
            if (xrCam != null)
            {
                foreach (Canvas c in FindObjectsByType<Canvas>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                {
                    if (c.renderMode == RenderMode.WorldSpace && c.worldCamera == null)
                    {
                        c.worldCamera = xrCam;
                    }
                }
            }

            if (briefingPanel != null) briefingPanel.SetActive(true);
            if (quakeWarningPanel != null) quakeWarningPanel.SetActive(false);
            if (scoreboardPanel != null) scoreboardPanel.SetActive(false);
            ApplyDifficulty();

            if (evacuationManager != null)
            {
                evacuationManager.onSimulationCompleted.AddListener(ShowScoreboard);
            }
        }

        public void OnCycleDifficultyClicked()
        {
            difficultyIndex = (difficultyIndex + 1) % difficultyLabels.Length;
            ApplyDifficulty();
        }

        private void ApplyDifficulty()
        {
            if (difficultyText != null)
            {
                difficultyText.text = difficultyLabels[difficultyIndex];
            }
            if (earthquakeSimulator != null)
            {
                earthquakeSimulator.SetQuakeIntensity(difficultyIntensities[difficultyIndex]);
            }
        }

        public void OnStartButtonClicked()
        {
            if (briefingPanel != null) briefingPanel.SetActive(false);
            if (evacuationManager != null)
            {
                evacuationManager.StartSimulation();
                StartCoroutine(TriggerQuakeAfterPrep());
            }
        }

        private IEnumerator TriggerQuakeAfterPrep()
        {
            yield return new WaitForSeconds(delayBeforeQuakeSeconds);
            evacuationManager.BeginQuakePhase();
        }

        private void ShowScoreboard(int finalScore, float elapsedSeconds)
        {
            if (scoreboardPanel != null) scoreboardPanel.SetActive(true);
            if (scoreText != null) scoreText.text = $"Skor: {finalScore} / 100";

            if (timeText != null)
            {
                int mins = Mathf.FloorToInt(elapsedSeconds / 60f);
                int secs = Mathf.FloorToInt(elapsedSeconds % 60f);
                timeText.text = $"Waktu: {mins:00}:{secs:00}";
            }
        }

        public void OnRestartButtonClicked()
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
}
