#!/usr/bin/env bash
# usage: check.sh <log>
# bug: after null, the Slider keeps the red native colors
# fix: after null, the FixedSlider shows what a Slider shows that never had a color
# control: after null, the Switch shows what it showed before
set -u
log="$1"

values() { grep -a "SLIDERCOLORS control=$1 stage=$2 " "$log" | tail -1 | sed "s/.*stage=$2 //" | tr -d '\r'; }
native_colors() { values "$1" "$2" | sed -E 's/ (redPixels|drawing)=.*//'; }
red_pixels() { values "$1" "$2" | sed -nE 's/.* redPixels=([0-9]+).*/\1/p'; }

failed=0
check() {
    if eval "$2"; then echo "OK   $1"; else echo "FAIL $1"; failed=1; fi
}

for control in Slider FixedSlider Switch; do
    for stage in before red after-null; do
        echo "$control $stage: $(values $control $stage)"
    done
done

check "every stage was read" 'grep -aq "SLIDERCOLORS DONE" "$log"'
for control in Slider FixedSlider Switch; do
    check "$control shows no red before" '[ "$(red_pixels $control before)" = 0 ]'
    check "$control turns red" '[ "$(red_pixels $control red)" -gt 0 ]'
done
check "BUG: Slider keeps the red native colors after null" '[ "$(native_colors Slider after-null)" = "$(native_colors Slider red)" ]'
check "BUG: Slider still shows red after null" '[ "$(red_pixels Slider after-null)" -gt 0 ]'
check "FIX: FixedSlider looks like a Slider without colors after null" '[ "$(values FixedSlider after-null)" = "$(values Slider before)" ]'
check "CONTROL: Switch is back to its first look after null" '[ "$(values Switch after-null)" = "$(values Switch before)" ]'
exit "$failed"
