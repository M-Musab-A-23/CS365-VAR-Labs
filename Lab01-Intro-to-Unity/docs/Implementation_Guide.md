# Lab 01 Implementation Guide

Unity Hub + Unity 6.3 LTS on Windows (macOS/Linux are the same apart from Cmd instead of Ctrl).

---

## 1. Unity ID and licence
1. Create a Unity ID at **id.unity.com** (or sign in with Google/Apple).
2. Download and install **Unity Hub** from unity.com/download.
3. Open Hub → sign in (avatar, top-right).
4. **Settings (gear) → Licenses → Add license → Get a free personal license** → agree.
5. The Licenses page now shows **Personal** with an activation date.

![](../media/screenshots/03_hub_license_personal_active.jpg)

## 2. Explore Unity Hub
- Left sidebar: **Get set up**, **Projects**, **Templates**, **Installs**. Top-right: learn, notifications, settings (gear), account.
- **Settings** (gear): Licenses, Projects (default location), Installs (editor folder), Appearance, Advanced.

### Install the editor
1. **Installs → Install Editor** → *Official releases* → **Unity 6.3 LTS (6000.3.xxf1)** → **Install**.
2. Pick modules: **Microsoft Visual Studio** (optional, or use VS Code), **Windows Build Support**, and **Android Build Support** with **OpenJDK** and **Android SDK & NDK Tools** (needed from Lab 04).
3. Later, add modules with **Manage → Add modules**.

![](../media/screenshots/01_hub_installs_unity6_3.jpg)
![](../media/screenshots/02_hub_installed_modules.jpg)

### Create a project
1. **Projects → New project**.
2. **Editor version**: 6000.3.xx LTS.
3. Template **Universal 3D** (URP, used in every lab).
4. **Project name** `Lab01_Intro`, **Location** e.g. `D:\VAR_Lab01`.
5. **Create project**. The first import takes a few minutes.

![](../media/screenshots/05_hub_new_project_universal3d.jpg)
![](../media/screenshots/04_hub_projects.jpg)

## 3. The editor interface

| # | Window | What it is for |
|---|---|---|
| 1 | **Toolbar** (top) | Account, Asset Store, Play/Pause/Step, Undo History, Search, Layers, Layout, cloud/version control |
| 2 | **Hierarchy** (left) | Text list of every GameObject in the open scene; nesting shows parent → child |
| 3 | **Scene view** (centre) | Edit the world: navigate, select, move/rotate/scale; tool overlay on the left, view options on top |
| 4 | **Game view** (tab next to Scene) | What the Camera renders; Play mode runs here |
| 5 | **Inspector** (right) | Properties of the selected object: Transform and every component |
| 6 | **Project** (bottom) | All assets in the project (`Assets/`, `Packages/`) |
| 7 | **Console** (tab next to Project) | Logs, warnings and errors |
| 8 | **Status bar** (very bottom) | Last console message, progress of background tasks (e.g. *Building assets search index*), quick settings |

![](../media/screenshots/06_editor_default_layout.jpg)

### Layouts
Toolbar **Layout** dropdown (or **Window → Layouts**): *2 by 3*, *4 Split*, *Default*, *Tall*, *Wide*. Drag any window tab to dock it elsewhere; **Save Layout…** to keep your own.

| 2 by 3 | 4 Split |
|---|---|
| ![](../media/screenshots/07_editor_layout_2by3.jpg) | ![](../media/screenshots/08_editor_layout_4split.jpg) |

## 4. Coordinate system and the gizmo
- Unity is **Y-up, left-handed**: X red → right, Y green → up, Z blue → forward.
- The **Scene gizmo** (top-right of the Scene view): click a cone to look down that axis (e.g. green Y = top view), click the centre cube or the *Persp/Iso* label to switch **Perspective ↔ Isometric** (orthographic: parallel lines stay parallel, no depth shrink). Right-click it for the same options in a menu.

![](../media/screenshots/09_scene_gizmo_isometric.jpg)

## 5. Scene-view navigation

| Action | Mouse / keys |
|---|---|
| Look around | Hold **RMB** and drag |
| Frame an object | **F**, or double-click it in the Hierarchy |
| Orbit | **Alt + LMB** drag |
| Zoom | Scroll wheel, or **Alt + RMB** drag |
| Fly | Hold **RMB** + **W/A/S/D**, **Q/E** down/up, **Shift** faster |
| Pan | MMB drag, or **Q** (View tool) + LMB |
| Undo / Save | **Ctrl + Z** / **Ctrl + S** |

**Looking around** keeps your position and turns your head. **Orbiting** keeps the focus point and moves you around it.

## 6. Import the sample scene
**Assets → Import Package → Custom Package…** → choose the `.unitypackage` from the course → **Import**. Media files can be dragged straight into the Project window.

## 7–9. Practise with the sample
- In the Hierarchy find **Character** and double-click each child to frame it.
- Hold RMB and press **W** (forward). **A/D** strafe left/right, **S** moves back.
- Select *Character* → **F** → **Alt + LMB** drag to orbit around it.

## Create some objects
*GameObject → 3D Object → Plane / Cube / Sphere / Capsule / Cylinder*. Select one and change **Position / Rotation / Scale** in the Inspector, or with **W** (move), **E** (rotate), **R** (scale) in the Scene view. Press **Play** to see them through the camera in the Game view.

![](../media/screenshots/10_play_mode_game_view_console.jpg)

---

## Task 1 and Task 2 answers
See the [README](../README.md#task-1-features-marked-by-the-green-arrows): green-arrow features (Layout dropdown, Console tab, window Lock/⋮ menu, Scene gizmo), five Toolbar tools, Scene vs Game view, and Scene vs Project.

## Deliverable
One report with uncropped screenshots of the installed editor, the active licence and the interface in your chosen layout, plus the Task 1 and Task 2 answers, saved as *Name_RegNo* and uploaded to LMS.
