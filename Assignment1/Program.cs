namespace Assignment1
{
    class Program
    {
        static void Main(string[] args)
        {
            OrderPrinter.PrintWelcome();

            ProductCatalog catalog = new ProductCatalog();

            string customerName = InputValidator.ReadNonEmptyString("Enter your name: ");
            Customer customer = new Customer(customerName);

            OrderPrinter.PrintCatalog(catalog.GetAll());

            int productChoice = InputValidator.ReadIntInRange($"\nSelect a product (1-{catalog.Count}): ", 1, catalog.Count);
            Product product = catalog.GetByIndex(productChoice);

            int quantity = InputValidator.ReadPositiveInt("Enter quantity: ");

            Order order = new Order(customer, product, quantity);

            OrderPrinter.PrintConfirmation(order);
        }
    }
}
