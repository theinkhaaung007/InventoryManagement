using Microsoft.Extensions.Configuration;
using System.Collections.Generic;

namespace InventoryManagement.Infrastructure
{
    public static class ConfigManager
    {
        public static string GetConnection()
        {
            var builder = new ConfigurationManager().SetBasePath(Directory.GetCurrentDirectory()).AddJsonFile("appsettings.json").Build();
            string? connection = builder.GetValue<string>("ConnectionStrings:DefaultConnection");
            return connection;
        }
    }
}
