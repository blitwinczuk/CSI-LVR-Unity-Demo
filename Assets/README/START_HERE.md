# CSI: LVR – Playable Prototype Starter (Unity 2022.3 LTS)

This starter gives you a working **evidence logging prototype** you can drop into a fresh Unity project and play immediately.

## What you get
- **Evidence interactions** (Collect / Inspect / Photograph)
- **Global logger** that records each action (time, item, position)
- **In‑game Evidence Log UI** (toggle with `Tab` on keyboard or `Y` on gamepad). Shows the latest actions.
- **Export to JSON** with SHA256 hash (for integrity / chain-of-custody demo).
- Dual‑input support: works with **XR Interaction Toolkit** (VR) *and* simple **mouse clicks** (desktop) for quick testing.

> ⚠️ This includes scripts and setup steps, not Unity assets. You’ll plug in a room and a few props from the Asset Store or Unity samples.

---

## 1) Create a fresh project
- **Unity**: 2022.3 LTS (recommended)
- **Template**: 3D (URP optional)

## 2) Install packages (Window → Package Manager)
- **XR Plugin Management**
- **OpenXR**
- **XR Interaction Toolkit** (2.5+)
- (Optional) **TextMeshPro** (Unity will auto-install on first use)

## 3) XR settings (Edit → Project Settings)
**XR Plugin Management**
- Desktop (if using Link): enable **OpenXR**.
- Android (Quest 2/3): enable **OpenXR**.

**OpenXR → Features (Android)**
- Enable **Meta Quest Support**.
- Enable **Hands** (optional).

**Player → Other Settings (Android)**
- **Scripting Backend**: IL2CPP
- **Architecture**: ARM64
- **Minimum API Level**: 29 (Android 10)
- **Graphics API**: Vulkan (primary), GLES3 (secondary)

## 4) Import this starter
- Copy the `Assets/` contents from this starter into your Unity project’s `Assets/` folder.
- Open scene: create a new scene `CrimeScene` and save it under `Assets/Scenes`.

## 5) Build the scene (quick)
1. Create a **Plane** for the floor and add walls (or import a free room asset).
2. Add an **XR Origin (Action‑based)** (GameObject → XR → Room‑Scale XR Origin (Action‑based)).  
   - For desktop testing without a headset, you can also use a simple **Capsule** + **CharacterController** and a **Camera**.
3. Create a **Canvas** (Screen Space – Overlay) and add the prefab `EvidenceLogPanel` later (see step 7).

## 6) Make evidence items
- In `Assets/Resources/`, right‑click → Create → **CSI LVR → Evidence Item** (ScriptableObject). Fill fields like:
  - ID: `phone_01`, Name: `Mobile Phone`, Category: `Device`, Score: `10`.
- Place a 3D object in the scene (cube/mesh) → Add **EvidenceInstance** + assign your Evidence Item.
- Add **InteractableItem** → choose the default action (Collect / Inspect / Photograph).
- (If using XR): also add **XR Simple Interactable** *or* **XR Grab Interactable** to support Select events.

## 7) Add the UI
- Create an empty GameObject **GameManager** → add components:
  - **InteractionLogger**
  - **EvidenceExporter**
  - **EvidenceUI**
- Drag the prefab `Assets/UI/EvidenceLogPanel.prefab` once you create it OR just add a Panel with a `Text (UI)` child and assign it in **EvidenceUI**.
- Press **Play**. Click an item (mouse) or Select (XR) → logs appear. Press **Tab** to toggle panel. Press **E** to export JSON.

## 8) Controls (default)
- **Mouse**: Click item to trigger its default action.
- **XR**: Select/Activate on item (Trigger/Grip depending on your setup).
- **Tab / Y**: Toggle Evidence Log panel.
- **E / A**: Export JSON (logs to `persistentDataPath`).

## 9) Where is the export?
- Desktop: `%USERPROFILE%/AppData/LocalLow/<Company>/<Product>/Exports`
- macOS: `~/Library/Application Support/<Company>/<Product>/Exports`
- Quest: `/sdcard/Android/data/<bundle.id>/files/Exports/`
  - File names like `evidence_log_YYYYMMDD_HHMMSS.json` with a sibling `.sha256`.

---

## Minimal flow checklist
- [ ] Create 5–7 evidence items (ScriptableObjects)
- [ ] Drop meshes in scene, add **EvidenceInstance** + **InteractableItem**
- [ ] Add **InteractionLogger** + **EvidenceUI** + **EvidenceExporter** to a GameObject
- [ ] Press Play → Interact → View log → Export JSON

---

## Credits / License
Use and modify freely for your university project. No warranty. © 2025 CSI: LVR team.
