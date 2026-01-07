using System;
using System.Collections.Generic;
using System.Text;

namespace C_AdvancePROJECT.User
{
    public sealed  class SystemManager : User
    {
        public SystemManager(int id, string userName, string password, string email, DateTime createdDate,bool isActive) :
           base(id, userName, password, email, createdDate, isActive)
        {
        }
        public override string GetRole() => "مدير النظام الرئيسي ";
    }
}
