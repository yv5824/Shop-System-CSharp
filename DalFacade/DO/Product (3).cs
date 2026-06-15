namespace DO;
public record Product(
    int Barcode,
    string Name,
    category Category,
    int Price,
    int InStock
)
{
    public Product() : this(0, string.Empty, category.Cakes, 0, 0) { }

    public override string ToString()
    {
        return $"Barcode: {Barcode}, Name: {Name}, Category: {Category}, Price: {Price}, InStock: {InStock}";
    }
}