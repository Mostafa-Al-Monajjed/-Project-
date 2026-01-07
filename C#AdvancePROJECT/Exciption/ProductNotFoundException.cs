using System;
using System.Collections.Generic;
using System.Text;

namespace C_AdvancePROJECT.Exciption
{
    //عندما يكون المنتج غير موجود 
    internal class ProductNotFoundException : Exception
    {
        public ProductNotFoundException(string message):base(message) { }

        
    }
}
