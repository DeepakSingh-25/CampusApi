using System.Globalization;
using System.Net;
using System.Text.Json.Serialization;
using FluentValidation;
using CampusTrack.Application.Common.Exceptions;
using CampusTrack.Application.Interfaces.IContext;
using CampusTrack.Application.Interfaces.IRepository;
using CampusTrack.Application.Interfaces.IService;
using CampusTrack.Domain.Common;
using CampusTrack.Domain.Constants;
using CampusTrack.Domain.Entities;
using MediatR;

namespace CampusTrack.Application.Features.Settings;

public record AttendancePreferences(string WorkingDayStart, string WorkingDayEnd, [property: JsonRequired] int GraceMinutes)
{
    public static AttendancePreferences From(Company c) => new(c.WorkingDayStart, c.WorkingDayEnd, c.GraceMinutes);
}
public record DirectoryPreferences(string DefaultView, string StudentIdPrefix, string FacultyIdPrefix, string EmployeeIdPrefix);
public record SetupEntry(string Key, string Group, string Name, bool Active = true);
public record SetupDto(AttendancePreferences Attendance, DirectoryPreferences Directory, IEnumerable<SetupEntry> Entries);

internal static class SetupCatalog
{
    public static readonly SetupEntry[] Entries = Build().ToArray();
    public static bool Academic(string group) => group is "programmes" or "classes-sections";
    private static IEnumerable<SetupEntry> Build()
    {
        (string Id, string Name)[] programmes = [("bcom","B.Com"), ("civil","B.E. Civil"), ("ece","B.E. ECE"),
            ("mech","B.E. Mech"), ("physics","B.Sc Physics"), ("cse","B.Tech CSE")];
        foreach (var (id,name) in programmes)
        {
            yield return new("programme-" + id, "programmes", name);
            foreach (var section in new[] { "A", "B" })
                yield return new($"section-{id}-{section}", "classes-sections", $"{name} · Section {section}");
        }
        foreach (var name in new[] { "General","EWS","OBC","SC","ST","International","Other" })
            yield return new("category-" + name.ToLowerInvariant(), "student-categories", name);
        foreach (var name in new[] { "Father","Mother","Brother","Sister","Grandfather","Grandmother","Uncle","Aunt","Legal guardian" })
            yield return new("relation-" + name.ToLowerInvariant().Replace(' ', '-'), "guardian-relations", name);
        foreach (var type in new[] { "A","B","AB","O" })
        {
            yield return new($"blood-{type}-positive", "blood-groups", type + "+");
            yield return new($"blood-{type}-negative", "blood-groups", type + "−");
        }
    }
}

public abstract record SetupRequest(string Module) : IRequest<ApiResponse<SetupDto>>;
public record ReadSetup(string Area) : SetupRequest(Area);
public record SaveAttendance(AttendancePreferences Values) : SetupRequest("attendance");
public record SaveDirectory(DirectoryPreferences Values) : SetupRequest("directory");
public record SetCatalogStatus(string Area, string Key, bool Active) : SetupRequest(Area);

public class AttendanceSetupValidator : AbstractValidator<SaveAttendance>
{
    public AttendanceSetupValidator()
    {
        RuleFor(r => r.Values).Must(v => Valid(v)).WithMessage("Enter a valid working day and a grace period within its duration.");
    }
    private static bool Valid(AttendancePreferences v) =>
        TimeOnly.TryParseExact(v.WorkingDayStart, "HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out var start)
        && TimeOnly.TryParseExact(v.WorkingDayEnd, "HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out var end)
        && end > start && v.GraceMinutes >= 0 && v.GraceMinutes <= (end - start).TotalMinutes;
}

public class DirectorySetupValidator : AbstractValidator<SaveDirectory>
{
    public DirectorySetupValidator()
    {
        RuleFor(x => x.Values.DefaultView).Must(v => v is "List" or "Grid").WithMessage("Select Grid or List.");
        RuleFor(x => x.Values.StudentIdPrefix).NotEmpty().MaximumLength(16);
        RuleFor(x => x.Values.FacultyIdPrefix).NotEmpty().MaximumLength(16);
        RuleFor(x => x.Values.EmployeeIdPrefix).NotEmpty().MaximumLength(16);
    }
}

public class CampusSetupHandler(ICurrentUserService current, IUserRepository users, ICampusCatalogRepository catalog, IUnitOfWork work) :
    IRequestHandler<ReadSetup, ApiResponse<SetupDto>>, IRequestHandler<SaveAttendance, ApiResponse<SetupDto>>,
    IRequestHandler<SaveDirectory, ApiResponse<SetupDto>>, IRequestHandler<SetCatalogStatus, ApiResponse<SetupDto>>
{
    public Task<ApiResponse<SetupDto>> Handle(ReadSetup r, CancellationToken ct) => Execute(r, ct);
    public Task<ApiResponse<SetupDto>> Handle(SaveAttendance r, CancellationToken ct) => Execute(r, ct);
    public Task<ApiResponse<SetupDto>> Handle(SaveDirectory r, CancellationToken ct) => Execute(r, ct);
    public Task<ApiResponse<SetupDto>> Handle(SetCatalogStatus r, CancellationToken ct) => Execute(r, ct);

    private async Task<ApiResponse<SetupDto>> Execute(SetupRequest request, CancellationToken ct)
    {
        if (request.Module is not ("attendance" or "directory"))
            return ApiResponse<SetupDto>.Fail("Unknown setup area.", HttpStatusCode.NotFound);
        if (current.UserId is not { } id)
            return ApiResponse<SetupDto>.Fail("Please sign in.", HttpStatusCode.Unauthorized);
        var read = request is ReadSetup;
        var user = read ? await users.GetWithCompanyAsync(id, ct) : await users.GetForUpdateWithCompanyAsync(id, ct);
        if (user is not { IsActive: true } || (!read && user.Role != Roles.Owner))
            return ApiResponse<SetupDto>.Fail("Access denied.", HttpStatusCode.Forbidden);
        if (user.Company is not { } company)
            return ApiResponse<SetupDto>.Fail("Your account has no linked campus.", HttpStatusCode.Conflict);

        switch (request)
        {
            case SaveAttendance attendance:
                var a = attendance.Values;
                company.WorkingDayStart = a.WorkingDayStart;
                company.WorkingDayEnd = a.WorkingDayEnd;
                company.GraceMinutes = a.GraceMinutes;
                break;
            case SaveDirectory directory:
                var d = directory.Values;
                company.DirectoryView = d.DefaultView;
                company.StudentIdPrefix = d.StudentIdPrefix.Trim();
                company.FacultyIdPrefix = d.FacultyIdPrefix.Trim();
                company.EmployeeIdPrefix = d.EmployeeIdPrefix.Trim();
                break;
            case SetCatalogStatus change:
                var entry = SetupCatalog.Entries.FirstOrDefault(e => e.Key == change.Key);
                if (entry is null || SetupCatalog.Academic(entry.Group) != (request.Module == "attendance"))
                    return ApiResponse<SetupDto>.Fail("This entry cannot be changed from this setup page.");
                var row = await catalog.Find(company.Id, entry.Key, ct);
                if (row is not null) row.Active = change.Active;
                else if (!change.Active)
                    await catalog.AddAsync(new CampusCatalogStatus { CompanyId = company.Id, EntryKey = entry.Key, Active = false }, ct);
                break;
        }
        if (!read)
        {
            try { await work.SaveChangesAsync(ct); }
            catch (DuplicateKeyException) { return ApiResponse<SetupDto>.Fail("The entry changed. Reload and try again.", HttpStatusCode.Conflict); }
        }
        var statuses = await catalog.Statuses(company.Id, ct);
        var entries = SetupCatalog.Entries.Where(e => request.Module == "directory" || SetupCatalog.Academic(e.Group))
            .Select(e => e with { Active = statuses.GetValueOrDefault(e.Key, true) }).ToArray();
        return ApiResponse<SetupDto>.Success(new(AttendancePreferences.From(company),
            new(company.DirectoryView, company.StudentIdPrefix, company.FacultyIdPrefix, company.EmployeeIdPrefix), entries));
    }
}
