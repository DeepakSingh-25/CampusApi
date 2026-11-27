using CampusTrack.Application.Interfaces.IRepository;
using CampusTrack.Domain.Entities;
using CampusTrack.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace CampusTrack.Persistence.Repository
{
    public class CompanyRepository(ApplicationDbContext context) : Repository<Company>(context), ICompanyRepository
    {
        public Task<bool> GstinExistsAsync(string gstin, CancellationToken cancellationToken = default) =>
            Set.AsNoTracking().AnyAsync(x => x.Gstin == gstin, cancellationToken);
    }
}
