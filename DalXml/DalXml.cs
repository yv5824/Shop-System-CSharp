using DalApi;

namespace DalXml;

internal sealed class DalXml : IDal
{
    private static readonly DalXml instance = new DalXml();

    private DalXml() { }

    public static DalXml Instance => instance;

    // כאן התיקון: מחזיר מופע חדש של המימושים בכל קריאה
    public ICustomer Customer => new CustomerImplementation();
    public IProduct Product => new ProductImplementation();
    public ISale Sale => new SaleImplementation();
}