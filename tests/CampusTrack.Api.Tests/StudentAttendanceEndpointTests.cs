using System.Net;
using System.Net.Http.Json;
using CampusTrack.Api.Tests.Support;
using CampusTrack.Application.Features.Attendance;
using CampusTrack.Application.Features.Students;
using CampusTrack.Domain.Common;
using CampusTrack.Domain.Constants;

namespace CampusTrack.Api.Tests;

[Collection(EndpointCollection.Name)]
public class StudentAttendanceEndpointTests
{
    const string Url="/api/attendance/students", Codes="/api/attendance/codes";
    static readonly DateOnly Month=new(2024,2,1), Day=new(2024,2,29);
    static async Task<HttpClient> Login(ApiFactory factory,int n,string role=Roles.Owner)
    {
        var user=await UserSeeder.SeedAsync(factory,n,u=>u.Role=role);
        var client=factory.CreateApiClient();
        (await client.PostAsJsonAsync("/api/auth/login",new {userId=user.Email,password=UserSeeder.Password})).EnsureSuccessStatusCode();
        return client;
    }
    static async Task<StudentDto> Student(HttpClient client) =>
        await Body<StudentDto>(await client.PostAsJsonAsync("/api/students",
            new AdmitStudent("001","Student","B.Com",1,"A",Month.AddDays(2),"","Day Scholar","Paid","","On Roll")));
    static async Task<T> Body<T>(HttpResponseMessage response)
    {
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<ApiResponse<T>>())!.Response!;
    }
    static Task<HttpResponseMessage> Register(HttpClient c)=>c.GetAsync(Url+"?month=2024-02-01");

    [Fact]
    public async Task DashboardCountsOnlyTodaysCampusMarksAndUsesCorrectedCredits()
    {
        const string summaryUrl="/api/attendance/today";
        using var factory=new ApiFactory();
        using var client=await Login(factory,935);
        using var other=await Login(factory,936,Roles.Accountant);
        using var anonymous=factory.CreateApiClient();
        Assert.Equal(HttpStatusCode.Unauthorized,(await anonymous.GetAsync(summaryUrl)).StatusCode);
        async Task<AttendanceTodayDto> Read() => await Body<AttendanceTodayDto>(await client.GetAsync(summaryUrl));
        var initial=await Read();
        Assert.Equal(DateOnly.FromDateTime(DateTimeOffset.UtcNow.ToOffset(TimeSpan.FromMinutes(330)).DateTime),initial.Day);
        Assert.Null(initial.Percentage);
        Assert.Empty(initial.Breakdown);
        var first=await Student(client);
        var second=await Body<StudentDto>(await client.PostAsJsonAsync("/api/students",
            new AdmitStudent("002","Second Student","B.Com",1,"A",Month,"","Day Scholar","Paid","","On Roll")));
        var yesterday=initial.Day.AddDays(-1);
        var priorRevision=await Body<Guid>(await client.PutAsJsonAsync(Url+"/mark",new MarkDay(first.Key,yesterday,"AB",null)));
        Assert.Equal(0,(await Read()).Marked);
        var mark=new MarkDay(first.Key,initial.Day,"WO",yesterday.Month==initial.Day.Month ? priorRevision : null);
        var revision=await Body<Guid>(await client.PutAsJsonAsync(Url+"/mark",mark));
        var holiday=await Read();
        Assert.Equal(1,holiday.Marked);
        Assert.Null(holiday.Percentage);
        revision=await Body<Guid>(await client.PutAsJsonAsync(Url+"/mark",new MarkDay(second.Key,initial.Day,"HD",revision)));
        Assert.Equal(50m,(await Read()).Percentage);
        revision=await Body<Guid>(await client.PutAsJsonAsync(Url+"/mark",mark with {Code="AB",Revision=revision}));
        var summary=await Read();
        Assert.Equal(25m,summary.Percentage);
        Assert.Equal(1,summary.Absent);
        Assert.Equal(2,summary.Marked);
        Assert.Equal(new[]{"AB","HD"},summary.Breakdown.Select(x=>x.Code));
        await Body<CodeDto>(await client.PostAsJsonAsync(Codes,new CodeDto("LAB","Lab session",1,"Working")));
        await Body<Guid>(await client.PutAsJsonAsync(Url+"/mark",mark with {Code="LAB",Revision=revision}));
        var corrected=await Read();
        Assert.Equal(75m,corrected.Percentage);
        Assert.Equal(0,corrected.Absent);
        Assert.Contains(corrected.Breakdown,x=>x.Code=="LAB" && x.Count==1);
        Assert.Equal(0,(await Body<AttendanceTodayDto>(await other.GetAsync(summaryUrl))).Marked);
    }

    [Fact]
    public async Task RegisterUsesSavedMarksAndPreventsStaleEditsAndWritesAfterLock()
    {
        using var factory=new ApiFactory();
        using var c=await Login(factory,931);
        var student=await Student(c);
        var initial=await Body<RegisterDto>(await Register(c));
        Assert.Empty(initial.Marks);
        Assert.Equal(student.Key,Assert.Single(initial.Students).Key);
        Assert.Equal(.5m,initial.Codes.Single(x=>x.Code=="HD").Credit);
        var first=new MarkDay(student.Key,Day,"PR",null);
        var revision=await Body<Guid>(await c.PutAsJsonAsync(Url+"/mark",first));
        Assert.Equal(HttpStatusCode.Conflict,(await c.PutAsJsonAsync(Url+"/mark",first)).StatusCode);
        var updated=await Body<Guid>(await c.PutAsJsonAsync(Url+"/mark",first with {Code="HD",Revision=revision}));
        var register=await Body<RegisterDto>(await Register(c));
        Assert.Equal("HD",Assert.Single(register.Marks).Code);
        Assert.Equal(updated,register.Revision);
        Assert.Equal(HttpStatusCode.Conflict,(await c.PutAsJsonAsync(Url+"/lock",new LockRegister(Month,revision))).StatusCode);
        var locked=await Body<Guid>(await c.PutAsJsonAsync(Url+"/lock",new LockRegister(Month,updated)));
        Assert.True((await Body<RegisterDto>(await Register(c))).Locked);
        Assert.Equal(HttpStatusCode.Conflict,(await c.PutAsJsonAsync(Url+"/mark",first with {Revision=locked})).StatusCode);
    }

    [Fact]
    public async Task CustomCodesAndStudentsAreIsolatedAndDatesAndRolesAreChecked()
    {
        using var factory=new ApiFactory();
        using var owner=await Login(factory,932);
        using var other=await Login(factory,933);
        using var member=await Login(factory,934,Roles.Accountant);
        var student=await Student(owner);
        var custom=new CodeDto("EX","Exam duty",1,"Working");
        await Body<CodeDto>(await owner.PostAsJsonAsync(Codes,custom));
        Assert.Equal(HttpStatusCode.Conflict,(await owner.PostAsJsonAsync(Codes,custom)).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest,(await owner.PostAsJsonAsync(Codes,custom with {Code="BAD",Credit=2})).StatusCode);
        var mark=new MarkDay(student.Key,Day,"EX",null);
        Assert.Empty((await Body<RegisterDto>(await Register(other))).Students);
        Assert.DoesNotContain(await Body<List<CodeDto>>(await other.GetAsync(Codes)),x=>x.Code=="EX");
        Assert.Equal(HttpStatusCode.NotFound,(await other.PutAsJsonAsync(Url+"/mark",mark)).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest,(await owner.PutAsJsonAsync(Url+"/mark",mark with {Day=Month})).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest,(await owner.PutAsJsonAsync(Url+"/mark",mark with {Day=new(2099,1,1)})).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest,(await owner.PutAsJsonAsync(Url+"/lock",new LockRegister(new(2099,1,1),null))).StatusCode);
        await Body<Guid>(await owner.PutAsJsonAsync(Url+"/mark",mark));
        Assert.Equal("EX",Assert.Single((await Body<RegisterDto>(await Register(owner))).Marks).Code);
        Assert.Equal(HttpStatusCode.Forbidden,(await member.PostAsJsonAsync(Codes,custom)).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden,(await member.PutAsJsonAsync(Url+"/mark",mark)).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden,(await member.PutAsJsonAsync(Url+"/lock",new LockRegister(Month,null))).StatusCode);
        await Body<RegisterDto>(await Register(member));
        using var anonymous=factory.CreateApiClient();
        Assert.Equal(HttpStatusCode.Unauthorized,(await Register(anonymous)).StatusCode);
    }
}
