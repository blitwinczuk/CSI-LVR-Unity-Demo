using UnityEngine;

namespace CSI.LVR
{
    public class GameManager : MonoBehaviour
    {
        public bool trainingMode = true;

        private void Start()
        {
            Debug.Log("[CSI:LVR] GameManager started. Mode: " + (trainingMode ? "Training" : "Exam"));
        }
    }
}
