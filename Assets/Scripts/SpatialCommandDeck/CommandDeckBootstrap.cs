using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.UI;

namespace Oiyo.SpatialCommandDeck
{
    /// <summary>
    /// Runtime controller for Spatial Command Deck (Unity 6 + PICO SpatialAdapter).
    /// Binds to build-time authored 3D panels, WorldSpace Canvases, and volumetric orbs
    /// (exported into SpatialCommandDeck.unity.glb by PICO SpatialAdapter) so PICO OS 6
    /// renders every mesh and UI layer natively while C# drives live JSON data, animations,
    /// 3-mode switching, and 5 Hard Approval Gate interactions.
    /// </summary>
    public class CommandDeckBootstrap : MonoBehaviour
    {
        private StudioSnapshot _snapshot;
        private readonly List<SpatialNodeOrb> _orbs = new List<SpatialNodeOrb>();
        private Text _inspectorTitle;
        private Text _inspectorBody;
        private Text _handoffPreview;
        private Text _gateSummaryText;
        private Text _auditLogText;
        private GameObject _volumetricStageRoot;
        private readonly Dictionary<string, Image> _tabButtons = new Dictionary<string, Image>();

        private static readonly Color BgCard = new Color(0.094f, 0.098f, 0.114f, 0.95f);
        private static readonly Color AccentBlue = new Color(0.231f, 0.510f, 0.965f, 1f);
        private static readonly Color AccentGreen = new Color(0.133f, 0.773f, 0.369f, 1f);
        private static readonly Color AccentAmber = new Color(0.961f, 0.620f, 0.043f, 1f);
        private static readonly Color TextMuted = new Color(0.631f, 0.631f, 0.667f, 1f);

        private void Start()
        {
            _snapshot = LoadSnapshotOrDefault();
            BindAuthoredScene();
            Debug.Log($"[SpatialCommandDeck] Runtime controller bound cleanly ({_orbs.Count} orbs, {_snapshot.agents.Count} agents).");
        }

        private StudioSnapshot LoadSnapshotOrDefault()
        {
            string jsonPath = Path.Combine(Application.streamingAssetsPath, "studio-snapshot.json");
            if (File.Exists(jsonPath))
            {
                try
                {
                    var loaded = JsonUtility.FromJson<StudioSnapshot>(File.ReadAllText(jsonPath));
                    if (loaded != null && loaded.agents != null && loaded.agents.Count > 0)
                        return loaded;
                }
                catch (Exception ex)
                {
                    Debug.LogWarning($"[SpatialCommandDeck] Snapshot fallback: {ex.Message}");
                }
            }
            return StudioSnapshot.CreateOiyoDefault();
        }

        private void BindAuthoredScene()
        {
            var root = transform.Find("SpatialCommandDeckRoot");
            if (root == null) return;

            var stage = root.Find("VolumetricWorkflowOrbs");
            if (stage != null)
            {
                _volumetricStageRoot = stage.gameObject;
                var waypoints = new Vector3[_snapshot.workflowNodes.Count];
                for (int i = 0; i < _snapshot.workflowNodes.Count; i++)
                {
                    var node = _snapshot.workflowNodes[i];
                    var orbT = stage.Find($"NodeOrb_{node.id}");
                    if (orbT != null)
                    {
                        // Preserve authored scene coordinates for uniform 3D loop geometry
                        waypoints[i] = orbT.localPosition;
                        node.localOffset = orbT.localPosition;
                        var orb = orbT.GetComponent<SpatialNodeOrb>() ?? orbT.gameObject.AddComponent<SpatialNodeOrb>();
                        orb.BindRuntime(node, SelectWorkflowNode, i * 0.9f);
                        _orbs.Add(orb);
                    }
                    else
                    {
                        waypoints[i] = node.localOffset;
                    }
                }
                for (int p = 0; p < 3; p++)
                {
                    var pktT = stage.Find($"DataPacket_{p}");
                    if (pktT != null)
                    {
                        var pulse = pktT.GetComponent<WorkflowPacketPulse>() ?? pktT.gameObject.AddComponent<WorkflowPacketPulse>();
                        pulse.BindWaypoints(waypoints, 0.55f, p * (waypoints.Length / 3f));
                    }
                }
            }

            // Bind Center Panel UI references
            var center = root.Find("CenterPanel_WorkflowMap");
            if (center != null)
            {
                _inspectorTitle = FindText(center, "InspTitle");
                _inspectorBody = FindText(center, "InspBody");
                BindTab(center, "TabWorkflow", "workflow");
                BindTab(center, "TabPrizes", "prizes");
                BindTab(center, "TabRevenue", "revenue");
            }

            // Bind Right Panel Approval Gates & Handoff references
            var right = root.Find("RightPanel_ApprovalGates");
            if (right != null)
            {
                _gateSummaryText = FindText(right, "GateSummary");
                _handoffPreview = FindText(right, "HBody");
                _auditLogText = FindText(right, "Audit");

                foreach (var gate in _snapshot.approvalGates)
                {
                    var captured = gate;
                    var gateCard = FindChildDeep(right, $"Gate_{gate.id}");
                    if (gateCard == null) continue;
                    var statusLbl = FindText(gateCard, "Status");
                    var appBtn = FindChildDeep(gateCard, "ApproveBtn")?.GetComponent<Button>();
                    var defBtn = FindChildDeep(gateCard, "DeferBtn")?.GetComponent<Button>();
                    if (appBtn != null)
                    {
                        appBtn.onClick.AddListener(() =>
                        {
                            captured.decision = "approved";
                            if (statusLbl != null) { statusLbl.text = "APPROVED"; statusLbl.color = AccentGreen; }
                            RecordGateDecision(captured, "APPROVED");
                        });
                    }
                    if (defBtn != null)
                    {
                        defBtn.onClick.AddListener(() =>
                        {
                            captured.decision = "deferred";
                            if (statusLbl != null) { statusLbl.text = "DEFERRED"; statusLbl.color = TextMuted; }
                            RecordGateDecision(captured, "DEFERRED");
                        });
                    }
                }
            }

            SwitchCenterMode("workflow");
            if (_snapshot.workflowNodes.Count > 1)
                SelectWorkflowNode(_snapshot.workflowNodes[1]);
        }

        private void BindTab(Transform root, string btnName, string mode)
        {
            var t = FindChildDeep(root, btnName);
            if (t == null) return;
            var img = t.GetComponent<Image>();
            var btn = t.GetComponent<Button>();
            if (img != null) _tabButtons[mode] = img;
            if (btn != null) btn.onClick.AddListener(() => SwitchCenterMode(mode));
        }

        private void SwitchCenterMode(string mode)
        {
            foreach (var kv in _tabButtons)
                kv.Value.color = kv.Key == mode ? AccentBlue : BgCard;

            if (_volumetricStageRoot != null)
                _volumetricStageRoot.SetActive(mode == "workflow");

            if (mode == "prizes" && _inspectorTitle != null && _inspectorBody != null)
            {
                _inspectorTitle.text = "PRIZE HUNTER 2027 · ACTIVE PIPELINE ($101,000+ USD)";
                _inspectorBody.text =
                    "1) PICO Space Program 2027 ($51,000 · Due Feb 2, 2027): Unity 6 ARM64 APK live on PICO OS 6.\n" +
                    "2) Kaggle 'Name That LLM' ($50,000 · Rules Jan 6 / Final Jan 13): Stage 1-4 offline notebooks ready.\n" +
                    "3) Active Submitted Entries: OpenGame Jam #1 (2 games), Codegeist ($15K), FLOE ($15K), Sangju (30M KRW).";
            }
            else if (mode == "revenue" && _inspectorTitle != null && _inspectorBody != null)
            {
                _inspectorTitle.text = "OIYO STUDIO REVENUE & 7-STAGE FUNNEL";
                _inspectorBody.text =
                    $"Goal: {_snapshot.dailyRevenueGoal}\nRun Rate: {_snapshot.currentRunRate}\n" +
                    "Channels: AdSense (Earning) · LINE & OGQ Stickers (Pause Switch & Boot Duck preflight) · Apify MCP (313 tools).";
            }
            else if (_snapshot.workflowNodes.Count > 1)
            {
                SelectWorkflowNode(_snapshot.workflowNodes[1]);
            }
        }

        private void SelectWorkflowNode(WorkflowNodeItem node)
        {
            foreach (var orb in _orbs)
                orb.SetSelected(orb.Data != null && orb.Data.id == node.id);

            if (_inspectorTitle != null)
                _inspectorTitle.text = $"{node.title}  ·  [{node.module} / {node.status.ToUpper()}]";
            if (_inspectorBody != null)
                _inspectorBody.text = $"Owner Agent: {node.ownerAgent}\n\n{node.summary}";
            if (_handoffPreview != null)
            {
                _handoffPreview.text =
                    $"1) Goal: Advance '{node.title}' to verified completion\n" +
                    $"2) Input: company-brain/projects/ops-dashboard/\n" +
                    $"3) Steps: Inspect -> Implement -> Verify Gates\n" +
                    $"4) Do Not: Bypass 5 Hard Approval Gates\n" +
                    $"5) Output: PR + AGENT_WORKLOG receipt\n" +
                    $"6) Next Owner: {node.ownerAgent}";
            }
        }

        private void RecordGateDecision(ApprovalGateItem gate, string action)
        {
            int pending = 0;
            foreach (var g in _snapshot.approvalGates)
                if (g.decision == "pending") pending++;

            if (_gateSummaryText != null)
                _gateSummaryText.text = pending == 0
                    ? "All human approval gates resolved!"
                    : $"Pending human approval: {pending} item(s) (Money / Delete / Publish)";
            if (_auditLogText != null)
                _auditLogText.text = $"Audit [{DateTime.Now:HH:mm:ss}]: {action} -> {gate.gateType} ({gate.id})";

            foreach (var orb in _orbs)
                if (orb.Data != null && orb.Data.id == "n5")
                    orb.TriggerStatusUpdate(pending == 0 ? "done" : "review");
        }

        private static Transform FindChildDeep(Transform root, string targetName)
        {
            if (root.name == targetName) return root;
            for (int i = 0; i < root.childCount; i++)
            {
                var found = FindChildDeep(root.GetChild(i), targetName);
                if (found != null) return found;
            }
            return null;
        }

        private static Text FindText(Transform root, string targetName)
        {
            var t = FindChildDeep(root, targetName);
            return t != null ? t.GetComponent<Text>() : null;
        }
    }
}
