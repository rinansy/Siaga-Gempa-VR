using TMPro;
using UnityEngine;

namespace SiagaGempaVR
{
    /// <summary>
    /// Panah petunjuk 3D dinamis (Menu -> Kotak P3K -> Tas Siaga -> Bangunkan Ibu -> Kompor -> Panel MCB -> Pintu -> Titik Kumpul).
    /// </summary>
    public class ObjectivePointerGuide : MonoBehaviour
    {
        [Header("Referensi Status Simulasi")]
        [SerializeField] private EvacuationManager evacuationManager;
        [SerializeField] private HazardSwitchInteractable gasSwitch;
        [SerializeField] private HazardSwitchInteractable mcbSwitch;
        [SerializeField] private VirtualDoorInteractable doorInteractable;

        [Header("Target Lokasi tiap Tahap")]
        [SerializeField] private Transform menuTarget;
        [SerializeField] private Transform p3kTarget;
        [SerializeField] private Transform tasTarget;
        [SerializeField] private Transform ibuTarget;
        [SerializeField] private Transform komporTarget;
        [SerializeField] private Transform mcbTarget;
        [SerializeField] private Transform pintuTarget;
        [SerializeField] private Transform titikKumpulTarget;

        [Header("Visual Panah & Label")]
        [SerializeField] private GameObject arrowVisual;
        [SerializeField] private TMP_Text instructionLabel;
        [SerializeField] private float heightOffset = 0.78f;
        [SerializeField] private float bobAmplitude = 0.09f;
        [SerializeField] private float bobSpeed = 3.5f;

        private void Update()
        {
            if (evacuationManager == null) return;

            if (evacuationManager.CurrentPhase == EvacuationManager.SimulationPhase.Completed)
            {
                if (arrowVisual != null) arrowVisual.SetActive(false);
                return;
            }

            Transform activeTarget;
            string label;

            if (!evacuationManager.HasStarted)
            {
                activeTarget = menuTarget;
                label = "1. KLIK MULAI SIMULASI";
            }
            else if (!evacuationManager.HasPackedFirstAid)
            {
                activeTarget = p3kTarget;
                label = "2. PINDAHKAN KOTAK P3K KE TAS";
            }
            else if (!evacuationManager.HasEmergencyBag)
            {
                activeTarget = tasTarget;
                label = "3. AMBIL & PAKAI TAS SIAGA";
            }
            else if (!evacuationManager.HasWokenMother)
            {
                activeTarget = ibuTarget;
                label = "4. BANGUNKAN IBU DI KAMAR!";
            }
            else if (gasSwitch != null && !gasSwitch.IsTurnedOff)
            {
                activeTarget = komporTarget;
                label = "5. KLIK MATIKAN KOMPOR GAS";
            }
            else if (mcbSwitch != null && !mcbSwitch.IsTurnedOff)
            {
                activeTarget = mcbTarget;
                label = "6. KLIK MATIKAN SAKLAR MCB";
            }
            else if (doorInteractable != null && !doorInteractable.IsOpen)
            {
                activeTarget = pintuTarget;
                label = "7. BUKA PINTU EVAKUASI";
            }
            else
            {
                activeTarget = titikKumpulTarget;
                label = "8. MENUJU TITIK KUMPUL AMAN";
            }

            if (activeTarget == null) return;

            if (arrowVisual != null && !arrowVisual.activeSelf) arrowVisual.SetActive(true);
            if (instructionLabel != null) instructionLabel.text = label;

            float bob = Mathf.Sin(Time.time * bobSpeed) * bobAmplitude;
            transform.position = activeTarget.position + new Vector3(0f, heightOffset + bob, 0f);

            if (Camera.main != null)
            {
                Vector3 lookDir = transform.position - Camera.main.transform.position;
                lookDir.y = 0f;
                if (lookDir.sqrMagnitude > 0.001f)
                {
                    transform.rotation = Quaternion.LookRotation(lookDir);
                }
            }
        }
    }
}
