using UnityEngine;

namespace GasAnalyzerPrototype
{
    public class GasAnalyzerController : MonoBehaviour
    {
        public GameObject display;
        public KeyCode testKey = KeyCode.E;

        private bool isOn = false;
        private float holdTime = 3f;
        private float timer = 0f;
        private bool holding = false;

        void Update()
        {
            if (Input.GetKeyDown(testKey))
            {
                holding = true;
                timer = 0f;
            }

            if (holding && Input.GetKey(testKey))
            {
                timer += Time.deltaTime;

                if (timer >= holdTime)
                {
                    ToggleDevice();
                    holding = false;
                }
            }

            if (Input.GetKeyUp(testKey))
            {
                holding = false;
            }
        }

        void ToggleDevice()
        {
            isOn = !isOn;
            if (display) display.SetActive(isOn);
        }
    }
}
