# Roadmap

**Last updated:** 2026-12-12
**Current phase:** F0 — technical feasibility PoC in progress
**MVP milestone:** F2 — validated knowledge reuse
**Release milestone:** F4 — reproducible portfolio release

This is a living plan, not a list of implemented features. Update it in the same change that adds evidence or changes scope.

## F0 — Validate the integration

Priority: complete the isolated end-to-end technical feasibility PoC before F1 product implementation. F0.2/F0.3 may run before platform discovery; prepare only the bounded experimental agent/skill after local prerequisites are understood; production agents remain deferred.

Goal: prove what OpenBot and .NET file-based applications can actually do before committing to implementation.

- [ ] F0.1 — Identify the installed OpenBot version, official documentation, supported skill/tool interfaces and model capabilities.
- [x] F0.2 — Prepare a synthetic receipt image, a text PDF, a scanned PDF and expected structured outputs.
- [x] F0.3 — Run an isolated C# file-based tool using the .NET 11 SDK; verify JSON input/output, exit codes, error handling and a pinned NuGet dependency.
- [ ] F0.4 — Verify OpenBot can invoke the tool, pass structured data and receive its response. Measure cold/warm latency and record runtime prerequisites. [Native package and run protocol prepared](experiments/POC-001/openbot/README.md) for 0.86.0; import/runtime execution NOT TESTED.
- [ ] F0.5 — Verify image/PDF handling independently, including unsupported or malformed files. Record limitations and whether a deterministic extraction library is needed.
- [ ] F0.6 — Run a small end-to-end experiment: local synthetic receipt → candidate JSON → deterministic validation → response.
- [ ] F0.7 — Document reproducible commands, versions, observed outputs, failure cases, costs (when measurable), and the decision to proceed or revise the design.

**Exit criteria:** evidence for local document ingestion, structured extraction and tool invocation; separate results for images and PDF variants. Unsupported capabilities are explicitly recorded with an alternative. No capability is treated as verified without a reproducible run.

## F1 — Receipt processing

Goal: process a synthetic receipt end to end and store trustworthy structured data.

- [ ] F1.1 — Define a minimal versioned receipt schema: merchant, date, currency, original line descriptions, quantities, observed prices/discounts, totals and document provenance.
- [ ] F1.2 — Implement the receipt extraction skill and C# validation tool; reject invalid JSON and flag ambiguous/missing values and financial discrepancies.
- [ ] F1.3 — Persist accepted receipts and review-required candidates using SQLite transactions and document hashes.
- [ ] F1.4 — Prevent duplicate ingestion of the same file; preserve original observations.
- [ ] F1.5 — Add a documented local-file demo, automated tests and an initial annotated synthetic dataset.

**Exit criteria:** a valid receipt is stored once; invalid or inconsistent receipts are visibly flagged; repeated input does not duplicate a purchase; tests reproduce these outcomes.

## F2 — Knowledge reuse (MVP)

Goal: prove that verified knowledge improves recognition without model training.

- [ ] F2.1 — Create a minimal canonical product catalog and merchant-scoped aliases preserving observed brand, quantity and variant.
- [ ] F2.2 — Check validated aliases before asking the LLM to propose a match. Never invent missing attributes.
- [ ] F2.3 — Add a simple human review flow with approve, correct and unresolved outcomes; only approved mappings become reusable.
- [ ] F2.4 — Demonstrate a repeated item recognized from a validated alias on a second receipt without a new LLM recognition call.
- [ ] F2.5 — Evaluate extraction and recognition against labeled synthetic examples; report results and limitations.

**Exit criteria:** repeatable demonstration of unknown item → proposed match → human approval → automatic reuse; ambiguous matches remain unresolved; measurements distinguish accuracy from automatic coverage.

## F3 — Conversational automation

- [ ] F3.1 — Implement deterministic queries for purchases, spending by period and comparable product prices.
- [ ] F3.2 — Expose these queries through OpenBot and validate grounding in persisted records.
- [ ] F3.3 — If supported, integrate optional WhatsApp receipt ingestion and replies. Test authorization, duplicate files and delivery failures without personal data.
- [ ] F3.4 — Add end-to-end examples and failure recovery instructions.

**Exit criteria:** supported questions return calculated results with traceable data; the local workflow remains fully usable without WhatsApp. A channel is advertised only if verified.

## F4 — Portfolio release

- [ ] F4.1 — Finalize reproducible setup and usage, including versions and a synthetic dataset.
- [ ] F4.2 — Document agent instructions, skills, tool contracts, architecture and limitations.
- [ ] F4.3 — Run automated tests in GitHub Actions and publish reproducible evaluation results.
- [ ] F4.4 — Record a short demo (GIF/video) using synthetic data and release v1.0.0.

**Exit criteria:** another developer can reproduce the demo from a clean environment; every advertised capability has supporting evidence.

## Evaluation plan

Measure using labeled synthetic cases, including abbreviated descriptions, repeated products, different retailers, ambiguous variants, discounts, malformed input and duplicate receipts.

| Metric | Interpretation |
| --- | --- |
| Line extraction precision and recall | Correct extracted lines vs expected lines |
| Field accuracy | Exact or documented normalized matches for quantities, prices and totals |
| Recognition precision | Correct automatically accepted product matches / all automatically accepted matches |
| Automatic coverage | Automatically accepted matches / eligible items |
| Review rate | Items requiring human review / all items |
| Alias reuse | Verified mappings reused without a new LLM match |
| Financial discrepancies | Accepted receipts with unexplained differences (target: zero) |
| Duplicate purchases | Repeated identical document producing duplicate accepted records (target: zero) |
| Cost and latency | Observed per-receipt model/tool cost and execution time; include measurement conditions |

All metrics are proposed, not achieved. Define denominators, sample size and test conditions in each evaluation report. Expand the dataset incrementally; no unsupported accuracy claim.

## Deferred scope

Outlook ingestion, dashboards, mobile apps, microservices, vector databases, Kubernetes, bank reconciliation, pricing alerts, and training ML models are outside the initial roadmap. Reconsider only after the MVP demonstrates value.

## Progress and handoff

- 2026-12-12 — Installed project-local TLC Spec Lean 3.4.0 from pinned upstream commit; bundled selftest passed (58 mutants killed). See [installation evidence and usage](docs/TLC-SPEC-LEAN.md). Next tooling action: invoke `$tlc-spec-lean` on an eligible feature when needed; F0 integration remains the next project action below.
- 2026-12-12 — Public MIT repository created. Project scope and initial architecture established for planning.
- 2026-12-12 — F0.2/F0.3 completed in [POC-001](experiments/POC-001/README.md): synthetic fixtures, pinned SDK, CLI contracts and real library probes. OCR native initialization failed; this is a documented feasibility blocker, not a passing OCR claim.
- 2026-12-12 — Prepared one experimental ReceiptAgent, one skill and a Git-backed native import ZIP generator. Target contract is OpenBot 0.86.0; installed app metadata reports 0.88.0. No native import or provider call executed. Private sample directory is ignored and excluded from packaging.
- Next action: run the documented package import on a confirmed target host; evaluate native multimodal extraction on PNG/text PDF/scanned PDF first, then execute F0.4 native C# JSON/error cases. Record the actual host/provider versions, hashes, permissions and latency. Defer TesseractOCR troubleshooting until native extraction has been evaluated. Keep F1–F4 blocked until feasibility exit criteria are met.
- Known open questions: exact OpenBot version/tool contract; native OCR provisioning; native OpenBot ZIP import/export and dependency provisioning; agent image/PDF behavior and extraction quality. GitHub is canonical; native OpenBot ZIP distribution remains intended and unvalidated.
