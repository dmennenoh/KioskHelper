using UnityEngine;
using TMPro;

/*
    Keyboard Config Scriptable Object
    Defines the overall keyboard style for all keys on the keyboard    
*/

namespace KioskHelper
{
    [CreateAssetMenu(fileName = "Keyboard Config", menuName = "KioskHelper/Keyboard Config")]

    public class KeyboardConfig : ScriptableObject
    {
        public Sprite keyGraphic;

        [Header("Key Colors")]
        public Color normalColor = new Color(1, 1, 1, 1);
        public Color highlightedColor = new Color(.9f, .9f, .9f, 1);
        public Color pressedColor = new Color(1, 1, 1, 1);
        [Header("Key Font")]
        public TMP_FontAsset keyboardFont;
        public float primaryFontSize = 30f;
        public float secondaryFontSize = 22f;
        public Color primaryFontColor = new Color(1, 1, 1, 1);
        public Color secondaryFontColor = new Color(1, 1, 1, 1);
        [Header("Text Nudge")]
        public Vector2 primaryTextNudge;
        public Vector2 secondaryTextNudge;
    }
}