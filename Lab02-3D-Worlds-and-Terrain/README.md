# Lab 02: Building and Navigating 3D Worlds in Unity

**Scene Handling, Object Transformation and 3D Environment Design**: CS-365 Virtual and Augmented Reality, NUST SEECS (Fall 2026)

![Unity](https://img.shields.io/badge/Unity-6.3%20LTS-black?logo=unity)
![URP](https://img.shields.io/badge/Render%20Pipeline-URP-blue)

This lab covers the basics of building a 3D world in Unity: creating and loading scenes, moving, rotating and scaling objects through their **Transform**, how a **parent-child hierarchy** passes transforms down to its children, sculpting and painting **terrain**, adding **vegetation**, a **skybox** and lighting, exporting a scene as a **.unitypackage**, and making a **Windows build**.

Two tasks were completed:

1. **Task 1: a tower crane** built only from Unity's default primitives, nested six levels deep so that rotating one part moves everything attached to it.
2. **Task 2: a Machu Picchu terrain environment**: two connected 500 × 500 m terrains with a sculpted ridge, a levelled citadel plateau, stepped terraces, a cave hole, three painted textures, two kinds of trees, a directional sun, a procedural skybox and fog.

![Terrain environment](media/screenshots/04_terrain_environment.jpg)

---

## Contents

| Path | What it is |
|---|---|
| [`docs/Lab02_Manual.pdf`](docs/Lab02_Manual.pdf) | The original lab manual |
| [`docs/Implementation_Guide.md`](docs/Implementation_Guide.md) | Step-by-step walkthrough of every manual section and both tasks, with exact values |
| [`media/screenshots/`](media/screenshots) | Uncropped Unity screenshots of both tasks |
| [`report/Lab02_Report.pdf`](report/Lab02_Report.pdf) | Final lab report |

---

## Objectives

- Create, open and save scenes, and customise the editor layout
- Navigate the Scene view (View tool, orbit, zoom, flythrough, arrow keys, perspective / isometric)
- Create GameObjects and change their position, rotation and scale
- Understand Unity's **Y-up** coordinate system and **local vs. world** transforms
- Build multi-level parent-child models
- Sculpt, texture and plant vegetation on a **Terrain**, and join neighbouring terrains
- Apply a **skybox** and lighting
- Export and import **custom packages**, and generate a **Windows build**

## Requirements

- Unity Hub + **Unity 6.3 LTS** (built with 6000.3.24f1), **Universal 3D (URP)** template
- Windows Build Support module (for Section 4)
- Any skybox material (a built-in **Skybox/Procedural** material is enough)

---

## What was built

### Task 1: Tower crane (parent → child → sub-child)

```
Crane
├── Base            (Platform, Ballast Block Left/Right, Anchor Frame)
├── Tower           (Mast, Mast Collar, Ladder)
└── Slewing Unit
     ├── Turntable
     ├── Cabin      (Cabin Body, Cabin Window)
     └── Jib
          ├── Main Jib, Jib Rail, Counter Jib, Counterweight, Tower Apex, Fore Stay, Back Stay
          └── Trolley
               ├── Trolley Body, Hoist Cable
               └── Hook Block (Block Body, Hook)
```

- Six levels deep: **Crane → Slewing Unit → Jib → Trolley → Hook Block → Hook**.
- Every *group* (Base, Tower, Slewing Unit, Cabin, Jib, Trolley, Hook Block) is an **empty GameObject** with scale (1, 1, 1). The scaled cubes and cylinders are always the **leaves**, so no child inherits a stretched (non-uniform) scale.
- Six URP Lit materials: crane yellow, dark steel, warning red, blue glass, grey steel, concrete.
- Rotating **Slewing Unit** 42° on Y turns the cabin, jib, counterweight, trolley and hook with it, which shows that child transforms are relative to their parent.

| Full hierarchy | Jib's local transform | Slewing Unit rotated 42° |
|---|---|---|
| ![](media/screenshots/01_crane_full_hierarchy.jpg) | ![](media/screenshots/02_jib_local_transform.jpg) | ![](media/screenshots/03_slewing_unit_rotated_42.jpg) |

### Task 2: Terrain environment

| Requirement | How it was met |
|---|---|
| Height variation | Central north-south ridge, steep northern peak (Huayna Picchu), second summit, levelled saddle plateau, stepped terraces, fractal noise |
| Neighbour terrain | Second 500 × 500 m terrain on the west edge, joined with **Create Neighbor Terrains** so the seam is continuous |
| Paint holes | A cave mouth punched through the steep eastern face |
| ≥ 2 textures | **3 terrain layers**: grass (gentle slopes), rock (> ~28° and high ground), pale stone (plateau + terraces), blended |
| Vegetation in ≥ 2 regions | Tall cloud-forest trees on the lower slopes, sparse alpine scrub around the ruins and summits (~4 000 instances, random size and rotation) |
| Lighting + skybox | Directional light with soft shadows, **Skybox/Procedural** material, exponential-squared fog |
| Extra | Citadel of 12 stone houses, a temple enclosure, the Intihuatana stone and terrace retaining walls, all from primitives |

| Terrain + citadel | Paint Texture: 3 layers |
|---|---|
| ![](media/screenshots/04_terrain_environment.jpg) | ![](media/screenshots/05_paint_texture_layers.jpg) |

---

## How to reproduce

1. Unity Hub → **New project** → *Universal 3D* → Unity 6.3 LTS.
2. Follow [`docs/Implementation_Guide.md`](docs/Implementation_Guide.md):
   - Sections 1–4 practise scenes, navigation, package export/import and the Windows build.
   - **Task 1** builds the crane (`Lab02_Task1.unity`).
   - **Task 2** builds the terrain world (`Lab02_Task2.unity`).
3. Export each scene with **right-click scene → Export Package… → Include dependencies** as `LabTask_Scene_<ID>_Task1.unitypackage` / `_Task2.unitypackage`.

### Scene-view navigation cheat sheet

| Action | Keys / mouse |
|---|---|
| Look around | Hold **RMB** and move the mouse |
| Fly | Hold **RMB** + **W A S D**, **Q / E** down / up, **Shift** faster |
| Orbit | **Alt + LMB** drag |
| Zoom | Scroll, or **Alt + RMB** drag |
| Pan | **Q** (View tool) + LMB drag, or MMB drag |
| Frame selected | **F**, or double-click in the Hierarchy |
| Walk | Arrow keys |
| Move / Rotate / Scale tool | **W / E / R** |

---

## Author

**Muhammad Musab Abdullah**, BESE 14-A, NUST SEECS
Lab Instructor: Mr. Moeed Ahmed · Course Instructor: Dr. Shahzad Rasool
[GitHub @M-Musab-A-23](https://github.com/M-Musab-A-23) · [LinkedIn](https://linkedin.com/in/muhammadmusababdullah)
