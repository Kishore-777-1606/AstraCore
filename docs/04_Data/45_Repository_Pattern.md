# AstraCore
# Repository Pattern

Version: 1.4

---

# Purpose

This document defines the Repository Layer used by AstraCore.

The Repository Layer isolates business logic from database implementation details and provides a clean interface for all persistent data operations.

---

# Repository Philosophy

AstraCore follows these principles:

- No direct database access from UI.
- No direct database access from engines.
- One repository per aggregate or major entity.
- Interface-first design.
- Dependency Injection for repository access.
- Async operations where appropriate.

---

# Repository Architecture

```text
Dashboard
      │
      ▼
Application Services
      │
      ▼
Business Engines
      │
      ▼
Repository Interfaces
      │
      ▼
Repository Implementations
      │
      ▼
SQLite
```

---

# Planned Repositories

## SoftwareRepository

Responsibilities

- Find software
- Search by executable
- Update software metadata

---

## RecipeRepository

Responsibilities

- Retrieve software recipes
- Update recipe information
- Find dependencies

---

## ScanRepository

Responsibilities

- Create scan sessions
- Store snapshots
- Retrieve previous scans

---

## ReportRepository

Responsibilities

- Save readiness reports
- Load report history
- Search reports

---

## RecommendationRepository

Responsibilities

- Store recommendations
- Retrieve recommendation history

---

## ResourceRepository

Responsibilities

- Retrieve official download resources
- Search by dependency
- Validate official links

---

## NotificationRepository

Responsibilities

- Save notifications
- Mark notifications as read
- Retrieve notification history

---

## SettingsRepository

Responsibilities

- Load user settings
- Save user settings
- Reset configuration

---

# Dependency Injection

Repositories are registered through Dependency Injection.

```text
Application Startup

↓

Register Interfaces

↓

Register Implementations

↓

Inject into Engines
```

---

# Repository Rules

1. No SQL outside repositories.
2. Repositories do not contain business logic.
3. Engines decide *what* to save.
4. Repositories decide *how* to save.
5. UI communicates through services—not repositories directly.

---

# Repository Ownership

| Repository | Primary Consumer |
|------------|------------------|
| SoftwareRepository | Software Identification Engine |
| RecipeRepository | Recipe Engine |
| ScanRepository | Background Service |
| ReportRepository | Report Engine |
| RecommendationRepository | Recommendation Engine |
| ResourceRepository | Resource Discovery Engine |
| NotificationRepository | Notification Engine |
| SettingsRepository | Settings Module |

---

# Error Handling Strategy

Repositories should:

- Return meaningful results
- Handle database exceptions
- Avoid exposing SQLite-specific errors
- Log failures through the Logging Service

---

# Future Expansion

Supports:

- Cloud repositories
- Plugin repositories
- Remote synchronization
- Enterprise data providers

---

# Conclusion

The Repository Pattern keeps AstraCore modular, testable, and independent of the underlying database technology while ensuring all data access follows a single, maintainable path.