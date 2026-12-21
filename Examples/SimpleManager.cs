using UnityEngine;
using KioskHelper;

public class SimpleManager : MonoBehaviour
{
    [SerializeField] private DialogController dc;
    [SerializeField] private DialogStyle enterStyle;

    public void EnterPressed(string inputFieldContents)
    {
        print("SM: " + inputFieldContents);
        dc.Show(enterStyle, "Thank You", $"Your input: {inputFieldContents}");
    }

}
