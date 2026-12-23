using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Features.FleetWarrantiesAndDealers.DTOs;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class FleetWarrantiesAndDealersService
{
    public async Task<Result<AuthorizedDealerAgencyDto>> SaveDealerLegacyAsync(SaveAuthorizedDealerLegacyRequest request, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.RFC))
        {
            return Result<AuthorizedDealerAgencyDto>.Failure("El RFC es requerido");
        }

        var rfc = request.RFC.Trim().ToUpperInvariant();
        if (rfc.Length < 12 || rfc.Length > 13)
        {
            return Result<AuthorizedDealerAgencyDto>.Failure("El RFC no corresponde a una persona moral o física.");
        }

        AuthorizedDealerAgency? dealer;
        if (request.Id.HasValue && request.Id.Value > 0)
        {
            dealer = await _dbContext.AuthorizedDealerAgencies
                .FirstOrDefaultAsync(d => d.Id == request.Id.Value && d.CompanyId == request.CompanyId, cancellationToken);

            if (dealer == null)
            {
                return Result<AuthorizedDealerAgencyDto>.Failure($"Distribuidor con ID {request.Id.Value} no encontrado.");
            }

            dealer.DealerCode = request.DealerCode.Trim().ToUpperInvariant();
            dealer.LegalBusinessName = request.LegalBusinessName.Trim();
            dealer.TradeName = request.TradeName.Trim();
            dealer.BrandOem = request.BrandOem.Trim().ToUpperInvariant();
            dealer.StateProvince = request.StateProvince.Trim();
            dealer.City = request.City.Trim();
            dealer.FullAddress = request.FullAddress.Trim();
            dealer.EmergencyPhone247 = request.EmergencyPhone247?.Trim() ?? string.Empty;
            dealer.WarrantyEmail = request.WarrantyEmail?.Trim() ?? string.Empty;
            dealer.ServiceManagerName = request.ServiceManagerName?.Trim() ?? string.Empty;
            dealer.CreditDays = request.CreditDays;
            dealer.CreditLimitMxn = request.CreditLimitMxn;
            dealer.UpdatedAtUtc = DateTime.UtcNow;
            dealer.UpdatedBy = request.User ?? "SYSTEM";
        }
        else
        {
            dealer = new AuthorizedDealerAgency
            {
                CompanyId = request.CompanyId,
                DealerCode = request.DealerCode.Trim().ToUpperInvariant(),
                LegalBusinessName = request.LegalBusinessName.Trim(),
                TradeName = request.TradeName.Trim(),
                BrandOem = request.BrandOem.Trim().ToUpperInvariant(),
                StateProvince = request.StateProvince.Trim(),
                City = request.City.Trim(),
                FullAddress = request.FullAddress.Trim(),
                EmergencyPhone247 = request.EmergencyPhone247?.Trim() ?? string.Empty,
                WarrantyEmail = request.WarrantyEmail?.Trim() ?? string.Empty,
                ServiceManagerName = request.ServiceManagerName?.Trim() ?? string.Empty,
                CreditDays = request.CreditDays,
                CreditLimitMxn = request.CreditLimitMxn,
                AgreementStatus = "ACTIVE",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = request.User ?? "SYSTEM"
            };
            _dbContext.AuthorizedDealerAgencies.Add(dealer);
        }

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

    public async Task<Result<string>> DeleteDealerLegacyAsync(int companyId, int dealerId, string user, CancellationToken cancellationToken = default)
    {
        var hasAgreements = await _dbContext.DealerServiceAgreements
            .AnyAsync(a => a.DealerAgencyId == dealerId && a.CompanyId == companyId && !a.IsDeleted, cancellationToken);

        if (hasAgreements)
        {
            return Result<string>.Failure("No se puede eliminar un distribuidor que esta relacionado a un pedido");
        }

        var dealer = await _dbContext.AuthorizedDealerAgencies
            .FirstOrDefaultAsync(d => d.Id == dealerId && d.CompanyId == companyId, cancellationToken);

        if (dealer == null)
        {
            return Result<string>.Failure($"Distribuidor {dealerId} no encontrado.");
        }

        dealer.IsDeleted = true;
        dealer.DeletedAtUtc = DateTime.UtcNow;
        dealer.DeletedBy = user;

        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<string>.Success($"¡Distribuidor <b>{dealerId} eliminado </b> correctamente!");
    }

    public async Task<Result<AuthorizedDealerAgencyDto>> GetDealerByIdLegacyAsync(int companyId, int dealerId, CancellationToken cancellationToken = default)
    {
        var dealer = await _dbContext.AuthorizedDealerAgencies
            .AsNoTracking()
            .FirstOrDefaultAsync(d => d.Id == dealerId && d.CompanyId == companyId, cancellationToken);

        if (dealer == null)
        {
            return Result<AuthorizedDealerAgencyDto>.Failure($"Distribuidor {dealerId} no encontrado.");
        }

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
}
