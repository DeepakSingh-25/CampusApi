using FluentValidation;
using CampusTrack.Application.Interfaces.IContext;
using CampusTrack.Application.Interfaces.IRepository;
using CampusTrack.Application.Interfaces.IService;
using CampusTrack.Domain.Common;
using CampusTrack.Domain.Constants;
using CampusTrack.Domain.Entities;
using MediatR;
using System.Globalization;
using System.Net;

namespace CampusTrack.Application.Features.Settings;

public record CampusProfileDto(string CampusName, string LegalName, string Gstin, string Pan,
    string Email, string Phone, string FinancialYearStart, string DefaultCurrency, string RegisteredAddress)
{
    public static CampusProfileDto From(Company c) => new(c.TradeName ?? c.LegalName, c.LegalName,
        c.Gstin, c.Pan, c.Email ?? "", c.Phone ?? "", c.FinancialYearStart, c.DefaultCurrency,
        c.RegisteredAddress ?? string.Join(", ", new[] { c.AddressLine1, c.AddressLine2, c.City, c.Pincode }
            .Where(part => !string.IsNullOrWhiteSpace(part))));
}

public record GetCampusProfile : IRequest<ApiResponse<CampusProfileDto>>;

public record UpdateCampusProfile(string CampusName, string LegalName, string Email, string Phone,
    string FinancialYearStart, string DefaultCurrency, string RegisteredAddress) : IRequest<ApiResponse<CampusProfileDto>>;

public class CampusProfileValidator : AbstractValidator<UpdateCampusProfile>
{
    public CampusProfileValidator()
    {
        RuleFor(p => p.CampusName).NotEmpty().MaximumLength(100);
        RuleFor(p => p.LegalName).NotEmpty().MaximumLength(100);
        RuleFor(p => p.Email).NotEmpty().EmailAddress().MaximumLength(256);
        RuleFor(p => p.Phone).NotEmpty().MaximumLength(40).Matches(@"^(?=.*[0-9])[0-9+(), .\-]+$");
        RuleFor(p => p.FinancialYearStart).NotEmpty().Must(month =>
            DateTimeFormatInfo.InvariantInfo.MonthNames.Take(12).Contains(month));
        RuleFor(p => p.DefaultCurrency).NotEmpty().Matches("^[A-Z]{3}$")
            .WithMessage("Enter a three-letter currency code, for example INR.");
        RuleFor(p => p.RegisteredAddress).NotEmpty().MaximumLength(500);
    }
}

public class CampusProfileHandler(ICurrentUserService current, IUserRepository users, IUnitOfWork work) :
    IRequestHandler<GetCampusProfile, ApiResponse<CampusProfileDto>>,
    IRequestHandler<UpdateCampusProfile, ApiResponse<CampusProfileDto>>
{
    public Task<ApiResponse<CampusProfileDto>> Handle(GetCampusProfile request, CancellationToken ct) =>
        Load(null, ct);

    public Task<ApiResponse<CampusProfileDto>> Handle(UpdateCampusProfile request, CancellationToken ct) =>
        Load(request, ct);

    private async Task<ApiResponse<CampusProfileDto>> Load(UpdateCampusProfile? update, CancellationToken ct)
    {
        if (current.UserId is not { } id)
            return ApiResponse<CampusProfileDto>.Fail("Sign in to view campus settings.", HttpStatusCode.Unauthorized);
        var user = update is null ? await users.GetWithCompanyAsync(id, ct) : await users.GetForUpdateWithCompanyAsync(id, ct);
        if (user is not { IsActive: true } || (update is not null && user.Role != Roles.Owner))
            return ApiResponse<CampusProfileDto>.Fail("You do not have access to these settings.", HttpStatusCode.Forbidden);
        if (user.Company is not { } c)
            return ApiResponse<CampusProfileDto>.Fail("Your account has no linked campus.", HttpStatusCode.Conflict);
        if (update is not null)
        {
            c.LegalName = update.LegalName.Trim();
            var name = update.CampusName.Trim();
            c.TradeName = name == c.LegalName ? null : name;
            c.Email = update.Email.Trim();
            c.Phone = update.Phone.Trim();
            c.FinancialYearStart = update.FinancialYearStart;
            c.DefaultCurrency = update.DefaultCurrency;
            c.RegisteredAddress = update.RegisteredAddress.Trim();
            await work.SaveChangesAsync(ct);
        }
        return ApiResponse<CampusProfileDto>.Success(CampusProfileDto.From(c));
    }
}
