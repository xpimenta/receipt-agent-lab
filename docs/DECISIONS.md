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

**Status:** Accepted direction; runtime validation pending.  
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
