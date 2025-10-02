using UnityEngine;

namespace GasAnalyzerPrototype
{
    public class PickUpGasAnalyzer : MonoBehaviour
    {
        [Header("References")]
        public Transform rightHandPoint;
        public Transform leftHandPoint;
        public Transform gasAnalyzer;
        public Transform probe;

        [Header("Settings")]
        public KeyCode pickKey = KeyCode.F;

        private bool isPlayerInTrigger = false;
        private bool isPickedUp = false;

        void Update()
        {
            if (isPlayerInTrigger && !isPickedUp && Input.GetKeyDown(pickKey))
            {
                PickUp();
            }
        }

        void PickUp()
        {
            gasAnalyzer.SetParent(rightHandPoint);
            gasAnalyzer.localPosition = Vector3.zero;
            gasAnalyzer.localRotation = Quaternion.identity;

            probe.SetParent(leftHandPoint);
            probe.localPosition = Vector3.zero;
            probe.localRotation = Quaternion.identity;

            isPickedUp = true;
        }

        void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("Player"))
            {
                isPlayerInTrigger = true;
            }
        }

        void OnTriggerExit(Collider other)
        {
            if (other.CompareTag("Player"))
            {
                isPlayerInTrigger = false;
            }
        }
    }
}
