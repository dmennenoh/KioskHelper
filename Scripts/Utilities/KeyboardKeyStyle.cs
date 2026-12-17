using UnityEngine;

namespace KioskHelper
{
    [CreateAssetMenu(fileName = "Key Style", menuName = "KioskHelper/Key Style")]
    public class KeyboardKeyStyle : ScriptableObject
    {       
        [Header("Overrides")]
            public bool overrideKeyTintColor = false;
            public Color keyTintColor = new Color(1,1,1,1);
             public bool overrideKeyPressedColor = false;
            public Color keyPressedColor = new Color(1,1,1,1);           
            public bool overridePrimaryFontSize = false;
            public float primaryFontSize = 30f;
            public bool overrideSecondaryFontSize = false;
            public float secondaryFontSize = 22f;
            public Sprite keyIcon = null; 
            public bool overrideIconTint = false;
            public Color iconTint = new Color(1,1,1,1);
            public Vector2 primaryTextNudge = Vector2.zero;
            public Vector2 secondaryTextNudge = Vector2.zero;
            public Vector2 iconNudge = Vector2.zero;

    }
}
