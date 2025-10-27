using Bookstore.Common.Interfaces;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bookstore.DAL.Data
{
    /// <summary>
    /// Simple IDbConnectionFactory implementation using connection string from IConfiguration.
    /// </summary>
    public class DbConnectionFactory : IDbConnectionFactory
    {
        //private readonly string _connectionString;

        //public DbConnectionFactory(IConfiguration configuration)
        //{
        //    // Ensure you have "ConnectionStrings:DefaultConnection" in appsettings.json
        //    _connectionString = configuration.GetConnectionString("DefaultConnection")
        //                        ?? throw new InvalidOperationException("DefaultConnection not found in configuration.");
        //}

        //public IDbConnection CreateConnection()
        //{
        //    return new SqlConnection(_connectionString);
        //}
        private readonly string _connectionString;
        public DbConnectionFactory(IConfiguration configuration, Bookstore.Common.Interfaces.ILoggerService logger)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                                ?? throw new InvalidOperationException("DefaultConnection not found in configuration.");
            // temporarily log the connection string database name (DO NOT LOG credentials in production)
            try
            {
                // parse database name for quick check
                var builder = new System.Data.SqlClient.SqlConnectionStringBuilder(_connectionString);
                logger.LogInfo($"DbConnectionFactory using Server={builder.DataSource}; Database={builder.InitialCatalog}");
            }
            catch (Exception ex)
            {
                logger.LogError("Failed to parse connection string in DbConnectionFactory", ex);
            }
        }
        public IDbConnection CreateConnection()
        {
            return new SqlConnection(_connectionString);
        }
    }
}
