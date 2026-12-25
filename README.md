# 🚀 Advanced Topics in C#

![C#](https://img.shields.io/badge/Language-C%23-239120?style=flat-square&logo=csharp&logoColor=white)
![.NET](https://img.shields.io/badge/Platform-.NET-512BD4?style=flat-square&logo=dotnet&logoColor=white)
![Visual Studio](https://img.shields.io/badge/IDE-Visual%20Studio-5C2D91?style=flat-square&logo=visualstudio&logoColor=white)
![Status](https://img.shields.io/badge/Status-In%20Progress-0078D4?style=flat-square)

A structured repository documenting **advanced C# concepts** through concise notes, runnable console applications, and hands-on challenges—organized under a single Visual Studio solution (`Advanced-Topics-CSharp.slnx`).

---

## 📚 Topics Index

| # | Topic | Folder | Key Focus | Status |
|:-:|:------|:-------|:----------|:------:|
| 01 | **Delegates & Events** | [`01-Delegates-Events`](./01-Delegates-Events/) | Function pointers, multicast delegates, `Action`/`Func`, event patterns | ✅ Active |
| 02 | **Serialization** | [`02-Serialization`](./02-Serialization/) | Converting objects to/from formats (JSON, XML, etc.), DTOs, persistence | ✅ Active |

> *More topics (Async/Await, LINQ internals, Reflection, Generics, etc.) will be added as the repository grows.*

---

## 🗂️ Repository Structure

Each topic lives in its own numbered directory containing a dedicated `README.md` and a standalone console application project so topics never collide on entry points (`Main`).

```text
Advanced-Topics-CSharp/
├── Advanced-Topics-CSharp.slnx
├── README.md
├── .gitignore
│
├── 01-Delegates-Events/
│   ├── README.md
│   └── Delegates-Events/
│       └── ... (Console App & Challenges)
│
└── 02-Serialization/
    ├── README.md
    └── Serialization/
        └── ... (Console App & Challenges)
