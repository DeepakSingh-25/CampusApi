using System.Text.Json.Serialization;
using CampusTrack.Application.Features.Settings;
using CampusTrack.Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CampusTrack.Api.Controllers;

public class SetupController : BaseController
{
    [HttpGet("{area}")]
    public async Task<IActionResult> Get(string area, CancellationToken ct) =>
        ReturnResult(await Mediator.Send(new ReadSetup(area), ct));

    [Authorize(Policy = Policies.AdminOnly), HttpPut("attendance")]
    public async Task<IActionResult> Attendance(AttendancePreferences values, CancellationToken ct) =>
        ReturnResult(await Mediator.Send(new SaveAttendance(values), ct));

    [Authorize(Policy = Policies.AdminOnly), HttpPut("directory")]
    public async Task<IActionResult> DirectoryPreferences(DirectoryPreferences values, CancellationToken ct) =>
        ReturnResult(await Mediator.Send(new SaveDirectory(values), ct));

    public record StatusBody([property: JsonRequired] bool Active);
    [Authorize(Policy = Policies.AdminOnly), HttpPut("{area}/catalog/{key}")]
    public async Task<IActionResult> CatalogStatus(string area, string key, StatusBody body, CancellationToken ct) =>
        ReturnResult(await Mediator.Send(new SetCatalogStatus(area, key, body.Active), ct));
}
