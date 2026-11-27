using CampusTrack.Domain.Entities;

namespace CampusTrack.Application.Interfaces.IRepository
{
    public interface ICompanyRepository : IRepository<Company>
    {
        Task<bool> GstinExistsAsync(string gstin, CancellationToken cancellationToken = default);
    }
}
