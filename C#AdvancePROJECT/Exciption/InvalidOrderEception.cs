using System;
using System.Collections.Generic;
using System.Text;

namespace C_AdvancePROJECT.Exciption
{
    //يتم رفع هذا الاستثناء عند وجود مشكلة في بيانات الطلب 
    internal class InvalidOrderEception : Exception
    {
     public InvalidOrderEception( string message):base(message) { }
    }

    
}
