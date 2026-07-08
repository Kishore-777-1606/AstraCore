# AstraCore
# Solution & Project Structure

Version: 1.2

---

# Purpose

This document defines the Visual Studio solution structure for AstraCore Version 1.

The goal is to separate responsibilities into maintainable projects while supporting future scalability.

---

# Solution Overview

Solution Name

AstraCore.sln

Projects

AstraCore.App
AstraCore.Application
AstraCore.Domain
AstraCore.Infrastructure
AstraCore.Platform
AstraCore.BackgroundService
AstraCore.Shared
AstraCore.Tests

---

# Project Responsibilities

## AstraCore.App

Presentation Layer

Contains:

- WinUI Pages
- Views
- ViewModels
- Widgets
- Navigation
- Themes
- Assets

---

## AstraCore.Application

Application Layer

Contains:

- Services
- Commands
- DTOs
- Interfaces
- Use Case Coordinators

---

## AstraCore.Domain

Business Layer

Contains:

- Core Engines
- Business Rules
- Models
- Entities
- Value Objects

---

## AstraCore.Infrastructure

Infrastructure Layer

Contains:

- SQLite
- Logging
- Configuration
- Repositories
- File Storage
- Settings

---

## AstraCore.Platform

Windows Integration

Contains:

- Registry Access
- WMI
- File System
- Windows APIs
- Process Detection
- Event Log

---

## AstraCore.BackgroundService

Contains:

- Silent Guardian Mode
- Installer Detection
- Background Monitoring
- Event Processing

---

## AstraCore.Shared

Shared Components

Contains:

- Constants
- Enums
- Utilities
- Shared Models
- Extensions

---

## AstraCore.Tests

Testing

Contains:

- Unit Tests
- Integration Tests
- Engine Tests
- Service Tests

---

# Solution Dependency Diagram

AstraCore.App
        │
        ▼
AstraCore.Application
        │
        ▼
AstraCore.Domain
        │
        ▼
AstraCore.Infrastructure
        │
        ▼
AstraCore.Platform

BackgroundService
        │
        ▼
Application
        │
        ▼
Domain

Shared

↑ Used by every project

---

# Folder Structure

AstraCore/

├── docs/
├── src/
│   ├── AstraCore.App/
│   ├── AstraCore.Application/
│   ├── AstraCore.Domain/
│   ├── AstraCore.Infrastructure/
│   ├── AstraCore.Platform/
│   ├── AstraCore.BackgroundService/
│   └── AstraCore.Shared/
│
├── tests/
│   └── AstraCore.Tests/
│
├── assets/
├── scripts/
├── tools/
├── .github/
└── README.md

---

# Naming Conventions

Projects

AstraCore.*

Namespaces

AstraCore.*

Folders

PascalCase

Classes

PascalCase

Interfaces

IExample

Private Fields

_camelCase

Methods

PascalCase

---

# Future Projects

Reserved for:

AstraCore.PluginSDK

AstraCore.Cloud

AstraCore.Enterprise

AstraCore.AI

---

# Conclusion

The solution structure provides a scalable foundation for AstraCore while maintaining clear separation between presentation, business logic, infrastructure, platform integration, and testing.