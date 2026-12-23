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

public partial class TreasuryService
{
    private static readonly HashSet<string> SupportedVoucherOrigins =
    [
        "FACT. PROV",
        "DEP. LIQ",
        "DEP. PROVEE",
        "DEP. VIAT",
        "DEP. CAJA"
    ];

    public async Task<Result<List<VoucherOriginDrilldownLegacyDto>>> QueryVoucherOriginDetailLegacyAsync(
        int companyId,
        string originSystem,
        int? referenceId = null,
        int? depositId = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || string.IsNullOrWhiteSpace(originSystem))
            return Result<List<VoucherOriginDrilldownLegacyDto>>.Failure("CompanyId y OriginSystem son obligatorios.", "VALIDATION_ERROR");

        var origin = originSystem.Trim().ToUpperInvariant();
        if (!SupportedVoucherOrigins.Contains(origin))
            return Result<List<VoucherOriginDrilldownLegacyDto>>.Failure("Sistema origen no soportado para detalle de pólizas.", "VALIDATION_ERROR");

        var query = _context.VoucherOriginDrilldownRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId && x.OriginSystem == origin);

        if (referenceId.HasValue && referenceId.Value > 0)
            query = query.Where(x => x.ReferenceId == referenceId.Value);

        if (depositId.HasValue && depositId.Value > 0)
            query = query.Where(x => x.DepositId == depositId.Value);

        var rows = await query.OrderBy(x => x.Id).ToListAsync(ct);
        return Result<List<VoucherOriginDrilldownLegacyDto>>.Success(rows.Select(MapVoucherOriginDto).ToList());
    }

    public async Task<Result<VoucherOriginDrilldownLegacyDto>> UpsertVoucherOriginDetailLegacyAsync(
        UpsertVoucherOriginDrilldownLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new UpsertVoucherOriginDrilldownLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<VoucherOriginDrilldownLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var nowUtc = DateTime.UtcNow;
        var origin = request.OriginSystem.Trim().ToUpperInvariant();
        var balance = Math.Max(0m, request.TotalAmount - request.PaidAmount);

        var entity = new VoucherOriginDrilldownRecord
        {
            CompanyId = request.CompanyId,
            OriginSystem = origin,
            ReferenceId = request.ReferenceId,
            DepositId = request.DepositId,
            FolioOrSeries = request.FolioOrSeries.Trim(),
            AccountCode = request.AccountCode.Trim(),
            BeneficiaryNumber = request.BeneficiaryNumber.Trim(),
            BeneficiaryName = request.BeneficiaryName.Trim(),
            DocumentDateUtc = request.DocumentDateUtc,
            DocumentStatus = request.DocumentStatus.Trim().ToUpperInvariant(),
            ValidityStatus = request.ValidityStatus?.Trim(),
            ScheduledPayDateUtc = request.ScheduledPayDateUtc,
            PaidDateUtc = request.PaidDateUtc,
            TotalAmount = request.TotalAmount,
            PaidAmount = request.PaidAmount,
            BalanceAmount = balance,
            IsCritical = request.IsCritical,
            PdfDocumentId = request.PdfDocumentId,
            XmlDocumentId = request.XmlDocumentId,
            CreatedBy = request.User.Trim(),
            CreatedAtUtc = nowUtc
        };

        _context.VoucherOriginDrilldownRecords.Add(entity);
        await _context.SaveChangesAsync(ct);

        return Result<VoucherOriginDrilldownLegacyDto>.Success(MapVoucherOriginDto(entity));
    }

    private static VoucherOriginDrilldownLegacyDto MapVoucherOriginDto(VoucherOriginDrilldownRecord x)
    {
        return new VoucherOriginDrilldownLegacyDto(
            x.Id, x.CompanyId, x.OriginSystem, x.ReferenceId, x.DepositId, x.FolioOrSeries,
            x.AccountCode, x.BeneficiaryNumber, x.BeneficiaryName, x.DocumentDateUtc,
            x.DocumentStatus, x.ValidityStatus, x.ScheduledPayDateUtc, x.PaidDateUtc,
            x.TotalAmount, x.PaidAmount, x.BalanceAmount, x.IsCritical,
            x.PdfDocumentId, x.XmlDocumentId,
            HasPdf: x.PdfDocumentId.HasValue && x.PdfDocumentId.Value > 0,
            HasXml: x.XmlDocumentId.HasValue && x.XmlDocumentId.Value > 0);
    }
}
