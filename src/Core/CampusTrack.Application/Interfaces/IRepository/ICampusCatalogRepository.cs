using CampusTrack.Domain.Entities;

namespace CampusTrack.Application.Interfaces.IRepository;

public interface ICampusCatalogRepository : IRepository<CampusCatalogStatus>
{
    Task<Dictionary<string,bool>> Statuses(Guid companyId, CancellationToken ct);
    Task<CampusCatalogStatus?> Find(Guid companyId, string key, CancellationToken ct);
}
