# AstraCore
# Data Storage Strategy

Version: 1.4

---

# Purpose

This document defines how every type of information within AstraCore is stored, managed, and maintained.

The objective is to ensure consistent, efficient, and secure data management throughout the application.

---

# Storage Principles

AstraCore follows these principles:

- Store only what is necessary.
- Keep temporary data in memory.
- Store structured data in SQLite.
- Store configuration in JSON.
- Store diagnostics separately.
- Avoid duplicate data.
- Minimize disk usage.

---

# Storage Layers

## Memory Cache

Purpose

Temporary runtime information.

Examples

- Current scan session
- Active analysis
- Temporary recommendations
- UI state

Persistence

Lost when AstraCore closes.

---

## SQLite Database

Purpose

Structured persistent data.

Examples

- Scan history
- Reports
- Software recipes
- Notification history
- Installed software cache

Persistence

Permanent until deleted.

---

## JSON Configuration

Purpose

Application configuration.

Examples

- User preferences
- Theme
- Language
- Startup options
- Silent Guardian settings

Persistence

Permanent.

Human-readable.

---

## Log Files

Purpose

Diagnostics and troubleshooting.

Examples

- Errors
- Warnings
- Background service activity
- Performance events

Persistence

Rotated automatically.

---

# Storage Decision Matrix

| Data | Storage | Reason |
|------|---------|--------|
| User Settings | JSON | Editable configuration |
| Scan Session | Memory | Temporary |
| Scan History | SQLite | Queryable |
| Readiness Reports | SQLite | Persistent |
| Recipes | SQLite | Indexed lookup |
| Notifications | SQLite | History |
| Logs | Log Files | Diagnostics |
| Temporary Cache | Memory | Performance |

---

# Data Lifetime

Session Data

↓

Memory

↓

Discard after application closes.

---

History

↓

SQLite

↓

Retained until user deletes.

---

Logs

↓

Log Files

↓

Automatically cleaned after retention period.

---

Configuration

↓

JSON

↓

Retained across application updates.

---

# Storage Rules

1. No module stores data directly.

2. All persistence passes through repositories.

3. Do not duplicate the same information.

4. Cache only when performance benefits.

5. Store official download links—not installers.

6. Delete obsolete temporary data immediately.

---

# Data Retention Policy

Scan History

User-controlled.

Reports

User-controlled.

Logs

Automatic cleanup after configured retention period.

Temporary Cache

Cleared automatically.

Configuration

Retained until reset.

---

# Performance Targets

Configuration Load

< 100 ms

Database Startup

< 500 ms

Memory Cache Access

Near-instant

Database Queries

Optimized using indexes where appropriate.

---

# Future Expansion

Supports:

- Plugin storage
- AI memory
- Cloud synchronization
- Enterprise policies
- Multiple profiles

---

# Conclusion

The Data Storage Strategy ensures that AstraCore stores information in the most appropriate location while maintaining performance, privacy, and long-term maintainability.