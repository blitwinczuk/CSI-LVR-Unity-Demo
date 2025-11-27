using UnityEngine;

namespace CSI.LVR
{
    [CreateAssetMenu(menuName = "CSI LVR/Evidence Item", fileName = "EvidenceItem")]
    public class EvidenceItem : ScriptableObject
    {
        [Tooltip("Unique ID, e.g., phone_01")]
        public string id = "item_id";
        public string displayName = "New Evidence";
        public string category = "General";
        [Tooltip("Default score awarded when correctly collected")]
        public int scoreValue = 0;
    }
}
