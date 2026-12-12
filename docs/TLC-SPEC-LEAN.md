# Project-local TLC Spec Lean

Installed on 2026-12-12 for Codex in `.agents/skills/tlc-spec-lean`.
Upstream: [Tech Leads Club agent-skills](https://github.com/tech-leads-club/agent-skills),
commit `790fa0e270b08398d381de1d759c1883d7daf810`, skill version **3.4.0**.
Source directory: `packages/skills-catalog/skills/(development)/tlc-spec-lean`.
The upstream skill, references, scripts and fixture are unmodified.

Attribution: Tech Leads Club; the skill credits Felipe Rodrigues and its predecessor skills.
Skill content is [CC-BY-4.0](https://creativecommons.org/licenses/by/4.0/);
software is MIT. The upstream license and licensing boundary are retained in
`.agents/skills/tlc-spec-lean/LICENSE.upstream`. These third-party terms are separate
from this project's MIT license.

## Installation and verification evidence

Installed using the Codex `skill-installer` helper with a project-local destination:

```bash
python3 /Users/xpimenta/.codex/skills/.system/skill-installer/scripts/install-skill-from-github.py \
  --repo tech-leads-club/agent-skills \
  --ref 790fa0e270b08398d381de1d759c1883d7daf810 \
  --path 'packages/skills-catalog/skills/(development)/tlc-spec-lean' \
  --dest .agents/skills
PYTHONDONTWRITEBYTECODE=1 python3 .agents/skills/tlc-spec-lean/scripts/selftest.py
```

The installer helper path depends on the Codex installation; the checked-in skill
requires no installer to use after cloning this repository.
Observed on Python 3.9.6 and Git 2.54.0 (Apple Git-157): installer exited 0;
selftest exited 0 with 58 mutants killed, 0 survived, controls/tooling passing
and a clean baseline. Python 3.8+ is required for the bundled scripts.

## Usage and limits

On the next Codex turn in this project, invoke `$tlc-spec-lean` and describe the
feature. If the current client has cached skill discovery, reopen the project session.
Installation does not start a feature plan or change the current F0 acceptance criteria.
Its planning/build/review workflow has not been exercised on a project feature.
Browser and independent-agent steps depend on the capabilities of the invoking client.
Existing roadmap checklists remain the project source of truth.
