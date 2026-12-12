# Agentic Development Workflow — Spatial Command Deck

This project was architected, patched, built, and verified end-to-end on macOS Apple Silicon (no physical XR headset) using an **AI-agentic workflow** orchestrated with **`@picoxr/pico-cli 1.0.0`** and **Unity CLI `1.3.0`**.

## AI Agents & Models Used
- **Gemini (Antigravity)**:
  - Installed and configured `@picoxr/pico-cli 1.0.0`, Unity `6000.6.9f1` Android Build Support (SDK/NDK/CMake/OpenJDK), and macOS ARM PICO Emulator `6.3.1`.
  - Scaffolded the official `picospatial` Unity project (`pico-cli project create --sdk-type unity --template picospatial`) and loaded 17 PICO SpatialAdapter agent skills (`pico-cli project configure --platform unity`).
  - Diagnosed and resolved 5 Unity 6.6 + PICO SpatialAdapter runtime/build issues autonomously via headless batchmode logs and live `adb logcat`:
    1. Patched `com.bytedance.pico.spatialadapter` obsolete `GetInstanceID()` / `objectReferenceInstanceIDValue` APIs (`#if UNITY_6000_4_OR_NEWER`) to achieve zero compiler errors on Unity `6000.6.9f1`.
    2. Replaced legacy `StandaloneInputModule` with `InputSystemUIInputModule` for Unity Input System compatibility.
    3. Replaced runtime `Shader.Find()` calls with authored URP Material assets (`Assets/Materials/Mat_*.mat`) to prevent Android IL2CPP shader stripping.
    4. Authored the 3-panel deck, 3D physical backing slabs, emissive bezel bars, 6 volumetric workflow orbs, 3D cylinder connectors, and data packets directly into `Assets/Scenes/SpatialCommandDeck.unity` so PICO SpatialAdapter exports them cleanly into `SpatialCommandDeck.unity.glb`.
    5. Corrected `SpatialCamera.Dimensions` to a uniform cube `(2.2, 2.2, 2.2)` per `spatialadapter-scene-setup` fitting rules, eliminating horizontal aspect distortion verified by `pico-cli capture screenshot --spatial --size 1920x1080`.
  - Built the live studio telemetry exporter (`tools/export_studio_snapshot.py`) bridging OIYO's real 7-AI operational dashboard into `Assets/StreamingAssets/studio-snapshot.json`.
- **Claude Code / Codex**:
  - Configured with the official PICO XR plugin (`pico-general-agentic-tools@pico-xr`) and available for secondary review and polish passes.

## Reproducible Build & Verification Commands
```bash
# 1. Refresh live studio snapshot JSON
python3 tools/export_studio_snapshot.py

# 2. Build scene + ARM64 IL2CPP Android APK in headless Unity 6
/Applications/Unity/Hub/Editor/6000.6.9f1/Unity.app/Contents/MacOS/Unity \
  -batchmode -nographics -quit \
  -projectPath . -buildTarget Android \
  -executeMethod Oiyo.SpatialCommandDeck.Editor.CommandDeckSceneSetup.BuildAndroidApk

# 3. Launch PICO Emulator 6.3.1, install APK, and capture spatial verification shot
/Users/seuncho/Library/PICO/sdk/6.3/emulator/start-emulator.sh -partition-size 2048
adb install -r Builds/SpatialCommandDeck.apk
adb shell monkey -p net.oiyo.spatialcommanddeck -c android.intent.category.LAUNCHER 1
pico-cli capture screenshot --spatial --size 1920x1080 --out spatial-verify.png
```
