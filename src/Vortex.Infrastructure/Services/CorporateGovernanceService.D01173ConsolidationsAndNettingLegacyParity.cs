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
    public async Task<Result<List<VinTripConsolidationMonitorLegacyDto>>> QueryVinTripConsolidationsLegacyAsync(
        int companyId,
        int? vinId = null,
        int? vinSeriesNumber = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<List<VinTripConsolidationMonitorLegacyDto>>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var query = _dbContext.VinTripConsolidationMonitorRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId);

        if (vinId.HasValue && vinId.Value > 0)
            query = query.Where(x => x.VinId == vinId.Value);
        if (vinSeriesNumber.HasValue && vinSeriesNumber.Value > 0)
            query = query.Where(x => x.VinSeriesNumber == vinSeriesNumber.Value);

        var rows = await query.OrderByDescending(x => x.DispatchedAtUtc).ThenByDescending(x => x.Id).ToListAsync(ct);
        return Result<List<VinTripConsolidationMonitorLegacyDto>>.Success(rows.Select(MapVinConsolDto).ToList());
    }

    public async Task<Result<VinTripConsolidationMonitorLegacyDto>> SaveVinTripConsolidationLegacyAsync(
        SaveVinTripConsolidationMonitorLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new SaveVinTripConsolidationMonitorLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<VinTripConsolidationMonitorLegacyDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR");

        var folio = request.BitacoraFolio.Trim().ToUpperInvariant();
        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();

        var entity = await _dbContext.VinTripConsolidationMonitorRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.VinId == request.VinId && x.BitacoraFolio == folio, ct);

        if (entity == null)
        {
            entity = new VinTripConsolidationMonitorRecord
            {
                CompanyId = request.CompanyId,
                VinId = request.VinId,
                VinSeriesNumber = request.VinSeriesNumber,
                BitacoraFolio = folio,
                AssignmentFolio = request.AssignmentFolio.Trim().ToUpperInvariant(),
                CustomerName = request.CustomerName.Trim(),
                OriginName = request.OriginName.Trim(),
                DestinationName = request.DestinationName.Trim(),
                FreightAmount = request.FreightAmount,
                ConsolidationStatus = string.IsNullOrWhiteSpace(request.ConsolidationStatus) ? "CONSOLIDADO" : request.ConsolidationStatus.Trim().ToUpperInvariant(),
                DispatchedAtUtc = request.DispatchedAtUtc ?? DateTime.UtcNow,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = actor
            };
            _dbContext.VinTripConsolidationMonitorRecords.Add(entity);
        }
        else
        {
            entity.VinSeriesNumber = request.VinSeriesNumber;
            entity.AssignmentFolio = request.AssignmentFolio.Trim().ToUpperInvariant();
            entity.CustomerName = request.CustomerName.Trim();
            entity.OriginName = request.OriginName.Trim();
            entity.DestinationName = request.DestinationName.Trim();
            entity.FreightAmount = request.FreightAmount;
            entity.ConsolidationStatus = string.IsNullOrWhiteSpace(request.ConsolidationStatus) ? entity.ConsolidationStatus : request.ConsolidationStatus.Trim().ToUpperInvariant();
            entity.UpdatedAtUtc = DateTime.UtcNow;
            entity.UpdatedBy = actor;
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<VinTripConsolidationMonitorLegacyDto>.Success(MapVinConsolDto(entity));
    }

    public async Task<Result<List<ClientVendorNettingHeaderLegacyDto>>> QueryClientVendorNettingLegacyAsync(
        int companyId,
        string? status = null,
        int? clientId = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<List<ClientVendorNettingHeaderLegacyDto>>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var query = _dbContext.ClientVendorNettingHeaderRecords
            .AsNoTracking()
            .Include(h => h.Lines)
            .Where(x => !x.IsDeleted && x.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(status) && !string.Equals(status.Trim(), "TODOS", StringComparison.OrdinalIgnoreCase))
            query = query.Where(x => x.Status == status.Trim().ToUpperInvariant());
        if (clientId.HasValue && clientId.Value > 0)
            query = query.Where(x => x.ClientId == clientId.Value);

        var rows = await query.OrderByDescending(x => x.NettingDateUtc).ThenByDescending(x => x.Id).ToListAsync(ct);
        return Result<List<ClientVendorNettingHeaderLegacyDto>>.Success(rows.Select(MapNettingDto).ToList());
    }

    public async Task<Result<ClientVendorNettingHeaderLegacyDto>> CreateClientVendorNettingHeaderLegacyAsync(
        CreateClientVendorNettingHeaderLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new CreateClientVendorNettingHeaderLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<ClientVendorNettingHeaderLegacyDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var entity = new ClientVendorNettingHeaderRecord
        {
            CompanyId = request.CompanyId,
            NettingToken = $"NET-{DateTime.UtcNow:yyyyMMddHHmmss}-{Guid.NewGuid().ToString("N")[..4].ToUpperInvariant()}",
            ClientId = request.ClientId,
            ClientName = request.ClientName.Trim(),
            SatPaymentForm = "17", // Legacy brwNeteoClienteProveedor.aspx.cs locks SAT payment form 17 (Compensación).
            ExchangeRate = request.ExchangeRate,
            NettingDateUtc = (request.NettingDateUtc ?? DateTime.UtcNow).Date,
            Status = "PENDIENTE",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = actor
        };

        _dbContext.ClientVendorNettingHeaderRecords.Add(entity);
        await _dbContext.SaveChangesAsync(ct);
        return Result<ClientVendorNettingHeaderLegacyDto>.Success(MapNettingDto(entity));
    }

    public async Task<Result<ClientVendorNettingHeaderLegacyDto>> AddClientVendorNettingLineLegacyAsync(
        AddClientVendorNettingLineLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new AddClientVendorNettingLineLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<ClientVendorNettingHeaderLegacyDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR");

        var header = await _dbContext.ClientVendorNettingHeaderRecords
            .Include(h => h.Lines)
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.Id == request.NettingHeaderId, ct);
        if (header == null)
            return Result<ClientVendorNettingHeaderLegacyDto>.Failure("No se encontró el neteo especificado.", "NOT_FOUND");
        if (header.Status == "APLICADO" || !string.IsNullOrWhiteSpace(header.CfdiUuid))
            return Result<ClientVendorNettingHeaderLegacyDto>.Failure("El neteo está aplicado o timbrado y no puede modificarse.", "NETTING_LOCKED");

        // Legacy brwNeteoClienteProveedor.aspx.cs prevents adding invoices from a different client/vendor.
        if (request.PartyId != header.ClientId)
            return Result<ClientVendorNettingHeaderLegacyDto>.Failure("El cliente/proveedor de la factura es distinto al del neteo.", "MIXED_PARTY_NOT_ALLOWED");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var line = new ClientVendorNettingDocumentLineRecord
        {
            CompanyId = request.CompanyId,
            NettingHeaderId = header.Id,
            DocumentSide = request.DocumentSide,
            SourceDocumentId = request.SourceDocumentId,
            DocumentFolio = request.DocumentFolio.Trim().ToUpperInvariant(),
            PartyId = request.PartyId,
            RemainingBalanceBefore = request.RemainingBalanceBefore,
            AppliedAmount = request.AppliedAmount,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = actor
        };

        header.Lines.Add(line);
        RecalculateNettingTotals(header);
        header.UpdatedAtUtc = DateTime.UtcNow;
        header.UpdatedBy = actor;
        await _dbContext.SaveChangesAsync(ct);

        return Result<ClientVendorNettingHeaderLegacyDto>.Success(MapNettingDto(header));
    }

    public async Task<Result<ClientVendorNettingHeaderLegacyDto>> ApplyClientVendorNettingLegacyAsync(
        int companyId,
        int nettingHeaderId,
        string? user = null,
        CancellationToken ct = default)
    {
        var header = await LoadHeaderForTransitionAsync(companyId, nettingHeaderId, ct);
        if (header == null)
            return Result<ClientVendorNettingHeaderLegacyDto>.Failure("No se encontró el neteo.", "NOT_FOUND");
        if (!header.Lines.Any(l => !l.IsDeleted))
            return Result<ClientVendorNettingHeaderLegacyDto>.Failure("Debe relacionar al menos un documento para aplicar el neteo.", "NO_APPLIED_LINES");
        if (header.Status == "APLICADO")
            return Result<ClientVendorNettingHeaderLegacyDto>.Failure("El neteo ya fue aplicado.", "NETTING_LOCKED");

        RecalculateNettingTotals(header);
        header.Status = "APLICADO";
        header.UpdatedAtUtc = DateTime.UtcNow;
        header.UpdatedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        await _dbContext.SaveChangesAsync(ct);
        return Result<ClientVendorNettingHeaderLegacyDto>.Success(MapNettingDto(header));
    }

    public async Task<Result<ClientVendorNettingHeaderLegacyDto>> UnapplyClientVendorNettingLegacyAsync(
        int companyId,
        int nettingHeaderId,
        string? user = null,
        CancellationToken ct = default)
    {
        var header = await LoadHeaderForTransitionAsync(companyId, nettingHeaderId, ct);
        if (header == null)
            return Result<ClientVendorNettingHeaderLegacyDto>.Failure("No se encontró el neteo.", "NOT_FOUND");
        if (!string.IsNullOrWhiteSpace(header.CfdiUuid))
            return Result<ClientVendorNettingHeaderLegacyDto>.Failure("No se puede desaplicar un neteo timbrado.", "CANNOT_UNAPPLY_STAMPED_NETTING");
        if (header.Status != "APLICADO")
            return Result<ClientVendorNettingHeaderLegacyDto>.Failure("El neteo debe estar APLICADO para desaplicarse.", "INVALID_NETTING_STATUS");

        header.Status = "PENDIENTE";
        header.UpdatedAtUtc = DateTime.UtcNow;
        header.UpdatedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        await _dbContext.SaveChangesAsync(ct);
        return Result<ClientVendorNettingHeaderLegacyDto>.Success(MapNettingDto(header));
    }

    public async Task<Result<ClientVendorNettingHeaderLegacyDto>> StampClientVendorNettingLegacyAsync(
        int companyId,
        int nettingHeaderId,
        string? user = null,
        CancellationToken ct = default)
    {
        var header = await LoadHeaderForTransitionAsync(companyId, nettingHeaderId, ct);
        if (header == null)
            return Result<ClientVendorNettingHeaderLegacyDto>.Failure("No se encontró el neteo.", "NOT_FOUND");
        if (header.Status != "APLICADO")
            return Result<ClientVendorNettingHeaderLegacyDto>.Failure("Debe aplicar el neteo antes de sellar y timbrar.", "INVALID_NETTING_STATUS");
        if (!string.IsNullOrWhiteSpace(header.CfdiUuid))
            return Result<ClientVendorNettingHeaderLegacyDto>.Failure("El neteo ya cuenta con UUID timbrado.", "ALREADY_STAMPED");

        header.CfdiUuid = Guid.NewGuid().ToString().ToUpperInvariant();
        header.PolicyId = header.Id + 50000;
        header.UpdatedAtUtc = DateTime.UtcNow;
        header.UpdatedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        await _dbContext.SaveChangesAsync(ct);
        return Result<ClientVendorNettingHeaderLegacyDto>.Success(MapNettingDto(header));
    }

    public async Task<Result<ClientVendorNettingHeaderLegacyDto>> CancelClientVendorNettingLegacyAsync(
        int companyId,
        int nettingHeaderId,
        string? user = null,
        CancellationToken ct = default)
    {
        var header = await LoadHeaderForTransitionAsync(companyId, nettingHeaderId, ct);
        if (header == null)
            return Result<ClientVendorNettingHeaderLegacyDto>.Failure("No se encontró el neteo.", "NOT_FOUND");
        if (string.IsNullOrWhiteSpace(header.CfdiUuid))
            return Result<ClientVendorNettingHeaderLegacyDto>.Failure("El neteo no está timbrado para cancelación SAT.", "NOT_STAMPED_FOR_CANCEL");

        header.Status = "CANCELADO";
        header.CancellationMotivo = "03";
        header.UpdatedAtUtc = DateTime.UtcNow;
        header.UpdatedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        await _dbContext.SaveChangesAsync(ct);
        return Result<ClientVendorNettingHeaderLegacyDto>.Success(MapNettingDto(header));
    }

    private Task<ClientVendorNettingHeaderRecord?> LoadHeaderForTransitionAsync(int companyId, int nettingHeaderId, CancellationToken ct) =>
        _dbContext.ClientVendorNettingHeaderRecords
            .Include(h => h.Lines)
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == companyId && x.Id == nettingHeaderId, ct);

    private static void RecalculateNettingTotals(ClientVendorNettingHeaderRecord h)
    {
        h.TotalCustomerApplied = h.Lines.Where(l => !l.IsDeleted && l.DocumentSide == "COMPROBANTE_FISCAL").Sum(l => l.AppliedAmount);
        h.TotalVendorApplied = h.Lines.Where(l => !l.IsDeleted && l.DocumentSide == "FACTURA_COMPRA").Sum(l => l.AppliedAmount);
    }

    private static VinTripConsolidationMonitorLegacyDto MapVinConsolDto(VinTripConsolidationMonitorRecord e) =>
        new(
            e.Id, e.CompanyId, e.VinId, e.VinSeriesNumber, e.BitacoraFolio, e.AssignmentFolio,
            e.CustomerName, e.OriginName, e.DestinationName, e.FreightAmount, e.ConsolidationStatus, e.DispatchedAtUtc);

    private static ClientVendorNettingHeaderLegacyDto MapNettingDto(ClientVendorNettingHeaderRecord e)
    {
        var hasUuid = !string.IsNullOrWhiteSpace(e.CfdiUuid);
        return new ClientVendorNettingHeaderLegacyDto(
            e.Id, e.CompanyId, e.NettingToken, e.ClientId, e.ClientName, e.SatPaymentForm, e.ExchangeRate,
            e.NettingDateUtc, e.Status, e.TotalCustomerApplied, e.TotalVendorApplied, e.CfdiUuid,
            e.PolicyId, e.CancellationMotivo,
            e.Status != "APLICADO" && !hasUuid && e.Status != "CANCELADO",
            e.Status == "APLICADO" && !hasUuid,
            e.Status == "APLICADO" && !hasUuid,
            e.Lines.Where(l => !l.IsDeleted).Select(l => new ClientVendorNettingLineLegacyDto(
                l.Id, l.DocumentSide, l.SourceDocumentId, l.DocumentFolio, l.PartyId, l.RemainingBalanceBefore, l.AppliedAmount)).ToList());
    }
}
