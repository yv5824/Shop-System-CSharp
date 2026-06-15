using DO;
namespace Dal;

internal static class DataSource
{
    //משמשת כמאגר נתונים בזיכרון ומנהלת רשימות 
    internal static List<Product?> Products = new List<Product?>();
    internal static List<Customer?> Customers = new List<Customer?>();
    internal static List<Sale?> Sales = new List<Sale?>();
    internal static class Config
    {
        internal const int Productninum = 100;
        internal const int Saleminnum = 200;

        private static int Saleindex = Saleminnum;
        private static int Productindex = Productninum;

        public static int Productnum => Productindex++;
        public static int Salenum => Saleindex++;


    }

}
