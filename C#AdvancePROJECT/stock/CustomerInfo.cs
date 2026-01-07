using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace C_AdvancePROJECT.shopping
{
    public class CustomerInfo
    {
        private string name;
        private string email;
        private string phone;
//------------------------------------------------------------------
        public string Name 
        {
            set
            {
                if (!IsValidName(value)) throw new ArgumentException("الاسم خاطئ أعد إدخاله");
                name = value;

            }
            }
        //-------------------------------------------------------------------------------------

        public string Phone
        {
           
            set
            {
                if (!IsValidPhone(value)) throw new ArgumentException("رقم الهاتف غير صالح");
                phone = value;
            }

        
        }
        //--------------------------------------------------------------------------------------
        public string Email 
        {
            set {
                if (!IsValidEmail(value)) throw new ArgumentException("تم إدخال تنسيق خاطئ يرجى إعادة الإدخال");
                email = value;
            }
        }

        //---------------------------------------------------------------------------------------
        public CustomerInfo(string name, string phone, string email)
        {
            Name = name;
            Phone = phone;
            Email = email;
        }
        //---------------------------------------------------------------------------------------
        public static bool IsValidName(string name)
        {
            string Namepattern = @"^(\w+\s\w+|\w+\s\w+\s\w+)$";
            return Regex.IsMatch(name, Namepattern);
        }
        //------------------------------------------------------------------------------------------
        public static bool IsValidPhone(string phone)
        {
            string RightPhone = @"(((((00|\+)9639|09)4|5|6)|(((00|\+)9639|09)9|3))\d{7}|011\d{7})";
            return Regex.IsMatch(phone, RightPhone);
        }
        //------------------------------------------------------------------------------------------
        public static bool IsValidEmail(string name)
        {
            string RightEmail = @"^\w+@gmail\.(com|net|org|edu|gov|info|io|co|me|us|uk|ca|au|sa|ae|eg|jo|qa|bh|kw|om)";
            return Regex.IsMatch(name, RightEmail);
        }

    }
}
