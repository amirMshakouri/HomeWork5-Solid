using HomeWork5.DataSources;
using HomeWork5.Interfaces;
using HomeWork5.Services;

namespace HomeWork5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            IDataSource dataSource = new DatabaseDataSource();
            // IDataSource dataSource = new ApiDataSource();  // getting from api 
            // IDataSource dataSource = new FileDataSource(); // getting from file

            ProductViewer viewer = new ProductViewer(dataSource);

            viewer.ShowProducts();
        }
    }
}
