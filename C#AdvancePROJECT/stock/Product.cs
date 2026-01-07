using System;
using System.Collections.Generic;
using System.Text;

namespace C_AdvancePROJECT.shopping
{
    public class Product
    {
        public int ID {  get; }
        public string ProductName { get; set; }
        public string ProductDescription { get; set; }
        public decimal ProductPrice { get; set; }
        //كمية المنتج
        public int Quantity { get; set; }
       
        public int CategoryId { get; set; }
        public DateTime DateProduct {  get; set; }
        public Product(int id, string pn, string pd, decimal pp, int pq, int cid )
        {
            ID = id;
            ProductName = pn;
            ProductDescription = pd;
            ProductPrice = pp;
            Quantity = pq;
            CategoryId = cid;
            DateProduct = DateTime.Now;
        }
        //التحقق من الكمية 
        public string CheckQuantity( int quantity )
            //إذا كانت الكمية كافية 
        { if (Quantity >= quantity)
            {//انقص من الكمية الأصلية 
                Quantity -= quantity;//خصم الكمية المباعة
                return $"THE QUANTITY IS{Quantity} AND THE SELLING QUANTITY IS {quantity} ";
            }// وإلا أعيد الكمية الأصلية للتحقق منها 
        return Quantity.ToString() ;
        }
        public void AddQuantity( int quantitytoadd )
        {
            if (quantitytoadd >= 0) throw new ArgumentException("الكمية يجب أن تكون أكبر من الصفر ");
            Quantity += quantitytoadd;  //إضافة الكمية الجديدة
            
            Console.WriteLine( $"تمت إضافة {quantitytoadd}للمنتج {ProductName}" );
            Console.WriteLine($"الكمية الجديدة{Quantity}");

        
        }

    }
}
