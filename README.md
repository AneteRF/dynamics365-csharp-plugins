
# Dynamics 365 C# Plugins

![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge)
![.NET Framework](https://img.shields.io/badge/.NET_Framework-4.6.2-512BD4?style=for-the-badge)
![Dynamics 365](https://img.shields.io/badge/Dynamics_365-0078D4?style=for-the-badge)
![Dataverse](https://img.shields.io/badge/Dataverse-00897B?style=for-the-badge)
![xUnit](https://img.shields.io/badge/xUnit-Testing-blue?style=for-the-badge)
![License](https://img.shields.io/badge/License-MIT-green?style=for-the-badge)

[![.NET CI](https://github.com/AneteRF/dynamics365-csharp-plugins/actions/workflows/dotnet-ci.yml/badge.svg)](https://github.com/AneteRF/dynamics365-csharp-plugins/actions/workflows/dotnet-ci.yml)

## Overview

A collection of reusable C# plugins designed for Microsoft Dynamics 365 Customer Service and Microsoft Dataverse.

This repository demonstrates server-side business logic, case lifecycle management, automated customer service processes, reusable data access patterns, unit testing, and continuous integration.

The examples are based on fictional business scenarios inspired by common enterprise CRM requirements.

## Technologies

- C#
- .NET Framework 4.6.2
- Microsoft Dynamics 365 Customer Service
- Microsoft Dataverse
- Dataverse SDK
- QueryExpression
- xUnit
- Moq
- GitHub Actions
- Git

## Key Features

- Server-side business validation
- Case lifecycle management
- Automatic case data normalization
- Duplicate case detection
- Automated timeline note creation
- Follow-up task automation
- Case resolution validation
- Priority-based queue routing
- Repository Pattern
- Dataverse pagination
- Diagnostic tracing
- Automated unit tests
- Continuous integration

## Project Structure

```text
dynamics365-csharp-plugins/
|
|-- .github/
|   `-- workflows/
|       `-- dotnet-ci.yml
|
|-- src/
|   `-- Dynamics365.Plugins/
|       |-- Core/
|       |   |-- BasePlugin.cs
|       |   `-- PluginContext.cs
|       |
|       |-- Cases/
|       |   |-- CasePreValidationPlugin.cs
|       |   |-- CasePreOperationPlugin.cs
|       |   |-- CasePostOperationPlugin.cs
|       |   |-- CaseDuplicateValidationPlugin.cs
|       |   |-- CaseTaskCreationPlugin.cs
|       |   |-- CaseResolutionValidationPlugin.cs
|       |   `-- CaseQueueRoutingPlugin.cs
|       |
|       |-- Repositories/
|       |   `-- CaseRepository.cs
|       |
|       `-- Dynamics365.Plugins.csproj
|
|-- tests/
|   `-- Dynamics365.Plugins.Tests/
|       |-- Repositories/
|       |   `-- CaseRepositoryTests.cs
|       `-- Dynamics365.Plugins.Tests.csproj
|
|-- .gitignore
|-- LICENSE
`-- README.md
```

## Architecture

The project separates reusable plugin infrastructure,
business logic, and data access responsibilities.

```mermaid
flowchart TD
    A[Dynamics 365 Customer Service] --> B[Dataverse Event Pipeline]
    B --> C[BasePlugin]
    C --> D[PluginContext]
    C --> E[Case Business Logic]
    E --> F[IOrganizationService]
    G[CaseRepository] --> F
    H[Unit Tests] --> G
    F --> I[Dataverse]
```

### Core Layer

| Component | Responsibility |
|---|---|
| BasePlugin | Plugin execution, exception handling and tracing |
| PluginContext | Reusable access to execution context, target and entity images |

### Business Logic Layer

| Plugin | Description |
|---|---|
| CasePreValidationPlugin | Validates required case information |
| CasePreOperationPlugin | Normalizes attributes and applies default values |
| CasePostOperationPlugin | Creates an automatic timeline note |
| CaseDuplicateValidationPlugin | Detects duplicate active cases |
| CaseTaskCreationPlugin | Creates follow-up tasks for high-priority cases |
| CaseResolutionValidationPlugin | Prevents case resolution when tasks remain open |
| CaseQueueRoutingPlugin | Routes cases to queues based on priority |

### Data Access Layer

The CaseRepository provides reusable Dataverse queries:

- Retrieve cases by ID
- Retrieve cases by ticket number
- Retrieve active customer cases
- Identify duplicate active cases
- Retrieve pending tasks
- Check whether open tasks exist
- Retrieve high-priority cases
- Retrieve records using pagination

The repository is available for reuse and future
refactoring of existing plugin queries.

## Dataverse Plugin Execution Pipeline

```mermaid
flowchart TD
    A[Incoming Request] --> B[PreValidation - Stage 10]
    B --> C[PreOperation - Stage 20]
    C --> D[Main Operation - Stage 30]
    D --> E[PostOperation - Stage 40]
    E --> F[Operation Completed]
```

| Stage | Description |
|---|---|
| PreValidation | Validates business requirements before the main operation |
| PreOperation | Modifies target attributes before persistence |
| Main Operation | Executes the platform operation |
| PostOperation | Processes related operations after the main operation |

## Plugin Registration

The following registration settings are recommended
for the examples in this repository.

| Plugin | Message | Entity | Stage | Mode | Order |
|---|---|---|---|---|---|
| CasePreValidationPlugin | Create | incident | PreValidation | Sync | 1 |
| CaseDuplicateValidationPlugin | Create | incident | PreValidation | Sync | 2 |
| CasePreOperationPlugin | Create | incident | PreOperation | Sync | 1 |
| CasePostOperationPlugin | Create | incident | PostOperation | Sync | 1 |
| CaseTaskCreationPlugin | Create | incident | PostOperation | Sync | 2 |
| CaseQueueRoutingPlugin | Create | incident | PostOperation | Sync | 3 |
| CaseResolutionValidationPlugin | CloseIncident | incident | PreValidation | Sync | 1 |

### Entity Images

Configure the following Post Images using
`PostImage` as the entity alias.

| Plugin | Image Attributes |
|---|---|
| CasePostOperationPlugin | ticketnumber, title, customerid, prioritycode, createdon |
| CaseTaskCreationPlugin | ticketnumber, prioritycode, ownerid, createdon |
| CaseQueueRoutingPlugin | prioritycode |

## Business Scenarios

### Duplicate Case Detection

Prevents the creation of a new case when an active
case already exists for the same customer and subject.

### Follow-up Task Automation

Automatically creates a follow-up task for
high-priority cases with a 24-hour deadline.

### Case Resolution Validation

Intercepts the CloseIncident message and prevents
case resolution when related tasks remain open.

### Priority-Based Queue Routing

| Priority | Destination Queue |
|---|---|
| High | Critical Support |
| Normal | General Support |
| Low | Backoffice Support |

The destination queues must be configured in
the target Dataverse environment.

## Development Practices

- Separation of concerns
- Object-oriented programming
- Dependency injection
- Repository Pattern
- Defensive programming
- Structured exception handling
- Diagnostic tracing
- Optimized Dataverse queries
- Direct target manipulation
- Entity image optimization
- Automated testing

## Getting Started

### Prerequisites

- Windows
- .NET SDK 8
- Git
- Visual Studio or Visual Studio Code
- Dataverse environment for integration testing
- Plugin Registration Tool for deployment

### Clone the Repository

```bash
git clone https://github.com/AneteRF/dynamics365-csharp-plugins.git

cd dynamics365-csharp-plugins
```

### Restore Dependencies

```bash
dotnet restore tests/Dynamics365.Plugins.Tests/Dynamics365.Plugins.Tests.csproj
```

### Build

```bash
dotnet build src/Dynamics365.Plugins/Dynamics365.Plugins.csproj --configuration Release
```

### Run Unit Tests

```bash
dotnet test tests/Dynamics365.Plugins.Tests/Dynamics365.Plugins.Tests.csproj --configuration Release
```

## Unit Testing

The repository includes unit test scenarios
implemented with xUnit and Moq.

The IOrganizationService dependency is mocked,
allowing repository behavior to be tested without
connecting to a real Dataverse environment.

### Test Coverage Scenarios

- Case retrieval by ID
- Open task detection
- Cases without pending tasks
- Duplicate case detection
- Cases without duplicates
- QueryExpression filter validation
- Invalid ticket number handling
- Null dependency validation

These tests focus on the repository layer.
Integration testing is required to validate
actual Dataverse behavior.

## Continuous Integration

GitHub Actions is configured to automate:

1. Source code checkout
2. NuGet dependency restoration
3. Release build
4. Unit test execution
5. Test result artifact generation
6. Plugin assembly artifact generation

The workflow is triggered by pushes and pull
requests targeting the main branch.

Manual execution is also supported.

## Deployment

Before deploying the plugins:

1. Build the project in Release mode.
2. Configure strong-name assembly signing.
3. Register the assembly using Plugin Registration Tool.
4. Register the required plugin steps.
5. Configure entity images.
6. Configure the required queues.
7. Validate security permissions.
8. Execute integration tests in a development environment.

## Limitations

- Business rules are fictional and intended for demonstration.
- Queue names are currently defined in code.
- Duplicate detection does not guarantee concurrency-safe uniqueness.
- Case resolution validation covers the CloseIncident message.
- Direct state updates require additional validation.
- Repository queries respect execution-user permissions.
- Synchronous plugin failures may roll back the main operation.
- Unit tests do not replace Dataverse integration tests.
- Assembly signing is required before traditional plugin registration.

## Roadmap

- [ ] Refactor existing plugins to consume CaseRepository
- [ ] Expand plugin-level unit tests
- [ ] Add pagination unit tests
- [ ] Add integration testing scenarios
- [ ] Implement configurable routing rules
- [ ] Add asynchronous plugin examples
- [ ] Add Custom API examples
- [ ] Add automated deployment examples

## Related Projects

- [Dynamics 365 JavaScript Toolkit](https://github.com/AneteRF/dynamics365-javascript-toolkit)

## Author

**Anete Rodrigues Ferreira**

Power Platform and Dynamics 365 Developer

Focused on Microsoft Dataverse, CRM customization,
business process automation, C# development,
system integrations and Microsoft Azure.

[GitHub Profile](https://github.com/AneteRF)

## License

This project is licensed under the MIT License.

## Disclaimer

This is an independent educational and portfolio
project. All business scenarios are fictional.

The repository does not contain proprietary
source code, confidential customer information,
production credentials or employer-specific
business rules.
