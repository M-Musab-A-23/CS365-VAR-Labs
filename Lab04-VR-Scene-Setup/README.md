# Lab 04: VR Scene Setup

**XR Plug-in Management, XR Interaction Toolkit and Android VR Builds**: CS-365 Virtual and Augmented Reality, NUST SEECS (Fall 2026)

![Unity](https://img.shields.io/badge/Unity-6.3%20LTS-black?logo=unity)
![XRI](https://img.shields.io/badge/XR%20Interaction%20Toolkit-3.6.1-blue)
![OpenXR](https://img.shields.io/badge/OpenXR-1.18-green)
![Android](https://img.shields.io/badge/Build-Android%20ARM64-3DDC84?logo=android)

This lab turns the Unity project from Labs 02–03 into a **VR project**. It installs and configures **XR Plug-in Management + OpenXR**, the **Input System** and the **XR Interaction Toolkit (XRI) 3.x** with its samples, assigns the **XRI Default Input Actions**, builds a **VR rig (XR Origin) by hand** with a tracked head and two tracked controllers, tests it without a headset in the **XR Interaction Simulator**, reads the controller **trigger and grip** in C#, and produces an **Android `.apk`** for standalone headsets such as Meta Quest.

The lab task is a **VR walkthrough** that combines the Lab 02 Machu Picchu terrain with a Lab 03 physics zone (ice and rubber ramps, prefab spawner), seen from the hand-built rig, with a cube that turns red when the right trigger is pulled.

![Lab task](media/screenshots/33_LabTask_Play_Trigger.jpg)

---

## Contents

| Path | What it is |
|---|---|
| [`docs/Lab04_Manual.pdf`](docs/Lab04_Manual.pdf) | The original lab manual |
| [`docs/Implementation_Guide.md`](docs/Implementation_Guide.md) | All 11 sections, 3 mini tasks and the lab task with exact settings |
| [`Assets/Lab04/Scripts/TriggerColorChanger.cs`](Assets/Lab04/Scripts/TriggerColorChanger.cs) | Blends white → red with the right trigger (Activate Value) |
| [`Assets/Lab04/Scripts/GripScaler.cs`](Assets/Lab04/Scripts/GripScaler.cs) | Mini Task 3: scales 1x → 1.5x with the right grip (Select Value) |
| [`media/screenshots/`](media/screenshots) | 32 uncropped screenshots of every step |
| [`media/video/Lab04_Demo.mp4`](media/video/Lab04_Demo.mp4) | Play-mode video in the XR Interaction Simulator |
| [`report/Lab04_Report.pdf`](report/Lab04_Report.pdf) | Final lab report |

The `.apk` (58 MB) is not stored in the repo. Build it yourself with Section 11.

---

## Packages and settings used

| Item | Value |
|---|---|
| Unity | 6.3 LTS (6000.3.24f1), Universal 3D (URP) |
| Render pipeline | PC: `PC_RPAsset`; Android default quality: `Mobile_RPAsset` |
| XR Plug-in Management | 4.7.0, **OpenXR** ticked on **Android** and **PC** |
| OpenXR Plugin | 1.18.0 |
| Interaction profiles (both tabs) | Oculus Touch, Meta Quest Touch Plus, Meta Quest Touch Pro |
| Input System | 1.20, **Active Input Handling = Both** |
| XR Interaction Toolkit | 3.6.1 + samples **Starter Assets** and **XR Interaction Simulator** |
| Project-wide actions | **XRI Default Input Actions** |
| Android player | Package `com.nust.var.lab4.musab463963`, Min API **29**, **IL2CPP**, **ARM64 only**, Vulkan |

## The hand-built rig

```
XR Origin (VR)                 XR Origin + Input Action Manager (XRI Default Input Actions)
└── Camera Offset
    ├── Main Camera            Tracked Pose Driver (XRHMD position/rotation)
    ├── Left Controller        Tracked Pose Driver (XRI Left/Position, Rotation, Tracking State)
    │   ├── XR Controller Left       (model from Starter Assets)
    │   └── Left_NearFarInteractor   (ray)
    └── Right Controller       Tracked Pose Driver (XRI Right/...)
        ├── XR Controller Right
        └── Right_NearFarInteractor
XR Interaction Manager
XR Interaction Simulator       Left/Right Controller Transform assigned by hand
```

### Mini Task 1: role of each part
- **XR Origin**: the user's real-world tracking space in the scene; moving it moves the player.
- **Camera Offset**: raises the camera and controllers to the right height above the floor.
- **Main Camera**: the user's eyes, moved by the headset through its Tracked Pose Driver.
- **Left / Right Controller**: follow each controller's pose (XRI Left / XRI Right actions) and hold its model and ray.
- **XR Interaction Manager**: connects interactors (controllers, hands) with interactables (grabbable objects).

---

## How to run

1. Use a Unity 6.3 **Universal 3D** project with the packages above (Sections 2–6 of the guide).
2. Copy `Assets/Lab04` into the project's `Assets`.
3. Build the rig and scene with [`docs/Implementation_Guide.md`](docs/Implementation_Guide.md) (Sections 8–10 + Lab Task).
4. Press **Play**, click the Game view, then:

| Key | Action |
|---|---|
| RMB + mouse | Look around / rotate the active device |
| `[` / `]` | Select left / right controller |
| H | Select headset only |
| W A S D, Q / E | Move the active device, down / up |
| **T** / **G** | Trigger (cube turns red) / Grip (cube grows 1.5x) |
| Tab | Cycle FPS mode ↔ controller mode |
| R | Reset the active device |

> Disable the **XR Interaction Simulator** GameObject before testing on a real headset or building the APK.

---

## Gallery

| Rig hierarchy | Trigger → red | Grip → 1.5x | Build succeeded |
|---|---|---|---|
| ![](media/screenshots/16_MiniTask1_XROrigin_Rig_Hierarchy.jpg) | ![](media/screenshots/26_Trigger_Held_Cube_Red.jpg) | ![](media/screenshots/27_Grip_Held_Cube_Scaled.jpg) | ![](media/screenshots/30_Build_Succeeded.jpg) |

---

## Author

**Muhammad Musab Abdullah**, BESE 14-A, NUST SEECS
Lab Instructor: Mr. Moeed Ahmed · Course Instructor: Dr. Shahzad Rasool
[GitHub @M-Musab-A-23](https://github.com/M-Musab-A-23) · [LinkedIn](https://linkedin.com/in/muhammadmusababdullah)
