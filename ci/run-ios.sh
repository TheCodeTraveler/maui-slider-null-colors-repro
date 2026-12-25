#!/usr/bin/env bash
# Runs the app on a simulator and checks the native colors it logs
# usage: run-ios.sh [simulator id]. Without one, it creates a simulator and deletes it afterwards.
set -u -o pipefail

bundle="com.example.slidercolorsrepro"
results="results/ios"
log="$results/app.log"
mkdir -p "$results"
app=$(find bin/Release/net11.0-ios/iossimulator-arm64 -maxdepth 1 -name "*.app" | head -1)
[ -n "$app" ] || { echo "No app found."; exit 1; }

device="${1:-}"
if [ -z "$device" ]; then
    device=$(xcrun simctl create slider-colors-repro com.apple.CoreSimulator.SimDeviceType.iPhone-17-Pro com.apple.CoreSimulator.SimRuntime.iOS-27-2) || exit 1
    trap 'xcrun simctl delete "$device"' EXIT
fi
xcrun simctl bootstatus "$device" -b > /dev/null
xcrun simctl install "$device" "$app" || exit 1
xcrun simctl getenv "$device" SIMULATOR_RUNTIME_VERSION | tee "$results/device.txt"

xcrun simctl launch --console --terminate-running-process "$device" "$bundle" > "$log" 2>&1 &
launch=$!
for _ in $(seq 1 90); do
    sleep 2
    grep -aq "SLIDERCOLORS DONE" "$log" && break
    kill -0 "$launch" 2> /dev/null || break
done
sleep 5
xcrun simctl io "$device" screenshot "$results/screen.png"

echo "--- iOS"
bash ci/check.sh "$log" | tee "$results/results.txt"
failed=$?
xcrun simctl terminate "$device" "$bundle" > /dev/null 2>&1
wait "$launch"
exit "$failed"
