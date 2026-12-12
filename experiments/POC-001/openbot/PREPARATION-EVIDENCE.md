# F0.4 preparation evidence — 2026-12-12

Source: directly executed local shell commands. Baseline `5cc681a`; package and rehearsal sources at `50d37f1`. Host: macOS ARM64, SDK 11.0.101/runtime 11.0.1. OpenBot was not started or configured. App bundle metadata reports 0.88.0; target 0.86.0 was researched through pinned upstream source, not run.

## Commands and outcomes

Executed from the repository root:

```bash
bash -n experiments/POC-001/openbot/run-case.sh
git check-ignore experiments/POC-001/private-samples/example.pdf
git diff 5cc681a -- experiments/POC-001/probe.cs experiments/POC-001/probe.lock.json experiments/POC-001/fixtures global.json
dotnet run experiments/POC-001/openbot/package.cs -- 50d37f1
dotnet run experiments/POC-001/openbot/rehearse.cs
shasum -a 256 experiments/POC-001/output/openbot/receipt-poc001-openbot-0.86.0.zip
dotnet run experiments/POC-001/openbot/package.cs -- 50d37f1
shasum -a 256 experiments/POC-001/output/openbot/receipt-poc001-openbot-0.86.0.zip
```

| Check | Result | Observation |
| --- | --- | --- |
| Shell syntax | PASS | `bash -n` exited 0 |
| Private sample exclusion | PASS | `git check-ignore` returned the sample path; local directory exists and packaging uses a committed allowlist |
| Reuse from baseline | PASS | No diff to probe source, dependency lock, fixtures or SDK pin |
| ZIP generation/read-back | PASS | 10 entries; 50,524 bytes; manifest at root; every decompressed entry matched source bytes |
| Same-commit repeat build | PASS | Two ZIPs had SHA-256 `44e65d877b4afdf4df29d4666b0f637b0248cb3d7ebfc3f4d536c51bc556bf04` |
| Local locked build | PASS | Exit 0; approximately 1.73 s on warmed host |
| Local text / scan / sqlite / text-repeat | PASS | Exit 0 and expected JSON fields; scan text empty; SQLite read-back `synthetic` |
| Local malformed JSON | PASS for error handling | Exit 2, FAIL JSON with `Invalid JSON` |
| Local missing PDF | PASS for error handling | Exit 3, FAIL JSON identifying absent input |
| Native import / skill installation | NOT TESTED | No application import performed |
| Native provider invocation / JSON consumption | NOT TESTED | No provider session or tool call performed |
| Native multimodal extraction | NOT TESTED | Operator protocol prepared for three separate attachment runs |
| Native cold/warm latency, provider cost | NOT TESTED / NOT MEASURED | Local process timings cannot substitute for agent telemetry |
| TesseractOCR repair | DEFERRED | Historical F0.3 failure retained; no OCR call or native provisioning attempted |

[Package inventory](evidence/package-inventory.json) records the exact source commit, full entry hashes and ZIP hash. [Local rehearsal summary](evidence/local-rehearsal.json) records actual process exits and timings without machine paths or raw private data. The six cases include the repeated text call. Observed local case wall times were approximately 0.35–0.99 seconds, including process startup and harness I/O. These are warmed-host samples, not cold benchmarks or production throughput.

The rehearsal extracted the generated archive under ignored `output/local-rehearsal/`, built the included file-based tool with locked restore, and invoked the included shell harness. It checked the native process exit against both the expected status and the persisted `.exit` file, parsed each stdout JSON and asserted relevant returned fields. All results came from actual operations, not mocked responses. Existing F0.3 evidence was not overwritten.

## Limitations and next action

The ZIP matches the researched native v1 contract but was not submitted to the actual 0.86.0 decoder/service. Provider authentication, model selection, sandbox/cache permissions, attachment handling and shell availability remain unverified. The package is source-only and still requires the installed SDK, NuGet access/caches and platform dependencies. It is not self-contained, offline-tested or a production distribution. A provider might see labels in shipped tool source; the native extraction protocol restricts source access but does not guarantee blinding.

Next: import and record a run using the [exact protocol](README.md) on a confirmed target host, evaluate native multimodal extraction first, then native C# execution and error interpretation. Keep F0.4 unchecked until native evidence exists. Reconsider OCR only after those extraction findings.
