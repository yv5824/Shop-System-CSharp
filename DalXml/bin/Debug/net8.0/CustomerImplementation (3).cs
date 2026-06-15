using DalApi;
using DO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Serialization;
using System.IO;

namespace DalXml
{
    internal class CustomerImplementation : ICustomer
    {
        private const string filePath = @"../xml/customers.xml";

        static List<Customer> LoadCustomers()
        {
            if (!File.Exists(filePath)) return new List<Customer>();
            XmlSerializer serializer = new XmlSerializer(typeof(List<Customer>));
            using FileStream fs = new FileStream(filePath, FileMode.Open);
            return (List<Customer>)serializer.Deserialize(fs)!;
        }

        static void SaveCustomers(List<Customer> customers)
        {
            XmlSerializer serializer = new XmlSerializer(typeof(List<Customer>));
            using FileStream fs = new FileStream(filePath, FileMode.Create);
            serializer.Serialize(fs, customers);
        }

        public int Create(Customer item)
        {
            var list = LoadCustomers();
            list.Add(item);
            SaveCustomers(list);
            return item.id;
        }

        public Customer? Read(Func<Customer, bool>? filter)
        {
            return LoadCustomers().FirstOrDefault(filter!);
        }

        public Customer? Read(int id)
        {
            return LoadCustomers().FirstOrDefault(c => c.id == id);
        }

        public List<Customer?> ReadAll(Func<Customer, bool>? filter = null)
        {
            var list = LoadCustomers();
            if (filter == null)
                return list.Cast<Customer?>().ToList();

            return list.Where(filter).Cast<Customer?>().ToList();
        }

        public void Update(Customer item)
        {
            var list = LoadCustomers();
            int index = list.FindIndex(c => c.id == item.id);
            if (index == -1) throw new Exception("Customer not found");
            list[index] = item;
            SaveCustomers(list);
        }

        public void Delete(int id)
        {
            var list = LoadCustomers();
            var customer = list.FirstOrDefault(c => c.id == id);
            if (customer == null) throw new Exception("Customer not found");
            list.Remove(customer);
            SaveCustomers(list);
        }
    }
}