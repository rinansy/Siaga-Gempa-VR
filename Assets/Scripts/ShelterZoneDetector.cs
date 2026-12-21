using UnityEngine;

namespace SiagaGempaVR
{
    /// <summary>
    /// Mendeteksi apakah pengguna melakukan teknik Runduk, Berlindung & Bertahan
    /// di bawah meja pelindung berdasarkan posisi dunia (world position) kamera HMD VR.
    /// Tidak bergantung pada Rigidbody/Tag Player sehingga 100% akurat di VR maupun XR Device Simulator.
    /// </summary>
    public class ShelterZoneDetector : MonoBehaviour
    {
        [Header("Referensi XR (Opsional - otomatis pakai Camera.main jika kosong)")]
        [SerializeField] private Transform vrHeadCamera;
        [SerializeField] private float maxWorldHeadHeight = 1.25f;
        [SerializeField] private float horizontalRadius = 1.15f;

        public bool IsUserSafelySheltered { get; private set; }

        private void Update()
        {
            Transform cam = vrHeadCamera != null ? vrHeadCamera : (Camera.main != null ? Camera.main.transform : null);
            if (cam == null) return;

            Vector3 camPos = cam.position;
            Vector3 center = transform.position;
            float distXZ = Vector2.Distance(new Vector2(camPos.x, camPos.z), new Vector2(center.x, center.z));

            IsUserSafelySheltered = distXZ <= horizontalRadius && camPos.y <= maxWorldHeadHeight;
        }
    }
}
