using UnityEngine;
using UnityEngine.Events;

namespace SiagaGempaVR
{
    /// <summary>
    /// Komponen interaksi objek sumber bahaya (kompor gas dan panel listrik MCB)
    /// yang dapat dimatikan oleh pengguna menggunakan Direct/Ray Interaction XR.
    /// </summary>
    public class HazardSwitchInteractable : MonoBehaviour
    {
        public enum HazardType { GasStove, ElectricalPanel }

        [Header("Konfigurasi Sumber Bahaya")]
        [SerializeField] private HazardType hazardType;
        [SerializeField] private GameObject activeHazardVisual;
        [SerializeField] private AudioSource switchAudio;

        public bool IsTurnedOff { get; private set; }
        public UnityEvent onHazardSecured;

        public void ToggleOff()
        {
            if (IsTurnedOff) return;

            IsTurnedOff = true;
            if (activeHazardVisual != null)
            {
                activeHazardVisual.SetActive(false);
            }

            if (switchAudio != null)
            {
                switchAudio.Play();
            }

            onHazardSecured?.Invoke();
        }
    }
}
