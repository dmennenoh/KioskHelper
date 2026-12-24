using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.InputSystem;

/*
/ Attached to the Key asset in KioskHelper\Prefabs
/ Controls each individual key in the keyboard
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
        Space,
        Tab
    }

    public class KeyboardKey : MonoBehaviour
    {
        [Header("Key Configuration")]
        public KeyboardKeyType keyType = KeyboardKeyType.Character;

        public string normalValue;
        public string shiftValue;
        [SerializeField] private bool showShiftValue = false;
        [SerializeField] private bool showShiftValueAsPrimary = false;

        [Header("Style Overrides")]
        [SerializeField] private KeyboardKeyStyle keyStyle;
       
        private Button button;
        private TMP_Text primaryLabel;
        private TMP_Text secondaryLabel;
        //Original button colors from the button component, or config, or overrides if present
        private ColorBlock buttonColors;        
        //color block containing the colors for the shift key - when it's 'shifted'
        //assigns the pressed color to normal and highlighted so that the key stays 'pressed'
        private ColorBlock shiftedButtonColors;
        private KeyboardController controller;

        private KeyboardConfig config; 
        

        //Get references in Awake before the controller calls Initialize() in its Start()
        private void Awake()
        {
            button = GetComponent<Button>();

            //original colors as definied in the Button component of the prefab
            //can be overridden by KBDConfig, or individual key styles
            buttonColors = button.colors;
            shiftedButtonColors = button.colors;

            shiftedButtonColors.normalColor = buttonColors.pressedColor;
            shiftedButtonColors.highlightedColor = buttonColors.pressedColor;

            secondaryLabel = transform.Find("shiftedText").GetComponent<TMP_Text>();
            primaryLabel = transform.Find("regularText").GetComponent<TMP_Text>();
        }


        //This is called by KeyboardController.Start() which gets all the attached objects with KeyboardKey
        //components and calls Initialize() on them
        // kbdController - reference to the controller so the key can call OnKeyPressed()
        // _config - a KeyboardConfig scriptable object asset used for overall keyboard styling
        public void Initialize(KeyboardController kbdController, KeyboardConfig _config = null)
        {
            controller = kbdController;     
            config = _config;

            Image im = button.GetComponent<Image>();

            if (config)
            {
                if(config.keyboardFont != null)
                {
                    primaryLabel.font = config.keyboardFont;
                    secondaryLabel.font = config.keyboardFont;
                }

                //set font size
                primaryLabel.fontSize = config.primaryFontSize;
                secondaryLabel.fontSize = config.secondaryFontSize;
                
                //override default buttonColors with the ones set in the config
                buttonColors.normalColor = config.normalColor;
                buttonColors.highlightedColor = config.highlightedColor;
                buttonColors.pressedColor = config.pressedColor;
                button.colors = buttonColors;
                
                shiftedButtonColors.normalColor = config.pressedColor;
                shiftedButtonColors.highlightedColor = config.pressedColor;

                if(config.keyGraphic)
                {
                    im.sprite = config.keyGraphic;
                }

                //label colors
                primaryLabel.color = config.primaryFontColor;
                secondaryLabel.color = config.secondaryFontColor;

                //label nudges
                primaryLabel.rectTransform.anchoredPosition += config.primaryTextNudge;
                secondaryLabel.rectTransform.anchoredPosition += config.secondaryTextNudge;
            }

            //Used for the main A-Z keys to show the uppercase (shifted) text in the primary position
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
           
            //Individual key overrides - applied after any config
            if(keyStyle)
            {
                if(keyStyle.keyIcon != null)
                {
                    Image icon = transform.Find("icon").GetComponent<Image>();

                    primaryLabel.text = "";
                    secondaryLabel.text = "";
                    
                    icon.sprite = keyStyle.keyIcon;
                    icon.SetNativeSize();
                    
                    //set icon tint to the primary font color
                    if(config)
                    {
                        icon.color = config.primaryFontColor;
                    }

                    //if override enabled set icon tint to the override color
                    if(keyStyle.overrideIconTint)
                    {
                        icon.color = keyStyle.iconTint;
                    }
                    //defaults to 0,0 unless changed in the overrides section
                    icon.rectTransform.anchoredPosition += keyStyle.iconNudge;
                }

                //Button color overrides
               
                if (keyStyle.overrideNormalColor)
                {
                    buttonColors.normalColor = keyStyle.normalColor;
                }
                if(keyStyle.overrideHighlightedColor)
                {
                    buttonColors.highlightedColor = keyStyle.highlightedColor;
                }
                if (keyStyle.overridePressedColor)
                {
                    buttonColors.pressedColor = keyStyle.pressedColor;
                    shiftedButtonColors.normalColor = keyStyle.pressedColor;
                    shiftedButtonColors.highlightedColor = keyStyle.pressedColor;
                }
                button.colors = buttonColors;

                //apply individual font size overrides set in the inspector
                if (keyStyle.overridePrimaryFontSize)
                {
                    primaryLabel.fontSize = keyStyle.primaryFontSize;
                }
                if(keyStyle.overrideSecondaryFontSize)
                {
                    secondaryLabel.fontSize = keyStyle.secondaryFontSize;
                }    

                primaryLabel.rectTransform.anchoredPosition += keyStyle.primaryTextNudge;
                secondaryLabel.rectTransform.anchoredPosition += keyStyle.secondaryTextNudge;

            }//keyStyle overrides                   
            
            button.onClick.AddListener(HandleClick);
        }


        //Sends this KeyboardKey instance to the controller
        private void HandleClick()
        {
            if (controller != null) controller.OnKeyPressed(this);
        }


        public void SetShiftActive(bool active)
        {            
            button.colors = active ? shiftedButtonColors : buttonColors;
        }

    }//class
}//namespace