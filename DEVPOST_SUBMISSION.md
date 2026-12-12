# Devpost Submission Draft — Build with AI: PICO Space Program 2027

## Project Name
**Spatial Command Deck — 1-Person Multi-AI Studio OS**

## Tagline (<= 120 chars)
A 3-panel PICO OS 6 spatial command center for solo founders supervising 7 AI agents, 3D workflow loops, and 5 hard approval gates.

## Target Tracks
- **Primary Track**: Unity Track (`Unity 6` + `PICO SpatialAdapter` + `PICO XR SDK`)
- **Bonus / Special Tracks**: `Best Use of Agentic Workflow`, `Best Use of Frontier Models`

## Inspiration
Running a solo AI-native company (OIYO) across 7 AI coworkers (Claude, Codex, Gemini, Hermes, Open Worker, Meta Muse, Pickle) quickly outgrows flat browser tabs. A solo operator needs peripheral situational awareness of who is working, how tasks flow across autonomous pipelines, and — most critically — a clear, impossible-to-miss human-on-the-loop gate for irreversible actions (money, deletion, legal/account rules, external publishing, and lowering quality thresholds). Spatial computing on PICO OS 6 turns that fragmented workflow into a calm, 3-panel ergonomic cockpit floating directly in your room.

## What It Does
- **Left Panel (7-AI Coworker Roster — Blue Bezel)**: Displays all 7 AI teammates, their tier (`FREE` / `PAID` / `LOCAL`), live working/waiting/idle status bars, current task, and latest verified receipt synced from real JSON telemetry (`StreamingAssets/studio-snapshot.json`).
- **Center Panel & 3D Stage (Spatial Command Deck — Emerald Bezel)**: Renders a floating 6-node **3D Volumetric Workflow Loop** (Scout → Spatial Build → Content Packs → Automated CI → 5 Hard Gates → Revenue Loop) with glowing PBR orbs, 3D cylinder connectors, animated orbital data-packet pulses, a 3-mode interactive switcher (`3D Workflow Loop`, `Prize Hunter $101K+`, `Revenue & Funnel`), and a live Node Inspector.
- **Right Panel (5 Hard Approval Gates & 6-Line Handoff — Amber Bezel)**: Isolates high-risk decisions requiring human sign-off with interactive `Approve` / `Defer` controls, real-time 3D orb pulse feedback, timestamped audit receipts, and an auto-generated structured 6-line agent handoff brief.

## How We Built It
1. **Official PICO CLI + Agentic Toolchain**: Installed `@picoxr/pico-cli 1.0.0`, ran `pico-cli setup --region row`, scaffolded the `picospatial` Unity template, and integrated all 17 PICO SpatialAdapter skills.
2. **Unity 6 + PICO SpatialAdapter**: Built strictly `RenderMode.WorldSpace` canvases (`1px = 0.001m`) backed by physical 3D slabs, emissive bezel bars, and URP PBR materials authored directly into `Assets/Scenes/SpatialCommandDeck.unity` for native `SpatialCommandDeck.unity.glb` export.
3. **Real Telemetry Bridge**: `tools/export_studio_snapshot.py` pulls sanitized live data from our operational dashboard into `Assets/StreamingAssets/studio-snapshot.json`.
4. **Headless Testing on macOS ARM PICO Emulator**: Automated Unity 6 batchmode ARM64 IL2CPP APK builds (`47 MB`) and verified visual rendering live on PICO Emulator `6.3.1` via `adb` and `pico-cli capture screenshot --spatial --size 1920x1080`.

## Challenges We Ran Into
- **Unity 6.6 (`6000.6.9f1`) vs `GetInstanceID()`**: Unity 6.6 promoted `Object.GetInstanceID()` and `SerializedProperty.objectReferenceInstanceIDValue` to hard `CS0619` errors inside upstream `com.bytedance.pico.spatialadapter`. We embedded the package locally and added `#if UNITY_6000_4_OR_NEWER` guards using `GetEntityId().GetHashCode()` and `EntityId.None`.
- **Android IL2CPP Shader Stripping & GLB Export**: Runtime `Shader.Find()` returned `null` in release APK builds, and runtime-spawned primitives were absent from the build-time `SpatialCommandDeck.unity.glb`. Moving scene authoring + URP material assets into `CommandDeckSceneSetup.BuildMainScene()` solved both cleanly.
- **Non-Uniform `SpatialCamera` Distortion**: Our first PICO OS 6 capture showed horizontal compression because `Dimensions` was non-cubic `(2.4, 1.1, 0.9)`. Switching to a cubic volume `(2.2, 2.2, 2.2)` per `spatialadapter-scene-setup` restored crisp `1:1:1` proportions.

## Built With
`unity`, `csharp`, `pico-spatial-sdk`, `pico-cli`, `pico-emulator`, `android`, `xr`, `urp`, `python`, `ai-agents`, `gemini`, `claude-code`

## Testing Instructions (For Judges)
1. Start PICO Emulator `6.3.1` (or connect a PICO OS 6 device via `adb`).
2. Install the release APK: `adb install -r Builds/SpatialCommandDeck.apk`
3. Launch: `adb shell monkey -p net.oiyo.spatialcommanddeck -c android.intent.category.LAUNCHER 1`
4. Verify the 3-panel curved Spatial Command Deck appears in Shared Space with animated 3D workflow orbs and data packets; click the Center tabs (`3D Workflow Loop`, `Prize Hunter`, `Revenue & Funnel`) and Right-panel `Approve` / `Defer` gate buttons to observe live audit logs and 3D orb feedback.
