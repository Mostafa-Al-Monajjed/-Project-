using System;
using System.Collections.Generic;
using System.Text;

namespace C_AdvancePROJECT.shopping
{
    public class OrderItem 
    {
        //معرف المنتج الأصلي _للربط مع جدول المنتجات
        public int PID {  get; set; } 
        //اسم المنتج عند البيع _حيكون نفسه بجدول المنتجات الأساسي -أيضاً يساعد بالربط 
        public string? PName { get; set; }
        //سعر القطعة الواحدة من المنتج _ مهمة في حال تغير السعر لاحقاً
        public decimal UnitPrice {  get; set; }
        //الكمية المباعة المباعة من المنتج 
        public int Allquantity {  get; set; }

        //السعر الاجمالي لهذا المنتج -خاصية 
        public decimal Totalprice => UnitPrice * Allquantity;

        public object Quantity { get; internal set; }

        public OrderItem( int productId,string PName, decimal UnitPrice, int Allquantity) 
        {
            PID = productId;
            PName = PName ?? throw new ArgumentNullException(nameof(PName));
            UnitPrice = UnitPrice >= 0 ? UnitPrice : throw new ArgumentException("يجب أن يكون السعر المدخَل أكبر من الصفر رجاءً أعد الإدخال ");
            Allquantity = Allquantity > 0 ? Allquantity : throw new ArgumentException("يجب أن تكون الكمية أكبر من الصفر ");


        }
        //الطرق المساعدة 
        //لزيادة الكمية المباعة 
        public void AddToQuantity(int AdditionQuantity)
        {
            if (AdditionQuantity <= 0)
                throw new ArgumentOutOfRangeException("تم إدخال كمية خاطئة يجب أن تكون الكمية المدخلة أكبر من الصفر");
            Allquantity += AdditionQuantity;
        }
        //لتقليل الكمية في حال ازبون مونون ورجع بقراره 
        public string RemoveFromQuantity (int removeQuantity)
        {
            if (removeQuantity <= 0)
                throw new ArgumentOutOfRangeException("يجب أن تكون الكمية المراد إزالتها أكبر من الصفر ");
            if (Allquantity < 0)
            {
                Allquantity-=removeQuantity;
            }
            return "the remove is done ";
        }
        public string theOrderItem()
        {
            var oneitem = new StringBuilder();
            oneitem.AppendLine($"اسم المنتج :{PName}");
            oneitem.AppendLine($"الكمية :{Allquantity}");
            oneitem.AppendLine($"سعر القطعة الواحدة :{UnitPrice}");
            oneitem.AppendLine($"السعر المجمل :{Totalprice}");

           return oneitem.ToString();

        }





    }
}
