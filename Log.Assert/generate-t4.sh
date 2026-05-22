#!/bin/bash
# Regenerate .cs files from T4 templates.
# Requires: dotnet tool restore (installs dotnet-t4)

set -euo pipefail
cd "$(dirname "$0")"

templates=(
    "T4/LogAssert.tt|LogAssert.cs"
    "T4/LogAssert.NotNull.tt|LogAssert.NotNull.cs"
    "T4/LogAssertElseThrow.tt|LogAssertElseThrow.cs"
    "T4/LogConditionally.tt|LogConditionally.cs"
    "T4/LogIfNot.tt|LogIfNot.cs"
    "T4/LogMe.tt|LogMe.cs"
    "T4/TemplateStrings.tt|TemplateStrings.cs"
)

for entry in "${templates[@]}"; do
    tt="${entry%%|*}"
    out="${entry##*|}"
    echo "  $tt → $out"
    dotnet t4 "$tt" -o "$out"
done

echo "Done. Generated ${#templates[@]} files."
