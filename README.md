<div align="center">

<img src="assets/banner.svg?v=2" alt="C# Learning" width="100%">

![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![C#](https://img.shields.io/badge/C%23-68217A?style=for-the-badge&logoColor=white)
![Rider](https://img.shields.io/badge/Rider-000000?style=for-the-badge&logo=rider&logoColor=white)
![macOS](https://img.shields.io/badge/macOS-1A1030?style=for-the-badge&logo=apple&logoColor=white)
![Status](https://img.shields.io/badge/Status-In_Progress-8B5CF6?style=for-the-badge)

</div>

---

# csharp-learning — the code I write while learning C#

Two axes, deliberately different. `uni/` runs chronologically — the order is set by the
lecturer, not by me. `learning/` runs thematically, at my own pace. Merging them into a
single numbering would mean bending my own pace to somebody else's timetable, so they sit
apart and never overlap.

---

## 🎓 Labs

| № | Topic | What it practises | Tasks |
|---|---|---|---|
| 01 | Linear algorithms, branching | if/else, switch expression, parsing input | ✅ 8 / 8 |
| 02 | Branching and loops | for and while, integer arithmetic, divisibility rules | ✅ 12 / 12 |
| 03 | Arrays and methods | int[] and [,] matrices, extracting logic into static methods | ✅ 10 / 10 |
| 04 | Classes and objects | classes, constructor overloads, read-only properties, const members | ✅ 6 / 6 |
| 05 | Inheritance and polymorphism | base and derived classes, virtual/override, abstract classes, interfaces | ✅ 3 / 3 |
| 06 | Collections | Dictionary, Stack for undo/redo, Queue, HashSet | ✅ 3 / 3 |
| 07 | Exceptions and design patterns | try/catch/finally, throwing exceptions, interface-based price rules | ✅ 4 / 4 |

---

## 🧩 Projects

Bigger programs that grow past a single task live in their own repositories, so their
history isn't mixed in with the labs.

| Project | What it practises | Repo | Status |
|---|---|---|---|
| Tetris (console) | classes working together, game loop, later inheritance and polymorphism | separate repo → [tetris](https://github.com/artemlehotskyi/tetris) | 🔨 in progress |

---

## 🗂 Structure

```
csharp-learning/
├── assets/              — repository banner
├── uni/
│   └── labs/
│       ├── lab01/       — one lab = one folder
│       │   └── task01/  — one task = one standalone project
│       ├── lab02/
│       ├── lab03/
│       ├── lab04/
│       ├── lab05/
│       ├── lab06/
│       └── lab07/
└── learning/
    ├── 01-basics/       — types, expressions, control flow
    ├── 02-oop/          — classes, interfaces, inheritance
    └── 03-collections/  — List, Dictionary, LINQ
```

Folder numbering in `learning/` is two digits with a hyphen, so that sorting by name matches
the order I work through them and doesn't break at the tenth topic.

---

## 🛠 Stack

| | |
|---|---|
| Runtime | .NET 10.0 |
| IDE | JetBrains Rider |
| OS | macOS |
