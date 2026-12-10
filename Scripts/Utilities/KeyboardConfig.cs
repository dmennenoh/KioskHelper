using UnityEngine;

namespace KioskHelper
{
    [CreateAssetMenu(fileName = "Keyboard Config", menuName = "KioskHelper/Keyboard Config")]

    public class KeyboardConfig : ScriptableObject
    {
        public Sprite keyGraphic;
        public Color primaryFontColor;
        public Color secondaryFontColor;
        public Vector2 primaryTextNudge;
        public Vector2 secondaryTextNudge;
    }
}