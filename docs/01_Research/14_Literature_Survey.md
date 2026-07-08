# AstraCore — Literature Survey

---

# Objective

Study existing research, technologies, and software approaches related to system readiness, software compatibility, dependency management, and Windows system analysis.

---

# Research Area 1 – Hardware Detection

Overview:

Modern operating systems expose hardware information through APIs and management interfaces such as Windows Management Instrumentation (WMI).

Observations:

- Accurate hardware detection is well understood.
- Existing tools mainly report hardware specifications.
- Limited guidance is provided to users.

---

# Research Area 2 – Software Compatibility

Overview:

Compatibility tools compare hardware specifications with software requirements.

Observations:

- Most tools focus on games.
- Comparisons are often manual.
- Little support exists for productivity, AI, and development software.

---

# Research Area 3 – Dependency Management

Overview:

Modern applications depend on runtimes, frameworks, drivers, and operating system features.

Examples include:

- Microsoft Visual C++
- .NET Runtime
- DirectX
- Vulkan
- Java
- Python
- CUDA Toolkit
- Windows Features
- GPU Drivers

Observations:

Users often discover missing dependencies only during installation.

---

# Research Area 4 – Installation Guidance

Overview:

Official documentation explains installation requirements but usually requires users to search manually.

Observations:

Guidance is fragmented across documentation, forums, and videos.

---

# Research Area 5 – Decision Support Systems

Overview:

Decision Support Systems help users make informed choices by analyzing multiple factors and presenting recommendations.

Observations:

Applying this concept to Windows software readiness remains an opportunity.

---

# Summary of Existing Research

Current research provides effective solutions for:

- Hardware detection
- Compatibility checking
- Dependency management

However, these capabilities are generally implemented separately.

---

# Identified Research Gap

There is limited research on unified Windows-native platforms that combine:

- Hardware Analysis
- Dependency Verification
- Readiness Evaluation
- Installation Guidance
- Explainable Recommendations

within a single user workflow.

---

# AstraCore Contribution

AstraCore proposes an integrated Software Readiness & Installation Intelligence Platform that combines these research areas into a unified experience focused on helping users prepare, install, and successfully launch software.

---

# Conclusion

The literature indicates strong foundations for individual technologies but highlights an opportunity for integrating them into a proactive readiness platform that improves the software installation experience.