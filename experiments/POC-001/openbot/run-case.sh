#!/bin/bash
# Fixed synthetic probes; preserve the C# process exit status.
set -eu
cd "$(dirname "$0")"
case "${1:-}" in
  text|text-repeat) request='{"operation":"pdf","path":"fixtures/text.pdf"}' ;;
  scan) request='{"operation":"pdf","path":"fixtures/scanned.pdf"}' ;;
  sqlite) request='{"operation":"sqlite"}' ;;
  invalid-json) request='{' ;;
  missing) request='{"operation":"pdf","path":"fixtures/missing.pdf"}' ;;
  *) printf 'Unknown integration case\n' >&2; exit 64 ;;
esac
runtime="$(command -v dotnet || true)"
if [ -z "$runtime" ] && [ -x /usr/local/share/dotnet/dotnet ]; then
  runtime=/usr/local/share/dotnet/dotnet
fi
if [ -z "$runtime" ]; then printf 'dotnet is unavailable\n' >&2; exit 127; fi
mkdir -p output/integration
set +e
printf '%s' "$request" | /usr/bin/time -p "$runtime" run --no-build probe.cs > "output/integration/$1.json" 2> "output/integration/$1.stderr"
code=$?
set -e
printf '%s\n' "$code" > "output/integration/$1.exit"
cat "output/integration/$1.json"
cat "output/integration/$1.stderr" >&2
exit "$code"
