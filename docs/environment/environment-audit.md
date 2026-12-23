# Phase 00-R1 Final Environment Audit

Latest independent script snapshot: **2026-12-23 00:37:01 UTC / 07:37:01 Asia/Bangkok**.

[Raw audit](evidence/environment-20261223T003701684Z.json): **35 PASS / 1 WARN / 1 BLOCKED / 0 FAIL**. [Supplemental shell/context/image inspection](evidence/r1-final-supplemental-20261223T003638320Z.json). Historical JSON/history files are retained unchanged; versioned user-terminal evidence is explicitly labeled user-provided, not independently observed by that record.

## Previous versus current

| Check | Initial Phase00 | Final R1 independent observation |
|---|---|---|
| Raw summary |32 PASS /1 WARN /6 BLOCKED /0 FAIL|35 PASS /1 WARN /1 BLOCKED /0 FAIL|
| Shell | tool5.1, pwsh absent | default tool5.1; broader no-profile call7.7.1; existing script explicitly invoked under5.1; alias probe7.7.1 succeeds |
| Node / FNM | scoped24 passed/default20 | FNM1.39.0; no-profile tool active system20.12.0, no FNM multishell variable; fnm exec target24.24.0 and npm11.21.3 pass; user terminal active24 is a separate context |
| Docker | daemon pipes unavailable then | client/server26.1.1, API1.45, active default, Linuxamd64; available contexts default/desktop-linux from prior R1 inspection |
| Docker allocation | unknown |32 logical CPUs /8,178,860,032 bytes; earlier user/R1 snapshot8,178,855,936 differs by4096 bytes, not a new allocation action |
| SQL image | supplied only | full ID99b1966006c4502b5646298f4950ad7f4793e91fa3f0d5d8b66f5a168cc27982,1,682,367,450bytes,linuxamd64, exact supplied repository digest verified locally |
| Host RAM |15.73GiB total/free0.40|15.73GiB total/free1.26GiB; user2.13GiB was another timestamp |
| CPU / disk |24cores/32threads, Dfree163.85GiB|24cores/32threads, Dfree163.86GiB |
| SQL connectivity |not tested|still deliberately deferred by scope; not a native Phase01/02 blocker|

Expected SQL digest: `sha256:aa8b3d8c1fcfbc2613c30c9f47df4cdb83cca7d1af3793809be23d9268dc8aff`.

## Provenance and session limits

Default sandbox audit [environment-20261222T201317088Z.json](evidence/environment-20261222T201317088Z.json) returned25PASS/0WARN/13BLOCKED/1FAIL: CIM, FNM and Docker config access were denied. Its Node smoke FAIL is failure to start a probe under sandbox permissions, not evidence that Node24 fails on the machine. Raw statuses are preserved, not edited to hide failures.

Per-call broader execution read daemon/image and ran scoped Node successfully without changing OS permissions/configuration. Default invocation still independently reports PS5.1/systemNode20; broader supplemental call reported PS7.7.1/systemNode20. Installing PS7 does not initialize FNM in every process. Use project-scoped fnm exec for future approved commands; preserve global default20 and systemNode. Active system npm was not independently established in the default sandbox; npm11.21.3 is verified through target Node's npm.cmd.

User terminal evidence reports PS7.7.1/Node24/npm11.21.3/FNM1.39/DockerDesktop4.30.0. Independent earlier R1 executable metadata identified Desktop4.30.0.149282. Version evidence does not prove hardened isolation or security maintenance status.

## Functional checks and preservation

- SDK10.0.405 and ASP.NET runtime10.0.16 verified; SDK8.0.403 and existing runtimes preserved. net10 Web SDK smoke build/run passes0warnings/0errors without package sources/listener. This is not an application/EF build.
- Node24 computation/version assertion passes; Compose2.27.0-desktop.2 parser accepts temporary profile/network/volume/localhost/resource fixture; no Docker resources created.
- No listeners observed on3000,5100,5101,14333,18883,1883,9001. Snapshot only; startup must handle future bind conflict.
- Required5extension directories present; enabled/activation status not tested. Git2.42.0.windows.2.
- .node-version24.24.0/global.json10.0.405/latestPatch preserved. Existing malformed .gitignore retained pending approval. No app/package manifest/lockfile created. Branch docs/phase-00-blueprint; no commit/push.
- Supplemental Docker inventory:4existingcontainers exited,0running. No container/image/network/volume mutation was issued.

## Decisions

PS5.1 compatible scripts are accepted; PS7 optional. Native Next/ASP.NET/SQLite is preferred and does not require SQL/runner/MQTT in Phase01 or02. RAM below preferred4GiB free is WARN/resource risk, not an automatic implementation blocker; measure actual sequential native build/startup after approval. Docker VM memory is part of the host resource budget, not extra physical RAM.

BLOCKED1 is deliberately untested SQL connectivity. Labs remain disabled until their phase/approval/security tests. Older Desktop4.30/Engine26.1.1 requires maintenance/advisory/kernel/runtime review before arbitrary code runner; do not upgrade automatically.

App SQLite persistence, migrations, backups, offline full stack, HTTP interoperability, SQL permissions and runner isolation remain unimplemented/untested. Mermaid sources are unrendered; SVG XML checks alone do not establish visual/a11y correctness.

See [risk/blocker register](../requirements/risk-blocker-register.md), [review](../../phases/phase-00-r1-review.md) and [Phase01 proposal](phase01-scope-proposal.md). Recommendation CONDITIONAL GO does not authorize implementation.
