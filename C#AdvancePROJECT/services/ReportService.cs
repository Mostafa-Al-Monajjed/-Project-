using C_AdvancePROJECT.shopping;
using System;
using System.Collections.Generic;
using System.Text;

namespace C_AdvancePROJECT.services
{
    public class ReportService
    {
        //نحتاج لخدمة الطلبات لعمل التقارير 
        private OrderSrevices OrderSrevices;

        public ReportService(OrderSrevices orderSrevices)
        {
            OrderSrevices = orderSrevices;
        }
        //إنشاء تقرير المبيغات الشهري 
        public string GenerateMonthlyReport(int year, int month)
        { 
         //تحديد الفترة الزمنية 
         var StartDate = new DateTime(year,month,1);
         var endDate = StartDate.AddMonths(1).AddDays(-1);////////////////////////
            //الحصول على الفواتير المدفوعة في هذه الفترة 
            var orders = OrderSrevices.GetOrdersByDateRange(StartDate, endDate).Where(o => o.IsPaid).ToList();
            var reportBuilder = new StringBuilder();

            reportBuilder.AppendLine("-------------------------the monthly report --------------------------");
            reportBuilder.AppendLine($"the Month is : {month}/ {year}");
            reportBuilder.AppendLine($"the time from {StartDate:yyyy/MM/dd} to {endDate:yyyy/MM/dd}");
            reportBuilder.AppendLine("-----------------------------------------------------------------------");
            reportBuilder.AppendLine($"the count of invoice:{orders.Count}" );
            //حساب الإحصائيات 
            //مردود البضاعة -المال المكتسب من هالشغلة 
           decimal totalRevenue = 0;    
            //مجموع المنتجات المباعة 
            int totalItemSold = 0;

            foreach (var order in orders)
            {
                totalRevenue += order.TotaleAmount;
                totalItemSold += order.Items.Sum(i => i.Allquantity);

            }

            reportBuilder.AppendLine($"Total of soled product : {totalItemSold}");
            reportBuilder.AppendLine($"the Totale Revenue is :{totalRevenue}");
            reportBuilder.AppendLine("---------------------------------------------------------------------------");
            reportBuilder.AppendLine($"the invoices :");

            foreach(var order in orders)
            {

                reportBuilder.AppendLine($"the invoice {order.OrderID}: {order.TotaleAmount:C}({order.OrderDate:yyyy/MM/dd})");


            }
            reportBuilder.AppendLine("------------------------------the end of Report --------------------------------");
            return reportBuilder.ToString();
        }
        //تقرير خاص بالزبون 
        public string CustomerReport(string customername)
        {
            var orders = OrderSrevices.GetOrdersByCustomer(customername)
            .Where(o => o.IsPaid)
            .OrderByDescending(o => o.OrderDate) //ترتيب الطلبات تنازلياً حسب التاريخ 
            .ToList();

            var reportBuilder = new StringBuilder();

            reportBuilder.AppendLine($"-------------Reports of invoice to the customer{customername}-------------------");
            if (orders.Count == 0)
            {
                reportBuilder.AppendLine($"the invoices isn't found of this Customer");
            }
            else
            {
                reportBuilder.AppendLine($"the Count of invoices is :{orders.Count}");
                reportBuilder.AppendLine($"all price of purchases :{orders.Sum(o => o.TotaleAmount)}");
                reportBuilder.AppendLine("------------------------------------------------------------------------------");
                foreach (var order in orders)
                {
                    reportBuilder.AppendLine($"the invoice : {order.OrderID}");
                    reportBuilder.AppendLine($"the Date : {order.OrderDate:yyyy/MM/dd HH:mm}");
                    reportBuilder.AppendLine($"Cashier : {order.CashierName}");
                    reportBuilder.AppendLine($"Amount of price :{order.TotaleAmount}:C");
                    reportBuilder.AppendLine($"the invoice {order.OrderID}: {order.TotaleAmount:}({order.OrderDate:yyyy/MM/dd})");
                    reportBuilder.AppendLine($"the Count of Product :{order.Items.Sum(i => i.Allquantity)}");
                    reportBuilder.AppendLine($"the products:");
                    foreach (var i in order.Items)
                    {
                        reportBuilder.AppendLine($"   - {i.PName} : {i.Quantity} x {i.UnitPrice} = {i.Totalprice:C}");
                    }
                    reportBuilder.AppendLine("-----------------------------------------------------------------------------");
                }
               
            }
            reportBuilder.AppendLine("-------------------------end the Report ------------------------------------------");
            return reportBuilder.ToString();
        }


        //تقرير الالمخزون 
        public string StockReport(List<Product> products )
        {
            var reportBuilder =new StringBuilder();
            reportBuilder.AppendLine("-----------------------------------Report of Stock ----------------------------------");
            reportBuilder.AppendLine($"Count of Product : {products.Count}");
            reportBuilder.AppendLine("-------------------------------------------------------------------------------------");

            decimal TotaleValue = 0;
            foreach (var product in products.OrderBy(p => p.ProductName)
            {
                //حساب قيمة المنتج 
                decimal ProductValue = product.ProductPrice * product.Quantity;
                TotaleValue += ProductValue;

                //تحديد حالة المنتج 
                string status = product.Quantity switch { 
                0  => "the stock is empty",
                10 => "the stock will be finished ",
                _  => "Found"};

                //إضافة تفاصيل المنتج 
                reportBuilder.AppendLine($"{product.ID} : {product.ProductName}");
                reportBuilder.AppendLine($"the price :{product.ProductPrice:C}");
                reportBuilder.AppendLine($"the Quantity :{product.Quantity}");
                reportBuilder.AppendLine($"the value :{ProductValue:C}");
                reportBuilder.AppendLine($"the status : {status}");
                reportBuilder.AppendLine();

            }
            reportBuilder.AppendLine("=======================================================================================");
            reportBuilder.AppendLine($"the total value from Stock : {TotaleValue:C}");
            reportBuilder.AppendLine("====================== the End of Report ===============================================");






            return reportBuilder.ToString();
        }
    }
}
