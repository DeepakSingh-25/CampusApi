using CampusTrack.Domain.Entities;

namespace CampusTrack.Application.Interfaces.IRepository;

public interface IStudentRepository : IRepository<Student>
{
    Task<List<Student>> List(Guid company, CancellationToken ct);
    Task<Student?> Find(Guid company, Guid key, CancellationToken ct);
    Task<bool> NumberExists(Guid company, string number, CancellationToken ct);
}
