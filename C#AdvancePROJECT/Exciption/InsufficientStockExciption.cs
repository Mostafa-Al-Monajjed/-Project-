using System;
using System.Collections.Generic;
using System.Text;

namespace C_AdvancePROJECT.Exciption
{
    //يستخدم هذا الاستثناء عند عدم توفر كمية كافية من منتج ما في المخزون 
    public  class InsufficientStockExciption : Exception
    {
        //رقم المنتج 
        public int productid {  get;}
        //الكمية المطلوبة 
        public int Requestquantity { get;}
        // الكمية المتاحة 
        public int AvailableQuantity {  get;}
        public InsufficientStockExciption(int productid, int requestquantity, int availableQuantity):
            base($"كمية المنتج {productid}غير كافية يرجى توفير الكمية المطلوبة {requestquantity}الكمية المتوفرة {availableQuantity} ")
        {
            this.productid = productid;
            Requestquantity = requestquantity;
            AvailableQuantity = availableQuantity;
        }
    }
}
