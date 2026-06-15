using System.Reflection;
namespace BO;

internal static class Tools
{
    public static string ToStringProperty<T>(this T obj)
    {
        string str = "";
        foreach (PropertyInfo item in obj!.GetType().GetProperties())
            str += $"\n{item.Name}: {item.GetValue(obj, null)}";
        return str;
    }

    // Product Mapping
    public static BO.Product CopyToBO(this DO.Product doProd) => new BO.Product
    {
        ID = doProd.Barcode,
        Name = doProd.Name,
        Price = doProd.Price,
        Category = doProd.Category.ToString()
    };

    public static DO.Product CopyToDO(this BO.Product boProd) => new DO.Product(
        boProd.ID, boProd.Name, DO.category.Hotdrinks, (int)boProd.Price, 10);

    // Customer Mapping
    public static BO.Customer CopyToBO(this DO.Customer doCust) => new BO.Customer
    {
        ID = doCust.id,
        Name = doCust.name,
        Address = doCust.adrees ?? "",
        Email = ""
    };

    public static DO.Customer CopyToDO(this BO.Customer boCust) => new DO.Customer(
        boCust.ID, boCust.Name, boCust.Address, "0000000");

    // Sale Mapping
    public static BO.Sale CopyToBO(this DO.Sale doSale) => new BO.Sale
    {
        ID = doSale.id,
        CustomerID = doSale.idProduct,
        TotalAmount = doSale.priceSale,
        SaleDate = doSale.start
    };

    public static DO.Sale CopyToDO(this BO.Sale boSale) => new DO.Sale(
        boSale.ID, boSale.CustomerID, 1, boSale.TotalAmount, false, DateTime.Now, DateTime.Now.AddDays(7));
}