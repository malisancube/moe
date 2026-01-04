# Projects and dependencies analysis

This document provides a comprehensive overview of the projects and their dependencies in the context of upgrading to .NET 9.0.

## Table of Contents

- [Projects Relationship Graph](#projects-relationship-graph)
- [Project Details](#project-details)

  - [Aims.Core\Aims.Core.csproj](#aimscoreaimscorecsproj)
  - [Aims.Tests\Aims.Tests.csproj](#aimstestsaimstestscsproj)
- [Aggregate NuGet packages details](#aggregate-nuget-packages-details)


## Projects Relationship Graph

Legend:
📦 SDK-style project
⚙️ Classic project

```mermaid
flowchart LR
    P1["<b>⚙️&nbsp;Aims.Tests.csproj</b><br/><small>.NETFramework,Version=v4.8</small>"]
    P2["<b>⚙️&nbsp;Aims.Core.csproj</b><br/><small>.NETFramework,Version=v4.8</small>"]
    P1 --> P2
    click P1 "#aimstestsaimstestscsproj"
    click P2 "#aimscoreaimscorecsproj"

```

## Project Details

<a id="aimscoreaimscorecsproj"></a>
### Aims.Core\Aims.Core.csproj

#### Project Info

- **Current Target Framework:** .NETFramework,Version=v4.8
- **Proposed Target Framework:** net10.0
- **SDK-style**: False
- **Project Kind:** ClassicClassLibrary
- **Dependencies**: 0
- **Dependants**: 1
- **Number of Files**: 192
- **Lines of Code**: 21562

#### Dependency Graph

Legend:
📦 SDK-style project
⚙️ Classic project

```mermaid
flowchart TB
    subgraph upstream["Dependants (1)"]
        P1["<b>⚙️&nbsp;Aims.Tests.csproj</b><br/><small>.NETFramework,Version=v4.8</small>"]
        click P1 "#aimstestsaimstestscsproj"
    end
    subgraph current["Aims.Core.csproj"]
        MAIN["<b>⚙️&nbsp;Aims.Core.csproj</b><br/><small>.NETFramework,Version=v4.8</small>"]
        click MAIN "#aimscoreaimscorecsproj"
    end
    P1 --> MAIN

```

#### Project Package References

| Package | Type | Current Version | Suggested Version | Description |
| :--- | :---: | :---: | :---: | :--- |
| EntityFramework | Explicit | 6.1.3 | 6.5.1 | NuGet package upgrade is recommended |
| Microsoft.AspNet.Mvc | Explicit | 5.2.3 |  | ⚠️NuGet package is incompatible |
| Microsoft.AspNet.Razor | Explicit | 3.2.3 |  | ⚠️NuGet package is incompatible |
| Microsoft.AspNet.WebApi.Client | Explicit | 5.2.3 | 6.0.0 | ⚠️NuGet package is incompatible |
| Microsoft.AspNet.WebApi.Core | Explicit | 5.2.3 |  | ⚠️NuGet package is incompatible |
| Microsoft.AspNet.WebPages | Explicit | 3.2.3 |  | ⚠️NuGet package is incompatible |
| Microsoft.Web.Infrastructure | Explicit | 1.0.0.0 |  | ⚠️NuGet package is incompatible |
| Newtonsoft.Json | Explicit | 8.0.2 | 13.0.4 | NuGet package upgrade is recommended |
| Nito.AsyncEx | Explicit | 3.0.1 |  | ✅Compatible |
| NLog | Explicit | 4.2.3 | 6.0.7 | ⚠️NuGet package is incompatible |
| RazorEngine | Explicit | 3.7.6 |  | ⚠️NuGet package is incompatible |
| SimpleInjector | Explicit | 3.1.2 | 5.5.0 | ⚠️NuGet package is incompatible |
| SimpleInjector.Integration.Web | Explicit | 3.1.2 |  | ✅Compatible |
| SimpleInjector.Integration.Web.Mvc | Explicit | 3.1.2 |  | ✅Compatible |
| SimpleInjector.Packaging | Explicit | 3.1.2 |  | ✅Compatible |

<a id="aimstestsaimstestscsproj"></a>
### Aims.Tests\Aims.Tests.csproj

#### Project Info

- **Current Target Framework:** .NETFramework,Version=v4.8
- **Proposed Target Framework:** net10.0
- **SDK-style**: False
- **Project Kind:** ClassicClassLibrary
- **Dependencies**: 1
- **Dependants**: 0
- **Number of Files**: 25
- **Lines of Code**: 601

#### Dependency Graph

Legend:
📦 SDK-style project
⚙️ Classic project

```mermaid
flowchart TB
    subgraph current["Aims.Tests.csproj"]
        MAIN["<b>⚙️&nbsp;Aims.Tests.csproj</b><br/><small>.NETFramework,Version=v4.8</small>"]
        click MAIN "#aimstestsaimstestscsproj"
    end
    subgraph downstream["Dependencies (1"]
        P2["<b>⚙️&nbsp;Aims.Core.csproj</b><br/><small>.NETFramework,Version=v4.8</small>"]
        click P2 "#aimscoreaimscorecsproj"
    end
    MAIN --> P2

```

#### Project Package References

| Package | Type | Current Version | Suggested Version | Description |
| :--- | :---: | :---: | :---: | :--- |
| EntityFramework | Explicit | 6.1.3 | 6.5.1 | NuGet package upgrade is recommended |
| Microsoft.AspNet.Mvc | Explicit | 5.2.3 |  | ⚠️NuGet package is incompatible |
| Microsoft.AspNet.Razor | Explicit | 3.2.3 |  | ⚠️NuGet package is incompatible |
| Microsoft.AspNet.WebApi.Client | Explicit | 5.2.3 | 6.0.0 | ⚠️NuGet package is incompatible |
| Microsoft.AspNet.WebApi.Core | Explicit | 5.2.3 |  | ⚠️NuGet package is incompatible |
| Microsoft.AspNet.WebApi.WebHost | Explicit | 5.2.3 |  | ⚠️NuGet package is incompatible |
| Microsoft.AspNet.WebPages | Explicit | 3.2.3 |  | ⚠️NuGet package is incompatible |
| Microsoft.Bcl | Explicit | 1.1.10 |  | ⚠️NuGet package is incompatible |
| Microsoft.Bcl.Build | Explicit | 1.0.21 |  | ✅Compatible |
| Microsoft.Net.Http | Explicit | 2.2.29 |  | Needs to be replaced with Replace with new package System.Net.Http=4.3.4 |
| Microsoft.Web.Infrastructure | Explicit | 1.0.0.0 |  | ⚠️NuGet package is incompatible |
| Newtonsoft.Json | Explicit | 8.0.2 | 13.0.4 | NuGet package upgrade is recommended |
| RazorEngine | Explicit | 3.7.6 |  | ⚠️NuGet package is incompatible |
| SimpleInjector | Explicit | 3.1.2 | 5.5.0 | ⚠️NuGet package is incompatible |
| SimpleInjector.Integration.Web | Explicit | 3.1.2 |  | ✅Compatible |
| SimpleInjector.Integration.Web.Mvc | Explicit | 3.1.2 |  | ✅Compatible |
| SimpleInjector.Packaging | Explicit | 3.1.2 |  | ✅Compatible |
| xunit | Explicit | 2.1.0 |  | ✅Compatible |
| xunit.abstractions | Explicit | 2.0.0 | 2.0.3 | ⚠️NuGet package is incompatible |
| xunit.assert | Explicit | 2.1.0 | 2.9.3 | ⚠️NuGet package is incompatible |
| xunit.core | Explicit | 2.1.0 | 2.9.3 | ⚠️NuGet package is incompatible |
| xunit.extensibility.core | Explicit | 2.1.0 | 2.9.3 | ⚠️NuGet package is incompatible |
| xunit.extensibility.execution | Explicit | 2.1.0 | 2.9.3 | ⚠️NuGet package is incompatible |

## Aggregate NuGet packages details

| Package | Current Version | Suggested Version | Projects | Description |
| :--- | :---: | :---: | :--- | :--- |
| EntityFramework | 6.1.3 | 6.5.1 | [Aims.Core.csproj](#aimscorecsproj)<br/>[Aims.Tests.csproj](#aimstestscsproj) | NuGet package upgrade is recommended |
| Microsoft.AspNet.Mvc | 5.2.3 |  | [Aims.Core.csproj](#aimscorecsproj)<br/>[Aims.Tests.csproj](#aimstestscsproj) | ⚠️NuGet package is incompatible |
| Microsoft.AspNet.Razor | 3.2.3 |  | [Aims.Core.csproj](#aimscorecsproj)<br/>[Aims.Tests.csproj](#aimstestscsproj) | ⚠️NuGet package is incompatible |
| Microsoft.AspNet.WebApi.Client | 5.2.3 | 6.0.0 | [Aims.Core.csproj](#aimscorecsproj)<br/>[Aims.Tests.csproj](#aimstestscsproj) | ⚠️NuGet package is incompatible |
| Microsoft.AspNet.WebApi.Core | 5.2.3 |  | [Aims.Core.csproj](#aimscorecsproj)<br/>[Aims.Tests.csproj](#aimstestscsproj) | ⚠️NuGet package is incompatible |
| Microsoft.AspNet.WebApi.WebHost | 5.2.3 |  | [Aims.Tests.csproj](#aimstestscsproj) | ⚠️NuGet package is incompatible |
| Microsoft.AspNet.WebPages | 3.2.3 |  | [Aims.Core.csproj](#aimscorecsproj)<br/>[Aims.Tests.csproj](#aimstestscsproj) | ⚠️NuGet package is incompatible |
| Microsoft.Bcl | 1.1.10 |  | [Aims.Tests.csproj](#aimstestscsproj) | ⚠️NuGet package is incompatible |
| Microsoft.Bcl.Build | 1.0.21 |  | [Aims.Tests.csproj](#aimstestscsproj) | ✅Compatible |
| Microsoft.Net.Http | 2.2.29 |  | [Aims.Tests.csproj](#aimstestscsproj) | Needs to be replaced with Replace with new package System.Net.Http=4.3.4 |
| Microsoft.Web.Infrastructure | 1.0.0.0 |  | [Aims.Core.csproj](#aimscorecsproj)<br/>[Aims.Tests.csproj](#aimstestscsproj) | ⚠️NuGet package is incompatible |
| Newtonsoft.Json | 8.0.2 | 13.0.4 | [Aims.Core.csproj](#aimscorecsproj)<br/>[Aims.Tests.csproj](#aimstestscsproj) | NuGet package upgrade is recommended |
| Nito.AsyncEx | 3.0.1 |  | [Aims.Core.csproj](#aimscorecsproj) | ✅Compatible |
| NLog | 4.2.3 | 6.0.7 | [Aims.Core.csproj](#aimscorecsproj) | ⚠️NuGet package is incompatible |
| RazorEngine | 3.7.6 |  | [Aims.Core.csproj](#aimscorecsproj)<br/>[Aims.Tests.csproj](#aimstestscsproj) | ⚠️NuGet package is incompatible |
| SimpleInjector | 3.1.2 | 5.5.0 | [Aims.Core.csproj](#aimscorecsproj)<br/>[Aims.Tests.csproj](#aimstestscsproj) | ⚠️NuGet package is incompatible |
| SimpleInjector.Integration.Web | 3.1.2 |  | [Aims.Core.csproj](#aimscorecsproj)<br/>[Aims.Tests.csproj](#aimstestscsproj) | ✅Compatible |
| SimpleInjector.Integration.Web.Mvc | 3.1.2 |  | [Aims.Core.csproj](#aimscorecsproj)<br/>[Aims.Tests.csproj](#aimstestscsproj) | ✅Compatible |
| SimpleInjector.Packaging | 3.1.2 |  | [Aims.Core.csproj](#aimscorecsproj)<br/>[Aims.Tests.csproj](#aimstestscsproj) | ✅Compatible |
| xunit | 2.1.0 |  | [Aims.Tests.csproj](#aimstestscsproj) | ✅Compatible |
| xunit.abstractions | 2.0.0 | 2.0.3 | [Aims.Tests.csproj](#aimstestscsproj) | ⚠️NuGet package is incompatible |
| xunit.assert | 2.1.0 | 2.9.3 | [Aims.Tests.csproj](#aimstestscsproj) | ⚠️NuGet package is incompatible |
| xunit.core | 2.1.0 | 2.9.3 | [Aims.Tests.csproj](#aimstestscsproj) | ⚠️NuGet package is incompatible |
| xunit.extensibility.core | 2.1.0 | 2.9.3 | [Aims.Tests.csproj](#aimstestscsproj) | ⚠️NuGet package is incompatible |
| xunit.extensibility.execution | 2.1.0 | 2.9.3 | [Aims.Tests.csproj](#aimstestscsproj) | ⚠️NuGet package is incompatible |

