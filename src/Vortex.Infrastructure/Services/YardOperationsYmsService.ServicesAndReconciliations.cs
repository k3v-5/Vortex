using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.YardOperationsYms.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class YardOperationsYmsService
{
    public async Task<Result<List<YardServiceCatalogDto>>> GetYardServiceCatalogsAsync(CancellationToken ct = default)
    {
        var companyId = _dbContext.CurrentCompanyId != 0 ? _dbContext.CurrentCompanyId : 1;

        var catalogs = await _dbContext.YardServiceCatalogs
            .Where(c => c.CompanyId == companyId)
            .OrderBy(c => c.ServiceCode)
            .ToListAsync(ct);

        var dtos = catalogs.Select(c => new YardServiceCatalogDto(
            c.Id,
            c.CompanyId,
            c.ServiceCode,
            c.Name,
            c.Description,
            c.UnitOfMeasure,
            c.BasePrice,
            c.IsTaxable,
            c.Status
        )).ToList();

        return Result<List<YardServiceCatalogDto>>.Success(dtos);
    }

    public async Task<Result<YardServiceCatalogDto>> CreateYardServiceCatalogAsync(CreateYardServiceCatalogRequest request, CancellationToken ct = default)
    {
        var companyId = _dbContext.CurrentCompanyId != 0 ? _dbContext.CurrentCompanyId : 1;

        var exists = await _dbContext.YardServiceCatalogs.AnyAsync(c => c.CompanyId == companyId && c.ServiceCode == request.ServiceCode, ct);
        if (exists)
            return Result<YardServiceCatalogDto>.Failure($"Ya existe un servicio con la clave {request.ServiceCode}.");

        var item = new YardServiceCatalog
        {
            CompanyId = companyId,
            ServiceCode = request.ServiceCode,
            Name = request.Name,
            Description = request.Description,
            UnitOfMeasure = request.UnitOfMeasure,
            BasePrice = request.BasePrice,
            IsTaxable = request.IsTaxable,
            Status = "ACTIVE",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "API_USER"
        };

        _dbContext.YardServiceCatalogs.Add(item);
        await _dbContext.SaveChangesAsync(ct);

        var dto = new YardServiceCatalogDto(
            item.Id,
            item.CompanyId,
            item.ServiceCode,
            item.Name,
            item.Description,
            item.UnitOfMeasure,
            item.BasePrice,
            item.IsTaxable,
            item.Status
        );

        return Result<YardServiceCatalogDto>.Success(dto);
    }

    public async Task<Result<List<YardServiceExecutionDto>>> GetYardServiceExecutionsAsync(int? terminalId, CancellationToken ct = default)
    {
        var companyId = _dbContext.CurrentCompanyId != 0 ? _dbContext.CurrentCompanyId : 1;

        var query = _dbContext.YardServiceExecutions.Where(e => e.CompanyId == companyId);
        if (terminalId.HasValue && terminalId.Value > 0)
            query = query.Where(e => e.TerminalId == terminalId.Value);

        var list = await query.OrderByDescending(e => e.ExecutionDateUtc).ToListAsync(ct);

        var dtos = list.Select(e => new YardServiceExecutionDto(
            e.Id,
            e.CompanyId,
            e.TerminalId,
            e.ServiceCatalogId,
            e.ServiceCode,
            e.ServiceName,
            e.TargetVehicleEconomicNumber,
            e.Quantity,
            e.UnitPrice,
            e.TotalCost,
            e.PerformedByOperatorName,
            e.ExecutionDateUtc,
            e.Status,
            e.Notes ?? string.Empty
        )).ToList();

        return Result<List<YardServiceExecutionDto>>.Success(dtos);
    }

    public async Task<Result<YardServiceExecutionDto>> ProcessYardServiceAsync(ExecuteYardServiceRequest request, CancellationToken ct = default)
    {
        var companyId = _dbContext.CurrentCompanyId != 0 ? _dbContext.CurrentCompanyId : 1;

        var catalog = await _dbContext.YardServiceCatalogs.FirstOrDefaultAsync(c => c.Id == request.ServiceCatalogId && c.CompanyId == companyId, ct);
        if (catalog == null)
            return Result<YardServiceExecutionDto>.Failure($"Servicio de catálogo con ID {request.ServiceCatalogId} no encontrado.");

        var total = Math.Round(catalog.BasePrice * request.Quantity, 2);

        var execution = new YardServiceExecution
        {
            CompanyId = companyId,
            TerminalId = request.TerminalId,
            ServiceCatalogId = catalog.Id,
            ServiceCode = catalog.ServiceCode,
            ServiceName = catalog.Name,
            TargetVehicleEconomicNumber = request.TargetVehicleEconomicNumber,
            Quantity = request.Quantity,
            UnitPrice = catalog.BasePrice,
            TotalCost = total,
            PerformedByOperatorName = request.PerformedByOperatorName,
            ExecutionDateUtc = DateTime.UtcNow,
            Status = "COMPLETED",
            Notes = request.Notes,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "API_USER"
        };

        _dbContext.YardServiceExecutions.Add(execution);
        await _dbContext.SaveChangesAsync(ct);

        var dto = new YardServiceExecutionDto(
            execution.Id,
            execution.CompanyId,
            execution.TerminalId,
            execution.ServiceCatalogId,
            execution.ServiceCode,
            execution.ServiceName,
            execution.TargetVehicleEconomicNumber,
            execution.Quantity,
            execution.UnitPrice,
            execution.TotalCost,
            execution.PerformedByOperatorName,
            execution.ExecutionDateUtc,
            execution.Status,
            execution.Notes
        );

        return Result<YardServiceExecutionDto>.Success(dto);
    }

    public async Task<Result<List<YardInventoryCheckRecordDto>>> GetInventoryChecksAsync(int stayRecordId, CancellationToken ct = default)
    {
        var companyId = _dbContext.CurrentCompanyId != 0 ? _dbContext.CurrentCompanyId : 1;

        var checks = await _dbContext.YardInventoryCheckRecords
            .Where(c => c.CompanyId == companyId && c.StayRecordId == stayRecordId)
            .OrderByDescending(c => c.InspectionDateUtc)
            .ToListAsync(ct);

        var dtos = checks.Select(c => new YardInventoryCheckRecordDto(
            c.Id,
            c.CompanyId,
            c.StayRecordId,
            c.CheckFolio,
            c.InspectorName,
            c.CabinClean,
            c.TiresPressureOk,
            c.LightsFunctioning,
            c.CargoSealsIntact,
            c.TarpaulinsTiedOk,
            c.HazmatPlacardsValid,
            c.CipatPointsVerified,
            c.ResultEvaluation,
            c.Observations ?? string.Empty,
            c.InspectionDateUtc
        )).ToList();

        return Result<List<YardInventoryCheckRecordDto>>.Success(dtos);
    }

    public async Task<Result<YardInventoryCheckRecordDto>> CreateInventoryCheckRecordAsync(CreateInventoryCheckRecordRequest request, CancellationToken ct = default)
    {
        var companyId = _dbContext.CurrentCompanyId != 0 ? _dbContext.CurrentCompanyId : 1;

        var stay = await _dbContext.YardVehicleStayRecords.FirstOrDefaultAsync(s => s.Id == request.StayRecordId && s.CompanyId == companyId, ct);
        if (stay == null)
            return Result<YardInventoryCheckRecordDto>.Failure($"Estancia con ID {request.StayRecordId} no encontrada.");

        var count = await _dbContext.YardInventoryCheckRecords.CountAsync(c => c.CompanyId == companyId, ct) + 1;
        var folio = $"CHK-{DateTime.UtcNow:yyyy}-{count:D4}";

        var check = new YardInventoryCheckRecord
        {
            CompanyId = companyId,
            StayRecordId = request.StayRecordId,
            CheckFolio = folio,
            InspectorName = request.InspectorName,
            CabinClean = request.CabinClean,
            TiresPressureOk = request.TiresPressureOk,
            LightsFunctioning = request.LightsFunctioning,
            CargoSealsIntact = request.CargoSealsIntact,
            TarpaulinsTiedOk = request.TarpaulinsTiedOk,
            HazmatPlacardsValid = request.HazmatPlacardsValid,
            CipatPointsVerified = request.CipatPointsVerified,
            ResultEvaluation = request.ResultEvaluation,
            Observations = request.Observations,
            InspectionDateUtc = DateTime.UtcNow,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "API_USER"
        };

        _dbContext.YardInventoryCheckRecords.Add(check);

        stay.HasCipatInspection = request.ResultEvaluation == "APPROVED";

        await _dbContext.SaveChangesAsync(ct);

        var dto = new YardInventoryCheckRecordDto(
            check.Id,
            check.CompanyId,
            check.StayRecordId,
            check.CheckFolio,
            check.InspectorName,
            check.CabinClean,
            check.TiresPressureOk,
            check.LightsFunctioning,
            check.CargoSealsIntact,
            check.TarpaulinsTiedOk,
            check.HazmatPlacardsValid,
            check.CipatPointsVerified,
            check.ResultEvaluation,
            check.Observations,
            check.InspectionDateUtc
        );

        return Result<YardInventoryCheckRecordDto>.Success(dto);
    }

    public async Task<Result<List<YardManeuverInvoiceReconciliationDto>>> GetManeuverInvoiceReconciliationsAsync(CancellationToken ct = default)
    {
        var companyId = _dbContext.CurrentCompanyId != 0 ? _dbContext.CurrentCompanyId : 1;

        var list = await _dbContext.YardManeuverInvoiceReconciliations
            .Where(r => r.CompanyId == companyId)
            .OrderByDescending(r => r.ReconciliationDateUtc)
            .ToListAsync(ct);

        var dtos = list.Select(r => new YardManeuverInvoiceReconciliationDto(
            r.Id,
            r.CompanyId,
            r.ManeuverVoucherId,
            r.VoucherFolio,
            r.VendorTaxIdRfc,
            r.VendorLegalName,
            r.InvoiceUuid,
            r.InvoiceSeriesFolio,
            r.VoucherAmount,
            r.InvoicedAmount,
            r.VarianceAmount,
            r.ReconciliationStatus,
            r.ReconciledByUserName,
            r.DigitalToken,
            r.ReconciliationDateUtc
        )).ToList();

        return Result<List<YardManeuverInvoiceReconciliationDto>>.Success(dtos);
    }

    public async Task<Result<YardManeuverInvoiceReconciliationDto>> ReconcileManeuverInvoiceAsync(ReconcileManeuverInvoiceRequest request, CancellationToken ct = default)
    {
        var companyId = _dbContext.CurrentCompanyId != 0 ? _dbContext.CurrentCompanyId : 1;

        var voucher = await _dbContext.YardManeuverVouchers.FirstOrDefaultAsync(v => v.Id == request.ManeuverVoucherId && v.CompanyId == companyId, ct);
        if (voucher == null)
            return Result<YardManeuverInvoiceReconciliationDto>.Failure($"Vale de maniobra {request.ManeuverVoucherId} no encontrado.");

        var variance = Math.Round(request.InvoicedAmount - voucher.TotalAmount, 2);

        var policy = _tenantPolicyProvider.GetPolicy<IYardYmsPolicy>(companyId);
        if (!policy.ValidateManeuverVoucherReconciliation(voucher.TotalAmount, request.InvoicedAmount, variance, out var validationError))
        {
            return Result<YardManeuverInvoiceReconciliationDto>.Failure($"Rechazo en conciliación SAT: {validationError}");
        }

        var digitalToken = GenerateHmacToken(request.InvoiceUuid, request.InvoicedAmount);

        var recon = new YardManeuverInvoiceReconciliation
        {
            CompanyId = companyId,
            ManeuverVoucherId = voucher.Id,
            VoucherFolio = voucher.VoucherFolio,
            VendorTaxIdRfc = request.VendorTaxIdRfc,
            VendorLegalName = request.VendorLegalName,
            InvoiceUuid = request.InvoiceUuid,
            InvoiceSeriesFolio = request.InvoiceSeriesFolio,
            VoucherAmount = voucher.TotalAmount,
            InvoicedAmount = request.InvoicedAmount,
            VarianceAmount = variance,
            ReconciliationStatus = "CONCILIATED",
            ReconciledByUserName = request.ReconciledByUserName,
            DigitalToken = digitalToken,
            ReconciliationDateUtc = DateTime.UtcNow,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "API_USER"
        };

        voucher.VoucherStatus = "INVOICED";

        _dbContext.YardManeuverInvoiceReconciliations.Add(recon);
        await _dbContext.SaveChangesAsync(ct);

        var dto = new YardManeuverInvoiceReconciliationDto(
            recon.Id,
            recon.CompanyId,
            recon.ManeuverVoucherId,
            recon.VoucherFolio,
            recon.VendorTaxIdRfc,
            recon.VendorLegalName,
            recon.InvoiceUuid,
            recon.InvoiceSeriesFolio,
            recon.VoucherAmount,
            recon.InvoicedAmount,
            recon.VarianceAmount,
            recon.ReconciliationStatus,
            recon.ReconciledByUserName,
            recon.DigitalToken,
            recon.ReconciliationDateUtc
        );

        return Result<YardManeuverInvoiceReconciliationDto>.Success(dto);
    }
}
