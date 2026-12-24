
using UnityEngine;

/*
    Keyboard Controller
    Initializes all active keys in the keyboard
    Calls the appropriate methods in the input controller whenever a key is pressed
*/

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
        private bool shiftPressed;


        //Sends controller instance and keyboard config SO to each key in the keyboard
        private void Start()
        {
            keys = GetComponentsInChildren<KeyboardKey>();//don't get inactive keys

            foreach (KeyboardKey key in keys)
            {
                key.Initialize(this, config);
            }
        }


        //Called by each key on press
        //Calls the appropriate function in the Input Controller
        public void OnKeyPressed(KeyboardKey key)
        {
            switch (key.keyType)
            {
                case KeyboardKeyType.Character:
                    string value = shiftPressed ? key.shiftValue : key.normalValue;
                    inputController.AddCharacter(value);
                    shiftPressed = false;
                    SetShift();
                    break;

                case KeyboardKeyType.Shift:
                    shiftPressed = !shiftPressed;
                    SetShift();
                    break;

                case KeyboardKeyType.Backspace:
                    inputController.Backspace();
                    shiftPressed = false;
                    SetShift();
                    break;

                case KeyboardKeyType.Enter:
                    inputController.Enter();
                    shiftPressed = false;
                    SetShift();
                    break;

                case KeyboardKeyType.Space:
                    inputController.Space();
                    shiftPressed = false;
                    SetShift();
                    break;

                case KeyboardKeyType.Tab:
                    inputController.Tab();
                    shiftPressed = false;
                    SetShift();
                    break;
            }
        }

        //Set the shift keys color to highlighted or not depending if shift is 'pressed'
        private void SetShift()
        {
            if (LeftShiftKey.gameObject.activeInHierarchy)
            {
                LeftShiftKey.SetShiftActive(shiftPressed);
            }
            if (RightShiftKey.gameObject.activeInHierarchy)
            {
                RightShiftKey.SetShiftActive(shiftPressed);
            }
            
        }        

    }//class
}//namespace
