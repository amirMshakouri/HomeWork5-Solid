using HomeWork5.Interfaces;
using HomeWork5.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace HomeWork5.DataSources
{
    public class FileDataSource : IDataSource
    {
        public List<Product> GetProducts()
        {
            return new List<Product>()
            {
                new Product("MSI Gaming Monitor", 150000),
                new Product("JBL Speaker", 14000000)
            };
        }
    }
}
