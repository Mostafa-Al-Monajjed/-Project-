using C_AdvancePROJECT.User;
using System;
using System.Collections.Generic;
using System.Text;

namespace C_AdvancePROJECT.services
{
    //تسجسل دخول المستخدمين 
    //للتحقق من اسم المستخدم وكلمة المرور 
    public class AuthenticationService
    {
        //قائمة المستخدمين المسجلين في النظام 
        private List<User> Users;
        //المستخدم الحالي الذي سجل الدخول 
        private User Currentuser;

        public AuthenticationService(List<User> Users)
        {
            this.Users = Users;
            Currentuser = null;
        }
        public User Login(string username, string password)
        {
            //البحث عن مستخدم بنفس الاسم وكلمة المرور وأن يكون نشطاً
            var user = Users.FirstOrDefault(u=>u.UserName.Equals(username, StringComparison.OrdinalIgnoreCase) && u.Password ==password && u.IsActive) ;

            if (user == null)
            {
                throw new Exciption.UserAuthenticationExciption("اسم المستخدم أو كلمة المرور غير صحيحة  ");
            }
            //حفظ المستخدم كمستخدم حالي 
            Currentuser = user;
            Console.WriteLine($"مرحباً {user.UserName}{user.GetRole()}");
            return user;
        }

        public void Logout()
        {
            Currentuser = null;//إزالة المستخدم الحالي 
        }
        //الحصول على المستخدم الحالي 
        public User GetCurrentuser()=>Currentuser;
        //التحقق إذا كان المستخدم الحالي هو المدير 
        public bool Isadmin() => Currentuser is Admin;
        //التحقق إذا كان المستخدم الحالي هو مدير نظام 
        public bool IsSystemManager() => Currentuser is SystemManager;


    }
}
