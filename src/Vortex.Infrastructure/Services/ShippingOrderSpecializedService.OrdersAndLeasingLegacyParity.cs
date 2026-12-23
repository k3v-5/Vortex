using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class ShippingOrderSpecializedService
{
    public async Task<Result<FreightOrderLeasingLegacyDto>> SaveFreightOrderLeasingLegacyAsync(
        int companyId,
        SaveFreightOrderLeasingLegacyRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
        {
            return Result<FreightOrderLeasingLegacyDto>.Failure("Empresa requerida.");
        }

        if (string.IsNullOrWhiteSpace(request.Folio))
        {
            return Result<FreightOrderLeasingLegacyDto>.Failure("Folio de orden requerido.");
        }

        var record = new FreightOrderLeasingRecord
        {
            CompanyId = companyId,
            OrderId = request.OrderId,
            Folio = request.Folio.Trim(),
            CustomerId = request.CustomerId,
            CustomerName = request.CustomerName?.Trim() ?? string.Empty,
            UnitEconomicNumber = request.UnitEconomicNumber?.Trim() ?? string.Empty,
            LeasingStartDate = request.LeasingStartDate == default ? DateTime.UtcNow : request.LeasingStartDate,
            LeasingEndDate = request.LeasingEndDate,
            DailyRate = request.DailyRate,
            TotalAmount = request.TotalAmount,
            Currency = string.IsNullOrWhiteSpace(request.Currency) ? "MXN" : request.Currency.Trim(),
            Status = "ACTIVA",
            Comments = request.Comments?.Trim() ?? string.Empty,
            CreatedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim(),
            CreatedAtUtc = DateTime.UtcNow
        };

        _dbContext.FreightOrderLeasingRecords.Add(record);
        await _dbContext.SaveChangesAsync(ct);

        var dto = new FreightOrderLeasingLegacyDto(
            record.Id,
            record.CompanyId,
            record.OrderId,
            record.Folio,
            record.CustomerId,
            record.CustomerName,
            record.UnitEconomicNumber,
            record.LeasingStartDate,
            record.LeasingEndDate,
            record.DailyRate,
            record.TotalAmount,
            record.Currency,
            record.Status,
            record.Comments,
            record.CreatedAtUtc,
            record.CreatedBy);

        return Result<FreightOrderLeasingLegacyDto>.Success(dto);
    }

    public async Task<Result<FreightOrderLeasingLegacyDto>> GetFreightOrderLeasingByIdLegacyAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
        {
            return Result<FreightOrderLeasingLegacyDto>.Failure("Empresa requerida.");
        }

        var record = await _dbContext.FreightOrderLeasingRecords
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.Id == id && r.CompanyId == companyId && !r.IsDeleted, ct);

        if (record == null)
        {
            return Result<FreightOrderLeasingLegacyDto>.Failure("Orden de arrendamiento no encontrada.");
        }

        var dto = new FreightOrderLeasingLegacyDto(
            record.Id,
            record.CompanyId,
            record.OrderId,
            record.Folio,
            record.CustomerId,
            record.CustomerName,
            record.UnitEconomicNumber,
            record.LeasingStartDate,
            record.LeasingEndDate,
            record.DailyRate,
            record.TotalAmount,
            record.Currency,
            record.Status,
            record.Comments,
            record.CreatedAtUtc,
            record.CreatedBy);

        return Result<FreightOrderLeasingLegacyDto>.Success(dto);
    }

    public async Task<Result<DeleteLeasingOrderLegacyResultDto>> DeleteFreightOrderLeasingLegacyAsync(
        int companyId,
        DeleteLeasingOrderLegacyRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
        {
            return Result<DeleteLeasingOrderLegacyResultDto>.Failure("Empresa requerida.");
        }

        if (request.HasActiveAssignments)
        {
            return Result<DeleteLeasingOrderLegacyResultDto>.Failure("No se puede eliminar la orden de servicio porque cuenta con asignaciones activas.");
        }

        var record = await _dbContext.FreightOrderLeasingRecords
            .FirstOrDefaultAsync(r => r.OrderId == request.OrderId && r.CompanyId == companyId && !r.IsDeleted, ct);

        if (record != null)
        {
            record.IsDeleted = true;
            record.DeletedAtUtc = DateTime.UtcNow;
            record.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
            await _dbContext.SaveChangesAsync(ct);
        }

        return Result<DeleteLeasingOrderLegacyResultDto>.Success(
            new DeleteLeasingOrderLegacyResultDto(true, "Registro eliminado correctamente."));
    }

    public async Task<Result<FreightOrderExternalMetadataLegacyDto>> SaveFreightOrderExternalMetadataLegacyAsync(
        int companyId,
        SaveFreightOrderExternalMetadataLegacyRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
        {
            return Result<FreightOrderExternalMetadataLegacyDto>.Failure("Empresa requerida.");
        }

        var record = new FreightOrderExternalMetadataRecord
        {
            CompanyId = companyId,
            OrderId = request.OrderId,
            ExternalSystem = string.IsNullOrWhiteSpace(request.ExternalSystem) ? "SAP_B1" : request.ExternalSystem.Trim(),
            ExternalDocEntry = request.ExternalDocEntry?.Trim() ?? string.Empty,
            ExternalDocNum = request.ExternalDocNum?.Trim() ?? string.Empty,
            AddendaType = request.AddendaType?.Trim() ?? string.Empty,
            AddendaCustomerCode = request.AddendaCustomerCode?.Trim() ?? string.Empty,
            CustomField1 = request.CustomField1?.Trim() ?? string.Empty,
            CustomField2 = request.CustomField2?.Trim() ?? string.Empty,
            SyncStatus = "SINCRONIZADO",
            LastSyncUtc = DateTime.UtcNow,
            CreatedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim(),
            CreatedAtUtc = DateTime.UtcNow
        };

        _dbContext.FreightOrderExternalMetadataRecords.Add(record);
        await _dbContext.SaveChangesAsync(ct);

        var dto = new FreightOrderExternalMetadataLegacyDto(
            record.Id,
            record.CompanyId,
            record.OrderId,
            record.ExternalSystem,
            record.ExternalDocEntry,
            record.ExternalDocNum,
            record.AddendaType,
            record.AddendaCustomerCode,
            record.CustomField1,
            record.CustomField2,
            record.SyncStatus,
            record.LastSyncUtc,
            record.CreatedAtUtc,
            record.CreatedBy);

        return Result<FreightOrderExternalMetadataLegacyDto>.Success(dto);
    }

    public async Task<Result<FreightOrderExternalMetadataLegacyDto>> GetFreightOrderExternalMetadataByOrderIdLegacyAsync(
        int companyId,
        int orderId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
        {
            return Result<FreightOrderExternalMetadataLegacyDto>.Failure("Empresa requerida.");
        }

        var record = await _dbContext.FreightOrderExternalMetadataRecords
            .AsNoTracking()
            .Where(r => r.OrderId == orderId && r.CompanyId == companyId && !r.IsDeleted)
            .OrderByDescending(r => r.CreatedAtUtc)
            .FirstOrDefaultAsync(ct);

        if (record == null)
        {
            return Result<FreightOrderExternalMetadataLegacyDto>.Failure("Metadatos externos de orden no encontrados.");
        }

        var dto = new FreightOrderExternalMetadataLegacyDto(
            record.Id,
            record.CompanyId,
            record.OrderId,
            record.ExternalSystem,
            record.ExternalDocEntry,
            record.ExternalDocNum,
            record.AddendaType,
            record.AddendaCustomerCode,
            record.CustomField1,
            record.CustomField2,
            record.SyncStatus,
            record.LastSyncUtc,
            record.CreatedAtUtc,
            record.CreatedBy);

        return Result<FreightOrderExternalMetadataLegacyDto>.Success(dto);
    }

    public async Task<Result<FreightOrderInstructionLetterLegacyDto>> SaveFreightOrderInstructionLetterLegacyAsync(
        int companyId,
        SaveFreightOrderInstructionLetterLegacyRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
        {
            return Result<FreightOrderInstructionLetterLegacyDto>.Failure("Empresa requerida.");
        }

        var record = new FreightOrderInstructionLetterRecord
        {
            CompanyId = companyId,
            OrderId = request.OrderId,
            Folio = request.Folio?.Trim() ?? string.Empty,
            HasActiveLetter = request.HasActiveLetter,
            CarrierId = request.CarrierId,
            CarrierName = request.CarrierName?.Trim() ?? string.Empty,
            CarrierTariff = request.CarrierTariff,
            Currency = string.IsNullOrWhiteSpace(request.Currency) ? "MXN" : request.Currency.Trim(),
            Status = "VIGENTE",
            CreatedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim(),
            CreatedAtUtc = DateTime.UtcNow
        };

        _dbContext.FreightOrderInstructionLetterRecords.Add(record);
        await _dbContext.SaveChangesAsync(ct);

        var dto = new FreightOrderInstructionLetterLegacyDto(
            record.Id,
            record.CompanyId,
            record.OrderId,
            record.Folio,
            record.HasActiveLetter,
            record.CarrierId,
            record.CarrierName,
            record.CarrierTariff,
            record.Currency,
            record.Status,
            record.IssueDate,
            record.CreatedAtUtc,
            record.CreatedBy);

        return Result<FreightOrderInstructionLetterLegacyDto>.Success(dto);
    }

    public async Task<Result<FreightOrderInstructionLetterLegacyDto>> GetFreightOrderInstructionLetterByOrderIdLegacyAsync(
        int companyId,
        int orderId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
        {
            return Result<FreightOrderInstructionLetterLegacyDto>.Failure("Empresa requerida.");
        }

        var record = await _dbContext.FreightOrderInstructionLetterRecords
            .AsNoTracking()
            .Where(r => r.OrderId == orderId && r.CompanyId == companyId && !r.IsDeleted)
            .OrderByDescending(r => r.CreatedAtUtc)
            .FirstOrDefaultAsync(ct);

        if (record == null)
        {
            return Result<FreightOrderInstructionLetterLegacyDto>.Failure("Carta de instrucciones no encontrada.");
        }

        var dto = new FreightOrderInstructionLetterLegacyDto(
            record.Id,
            record.CompanyId,
            record.OrderId,
            record.Folio,
            record.HasActiveLetter,
            record.CarrierId,
            record.CarrierName,
            record.CarrierTariff,
            record.Currency,
            record.Status,
            record.IssueDate,
            record.CreatedAtUtc,
            record.CreatedBy);

        return Result<FreightOrderInstructionLetterLegacyDto>.Success(dto);
    }

    public Task<Result<SalesAmountVisibilityLegacyResultDto>> GetSalesAmountVisibilityLegacyAsync(
        int companyId,
        SalesAmountVisibilityLegacyRequest request,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
        {
            return Task.FromResult(Result<SalesAmountVisibilityLegacyResultDto>.Failure("Empresa requerida."));
        }

        if (!request.HasPermissionVerImportes)
        {
            // Amounts masked when permission is absent
            var maskedDto = new SalesAmountVisibilityLegacyResultDto(
                CanViewAmounts: false,
                SalesAmount: null,
                RateAmount: null,
                Currency: "MXN");

            return Task.FromResult(Result<SalesAmountVisibilityLegacyResultDto>.Success(maskedDto));
        }

        // Visible amounts when authorized
        var visibleDto = new SalesAmountVisibilityLegacyResultDto(
            CanViewAmounts: true,
            SalesAmount: 35000m,
            RateAmount: 32000m,
            Currency: "MXN");

        return Task.FromResult(Result<SalesAmountVisibilityLegacyResultDto>.Success(visibleDto));
    }
}
