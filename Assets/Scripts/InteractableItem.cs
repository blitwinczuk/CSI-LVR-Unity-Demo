using UnityEngine;
#if UNITY_XR_INTERACTION_TOOLKIT
using UnityEngine.XR.Interaction.Toolkit;
#endif

namespace CSI.LVR
{
    public class InteractableItem : MonoBehaviour
    {
        public EvidenceAction defaultAction = EvidenceAction.Collect;

        private EvidenceInstance _instance;

        private void Awake()
        {
            _instance = GetComponent<EvidenceInstance>();
        }

        private void Start()
        {
#if UNITY_XR_INTERACTION_TOOLKIT
            // Add XR Simple Interactable if present to hook into select events
            var simple = GetComponent<XRBaseInteractable>();
            if (simple != null)
            {
                simple.selectEntered.AddListener(_ => Trigger());
            }
#endif
        }

        // Desktop quick test (no XR): mouse click triggers
        private void OnMouseDown()
        {
            Trigger();
        }

        public void Trigger()
        {
            var item = _instance != null ? _instance.evidence : null;
            InteractionLogger.Instance?.Log(defaultAction, item, transform.position);
        }
    }
}
