using System.Net;
using System.Net.Http.Json;
using CampusTrack.Api.Tests.Support;
using CampusTrack.Application.Features.Settings;
using CampusTrack.Domain.Common;
using CampusTrack.Domain.Constants;

namespace CampusTrack.Api.Tests;

[Collection(EndpointCollection.Name)]
public class CampusProfileEndpointTests
{
    private const string Url = "/api/settings/campus-profile";
    private static readonly UpdateCampusProfile Changes = new("West Campus", "West University",
        "office@example.test", "+91-291-2577530, 2577526", "July", "INR", "West Campus Road");

    private static async Task<HttpClient> Login(ApiFactory factory, string email)
    {
        var client = factory.CreateApiClient();
        var response = await client.PostAsJsonAsync("/api/auth/login",
            new { userId = email, password = UserSeeder.Password, rememberMe = false });
        response.EnsureSuccessStatusCode();
        return client;
    }

    private static async Task<CampusProfileDto> Read(HttpClient client) =>
        (await client.GetFromJsonAsync<ApiResponse<CampusProfileDto>>(Url))!.Response!;

    [Fact]
    public async Task AdminSavesLinkedCampusAndAnotherCampusKeepsItsOwnProfile()
    {
        using var factory = new ApiFactory();
        var admin = await UserSeeder.SeedAsync(factory, 801);
        var other = await UserSeeder.SeedAsync(factory, 802, tradeName: "North Campus");
        using var first = await Login(factory, admin.Email);
        var original = await Read(first);
        Assert.Equal("April", original.FinancialYearStart);
        (await first.PutAsJsonAsync(Url, Changes)).EnsureSuccessStatusCode();
        using var fresh = await Login(factory, admin.Email);
        var saved = await Read(fresh);
        Assert.Equal(new CampusProfileDto(Changes.CampusName, Changes.LegalName, original.Gstin, original.Pan,
            Changes.Email, Changes.Phone, Changes.FinancialYearStart, Changes.DefaultCurrency, Changes.RegisteredAddress), saved);
        var invalid = await fresh.PutAsJsonAsync(Url, Changes with { Email = "invalid" });
        Assert.Equal(HttpStatusCode.BadRequest, invalid.StatusCode);
        Assert.Equal(saved, await Read(fresh));
        using var second = await Login(factory, other.Email);
        Assert.Equal("North Campus", (await Read(second)).CampusName);
    }

    [Fact]
    public async Task SignedInMemberCanReadAndOnlyAdminCanSave()
    {
        using var factory = new ApiFactory();
        using var anonymous = factory.CreateApiClient();
        Assert.Equal(HttpStatusCode.Unauthorized, (await anonymous.GetAsync(Url)).StatusCode);
        var member = await UserSeeder.SeedAsync(factory, 803, u => u.Role = Roles.Accountant);
        using var client = await Login(factory, member.Email);
        var initial = await Read(client);
        Assert.Equal(HttpStatusCode.Forbidden, (await client.PutAsJsonAsync(Url, Changes)).StatusCode);
        Assert.Equal(initial, await Read(client));
    }
}
