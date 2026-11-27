using System.Net;
using FluentValidation;
using CampusTrack.Application.Common.Exceptions;
using CampusTrack.Application.Interfaces.IContext;
using CampusTrack.Application.Interfaces.IRepository;
using CampusTrack.Application.Interfaces.IService;
using CampusTrack.Domain.Common;
using CampusTrack.Domain.Constants;
using CampusTrack.Domain.Entities;
using MediatR;

namespace CampusTrack.Application.Features.Settings;

public record CampusUnitDto(Guid Id, string Kind, string Name, Guid? ParentId, string? Code,
    string? Location, string? Head, string? StaffCategory, bool IsActive)
{
    public static CampusUnitDto From(CampusUnit u) => new(u.Id, u.Kind, u.Name, u.ParentId,
        u.Code, u.Location, u.Head, u.StaffCategory, u.IsActive);
}

public record GetCampusOrganization : IRequest<ApiResponse<List<CampusUnitDto>>>;
public record CampusUnitInput(string Kind, string Name, Guid? ParentId, string? Code,
    string? Location, string? Head, string? StaffCategory, bool IsActive = true);
public record SaveCampusUnit(Guid? Id, CampusUnitInput Unit) : IRequest<ApiResponse<CampusUnitDto>>;

public class SaveCampusUnitValidator : AbstractValidator<SaveCampusUnit>
{
    public SaveCampusUnitValidator()
    {
        RuleFor(x => x.Unit.Kind).Must(k => k is "branch" or "department" or "designation")
            .WithMessage("Select a valid record type.");
        RuleFor(x => x.Unit.Name).NotEmpty().MaximumLength(120);
        RuleFor(x => x.Unit.Code).NotEmpty().MaximumLength(32).When(x => x.Unit.Kind is "branch" or "department");
        RuleFor(x => x.Unit.Location).NotEmpty().MaximumLength(200).When(x => x.Unit.Kind == "branch");
        RuleFor(x => x.Unit.Head).MaximumLength(120).When(x => x.Unit.Kind == "department");
        RuleFor(x => x.Unit.StaffCategory).NotEmpty().MaximumLength(80).When(x => x.Unit.Kind == "designation");
        RuleFor(x => x.Unit.ParentId).Null().When(x => x.Unit.Kind == "branch");
        RuleFor(x => x.Unit.ParentId).NotEmpty().When(x => x.Unit.Kind is "department" or "designation");
    }
}

public class CampusOrganizationHandler(ICurrentUserService current, IUserRepository users,
    ICampusUnitRepository units, IUnitOfWork work) :
    IRequestHandler<GetCampusOrganization, ApiResponse<List<CampusUnitDto>>>,
    IRequestHandler<SaveCampusUnit, ApiResponse<CampusUnitDto>>
{
    private Task<User?> CurrentUser(CancellationToken ct) => current.UserId is { } id
        ? users.GetWithCompanyAsync(id, ct) : Task.FromResult<User?>(null);

    public async Task<ApiResponse<List<CampusUnitDto>>> Handle(GetCampusOrganization request, CancellationToken ct)
    {
        var user = await CurrentUser(ct);
        if (user is not { IsActive: true })
            return ApiResponse<List<CampusUnitDto>>.Fail("Your account cannot access these settings.", HttpStatusCode.Forbidden);
        if (user.Company is not { } company)
            return ApiResponse<List<CampusUnitDto>>.Fail("Your account has no linked campus.", HttpStatusCode.Conflict);
        var rows = await units.ListAsync(company.Id, ct);
        return ApiResponse<List<CampusUnitDto>>.Success(rows.Select(CampusUnitDto.From).ToList());
    }

    public async Task<ApiResponse<CampusUnitDto>> Handle(SaveCampusUnit request, CancellationToken ct)
    {
        var user = await CurrentUser(ct);
        if (user is not { IsActive: true, Role: Roles.Owner })
            return ApiResponse<CampusUnitDto>.Fail("Only a campus administrator can save changes.", HttpStatusCode.Forbidden);
        if (user.Company is not { } company)
            return ApiResponse<CampusUnitDto>.Fail("Your account has no linked campus.", HttpStatusCode.Conflict);

        var input = request.Unit;
        var unit = request.Id is { } id ? await units.FindAsync(company.Id, id, ct)
            : new CampusUnit { CompanyId = company.Id, Kind = input.Kind };
        if (unit is null || unit.Kind != input.Kind)
            return ApiResponse<CampusUnitDto>.Fail("Record not found.", HttpStatusCode.NotFound);
        if (input.ParentId is { } parentId)
        {
            var parent = await units.FindAsync(company.Id, parentId, ct);
            if (parent?.Kind != (input.Kind == "department" ? "branch" : "department"))
                return ApiResponse<CampusUnitDto>.Fail("Select a valid parent from your campus.");
        }

        unit.ParentId = input.ParentId;
        unit.Name = input.Name.Trim();
        unit.Code = input.Kind == "designation" ? null : input.Code!.Trim().ToUpperInvariant();
        unit.UniqueKey = unit.Code ?? unit.Name.ToUpperInvariant();
        unit.Head = input.Kind == "department" ? input.Head?.Trim() : null;
        unit.Location = input.Kind == "branch" ? input.Location!.Trim() : null;
        unit.StaffCategory = input.Kind == "designation" ? input.StaffCategory!.Trim() : null;
        unit.IsActive = input.Kind == "department" || input.IsActive;
        const string duplicate = "A record with this code or designation name already exists in this location.";
        if (await units.KeyExistsAsync(company.Id, unit.ParentId, unit.UniqueKey, request.Id, ct))
            return ApiResponse<CampusUnitDto>.Fail(duplicate, HttpStatusCode.Conflict);
        if (request.Id is null) await units.AddAsync(unit, ct);
        try { await work.SaveChangesAsync(ct); }
        catch (DuplicateKeyException) { return ApiResponse<CampusUnitDto>.Fail(duplicate, HttpStatusCode.Conflict); }
        return ApiResponse<CampusUnitDto>.Success(CampusUnitDto.From(unit),
            code: request.Id is null ? HttpStatusCode.Created : HttpStatusCode.OK);
    }
}
