using BlApi;
using BO;
using System.Collections.Generic;
using System.Linq;

namespace BlImplementation;

public class ProductImplementation : IProduct
{
    private DalApi.IDal _dal = DalApi.Factory.Get;

    public IEnumerable<BO.Product> GetListedProducts() =>
        _dal.Product.ReadAll().Select(p => p.CopyToBO());

    public BO.Product GetProductDetails(int id)
    {
        try
        {
            var doProd = _dal.Product.Read(p => p.Barcode == id);
            return doProd?.CopyToBO() ?? throw new BlDoesNotExistException($"Product {id} not found");
        }
        catch (Exception ex) { throw new BlDoesNotExistException("Error", ex); }
    }

    public void AddProduct(BO.Product p) => _dal.Product.Create(p.CopyToDO());
    public void UpdateProduct(BO.Product p) => _dal.Product.Update(p.CopyToDO());
    public void DeleteProduct(int id) => _dal.Product.Delete(id);
}