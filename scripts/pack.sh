#!/usr/bin/env bash
set -euo pipefail

version=${1:?usage: scripts/pack.sh <version> [runtime]}
cd "$(dirname "$0")/.."

case "$(uname -s)" in
  Linux)  runtime=${2:-linux-x64}; extra=() ;;
  Darwin) runtime=${2:-osx-arm64}; extra=(--bundleId com.polytoria.launcher) ;;
  *) echo "Use scripts/pack.ps1 on Windows." >&2; exit 1 ;;
esac

publish=publish/$runtime
rm -rf "$publish"

dotnet tool restore
dotnet publish src/PolytoriaLauncher -c Release -r "$runtime" -p:Version="$version" -o "$publish"
dotnet vpk pack \
  --packId PolytoriaLauncher \
  --packTitle "Polytoria Launcher" \
  --packAuthors "Polytoria" \
  --packVersion "$version" \
  --packDir "$publish" \
  --mainExe PolytoriaLauncher \
  --runtime "$runtime" \
  --channel "$runtime" \
  --exclude '.*\.(pdb|dbg)|.*\.dSYM.*' \
  --outputDir "releases/$runtime" \
  ${extra[@]+"${extra[@]}"}
