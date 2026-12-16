using UnityEngine;
using TMPro;

namespace KioskHelper
{
    [CreateAssetMenu(fileName = "Keyboard Config", menuName = "KioskHelper/Keyboard Config")]

    public class KeyboardConfig : ScriptableObject
    {
        public Sprite keyGraphic;
        public Color keyTintColor = new Color(1, 1, 1, 1);
        public Color keyPressedColor = new Color(.9f, .9f, .9f, 1);
        public TMP_FontAsset keyboardFont;
        public float primaryFontSize = 30f;
        public float secondaryFontSize = 22f;
        public Color primaryFontColor = new Color(1, 1, 1, 1);
        public Color secondaryFontColor = new Color(1, 1, 1, 1);
        public Vector2 primaryTextNudge;
        public Vector2 secondaryTextNudge;
    }
}