using C_AdvancePROJECT.shopping;
using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace C_AdvancePROJECT.services
{
    //إدارة تصنيفات المنتجات 
    public class CategoryService
    {
        private List<Category> categories;

        private int Nextcategory;

        public CategoryService(List<Category> categories)
        {
            this.categories=categories;
            Nextcategory= categories.Count>0 ? categories.Max(c=>c.ID)+1:1;
        }

        public List<Category> GetCategories() => categories;
        public Category GetCategoryById(int id)=> categories.FirstOrDefault(c => c.ID == id);
        public void Addcategory(string name ,string discription )
        {
            var Category = new Category (name,discription, Nextcategory++) ;
            categories.Add(Category) ;
            SaveData();
        }

        public void Removecategory(int id) 
        {
         var category = GetCategoryById(id);
            if (category != null) 
            {
                categories.Remove(category) ;
                SaveData();
            }
            private void SaveData(categories) 
            {
              FileManager.SaveCategories(categories); 
            }

        }

    }
}
