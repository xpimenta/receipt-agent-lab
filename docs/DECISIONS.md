# Engineering decisions

Last updated: 2026-12-12

These decisions are the current design baseline, not claims of implementation. Record any change with its rationale, alternatives and evidence. Keep this document small.

## D001 — Small, local-first, open source

**Status:** Accepted.
Use a single repository, MIT license, English documentation/code and synthetic demo data. A local-file path must work without WhatsApp. Optimize for reproducible setup and a functional portfolio demo, not infrastructure complexity.

## D002 — OpenBot for orchestration, one specialized agent initially

**Status:** Accepted direction; integration unverified.
Use OpenBot to coordinate the receipt workflow, with a focused receipt agent and documented skills/tools. Add delegation only when a concrete task needs it. Confirm the installed version and compatible interfaces in F0; do not assume image, PDF or process execution support.

## D003 — C# first, not C# only

**Status:** Accepted direction; local file-based runtime verified in POC-001.
Prefer official .NET file-based applications (`.cs` files runnable without a project file) for deterministic tools. Target the .NET 11 SDK initially, pin the tested SDK and dependencies after F0. Use file-based entry points and shared source when practical; move nontrivial reusable logic to conventional projects when that makes testing or maintenance simpler.

Python or another ecosystem is acceptable when a mature library provides a demonstrable advantage in correctness, robustness, performance or simplicity. Compare representative inputs, library maturity/license, dependencies, portability and maintenance cost; record the evidence behind exceptions. Likely candidates for comparison are PDF parsing, OCR and image preprocessing.

Official references:
- [File-based apps](https://learn.microsoft.com/dotnet/core/sdk/file-based-apps)
- [.NET 11 SDK and tooling](https://learn.microsoft.com/dotnet/core/whats-new/dotnet-11/sdk)

## D004 — Agent proposes; deterministic tools decide financial validity

**Status:** Accepted.
The LLM can extract and propose interpretations, never silently adjust financial facts. Use explicit schemas, decimal arithmetic, a documented rounding policy and deterministic validation. Preserve source values; route discrepancies and uncertain matches to review. Use SQLite as the initial source of truth with transactions and hash-based deduplication.

## D005 — Human-validated knowledge, no model training

**Status:** Accepted.
Store approved merchant-specific aliases and canonical product attributes. Reuse validated knowledge before invoking a new product match. Unknown or ambiguous items remain reviewable; a model confidence score alone cannot promote a mapping. Preserve provenance and avoid retroactive changes without explicit review.

## D006 — Evidence-driven capability claims

**Status:** Accepted.
Separate proposed, implemented and verified states. Test deterministic software without requiring an LLM; evaluate agent behavior on labeled synthetic datasets. Track model/runtime versions where relevant, outcomes, costs and limitations. Document failures as well as successful runs.

## D007 — Stable tool contracts

**Status:** Proposed for F0 validation.
Use narrow CLI tools with structured JSON input/output, useful exit status and diagnostics distinguishable from results. Keep receipt content untrusted: it cannot instruct the agent to execute commands, reveal secrets or alter scope. Only documented tools and allowed paths should be available. No secrets or personal receipts in Git.

## D008 — Feasibility before product implementation

**Status:** Accepted.
Complete the bounded technical feasibility PoC before implementing F1 product features. F0.2/F0.3 run independently of OpenBot. [POC-001](../experiments/POC-001/README.md) verifies SDK 11.0.101, JSON/exit contracts, PDF/image operations and SQLite on macOS ARM64. TesseractOCR native loading failed; OCR, agent inference and integration remain unverified. No production pipeline or agents were configured.

## D009 — Canonical source and intended distribution

**Status:** GitHub source accepted; packaging pending validation.
[GitHub](https://github.com/xpimenta/receipt-agent-lab) is the canonical versioned source for code, contracts, fixtures and evidence. Native OpenBot ZIP packaging is the intended distribution strategy. Validate supported export/import, file integrity, dependency provisioning, architecture-specific native libraries, licenses and invocation before calling the ZIP portable or self-contained. Do not build a custom installer before testing native packaging.

## D010 — Pin the observed SDK and dependency graph

**Status:** Accepted for the experiment.
Pin SDK 11.0.101 with roll-forward disabled in `global.json`; pin direct NuGet versions and retain the resolved hash-bearing graph in `experiments/POC-001/probe.lock.json`. Use JIT (`PublishAot=false`): native AOT and trimmed JSON serialization were not validated. The working PDF/image/SQLite results do not establish OCR support or cross-platform portability.

## D011 — Native import preparation and multimodal-first evaluation

**Status:** Accepted experimental scope; native execution NOT TESTED.
Prepare exactly one ReceiptAgent and one minimal skill using the official OpenBot 0.86.0 agent-import v1 contract. Generate the ZIP from an explicit Git-commit allowlist, reusing unchanged F0.3 C# source, lock and synthetic documents. Do not copy private samples, credentials, binaries or runtime state. Provider/model/access settings remain an explicit post-import choice because the native manifest does not carry them. See the [versioned sources, import instructions and acceptance protocol](../experiments/POC-001/openbot/README.md).

Evaluate native multimodal extraction before deterministic tool integration and before revisiting TesseractOCR. This changes the previous next action, not the recorded OCR failure. Keep native attachment interpretation, deterministic parsing, CLI error handling and eventual financial validation as separate claims. Local package generation/rehearsal cannot close F0.4. The installed app metadata reports 0.88.0, so no 0.86.0 runtime claim follows from this host. Real samples and all derivatives stay Git-ignored; synthetic fixtures remain the public acceptance data.
