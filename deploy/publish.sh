#!/usr/bin/env bash
# Reproducible Release publish of the M1A graybox for Cloudflare Pages (direct upload).
# Produces a static site at <out>/wwwroot and stamps the exact deployed commit into build-info.json.
set -euo pipefail
export DOTNET_ROOT="${DOTNET_ROOT:-$HOME/.dotnet}"; export PATH="$DOTNET_ROOT:$PATH"
export DOTNET_CLI_TELEMETRY_OPTOUT=1 DOTNET_NOLOGO=1

ROOT="$(cd "$(dirname "$0")/.." && pwd)"
OUT="${1:-$ROOT/publish}"

rm -rf "$OUT"
dotnet publish "$ROOT/src/RestaurantSim.App/RestaurantSim.App.csproj" -c Release -o "$OUT" --nologo

# Stamp the exact deployed commit + UTC build date into the served build-info.json (footer identity).
COMMIT="$(git -C "$ROOT" rev-parse --short HEAD)"
BUILT="$(date -u +%Y-%m-%dT%H:%MZ)"
printf '{ "commit": "%s", "built": "%s", "coreBaseline": "c360ebc", "seed": "20260728" }\n' \
  "$COMMIT" "$BUILT" > "$OUT/wwwroot/build-info.json"

echo "Published static site: $OUT/wwwroot   (commit $COMMIT, built $BUILT)"
echo "Cloudflare Pages deploy dir: $OUT/wwwroot"
