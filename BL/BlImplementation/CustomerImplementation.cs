using BlApi;
using BO;
using System.Collections.Generic;
using System.Linq;

namespace BlImplementation;

public class CustomerImplementation : ICustomer
{
    private DalApi.IDal _dal = DalApi.Factory.Get;

    public IEnumerable<BO.Customer> GetAllCustomers() =>
        _dal.Customer.ReadAll().Select(c => c!.CopyToBO());

    public BO.Customer GetCustomer(int id)
    {
        try
        {
            var doCust = _dal.Customer.Read(c => c.id == id);
            return doCust?.CopyToBO() ?? throw new Exception($"Customer {id} not found");
        }
        catch (Exception ex) { throw new Exception("Error", ex); }
    }

    public void AddCustomer(BO.Customer c) => _dal.Customer.Create(c.CopyToDO());

    public void UpdateCustomer(BO.Customer c) => _dal.Customer.Update(c.CopyToDO());

    public void DeleteCustomer(int id) => _dal.Customer.Delete(id);
}