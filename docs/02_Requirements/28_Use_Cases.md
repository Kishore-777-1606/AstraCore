# AstraCore
## Use Cases

Version: 1.2

---

# Purpose

This document defines the primary use cases for AstraCore Version 1.

Each use case describes how users interact with the system to accomplish specific goals.

---

# Actor Definitions

Primary Actor

- Windows User

Secondary Actors

- Windows Operating System
- Background Service
- Official Vendor Websites

---

# UC-001 — Analyze Software Readiness

## Actor

Windows User

## Goal

Determine whether the selected software is ready to install.

## Preconditions

- AstraCore is installed.
- Supported software is selected.

## Main Flow

1. User selects or opens software.
2. AstraCore identifies the application.
3. Software recipe is loaded.
4. Hardware is analyzed.
5. Operating system is analyzed.
6. Dependencies are verified.
7. Drivers are verified.
8. Readiness score is calculated.
9. Results are displayed.

## Alternative Flow

Unsupported software detected.

↓

Notify user that no readiness profile is available.

## Postcondition

A readiness report is generated.

---

# UC-002 — Fix Missing Dependencies

## Goal

Guide the user to resolve missing requirements.

## Main Flow

1. Missing dependency detected.
2. Explanation displayed.
3. Official download resource presented.
4. User installs dependency.
5. User rescans system.
6. Readiness report updated.

---

# UC-003 — View System Overview

## Goal

Review hardware and operating system information.

## Main Flow

1. User opens System Overview.
2. AstraCore retrieves hardware details.
3. Information is displayed.

---

# UC-004 — View Readiness Report

## Goal

Review the complete readiness analysis.

## Main Flow

1. User opens Reports.
2. Existing report is loaded.
3. Readiness score displayed.
4. Recommendations displayed.
5. User exports report (future).

---

# UC-005 — Silent Guardian Notification

## Goal

Receive assistance only when necessary.

## Preconditions

Background Service enabled.

## Main Flow

1. Installer detected.
2. Quick readiness analysis.
3. If ready:
   - No notification.
4. If action required:
   - Notify user.
   - Open Installation Center.

---

# UC-006 — Switch Operating Mode

## Goal

Change between Beginner and Advanced Mode.

## Main Flow

1. User opens Settings.
2. User selects preferred mode.
3. AstraCore saves preference.
4. Interface updates.
5. Analysis remains unchanged.

---

# UC-007 — Review Scan History

## Goal

Review previous analyses.

## Main Flow

1. User opens History.
2. Previous scans are listed.
3. User selects a scan.
4. Historical report is displayed.

---

# Relationship to Requirements

Each use case traces back to:

- User Stories
- Functional Requirements
- Modules
- Engines

---

# Future Use Cases

Reserved for:

- Browser integration
- AI Assistant
- Plugin Marketplace
- Enterprise Management

---

# Conclusion

These Use Cases define the expected user interactions with AstraCore and provide a foundation for architecture, UI design, implementation, and testing.