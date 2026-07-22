using System;
using System.Collections.Generic;

namespace Assignment1
{
    public static class OrderPrinter
    {
        public static void PrintWelcome()
        {
            Console.WriteLine("This is the Ordering System");
        }

        public static void PrintCatalog(IReadOnlyList<Product> products)
        {
            Console.WriteLine("\nAvailable Products:");

            for (int i = 0; i < products.Count; i++)
                Console.WriteLine($"{i + 1}. {products[i].Name} - GHS {products[i].Price}");
        }

        public static void PrintConfirmation(Order order)
        {
            Console.WriteLine("\nOrder Confirmation");
            Console.WriteLine($"Customer: {order.Customer.Name}");
            Console.WriteLine($"Product: {order.Product.Name}");
            Console.WriteLine($"Quantity: {order.Quantity}");
            Console.WriteLine($"Unit Price: GHS {order.Product.Price}");
            Console.WriteLine($"Total Price: GHS {order.TotalPrice}");
        }
    }
}
