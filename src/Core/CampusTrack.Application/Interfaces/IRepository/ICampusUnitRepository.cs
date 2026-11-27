using CampusTrack.Domain.Entities;

namespace CampusTrack.Application.Interfaces.IRepository;

public interface ICampusUnitRepository : IRepository<CampusUnit>
{
    Task<List<CampusUnit>> ListAsync(Guid companyId, CancellationToken ct);
    Task<CampusUnit?> FindAsync(Guid companyId, Guid id, CancellationToken ct);
    Task<bool> KeyExistsAsync(Guid companyId, Guid? parentId, string key, Guid? except, CancellationToken ct);
}
