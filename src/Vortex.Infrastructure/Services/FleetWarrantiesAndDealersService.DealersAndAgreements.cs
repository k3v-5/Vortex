using Vortex.Application.Features.FleetWarrantiesAndDealers.DTOs;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Vortex.Infrastructure.Services;

public partial class FleetWarrantiesAndDealersService
{
    public async Task<Result<IReadOnlyList<AuthorizedDealerAgencyDto>>> GetDealersAsync(int companyId, string? filter = null, CancellationToken cancellationToken = default)
    {
        await EnsureSeededDataAsync(companyId, cancellationToken);

        var query = _dbContext.AuthorizedDealerAgencies
            .Where(d => d.CompanyId == companyId)
            .AsNoTracking();

        if (!string.IsNullOrWhiteSpace(filter))
        {
            var f = filter.Trim().ToLower();
            query = query.Where(d =>
                d.DealerCode.ToLower().Contains(f) ||
                d.TradeName.ToLower().Contains(f) ||
                d.BrandOem.ToLower().Contains(f) ||
                d.City.ToLower().Contains(f));
        }

        var list = await query
            .OrderBy(d => d.TradeName)
            .Select(d => new AuthorizedDealerAgencyDto(
                d.Id,
                d.CompanyId,
                d.DealerCode,
                d.LegalBusinessName,
                d.TradeName,
                d.BrandOem,
                d.StateProvince,
                d.City,
                d.FullAddress,
                d.Latitude,
                d.Longitude,
                d.EmergencyPhone247,
                d.WarrantyEmail,
                d.ServiceManagerName,
                d.CreditDays,
                d.CreditLimitMxn,
                d.AgreementStatus
            ))
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<AuthorizedDealerAgencyDto>>.Success(list);
    }

    public async Task<Result<AuthorizedDealerAgencyDto>> CreateDealerAsync(CreateDealerAgencyRequest request, CancellationToken cancellationToken = default)
    {
        var dealer = new AuthorizedDealerAgency
        {
            CompanyId = request.CompanyId,
            DealerCode = request.DealerCode.Trim().ToUpper(),
            LegalBusinessName = request.LegalBusinessName.Trim(),
            TradeName = request.TradeName.Trim(),
            BrandOem = request.BrandOem.Trim().ToUpper(),
            StateProvince = request.StateProvince.Trim(),
            City = request.City.Trim(),
            FullAddress = request.FullAddress.Trim(),
            Latitude = request.Latitude,
            Longitude = request.Longitude,
            EmergencyPhone247 = request.EmergencyPhone247.Trim(),
            WarrantyEmail = request.WarrantyEmail.Trim(),
            ServiceManagerName = request.ServiceManagerName.Trim(),
            CreditDays = request.CreditDays,
            CreditLimitMxn = request.CreditLimitMxn,
            AgreementStatus = "ACTIVE",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "PROCUREMENT_LEAD"
        };

        _dbContext.AuthorizedDealerAgencies.Add(dealer);
        await _dbContext.SaveChangesAsync(cancellationToken);

        var dto = new AuthorizedDealerAgencyDto(
            dealer.Id,
            dealer.CompanyId,
            dealer.DealerCode,
            dealer.LegalBusinessName,
            dealer.TradeName,
            dealer.BrandOem,
            dealer.StateProvince,
            dealer.City,
            dealer.FullAddress,
            dealer.Latitude,
            dealer.Longitude,
            dealer.EmergencyPhone247,
            dealer.WarrantyEmail,
            dealer.ServiceManagerName,
            dealer.CreditDays,
            dealer.CreditLimitMxn,
            dealer.AgreementStatus
        );

        return Result<AuthorizedDealerAgencyDto>.Success(dto);
    }

    public async Task<Result<IReadOnlyList<DealerServiceAgreementDto>>> GetAgreementsAsync(int companyId, string? filter = null, CancellationToken cancellationToken = default)
    {
        await EnsureSeededDataAsync(companyId, cancellationToken);

        var query = _dbContext.DealerServiceAgreements
            .Where(a => a.CompanyId == companyId)
            .AsNoTracking();

        if (!string.IsNullOrWhiteSpace(filter))
        {
            var f = filter.Trim().ToLower();
            query = query.Where(a =>
                a.AgreementFolio.ToLower().Contains(f) ||
                a.BrandOem.ToLower().Contains(f) ||
                a.Status.ToLower().Contains(f));
        }

        var list = await query
            .OrderByDescending(a => a.Id)
            .Select(a => new DealerServiceAgreementDto(
                a.Id,
                a.CompanyId,
                a.AgreementFolio,
                a.DealerAgencyId,
                a.BrandOem,
                a.AgreedLaborHourlyRateMxn,
                a.OriginalPartsDiscountPercent,
                a.RoadsideAssistanceSlaHours,
                a.TowingDiscountPercent,
                a.CreditDays,
                a.EffectiveStartDateUtc,
                a.EffectiveEndDateUtc,
                a.Status,
                a.TermsConditionsNotes
            ))
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<DealerServiceAgreementDto>>.Success(list);
    }

    public async Task<Result<DealerServiceAgreementDto>> CreateAgreementAsync(CreateServiceAgreementRequest request, CancellationToken cancellationToken = default)
    {
        var agreement = new DealerServiceAgreement
        {
            CompanyId = request.CompanyId,
            AgreementFolio = request.AgreementFolio.Trim().ToUpper(),
            DealerAgencyId = request.DealerAgencyId,
            BrandOem = request.BrandOem.Trim().ToUpper(),
            AgreedLaborHourlyRateMxn = request.AgreedLaborHourlyRateMxn,
            OriginalPartsDiscountPercent = request.OriginalPartsDiscountPercent,
            RoadsideAssistanceSlaHours = request.RoadsideAssistanceSlaHours,
            TowingDiscountPercent = request.TowingDiscountPercent,
            CreditDays = request.CreditDays,
            EffectiveStartDateUtc = request.EffectiveStartDateUtc,
            EffectiveEndDateUtc = request.EffectiveEndDateUtc,
            Status = "ACTIVE",
            TermsConditionsNotes = request.TermsConditionsNotes,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "PROCUREMENT_LEAD"
        };

        _dbContext.DealerServiceAgreements.Add(agreement);
        await _dbContext.SaveChangesAsync(cancellationToken);

        var dto = new DealerServiceAgreementDto(
            agreement.Id,
            agreement.CompanyId,
            agreement.AgreementFolio,
            agreement.DealerAgencyId,
            agreement.BrandOem,
            agreement.AgreedLaborHourlyRateMxn,
            agreement.OriginalPartsDiscountPercent,
            agreement.RoadsideAssistanceSlaHours,
            agreement.TowingDiscountPercent,
            agreement.CreditDays,
            agreement.EffectiveStartDateUtc,
            agreement.EffectiveEndDateUtc,
            agreement.Status,
            agreement.TermsConditionsNotes
        );

        return Result<DealerServiceAgreementDto>.Success(dto);
    }
}
