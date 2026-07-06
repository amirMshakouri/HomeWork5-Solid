using HomeWork5.DataSources;
using HomeWork5.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace HomeWork5.Factories
{
    public class DataSourceFactory
    {
        public static IDataSource CreateDataSource(string sourceType)
        {
            switch (sourceType.ToLower())
            {
                case "database":
                    return new DatabaseDataSource();

                case "api":
                    return new ApiDataSource();

                case "file":
                    return new FileDataSource();

                default:
                    throw new Exception("the given resource is invalid ");
            }
        }
    }
}
