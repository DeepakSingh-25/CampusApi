using System.Data;

namespace CampusTrack.Application.Interfaces.IContext
{
    // Dapper (read side)
    public interface IDapperDbContext
    {
        IDbConnection CreateConnection();
    }
}
