
using UnityEngine;

namespace KioskHelper
{
    public class KeyboardController : MonoBehaviour
    {
        [SerializeField] private KeyboardConfig config;
        private KeyboardKey[] keys;
        private bool shiftActive;

        private void Start()
        {
            keys = GetComponentsInChildren<KeyboardKey>(true);

            foreach (KeyboardKey key in keys)
            {
                key.Initialize(this, config);
            }
        }

        public void OnKeyPressed(KeyboardKey key)
        {
            switch (key.keyType)
            {
                case KeyboardKeyType.Character:
                    string value = shiftActive ? key.shiftValue : key.normalValue;

                    //Send character to input handler
                    Debug.Log(value);
                    break;

                case KeyboardKeyType.Shift:
                    shiftActive = !shiftActive;
                    break;

                case KeyboardKeyType.Backspace:
                    Debug.Log("Backspace");
                    break;

                case KeyboardKeyType.Enter:
                    Debug.Log("Enter");
                    break;

                case KeyboardKeyType.Space:
                    Debug.Log("Space");
                    break;
            }
        }
    }
}
