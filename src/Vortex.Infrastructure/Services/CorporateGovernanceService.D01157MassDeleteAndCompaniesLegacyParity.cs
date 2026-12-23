using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Validators;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class CorporateGovernanceService
{
    public async Task<Result<List<PendingFreightOrderMassDeleteLegacyDto>>> ListPendingOrdersForMassDeleteLegacyAsync(
        int companyId,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        int? orderId = null,
        string? clientName = null,
        string? agreementName = null,
        int? agreementId = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<List<PendingFreightOrderMassDeleteLegacyDto>>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var query = _dbContext.PendingFreightOrderMassDeleteRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId);

        if (startDateUtc.HasValue)
            query = query.Where(x => x.OrderDateUtc >= startDateUtc.Value);
        if (endDateUtc.HasValue)
            query = query.Where(x => x.OrderDateUtc <= endDateUtc.Value);
        if (orderId.HasValue && orderId.Value > 0)
            query = query.Where(x => x.OrderId == orderId.Value);
        if (!string.IsNullOrWhiteSpace(clientName))
            query = query.Where(x => x.ClientName.Contains(clientName.Trim()));
        if (!string.IsNullOrWhiteSpace(agreementName))
            query = query.Where(x => x.AgreementName.Contains(agreementName.Trim()));
        if (agreementId.HasValue && agreementId.Value > 0)
            query = query.Where(x => x.AgreementId == agreementId.Value);

        var rows = await query.OrderBy(x => x.OrderId).ToListAsync(ct);
        return Result<List<PendingFreightOrderMassDeleteLegacyDto>>.Success(rows.Select(MapPendingOrderDto).ToList());
    }

    public async Task<Result<PendingFreightOrderMassDeleteLegacyDto>> UpsertPendingOrderForMassDeleteLegacyAsync(
        UpsertPendingOrderForMassDeleteLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new UpsertPendingOrderForMassDeleteLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<PendingFreightOrderMassDeleteLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var nowUtc = DateTime.UtcNow;
        var entity = await _dbContext.PendingFreightOrderMassDeleteRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.OrderId == request.OrderId, ct);

        if (entity == null)
        {
            entity = new PendingFreightOrderMassDeleteRecord
            {
                CompanyId = request.CompanyId,
                OrderId = request.OrderId,
                OrderStatus = "PENDIENTE",
                CreatedBy = request.User.Trim(),
                CreatedAtUtc = nowUtc
            };
            _dbContext.PendingFreightOrderMassDeleteRecords.Add(entity);
        }

        entity.ClientName = request.ClientName.Trim();
        entity.AgreementId = request.AgreementId;
        entity.AgreementName = request.AgreementName.Trim();
        entity.OrderDateUtc = request.OrderDateUtc;
        entity.UpdatedBy = request.User.Trim();
        entity.UpdatedAtUtc = nowUtc;

        await _dbContext.SaveChangesAsync(ct);
        return Result<PendingFreightOrderMassDeleteLegacyDto>.Success(MapPendingOrderDto(entity));
    }

    public async Task<Result<int>> MassDeletePendingOrdersLegacyAsync(
        MassDeletePendingOrdersLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new MassDeletePendingOrdersLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<int>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var targetIds = request.OrderIds.Distinct().ToList();
        var rows = await _dbContext.PendingFreightOrderMassDeleteRecords
            .Where(x => !x.IsDeleted && x.CompanyId == request.CompanyId && targetIds.Contains(x.OrderId))
            .ToListAsync(ct);

        var nowUtc = DateTime.UtcNow;
        var actor = request.User.Trim();
        foreach (var row in rows)
        {
            row.IsDeleted = true;
            row.DeletedAtUtc = nowUtc;
            row.DeletedBy = actor;
            row.OrderStatus = "ELIMINADO";
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<int>.Success(rows.Count);
    }

    public async Task<Result<List<CompanyFiscalProfileLegacyDto>>> ListCompanyFiscalProfilesLegacyAsync(
        int companyId,
        string? taxRfc = null,
        string? status = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<List<CompanyFiscalProfileLegacyDto>>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var query = _dbContext.CompanyFiscalProfileLegacyRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(taxRfc))
            query = query.Where(x => x.TaxRfc.Contains(taxRfc.Trim().ToUpperInvariant()));
        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(x => x.ProfileStatus == status.Trim().ToUpperInvariant());

        var rows = await query.OrderBy(x => x.LegalBusinessName).ToListAsync(ct);
        var nowUtc = DateTime.UtcNow;
        return Result<List<CompanyFiscalProfileLegacyDto>>.Success(rows.Select(r => MapCompanyFiscalDto(r, nowUtc)).ToList());
    }

    public async Task<Result<CompanyFiscalProfileLegacyDto>> UpsertCompanyFiscalProfileLegacyAsync(
        UpsertCompanyFiscalProfileLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new UpsertCompanyFiscalProfileLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<CompanyFiscalProfileLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var nowUtc = DateTime.UtcNow;
        var rfc = request.TaxRfc.Trim().ToUpperInvariant();
        var entity = await _dbContext.CompanyFiscalProfileLegacyRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.TaxRfc == rfc, ct);

        if (entity == null)
        {
            entity = new CompanyFiscalProfileLegacyRecord
            {
                CompanyId = request.CompanyId,
                TaxRfc = rfc,
                CreatedBy = request.User.Trim(),
                CreatedAtUtc = nowUtc
            };
            _dbContext.CompanyFiscalProfileLegacyRecords.Add(entity);
        }

        entity.LegalBusinessName = request.LegalBusinessName.Trim();
        entity.FiscalRegimeCode = request.FiscalRegimeCode.Trim();
        entity.CsdCertificateNumber = request.CsdCertificateNumber.Trim();
        entity.CsdValidUntilUtc = request.CsdValidUntilUtc;
        entity.InvoiceSeries = request.InvoiceSeries.Trim().ToUpperInvariant();
        entity.CartaPorteSeries = request.CartaPorteSeries.Trim().ToUpperInvariant();
        entity.ProfileStatus = request.ProfileStatus.Trim().ToUpperInvariant();
        entity.UpdatedBy = request.User.Trim();
        entity.UpdatedAtUtc = nowUtc;

        await _dbContext.SaveChangesAsync(ct);
        return Result<CompanyFiscalProfileLegacyDto>.Success(MapCompanyFiscalDto(entity, nowUtc));
    }

    private static PendingFreightOrderMassDeleteLegacyDto MapPendingOrderDto(PendingFreightOrderMassDeleteRecord x)
    {
        return new PendingFreightOrderMassDeleteLegacyDto(
            x.Id, x.CompanyId, x.OrderId, x.ClientName, x.AgreementId, x.AgreementName, x.OrderDateUtc, x.OrderStatus);
    }

    private static CompanyFiscalProfileLegacyDto MapCompanyFiscalDto(CompanyFiscalProfileLegacyRecord x, DateTime nowUtc)
    {
        int daysLeft = (int)Math.Floor((x.CsdValidUntilUtc.Date - nowUtc.Date).TotalDays);
        return new CompanyFiscalProfileLegacyDto(
            x.Id, x.CompanyId, x.LegalBusinessName, x.TaxRfc, x.FiscalRegimeCode,
            x.CsdCertificateNumber, x.CsdValidUntilUtc, daysLeft, daysLeft < 0,
            x.InvoiceSeries, x.CartaPorteSeries, x.ProfileStatus);
    }
}
