# AstraCore
# Database Schema Design

Version: 1.4

---

# Purpose

This document defines the logical database schema for AstraCore.

It converts the business entities into a structured relational database design while maintaining flexibility, performance, and scalability.

The schema is implementation-independent and serves as the reference for future SQLite development.

---

# Database Philosophy

The schema is designed to be:

- Normalized
- Lightweight
- Modular
- Easy to extend
- Optimized for read-heavy workloads
- Offline-first

---

# Planned Tables

## Software

Purpose

Stores software recognized by AstraCore.

Primary Key

SoftwareId

Important Fields

- Name
- Vendor
- Version
- Category
- ExecutableName
- OfficialWebsite

---

## SoftwareRecipes

Purpose

Stores software readiness requirements.

Primary Key

RecipeId

Foreign Key

SoftwareId

Important Fields

- MinimumOS
- MinimumRAM
- MinimumStorage
- RequiredRuntime
- RequiredDrivers
- RequiredDependencies

---

## ScanSessions

Purpose

Represents one complete readiness scan.

Primary Key

SessionId

Important Fields

- StartTime
- EndTime
- TriggerSource
- Duration
- Status

---

## SystemSnapshots

Purpose

Stores system information collected during a scan.

Primary Key

SnapshotId

Foreign Key

SessionId

Important Fields

- CPU
- GPU
- RAM
- WindowsVersion
- Storage
- InstalledRuntimes

---

## ReadinessReports

Purpose

Stores completed readiness analysis.

Primary Key

ReportId

Foreign Keys

- SessionId
- SoftwareId

Important Fields

- ReadinessScore
- OverallStatus
- Summary
- GeneratedTime

---

## Recommendations

Purpose

Stores actions recommended to the user.

Primary Key

RecommendationId

Foreign Key

ReportId

Important Fields

- Type
- Priority
- Description
- OfficialResource

---

## Notifications

Purpose

Stores notification history.

Primary Key

NotificationId

Important Fields

- Title
- Message
- Type
- CreatedTime
- IsRead

---

## ResourceCatalog

Purpose

Stores official download resources.

Primary Key

ResourceId

Important Fields

- Vendor
- ResourceName
- Version
- Category
- OfficialURL
- VerificationStatus

---

# Relationship Overview

Software

↓

SoftwareRecipes

↓

ReadinessReports

↓

Recommendations

────────────────────────

ScanSessions

↓

SystemSnapshots

↓

ReadinessReports

────────────────────────

ResourceCatalog

↓

Recommendations

---

# Naming Conventions

Tables

PascalCase

Primary Keys

<Table>NameId

Foreign Keys

<Entity>NameId

Boolean

IsEnabled

IsRead

HasUpdates

Date

CreatedTime

UpdatedTime

ScanTime

---

# Index Strategy

Create indexes for:

- Software Name
- Vendor
- Executable Name
- Recipe Lookup
- Report Date
- Session Date
- Notification Status

These indexes optimize common queries.

---

# Data Integrity Rules

- Every report belongs to one scan session.
- Every recommendation belongs to one report.
- Every recipe belongs to one software entry.
- Foreign key constraints must be enforced.
- No orphan records.

---

# Future Tables

Reserved for:

- PluginCatalog
- EnterprisePolicies
- CloudProfiles
- AIKnowledge
- DeviceProfiles

---

# Conclusion

The schema provides a scalable and maintainable relational design that supports AstraCore's Software Readiness Platform while remaining efficient for local SQLite storage.