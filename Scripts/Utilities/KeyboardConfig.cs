using UnityEngine;

namespace KioskHelper
{
    [CreateAssetMenu(fileName = "Keyboard Config", menuName = "KioskHelper/Keyboard Config")]

    public class KeyboardConfig : ScriptableObject
    {
        public Sprite keyGraphic;
        public Color primaryFontColor = new Color(1,1,1,1);
        public Color secondaryFontColor = new Color(1,1,1,1);
        public Vector2 primaryTextNudge;
        public Vector2 secondaryTextNudge;
    }
}