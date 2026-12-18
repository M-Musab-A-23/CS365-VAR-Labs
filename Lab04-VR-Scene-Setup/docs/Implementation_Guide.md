# Lab 04 Implementation Guide

Unity 6.3 LTS (URP). Continue in the same project as Labs 02–03 so the terrain, prefabs and scripts are available. Create `Assets/Lab04/{Scenes, Scripts}`.

---

## 1. Prepare the project (URP check)
1. **Edit → Project Settings → Graphics** → *Default Render Pipeline* must be a URP asset (`PC_RPAsset`).
2. **Project Settings → Quality** → the level with the green tick under the **Android** column must use a URP asset (`Mobile_RPAsset`).

![](../media/screenshots/01_Graphics_URP_Asset.jpg)
![](../media/screenshots/02_Quality_Android_Mobile_RPAsset.jpg)

## 2. Android Build Support
1. Unity Hub → **Installs → ⋮ → Add modules** → tick **Android Build Support**, **OpenJDK**, **Android SDK & NDK Tools** → Install (accept the licence).
2. Restart Unity → **Edit → Preferences → External Tools**: JDK, SDK, NDK and Gradle all *Installed with Unity*.

![](../media/screenshots/04_Preferences_ExternalTools_Android.jpg)

## 3. XR packages
1. **Project Settings → XR Plug-in Management → Install XR Plugin Management**.
2. **Window → Package Management → Package Manager → In Project**: *Input System* is already there.
3. **Project Settings → Player → Other Settings → Active Input Handling = Both** → let the editor restart. This keeps the Lab 03 keyboard scripts working.
4. Package Manager → **Unity Registry** → *XR Interaction Toolkit* → pick a **3.x** version → **Install** (or *+ → Install package by name* → `com.unity.xr.interaction.toolkit`).

![](../media/screenshots/05_PackageManager_XR_Packages.jpg)
![](../media/screenshots/06_Player_ActiveInputHandling_Both.jpg)

## 4. XR Plug-in Management and OpenXR
1. XR Plug-in Management → **Android tab** → tick **OpenXR** (installs the OpenXR Plugin; restart if asked).
2. **XR Plug-in Management → OpenXR → Android tab → Enabled Interaction Profiles → +**: *Oculus Touch Controller Profile*, *Meta Quest Touch Plus Controller Profile*, *Meta Quest Touch Pro Controller Profile*.
3. **PC tab**: tick **OpenXR** and add the same three profiles.

![](../media/screenshots/07b_XRPluginManagement_Android_OpenXR.jpg)
![](../media/screenshots/08_OpenXR_Android_InteractionProfiles.jpg)

## 5. XRI samples
Package Manager → *XR Interaction Toolkit* → **Samples** → **Import** *Starter Assets* and *XR Interaction Simulator*. They appear in `Assets/Samples/XR Interaction Toolkit/3.6.1/`.

> If the Console shows *Could not parse input action in JSON format*: select *XRI Default Input Actions*, tick **Generate C# Class → Apply**, then untick → **Apply**.

![](../media/screenshots/10_XRI_Samples_Imported.jpg)

## 6. Project Validation
**XR Plug-in Management → Project Validation** → **Android tab → Fix All**, repeat until no red errors; then the **PC tab**. (Importing *TMP Essentials* may be one of the fixes.) Yellow warnings are allowed.

![](../media/screenshots/11_ProjectValidation_PC_NoErrors.jpg)

## 7. XRI Default Input Actions
1. Double-click `Starter Assets/XRI Default Input Actions`. Action maps: *XRI Head, XRI Left, XRI Right, XRI Left/Right Interaction, XRI Left/Right Locomotion, XRI UI*.
2. *XRI Right Interaction*: **Activate** is a *Button* (pressed / not pressed), **Activate Value** is a *Value* (0–1 by how far the trigger is pulled). *Select / Select Value* do the same for the grip.
3. Select the asset → Inspector **Assign as the Project-wide Input Actions** → confirm.
4. **Project Settings → Input System Package**: *Project-wide Actions* = XRI Default Input Actions.

![](../media/screenshots/13_XRI_Default_Input_Actions.jpg)
![](../media/screenshots/14_InputSystem_ProjectWide_XRI_Actions.jpg)

## 8. VR rig from scratch
1. **File → New Scene → Basic (URP)** → save as `Assets/Lab04/Scenes/Lab4_VRScene`. Add a **Plane** at (0, 0, 0) and two or three Lab 03 prefabs a few metres in front.
2. **Delete Main Camera.**
3. *Right-click Hierarchy → XR → XR Origin (VR)* → children: *Camera Offset → Main Camera*. Leave **Tracking Origin Mode** = *Not Specified*.
4. *Main Camera* already has **Tracked Pose Driver (Input System)** bound to the headset (XRHMD).
5. *XR Origin* → **Add Component → Input Action Manager** → *Action Assets* **+** → *XRI Default Input Actions*.
6. *Camera Offset → Create Empty* ×2: **Left Controller**, **Right Controller** (reset transforms).
7. *Left Controller* → **Add Component → Tracked Pose Driver (Input System)** → for **Position / Rotation / Tracking State Input** click ⋮ → **Use Reference** → *XRI Left/Position*, *XRI Left/Rotation*, *XRI Left/Tracking State*. Repeat on *Right Controller* with *XRI Right/...*.
8. Models: drag `Starter Assets/Prefabs/Controllers/XR Controller Left` onto *Left Controller* (reset **position only**), *XR Controller Right* onto *Right Controller*.
9. Rays: drag `Starter Assets/Prefabs/Interactors/Left_NearFarInteractor` onto *Left Controller* and *Right_NearFarInteractor* onto *Right Controller* (reset transforms).
10. *Right-click → XR → Interaction Manager* (if not already present). **Ctrl + S.**

> Don't use the ready-made *XR Origin (XR Rig)* prefab in this lab.

![](../media/screenshots/17_MainCamera_TrackedPoseDriver_XRHMD.jpg)
![](../media/screenshots/18_LeftController_TrackedPoseDriver.jpg)

**Mini Task 1:** screenshot of the fully expanded rig + one line per object (see README).

![](../media/screenshots/16_MiniTask1_XROrigin_Rig_Hierarchy.jpg)

## 9. XR Interaction Simulator
1. Drag `Samples/.../XR Interaction Simulator/XR Interaction Simulator` prefab into the scene (not inside the rig).
2. **Simulator Settings**: *Left Controller Transform* = Left Controller, *Right Controller Transform* = Right Controller. Leave *Camera Transform* empty.
3. Play → click the Game view → watch Main Camera / controller transforms change in the Inspector.

![](../media/screenshots/19_Simulator_Controller_Transforms.jpg)

**Mini Task 2 (simulator only):**
| Goal | Keys | Screenshot |
|---|---|---|
| Look up at the sky | **H** (headset) → **↑ arrow** / RMB + mouse up | ![](../media/screenshots/23_MiniTask2_LookUp_Sky.jpg) |
| Raise the right controller above head height | **]** → hold **E** | ![](../media/screenshots/24_MiniTask2_RightController_Raised.jpg) |
| Point the left controller at the Lab 03 prefabs | **[** → RMB + mouse / arrows | ![](../media/screenshots/25_MiniTask2_LeftController_Pointing.jpg) |

## 10. Controller button in a script
1. Create `Assets/Lab04/Scripts/TriggerColorChanger.cs` (code in this repo): an `InputActionReference triggerAction`, and in `Update()` `triggerAction.action.ReadValue<float>()` is used to `Color.Lerp(white, red, value)`.
2. Add a **Trigger Cube** in front of the rig → attach the script → **Trigger Action = XRI Right Interaction/Activate Value**.
3. Play → **]** → hold **T** → the cube turns red.

![](../media/screenshots/22_TriggerCube_Components.jpg)
![](../media/screenshots/26_Trigger_Held_Cube_Red.jpg)

**Mini Task 3:** duplicate as `GripScaler.cs`, read **XRI Right Interaction/Select Value** and scale `baseScale * Lerp(1, 1.5, value)`. Hold **G** → the cube grows to 1.5x.

![](../media/screenshots/27_Grip_Held_Cube_Scaled.jpg)

## 11. Android build
1. **Untick the XR Interaction Simulator** GameObject → save.
2. **File → Build Profiles → Scene List → Add Open Scenes** (only `Lab4_VRScene` ticked).
3. Select **Android → Switch Platform** (first time re-imports assets).
4. **Player Settings → Android → Other Settings**:
   - Package Name `com.nust.var.lab4.<yourqalamid>`
   - Minimum API Level **Android 10 (API 29)**
   - Scripting Backend **IL2CPP**
   - Target Architectures **ARM64 only** (untick ARMv7)
   - Graphics APIs: leave as Project Validation sets it (Vulkan)
5. Project Validation → Android → fix remaining errors.
6. **Build** → create a `Builds` folder next to the project (not in Assets) → `Lab4_Name_QalamID.apk`.
7. Console: *Build completed with a result of 'Succeeded'*. Re-enable the simulator.

![](../media/screenshots/28_BuildProfiles_Android.jpg)
![](../media/screenshots/29_Player_Android_OtherSettings.jpg)
![](../media/screenshots/30_Build_Succeeded.jpg)

---

## Lab task: VR walkthrough
| Requirement | Done |
|---|---|
| Lab 02 terrain | Machu Picchu terrain (2 tiles, grass/rock/stone layers, trees, skybox, fog) copied into `Lab4_VRScene` |
| Lab 03 physics zone | Platform with an **ice ramp** (PM_Ice) and a **rubber ramp** (PM_Rubber), Rigidbody prefabs, `PrefabSpawner` releasing balls and crates every 0.8 s |
| Hand-built rig | Standing on the terrain facing the physics zone, nothing in front of the camera |
| Trigger object | **Trigger Cube** with `TriggerColorChanger` |
| Test | Play with the simulator: look around, move both controllers, use the trigger |
| Build | Simulator off → Validation clean → `Lab4_Musab_463963.apk` → simulator on |

![](../media/screenshots/31_LabTask_SceneView.jpg)
![](../media/screenshots/32_LabTask_Play_Simulator.jpg)

Video: [`media/video/Lab04_Demo.mp4`](../media/video/Lab04_Demo.mp4).

## Troubleshooting
| Problem | Fix |
|---|---|
| Controllers don't move in Play mode | Assign Left/Right Controller in the simulator; check the Tracked Pose Driver references. |
| Script throws `NullReferenceException` on `triggerAction` | Assign *XRI Right Interaction/Activate Value* in the Inspector. |
| Nothing works on the headset | The simulator is still enabled; disable it. |
| Build fails for ARMv7 / Mono | Use **IL2CPP + ARM64 only**. |
