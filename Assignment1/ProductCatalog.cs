using System.Collections.Generic;

namespace Assignment1
{
    public class ProductCatalog
    {
        private List<Product> products;

        public int Count
        {
            get { return products.Count; }
        }

        public ProductCatalog()
        {
            products = new List<Product>
            {
                new Product("Toyota RAV4", 8800.00m),
                new Product("Honda Civic", 6800.00m),
                new Product("Ford F-150",  9950.00m),
                new Product("Ram 1500",    8850.00m)
            };
        }

        public IReadOnlyList<Product> GetAll()
        {
            return products;
        }

        public Product GetByIndex(int oneBasedIndex)
        {
            int zeroBasedIndex = oneBasedIndex - 1;

            if (zeroBasedIndex < 0 || zeroBasedIndex >= products.Count)
                throw new System.ArgumentOutOfRangeException(
                    nameof(oneBasedIndex),
                    $"Index must be between 1 and {products.Count}.");

            return products[zeroBasedIndex];
        }
    }
}
