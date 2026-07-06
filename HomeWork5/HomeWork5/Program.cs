using HomeWork5.DataSources;
using HomeWork5.Factories;
using HomeWork5.Interfaces;
using HomeWork5.Services;

namespace HomeWork5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //task3
            Console.WriteLine("please choose the SourceType:");
            Console.WriteLine("dataBase");
            Console.WriteLine("api");
            Console.WriteLine("file");

            string source = Console.ReadLine();

            IDataSource dataSource = DataSourceFactory.CreateDataSource(source);

            ProductViewer viewer = new ProductViewer(dataSource);

            viewer.ShowProducts();

            ////task2 
            
            //IDataSource dataSource = new DatabaseDataSource();
            //// IDataSource dataSource = new ApiDataSource();  //// getting from api 
            //// IDataSource dataSource = new FileDataSource(); //// getting from file

            //ProductViewer viewer = new ProductViewer(dataSource);

            //viewer.ShowProducts();
        }
    }
}
