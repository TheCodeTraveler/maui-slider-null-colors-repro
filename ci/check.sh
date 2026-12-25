#!/usr/bin/env bash
# usage: check.sh <log>
# The bug: after null, the Slider still shows what it showed in red. The control: the Switch shows what it showed before.
log="$1"

values() { grep -a "SLIDERCOLORS control=$1 stage=$2 " "$log" | tail -1 | sed "s/.*stage=$2 //" | tr -d '\r'; }

failed=0
check() {
    if eval "$2"; then echo "OK   $1"; else echo "FAIL $1"; failed=1; fi
}

for control in Slider Switch; do
    for stage in before red after-null; do
        echo "$control $stage: $(values $control $stage)"
    done
done

check "every stage was read" 'grep -aq "SLIDERCOLORS DONE" "$log"'
check "Slider shows no red before" '[[ "$(values Slider before)" == *" redPixels=0" ]]'
check "Slider turns red" '[ -n "$(values Slider red)" ] && [[ "$(values Slider red)" != *" redPixels=0" ]]'
check "BUG: Slider is unchanged after null" '[ "$(values Slider after-null)" = "$(values Slider red)" ]'
check "Switch turns red" '[ -n "$(values Switch red)" ] && [[ "$(values Switch red)" != *" redPixels=0" ]]'
check "CONTROL: Switch is back to its first look after null" '[ "$(values Switch after-null)" = "$(values Switch before)" ]'
exit "$failed"
