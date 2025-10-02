using UnityEngine;
using TMPro;

namespace GasAnalyzerPrototype
{
    public class GasAnalyzerDisplay : MonoBehaviour
    {
        [Header("UI")]
        public TMP_Text distanceText;

        [Header("Raycast")]
        public Transform rayOrigin;
        public float rayLength = 50f;
        public LayerMask detectionMask;

        void Update()
        {
            if (distanceText == null) return;

            Ray ray = new Ray(rayOrigin.position, rayOrigin.forward);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit, rayLength, detectionMask))
            {
                if (hit.collider.CompareTag("DangerZone"))
                {
                    float distance = hit.distance;
                    distanceText.text = distance.ToString("F2") + " ì";
                }
                else
                {
                    distanceText.text = "---";
                }
            }
            else
            {
                distanceText.text = "---";
            }
        }

        void OnDrawGizmos()
        {
            if (rayOrigin)
            {
                Gizmos.color = Color.green;
                Gizmos.DrawRay(rayOrigin.position, rayOrigin.forward * rayLength);
            }
        }
    }
}
