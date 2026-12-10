using UnityEngine;
using UnityEngine.UI;
using TMPro;

/*
/ Attached to the Key asset in KioskHelper\Prefabs
/ 
*/

namespace KioskHelper
{
    public enum KeyboardKeyType
    {
        Character,
        Shift,
        Backspace,
        Enter,
        Space
    }

    public class KeyboardKey : MonoBehaviour
    {
        [Header("Key Configuration")]
        public KeyboardKeyType keyType = KeyboardKeyType.Character;

        public string normalValue;
        public string shiftValue;
        [SerializeField] private bool showShiftValue = false;
        [SerializeField] private bool showShiftValueAsPrimary = false;

        [Header("UI References")]
        [SerializeField] private Button button;
        [SerializeField] private TMP_Text primaryLabel;
        [SerializeField] private TMP_Text secondaryLabel;
        

        private KeyboardController controller;


        //This is called by KeyboardController.Awake() which gets all the attached objects with KeyboardKey
        //components and calls Initialize() on them
        public void Initialize(KeyboardController keyboard, KeyboardConfig config = null)
        {
            controller = keyboard;

            if(keyType == KeyboardKeyType.Character)
            {
                if (showShiftValueAsPrimary)
                {
                    primaryLabel.text = shiftValue;
                }
                else
                {
                    primaryLabel.text = normalValue;
                }
                
            }
            
            if (showShiftValue)
            {
                secondaryLabel.text = shiftValue;
            }
            else
            {
                secondaryLabel.text = "";
            }

            //background graphic
            if(config != null)
            {
                Image im = button.GetComponent<Image>();
                im.sprite = config.keyBackgroundGraphic;
            }
            
            button.onClick.AddListener(HandleClick);
        }

        //Sends this KeyboardKey instance to the controller
        private void HandleClick()
        {
            if (controller != null) controller.OnKeyPressed(this);
        }
    }
}