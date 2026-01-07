using C_AdvancePROJECT.Exciption;
using C_AdvancePROJECT.shopping;
using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace C_AdvancePROJECT.services
{
    public class ProductServices
    {
        //قائمة المنتجات 
        private  List<Product> products;
        //قائمة التصنيفات -للتأكد من وجود التصنيف
        private List<Category> categories;
        //معرف المنتج التالي 
        private int nextProduct;


        public ProductServices(List<Product> products, List<Category> categories)
        {
            this.products = products;
            this.categories = categories;
            this.nextProduct = products.Count > 0 ? products.Max(p => p.ID) + 1 : 1; 
        }

        //جميع المنتجات 
        public List<Product> GetProducts() => products;

        //البحث عن منتج بواسطة المعرف 
        public Product GetProductById(int id) => products.FirstOrDefault(p => p.ID == id);

        // الحصول على منتجات تصنيف معين 
        public List<Product> GetProductsByCategory(int type)=> products.Where(p => p.ID == type).ToList();

        //طريقة ثانية 
        /*
         List<Product> resolt = new List<Product>();
         foreach(product p in products)
        {
          if ( p.ID == type)
        {
         resolt.Add(p);
        }
         */

        //إضافة منتج جديد 
        public void AddProduct(string name, string discription, decimal price, int Quantity, int Categorynum)
        {
            //التأكد من وجود التصنيف أولاً
            if (!categories.Any(c => c.ID == Categorynum)) throw new ArgumentException("التصنيف غير موجود ");
            //إنشاء المنتج الجديد 
            var produt = new Product(nextProduct++,name,discription,price,Quantity, Categorynum);
            products.Add(produt);
            SaveData();
        }
        //تحديث بيانات المنتج 
        public void UpdateProduct(int id,string name, string discription, decimal price, int Quantity, int Categorynum)
        {
            var product = GetProductById(id);
            if(product != null)
            {
                product.ProductName=name;
                product.ProductDescription=discription;
                product.ProductPrice=price;
                product.Quantity=Quantity;
                product.CategoryId = Categorynum;
                SaveData();
            }
        }
        //حذف المنتج 
        public void DeleteProduct(int id)
        {
            var product = GetProductById(id);
            if (product != null)
            {
                products.Remove(product);
                SaveData();
            }
        }
        //تحديث كمية المخزون - تحديد قيمة مباشرة 
        public void AppdateStock(int id, int quantity)
        {
            var product = GetProductById(id);
            if (product != null) {
                product.Quantity = quantity;
                SaveData();
            }
        }
        //خصم كمية من المخزون -لعمليات البيع 
        public string ReduceStock(int id,int quantity)
        {
            var product = GetProductById(id);
            if (product == null) throw new ProductNotFoundException($"المنتج {product} غير موجود");

            //محاولة خصم الكمية 
            if (product.CheckQuantity(quantity))
            {
                SaveData();
                return $"";
            }
            

            //إذا كانت الكمية غير كافية 
            throw new InsufficientStockExciption(id, quantity,product.Quantity);
        }






        //إضافة كمية إلى المخزون -لعمليات الشراء و الرتجعات 

        public void AddStock(int id, int quantity)
        {
            var product = GetProductById(id);
            if (product != null)
            {
                product.AddQuantity(quantity);
                SaveData();
            }
        }

        //حفظ البيانات 
        public void SaveData()
        {
            FileManager.SaveProduct(products);
        }


    }
}
