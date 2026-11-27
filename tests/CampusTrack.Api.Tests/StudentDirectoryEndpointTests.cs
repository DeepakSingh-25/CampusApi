using System.Net;
using System.Net.Http.Json;
using CampusTrack.Api.Tests.Support;
using CampusTrack.Application.Features.Students;
using CampusTrack.Application.Features.Settings;
using CampusTrack.Domain.Common;
using CampusTrack.Domain.Constants;

namespace CampusTrack.Api.Tests;

[Collection(EndpointCollection.Name)]
public class StudentDirectoryEndpointTests
{
    const string Url="/api/students";
    static readonly AdmitStudent Admission = new("001","Test Student","B.Tech CSE",1,"A",new(2026,7,1),
        "A+","Day Scholar","Paid","Mentor","On Roll");

    static async Task<HttpClient> Login(ApiFactory factory, int n, string role=Roles.Owner)
    {
        var user=await UserSeeder.SeedAsync(factory,n,u=>u.Role=role);
        var client=factory.CreateApiClient();
        (await client.PostAsJsonAsync("/api/auth/login",new {userId=user.Email,password=UserSeeder.Password})).EnsureSuccessStatusCode();
        return client;
    }
    static async Task<StudentDto> Student(HttpResponseMessage response)
    {
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<ApiResponse<StudentDto>>())!.Response!;
    }
    static async Task<List<StudentDto>> List(HttpClient client) =>
        (await client.GetFromJsonAsync<ApiResponse<List<StudentDto>>>(Url))!.Response!;

    [Fact]
    public async Task AdmissionEditAndStatusSurviveReloadAndRejectStaleChanges()
    {
        using var factory=new ApiFactory();
        using var client=await Login(factory,921);
        (await client.PutAsJsonAsync("/api/setup/directory",new DirectoryPreferences("Grid","NLC","FAC","EMP"))).EnsureSuccessStatusCode();
        var s=await Student(await client.PostAsJsonAsync(Url,Admission));
        Assert.Equal("NLC-001",s.Id);
        Assert.Equal(HttpStatusCode.Conflict,(await client.PostAsJsonAsync(Url,Admission)).StatusCode);
        var path=$"{Url}/{s.Key}";
        var updated=await Student(await client.PutAsJsonAsync(path,new StudentEdit(s.Revision,"New name","North Hostel","Part paid")));
        Assert.Equal(updated,Assert.Single(await List(client)));
        Assert.Equal(HttpStatusCode.Conflict,(await client.PutAsJsonAsync(path+"/status",new StudentTransition(s.Revision,"TC Issued"))).StatusCode);
        foreach(var status in new[]{"On Long Leave","Passed Out","TC Issued"})
            updated=await Student(await client.PutAsJsonAsync(path+"/status",new StudentTransition(updated.Revision,status)));
        Assert.Equal("TC Issued",Assert.Single(await List(client)).Status);
        Assert.Equal(HttpStatusCode.Conflict,(await client.PutAsJsonAsync(path+"/status",new StudentTransition(updated.Revision,"On Long Leave"))).StatusCode);
    }

    [Fact]
    public async Task RejectsInactiveAdmissionOptionsAndEnforcesCampusAndRole()
    {
        using var factory=new ApiFactory();
        using var admin=await Login(factory,922);
        var s=await Student(await admin.PostAsJsonAsync(Url,Admission));
        (await admin.PutAsJsonAsync("/api/setup/attendance/catalog/programme-cse",new {active=false})).EnsureSuccessStatusCode();
        Assert.Equal(HttpStatusCode.BadRequest,(await admin.PostAsJsonAsync(Url,Admission with {Suffix="002"})).StatusCode);
        Assert.Equal(s,Assert.Single(await List(admin)));
        using var other=await Login(factory,923);
        Assert.Empty(await List(other));
        Assert.Equal(HttpStatusCode.NotFound,(await other.PutAsJsonAsync($"{Url}/{s.Key}",new StudentEdit(s.Revision,"Wrong","Day Scholar","Paid"))).StatusCode);
        await Student(await other.PostAsJsonAsync(Url,Admission));
        using var reader=await Login(factory,924,Roles.Accountant);
        Assert.Empty(await List(reader));
        Assert.Equal(HttpStatusCode.Forbidden,(await reader.PostAsJsonAsync(Url,Admission)).StatusCode);
        using var anonymous=factory.CreateApiClient();
        Assert.Equal(HttpStatusCode.Unauthorized,(await anonymous.GetAsync(Url)).StatusCode);
    }
}
