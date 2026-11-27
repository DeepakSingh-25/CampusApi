using CampusTrack.Application.Features.Settings;
using CampusTrack.Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CampusTrack.Api.Controllers;

public class SettingsController : BaseController
{
    [HttpGet("organization")]
    public async Task<IActionResult> GetOrganization(CancellationToken ct) =>
        ReturnResult(await Mediator.Send(new GetCampusOrganization(), ct));

    [Authorize(Policy = Policies.AdminOnly)]
    [HttpPost("organization")]
    public async Task<IActionResult> CreateUnit(CampusUnitInput unit, CancellationToken ct) =>
        ReturnResult(await Mediator.Send(new SaveCampusUnit(null, unit), ct));

    [Authorize(Policy = Policies.AdminOnly)]
    [HttpPut("organization/{id:guid}")]
    public async Task<IActionResult> UpdateUnit(Guid id, CampusUnitInput unit, CancellationToken ct) =>
        ReturnResult(await Mediator.Send(new SaveCampusUnit(id, unit), ct));

    [HttpGet("campus-profile")]
    public async Task<IActionResult> GetCampusProfile(CancellationToken ct) =>
        ReturnResult(await Mediator.Send(new GetCampusProfile(), ct));

    [Authorize(Policy = Policies.AdminOnly)]
    [HttpPut("campus-profile")]
    public async Task<IActionResult> SaveCampusProfile(UpdateCampusProfile command, CancellationToken ct) =>
        ReturnResult(await Mediator.Send(command, ct));
}
