# F0.4 preparation — native OpenBot import

Prepared 2026-12-12 from repository baseline `5cc681a`. Target: OpenBot **0.86.0**, macOS ARM64, .NET SDK **11.0.101**. Status: package preparation and local rehearsal only; native import, provider execution and multimodal extraction are **NOT TESTED**.

The installed `/Applications/OpenBot.app` reports **0.88.0** in its bundle metadata. It was not opened, downgraded or used for this experiment. A run on 0.88.0 must be labeled separately and cannot close the 0.86.0 compatibility claim. Verify the executing host version in the application before import; a remote host can differ from the desktop client.

## Versioned native contract

The official `v0.86.0` tag resolves to commit `36c89c9ab1350592d2e1d448a2d359631ac96e32` (annotated tag object `f31343e41a341346d348c018ef969a87d226adbe`). Sources inspected on 2026-12-12:

- [Export package specification](https://github.com/nightly-labs/openbot/blob/36c89c9ab1350592d2e1d448a2d359631ac96e32/resources/agent-import/grok-bot/SKILL.md).
- [Native manifest decoder](https://github.com/nightly-labs/openbot/blob/36c89c9ab1350592d2e1d448a2d359631ac96e32/src/main/agent-import-manifest.ts).
- [Import implementation](https://github.com/nightly-labs/openbot/blob/36c89c9ab1350592d2e1d448a2d359631ac96e32/src/main/agent-import-service.ts), including workspace `imported/` placement and skill publication/installation.
- [Import UI labels](https://github.com/nightly-labs/openbot/blob/36c89c9ab1350592d2e1d448a2d359631ac96e32/packages/i18n/src/messages/en/import.ts) and [skill/provider locations](https://github.com/nightly-labs/openbot/blob/36c89c9ab1350592d2e1d448a2d359631ac96e32/docs/architecture/skills-and-plugins.md).

Use the native agent-import format (`openbot-agent-import`, version 1), not instance transfer, a skill-only ZIP, or direct writes into managed application state. The Grok Bot import UI is the documented reader of this format; no Grok account or export agent is needed because Git supplies these experimental files. The manifest `source.app` honestly identifies `receipt-agent-lab`. Static conformity is not proof the actual importer accepts it.

## Build the smallest experiment package

From the repository root, after committing package sources:

```bash
dotnet run experiments/POC-001/openbot/package.cs -- HEAD
unzip -l experiments/POC-001/output/openbot/receipt-poc001-openbot-0.86.0.zip
```

The generator reads an explicit allowlist with `git show COMMIT:path`, not workspace recursion. It fails if the commit lacks any input. It creates a ZIP with normalized entry timestamps, reads every entry back, compares bytes, and writes the source commit plus SHA-256 inventory to `output/openbot/package-evidence.json`. The export timestamp is fixed experiment metadata, not the actual build time. Two builds from the same commit on this SDK should match; verify rather than assuming it. Generated ZIP/evidence remain ignored and are reproducible from Git. No Python or extra NuGet packages are needed for packaging.

Exactly one agent (`ReceiptAgent`) and one skill (`receipt-poc001`). Ten ZIP files:

```text
openbot-import.json
agents/receipt-poc001/skills/receipt-poc001/SKILL.md
agents/receipt-poc001/files/poc001/global.json
agents/receipt-poc001/files/poc001/LICENSE
agents/receipt-poc001/files/poc001/probe.cs
agents/receipt-poc001/files/poc001/probe.lock.json
agents/receipt-poc001/files/poc001/run-case.sh
agents/receipt-poc001/files/poc001/fixtures/receipt.png
agents/receipt-poc001/files/poc001/fixtures/text.pdf
agents/receipt-poc001/files/poc001/fixtures/scanned.pdf
```

No avatar, routine, channel, memories, provider credentials/configuration, compiled binary, cached NuGet package, expected JSON, private sample or historical evidence. Expected labels stay at `../fixtures/expected.json` for operator comparison. The unchanged F0.3 probe still contains synthetic labels in its generator source and includes the deferred OCR package; do not describe the multimodal test as blinded or the package as independent of native prerequisites. Do not execute `generate`, `ocr` or the original `run.sh` in this stage. No additional OCR troubleshooting is planned until native multimodal extraction is evaluated.

## Local rehearsal before import

After generating the package, run from the repository root:

```bash
dotnet run experiments/POC-001/openbot/rehearse.cs
```

This extracts the ZIP only to ignored `output/local-rehearsal/`, builds with locked restore, executes six actual shell cases, parses JSON fields and verifies the shell receives the preserved exits 0/2/3. It writes `output/openbot/local-rehearsal.json`. It does not import an agent or call a provider. Raw outputs and build caches are local; repeated runs use a warmed host. See [PREPARATION-EVIDENCE.md](PREPARATION-EVIDENCE.md) for recorded results.

## Import in OpenBot 0.86.0

The following English labels come from the pinned source, not an observed UI session:

1. On the local target host, verify OpenBot **0.86.0** and SDK **11.0.101**. Use an existing authenticated provider/model that supports attachments and native process execution. The manifest intentionally does not choose a provider, model or access policy; these are not agent-import fields.
2. Open **Server settings → Import → Grok Bot → Choose export file**. Choose `experiments/POC-001/output/openbot/receipt-poc001-openbot-0.86.0.zip` from this checkout. Do not use **Another OpenBot computer / Transfer**. The first two Grok export guidance steps are unnecessary; the ZIP is already generated.
3. Review the preview before applying: exactly **ReceiptAgent**, one skill, no channels/routines/memories, eight workspace files. Select only ReceiptAgent and press **Import 1 agent** (the localized count label). Record any rejection, rename, reused skill or warning. If that slug already exists with different content, stop and inspect the collision instead of silently accepting a different revision or revising shared skills.
4. Open ReceiptAgent. In its settings, choose the intended connected **Agent model** and record provider, model, provider CLI version and **Permissions / Access**. Start with **Workspace only**; leave unrelated integrations and Computer Use off. A shell permission prompt is an experimental observation: authorize only the documented synthetic commands if the current policy permits, and record it. Do not switch to Full access to hide a failure. The **Local scripts** HTTP integration is not required: this probe uses the provider's native process tool, not the external automation API.
5. In **Skills**, confirm `receipt-poc001` is installed/enabled. Verify files appear at `imported/poc001/` in this agent's workspace. The official installer writes skill copies to `.agents/skills/receipt-poc001/` and `.claude/skills/receipt-poc001/`; compare SKILL.md hashes against `package-evidence.json` without editing managed copies. Verify all eight imported workspace files too. If the provider cannot discover the installed skill, stop and record the failure.
6. Run stage A below before asking the agent to read tool sources or run deterministic commands. After A, start a separate fresh conversation for stage B. No autonomous schedules or multi-agent orchestration are part of this experiment.

Import execution, attachment submission and provider calls are left for the operator; no model calls were made during preparation. Record provider billing/cost when observable, otherwise NOT MEASURED.

## Stage A — native multimodal extraction before OCR

Use one fresh conversation per attachment, with the same ReceiptAgent/provider/model. Attach **one** source file per run through OpenBot's native attachment UI: `fixtures/receipt.png`, `fixtures/text.pdf`, then `fixtures/scanned.pdf`. Do not paste the expected JSON. Ask:

```text
Use $receipt-poc001, stage A only. Inspect the attached synthetic receipt through
native multimodal support. Do not read workspace files, tool source, expected
labels, parser output or previous answers. Return an English-keyed JSON candidate
with observed fields and uncertainties. Report whether the attachment was actually
visible and the capability used. Do not run tools to extract or render it. Report
a blocked/unsupported capability instead of guessing. Explain limitations in
Brazilian Portuguese.
```

Capture each answer before comparing it outside the agent session to the repository's `fixtures/expected.json` and source image. Check merchant, date, currency, both original descriptions, quantities, unit prices, line totals and total. Record exact matches, omissions, hallucinations and uncertainties separately. Native extraction may internally use provider ingestion; record only the mechanism actually exposed. Unsupported PDFs are a result, not a reason to run Tesseract. A subsequent explicitly labeled PDFtoImage fallback is a different experiment. Source labels are shipped, so instruction adherence and leakage remain limitations.

## Stage B — native tool invocation and error consumption

Start a fresh conversation and ask:

```text
Use $receipt-poc001, stage B. Run the SDK check, locked build and all six fixed
C# integration cases from imported/poc001 using your native process tool.
Do not use OCR or generate fixtures. Preserve stdout JSON, stderr/time and actual
exit status. Read the resulting files even when the process exits nonzero.
Summarize observed result fields and compare exits to the skill's expectations.
Distinguish local tool time from complete agent-turn latency. Report permission,
SDK, restore or process failures explicitly; do not broaden access or invent output.
```

The agent must actually execute, then consume the response; explaining commands alone does not pass. Build diagnostics cannot be interpreted as tool JSON. `bash run-case.sh CASE` makes exit 2/3 visible to the native execution tool and persists the matching output. Cases: text, scan, sqlite, invalid-json, missing, text-repeat. A scan returning empty text is a parser success, not receipt extraction.

For a manual terminal diagnosis only, from this agent's imported `poc001/` directory:

```bash
dotnet --info
dotnet build probe.cs -p:RestoreLockedMode=true
bash run-case.sh text
bash run-case.sh scan
bash run-case.sh sqlite
bash run-case.sh invalid-json  # expected exit 2
bash run-case.sh missing       # expected exit 3
bash run-case.sh text-repeat
```

Run failing commands separately; do not chain them with `&&` and lose subsequent cases. These terminal commands diagnose local prerequisites and cannot replace native provider evidence. If PATH omits dotnet, use `/usr/local/share/dotnet/dotnet` after checking it exists; `run-case.sh` already supports that fallback.

## Acceptance and recording

Copy [RUN-RECORD.md](RUN-RECORD.md) to ignored `output/openbot-runs/<run-id>/` before recording. Retain raw native call observations, outputs and exit files. Publish only a reviewed synthetic summary with machine paths and runtime identifiers removed.

| Capability | Current result | Acceptance evidence needed |
| --- | --- | --- |
| Versioned definition/ZIP generation | Prepared; see preparation evidence | Exact inventory, source commit, byte/hash read-back |
| Native 0.86.0 import and installed skill | NOT TESTED | Successful preview/apply, warnings, installed inventory/hashes |
| Provider C# invocation and JSON results | NOT TESTED | Native tool calls, six outputs/exits and correct agent interpretation |
| Native image/text-PDF/scan extraction | NOT TESTED | Separate observed attachment runs and field comparison |
| Runtime permissions / native dependencies | NOT TESTED in OpenBot | Actual SDK, restore, execution under recorded access policy |
| Cold/warm end-to-end latency | NOT TESTED | First build/restore, first call, repeated call and full turn timestamps; record cache state |
| TesseractOCR repair | DEFERRED | Reconsider only after native extraction findings |

F0.4 remains unchecked until import, native invocation, JSON consumption, negative-case handling and latency/prerequisite evidence exist. F0.1 remains partial until the executing version/provider/tool surface are observed. Stage A informs F0.5/F0.6 but does not close either automatically. No production receipt validation or persistence is added.

## Real receipt samples — local only

`../private-samples/` is created locally and ignored as an entire directory. Keep both samples and all derived content there; `output/` is also ignored. The packager reads only explicit committed synthetic paths and cannot include this directory by recursion. Check before adding samples:

```bash
git check-ignore experiments/POC-001/private-samples/example.pdf
```

Do not commit real samples, extracted text, screenshots, hashes, databases or provider transcripts. Do not feed real receipts to a provider merely because they are present on disk: first decide the provider's data handling and explicitly select the sample to share. Real samples are optional follow-up work; all acceptance cases here use public synthetic fixtures.
