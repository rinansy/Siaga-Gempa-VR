using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SiagaGempaVR
{
    /// <summary>
    /// Menampilkan panel Mission Checklist (7 langkah) + kartu anggota KELOMPOK 1 di pojok kanan atas layar.
    /// </summary>
    public class MissionChecklistHUD : MonoBehaviour
    {
        [Header("Referensi Status")]
        [SerializeField] private EvacuationManager evacuationManager;
        [SerializeField] private HazardSwitchInteractable gasSwitch;
        [SerializeField] private HazardSwitchInteractable mcbSwitch;

        [Header("UI Progress")]
        [SerializeField] private Image progressBarFill;
        [SerializeField] private TMP_Text progressCountText;
        [SerializeField] private TMP_Text bagStatusBadge;

        [Header("Baris Misi (7 Langkah)")]
        [SerializeField] private TMP_Text[] missionTexts;
        [SerializeField] private Image[] checkBoxes;
        [SerializeField] private TMP_Text[] checkMarks;

        private readonly string[] labels =
        {
            "1. Mulai Simulasi di Menu",
            "2. Masukkan Kotak P3K ke Tas",
            "3. Ambil & Pakai Tas Siaga",
            "4. Bangunkan Ibu di Kamar",
            "5. Matikan Kompor Gas",
            "6. Matikan Saklar Panel MCB",
            "7. Buka Pintu & Ke Titik Kumpul"
        };

        private readonly Color pendingBoxColor = new Color(0.18f, 0.18f, 0.22f, 1f);
        private readonly Color doneBoxColor = new Color(0.14f, 0.36f, 0.20f, 1f);
        private readonly Color pendingTextColor = Color.white;
        private readonly Color doneTextColor = new Color(0.70f, 1f, 0.76f, 1f);

        private void Start()
        {
            BuildGroupCardIfMissing();
        }

        private void BuildGroupCardIfMissing()
        {
            if (transform.Find("Kelompok_Card") != null) return;

            GameObject card = new GameObject("Kelompok_Card");
            card.transform.SetParent(transform, false);
            Image cardImg = card.AddComponent<Image>();
            cardImg.color = new Color(0.08f, 0.10f, 0.14f, 0.82f);
            cardImg.raycastTarget = false;

            RectTransform cardRt = card.GetComponent<RectTransform>();
            cardRt.anchorMin = new Vector2(1f, 1f);
            cardRt.anchorMax = new Vector2(1f, 1f);
            cardRt.pivot = new Vector2(1f, 1f);
            cardRt.anchoredPosition = new Vector2(-24f, -392f);
            cardRt.sizeDelta = new Vector2(390f, 178f);

            GameObject headerObj = new GameObject("Kelompok_Header");
            headerObj.transform.SetParent(card.transform, false);
            TextMeshProUGUI header = headerObj.AddComponent<TextMeshProUGUI>();
            header.text = "KELOMPOK 1";
            header.fontSize = 19;
            header.fontStyle = FontStyles.Bold;
            header.color = new Color(1f, 0.86f, 0.25f);
            header.alignment = TextAlignmentOptions.Left;
            header.raycastTarget = false;
            RectTransform hRt = headerObj.GetComponent<RectTransform>();
            hRt.anchoredPosition = new Vector2(0f, 64f);
            hRt.sizeDelta = new Vector2(356f, 28f);

            GameObject lineObj = new GameObject("Kelompok_Divider");
            lineObj.transform.SetParent(card.transform, false);
            Image lineImg = lineObj.AddComponent<Image>();
            lineImg.color = new Color(0.32f, 0.36f, 0.42f, 0.9f);
            lineImg.raycastTarget = false;
            RectTransform lRt = lineObj.GetComponent<RectTransform>();
            lRt.anchoredPosition = new Vector2(0f, 46f);
            lRt.sizeDelta = new Vector2(356f, 2f);

            GameObject listObj = new GameObject("Kelompok_Members");
            listObj.transform.SetParent(card.transform, false);
            TextMeshProUGUI listTxt = listObj.AddComponent<TextMeshProUGUI>();
            listTxt.text =
                "• Rifky Abdul Hanan\n" +
                "• Nurin Hidayatullah\n" +
                "• Imelda Maryani\n" +
                "• Rohaeni Nurmalasari\n" +
                "• Tasya Nur Agustina";
            listTxt.fontSize = 15;
            listTxt.lineSpacing = 12f;
            listTxt.color = Color.white;
            listTxt.alignment = TextAlignmentOptions.TopLeft;
            listTxt.raycastTarget = false;
            RectTransform mRt = listObj.GetComponent<RectTransform>();
            mRt.anchoredPosition = new Vector2(0f, -20f);
            mRt.sizeDelta = new Vector2(356f, 122f);
        }

        private void Update()
        {
            if (evacuationManager == null) return;

            bool[] done = new bool[7];
            done[0] = evacuationManager.HasStarted;
            done[1] = evacuationManager.HasPackedFirstAid;
            done[2] = evacuationManager.HasEmergencyBag;
            done[3] = evacuationManager.HasWokenMother;
            done[4] = gasSwitch != null && gasSwitch.IsTurnedOff;
            done[5] = mcbSwitch != null && mcbSwitch.IsTurnedOff;
            done[6] = evacuationManager.CurrentPhase == EvacuationManager.SimulationPhase.Completed;

            int completedCount = 0;
            int total = labels.Length;
            for (int i = 0; i < total; i++)
            {
                if (done[i]) completedCount++;

                if (missionTexts != null && i < missionTexts.Length && missionTexts[i] != null)
                {
                    missionTexts[i].text = labels[i];
                    missionTexts[i].color = done[i] ? doneTextColor : pendingTextColor;
                }

                if (checkBoxes != null && i < checkBoxes.Length && checkBoxes[i] != null)
                {
                    checkBoxes[i].color = done[i] ? doneBoxColor : pendingBoxColor;
                }

                if (checkMarks != null && i < checkMarks.Length && checkMarks[i] != null)
                {
                    checkMarks[i].text = done[i] ? "✓" : "";
                    checkMarks[i].color = new Color(0.32f, 1f, 0.48f, 1f);
                }
            }

            if (progressBarFill != null)
            {
                progressBarFill.fillAmount = completedCount / (float)total;
            }
            if (progressCountText != null)
            {
                progressCountText.text = $"{completedCount} / {total} Selesai";
            }
            if (bagStatusBadge != null)
            {
                bagStatusBadge.gameObject.SetActive(evacuationManager.HasEmergencyBag);
            }
        }
    }
}
