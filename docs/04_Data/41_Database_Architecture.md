# AstraCore
# Database Architecture

Version: 1.4

---

# Purpose

This document defines the overall database architecture used by AstraCore.

Its purpose is to establish a structured, secure, and maintainable persistence strategy that supports all application modules while following AstraCore's engineering principles.

The database architecture is designed to support:

- Local-first operation
- Offline functionality
- High performance
- Modular architecture
- Future scalability
- Easy maintenance

---

# Database Philosophy

AstraCore follows these principles:

## Local First

All analysis data is stored locally unless the user explicitly enables future cloud features.

---

## Offline First

Core functionality must remain fully operational without an internet connection.

Internet access is required only when retrieving information from official software vendors or checking for updates.

---

## Privacy First

Personal system information remains on the user's computer.

No telemetry or system analysis data is transmitted without user consent.

---

## Lightweight First

The persistence layer should consume minimal storage and memory.

Only essential information is stored.

Temporary analysis data should remain in memory whenever possible.

---

# Storage Architecture

AstraCore uses multiple storage mechanisms based on the type of data.

| Storage Type | Purpose |
|--------------|---------|
| SQLite | Structured application data |
| JSON | User configuration |
| Memory Cache | Temporary runtime data |
| Log Files | Diagnostics and troubleshooting |

Each storage method has a clearly defined responsibility.

---

# What AstraCore Stores

The application stores only information required to improve the user experience and support future analysis.

Examples include:

- Scan history
- Readiness reports
- Software recipes
- User preferences
- Application configuration
- Notification history
- Log information

---

# What AstraCore Does NOT Store

The application intentionally avoids storing:

- Personal documents
- Passwords
- Browser history
- Private files
- User credentials
- Unnecessary hardware snapshots
- Continuous activity logs

These decisions support the Privacy First engineering principle.

---

# Database Responsibilities

The database is responsible for:

- Persisting scan results
- Storing software recipes
- Managing report history
- Supporting fast lookups
- Recording recommendation history
- Maintaining application state

The database is not responsible for application logic or business decisions.

---

# Data Ownership

Each major subsystem owns its own data.

Examples:

| Component | Owns |
|-----------|------|
| Recipe Engine | Software recipes |
| Report Engine | Reports |
| History Engine | Scan history |
| Settings Module | User preferences |
| Notification Engine | Notification records |

This reduces coupling between modules.

---

# Storage Classification

| Data Type | Storage | Reason |
|-----------|----------|--------|
| User Settings | JSON | Easy to edit and migrate |
| Scan History | SQLite | Structured queries |
| Reports | SQLite | Historical records |
| Recipes | SQLite | Fast indexed lookups |
| Notifications | SQLite | User history |
| Logs | Log Files | Diagnostics |
| Temporary Analysis | Memory Cache | Performance |
| Session State | Memory Cache | Runtime only |

---

# Data Access Flow

All persistent data follows a controlled flow.

```text
Application

↓

Repository Layer

↓

SQLite / JSON

↓

Storage

↓

Repository Layer

↓

Application
```

Direct database access from the UI is prohibited.

---

# Security Principles

The persistence layer follows these rules:

- Local storage by default
- Least-privilege access
- No unofficial downloads
- No sensitive user information stored unnecessarily
- Read-only access where appropriate
- Controlled write operations

---

# Scalability

The architecture supports future additions without redesign.

Examples include:

- Plugin data
- AI assistant memory
- Enterprise policies
- Cloud synchronization
- Multiple user profiles
- Additional software recipe categories

---

# Future Database Growth

Estimated targets:

SQLite Database

Initial Size

1–5 MB

Normal Usage

10–30 MB

Target Maximum

< 50 MB

Log Storage

Automatic rotation and cleanup

Configuration

< 1 MB

---

# Engineering Rules

1. Every persistent entity must have a defined owner.

2. No module accesses the database directly.

3. All database communication passes through repositories.

4. Temporary analysis data should remain in memory whenever possible.

5. Sensitive user information should never be stored unless absolutely necessary.

6. Official-source references should be stored instead of bundled installers.

---

# Conclusion

The AstraCore database architecture provides a lightweight, secure, and modular persistence layer that supports the application's Software Readiness & Installation Intelligence Platform while remaining consistent with the engineering principles established during earlier phases.