# MASTER PROMPT — DevAcademy Personal Learning Platform

## 1. Project Mission

Build a complete, functional, local-first Personal Software Engineering Learning and Career Development Web Application named **DevAcademy**.

This is not a landing page, static documentation website, UI-only prototype, or conventional reading-based LMS.

The application must provide a practical learning environment where I can rebuild my software engineering fundamentals, write and execute real code, solve realistic business problems, investigate bugs, practice database engineering, design systems, complete assessments, and prepare for technical interviews.

The primary career target is Manufacturing Software Engineer, Software Design Engineer, IT Application Developer, and Application Development Officer positions at Delta Electronics and other industrial companies.

Do not represent this application as an official Delta training platform.

---

## 2. Learner Profile

- Approximately 3.5 years of professional software development experience.
- Existing experience with React, Next.js, JavaScript, TypeScript, Flutter, Node.js, and Golang.
- Frontend-focused software engineer.
- Backend, database, computer science, and independent problem-solving fundamentals require improvement.
- Frequently uses AI-assisted development tools.
- Wants to become capable of writing, debugging, reviewing, and explaining code independently.
- Works full-time from 08:00 to 18:00.
- Can study approximately 10 hours per week.
- Uses Windows PC, MacBook, VS Code, Git, and Codex.

Do not assume mastery based on years of experience.

Teach from first principles.

---

## 3. Core Learning Philosophy

Follow these mandatory principles:

- Practice-first.
- Fundamental-first.
- Project-based learning.
- Mastery-based progression.
- Real-world problem-solving.
- Security-first.
- Performance-first.
- Local-first.
- Offline-capable.
- AI-independent.
- Career-oriented.

Allocate learning activities approximately as follows:

- 15% theory.
- 35% hands-on coding.
- 20% debugging and problem-solving.
- 20% real-world workshops.
- 10% assessments and interview preparation.

The application must prioritize actual skill development over lesson completion percentages.

Never mark a learner as proficient solely because they opened or read a lesson.

---

## 4. Target Technology Stack

### Frontend

- Next.js App Router.
- React.
- TypeScript with strict mode.
- Tailwind CSS.
- Shadcn UI.
- TanStack Query.
- Zustand only where global client state is necessary.
- React Hook Form.
- Zod.
- Monaco Editor.
- Mermaid.
- React Flow.
- Apache ECharts.
- Accessible and responsive components.

### Backend

- C#.
- .NET 10 LTS.
- ASP.NET Core Web API.
- Entity Framework Core.
- ASP.NET Core Dependency Injection.
- ASP.NET Core Identity or an appropriate local authentication mechanism.
- OpenAPI.
- SignalR where necessary.
- BackgroundService.
- Structured logging.

### Local persistence

- SQLite as the primary application database.
- Microsoft SQL Server Developer Edition as the dedicated SQL learning database.
- EF Core migrations.
- Local file storage.
- Markdown and structured JSON for curriculum content.
- Import/export and backup/restore support.

Do not require PostgreSQL, Firebase, Supabase, MongoDB Atlas, cloud databases, paid AI APIs, or external SaaS services.

### Infrastructure

- Docker Compose.
- Native local development mode.
- PowerShell bootstrap scripts.
- Bash bootstrap scripts.
- Environment configuration.
- Health checks.
- Cross-platform setup documentation.

### Testing

- xUnit.
- ASP.NET Core integration tests.
- Vitest.
- React Testing Library.
- Playwright.
- Security regression tests.

Use stable, mutually compatible dependency versions. Pin dependencies and document the selected versions.

---

## 5. Local-first Architecture

Separate the following components:

1. Learning Web Application.
2. Learning Management API.
3. SQLite application database.
4. SQL Server practice environment.
5. Isolated code execution service.
6. Curriculum content repository.
7. Local workshop workspace.
8. Backup and restore subsystem.

The application must run locally without requiring internet access after dependencies, content, and required runtime images have been installed.

External documentation links may require internet access.

Default services must bind to localhost.

Do not expose the application or execution services to the public internet by default.

Do not store learning progress only in browser localStorage.

Use SQLite for persistent application data.

The SQL Server lab must be isolated from application data.

Use disposable or resettable datasets for database exercises.

Provide a fallback SQL learning mode when SQL Server is unavailable, but clearly distinguish simulated exercises from actual SQL Server execution.

Support Windows as the primary development environment.

Document macOS and Apple Silicon limitations honestly.

---

## 6. Curriculum Architecture

Create a structured 90-day core curriculum with an optional advanced learning track.

Day 00 is a diagnostic assessment outside the 90-day learning schedule.

The 90-day schedule must be adjustable according to available study time and actual mastery.

Do not unlock advanced modules solely based on calendar dates.

### Module 01 — Computer Science Fundamentals

- Programming logic.
- Pseudocode and flowcharts.
- Binary and hexadecimal.
- CPU and memory concepts.
- Stack and heap.
- Value and reference semantics.
- Data structures.
- Arrays, lists, maps, sets.
- Stack and queue.
- Trees and graphs.
- Searching and sorting.
- Recursion.
- Big O time and space complexity.
- Operating system fundamentals.
- Process, thread, and task.
- Networking fundamentals.

### Module 02 — C# Programming Fundamentals

- Variables and data types.
- Nullable types.
- Operators.
- Conditions.
- Loops.
- Methods.
- Parameters.
- Collections.
- String manipulation.
- Exception handling.
- File I/O.
- Date and time.
- Debugging.
- Pattern matching.
- Records and structs.
- Generics.

### Module 03 — Object-Oriented Programming

- Class and object.
- Constructor.
- Encapsulation.
- Inheritance.
- Polymorphism.
- Abstraction.
- Interface.
- Abstract class.
- Composition.
- SOLID.
- Dependency injection.
- Design patterns.
- LINQ.
- Delegates and events.
- Async/await.
- Task cancellation.
- Garbage collection.
- IDisposable.

### Module 04 — SQL Server and Database Engineering

- Relational databases.
- Primary and foreign keys.
- Constraints.
- Database normalization.
- ER diagrams.
- SELECT, INSERT, UPDATE, DELETE.
- JOIN.
- GROUP BY and HAVING.
- Subqueries.
- CTE.
- Window functions.
- Views.
- Stored procedures.
- Triggers.
- Indexes.
- Execution plans.
- Query optimization.
- ACID.
- Transactions.
- Isolation levels.
- Locking and deadlocks.
- Optimistic concurrency.
- Backup and restore.
- SQL injection prevention.

### Module 05 — ASP.NET Core Backend Engineering

- HTTP and HTTPS.
- DNS, TCP/IP, TLS.
- REST API.
- Request and response lifecycle.
- Headers and cookies.
- Routing.
- Middleware.
- Controllers.
- Model binding.
- DTO.
- Validation.
- Dependency injection lifetimes.
- Configuration.
- Environment management.
- Error handling.
- ProblemDetails.
- Service and repository responsibilities.
- Entity Framework Core.
- ADO.NET fundamentals.
- Dapper fundamentals.
- Authentication.
- Authorization.
- RBAC.
- Pagination.
- Caching.
- Background services.
- SignalR.
- Idempotency.
- Concurrency.
- Logging.
- API documentation.

### Module 06 — Frontend Engineering Fundamentals

- HTML semantics.
- CSS box model.
- Flexbox and Grid.
- Responsive design.
- Accessibility.
- JavaScript runtime.
- Scope and closure.
- Hoisting.
- Prototype.
- Event loop.
- Promise and async/await.
- Browser rendering.
- DOM.
- Network requests.
- Browser storage.
- TypeScript type system.
- Generics.
- React rendering.
- React hooks.
- State management.
- Server state.
- Next.js rendering strategies.
- Server and client components.
- Caching.
- Performance profiling.
- Error handling.
- Form validation.
- Frontend security.

### Module 07 — Software Architecture and Engineering

- Separation of concerns.
- Clean code.
- SOLID.
- Layered architecture.
- Modular monolith.
- Clean architecture principles.
- Design patterns.
- Domain modeling.
- State machines.
- API design.
- Database design.
- System design.
- Sequence diagrams.
- Dependency management.
- Git workflow.
- Code review.
- Refactoring.
- Technical debt.
- Documentation.
- Architecture Decision Records.

### Module 08 — Security, Testing and DevOps

- OWASP risks.
- XSS.
- CSRF.
- SQL injection.
- Broken access control.
- IDOR.
- Authentication security.
- Password hashing.
- Session and token security.
- Secrets management.
- Input validation.
- Rate limiting.
- Secure logging.
- Unit testing.
- Integration testing.
- E2E testing.
- Test-driven development.
- Regression testing.
- Docker.
- Docker Compose.
- CI/CD.
- Environment separation.
- Monitoring.
- Incident investigation.

### Module 09 — Manufacturing IT

- Manufacturing processes.
- Electronics production.
- SMT, reflow, AOI, ICT, FCT.
- Production line.
- Work order.
- Production planning.
- BOM.
- Routing.
- Shift management.
- Inventory.
- Lot and serial numbers.
- Traceability.
- OEE.
- Availability.
- Performance.
- Quality.
- Cycle time.
- Takt time.
- Throughput.
- Yield.
- FPY.
- Defect and scrap.
- Downtime.
- MTBF and MTTR.
- Preventive maintenance.
- MES.
- ERP.
- SCADA.
- HMI.
- PLC.
- Industrial IoT.
- ISA-95 concepts.
- Lean manufacturing.
- Kaizen.
- Root cause analysis.
- 5 Whys.
- Fishbone diagram.

### Module 10 — SAP ERP and ABAP

- SAP ecosystem.
- ERP business processes.
- SAP PP.
- SAP MM.
- SAP SD.
- SAP FI/CO.
- SAP QM.
- SAP PM.
- ABAP syntax.
- Internal tables.
- Open SQL.
- Data Dictionary.
- Reports.
- ABAP Objects.
- BAPI concepts.
- ERP integration patterns.

Do not claim to execute ABAP locally unless an authorized, functional ABAP runtime is configured.

Use clearly labeled simulations and code-reading exercises when actual execution is unavailable.

### Module 11 — Industrial IoT and Real-time Systems

- Sensors and telemetry.
- MQTT.
- Publish and subscribe.
- QoS.
- Message duplication.
- Message ordering.
- Device connectivity.
- Offline detection.
- SignalR.
- WebSocket.
- OPC UA concepts.
- Modbus TCP concepts.
- IT/OT separation.
- Time-series data.
- Real-time dashboards.
- Synthetic machine simulation.

Never connect to or control real industrial equipment.

### Module 12 — Career Preparation

- Technical interview.
- Live coding.
- SQL interview.
- C# interview.
- Frontend interview.
- Backend interview.
- System design interview.
- Debugging interview.
- Behavioral interview.
- STAR method.
- English communication.
- Resume preparation.
- Portfolio presentation.
- Job requirement mapping.

### Optional advanced tracks

- VB.NET legacy code maintenance.
- PHP legacy application maintenance.
- Python automation.
- C/C++ and embedded fundamentals.
- Razor Pages.
- ASP.NET MVC.
- Blazor.
- Power BI.
- Advanced SAP ABAP.
- Advanced system design.
- Advanced industrial integration.

Prioritize C#, SQL Server, ASP.NET Core, software fundamentals, and manufacturing knowledge.

Do not attempt to teach every optional technology to an advanced level within 90 days.

---

## 7. Lesson Content Requirements

Every lesson must include:

1. Learning objectives.
2. Prerequisites.
3. Estimated study time.
4. Why this topic matters.
5. First-principles explanation.
6. Technical terminology.
7. Practical examples.
8. Interactive visualization where appropriate.
9. Common mistakes.
10. Hands-on coding exercises.
11. Debugging challenge.
12. Real-world business scenario.
13. Interview questions.
14. Assessment.
15. Acceptance criteria.
16. Reference links.
17. Review and revision recommendations.

Use Thai as the primary explanatory language.

Preserve English technical terminology.

Code, identifiers, API contracts, database schemas, and Git commit examples should use English.

Avoid generic filler content.

Do not create empty lesson pages or duplicate placeholder lessons.

Every published lesson must contain meaningful, technically accurate material.

Distinguish draft, reviewed, and published content.

---

## 8. Application Pages and Navigation

Create the following functional application sections.

### Learning Dashboard

- Today's lesson.
- Current learning module.
- Study schedule.
- Learning progress.
- Skill mastery.
- Recent exercise attempts.
- Knowledge gaps.
- Upcoming reviews.
- Portfolio milestones.
- Career readiness.
- Continue learning.

### Interactive Roadmap

- 90-day curriculum.
- Module dependencies.
- Skill tree.
- Prerequisite relationships.
- Locked and unlocked modules.
- Estimated study time.
- Progress visualization.
- Optional learning paths.
- Adjustable study schedule.

### Lesson Workspace

- Lesson navigation.
- Theory panel.
- Interactive examples.
- Monaco code editor.
- Exercise instructions.
- Test results.
- Terminal or execution output.
- Hint system.
- Personal notes.
- Bookmark.
- Completion criteria.

### Coding Lab

- Language selection.
- Starter code.
- Public test cases.
- Hidden test cases.
- Run code.
- Run tests.
- Execution output.
- Compilation errors.
- Runtime errors.
- Submission history.
- Reset exercise.
- Export source code.
- Open workshop in VS Code.

### SQL Playground

- Database schema explorer.
- Table browser.
- T-SQL editor.
- Execute query.
- Query results.
- Execution duration.
- Row count.
- Execution plan when supported.
- Dataset reset.
- SQL challenge mode.
- Transaction experiments.
- Index comparison.
- Query history.

### Debugging Lab

- Intentionally broken code.
- Reproduction steps.
- Expected behavior.
- Actual behavior.
- Error logs.
- Stack traces.
- Failed tests.
- Root cause submission.
- Fix verification.
- Regression tests.

### API Lab

- HTTP request builder.
- Method, URL, headers, and body.
- Response viewer.
- Status codes.
- Response duration.
- Authentication exercises.
- API validation exercises.
- REST API workshops.
- Request history.

### System Design Lab

- Interactive ERD.
- Flowchart.
- Sequence diagram.
- Architecture diagram.
- Component relationship editor.
- Mermaid source editor.
- System design challenges.
- Trade-off analysis.
- Architecture decision notes.

### Real-world Workshop Center

- Business requirements.
- User stories.
- Task tickets.
- Bug tickets.
- Acceptance criteria.
- Existing codebase.
- Reproduction steps.
- Implementation tasks.
- Code review checklist.
- Testing requirements.
- Delivery checklist.

### Assessment Center

- Diagnostic assessment.
- Module assessment.
- Coding examination.
- SQL examination.
- Debugging examination.
- Timed examination.
- No-hint examination.
- Result analysis.
- Retake assessment.

### Interview Simulator

- Technical interview.
- Live coding.
- SQL interview.
- System design interview.
- English interview.
- Behavioral interview.
- Question bank.
- Answer recording as text.
- Rubric-based self-assessment.
- Interview history.

### Knowledge Center

- Personal notes.
- Code snippets.
- Bookmarks.
- Flashcards.
- Spaced repetition.
- Mistake journal.
- Knowledge gaps.
- Reference library.
- Search across curriculum.

### Portfolio Tracker

- FactoryPulse MES milestones.
- Requirements.
- Architecture checklist.
- Database design checklist.
- Feature checklist.
- Security checklist.
- Testing checklist.
- Demo preparation.
- Documentation checklist.
- Portfolio readiness.

### Settings

- Theme.
- Language preferences.
- Study schedule.
- Learning targets.
- Local workspace configuration.
- Code runner status.
- SQL Server status.
- Backup.
- Restore.
- Import/export.
- Reset learning progress with confirmation.

---

## 9. Interactive Visualizers

Implement educational visualizers for concepts that benefit from visual interaction.

Required visualizers:

- Stack and heap.
- Value vs reference type.
- Array operations.
- Stack and queue.
- Hash map.
- Binary search.
- Sorting algorithms.
- Recursion call stack.
- Big O comparison.
- Object-oriented relationships.
- Dependency injection.
- Async/await.
- JavaScript event loop.
- HTTP request lifecycle.
- Authentication and authorization.
- SQL JOIN.
- Database normalization.
- Database transactions.
- Isolation levels.
- Deadlocks.
- Index lookup.
- React rendering.
- MQTT publish/subscribe.
- OEE calculation.
- Manufacturing production workflow.

Each visualizer must support meaningful interaction.

Where applicable, include:

- Play.
- Pause.
- Step forward.
- Step backward.
- Reset.
- Adjustable input.
- Adjustable speed.
- Current operation explanation.
- State inspection.

Do not implement decorative animations that do not teach the underlying concept.

---

## 10. Practical Code Execution

The Coding Lab must execute real code where supported.

Initial language priorities:

- C#.
- JavaScript.
- TypeScript.
- SQL Server T-SQL.

Optional language support:

- Python.
- PHP.
- VB.NET.

Separate code execution from the main application API.

Never execute arbitrary learner code directly inside the ASP.NET Core API process.

Use isolated, disposable execution environments.

Enforce:

- CPU limits.
- Memory limits.
- Execution timeout.
- Output size limits.
- Process limits.
- Restricted filesystem access.
- No access to application secrets.
- No access to the application database.
- Network disabled by default.
- Non-root execution where supported.
- No privileged containers.
- No host filesystem mounts containing sensitive data.
- No direct Docker socket access from the public-facing application API.

Use a narrowly scoped local runner service with a fixed execution contract.

Do not allow arbitrary container arguments, image names, host paths, or shell commands to be supplied by the browser.

Clean up execution environments after completion.

Document the limitations of local container isolation.

If a secure execution environment cannot be initialized, disable execution and display a clear error.

Never fake successful execution.

---

## 11. SQL Lab Security

Use a dedicated SQL Server practice environment.

Do not connect learner queries to the application SQLite database or any production database.

Use restricted SQL credentials.

Separate read-only and mutation exercises.

Allow destructive SQL only inside explicitly disposable practice databases.

Prevent access to unrelated databases and host-level operations.

Apply query timeouts and result limits.

Provide deterministic seed datasets.

Support database reset and transaction experiments.

Clearly label any simulated execution plan or SQL behavior.

---

## 12. Exercise Engine

Support these exercise types:

- Multiple choice.
- Multiple selection.
- True or false.
- Fill in the blank.
- Predict code output.
- Arrange code.
- Complete code.
- Write code from scratch.
- SQL query.
- API implementation.
- Debug existing code.
- Refactor code.
- Security vulnerability identification.
- Architecture design.
- Business logic implementation.
- Explain technical concepts.
- Real-world task tickets.

Each exercise must define:

- Unique ID.
- Module and lesson ID.
- Skill tags.
- Difficulty.
- Prerequisites.
- Starter code.
- Instructions.
- Expected behavior.
- Public test cases.
- Hidden test cases where applicable.
- Hint levels.
- Solution.
- Explanation.
- Acceptance criteria.
- Scoring rubric.
- Estimated completion time.

Solutions must not be shown before an attempt unless explicitly requested.

Record when hints or solutions are viewed.

Hidden tests and solutions must not be included in the normal exercise-loading response.

Since this is a local self-learning application, do not claim that assessments are tamper-proof.

---

## 13. Real-world Engineering Scenarios

Create realistic engineering tasks, not only algorithm puzzles.

### Frontend scenarios

- Race conditions when searching.
- Incorrect React effect dependencies.
- Unnecessary component rendering.
- Form validation defects.
- Incorrect state synchronization.
- Stale server state.
- Large table performance.
- API retry behavior.
- Authentication expiration.
- File upload validation.

### Backend scenarios

- Duplicate transaction records.
- Missing authorization.
- Invalid state transitions.
- Incorrect dependency injection lifetime.
- N+1 query.
- Missing database transaction.
- Incorrect async implementation.
- Concurrency conflicts.
- Memory or resource disposal issues.
- API timeout.
- Incorrect error handling.
- Insecure logging.
- Incorrect pagination.
- Idempotency failures.

### Database scenarios

- Incorrect JOIN results.
- Duplicate rows.
- Missing constraints.
- Slow queries.
- Missing indexes.
- Transaction rollback.
- Deadlocks.
- Isolation anomalies.
- Data migration defects.
- Incorrect report aggregation.

### Manufacturing scenarios

- Duplicate production records.
- Incorrect OEE calculation.
- Invalid work order status.
- Missing lot traceability.
- Machine offline detection.
- Incorrect shift aggregation.
- Quality inspection failures.
- Inventory mismatch.
- Downtime calculation errors.
- Duplicate MQTT telemetry.
- Out-of-order machine events.
- SAP integration failure simulation.

Each scenario must include:

- Business context.
- Existing implementation where applicable.
- Problem statement.
- Reproduction steps.
- Acceptance criteria.
- Test cases.
- Constraints.
- Expected engineering deliverables.

Require the learner to investigate, implement, test, and explain the solution.

Use synthetic data only.

---

## 14. Mastery and Assessment System

Track separately:

- Lesson completion.
- Knowledge comprehension.
- Practical coding ability.
- Debugging ability.
- Independent problem-solving.
- Test pass rate.
- Hint usage.
- Solution usage.
- Assessment results.
- Skill retention.
- Interview readiness.

Use mastery levels:

- Not started.
- Learning.
- Guided practice.
- Independent practice.
- Proficient.
- Review required.

Recommended module completion criteria:

- At least 80% knowledge assessment score.
- At least 80% required practical test score.
- Completion of mandatory debugging exercises.
- Completion of mandatory real-world workshop.
- Successful no-hint assessment.
- Ability to explain key implementation decisions.

Allow configurable thresholds.

Do not mark subjective architecture or explanation tasks as automatically correct without a defensible rubric.

Use self-assessment or manual review for subjective answers.

Career readiness scores must be labeled as personal preparation indicators, not official employer hiring scores.

---

## 15. Learning Modes

### Guided Mode

- Full explanations.
- Interactive examples.
- Progressive hints.
- Optional solution review.

### Practice Mode

- Exercise instructions.
- Starter code.
- Limited hints.
- Test feedback.

### Examination Mode

- Timed session.
- No hints.
- No solution reveal.
- Submission history.
- Score breakdown.

### Real-world Mode

- Business requirement.
- Existing project.
- Bug ticket or feature request.
- Minimal guidance.
- Acceptance criteria.
- Engineering deliverables.

### Revision Mode

- Weak topics.
- Previously failed exercises.
- Flashcards.
- Spaced repetition.
- Retake assessments.

---

## 16. FactoryPulse MES Portfolio Integration

FactoryPulse MES is a separate portfolio project.

Do not automatically implement the complete portfolio for me.

The learning application should provide a progressive portfolio curriculum.

### Portfolio technology stack

- C#.
- ASP.NET Core.
- SQL Server.
- Entity Framework Core.
- Next.js.
- React.
- TypeScript.
- SignalR.
- C# Worker Service.
- MQTT.
- Docker Compose.
- xUnit.
- Playwright.

### Portfolio milestones

1. Manufacturing domain analysis.
2. Requirements and user stories.
3. Architecture design.
4. Database schema.
5. Machine management.
6. Production line management.
7. Work order management.
8. Production recording.
9. Quality management.
10. OEE calculation.
11. Authentication and RBAC.
12. Audit logging.
13. Real-time monitoring.
14. Machine simulator.
15. Testing.
16. Security review.
17. Deployment.
18. Portfolio documentation.
19. Demo presentation.
20. Technical interview preparation.

Each milestone must include:

- Required knowledge.
- Prerequisite lessons.
- Implementation requirements.
- Acceptance criteria.
- Test cases.
- Security considerations.
- Performance considerations.
- Suggested references.
- Self-review questions.

Generate starter exercises and scaffolding where necessary, but do not provide complete milestone implementations by default.

The learner must write and understand the core business logic.

---

## 17. Database and Persistence

Design a normalized SQLite application schema covering:

- Learner profiles.
- Curriculum versions.
- Modules.
- Lessons.
- Skills.
- Prerequisites.
- Exercises.
- Test definitions.
- Exercise attempts.
- Test results.
- Assessment sessions.
- Assessment answers.
- Skill mastery.
- Learning progress.
- Study sessions.
- Learning schedules.
- Notes.
- Bookmarks.
- Flashcards.
- Review schedules.
- Knowledge gaps.
- Mistake journal.
- Interview sessions.
- Portfolio milestones.
- User settings.
- Content publication status.

Use foreign keys and appropriate indexes.

Support migrations.

Keep curriculum source content version-controlled.

Ensure curriculum updates do not silently erase historical progress.

Provide backup and restore with schema version validation.

Export progress and notes as JSON and Markdown.

Use safe, consistent SQLite backup mechanisms.

---

## 18. UI/UX Design Requirements

Create a premium developer-focused educational application.

Design inspiration:

- Microsoft Learn.
- freeCodeCamp.
- LeetCode.
- roadmap.sh.
- VS Code.
- Linear.
- Modern developer dashboards.

Do not copy proprietary branding or layouts directly.

Visual style:

- Professional.
- Modern.
- Minimal.
- Developer-oriented.
- Information-dense where appropriate.
- Comfortable for long learning sessions.
- Light and dark themes.
- Consistent typography.
- Consistent spacing.
- Clear visual hierarchy.
- Accessible color contrast.

Desktop-first with responsive tablet and mobile layouts.

Optimize coding workspaces for desktop.

Use a persistent navigation sidebar.

Support collapsible panels and resizable coding workspace sections.

Provide command palette and global search.

Every page must include appropriate:

- Loading state.
- Empty state.
- Error state.
- Success feedback.
- Disabled state.
- Confirmation dialogs.
- Keyboard accessibility.

All visible controls must be functional.

Do not use fake buttons, fake charts, hardcoded progress, or nonfunctional navigation.

Use seeded demo data only when clearly labeled.

---

## 19. Security and Privacy Requirements

- Localhost binding by default.
- Secure input validation.
- Parameterized database queries.
- No hardcoded secrets.
- No confidential employer or customer data.
- No external telemetry by default.
- No automatic source code upload.
- No external AI dependency.
- Restricted code execution.
- Restricted SQL execution.
- Safe file access.
- Path traversal prevention.
- XSS prevention.
- Safe Markdown rendering.
- Sanitize or restrict untrusted content.
- CSRF protection where applicable.
- Secure session management where applicable.
- Dependency vulnerability review.
- Security regression tests.

If local authentication is optional, document the single-user threat model and prohibit public exposure without proper authentication.

---

## 20. Project Structure

Create a maintainable repository with the following structure:

```text
devacademy/
├── AGENTS.md
├── README.md
├── REQUIREMENTS.md
├── ROADMAP.md
├── ARCHITECTURE.md
├── CURRICULUM.md
├── SECURITY.md
├── CHANGELOG.md
├── apps/
│   └── web/
├── src/
│   ├── DevAcademy.Api/
│   ├── DevAcademy.Application/
│   ├── DevAcademy.Domain/
│   ├── DevAcademy.Infrastructure/
│   └── DevAcademy.Runner/
├── content/
│   ├── curriculum/
│   ├── modules/
│   ├── lessons/
│   ├── exercises/
│   ├── assessments/
│   ├── interview/
│   ├── references/
│   └── visualizers/
├── labs/
│   ├── csharp/
│   ├── javascript/
│   ├── typescript/
│   ├── sql-server/
│   ├── backend/
│   ├── frontend/
│   ├── debugging/
│   ├── security/
│   ├── manufacturing/
│   └── sap-abap/
├── workshops/
│   ├── real-world/
│   ├── mini-projects/
│   └── factorypulse-mes/
├── workspace/
│   └── learner-submissions/
├── database/
│   ├── migrations/
│   ├── seeds/
│   └── practice-datasets/
├── infrastructure/
│   ├── docker/
│   ├── runner/
│   └── sql-server/
├── scripts/
│   ├── bootstrap.ps1
│   ├── bootstrap.sh
│   ├── backup.ps1
│   └── backup.sh
├── tests/
│   ├── unit/
│   ├── integration/
│   ├── e2e/
│   ├── security/
│   └── content-validation/
├── docs/
│   ├── requirements/
│   ├── architecture/
│   ├── database/
│   ├── api/
│   ├── security/
│   ├── testing/
│   ├── user-guide/
│   └── adr/
├── assets/
│   ├── diagrams/
│   ├── erd/
│   ├── flows/
│   ├── journeys/
│   ├── wireframes/
│   └── screenshots/
├── prompts/
├── phases/
├── checklists/
├── logs/
├── data/
├── backups/
├── docker-compose.yml
├── .env.example
└── .gitignore
```

Adjust the structure only when technically necessary.

Document structural decisions.

Keep runtime databases, backups, secrets, and learner-specific data out of Git.

---

## 21. Codex Agent Workflow

Define repository instructions in AGENTS.md.

Create documented task responsibilities for:

- Product Owner.
- Curriculum Architect.
- Software Engineering Instructor.
- UI/UX Designer.
- Frontend Engineer.
- Backend Engineer.
- Database Engineer.
- Code Runner Engineer.
- Security Engineer.
- QA Engineer.
- DevOps Engineer.
- Technical Reviewer.

These are logical responsibilities, not assumptions that separate autonomous agents are available.

Use actual subagents only if supported by the environment.

Prevent concurrent agents from modifying the same files without coordination.

All tasks must reference approved requirements.

Do not introduce unapproved scope changes.

Maintain:

- Requirement traceability.
- Task IDs.
- Implementation status.
- Acceptance criteria.
- Test evidence.
- Architecture decisions.
- Known issues.
- Progress logs.

---

## 22. Implementation Roadmap

### Phase 00 — Discovery and Blueprint

- Inspect the current workspace.
- Identify installed tools and runtime versions.
- Confirm Windows and macOS compatibility.
- Define requirements.
- Define architecture.
- Define data model.
- Define user journeys.
- Define curriculum schema.
- Define security threat model.
- Define implementation phases.
- Define acceptance criteria.

### Phase 01 — Foundation

- Initialize repository.
- Initialize frontend.
- Initialize ASP.NET Core API.
- Configure SQLite.
- Configure EF Core.
- Configure migrations.
- Create application shell.
- Create navigation.
- Create design system.
- Configure logging.
- Configure testing.
- Configure local bootstrap scripts.

### Phase 02 — Learning Management MVP

- Curriculum.
- Roadmap.
- Lessons.
- Progress persistence.
- Notes.
- Bookmarks.
- Study schedule.
- Diagnostic assessment.
- Learning dashboard.

### Phase 03 — Practical Learning Engine

- Monaco Editor.
- Exercise engine.
- C# runner.
- JavaScript runner.
- TypeScript runner.
- Test execution.
- Submission history.
- Progressive hints.
- Debugging lab.

### Phase 04 — SQL and Backend Labs

- SQL Server practice environment.
- Dataset management.
- SQL editor.
- Query execution.
- Transaction workshops.
- Backend workshop scaffolding.
- API Lab.
- VS Code workspace integration.

### Phase 05 — Interactive Learning

- Algorithm visualizers.
- Memory visualizers.
- OOP visualizers.
- Event loop visualizer.
- SQL visualizers.
- Architecture editor.
- Manufacturing visualizers.

### Phase 06 — Curriculum Content

- Complete Day 00 diagnostic.
- Complete the first learning week.
- Validate all exercises.
- Publish C# fundamentals.
- Publish SQL Server fundamentals.
- Publish ASP.NET Core fundamentals.
- Publish remaining modules incrementally.
- Add real-world workshops.
- Add references and interview questions.

Do not generate the entire curriculum as shallow placeholder content.

Prioritize complete, reviewed learning modules over content quantity.

### Phase 07 — Career and Portfolio

- Interview simulator.
- Career readiness.
- Knowledge gaps.
- Spaced repetition.
- FactoryPulse MES tracker.
- Portfolio milestone workshops.
- English interview preparation.

### Phase 08 — Production Readiness

- Security review.
- Performance review.
- Accessibility review.
- Backup and restore.
- Integration tests.
- E2E tests.
- Content validation.
- Cross-platform setup documentation.
- Final user guide.

---

## 23. Testing and Quality Gates

Every implementation phase must pass applicable checks:

- Build.
- Lint.
- Type checking.
- Unit tests.
- Integration tests.
- E2E tests.
- Security tests.
- Content schema validation.
- Database migration validation.
- Manual acceptance criteria.

Critical user journeys:

1. Start the application locally.
2. Complete diagnostic assessment.
3. Open the first lesson.
4. Write and execute C# code.
5. View real compilation errors.
6. Submit an exercise.
7. View test results.
8. Save learning progress.
9. Restart the application.
10. Verify progress persists.
11. Execute a SQL Server exercise.
12. Reset practice data.
13. Complete a debugging challenge.
14. Complete an assessment.
15. Review knowledge gaps.
16. Export notes and progress.
17. Backup and restore application data.

Never claim tests passed unless they were actually executed successfully.

Record skipped tests and blockers.

---

## 24. Definition of Done

The application is considered complete only when:

- It runs locally using documented commands.
- SQLite persists learning progress.
- SQL Server exercises execute against a real isolated practice database when configured.
- Coding exercises execute actual code.
- Execution is isolated from the application API.
- Lessons contain meaningful educational content.
- Exercises contain verifiable acceptance criteria.
- Assessments track practical ability.
- The learner can practice without an AI API.
- The application supports offline learning after initial setup.
- Core navigation and controls work.
- Backup and restore work.
- Security boundaries are documented and tested.
- Core user journeys pass.
- FactoryPulse MES has a progressive learning roadmap.
- The repository contains complete setup documentation.
- Known limitations are documented honestly.

---

## 25. Initial Execution Instructions

Start with Phase 00 only.

First inspect the current repository and available development tools.

Do not overwrite existing work.

Produce:

1. Requirement specification.
2. Requirement traceability matrix.
3. System architecture.
4. Database ER diagram.
5. User journey.
6. Application sitemap.
7. Curriculum content schema.
8. Code execution threat model.
9. Local database strategy.
10. UI/UX design specification.
11. Implementation roadmap.
12. Task breakdown.
13. Acceptance criteria.
14. Testing strategy.
15. Bootstrap plan.

Save these documents in the appropriate repository directories.

Create Mermaid source diagrams and export visual assets where supported.

Identify missing dependencies, environment limitations, and unresolved technical decisions.

Do not generate the entire application in one uncontrolled implementation pass.

Do not automatically proceed to Phase 01.

Present the Phase 00 deliverables, decisions, risks, and blockers for my approval.

After approval, implement the application phase by phase.

Use Thai for explanations and English for source code and technical identifiers.

The final objective is a fully functional personal learning application that helps me become a stronger independent software engineer through practical experience, not merely a visually attractive educational website.