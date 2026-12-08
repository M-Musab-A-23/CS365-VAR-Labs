# Lab 01: Introduction to Virtual Environment Development

**Unity Hub, the Unity Editor interface and Unity's coordinate system**: CS-365 Virtual and Augmented Reality, NUST SEECS (Fall 2026)

![Unity](https://img.shields.io/badge/Unity-6.3%20LTS-black?logo=unity)
![Hub](https://img.shields.io/badge/Unity%20Hub-3.x-lightgrey)
![URP](https://img.shields.io/badge/Template-Universal%203D-blue)

This first lab sets up the tools for the rest of the course: a **Unity ID and Personal licence**, **Unity Hub**, the **Unity 6.3 LTS** editor, and a first **Universal 3D (URP)** project. It then tours the editor (Toolbar, Hierarchy, Scene, Game, Inspector, Project, Console, status bar), its **layouts** (Default, 2 by 3, 4 Split), the **Y-up coordinate system** with the Scene gizmo (perspective vs. isometric), and **Scene-view navigation**.

![Default layout](media/screenshots/06_editor_default_layout.jpg)

---

## Contents

| Path | What it is |
|---|---|
| [`docs/Lab01_Manual.pdf`](docs/Lab01_Manual.pdf) | The original lab manual |
| [`docs/Implementation_Guide.md`](docs/Implementation_Guide.md) | Every step from licence activation to navigation, plus full answers to Task 1 and Task 2 |
| [`media/screenshots/`](media/screenshots) | 10 uncropped screenshots: Hub installs, modules, licence, projects, new project, and the editor in three layouts, isometric view and Play mode |

---

## Setup used

| Item | Value |
|---|---|
| Unity Hub | 3.22.6 |
| Editor | **Unity 6.3 LTS (6000.3.24f1)** |
| Modules | Android Build Support + OpenJDK + Android SDK & NDK Tools, Windows build support |
| Licence | **Unity Personal**, active |
| Project | `Lab01_Intro`, template **Universal 3D**, location `D:\VAR_Lab01` |

| Installed editor | Personal licence active |
|---|---|
| ![](media/screenshots/01_hub_installs_unity6_3.jpg) | ![](media/screenshots/03_hub_license_personal_active.jpg) |

---

## Task 1: features marked by the green arrows

| Marker in the manual's figure | Feature | What it does |
|---|---|---|
| Green arrow, top-right | **Layout** dropdown (Toolbar) | Switches the arrangement of editor windows (*Default, 2 by 3, 4 Split, Tall, Wide*), saves your own layout, or resets all layouts. |
| Green arrow, bottom-left | **Console** tab | Shows `Debug.Log` messages, warnings and errors (compile errors in red). *Clear, Collapse, Error Pause* and the info/warning/error filters are in its header. |
| Green arrow, bottom-right | **Lock** and **⋮ (More Items)** of the Project window | The padlock keeps the window showing the current folder/selection; ⋮ adds tabs, maximises, closes the tab or switches one/two-column view. Every window has these two buttons. |
| Orange circle | **Scene gizmo** (Orientation overlay) | Shows the Scene camera's orientation (X red, **Y green = up**, Z blue). Click an axis to look along it, click the centre cube or the label to toggle **Perspective ↔ Isometric**, right-click for the view menu. |
| Red frames | The main windows | Toolbar, Hierarchy, Scene/Game, Inspector, Project/Console (see the guide). |

## Task 2

**Five Toolbar tools**

| Tool | Function |
|---|---|
| **Play / Pause / Step** | Enter Play mode, pause it, or advance one frame. Changes made in Play mode are undone when you stop. |
| **Unity Account** (initials) | Sign in/out, manage the Unity ID and licence. |
| **Asset Store** | Open the store to get packages and assets. |
| **Undo History** | List of recent actions; jump back to any of them. |
| **Search** (magnifier) | Unity Search across assets, scene objects, menus and settings. |
| **Layers** | Show/hide or lock layers in the Scene view. |
| **Layout** | Choose or save window layouts. |
| **Version Control / Cloud** | Unity Version Control and cloud services. |

**Scene view vs Game view**: the **Scene view** is the editing camera: you fly around freely, select, move, rotate and scale objects and see gizmos. The **Game view** shows only what the scene's **Camera** renders, exactly as the player will see it; it is where Play mode runs and you can't edit objects there.

**Scene vs Project**: a **Scene** (`.unity` file) is one level or environment: the set of GameObjects with their components and positions. A **Project** is the whole folder that Unity Hub opens: all scenes, assets (models, textures, scripts, prefabs), packages and settings. One project contains many scenes.

---

## Layouts and coordinate system

| 2 by 3 | 4 Split (Top, Front, Right, Persp) | Isometric |
|---|---|---|
| ![](media/screenshots/07_editor_layout_2by3.jpg) | ![](media/screenshots/08_editor_layout_4split.jpg) | ![](media/screenshots/09_scene_gizmo_isometric.jpg) |

Unity uses a **left-handed, Y-up** system: **X** right (red), **Y** up (green), **Z** forward (blue). A Cube at (−2.5, 0.5, 0) sits 2.5 m left of the origin with its bottom on the ground, because a default cube is 1 m tall and its pivot is in the centre.

---

## How to reproduce

Follow [`docs/Implementation_Guide.md`](docs/Implementation_Guide.md). No packages or scripts are needed. The shapes in the screenshots are plain primitives (*GameObject → 3D Object → Plane / Cube / Sphere / Capsule / Cylinder*) under an empty `Shapes` object.

---

## Author

**Muhammad Musab Abdullah**, BESE 14-A, NUST SEECS
Lab Instructor: Mr. Moeed Ahmed · Course Instructor: Dr. Shahzad Rasool
[GitHub @M-Musab-A-23](https://github.com/M-Musab-A-23) · [LinkedIn](https://linkedin.com/in/muhammadmusababdullah)
