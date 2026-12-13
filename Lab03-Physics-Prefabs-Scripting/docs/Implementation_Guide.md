# Lab 03 Implementation Guide

Unity 6.3 LTS, URP. Work in `Assets/Lab03` with sub-folders `Scenes, Scripts, Materials, PhysicsMaterials, Textures, Prefabs`. Two scenes are used: **Lab03_MiniTasks** (manual Tasks 7–13) and **Lab03_PhysicsArena** (lab task).

> Shortcut: copy `Assets/Lab03` from this repo into your project and run **Lab 03 → Build Everything**. It creates everything below with the same values. The steps here show how to do it by hand.

---

## 1. Basic physics (Rigidbody + Collider)

1. Add a few objects: *right-click Hierarchy → 3D Object → Cube / Sphere / Capsule*.
2. Select one → **Add Component → Rigidbody**.
   - **Mass**: how heavy it is (crate 1–2, ball 0.5).
   - **Linear Damping** (old *Drag*): air resistance; **Angular Damping**: slows spinning.
   - **Interpolate**: *Interpolate* for smooth motion.
   - **Collision Detection**: *Continuous Dynamic* for fast balls so they don't pass through thin ramps.
3. Primitives already have a collider (Box/Sphere/Capsule). For other meshes: **Add Component → Box/Sphere/Mesh Collider** and fit its size.
4. Give the floor a collider but **no Rigidbody** (static). Press Play: the objects fall and collide.

![](../media/screenshots/02_Crate_Rigidbody_BoxCollider.jpg)

## 2. Physics materials

1. *Project → right-click → Create → Physics Material*. Make the eight materials in the README table (e.g. **PM_Ice**: dynamic 0.02, static 0.03, bounciness 0, Friction Combine **Minimum**).
2. Drag a physics material onto an object's collider **Material** slot.
3. Play and compare: crates slide down the ice lane, stop on the rubber lane and bounce on the bouncy lane.

| Ice | Bouncy | Rubber |
|---|---|---|
| ![](../media/screenshots/03_PhysicsMaterial_Ice.jpg) | ![](../media/screenshots/04_PhysicsMaterial_Bouncy.jpg) | ![](../media/screenshots/05_PhysicsMaterial_Rubber.jpg) |

**Combine modes:** when two colliders touch, Unity combines their values. *Minimum* lets ice stay slippery on any floor, *Maximum* bounce makes a pad bouncy for everything that lands on it.

## 3. Textures and materials

1. *Textures folder → right-click → Import New Asset…* → choose a `.png/.jpg` (crate wood, floor tiles, etc.).
2. *Create → Material* → shader **Universal Render Pipeline/Lit** → click the circle next to **Base Map** → pick the texture.
3. **Tiling** (e.g. 8 × 8 on the floor) repeats the texture; **Offset** shifts it.
4. For a normal map: select the normal texture → *Texture Type: Normal map* → Apply → put it in **Normal Map** of the material.
5. Drag the material onto an object (or into **Mesh Renderer → Materials → Element 0**).

![](../media/screenshots/07_Material_Floor_Texture_Tiling.jpg)

## 4. Material properties and shaders

Make one material per shader and put them on a row of spheres (the **Shader Showcase**):

| Material | Shader | Key settings | Look |
|---|---|---|---|
| SC_Lit_Chrome | URP/Lit | Metallic 1, Smoothness 0.95 | Mirror metal |
| SC_SimpleLit_Specular | URP/Simple Lit | Specular Highlights on, blue | Cheap shiny plastic |
| SC_ComplexLit_ClearCoat | URP/Complex Lit | Clear Coat 1 | Car paint |
| SC_Lit_Glass | URP/Lit | Surface **Transparent**, alpha ~0.3, Smoothness 0.95 | Glass |
| SC_Lit_Emissive | URP/Lit | **Emission** ticked, pink HDR colour | Glows (with Bloom) |
| SC_Unlit_Flat | URP/Unlit | orange | Ignores lights, flat colour |

![](../media/screenshots/11_Shader_ComplexLit_ClearCoat.jpg)

## 5. Lighting

*Right-click Hierarchy → Light → Directional / Point / Spot Light.* Adjust **Intensity, Colour, Range, Spot Angle** and **Shadow Type / Strength**. The arena uses a directional sun plus one coloured light per zone (values in the README). Add a **Global Volume** with **Bloom** so emissive objects glow.

![](../media/screenshots/15_Light_Spot_IceZone.jpg)

## 6. Adding a script as a component
*Project → Create → MonoBehaviour Script* (C# Script) → name it → select an object → **Add Component** → type the script name.

## 7. Initialization functions + Mini Task 1
`InitializationOrder.cs` prints `Awake`, `OnEnable` and `Start` with a number and the object's label. Put it on three cubes (Cube A/B/C). Disable the component on one cube and let it enable itself after 2 s.

**Result:** all `Awake` calls print first, then `OnEnable`, then all `Start` calls. The delayed cube prints its `OnEnable` and `Start` only when it is enabled. `Awake` runs even when the component is disabled.

![](../media/screenshots/26b_MiniTask1_Console_Maximized.jpg)

## 8. Printing to the Console
`MessagePrinter.cs` → `Debug.Log("Hello, Unity!");` in `Start()`. Attach, Play, open **Window → General → Console**.

## 9. Changing behaviour with a script
`ChangeObjectBehavior.cs` on a capsule: **arrow keys** move it with `transform.Translate`, **Q/E** rotate, **Z/X** shrink/grow, plus automatic bobbing and spin. All speeds are public fields that can be tuned in the Inspector.

## 10. Update vs FixedUpdate
`UpdateVsFixedUpdate.cs` moves one cube in `Update()` (once per frame, uses `Time.deltaTime`) and pushes a Rigidbody with `AddForce` in `FixedUpdate()` (fixed 0.02 s step). Each second it logs the call counts: Update follows the frame rate (e.g. 140/s), FixedUpdate is always 50/s. **Rule:** input and non-physics movement in `Update`, forces in `FixedUpdate`.

![](../media/screenshots/28b_Task10_UpdateVsFixed_Console_Maximized.jpg)

## 11. Runtime physics
`MyPhysicsScript.cs` on a ball with a Rigidbody: `GetComponent<Rigidbody>()` in `Start`, an `AddForce(..., ForceMode.Impulse)` launch, hold **F** for a continuous push (input read in `Update`, force applied in `FixedUpdate`), and `OnCollisionEnter` logs what it hit.

## 12. Prefabs
1. Drag a finished object from the Hierarchy into `Prefabs/` → it turns blue (prefab instance).
2. **Variant:** right-click the prefab → **Create → Prefab Variant** → change only what differs (e.g. Ball_Steel: steel material + PM_Steel).
3. Edit the base prefab (double-click → Prefab Mode) → every instance and variant updates.
4. `PrefabManager.cs` on an empty **Prefab Container**: `Instantiate(prefabToInstantiate, spawnPosition, Quaternion.identity, transform)` plus one copy per variant.

![](../media/screenshots/22_Prefab_Crate_After_Propagation.jpg)

## 13. Input class + Mini Task 2
`InputHandler.cs` on a cube with a Rigidbody:

| Call | Key | Effect |
|---|---|---|
| `Input.GetKeyDown(KeyCode.Space)` | Space pressed | Jump impulse |
| `Input.GetKey(KeyCode.Space)` | Space held | Logs hold time |
| `Input.GetKeyUp(KeyCode.Space)` | Space released | Logs release |
| `Input.GetKey(W/A/S/D)` | held | Pushes the cube |
| `Input.GetMouseButtonDown(0 / 1)` | LMB / RMB | Random colour / grow |
| `OnMouseDown()` | click the cube | Logs the click |
| `Input.GetButtonDown("Jump") / GetButton("Fire1")` | virtual buttons | Work with keyboard, mouse or gamepad |
| `Input.GetKeyDown(KeyCode.R)` | R | Reset |

> The legacy `Input` class needs **Project Settings → Player → Active Input Handling = Input Manager (Old)** or **Both**.

![](../media/screenshots/32b_MiniTask2_Input_Console_Maximized.jpg)

---

## Lab task: Physics Arena

### Layout
| Area | Contents |
|---|---|
| Floor + walls | Tiled floor (PM_Ground), brick walls, Kill Zone trigger underneath |
| Spawner hopper | Raised box at the back; `PrefabSpawner` releases Ball / Ball_Bouncy / Ball_Steel / Ball_Glow / Crate / Crate_Metal / Crate_Ice / Capsule every 0.6 s |
| Three lanes | Ramps from the hopper: **Ice** (PM_Ice, cool-blue spot), **Rubber**, **Bouncy** (PM_Bouncy, magenta spot) with BouncePads at the bottom |
| Crate pyramid | Crate prefabs stacked under the warm point light |
| Domino run | A curved row of Domino prefabs under the green spot |
| Shader showcase | Six spheres with the Section 4 materials |
| Morph Core | Scripted cube following a figure-eight path |

### Morph Core (`MorphCoreController.cs`)
| Mode | Position / rotation | Collider | Rigidbody |
|---|---|---|---|
| **Patrol** | Figure-eight path via `MovePosition` / `MoveRotation` in `FixedUpdate`, spinning and tilting | normal | kinematic |
| **Ghost** | keeps patrolling | `isTrigger = true` → spawned objects pass through | kinematic |
| **Drop** | falls and bounces | bouncy physics material | dynamic, gravity on, mass changed |
| **Recover** | rises back to the path | normal | kinematic again |

Scale pulses and colour cycles through the hue wheel the whole time (`_BaseColor`, `_EmissionColor` and a child light). `Awake`, `OnEnable`, `Start`, `FixedUpdate`, `Update` and `LateUpdate` each print a distinct message, which shows the execution order in the Console.

![](../media/screenshots/35_Arena_Play_Lifecycle_Order.jpg)
![](../media/screenshots/37_Arena_Play_Ghost_Trigger.jpg)
![](../media/screenshots/38_Arena_Play_Drop_Dynamic_Rigidbody.jpg)

### Deliverables
- 20–30 s Play-mode video showing the objects' properties and behaviour.
- Report with uncropped screenshots of the mini tasks and the lab task.

## Troubleshooting
| Problem | Fix |
|---|---|
| `InvalidOperationException: You are trying to read Input using the UnityEngine.Input class` | Set Active Input Handling to **Both**. |
| Fast balls go through ramps | Rigidbody → Collision Detection **Continuous Dynamic**. |
| Pink materials | They use a Built-in shader; switch to a *Universal Render Pipeline/...* shader. |
| Emission doesn't glow | Add a Global Volume with **Bloom**, and tick **Post Processing** on the camera. |
