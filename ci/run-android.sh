#!/usr/bin/env bash
# Runs the app on the booted emulator and checks the native colors it logs
set -u -o pipefail

material3="${1:?usage: run-android.sh <true|false> [apk]}"
apk="${2:-$(find bin/Release -name '*-Signed.apk' | head -1)}"
package="com.example.slidercolorsrepro"
results="results/material3-$material3"
log="$results/app.log"
mkdir -p "$results"

[ -n "$apk" ] || { echo "No signed APK found."; exit 1; }
timeout_adb() { if command -v timeout > /dev/null; then timeout 300 adb "$@"; else adb "$@"; fi; }
timeout_adb install -r "$apk" || { sleep 10; timeout_adb install -r "$apk"; } || exit 1

{ echo "API $(adb shell getprop ro.build.version.sdk | tr -d '\r')"; adb shell getprop ro.build.fingerprint | tr -d '\r'; } | tee "$results/device.txt"
adb logcat -G 16M
adb logcat -c
# Streamed to the file, because a dump of the whole buffer can be cut off on a busy emulator
adb logcat -v threadtime > "$log" &
logcat=$!
trap 'kill "$logcat" 2> /dev/null' EXIT
adb shell am start -W -S -n "$package/.MainActivity" > /dev/null

for _ in $(seq 1 60); do
    sleep 2
    grep -aqE "SLIDERCOLORS DONE|E AndroidRuntime: +Process: $package," "$log" && break
done
sleep 2
adb exec-out screencap -p > "$results/screen.png"

echo "--- UseMaterial3=$material3"
grep -a "E AndroidRuntime" "$log" | head -30
bash ci/check.sh "$log" | tee "$results/results.txt"
failed=$?
adb shell am force-stop "$package"
exit "$failed"
