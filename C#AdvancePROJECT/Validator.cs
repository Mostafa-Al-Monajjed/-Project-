using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace C_AdvancePROJECT
{

    public static class Validators
    {
        public static bool ValidateEmail(string email)
        {
            return Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
        }

        public static bool ValidatePhone(string phone)
        {
            return Regex.IsMatch(phone, @"^[\d\s\-\+\(\)]{8,20}$");
        }

        public static bool ValidateFileName(string fileName)
        {
            return Regex.IsMatch(fileName, @"^[a-zA-Z0-9_\-\s]+\.(json|txt|csv)$");
        }

        public static bool ValidateDecimal(string input)
        {
            return decimal.TryParse(input, out _) && decimal.Parse(input) >= 0;
        }

        public static bool ValidateInteger(string input)
        {
            return int.TryParse(input, out _) && int.Parse(input) >= 0;
        }
    }
}
