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
       
        private Button button;
        private TMP_Text primaryLabel;
        private TMP_Text secondaryLabel;

        [Header("Overrides")]
        [SerializeField] private bool overridePrimaryFontSize;
        [SerializeField] private float primaryFontSize = 20f;
        [SerializeField] private Sprite keyIcon = null; 
        [SerializeField] private bool overrideIconTint = false;
        [SerializeField] private Color iconTint = new Color(1,1,1,1);
        [SerializeField] private Vector2 primaryTextNudge = Vector2.zero;
        [SerializeField] private Vector2 secondaryTextNudge = Vector2.zero;
        [SerializeField] private Vector2 iconNudge = Vector2.zero;

        private KeyboardController controller;

        //Get references in Awake before the controller calls Initialize() in its Start()
        private void Awake()
        {
            button = GetComponent<Button>();
            secondaryLabel = transform.Find("shiftedText").GetComponent<TMP_Text>();
            primaryLabel = transform.Find("regularText").GetComponent<TMP_Text>();
        }

        //This is called by KeyboardController.Start() which gets all the attached objects with KeyboardKey
        //components and calls Initialize() on them
        public void Initialize(KeyboardController keyboard, KeyboardConfig config = null)
        {
            controller = keyboard;
            Image child = transform.Find("icon").GetComponent<Image>();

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

            if(keyIcon != null)
            {
                primaryLabel.text = "";
                secondaryLabel.text = "";
                
                child.sprite = keyIcon;
                child.SetNativeSize();
                if(config != null)
                {
                    child.color = config.primaryFontColor;
                }
                if(overrideIconTint)
                {
                    child.color = iconTint;
                }
            }

            //background graphic, etc.
            if(config != null)
            {
                Image im = button.GetComponent<Image>();
                im.sprite = config.keyGraphic;

                primaryLabel.color = config.primaryFontColor;
                secondaryLabel.color = config.secondaryFontColor;
                primaryLabel.rectTransform.anchoredPosition += config.primaryTextNudge;
                secondaryLabel.rectTransform.anchoredPosition += config.secondaryTextNudge;
            }

            if (overridePrimaryFontSize)
            {
                primaryLabel.fontSize = primaryFontSize;
            }

            //nudge overrides
            primaryLabel.rectTransform.anchoredPosition += primaryTextNudge;
            secondaryLabel.rectTransform.anchoredPosition += secondaryTextNudge;
            child.rectTransform.anchoredPosition += iconNudge;
            
            button.onClick.AddListener(HandleClick);
        }

        //Sends this KeyboardKey instance to the controller
        private void HandleClick()
        {
            if (controller != null) controller.OnKeyPressed(this);
        }
    }
}