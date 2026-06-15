namespace BlApi;

public interface ISale
{
    public IEnumerable<BO.Sale> GetAllSales();
    public BO.Sale GetSaleDetails(int id);
    public void CreateSale(BO.Sale sale);
        void AddProductToOrder(int productId);
        object GetCurrentOrder();
        double GetTotal();
        void DoOrder();
}
