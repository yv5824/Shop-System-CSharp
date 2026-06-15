using Dal;
using DalApi;
using DO;
using System.Reflection;
using Tools;

public class SaleImplementation : ISale
{
    private string GetProj() => MethodBase.GetCurrentMethod()!.DeclaringType!.FullName!;
    private string GetMeth() => MethodBase.GetCurrentMethod()!.Name!;

    public int Create(Sale s)
    {
        LogManager.WriteStart(GetProj(), GetMeth(), "נסיון ליצירת מבצע חדש");
        Sale sale = s with { id = DataSource.Config.Salenum };
        DataSource.Sales.Add(sale);
        LogManager.WriteEnd(GetProj(), GetMeth(), $"מבצע נוצר. קוד זיהוי: {sale.id}");
        return sale.idProduct;
    }

    public Sale? Read(Func<Sale, bool>? filter)
    {
        LogManager.WriteStart(GetProj(), GetMeth());
        var result = DataSource.Sales.FirstOrDefault(filter!);
        LogManager.WriteEnd(GetProj(), GetMeth(), result != null ? "מבצע נמצא" : "מבצע לא נמצא");
        return result;
    }

    public Sale? Read(int idProduct)
    {
        LogManager.WriteStart(GetProj(), GetMeth(), $"חיפוש מבצע עבור מוצר: {idProduct}");
        var item = DataSource.Sales.FirstOrDefault(s => s.id == idProduct);
        LogManager.WriteEnd(GetProj(), GetMeth(), item != null ? "נמצא" : "לא נמצא");
        return item ?? throw new DalDoesNotExistException("The offer does not exist in the system.");
    }

    public List<Sale?> ReadAll(Func<Sale, bool>? filter = null)
    {
        LogManager.WriteStart(GetProj(), GetMeth(), "טעינת רשימת מבצעים");
        var list = filter == null
            ? DataSource.Sales.Cast<Sale?>().ToList()
            : DataSource.Sales.Where(filter).Cast<Sale?>().ToList();
        LogManager.WriteEnd(GetProj(), GetMeth(), $"הוחזרו {list.Count} מבצעים");
        return list;
    }

    public void Delete(int idProduct)
    {
        LogManager.WriteStart(GetProj(), GetMeth(), $"מחיקת מבצע: {idProduct}");
        var item = DataSource.Sales.FirstOrDefault(s => s.id == idProduct);
        if (item == null)
            throw new DalDoesNotExistException("The offer does not exist in the system.");
        DataSource.Sales.Remove(item);
        LogManager.WriteEnd(GetProj(), GetMeth(), "נמחק בהצלחה");
    }

    public void Update(Sale s)
    {
        LogManager.WriteStart(GetProj(), GetMeth(), $"עדכון מבצע זיהוי: {s.id}");
        var existingSale = DataSource.Sales.FirstOrDefault(item => item.id == s.id);
        if (existingSale == null)
            throw new DalDoesNotExistException("The offer does not exist in the system.");
        DataSource.Sales.Remove(existingSale);
        DataSource.Sales.Add(s);
        LogManager.WriteEnd(GetProj(), GetMeth(), "עודכן בהצלחה");
    }
}