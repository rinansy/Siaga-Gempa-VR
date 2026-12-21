using System.Collections;
using UnityEngine;

namespace SiagaGempaVR
{
    /// <summary>
    /// Mendeteksi saat pengguna memindahkan Kotak P3K mendekati Tas Siaga Bencana,
    /// lalu otomatis memasukkan Kotak P3K ke dalam tas dan menandai misi selesai.
    /// </summary>
    public class FirstAidPackingDetector : MonoBehaviour
    {
        [SerializeField] private Transform emergencyBagTarget;
        [SerializeField] private EvacuationManager evacuationManager;
        [SerializeField] private float packDistance = 0.48f;

        private bool isPacked;

        private void Update()
        {
            if (isPacked || emergencyBagTarget == null || !emergencyBagTarget.gameObject.activeInHierarchy) return;

            EvacuationManager mgr = evacuationManager != null ? evacuationManager : EvacuationManager.Instance;
            if (mgr != null && !mgr.HasStarted) return;

            float dist = Vector3.Distance(transform.position, emergencyBagTarget.position + new Vector3(0f, 0.22f, 0f));
            if (dist <= packDistance)
            {
                isPacked = true;
                if (evacuationManager != null)
                {
                    evacuationManager.PackFirstAidKit();
                }
                StartCoroutine(PackIntoBagAnimation());
            }
        }

        private IEnumerator PackIntoBagAnimation()
        {
            Vector3 startPos = transform.position;
            Vector3 endPos = emergencyBagTarget.position + new Vector3(0f, 0.22f, 0f);
            Vector3 startScale = transform.localScale;

            float t = 0f;
            while (t < 0.28f)
            {
                t += Time.deltaTime;
                float p = t / 0.28f;
                transform.position = Vector3.Lerp(startPos, endPos, p);
                transform.localScale = Vector3.Lerp(startScale, Vector3.zero, p);
                yield return null;
            }
            gameObject.SetActive(false);
        }
    }
}
