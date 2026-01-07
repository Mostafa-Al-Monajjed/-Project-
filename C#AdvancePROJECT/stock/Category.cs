using System;
using System.Collections.Generic;
using System.Text;

namespace C_AdvancePROJECT.shopping
{
    //الفئة :هي نوع المنتج من خضار فواكه حلويات وغيرها 
     public class Category
    {
       

        public int ID {  get; }
        public string Name { get; set; }
        public string Description { get; set; }
        public DateTime CreateDate {  get; set; }
        public Category(string n,string d,int id)
        {
            ID=id;
            Name =n;
            Description=d;  
            CreateDate=DateTime.Now;
        
        }
        public override string ToString() 
        {
            return $"{ID} - {Name}";
        }
    }
}
