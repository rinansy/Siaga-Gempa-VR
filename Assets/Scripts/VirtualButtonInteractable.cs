using UnityEngine;
using UnityEngine.Events;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

namespace SiagaGempaVR
{
    /// <summary>
    /// Interaksi 2: Menekan tombol virtual 3D (Kompor Gas, Panel MCB, Alarm Gempa).
    /// Merespons BOTH Trigger (Klik Kiri / Activated) maupun Grip (G / SelectEntered) agar mudah diklik di VR & Simulator.
    /// </summary>
    [RequireComponent(typeof(XRSimpleInteractable))]
    public class VirtualButtonInteractable : MonoBehaviour
    {
        [Header("Visual & Animasi Tombol")]
        [SerializeField] private Transform buttonCap;
        [SerializeField] private Renderer indicatorRenderer;
        [SerializeField] private Vector3 pressedOffset = new Vector3(0f, -0.02f, 0f);
        [SerializeField] private Color activeColor = new Color(0.85f, 0.25f, 0.25f);
        [SerializeField] private Color securedColor = new Color(0.22f, 0.72f, 0.35f);
        [SerializeField] private bool oneShotToggle = true;

        [Header("Aksi Saat Ditekan")]
        [SerializeField] private HazardSwitchInteractable linkedHazardSwitch;
        public UnityEvent onButtonPressed;

        private XRSimpleInteractable simpleInteractable;
        private Vector3 initialLocalPos;
        private bool isPressed;

        private void Awake()
        {
            simpleInteractable = GetComponent<XRSimpleInteractable>();
            if (buttonCap == null) buttonCap = transform;
            initialLocalPos = buttonCap.localPosition;
            UpdateIndicatorColor(activeColor);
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

        private void OnSelected(SelectEnterEventArgs args) => PressButton();
        private void OnActivated(ActivateEventArgs args) => PressButton();

        public void PressButton()
        {
            if (EvacuationManager.Instance != null && !EvacuationManager.Instance.HasStarted) return;
            if (oneShotToggle && isPressed) return;

            isPressed = !isPressed;
            buttonCap.localPosition = isPressed ? initialLocalPos + pressedOffset : initialLocalPos;
            UpdateIndicatorColor(isPressed ? securedColor : activeColor);

            if (linkedHazardSwitch != null)
            {
                linkedHazardSwitch.ToggleOff();
            }

            onButtonPressed?.Invoke();
        }

        private void UpdateIndicatorColor(Color c)
        {
            if (indicatorRenderer != null && indicatorRenderer.material != null)
            {
                indicatorRenderer.material.color = c;
                if (indicatorRenderer.material.HasProperty("_BaseColor"))
                {
                    indicatorRenderer.material.SetColor("_BaseColor", c);
                }
            }
        }
    }
}
