using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

namespace SiagaGempaVR
{
    /// <summary>
    /// Interaksi 3: Membuka dan menutup pintu virtual secara halus (rotasi engsel 95 derajat).
    /// Merespons BOTH Trigger (Klik Kiri / Activated) maupun Grip (G / SelectEntered).
    /// </summary>
    [RequireComponent(typeof(XRSimpleInteractable))]
    public class VirtualDoorInteractable : MonoBehaviour
    {
        [Header("Pengaturan Engsel Pintu")]
        [SerializeField] private Transform doorPivot;
        [SerializeField] private float openAngleY = 95f;
        [SerializeField] private float openSpeed = 4f;
        [SerializeField] private AudioSource doorAudio;

        private XRSimpleInteractable simpleInteractable;
        private Quaternion closedRotation;
        private Quaternion openRotation;
        private bool isOpen;
        public bool IsOpen => isOpen;

        private void Awake()
        {
            simpleInteractable = GetComponent<XRSimpleInteractable>();
            if (doorPivot == null) doorPivot = transform;
            closedRotation = doorPivot.localRotation;
            openRotation = closedRotation * Quaternion.Euler(0f, openAngleY, 0f);
        }

        private void OnEnable()
        {
            simpleInteractable.selectEntered.AddListener(OnSelected);
            simpleInteractable.activated.AddListener(OnActivated);
        }

        private void OnDisable()
        {
            simpleInteractable.selectEntered.RemoveListener(OnSelected);
            simpleInteractable.activated.RemoveListener(OnActivated);
        }

        private void OnSelected(SelectEnterEventArgs args) => ToggleDoor();
        private void OnActivated(ActivateEventArgs args) => ToggleDoor();

        public void ToggleDoor()
        {
            if (EvacuationManager.Instance != null && !EvacuationManager.Instance.HasStarted) return;
            isOpen = !isOpen;
            if (doorAudio != null)
            {
                doorAudio.Play();
            }
        }

        private void Update()
        {
            Quaternion target = isOpen ? openRotation : closedRotation;
            doorPivot.localRotation = Quaternion.Slerp(doorPivot.localRotation, target, Time.deltaTime * openSpeed);
        }
    }
}
