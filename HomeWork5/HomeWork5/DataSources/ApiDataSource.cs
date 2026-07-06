using HomeWork5.Interfaces;
using HomeWork5.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace HomeWork5.DataSources
{
    public class ApiDataSource : IDataSource
    {
        public List<Product> GetProducts()
        {
            return new List<Product>()
            {
                new Product("IPhone 17 Pro Max", 3000000000),
                new Product("TSCO Keyboard", 25000000)
            };
        }
    }
}
