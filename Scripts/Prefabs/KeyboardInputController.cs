
using TMPro;
using UnityEngine;
using System.Collections;

namespace KioskHelper
{
    public class KeyboardInputController : MonoBehaviour
    {
        [SerializeField] private TMP_InputField inputField;


        //Select and activate the field so the caret is blinking
        private void Start()
        {
            StartCoroutine(ActivateInput());
        }

        private IEnumerator ActivateInput()
        {
            yield return null;

            inputField.Select();
            inputField.ActivateInputField();
        }


        public void AddCharacter(string value)
        {
            if (inputField == null) return;

            int start = Mathf.Min(
                inputField.selectionAnchorPosition,
                inputField.selectionFocusPosition
            );

            int end = Mathf.Max(
                inputField.selectionAnchorPosition,
                inputField.selectionFocusPosition
            );

            string text = inputField.text;

            //replace selected text or insert at caret
            text = text.Remove(start, end - start);
            text = text.Insert(start, value);

            inputField.text = text;

            //move caret after inserted character
            inputField.caretPosition = start + value.Length;

            inputField.ActivateInputField();
        }

        public void Backspace()
        {
            if (inputField == null) return;

            int start = Mathf.Min(
                inputField.selectionAnchorPosition,
                inputField.selectionFocusPosition
            );

            int end = Mathf.Max(
                inputField.selectionAnchorPosition,
                inputField.selectionFocusPosition
            );

            string text = inputField.text;

            //if nothing selected, delete preceding character
            if (start == end)
            {
                if (start <= 0) return;

                start--;
            }

            text = text.Remove(start, end - start);

            inputField.text = text;
            inputField.caretPosition = start;

            inputField.ActivateInputField();
        }

        public void Enter()
        {
            if (inputField == null) return;

            // Handle enter/submit
            //inputField.onSubmit.Invoke(inputField.text);
        }

        public void Space()
        {
            AddCharacter(" ");
        }

    }//class
}//namespace
