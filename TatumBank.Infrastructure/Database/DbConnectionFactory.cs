using Microsoft.Extensions.Configuration;
using System.Data;
using Microsoft.Data.SqlClient;

namespace TatumBank.Infrastructure.Database
{
    public class DbConnectionFactory:IDbConnectionFactory
    {

        private readonly string _connectionString;
        public DbConnectionFactory(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("Default")?? throw new InvalidOperationException("Connection string 'Default' is missing.");
        }

        public IDbConnection CreateConnection()
        {
           return new SqlConnection(_connectionString);
        }
    }
}
