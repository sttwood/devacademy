# AGENTS.md

Fullstack web work. Keep this file under 200 lines. Detailed rules live in `rules/`.

## Communication and authorization
- Reply in Thai when the user writes Thai; this project uses Thai explanations and English code, identifiers, comments, filenames, and commits.
- Keep reports concise and phone-friendly. Use the report format below.
- Proceed with reversible work within the approved phase. Ask before destructive or difficult-to-reverse actions.
- Phase01 P01-01…03 is conditionally approved on2026-12-23 after preflight. Do not startPhase02 or commit/push/merge/publish without explicit approval.
- Read `CLAUDE.local.md` first. If missing, detect stack, package manager, commands, and reference files without reading `.env*`; create this local-only file before implementation.
- Use only the package manager and commands recorded there. Never invent package scripts.
- The Master Prompt and Final Environment Context in `docs/requirements/` are the product/runtime source of truth; `docs/requirements/phase00-r1-context.md` supersedes older environment decision policy. Keep user-terminal and independent tool-session evidence separate.

## Workflow
1. Explore relevant code and the 2–3 closest existing files and documented references before changing anything. In Phase 00 there is no application code to imitate.
2. State a brief plan before a change touching 3+ files.
3. For logic and bugs, write a failing behavior test first; reproduce bugs before fixing them.
4. Implement small changes with one concern per commit. No unrelated refactoring.
5. Run applicable format, lint, typecheck, tests, and build/E2E checks. If scripts do not exist, report unavailable checks; do not claim success.
6. Read the whole diff skeptically and check the actual code path, dead code, logs, TODOs, and hidden assumptions.
- Requirements, tasks, acceptance criteria, and evidence must remain traceable.
- All implementation tasks require approved requirement IDs. A documented design is not an implemented feature.
- When stuck or context grows long, summarize current state and next steps and hand off cleanly.
- Agents must have exclusive file ownership; coordinate before editing another agent's files.
- Logical responsibilities and review ownership are in `docs/governance/roles.md`.

## Existing conventions first
- Follow existing file placement, structure, naming, imports, errors, data fetching, state, logging, and tests.
- Reuse existing helpers/components/types. Do not add a library or second pattern for an existing capability.
- Respect formatter, linter, tsconfig, and repository commit conventions. Do not relax checks for new code.
- Report discovered flaws. Do not reproduce them or silently fix unrelated code.
- Preserve existing user files. Existing `.node-version` and `global.json` already match the target.
- The malformed existing `.gitignore` is a documented issue; its correction needs user approval.

## Clean code and architecture
- Use intent-revealing names, small single-purpose functions, early returns, and named constants.
- Comments explain why. Remove dead and commented-out code.
- Prefer clarity. Add abstractions only after repeated real use.
- No `any`, non-null `!`, or `@ts-ignore` without a one-line reason.
- Handle errors explicitly. Never silently swallow them.
- Dependencies point inward: UI/HTTP → application use cases → domain.
- Domain imports no framework, DB, or HTTP code. Handlers parse/validate, invoke a use case, and map results.
- Business rules belong in domain/services; data access uses a repository or dedicated data-access module.
- Organize by feature unless an established repository convention differs.
- Validate HTTP input, configuration, content, and external responses with schemas.
- Prefer a modular monolith over distributed infrastructure for this single-user application.

## Runtime and learning boundaries
- Windows x64 is primary. Target SDK 10.0.405/net10.0/ASP.NET Core 10/EF Core 10 and Node 24.24.0/Next.js 16/TypeScript strict.
- Windows PowerShell 5.1 is acceptable for compatible scripts; PowerShell 7 is optional. Low free RAM is a measured resource risk, not an automatic Phase 01 blocker. Prefer native web/API/SQLite; SQL/runner/MQTT stay disabled until their approved phases.
- Preserve installed SDKs/runtimes, FNM default Node 20.12.0, and system Node.
- No automatic global installs, PowerShell profile edits, global PATH edits, or unrelated environment changes.
- SQLite stores application data; SQL Server 2022 Developer is a separate optional practice lab.
- All default network listeners bind to localhost. No public exposure by default.
- No mandatory cloud, paid AI, telemetry, source upload, or confidential company/customer data.
- Use synthetic data only. Never connect to real industrial equipment.
- Never execute learner code inside the API process. Runner is separate, constrained, disposable, and fail-closed.
- No API/browser Docker socket. No browser-supplied images, paths, container arguments, or shell commands.
- Containers are not a hardened multi-tenant sandbox. Label simulation, manual verification, and unsupported execution honestly.
- Do not claim local ABAP execution without an authorized working runtime.
- No fake execution, fake progress, fake charts, or nonfunctional controls.
- No mastery from opening lessons. Track independent evidence, hints, and solution use separately.
- FactoryPulse MES is a separate learner-built portfolio; do not implement it automatically.
- Phase 00 creates documentation, diagrams, audit scripts, and their tests only. No app scaffold, dependencies, containers, image pulls, migrations, or infrastructure/auth configuration.

## Security, performance, testing
- Follow `rules/security.md`, `rules/performance.md`, and `rules/testing.md`.
- Treat input as hostile; validate on the server and enforce authentication/authorization on every protected object.
- Parameterized queries/ORM only. Do not build SQL, shell commands, or HTML from input strings.
- Secrets come from environment/runtime secret stores. Never read or print `.env*`, hardcode secrets, or log tokens/passwords/personal data.
- Review necessity, size, maintenance, compatibility, and security before adding dependencies.
- Measure before optimizing. Avoid N+1, paginate lists, and index filters/joins.
- Test behavior with deterministic fixtures; no real network/clock/shared state in unit tests.
- Bugs require regression tests. Never weaken/delete tests to make a change pass.
- Separate real machine audit smoke tests from deterministic unit tests.
- Record skipped, unavailable, and blocked checks with their reasons.

## Git and safety
- Work on a feature branch. Never commit directly to `main` or `master`.
- Conventional Commits, imperative subject under 72 characters; follow an existing stronger convention.
- Commit locally only if needed. Never push, open a PR, force-push, or skip hooks.
- Stage explicit file paths. Never `git add -A`.
- Never stage/commit `CLAUDE.local.md`, `.Codex/`, `.codex/`, or Codex setup files.
- Keep databases, backups, secrets, learner submissions, and personal data out of Git.
- Never fix Git ownership by modifying global `safe.directory`; use a per-command repository-specific override when authorized.
- Ask before out-of-scope deletion, `rm -rf`, non-local migrations, drop/truncate, CI/CD/auth/payment/infrastructure changes, major dependencies/upgrades, or any shared/production push/deploy/publish action.
- Never delete, prune, stop, or modify unrelated Docker resources.
- Audit cleanup may remove only its own uniquely created temporary directory after verifying its absolute path is inside this repository's dedicated audit directory.

## Report format
```text
✅ Done: <one line outcome>
Changed: <files or areas, max 5 bullets>
Checks: <actual results; state unavailable or blocked checks>
Risks / decisions: <only when relevant>
Next: <one next step, or nothing>
```
