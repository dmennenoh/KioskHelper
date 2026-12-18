using UnityEngine;

/*
    Keyboard Key Style Scriptable Object
    Applies overrides to individual keys after the KeyboardConfig is applied
*/

namespace KioskHelper
{
    [CreateAssetMenu(fileName = "Key Style", menuName = "KioskHelper/Key Style")]
    public class KeyboardKeyStyle : ScriptableObject
    {       
        [Header("Key Overrides")]
        public bool overrideNormalColor = false;
        public Color normalColor = new Color(1,1,1,1);
        public bool overrideHighlightedColor = false;
        public Color highlightedColor = new Color(1,1,1,1);
        public bool overridePressedColor = false;
        public Color pressedColor = new Color(1,1,1,1);           
        public bool overridePrimaryFontSize = false;
        public float primaryFontSize = 30f;
        public bool overrideSecondaryFontSize = false;
        public float secondaryFontSize = 22f;
        public Sprite keyIcon = null; 
        public bool overrideIconTint = false;//uses normal color if not overridden
        public Color iconTint = new Color(1,1,1,1);
        public Vector2 primaryTextNudge = Vector2.zero;
        public Vector2 secondaryTextNudge = Vector2.zero;
        public Vector2 iconNudge = Vector2.zero;

    }
}
