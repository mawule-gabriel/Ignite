namespace Assignment1
{
    public class Order
    {
        private Customer customer;
        private Product product;
        private int quantity;

        public Customer Customer
        {
            get { return customer; }
        }

        public Product Product
        {
            get { return product; }
        }

        public int Quantity
        {
            get { return quantity; }
        }

        public decimal TotalPrice
        {
            get { return product.Price * quantity; }
        }

        public Order(Customer customer, Product product, int quantity)
        {
            if (quantity <= 0)
                throw new System.ArgumentException("Quantity must be greater than zero.", nameof(quantity));

            this.customer = customer;
            this.product = product;
            this.quantity = quantity;
        }
    }
}
