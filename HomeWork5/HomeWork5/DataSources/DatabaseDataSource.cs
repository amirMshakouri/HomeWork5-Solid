using HomeWork5.Interfaces;
using HomeWork5.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace HomeWork5.DataSources
{
    public class DatabaseDataSource : IDataSource
    {
        public List<Product> GetProducts()
        {
            return new List<Product>()
            {
                new Product("Lenovo Gaming 3 LapTop ", 15000000000),
                new Product("Razor Mouse", 12000000)
            };
        }
    }
}
