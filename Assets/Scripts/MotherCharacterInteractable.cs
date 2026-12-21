using TMPro;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

namespace SiagaGempaVR
{
    /// <summary>
    /// Interaksi 6 (Karakter 3D): Karakter Ibu di kamar tidur.
    /// Alur: Berbaring -> Dibangunkan -> Berjalan ke dekat Pintu Evakuasi ->
    /// Menunggu pengguna menyelesaikan misi (Kompor & MCB) dan membuka pintu ->
    /// Ikut berjalan keluar menuju Titik Kumpul Aman!
    /// </summary>
    [RequireComponent(typeof(XRSimpleInteractable))]
    public class MotherCharacterInteractable : MonoBehaviour
    {
        private enum MotherState
        {
            Resting,
            WakingUp,
            WalkingToDoor,
            WaitingAtDoor,
            WalkingOutside,
            SafeAtAssembly
        }

        [Header("Referensi")]
        [SerializeField] private EvacuationManager evacuationManager;
        [SerializeField] private HazardSwitchInteractable gasSwitch;
        [SerializeField] private HazardSwitchInteractable mcbSwitch;
        [SerializeField] private VirtualDoorInteractable bedroomDoor;
        [SerializeField] private VirtualDoorInteractable doorInteractable;
        [SerializeField] private Transform bodyPivot;
        [SerializeField] private TMP_Text dialogueText;

        [Header("Kecepatan Jalan")]
        [SerializeField] private float walkSpeed = 2.1f;

        private XRSimpleInteractable simpleInteractable;
        private MotherState state = MotherState.Resting;

        private Vector3 wakeStartPos;
        private Vector3 wakeEndPos;
        private Quaternion wakeStartRot;
        private Quaternion wakeEndRot;
        private float wakeLerp;

        // Waypoint kamar (Z > 3) -> pintu kamar (X -2.2, Z 3.0) -> ruang tengah -> depan pintu evakuasi -> Titik Kumpul
        private readonly Vector3[] toDoorWaypoints =
        {
            new Vector3(-2.2f, 0f, 4.4f),
            new Vector3(-2.2f, 0f, 3.0f),
            new Vector3(-1.4f, 0f, -0.8f),
            new Vector3(1.4f, 0f, -1.1f)
        };

        private readonly Vector3[] toOutsideWaypoints =
        {
            new Vector3(1.4f, 0f, -2.2f),
            new Vector3(1.6f, 0f, -3.6f),
            new Vector3(2.3f, 0f, -4.3f)
        };

        private int wpIndex;

        public bool IsAwake => state != MotherState.Resting;

        private void Awake()
        {
            simpleInteractable = GetComponent<XRSimpleInteractable>();
            if (bodyPivot == null) bodyPivot = transform;
        }

        private void Start()
        {
            if (evacuationManager == null) evacuationManager = EvacuationManager.Instance;
            if (doorInteractable == null || bedroomDoor == null)
            {
                foreach (var d in FindObjectsByType<VirtualDoorInteractable>(FindObjectsSortMode.None))
                {
                    if (d.gameObject.name.Contains("Evakuasi")) doorInteractable = d;
                    else if (d.gameObject.name.Contains("Kamar")) bedroomDoor = d;
                }
            }
            if (gasSwitch == null || mcbSwitch == null)
            {
                foreach (var sw in FindObjectsByType<HazardSwitchInteractable>(FindObjectsSortMode.None))
                {
                    if (sw.gameObject.name.Contains("Kompor")) gasSwitch = sw;
                    else if (sw.gameObject.name.Contains("MCB")) mcbSwitch = sw;
                }
            }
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

        private void OnSelected(SelectEnterEventArgs args) => WakeUp();
        private void OnActivated(ActivateEventArgs args) => WakeUp();

        public void WakeUp()
        {
            EvacuationManager mgr = evacuationManager != null ? evacuationManager : EvacuationManager.Instance;
            if (mgr != null && !mgr.HasStarted) return;
            if (state != MotherState.Resting) return;

            if (mgr != null) mgr.WakeUpMother();

            // Pindahkan root ke lantai samping kasur & buka pintu kamar jika tertutup
            wakeStartPos = transform.position;
            wakeEndPos = new Vector3(-3.3f, 0f, 5.2f);
            if (bedroomDoor != null && !bedroomDoor.IsOpen)
            {
                bedroomDoor.ToggleDoor();
            }
            wakeStartRot = bodyPivot.localRotation;
            wakeEndRot = Quaternion.Euler(0f, 90f, 0f);
            wakeLerp = 0f;
            state = MotherState.WakingUp;

            SetDialogue("Terima kasih Nak!\nIbu tunggu di dekat pintu ya!", new Color(0.55f, 1f, 0.65f));
        }

        private void Update()
        {
            // Selalu atur ketinggian & hadapkan balon dialog Ibu ke kamera VR pengguna
            if (dialogueText != null)
            {
                Transform dlgRoot = dialogueText.transform.parent != null && dialogueText.transform.parent.parent != null
                    ? dialogueText.transform.parent.parent
                    : dialogueText.transform;

                Vector3 targetLocalPos = state == MotherState.Resting
                    ? new Vector3(-0.6f, 0.85f, 0f)
                    : new Vector3(0f, 1.92f, 0f);
                dlgRoot.localPosition = Vector3.Lerp(dlgRoot.localPosition, targetLocalPos, Time.deltaTime * 8f);

                if (Camera.main != null)
                {
                    Vector3 lookDir = dlgRoot.position - Camera.main.transform.position;
                    lookDir.y = 0f;
                    if (lookDir.sqrMagnitude > 0.001f)
                    {
                        dlgRoot.rotation = Quaternion.LookRotation(lookDir);
                    }
                }
            }

            switch (state)
            {
                case MotherState.WakingUp:
                    wakeLerp = Mathf.Min(1f, wakeLerp + Time.deltaTime * 2.2f);
                    transform.position = Vector3.Lerp(wakeStartPos, wakeEndPos, wakeLerp);
                    bodyPivot.localRotation = Quaternion.Slerp(wakeStartRot, wakeEndRot, wakeLerp);
                    if (wakeLerp >= 1f)
                    {
                        bodyPivot.localPosition = Vector3.zero;
                        wpIndex = 0;
                        state = MotherState.WalkingToDoor;
                    }
                    break;

                case MotherState.WalkingToDoor:
                    if (MoveAlongWaypoints(toDoorWaypoints))
                    {
                        state = MotherState.WaitingAtDoor;
                        bodyPivot.localPosition = Vector3.zero;
                    }
                    break;

                case MotherState.WaitingAtDoor:
                    FaceCamera();
                    bool gasOff = gasSwitch == null || gasSwitch.IsTurnedOff;
                    bool mcbOff = mcbSwitch == null || mcbSwitch.IsTurnedOff;
                    bool doorOpen = doorInteractable != null && doorInteractable.IsOpen;
                    bool alreadyDone = evacuationManager != null &&
                                       evacuationManager.CurrentPhase == EvacuationManager.SimulationPhase.Completed;

                    if (doorOpen && ((gasOff && mcbOff) || alreadyDone))
                    {
                        wpIndex = 0;
                        state = MotherState.WalkingOutside;
                        SetDialogue("Ayo cepat keluar ke\nTitik Kumpul Aman!", new Color(0.55f, 1f, 0.65f));
                    }
                    else if (!gasOff || !mcbOff)
                    {
                        SetDialogue("Ibu tunggu di pintu ya!\nMatikan kompor & MCB dulu!", new Color(1f, 0.90f, 0.45f));
                    }
                    else
                    {
                        SetDialogue("Semua sudah aman!\nBuka pintunya ya Nak!", new Color(0.65f, 0.95f, 1f));
                    }
                    break;

                case MotherState.WalkingOutside:
                    if (MoveAlongWaypoints(toOutsideWaypoints))
                    {
                        state = MotherState.SafeAtAssembly;
                        bodyPivot.localPosition = Vector3.zero;
                        SetDialogue("Alhamdulillah kita selamat\ndi Titik Kumpul Aman!", new Color(0.45f, 1f, 0.58f));
                    }
                    break;

                case MotherState.SafeAtAssembly:
                    FaceCamera();
                    break;
            }
        }

        private bool MoveAlongWaypoints(Vector3[] points)
        {
            if (wpIndex >= points.Length) return true;

            Vector3 target = points[wpIndex];
            Vector3 toTarget = target - transform.position;
            toTarget.y = 0f;

            if (toTarget.magnitude <= 0.12f)
            {
                wpIndex++;
                return wpIndex >= points.Length;
            }

            Vector3 dir = toTarget.normalized;
            transform.position += dir * (walkSpeed * Time.deltaTime);

            // Arahkan tubuh ke arah jalan + efek langkah halus (bobbing)
            Quaternion lookRot = Quaternion.LookRotation(dir);
            bodyPivot.rotation = Quaternion.Slerp(bodyPivot.rotation, lookRot, Time.deltaTime * 8f);
            float stepBob = Mathf.Abs(Mathf.Sin(Time.time * 9f)) * 0.05f;
            bodyPivot.localPosition = new Vector3(0f, stepBob, 0f);
            return false;
        }

        private void FaceCamera()
        {
            if (Camera.main == null) return;
            Vector3 toCam = Camera.main.transform.position - transform.position;
            toCam.y = 0f;
            if (toCam.sqrMagnitude > 0.01f)
            {
                bodyPivot.rotation = Quaternion.Slerp(bodyPivot.rotation, Quaternion.LookRotation(toCam), Time.deltaTime * 5f);
            }
        }

        private void SetDialogue(string msg, Color color)
        {
            if (dialogueText != null)
            {
                dialogueText.text = msg;
                dialogueText.color = color;
            }
        }
    }
}
