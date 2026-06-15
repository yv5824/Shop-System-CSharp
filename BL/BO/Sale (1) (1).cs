using DO;
namespace BO;


public class Sale
{
    public int ID { get; set; }
    public int CustomerID { get; set; }
    public string CustomerName { get; set; } // שדה לוגי נוסף
    public DateTime SaleDate { get; set; }
    public double TotalAmount { get; set; }
}