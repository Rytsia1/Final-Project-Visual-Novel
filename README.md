# Under the Same Sky (同一片天空下)
### *A 60-day visual novel and life simulation about an Indonesian exchange student in China*

[![Unity](https://img.shields.io/badge/Unity-6000.3.16f1-black?logo=unity&style=flat-square)](https://unity.com/)
[![Render Pipeline](https://img.shields.io/badge/Render%20Pipeline-URP-blue?style=flat-square)](https://unity.com/srp/universal-render-pipeline)
[![Database](https://img.shields.io/badge/Database-SQLite%203-003B57?logo=sqlite&style=flat-square)](https://www.sqlite.org/)
[![Language](https://img.shields.io/badge/Language-C%23%209-239120?style=flat-square)](https://learn.microsoft.com/en-us/dotnet/csharp/)
[![EditMode Tests](https://img.shields.io/badge/EditMode%20Tests-301%2F301%20passed-brightgreen?style=flat-square)](#-testing-and-balancing)
[![Dokumentasi](https://img.shields.io/badge/Dokumentasi-Bahasa%20Indonesia-orange?style=flat-square)](README_ID.md)

---

## 📌 Overview

**Under the Same Sky** (repository codename *Tokimeki-TA*) is an undergraduate thesis project built with Unity 6. The player is **Devano Baskara Pratama**, an Indonesian Software Engineering student on exchange at the fictional Lanwan campus in the fictional coastal city of Canghai, China. Over 60 days, the player keeps up with classes, learns Mandarin, stays healthy, and looks after four relationships.

The core loop takes after Konami's *Tokimeki Memorial*: people you neglect get lonely, and loneliness turns into rumors. Activity effects and stat values are derived from survey data collected for the thesis.

| Content in the database | Count |
| :--- | :---: |
| Activities | 29 (25 derived from the survey) |
| Story and daily events | 99 (94 enabled) |
| Dialogue nodes / options | 2,327 / 422 |
| Balancing parameters | 140 |
| Endings | 3 |

> 📖 **Bahasa Indonesia**: baca [README_ID.md](README_ID.md).

### Project status (22 December 2026)

- **In the game:** the 60-day calendar, midterm and final exams, rumor system, phone, multi-slot saves, and ending selection.
- **Story implemented:** prologue, Days 4 and 6, the main storyline (`ST-MS1` to `ST-MS5`), and Edelweiss's arc (`ST-EA1` to `ST-EA3`).
- **Written, not yet in the game:** the first beat of Yang Mei's arc (`ST-YM1`).
- **Still placeholder:** the ending and epilogue texts.
- **Not yet checked by hand in Play Mode:** the click flow of the two newest activities (`SO-08`, `SO-09`). Their rules are covered by automated tests.

---

## 🎮 Core Mechanics

```mermaid
graph TD
    Morning[Morning block] --> Noon[Afternoon block]
    Noon --> Night[Evening block]
    Night --> EndOfDay[End of day: loneliness, rumors, recovery]
    EndOfDay --> Check{Which day?}
    Check -- Day 30 --> Midterm[Midterm exam]
    Check -- Day 60 --> Final[Final exam and ending]
    Check -- Other days --> Morning
    Midterm --> Morning
```

### Time and activities
Each day has three blocks: *Pagi* (morning), *Siang* (afternoon), and *Malam* (evening). Activities fall into five categories: Academic, Social, Recovery, Errands, and Leave. Calendar periods such as arrival week, the national holiday, and exam weeks change what is available and how much it costs.

### Stats

| Stat | Start | Role |
| :--- | :---: | :--- |
| Physical health (PH) | 100 | Spent by most activities |
| Mental health (MH) | 70 | Drives most status effects |
| Language (LP) | 5 | Mandarin level, shown as an HSK tier; gates errands and halves lab gains below 30 |
| Etiquette (CE) | 10 | Cultural etiquette; gates dialogue and story outcomes |
| Theory (AT) / Practice (AP) | 20 / 20 | Midterm (Day 30): AT ≥ 54 and AP ≥ 52. Final (Day 60): AT ≥ 85 and AP ≥ 83 |

| Status | Condition | Main effect |
| :--- | :---: | :--- |
| Brain Fog | MH < 40 | Gains in language, etiquette, theory, practice, and Guanxi are halved |
| Homesick | MH < 25 | Social activities restore half as much MH |
| Sick | PH < 15 | Morning class is replaced by a leave request; the clinic opens |
| Withdrawn | MH < 15 | Social activities are locked, except greeting someone on Tongxin |
| Burnout | PH or MH reaches 0 | Everything is locked until an emergency rest |

### Relationships, loneliness, and rumors
Each NPC has a Guanxi score (0 to 100), a loneliness value (LN), and a rumor contribution (RC).

- Meeting someone in person resets LN to 0. A day without contact adds 5.
- While an NPC's LN is 90 or higher, their RC rises by 5 per day.
- The global rumor level follows the **highest** RC among all NPCs:

| Level | Highest RC | Effect |
| :---: | :---: | :--- |
| 0 | 0 | None |
| 1 | 1–39 | Guanxi −1 per day with everyone |
| 2 | 40–99 | Level 1, plus PH and MH −1 per day, etiquette gains from social activities halved, and some relationship events locked |
| 3 | 100 | The rumor explodes, once per playthrough: Guanxi −15 with everyone, MH −10, social activities locked for 3 days |

The relationship card shows a **"Sumber rumor"** (rumor source) label on every NPC who is feeding the rumor. These activities lower RC:

| Activity | RC | Notes |
| :--- | :---: | :--- |
| `SO-08` Short talk on campus | −15 | Afternoon, in person; also works for Xiang Bai |
| `SO-09` Evening phone call | −20 | Friends only; does not reduce loneliness |
| `SO-01` Shared meal | −30 | In person |
| `SO-04` Studying together | −50 | Requires etiquette ≥ 40 |

### Phone
The in-game phone runs *Tongxin*, a fictional messaging app. The player can greet friends, ask Edelweiss for information about other characters, write a leave request to the lecturer (greeting, timing, and format all matter), and arrange weekend outings at five venues.

---

## 👥 Characters

| Character | Role | Birthday |
| :--- | :--- | :---: |
| **Devano Baskara Pratama** | Protagonist, Software Engineering exchange student from Indonesia | 15 May |
| **Xiang Bai (向白)** | IT lecturer and Devano's academic advisor | 18 January |
| **Li Haoran (李浩然)** | Classmate and senior member of the IT lab | 11 February |
| **Yang Mei (杨梅)** | High-achieving local student, Edelweiss's close friend | 19 September |
| **Edelweiss Mayori Lenathea** | Double-degree senior and campus information broker | 12 July |

---

## 🎬 Endings

The ending depends on **G** (NPCs with Guanxi ≥ 50), **J** (promises kept minus promises broken), and **R** (final rumor level). Conditions are checked from top to bottom.

| Ending | Condition |
| :--- | :--- |
| `END_E3` Orang Asing (*Stranger*) | R ≥ 2 or G = 0 |
| `END_E1` Dài Wénnuò | G ≥ 2, J ≥ 3, R ≤ 1, the rumor never exploded, and the final exam is passed |
| `END_E2` Tamu yang Sopan (*Polite Guest*) | Everything else |

Each NPC also has an epilogue based on how much of their arc was completed.

---

## 🏛️ Architecture

Game rules are plain C# in the `Tokimemo.Simulation` namespace. The running game and the headless simulator call the same rule classes, so simulation results come from the rules the player actually meets. Content and balancing values live in SQLite.

```mermaid
graph LR
    DB[(game_database.db)] --> Rules[Tokimemo.Simulation: pure rules]
    Rules --> Runtime[Game runtime: managers and UI]
    Rules --> Sim[Headless 60-day simulator]
    Rules --> Tests[NUnit EditMode tests]
```

| Folder | Contents |
| :--- | :--- |
| `Assets/Scripts/Core/Simulation/` | Activity, social, status, calendar, and ending rules |
| `Assets/Scripts/Core/` | Runtime managers: game loop, activities, events, social, saves, music |
| `Assets/Scripts/Database/` | SQLite connection, migrations, and event dataset loading |
| `Assets/Scripts/Dialogue/`, `Assets/Scripts/UI/` | Visual novel dialogue, HUD, phone, activity menu, relationship cards |
| `Assets/Scripts/Editor/` | Tests, simulators, scene builders, and SQL seeds (`Seeds/`) |
| `Assets/StreamingAssets/` | Master database (`game_database.db`) |
| `Assets/AgentDocs/` | Design documents and story scripts ([index](Assets/AgentDocs/README.md)) |
| `Analytics/` | Test results and simulation output, with dated folders per revision |
| `Documents/` | Thesis chapters and earlier reports |

---

## 🧪 Testing and Balancing

**301 of 301 EditMode tests passed** on 22 December 2026 ([summary](Analytics/2026-12-22-so08-so09/test_summary.md)). They include boundary value analysis of the social, rumor, and ending rules, event schedules, and database migrations.

The headless simulator plays seven profiles through all 60 days ([metrics](Analytics/2026-12-22-so08-so09/metrics_revisi.csv)):

| Profile | Midterm | Final | Avg. Guanxi Day 31 / 60 | Highest rumor level | Burnouts | Ending |
| :--- | :---: | :---: | :---: | :---: | :---: | :---: |
| Balanced | Pass | Pass | 82.0 / 88.8 | 0 | 0 | E1 |
| CasualBalanced | Pass | Pass | 76.3 / 88.8 | 0 | 0 | E1 |
| PureSocial | Fail | Fail | 73.0 / 72.3 | 1 | 34 | E2 |
| FocusNpc (Li Haoran) | Pass | Pass | 46.8 / 23.0 | 3 | 0 | E2 |
| FocusNpc (Edelweiss) | Pass | Pass | 46.5 / 23.0 | 3 | 0 | E2 |
| PureAcademic | Pass | Pass | 5.5 / 0.0 | 3 | 41 | E3 |
| Penyendiri (loner) | Pass | Pass | 5.5 / 0.0 | 3 | 1 | E3 |

The profiles do not use `SO-08` or `SO-09`, so these numbers say nothing about the effect of those two activities.

> The BVA report (44 cases) and the four-archetype simulation in [`Documents/`](Documents/README.md) describe an earlier version of the rules. They are kept as a record.

### Running the tests
In the Unity Editor, use **Game Debug → Tes → Run All EditMode Tests**. From the command line, close the Editor first and adjust the path to your Unity installation:

```powershell
& "C:\Program Files\Unity\Hub\Editor\6000.3.16f1\Editor\Unity.exe" -batchmode -projectPath . -runTests -testPlatform EditMode -testResults test-results.xml
```

Running the tests rewrites some tracked files in `Analytics/`. Check `git status` before committing.

### Other editor tools

| Menu | Use |
| :--- | :--- |
| Game Debug → Lompat Cerita | Jump straight to any story event or day, with stats and flags filled in by the simulator. The database is restored when Play stops, so quick saves made during a jump are discarded |
| Game Debug → Simulasi → Simulasi 60 Hari Revisi Sosial (15 Des) | Export the seven-profile simulation |
| Game Debug → Tes → Event Condition Test Runner | Check event conditions in a window |
| Game Debug → Simulasi → Balancing Analytics Reporter | View telemetry |
| Game Debug → Bangun UI → Semua UI | Rebuild all UI |
| Game Debug → Data → Reset Local Database | Discard the local runtime database |

---

## 🚀 Getting Started

**Requirements:** Windows 10 or 11, Unity `6000.3.16f1`, and [Git LFS](https://git-lfs.com/). Images, fonts, audio, and native libraries are stored in LFS, so install it before cloning.

```powershell
git lfs install
```

```powershell
git clone https://github.com/Rytsia1/Final-Project-Visual-Novel.git
```

1. In Unity Hub, choose **Add → Add project from disk** and select the cloned folder.
2. Open `Assets/Scenes/MainMenuScene.unity`.
3. Press **Play**, then choose **Cerita Baru** (New Story).

On first launch the game copies the master database to `Application.persistentDataPath`. Saves are stored in that copy.

### Controls

| Input | Action |
| :--- | :--- |
| Left click | Choose activities, dialogue options, and phone apps |
| <kbd>Space</kbd> / <kbd>Enter</kbd> | Advance dialogue |
| <kbd>1</kbd>, <kbd>2</kbd>, … | Pick a dialogue option |
| <kbd>Esc</kbd> | Close the phone, backlog, or status window |
| <kbd>F5</kbd> / <kbd>F6</kbd> | Quick save / quick load |

<details>
<summary>Debug shortcuts (Unity Editor only)</summary>

| Key | Action |
| :---: | :--- |
| <kbd>Shift</kbd>+<kbd>1</kbd> | Run `AK-04` (study Mandarin vocabulary) |
| <kbd>Shift</kbd>+<kbd>2</kbd> | Run `SO-01` (shared meal) with Li Haoran |
| <kbd>Shift</kbd>+<kbd>Space</kbd> | Skip the current block |
| <kbd>F1</kbd> / <kbd>F2</kbd> / <kbd>F3</kbd> | Stat presets for dialogue routes C / B / A |
| <kbd>F4</kbd> | Trigger burnout |
| <kbd>F8</kbd> | Evaluate events now |
| <kbd>F9</kbd> / <kbd>F10</kbd> / <kbd>F11</kbd> | Simulate PureAcademic / PureSocial / Balanced |
| <kbd>F12</kbd> | Export telemetry to CSV |

</details>

---

## 📚 Author

- **Author**: Dio ([@Rytsia1](https://github.com/Rytsia1))
- **Contact**: `dioakazenith@gmail.com`
- **Repository**: [Rytsia1/Final-Project-Visual-Novel](https://github.com/Rytsia1/Final-Project-Visual-Novel)
- **Context**: undergraduate thesis (*Tugas Akhir*) in Informatics / Computer Science

## 📄 License

MIT License: free to use for academic, research, and non-commercial game development studies.
