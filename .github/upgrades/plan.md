# 1. Executive Summary

**Scenario**: Upgrade all projects in the solution from .NET Framework 4.8 to .NET 10.0 (Preview) using the Big Bang Strategy.

**Scope**: 2 projects affected:
- `Aims.Core` (Class Library)
- `Aims.Tests` (Test Project)
Both currently target .NET Framework 4.8 and use non-SDK style project files.

**Target State**: Both projects migrated to SDK-style, targeting .NET 10.0, with all compatible NuGet packages updated or replaced, and all deprecated/incompatible packages removed or substituted.

**Selected Strategy**: Big Bang Strategy - all projects upgraded simultaneously in a single atomic operation.

**Complexity Assessment**: Medium-High. Justification:
- Only 2 projects, but both are currently on .NET Framework 4.8 (large jump to .NET 10.0)
- Many NuGet packages are incompatible or deprecated
- Several packages have no supported versions for .NET 10.0
- Project files require conversion to SDK-style

**Critical Issues**:
- Multiple NuGet packages are incompatible with .NET 10.0 and have no supported replacements (e.g., Microsoft.AspNet.Mvc, RazorEngine)
- Security vulnerabilities in Newtonsoft.Json and RazorEngine
- EntityFramework and Microsoft.Bcl are deprecated

**Recommended Approach**: Big Bang Strategy, as the solution is small (2 projects), but expect significant manual intervention for incompatible packages and code changes.

---

# 2. Migration Strategy

## 2.1 Approach Selection

**Chosen Strategy**: Big Bang Strategy

**Strategy Rationale**:
- Only 2 projects, both must be migrated together due to tight coupling and test dependencies
- Simpler coordination and faster completion
- All breaking changes and incompatibilities can be addressed in a single pass

**Strategy-Specific Considerations**:
- All project and package updates performed atomically
- Requires comprehensive testing after migration
- High risk due to framework jump and incompatible packages

## 2.2 Dependency-Based Ordering
- `Aims.Core` is the main library; `Aims.Tests` depends on it
- Both must be migrated together to avoid broken references
- No circular dependencies

## 2.3 Parallel vs Sequential Execution
- Both projects must be migrated in parallel (atomic operation)
- No sequential phases required

---

# 3. Detailed Dependency Analysis

## 3.1 Dependency Graph Summary

- `Aims.Core` (no project dependencies)
- `Aims.Tests` (depends on `Aims.Core`)

## 3.2 Project Groupings

- **Phase 0**: Preparation (SDK installation, global.json update if present)
- **Phase 1**: Atomic upgrade of both projects (`Aims.Core`, `Aims.Tests`)

**Strategy-Specific Grouping Notes**: All projects are upgraded in a single batch as per Big Bang Strategy.

---

# 4. Project-by-Project Migration Plans

## Project: Aims.Core

**Current State**
- Dependencies: None
- Dependants: Aims.Tests
- Package Count: 10+
- LOC: [see assessment.md]

**Target State**
- Target Framework: net10.0
- Updated Packages: All compatible packages, deprecated/incompatible packages removed or replaced

**Migration Steps**
1. **Prerequisites**
   - .NET 10.0 SDK installed
   - Update global.json if present
2. **Framework Update**
   - Convert project file to SDK-style
   - Change TargetFramework to net10.0
3. **Package Updates**
   | Package                        | Current Version | Target Version | Reason                                      |
   |-------------------------------|----------------|---------------|---------------------------------------------|
   | Microsoft.AspNet.Mvc           | 5.2.3          | None          | Incompatible, no supported version          |
   | Microsoft.AspNet.Razor         | 3.2.3          | None          | Incompatible, no supported version          |
   | Microsoft.AspNet.WebApi.Client | 5.2.3          | 6.0.0         | Update to compatible version                |
   | Microsoft.AspNet.WebApi.Core   | 5.2.3          | None          | Incompatible, no supported version          |
   | Microsoft.AspNet.WebPages      | 3.2.3          | None          | Incompatible, no supported version          |
   | Microsoft.Web.Infrastructure   | 1.0.0.0        | None          | Incompatible, no supported version          |
   | NLog                           | 4.2.3          | 6.0.7         | Update to compatible version                |
   | RazorEngine                    | 3.7.6          | None          | Incompatible, no supported version          |
   | SimpleInjector                 | 3.1.2          | 5.5.0         | Update to compatible version                |
   | EntityFramework                | 6.1.3          | 6.5.1         | Replace with new package                    |
   | Newtonsoft.Json                | 8.0.2          | 13.0.4        | Security vulnerability, update required     |
   |                                |                |               |                                           |
4. **Expected Breaking Changes**
   - Removal of all ASP.NET MVC/Web API/WebPages/RazorEngine code
   - Migration from EntityFramework 6.1.3 to 6.5.1 (API changes possible)
   - Newtonsoft.Json API changes (8.x to 13.x)
   - NLog and SimpleInjector API changes
   - Project file structure and build system changes
5. **Code Modifications**
   - Remove/replace all code dependent on incompatible packages
   - Update code for new EntityFramework, Newtonsoft.Json, NLog, SimpleInjector APIs
   - Update configuration files as needed
6. **Testing Strategy**
   - Ensure all unit/integration tests in Aims.Tests pass
   - Manual validation of core library functionality
7. **Validation Checklist**
   - [ ] Dependencies resolve correctly
   - [ ] Project builds without errors
   - [ ] Project builds without warnings
   - [ ] All unit tests pass
   - [ ] No security warnings

---

## Project: Aims.Tests

**Current State**
- Dependencies: Aims.Core
- Dependants: None
- Package Count: 10+
- LOC: [see assessment.md]

**Target State**
- Target Framework: net10.0
- Updated Packages: All compatible packages, deprecated/incompatible packages removed or replaced

**Migration Steps**
1. **Prerequisites**
   - .NET 10.0 SDK installed
   - Update global.json if present
2. **Framework Update**
   - Convert project file to SDK-style
   - Change TargetFramework to net10.0
3. **Package Updates**
   | Package                        | Current Version | Target Version | Reason                                      |
   |-------------------------------|----------------|---------------|---------------------------------------------|
   | Microsoft.AspNet.Mvc           | 5.2.3          | None          | Incompatible, no supported version          |
   | Microsoft.AspNet.Razor         | 3.2.3          | None          | Incompatible, no supported version          |
   | Microsoft.AspNet.WebApi.Client | 5.2.3          | 6.0.0         | Update to compatible version                |
   | Microsoft.AspNet.WebApi.Core   | 5.2.3          | None          | Incompatible, no supported version          |
   | Microsoft.AspNet.WebApi.WebHost| 5.2.3          | None          | Incompatible, no supported version          |
   | Microsoft.AspNet.WebPages      | 3.2.3          | None          | Incompatible, no supported version          |
   | Microsoft.Bcl                 | 1.1.10         | None          | Deprecated, no supported version            |
   | Microsoft.Web.Infrastructure   | 1.0.0.0        | None          | Incompatible, no supported version          |
   | RazorEngine                    | 3.7.6          | None          | Incompatible, no supported version          |
   | SimpleInjector                 | 3.1.2          | 5.5.0         | Update to compatible version                |
   | xunit.abstractions             | 2.0.0          | 2.0.3         | Update to compatible version                |
   | xunit.assert                   | 2.1.0          | 2.9.3         | Update to compatible version                |
   | xunit.core                     | 2.1.0          | 2.9.3         | Update to compatible version                |
   | xunit.extensibility.core       | 2.1.0          | 2.9.3         | Update to compatible version                |
   | xunit.extensibility.execution  | 2.1.0          | 2.9.3         | Update to compatible version                |
   | EntityFramework                | 6.1.3          | 6.5.1         | Replace with new package                    |
   | Microsoft.Net.Http             | 2.2.29         | System.Net.Http 4.3.4 | Replace with new package           |
   | Newtonsoft.Json                | 8.0.2          | 13.0.4        | Security vulnerability, update required     |
   |                                |                |               |                                           |
4. **Expected Breaking Changes**
   - Removal of all ASP.NET MVC/Web API/WebPages/RazorEngine code
   - Migration from EntityFramework 6.1.3 to 6.5.1 (API changes possible)
   - Newtonsoft.Json API changes (8.x to 13.x)
   - xUnit API changes (2.1.0 to 2.9.3)
   - Project file structure and build system changes
5. **Code Modifications**
   - Remove/replace all code dependent on incompatible packages
   - Update code for new EntityFramework, Newtonsoft.Json, xUnit, SimpleInjector APIs
   - Update test code and configuration as needed
6. **Testing Strategy**
   - Ensure all unit/integration tests pass
   - Manual validation of test coverage
7. **Validation Checklist**
   - [ ] Dependencies resolve correctly
   - [ ] Project builds without errors
   - [ ] Project builds without warnings
   - [ ] All unit tests pass
   - [ ] No security warnings

---

# 5. Risk Management

## 5.1 High-Risk Changes

| Project     | Risk                                                                 | Mitigation                                    |
|-------------|----------------------------------------------------------------------|-----------------------------------------------|
| Aims.Core   | Incompatible/removed packages, major API changes, deprecated EF      | Remove/replace code, thorough testing         |
| Aims.Tests  | Incompatible/removed packages, test framework upgrade, deprecated EF | Remove/replace code, update tests, retest     |

## 5.3 Contingency Plans
- If blocking issues arise due to incompatible packages, consider rewriting affected features or using alternative libraries.
- If migration to .NET 10.0 is not feasible, consider targeting .NET 8.0 or 9.0 as fallback.

---

# 6. Testing and Validation Strategy

## 6.1 Phase-by-Phase Testing
- After atomic upgrade, run all unit and integration tests in Aims.Tests
- Manual validation of core library and test functionality
- Security scan for updated dependencies

## 6.2 Smoke Tests
- Ensure both projects build successfully
- All tests pass
- Application/library loads and basic scenarios work

## 6.3 Comprehensive Validation
- All automated tests pass
- No new warnings or errors
- Security scan is clean

---

# 7. Timeline and Effort Estimates

| Project     | Complexity | Estimated Time | Dependencies | Risk Level |
|-------------|------------|---------------|--------------|------------|
| Aims.Core   | High       | 2-4 days      | None         | High       |
| Aims.Tests  | High       | 2-3 days      | Aims.Core    | High       |

- Total: 4-7 days (plus buffer for unforeseen issues)
- Requires developers familiar with .NET Core migration, NuGet, and test frameworks

---

# 8. Source Control Strategy

## 8.1 Strategy-Specific Guidance
- Use a single upgrade branch (`upgrade-to-NET8`) for all changes
- All project and package updates committed atomically

## 8.2 Branching Strategy
- Main upgrade branch: `upgrade-to-NET8`
- No feature branches required due to atomic nature

## 8.3 Commit Strategy
- Single commit for the entire atomic upgrade
- Commit message: "Upgrade all projects to .NET 10.0, update/remove incompatible packages, convert to SDK-style"

## 8.4 Review and Merge Process
- Pull request from `upgrade-to-NET8` to `main`
- Review checklist: builds, tests, code review, dependency scan
- Merge after successful validation

---

# 9. Success Criteria

## 9.1 Strategy-Specific Success Criteria
- All projects migrated to SDK-style and .NET 10.0
- All compatible packages updated, incompatible ones removed/replaced
- All builds and tests succeed
- No security vulnerabilities remain

## 10.2 Technical Success Criteria
- [ ] All projects migrated to target frameworks
- [ ] All packages updated to specified versions
- [ ] Zero security vulnerabilities in dependencies
- [ ] All builds succeed without errors
- [ ] All builds succeed without warnings
- [ ] All automated tests pass
- [ ] Performance within acceptable thresholds

## 10.3 Quality Criteria
- [ ] Code quality maintained or improved
- [ ] Test coverage maintained or improved
- [ ] Documentation updated
- [ ] No known regressions

## 10.4 Process Criteria
- [ ] Big Bang Strategy principles followed throughout migration
- [ ] Source control strategy followed with appropriate commits and documentation

---

**Note:** This plan assumes all code dependent on incompatible packages will be removed or replaced. If this is not feasible, consider targeting a lower .NET version or refactoring affected features.