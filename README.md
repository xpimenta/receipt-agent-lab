# ReceiptAgentLab

An open-source agentic AI project for receipt understanding, product recognition, and human-validated knowledge reuse.

**Status:** Planning / F0 — capability validation. Local PDF/image/SQLite probes are verified in [POC-001](experiments/POC-001/README.md); OCR and the end-to-end agent pipeline remain unverified.

## Why this project?

Retail receipts contain abbreviated, inconsistent product descriptions. ReceiptAgentLab explores how an AI agent can turn receipt images and PDFs into structured purchase records, combine probabilistic extraction with deterministic validation, and reuse human-approved product knowledge without training a model.

The project is also an engineering portfolio demonstrating:

- Agent design, OpenBot orchestration, skills and tool integration.
- Reliable automation with explicit contracts and human review.
- C# file-based applications as lightweight deterministic tools.
- Software architecture, automated tests and agent quality evaluation.
- Clear, reproducible evidence instead of unsupported capability claims.

## Intended MVP

Given a synthetic receipt, the system should:

1. Extract original receipt lines and observed purchase data.
2. Validate monetary values and flag discrepancies.
3. Propose product matches using existing catalog knowledge first.
4. Request human review for unknown or ambiguous items.
5. Persist accepted data and approved mappings.
6. Reuse those mappings on future receipts without another LLM recognition call.

A developer should be able to reproduce the local-file workflow without WhatsApp, personal receipts or a complex deployment.

## Proposed architecture

```mermaid
flowchart TD
    A[Local receipt file] --> C[OpenBot]
    B[Optional WhatsApp channel] -.-> C
    C --> D[Receipt agent and skills]
    D --> E[Structured extraction candidate]
    E --> F[Deterministic validation]
    F --> G[Catalog matching]
    G --> H{Review required?}
    H -->|Yes| I[Human review]
    H -->|No| J[SQLite]
    I -->|Approved| J
    I -->|Unresolved| K[Pending review]
    J --> L[Deterministic queries and insights]
    J -. Validated aliases .-> G
```

This diagram describes the target design, not a deployed system. OpenBot and its available tool interfaces are subject to F0 validation.

## Technology direction

| Component | Intended approach |
| --- | --- |
| Agent orchestration | OpenBot, one specialized agent initially |
| Agent instructions | Versioned skills, explicit schemas and tool contracts |
| Deterministic tools | .NET 11 C# file-based applications |
| Persistence | SQLite |
| Tests and evaluation | Automated deterministic tests and labeled synthetic cases |
| Optional libraries | Choose C#, Python or another ecosystem based on evidence |

**C# first, not C# only.** Prefer file-based C# tools for deterministic processing. Adopt a mature Python or other library when it provides a concrete benefit in quality, reliability, performance or simplicity. Keep the interface independent of the implementation language.

## Quick start

The executable Quick Start is a planned deliverable. For now, clone this repository and read the roadmap:

```bash
git clone https://github.com/xpimenta/receipt-agent-lab.git
cd receipt-agent-lab
```

SDK 11.0.101 is pinned in `global.json`. Run `experiments/POC-001/run.sh` for the isolated F0.2/F0.3 probes; see its evidence and prerequisites before running. OpenBot integration and native ZIP packaging remain unvalidated. GitHub is the canonical source.

## Development milestones

| Phase | Outcome | Status |
| --- | --- | --- |
| F0 | Capability validation and documented proof of concept | Next |
| F1 | Local receipt extraction, validation and persistence | Planned |
| F2 | Human-validated product recognition and knowledge reuse (MVP) | Planned |
| F3 | Queries and optional conversational automation | Planned |
| F4 | Reproducible portfolio release, evaluations and demo | Planned |

See the [roadmap](ROADMAP.md) for tasks, exit criteria, evaluation metrics and the current handoff.

## Project documentation

- [Roadmap](ROADMAP.md) — incremental scope, acceptance criteria and progress.
- [Engineering decisions](docs/DECISIONS.md) — rationale, constraints and open choices.
- [Agent working agreement](AGENTS.md) — how future coding sessions stay synchronized with the repository.
- [TLC Spec Lean](docs/TLC-SPEC-LEAN.md) — project-local Codex skill, pinned source, usage and verification.

These files are the project source of truth. Each increment should update the relevant documentation and include evidence of what was actually tested.

## Principles

- Start small; prioritize a working demonstration.
- Keep the LLM separate from financial truth and deterministic rules.
- Never silently invent or correct missing receipt values.
- Reuse only approved product knowledge; retain uncertainty explicitly.
- Use synthetic data for examples and evaluations.
- Keep installation, cost and operational complexity low.

## License

[MIT](LICENSE).
