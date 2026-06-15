using DO;
namespace DO;
public record Sale(
    int id,
    int idProduct,
    int amountToGetSale,
    double priceSale,
    bool IsClubMemberOnly,
    DateTime start,
    DateTime end
)
{
    public Sale() : this(0, 0, 0, 0, false, DateTime.Now, DateTime.Now) { }
}
