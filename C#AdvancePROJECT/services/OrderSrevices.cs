using C_AdvancePROJECT.Interface;
using C_AdvancePROJECT.shopping;
using System;
using System.Collections.Generic;
using System.Text;

namespace C_AdvancePROJECT.services
{
    public class OrderSrevices : IorerOperation
    {
        //قائمة جميع الفواتير 
        private List<Order> Orders;
        //خدمة المنتجات -لإعادة المنتجات في حال إلغاء الطلب 
        private ProductServices productService;
        //معرِّف للفاتورة التالية 
        private int nextOrderId;


        public OrderSrevices(List<Order> orders, ProductServices productService, int nextOrderI)
        {
            Orders = orders;
            this.productService = productService;
            this.nextOrderId = orders.Count > 0 ? orders.Max(o => o.OrderID) + 1 : 1;
        }


        //-------------------------------------------------------------------------------------------



        //جميع الفواتير 
        public List<Order> GetAllOrders() => Orders;

        //للبحث عن فاتورة 
        public Order GetOrderById(int orderid) => Orders.FirstOrDefault(o => o.OrderID == orderid);

        //البحث عن فواتير زبون معين 
        public List<Order> GetOrdersByCustomer(string customerName) => Orders.Where(o => o.CustomerName.Contains(customerName, StringComparison.OrdinalIgnoreCase)).ToList();

        //البخث عن فواتير ضمن فترة زمنية 
        public List<Order> GetOrdersByDateRange(DateTime StartDate,  DateTime EndDate)=> Orders.Where(o=> o.OrderDate >= StartDate && o.OrderDate <= EndDate).ToList();

        //--------------------------------------------------------------------------------------------

        public Order CreateOrder(string customerName, string Casheir, List<OrderItem> items)
        {
            //إنشاء فاتورة 
            var order = new Order(nextOrderId++, customerName, Casheir);
            //إضافة المنتجات للفاتورة 
            foreach (var item in items)
            {
                order.AddnewItemToOrder(item);
            }
            //تم الدفع 
            order.IsPaid = true;

            //إضافة الفاتورة للقائمة 
            Orders.Add(order);
            SaveData();

            return order;
        }
        //---------------------------------------------------------------------------------------

       
        //إكمال الفاتورة 
        public void CompleteOrder(int orderid)
        {
            var order = GetOrderById(orderid);
            if (order != null)
            {
                order.IsPaid = true;
                SaveData();
            }
        }

        //--------------------------------------------------------------------------------------------
        //إلغاء الفاتورة 
        public void CancelOrder(int orderid)
        {
            var order = GetOrderById(orderid);
            if (order != null)
            {
                //إعادة الكميات إلى المخزن 
                foreach (var item in order.Items)
                {
                    productService.AddStock(item.PID, item.Allquantity);
                }
                Orders.Remove(order);
                SaveData();
            }
        }
        //--------------------------------------------------------------------------------------------
        //الوظائف المطلوبة من الواجهة IorerOperation
        void IorerOperation.CreateOrder(string customerName )
        {
            CreateOrder(customerName,"Admin",new List<OrderItem>());
        }
        //-------------------------------------------------------------------------------------------------
        void IorerOperation.AddProductToOrder(int orderid, int productid, int quantity)
        {
            var order = GetOrderById(orderid);
            var product = productService.GetProductById(orderid);
            if(product != null && order !=null)
            {
                order.AddnewItemToOrder(new OrderItem(productid, product.ProductName, product.ProductPrice, quantity));
                //SaveDate();
            }
        }

        //----------------------------------------------------------------------------------------------

        void IorerOperation.RemoveProductFromOrder(int orderid, int productid)
        {
            var order = GetOrderById(orderid);
            if ( order != null)
            {
                order.RemoveitemFromOrder(productid);
            }
            //SaveDate();
        }

        //-----------------------------------------------------------------------------------------------
        void IorerOperation.CancelOrder(int orderid)
        {
            CancelOrder(orderid);
        }

        //--------------------------------------------------------------------------------------------------
        //حفظ الملفات في الملف 
        partial void SaveDate()
        {
            FileManager.SaveProduct(Orders);
        }



    }
}
