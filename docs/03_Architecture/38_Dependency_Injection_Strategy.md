# AstraCore
# Dependency Injection Strategy

Version: 1.2

---

# Purpose

This document defines the Dependency Injection (DI) strategy used throughout AstraCore.

Dependency Injection centralizes object creation and ensures loose coupling between components.

---

# DI Principles

- Depend on interfaces
- Avoid manual object creation
- Single responsibility
- Constructor injection
- Centralized service registration
- Testability first

---

# High-Level DI Architecture

```text
Application Startup
        │
        ▼
Service Registration
        │
        ▼
Dependency Injection Container
        │
        ▼
Application Services
        │
        ▼
Domain Engines
        │
        ▼
Infrastructure
        │
        ▼
Platform Services
```

---

# Service Categories

## Application Services

Examples

- ScanService
- ReportService
- NavigationService
- SettingsService

---

## Domain Engines

Examples

- Context Engine
- Readiness Engine
- Recommendation Engine
- Explainability Engine
- Report Engine

---

## Infrastructure Services

Examples

- SQLite Repository
- Logging
- Configuration
- File Storage

---

## Platform Services

Examples

- Registry Service
- WMI Service
- Process Detection
- File System Service

---

# Lifetime Strategy

Singleton

- Configuration
- Logger
- Settings
- Event Dispatcher

Scoped

- Scan Session
- Readiness Analysis
- Report Generation

Transient

- Temporary Helpers
- Validators
- Formatters

---

# Registration Philosophy

Register services by interface.

Example Concept

```text
IReadinessEngine

↓

ReadinessEngine

Registered Once

Resolved Everywhere
```

---

# Dependency Rules

Allowed

Presentation

↓

Application

↓

Interfaces

↓

Implementations

Forbidden

UI creating engines directly

Engine creating repositories directly

Manual service creation

Circular registrations

---

# Testing Strategy

During testing:

```text
Interface

↓

Mock

↓

Unit Test
```

Real implementations can be replaced with test doubles without changing business logic.

---

# Future Extensions

Future services can be registered without modifying existing consumers.

Examples

- AI Services
- Plugin Services
- Enterprise Services
- Cloud Services

---

# Conclusion

Dependency Injection provides AstraCore with a maintainable, extensible, and testable architecture while supporting future growth.


📊 Diagram 1 — DI Container
Application Startup
        │
        ▼
 Service Registration
        │
        ▼
+----------------------+
|   DI Container       |
+----------------------+
        │
   ┌────┼────┐
   ▼    ▼    ▼
 App  Domain Infrastructure
Services Engines   Services
📊 Diagram 2 — Dependency Resolution
Dashboard
     │
     ▼
Application Service
     │
     ▼
IReadinessEngine
     │
     ▼
ReadinessEngine
     │
     ▼
IHardwareAnalyzer
     │
     ▼
HardwareAnalyzer
📊 Diagram 3 — Testing with DI
Production

Interface
    │
    ▼
Real Implementation

──────────────

Testing

Interface
    │
    ▼
Mock Implementation
    │
    ▼
Unit Test
