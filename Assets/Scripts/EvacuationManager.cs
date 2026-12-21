using UnityEngine;
using UnityEngine.Events;

namespace SiagaGempaVR
{
    /// <summary>
    /// Mengelola alur simulasi SiagaGempa VR (7 langkah misi lengkap termasuk membangunkan Ibu di kamar),
    /// menghitung skor keselamatan (total 100), serta mencatat waktu evakuasi ke Titik Kumpul.
    /// </summary>
    public class EvacuationManager : MonoBehaviour
    {
        public static EvacuationManager Instance { get; private set; }

        public enum SimulationPhase { Briefing, PreQuake, DuringQuake, PostQuakeEvacuation, Completed }

        [Header("Komponen Simulasi")]
        [SerializeField] private EarthquakeSimulator earthquakeSimulator;
        [SerializeField] private HazardSwitchInteractable gasStoveSwitch;
        [SerializeField] private HazardSwitchInteractable electricalPanelSwitch;

        public SimulationPhase CurrentPhase { get; private set; } = SimulationPhase.Briefing;
        public int SafetyScore { get; private set; }
        public float EvacuationElapsedSeconds { get; private set; }
        public bool HasPackedFirstAid { get; private set; }
        public bool HasEmergencyBag { get; private set; }
        public bool HasWokenMother { get; private set; }
        public bool HasStarted => CurrentPhase != SimulationPhase.Briefing;

        public UnityEvent<int, float> onSimulationCompleted;

        private void Awake()
        {
            Instance = this;
        }

        public void StartSimulation()
        {
            SafetyScore = 0;
            EvacuationElapsedSeconds = 0f;
            HasPackedFirstAid = false;
            HasEmergencyBag = false;
            HasWokenMother = false;
            CurrentPhase = SimulationPhase.PreQuake;
        }

        public void PackFirstAidKit()
        {
            if (!HasPackedFirstAid)
            {
                HasPackedFirstAid = true;
                SafetyScore += 15;
            }
        }

        public void CollectEmergencyBag()
        {
            if (!HasEmergencyBag)
            {
                HasEmergencyBag = true;
                SafetyScore += 15;
            }
        }

        public void WakeUpMother()
        {
            if (!HasWokenMother)
            {
                HasWokenMother = true;
                SafetyScore += 20;
            }
        }

        public void BeginQuakePhase()
        {
            if (CurrentPhase == SimulationPhase.Completed) return;
            CurrentPhase = SimulationPhase.DuringQuake;
            if (earthquakeSimulator != null)
            {
                earthquakeSimulator.TriggerEarthquake();
            }
        }

        private void Update()
        {
            if (CurrentPhase == SimulationPhase.PreQuake ||
                CurrentPhase == SimulationPhase.DuringQuake ||
                CurrentPhase == SimulationPhase.PostQuakeEvacuation)
            {
                EvacuationElapsedSeconds += Time.deltaTime;
            }

            if (CurrentPhase == SimulationPhase.DuringQuake &&
                earthquakeSimulator != null && !earthquakeSimulator.IsQuakeActive)
            {
                CurrentPhase = SimulationPhase.PostQuakeEvacuation;
            }
        }

        public void ReachAssemblyPoint()
        {
            if (CurrentPhase == SimulationPhase.Briefing || CurrentPhase == SimulationPhase.Completed) return;

            if (gasStoveSwitch != null && gasStoveSwitch.IsTurnedOff) SafetyScore += 15;
            if (electricalPanelSwitch != null && electricalPanelSwitch.IsTurnedOff) SafetyScore += 15;
            SafetyScore += 20; // Bonus sampai Titik Kumpul Aman (Total maks = 100)

            CurrentPhase = SimulationPhase.Completed;
            onSimulationCompleted?.Invoke(SafetyScore, EvacuationElapsedSeconds);
        }
    }
}
