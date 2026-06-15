using DalApi;
using DO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Serialization;
using System.IO;

namespace DalXml
{
    public class SaleImplementation : ISale
    {
        private const string filePath = @"../xml/sales.xml";

        static List<Sale> LoadSales()
        {
            if (!File.Exists(filePath)) return new List<Sale>();
            XmlSerializer serializer = new XmlSerializer(typeof(List<Sale>));
            using FileStream fs = new FileStream(filePath, FileMode.Open);
            return (List<Sale>)serializer.Deserialize(fs)!;
        }

        static void SaveSales(List<Sale> sales)
        {
            XmlSerializer serializer = new XmlSerializer(typeof(List<Sale>));
            using FileStream fs = new FileStream(filePath, FileMode.Create);
            serializer.Serialize(fs, sales);
        }

        public int Create(Sale item)
        {
            var list = LoadSales();
            list.Add(item);
            SaveSales(list);
            return item.id;
        }

        // אפשרות 1: קריאה לפי פילטר
        public Sale? Read(Func<Sale, bool>? filter)
        {
            return LoadSales().FirstOrDefault(filter!);
        }

        // אפשרות 2: קריאה לפי ID (חובה לפי הממשק שלך!)
        public Sale? Read(int id)
        {
            return LoadSales().FirstOrDefault(s => s.id == id);
        }

        // החזרה של List כפי שנדרש בממשק
        public List<Sale?> ReadAll(Func<Sale, bool>? filter = null)
        {
            var list = LoadSales();
            if (filter == null)
                return list.Cast<Sale?>().ToList();

            return list.Where(filter).Cast<Sale?>().ToList();
        }

        public void Update(Sale item)
        {
            var list = LoadSales();
            int index = list.FindIndex(s => s.id == item.id);
            if (index == -1) throw new Exception("Sale not found");
            list[index] = item;
            SaveSales(list);
        }

        public void Delete(int id)
        {
            var list = LoadSales();
            var item = list.FirstOrDefault(s => s.id == id);
            if (item == null) throw new Exception("Sale not found");
            list.Remove(item);
            SaveSales(list);
        }
    }
}