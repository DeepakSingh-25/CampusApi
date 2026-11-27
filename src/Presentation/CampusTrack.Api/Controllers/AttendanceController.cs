using CampusTrack.Application.Features.Attendance;
using CampusTrack.Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CampusTrack.Api.Controllers;

public class AttendanceController : BaseController
{
    [HttpGet("today")]
    public async Task<IActionResult> Today(CancellationToken ct) => ReturnResult(await Mediator.Send(new GetAttendanceToday(),ct));
    [HttpGet("codes")]
    public async Task<IActionResult> Codes(CancellationToken ct) => ReturnResult(await Mediator.Send(new GetCodes(),ct));
    [Authorize(Policy=Policies.AdminOnly),HttpPost("codes")]
    public async Task<IActionResult> CreateCode(CodeDto code,CancellationToken ct) => ReturnResult(await Mediator.Send(new AddCode(code),ct));
    [HttpGet("students")]
    public async Task<IActionResult> Register([FromQuery] DateOnly month,CancellationToken ct) =>
        ReturnResult(await Mediator.Send(new GetRegister(month),ct));
    [Authorize(Policy=Policies.AdminOnly),HttpPut("students/mark")]
    public async Task<IActionResult> Mark(MarkDay day,CancellationToken ct) => ReturnResult(await Mediator.Send(day,ct));
    [Authorize(Policy=Policies.AdminOnly),HttpPut("students/lock")]
    public async Task<IActionResult> Lock(LockRegister month,CancellationToken ct) => ReturnResult(await Mediator.Send(month,ct));
}
