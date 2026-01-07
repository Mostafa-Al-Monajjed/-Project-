using System;
using System.Collections.Generic;
using System.Text;

namespace C_AdvancePROJECT.User
{
    public class Admin : User
    {
        public Admin(int id, string userName, string password, string email, DateTime createdDate) :
            base(id, userName, password, email, createdDate)
        {
        }
        public override string GetRole() => "مدير النظام ";
        
    }
}
