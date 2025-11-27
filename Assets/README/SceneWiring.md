# Scene wiring (quick)

1) Create an empty scene called **CrimeScene**.
2) Add **XR Origin (Action‑based)** (if using VR) or a **Main Camera** and **Capsule** (for desktop).
3) Add a **Plane** as floor at Y=0.
4) Add 3–5 primitive objects (Cube/Sphere) as placeholders for evidence:
   - Add **EvidenceInstance** component.
   - Assign an **EvidenceItem** ScriptableObject (create under `Assets/Resources`).
   - Add **InteractableItem** and set default action (Collect/Inspect/Photograph).
5) Add the **UI** (see `Assets/README/EvidenceLogPanel.md`).

Press **Play**. Click or Select objects to log actions. Press **E** to export JSON.
