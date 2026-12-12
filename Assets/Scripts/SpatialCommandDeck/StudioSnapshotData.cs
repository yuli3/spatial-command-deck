using System;
using System.Collections.Generic;
using UnityEngine;

namespace Oiyo.SpatialCommandDeck
{
    [Serializable]
    public class AgentStatusItem
    {
        public string id;
        public string name;
        public string tier;       // "free" | "paid" | "local"
        public string state;      // "working" | "waiting" | "idle"
        public string currentTask;
        public string lastReceipt;
    }

    [Serializable]
    public class WorkflowNodeItem
    {
        public string id;
        public string title;
        public string module;     // "Scout" | "Build" | "Distribute" | "Observe"
        public string ownerAgent;
        public string status;     // "active" | "done" | "review" | "blocked"
        public string summary;
        public Vector3 localOffset;
    }

    [Serializable]
    public class ApprovalGateItem
    {
        public string id;
        public string gateType;   // "Payment" | "Delete" | "Policy" | "Publish" | "Threshold"
        public string title;
        public string requestedBy;
        public string riskNote;
        public string decision;   // "pending" | "approved" | "deferred"
    }

    [Serializable]
    public class StudioSnapshot
    {
        public string studioName;
        public string updatedAtKst;
        public string dailyRevenueGoal;
        public string currentRunRate;
        public List<AgentStatusItem> agents = new List<AgentStatusItem>();
        public List<WorkflowNodeItem> workflowNodes = new List<WorkflowNodeItem>();
        public List<ApprovalGateItem> approvalGates = new List<ApprovalGateItem>();

        public static StudioSnapshot CreateOiyoDefault()
        {
            return new StudioSnapshot
            {
                studioName = "OIYO 1-Person AI Studio",
                updatedAtKst = "2026-12-12 07:30 KST",
                dailyRevenueGoal = "$10/day + 5 Contest Wins/yr",
                currentRunRate = "7 AI Agents Active · 4 Contest Entries Live",
                agents = new List<AgentStatusItem>
                {
                    new AgentStatusItem { id = "claude", name = "Claude", tier = "paid", state = "waiting", currentTask = "Core PR architecture & review", lastReceipt = "PR #304 merged" },
                    new AgentStatusItem { id = "codex", name = "Codex", tier = "paid", state = "idle", currentTask = "Owner-triggered heavy code sprints", lastReceipt = "4 site PRs merged" },
                    new AgentStatusItem { id = "gemini", name = "Gemini", tier = "paid", state = "working", currentTask = "PICO 2027 Spatial Deck & Kaggle LLM", lastReceipt = "PR #308 merged" },
                    new AgentStatusItem { id = "hermes", name = "Hermes", tier = "local", state = "working", currentTask = "24h Mac mini cron · News & Scout", lastReceipt = "72 trial runs logged" },
                    new AgentStatusItem { id = "open-worker", name = "Open Worker", tier = "free", state = "idle", currentTask = "Local draft & sheet triage", lastReceipt = "Ready on Mac mini" },
                    new AgentStatusItem { id = "muse", name = "Meta Muse", tier = "free", state = "working", currentTask = "Gmail reply drafting (Read+Draft)", lastReceipt = "Inbox synced" },
                    new AgentStatusItem { id = "pickle", name = "Pickle", tier = "free", state = "waiting", currentTask = "08:40 daily mail classification", lastReceipt = "Scheduled 08:40 KST" }
                },
                workflowNodes = new List<WorkflowNodeItem>
                {
                    new WorkflowNodeItem { id = "n1", title = "Contest & Trend Scout", module = "Scout", ownerAgent = "Hermes", status = "done", summary = "Scans Devpost, Kaggle, Wevity twice weekly and filters non-eligible entries.", localOffset = new Vector3(-0.42f, 0.22f, 0.08f) },
                    new WorkflowNodeItem { id = "n2", title = "Spatial App Build", module = "Build", ownerAgent = "Gemini", status = "active", summary = "Unity 6 + PICO SpatialAdapter 3-panel command deck with XR WorldSpace UI.", localOffset = new Vector3(-0.14f, 0.34f, -0.04f) },
                    new WorkflowNodeItem { id = "n3", title = "Sticker & Content Pack", module = "Build", ownerAgent = "Gemini", status = "done", summary = "Pause Switch & Boot Duck transparent PNG ZIPs packaged for LINE & OGQ.", localOffset = new Vector3(0.18f, 0.34f, -0.04f) },
                    new WorkflowNodeItem { id = "n4", title = "Automated CI & Verifier", module = "Observe", ownerAgent = "Claude", status = "done", summary = "Runs ops-dashboard --check, unit tests, and independent PR verification.", localOffset = new Vector3(0.42f, 0.16f, 0.08f) },
                    new WorkflowNodeItem { id = "n5", title = "Market & Contest Submit", module = "Distribute", ownerAgent = "Owner", status = "review", summary = "Requires explicit human sign-off at the 5 Hard Gates before external publish.", localOffset = new Vector3(0.22f, -0.18f, 0.10f) },
                    new WorkflowNodeItem { id = "n6", title = "Revenue & Funnel Loop", module = "Observe", ownerAgent = "Hermes", status = "active", summary = "Tracks AdSense, Apify, Stickers, and Prize Hunter outcomes back into backlog.", localOffset = new Vector3(-0.22f, -0.18f, 0.10f) }
                },
                approvalGates = new List<ApprovalGateItem>
                {
                    new ApprovalGateItem { id = "g1", gateType = "Publish", title = "Submit Pause Switch & Boot Duck (LINE/OGQ)", requestedBy = "Gemini", riskNote = "External marketplace listing — requires AI disclosure toggle.", decision = "pending" },
                    new ApprovalGateItem { id = "g2", gateType = "Policy", title = "Accept Kaggle 'Name That LLM' Rules", requestedBy = "Gemini", riskNote = "Account rule acceptance required before 2027-01-06 UTC.", decision = "pending" },
                    new ApprovalGateItem { id = "g3", gateType = "Payment", title = "Apify Actor Monetization Payout Setup", requestedBy = "Claude", riskNote = "Financial payout settings — strictly owner-only gate.", decision = "pending" }
                }
            };
        }
    }
}
