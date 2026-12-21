using UnityEngine;

namespace SiagaGempaVR
{
    /// <summary>
    /// Memicu penyelesaian simulasi saat kamera pengguna (Camera.main) memasuki area Titik Kumpul Aman.
    /// Menggunakan jarak XZ langsung agar tidak tergantung collider/tag XR Origin.
    /// </summary>
    public class AssemblyPointTrigger : MonoBehaviour
    {
        [SerializeField] private EvacuationManager evacuationManager;
        [SerializeField] private float detectionRadius = 1.85f;

        private bool triggered;

        private void Update()
        {
            if (triggered || evacuationManager == null || !evacuationManager.HasStarted) return;

            Camera cam = Camera.main;
            if (cam == null) return;

            float distXZ = Vector2.Distance(
                new Vector2(cam.transform.position.x, cam.transform.position.z),
                new Vector2(transform.position.x, transform.position.z)
            );

            if (distXZ <= detectionRadius)
            {
                triggered = true;
                evacuationManager.ReachAssemblyPoint();
            }
        }
    }
}
