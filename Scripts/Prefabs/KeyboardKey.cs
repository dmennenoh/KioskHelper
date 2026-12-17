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

        [Header("Style Overrides")]
        [SerializeField] private KeyboardKeyStyle keyStyle;
       
        private Button button;
        private TMP_Text primaryLabel;
        private TMP_Text secondaryLabel;
        private ColorBlock originalColors;
        private KeyboardController controller;

        private KeyboardConfig config;

        //Get references in Awake before the controller calls Initialize() in its Start()
        private void Awake()
        {
            button = GetComponent<Button>();
            secondaryLabel = transform.Find("shiftedText").GetComponent<TMP_Text>();
            primaryLabel = transform.Find("regularText").GetComponent<TMP_Text>();
        }

        //This is called by KeyboardController.Start() which gets all the attached objects with KeyboardKey
        //components and calls Initialize() on them
        public void Initialize(KeyboardController kbdController, KeyboardConfig _config = null)
        {
            controller = kbdController;     
            config = _config;

            Image im = button.GetComponent<Image>();

            if (config && config.keyboardFont != null)
            {
                primaryLabel.font = config.keyboardFont;
                secondaryLabel.font = config.keyboardFont;
            }

            //store original color block so it can be reset - used for shift keys
            originalColors = button.colors;

            if (config)
            {
                //set font size defaults from the config SO
                primaryLabel.fontSize = config.primaryFontSize;
                secondaryLabel.fontSize = config.secondaryFontSize;
                
                //set the button pressed color from the config
                ColorBlock cb = button.colors;
                cb.pressedColor = config.keyPressedColor;
                button.colors = cb;
            }
           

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

            //Check for Icon override
            if(keyStyle != null && keyStyle.keyIcon != null)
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

            //background key graphic, etc.
            if(config)
            {
                if(config.keyGraphic)
                {
                    im.sprite = config.keyGraphic;
                }

                im.color = config.keyTintColor;

                primaryLabel.color = config.primaryFontColor;
                secondaryLabel.color = config.secondaryFontColor;
                primaryLabel.rectTransform.anchoredPosition += config.primaryTextNudge;
                secondaryLabel.rectTransform.anchoredPosition += config.secondaryTextNudge;
            }

            //apply any individual key overrides
            if(keyStyle)
            {
                if(keyStyle.overrideKeyTintColor)
                {
                    im.color = keyStyle.keyTintColor;
                }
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
            }
                   
            
            button.onClick.AddListener(HandleClick);
        }

        //Sends this KeyboardKey instance to the controller
        private void HandleClick()
        {
            if (controller != null) controller.OnKeyPressed(this);
        }

        public void SetShiftActive(bool active)
        {
            ColorBlock cb = button.colors;

            if (active)
            {
                if (config)
                {
                    //get the highlight color from the config SO
                    cb.highlightedColor = config.keyPressedColor;
                    cb.normalColor = config.keyPressedColor;
                }
                else
                {
                    //get the highlight color from the button color block
                    cb.highlightedColor = originalColors.pressedColor;
                    cb.normalColor = originalColors.pressedColor;
                }                
            }
            else
            {
                cb.highlightedColor = originalColors.highlightedColor;
                cb.normalColor = originalColors.normalColor;
            }            
           
            button.colors = cb;
        }
    }
}