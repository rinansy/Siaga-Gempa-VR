using TMPro;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

namespace SiagaGempaVR
{
    /// <summary>
    /// Interaksi 6: Berinteraksi dengan karakter 3D (NPC Petugas Siaga Bencana).
    /// Saat dipilih/diklik di VR, NPC menghadap ke pengguna dan menampilkan dialog panduan sesuai fase gempa.
    /// </summary>
    [RequireComponent(typeof(XRSimpleInteractable))]
    public class NPCGuideInteractable : MonoBehaviour
    {
        [Header("Referensi")]
        [SerializeField] private EvacuationManager evacuationManager;
        [SerializeField] private GameObject dialogueBubble;
        [SerializeField] private TMP_Text dialogueText;
        [SerializeField] private AudioSource voiceCueAudio;

        private XRSimpleInteractable simpleInteractable;
        private Vector3 basePosition;
        private float bounceTimer;

        private void Awake()
        {
            simpleInteractable = GetComponent<XRSimpleInteractable>();
            basePosition = transform.position;
        }

        private void OnEnable()
        {
            simpleInteractable.selectEntered.AddListener(OnNPCInteracted);
        }

        private void OnDisable()
        {
            simpleInteractable.selectEntered.RemoveListener(OnNPCInteracted);
        }

        private void OnNPCInteracted(SelectEnterEventArgs args)
        {
            SpeakContextualTip();
        }

        public void SpeakContextualTip()
        {
            bounceTimer = 0.35f;

            if (Camera.main != null)
            {
                Vector3 lookTarget = Camera.main.transform.position;
                lookTarget.y = transform.position.y;
                transform.LookAt(lookTarget);
            }

            if (dialogueBubble != null) dialogueBubble.SetActive(true);
            if (dialogueText != null) dialogueText.text = GetPhaseDialogue();
            if (voiceCueAudio != null) voiceCueAudio.Play();
        }

        private string GetPhaseDialogue()
        {
            if (evacuationManager == null)
                return "Halo! Saya Petugas Siaga. Klik tombol MULAI di menu untuk latihan mitigasi gempa.";

            switch (evacuationManager.CurrentPhase)
            {
                case EvacuationManager.SimulationPhase.Briefing:
                    return "Halo! Klik tombol MULAI di papan menu untuk memulai simulasi gempa bumi.";
                case EvacuationManager.SimulationPhase.PreQuake:
                    return "Persiapan! Segera ambil Tas Siaga Bencana dan perhatikan letak meja pelindung.";
                case EvacuationManager.SimulationPhase.DuringQuake:
                    return "Gempa terjadi! Merunduk, berlindung di bawah meja kokoh, dan bertahan!";
                case EvacuationManager.SimulationPhase.PostQuakeEvacuation:
                    return "Gempa reda! Matikan kompor gas & panel MCB, lalu buka pintu menuju Titik Kumpul Aman.";
                case EvacuationManager.SimulationPhase.Completed:
                    return "Kerja bagus! Kamu berhasil mengevakuasi diri ke Titik Kumpul dengan selamat.";
                default:
                    return "Tetap tenang dan ikuti prosedur keselamatan gempa bumi.";
            }
        }

        private void Update()
        {
            if (bounceTimer > 0f)
            {
                bounceTimer -= Time.deltaTime;
                float offset = Mathf.Sin(bounceTimer * Mathf.PI * 6f) * 0.04f;
                transform.position = basePosition + new Vector3(0f, Mathf.Max(0f, offset), 0f);
            }
            else
            {
                transform.position = basePosition;
            }
        }
    }
}
