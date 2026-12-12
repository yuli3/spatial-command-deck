#!/usr/bin/env bash
# ship-pico.sh — Spatial Command Deck 원커맨드 빌드·에뮬레이터 설치·공간 캡처·SHA-256 검증 (2026-12-12)
#
# 사용 예:
#   ./tools/ship-pico.sh --dry                     # 경로·도구 사전 점검만
#   ./tools/ship-pico.sh                           # 스냅샷 갱신 → Unity APK 빌드 → 에뮬레이터 구동·녹화·종료
#   ./tools/ship-pico.sh --skip-build --duration 18
set -euo pipefail

PROJECT_DIR="$(cd "$(dirname "$0")/.." && pwd)"
UNITY_BIN="${UNITY_BIN:-/Applications/Unity/Hub/Editor/6000.6.9f1/Unity.app/Contents/MacOS/Unity}"
PICO_EMU_DIR="${PICO_EMU_DIR:-$HOME/Library/PICO/sdk/6.3/emulator}"
ADB_BIN="${ADB_BIN:-$HOME/Library/Android/sdk/platform-tools/adb}"
APK_PATH="$PROJECT_DIR/Builds/SpatialCommandDeck.apk"
MP4_PATH="$PROJECT_DIR/Builds/pico-spatial-command-deck-demo.mp4"
PNG_PATH="$PROJECT_DIR/Builds/pico-spatial-command-deck-latest.png"
APP_ID="${PICO_APP_ID:-net.oiyo.spatialcommanddeck}"
ACTIVITY="${PICO_ACTIVITY:-com.unity3d.player.UnityPlayerGameActivity}"

SKIP_BUILD=0
SKIP_VIDEO=0
DRY=0
DURATION=18
PARTITION_SIZE=2048

while [[ $# -gt 0 ]]; do
  case "$1" in
    --skip-build) SKIP_BUILD=1; shift ;;
    --skip-video) SKIP_VIDEO=1; shift ;;
    --dry) DRY=1; shift ;;
    --duration) DURATION="$2"; shift 2 ;;
    --partition-size) PARTITION_SIZE="$2"; shift 2 ;;
    -h|--help)
      sed -n '2,8p' "$0"
      exit 0
      ;;
    *) echo "알 수 없는 옵션: $1" >&2; exit 2 ;;
  esac
done

echo "== Spatial Command Deck Ship Pipeline =="
echo "project : $PROJECT_DIR"
echo "unity   : $UNITY_BIN"
echo "emulator: $PICO_EMU_DIR"
echo "adb     : $ADB_BIN"

if (( DRY == 1 )); then
  for bin in "$UNITY_BIN" "$ADB_BIN"; do
    if [[ -x "$bin" ]]; then
      echo "[OK] $bin"
    else
      echo "[MISSING] $bin"
    fi
  done
  if [[ -f "$PICO_EMU_DIR/start-emulator.sh" ]]; then
    echo "[OK] $PICO_EMU_DIR/start-emulator.sh"
  else
    echo "[MISSING] $PICO_EMU_DIR/start-emulator.sh"
  fi
  [[ -f "$APK_PATH" ]] && echo "[OK] APK: $(ls -lh "$APK_PATH" | awk '{print $5}') $(shasum -a 256 "$APK_PATH" | awk '{print $1}')"
  [[ -f "$MP4_PATH" ]] && echo "[OK] MP4: $(ls -lh "$MP4_PATH" | awk '{print $5}') $(shasum -a 256 "$MP4_PATH" | awk '{print $1}')"
  exit 0
fi

mkdir -p "$PROJECT_DIR/Builds"

# 1) 최신 OIYO 현황 스냅샷 반영
if [[ -f "$PROJECT_DIR/tools/export_studio_snapshot.py" ]]; then
  echo "[1/5] OIYO 스냅샷 갱신..."
  python3 "$PROJECT_DIR/tools/export_studio_snapshot.py"
fi

# 2) Unity 6 배치모드 APK 빌드
if (( SKIP_BUILD == 0 )); then
  echo "[2/5] Unity 6 Android/PICO APK 빌드..."
  "$UNITY_BIN" -batchmode -quit \
    -projectPath "$PROJECT_DIR" \
    -buildTarget Android \
    -executeMethod Oiyo.SpatialCommandDeck.Editor.CommandDeckSceneSetup.BuildAndroidApk \
    -logFile "$PROJECT_DIR/Builds/unity-build.log"
else
  echo "[2/5] --skip-build: 기존 APK 사용 ($APK_PATH)"
fi

[[ -f "$APK_PATH" ]] || { echo "오류: APK 없음 ($APK_PATH)" >&2; exit 1; }
echo "APK SHA-256: $(shasum -a 256 "$APK_PATH")"

# 3) PICO OS 6 에뮬레이터 부팅 (종료 시 자동 정리 보장)
EMU_PID=""
cleanup() {
  if [[ -n "$EMU_PID" ]]; then
    echo "[cleanup] PICO 에뮬레이터 종료..."
    "$ADB_BIN" emu kill >/dev/null 2>&1 || true
    kill "$EMU_PID" >/dev/null 2>&1 || true
  fi
}
trap cleanup EXIT

echo "[3/5] PICO OS 6 에뮬레이터 부팅 (-partition-size $PARTITION_SIZE)..."
(cd "$PICO_EMU_DIR" && bash ./start-emulator.sh -partition-size "$PARTITION_SIZE" >/tmp/pico-emu-ship.log 2>&1) &
EMU_PID=$!

"$ADB_BIN" wait-for-device
for _ in $(seq 1 60); do
  [[ "$("$ADB_BIN" shell getprop sys.boot_completed 2>/dev/null | tr -d '\r')" == "1" ]] && break
  sleep 2
done

# 4) APK 설치 및 실행
echo "[4/5] APK 설치 및 실행 ($APP_ID)..."
"$ADB_BIN" install -r "$APK_PATH"
"$ADB_BIN" shell am start -n "$APP_ID/$ACTIVITY"
sleep 8

# 5) 공간 스크린샷 및 MP4 녹화
echo "[5/5] 공간 스크린샷 캡처..."
"$ADB_BIN" exec-out screencap -p > "$PNG_PATH"

if (( SKIP_VIDEO == 0 )); then
  echo "공간 데모 영상 녹화 (${DURATION}s)..."
  "$ADB_BIN" shell screenrecord --time-limit "$DURATION" --bit-rate 16000000 /sdcard/pico-demo.mp4
  "$ADB_BIN" pull /sdcard/pico-demo.mp4 "$MP4_PATH"
  "$ADB_BIN" shell rm -f /sdcard/pico-demo.mp4
  echo "MP4 SHA-256: $(shasum -a 256 "$MP4_PATH")"
fi

echo "완료: $APK_PATH / $PNG_PATH / $MP4_PATH"
