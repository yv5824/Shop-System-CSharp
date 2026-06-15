namespace DO;

public record Sale(
    int Identification,
    int Idprodect,
    int Amount,
    double Pricesale,
    bool Isactive,
    DateTime StartSale,
    DateTime EndSale
)
{
    // בנאי ריק חובה עבור XmlSerializer
    public Sale() : this(0, 0, 0, 0, false, DateTime.Now, DateTime.Now) { }
}