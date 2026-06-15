namespace BlApi;
public interface ICustomer
{
    public IEnumerable<BO.Customer> GetAllCustomers();
    public BO.Customer GetCustomer(int id);
    public void AddCustomer(BO.Customer customer);
    public void UpdateCustomer(BO.Customer customer);
    public void DeleteCustomer(int id);
}