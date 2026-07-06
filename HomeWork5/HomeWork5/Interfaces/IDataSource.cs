using HomeWork5.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace HomeWork5.Interfaces
{
    public interface IDataSource
    {
        List<Product> GetProducts();
    }
}
