
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=================================");
        Console.WriteLine("      TOY STORE INVENTORY");
        Console.WriteLine("=================================");

        // Toy information
        Console.Write("Enter Toy Name: ");
        string toyName = Console.ReadLine();

        Console.Write("Enter Toy Price: ");
        double price = Convert.ToDouble(Console.ReadLine());

        Console.Write("Enter Toy Quantity: ");
        int quantity = Convert.ToInt32(Console.ReadLine());

        // Calculate total value
        double totalValue = price * quantity;

        Console.WriteLine();
        Console.WriteLine("========== TOY DETAILS ==========");
        Console.WriteLine("Toy Name: " + toyName);
        Console.WriteLine("Price: ₦" + price);
        Console.WriteLine("Quantity: " + quantity);
        Console.WriteLine("Total Value: ₦" + totalValue);

        // Check stock status
        Console.WriteLine();
        Console.WriteLine("========== STOCK STATUS ==========");

        if (quantity == 0)
        {
            Console.WriteLine("Status: Out of Stock");
        }
        else if (quantity <= 5)
        {
            Console.WriteLine("Status: Low Stock");
        }
        else if (quantity <= 20)
        {
            Console.WriteLine("Status: In Stock");
        }
        else
        {
            Console.WriteLine("Status: Well Stocked");
        }

        // Check price category
        Console.WriteLine();
        Console.WriteLine("========== PRICE CATEGORY ==========");

        if (price < 5000)
        {
            Console.WriteLine("Category: Cheap Toy");
        }
        else if (price <= 10000)
        {
            Console.WriteLine("Category: Affordable Toy");
        }
        else
        {
            Console.WriteLine("Category: Expensive Toy");
        }

       
        Console.ReadKey();
    }
}
