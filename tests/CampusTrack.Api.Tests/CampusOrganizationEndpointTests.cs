using System.Net;
using System.Net.Http.Json;
using CampusTrack.Api.Tests.Support;
using CampusTrack.Application.Features.Settings;
using CampusTrack.Domain.Common;
using CampusTrack.Domain.Constants;

namespace CampusTrack.Api.Tests;

[Collection(EndpointCollection.Name)]
public class CampusOrganizationEndpointTests
{
    private const string Url = "/api/settings/organization";
    private static readonly CampusUnitInput Branch = new("branch", "North Campus", null, "NC", "North Road", null, null);

    private static async Task<HttpClient> Member(ApiFactory factory, int number, string role = Roles.Owner)
    {
        var user = await UserSeeder.SeedAsync(factory, number, u => u.Role = role);
        var client = factory.CreateApiClient();
        (await client.PostAsJsonAsync("/api/auth/login", new {userId = user.Email, password = UserSeeder.Password})).EnsureSuccessStatusCode();
        return client;
    }

    private static async Task<CampusUnitDto> Create(HttpClient client, CampusUnitInput input)
    {
        var response = await client.PostAsJsonAsync(Url, input);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<ApiResponse<CampusUnitDto>>())!.Response!;
    }

    private static async Task<List<CampusUnitDto>> List(HttpClient client) =>
        (await client.GetFromJsonAsync<ApiResponse<List<CampusUnitDto>>>(Url))!.Response!;

    [Fact]
    public async Task SavesHierarchyAndRejectsDuplicateCodesAndWrongParentTypes()
    {
        using var factory = new ApiFactory();
        using var client = await Member(factory, 901);
        var branch = await Create(client, Branch);
        var departmentInput = new CampusUnitInput("department", "Library", branch.Id, "LIB", null, "Head Librarian", null);
        var department = await Create(client, departmentInput);
        var designationInput = new CampusUnitInput("designation", "Assistant", department.Id, null, null, null, "Employee");
        var designation = await Create(client, designationInput);
        Assert.Equal(HttpStatusCode.Conflict, (await client.PostAsJsonAsync(Url, Branch with {Code=" nc "})).StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, (await client.PostAsJsonAsync(Url, designationInput with {Name="assistant"})).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, (await client.PostAsJsonAsync(Url, designationInput with {ParentId=branch.Id})).StatusCode);
        (await client.PutAsJsonAsync($"{Url}/{branch.Id}", Branch with {Name="South Campus", IsActive=false})).EnsureSuccessStatusCode();
        var rows = await List(client);
        Assert.Equal(3, rows.Count);
        Assert.Contains(rows, r => r.Id == branch.Id && r.Name == "South Campus" && !r.IsActive);
        Assert.Contains(rows, r => r.Id == department.Id && r.ParentId == branch.Id);
        Assert.Contains(rows, r => r.Id == designation.Id && r.ParentId == department.Id);
    }

    [Fact]
    public async Task LimitsReadsWritesAndParentChoicesToAuthorizedCampus()
    {
        using var factory = new ApiFactory();
        using var anonymous = factory.CreateApiClient();
        Assert.Equal(HttpStatusCode.Unauthorized, (await anonymous.GetAsync(Url)).StatusCode);
        using var first = await Member(factory, 902);
        using var second = await Member(factory, 903);
        var branch = await Create(first, Branch);
        Assert.Empty(await List(second));
        Assert.Equal(HttpStatusCode.NotFound, (await second.PutAsJsonAsync($"{Url}/{branch.Id}", Branch)).StatusCode);
        var foreignParent = new CampusUnitInput("department", "Law", branch.Id, "LAW", null, null, null);
        Assert.Equal(HttpStatusCode.BadRequest, (await second.PostAsJsonAsync(Url, foreignParent)).StatusCode);
        await Create(second, Branch);
        using var reader = await Member(factory, 904, Roles.Accountant);
        Assert.Empty(await List(reader));
        Assert.Equal(HttpStatusCode.Forbidden, (await reader.PostAsJsonAsync(Url, Branch)).StatusCode);
    }
}
