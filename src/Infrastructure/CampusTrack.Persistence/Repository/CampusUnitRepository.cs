using CampusTrack.Application.Interfaces.IRepository;
using CampusTrack.Domain.Entities;
using CampusTrack.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace CampusTrack.Persistence.Repository;

public class CampusUnitRepository(ApplicationDbContext context) : Repository<CampusUnit>(context), ICampusUnitRepository
{
    public Task<List<CampusUnit>> ListAsync(Guid companyId, CancellationToken ct) =>
        Set.AsNoTracking().Where(x => x.CompanyId == companyId).OrderBy(x => x.Name).ThenBy(x => x.Id).ToListAsync(ct);

    public Task<CampusUnit?> FindAsync(Guid companyId, Guid id, CancellationToken ct) =>
        Set.FirstOrDefaultAsync(x => x.CompanyId == companyId && x.Id == id, ct);

    public Task<bool> KeyExistsAsync(Guid companyId, Guid? parentId, string key, Guid? except, CancellationToken ct) =>
        Set.AnyAsync(x => x.CompanyId == companyId && x.ParentId == parentId && x.UniqueKey == key && x.Id != except, ct);
}
