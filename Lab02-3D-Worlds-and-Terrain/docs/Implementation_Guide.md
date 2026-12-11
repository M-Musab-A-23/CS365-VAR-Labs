# Lab 02 Implementation Guide

Every section of the manual, in order, followed by both tasks. Values in **bold** are the ones used in this repo. Unity 6.3 LTS, URP.

---

## 0. Project

1. Unity Hub → **Projects → New project** → template **Universal 3D** → name it (this repo used `My Unity Labs Scenes`) → **Create project**.
2. In the Project window create `Assets/Lab02/` (with `Materials/`, `Terrain/`) to keep the lab together.

---

## 1. Creating and navigating in 3D space

### 1a. New scene (three ways)
- **File → New Scene** → choose the *Basic (URP)* template → **Create**. (Tick *Load Additively* only if you want to keep the current scene open too.)
- **Right-click in the Project window → Create → Scene** → name it. Unity copies the Basic template without opening the dialog.
- From code (`EditorSceneManager.NewScene`), covered in a later lab.

Select each object of the new scene in the Hierarchy and look at its components: **Main Camera** (Camera, Audio Listener, Universal Additional Camera Data), **Directional Light** (Light), **Global Volume** (Volume).

### 1b. Loading scenes
- Double-click the `.unity` asset, or **File → Open Scene**, or **File → Recent Scenes**. Unity asks to save unsaved changes.

### 1c. Customise the workspace
- Drag a window tab into another tab area to dock it next to the existing tabs, or onto an edge (dock zone) to split the window.
- Save it from **Layout (top-right) → Save Layout…**. Built-in layouts: *Default, 2 by 3, 4 Split, Tall, Wide*.

### 1d. Navigating

| Tool | How |
|---|---|
| Orientation gizmo (top-right of Scene view) | Click an axis cone to look along it; click the centre cube / *Persp* label to switch **Perspective ↔ Isometric (orthographic)** |
| Arrow keys | Up/Down move forward/back, Left/Right pan, **Shift** = faster |
| View tool (**Q**) | LMB drag = pan, **Alt + LMB** = orbit, **Alt + RMB** = zoom |
| Flythrough | Hold **RMB**: **W/S** forward/back, **A/D** strafe, **Q/E** down/up, mouse = look |

---

## 2. Exporting a scene

1. Save the scene (**Ctrl + S**).
2. Project window → right-click the `.unity` file → **Export Package…**
3. Keep **Include dependencies** ticked (adds materials, meshes, textures, scripts used by the scene). Untick anything unrelated.
4. **Export…** → name it `LabTask_Scene_YourQalamID.unitypackage` → **Save**.

## 3. Importing a custom package

1. **Assets → Import Package → Custom Package…** → pick the `.unitypackage` → **Import** (all items ticked). Media files can also be dragged straight into the Project window.
2. Open the imported scene. In the Hierarchy find **Character** and double-click each child to frame it.
3. Practise: **RMB + W/A/S/D** (A/D strafe left/right, S moves back), and orbit: select *Character* → **F** → **Alt + LMB** drag. Looking around rotates the view about your own position; orbiting keeps the target fixed and moves you around it.

## 4. Windows build

1. Unity Hub → **Installs → ⋮ → Add modules → Windows Build Support (IL2CPP)**.
2. Open and save the scene to build.
3. **File → Build Profiles** → select **Windows** (click *Switch Platform* if needed).
4. **Scene List → Add Open Scenes**; untick scenes you don't want.
5. **Player Settings**: Product Name, resolution (*Fullscreen Window*), architecture *x86_64*.
6. **Build** → choose an empty folder such as `Builds/Lab02` (outside `Assets`) → wait. The output is `<Product>.exe` plus a `_Data` folder.

---

## Task 1: Multi-layered model (tower crane)

### Rules that keep the hierarchy clean
- **Groups are empty GameObjects** (*right-click → Create Empty*) with scale **(1, 1, 1)**.
- **Visible parts are primitives** (*right-click → 3D Object → Cube / Cylinder / Plane*) placed *inside* a group. Only leaves get non-uniform scale.
- To parent, drag an object onto another in the Hierarchy. Its Transform then shows values **relative to the parent** (local space).

### Build order
1. Empty **Crane** at (0, 0, 0).
2. **Base** (empty) → children: *Platform* (flat cube, concrete), *Ballast Block Left / Right* (cubes on the platform), *Anchor Frame* (thin cube frame).
3. **Tower** (empty) → *Mast* (tall thin cube, yellow), *Mast Collar* (short wide cube at the top), *Ladder* (thin dark cube on one face).
4. **Slewing Unit** (empty, placed on top of the mast) →
   - *Turntable* (flat cylinder),
   - **Cabin** (empty) → *Cabin Body* (yellow cube), *Cabin Window* (thin blue-glass cube on the front face),
   - **Jib** (empty) → *Main Jib* (long thin cube forward), *Jib Rail* (thin dark cube under it), *Counter Jib* (short cube backward), *Counterweight* (red block at its end), *Tower Apex* (small upright cube), *Fore Stay* and *Back Stay* (thin grey cubes tilted from apex to jib ends),
     - **Trolley** (empty, on the jib) → *Trolley Body*, *Hoist Cable* (very thin tall cylinder),
       - **Hook Block** (empty, at the cable bottom) → *Block Body* (red cube), *Hook* (small cylinder).
5. Materials: **Project → Create → Material** (shader *Universal Render Pipeline/Lit*) → set **Base Map** colour. Six were used:

| Material | Colour | Used on |
|---|---|---|
| Crane Yellow | yellow | Mast, Jib, Cabin body |
| Dark Steel | dark grey | Turntable, Ladder, Jib rail, Trolley |
| Warning Red | red | Counterweight, Hook block |
| Glass | tinted blue (Surface *Transparent*) | Cabin window |
| Grey Steel | mid grey | Hoist cable, stays |
| Concrete | light grey | Platform, ballast |

6. **Test the hierarchy**: select **Slewing Unit** → set Rotation Y = **42**. Everything below it turns, the Tower and Base don't.

Screenshots: full expanded hierarchy, the Jib selected (local transform), the Slewing Unit rotated.

![](../media/screenshots/01_crane_full_hierarchy.jpg)
![](../media/screenshots/03_slewing_unit_rotated_42.jpg)

7. Save as `Lab02_Task1.unity` and export it (Section 2).

---

## Task 2: Terrain environment

### T1. Terrain and neighbour
1. New scene `Lab02_Task2.unity`. **GameObject → 3D Object → Terrain**.
2. Select it → Inspector **Terrain Settings (gear)** → *Mesh Resolution*: Terrain Width **500**, Length **500**, Height **220**.
3. **Create Neighbor Terrains** (first toolbar button) → click the highlighted square on the **west** side. The new tile shares the settings and the edge is stitched automatically (*Auto connect* on).

### T2. Sculpting (Paint Terrain button)
| Tool | Use in this world |
|---|---|
| **Raise or Lower Terrain** | Draw a north-south ridge; hold LMB for a steep peak at the north end and a second summit in the south. **Shift + LMB** lowers (the valley). |
| **Set Height** | Height ≈ plateau value → paint the saddle between the summits flat for the citadel. |
| **Stamp / Set Height in steps** | Paint a few flat bands at decreasing heights below the plateau → stepped terraces. |
| **Smooth Height** | Soften rough strokes and seams. |
| **Paint Holes** | Small brush on the steep eastern face → a cave mouth. |

Use large brushes (Size 60–150) for big shapes and small ones (10–25) for detail. Opacity 30–60 gives gentle strokes.

### T3. Texturing (Paint Texture)
1. **Edit Terrain Layers… → Create Layer…** → choose a texture. Create **TL_Grass**, **TL_Rock**, **TL_Stone** (any grass, rock and pale stone textures work, e.g. from the Asset Store or Poly Haven).
2. The first layer covers everything. Select **TL_Rock** and paint the steep faces and high ground; **TL_Stone** on the plateau and terraces. Low opacity blends the layers smoothly.

![](../media/screenshots/05_paint_texture_layers.jpg)

### T4. Vegetation (Paint Trees)
1. **Edit Trees… → Add Tree** → pick a tree prefab (a tall forest tree) and a second one (a low bush/scrub). Free tree assets or SpeedTree samples work.
2. **Forest region**: tall tree, high *Tree Density*, on lower and middle slopes.
3. **Sparse region**: scrub, low density, around the ruins and on the summits.
4. Turn on **Random Tree Rotation** and set *Tree Height / Width* to *Random* ranges for variety. **Shift + LMB** removes trees.

### T5. Lighting, skybox and fog
1. **Directional Light**: Rotation about (35, -40, 0) so it rakes across the terraces, **Shadow Type: Soft Shadows**.
2. **Create → Material**, shader **Skybox/Procedural** (Sun Size ~0.04, Atmosphere Thickness ~1.1).
3. Assign it either on the **Main Camera → Skybox** component (*Add Component → Skybox*), as the manual describes, or for the whole scene in **Window → Rendering → Lighting → Environment → Skybox Material**.
4. Lighting → Environment → **Fog** ticked, Mode **Exponential Squared**, low density for distance haze.
5. **Play** and look at the scene through the camera.

### T6. Architecture (optional extra)
On the plateau, primitives form 12 houses (cube walls + two tilted cubes as a thatch roof), a walled temple with three window gaps, a three-step pedestal with the Intihuatana stone, and arcs of thin cubes as terrace retaining walls. Group them under an empty **Citadel Ruins**.

### T7. Deliverables
- Uncropped screenshots of the terrain (sculpting, texture layers, trees, final view).
- A **20–30 s video** navigating the terrain in the Scene view (Windows: **Win + Alt + R** with Xbox Game Bar).
- Export `Lab02_Task2.unity` as a package with dependencies.

---

## Answers to the questions in Section 3

| Question | Answer |
|---|---|
| What do A, S, D do while holding RMB? | A strafes left, D strafes right, S moves backward (W forward, Q down, E up). |
| Looking around vs. orbiting | Looking around keeps your position and turns your head; orbiting keeps the focus point and moves you around it. |

## Troubleshooting

| Problem | Fix |
|---|---|
| Child object looks skewed after rotating its parent | The parent has non-uniform scale. Keep groups at (1,1,1) and scale only the leaves. |
| Neighbour terrain has a visible seam | Select both tiles, sculpt over the seam with **Smooth Height**; keep *Auto connect* on. |
| Trees are pink / missing | Use URP-compatible tree prefabs, or convert their materials (Edit → Rendering → Materials → Convert to URP). |
| Skybox not visible in Game view | The camera's *Environment → Background Type* must be **Skybox**. |
