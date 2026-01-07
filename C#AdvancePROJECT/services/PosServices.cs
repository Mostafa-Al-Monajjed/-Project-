using C_AdvancePROJECT.Exciption;
using C_AdvancePROJECT.Interface;
using C_AdvancePROJECT.shopping;
using System;
using System.Collections.Generic;
using System.Text;

namespace C_AdvancePROJECT.services
{
    public class PosServices : Ipurchases
    {
        //الخدمات التي نحتاجها 
        private ProductServices proServices;//للتحكم بالمخزون 
        private OrderSrevices orderSrevices;//لإنشاء الفواتير 

        //سلة المشتريات المختارة 
        private List<OrderItem> pacageItems;
        //اسم البائع المسؤول و الزبون 
        private string CurrentCustomer;
        private string CashierName;

        public PosServices(ProductServices proServices, OrderSrevices orderSrevices, List<OrderItem> pacageItem, string currentCustomer, string cashierName)
        {
            this.proServices = proServices;
            this.orderSrevices = orderSrevices;
            this.pacageItems = new List<OrderItem>();//السلة تكون فارغة في البداية 
            CurrentCustomer = "اسم افتراضي للعميل ";
            CashierName = cashierName;
        }

        public void setCustomer(string customerName) 
        {
            CurrentCustomer= customerName;  
        }
        //إضافة منتج إلى السلة 
        public void AddTOCart(int productid, int quantity)
        {
           var product = proServices.GetProductById(productid);
            if (product == null) throw new ArgumentException("المنتج غير موجود");
            if (product.Quantity < quantity) throw new ArgumentException($"الكمية المطلوبة غير متوفرة - الكمية المتوفرة حالياً هي :{product.Quantity}");
            //البحث عن وجود المنتج في السلة 
            var existItem = pacageItems.FirstOrDefault( i => i.PID == productid);
            if(existItem != null) 
            {
                //زيادة الكمية إذا كان موجوداً
                existItem.Quantity += quantity;
            }else
            {
                pacageItems.Add(new OrderItem(product.ID,product.ProductName,product.ProductPrice, quantity));
            }

        }
        //حساب الجمالي 
        public decimal CalculateTotal()
        {
           return pacageItems.Sum(item => item.Totalprice);
        }
        
        //إزالة منتج من السلة 
        public void RemoveFromCart(int productid)
        {
           var item = pacageItems.FirstOrDefault(i => i.PID == productid);
            if (item != null)
            {
                pacageItems.Remove(item);
            }
        }
        //الحصول على محتويات السلة 
        public List<OrderItem> GetpacageItems() => pacageItems;

        //تفريغ السلة 
        public void ClearPackage()
        {
            pacageItems.Clear(); 
        }

        //معالجة الدفع وإتمام العملية 
        public void ProcessPayment()
        {
            //التحقق من وجود منتجات في السلة 
            if (pacageItems.Count == 0) throw new InvalidOrderEception("سلة الشراء فارغة ");

            try
            {
                //خصم كمية من المخزون 
                foreach (var item in pacageItems)
                {
                    proServices.ReduceStock(item.PID, item.Quantity);
                }
                //إنشاء فاتورة 
                var order = orderSrevices.CreateOrder(CurrentCustomer, CashierName, pacageItems);
                //تفريغ السلة 
                ClearPackage();
                return order;

            }
            catch (Exception)
            {
                //إعادة الكميات إلى المخزون في حال حدوث خطأ 
                foreach (var item in pacageItems)
                {
                    proServices.AddStock(item.PID, item.Quantity);
                }
                throw;
            }


        }
        //إستدعاء واجهة المشتريات 
        void Ipurchases.ProcessPayment()
        {
            ProcessPayment();
        }
    }
}
