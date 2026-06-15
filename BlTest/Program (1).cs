using BlApi;

using BO;



namespace BlTest;



class Program

{

    // יצירת המופע המרכזי של השכבה הלוגית דרך ה-Factory

    static readonly IBl bl = Factory.Get();



    static void Main(string[] args)

    {

        Console.WriteLine("--- Welcome to the Store Management BL Test ---");

        int choice;

        do

        {

            Console.WriteLine("\nChoose an entity to test:");

            Console.WriteLine("0: Exit");

            Console.WriteLine("1: Products");

            Console.WriteLine("2: Customers");

            Console.WriteLine("3: Sales");



            if (!int.TryParse(Console.ReadLine(), out choice)) choice = -1;



            try

            {

                switch (choice)

                {

                    case 1: ProductMenu(); break;

                    case 2: CustomerMenu(); break;

                    case 3: SaleMenu(); break;

                    case 0: Console.WriteLine("Goodbye!"); break;

                    default: Console.WriteLine("Invalid choice, try again."); break;

                }

            }

            catch (Exception ex)

            {

                // כאן אנחנו תופסים את החריגות המיוחדות של BO שכתבנו

                Console.WriteLine($"\nERROR: {ex.Message}");

                if (ex.InnerException != null)

                    Console.WriteLine($"Inner Error: {ex.InnerException.Message}");

            }



        } while (choice != 0);

    }



    // --- תפריט מוצרים ---

    static void ProductMenu()

    {

        Console.WriteLine("\n--- Product Menu ---");

        Console.WriteLine("1: View all products");

        Console.WriteLine("2: View product details");

        Console.WriteLine("3: Add new product");



        int choice = int.Parse(Console.ReadLine() ?? "0");

        switch (choice)

        {

            case 1:

                var products = bl.Product.GetListedProducts();

                foreach (var p in products) Console.WriteLine(p);

                break;

            case 2:

                Console.Write("Enter product ID: ");

                int id = int.Parse(Console.ReadLine()!);

                Console.WriteLine(bl.Product.GetProductDetails(id));

                break;

            case 3:

                BO.Product newP = new();

                Console.Write("Enter ID: "); newP.ID = int.Parse(Console.ReadLine()!);

                Console.Write("Enter Name: "); newP.Name = Console.ReadLine()!;

                Console.Write("Enter Price: "); newP.Price = double.Parse(Console.ReadLine()!);

                Console.Write("Enter Category (Cakes/Cookies/Hotdrinks): "); newP.Category = Console.ReadLine()!;

                bl.Product.AddProduct(newP);

                Console.WriteLine("Product added successfully!");

                break;

        }

    }



    // --- תפריט לקוחות ---

    static void CustomerMenu()

    {

        Console.WriteLine("\n--- Customer Menu ---");

        Console.WriteLine("1: View all customers");

        Console.WriteLine("2: Get customer by ID");

        Console.WriteLine("3: Add customer");



        int choice = int.Parse(Console.ReadLine() ?? "0");

        switch (choice)

        {

            case 1:

                foreach (var c in bl.Customer.GetAllCustomers()) Console.WriteLine(c);

                break;

            case 2:

                Console.Write("Enter customer ID: ");

                int id = int.Parse(Console.ReadLine()!);

                Console.WriteLine(bl.Customer.GetCustomer(id));

                break;

            case 3:

                BO.Customer newC = new();

                Console.Write("Enter ID: "); newC.ID = int.Parse(Console.ReadLine()!);

                Console.Write("Enter Name: "); newC.Name = Console.ReadLine()!;

                Console.Write("Enter Address: "); newC.Address = Console.ReadLine()!;

                bl.Customer.AddCustomer(newC);

                Console.WriteLine("Customer added successfully!");

                break;

        }

    }



    // --- תפריט מכירות ---

    static void SaleMenu()

    {

        Console.WriteLine("\n--- Sale Menu ---");

        Console.WriteLine("1: View all sales");

        Console.WriteLine("2: Get sale details");



        int choice = int.Parse(Console.ReadLine() ?? "0");

        switch (choice)

        {

            case 1:

                foreach (var s in bl.Sale.GetAllSales()) Console.WriteLine(s);

                break;

            case 2:

                Console.Write("Enter sale ID: ");

                int id = int.Parse(Console.ReadLine()!);

                Console.WriteLine(bl.Sale.GetSaleDetails(id));

                break;

        }

    }

}