# Lab 05 Implementation Guide

Unity 6.3 LTS, XRI 3.6.1. Starts from `Lab4_VRScene` (Lab 04) with its hand-built XR Origin.

---

## 1. Prepare the scene
1. Create `Assets/Lab05/Scenes`. Select `Assets/Lab04/Scenes/Lab4_VRScene` → **Ctrl + D** → rename **Lab5_LocomotionScene** → move to `Lab05/Scenes` → open it.
2. Find a flat open spot, or add a **Plane** named **Floor** with Scale **(3, 1, 3)** (30 × 30 m).
3. Empty **Locomotion Test Area** with cube children:
   - **Walls**: 2–3 tall cubes (e.g. scale 0.4 × 3 × 6).
   - **Ledge**: cube scale **(3, 1, 3)**, top 1 m above the floor (Y = 0.5). **Ramp**: long thin cube tilted on X from the floor to the ledge top.
   - **Platform**: cube scale about **(3, 2.5, 3)**, top 2.5 m above the floor (Y = 1.25). Too high to walk or jump onto.
4. Put 2–3 Lab 03 prefabs around as obstacles.
5. Move the **XR Origin** onto the floor; its **Position Y = floor height** (0).

![](../media/screenshots/01_Section1_TestArea.jpg)

## 2. Locomotion types (theory)
| Type | Comfort | Good for |
|---|---|---|
| Continuous move | Medium | Exploring short distances |
| Continuous turn | Low (most sickness) | Experienced users |
| Snap turn | High | Default turning |
| Teleportation | Highest | Long distances, beginners |

Motion sickness = eyes see motion the inner ear doesn't feel. Snap turn and teleport never show the motion.

## 3. Locomotion core
1. Right-click **XR Origin → Create Empty** → **Locomotion**.
2. Locomotion → **Add Component → Locomotion Mediator** (XR Body Transformer is added too).
3. XR Body Transformer → **Add Character Controller** → *Use Character Controller* ticked.
4. Select **XR Origin** → Character Controller: Slope Limit **45**, Step Offset **0.5**, Skin Width **0.08**, Min Move Distance **0.001**, Center **(0, 0.76072, 0)**, Radius **0.1**, Height **1.36144**.
5. Leave the *Mediator* field of each provider empty; it finds the mediator in its parent.

![](../media/screenshots/02_Section1f_3d_XROrigin_CharacterController.jpg)
![](../media/screenshots/03_Section3_LocomotionMediator_BodyTransformer.jpg)

## 4. Continuous movement
1. Locomotion → Create Empty **Move** → **Add Component → Dynamic Move Provider**.
2. Preset icon (sliders, top-right of the component) → **XRI Default Dynamic Move**. Left/Right Hand Move Input become *XRI Left/Right Locomotion/Move*.
3. **Left / Right Controller Transform** = Left / Right Controller. **Head Transform** and **Forward Source** = Main Camera.
4. Left Hand Movement Direction **Head Relative**, **Move Speed 2.5**.
5. Play → **[** → hold **I/J/K/L**: you stop at walls and can walk up the ramp (no falling yet).

![](../media/screenshots/04_Section4_DynamicMoveProvider.jpg)

**Mini Task 1:** set *Hand Relative*, rotate the left controller and push forward → you move where the controller points. Set it back.

![](../media/screenshots/18_MiniTask1_HandRelative.jpg)

## 5. Snap and continuous turn
1. Locomotion → Create Empty **Turn** → **Snap Turn Provider** (preset *XRI Default Snap Turn*, Turn Amount **45°**) + **Continuous Turn Provider** (preset *XRI Default Continuous Turn*, Turn Speed **60°/s**).
2. Drag **Locomotion** into each provider's **Mediator** field.
3. Test one at a time: untick Continuous → Play → **] + J/L** jumps 45°. Then swap. Finally tick both again.

![](../media/screenshots/05_Section5_SnapTurn_ContinuousTurn.jpg)

**Mini Task 2:** 30°, then 90° (and Turn Speed 180): snap turn is more comfortable (see README).

![](../media/screenshots/20_MiniTask2_SnapTurn90_TurnSpeed180.jpg)

## 6. Gravity and jumping
1. Locomotion → Create Empty **Gravity** → **Gravity Provider** (Use Gravity ticked, defaults).
2. **Layers (important):**
   - **XR Origin** → Layer **Ignore Raycast** → *No, this object only*.
   - **Locomotion** → Layer **Ignore Raycast** → *Yes, change children*.
   Otherwise the ground check hits the user's own capsule and the user floats after a jump.
3. Play → walk off the ledge → you fall.
4. Locomotion → Create Empty **Jump** → **Jump Provider** → Jump Input = *Input Action Reference* → **XRI Right Locomotion/Jump** → Jump Height **1**.
5. Play → **] + 1** jumps. The ledge can be jumped onto, the tall platform can't.

![](../media/screenshots/06_Section6_GravityProvider.jpg)
![](../media/screenshots/07_Section6_JumpProvider.jpg)

## 7. Rays and the Teleport Interactor
1. Locomotion → Create Empty **Teleportation** → **Teleportation Provider** (no input).
2. Drag `Starter Assets/Prefabs/Interactors/Teleport Interactor` onto **Left Controller** and **Right Controller**; set each transform to **Y = -0.02, Z = -0.035** (starts the ray at the controller tip).
3. Left one: XR Ray Interactor → Input Configuration → **Select Input = XRI Left Locomotion/Teleport Mode**. Right one: **XRI Right Locomotion/Teleport Mode**.
4. Raycast Configuration → **Line Type = Projectile Curve** (a parabola that lands on floors and tops).

![](../media/screenshots/09_Section7_RightTeleportInteractor_LineType.jpg)

## 8. Give each controller its job
1. Left Controller → **Add Component → Controller Input Action Manager** → preset **XRI Default Left Controller InputActionManager**. *Near-Far Interactor* = Left_NearFarInteractor, *Teleport Interactor* = left Teleport Interactor, *Ray Interactor* empty. **Smooth Motion Enabled ✔**, Smooth Turn ✘.
2. Right Controller → same with the **Right** preset and right interactors. **Smooth Motion ✘, Smooth Turn ✘**.
3. Play: [ + IJKL moves, ] + J/L snap-turns, ] + hold I shows the teleport arc.

![](../media/screenshots/11_Section8_Left_ControllerInputActionManager.jpg)
![](../media/screenshots/12_Section8_Right_ControllerInputActionManager.jpg)

**Mini Task 3:** tick *Smooth Turn Enabled* on the right → continuous turning. Untick again.

## 9. Teleportation areas and anchors
1. **Floor → Add Component → Teleportation Area**; Interaction Layer Mask = **Teleport**.
2. Project Validation → fix *Interaction Layer 31 should be set to 'Teleport'* if listed.
3. Play → ] + hold I → aim the arc (a reticle appears) → release I.

![](../media/screenshots/14_Section9_Floor_TeleportationArea.jpg)

**Mini Task 4:** while aiming in Play mode, change the right Teleport Interactor's *Line Type* to **Straight Line**, **Bezier Curve**, and Projectile with **Velocity 16**.

| Straight | Bezier | Velocity 16 |
|---|---|---|
| ![](../media/screenshots/26_MiniTask4_StraightLine.jpg) | ![](../media/screenshots/27_MiniTask4_BezierCurve.jpg) | ![](../media/screenshots/28_MiniTask4_ProjectileCurve_Velocity16.jpg) |

**Anchors**
1. **Anchor_Platform**: Cylinder, scale **(1, 0.05, 1)**, on top of the tall platform, bright material → **Teleportation Anchor** (Teleport Anchor Transform = itself, layer Teleport, collider **not** a trigger) → **Match Orientation = Target Up And Forward**, rotate so its blue Z arrow faces the test area.
2. **Ready-made anchor**: `Starter Assets/DemoSceneAssets/Prefabs/Teleport/` teleport anchor prefab on the ledge (search "Teleport" in the Project window if the path differs).
3. Duplicate one onto the floor by the walls → 3 anchors.

![](../media/screenshots/15_Section9_Anchor_Platform.jpg)

**Mini Task 5:** Anchor_Platform → *World Space Up* → you land keeping your old facing direction.

---

## Lab task
1. In `Lab5_LocomotionScene` move the XR Origin onto the **terrain** (Y = terrain height there).
2. **Teleportation Area** on both terrain tiles (Terrain Collider) + keep it on the floor.
3. Keep the three anchors (platform anchor uses **Target Up And Forward**, facing a point of interest).
4. The ledge/ramp is the gravity demo.
5. Play test: walk on the terrain, snap turn, jump, walk off the ledge, teleport to every anchor.
6. Record 20–30 s (Win + Alt + R).

![](../media/screenshots/22_LabTask_Terrain_TeleportationArea.jpg)
![](../media/screenshots/24_Hierarchy_XROrigin_FullyExpanded.jpg)

## Troubleshooting
| Problem | Fix |
|---|---|
| User floats after jumping | XR Origin + Locomotion must be on **Ignore Raycast** (Section 6). |
| Teleport ray never shows a reticle | Area/anchor Interaction Layer Mask = **Teleport**; fix layer 31 in Project Validation; the target needs a non-trigger collider. |
| User sinks into the floor | Character Controller Center/Height values, XR Origin Y = floor height. |
| Walking through walls | You used WASD (moves the head). Use [ + IJKL. |
