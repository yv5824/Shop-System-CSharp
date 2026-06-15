using System;
using System.IO;
using System.Xml.Serialization;
using System.Collections.Generic;
using System.Linq;
using DalApi;
using DO;

namespace DalXml
{
    public class CustomerImplementation : ICustomer
    {
        private const string filePath = "customers.xml";
        private static readonly object s_lock = new();

        static List<Customer> LoadCustomers()
        {
            if (!File.Exists(filePath)) return new List<Customer>();
            try
            {
                XmlSerializer serializer = new XmlSerializer(typeof(List<Customer>));
                lock (s_lock)
                {
                    using FileStream fs = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read);
                    return (List<Customer>?)serializer.Deserialize(fs) ?? new List<Customer>();
                }
            }
            catch
            {
                return new List<Customer>();
            }
        }

        static void SaveCustomers(List<Customer> customers)
        {
            XmlSerializer serializer = new XmlSerializer(typeof(List<Customer>));
            lock (s_lock)
            {
                using FileStream fs = new FileStream(filePath, FileMode.Create, FileAccess.Write, FileShare.None);
                serializer.Serialize(fs, customers);
            }
        }

        public int Create(Customer item)
        {
            var list = LoadCustomers();
            // generate id if not provided or non-positive
            int newId = (list.Count == 0) ? 1 : list.Max(c => c.id) + 1;
            Customer toAdd = item;
            if (item.id <= 0)
            {
                // create a new record with assigned id (record is immutable by positional ctor)
                toAdd = new Customer(newId, item.name, item.adrees, item.phone);
            }
            else
            {
                // ensure unique id
                if (list.Any(c => c.id == item.id))
                    throw new InvalidOperationException($"Customer with id {item.id} already exists.");
            }

            list.Add(toAdd);
            SaveCustomers(list);
            return toAdd.id;
        }

        public Customer? Read(int id) => LoadCustomers().FirstOrDefault(c => c.id == id);

        public Customer? Read(Func<Customer, bool>? filter)
        {
            if (filter == null) return null;
            return LoadCustomers().FirstOrDefault(filter);
        }

        public List<Customer?> ReadAll(Func<Customer, bool>? filter = null)
        {
            var list = LoadCustomers();
            return filter == null
                ? list.Cast<Customer?>().ToList()
                : list.Where(filter).Cast<Customer?>().ToList();
        }

        public void Update(Customer item)
        {
            var list = LoadCustomers();
            int index = list.FindIndex(c => c.id == item.id);
            if (index == -1) throw new KeyNotFoundException("Customer not found.");
            list[index] = item;
            SaveCustomers(list);
        }

        public void Delete(int id)
        {
            var list = LoadCustomers();
            var item = list.FirstOrDefault(c => c.id == id);
            if (item == null) throw new KeyNotFoundException("Customer not found.");
            list.Remove(item);
            SaveCustomers(list);
        }
    }
}