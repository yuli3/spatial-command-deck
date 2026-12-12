using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Oiyo.SpatialCommandDeck.Editor
{
    /// <summary>
    /// Authors the entire 3-Panel Spatial Command Deck + 3D Volumetric Workflow Loop + URP Materials
    /// directly into Assets/Scenes/SpatialCommandDeck.unity at build time so PICO SpatialAdapter
    /// exports every 3D slab, orb, connector rod, and WorldSpace Canvas cleanly into SpatialCommandDeck.unity.glb.
    /// </summary>
    public static class CommandDeckSceneSetup
    {
        private const string ScenePath = "Assets/Scenes/SpatialCommandDeck.unity";
        private const string ApkOutputPath = "Builds/SpatialCommandDeck.apk";
        private const string DefaultSpatialConfigPath = "Packages/com.bytedance.pico.spatialadapter/Resources/Default Spatial Camera Configuration.asset";

        private static readonly Color BgRoot = new Color(0.067f, 0.071f, 0.078f, 0.96f);   // #111214
        private static readonly Color BgCard = new Color(0.110f, 0.116f, 0.135f, 0.96f);   // #1c1d22
        private static readonly Color BorderCol = new Color(0.200f, 0.212f, 0.245f, 1f);   // #33363e
        private static readonly Color AccentBlue = new Color(0.231f, 0.510f, 0.965f, 1f);  // #3b82f6
        private static readonly Color AccentGreen = new Color(0.133f, 0.773f, 0.369f, 1f); // #22c55e
        private static readonly Color AccentAmber = new Color(0.961f, 0.620f, 0.043f, 1f); // #f59e0b
        private static readonly Color TextPrimary = new Color(0.957f, 0.957f, 0.961f, 1f);
        private static readonly Color TextMuted = new Color(0.680f, 0.680f, 0.720f, 1f);

        private static Material CreateSavedMat(string fileName, Color color, Color? emission = null)
        {
            if (!AssetDatabase.IsValidFolder("Assets/Materials"))
                AssetDatabase.CreateFolder("Assets", "Materials");
            string path = $"Assets/Materials/{fileName}.mat";
            var existing = AssetDatabase.LoadAssetAtPath<Material>(path);
            Shader sh = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            var mat = existing != null ? existing : new Material(sh);
            if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", color);
            if (mat.HasProperty("_Color")) mat.SetColor("_Color", color);
            if (mat.HasProperty("_Smoothness")) mat.SetFloat("_Smoothness", 0.55f);
            if (mat.HasProperty("_Metallic")) mat.SetFloat("_Metallic", 0.15f);
            if (emission.HasValue && mat.HasProperty("_EmissionColor"))
            {
                mat.EnableKeyword("_EMISSION");
                mat.SetColor("_EmissionColor", emission.Value);
            }
            if (existing == null) AssetDatabase.CreateAsset(mat, path);
            else EditorUtility.SetDirty(mat);
            return mat;
        }

        [MenuItem("OIYO/Spatial Command Deck/Build Main Scene")]
        public static void BuildMainScene()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
            var font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            var snapshot = LoadBuildSnapshot();

            // Create saved URP materials so SpatialAdapter GLB exporter bakes exact PBR colors
            var matSlab = CreateSavedMat("Mat_SlabDark", new Color(0.08f, 0.085f, 0.098f, 1f));
            var matFrame = CreateSavedMat("Mat_FrameZinc", new Color(0.22f, 0.24f, 0.28f, 1f));
            var matBlue = CreateSavedMat("Mat_AccentBlue", AccentBlue, AccentBlue * 0.6f);
            var matGreen = CreateSavedMat("Mat_AccentGreen", AccentGreen, AccentGreen * 0.6f);
            var matAmber = CreateSavedMat("Mat_AccentAmber", AccentAmber, AccentAmber * 0.6f);
            var matRod = CreateSavedMat("Mat_LoopConnector", new Color(0.28f, 0.55f, 0.98f, 1f), AccentBlue * 0.4f);

            var mainCam = Camera.main;
            if (mainCam != null)
            {
                mainCam.transform.position = new Vector3(0f, 0.05f, -1.75f);
                mainCam.transform.rotation = Quaternion.identity;
                mainCam.clearFlags = CameraClearFlags.SolidColor;
                mainCam.backgroundColor = new Color(0.055f, 0.059f, 0.067f, 1f);
            }

            if (UnityEngine.Object.FindAnyObjectByType<EventSystem>() == null)
            {
                var esGo = new GameObject("EventSystem");
                esGo.AddComponent<EventSystem>();
                var uiModType = Type.GetType("UnityEngine.InputSystem.UI.InputSystemUIInputModule, Unity.InputSystem");
                if (uiModType != null) esGo.AddComponent(uiModType);
            }

            // Root container centered at (0,0,0) inside SpatialCamera volume
            var deckHost = new GameObject("SpatialCommandDeck");
            deckHost.transform.position = Vector3.zero;
            deckHost.AddComponent<CommandDeckBootstrap>();

            var deckRoot = new GameObject("SpatialCommandDeckRoot").transform;
            deckRoot.SetParent(deckHost.transform, false);
            deckRoot.localPosition = Vector3.zero;

            // 1. LEFT PANEL (7-AI Roster)
            var leftCanvas = CreateAuthoredPanel(deckRoot, "LeftPanel_7Agents", new Vector3(-0.82f, 0f, -0.10f), -20f, new Vector2(540, 740), matSlab, matBlue, AccentBlue);
            MakeLabel(leftCanvas.transform, font, "HEADER", "7-AI COWORKER ROSTER", new Vector2(0, 324), new Vector2(490, 40), 22, FontStyle.Bold, AccentBlue);
            MakeLabel(leftCanvas.transform, font, "SUB", $"{snapshot.studioName} · {snapshot.updatedAtKst}", new Vector2(0, 290), new Vector2(490, 26), 14, FontStyle.Normal, TextMuted);
            float ay = 224f;
            foreach (var ag in snapshot.agents)
            {
                var card = MakeCard(leftCanvas.transform, $"Agent_{ag.id}", new Vector2(0, ay), new Vector2(492, 74), BgCard);
                Color badgeCol = ag.state == "working" ? AccentGreen : (ag.state == "waiting" ? AccentAmber : TextMuted);
                MakeCard(card, "StatusBar", new Vector2(-232, 0), new Vector2(8, 52), badgeCol);
                MakeLabel(card, font, "Name", $"{ag.name}  [{ag.tier.ToUpper()}]", new Vector2(-56, 15), new Vector2(310, 28), 18, FontStyle.Bold, TextPrimary, TextAnchor.MiddleLeft);
                MakeLabel(card, font, "State", ag.state.ToUpper(), new Vector2(172, 15), new Vector2(118, 26), 14, FontStyle.Bold, badgeCol, TextAnchor.MiddleRight);
                MakeLabel(card, font, "Task", $"{ag.currentTask} · {ag.lastReceipt}", new Vector2(10, -16), new Vector2(448, 26), 13, FontStyle.Normal, TextMuted, TextAnchor.MiddleLeft);
                ay -= 84f;
            }

            // 2. CENTER PANEL + 3D VOLUMETRIC WORKFLOW STAGE
            var centerCanvas = CreateAuthoredPanel(deckRoot, "CenterPanel_WorkflowMap", new Vector3(0f, 0f, 0.14f), 0f, new Vector2(760, 740), matSlab, matGreen, AccentGreen);
            MakeLabel(centerCanvas.transform, font, "TITLE", "SPATIAL COMMAND DECK", new Vector2(0, 326), new Vector2(700, 42), 26, FontStyle.Bold, TextPrimary);
            MakeLabel(centerCanvas.transform, font, "GOAL", $"{snapshot.dailyRevenueGoal}  |  {snapshot.currentRunRate}", new Vector2(0, 290), new Vector2(720, 26), 14, FontStyle.Normal, AccentGreen);
            MakeButton(centerCanvas.transform, font, "TabWorkflow", "3D Workflow Loop", new Vector2(-225, 244), new Vector2(210, 36), AccentBlue);
            MakeButton(centerCanvas.transform, font, "TabPrizes", "Prize Hunter ($101K+)", new Vector2(0, 244), new Vector2(210, 36), BgCard);
            MakeButton(centerCanvas.transform, font, "TabRevenue", "Revenue & Funnel", new Vector2(225, 244), new Vector2(210, 36), BgCard);

            var inspCard = MakeCard(centerCanvas.transform, "NodeInspector", new Vector2(0, -244), new Vector2(710, 192), BgCard);
            MakeLabel(inspCard, font, "InspTitle", "Spatial App Build  ·  [Build / ACTIVE]", new Vector2(0, 66), new Vector2(674, 34), 20, FontStyle.Bold, AccentBlue, TextAnchor.MiddleLeft);
            MakeLabel(inspCard, font, "InspBody", "Owner Agent: Gemini\n\nUnity 6 + PICO SpatialAdapter 3-panel command deck with WorldSpace UI and live OIYO snapshot bridge.", new Vector2(0, -14), new Vector2(674, 118), 15, FontStyle.Normal, TextPrimary, TextAnchor.UpperLeft);

            // 3D Volumetric Workflow Orbs centered cleanly inside the middle stage window (no overlap with header/tabs)
            var stageRoot = new GameObject("VolumetricWorkflowOrbs").transform;
            stageRoot.SetParent(deckRoot, false);
            stageRoot.localPosition = new Vector3(0f, -0.02f, -0.04f);

            int nCount = snapshot.workflowNodes.Count;
            Vector3[] cleanOffsets =
            {
                new Vector3(-0.26f,  0.10f,  0.02f),
                new Vector3(-0.10f,  0.17f, -0.04f),
                new Vector3( 0.10f,  0.17f, -0.04f),
                new Vector3( 0.26f,  0.10f,  0.02f),
                new Vector3( 0.14f, -0.07f,  0.04f),
                new Vector3(-0.14f, -0.07f,  0.04f),
            };
            for (int i = 0; i < nCount; i++)
            {
                var node = snapshot.workflowNodes[i];
                Vector3 a = cleanOffsets[i % cleanOffsets.Length];
                Vector3 b = cleanOffsets[(i + 1) % nCount % cleanOffsets.Length];
                node.localOffset = a;

                // 3D Orb (uniform sphere!)
                var orbGo = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                orbGo.name = $"NodeOrb_{node.id}";
                orbGo.transform.SetParent(stageRoot, false);
                orbGo.transform.localPosition = a;
                orbGo.transform.localScale = Vector3.one * 0.085f;
                orbGo.GetComponent<Renderer>().sharedMaterial = node.status == "done" ? matGreen : (node.status == "review" ? matAmber : matBlue);
                orbGo.AddComponent<SpatialNodeOrb>();

                // 3D Cylinder Connector Rod between consecutive orbs
                Vector3 diff = b - a;
                var rod = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                rod.name = $"Connector_{i}";
                UnityEngine.Object.DestroyImmediate(rod.GetComponent<Collider>());
                rod.transform.SetParent(stageRoot, false);
                rod.transform.localPosition = (a + b) * 0.5f;
                rod.transform.localRotation = Quaternion.FromToRotation(Vector3.up, diff.normalized);
                rod.transform.localScale = new Vector3(0.010f, diff.magnitude * 0.5f, 0.010f);
                rod.GetComponent<Renderer>().sharedMaterial = matRod;
            }

            // 3D Central Pedestal Frame under the Volumetric Loop
            var pedestal = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            pedestal.name = "HologramPedestal";
            UnityEngine.Object.DestroyImmediate(pedestal.GetComponent<Collider>());
            pedestal.transform.SetParent(stageRoot, false);
            pedestal.transform.localPosition = new Vector3(0f, -0.14f, 0.02f);
            pedestal.transform.localScale = new Vector3(0.46f, 0.010f, 0.22f);
            pedestal.GetComponent<Renderer>().sharedMaterial = matFrame;

            // 3 Animated Data-Packet Spheres
            Material[] pktMats = { matBlue, matGreen, matAmber };
            for (int p = 0; p < 3; p++)
            {
                var pktGo = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                pktGo.name = $"DataPacket_{p}";
                UnityEngine.Object.DestroyImmediate(pktGo.GetComponent<Collider>());
                pktGo.transform.SetParent(stageRoot, false);
                pktGo.transform.localPosition = cleanOffsets[p % cleanOffsets.Length];
                pktGo.transform.localScale = Vector3.one * 0.028f;
                pktGo.GetComponent<Renderer>().sharedMaterial = pktMats[p];
                pktGo.AddComponent<WorkflowPacketPulse>();
            }

            // 3. RIGHT PANEL (5 Hard Approval Gates + 6-Line Handoff)
            var rightCanvas = CreateAuthoredPanel(deckRoot, "RightPanel_ApprovalGates", new Vector3(0.82f, 0f, -0.10f), 20f, new Vector2(540, 740), matSlab, matAmber, AccentAmber);
            MakeLabel(rightCanvas.transform, font, "HEADER", "5 HARD APPROVAL GATES", new Vector2(0, 324), new Vector2(490, 40), 22, FontStyle.Bold, AccentAmber);
            MakeLabel(rightCanvas.transform, font, "GateSummary", "Pending human approval: 3 items (Money / Delete / Publish)", new Vector2(0, 290), new Vector2(490, 26), 14, FontStyle.Normal, TextMuted);

            float gy = 204f;
            foreach (var gate in snapshot.approvalGates)
            {
                var card = MakeCard(rightCanvas.transform, $"Gate_{gate.id}", new Vector2(0, gy), new Vector2(492, 120), BgCard);
                MakeLabel(card, font, "Type", $"[{gate.gateType.ToUpper()}]  by {gate.requestedBy}", new Vector2(-56, 38), new Vector2(344, 24), 14, FontStyle.Bold, AccentAmber, TextAnchor.MiddleLeft);
                MakeLabel(card, font, "Status", gate.decision.ToUpper(), new Vector2(172, 38), new Vector2(118, 24), 14, FontStyle.Bold, AccentAmber, TextAnchor.MiddleRight);
                MakeLabel(card, font, "Title", gate.title, new Vector2(0, 12), new Vector2(460, 26), 15, FontStyle.Bold, TextPrimary, TextAnchor.MiddleLeft);
                MakeLabel(card, font, "Risk", gate.riskNote, new Vector2(0, -12), new Vector2(460, 24), 12, FontStyle.Normal, TextMuted, TextAnchor.MiddleLeft);
                MakeButton(card, font, "ApproveBtn", "Approve", new Vector2(-110, -40), new Vector2(204, 30), AccentGreen);
                MakeButton(card, font, "DeferBtn", "Defer", new Vector2(110, -40), new Vector2(204, 30), BorderCol);
                gy -= 134f;
            }

            var handoffCard = MakeCard(rightCanvas.transform, "HandoffCard", new Vector2(0, -252), new Vector2(492, 178), BgCard);
            MakeLabel(handoffCard, font, "HTitle", "6-LINE AGENT HANDOFF & AUDIT", new Vector2(0, 64), new Vector2(460, 26), 15, FontStyle.Bold, AccentBlue, TextAnchor.MiddleLeft);
            MakeLabel(handoffCard, font, "HBody", "1) Goal: Ship PICO Spatial Command Deck\n2) Input: company-brain/projects/ops-dashboard/\n3) Steps: Inspect -> Build -> Verify\n4) Do Not: Bypass 5 Hard Gates\n5) Output: PR + APK Receipt\n6) Next Owner: Gemini", new Vector2(0, 2), new Vector2(460, 96), 12, FontStyle.Normal, TextMuted, TextAnchor.UpperLeft);
            MakeLabel(handoffCard, font, "Audit", "Audit: Live PICO OS 6 Spatial Deck Active", new Vector2(0, -64), new Vector2(460, 24), 12, FontStyle.Bold, AccentGreen, TextAnchor.MiddleLeft);

            // Configure PICO SpatialCamera fitted to the entire 3-panel deck at origin (0,0,0)
            Type spatialCamType = null;
            foreach (var t in TypeCache.GetTypesDerivedFrom<Component>())
            {
                if (t.FullName == "ByteDance.PICO.SpatialAdapter.SpatialCamera")
                {
                    spatialCamType = t;
                    break;
                }
            }
            if (spatialCamType != null)
            {
                var scGo = new GameObject("SpatialCamera");
                scGo.transform.position = Vector3.zero;
                scGo.transform.rotation = Quaternion.identity;
                scGo.transform.localScale = Vector3.one;
                var sc = scGo.AddComponent(spatialCamType);

                var so = new SerializedObject(sc);
                // Cubic Dimensions (edge, edge, edge) per spatialadapter-scene-setup Fitting Rules for 1:1:1 undistorted aspect ratio!
                var dimsProp = so.FindProperty("Dimensions");
                if (dimsProp != null) dimsProp.vector3Value = new Vector3(2.2f, 2.2f, 2.2f);
                var openProp = so.FindProperty("OpenWindowOnLoad");
                if (openProp != null) openProp.boolValue = true;
                var cfgProp = so.FindProperty("OutputConfiguration");
                if (cfgProp != null)
                {
                    var cfgAsset = AssetDatabase.LoadAssetAtPath<UnityEngine.Object>(DefaultSpatialConfigPath);
                    if (cfgAsset != null) cfgProp.objectReferenceValue = cfgAsset;
                }
                so.ApplyModifiedPropertiesWithoutUndo();
                Debug.Log("[CommandDeckSceneSetup] Authored 3D SpatialCommandDeck + Cubic SpatialCamera (2.2x2.2x2.2, OpenWindowOnLoad=true).");
            }

            if (!AssetDatabase.IsValidFolder("Assets/Scenes"))
                AssetDatabase.CreateFolder("Assets", "Scenes");

            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
            AssetDatabase.SaveAssets();
            Debug.Log($"[CommandDeckSceneSetup] Saved authored scene {ScenePath}.");
        }

        [MenuItem("OIYO/Spatial Command Deck/Build Android APK")]
        public static void BuildAndroidApk()
        {
            BuildMainScene();

            Directory.CreateDirectory(Path.GetDirectoryName(ApkOutputPath));
            PlayerSettings.productName = "Spatial Command Deck";
            PlayerSettings.companyName = "OIYO";
            PlayerSettings.SetApplicationIdentifier(UnityEditor.Build.NamedBuildTarget.Android, "net.oiyo.spatialcommanddeck");
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel29;
            PlayerSettings.SetScriptingBackend(UnityEditor.Build.NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;

            var options = new BuildPlayerOptions
            {
                scenes = new[] { ScenePath },
                locationPathName = ApkOutputPath,
                target = BuildTarget.Android,
                options = BuildOptions.None
            };

            BuildReport report = BuildPipeline.BuildPlayer(options);
            if (report.summary.result == BuildResult.Succeeded)
            {
                Debug.Log($"[CommandDeckSceneSetup] APK BUILD SUCCEEDED: {ApkOutputPath} ({report.summary.totalSize / (1024f * 1024f):F2} MB)");
            }
            else
            {
                Debug.LogError($"[CommandDeckSceneSetup] APK BUILD FAILED: {report.summary.result} (errors={report.summary.totalErrors})");
                EditorApplication.Exit(1);
            }
        }

        private static StudioSnapshot LoadBuildSnapshot()
        {
            string p = Path.Combine(Application.streamingAssetsPath, "studio-snapshot.json");
            if (File.Exists(p))
            {
                try
                {
                    var s = JsonUtility.FromJson<StudioSnapshot>(File.ReadAllText(p));
                    if (s != null && s.agents != null && s.agents.Count > 0) return s;
                }
                catch { }
            }
            return StudioSnapshot.CreateOiyoDefault();
        }

        private static Canvas CreateAuthoredPanel(Transform parent, string name, Vector3 localPos, float yRotDeg, Vector2 sizePx, Material slabMat, Material accentMat, Color uiAccent)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.transform.localRotation = Quaternion.Euler(0f, yRotDeg, 0f);
            go.transform.localScale = Vector3.one * 0.001f;

            var canvas = go.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;
            canvas.worldCamera = Camera.main;
            go.AddComponent<GraphicRaycaster>();
            canvas.GetComponent<RectTransform>().sizeDelta = sizePx;

            var borderImg = go.AddComponent<Image>();
            borderImg.color = BorderCol;

            // Real 3D physical backing slab + top accent bezel bar (baked into SpatialAdapter GLB!)
            var slab = GameObject.CreatePrimitive(PrimitiveType.Cube);
            slab.name = "PhysicalBackingSlab";
            UnityEngine.Object.DestroyImmediate(slab.GetComponent<Collider>());
            slab.transform.SetParent(go.transform, false);
            slab.transform.localPosition = new Vector3(0f, 0f, 16f);
            slab.transform.localScale = new Vector3(sizePx.x + 12f, sizePx.y + 12f, 22f);
            slab.GetComponent<Renderer>().sharedMaterial = slabMat;

            var topBar = GameObject.CreatePrimitive(PrimitiveType.Cube);
            topBar.name = "AccentBezelBar";
            UnityEngine.Object.DestroyImmediate(topBar.GetComponent<Collider>());
            topBar.transform.SetParent(go.transform, false);
            topBar.transform.localPosition = new Vector3(0f, sizePx.y * 0.5f + 8f, 12f);
            topBar.transform.localScale = new Vector3(sizePx.x + 12f, 14f, 28f);
            topBar.GetComponent<Renderer>().sharedMaterial = accentMat;

            var inner = MakeCard(go.transform, "PanelInner", Vector2.zero, sizePx - new Vector2(6, 6), BgRoot);
            MakeCard(inner, "TopAccentUI", new Vector2(0, (sizePx.y - 6) * 0.5f - 3f), new Vector2(sizePx.x - 6, 6f), uiAccent);
            return canvas;
        }

        private static RectTransform MakeCard(Transform parent, string name, Vector2 pos, Vector2 size, Color color)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var img = go.AddComponent<Image>();
            img.color = color;
            var rt = go.GetComponent<RectTransform>();
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            return rt;
        }

        private static Text MakeLabel(Transform parent, Font font, string name, string content, Vector2 pos, Vector2 size, int fontSize, FontStyle style, Color color, TextAnchor align = TextAnchor.MiddleCenter)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var txt = go.AddComponent<Text>();
            txt.font = font;
            txt.text = content;
            txt.fontSize = fontSize;
            txt.fontStyle = style;
            txt.color = color;
            txt.alignment = align;
            txt.horizontalOverflow = HorizontalWrapMode.Wrap;
            txt.verticalOverflow = VerticalWrapMode.Truncate;
            var rt = txt.GetComponent<RectTransform>();
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            return txt;
        }

        private static void MakeButton(Transform parent, Font font, string name, string label, Vector2 pos, Vector2 size, Color bgColor)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var img = go.AddComponent<Image>();
            img.color = bgColor;
            var btn = go.AddComponent<Button>();
            btn.targetGraphic = img;
            var rt = go.GetComponent<RectTransform>();
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            MakeLabel(go.transform, font, "Label", label, Vector2.zero, size, 15, FontStyle.Bold, Color.white);
        }
    }
}
