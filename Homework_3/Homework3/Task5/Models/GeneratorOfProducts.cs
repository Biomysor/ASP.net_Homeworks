namespace Task5.Models
{
    public class GeneratorOfProducts
    {
        private static readonly string[] SampleNames =
           { "Яблуко", "Банан", "Апельсин", "Груша", "Виноград", "Манго", "Ківі" };

        public static List<ProductModel> GenerateProducts(int count)
        {
            var random = new Random();
            var products = new List<ProductModel>();

            for (int i = 1; i <= count; i++)
            {
                products.Add(new ProductModel
                {
                    Id = i,
                    Name = SampleNames[random.Next(SampleNames.Length)],
                    Price = Math.Round(random.NextDouble() * 100, 2)
                });
            }

            return products;
        }
    }
}
