#if UNITY_EDITOR
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Teleportation;
using UnityEngine.XR.Interaction.Toolkit.UI;

namespace SiagaGempaVR.Editor
{
    /// <summary>
    /// Generator scene 1-klik untuk membangun lingkungan rumah 3D bergaya stylized lengkap
    /// (Ruang Keluarga, Dapur, Pintu Evakuasi, Halaman Titik Kumpul, Tas Siaga, Senter, Kompor+LPG,
    /// Panel MCB, NPC Petugas Siaga, dan Menu VR) beserta seluruh 6 interaksi VR.
    /// Menu Unity: SiagaGempa VR > Generate Prototype Scene.
    /// </summary>
    public static class SiagaGempaSceneBuilder
    {
        private static Shader urpLit;

        [MenuItem("SiagaGempa VR/Generate Prototype Scene")]
        public static void GenerateScene()
        {
            bool isURP = GraphicsSettings.defaultRenderPipeline != null;
            urpLit = isURP
                ? (Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard"))
                : Shader.Find("Standard");
            var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

            // Atur pencahayaan hangat
            RenderSettings.ambientLight = new Color(0.58f, 0.6f, 0.64f);
            GameObject lightObj = new GameObject("Lampu_Ruangan_PointLight");
            lightObj.transform.position = new Vector3(0f, 2.75f, 0f);
            Light ptLight = lightObj.AddComponent<Light>();
            ptLight.type = LightType.Point;
            ptLight.range = 12f;
            ptLight.intensity = 2.2f;
            ptLight.color = new Color(1f, 0.96f, 0.88f);

            // 0. XR Interaction Manager & EventSystem
            GameObject xrMgrObj = new GameObject("XR Interaction Manager");
            xrMgrObj.AddComponent<XRInteractionManager>();

            GameObject eventSysObj = new GameObject("EventSystem");
            eventSysObj.AddComponent<EventSystem>();
            eventSysObj.AddComponent<XRUIInputModule>();

            // Material prosedural (lantai keramik, kayu, rumput)
            Material matFloorTile = CreateCheckerMaterial(new Color(0.92f, 0.90f, 0.86f), new Color(0.84f, 0.82f, 0.78f), 12);
            Material matKitchenTile = CreateCheckerMaterial(new Color(0.88f, 0.91f, 0.93f), new Color(0.80f, 0.84f, 0.87f), 8);
            Material matGrass = CreateCheckerMaterial(new Color(0.32f, 0.56f, 0.28f), new Color(0.28f, 0.50f, 0.24f), 10);
            Material matWall = CreateMat(new Color(0.95f, 0.94f, 0.90f), 0.1f);
            Material matTrim = CreateMat(new Color(0.35f, 0.26f, 0.18f), 0.25f);
            Material matWood = CreateMat(new Color(0.55f, 0.36f, 0.20f), 0.3f);
            Material matDarkWood = CreateMat(new Color(0.38f, 0.24f, 0.14f), 0.35f);
            Material matMetal = CreateMat(new Color(0.72f, 0.75f, 0.78f), 0.75f, 0.6f);
            Material matSofa = CreateMat(new Color(0.28f, 0.36f, 0.45f), 0.1f);

            // 1. INTERAKSI 5: Lantai Dalam (Ruang Keluarga + Kamar Tidur) & Halaman Luar (TeleportationArea)
            GameObject lantaiRumah = CreateBoxMat("Lantai_Rumah", new Vector3(0f, -0.05f, 0f), new Vector3(8f, 0.1f, 8f), matFloorTile);
            lantaiRumah.AddComponent<TeleportationArea>();

            Material matBedroomFloor = CreateCheckerMaterial(new Color(0.68f, 0.52f, 0.36f), new Color(0.62f, 0.46f, 0.31f), 8);
            GameObject lantaiKamar = CreateBoxMat("Lantai_Kamar_Tidur", new Vector3(-6.5f, -0.05f, 0f), new Vector3(5f, 0.1f, 8f), matBedroomFloor);
            lantaiKamar.AddComponent<TeleportationArea>();

            // Lampu hangat tambahan di Kamar Tidur
            GameObject bedLightObj = new GameObject("Lampu_Kamar_PointLight");
            bedLightObj.transform.position = new Vector3(-6.5f, 2.75f, 0f);
            Light bedLight = bedLightObj.AddComponent<Light>();
            bedLight.type = LightType.Point;
            bedLight.range = 10f;
            bedLight.intensity = 1.9f;
            bedLight.color = new Color(1f, 0.94f, 0.84f);

            // Lantai aksen dapur
            CreateBoxMat("Lantai_Dapur_Aksen", new Vector3(2.2f, 0.005f, 2.2f), new Vector3(3.4f, 0.01f, 3.4f), matKitchenTile);

            // Halaman luar + rumput + trotoar beton
            GameObject halamanRumput = CreateBoxMat("Halaman_TitikKumpul", new Vector3(7.5f, -0.05f, 0f), new Vector3(7f, 0.1f, 9f), matGrass);
            halamanRumput.AddComponent<TeleportationArea>();
            CreateBoxMat("Beton_TitikKumpul", new Vector3(6.8f, 0.01f, 0f), new Vector3(3.4f, 0.02f, 3.4f), CreateMat(new Color(0.76f, 0.76f, 0.74f), 0.1f));

            // Garis kuning kotak Titik Kumpul
            Material matYellow = CreateMat(new Color(0.95f, 0.78f, 0.12f), 0.2f);
            CreateBoxMat("Garis_TK_1", new Vector3(6.8f, 0.025f, 1.35f), new Vector3(2.7f, 0.01f, 0.12f), matYellow);
            CreateBoxMat("Garis_TK_2", new Vector3(6.8f, 0.025f, -1.35f), new Vector3(2.7f, 0.01f, 0.12f), matYellow);
            CreateBoxMat("Garis_TK_3", new Vector3(5.45f, 0.025f, 0f), new Vector3(0.12f, 0.01f, 2.7f), matYellow);
            CreateBoxMat("Garis_TK_4", new Vector3(8.15f, 0.025f, 0f), new Vector3(0.12f, 0.01f, 2.7f), matYellow);

            // Papan Rambu TITIK KUMPUL + Pohon dekoratif
            BuildAssemblySign(new Vector3(8.3f, 0f, 1.6f));
            BuildStylizedTree(new Vector3(9.5f, 0f, -3.2f));
            BuildStylizedTree(new Vector3(9.8f, 0f, 3.2f));

            // 2. Dinding Rumah Diperluas (13m x 8m: Kamar Tidur + Ruang Keluarga + Dapur)
            GameObject wallsRoot = new GameObject("Struktur_Rumah");
            CreateBoxMat("Dinding_Belakang", new Vector3(-2.5f, 1.55f, 4f), new Vector3(13.2f, 3.1f, 0.2f), matWall, wallsRoot.transform);
            CreateBoxMat("Dinding_Kiri_Kamar", new Vector3(-9f, 1.55f, 0f), new Vector3(0.2f, 3.1f, 8f), matWall, wallsRoot.transform);
            CreateBoxMat("Dinding_Depan", new Vector3(-2.5f, 1.55f, -4f), new Vector3(13.2f, 3.1f, 0.2f), matWall, wallsRoot.transform);
            CreateBoxMat("Dinding_Kanan_Atas", new Vector3(4f, 1.55f, 2.25f), new Vector3(0.2f, 3.1f, 3.5f), matWall, wallsRoot.transform);
            CreateBoxMat("Dinding_Kanan_Bawah", new Vector3(4f, 1.55f, -2.25f), new Vector3(0.2f, 3.1f, 3.5f), matWall, wallsRoot.transform);
            CreateBoxMat("Dinding_Atas_Pintu", new Vector3(4f, 2.6f, 0f), new Vector3(0.2f, 1.0f, 1.1f), matWall, wallsRoot.transform);
            CreateBoxMat("Plafon_Atap", new Vector3(-2.5f, 3.12f, 0f), new Vector3(13.2f, 0.12f, 8.2f), CreateMat(new Color(0.96f, 0.96f, 0.96f), 0.05f), wallsRoot.transform);

            // Sekat pemisah Ruang Keluarga & Kamar Tidur (di X = -4, dengan bukaan pintu lebar di Z: -1.5..+0.1)
            CreateBoxMat("Sekat_Kamar_Atas", new Vector3(-4f, 1.55f, 2.05f), new Vector3(0.18f, 3.1f, 3.9f), matWall, wallsRoot.transform);
            CreateBoxMat("Sekat_Kamar_Bawah", new Vector3(-4f, 1.55f, -2.75f), new Vector3(0.18f, 3.1f, 2.5f), matWall, wallsRoot.transform);
            CreateBoxMat("Sekat_Kamar_Header", new Vector3(-4f, 2.62f, -0.7f), new Vector3(0.18f, 0.96f, 1.6f), matWall, wallsRoot.transform);
            CreateBoxMat("Kusen_Kamar_L", new Vector3(-4f, 1.08f, -1.48f), new Vector3(0.22f, 2.16f, 0.08f), matDarkWood, wallsRoot.transform);
            CreateBoxMat("Kusen_Kamar_R", new Vector3(-4f, 1.08f, 0.08f), new Vector3(0.22f, 2.16f, 0.08f), matDarkWood, wallsRoot.transform);
            CreateBoxMat("Kusen_Kamar_Top", new Vector3(-4f, 2.14f, -0.7f), new Vector3(0.22f, 0.08f, 1.64f), matDarkWood, wallsRoot.transform);
            CreateFloatingLabel(wallsRoot.transform, new Vector3(-3.86f, 2.38f, -0.7f), "KAMAR TIDUR", 0.0018f, Quaternion.Euler(0f, -90f, 0f));

            // Sekat pemisah Ruang Keluarga & Dapur
            CreateBoxMat("Sekat_Dapur", new Vector3(0.55f, 1.55f, 2.35f), new Vector3(0.16f, 3.1f, 3.1f), matWall, wallsRoot.transform);

            // Jendela Kamar Tidur & Dapur
            BuildWindow(new Vector3(-8.88f, 1.65f, 0f), Quaternion.Euler(0f, 90f, 0f), matTrim, wallsRoot.transform);
            BuildWindow(new Vector3(2.2f, 1.75f, 3.88f), Quaternion.identity, matTrim, wallsRoot.transform);

            // 3. GameManager
            GameObject gm = new GameObject("GameManager");
            EarthquakeSimulator quakeSim = gm.AddComponent<EarthquakeSimulator>();
            EvacuationManager evacMgr = gm.AddComponent<EvacuationManager>();
            SimulationUIController uiCtrl = gm.AddComponent<SimulationUIController>();
            AudioSource quakeAudio = gm.AddComponent<AudioSource>();
            quakeAudio.spatialBlend = 1f;

            // 4. Furnitur Ruang Keluarga (Sofa, Smart TV 65" tepat di depan sofa, Karpet, Lampu Gantung, Meja Pelindung)
            BuildSofa(new Vector3(-1.2f, 0f, -2.6f), matSofa, matDarkWood);
            BuildTVCabinet(new Vector3(-1.2f, 0f, 3.35f), matDarkWood, matMetal, Quaternion.Euler(0f, 90f, 0f));
            CreateBoxMat("Karpet_RuangKeluarga", new Vector3(-1.2f, 0.008f, -0.5f), new Vector3(3.2f, 0.012f, 2.6f), CreateMat(new Color(0.76f, 0.72f, 0.66f), 0.05f));

            // 4b. Ruangan Kamar Tidur + Tempat Tidur + Lemari + Karakter Ibu (Interaksi Karakter 3D)
            Transform ibuTarget = BuildBedroomAndMother(matWood, matDarkWood, matMetal, evacMgr);

            // Lampu gantung plafon dengan HingeJoint (berayun saat gempa!)
            Rigidbody lampRb = BuildHangingLamp(new Vector3(-1.2f, 3.05f, -0.2f), matMetal);

            // Meja Pelindung (Kayu Kokoh + ShelterTrigger)
            GameObject meja = BuildSturdyTable(new Vector3(-1.2f, 0f, -0.2f), matWood, matDarkWood, out ShelterZoneDetector shelterDetector);

            // 5. INTERAKSI 1: Mengambil & Memindahkan Objek (Kotak P3K -> Tas Siaga Bencana)
            GameObject tasSiaga = BuildEmergencyBackpack(new Vector3(-1.55f, 0.88f, -0.2f), evacMgr);
            GameObject kotakP3k = BuildFirstAidKit(new Vector3(-0.65f, 0.88f, -0.15f), tasSiaga.transform, evacMgr);

            // 6. INTERAKSI 2: Zona Dapur & Tombol Virtual (Kompor Gas + Tabung LPG, Panel MCB, & Alarm Gempa)
            BuildKitchenArea(
                matDarkWood, matMetal,
                out HazardSwitchInteractable gasSwitch,
                out HazardSwitchInteractable mcbSwitch,
                out Transform komporBtnTransform,
                out Transform mcbBtnTransform
            );

            // Tombol Uji Gempa Manual di dinding kiri (label menghadap ke dalam ruangan, tidak nabrak tembok!)
            GameObject tombolAlarm = CreateVirtualButton(
                "Tombol_Alarm_Gempa",
                new Vector3(-3.82f, 1.35f, 1.45f),
                null,
                "UJI GEMPA",
                Quaternion.Euler(0f, -90f, 0f),
                new Vector3(0.06f, 0.22f, 0f)
            );
            VirtualButtonInteractable alarmBtn = tombolAlarm.GetComponent<VirtualButtonInteractable>();
            UnityEventTools.AddPersistentListener(alarmBtn.onButtonPressed, quakeSim.TriggerEarthquake);

            // 7. INTERAKSI 3: Membuka Pintu Virtual (Pintu Evakuasi + Kusen + Gagang + Rambu EXIT)
            VirtualDoorInteractable doorInteract = BuildEvacuationDoor(new Vector3(4f, 0f, 0f), matWood, matDarkWood, matMetal);

            // 8. Rak Buku & Objek Dinamis (Buku berwarna + Vas yang jatuh saat gempa)
            Rigidbody[] dynamicRbs = BuildBookshelfAndProps(new Vector3(-3.45f, 0f, 2.55f), matWood, lampRb);

            // 9. INTERAKSI 4: Memilih Menu VR (World Space Canvas)
            CreateVRMenus(uiCtrl, out GameObject briefingPanel, out GameObject warningPanel, out GameObject scorePanel,
                out TMP_Text diffText, out TMP_Text scoreText, out TMP_Text timeText);

            // 10. Trigger Titik Kumpul Aman
            GameObject assemblyZone = new GameObject("Titik_Kumpul_Trigger");
            assemblyZone.transform.position = new Vector3(6.8f, 1f, 0f);
            BoxCollider assemblyCol = assemblyZone.AddComponent<BoxCollider>();
            assemblyCol.isTrigger = true;
            assemblyCol.size = new Vector3(2.8f, 2f, 2.8f);
            AssemblyPointTrigger assemblyTrig = assemblyZone.AddComponent<AssemblyPointTrigger>();
            SerializedObject soAsm = new SerializedObject(assemblyTrig);
            soAsm.FindProperty("evacuationManager").objectReferenceValue = evacMgr;
            soAsm.ApplyModifiedPropertiesWithoutUndo();

            // 11. Panah Petunjuk Objektif 3D Dinamis (7 langkah)
            BuildObjectivePointer(
                evacMgr, gasSwitch, mcbSwitch, doorInteract,
                briefingPanel.transform.parent,
                kotakP3k.transform,
                tasSiaga.transform,
                ibuTarget,
                komporBtnTransform,
                mcbBtnTransform,
                doorInteract.transform,
                assemblyZone.transform
            );

            // 11b. Mission Checklist HUD (5 langkah) di pojok kanan atas layar
            BuildMissionChecklistHUD(evacMgr, gasSwitch, mcbSwitch);

            // 12. Hubungkan Semua Referensi ke GameManager
            SerializedObject soQuake = new SerializedObject(quakeSim);
            SerializedProperty propsProp = soQuake.FindProperty("dynamicProps");
            propsProp.arraySize = dynamicRbs.Length;
            for (int i = 0; i < dynamicRbs.Length; i++)
            {
                propsProp.GetArrayElementAtIndex(i).objectReferenceValue = dynamicRbs[i];
            }
            soQuake.FindProperty("roomVisualRoot").objectReferenceValue = wallsRoot.transform;
            soQuake.FindProperty("roomLight").objectReferenceValue = ptLight;
            soQuake.FindProperty("earthquakeAudioSource").objectReferenceValue = quakeAudio;
            soQuake.ApplyModifiedPropertiesWithoutUndo();

            SerializedObject soEvac = new SerializedObject(evacMgr);
            soEvac.FindProperty("earthquakeSimulator").objectReferenceValue = quakeSim;
            soEvac.FindProperty("gasStoveSwitch").objectReferenceValue = gasSwitch;
            soEvac.FindProperty("electricalPanelSwitch").objectReferenceValue = mcbSwitch;
            soEvac.ApplyModifiedPropertiesWithoutUndo();

            SerializedObject soUI = new SerializedObject(uiCtrl);
            soUI.FindProperty("evacuationManager").objectReferenceValue = evacMgr;
            soUI.FindProperty("earthquakeSimulator").objectReferenceValue = quakeSim;
            soUI.FindProperty("briefingPanel").objectReferenceValue = briefingPanel;
            soUI.FindProperty("quakeWarningPanel").objectReferenceValue = warningPanel;
            soUI.FindProperty("scoreboardPanel").objectReferenceValue = scorePanel;
            soUI.FindProperty("difficultyText").objectReferenceValue = diffText;
            soUI.FindProperty("scoreText").objectReferenceValue = scoreText;
            soUI.FindProperty("timeText").objectReferenceValue = timeText;
            soUI.ApplyModifiedPropertiesWithoutUndo();

            if (!AssetDatabase.IsValidFolder("Assets/Scenes"))
            {
                AssetDatabase.CreateFolder("Assets", "Scenes");
            }
            EditorSceneManager.SaveScene(scene, "Assets/Scenes/MainSimulation.unity");
            Debug.Log("Scene 3D SiagaGempa VR (model multi-part + 6 interaksi VR lengkap) berhasil dibuat!");
        }

        // ==================== BUILDER MODEL 3D ====================

        private static GameObject BuildSturdyTable(Vector3 pos, Material topMat, Material legMat, out ShelterZoneDetector detector)
        {
            GameObject meja = new GameObject("Meja_Pelindung");
            meja.transform.position = pos;

            // Daun meja + bingkai
            CreateBoxMat("Daun_Meja", pos + new Vector3(0f, 0.80f, 0f), new Vector3(1.85f, 0.08f, 1.15f), topMat, meja.transform);
            CreateBoxMat("Rangka_Meja", pos + new Vector3(0f, 0.73f, 0f), new Vector3(1.65f, 0.07f, 0.95f), legMat, meja.transform);
            CreateBoxMat("Kaki_1", pos + new Vector3(-0.8f, 0.38f, 0.45f), new Vector3(0.09f, 0.76f, 0.09f), legMat, meja.transform);
            CreateBoxMat("Kaki_2", pos + new Vector3(0.8f, 0.38f, 0.45f), new Vector3(0.09f, 0.76f, 0.09f), legMat, meja.transform);
            CreateBoxMat("Kaki_3", pos + new Vector3(-0.8f, 0.38f, -0.45f), new Vector3(0.09f, 0.76f, 0.09f), legMat, meja.transform);
            CreateBoxMat("Kaki_4", pos + new Vector3(0.8f, 0.38f, -0.45f), new Vector3(0.09f, 0.76f, 0.09f), legMat, meja.transform);

            // Penanda zona aman di bawah meja
            CreateBoxMat("Zona_Berlindung_Marker", pos + new Vector3(0f, 0.016f, 0f), new Vector3(1.45f, 0.006f, 0.85f), CreateMat(new Color(0.24f, 0.65f, 0.34f), 0.1f), meja.transform);

            GameObject shelterTrigger = new GameObject("ShelterTrigger");
            shelterTrigger.transform.SetParent(meja.transform, false);
            shelterTrigger.transform.localPosition = new Vector3(0f, 0.4f, 0f);
            BoxCollider col = shelterTrigger.AddComponent<BoxCollider>();
            col.isTrigger = true;
            col.size = new Vector3(1.55f, 0.75f, 0.95f);
            detector = shelterTrigger.AddComponent<ShelterZoneDetector>();
            return meja;
        }

        private static GameObject BuildEmergencyBackpack(Vector3 pos, EvacuationManager evacMgr)
        {
            GameObject bag = new GameObject("Tas_Siaga_Bencana");
            bag.transform.position = pos;
            BoxCollider mainCol = bag.AddComponent<BoxCollider>();
            mainCol.size = new Vector3(0.36f, 0.44f, 0.24f);
            mainCol.center = new Vector3(0f, 0.22f, 0f);

            Material matRed = CreateMat(new Color(0.78f, 0.18f, 0.16f), 0.2f);
            Material matDark = CreateMat(new Color(0.18f, 0.18f, 0.2f), 0.2f);
            Material matWhite = CreateMat(Color.white, 0.1f);

            // Badan tas + saku depan + gagang + tali ransel + logo palang P3K
            CreateVisualPart(PrimitiveType.Cube, "Badan_Tas", bag.transform, new Vector3(0f, 0.22f, 0f), new Vector3(0.34f, 0.40f, 0.18f), matRed);
            CreateVisualPart(PrimitiveType.Cube, "Saku_Depan", bag.transform, new Vector3(0f, 0.14f, 0.11f), new Vector3(0.26f, 0.20f, 0.07f), matDark);
            CreateVisualPart(PrimitiveType.Cube, "Gagang_Atas", bag.transform, new Vector3(0f, 0.44f, 0f), new Vector3(0.14f, 0.04f, 0.04f), matDark);
            CreateVisualPart(PrimitiveType.Cube, "Tali_Kiri", bag.transform, new Vector3(-0.10f, 0.22f, -0.10f), new Vector3(0.05f, 0.34f, 0.03f), matDark);
            CreateVisualPart(PrimitiveType.Cube, "Tali_Kanan", bag.transform, new Vector3(0.10f, 0.22f, -0.10f), new Vector3(0.05f, 0.34f, 0.03f), matDark);
            // Emblem Palang Putih (P3K/Siaga)
            CreateVisualPart(PrimitiveType.Cube, "Palang_H", bag.transform, new Vector3(0f, 0.15f, 0.148f), new Vector3(0.10f, 0.03f, 0.01f), matWhite);
            CreateVisualPart(PrimitiveType.Cube, "Palang_V", bag.transform, new Vector3(0f, 0.15f, 0.148f), new Vector3(0.03f, 0.10f, 0.01f), matWhite);

            CreateFloatingLabel(bag.transform, new Vector3(0f, 0.56f, 0f), "TAS SIAGA", 0.0018f);

            GrabbableItemInteractable grab = bag.AddComponent<GrabbableItemInteractable>();
            SerializedObject so = new SerializedObject(grab);
            so.FindProperty("isEmergencyBag").boolValue = true;
            so.FindProperty("evacuationManager").objectReferenceValue = evacMgr;
            so.ApplyModifiedPropertiesWithoutUndo();
            return bag;
        }

        private static GameObject BuildFirstAidKit(Vector3 pos, Transform bagTarget, EvacuationManager evacMgr)
        {
            GameObject kit = new GameObject("Kotak_P3K");
            kit.transform.position = pos;
            BoxCollider col = kit.AddComponent<BoxCollider>();
            col.size = new Vector3(0.30f, 0.22f, 0.24f);
            col.center = new Vector3(0f, 0.10f, 0f);

            Material matWhite = CreateMat(new Color(0.96f, 0.96f, 0.96f), 0.45f);
            Material matRed = CreateMat(new Color(0.84f, 0.14f, 0.14f), 0.35f);
            Material matLatch = CreateMat(new Color(0.70f, 0.72f, 0.75f), 0.7f, 0.6f);

            // Bodi kotak P3K putih + pegangan merah + pengunci + palang merah (+) di atas & depan
            CreateVisualPart(PrimitiveType.Cube, "Bodi_P3K", kit.transform, new Vector3(0f, 0.09f, 0f), new Vector3(0.28f, 0.16f, 0.20f), matWhite);
            CreateVisualPart(PrimitiveType.Cube, "Gagang_P3K", kit.transform, new Vector3(0f, 0.19f, 0f), new Vector3(0.11f, 0.03f, 0.03f), matRed);
            CreateVisualPart(PrimitiveType.Cube, "Kunci_L", kit.transform, new Vector3(-0.08f, 0.11f, -0.102f), new Vector3(0.03f, 0.04f, 0.015f), matLatch);
            CreateVisualPart(PrimitiveType.Cube, "Kunci_R", kit.transform, new Vector3(0.08f, 0.11f, -0.102f), new Vector3(0.03f, 0.04f, 0.015f), matLatch);
            // Palang merah di tutup atas
            CreateVisualPart(PrimitiveType.Cube, "Palang_Atas_H", kit.transform, new Vector3(0f, 0.172f, 0f), new Vector3(0.11f, 0.008f, 0.032f), matRed);
            CreateVisualPart(PrimitiveType.Cube, "Palang_Atas_V", kit.transform, new Vector3(0f, 0.172f, 0f), new Vector3(0.032f, 0.008f, 0.11f), matRed);
            // Palang merah di sisi depan
            CreateVisualPart(PrimitiveType.Cube, "Palang_Depan_H", kit.transform, new Vector3(0f, 0.085f, -0.103f), new Vector3(0.09f, 0.026f, 0.008f), matRed);
            CreateVisualPart(PrimitiveType.Cube, "Palang_Depan_V", kit.transform, new Vector3(0f, 0.085f, -0.103f), new Vector3(0.026f, 0.09f, 0.008f), matRed);

            CreateFloatingLabel(kit.transform, new Vector3(0f, 0.30f, 0f), "KOTAK P3K", 0.0016f);

            kit.AddComponent<GrabbableItemInteractable>();

            FirstAidPackingDetector packer = kit.AddComponent<FirstAidPackingDetector>();
            SerializedObject so = new SerializedObject(packer);
            so.FindProperty("emergencyBagTarget").objectReferenceValue = bagTarget;
            so.FindProperty("evacuationManager").objectReferenceValue = evacMgr;
            so.ApplyModifiedPropertiesWithoutUndo();
            return kit;
        }

        private static void BuildSofa(Vector3 pos, Material fabricMat, Material woodMat)
        {
            GameObject sofa = new GameObject("Sofa_RuangKeluarga");
            sofa.transform.position = pos;
            CreateBoxMat("Dudukan_Sofa", pos + new Vector3(0f, 0.28f, 0f), new Vector3(2.1f, 0.26f, 0.85f), fabricMat, sofa.transform);
            CreateBoxMat("Sandaran_Sofa", pos + new Vector3(0f, 0.64f, -0.32f), new Vector3(2.1f, 0.55f, 0.22f), fabricMat, sofa.transform);
            CreateBoxMat("Sandaran_Tangan_L", pos + new Vector3(-0.96f, 0.44f, 0f), new Vector3(0.18f, 0.44f, 0.85f), fabricMat, sofa.transform);
            CreateBoxMat("Sandaran_Tangan_R", pos + new Vector3(0.96f, 0.44f, 0f), new Vector3(0.18f, 0.44f, 0.85f), fabricMat, sofa.transform);
            CreateBoxMat("Bantal_1", pos + new Vector3(-0.55f, 0.48f, -0.14f), new Vector3(0.38f, 0.30f, 0.14f), CreateMat(new Color(0.84f, 0.78f, 0.68f), 0.1f), sofa.transform);
            CreateBoxMat("Bantal_2", pos + new Vector3(0.55f, 0.48f, -0.14f), new Vector3(0.38f, 0.30f, 0.14f), CreateMat(new Color(0.84f, 0.78f, 0.68f), 0.1f), sofa.transform);
            CreateBoxMat("Dasar_Kayu_Sofa", pos + new Vector3(0f, 0.10f, 0f), new Vector3(2.0f, 0.12f, 0.78f), woodMat, sofa.transform);
        }

        private static void BuildTVCabinet(Vector3 pos, Material woodMat, Material metalMat, Quaternion? rot = null)
        {
            GameObject tvUnit = new GameObject("Meja_TV_dan_Televisi");
            tvUnit.transform.position = pos;
            if (rot.HasValue) tvUnit.transform.rotation = rot.Value;
            CreateVisualPart(PrimitiveType.Cube, "Kabinet_TV", tvUnit.transform, new Vector3(0f, 0.28f, 0f), new Vector3(0.52f, 0.56f, 2.15f), woodMat);
            CreateVisualPart(PrimitiveType.Cube, "Stand_TV", tvUnit.transform, new Vector3(0f, 0.66f, 0f), new Vector3(0.18f, 0.20f, 0.52f), metalMat);
            CreateVisualPart(PrimitiveType.Cube, "Frame_TV", tvUnit.transform, new Vector3(0f, 1.38f, 0f), new Vector3(0.08f, 1.18f, 1.94f), CreateMat(new Color(0.09f, 0.09f, 0.11f), 0.45f));
            CreateVisualPart(PrimitiveType.Cube, "Layar_TV", tvUnit.transform, new Vector3(0.045f, 1.38f, 0f), new Vector3(0.01f, 1.06f, 1.82f), CreateMat(new Color(0.12f, 0.15f, 0.20f), 0.85f));
        }

        private static Transform BuildBedroomAndMother(Material woodMat, Material darkWoodMat, Material metalMat, EvacuationManager evacMgr)
        {
            GameObject bedroom = new GameObject("Zona_Kamar_Tidur");

            // 1. Tempat Tidur (Rangka kayu, headboard, kasur putih, selimut biru lembut, 2 bantal)
            GameObject bed = new GameObject("Tempat_Tidur");
            bed.transform.SetParent(bedroom.transform, false);
            bed.transform.position = new Vector3(-7.3f, 0f, 0.6f);

            CreateVisualPart(PrimitiveType.Cube, "Rangka_Kasur", bed.transform, new Vector3(0f, 0.22f, 0f), new Vector3(2.2f, 0.28f, 1.75f), darkWoodMat);
            CreateVisualPart(PrimitiveType.Cube, "Headboard", bed.transform, new Vector3(-1.05f, 0.68f, 0f), new Vector3(0.12f, 1.05f, 1.82f), darkWoodMat);
            CreateVisualPart(PrimitiveType.Cube, "Kasur_Putih", bed.transform, new Vector3(0.04f, 0.45f, 0f), new Vector3(2.05f, 0.22f, 1.62f), CreateMat(new Color(0.96f, 0.96f, 0.95f), 0.1f));
            CreateVisualPart(PrimitiveType.Cube, "Selimut_Biru", bed.transform, new Vector3(0.28f, 0.48f, 0f), new Vector3(1.52f, 0.23f, 1.66f), CreateMat(new Color(0.32f, 0.52f, 0.72f), 0.1f));
            CreateVisualPart(PrimitiveType.Cube, "Bantal_1", bed.transform, new Vector3(-0.74f, 0.62f, -0.38f), new Vector3(0.36f, 0.14f, 0.60f), CreateMat(Color.white, 0.1f));
            CreateVisualPart(PrimitiveType.Cube, "Bantal_2", bed.transform, new Vector3(-0.74f, 0.62f, 0.38f), new Vector3(0.36f, 0.14f, 0.60f), CreateMat(Color.white, 0.1f));

            // 2. Meja Nakas & Lampu Tidur di samping tempat tidur
            GameObject nakas = new GameObject("Meja_Nakas_Lampu");
            nakas.transform.SetParent(bedroom.transform, false);
            nakas.transform.position = new Vector3(-8.1f, 0f, -0.78f);
            CreateVisualPart(PrimitiveType.Cube, "Bodi_Nakas", nakas.transform, new Vector3(0f, 0.28f, 0f), new Vector3(0.50f, 0.56f, 0.50f), woodMat);
            CreateVisualPart(PrimitiveType.Cylinder, "Tiang_LampuTidur", nakas.transform, new Vector3(0f, 0.68f, 0f), new Vector3(0.04f, 0.12f, 0.04f), metalMat);
            CreateVisualPart(PrimitiveType.Cylinder, "Kap_LampuTidur", nakas.transform, new Vector3(0f, 0.84f, 0f), new Vector3(0.24f, 0.11f, 0.24f), CreateMat(new Color(0.98f, 0.90f, 0.70f), 0.4f));

            // 3. Lemari Pakaian Kayu di sudut belakang kamar
            GameObject lemari = new GameObject("Lemari_Pakaian");
            lemari.transform.SetParent(bedroom.transform, false);
            lemari.transform.position = new Vector3(-6.4f, 0f, 3.45f);
            CreateVisualPart(PrimitiveType.Cube, "Bodi_Lemari", lemari.transform, new Vector3(0f, 1.05f, 0f), new Vector3(1.65f, 2.1f, 0.62f), darkWoodMat);
            CreateVisualPart(PrimitiveType.Cube, "Garis_Pintu_Lemari", lemari.transform, new Vector3(0f, 1.05f, -0.315f), new Vector3(0.02f, 2.0f, 0.01f), CreateMat(new Color(0.18f, 0.12f, 0.08f), 0.2f));
            CreateVisualPart(PrimitiveType.Cube, "Handle_Lemari_L", lemari.transform, new Vector3(-0.09f, 1.05f, -0.33f), new Vector3(0.03f, 0.18f, 0.04f), metalMat);
            CreateVisualPart(PrimitiveType.Cube, "Handle_Lemari_R", lemari.transform, new Vector3(0.09f, 1.05f, -0.33f), new Vector3(0.03f, 0.18f, 0.04f), metalMat);

            // 4. Karakter 3D Ibu sedang istirahat telentang rapi (kepala tepat di atas bantal, menghadap langit-langit!)
            GameObject ibuRoot = new GameObject("Karakter_Ibu");
            ibuRoot.transform.SetParent(bedroom.transform, false);
            ibuRoot.transform.position = new Vector3(-6.65f, 0.72f, 0.22f);

            // Collider besar agar mudah diklik dari pintu kamar atau samping kasur
            BoxCollider ibuCol = ibuRoot.AddComponent<BoxCollider>();
            ibuCol.size = new Vector3(1.65f, 0.85f, 0.90f);
            ibuCol.center = new Vector3(-0.70f, 0.15f, 0f);

            // Pivot tubuh Ibu: forward (+Z, wajah/dada) menghadap atas (+Y), up (+Y, kepala) ke arah bantal (-X)
            GameObject ibuBody = new GameObject("Body_Ibu_Pivot");
            ibuBody.transform.SetParent(ibuRoot.transform, false);
            ibuBody.transform.localPosition = Vector3.zero;
            ibuBody.transform.localRotation = Quaternion.LookRotation(Vector3.up, Vector3.left);

            Material matBaju = CreateMat(new Color(0.68f, 0.34f, 0.52f), 0.15f);   // gamis/baju ungu pastel
            Material matHijab = CreateMat(new Color(0.88f, 0.72f, 0.78f), 0.15f);  // hijab merah muda lembut
            Material matKulit = CreateMat(new Color(0.90f, 0.76f, 0.64f), 0.15f);

            CreateVisualPart(PrimitiveType.Cylinder, "Kaki_Ibu_L", ibuBody.transform, new Vector3(-0.10f, 0.34f, 0f), new Vector3(0.13f, 0.34f, 0.13f), matBaju);
            CreateVisualPart(PrimitiveType.Cylinder, "Kaki_Ibu_R", ibuBody.transform, new Vector3(0.10f, 0.34f, 0f), new Vector3(0.13f, 0.34f, 0.13f), matBaju);
            CreateVisualPart(PrimitiveType.Cube, "Badan_Ibu", ibuBody.transform, new Vector3(0f, 0.92f, 0f), new Vector3(0.38f, 0.56f, 0.22f), matBaju);
            CreateVisualPart(PrimitiveType.Cylinder, "Lengan_Ibu_L", ibuBody.transform, new Vector3(-0.24f, 0.88f, 0f), new Vector3(0.10f, 0.24f, 0.10f), matBaju);
            CreateVisualPart(PrimitiveType.Cylinder, "Lengan_Ibu_R", ibuBody.transform, new Vector3(0.24f, 0.88f, 0f), new Vector3(0.10f, 0.24f, 0.10f), matBaju);
            CreateVisualPart(PrimitiveType.Sphere, "Kepala_Ibu", ibuBody.transform, new Vector3(0f, 1.38f, 0f), new Vector3(0.26f, 0.28f, 0.26f), matKulit);
            CreateVisualPart(PrimitiveType.Sphere, "Hijab_Ibu", ibuBody.transform, new Vector3(0f, 1.41f, -0.02f), new Vector3(0.30f, 0.30f, 0.28f), matHijab);

            // Balon dialog tepat di atas kasur saat tidur (otomatis naik saat Ibu berdiri)
            GameObject dlgCanvas = CreateWorldCanvas("Dialog_Ibu_Canvas", ibuRoot.transform, new Vector3(-0.6f, 0.85f, 0f), new Vector2(460f, 115f), 0.0022f, interactive: false);
            dlgCanvas.transform.localRotation = Quaternion.Euler(0f, 90f, 0f);
            GameObject dlgBg = CreatePanel(dlgCanvas.transform, "BG", new Color(0.12f, 0.14f, 0.20f, 0.92f), raycastTarget: false);
            TMP_Text dlgTxt = CreateTMPText(dlgBg.transform, "Txt", "Ibu sedang istirahat (Zzz...)\nKlik Ibu untuk membangunkan!", 22, Color.white, Vector2.zero, new Vector2(410f, 95f));
            dlgTxt.raycastTarget = false;

            MotherCharacterInteractable motherScript = ibuRoot.AddComponent<MotherCharacterInteractable>();
            SerializedObject soMother = new SerializedObject(motherScript);
            soMother.FindProperty("evacuationManager").objectReferenceValue = evacMgr;
            soMother.FindProperty("bodyPivot").objectReferenceValue = ibuBody.transform;
            soMother.FindProperty("dialogueText").objectReferenceValue = dlgTxt;
            soMother.ApplyModifiedPropertiesWithoutUndo();

            return ibuRoot.transform;
        }

        private static Rigidbody BuildHangingLamp(Vector3 ceilingPos, Material metalMat)
        {
            GameObject anchor = new GameObject("Lampu_Gantung_Anchor");
            anchor.transform.position = ceilingPos;
            Rigidbody anchorRb = anchor.AddComponent<Rigidbody>();
            anchorRb.isKinematic = true;

            GameObject lamp = new GameObject("Lampu_Gantung");
            lamp.transform.position = ceilingPos + new Vector3(0f, -0.55f, 0f);
            Rigidbody rb = lamp.AddComponent<Rigidbody>();
            rb.mass = 0.6f;
            rb.linearDamping = 0.5f;

            HingeJoint hinge = lamp.AddComponent<HingeJoint>();
            hinge.connectedBody = anchorRb;
            hinge.anchor = new Vector3(0f, 0.55f, 0f);
            hinge.axis = Vector3.forward;

            CreateVisualPart(PrimitiveType.Cylinder, "Kabel_Lampu", lamp.transform, new Vector3(0f, 0.28f, 0f), new Vector3(0.02f, 0.28f, 0.02f), metalMat);
            CreateVisualPart(PrimitiveType.Cylinder, "Kap_Lampu", lamp.transform, new Vector3(0f, 0f, 0f), new Vector3(0.42f, 0.09f, 0.42f), CreateMat(new Color(0.25f, 0.25f, 0.28f), 0.4f));
            CreateVisualPart(PrimitiveType.Sphere, "Bohlam", lamp.transform, new Vector3(0f, -0.07f, 0f), new Vector3(0.14f, 0.14f, 0.14f), CreateMat(new Color(1f, 0.96f, 0.80f), 0.9f));
            return rb;
        }

        private static void BuildKitchenArea(
            Material counterMat, Material metalMat,
            out HazardSwitchInteractable gasSwitch,
            out HazardSwitchInteractable mcbSwitch,
            out Transform komporBtnTransform,
            out Transform mcbBtnTransform)
        {
            GameObject kitchen = new GameObject("Zona_Dapur");

            // Meja Dapur (L-shape)
            CreateBoxMat("Meja_Dapur_Utama", new Vector3(2.4f, 0.42f, 3.45f), new Vector3(2.9f, 0.84f, 0.80f), counterMat, kitchen.transform);
            CreateBoxMat("Top_Granit_Dapur", new Vector3(2.4f, 0.86f, 3.45f), new Vector3(2.96f, 0.06f, 0.86f), CreateMat(new Color(0.84f, 0.84f, 0.82f), 0.6f), kitchen.transform);
            CreateBoxMat("Bak_Cuci_Piring", new Vector3(1.45f, 0.895f, 3.45f), new Vector3(0.56f, 0.02f, 0.44f), metalMat, kitchen.transform);

            // Kompor Gas 2 Tungku Detail (parent scale 1,1,1 agar semua detail tidak gepeng!)
            Material matDarkIron = CreateMat(new Color(0.14f, 0.14f, 0.16f), 0.35f, 0.4f);
            Material matBrass = CreateMat(new Color(0.82f, 0.66f, 0.24f), 0.7f, 0.8f);
            GameObject kompor = new GameObject("Kompor_Gas");
            kompor.transform.SetParent(kitchen.transform, false);
            kompor.transform.position = new Vector3(2.75f, 0.94f, 3.45f);

            // Bodi stainless kompor
            CreateVisualPart(PrimitiveType.Cube, "Bodi_Kompor", kompor.transform, Vector3.zero, new Vector3(0.92f, 0.11f, 0.54f), metalMat);
            // Tungku kiri & kanan + tatakan silang besi + knob putar depan
            for (int side = -1; side <= 1; side += 2)
            {
                float xOff = side * 0.23f;
                CreateVisualPart(PrimitiveType.Cylinder, $"Tungku_{side}", kompor.transform, new Vector3(xOff, 0.062f, 0.02f), new Vector3(0.22f, 0.015f, 0.22f), matDarkIron);
                CreateVisualPart(PrimitiveType.Cube, $"Tatakan_A_{side}", kompor.transform, new Vector3(xOff, 0.082f, 0.02f), new Vector3(0.28f, 0.018f, 0.025f), matDarkIron);
                CreateVisualPart(PrimitiveType.Cube, $"Tatakan_B_{side}", kompor.transform, new Vector3(xOff, 0.082f, 0.02f), new Vector3(0.025f, 0.018f, 0.28f), matDarkIron);
                CreateVisualPart(PrimitiveType.Cylinder, $"Knob_{side}", kompor.transform, new Vector3(xOff, 0f, -0.28f), new Vector3(0.055f, 0.025f, 0.055f), matDarkIron, Quaternion.Euler(90f, 0f, 0f));
            }
            // Panci masak + tutup di atas tungku kiri
            CreateVisualPart(PrimitiveType.Cylinder, "Panci_Masak", kompor.transform, new Vector3(-0.23f, 0.175f, 0.02f), new Vector3(0.25f, 0.09f, 0.25f), CreateMat(new Color(0.68f, 0.72f, 0.76f), 0.75f, 0.7f));
            CreateVisualPart(PrimitiveType.Sphere, "Tutup_Knob_Panci", kompor.transform, new Vector3(-0.23f, 0.275f, 0.02f), new Vector3(0.05f, 0.04f, 0.05f), matDarkIron);
            CreateVisualPart(PrimitiveType.Cube, "Gagang_Panci", kompor.transform, new Vector3(-0.43f, 0.195f, 0.02f), new Vector3(0.18f, 0.025f, 0.035f), matDarkIron);

            // Visual Api Kompor (oranye + inti biru)
            GameObject apiKompor = new GameObject("Visual_Api_Kompor");
            apiKompor.transform.SetParent(kompor.transform, false);
            apiKompor.transform.localPosition = new Vector3(-0.23f, 0.088f, 0.02f);
            CreateVisualPart(PrimitiveType.Sphere, "Api_Luar", apiKompor.transform, Vector3.zero, new Vector3(0.19f, 0.065f, 0.19f), CreateMat(new Color(1f, 0.45f, 0.06f), 0.9f));
            CreateVisualPart(PrimitiveType.Sphere, "Api_Biru", apiKompor.transform, new Vector3(0f, -0.01f, 0f), new Vector3(0.14f, 0.045f, 0.14f), CreateMat(new Color(0.2f, 0.6f, 1f), 0.9f));

            gasSwitch = kompor.AddComponent<HazardSwitchInteractable>();
            WireHazardSwitch(gasSwitch, HazardSwitchInteractable.HazardType.GasStove, apiKompor);

            // Tabung Gas LPG 3kg (Hijau) + Regulator Kuningan + Selang Hitam
            GameObject lpg = new GameObject("Tabung_LPG");
            lpg.transform.SetParent(kitchen.transform);
            lpg.transform.position = new Vector3(3.55f, 0f, 2.75f);
            Material matLpg = CreateMat(new Color(0.26f, 0.64f, 0.32f), 0.45f);
            CreateVisualPart(PrimitiveType.Cylinder, "Bodi_LPG", lpg.transform, new Vector3(0f, 0.24f, 0f), new Vector3(0.28f, 0.22f, 0.28f), matLpg);
            CreateVisualPart(PrimitiveType.Sphere, "Bahu_LPG", lpg.transform, new Vector3(0f, 0.43f, 0f), new Vector3(0.27f, 0.14f, 0.27f), matLpg);
            CreateVisualPart(PrimitiveType.Cylinder, "Cincin_Atas_LPG", lpg.transform, new Vector3(0f, 0.52f, 0f), new Vector3(0.16f, 0.05f, 0.16f), matLpg);
            CreateVisualPart(PrimitiveType.Cylinder, "Regulator_LPG", lpg.transform, new Vector3(0f, 0.56f, 0f), new Vector3(0.06f, 0.05f, 0.06f), matBrass);
            CreateBoxMat("Selang_Gas", new Vector3(3.35f, 0.72f, 3.12f), new Vector3(0.03f, 0.03f, 0.78f), matDarkIron, kitchen.transform);

            // Tombol Virtual Matikan Kompor + collider besar di seluruh kompor agar super mudah diklik!
            BoxCollider komporCol = kompor.AddComponent<BoxCollider>();
            komporCol.size = new Vector3(0.95f, 0.35f, 0.60f);
            komporCol.center = new Vector3(0f, 0.12f, 0f);
            VirtualButtonInteractable komporDirectBtn = kompor.AddComponent<VirtualButtonInteractable>();
            SerializedObject soKDir = new SerializedObject(komporDirectBtn);
            soKDir.FindProperty("linkedHazardSwitch").objectReferenceValue = gasSwitch;
            soKDir.FindProperty("pressedOffset").vector3Value = Vector3.zero;
            soKDir.ApplyModifiedPropertiesWithoutUndo();

            GameObject komporBtn = CreateVirtualButton("Tombol_Matikan_Kompor", new Vector3(2.98f, 0.96f, 3.05f), gasSwitch, "MATIKAN KOMPOR");
            komporBtnTransform = komporBtn.transform;

            // Panel Listrik MCB Detail (parent scale 1,1,1 agar 4 saklar MCB & DIN rail terlihat jelas!)
            GameObject panelMcb = new GameObject("Panel_Listrik_MCB");
            panelMcb.transform.SetParent(kitchen.transform, false);
            panelMcb.transform.position = new Vector3(3.84f, 1.55f, 2.2f);

            CreateVisualPart(PrimitiveType.Cube, "Box_MCB", panelMcb.transform, Vector3.zero, new Vector3(0.14f, 0.58f, 0.44f), CreateMat(new Color(0.76f, 0.79f, 0.82f), 0.45f, 0.3f));
            CreateVisualPart(PrimitiveType.Cube, "Rongga_Dalam_MCB", panelMcb.transform, new Vector3(-0.065f, 0f, 0f), new Vector3(0.03f, 0.48f, 0.36f), CreateMat(new Color(0.16f, 0.18f, 0.22f), 0.3f));
            CreateVisualPart(PrimitiveType.Cube, "DIN_Rail", panelMcb.transform, new Vector3(-0.075f, 0.04f, 0f), new Vector3(0.02f, 0.04f, 0.32f), metalMat);
            Material matMcbBody = CreateMat(new Color(0.92f, 0.92f, 0.94f), 0.3f);
            Material matBreakerToggle = CreateMat(new Color(0.14f, 0.45f, 0.85f), 0.4f);
            for (int m = 0; m < 4; m++)
            {
                float zOff = -0.11f + m * 0.073f;
                CreateVisualPart(PrimitiveType.Cube, $"MCB_Modul_{m + 1}", panelMcb.transform, new Vector3(-0.088f, 0.04f, zOff), new Vector3(0.045f, 0.13f, 0.056f), matMcbBody);
                CreateVisualPart(PrimitiveType.Cube, $"MCB_Tuas_{m + 1}", panelMcb.transform, new Vector3(-0.115f, 0.06f, zOff), new Vector3(0.032f, 0.025f, 0.036f), matBreakerToggle);
            }
            CreateVisualPart(PrimitiveType.Cube, "Badge_Bahaya_Listrik", panelMcb.transform, new Vector3(-0.082f, 0.19f, -0.09f), new Vector3(0.015f, 0.075f, 0.075f), CreateMat(new Color(0.98f, 0.80f, 0.08f), 0.3f), Quaternion.Euler(45f, 0f, 0f));
            CreateVisualPart(PrimitiveType.Cylinder, "Pipa_Kabel_1", panelMcb.transform, new Vector3(0f, 0.92f, -0.09f), new Vector3(0.035f, 0.65f, 0.035f), metalMat);
            CreateVisualPart(PrimitiveType.Cylinder, "Pipa_Kabel_2", panelMcb.transform, new Vector3(0f, 0.92f, 0.09f), new Vector3(0.035f, 0.65f, 0.035f), metalMat);

            GameObject lampuMcb = CreateVisualPart(PrimitiveType.Sphere, "Visual_Indikator_Listrik", panelMcb.transform, new Vector3(-0.09f, 0.19f, 0.09f), new Vector3(0.06f, 0.06f, 0.06f), CreateMat(new Color(1f, 0.22f, 0.12f), 0.9f));
            mcbSwitch = panelMcb.AddComponent<HazardSwitchInteractable>();
            WireHazardSwitch(mcbSwitch, HazardSwitchInteractable.HazardType.ElectricalPanel, lampuMcb);

            // Collider besar di seluruh Panel MCB + Tombol Merah agar super mudah diklik dari jauh/dekat!
            BoxCollider mcbCol = panelMcb.AddComponent<BoxCollider>();
            mcbCol.size = new Vector3(0.28f, 0.64f, 0.50f);
            VirtualButtonInteractable mcbDirectBtn = panelMcb.AddComponent<VirtualButtonInteractable>();
            SerializedObject soMDir = new SerializedObject(mcbDirectBtn);
            soMDir.FindProperty("linkedHazardSwitch").objectReferenceValue = mcbSwitch;
            soMDir.FindProperty("pressedOffset").vector3Value = Vector3.zero;
            soMDir.ApplyModifiedPropertiesWithoutUndo();

            GameObject mcbBtn = CreateVirtualButton(
                "Tombol_Matikan_MCB",
                new Vector3(3.68f, 1.38f, 2.2f),
                mcbSwitch,
                "MATIKAN MCB",
                Quaternion.Euler(0f, 90f, 0f),
                new Vector3(-0.02f, 0.54f, 0f)
            );
            mcbBtnTransform = mcbBtn.transform;
        }

        private static VirtualDoorInteractable BuildEvacuationDoor(Vector3 doorCenter, Material woodMat, Material frameMat, Material metalMat)
        {
            GameObject frameRoot = new GameObject("Kusen_Pintu_Evakuasi");
            CreateBoxMat("Kusen_Kiri", doorCenter + new Vector3(0f, 1.05f, -0.54f), new Vector3(0.24f, 2.15f, 0.08f), frameMat, frameRoot.transform);
            CreateBoxMat("Kusen_Kanan", doorCenter + new Vector3(0f, 1.05f, 0.54f), new Vector3(0.24f, 2.15f, 0.08f), frameMat, frameRoot.transform);
            CreateBoxMat("Kusen_Atas", doorCenter + new Vector3(0f, 2.12f, 0f), new Vector3(0.24f, 0.10f, 1.16f), frameMat, frameRoot.transform);

            // Rambu EXIT hijau di atas pintu
            GameObject exitSign = CreateBoxMat("Rambu_EXIT", doorCenter + new Vector3(-0.14f, 2.38f, 0f), new Vector3(0.05f, 0.24f, 0.68f), CreateMat(new Color(0.12f, 0.62f, 0.28f), 0.3f), frameRoot.transform);
            CreateFloatingLabel(exitSign.transform, new Vector3(-0.04f, 0f, 0f), "EXIT / EVAKUASI", 0.002f, Quaternion.Euler(0f, -90f, 0f));

            // Pivot & Daun Pintu
            GameObject pintuPivot = new GameObject("Pintu_Evakuasi_Pivot");
            pintuPivot.transform.position = doorCenter + new Vector3(0f, 0f, -0.5f);

            GameObject daunPintu = CreateBoxMat("Pintu_Evakuasi", doorCenter + new Vector3(0f, 1.04f, 0f), new Vector3(0.08f, 2.06f, 0.98f), woodMat, pintuPivot.transform);
            CreateVisualPart(PrimitiveType.Cube, "Panel_Pintu_Atas", daunPintu.transform, new Vector3(0f, 0.42f, 0f), new Vector3(0.10f, 0.70f, 0.66f), frameMat);
            CreateVisualPart(PrimitiveType.Cube, "Panel_Pintu_Bawah", daunPintu.transform, new Vector3(0f, -0.42f, 0f), new Vector3(0.10f, 0.70f, 0.66f), frameMat);
            CreateVisualPart(PrimitiveType.Cube, "Gagang_Pintu_Dalam", daunPintu.transform, new Vector3(-0.08f, -0.05f, 0.36f), new Vector3(0.08f, 0.05f, 0.16f), metalMat);
            CreateVisualPart(PrimitiveType.Cube, "Gagang_Pintu_Luar", daunPintu.transform, new Vector3(0.08f, -0.05f, 0.36f), new Vector3(0.08f, 0.05f, 0.16f), metalMat);

            VirtualDoorInteractable doorInteract = daunPintu.AddComponent<VirtualDoorInteractable>();
            SerializedObject soDoor = new SerializedObject(doorInteract);
            soDoor.FindProperty("doorPivot").objectReferenceValue = pintuPivot.transform;
            soDoor.ApplyModifiedPropertiesWithoutUndo();
            return doorInteract;
        }

        private static void BuildObjectivePointer(
            EvacuationManager evacMgr,
            HazardSwitchInteractable gasSwitch,
            HazardSwitchInteractable mcbSwitch,
            VirtualDoorInteractable doorInteract,
            Transform menuTarget,
            Transform p3kTarget,
            Transform tasTarget,
            Transform ibuTarget,
            Transform komporTarget,
            Transform mcbTarget,
            Transform pintuTarget,
            Transform titikKumpulTarget)
        {
            GameObject pointerRoot = new GameObject("Panah_Petunjuk_Objektif");
            GameObject visual = new GameObject("Visual_Panah");
            visual.transform.SetParent(pointerRoot.transform, false);

            Material matArrow = CreateMat(new Color(0.98f, 0.78f, 0.08f), 0.5f);
            CreateVisualPart(PrimitiveType.Cylinder, "Batang_Panah", visual.transform, new Vector3(0f, 0.20f, 0f), new Vector3(0.07f, 0.15f, 0.07f), matArrow);
            CreateVisualPart(PrimitiveType.Cube, "Ujung_Panah", visual.transform, new Vector3(0f, 0.02f, 0f), new Vector3(0.18f, 0.18f, 0.07f), matArrow, Quaternion.Euler(0f, 0f, 45f));

            GameObject canvas = CreateWorldCanvas("Label_Petunjuk_Canvas", visual.transform, new Vector3(0f, 0.52f, 0f), new Vector2(440f, 80f), 0.0022f, interactive: false);
            GameObject bg = CreatePanel(canvas.transform, "BG", new Color(0.10f, 0.12f, 0.16f, 0.90f), raycastTarget: false);
            TMP_Text txt = CreateTMPText(bg.transform, "Txt", "1. KLIK MULAI SIMULASI", 24, new Color(1f, 0.88f, 0.25f), Vector2.zero, new Vector2(420f, 70f));
            txt.raycastTarget = false;

            ObjectivePointerGuide guide = pointerRoot.AddComponent<ObjectivePointerGuide>();
            SerializedObject so = new SerializedObject(guide);
            so.FindProperty("evacuationManager").objectReferenceValue = evacMgr;
            so.FindProperty("gasSwitch").objectReferenceValue = gasSwitch;
            so.FindProperty("mcbSwitch").objectReferenceValue = mcbSwitch;
            so.FindProperty("doorInteractable").objectReferenceValue = doorInteract;
            so.FindProperty("menuTarget").objectReferenceValue = menuTarget;
            so.FindProperty("p3kTarget").objectReferenceValue = p3kTarget;
            so.FindProperty("tasTarget").objectReferenceValue = tasTarget;
            so.FindProperty("ibuTarget").objectReferenceValue = ibuTarget;
            so.FindProperty("komporTarget").objectReferenceValue = komporTarget;
            so.FindProperty("mcbTarget").objectReferenceValue = mcbTarget;
            so.FindProperty("pintuTarget").objectReferenceValue = pintuTarget;
            so.FindProperty("titikKumpulTarget").objectReferenceValue = titikKumpulTarget;
            so.FindProperty("arrowVisual").objectReferenceValue = visual;
            so.FindProperty("instructionLabel").objectReferenceValue = txt;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void BuildMissionChecklistHUD(
            EvacuationManager evacMgr,
            HazardSwitchInteractable gasSwitch,
            HazardSwitchInteractable mcbSwitch)
        {
            GameObject hudObj = new GameObject("Mission_Checklist_HUD");
            Canvas canvas = hudObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 20;
            CanvasScaler scaler = hudObj.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);

            GameObject card = new GameObject("Mission_Card");
            card.transform.SetParent(hudObj.transform, false);
            Image cardImg = card.AddComponent<Image>();
            cardImg.color = new Color(0.08f, 0.10f, 0.14f, 0.82f);
            cardImg.raycastTarget = false;
            RectTransform cardRt = card.GetComponent<RectTransform>();
            cardRt.anchorMin = new Vector2(1f, 1f);
            cardRt.anchorMax = new Vector2(1f, 1f);
            cardRt.pivot = new Vector2(1f, 1f);
            cardRt.anchoredPosition = new Vector2(-24f, -24f);
            cardRt.sizeDelta = new Vector2(390f, 354f);

            TMP_Text header = CreateTMPText(card.transform, "Header", "MISI SIAGA GEMPA", 22, new Color(1f, 0.86f, 0.25f), new Vector2(0f, 148f), new Vector2(360f, 34f));
            header.fontStyle = FontStyles.Bold;
            header.alignment = TextAlignmentOptions.Left;

            GameObject barBg = new GameObject("Progress_BG");
            barBg.transform.SetParent(card.transform, false);
            Image barBgImg = barBg.AddComponent<Image>();
            barBgImg.color = new Color(0.24f, 0.26f, 0.30f, 1f);
            barBgImg.raycastTarget = false;
            RectTransform barBgRt = barBg.GetComponent<RectTransform>();
            barBgRt.anchoredPosition = new Vector2(0f, 116f);
            barBgRt.sizeDelta = new Vector2(356f, 16f);

            GameObject barFill = new GameObject("Progress_Fill");
            barFill.transform.SetParent(barBg.transform, false);
            Image barFillImg = barFill.AddComponent<Image>();
            barFillImg.sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");
            barFillImg.color = new Color(0.18f, 0.82f, 0.42f, 1f);
            barFillImg.type = Image.Type.Filled;
            barFillImg.fillMethod = Image.FillMethod.Horizontal;
            barFillImg.fillAmount = 0f;
            barFillImg.raycastTarget = false;
            RectTransform barFillRt = barFill.GetComponent<RectTransform>();
            barFillRt.anchorMin = Vector2.zero;
            barFillRt.anchorMax = Vector2.one;
            barFillRt.offsetMin = Vector2.zero;
            barFillRt.offsetMax = Vector2.zero;

            TMP_Text progressTxt = CreateTMPText(card.transform, "Progress_Count", "0 / 7 Selesai", 14, Color.white, new Vector2(0f, 116f), new Vector2(356f, 18f));
            progressTxt.fontStyle = FontStyles.Bold;

            TMP_Text[] rowTexts = new TMP_Text[7];
            Image[] rowBoxes = new Image[7];
            TMP_Text[] rowMarks = new TMP_Text[7];
            for (int i = 0; i < 7; i++)
            {
                float yPos = 80f - i * 33f;
                GameObject boxObj = new GameObject($"CheckBox_{i + 1}");
                boxObj.transform.SetParent(card.transform, false);
                Image boxImg = boxObj.AddComponent<Image>();
                boxImg.color = new Color(0.18f, 0.18f, 0.22f, 1f);
                boxImg.raycastTarget = false;
                RectTransform boxRt = boxObj.GetComponent<RectTransform>();
                boxRt.anchoredPosition = new Vector2(160f, yPos);
                boxRt.sizeDelta = new Vector2(22f, 22f);
                rowBoxes[i] = boxImg;

                TMP_Text markTxt = CreateTMPText(boxObj.transform, $"CheckMark_{i + 1}", "", 18, new Color(0.32f, 1f, 0.48f), Vector2.zero, new Vector2(22f, 22f));
                markTxt.fontStyle = FontStyles.Bold;
                rowMarks[i] = markTxt;

                TMP_Text rowTxt = CreateTMPText(card.transform, $"Mission_{i + 1}", "", 16, Color.white, new Vector2(-16f, yPos), new Vector2(320f, 28f));
                rowTxt.alignment = TextAlignmentOptions.Left;
                rowTexts[i] = rowTxt;
            }

            TMP_Text bagBadge = CreateTMPText(card.transform, "Bag_Badge", "✓ TAS SIAGA DIPAKAI", 15, new Color(0.45f, 1f, 0.58f), new Vector2(0f, -155f), new Vector2(356f, 26f));
            bagBadge.fontStyle = FontStyles.Bold;
            bagBadge.gameObject.SetActive(false);

            MissionChecklistHUD hud = hudObj.AddComponent<MissionChecklistHUD>();
            SerializedObject soHud = new SerializedObject(hud);
            soHud.FindProperty("evacuationManager").objectReferenceValue = evacMgr;
            soHud.FindProperty("gasSwitch").objectReferenceValue = gasSwitch;
            soHud.FindProperty("mcbSwitch").objectReferenceValue = mcbSwitch;
            soHud.FindProperty("progressBarFill").objectReferenceValue = barFillImg;
            soHud.FindProperty("progressCountText").objectReferenceValue = progressTxt;
            soHud.FindProperty("bagStatusBadge").objectReferenceValue = bagBadge;

            SerializedProperty textsProp = soHud.FindProperty("missionTexts");
            textsProp.arraySize = 7;
            SerializedProperty boxesProp = soHud.FindProperty("checkBoxes");
            boxesProp.arraySize = 7;
            SerializedProperty marksProp = soHud.FindProperty("checkMarks");
            marksProp.arraySize = 7;
            for (int i = 0; i < 7; i++)
            {
                textsProp.GetArrayElementAtIndex(i).objectReferenceValue = rowTexts[i];
                boxesProp.GetArrayElementAtIndex(i).objectReferenceValue = rowBoxes[i];
                marksProp.GetArrayElementAtIndex(i).objectReferenceValue = rowMarks[i];
            }
            soHud.ApplyModifiedPropertiesWithoutUndo();
        }

        private static Rigidbody[] BuildBookshelfAndProps(Vector3 pos, Material woodMat, Rigidbody lampRb)
        {
            GameObject shelf = new GameObject("Rak_Buku");
            shelf.transform.position = pos;
            CreateBoxMat("Sisi_Kiri_Rak", pos + new Vector3(0f, 0.9f, -0.56f), new Vector3(0.45f, 1.8f, 0.06f), woodMat, shelf.transform);
            CreateBoxMat("Sisi_Kanan_Rak", pos + new Vector3(0f, 0.9f, 0.56f), new Vector3(0.45f, 1.8f, 0.06f), woodMat, shelf.transform);
            CreateBoxMat("Papan_1", pos + new Vector3(0f, 0.55f, 0f), new Vector3(0.45f, 0.05f, 1.12f), woodMat, shelf.transform);
            CreateBoxMat("Papan_2", pos + new Vector3(0f, 1.15f, 0f), new Vector3(0.45f, 0.05f, 1.12f), woodMat, shelf.transform);
            CreateBoxMat("Papan_3", pos + new Vector3(0f, 1.78f, 0f), new Vector3(0.45f, 0.05f, 1.18f), woodMat, shelf.transform);

            Color[] bookColors = {
                new Color(0.75f, 0.22f, 0.22f),
                new Color(0.22f, 0.42f, 0.72f),
                new Color(0.25f, 0.58f, 0.32f),
                new Color(0.85f, 0.65f, 0.20f)
            };

            Rigidbody[] rbs = new Rigidbody[6];
            for (int i = 0; i < 4; i++)
            {
                GameObject buku = CreateBoxMat($"Buku_Dinamis_{i + 1}", pos + new Vector3(0.08f, 1.30f, -0.32f + i * 0.20f), new Vector3(0.22f, 0.24f, 0.07f), CreateMat(bookColors[i], 0.2f));
                rbs[i] = buku.AddComponent<Rigidbody>();
                rbs[i].mass = 0.4f;
            }

            // Vas keramik di atas rak
            GameObject vas = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            vas.name = "Vas_Dinamis";
            vas.transform.position = pos + new Vector3(0.05f, 1.94f, 0.2f);
            vas.transform.localScale = new Vector3(0.16f, 0.14f, 0.16f);
            vas.GetComponent<Renderer>().sharedMaterial = CreateMat(new Color(0.86f, 0.84f, 0.78f), 0.7f);
            rbs[4] = vas.AddComponent<Rigidbody>();
            rbs[4].mass = 0.5f;

            rbs[5] = lampRb;
            return rbs;
        }

        private static void BuildWindow(Vector3 pos, Quaternion rot, Material frameMat, Transform parent)
        {
            GameObject win = new GameObject("Jendela");
            win.transform.SetParent(parent);
            win.transform.position = pos;
            win.transform.rotation = rot;
            CreateVisualPart(PrimitiveType.Cube, "Kaca", win.transform, Vector3.zero, new Vector3(1.5f, 1.1f, 0.04f), CreateMat(new Color(0.65f, 0.84f, 0.96f), 0.9f));
            CreateVisualPart(PrimitiveType.Cube, "Bingkai_Atas", win.transform, new Vector3(0f, 0.56f, 0f), new Vector3(1.6f, 0.08f, 0.09f), frameMat);
            CreateVisualPart(PrimitiveType.Cube, "Bingkai_Bawah", win.transform, new Vector3(0f, -0.56f, 0f), new Vector3(1.6f, 0.08f, 0.09f), frameMat);
            CreateVisualPart(PrimitiveType.Cube, "Bingkai_Tengah", win.transform, Vector3.zero, new Vector3(0.06f, 1.12f, 0.08f), frameMat);
        }

        private static void BuildAssemblySign(Vector3 pos)
        {
            GameObject sign = new GameObject("Rambu_Titik_Kumpul");
            sign.transform.position = pos;
            CreateVisualPart(PrimitiveType.Cylinder, "Tiang_Rambu", sign.transform, new Vector3(0f, 1.1f, 0f), new Vector3(0.07f, 1.1f, 0.07f), CreateMat(new Color(0.45f, 0.48f, 0.50f), 0.6f));
            CreateVisualPart(PrimitiveType.Cube, "Papan_Rambu", sign.transform, new Vector3(0f, 2.05f, 0f), new Vector3(0.06f, 0.55f, 0.95f), CreateMat(new Color(0.12f, 0.58f, 0.28f), 0.2f));
            CreateFloatingLabel(sign.transform, new Vector3(-0.05f, 2.05f, 0f), "TITIK KUMPUL\nAMAN", 0.0022f, Quaternion.Euler(0f, -90f, 0f));
        }

        private static void BuildStylizedTree(Vector3 pos)
        {
            GameObject tree = new GameObject("Pohon_Halaman");
            tree.transform.position = pos;
            CreateVisualPart(PrimitiveType.Cylinder, "Batang", tree.transform, new Vector3(0f, 0.9f, 0f), new Vector3(0.28f, 0.9f, 0.28f), CreateMat(new Color(0.42f, 0.28f, 0.16f), 0.1f));
            CreateVisualPart(PrimitiveType.Sphere, "Daun_1", tree.transform, new Vector3(0f, 2.1f, 0f), new Vector3(1.35f, 1.25f, 1.35f), CreateMat(new Color(0.20f, 0.48f, 0.22f), 0.1f));
            CreateVisualPart(PrimitiveType.Sphere, "Daun_2", tree.transform, new Vector3(0.35f, 1.85f, 0.25f), new Vector3(0.95f, 0.85f, 0.95f), CreateMat(new Color(0.24f, 0.54f, 0.24f), 0.1f));
        }

        private static GameObject CreateVirtualButton(
            string name, Vector3 pos, HazardSwitchInteractable hazard, string label,
            Quaternion? labelRot = null, Vector3? labelOffset = null)
        {
            GameObject btnRoot = new GameObject(name);
            btnRoot.transform.position = pos;
            BoxCollider col = btnRoot.AddComponent<BoxCollider>();
            col.size = new Vector3(0.30f, 0.22f, 0.30f);

            GameObject cap = CreateVisualPart(PrimitiveType.Cube, "Cap_Tombol", btnRoot.transform, Vector3.zero, new Vector3(0.18f, 0.09f, 0.18f), CreateMat(new Color(0.85f, 0.22f, 0.22f), 0.4f));

            VirtualButtonInteractable vBtn = btnRoot.AddComponent<VirtualButtonInteractable>();
            SerializedObject so = new SerializedObject(vBtn);
            so.FindProperty("buttonCap").objectReferenceValue = cap.transform;
            so.FindProperty("indicatorRenderer").objectReferenceValue = cap.GetComponent<Renderer>();
            so.FindProperty("linkedHazardSwitch").objectReferenceValue = hazard;
            so.ApplyModifiedPropertiesWithoutUndo();

            if (!string.IsNullOrEmpty(label))
            {
                CreateFloatingLabel(btnRoot.transform, labelOffset ?? new Vector3(0f, 0.22f, 0f), label, 0.0015f, labelRot);
            }
            return btnRoot;
        }

        private static void WireHazardSwitch(HazardSwitchInteractable sw, HazardSwitchInteractable.HazardType type, GameObject activeVisual)
        {
            SerializedObject so = new SerializedObject(sw);
            so.FindProperty("hazardType").enumValueIndex = (int)type;
            so.FindProperty("activeHazardVisual").objectReferenceValue = activeVisual;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void CreateNPCGuide(Vector3 pos, EvacuationManager evacMgr)
        {
            GameObject npc = new GameObject("NPC_Petugas_Siaga");
            npc.transform.position = pos;
            npc.transform.rotation = Quaternion.Euler(0f, -135f, 0f);
            CapsuleCollider col = npc.AddComponent<CapsuleCollider>();
            col.center = new Vector3(0f, 0.9f, 0f);
            col.height = 1.8f;
            col.radius = 0.35f;

            Material matUniform = CreateMat(new Color(0.16f, 0.24f, 0.38f), 0.2f);
            Material matVest = CreateMat(new Color(0.95f, 0.45f, 0.10f), 0.3f);
            Material matSkin = CreateMat(new Color(0.88f, 0.74f, 0.62f), 0.15f);
            Material matBoots = CreateMat(new Color(0.12f, 0.12f, 0.14f), 0.3f);

            // Kaki, badan, rompi siaga BPBD, tangan, kepala, helm
            CreateVisualPart(PrimitiveType.Cylinder, "Kaki_Kiri", npc.transform, new Vector3(-0.11f, 0.38f, 0f), new Vector3(0.14f, 0.38f, 0.14f), matUniform);
            CreateVisualPart(PrimitiveType.Cylinder, "Kaki_Kanan", npc.transform, new Vector3(0.11f, 0.38f, 0f), new Vector3(0.14f, 0.38f, 0.14f), matUniform);
            CreateVisualPart(PrimitiveType.Cube, "Sepatu_Kiri", npc.transform, new Vector3(-0.11f, 0.05f, 0.04f), new Vector3(0.14f, 0.10f, 0.22f), matBoots);
            CreateVisualPart(PrimitiveType.Cube, "Sepatu_Kanan", npc.transform, new Vector3(0.11f, 0.05f, 0.04f), new Vector3(0.14f, 0.10f, 0.22f), matBoots);
            CreateVisualPart(PrimitiveType.Cube, "Torso_Rompi", npc.transform, new Vector3(0f, 1.05f, 0f), new Vector3(0.42f, 0.56f, 0.24f), matVest);
            CreateVisualPart(PrimitiveType.Cylinder, "Lengan_Kiri", npc.transform, new Vector3(-0.27f, 1.02f, 0f), new Vector3(0.11f, 0.26f, 0.11f), matUniform);
            CreateVisualPart(PrimitiveType.Cylinder, "Lengan_Kanan", npc.transform, new Vector3(0.27f, 1.02f, 0f), new Vector3(0.11f, 0.26f, 0.11f), matUniform);
            CreateVisualPart(PrimitiveType.Sphere, "Kepala_NPC", npc.transform, new Vector3(0f, 1.52f, 0f), new Vector3(0.28f, 0.30f, 0.28f), matSkin);
            CreateVisualPart(PrimitiveType.Sphere, "Helm_Siaga", npc.transform, new Vector3(0f, 1.62f, 0f), new Vector3(0.32f, 0.18f, 0.33f), matVest);

            // Balon Dialog World Space
            GameObject canvasObj = CreateWorldCanvas("Dialog_NPC_Canvas", npc.transform, new Vector3(0f, 2.15f, 0f), new Vector2(460f, 140f), 0.0024f);
            GameObject bg = CreatePanel(canvasObj.transform, "Dialog_BG", new Color(0.12f, 0.16f, 0.22f, 0.92f));
            TMP_Text txt = CreateTMPText(bg.transform, "Dialog_Text", "Halo! Klik saya (Petugas Siaga)\nuntuk panduan mitigasi gempa!", 22, Color.white, Vector2.zero, new Vector2(420f, 110f));

            NPCGuideInteractable npcScript = npc.AddComponent<NPCGuideInteractable>();
            SerializedObject soNpc = new SerializedObject(npcScript);
            soNpc.FindProperty("evacuationManager").objectReferenceValue = evacMgr;
            soNpc.FindProperty("dialogueBubble").objectReferenceValue = canvasObj;
            soNpc.FindProperty("dialogueText").objectReferenceValue = txt;
            soNpc.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void CreateVRMenus(
            SimulationUIController uiCtrl,
            out GameObject briefingPanel,
            out GameObject warningPanel,
            out GameObject scorePanel,
            out TMP_Text diffText,
            out TMP_Text scoreText,
            out TMP_Text timeText)
        {
            // Menu Utama tertanam rapi di dalam layar Smart TV di depan sofa!
            GameObject menuCanvas = CreateWorldCanvas("Menu_Utama_VR", null, new Vector3(-1.2f, 1.38f, 3.29f), new Vector2(560f, 330f), 0.0031f);
            briefingPanel = CreatePanel(menuCanvas.transform, "Briefing_Panel", new Color(0.10f, 0.13f, 0.18f, 0.96f));
            CreateTMPText(briefingPanel.transform, "Title", "SIAGAGEMPA VR\nSimulasi Mitigasi & Evakuasi", 30, Color.white, new Vector2(0f, 100f), new Vector2(500f, 80f));

            Button btnStart = CreateUIButton(briefingPanel.transform, "Btn_Mulai", "MULAI SIMULASI", new Vector2(0f, 10f), new Vector2(300f, 60f), new Color(0.16f, 0.56f, 0.30f), out _);
            UnityEventTools.AddPersistentListener(btnStart.onClick, uiCtrl.OnStartButtonClicked);

            Button btnDiff = CreateUIButton(briefingPanel.transform, "Btn_Skala", "Skala: Sedang (6.0 SR)", new Vector2(0f, -75f), new Vector2(340f, 55f), new Color(0.28f, 0.32f, 0.38f), out diffText);
            UnityEventTools.AddPersistentListener(btnDiff.onClick, uiCtrl.OnCycleDifficultyClicked);

            warningPanel = null;

            GameObject scoreCanvas = CreateWorldCanvas("Papan_Skor_TitikKumpul", null, new Vector3(7.2f, 1.65f, 0f), new Vector2(480f, 320f), 0.0028f);
            scoreCanvas.transform.rotation = Quaternion.Euler(0f, 90f, 0f);
            scorePanel = CreatePanel(scoreCanvas.transform, "Scoreboard_Panel", new Color(0.12f, 0.14f, 0.18f, 0.94f));
            CreateTMPText(scorePanel.transform, "Score_Title", "EVAKUASI SELESAI", 30, Color.white, new Vector2(0f, 105f), new Vector2(440f, 50f));
            scoreText = CreateTMPText(scorePanel.transform, "Score_Val", "Skor: 0 / 100", 34, Color.white, new Vector2(0f, 35f), new Vector2(400f, 55f));
            timeText = CreateTMPText(scorePanel.transform, "Time_Val", "Waktu: 00:00", 26, new Color(0.85f, 0.85f, 0.85f), new Vector2(0f, -20f), new Vector2(400f, 45f));

            Button btnRestart = CreateUIButton(scorePanel.transform, "Btn_Ulangi", "ULANGI SIMULASI", new Vector2(0f, -95f), new Vector2(280f, 55f), new Color(0.22f, 0.45f, 0.68f), out _);
            UnityEventTools.AddPersistentListener(btnRestart.onClick, uiCtrl.OnRestartButtonClicked);
            scorePanel.SetActive(false);
        }

        // ==================== HELPER UI & MATERIAL ====================

        private static void CreateFloatingLabel(Transform parent, Vector3 localPos, string text, float scale, Quaternion? localRot = null)
        {
            GameObject canvas = CreateWorldCanvas("Label_" + text.Replace("\n", "_"), parent, localPos, new Vector2(260f, 70f), scale, interactive: false);
            if (localRot.HasValue) canvas.transform.localRotation = localRot.Value;
            GameObject bg = CreatePanel(canvas.transform, "BG", new Color(0.1f, 0.1f, 0.1f, 0.82f), raycastTarget: false);
            TMP_Text t = CreateTMPText(bg.transform, "Txt", text, 22, Color.white, Vector2.zero, new Vector2(240f, 60f));
            t.raycastTarget = false;
        }

        private static GameObject CreateWorldCanvas(string name, Transform parent, Vector3 localPos, Vector2 size, float scale, bool interactive = true)
        {
            GameObject go = new GameObject(name);
            if (parent != null) go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            Canvas canvas = go.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;
            go.AddComponent<CanvasScaler>();
            if (interactive)
            {
                go.AddComponent<TrackedDeviceGraphicRaycaster>();
            }
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.sizeDelta = size;
            rt.localScale = Vector3.one * scale;
            return go;
        }

        private static GameObject CreatePanel(Transform parent, string name, Color bgColor, bool raycastTarget = true)
        {
            GameObject panel = new GameObject(name);
            panel.transform.SetParent(parent, false);
            Image img = panel.AddComponent<Image>();
            img.color = bgColor;
            img.raycastTarget = raycastTarget;
            RectTransform rt = panel.GetComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            return panel;
        }

        private static TMP_Text CreateTMPText(Transform parent, string name, string text, float fontSize, Color color, Vector2 pos, Vector2 size)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            TextMeshProUGUI tmp = go.AddComponent<TextMeshProUGUI>();
            tmp.text = text;
            tmp.fontSize = fontSize;
            tmp.color = color;
            tmp.alignment = TextAlignmentOptions.Center;
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            return tmp;
        }

        private static Button CreateUIButton(Transform parent, string name, string label, Vector2 pos, Vector2 size, Color btnColor, out TMP_Text labelTmp)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            Image img = go.AddComponent<Image>();
            img.color = btnColor;
            Button btn = go.AddComponent<Button>();
            btn.targetGraphic = img;
            ColorBlock colors = btn.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = new Color(0.85f, 0.95f, 1f);
            colors.pressedColor = new Color(0.65f, 0.8f, 0.9f);
            btn.colors = colors;
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            labelTmp = CreateTMPText(go.transform, "Label", label, 22, Color.white, Vector2.zero, size);
            labelTmp.raycastTarget = false;
            return btn;
        }

        private static GameObject CreateBoxMat(string name, Vector3 pos, Vector3 scale, Material mat, Transform parent = null)
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            if (parent != null) go.transform.SetParent(parent, true);
            go.transform.position = pos;
            go.transform.localScale = scale;
            go.GetComponent<Renderer>().sharedMaterial = mat;
            return go;
        }

        private static GameObject CreateVisualPart(PrimitiveType type, string name, Transform parent, Vector3 localPos, Vector3 localScale, Material mat, Quaternion? localRot = null)
        {
            GameObject go = GameObject.CreatePrimitive(type);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.transform.localScale = localScale;
            if (localRot.HasValue) go.transform.localRotation = localRot.Value;
            go.GetComponent<Renderer>().sharedMaterial = mat;
            Collider col = go.GetComponent<Collider>();
            if (col != null) Object.DestroyImmediate(col);
            return go;
        }

        private static Material CreateMat(Color color, float smoothness = 0.2f, float metallic = 0f)
        {
            Material mat = new Material(urpLit);
            mat.color = color;
            if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", color);
            if (mat.HasProperty("_Smoothness")) mat.SetFloat("_Smoothness", smoothness);
            if (mat.HasProperty("_Glossiness")) mat.SetFloat("_Glossiness", smoothness);
            if (mat.HasProperty("_Metallic")) mat.SetFloat("_Metallic", metallic);
            return mat;
        }

        private static Material CreateCheckerMaterial(Color c1, Color c2, int tiles)
        {
            Texture2D tex = new Texture2D(64, 64);
            for (int y = 0; y < 64; y++)
            {
                for (int x = 0; x < 64; x++)
                {
                    bool alt = ((x / 32) + (y / 32)) % 2 == 0;
                    tex.SetPixel(x, y, alt ? c1 : c2);
                }
            }
            tex.filterMode = FilterMode.Point;
            tex.wrapMode = TextureWrapMode.Repeat;
            tex.Apply();

            Material mat = new Material(urpLit);
            mat.mainTexture = tex;
            mat.mainTextureScale = new Vector2(tiles, tiles);
            if (mat.HasProperty("_BaseMap"))
            {
                mat.SetTexture("_BaseMap", tex);
                mat.SetTextureScale("_BaseMap", new Vector2(tiles, tiles));
            }
            if (mat.HasProperty("_Smoothness")) mat.SetFloat("_Smoothness", 0.25f);
            if (mat.HasProperty("_Glossiness")) mat.SetFloat("_Glossiness", 0.25f);
            return mat;
        }
    }
}
#endif
