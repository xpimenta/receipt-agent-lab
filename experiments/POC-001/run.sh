#!/bin/bash
set -eu
cd "$(dirname "$0")"
mkdir -p output/tessdata evidence
curl -fsSL https://raw.githubusercontent.com/tesseract-ocr/tessdata_fast/4.1.0/eng.traineddata -o output/tessdata/eng.traineddata
/usr/bin/time -p dotnet build probe.cs -p:RestoreLockedMode=true > evidence/build.log 2>&1
run() {
  name="$1"; request="$2"; expected="$3"
  set +e
  printf '%s' "$request" | /usr/bin/time -p dotnet run --no-build probe.cs > "evidence/$name.json" 2> "evidence/$name.stderr"
  code=$?
  set -e
  printf '%s exit=%s expected=%s\n' "$name" "$code" "$expected" >> evidence/exits.txt
  test "$code" = "$expected"
}
: > evidence/exits.txt
run generate '{"operation":"generate"}' 0
run text '{"operation":"pdf","path":"fixtures/text.pdf"}' 0
run scan '{"operation":"pdf","path":"fixtures/scanned.pdf"}' 0
run render-text '{"operation":"render","path":"fixtures/text.pdf"}' 0
run render-scan '{"operation":"render","path":"fixtures/scanned.pdf"}' 0
run sqlite '{"operation":"sqlite"}' 0
run sqlite-repeat '{"operation":"sqlite"}' 0
run invalid-json '{' 2
run unknown '{"operation":"unknown"}' 3
run missing '{"operation":"pdf","path":"fixtures/missing.pdf"}' 3
printf 'malformed PDF' > output/malformed.pdf
run malformed '{"operation":"pdf","path":"output/malformed.pdf"}' 3
run ocr '{"operation":"ocr","path":"fixtures/receipt.png"}' 3
shasum -a 256 fixtures/* output/tessdata/eng.traineddata > evidence/sha256.txt
dotnet run verify.cs > evidence/verification.txt
dotnet run native.cs > evidence/native-load.txt
# Remove machine-specific source/cache paths from published diagnostics.
sed -i '' "s|$HOME/Projects/receipt-agent-lab|<repo>|g; s|$HOME|~|g" evidence/build.log evidence/*.json
{
  for library in "$HOME"/.nuget/packages/{tesseractocr/5.5.8,runtimes-not-present}/runtimes/osx-arm64/native/*.dylib "$HOME"/.nuget/packages/skiasharp.nativeassets.macos/4.159.0/runtimes/osx/native/*.dylib; do
    test -f "$library" || continue
    file "$library"
    otool -L "$library"
  done
} | sed "s|$HOME|~|g" > evidence/native-dependencies.txt
