
using TMPro;
using UnityEngine;
using System.Collections;
using UnityEngine.Events;
using System.Collections.Generic;

/*
    Keyboard Input Controller
    Controls text entry by managing character insertion, backspace, space, and enter operations. 
    Supports replacing selected text and inserting characters at the current caret position.
*/

namespace KioskHelper
{
    public class KeyboardInputController : MonoBehaviour
    {
        //The TMP input field the keyboard will 'type' into
        [SerializeField] private List<TMP_InputField> inputFieldList;
        //The currently selected input field
        private TMP_InputField inputField;
        private int inputFieldIndex;
        [SerializeField] private UnityEvent<string> onSubmit;

        //Select and activate the field so the caret is blinking
        private void Start()
        {
            StartCoroutine(ActivateInput());
        }

        //Use the coroutine - to wait until the next frame after Start runs
        //ensures the select and activate of the UI work and the caret appears
        private IEnumerator ActivateInput()
        {
            yield return null;

            if(inputFieldList.Count == 0) yield break;

            //set the inputField to the first one in the array
            inputFieldIndex = 0;
            inputField = inputFieldList[inputFieldIndex];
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

            //handle enter/submit            
            onSubmit?.Invoke(inputField.text);
        }

        public void Space()
        {
            AddCharacter(" ");
        }


        public void Tab()
        {
            inputFieldIndex++;
            if(inputFieldIndex >= inputFieldList.Count)
            {
                inputFieldIndex = 0;
            }
            inputField = inputFieldList[inputFieldIndex];
            inputField.Select();
            inputField.ActivateInputField();
        }

    }//class
}//namespace
