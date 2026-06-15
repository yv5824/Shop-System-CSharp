namespace BO;

public class ProductInOrder
{
    public int id { get; set; }
    public string? name { get; set; }
    public double price { get; set; }
    public int amount { get; set; }
    public double endPrice { get; set; }
    public List<SaleInProduct>? listOperation { get; set; }

    public override string ToString() => this.ToStringProperty();
}