namespace DO;
public record Product(
    int Barcode,
    string Name,
    category Category,
    int Price,
    int InStock
)
{
    // זה מה שחסר לך! בנאי ריק (חובה עבור XmlSerializer)
    public Product() : this(0, string.Empty, category.Cakes, 0, 0) { }
}