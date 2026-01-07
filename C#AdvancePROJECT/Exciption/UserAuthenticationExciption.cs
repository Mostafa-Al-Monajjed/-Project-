using System;
using System.Collections.Generic;
using System.Text;

namespace C_AdvancePROJECT.Exciption
{
    //عند فشل عملية المصادقة لدى المستخدم 
    internal class UserAuthenticationExciption : Exception
    {
        public UserAuthenticationExciption(string message) : base(message){ }
    }
}
