namespace Assignment1
{
    public class Customer
    {
        private string name;

        public string Name
        {
            get { return name; }
        }

        public Customer(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new System.ArgumentException("Name cannot be null or whitespace.", nameof(name));

            this.name = name.Trim();
        }
    }
}
