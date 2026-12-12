
using UnityEngine;

namespace KioskHelper
{
    public class KeyboardController : MonoBehaviour
    {
        [SerializeField] private KeyboardConfig config;
        private KeyboardKey[] keys;
        private bool shiftActive;


        //Sends controller instance and config SO to each key in the keyboard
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
                    shiftActive = false;
                    //Send character to input handler
                    Debug.Log(value);
                    break;

                case KeyboardKeyType.Shift:
                    shiftActive = !shiftActive;
                    break;

                case KeyboardKeyType.Backspace:
                    Debug.Log("Backspace");
                    shiftActive = false;
                    break;

                case KeyboardKeyType.Enter:
                    Debug.Log("Enter");
                    shiftActive = false;
                    break;

                case KeyboardKeyType.Space:
                    Debug.Log("Space");
                    shiftActive = false;
                    break;
            }
        }
    }
}
