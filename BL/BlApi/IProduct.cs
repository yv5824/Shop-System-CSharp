namespace BlApi;

public interface IProduct
{
    public IEnumerable<BO.Product> GetListedProducts();
    public BO.Product GetProductDetails(int id);
    public void AddProduct(BO.Product product);
    public void UpdateProduct(BO.Product product);
    public void DeleteProduct(int id);
}