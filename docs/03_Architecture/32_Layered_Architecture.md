# AstraCore
# Layered Architecture

Version: 1.2

---

# Purpose

This document defines the layered architecture used throughout AstraCore.

Each layer has clearly defined responsibilities and communication rules to ensure scalability, maintainability, and clean separation of concerns.

---

# Architectural Pattern

AstraCore follows a layered architecture inspired by Clean Architecture principles.

```text
Presentation Layer
        │
        ▼
Application Layer
        │
        ▼
Domain Layer
        │
        ▼
Infrastructure Layer
        │
        ▼
Platform Layer
```

---

# Layer 1 — Presentation

## Responsibilities

- WinUI Pages
- Navigation
- Widgets
- Dashboard
- Dialogs
- User Input
- Mode Presentation

### Contains

- Views
- ViewModels
- UI Components
- Theme
- Navigation

### Never

- Access database directly
- Call Windows APIs directly
- Contain business logic

---

# Layer 2 — Application

## Responsibilities

- Coordinate requests
- Execute use cases
- Orchestrate engines
- Manage workflows

### Contains

- Application Services
- Commands
- DTOs
- Interfaces

### Never

- Contain UI code
- Read Registry directly

---

# Layer 3 — Domain

## Responsibilities

Core business logic.

Contains:

- Context Engine
- Software Identification Engine
- Hardware Analysis Engine
- Dependency Analyzer
- Runtime Analyzer
- Driver Analyzer
- Storage Analyzer
- Recipe Engine
- Readiness Engine
- Recommendation Engine
- Explainability Engine
- Action Engine
- Report Engine
- Notification Engine
- History Engine

### Rules

No UI knowledge.

No database knowledge.

No WinUI references.

---

# Layer 4 — Infrastructure

## Responsibilities

Provide technical services.

Contains

- SQLite
- Logging
- Configuration
- File Storage
- Settings
- Dependency Injection
- Repositories

---

# Layer 5 — Platform

## Responsibilities

Communicate with Windows.

Contains

- WMI
- Registry
- File System
- Windows Services
- Process Detection
- Event Log
- Performance Counters

---

# Communication Rules

Allowed

Presentation

↓

Application

↓

Domain

↓

Infrastructure

↓

Platform

Forbidden

Presentation → Database

Presentation → Registry

Presentation → WMI

Presentation → File System

Domain → WinUI

Domain → SQLite

Platform → UI

---

# Dependency Direction

```text
Presentation
      │
      ▼
Application
      │
      ▼
Domain
      │
      ▼
Infrastructure
      │
      ▼
Platform
```

Dependencies should always point downward.

---

# Cross-Cutting Concerns

Available across multiple layers:

- Logging
- Configuration
- Error Handling
- Dependency Injection
- Validation

These should remain independent of business logic.

---

# Future Expansion

Additional layers may be introduced for:

- Plugin SDK
- Cloud Services
- Enterprise Features

without changing existing layers.

---

# Conclusion

The Layered Architecture provides a stable foundation for AstraCore, ensuring that every component has a single responsibility and interacts through well-defined boundaries.