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
    /// Generator scene 1-klik SiagaGempa VR:
    /// - Ruang Tengah luas (X -4.0..+2.4, Z -2.0..+3.0) & Dapur ringkas sejajar (X +2.4..+5.2, Z -2.0..+3.0).
    /// - Kompor, Wastafel, LPG & Panel MCB menghadap ke tembok ujung kanan dapur (X = +5.2).
    /// - Kamar Tidur (X -4.0..+0.8, Z +3.0..+7.6) berada di sebelah KIRI sofa (tembok Z = +3.0),
    ///   dengan Pintu Kamar di X = -2.2 dan Rak Buku di sebelah kanan pintu kamar (X = -0.6).
    /// - Pintu Evakuasi (EXIT) di tengah depan (X = +1.4, Z = -2.0) menuju Halaman Titik Kumpul Aman.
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

            // Pencahayaan hangat merata di 3 ruangan
            RenderSettings.ambientLight = new Color(0.60f, 0.62f, 0.65f);
            CreateRoomLight("Lampu_RuangKeluarga_Light", new Vector3(-0.8f, 2.75f, 0.75f), 12f, 2.1f);
            CreateRoomLight("Lampu_KamarTidur_Light", new Vector3(-3.9f, 2.75f, 5.3f), 9f, 1.8f);
            CreateRoomLight("Lampu_Dapur_Light", new Vector3(3.8f, 2.75f, 0.6f), 9f, 1.8f);

            // 0. XR Interaction Manager & EventSystem
            GameObject xrMgrObj = new GameObject("XR Interaction Manager");
            xrMgrObj.AddComponent<XRInteractionManager>();

            GameObject eventSysObj = new GameObject("EventSystem");
            eventSysObj.AddComponent<EventSystem>();
            eventSysObj.AddComponent<XRUIInputModule>();

            // Material prosedural
            Material matFloorTile = CreateCheckerMaterial(new Color(0.93f, 0.90f, 0.85f), new Color(0.86f, 0.82f, 0.76f), 12);
            Material matBedroomWood = CreateCheckerMaterial(new Color(0.74f, 0.58f, 0.42f), new Color(0.68f, 0.52f, 0.36f), 8);
            Material matGrass = CreateCheckerMaterial(new Color(0.34f, 0.58f, 0.28f), new Color(0.29f, 0.52f, 0.24f), 10);
            Material matWall = CreateMat(new Color(0.96f, 0.93f, 0.87f), 0.1f);
            Material matTrim = CreateMat(new Color(0.45f, 0.32f, 0.20f), 0.25f);
            Material matWood = CreateMat(new Color(0.66f, 0.48f, 0.30f), 0.3f);
            Material matDarkWood = CreateMat(new Color(0.44f, 0.30f, 0.18f), 0.35f);
            Material matMetal = CreateMat(new Color(0.74f, 0.77f, 0.80f), 0.75f, 0.6f);
            Material matSofa = CreateMat(new Color(0.62f, 0.62f, 0.64f), 0.1f);
            Material matYellow = CreateMat(new Color(0.96f, 0.80f, 0.12f), 0.2f);

            // ==================== 1. LANTAI (TELEPORTATION AREA) ====================
            // Kamar Tidur melebar ke KIRI pintu (X -6.3..-1.5, Z +3.0..+7.6) sehingga pintu di X = -2.2 mepet sudut kanan kamar!
            GameObject lantaiKamar = CreateBoxMat("Lantai_Kamar_Tidur", new Vector3(-3.9f, -0.05f, 5.3f), new Vector3(4.8f, 0.1f, 4.6f), matBedroomWood);
            lantaiKamar.AddComponent<TeleportationArea>();

            // Ruang Tengah (lebih luas) + Dapur SEJAJAR (X -4.0..+5.2, Z -2.0..+3.0)
            GameObject lantaiUtama = CreateBoxMat("Lantai_RuangTengah_Dapur", new Vector3(0.6f, -0.05f, 0.5f), new Vector3(9.2f, 0.1f, 5.0f), matFloorTile);
            lantaiUtama.AddComponent<TeleportationArea>();

            // Halaman Luar & Titik Kumpul Aman (depan pintu keluar: X -1.0..+5.4, Z -6.2..-2.0)
            GameObject halamanRumput = CreateBoxMat("Halaman_TitikKumpul", new Vector3(2.2f, -0.05f, -4.1f), new Vector3(6.4f, 0.1f, 4.2f), matGrass);
            halamanRumput.AddComponent<TeleportationArea>();

            // Teras tangga keluar + pelat beton Titik Kumpul + garis kuning
            CreateBoxMat("Teras_Pintu", new Vector3(1.4f, 0.02f, -2.35f), new Vector3(1.35f, 0.08f, 0.65f), CreateMat(new Color(0.80f, 0.80f, 0.78f), 0.1f));
            CreateBoxMat("Beton_TitikKumpul", new Vector3(1.8f, 0.01f, -4.35f), new Vector3(3.0f, 0.02f, 2.7f), CreateMat(new Color(0.76f, 0.76f, 0.74f), 0.1f));
            CreateBoxMat("Garis_TK_1", new Vector3(1.8f, 0.025f, -3.25f), new Vector3(2.3f, 0.01f, 0.10f), matYellow);
            CreateBoxMat("Garis_TK_2", new Vector3(1.8f, 0.025f, -5.45f), new Vector3(2.3f, 0.01f, 0.10f), matYellow);
            CreateBoxMat("Garis_TK_3", new Vector3(0.65f, 0.025f, -4.35f), new Vector3(0.10f, 0.01f, 2.3f), matYellow);
            CreateBoxMat("Garis_TK_4", new Vector3(2.95f, 0.025f, -4.35f), new Vector3(0.10f, 0.01f, 2.3f), matYellow);

            BuildAssemblySign(new Vector3(3.35f, 0f, -4.35f));
            BuildStylizedTree(new Vector3(4.5f, 0f, -3.0f));
            BuildStylizedTree(new Vector3(4.6f, 0f, -5.5f));
            BuildStylizedTree(new Vector3(-0.3f, 0f, -5.2f));

            // ==================== 2. STRUKTUR DINDING ====================
            GameObject wallsRoot = new GameObject("Struktur_Rumah");

            // Dinding Kamar Tidur (X -6.3..-1.5, Z +3.0..+7.6 — pintu di X = -2.2 mepet sudut kanan kamar!)
            CreateBoxMat("Dinding_Kamar_Kiri", new Vector3(-6.3f, 1.55f, 5.3f), new Vector3(0.2f, 3.1f, 4.8f), matWall, wallsRoot.transform);
            CreateBoxMat("Dinding_Kamar_Belakang", new Vector3(-3.9f, 1.55f, 7.6f), new Vector3(5.0f, 3.1f, 0.2f), matWall, wallsRoot.transform);
            CreateBoxMat("Dinding_Kamar_Kanan", new Vector3(-1.5f, 1.55f, 5.3f), new Vector3(0.2f, 3.1f, 4.8f), matWall, wallsRoot.transform);
            CreateBoxMat("Dinding_Kamar_DepanKiri", new Vector3(-5.15f, 1.55f, 3.0f), new Vector3(2.45f, 3.1f, 0.2f), matWall, wallsRoot.transform);

            // Dinding Kiri Sofa (Z = +3.0) dengan bukaan Pintu Kamar di X = -2.7..-1.7 (center X = -2.2)
            CreateBoxMat("Dinding_Belakang_KiriPintuKamar", new Vector3(-3.35f, 1.55f, 3.0f), new Vector3(1.35f, 3.1f, 0.2f), matWall, wallsRoot.transform);
            CreateBoxMat("Dinding_Belakang_AtasPintuKamar", new Vector3(-2.2f, 2.6f, 3.0f), new Vector3(1.05f, 1.0f, 0.2f), matWall, wallsRoot.transform);
            CreateBoxMat("Dinding_Belakang_KananPintuKamar", new Vector3(1.75f, 1.55f, 3.0f), new Vector3(7.0f, 3.1f, 0.2f), matWall, wallsRoot.transform);

            // Dinding Belakang Sofa (X = -4.0) & Dinding Kanan Dapur (X = +5.2)
            CreateBoxMat("Dinding_Belakang_Sofa", new Vector3(-4.0f, 1.55f, 0.5f), new Vector3(0.2f, 3.1f, 5.2f), matWall, wallsRoot.transform);
            CreateBoxMat("Dinding_Kanan_Dapur", new Vector3(5.2f, 1.55f, 0.5f), new Vector3(0.2f, 3.1f, 5.2f), matWall, wallsRoot.transform);

            // Dinding Depan (Z = -2.0) dengan Pintu Evakuasi di X = +1.4
            CreateBoxMat("Dinding_Depan_KiriPintu", new Vector3(-1.55f, 1.55f, -2.0f), new Vector3(4.9f, 3.1f, 0.2f), matWall, wallsRoot.transform);
            CreateBoxMat("Dinding_Depan_KananPintu", new Vector3(3.55f, 1.55f, -2.0f), new Vector3(3.3f, 3.1f, 0.2f), matWall, wallsRoot.transform);
            CreateBoxMat("Dinding_Atas_Pintu_Exit", new Vector3(1.4f, 2.6f, -2.0f), new Vector3(1.05f, 1.0f, 0.2f), matWall, wallsRoot.transform);

            // Sekat Ruang Tengah <-> Dapur di X = +2.4 (menutupi 100% Smart TV hingga Z = -0.45, tetap menyisakan akses lebar 1.55m ke dapur!)
            CreateBoxMat("Sekat_TV_Dapur", new Vector3(2.4f, 1.55f, 1.275f), new Vector3(0.18f, 3.1f, 3.45f), matWall, wallsRoot.transform);

            // Plafon
            CreateBoxMat("Plafon_Kamar", new Vector3(-3.9f, 3.12f, 5.3f), new Vector3(5.0f, 0.12f, 4.8f), CreateMat(new Color(0.96f, 0.96f, 0.96f), 0.05f), wallsRoot.transform);
            CreateBoxMat("Plafon_Utama", new Vector3(0.6f, 3.12f, 0.5f), new Vector3(9.4f, 0.12f, 5.2f), CreateMat(new Color(0.96f, 0.96f, 0.96f), 0.05f), wallsRoot.transform);

            // Jendela (Kamar Tidur, Ruang Tengah belakang sofa, & Dapur)
            BuildWindow(new Vector3(-3.9f, 1.65f, 7.48f), Quaternion.identity, matTrim, wallsRoot.transform);
            BuildWindow(new Vector3(-3.88f, 1.65f, 0.75f), Quaternion.Euler(0f, 90f, 0f), matTrim, wallsRoot.transform);
            BuildWindow(new Vector3(3.8f, 1.75f, 2.88f), Quaternion.identity, matTrim, wallsRoot.transform);

            // ==================== 3. GAME MANAGER ====================
            GameObject gm = new GameObject("GameManager");
            EarthquakeSimulator quakeSim = gm.AddComponent<EarthquakeSimulator>();
            EvacuationManager evacMgr = gm.AddComponent<EvacuationManager>();
            SimulationUIController uiCtrl = gm.AddComponent<SimulationUIController>();
            AudioSource quakeAudio = gm.AddComponent<AudioSource>();
            quakeAudio.spatialBlend = 1f;

            // ==================== 4. KAMAR TIDUR (KIRI SOFA) + PINTU KAMAR + KARAKTER IBU ====================
            VirtualDoorInteractable bedroomDoor = BuildBedroomDoorNorth(new Vector3(-2.2f, 0f, 3.0f), matWood, matDarkWood, matMetal);
            Transform ibuTarget = BuildBedroomAndMother(matWood, matDarkWood, matMetal, evacMgr, bedroomDoor);

            // ==================== 5. RUANG TENGAH LUAS (SOFA, MEJA, & SMART TV 100% SEJAJAR DI Z = +0.75!) ====================
            BuildSofa(new Vector3(-2.55f, 0f, 0.75f), matSofa, matDarkWood, Quaternion.Euler(0f, 90f, 0f));

            // Smart TV 65" di dinding sekat dapur (X = +2.04, Z = +0.75) sejajar lurus dengan Sofa & Meja!
            BuildTVCabinet(new Vector3(2.04f, 0f, 0.75f), matWood, matMetal, Quaternion.Euler(0f, 180f, 0f));

            // Karpet & Lampu Gantung Plafon
            CreateBoxMat("Karpet_RuangKeluarga", new Vector3(-0.35f, 0.008f, 0.75f), new Vector3(3.4f, 0.012f, 2.6f), CreateMat(new Color(0.84f, 0.80f, 0.74f), 0.05f));
            Rigidbody lampRb = BuildHangingLamp(new Vector3(-0.35f, 3.05f, 0.75f), matMetal);

            // Meja Tengah (sejajar lurus di Z = +0.75) berisi Kotak P3K & Tas Siaga
            BuildCoffeeTable(new Vector3(-0.35f, 0f, 0.75f), matWood, matDarkWood);
            GameObject tasSiaga = BuildEmergencyBackpack(new Vector3(-0.25f, 0.62f, 0.40f), evacMgr);
            GameObject kotakP3k = BuildFirstAidKit(new Vector3(-0.40f, 0.62f, 1.10f), tasSiaga.transform, evacMgr);

            // Rak Buku + 4 Buku Berwarna + Vas Keramik dipindah ke SEBELAH KANAN Pintu Kamar (tembok Z = +3.0, X = -0.55)!
            Rigidbody[] dynamicRbs = BuildBookshelfAndProps(new Vector3(-0.55f, 0f, 2.62f), matWood, lampRb, Quaternion.Euler(0f, 90f, 0f));

            // Tombol Uji Gempa di dinding depan sebelah kiri pintu keluar
            GameObject tombolAlarm = CreateVirtualButton(
                "Tombol_Alarm_Gempa",
                new Vector3(-1.5f, 1.35f, -1.82f),
                null,
                "UJI GEMPA",
                Quaternion.Euler(0f, 180f, 0f),
                new Vector3(0f, 0.22f, 0.06f)
            );
            VirtualButtonInteractable alarmBtn = tombolAlarm.GetComponent<VirtualButtonInteractable>();
            UnityEventTools.AddPersistentListener(alarmBtn.onButtonPressed, quakeSim.TriggerEarthquake);

            // ==================== 6. DAPUR RINGKAS (KOMPOR & WASTAFEL MENGHADAP TEMBOK UJUNG KANAN X = +5.2) ====================
            BuildKitchenArea(
                matWood, matMetal,
                out HazardSwitchInteractable gasSwitch,
                out HazardSwitchInteractable mcbSwitch,
                out Transform komporBtnTransform,
                out Transform mcbBtnTransform
            );

            // ==================== 7. PINTU EVAKUASI (TENGAH DEPAN) ====================
            VirtualDoorInteractable exitDoor = BuildEvacuationDoorFront(new Vector3(1.4f, 0f, -2.0f), matWood, matDarkWood, matMetal);

            // ==================== 8. MENU SMART TV & PAPAN SKOR ====================
            CreateVRMenus(uiCtrl, out GameObject briefingPanel, out GameObject scorePanel,
                out TMP_Text diffText, out TMP_Text scoreText, out TMP_Text timeText);

            // ==================== 9. TRIGGER TITIK KUMPUL AMAN ====================
            GameObject assemblyZone = new GameObject("Titik_Kumpul_Trigger");
            assemblyZone.transform.position = new Vector3(1.8f, 1f, -4.35f);
            BoxCollider assemblyCol = assemblyZone.AddComponent<BoxCollider>();
            assemblyCol.isTrigger = true;
            assemblyCol.size = new Vector3(2.4f, 2f, 2.4f);
            AssemblyPointTrigger assemblyTrig = assemblyZone.AddComponent<AssemblyPointTrigger>();
            SerializedObject soAsm = new SerializedObject(assemblyTrig);
            soAsm.FindProperty("evacuationManager").objectReferenceValue = evacMgr;
            soAsm.ApplyModifiedPropertiesWithoutUndo();

            // ==================== 10. PANAH PETUNJUK 3D & MISSION CHECKLIST HUD ====================
            BuildObjectivePointer(
                evacMgr, gasSwitch, mcbSwitch, exitDoor,
                briefingPanel.transform.parent,
                kotakP3k.transform,
                tasSiaga.transform,
                ibuTarget,
                komporBtnTransform,
                mcbBtnTransform,
                exitDoor.transform,
                assemblyZone.transform
            );

            BuildMissionChecklistHUD(evacMgr, gasSwitch, mcbSwitch);

            // ==================== 11. HUBUNGKAN REFERENSI GAME MANAGER ====================
            Light mainRoomLight = GameObject.Find("Lampu_RuangKeluarga_Light").GetComponent<Light>();

            SerializedObject soQuake = new SerializedObject(quakeSim);
            SerializedProperty propsProp = soQuake.FindProperty("dynamicProps");
            propsProp.arraySize = dynamicRbs.Length;
            for (int i = 0; i < dynamicRbs.Length; i++)
            {
                propsProp.GetArrayElementAtIndex(i).objectReferenceValue = dynamicRbs[i];
            }
            soQuake.FindProperty("roomVisualRoot").objectReferenceValue = wallsRoot.transform;
            soQuake.FindProperty("roomLight").objectReferenceValue = mainRoomLight;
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
            Debug.Log("Scene SiagaGempa VR (Kamar kiri sofa + Rak kanan pintu + Dapur ringkas menghadap tembok kanan) berhasil dibuat!");
        }

        // ==================== BUILDER RUANGAN & OBJEK ====================

        private static void CreateRoomLight(string name, Vector3 pos, float range, float intensity)
        {
            GameObject obj = new GameObject(name);
            obj.transform.position = pos;
            Light l = obj.AddComponent<Light>();
            l.type = LightType.Point;
            l.range = range;
            l.intensity = intensity;
            l.color = new Color(1f, 0.95f, 0.86f);
        }

        private static VirtualDoorInteractable BuildBedroomDoorNorth(Vector3 doorCenter, Material woodMat, Material frameMat, Material metalMat)
        {
            GameObject frameRoot = new GameObject("Kusen_Pintu_Kamar");
            CreateBoxMat("Kusen_Kamar_L", doorCenter + new Vector3(-0.54f, 1.05f, 0f), new Vector3(0.08f, 2.15f, 0.24f), frameMat, frameRoot.transform);
            CreateBoxMat("Kusen_Kamar_R", doorCenter + new Vector3(0.54f, 1.05f, 0f), new Vector3(0.08f, 2.15f, 0.24f), frameMat, frameRoot.transform);
            CreateBoxMat("Kusen_Kamar_Top", doorCenter + new Vector3(0f, 2.12f, 0f), new Vector3(1.16f, 0.10f, 0.24f), frameMat, frameRoot.transform);
            CreateFloatingLabel(frameRoot.transform, doorCenter + new Vector3(0f, 2.38f, -0.16f), "KAMAR TIDUR", 0.0018f, Quaternion.identity);

            GameObject pivot = new GameObject("Pintu_Kamar_Pivot");
            pivot.transform.position = doorCenter + new Vector3(-0.5f, 0f, 0f);

            GameObject daunPintu = CreateBoxMat("Pintu_Kamar_Tidur", doorCenter + new Vector3(0f, 1.04f, 0f), new Vector3(0.98f, 2.06f, 0.08f), woodMat, pivot.transform);
            CreateVisualPart(PrimitiveType.Cube, "Panel_Kamar_Atas", daunPintu.transform, new Vector3(0f, 0.42f, 0f), new Vector3(0.66f, 0.70f, 0.10f), frameMat);
            CreateVisualPart(PrimitiveType.Cube, "Panel_Kamar_Bawah", daunPintu.transform, new Vector3(0f, -0.42f, 0f), new Vector3(0.66f, 0.70f, 0.10f), frameMat);
            CreateVisualPart(PrimitiveType.Cube, "Gagang_Kamar_Luar", daunPintu.transform, new Vector3(0.36f, -0.05f, -0.08f), new Vector3(0.16f, 0.05f, 0.08f), metalMat);
            CreateVisualPart(PrimitiveType.Cube, "Gagang_Kamar_Dalam", daunPintu.transform, new Vector3(0.36f, -0.05f, 0.08f), new Vector3(0.16f, 0.05f, 0.08f), metalMat);

            VirtualDoorInteractable doorInteract = daunPintu.AddComponent<VirtualDoorInteractable>();
            SerializedObject so = new SerializedObject(doorInteract);
            so.FindProperty("doorPivot").objectReferenceValue = pivot.transform;
            so.FindProperty("openAngleY").floatValue = -95f; // Buka ke dalam kamar (+Z)
            so.ApplyModifiedPropertiesWithoutUndo();
            return doorInteract;
        }

        private static VirtualDoorInteractable BuildEvacuationDoorFront(Vector3 doorCenter, Material woodMat, Material frameMat, Material metalMat)
        {
            GameObject frameRoot = new GameObject("Kusen_Pintu_Evakuasi");
            CreateBoxMat("Kusen_Kiri", doorCenter + new Vector3(-0.54f, 1.05f, 0f), new Vector3(0.08f, 2.15f, 0.24f), frameMat, frameRoot.transform);
            CreateBoxMat("Kusen_Kanan", doorCenter + new Vector3(0.54f, 1.05f, 0f), new Vector3(0.08f, 2.15f, 0.24f), frameMat, frameRoot.transform);
            CreateBoxMat("Kusen_Atas", doorCenter + new Vector3(0f, 2.12f, 0f), new Vector3(1.16f, 0.10f, 0.24f), frameMat, frameRoot.transform);

            GameObject exitSign = CreateBoxMat("Rambu_EXIT", doorCenter + new Vector3(0f, 2.38f, 0.14f), new Vector3(0.68f, 0.24f, 0.05f), CreateMat(new Color(0.12f, 0.62f, 0.28f), 0.3f), frameRoot.transform);
            CreateFloatingLabel(exitSign.transform, new Vector3(0f, 0f, 0.04f), "EXIT / EVAKUASI", 0.002f, Quaternion.Euler(0f, 180f, 0f));

            GameObject pintuPivot = new GameObject("Pintu_Evakuasi_Pivot");
            pintuPivot.transform.position = doorCenter + new Vector3(-0.5f, 0f, 0f);

            GameObject daunPintu = CreateBoxMat("Pintu_Evakuasi", doorCenter + new Vector3(0f, 1.04f, 0f), new Vector3(0.98f, 2.06f, 0.08f), woodMat, pintuPivot.transform);
            CreateVisualPart(PrimitiveType.Cube, "Panel_Pintu_Atas", daunPintu.transform, new Vector3(0f, 0.42f, 0f), new Vector3(0.66f, 0.70f, 0.10f), frameMat);
            CreateVisualPart(PrimitiveType.Cube, "Panel_Pintu_Bawah", daunPintu.transform, new Vector3(0f, -0.42f, 0f), new Vector3(0.66f, 0.70f, 0.10f), frameMat);
            CreateVisualPart(PrimitiveType.Cube, "Gagang_Pintu_Dalam", daunPintu.transform, new Vector3(0.36f, -0.05f, 0.08f), new Vector3(0.16f, 0.05f, 0.08f), metalMat);
            CreateVisualPart(PrimitiveType.Cube, "Gagang_Pintu_Luar", daunPintu.transform, new Vector3(0.36f, -0.05f, -0.08f), new Vector3(0.16f, 0.05f, 0.08f), metalMat);

            VirtualDoorInteractable doorInteract = daunPintu.AddComponent<VirtualDoorInteractable>();
            SerializedObject soDoor = new SerializedObject(doorInteract);
            soDoor.FindProperty("doorPivot").objectReferenceValue = pintuPivot.transform;
            soDoor.FindProperty("openAngleY").floatValue = 95f;
            soDoor.ApplyModifiedPropertiesWithoutUndo();
            return doorInteract;
        }

        private static GameObject BuildCoffeeTable(Vector3 pos, Material topMat, Material legMat)
        {
            GameObject meja = new GameObject("Meja_Tengah");
            meja.transform.position = pos;
            CreateBoxMat("Daun_Meja", pos + new Vector3(0f, 0.56f, 0f), new Vector3(0.95f, 0.08f, 1.45f), topMat, meja.transform);
            CreateBoxMat("Kaki_1", pos + new Vector3(-0.38f, 0.27f, 0.62f), new Vector3(0.08f, 0.54f, 0.08f), legMat, meja.transform);
            CreateBoxMat("Kaki_2", pos + new Vector3(0.38f, 0.27f, 0.62f), new Vector3(0.08f, 0.54f, 0.08f), legMat, meja.transform);
            CreateBoxMat("Kaki_3", pos + new Vector3(-0.38f, 0.27f, -0.62f), new Vector3(0.08f, 0.54f, 0.08f), legMat, meja.transform);
            CreateBoxMat("Kaki_4", pos + new Vector3(0.38f, 0.27f, -0.62f), new Vector3(0.08f, 0.54f, 0.08f), legMat, meja.transform);
            return meja;
        }

        private static GameObject BuildEmergencyBackpack(Vector3 pos, EvacuationManager evacMgr)
        {
            GameObject bag = new GameObject("Tas_Siaga_Bencana");
            bag.transform.position = pos;
            BoxCollider mainCol = bag.AddComponent<BoxCollider>();
            mainCol.size = new Vector3(0.36f, 0.44f, 0.24f);
            mainCol.center = new Vector3(0f, 0.22f, 0f);

            Material matRed = CreateMat(new Color(0.80f, 0.18f, 0.16f), 0.2f);
            Material matDark = CreateMat(new Color(0.18f, 0.18f, 0.20f), 0.2f);
            Material matWhite = CreateMat(Color.white, 0.1f);

            CreateVisualPart(PrimitiveType.Cube, "Badan_Tas", bag.transform, new Vector3(0f, 0.22f, 0f), new Vector3(0.34f, 0.40f, 0.18f), matRed);
            CreateVisualPart(PrimitiveType.Cube, "Saku_Depan", bag.transform, new Vector3(0f, 0.14f, 0.11f), new Vector3(0.26f, 0.20f, 0.07f), matDark);
            CreateVisualPart(PrimitiveType.Cube, "Gagang_Atas", bag.transform, new Vector3(0f, 0.44f, 0f), new Vector3(0.14f, 0.04f, 0.04f), matDark);
            CreateVisualPart(PrimitiveType.Cube, "Tali_Kiri", bag.transform, new Vector3(-0.10f, 0.22f, -0.10f), new Vector3(0.05f, 0.34f, 0.03f), matDark);
            CreateVisualPart(PrimitiveType.Cube, "Tali_Kanan", bag.transform, new Vector3(0.10f, 0.22f, -0.10f), new Vector3(0.05f, 0.34f, 0.03f), matDark);
            CreateVisualPart(PrimitiveType.Cube, "Palang_H", bag.transform, new Vector3(0f, 0.15f, 0.148f), new Vector3(0.10f, 0.03f, 0.01f), matWhite);
            CreateVisualPart(PrimitiveType.Cube, "Palang_V", bag.transform, new Vector3(0f, 0.15f, 0.148f), new Vector3(0.03f, 0.10f, 0.01f), matWhite);

            CreateFloatingLabel(bag.transform, new Vector3(0f, 0.56f, 0f), "TAS SIAGA", 0.0016f);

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

            CreateVisualPart(PrimitiveType.Cube, "Bodi_P3K", kit.transform, new Vector3(0f, 0.09f, 0f), new Vector3(0.28f, 0.16f, 0.20f), matWhite);
            CreateVisualPart(PrimitiveType.Cube, "Gagang_P3K", kit.transform, new Vector3(0f, 0.19f, 0f), new Vector3(0.11f, 0.03f, 0.03f), matRed);
            CreateVisualPart(PrimitiveType.Cube, "Kunci_L", kit.transform, new Vector3(-0.08f, 0.11f, -0.102f), new Vector3(0.03f, 0.04f, 0.015f), matLatch);
            CreateVisualPart(PrimitiveType.Cube, "Kunci_R", kit.transform, new Vector3(0.08f, 0.11f, -0.102f), new Vector3(0.03f, 0.04f, 0.015f), matLatch);
            CreateVisualPart(PrimitiveType.Cube, "Palang_Atas_H", kit.transform, new Vector3(0f, 0.172f, 0f), new Vector3(0.11f, 0.008f, 0.032f), matRed);
            CreateVisualPart(PrimitiveType.Cube, "Palang_Atas_V", kit.transform, new Vector3(0f, 0.172f, 0f), new Vector3(0.032f, 0.008f, 0.11f), matRed);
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

        private static void BuildSofa(Vector3 pos, Material fabricMat, Material woodMat, Quaternion? rot = null)
        {
            GameObject sofa = new GameObject("Sofa_RuangKeluarga");
            sofa.transform.position = pos;
            if (rot.HasValue) sofa.transform.rotation = rot.Value;
            CreateVisualPart(PrimitiveType.Cube, "Dudukan_Sofa", sofa.transform, new Vector3(0f, 0.28f, 0f), new Vector3(2.0f, 0.26f, 0.80f), fabricMat);
            CreateVisualPart(PrimitiveType.Cube, "Sandaran_Sofa", sofa.transform, new Vector3(0f, 0.62f, -0.29f), new Vector3(2.0f, 0.54f, 0.22f), fabricMat);
            CreateVisualPart(PrimitiveType.Cube, "Sandaran_Tangan_L", sofa.transform, new Vector3(-0.92f, 0.44f, 0f), new Vector3(0.18f, 0.44f, 0.80f), fabricMat);
            CreateVisualPart(PrimitiveType.Cube, "Sandaran_Tangan_R", sofa.transform, new Vector3(0.92f, 0.44f, 0f), new Vector3(0.18f, 0.44f, 0.80f), fabricMat);
            CreateVisualPart(PrimitiveType.Cube, "Bantal_1", sofa.transform, new Vector3(-0.50f, 0.48f, -0.13f), new Vector3(0.36f, 0.28f, 0.14f), CreateMat(new Color(0.86f, 0.80f, 0.70f), 0.1f));
            CreateVisualPart(PrimitiveType.Cube, "Bantal_2", sofa.transform, new Vector3(0.50f, 0.48f, -0.13f), new Vector3(0.36f, 0.28f, 0.14f), CreateMat(new Color(0.86f, 0.80f, 0.70f), 0.1f));
            CreateVisualPart(PrimitiveType.Cube, "Dasar_Kayu_Sofa", sofa.transform, new Vector3(0f, 0.10f, 0f), new Vector3(1.92f, 0.12f, 0.72f), woodMat);
        }

        private static void BuildTVCabinet(Vector3 pos, Material woodMat, Material metalMat, Quaternion? rot = null)
        {
            GameObject tvUnit = new GameObject("Meja_TV_dan_Televisi");
            tvUnit.transform.position = pos;
            if (rot.HasValue) tvUnit.transform.rotation = rot.Value;
            CreateVisualPart(PrimitiveType.Cube, "Kabinet_TV", tvUnit.transform, new Vector3(0f, 0.28f, 0f), new Vector3(0.46f, 0.56f, 1.85f), woodMat);
            CreateVisualPart(PrimitiveType.Cube, "Stand_TV", tvUnit.transform, new Vector3(0f, 0.66f, 0f), new Vector3(0.16f, 0.20f, 0.46f), metalMat);
            CreateVisualPart(PrimitiveType.Cube, "Frame_TV", tvUnit.transform, new Vector3(0f, 1.38f, 0f), new Vector3(0.08f, 1.15f, 1.76f), CreateMat(new Color(0.09f, 0.09f, 0.11f), 0.45f));
            CreateVisualPart(PrimitiveType.Cube, "Layar_TV", tvUnit.transform, new Vector3(0.045f, 1.38f, 0f), new Vector3(0.01f, 1.03f, 1.66f), CreateMat(new Color(0.12f, 0.15f, 0.20f), 0.85f));
        }

        private static Transform BuildBedroomAndMother(Material woodMat, Material darkWoodMat, Material metalMat, EvacuationManager evacMgr, VirtualDoorInteractable bedroomDoor)
        {
            GameObject bedroom = new GameObject("Zona_Kamar_Tidur");

            // Tempat Tidur di sisi kiri kamar (X -6.3..-1.5, Z +3.0..+7.6), kepala di dinding belakang Z = +7.5
            GameObject bed = new GameObject("Tempat_Tidur");
            bed.transform.SetParent(bedroom.transform, false);
            bed.transform.position = new Vector3(-4.6f, 0f, 6.2f);
            bed.transform.rotation = Quaternion.Euler(0f, 90f, 0f);

            CreateVisualPart(PrimitiveType.Cube, "Rangka_Kasur", bed.transform, new Vector3(0f, 0.22f, 0f), new Vector3(2.2f, 0.28f, 1.72f), woodMat);
            CreateVisualPart(PrimitiveType.Cube, "Headboard", bed.transform, new Vector3(-1.05f, 0.68f, 0f), new Vector3(0.12f, 1.05f, 1.78f), woodMat);
            CreateVisualPart(PrimitiveType.Cube, "Kasur_Putih", bed.transform, new Vector3(0.04f, 0.45f, 0f), new Vector3(2.05f, 0.22f, 1.60f), CreateMat(new Color(0.96f, 0.96f, 0.95f), 0.1f));
            CreateVisualPart(PrimitiveType.Cube, "Selimut_Biru", bed.transform, new Vector3(0.28f, 0.48f, 0f), new Vector3(1.52f, 0.23f, 1.64f), CreateMat(new Color(0.32f, 0.52f, 0.72f), 0.1f));
            CreateVisualPart(PrimitiveType.Cube, "Bantal_1", bed.transform, new Vector3(-0.74f, 0.62f, -0.36f), new Vector3(0.36f, 0.14f, 0.58f), CreateMat(Color.white, 0.1f));
            CreateVisualPart(PrimitiveType.Cube, "Bantal_2", bed.transform, new Vector3(-0.74f, 0.62f, 0.36f), new Vector3(0.36f, 0.14f, 0.58f), CreateMat(Color.white, 0.1f));

            // Meja Nakas & Lampu Tidur di sebelah kiri kasur
            GameObject nakas = new GameObject("Meja_Nakas_Lampu");
            nakas.transform.SetParent(bedroom.transform, false);
            nakas.transform.position = new Vector3(-5.8f, 0f, 7.05f);
            CreateVisualPart(PrimitiveType.Cube, "Bodi_Nakas", nakas.transform, new Vector3(0f, 0.28f, 0f), new Vector3(0.50f, 0.56f, 0.50f), woodMat);
            CreateVisualPart(PrimitiveType.Cylinder, "Tiang_LampuTidur", nakas.transform, new Vector3(0f, 0.68f, 0f), new Vector3(0.04f, 0.12f, 0.04f), metalMat);
            CreateVisualPart(PrimitiveType.Cylinder, "Kap_LampuTidur", nakas.transform, new Vector3(0f, 0.84f, 0f), new Vector3(0.24f, 0.11f, 0.24f), CreateMat(new Color(0.98f, 0.90f, 0.70f), 0.4f));

            // Lemari Pakaian di sisi kanan kamar (mepet dinding kanan kamar X = -1.98)
            GameObject lemari = new GameObject("Lemari_Pakaian");
            lemari.transform.SetParent(bedroom.transform, false);
            lemari.transform.position = new Vector3(-1.98f, 0f, 5.9f);
            lemari.transform.rotation = Quaternion.Euler(0f, 90f, 0f);
            CreateVisualPart(PrimitiveType.Cube, "Bodi_Lemari", lemari.transform, new Vector3(0f, 1.05f, 0f), new Vector3(1.50f, 2.1f, 0.58f), woodMat);
            CreateVisualPart(PrimitiveType.Cube, "Garis_Pintu_Lemari", lemari.transform, new Vector3(0f, 1.05f, -0.295f), new Vector3(0.02f, 2.0f, 0.01f), darkWoodMat);
            CreateVisualPart(PrimitiveType.Cube, "Handle_Lemari_L", lemari.transform, new Vector3(-0.09f, 1.05f, -0.31f), new Vector3(0.03f, 0.18f, 0.04f), metalMat);
            CreateVisualPart(PrimitiveType.Cube, "Handle_Lemari_R", lemari.transform, new Vector3(0.09f, 1.05f, -0.31f), new Vector3(0.03f, 0.18f, 0.04f), metalMat);

            // Karakter 3D Ibu telentang rapi di atas bantal
            GameObject ibuRoot = new GameObject("Karakter_Ibu");
            ibuRoot.transform.SetParent(bedroom.transform, false);
            ibuRoot.transform.position = new Vector3(-4.25f, 0.72f, 5.55f);

            BoxCollider ibuCol = ibuRoot.AddComponent<BoxCollider>();
            ibuCol.size = new Vector3(0.90f, 0.85f, 1.65f);
            ibuCol.center = new Vector3(0f, 0.15f, 0.70f);

            GameObject ibuBody = new GameObject("Body_Ibu_Pivot");
            ibuBody.transform.SetParent(ibuRoot.transform, false);
            ibuBody.transform.localPosition = Vector3.zero;
            ibuBody.transform.localRotation = Quaternion.LookRotation(Vector3.up, Vector3.forward);

            Material matBaju = CreateMat(new Color(0.68f, 0.42f, 0.74f), 0.15f);
            Material matHijab = CreateMat(new Color(0.92f, 0.65f, 0.74f), 0.15f);
            Material matKulit = CreateMat(new Color(0.90f, 0.76f, 0.64f), 0.15f);

            CreateVisualPart(PrimitiveType.Cylinder, "Kaki_Ibu_L", ibuBody.transform, new Vector3(-0.10f, 0.34f, 0f), new Vector3(0.13f, 0.34f, 0.13f), CreateMat(new Color(0.32f, 0.42f, 0.56f), 0.15f));
            CreateVisualPart(PrimitiveType.Cylinder, "Kaki_Ibu_R", ibuBody.transform, new Vector3(0.10f, 0.34f, 0f), new Vector3(0.13f, 0.34f, 0.13f), CreateMat(new Color(0.32f, 0.42f, 0.56f), 0.15f));
            CreateVisualPart(PrimitiveType.Cube, "Badan_Ibu", ibuBody.transform, new Vector3(0f, 0.92f, 0f), new Vector3(0.38f, 0.56f, 0.22f), matBaju);
            CreateVisualPart(PrimitiveType.Cylinder, "Lengan_Ibu_L", ibuBody.transform, new Vector3(-0.24f, 0.88f, 0f), new Vector3(0.10f, 0.24f, 0.10f), matBaju);
            CreateVisualPart(PrimitiveType.Cylinder, "Lengan_Ibu_R", ibuBody.transform, new Vector3(0.24f, 0.88f, 0f), new Vector3(0.10f, 0.24f, 0.10f), matBaju);
            CreateVisualPart(PrimitiveType.Sphere, "Kepala_Ibu", ibuBody.transform, new Vector3(0f, 1.38f, 0f), new Vector3(0.26f, 0.28f, 0.26f), matKulit);
            CreateVisualPart(PrimitiveType.Sphere, "Hijab_Ibu", ibuBody.transform, new Vector3(0f, 1.41f, -0.02f), new Vector3(0.30f, 0.30f, 0.28f), matHijab);

            GameObject dlgCanvas = CreateWorldCanvas("Dialog_Ibu_Canvas", ibuRoot.transform, new Vector3(0f, 0.85f, 0.6f), new Vector2(460f, 115f), 0.0022f, interactive: false);
            GameObject dlgBg = CreatePanel(dlgCanvas.transform, "BG", new Color(0.12f, 0.14f, 0.20f, 0.92f), raycastTarget: false);
            TMP_Text dlgTxt = CreateTMPText(dlgBg.transform, "Txt", "Ibu sedang istirahat (Zzz...)\nKlik Ibu untuk membangunkan!", 22, Color.white, Vector2.zero, new Vector2(420f, 95f));
            dlgTxt.raycastTarget = false;

            MotherCharacterInteractable motherScript = ibuRoot.AddComponent<MotherCharacterInteractable>();
            SerializedObject soMother = new SerializedObject(motherScript);
            soMother.FindProperty("evacuationManager").objectReferenceValue = evacMgr;
            soMother.FindProperty("bedroomDoor").objectReferenceValue = bedroomDoor;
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
            CreateVisualPart(PrimitiveType.Cylinder, "Kap_Lampu", lamp.transform, new Vector3(0f, 0f, 0f), new Vector3(0.42f, 0.09f, 0.42f), CreateMat(new Color(0.95f, 0.90f, 0.78f), 0.3f));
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

            // Meja Dapur + Wastafel + Kompor menghadap ke tembok ujung kanan (X = +4.72, Z = +0.1..+2.7)
            CreateBoxMat("Meja_Dapur_Utama", new Vector3(4.72f, 0.42f, 1.45f), new Vector3(0.76f, 0.84f, 2.70f), counterMat, kitchen.transform);
            CreateBoxMat("Top_Granit_Dapur", new Vector3(4.72f, 0.86f, 1.45f), new Vector3(0.82f, 0.06f, 2.76f), CreateMat(new Color(0.88f, 0.88f, 0.86f), 0.6f), kitchen.transform);
            CreateBoxMat("Bak_Cuci_Piring", new Vector3(4.72f, 0.895f, 2.30f), new Vector3(0.44f, 0.02f, 0.56f), metalMat, kitchen.transform);

            // Kompor Gas 2 Tungku diputar menghadap -X (sejajar tembok ujung kanan!)
            Material matDarkIron = CreateMat(new Color(0.14f, 0.14f, 0.16f), 0.35f, 0.4f);
            Material matBrass = CreateMat(new Color(0.82f, 0.66f, 0.24f), 0.7f, 0.8f);
            GameObject kompor = new GameObject("Kompor_Gas");
            kompor.transform.SetParent(kitchen.transform, false);
            kompor.transform.position = new Vector3(4.72f, 0.94f, 1.05f);
            kompor.transform.rotation = Quaternion.Euler(0f, 90f, 0f); // menghadap -X ke dalam dapur

            CreateVisualPart(PrimitiveType.Cube, "Bodi_Kompor", kompor.transform, Vector3.zero, new Vector3(0.92f, 0.11f, 0.54f), metalMat);
            for (int side = -1; side <= 1; side += 2)
            {
                float xOff = side * 0.23f;
                CreateVisualPart(PrimitiveType.Cylinder, $"Tungku_{side}", kompor.transform, new Vector3(xOff, 0.062f, 0.02f), new Vector3(0.22f, 0.015f, 0.22f), matDarkIron);
                CreateVisualPart(PrimitiveType.Cube, $"Tatakan_A_{side}", kompor.transform, new Vector3(xOff, 0.082f, 0.02f), new Vector3(0.28f, 0.018f, 0.025f), matDarkIron);
                CreateVisualPart(PrimitiveType.Cube, $"Tatakan_B_{side}", kompor.transform, new Vector3(xOff, 0.082f, 0.02f), new Vector3(0.025f, 0.018f, 0.28f), matDarkIron);
                CreateVisualPart(PrimitiveType.Cylinder, $"Knob_{side}", kompor.transform, new Vector3(xOff, 0f, -0.28f), new Vector3(0.055f, 0.025f, 0.055f), matDarkIron, Quaternion.Euler(90f, 0f, 0f));
            }
            CreateVisualPart(PrimitiveType.Cylinder, "Panci_Masak", kompor.transform, new Vector3(-0.23f, 0.175f, 0.02f), new Vector3(0.25f, 0.09f, 0.25f), CreateMat(new Color(0.68f, 0.72f, 0.76f), 0.75f, 0.7f));
            CreateVisualPart(PrimitiveType.Sphere, "Tutup_Knob_Panci", kompor.transform, new Vector3(-0.23f, 0.275f, 0.02f), new Vector3(0.05f, 0.04f, 0.05f), matDarkIron);
            CreateVisualPart(PrimitiveType.Cube, "Gagang_Panci", kompor.transform, new Vector3(-0.43f, 0.195f, 0.02f), new Vector3(0.18f, 0.025f, 0.035f), matDarkIron);

            GameObject apiKompor = new GameObject("Visual_Api_Kompor");
            apiKompor.transform.SetParent(kompor.transform, false);
            apiKompor.transform.localPosition = new Vector3(-0.23f, 0.088f, 0.02f);
            CreateVisualPart(PrimitiveType.Sphere, "Api_Luar", apiKompor.transform, Vector3.zero, new Vector3(0.19f, 0.065f, 0.19f), CreateMat(new Color(1f, 0.45f, 0.06f), 0.9f));
            CreateVisualPart(PrimitiveType.Sphere, "Api_Biru", apiKompor.transform, new Vector3(0f, -0.01f, 0f), new Vector3(0.14f, 0.045f, 0.14f), CreateMat(new Color(0.2f, 0.6f, 1f), 0.9f));

            gasSwitch = kompor.AddComponent<HazardSwitchInteractable>();
            WireHazardSwitch(gasSwitch, HazardSwitchInteractable.HazardType.GasStove, apiKompor);

            // Tabung Gas LPG 3kg di ujung depan meja dapur (X = 4.75, Z = -0.25)
            GameObject lpg = new GameObject("Tabung_LPG");
            lpg.transform.SetParent(kitchen.transform);
            lpg.transform.position = new Vector3(4.75f, 0f, -0.22f);
            Material matLpg = CreateMat(new Color(0.32f, 0.68f, 0.26f), 0.45f);
            CreateVisualPart(PrimitiveType.Cylinder, "Bodi_LPG", lpg.transform, new Vector3(0f, 0.24f, 0f), new Vector3(0.28f, 0.22f, 0.28f), matLpg);
            CreateVisualPart(PrimitiveType.Sphere, "Bahu_LPG", lpg.transform, new Vector3(0f, 0.43f, 0f), new Vector3(0.27f, 0.14f, 0.27f), matLpg);
            CreateVisualPart(PrimitiveType.Cylinder, "Cincin_Atas_LPG", lpg.transform, new Vector3(0f, 0.52f, 0f), new Vector3(0.16f, 0.05f, 0.16f), matLpg);
            CreateVisualPart(PrimitiveType.Cylinder, "Regulator_LPG", lpg.transform, new Vector3(0f, 0.56f, 0f), new Vector3(0.06f, 0.05f, 0.06f), matBrass);
            // Selang Gas berbentuk L yang tersambung rapat dari Regulator Kuningan LPG langsung masuk ke bodi Kompor!
            CreateBoxMat("Selang_Gas_Vertikal", new Vector3(4.75f, 0.73f, -0.22f), new Vector3(0.032f, 0.34f, 0.032f), matDarkIron, kitchen.transform);
            CreateBoxMat("Selang_Gas_Horizontal", new Vector3(4.75f, 0.90f, 0.22f), new Vector3(0.032f, 0.032f, 0.92f), matDarkIron, kitchen.transform);

            BoxCollider komporCol = kompor.AddComponent<BoxCollider>();
            komporCol.size = new Vector3(0.95f, 0.35f, 0.60f);
            komporCol.center = new Vector3(0f, 0.12f, 0f);
            VirtualButtonInteractable komporDirectBtn = kompor.AddComponent<VirtualButtonInteractable>();
            SerializedObject soKDir = new SerializedObject(komporDirectBtn);
            soKDir.FindProperty("linkedHazardSwitch").objectReferenceValue = gasSwitch;
            soKDir.FindProperty("pressedOffset").vector3Value = Vector3.zero;
            soKDir.ApplyModifiedPropertiesWithoutUndo();

            GameObject komporBtn = CreateVirtualButton(
                "Tombol_Matikan_Kompor",
                new Vector3(4.30f, 0.96f, 1.05f),
                gasSwitch,
                "MATIKAN KOMPOR",
                Quaternion.Euler(0f, 90f, 0f),
                new Vector3(-0.02f, 0.28f, 0f)
            );
            komporBtnTransform = komporBtn.transform;

            // Panel Listrik MCB di dinding ujung kanan dapur (X = 5.04, Z = -0.95)
            GameObject panelMcb = new GameObject("Panel_Listrik_MCB");
            panelMcb.transform.SetParent(kitchen.transform, false);
            panelMcb.transform.position = new Vector3(5.04f, 1.55f, -0.95f);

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

            BoxCollider mcbCol = panelMcb.AddComponent<BoxCollider>();
            mcbCol.size = new Vector3(0.28f, 0.64f, 0.50f);
            VirtualButtonInteractable mcbDirectBtn = panelMcb.AddComponent<VirtualButtonInteractable>();
            SerializedObject soMDir = new SerializedObject(mcbDirectBtn);
            soMDir.FindProperty("linkedHazardSwitch").objectReferenceValue = mcbSwitch;
            soMDir.FindProperty("pressedOffset").vector3Value = Vector3.zero;
            soMDir.ApplyModifiedPropertiesWithoutUndo();

            GameObject mcbBtn = CreateVirtualButton(
                "Tombol_Matikan_MCB",
                new Vector3(4.88f, 1.38f, -0.95f),
                mcbSwitch,
                "MATIKAN MCB",
                Quaternion.Euler(0f, 90f, 0f),
                new Vector3(-0.02f, 0.54f, 0f)
            );
            mcbBtnTransform = mcbBtn.transform;
        }

        private static Rigidbody[] BuildBookshelfAndProps(Vector3 pos, Material woodMat, Rigidbody lampRb, Quaternion? rot = null)
        {
            GameObject shelf = new GameObject("Rak_Buku");
            shelf.transform.position = pos;
            if (rot.HasValue) shelf.transform.rotation = rot.Value;

            CreateVisualPart(PrimitiveType.Cube, "Sisi_Kiri_Rak", shelf.transform, new Vector3(0f, 0.9f, -0.56f), new Vector3(0.45f, 1.8f, 0.06f), woodMat);
            CreateVisualPart(PrimitiveType.Cube, "Sisi_Kanan_Rak", shelf.transform, new Vector3(0f, 0.9f, 0.56f), new Vector3(0.45f, 1.8f, 0.06f), woodMat);
            CreateVisualPart(PrimitiveType.Cube, "Papan_1", shelf.transform, new Vector3(0f, 0.55f, 0f), new Vector3(0.45f, 0.05f, 1.12f), woodMat);
            CreateVisualPart(PrimitiveType.Cube, "Papan_2", shelf.transform, new Vector3(0f, 1.15f, 0f), new Vector3(0.45f, 0.05f, 1.12f), woodMat);
            CreateVisualPart(PrimitiveType.Cube, "Papan_3", shelf.transform, new Vector3(0f, 1.78f, 0f), new Vector3(0.45f, 0.05f, 1.18f), woodMat);
            // Collider rak agar buku tidak tembus
            BoxCollider p2Col = shelf.AddComponent<BoxCollider>();
            p2Col.center = new Vector3(0f, 1.15f, 0f);
            p2Col.size = new Vector3(0.45f, 0.06f, 1.12f);

            Color[] bookColors = {
                new Color(0.75f, 0.22f, 0.22f),
                new Color(0.22f, 0.42f, 0.72f),
                new Color(0.25f, 0.58f, 0.32f),
                new Color(0.85f, 0.65f, 0.20f)
            };

            Rigidbody[] rbs = new Rigidbody[6];
            for (int i = 0; i < 4; i++)
            {
                Vector3 localBookPos = new Vector3(0.08f, 1.32f, -0.32f + i * 0.20f);
                Vector3 worldBookPos = shelf.transform.TransformPoint(localBookPos);
                GameObject buku = CreateBoxMat($"Buku_Dinamis_{i + 1}", worldBookPos, new Vector3(0.07f, 0.24f, 0.22f), CreateMat(bookColors[i], 0.2f));
                rbs[i] = buku.AddComponent<Rigidbody>();
                rbs[i].mass = 0.4f;
            }

            Vector3 vasWorldPos = shelf.transform.TransformPoint(new Vector3(0.05f, 1.94f, 0.2f));
            GameObject vas = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            vas.name = "Vas_Dinamis";
            vas.transform.position = vasWorldPos;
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
            CreateVisualPart(PrimitiveType.Cube, "Papan_Rambu", sign.transform, new Vector3(0f, 2.05f, 0f), new Vector3(0.95f, 0.55f, 0.06f), CreateMat(new Color(0.12f, 0.58f, 0.28f), 0.2f));
            CreateFloatingLabel(sign.transform, new Vector3(0f, 2.05f, 0.05f), "TITIK KUMPUL\nAMAN", 0.0022f, Quaternion.Euler(0f, 180f, 0f));
        }

        private static void BuildStylizedTree(Vector3 pos)
        {
            GameObject tree = new GameObject("Pohon_Halaman");
            tree.transform.position = pos;
            CreateVisualPart(PrimitiveType.Cylinder, "Batang", tree.transform, new Vector3(0f, 0.85f, 0f), new Vector3(0.26f, 0.85f, 0.26f), CreateMat(new Color(0.42f, 0.28f, 0.16f), 0.1f));
            CreateVisualPart(PrimitiveType.Sphere, "Daun_1", tree.transform, new Vector3(0f, 2.0f, 0f), new Vector3(1.25f, 1.15f, 1.25f), CreateMat(new Color(0.22f, 0.52f, 0.22f), 0.1f));
            CreateVisualPart(PrimitiveType.Sphere, "Daun_2", tree.transform, new Vector3(0.32f, 1.75f, 0.22f), new Vector3(0.88f, 0.80f, 0.88f), CreateMat(new Color(0.26f, 0.58f, 0.25f), 0.1f));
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

        private static void CreateVRMenus(
            SimulationUIController uiCtrl,
            out GameObject briefingPanel,
            out GameObject scorePanel,
            out TMP_Text diffText,
            out TMP_Text scoreText,
            out TMP_Text timeText)
        {
            // Menu Utama tertanam rapi di dalam layar Smart TV di X = 1.98, Z = 0.75 (sejajar Sofa & Meja!)
            GameObject menuCanvas = CreateWorldCanvas("Menu_Utama_VR", null, new Vector3(1.98f, 1.38f, 0.75f), new Vector2(540f, 325f), 0.0030f);
            menuCanvas.transform.rotation = Quaternion.Euler(0f, 90f, 0f);
            briefingPanel = CreatePanel(menuCanvas.transform, "Briefing_Panel", new Color(0.10f, 0.13f, 0.18f, 0.96f));
            CreateTMPText(briefingPanel.transform, "Title", "SIAGAGEMPA VR\nSimulasi Mitigasi & Evakuasi", 28, Color.white, new Vector2(0f, 96f), new Vector2(480f, 75f));

            Button btnStart = CreateUIButton(briefingPanel.transform, "Btn_Mulai", "MULAI SIMULASI", new Vector2(0f, 8f), new Vector2(290f, 56f), new Color(0.16f, 0.56f, 0.30f), out _);
            UnityEventTools.AddPersistentListener(btnStart.onClick, uiCtrl.OnStartButtonClicked);

            Button btnDiff = CreateUIButton(briefingPanel.transform, "Btn_Skala", "Skala: Sedang (6.0 SR)", new Vector2(0f, -72f), new Vector2(320f, 52f), new Color(0.28f, 0.32f, 0.38f), out diffText);
            UnityEventTools.AddPersistentListener(btnDiff.onClick, uiCtrl.OnCycleDifficultyClicked);

            // Papan Skor di Halaman Titik Kumpul Aman
            GameObject scoreCanvas = CreateWorldCanvas("Papan_Skor_TitikKumpul", null, new Vector3(1.8f, 1.65f, -5.5f), new Vector2(480f, 320f), 0.0028f);
            scoreCanvas.transform.rotation = Quaternion.Euler(0f, 180f, 0f);
            scorePanel = CreatePanel(scoreCanvas.transform, "Scoreboard_Panel", new Color(0.12f, 0.14f, 0.18f, 0.94f));
            CreateTMPText(scorePanel.transform, "Score_Title", "EVAKUASI SELESAI", 30, Color.white, new Vector2(0f, 105f), new Vector2(440f, 50f));
            scoreText = CreateTMPText(scorePanel.transform, "Score_Val", "Skor: 0 / 100", 34, Color.white, new Vector2(0f, 35f), new Vector2(400f, 55f));
            timeText = CreateTMPText(scorePanel.transform, "Time_Val", "Waktu: 00:00", 26, new Color(0.85f, 0.85f, 0.85f), new Vector2(0f, -20f), new Vector2(400f, 45f));

            Button btnRestart = CreateUIButton(scorePanel.transform, "Btn_Ulangi", "ULANGI SIMULASI", new Vector2(0f, -95f), new Vector2(280f, 55f), new Color(0.22f, 0.45f, 0.68f), out _);
            UnityEventTools.AddPersistentListener(btnRestart.onClick, uiCtrl.OnRestartButtonClicked);
            scorePanel.SetActive(false);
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
