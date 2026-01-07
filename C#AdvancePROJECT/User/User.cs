using C_AdvancePROJECT.Exciption;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace C_AdvancePROJECT.User
{
    public abstract class User
    {
        public int Id { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public string Email { get; set; }
        public DateTime CreatedDate { get; set; }
        public bool IsActive { get; set; }


        

        protected User(int id, string userName, string password, string email, DateTime createdDate, bool isActive)
        {
            Id = id;
            UserName = userName;
            Password = password;
            Email = email;
            CreatedDate = DateTime.Now;
            IsActive = true;
            ValidateUserDate();
        }
        //باني للمدير بدون تحديد إن كان نشطاً
        protected User(int id, string userName, string password, string email, DateTime createdDate)
        {
            //Id = id;
            UserName = userName;
            Password = password;
            Email = email;
            CreatedDate = createdDate;

            ValidateUserDate();
        }

        private void ValidateUserDate()
        {
            //للتحقق من صحة البريد الالكتروني 
            if (!Regex.IsMatch(Email, @"^\w+@gmail\.(com|net|org|edu|gov|info|io|co|me|us|uk|ca|au|sa|ae|eg|jo|qa|bh|kw|om)"))
                throw new UserAuthenticationExciption("البريد الالكتروني غير صالح ");

            //للتحقق من اسم المستخدم 
            if (!Regex.IsMatch(Email, @"^[a-zA-Z0-9_]{3,20}$"))
                throw new UserAuthenticationExciption("اسم المستخدم غير صالح ");

        }
        public abstract string GetRole();

    }
    
   
    }
