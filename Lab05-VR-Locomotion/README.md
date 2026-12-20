# Lab 05: Locomotion in VR

**Continuous Movement, Turning and Teleportation**: CS-365 Virtual and Augmented Reality, NUST SEECS (Fall 2026)

![Unity](https://img.shields.io/badge/Unity-6.3%20LTS-black?logo=unity)
![XRI](https://img.shields.io/badge/XR%20Interaction%20Toolkit-3.6.1-blue)

This lab adds **locomotion** to the hand-built XR Origin from Lab 04 so the user can travel through the world with the controllers: **continuous movement** on the left stick, **snap / continuous turning** and **teleportation** on the right stick, **gravity** and **jumping**, plus **teleportation areas and anchors**. Everything is tested in the **XR Interaction Simulator**. No custom scripts are needed: it is all XRI components and Starter Assets presets.

The lab task makes the Lab 04 terrain world fully explorable: the user walks across the terrain, snap-turns, jumps, walks off a ledge and teleports to three anchors, one of them on top of a platform that can only be reached by teleporting.

![Teleport ray](media/screenshots/25_MiniTask4_ProjectileCurve.jpg)

---

## Contents

| Path | What it is |
|---|---|
| [`docs/Lab05_Manual.pdf`](docs/Lab05_Manual.pdf) | The original lab manual |
| [`docs/Implementation_Guide.md`](docs/Implementation_Guide.md) | Every section, the 5 mini tasks and the lab task with exact values |
| [`media/screenshots/`](media/screenshots) | 29 uncropped screenshots |
| [`media/video/Lab05_Demo.mp4`](media/video/Lab05_Demo.mp4) | 28 s Play-mode video (XR Interaction Simulator) |
| [`report/Lab05_Report.pdf`](report/Lab05_Report.pdf) | Final lab report |

---

## Locomotion system

```
XR Origin (VR)        Character Controller · layer: Ignore Raycast (this object only)
├── Camera Offset
│   ├── Main Camera
│   ├── Left Controller    Controller Input Action Manager (left preset, Smooth Motion ✔)
│   │   ├── XR Controller Left · Left_NearFarInteractor
│   │   └── Teleport Interactor        (Y -0.02, Z -0.035, Select = XRI Left Locomotion/Teleport Mode)
│   └── Right Controller   Controller Input Action Manager (right preset, Smooth Motion ✘, Smooth Turn ✘)
│       ├── XR Controller Right · Right_NearFarInteractor
│       └── Teleport Interactor        (Select = XRI Right Locomotion/Teleport Mode)
└── Locomotion        Locomotion Mediator + XR Body Transformer · layer: Ignore Raycast (with children)
    ├── Move          Dynamic Move Provider (XRI Default Dynamic Move preset, 2.5 m/s, Head Relative)
    ├── Turn          Snap Turn Provider (45°) + Continuous Turn Provider (60°/s)
    ├── Gravity       Gravity Provider
    ├── Jump          Jump Provider (XRI Right Locomotion/Jump, height 1 m)
    └── Teleportation Teleportation Provider
```

### Character Controller (on XR Origin)

| Slope Limit | Step Offset | Skin Width | Min Move Distance | Center | Radius | Height |
|---|---|---|---|---|---|---|
| 45 | 0.5 | 0.08 | 0.001 | (0, **0.76072**, 0) | 0.1 | **1.36144** |

Center Y = Height ÷ 2 + Skin Width, so the capsule's bottom sits on the floor.

### Controls (standard VR layout)

| Stick | Does |
|---|---|
| Left | Continuous movement |
| Right ← / → | Snap turn 45° (continuous turn when *Smooth Turn Enabled* is ticked) |
| Right ↑ | Aim the teleport arc, release to teleport |
| Right A button | Jump |

---

## Mini task answers

| # | Task | Answer |
|---|---|---|
| 1 | Left Hand Movement Direction = **Hand Relative** | "Forward" follows where the left controller points instead of where the head looks, so rotating the controller changes the direction of travel. |
| 2 | Snap 30° / 90°, faster continuous turn | Snap turn felt more comfortable: 30° steps were smooth, 90° jumps were disorienting but caused no sickness. Fast continuous turn was the worst because the eyes see rotation the inner ear doesn't feel. |
| 3 | Tick **Smooth Turn Enabled** on the right controller | It switches the right stick's left/right push between snap turn (off) and continuous turn (on). |
| 4 | Line Type Straight / Bezier / Projectile + higher Velocity | **Projectile Curve** is easiest: it arcs down onto the ground and tops of platforms, so far spots need only a small tilt. A straight line hits walls or the sky, Bezier is less predictable, and a higher velocity (16) throws the arc too far. |
| 5 | Platform anchor → **World Space Up** | The user keeps the direction they were facing after landing, while *Target Up And Forward* turns them to face the anchor's blue arrow. |

## Lab task

- XR Origin moved onto the terrain. **Teleportation Area** on both terrain tiles (their Terrain Colliders are used) and on the test-area floor.
- **Three anchors**: `Anchor_Platform` on top of the 2.5 m platform (only reachable by teleport, **Target Up And Forward**, facing the test area), the Starter Assets anchor on the ledge, and a duplicate on the floor near the walls.
- Walking off the 1 m ledge shows gravity; the ramp leads up to it.
- Left stick: move · right stick: snap turn + teleport · A: jump.

| Terrain teleport area | Rig on terrain | Expanded hierarchy |
|---|---|---|
| ![](media/screenshots/22_LabTask_Terrain_TeleportationArea.jpg) | ![](media/screenshots/23_LabTask_Rig_On_Terrain.jpg) | ![](media/screenshots/24_Hierarchy_XROrigin_FullyExpanded.jpg) |

---

## How to run

1. Start from the finished Lab 04 project (`Lab4_VRScene` with the hand-built rig and the XRI 3.x Starter Assets).
2. Follow [`docs/Implementation_Guide.md`](docs/Implementation_Guide.md) to build `Lab5_LocomotionScene`.
3. Play and use the simulator:

| Simulator keys | Action |
|---|---|
| `[` then hold **I J K L** | Left stick: move |
| `]` then tap **J / L** | Right stick: snap turn |
| `]` then hold **I**, aim with the mouse, release | Teleport |
| `]` then **1** | Jump (A button) |
| **R** | Reset the headset (use this if you moved it with WASD) |

> Test walls with the **sticks (I J K L)**, not W A S D. WASD moves the simulated head itself, and no rig can stop a real head walking through a wall.

---

## Author

**Muhammad Musab Abdullah**, BESE 14-A, NUST SEECS
Lab Instructor: Mr. Moeed Ahmed · Course Instructor: Dr. Shahzad Rasool
[GitHub @M-Musab-A-23](https://github.com/M-Musab-A-23) · [LinkedIn](https://linkedin.com/in/muhammadmusababdullah)
