# DEVACADEMY — FINAL ENVIRONMENT CONTEXT

Use the original DevAcademy Master Prompt as the primary source of truth.

This document supersedes all previous environment audit information.

## 1. Verified Development Environment

### Operating System
- Windows x64.
- PowerShell 7 (pwsh).
- Visual Studio Code.
- Codex extension.

### .NET
Installed SDKs:
- .NET SDK 8.0.403.
- .NET SDK 10.0.405.

Target SDK:
- .NET 10 LTS.
- SDK version: 10.0.405.
- Target framework: net10.0.
- ASP.NET Core 10.
- Entity Framework Core 10.

Preserve all existing SDKs and runtimes.

Verify ASP.NET Core 10 runtime availability and perform a compilation smoke test.

### Node.js
Node version manager:
- FNM installed and operational.

Installed Node.js versions:
- Node.js 20.12.0 — default for existing project compatibility.
- Node.js 24.24.0 — DevAcademy target version.
- Existing system Node.js installation remains available.

FNM-managed Node.js is prioritized in the current PowerShell PATH.

Target DevAcademy configuration:
- Node.js 24.24.0.
- Project-level .node-version.
- Compatible npm version.
- Next.js 16.
- React.
- TypeScript strict mode.

Do not change the global default Node.js version.
Do not uninstall the existing system Node.js installation.

### Docker
- Docker Engine: 26.1.1.
- Docker Compose: v2.27.0-desktop.2.
- Docker platform: linux/x86_64.
- Docker Engine is operational.

Existing unrelated containers and images include PostgreSQL, MongoDB, and other personal projects.

Never delete, prune, stop, or modify unrelated Docker resources.

### SQL Server
Downloaded image:
`mcr.microsoft.com/mssql/server:2022-latest`

Image ID: `99b1966006c4`

Image digest: `sha256:aa8b3d8c1fcfbc2613c30c9f47df4cdb83cca7d1af3793809be23d9268dc8aff`

Image size: 1.68 GB

The SQL Server image is available locally.
The SQL Server container has not been created.
Database connectivity has not yet been verified.

Target configuration:
- SQL Server 2022 Developer Edition.
- Docker Compose managed.
- Dedicated DevAcademy network.
- Dedicated persistent volume.
- Localhost binding: 127.0.0.1:14333.
- Restricted SQL credentials for learning exercises.
- Disposable or resettable practice databases.
- No production or company data.

Use SQLite as the primary DevAcademy application database.
Do not use SQL Server as the primary learning management database.

### VS Code Extensions
Verified installed:
- ms-dotnettools.csdevkit
- ms-dotnettools.csharp
- ms-dotnettools.vscode-dotnet-runtime
- ms-mssql.mssql
- ms-mssql.sql-bindings-vscode

Do not reinstall these extensions unnecessarily.

### Git
- Git version: 2.42.0.windows.2.

## 2. Project-level Runtime Configuration

Expected .node-version: `24.24.0`

Expected global.json:
- SDK version: 10.0.405.
- Roll-forward policy: latestPatch.

Inspect existing configuration files before modifying them.
Preserve user-created files unless changes are necessary and approved.

## 3. Environment Constraints

- Local-first.
- Offline-capable after initial setup.
- Single-user personal learning platform.
- No mandatory cloud services.
- No mandatory paid AI APIs.
- No external telemetry by default.
- No confidential employer or customer data.
- No automatic global software installation.
- No modification of PowerShell profiles.
- No modification of global PATH.
- No modification of existing development environments.
- No unrelated Docker resource cleanup.
- No public network exposure by default.

## 4. Pending Environment Verification

Verify:
- .NET 10 compilation.
- ASP.NET Core 10 runtime.
- Node.js 24 runtime.
- Available CPU.
- Available RAM.
- Available disk space.
- Docker resource allocation.
- Required port availability.
- Existing repository configuration.
- Docker Compose compatibility.

Do not assume that an installed runtime or downloaded image has passed its functional smoke test.

## 5. Infrastructure Implementation Boundaries

Do not create or start the SQL Server container during Phase 00.
Do not initialize the full application during Phase 00.
Do not download additional runtime images unless approved.

Plan optional Docker Compose profiles for:
- SQL Server Lab.
- Isolated Code Runner.
- MQTT and Industrial IoT Lab.

Keep the early learning platform lightweight.
Document all pending environment requirements and compatibility limitations.
Proceed with Phase 00 only.
