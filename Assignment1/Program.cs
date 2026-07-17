using System;

namespace Assignment1
{
    class AssignmentOrder
    {
        static void Main(string[] args)
        {
            string[] productNames = { "Toyota RAV4", "Honda Civic", "Ford F-150", "Ram 1500" };
            decimal[] productPrices = { 8800.00m, 6800.00m, 9950.00m, 8850.00m };
            
            Console.WriteLine("This is the Ordering System");

            string customerName = "";
            while (string.IsNullOrWhiteSpace(customerName))
            {
                Console.Write("Enter your name: ");
                customerName = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(customerName))
                {
                    Console.WriteLine("Name cannot be empty. Try again.\n");
                }
            }
            
            Console.WriteLine("\nAvailable Products:");
            for (int i = 0; i < productNames.Length; i++)
            {
                Console.WriteLine($"{i + 1}. {productNames[i]} - GHS {productPrices[i]}");
            }

            int productChoice = 0;
            bool validProduct = false;
            while (!validProduct)
            {
                Console.Write("\nSelect a product (1-4): ");
                string productInput = Console.ReadLine();

                validProduct = int.TryParse(productInput, out productChoice)
                               && productChoice >= 1 && productChoice <= 4;

                if (!validProduct)
                {
                    Console.WriteLine("Invalid input. Enter a number between 1 and 4");
                }

            }

            int quantity = 0;
            bool validQuantity = false;
            while (!validQuantity)
            {
               Console.Write("Enter quantity: ");
               string quantityInput = Console.ReadLine();

               validQuantity = int.TryParse(quantityInput, out quantity) && quantity > 0;

               if (!validQuantity)
               {
                   Console.WriteLine("Invalid input. Enter a number greater then zero");
               }
            }

            int index = productChoice - 1;
            String selectedProduct = productNames[index];
            decimal unitPrice = productPrices[index];
            decimal totalPrice = unitPrice * quantity;
            
            Console.WriteLine("\nOrder Confirmation");
            Console.WriteLine($"Customer: {customerName}");
            Console.WriteLine($"Product: {selectedProduct}");
            Console.WriteLine($"Quantity: {quantity}");
            Console.WriteLine($"Unit Price: GHS {unitPrice}");
            Console.WriteLine($"Total Price: GHS {totalPrice}");
            



        }
    }
}

