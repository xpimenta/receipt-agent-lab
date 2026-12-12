# POC-001 — Local document and .NET feasibility

Observed 2026-12-12 through local shell execution, not OpenBot. Scope: F0.2/F0.3 only. All receipts are synthetic. No production features, catalog, receipt persistence pipeline, agents or provider calls were implemented.

## Reproduce

From the repository root, install the exact SDK in `global.json` (11.0.101), then run:

```bash
dotnet --version
experiments/POC-001/run.sh
```

Requires macOS ARM64, bash, curl, internet access to NuGet and the pinned Tesseract English model URL, and the system Courier font. No Python, Homebrew installation or conda environment is required for the currently expected results. The script explicitly expects OCR to fail with exit 3 on this host; a repaired host requires changing that expectation and validating the recognized text. A passing harness does not mean OCR passed.

`probe.cs` is a genuine file-based application with NuGet directives, not a maintained project. `probe.lock.json` retains resolved transitive versions and NuGet content hashes; build uses locked restore. `verify.cs` independently checks expected arithmetic, every source text line in the text PDF, an empty text layer in the scan, rendered dimensions, and parseable JSON evidence. `native.cs` isolates native loading diagnostics. Generated scratch data stays under ignored `output/`; committed fixtures and evidence can be regenerated. PDF metadata and font/platform rendering may change binary hashes; hashes identify the observed run, not a promise of byte-identical PDFs.

## Observed environment

- .NET SDK 11.0.101, commit d203efbcc9; MSBuild 18.12.4.
- Microsoft.NETCore.App 11.0.1, osx-arm64; process architecture Arm64; macOS 27.0.1 (SDK reports OS 27.0).
- No installed Tesseract executable or native OCR provisioning. JIT execution only; `PublishAot=false` avoids unvalidated reflection serialization under native AOT.
- Clean initial repository with documentation only; no preexisting tests or processing evidence.

## Results

| Probe | Result | Observed operation / limitation |
| --- | --- | --- |
| F0.2 fixtures | PASS | 1000×650 PNG, one-page selectable text PDF, one-page image-only scanned PDF, source text and expected structured JSON |
| F0.3 file-based app | PASS | Build/restore, pinned NuGet directives, stdin JSON, single JSON stdout response, exit codes and error cases |
| PdfPig 0.1.16 | PASS | Generates text PDF; reads every expected line. Scan has one page and empty text. It does not OCR scans; default page text concatenates lines. |
| SkiaSharp 4.159.0 | PASS | Native image drawing, PNG encoding, and image-only PDF creation |
| PDFtoImage 6.0.0 | PASS | PDFium rasterizes both PDF variants to 4166×2708 images |
| Microsoft.Data.Sqlite 11.0.1 | PASS | Native SQLite 3.53.4: table creation, parameterized insert in committed transaction, exact read-back, repeat invocation |
| TesseractOCR 5.5.8 | FAIL | Real Engine initialization attempted with downloaded English model; nested DllNotFoundException for libleptonica.6.dylib on arm64. No recognized text produced. |
| Native OCR provisioning | PARTIAL | NuGet supplies osx-arm64 Tesseract/Leptonica, but their native dependency chain is not provisioned. Do not infer the dylib is absent merely from DllNotFoundException. |
| License review | PARTIAL | Full resolved NuGet metadata inventory recorded; native third-party notices and redistribution obligations still need packaging review. |
| OpenBot invocation/inference/ZIP import | NOT TESTED | Explicitly deferred; no agent configuration |
| Other OS/architectures, AOT, offline clean install | NOT TESTED | No portability claim |

The fixture contains two lines: MILK 2 × EUR 1.50 and BREAD 1 × EUR 2.00, total EUR 5.00. Expected JSON is manually specified by the generator; no extraction-to-schema or recognition accuracy is claimed. Only one clean English synthetic receipt is covered, without distortion, multilingual text or realistic merchant variability.

## Contracts and negative cases

Run from this directory. Example:

```bash
printf '%s' '{"operation":"pdf","path":"fixtures/text.pdf"}' | dotnet run --no-build probe.cs
```

Supported operations: `generate`, `pdf`, `render`, `sqlite`, `ocr`. File operations use the explicit `path` property. Success returns `status`, `operation`, operation-only `elapsedMs`, and `result`; errors return `status`, `error` and optionally `detail`. Exit 0 means the operation completed, 2 means malformed JSON, 3 means unknown operation, absent required field, file/format/native failure. Diagnostics and `/usr/bin/time` are separate from stdout JSON. Build before invoking; SDK build messages are not part of this JSON contract. This is a lab CLI, not a hardened file-access boundary.

Observed negative cases: malformed JSON (2), unknown operation (3), missing PDF (3), malformed PDF (3), native OCR initialization (3). See `evidence/exits.txt` and per-case JSON/stderr.

## Native dependencies and licenses

Sources checked 2026-12-12: [PdfPig package](https://www.nuget.org/packages/PdfPig/0.1.16), [PDFtoImage package](https://www.nuget.org/packages/PDFtoImage/6.0.0), [TesseractOCR macOS instructions](https://www.nuget.org/packages/TesseractOCR/5.5.8), and installed NuGet manifests. `evidence/licenses.md` inventories the complete resolved graph; `probe.lock.json` records its hashes. PdfPig and TesseractOCR declare Apache-2.0; PDFtoImage, SkiaSharp and Microsoft.Data.Sqlite declare MIT. SQLite's upstream core is public domain; its NuGet package uses a license file. Wrapper licenses alone do not cover every bundled third-party native component.

PDFtoImage brings bblanchon PDFium and SkiaSharp native assets; SkiaSharp.NativeAssets.macOS supplies libSkiaSharp, and SQLite supplies libe_sqlite3. These loaded successfully on this host. TesseractOCR includes Tesseract and Leptonica binaries; upstream explicitly requires matching external dependencies and suggests conda-forge. `evidence/native-dependencies.txt` records actual Mach-O architectures and linkage. The failure is reproducible with the model present; it is not evidence that .NET cannot run OCR on ARM64. Superseded next action: evaluate native OpenBot multimodal extraction first using the [F0.4 preparation](openbot/README.md). Defer isolated native OCR provisioning until that evaluation provides evidence it is needed. Do not introduce Python or system-wide library symlinks to hide this failure.

## Latency and evidence limits

Each JSON success includes operation-only stopwatch time; each stderr contains process wall/user/sys time including `dotnet run --no-build`. `evidence/build.log` captures cached build/restore time. The initial uncached NuGet restore took 9.84 seconds before a compile-time PdfPig namespace correction; it was not a clean end-to-end cold benchmark. Final run values are authoritative in the evidence files. Repeated SQLite calls are separate warmed-host processes, not repeated calls in one initialized process. Cache state, filesystem and native loader affect these small samples; no percentile or production throughput claim is justified.

Reproduction was repeated on this host with cached NuGet packages. A new-machine locked install, complete native notice audit, OCR, broader fixtures, OpenBot invocation and end-to-end feasibility remain open. F0.2/F0.3 acceptance is complete; F0 overall is not.

Observed final successful-operation timings (one sample each): generation 187 ms, PDF text extraction 154 ms, text/scan rasterization 250/217 ms, SQLite initial/repeat 27/17 ms. These exclude process startup. Re-running overwrites the evidence and may change these values.

## F0.4 preparation

See the [native OpenBot package and exact run protocol](openbot/README.md). One experimental agent and skill are versioned; the package reuses this probe and synthetic fixtures. Native import/invocation remain NOT TESTED. The local-only `private-samples/` directory is ignored. Historical F0.2/F0.3 evidence above remains unchanged.
