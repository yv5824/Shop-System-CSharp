using BlApi;
using System;
using System.Collections.Generic;
using System.Linq;
using static BO.Tools;

namespace BlImplementation;

public class SaleImplementation : ISale
{
    private DalApi.IDal _dal = DalApi.Factory.Get;

    // רשימה סטטית שתשמור את הסל הנוכחי של הקופה בזיכרון
    private static List<BO.Product> _currentOrderItems = new List<BO.Product>();

    public IEnumerable<BO.Sale> GetAllSales() =>
        _dal.Sale.ReadAll().Select(s => s!.CopyToBO());

    public BO.Sale GetSaleDetails(int id)
    {
        var doSale = _dal.Sale.Read(s => s.id == id);
        return doSale?.CopyToBO() ?? throw new BO.BlDoesNotExistException("Sale not found");
    }

    public void CreateSale(BO.Sale s) => _dal.Sale.Create(s.CopyToDO());

    // מימוש מתודות שלב 10
    public void AddProductToOrder(int productId)
    {
        var doProd = _dal.Product.Read(productId)
            ?? throw new BO.BlDoesNotExistException($"Product {productId} not found");

        _currentOrderItems.Add(doProd.CopyToBO());
    }

    public object GetCurrentOrder()
    {
        return _currentOrderItems.ToList();
    }

    public double GetTotal() => _currentOrderItems.Sum(p => p.Price);

    public void DoOrder()
    {
        if (!_currentOrderItems.Any()) throw new Exception("Your cart is empty");

        BO.Sale newSale = new BO.Sale
        {
            CustomerID = 0,
            SaleDate = DateTime.Now,
            TotalAmount = GetTotal()
        };

        _dal.Sale.Create(newSale.CopyToDO());
        _currentOrderItems.Clear(); // ניקוי הסל לאחר סגירת הזמנה
    }
}