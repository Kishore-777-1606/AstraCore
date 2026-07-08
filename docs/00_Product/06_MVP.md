# AstraCore — MVP Scope

---

# MVP Goal

Deliver a lightweight Windows-native desktop assistant that helps users determine whether their computer can run supported software before installation by providing automatic compatibility analysis and understandable recommendations.

---

# Version 1 Features (Must Have)

## Core System

- Windows Native Desktop Application
- Background Service
- System Tray Support
- Lightweight Resource Usage
- Local SQLite Database
- Offline-first Design

---

## Hardware Analysis

- CPU Detection
- GPU Detection
- RAM Detection
- Storage Detection
- Windows Version
- DirectX Version

---

## Software Detection

Priority 1
- Detect supported installer (.exe/.msi) launches

Priority 2
- Monitor supported installation attempts

---

## Compatibility Engine

- Requirement Matching
- Hardware Comparison
- Compatibility Score
- Bottleneck Detection
- Basic Performance Prediction

---

## Notification System

- Real-time Compatibility Notification
- Storage Warnings
- RAM Warnings
- Unsupported Hardware Alerts

---

## Dashboard

- System Overview
- Scan History
- Compatibility Reports
- Recommendation History

---

# Version 1.5

- Browser Extension (Chrome/Edge)
- Detect Download Intent
- Browser-to-Desktop Communication

---

# Version 2

- AI Recommendation Engine
- Live Requirement Updates
- Automatic Requirement Synchronization
- Local AI Assistant (Optional)
- Plugin Support

---

# Version 3

- Community Compatibility Database
- Benchmark Sharing
- Enterprise Mode
- Cloud Synchronization
- Cross-platform Support

---

# Out of Scope (Version 1)

- User Accounts
- Cloud Storage
- Paid Features
- Marketplace
- Automatic Driver Installation
- Game Launcher
- Benchmark Leaderboards
- Chatbot
- Mobile Application

---

# Success Criteria

A user downloads or launches a supported installer.

↓

AstraCore detects it.

↓

Scans the PC.

↓

Compares requirements.

↓

Displays an accurate recommendation.

↓

User confidently decides whether to continue.