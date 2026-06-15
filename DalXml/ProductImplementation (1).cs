using DalApi;
using DO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Serialization;
using System.IO;

namespace DalXml
{
    public class ProductImplementation : IProduct
    {
        // הנתיב המעודכן ללא תיקיית xml
        private const string filePath = @"..\xml\products.xml";

        static List<Product> LoadProducts()
        {
            if (!File.Exists(filePath)) return new List<Product>();
            try
            {
                XmlSerializer serializer = new XmlSerializer(typeof(List<Product>));
                using FileStream fs = new FileStream(filePath, FileMode.Open);
                return (List<Product>)serializer.Deserialize(fs)!;
            }
            catch (Exception) { return new List<Product>(); }
        }

        static void SaveProducts(List<Product> products)
        {
            XmlSerializer serializer = new XmlSerializer(typeof(List<Product>));
            using FileStream fs = new FileStream(filePath, FileMode.Create);
            serializer.Serialize(fs, products);
        }

        public int Create(Product item)
        {
            var list = LoadProducts();
            list.Add(item);
            SaveProducts(list);
            return item.Barcode;
        }

        public Product? Read(int id) => LoadProducts().FirstOrDefault(p => p.Barcode == id);

        public Product? Read(Func<Product, bool>? filter) => LoadProducts().FirstOrDefault(filter!);

        public List<Product?> ReadAll(Func<Product, bool>? filter = null)
        {
            var list = LoadProducts();
            return filter == null ? list.Cast<Product?>().ToList() : list.Where(filter).Cast<Product?>().ToList();
        }

        public void Update(Product item)
        {
            var list = LoadProducts();
            int index = list.FindIndex(p => p.Barcode == item.Barcode);
            if (index == -1) throw new Exception("Product not found");
            list[index] = item;
            SaveProducts(list);
        }

        public void Delete(int id)
        {
            var list = LoadProducts();
            var item = list.FirstOrDefault(p => p.Barcode == id);
            if (item == null) throw new Exception("Product not found");
            list.Remove(item);
            SaveProducts(list);
        }
    }
}

