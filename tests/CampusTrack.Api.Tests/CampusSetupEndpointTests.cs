using System.Net;
using System.Net.Http.Json;
using CampusTrack.Api.Tests.Support;
using CampusTrack.Application.Features.Auth;
using CampusTrack.Application.Features.Settings;
using CampusTrack.Domain.Common;
using CampusTrack.Domain.Constants;

namespace CampusTrack.Api.Tests;

[Collection(EndpointCollection.Name)]
public class CampusSetupEndpointTests
{
    const string Attendance = "/api/setup/attendance";
    const string Directory = "/api/setup/directory";

    private static async Task<HttpClient> Login(ApiFactory factory, int n, string role = Roles.Owner)
    {
        var user = await UserSeeder.SeedAsync(factory, n, u => u.Role = role);
        var client = factory.CreateApiClient();
        (await client.PostAsJsonAsync("/api/auth/login", new {userId=user.Email, password=UserSeeder.Password})).EnsureSuccessStatusCode();
        return client;
    }

    private static async Task<SetupDto> Read(HttpClient client, string path) =>
        (await client.GetFromJsonAsync<ApiResponse<SetupDto>>(path))!.Response!;

    [Fact]
    public async Task AttendanceEditsPersistAcrossPagesAndAreScopedToCompany()
    {
        using var factory = new ApiFactory();
        using var client = await Login(factory, 911);
        var initial = await Read(client, Attendance);
        Assert.Equal(new AttendancePreferences("09:00","15:45",10), initial.Attendance);
        Assert.Equal(18, initial.Entries.Count());
        var day = new AttendancePreferences("08:30","16:00",0);
        (await client.PutAsJsonAsync(Attendance, day)).EnsureSuccessStatusCode();
        Assert.Equal(HttpStatusCode.BadRequest, (await client.PutAsJsonAsync(Attendance, day with {WorkingDayEnd="08:10"})).StatusCode);
        var key = initial.Entries.First().Key;
        (await client.PutAsJsonAsync($"{Attendance}/catalog/{key}", new {active=false})).EnsureSuccessStatusCode();
        var shared = await Read(client, Directory);
        Assert.Equal(day, shared.Attendance);
        Assert.False(shared.Entries.Single(e => e.Key == key).Active);
        Assert.Equal(HttpStatusCode.BadRequest, (await client.PutAsJsonAsync($"{Directory}/catalog/{key}", new {active=true})).StatusCode);
        using var other = await Login(factory, 912);
        var isolated = await Read(other, Attendance);
        Assert.True(isolated.Entries.Single(e => e.Key == key).Active);
        Assert.Equal(initial.Attendance, isolated.Attendance);
    }

    [Fact]
    public async Task DirectoryPreferencesAndStatusesPersistAndUpdateSessionDefaults()
    {
        using var factory = new ApiFactory();
        using var client = await Login(factory, 913);
        var prefs = new DirectoryPreferences("List","ST","FC","EM");
        (await client.PutAsJsonAsync(Directory, prefs)).EnsureSuccessStatusCode();
        Assert.Equal(HttpStatusCode.BadRequest, (await client.PutAsJsonAsync(Directory, prefs with {StudentIdPrefix="  "})).StatusCode);
        const string key = "blood-A-negative";
        (await client.PutAsJsonAsync($"{Directory}/catalog/{key}", new {active=false})).EnsureSuccessStatusCode();
        var saved = await Read(client, Directory);
        Assert.Equal(prefs, saved.Directory);
        Assert.False(saved.Entries.Single(e => e.Key == key).Active);
        (await client.PutAsJsonAsync($"{Directory}/catalog/{key}", new {active=true})).EnsureSuccessStatusCode();
        Assert.True((await Read(client, Directory)).Entries.Single(e => e.Key == key).Active);
        var me = (await client.GetFromJsonAsync<ApiResponse<MeDto>>("/api/auth/me"))!.Response!;
        Assert.Equal("List", me.DirectoryView);
        Assert.Equal(saved.Attendance, me.Attendance);
    }

    [Fact]
    public async Task ActiveMemberCanReadButOnlyAdminCanWrite()
    {
        using var factory = new ApiFactory();
        using var anonymous = factory.CreateApiClient();
        Assert.Equal(HttpStatusCode.Unauthorized, (await anonymous.GetAsync(Directory)).StatusCode);
        using var member = await Login(factory, 914, Roles.Accountant);
        var setup = await Read(member, Directory);
        Assert.Equal(HttpStatusCode.Forbidden, (await member.PutAsJsonAsync(Directory, setup.Directory)).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await member.PutAsJsonAsync(Attendance, setup.Attendance)).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await member.PutAsJsonAsync($"{Directory}/catalog/category-ews", new {active=false})).StatusCode);
    }
}
