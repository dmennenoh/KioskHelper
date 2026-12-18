
using UnityEngine;

namespace KioskHelper
{
    public class KeyboardController : MonoBehaviour
    {
        [SerializeField] private KeyboardConfig config;
        [SerializeField] private KeyboardInputController inputController;
        //Need the Shift key references to be able to set pressed color
        [SerializeField] private KeyboardKey LeftShiftKey;        
        [SerializeField] private KeyboardKey RightShiftKey;
        private KeyboardKey[] keys;
        private bool shiftActive;


        //Sends controller instance and keyboard config SO to each key in the keyboard
        private void Start()
        {
            keys = GetComponentsInChildren<KeyboardKey>(true);

            foreach (KeyboardKey key in keys)
            {
                key.Initialize(this, config);
            }
        }


        //Called by each key on press
        public void OnKeyPressed(KeyboardKey key)
        {
            switch (key.keyType)
            {
                case KeyboardKeyType.Character:
                    string value = shiftActive ? key.shiftValue : key.normalValue;
                    inputController.AddCharacter(value);
                    shiftActive = false;
                    SetShift();
                    break;

                case KeyboardKeyType.Shift:
                    shiftActive = !shiftActive;
                    SetShift();
                    break;

                case KeyboardKeyType.Backspace:
                    inputController.Backspace();
                    shiftActive = false;
                    SetShift();
                    break;

                case KeyboardKeyType.Enter:
                    inputController.Enter();
                    shiftActive = false;
                    SetShift();
                    break;

                case KeyboardKeyType.Space:
                    inputController.Space();
                    shiftActive = false;
                    SetShift();
                    break;
            }
        }

        //Set the key highlight tint to the pressed color
        private void SetShift()
        {
            LeftShiftKey.SetShiftActive(shiftActive);
            RightShiftKey.SetShiftActive(shiftActive);
        }        

    }//class
}//namespace
