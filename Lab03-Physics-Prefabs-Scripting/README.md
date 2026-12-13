# Lab 03: Controlling GameObject Behaviour in Unity

**Physics, Prefabs and Scripting**: CS-365 Virtual and Augmented Reality, NUST SEECS (Fall 2026)

![Unity](https://img.shields.io/badge/Unity-6.3%20LTS-black?logo=unity)
![URP](https://img.shields.io/badge/Render%20Pipeline-URP-blue)
![C#](https://img.shields.io/badge/C%23-scripts-239120?logo=csharp)

This lab is about what makes objects *behave*: **Rigidbodies, colliders and physics materials** (gravity, friction, bounce), **textures, materials and shaders** (how surfaces react to light), **lights**, **prefabs and prefab variants**, and **C# scripts**: the event functions (`Awake`, `OnEnable`, `Start`, `Update`, `FixedUpdate`, `LateUpdate`, collisions, triggers, mouse), keyboard/mouse input and spawning prefabs at runtime.

The lab task is a **Physics Arena**: three sloped lanes (ice, rubber, bouncy) fed by a spawner hopper that keeps releasing ball, crate and capsule prefabs, a domino run, a shader showcase, five coloured lighting zones and a scripted **Morph Core** that keeps changing its position, rotation, scale, colour, collider and Rigidbody while printing its lifecycle order to the Console.

![Physics Arena](media/screenshots/45_Arena_Play_Overview_Busy.jpg)

---

## Contents

| Path | What it is |
|---|---|
| [`docs/Lab03_Manual.pdf`](docs/Lab03_Manual.pdf) | The original lab manual |
| [`docs/Implementation_Guide.md`](docs/Implementation_Guide.md) | Every manual section, the mini tasks and the lab task, step by step with values |
| [`Assets/Lab03/Scripts/MiniTasks/`](Assets/Lab03/Scripts/MiniTasks) | Scripts for manual Tasks 7–13 and both mini tasks |
| [`Assets/Lab03/Scripts/Arena/`](Assets/Lab03/Scripts/Arena) | Scripts for the Physics Arena (lab task) |
| [`Assets/Lab03/Editor/Lab03Builder.cs`](Assets/Lab03/Editor/Lab03Builder.cs) | Editor menu **Lab 03 → Build Everything**: creates all materials, prefabs and both scenes |
| [`package/Lab03_PhysicsPrefabsScripting.unitypackage`](package) | The exported package (scenes, scripts, materials, prefabs, textures) |
| [`media/screenshots/`](media/screenshots) | 50 uncropped screenshots of every step |

---

## Objectives

- Simulate gravity, collisions, friction and bounce with **Rigidbody**, **Colliders** and **Physics Materials**
- Import **textures**, make **materials**, and compare URP **shaders** (Lit, Simple Lit, Complex Lit, Unlit, transparent, emissive)
- Light a scene with **directional, point and spot lights**
- Create **prefabs** and **prefab variants** and see changes propagate
- Write C# scripts, understand the **order of execution** of Unity's event functions
- Read **keyboard and mouse input** and **instantiate prefabs** at runtime

---

## Scripts

### Mini tasks (`Lab03_MiniTasks.unity`)

| Script | Manual task | What it shows |
|---|---|---|
| `InitializationOrder.cs` | 7 + **Mini Task 1** | Numbered messages from `Awake` → `OnEnable` → `Start` on several cubes; one component is enabled later to show `OnEnable` / `Start` running late |
| `MessagePrinter.cs` | 8 | `Debug.Log("Hello, Unity!")` in `Start()` |
| `ChangeObjectBehavior.cs` | 9 | Arrow keys move (`Translate`), Q/E rotate, Z/X scale; automatic bobbing and spin |
| `UpdateVsFixedUpdate.cs` | 10 | One cube moved in `Update` (variable `deltaTime`), one Rigidbody pushed in `FixedUpdate` (0.02 s); reports call counts per second |
| `MyPhysicsScript.cs` | 11 | Gets the Rigidbody, launches the ball with an impulse, **F** pushes it in `FixedUpdate`, logs `OnCollisionEnter` |
| `PrefabManager.cs` | 12 | Instantiates a prefab and one copy of each variant under a container |
| `InputHandler.cs` | 13 + **Mini Task 2** | `GetKeyDown/GetKey/GetKeyUp` (Space), `GetKey` (WASD), `GetMouseButtonDown`, `OnMouseDown`, `GetButtonDown("Jump"/"Fire1")` |

### Lab task (`Lab03_PhysicsArena.unity`)

| Script | What it does |
|---|---|
| `MorphCoreController.cs` | Lifecycle messages (`Awake`, `OnEnable`, `Start`, `FixedUpdate`, `Update`, `LateUpdate`) and a 4-mode cycle **Patrol → Ghost → Drop → Recover** that changes position, rotation, scale, colour, collider (material + trigger) and Rigidbody (kinematic, gravity, mass, damping). Keys: **M** next mode, **C** colour, **T** ghost, **G** gravity, **[ / ]** scale, click = hop |
| `PrefabSpawner.cs` | Releases weighted random prefabs from the hopper every 0.6 s. **Space** burst, **B** toggle auto-spawn, click the hopper = one. Recycles after 55 objects |
| `SpawnedObject.cs` | Lifetime counter, shrinks the object away when recycled |
| `BouncePad.cs` | Flashes and squashes a trampoline pad on impact (the bounce itself comes from `PM_Bouncy`) |
| `KillZone.cs` | Trigger under the arena that removes anything falling out (`OnTriggerEnter`) |
| `CameraRig.cs` | Keys **1–3** fixed views, **4** follow the Morph Core, **Tab** cycle; camera moves in `LateUpdate` |
| `ArenaHUD.cs` | On-screen panel with the Morph Core's live values; **H** hide, **R** reload |

---

## Physics materials

| Material | Dynamic friction | Static friction | Bounciness | Friction / Bounce combine | Used on |
|---|---|---|---|---|---|
| PM_Ground | 0.5 | 0.6 | 0.05 | Average / Average | Floor |
| PM_Ice | 0.02 | 0.03 | 0 | **Minimum** / Average | Ice lane, Crate_Ice |
| PM_Rubber | 0.9 | 1.0 | 0.3 | **Maximum** / Average | Rubber lane, Capsule |
| PM_Bouncy | 0.3 | 0.3 | 0.95 | Average / **Maximum** | Bouncy lane, pads, Ball_Bouncy |
| PM_Wood | 0.45 | 0.55 | 0.15 | Average | Crate |
| PM_Steel | 0.25 | 0.3 | 0.1 | Average | Ball_Steel, Crate_Metal |
| PM_Plastic | 0.4 | 0.45 | 0.5 | Average | Ball |
| PM_Domino | 0.35 | 0.4 | 0.05 | Average | Dominoes |

## Prefabs and variants

| Base prefab | Variants |
|---|---|
| Ball | Ball_Bouncy, Ball_Steel, Ball_Glow (adds a point light) |
| Crate | Crate_Metal, Crate_Ice |
| Domino | Domino_Ivory |
| Capsule | – |

Changing the base **Crate** prefab (colour) updated every crate in the scene at once ([before](media/screenshots/21_Prefab_Crate_Before.jpg) / [after](media/screenshots/22_Prefab_Crate_After_Propagation.jpg)).

## Lighting zones

| Light | Type | Colour | Intensity / Range / Angle | Shadows |
|---|---|---|---|---|
| Sun | Directional | warm white | 1.1 | Soft, strength 0.75 |
| Ice Zone | Spot | cool blue | 140 / 24 m / 52° | Hard, 1.0 |
| Crate Zone | Point | warm orange | 22 / 10 m | Soft, 0.55 |
| Bounce Zone | Spot | magenta | 120 / 22 m / 55° | Soft, 0.8 |
| Domino Zone | Spot | green | 110 / 18 m / 72° | Hard, 0.9 |
| Shader Showcase | Spot | white | 90 / 18 m / 62° | Soft, 0.6 |
| Spawner | Point | amber | 14 / 9 m | none |

---

## How to run

**Option A: import the package**
1. Open a Unity 6.3 LTS **Universal 3D** project.
2. **Assets → Import Package → Custom Package…** → `package/Lab03_PhysicsPrefabsScripting.unitypackage` → Import.
3. Open `Assets/Lab03/Scenes/Lab03_PhysicsArena.unity` (or `Lab03_MiniTasks.unity`) → **Play**.

**Option B: rebuild from the scripts**
1. Copy the `Assets/Lab03` folder of this repo into the project's `Assets`.
2. Menu **Lab 03 → Build Everything** (also *Rebuild Physics Arena Scene* / *Rebuild Mini Tasks Scene*).
3. Open a scene → **Play**.

**Option C: build it by hand**: follow [`docs/Implementation_Guide.md`](docs/Implementation_Guide.md).

| Arena keys | |
|---|---|
| 1 / 2 / 3 / 4 / Tab | Camera views / follow Morph Core / cycle |
| Space / B | Spawn burst / toggle auto-spawn |
| M / C / T / G / [ ] | Morph Core: next mode / colour / ghost / gravity / scale |
| H / R | Hide HUD / reload scene |

---

## Gallery

| Physics materials | Shaders | Lighting | Spawner + Morph Core |
|---|---|---|---|
| ![](media/screenshots/03_PhysicsMaterial_Ice.jpg) | ![](media/screenshots/12_Shader_Lit_Transparent_Glass.jpg) | ![](media/screenshots/19_Lighting_System_Overview.jpg) | ![](media/screenshots/39_Arena_Play_Spawner_Clones.jpg) |

---

## Author

**Muhammad Musab Abdullah**, BESE 14-A, NUST SEECS
Lab Instructor: Mr. Moeed Ahmed · Course Instructor: Dr. Shahzad Rasool
[GitHub @M-Musab-A-23](https://github.com/M-Musab-A-23) · [LinkedIn](https://linkedin.com/in/muhammadmusababdullah)
