using System.Collections;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

namespace SiagaGempaVR
{
    /// <summary>
    /// Interaksi 1: Mengambil dan memindahkan objek 3D.
    /// Jika isEmergencyBag = true (Tas Siaga Bencana), tas dapat diangkat lalu otomatis "dipakai"
    /// (tersimpan ke punggung/inventaris pengguna) saat dilepas setelah diangkat.
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    [RequireComponent(typeof(XRGrabInteractable))]
    public class GrabbableItemInteractable : MonoBehaviour
    {
        [Header("Pengaturan Objek")]
        [SerializeField] private bool isEmergencyBag;
        [SerializeField] private bool equipOnRelease = true;
        [SerializeField] private EvacuationManager evacuationManager;
        [SerializeField] private Color hoverTint = new Color(1f, 0.85f, 0.45f);

        private XRGrabInteractable grabInteractable;
        private Renderer itemRenderer;
        private Color originalColor;
        private bool hasNotifiedManager;
        private bool wasGrabbed;

        private void Awake()
        {
            grabInteractable = GetComponent<XRGrabInteractable>();
            itemRenderer = GetComponentInChildren<Renderer>();
            if (itemRenderer != null && itemRenderer.material != null)
            {
                originalColor = itemRenderer.material.color;
            }
        }

        private void OnEnable()
        {
            grabInteractable.hoverEntered.AddListener(OnHoverEntered);
            grabInteractable.hoverExited.AddListener(OnHoverExited);
            grabInteractable.selectEntered.AddListener(OnGrabbed);
            grabInteractable.selectExited.AddListener(OnReleased);
        }

        private void OnDisable()
        {
            grabInteractable.hoverEntered.RemoveListener(OnHoverEntered);
            grabInteractable.hoverExited.RemoveListener(OnHoverExited);
            grabInteractable.selectEntered.RemoveListener(OnGrabbed);
            grabInteractable.selectExited.RemoveListener(OnReleased);
        }

        private void OnHoverEntered(HoverEnterEventArgs args)
        {
            if (itemRenderer != null && itemRenderer.material != null)
            {
                itemRenderer.material.color = hoverTint;
            }
        }

        private void OnHoverExited(HoverExitEventArgs args)
        {
            if (itemRenderer != null && itemRenderer.material != null)
            {
                itemRenderer.material.color = originalColor;
            }
        }

        private void Update()
        {
            // Kunci grab sebelum simulasi dimulai (Briefing)
            EvacuationManager mgr = evacuationManager != null ? evacuationManager : EvacuationManager.Instance;
            if (mgr != null && grabInteractable != null)
            {
                bool canInteract = mgr.HasStarted;
                if (grabInteractable.enabled != canInteract)
                {
                    grabInteractable.enabled = canInteract;
                }
            }
        }

        private void OnGrabbed(SelectEnterEventArgs args)
        {
            EvacuationManager mgr = evacuationManager != null ? evacuationManager : EvacuationManager.Instance;
            if (mgr != null && !mgr.HasStarted) return;

            wasGrabbed = true;
            if (isEmergencyBag && !hasNotifiedManager && mgr != null)
            {
                hasNotifiedManager = true;
                mgr.CollectEmergencyBag();
            }
        }

        private void OnReleased(SelectExitEventArgs args)
        {
            EvacuationManager mgr = evacuationManager != null ? evacuationManager : EvacuationManager.Instance;
            if (mgr != null && !mgr.HasStarted) return;

            if (isEmergencyBag && equipOnRelease && wasGrabbed)
            {
                StartCoroutine(EquipBackpackEffect());
            }
        }

        private IEnumerator EquipBackpackEffect()
        {
            // Animasi singkat tas mengecil masuk ke punggung/inventaris pengguna ("Tas Dipakai")
            Vector3 startScale = transform.localScale;
            float t = 0f;
            while (t < 0.25f)
            {
                t += Time.deltaTime;
                transform.localScale = Vector3.Lerp(startScale, Vector3.zero, t / 0.25f);
                yield return null;
            }
            gameObject.SetActive(false);
        }
    }
}
