# Big Bang .NET Framework → .NET 10.0 Upgrade

## Overview

Migrate `Aims.Core` and `Aims.Tests` from .NET Framework 4.8 to SDK-style `net10.0` with package updates and compilation fixes in a single atomic operation (Big Bang Strategy).

**Progress**: 2/4 tasks complete (50%) ![50%](https://progress-bar.xyz/50)

## Tasks

### [✓] TASK-001: Verify prerequisites (SDK, `global.json`) *(Completed: 2026-01-04 10:33)*
**References**: Plan §3.2 Phase 0, Plan §4 Project-by-Project Migration Plans

- [✓] (1) Verify .NET 10.0 SDK is installed on the build machine (check `dotnet --list-sdks`)
- [✓] (2) If `global.json` exists, update it to pin SDK 10.0 per Plan §3.2 (**Action: edit `global.json` if present**)
- [✓] (3) Verify SDK version is 10.0.x or higher (**Verify**)

---

### [✓] TASK-002: Atomic project file conversion and package updates for all projects *(Completed: 2026-01-04 10:45)*
**References**: Plan §2.1, Plan §3.2, Plan §4 (Project: `Aims.Core`, `Aims.Tests`), Plan §5 Risk Management

- [✓] (1) Convert project files for `Aims.Core` and `Aims.Tests` to SDK-style and set `TargetFramework` = `net10.0` per Plan §4 (both projects in one atomic change)  
- [✓] (2) Update NuGet package references for both projects per Plan §4 Package Update tables (update compatible packages, remove/replace incompatible packages listed in Plan §4)  
- [✓] (3) Restore all dependencies for the solution (e.g., `dotnet restore`) and verify successful restore (**Verify**)  
- [✓] (4) Build the solution to surface compilation errors (one pass)  
- [✓] (5) Fix compilation errors as described in Plan §4 Breaking Changes (apply code/API updates, remove/replace incompatible package-dependent code)  
- [✓] (6) Rebuild solution and verify it builds with 0 errors (**Verify**)

---

### [⊘] TASK-003: Run automated tests and address failures
**References**: Plan §6.1 Phase-by-Phase Testing, Plan §4 (Aims.Tests), Plan §9 Success Criteria

- [⊘] (1) Run unit and integration tests in `Aims.Tests` (automated test runner)  
- [⊘] (2) Investigate and fix test failures caused by API/package changes per Plan §4 Breaking Changes and Code Modifications  
- [⊘] (3) Re-run tests after fixes  
- [⊘] (4) All automated tests pass with 0 failures (**Verify**)  
- [⊘] (5) Verify no new build warnings of classifying severity that violate Plan §4 Validation Checklist (**Verify**)

---

### [▶] TASK-004: Final commit and prepare PR
**References**: Plan §8 Source Control Strategy (§8.3 Commit Strategy), Plan §2.1 Strategy Rationale

- [ ] (1) Commit all migration changes in a single atomic commit with message: "Upgrade all projects to .NET 10.0, update/remove incompatible packages, convert to SDK-style" (per Plan §8.3)  
- [ ] (2) Verify commit contains SDK-style project files, updated package references, and code changes from TASK-002/TASK-003 (**Verify**)  
- [ ] (3) Create PR from upgrade branch to `main` and include Plan reference and validation checklist for reviewers (per Plan §8.4)  

---

Generation checklist (applied): strategy batching rules from the Big Bang approach were used (atomic conversion of all projects in one task), prerequisites separated, testing separated, large lists referenced to Plan §4, non-automatable manual verifications excluded, deterministic verification steps included.