using System.Net;
using CampusTrack.Application.Common.Exceptions;
using CampusTrack.Application.Features.Attendance;
using CampusTrack.Domain.Common;
using CampusTrack.Domain.Entities;
using CampusTrack.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace CampusTrack.Persistence.Repository;

public class StudentRegisterStore(ApplicationDbContext db,TimeProvider clock) : IStudentRegisterStore
{
    private IQueryable<AttendanceCode> Visible(Guid company) => db.Set<AttendanceCode>().Where(x=>x.CompanyId==null || x.CompanyId==company);
    public async Task<AttendanceTodayDto> Summary(Guid company,DateOnly day,CancellationToken ct)
    {
        var counts = await (from mark in db.Set<AttendanceMark>()
            join student in db.Set<Student>() on mark.StudentId equals student.Id
            join code in Visible(company) on mark.CodeId equals code.Id
            where mark.Day == day && student.CompanyId == company && student.Admitted <= day
            group mark by new { code.Code, code.Meaning, code.Category, code.Credit } into bucket
            orderby bucket.Key.Code
            select new { bucket.Key.Code, bucket.Key.Meaning, bucket.Key.Category, bucket.Key.Credit, Count = bucket.Count() })
            .ToListAsync(ct);
        var eligible = counts.Where(c => c.Category != "Non-working").Sum(c => c.Count);
        var credit = counts.Sum(c => c.Credit * c.Count);
        decimal? percentage = eligible == 0 ? null : Math.Round(100 * credit / eligible,1,MidpointRounding.AwayFromZero);
        return new(day, counts.Sum(c => c.Count), counts.Where(c => c.Category == "Absence").Sum(c => c.Count),
            percentage, counts.Select(c => new DailyCodeCount(c.Code,c.Meaning,c.Count)).ToList());
    }
    public Task<List<CodeDto>> Codes(Guid company,CancellationToken ct) => Visible(company).OrderBy(x=>x.Code)
        .Select(x=>new CodeDto(x.Code,x.Meaning,x.Credit,x.Category)).ToListAsync(ct);
    public async Task<ApiResponse<CodeDto>> Add(Guid company,CodeDto code,CancellationToken ct)
    {
        if(await Visible(company).AnyAsync(x=>x.Code==code.Code,ct))
            return ApiResponse<CodeDto>.Fail("This code already exists.",HttpStatusCode.Conflict);
        db.Add(new AttendanceCode {CompanyId=company,Code=code.Code,Meaning=code.Meaning,Credit=code.Credit,Category=code.Category});
        await db.SaveChangesAsync(ct);
        return ApiResponse<CodeDto>.Success(code,code:HttpStatusCode.Created);
    }
    public async Task<RegisterDto> Read(Guid company,DateOnly month,DateOnly today,CancellationToken ct)
    {
        var end=month.AddMonths(1);
        var state=await db.Set<AttendanceMonth>().AsNoTracking().SingleOrDefaultAsync(x=>x.CompanyId==company && x.Month==month,ct);
        var roster=db.Set<Student>().Where(s=>s.CompanyId==company && s.Admitted<end);
        var students=await roster.OrderBy(s=>s.Name).ThenBy(s=>s.AdmissionNumber)
            .Select(s=>new RegisterStudent(s.Id,s.AdmissionNumber,s.Name,s.Programme,s.Section,s.Semester,s.Admitted)).ToListAsync(ct);
        var marks=await (from m in db.Set<AttendanceMark>() join s in roster on m.StudentId equals s.Id
            join code in Visible(company) on m.CodeId equals code.Id where m.Day>=month && m.Day<end
            select new DailyMark(s.Id,m.Day,code.Code)).ToListAsync(ct);
        return new(month,today,state?.Revision,state?.Locked??false,await Codes(company,ct),students,marks);
    }
    public async Task<ApiResponse<Guid>> Write(Guid company,DateOnly month,Guid? revision,MarkDay? mark,Guid actor,CancellationToken ct)
    {
        var state=await db.Set<AttendanceMonth>().SingleOrDefaultAsync(x=>x.CompanyId==company && x.Month==month,ct);
        const string changed="This register changed. Reload the month before saving.";
        if(state?.Locked==true) return ApiResponse<Guid>.Fail("This month is locked.",HttpStatusCode.Conflict);
        if(state?.Revision!=revision) return ApiResponse<Guid>.Fail(changed,HttpStatusCode.Conflict);
        if(mark is not null)
        {
            var student=await db.Set<Student>().Where(s=>s.Id==mark.StudentId && s.CompanyId==company)
                .Select(s=>new {s.Admitted}).SingleOrDefaultAsync(ct);
            if(student is null) return ApiResponse<Guid>.Fail("Student not found.",HttpStatusCode.NotFound);
            if(mark.Day<student.Admitted) return ApiResponse<Guid>.Fail("Attendance cannot precede admission.");
            var code=await Visible(company).SingleOrDefaultAsync(x=>x.Code==mark.Code,ct);
            if(code is null) return ApiResponse<Guid>.Fail("Select a code from this campus.");
            var entry=await db.Set<AttendanceMark>().FindAsync([mark.StudentId,mark.Day],ct);
            if(entry is null){entry=new AttendanceMark {StudentId=mark.StudentId,Day=mark.Day};db.Add(entry);}
            entry.CodeId=code.Id;
            entry.RecordedBy=actor;
            entry.RecordedOn=clock.GetUtcNow().UtcDateTime;
        }
        if(state is null){state=new AttendanceMonth {CompanyId=company,Month=month};db.Add(state);}
        state.Locked=mark is null;
        state.Revision=Guid.NewGuid();
        // The revision, optional mark and lock commit in the same EF transaction.
        try {await db.SaveChangesAsync(ct);}
        catch(DuplicateKeyException){return ApiResponse<Guid>.Fail(changed,HttpStatusCode.Conflict);}
        return ApiResponse<Guid>.Success(state.Revision);
    }
}
