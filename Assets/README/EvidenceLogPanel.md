# Evidence Log Panel (UI)

Unity can't serialize prefabs outside the editor in this starter pack. Create it in-editor:

1) Create Canvas (Screen Space - Overlay) → Right‑click → UI → Panel (rename to `EvidenceLogPanel`).
2) Add **Vertical Layout Group** if you prefer structured layout.
3) Add **Text (UI)** or **TextMeshPro - Text (UI)** (rename to `LogText`) → Stretch to fill panel → set Font Size ~18, Alignment Upper Left.
4) On an empty GameObject `GameManager`, add components:
   - `InteractionLogger`
   - `EvidenceExporter`
   - `EvidenceUI`
5) Assign:
   - `EvidenceUI.panelRoot` → `EvidenceLogPanel`
   - `EvidenceUI.legacyText` or `EvidenceUI.tmpText` → `LogText`
6) Press Play. Interact with any `InteractableItem` to see logs update live.
