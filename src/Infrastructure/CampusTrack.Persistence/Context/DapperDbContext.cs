using CampusTrack.Application.Interfaces.IContext;
using CampusTrack.Domain.Configurations;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;
using System.Data;

namespace CampusTrack.Persistence.Context
{
    public class DapperDbContext(IOptions<ConnectionStrings> connectionStrings) : IDapperDbContext
    {
        private readonly string _connectionString = connectionStrings.Value.DefaultConnection ?? string.Empty;

        public IDbConnection CreateConnection() => new SqlConnection(_connectionString);
    }
}
