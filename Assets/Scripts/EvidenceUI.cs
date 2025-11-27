using System.Text;
using UnityEngine;
using UnityEngine.UI;
#if TMP_PRESENT
using TMPro;
#endif

namespace CSI.LVR
{
    public class EvidenceUI : MonoBehaviour
    {
        [Header("UI References")]
        public GameObject panelRoot;         // Assign a Panel GameObject
        public Text legacyText;              // Assign a UI/Text
#if TMP_PRESENT
        public TextMeshProUGUI tmpText;      // Or a TMP text
#endif

        [Header("Input")]
        public KeyCode toggleKey = KeyCode.Tab;
        public KeyCode exportKey = KeyCode.E;

        private InteractionLogger _logger;
        private EvidenceExporter _exporter;

        private void Awake()
        {
            _logger = FindObjectOfType<InteractionLogger>();
            _exporter = FindObjectOfType<EvidenceExporter>();
        }

        private void Update()
        {
            if (Input.GetKeyDown(toggleKey)) Toggle();
            if (Input.GetKeyDown(exportKey)) Export();
            Refresh();
        }

        public void Toggle()
        {
            if (panelRoot != null) panelRoot.SetActive(!panelRoot.activeSelf);
        }

        public void Export()
        {
            _exporter?.ExportCurrentLog();
        }

        void Refresh()
        {
            if (_logger == null) return;

            var sb = new StringBuilder();
            sb.AppendLine("Evidence Log (latest first)\n");
            for (int i = _logger.entries.Count - 1; i >= 0; i--)
            {
                var e = _logger.entries[i];
                sb.AppendLine($"{e.timestampUtc} | {e.action} | {e.itemName} ({e.itemId}) @ {e.position}");                
            }
#if TMP_PRESENT
            if (tmpText != null) tmpText.text = sb.ToString();
            else
#endif
            if (legacyText != null) legacyText.text = sb.ToString();
        }
    }
}
