using System;
using System.Collections.Generic;
using UnityEngine;

namespace CSI.LVR
{
    public enum EvidenceAction { Collect, Inspect, Photograph }

    [Serializable]
    public class LogEntry
    {
        public string timestampUtc;
        public string action;
        public string itemId;
        public string itemName;
        public Vector3 position;
    }

    public class InteractionLogger : MonoBehaviour
    {
        public static InteractionLogger Instance { get; private set; }

        [Header("Runtime Log (read-only)")]
        public List<LogEntry> entries = new List<LogEntry>();

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        public void Log(EvidenceAction action, EvidenceItem item, Vector3 worldPos)
        {
            var entry = new LogEntry
            {
                timestampUtc = DateTime.UtcNow.ToString("o"),
                action = action.ToString(),
                itemId = item != null ? item.id : "unknown",
                itemName = item != null ? item.displayName : "Unknown Item",
                position = worldPos
            };
            entries.Add(entry);
            Debug.Log($"[CSI:LVR] {entry.timestampUtc} {entry.action} {entry.itemName} @ {worldPos}");
        }

        public void Clear()
        {
            entries.Clear();
        }
    }
}
