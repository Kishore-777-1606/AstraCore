# AstraCore
# Entity Model

Version: 1.4

---

# Purpose

This document defines the core business entities used throughout AstraCore.

Entities represent the information managed by the platform and form the foundation for the database schema, repositories, and domain models.

---

# Entity Design Principles

- One entity = One responsibility
- Avoid duplicate information
- Use unique identifiers
- Support future expansion
- Keep entities independent
- Business-focused, not database-focused

---

# Core Entities

## Software

Represents software analyzed by AstraCore.

Attributes

- Software ID
- Name
- Vendor
- Version
- Category
- Installer Type
- Executable Name
- Official Website
- Support Status

---

## Software Recipe

Represents the knowledge required to evaluate software readiness.

Attributes

- Recipe ID
- Software ID
- Minimum OS
- Supported Architectures
- Required RAM
- Required Storage
- Required Runtime
- Required Drivers
- Required Dependencies
- Official Download Links

---

## System Snapshot

Represents the current state of the user's computer during analysis.

Attributes

- Snapshot ID
- Scan Time
- Windows Version
- CPU
- RAM
- GPU
- Storage
- Installed Runtimes
- Installed Drivers

---

## Readiness Report

Represents the final analysis result.

Attributes

- Report ID
- Scan ID
- Software ID
- Readiness Score
- Overall Status
- Summary
- Generated Time

---

## Recommendation

Represents suggested actions for the user.

Attributes

- Recommendation ID
- Report ID
- Type
- Priority
- Description
- Official Resource Link

---

## Scan Session

Represents one complete readiness analysis.

Attributes

- Session ID
- Start Time
- End Time
- Trigger Source
- Duration
- Status

---

## Notification

Represents user notifications.

Attributes

- Notification ID
- Type
- Title
- Message
- Created Time
- Read Status

---

## User Settings

Represents application preferences.

Attributes

- Theme
- Language
- Startup
- Silent Guardian
- Notification Preferences
- Privacy Settings

---

## Activity Log

Represents important application events.

Attributes

- Log ID
- Timestamp
- Severity
- Component
- Message

---

# Entity Relationships

```text
Software
     │
     ▼
Software Recipe
     │
     ▼
Readiness Report
     │
     ▼
Recommendation

────────────────────

Scan Session

↓

System Snapshot

↓

Readiness Report

────────────────────

User Settings

↓

Application

────────────────────

Activity Log

↓

Diagnostics
```

---

# Ownership Matrix

| Entity | Owner |
|---------|-------|
| Software | Software Identification Engine |
| Software Recipe | Recipe Engine |
| System Snapshot | Context Engine |
| Scan Session | Background Service |
| Readiness Report | Report Engine |
| Recommendation | Recommendation Engine |
| Notification | Notification Engine |
| User Settings | Settings Module |
| Activity Log | Logging System |

---

# Future Entities

Reserved for:

- Plugin
- Enterprise Policy
- Cloud Account
- Device Profile
- AI Knowledge Base

---

# Conclusion

The Entity Model establishes a consistent business language for AstraCore and serves as the foundation for database design, repositories, and application logic.