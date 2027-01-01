---
id: 3adf1caa-07ce-49ee-bfec-007954752bb4
class: POLICY
loadGuidance: [ALWAYS]
title: "Artifact location rule — research artifacts go in repo TASK_LOG, never session storage"
author: "izzyo (owner, via Coordinator)"
createdAt: 2027-01-01T21:42:40.856Z
metadata: {}
---

### 2027-01-01: Artifact location rule (owner restated after violation)
**Rule:** Squad agents may NOT write outside the repository. Research/analysis artifacts belong in `src/Software/GUI_App/TASK_LOG/` (explicitly permitted; precedent: CRYPTO_HISTORY_RESEARCH_SOURCES.md). Session storage outside the repo is NOT an acceptable write target for repo-bound artifacts.
**Violation:** SIGABA research (2 rounds) and location research reports were directed to session storage instead of TASK_LOG. Remediated 2027-01-01 by copying both reports into TASK_LOG (SIGABA_RESEARCH_2027-01-01.md, LOCATION_RESEARCH_2027-01-01.md) and redirecting the Typex research agent to TASK_LOG.
**Why:** Owner's standing rule — agents cannot write outside the repo; TASK_LOG writes are explicitly allowed. Repo artifacts must persist with the repo, not in ephemeral session storage.
