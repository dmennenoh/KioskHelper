using System.Text.RegularExpressions;
using UnityEngine;

/*
    Input Validator
    Just a basic static class offering input validation for zip codes, phone numbers,
    email addresses and numbers.
*/

namespace KioskHelper
{
    public static class InputValidator
    {
        private const string EmailPattern = @"^[A-Za-z0-9._%+-]+@[A-Za-z0-9.-]+\.[A-Za-z]{2,}$";
        //Matches: (123) 456-7890, 123-456-7890, 123.456.7890, 1234567890, +1 123-456-7890
        private const string USPhonePattern = @"^(\+1\s?)?\(?\d{3}\)?[\s.-]?\d{3}[\s.-]?\d{4}$";
        //Matches international E.164 format: +14155552671, +442071838750
        private const string InternationalPhonePattern = @"^\+?[1-9]\d{1,14}$";
        //accepts 53186 and 53186-1234, but rejects 5318 and 531860
        private const string zipCodePattern = @"^\d{5}(-\d{4})?$";


        public static bool IsInteger(string input)
        {
            if (int.TryParse(input, out int number))
            {
                return true;
            }
            return false;
        }

        public static bool IsNumeric(string input)
        {
            if (decimal.TryParse(input, out decimal number))
            {
                return true;
            }
            return false;
        }

        public static bool IsValidUSZipCode(string zip)
        {
             if (string.IsNullOrWhiteSpace(zip))
                return false;

            return Regex.IsMatch(zip, zipCodePattern);
        }

        public static bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            return Regex.IsMatch(email, EmailPattern, RegexOptions.IgnoreCase);
        }

        public static bool IsValidUSPhone(string phoneNumber)
        {
            if (string.IsNullOrWhiteSpace(phoneNumber)) return false;
            return Regex.IsMatch(phoneNumber.Trim(), USPhonePattern);
        }

        public static bool IsValidInternationalPhone(string phoneNumber)
        {
            if (string.IsNullOrWhiteSpace(phoneNumber)) return false;
            return Regex.IsMatch(phoneNumber.Trim(), InternationalPhonePattern);
        }

    }//class
}//namespace