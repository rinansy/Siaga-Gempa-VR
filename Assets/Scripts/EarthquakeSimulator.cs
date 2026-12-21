using System.Collections;
using UnityEngine;

namespace SiagaGempaVR
{
    /// <summary>
    /// Mengatur simulasi guncangan gempa bumi secara nyata: getaran struktur rumah/kamera,
    /// gaya fisika pada objek dinamis (Rigidbody), kedipan lampu, dan suara gemuruh prosedural.
    /// </summary>
    public class EarthquakeSimulator : MonoBehaviour
    {
        [Header("Pengaturan Gempa")]
        [SerializeField] private float shakeDuration = 8f;
        [SerializeField] private float shakeIntensity = 2.5f;
        [SerializeField] private float roomTremorAmplitude = 0.045f;

        [Header("Objek Terdampak")]
        [SerializeField] private Rigidbody[] dynamicProps;
        [SerializeField] private Transform roomVisualRoot;
        [SerializeField] private Light roomLight;
        [SerializeField] private AudioSource earthquakeAudioSource;
        [SerializeField] private AudioClip rumbleClip;

        public bool IsQuakeActive { get; private set; }

        public void SetQuakeIntensity(float newIntensity)
        {
            shakeIntensity = Mathf.Clamp(newIntensity, 0.5f, 6f);
        }

        public void TriggerEarthquake()
        {
            if (!IsQuakeActive)
            {
                StartCoroutine(RunEarthquakeSequence());
            }
        }

        private IEnumerator RunEarthquakeSequence()
        {
            IsQuakeActive = true;
            float elapsed = 0f;
            float nextImpulseTime = 0f;

            Vector3 roomOrigPos = roomVisualRoot != null ? roomVisualRoot.position : Vector3.zero;
            float origLightIntensity = roomLight != null ? roomLight.intensity : 2.2f;

            // Hanya putar audio jika pengguna memasukkan AudioClip khusus (tanpa noise prosedural)
            if (earthquakeAudioSource != null && rumbleClip != null)
            {
                earthquakeAudioSource.spatialBlend = 0f;
                earthquakeAudioSource.volume = 0.65f;
                earthquakeAudioSource.clip = rumbleClip;
                earthquakeAudioSource.loop = true;
                earthquakeAudioSource.Play();
            }

            while (elapsed < shakeDuration)
            {
                float normScale = Mathf.Clamp(shakeIntensity / 2.5f, 0.5f, 1.8f);
                float env = Mathf.Sin(Mathf.Clamp01(elapsed / shakeDuration) * Mathf.PI); // fade in & out halus
                float amp = roomTremorAmplitude * normScale * Mathf.Max(0.35f, env);

                // 1. Getarkan struktur rumah agar ruangan terasa bergoyang kuat
                if (roomVisualRoot != null)
                {
                    float offsetX = (Mathf.PerlinNoise(Time.time * 24f, 0.1f) - 0.5f) * 2f * amp;
                    float offsetZ = (Mathf.PerlinNoise(0.2f, Time.time * 26f) - 0.5f) * 2f * amp;
                    float offsetY = (Mathf.PerlinNoise(Time.time * 18f, 5.5f) - 0.5f) * amp * 0.5f;
                    roomVisualRoot.position = roomOrigPos + new Vector3(offsetX, offsetY, offsetZ);
                }

                // 2. Kedipkan lampu ruangan secara halus
                if (roomLight != null)
                {
                    roomLight.intensity = origLightIntensity * Random.Range(0.55f, 1.1f);
                }

                // 3. Beri gaya fisika berkala pada buku, vas, dan lampu gantung
                if (elapsed >= nextImpulseTime)
                {
                    nextImpulseTime = elapsed + 0.25f;
                    Vector3 randomForce = new Vector3(
                        Random.Range(-1f, 1f),
                        Random.Range(-0.15f, 0.35f),
                        Random.Range(-1f, 1f)
                    ) * shakeIntensity;

                    foreach (Rigidbody prop in dynamicProps)
                    {
                        if (prop != null && !prop.isKinematic)
                        {
                            prop.AddForce(randomForce, ForceMode.Impulse);
                        }
                    }
                }

                elapsed += Time.deltaTime;
                yield return null;
            }

            // Kembalikan posisi ruangan & intensitas lampu
            if (roomVisualRoot != null) roomVisualRoot.position = roomOrigPos;
            if (roomLight != null) roomLight.intensity = origLightIntensity;
            if (earthquakeAudioSource != null) earthquakeAudioSource.Stop();

            IsQuakeActive = false;
        }

        private AudioClip CreateProceduralRumbleClip()
        {
            int sampleRate = 22050;
            int lengthSamples = sampleRate * 2;
            float[] data = new float[lengthSamples];
            float lastOut = 0f;
            for (int i = 0; i < lengthSamples; i++)
            {
                float white = Random.Range(-1f, 1f);
                // Low-pass filter (brown noise) + sub-bass 45Hz agar terdengar seperti gemuruh gempa
                lastOut = (lastOut + 0.04f * white) / 1.04f;
                float subBass = Mathf.Sin(2f * Mathf.PI * 45f * i / sampleRate) * 0.25f;
                data[i] = Mathf.Clamp((lastOut * 4.5f) + subBass, -0.95f, 0.95f);
            }
            AudioClip clip = AudioClip.Create("ProceduralQuakeRumble", lengthSamples, 1, sampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }
    }
}
