namespace Assignment1
{
    public class Product
    {
        private string name;
        private decimal price;

        public string Name
        {
            get { return name; }
        }

        public decimal Price
        {
            get { return price; }
        }

        public Product(string name, decimal price)
        {
            if (price < 0)
                throw new System.ArgumentException("Price cannot be negative.", nameof(price));

            this.name = name;
            this.price = price;
        }
    }
}
