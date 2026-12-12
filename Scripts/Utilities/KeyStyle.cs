using UnityEngine;

namespace KioskHelper
{
    [CreateAssetMenu(fileName = "Key Style", menuName = "KioskHelper/Key Style")]
    public class KeyStyle : ScriptableObject
    {
        
            [Header("Overrides")]
            [SerializeField] private bool overrideKeyTintColor = false;
            [SerializeField] private Color keyTintColor = new Color(1,1,1,1);
            [SerializeField] private bool overridePrimaryFontSize = false;
            [SerializeField] private float primaryFontSize = 30f;
            [SerializeField] private bool overrideSecondaryFontSize = false;
            [SerializeField] private float secondaryFontSize = 22f;
            [SerializeField] private Sprite keyIcon = null; 
            [SerializeField] private bool overrideIconTint = false;
            [SerializeField] private Color iconTint = new Color(1,1,1,1);
            [SerializeField] private Vector2 primaryTextNudge = Vector2.zero;
            [SerializeField] private Vector2 secondaryTextNudge = Vector2.zero;
            [SerializeField] private Vector2 iconNudge = Vector2.zero;

    }
}
