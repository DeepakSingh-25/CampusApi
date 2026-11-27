using System.Net;
using FluentValidation;
using CampusTrack.Application.Features.Settings;
using CampusTrack.Application.Interfaces.IContext;
using CampusTrack.Application.Interfaces.IRepository;
using CampusTrack.Application.Interfaces.IService;
using CampusTrack.Domain.Common;
using CampusTrack.Domain.Constants;
using CampusTrack.Domain.Entities;
using MediatR;

namespace CampusTrack.Application.Features.Students;

public record StudentDto(Guid Key, string Id, Guid Revision, string Name, string Programme, int Semester,
    string Section, DateOnly Admitted, string Blood, string Residence, string Fees, string Mentor, string Status)
{
    public static StudentDto From(Student s) => new(s.Id, s.AdmissionNumber, s.Revision, s.Name, s.Programme,
        s.Semester, s.Section, s.Admitted, s.Blood, s.Residence, s.Fees, s.Mentor, s.Status);
}

public record ListStudents : IRequest<ApiResponse<List<StudentDto>>>;
public record AdmitStudent(string Suffix, string Name, string Programme, int Semester, string Section, DateOnly Admitted,
    string Blood, string Residence, string Fees, string? Mentor, string Status) : IRequest<ApiResponse<StudentDto>>;
public record StudentEdit(Guid Revision, string Name, string Residence, string Fees);
public record StudentTransition(Guid Revision, string Status);
public record EditStudent(Guid Key, StudentEdit Values) : IRequest<ApiResponse<StudentDto>>;
public record ChangeStudentStatus(Guid Key, StudentTransition Values) : IRequest<ApiResponse<StudentDto>>;

public class AdmissionValidator : AbstractValidator<AdmitStudent>
{
    public AdmissionValidator()
    {
        RuleFor(x => x.Suffix).NotEmpty().Matches("^[A-Za-z0-9][A-Za-z0-9-]{0,31}$");
        RuleFor(x => x.Name).NotEmpty().MaximumLength(150);
        RuleFor(x => x.Admitted).NotEmpty();
        RuleFor(x => x.Semester).GreaterThan(0);
        RuleFor(x => x.Residence).NotEmpty().MaximumLength(120);
        RuleFor(x => x.Mentor).MaximumLength(150);
        RuleFor(x => x.Fees).Must(ValidFees).WithMessage("Select a valid fee status.");
        RuleFor(x => x.Status).Must(v => v is "On Roll" or "Provisional").WithMessage("Select an initial student status.");
    }
    internal static bool ValidFees(string value) => value is "Paid" or "Part paid" or "Overdue";
}

public class EditStudentValidator : AbstractValidator<EditStudent>
{
    public EditStudentValidator()
    {
        RuleFor(x => x.Values.Name).NotEmpty().MaximumLength(150);
        RuleFor(x => x.Values.Residence).NotEmpty().MaximumLength(120);
        RuleFor(x => x.Values.Fees).Must(AdmissionValidator.ValidFees).WithMessage("Select a valid fee status.");
    }
}

public class StudentDirectoryHandler(ICurrentUserService current, IUserRepository users, IStudentRepository students,
    ICampusCatalogRepository catalog, IUnitOfWork work) :
    IRequestHandler<ListStudents, ApiResponse<List<StudentDto>>>, IRequestHandler<AdmitStudent, ApiResponse<StudentDto>>,
    IRequestHandler<EditStudent, ApiResponse<StudentDto>>, IRequestHandler<ChangeStudentStatus, ApiResponse<StudentDto>>
{
    private Task<User?> Member(CancellationToken ct) => current.UserId is { } id
        ? users.GetWithCompanyAsync(id, ct) : Task.FromResult<User?>(null);
    private const string NoCampus = "An active account linked to a campus is required.";

    public async Task<ApiResponse<List<StudentDto>>> Handle(ListStudents request, CancellationToken ct)
    {
        if (await Member(ct) is not { IsActive:true, Company: { } c })
            return ApiResponse<List<StudentDto>>.Fail(NoCampus, HttpStatusCode.Forbidden);
        return ApiResponse<List<StudentDto>>.Success((await students.List(c.Id, ct)).Select(StudentDto.From).ToList());
    }

    public async Task<ApiResponse<StudentDto>> Handle(AdmitStudent r, CancellationToken ct)
    {
        if (await Member(ct) is not { IsActive:true, Role: Roles.Owner, Company: { } c })
            return ApiResponse<StudentDto>.Fail(NoCampus, HttpStatusCode.Forbidden);
        var overrides = await catalog.Statuses(c.Id, ct);
        bool Enabled(string group, string name) => SetupCatalog.Entries.Any(e =>
            e.Group == group && e.Name == name && overrides.GetValueOrDefault(e.Key, true));
        if (!Enabled("programmes",r.Programme) || !Enabled("classes-sections",$"{r.Programme} · Section {r.Section}")
            || (!string.IsNullOrEmpty(r.Blood) && !Enabled("blood-groups",r.Blood)))
            return ApiResponse<StudentDto>.Fail("Select an active programme, section and, if provided, blood group.");
        var number = c.StudentIdPrefix + "-" + r.Suffix.ToUpperInvariant();
        if (await students.NumberExists(c.Id, number, ct))
            return ApiResponse<StudentDto>.Fail("Admission number already exists in this campus.", HttpStatusCode.Conflict);
        var s = new Student { CompanyId=c.Id, AdmissionNumber=number, Name=r.Name.Trim(), Programme=r.Programme,
            Semester=r.Semester, Section=r.Section, Admitted=r.Admitted, Blood=r.Blood ?? "", Residence=r.Residence.Trim(),
            Fees=r.Fees, Mentor=r.Mentor?.Trim() ?? "", Status=r.Status };
        await students.AddAsync(s, ct);
        await work.SaveChangesAsync(ct);
        return ApiResponse<StudentDto>.Success(StudentDto.From(s), code:HttpStatusCode.Created);
    }

    public Task<ApiResponse<StudentDto>> Handle(EditStudent r, CancellationToken ct) =>
        Update(r.Key, r.Values.Revision, r.Values, null, ct);
    public Task<ApiResponse<StudentDto>> Handle(ChangeStudentStatus r, CancellationToken ct) =>
        Update(r.Key, r.Values.Revision, null, r.Values.Status, ct);

    private async Task<ApiResponse<StudentDto>> Update(Guid key, Guid revision, StudentEdit? edit, string? status, CancellationToken ct)
    {
        if (await Member(ct) is not { IsActive:true, Role: Roles.Owner, Company: { } c })
            return ApiResponse<StudentDto>.Fail(NoCampus, HttpStatusCode.Forbidden);
        var s = await students.Find(c.Id, key, ct);
        if (s is null) return ApiResponse<StudentDto>.Fail("Student not found.", HttpStatusCode.NotFound);
        if (s.Revision != revision) return ApiResponse<StudentDto>.Fail("Student changed. Reload before saving.", HttpStatusCode.Conflict);
        if (edit is not null)
        {
            s.Name=edit.Name.Trim(); s.Residence=edit.Residence.Trim(); s.Fees=edit.Fees;
        }
        else
        {
            var allowed = status switch {
                "On Long Leave" => s.Status == "On Roll",
                "Passed Out" => s.Status is not ("Passed Out" or "TC Issued"),
                "TC Issued" => s.Status != "TC Issued",
                _ => false
            };
            if (!allowed) return ApiResponse<StudentDto>.Fail("This status change is unavailable.", HttpStatusCode.Conflict);
            s.Status=status!;
        }
        s.Revision=Guid.NewGuid();
        await work.SaveChangesAsync(ct);
        return ApiResponse<StudentDto>.Success(StudentDto.From(s));
    }
}
