using CampusTrack.Application.Features.Students;
using CampusTrack.Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CampusTrack.Api.Controllers;

public class StudentsController : BaseController
{
    [HttpGet]
    public async Task<IActionResult> List(CancellationToken ct) => ReturnResult(await Mediator.Send(new ListStudents(), ct));

    [Authorize(Policy=Policies.AdminOnly), HttpPost]
    public async Task<IActionResult> Admit(AdmitStudent student, CancellationToken ct) => ReturnResult(await Mediator.Send(student, ct));

    [Authorize(Policy=Policies.AdminOnly), HttpPut("{id:guid}")]
    public async Task<IActionResult> Edit(Guid id, StudentEdit values, CancellationToken ct) =>
        ReturnResult(await Mediator.Send(new EditStudent(id, values), ct));

    [Authorize(Policy=Policies.AdminOnly), HttpPut("{id:guid}/status")]
    public async Task<IActionResult> Status(Guid id, StudentTransition values, CancellationToken ct) =>
        ReturnResult(await Mediator.Send(new ChangeStudentStatus(id, values), ct));
}
