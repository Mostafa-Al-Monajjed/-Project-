using System;
using System.Collections.Generic;
using System.Text;

namespace C_AdvancePROJECT.Interface
{
    //واجهة المشتريات 
    public interface Ipurchases
    {
        //إضافة منتج إلى المشتريات مع الكمية المطلوبة 
        void AddTOCart(int productid ,int quantity);
        //التراجع عن منتج من المشتريات 
        void RemoveFromCart(int productid);
        //حساب المبلغ الكلي 
        decimal CalculateTotal();
        //معالجة الدفع 
        void ProcessPayment();
    }
}
