using C_AdvancePROJECT.shopping;
using System;
using System.Collections.Generic;
using System.Text;

namespace C_AdvancePROJECT.Interface
{
    //واجهة إنشاء الطلب أو معالجة الطلب 
    public interface IorerOperation
    {
        //إنشاء الطلب باسم العميل 
        Order CreateOrder(string customerName, string Casheir, List<OrderItem> items);
        //إتمام الطلب 
        void CompleteOrder(int orderid);
        //إلغاء الطلب 
        void CancelOrder(int orderid);
        
        //إضافة منتج إلى الطلب 
        void AddProductToOrder(int orderid, Guid productid, int quantity);
        //حذف منتج من الطلب 
        void RemoveProductFromOrder(int orderid, int productid);
        void CreateOrder(string customerName);
        void AddProductToOrder(int orderid, int productid, int quantity);
    }
}
