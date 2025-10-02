using UnityEngine;

namespace GasAnalyzerPrototype
{
    [RequireComponent(typeof(LineRenderer))]
    public class CableConnector : MonoBehaviour
    {
        public Transform cableStart;
        public Transform probe;
        public int segments = 10;
        public float sag = 0.1f;

        private LineRenderer lr;

        void Start()
        {
            lr = GetComponent<LineRenderer>();
            lr.positionCount = segments;
        }

        void Update()
        {
            if (!cableStart || !probe) return;

            Vector3 start = cableStart.position;
            Vector3 end = probe.position;

            for (int i = 0; i < segments; i++)
            {
                float t = i / (float)(segments - 1);
                Vector3 point = Vector3.Lerp(start, end, t);

                point.y -= Mathf.Sin(t * Mathf.PI) * sag;

                lr.SetPosition(i, point);
            }
        }
    }
}
