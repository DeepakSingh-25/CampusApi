using CampusTrack.Application.Interfaces.IRepository;
using CampusTrack.Domain.Entities;
using CampusTrack.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace CampusTrack.Persistence.Repository;

public class StudentRepository(ApplicationDbContext context) : Repository<Student>(context), IStudentRepository
{
    public Task<List<Student>> List(Guid company, CancellationToken ct) => Set.AsNoTracking()
        .Where(s => s.CompanyId == company).OrderBy(s => s.Name).ThenBy(s => s.AdmissionNumber).ToListAsync(ct);
    public Task<Student?> Find(Guid company, Guid key, CancellationToken ct) =>
        Set.FirstOrDefaultAsync(s => s.CompanyId == company && s.Id == key, ct);
    public Task<bool> NumberExists(Guid company, string number, CancellationToken ct) =>
        Set.AnyAsync(s => s.CompanyId == company && s.AdmissionNumber == number, ct);
}
