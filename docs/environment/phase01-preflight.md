# Phase 01 Preflight and Approval

User approval recorded 2026-12-23 Asia/Bangkok (exact receipt timestamp is not supplied). Scope: P01-01…03 only, project-local npm/NuGet/test/browser dependencies, .gitignore correction, local session/security configuration. No commit/push/Phase02/Docker resources/global changes.

- High finding **QG-R02**: security/a11y traceability deferred primary controls to Phase08. Documentation mapping is corrected; applicable loopback/session/Host/Origin/CSRF/validation/secrets controls must be implemented and tested now in Phase01. This is not downgraded or considered implemented by a document change. No unresolved Critical/High design prerequisite blocks foundation.
- Existing branch docs/phase-00-blueprint has no commits; all blueprint/user runtime files are uncommitted. Preserve them. No application source exists to overwrite. Existing .node-version/global.json preserved; .gitignore correction explicitly approved. Only approval/status documentation is updated in place.
- Verified via FNM scoped execution: Node24.24.0/npm11.21.3; dotnet10.0.405. No systemNode20 implementation commands.
- CPU24C/32T; freeRAM1908352KiB (~1.82GiB), D:175947104256bytes free; ports3000/5100 no listeners. Sequential builds/tests, no Docker services, no unrelated processes stopped. Resource failure remains a stop condition.
- Approved pairing: one-time code5min, opaque HttpOnly SameSiteStrict cookie, idle30min/absolute8h, CSRF on mutations, exact Host/Origin, loopback3000/5100. No broader authentication model/public exposure needed.
- Official registry compatibility review: Next16.5.3 supports Node>=20.9/React19; React/DOM19.3.1 compatible. eslint-config-next16.5.3 requires TypeScript<6.1; latest TS7 rejected, pin6.0.3. EF/provider/design/tool10.0.16 chosen over latest11. Node24 satisfies chosen test engines. Exact lockfiles and vulnerability checks required after install.
- Package sources: registry.npmjs.org and api.nuget.org. Licenses checked from official metadata; compatibility/security installation verification remains a mandatory gate. No broad/system-wide install is required.

Preflight decision: PASS for native Phase01. Existing scripts remain PS5.1 compatible. Continue implementation without repeating baseline approval.

Sources: [Next16 installation](https://nextjs.org/docs/app/getting-started/installation), [upgrade compatibility](https://nextjs.org/docs/app/guides/upgrading/version-16), [EF SQLite10.0.16](https://www.nuget.org/packages/Microsoft.EntityFrameworkCore.Sqlite/10.0.16). Registry metadata is reviewed again by installed lockfile/audit, not treated as a guarantee of zero vulnerabilities.

## Phase01 execution plan

1. P01-01 pin source-reviewed compatible stack and scaffold native web/API inward projects; write behavior/security tests before implementation.
2. P01-02 implement minimal SQLite profiles/settings, explicit safe migrations and persistent theme, foreign-key/index/restart tests.
3. P01-03 deliver Thai responsive shell, shadcn-style shared components, themes, honest empty/planned states, fixed API proxy, local pairing/session/Origin/CSRF/Host controls and native lifecycle scripts.
4. Verify frontend/backend separately and sequentially; actual loopback startup, security negative paths, restart persistence, mobile/desktop/theme/keyboard screenshots; update traceability and report only observed evidence.

Ownership: backend specialist owns src/tests-backend/solution/NuGet/backend-format config. Primary owns apps/web/scripts/docs/status. No concurrent heavy builds; frontend installation and backend restoration serialized. No Phase02/Docker/commit/push.
