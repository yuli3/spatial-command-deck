# Spatial Command Deck — 1-Person Multi-AI Studio OS (PICO Space Program 2027)

An ergonomic 3-panel **PICO OS 6 Spatial Computing** command center built with **Unity 6**, **PICO SpatialAdapter**, and **`@picoxr/pico-cli`** by **Seun Cho (OIYO)**, enabling a solo founder to supervise 7 AI coding/ops agents, inspect live 3D workflow loops, and resolve 5 Hard Human Approval Gates in spatial view.

## Live Demo & Downloads
- **Demo Video (YouTube)**: https://youtu.be/DMFOd94_M5k
- **Installable PICO OS 6 APK (`v1.0.0`, 47 MB)**: https://github.com/yuli3/spatial-command-deck/releases/tag/v1.0.0
- **Devpost Submission**: https://devpost.com/software/spatial-command-deck-1-person-multi-ai-studio-os

## Target Tracks (Build with AI — PICO Space Program 2027)
- **Primary Track**: Unity Track (`Unity 6` + `com.bytedance.pico.spatialadapter` + `com.bytedance.pico.xr`)
- **Special Awards**: `Best Use of Agentic Workflow` & `Best Use of Frontier Models`

## Architecture
- `Assets/Scripts/SpatialCommandDeck/StudioSnapshotData.cs`: Typed data schema synced with OIYO's real `ops-dashboard` JSON structure (7-AI roster, 6-node workflow loop, 5 Hard Approval Gates).
- `Assets/Scripts/SpatialCommandDeck/SpatialNodeOrb.cs`: Volumetric 3D workflow node with status glow, orbital hover/selection, and XR/desktop EventSystem input.
- `Assets/Scripts/SpatialCommandDeck/CommandDeckBootstrap.cs`: Builds the curved 3-panel WorldSpace UI (`1px = 0.001m`, strictly `RenderMode.WorldSpace`) + floating 3D workflow loop at runtime with zero missing prefab dependencies.

## Quick Run (Unity 6 + PICO Emulator on macOS Apple Silicon)
1. Ensure **Android Build Support** (SDK, NDK, OpenJDK) is added to Unity `6000.6.9f1` in Unity Hub.
2. Open this folder in Unity 6, attach `CommandDeckBootstrap` to an empty root GameObject in the sample scene, and verify one `SpatialCamera` exists (`spatialadapter-scene-setup`).
3. Download & launch the macOS ARM PICO Emulator:
   ```bash
   pico-cli emulator install
   pico-cli emulator start
   ```
4. Build APK (Android/PICO target), deploy via `pico-cli app install`, and record a `< 3 min` demo video showing PICO Emulator execution.

## AI Coding Agents & Models Used
- **Gemini (Antigravity)**: Project scaffolding (`@picoxr/pico-cli`), C# SpatialAdapter architecture, contest scoping.
- **Claude Code / Codex**: Planned Unity MCP scene tuning, PICO Emulator verification, and polish passes.

## License
MIT License — see [LICENSE](LICENSE).
