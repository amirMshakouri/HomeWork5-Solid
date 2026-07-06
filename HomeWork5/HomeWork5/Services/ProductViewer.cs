using HomeWork5.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace HomeWork5.Services
{
    public class ProductViewer
    {
        private readonly IDataSource dataSource;

        public ProductViewer(IDataSource dataSource)
        {
            this.dataSource = dataSource;
        }

        public void ShowProducts()
        {
            var products = dataSource.GetProducts();

            Console.WriteLine("--- Product List --");

            foreach (var product in products)
            {
                Console.WriteLine($"Name: {product.Name}");
                Console.WriteLine($"Price: {product.Price}");
                Console.WriteLine("----------------------");
            }
        }
    }
}
