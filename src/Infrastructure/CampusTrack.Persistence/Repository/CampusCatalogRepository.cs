using CampusTrack.Application.Interfaces.IRepository;
using CampusTrack.Domain.Entities;
using CampusTrack.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace CampusTrack.Persistence.Repository;

public class CampusCatalogRepository(ApplicationDbContext context) : Repository<CampusCatalogStatus>(context), ICampusCatalogRepository
{
    public Task<Dictionary<string,bool>> Statuses(Guid companyId, CancellationToken ct) =>
        Set.AsNoTracking().Where(s => s.CompanyId == companyId).ToDictionaryAsync(s => s.EntryKey, s => s.Active, ct);

    public Task<CampusCatalogStatus?> Find(Guid companyId, string key, CancellationToken ct) =>
        Set.FirstOrDefaultAsync(s => s.CompanyId == companyId && s.EntryKey == key, ct);
}
