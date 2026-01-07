using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace C_AdvancePROJECT.shopping
{
    //هو مجموعة عناصر طلب وعلاقته مع كلاس الآيتم علاقة واحد لمتعدد
    public sealed class Order
    {
        //المعرف الخاص بالطلب 
        public int OrderID { get; }
       
        //------------------------------------------------------------------------------
        //معلومات العميل من كلاس معلومات العميل 
        public string CustomerName { get; private set; }          /*1quession*/
        //public CustomerInfo CustomerName { get; private set; }
        //------------------------------------------------------------------------------

        //قائمة بالمنتجات 
        public List<OrderItem> Items { get; }

        public string CashierName { get; set; }

        public DateTime OrderDate { get; set; }


        //الطرائق المحسوبة 
        //المبلغ كامل _إجمالي قيمة الطلب
        public decimal TotaleAmount => Items.Sum(items=>items.Totalprice);

        
        // عدد العناصر في الطلب 
        public int CountOfItem => Items.Count;


        //معلومات الدفع 

        //المبلغ المدفوع نقداً 
        public decimal CashAmount { get; set; }
        

        //هل تم الدفع؟ 
        public bool IsPaid { get; set; }
        //تاريخ الدفع 
        public DateTime? PaymentDate { get; set; }



        public Order(int OrderID, string customer, string CashierName)
        {
            Items = new List<OrderItem>();
            this.OrderID = OrderID;
            CustomerName = customer;
            this.CashierName = CashierName ?? throw new ArgumentNullException(nameof(CashierName));
            OrderDate = DateTime.Now;
            IsPaid = false;


        }
        //إدارة العناصر 
        //إضافة منتج جديد للطلب 
        public void AddnewItemToOrder(OrderItem item)
        {
            if (item == null) throw new ArgumentNullException(nameof(item));
            //للتحقق ما إذا كان المنتج موجود مسبقاً و بنفس السعر 
            var existingItem = Items.FirstOrDefault(i => i.PID == item.PID && i.UnitPrice == item.UnitPrice);

            if (existingItem != null)
            {
                existingItem.AddToQuantity(item.Allquantity);
            }
            else
            {
                Items.Add(item);
            }

            return;

        }
        //إضافة منتج باستخدام بيانات أساسية 
        public void AddProdect(Product product, int quantity)
        {
            var item = new OrderItem(
             productId: product.ID,
             PName: product.ProductName,
             UnitPrice: product.ProductPrice,
             Allquantity: quantity
             );
            AddnewItemToOrder(item);
        }

        //إزالة منتج من الطلب 
        public bool RemoveitemFromOrder(int PID, int quantitytoremove = 0)
        {
            //العنصر آيتم حيث يكون المنتج المطلوب موجوداً
            var item = Items.FirstOrDefault(i => i.PID == PID);
            // إذا كان المنتج غير موجود أعيد فشل 
            if (item == null) return false;
            //إذا كانت الكمية المزالة أقل أو تساوي الصفر أو أكبر من الكمية الكاملة للمنتج أزيل الطلب 
            if (quantitytoremove <= 0 || quantitytoremove >= item.Allquantity)
            {
                Items.Remove(item);
            }
            else
            {
                //إذا كانت الكمية تحقق جميع الشروط قلل من كمية المنتج _ويحافظ على الطلب 
                item.RemoveFromQuantity(quantitytoremove);
            }
            // ويعيد نجح لنجاح إزالة المنتج 
            return true;
        }


        // إدارة الدفع 
        public string paymentprocessor(decimal paidamount)
        {
            CashAmount = paidamount;
            if (paidamount == TotaleAmount)
            {
                IsPaid = true;
                return $"the payment is success , the paid amount is {paidamount} and payment completed ";
            }
            if(paidamount < TotaleAmount) 
            {
                return $"the paid amount isn't enugh  Change Amount is {TotaleAmount - CashAmount} and the payment isn't completed";
            }
            else
            {
                return $"the payment is faild the required Amount is {TotaleAmount}";

            }

        }
        public string GenerateInVoice()
        {
         var invoice = new StringBuilder();
            //رأس الفاتورة 
            invoice.AppendLine("=".PadRight(10, '='));
            invoice.AppendLine("الفاتورة ");
            invoice.AppendLine("=".PadRight(10, '='));
            invoice.AppendLine($"رقم الفاتورة :{OrderID} ");
            invoice.AppendLine($"التاريخ :{OrderDate}");
            invoice.AppendLine($"الكاشير :{CashierName}");
            invoice.AppendLine($"الزبون :{CustomerName}");
           
            invoice.AppendLine("-".PadRight(10, '-'));

            //تفاصيل المنتجات 
            invoice.AppendLine($"المنتجات");
            invoice.AppendLine("-".PadRight(10, '-'));
            invoice.AppendLine($"الكمية |اسم المنتج |سعر القطعة الواحدة |السعر الاجمالي ");
            invoice.AppendLine("-".PadRight(10, '-'));
           foreach( var item in Items)
            {
                invoice.AppendFormat(
                    $"{item.Quantity}     |",
                    $"{item.PName}     |",
                    $"{item.UnitPrice}     |",
                    $"{item.Allquantity}     |");
            }

            //المجاميع
            invoice.AppendLine("-".PadRight(10, '-'));
            invoice.AppendLine($"عدد العناصر :{CountOfItem}");
            invoice.AppendLine("-".PadRight(10, '-'));
            invoice.AppendLine($"إجمالي سعر الطلب :{TotaleAmount}");

            //معلومات الدفع 
            invoice.AppendLine("-".PadRight(10, '-'));
            invoice.AppendLine($"الدفع نقداً");
            invoice.AppendLine($"المبلغ المدفوع نقداً :{CashAmount}");
            invoice.AppendLine($"حالة الدفع :{paymentprocessor(CashAmount)}");
            invoice.AppendLine("-".PadRight(10, '-'));
            invoice.AppendLine($"شكراً لتعاملكم معنا ");

            return invoice.ToString(); 
        }
    }
}