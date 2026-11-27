using System.Net;
using System.Text.RegularExpressions;
using CampusTrack.Application.Interfaces.IRepository;
using CampusTrack.Application.Interfaces.IService;
using CampusTrack.Domain.Common;
using CampusTrack.Domain.Constants;
using MediatR;

namespace CampusTrack.Application.Features.Attendance;

public record CodeDto(string Code,string Meaning,decimal Credit,string Category);
public record RegisterStudent(Guid Key,string Id,string Name,string Programme,string Section,int Semester,DateOnly Admitted);
public record DailyMark(Guid StudentId,DateOnly Day,string Code);
public record RegisterDto(DateOnly Month,DateOnly Today,Guid? Revision,bool Locked,List<CodeDto> Codes,
    List<RegisterStudent> Students,List<DailyMark> Marks);
public record GetCodes : IRequest<ApiResponse<List<CodeDto>>>;
public record DailyCodeCount(string Code,string Meaning,int Count);
public record AttendanceTodayDto(DateOnly Day,int Marked,int Absent,decimal? Percentage,List<DailyCodeCount> Breakdown);
public record GetAttendanceToday : IRequest<ApiResponse<AttendanceTodayDto>>;
public record AddCode(CodeDto Value) : IRequest<ApiResponse<CodeDto>>;
public record GetRegister(DateOnly Month) : IRequest<ApiResponse<RegisterDto>>;
public record MarkDay(Guid StudentId,DateOnly Day,string Code,Guid? Revision) : IRequest<ApiResponse<Guid>>;
public record LockRegister(DateOnly Month,Guid? Revision) : IRequest<ApiResponse<Guid>>;

public interface IStudentRegisterStore
{
    Task<AttendanceTodayDto> Summary(Guid company,DateOnly day,CancellationToken ct);
    Task<List<CodeDto>> Codes(Guid company,CancellationToken ct);
    Task<ApiResponse<CodeDto>> Add(Guid company,CodeDto code,CancellationToken ct);
    Task<RegisterDto> Read(Guid company,DateOnly month,DateOnly today,CancellationToken ct);
    Task<ApiResponse<Guid>> Write(Guid company,DateOnly month,Guid? revision,MarkDay? mark,Guid actor,CancellationToken ct);
}

public class StudentRegisterHandler(ICurrentUserService current,IUserRepository users,IStudentRegisterStore store,TimeProvider clock) :
    IRequestHandler<GetAttendanceToday,ApiResponse<AttendanceTodayDto>>,
    IRequestHandler<GetCodes,ApiResponse<List<CodeDto>>>, IRequestHandler<AddCode,ApiResponse<CodeDto>>,
    IRequestHandler<GetRegister,ApiResponse<RegisterDto>>, IRequestHandler<MarkDay,ApiResponse<Guid>>, IRequestHandler<LockRegister,ApiResponse<Guid>>
{
    private DateOnly Today => DateOnly.FromDateTime(clock.GetUtcNow().ToOffset(TimeSpan.FromMinutes(330)).DateTime);
    private async Task<Guid?> Company(bool write,CancellationToken ct)
    {
        if(current.UserId is not { } id) return null;
        var member=await users.GetWithCompanyAsync(id,ct);
        return member is {IsActive:true,Company:not null} && (!write || member.Role==Roles.Owner) ? member.Company.Id : null;
    }
    private static ApiResponse<T> Denied<T>() => ApiResponse<T>.Fail("Access to this campus is unavailable.",HttpStatusCode.Forbidden);
    public async Task<ApiResponse<AttendanceTodayDto>> Handle(GetAttendanceToday request,CancellationToken ct) =>
        await Company(false,ct) is { } c
            ? ApiResponse<AttendanceTodayDto>.Success(await store.Summary(c,Today,ct))
            : Denied<AttendanceTodayDto>();
    public async Task<ApiResponse<List<CodeDto>>> Handle(GetCodes r,CancellationToken ct) =>
        await Company(false,ct) is { } c ? ApiResponse<List<CodeDto>>.Success(await store.Codes(c,ct)) : Denied<List<CodeDto>>();
    public async Task<ApiResponse<CodeDto>> Handle(AddCode r,CancellationToken ct)
    {
        if(await Company(true,ct) is not { } c) return Denied<CodeDto>();
        var v=r.Value;
        var code=(v.Code??"").Trim().ToUpperInvariant();
        if(!Regex.IsMatch(code,"^[A-Z][A-Z0-9]{0,11}$") || string.IsNullOrWhiteSpace(v.Meaning) || v.Meaning.Trim().Length>100)
            return ApiResponse<CodeDto>.Fail("Enter a code of up to 12 letters or digits starting with a letter, and a meaning of up to 100 characters.");
        if(v.Category is not ("Working" or "Absence" or "Leave" or "Non-working") || v.Credit is <0 or >1 ||
            decimal.Round(v.Credit,2)!=v.Credit || (v.Category!="Working" && v.Credit!=0))
            return ApiResponse<CodeDto>.Fail("Working credits must be between 0 and 1 with up to two decimals. Other categories use zero.");
        return await store.Add(c,v with {Code=code,Meaning=v.Meaning.Trim()},ct);
    }
    public async Task<ApiResponse<RegisterDto>> Handle(GetRegister r,CancellationToken ct)
    {
        if(await Company(false,ct) is not { } c) return Denied<RegisterDto>();
        var today=Today;
        if(r.Month.Day!=1 || r.Month>today) return ApiResponse<RegisterDto>.Fail("Select a current or previous month.");
        return ApiResponse<RegisterDto>.Success(await store.Read(c,r.Month,today,ct));
    }
    public async Task<ApiResponse<Guid>> Handle(MarkDay r,CancellationToken ct)
    {
        if(await Company(true,ct) is not { } c) return Denied<Guid>();
        if(r.Day>Today || string.IsNullOrWhiteSpace(r.Code)) return ApiResponse<Guid>.Fail("Select a valid day and attendance code.");
        return await store.Write(c,new(r.Day.Year,r.Day.Month,1),r.Revision,r,current.UserId!.Value,ct);
    }
    public async Task<ApiResponse<Guid>> Handle(LockRegister r,CancellationToken ct)
    {
        if(await Company(true,ct) is not { } c) return Denied<Guid>();
        var today=Today;
        if(r.Month.Day!=1 || r.Month>=new DateOnly(today.Year,today.Month,1))
            return ApiResponse<Guid>.Fail("Only completed months can be locked.");
        return await store.Write(c,r.Month,r.Revision,null,current.UserId!.Value,ct);
    }
}
