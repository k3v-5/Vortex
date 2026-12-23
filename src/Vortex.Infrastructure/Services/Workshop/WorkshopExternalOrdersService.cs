using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.Workshop;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services.Workshop;

public sealed class WorkshopExternalOrdersService
{
    private readonly VortexDbContext _dbContext;
    private readonly ITenantPolicyProvider _policyProvider;
    private readonly ITenantContext _tenantContext;
    private readonly IValidator<CreateExternalWorkshopOrderRequest> _externalOrderValidator;
    private readonly IValidator<AuthorizeExternalWorkshopOrderRequest> _authorizeExternalValidator;
    private readonly IValidator<StartWorkshopTaskTimeLogRequest> _timeLogValidator;

    public WorkshopExternalOrdersService(
        VortexDbContext dbContext,
        ITenantPolicyProvider policyProvider,
        ITenantContext tenantContext,
        IValidator<CreateExternalWorkshopOrderRequest> externalOrderValidator,
        IValidator<AuthorizeExternalWorkshopOrderRequest> authorizeExternalValidator,
        IValidator<StartWorkshopTaskTimeLogRequest> timeLogValidator)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        _policyProvider = policyProvider ?? throw new ArgumentNullException(nameof(policyProvider));
        _tenantContext = tenantContext ?? throw new ArgumentNullException(nameof(tenantContext));
        _externalOrderValidator = externalOrderValidator ?? throw new ArgumentNullException(nameof(externalOrderValidator));
        _authorizeExternalValidator = authorizeExternalValidator ?? throw new ArgumentNullException(nameof(authorizeExternalValidator));
        _timeLogValidator = timeLogValidator ?? throw new ArgumentNullException(nameof(timeLogValidator));
    }

    private int ResolveCompanyId(int? companyId)
    {
        if (companyId.HasValue && companyId.Value > 0)
            return companyId.Value;
        return _tenantContext.CurrentCompanyId != 0 ? _tenantContext.CurrentCompanyId : 0;
    }

    public async Task<Result<ExternalWorkshopOrderDto>> CreateExternalOrderAsync(CreateExternalWorkshopOrderRequest request, int? companyId = null, CancellationToken ct = default)
    {
        var validation = await _externalOrderValidator.ValidateAsync(request, ct);
        if (!validation.IsValid)
        {
            var errors = string.Join("; ", validation.Errors.Select(e => e.ErrorMessage));
            return Result<ExternalWorkshopOrderDto>.Failure($"Validación fallida: {errors}");
        }

        int targetCompanyId = ResolveCompanyId(companyId);
        string folio = $"OS-EXT-{DateTime.UtcNow.Year}-{DateTime.UtcNow.Ticks % 100000:D5}";

        var order = new ExternalWorkshopOrder
        {
            CompanyId = targetCompanyId,
            ExternalOrderFolio = folio,
            UnitId = request.UnitId,
            EconomicNumber = request.EconomicNumber.Trim().ToUpperInvariant(),
            CurrentOdometerKm = request.CurrentOdometerKm,
            VendorSupplierId = request.VendorSupplierId,
            VendorSupplierName = request.VendorSupplierName.Trim(),
            VendorRfc = request.VendorRfc.Trim().ToUpperInvariant(),
            VendorContactPhone = request.VendorContactPhone?.Trim() ?? string.Empty,
            BreakdownLocation = request.BreakdownLocation?.Trim() ?? string.Empty,
            FailureDescription = request.FailureDescription.Trim(),
            QuotedAmount = request.QuotedAmount,
            AuthorizedAmount = 0m,
            ServiceDateUtc = request.ServiceDateUtc,
            PromisedDeliveryDateUtc = request.PromisedDeliveryDateUtc,
            Status = ExternalWorkOrderStatus.Cotizado,
            AuthorizedByUser = string.Empty,
            AuthorizationDigitalSealSha256 = string.Empty,
            Notes = request.Notes?.Trim() ?? string.Empty,
            CreatedBy = "SYSTEM"
        };

        _dbContext.ExternalWorkshopOrders.Add(order);
        await _dbContext.SaveChangesAsync(ct);

        return Result<ExternalWorkshopOrderDto>.Success(MapToExternalOrderDto(order));
    }

    public async Task<Result<IReadOnlyList<ExternalWorkshopOrderDto>>> GetExternalOrdersAsync(int? companyId = null, CancellationToken ct = default)
    {
        int targetCompanyId = ResolveCompanyId(companyId);

        var list = await _dbContext.ExternalWorkshopOrders
            .AsNoTracking()
            .Where(o => o.CompanyId == targetCompanyId)
            .OrderByDescending(o => o.ServiceDateUtc)
            .ToListAsync(ct);

        return Result<IReadOnlyList<ExternalWorkshopOrderDto>>.Success(list.Select(MapToExternalOrderDto).ToList());
    }

    public async Task<Result<ExternalWorkshopOrderDto>> GetExternalOrderByIdAsync(int id, int? companyId = null, CancellationToken ct = default)
    {
        int targetCompanyId = ResolveCompanyId(companyId);

        var order = await _dbContext.ExternalWorkshopOrders
            .AsNoTracking()
            .FirstOrDefaultAsync(o => o.Id == id && o.CompanyId == targetCompanyId, ct);

        if (order == null)
            return Result<ExternalWorkshopOrderDto>.Failure($"La orden de servicio externa con ID {id} no existe.");

        return Result<ExternalWorkshopOrderDto>.Success(MapToExternalOrderDto(order));
    }

    public async Task<Result<ExternalWorkshopOrderDto>> AuthorizeExternalOrderAsync(int id, AuthorizeExternalWorkshopOrderRequest request, int? companyId = null, CancellationToken ct = default)
    {
        var validation = await _authorizeExternalValidator.ValidateAsync(request, ct);
        if (!validation.IsValid)
        {
            var errors = string.Join("; ", validation.Errors.Select(e => e.ErrorMessage));
            return Result<ExternalWorkshopOrderDto>.Failure($"Validación fallida: {errors}");
        }

        int targetCompanyId = ResolveCompanyId(companyId);
        var policy = _policyProvider.GetPolicy<IWorkshopManagementPolicy>(targetCompanyId);

        var order = await _dbContext.ExternalWorkshopOrders
            .FirstOrDefaultAsync(o => o.Id == id && o.CompanyId == targetCompanyId, ct);

        if (order == null)
            return Result<ExternalWorkshopOrderDto>.Failure($"La orden externa con ID {id} no existe.");

        if (!policy.ValidateExternalOrderAuthorization(request.AuthorizedAmount, request.SecondAuthorizedByUser))
        {
            return Result<ExternalWorkshopOrderDto>.Failure(
                $"La política de la empresa requiere obligatoriamente una segunda autorización financiera para presupuestos superiores a ${policy.ExternalOrderAutoAuthorizationLimit:N2} MXN.");
        }

        order.AuthorizedAmount = request.AuthorizedAmount;
        order.AuthorizedByUser = request.AuthorizedByUser.Trim();
        order.SecondAuthorizedByUser = request.SecondAuthorizedByUser?.Trim();
        order.Status = ExternalWorkOrderStatus.Autorizado;

        string rawSignature = $"{order.CompanyId}|{order.ExternalOrderFolio}|{order.AuthorizedAmount}|{order.AuthorizedByUser}|{order.SecondAuthorizedByUser}|{DateTime.UtcNow:yyyyMMddHHmmss}";
        order.AuthorizationDigitalSealSha256 = Vortex.Common.Security.AuditDigestHelper.ComputeHexUpper(rawSignature);

        await _dbContext.SaveChangesAsync(ct);
        return Result<ExternalWorkshopOrderDto>.Success(MapToExternalOrderDto(order));
    }

    public async Task<Result<ExternalWorkshopOrderDto>> ReceiveExternalOrderAsync(int id, ReceiveExternalWorkshopOrderRequest request, int? companyId = null, CancellationToken ct = default)
    {
        int targetCompanyId = ResolveCompanyId(companyId);

        var order = await _dbContext.ExternalWorkshopOrders
            .FirstOrDefaultAsync(o => o.Id == id && o.CompanyId == targetCompanyId, ct);

        if (order == null)
            return Result<ExternalWorkshopOrderDto>.Failure($"La orden externa con ID {id} no existe.");

        order.ActualReceivedDateUtc = request.ActualReceivedDateUtc;
        order.ReceivingTechnician = request.ReceivingTechnician.Trim();
        order.InvoicedAmountFinal = request.InvoicedAmountFinal;
        order.AssociatedCxPInvoiceUuid = request.AssociatedCxPInvoiceUuid?.Trim();
        order.InspectionChecklistResult = request.InspectionChecklistResult.Trim();
        order.Status = ExternalWorkOrderStatus.RecibidoConforme;
        if (!string.IsNullOrWhiteSpace(request.Notes))
        {
            order.Notes = request.Notes.Trim();
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<ExternalWorkshopOrderDto>.Success(MapToExternalOrderDto(order));
    }

    public async Task<Result<WorkshopMechanicTimeLogDto>> StartTaskTimeLogAsync(StartWorkshopTaskTimeLogRequest request, int? companyId = null, CancellationToken ct = default)
    {
        var validation = await _timeLogValidator.ValidateAsync(request, ct);
        if (!validation.IsValid)
        {
            var errors = string.Join("; ", validation.Errors.Select(e => e.ErrorMessage));
            return Result<WorkshopMechanicTimeLogDto>.Failure($"Validación fallida: {errors}");
        }

        int targetCompanyId = ResolveCompanyId(companyId);

        var task = await _dbContext.WorkshopStandardTasks
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == request.WorkshopStandardTaskId && t.CompanyId == targetCompanyId, ct);

        int allocatedMinutes = task?.StandardMinutes ?? 60;
        string taskName = task?.TaskName ?? "Tarea no catalogada";

        var log = new WorkshopMechanicTimeLog
        {
            CompanyId = targetCompanyId,
            WorkOrderId = request.WorkOrderId,
            WorkOrderFolio = request.WorkOrderFolio.Trim(),
            WorkshopStandardTaskId = request.WorkshopStandardTaskId,
            TaskName = taskName,
            MechanicEmployeeId = request.MechanicEmployeeId,
            MechanicEmployeeNumber = request.MechanicEmployeeNumber.Trim(),
            MechanicName = request.MechanicName.Trim(),
            AssistantMechanicName = request.AssistantMechanicName?.Trim(),
            StartDateTimeUtc = DateTime.UtcNow,
            StandardMinutesAllocated = allocatedMinutes,
            TaskStatus = WorkshopTaskStatus.EnProceso,
            DiagnosticNotes = request.DiagnosticNotes?.Trim() ?? string.Empty,
            CreatedBy = "KIOSK"
        };

        _dbContext.WorkshopMechanicTimeLogs.Add(log);
        await _dbContext.SaveChangesAsync(ct);

        return Result<WorkshopMechanicTimeLogDto>.Success(MapToTimeLogDto(log));
    }

    public async Task<Result<WorkshopMechanicTimeLogDto>> FinishTaskTimeLogAsync(int id, FinishWorkshopTaskTimeLogRequest request, int? companyId = null, CancellationToken ct = default)
    {
        int targetCompanyId = ResolveCompanyId(companyId);

        var log = await _dbContext.WorkshopMechanicTimeLogs
            .FirstOrDefaultAsync(l => l.Id == id && l.CompanyId == targetCompanyId, ct);

        if (log == null)
            return Result<WorkshopMechanicTimeLogDto>.Failure($"El registro de tiempo con ID {id} no existe.");

        log.EndDateTimeUtc = DateTime.UtcNow;
        var elapsed = (int)(log.EndDateTimeUtc.Value - log.StartDateTimeUtc).TotalMinutes;
        log.ActualMinutesElapsed = Math.Max(1, elapsed);
        log.TaskStatus = request.TaskStatus;
        if (!string.IsNullOrWhiteSpace(request.DiagnosticNotes))
        {
            log.DiagnosticNotes = request.DiagnosticNotes.Trim();
        }

        decimal efficiency = Math.Round(((decimal)log.StandardMinutesAllocated / log.ActualMinutesElapsed) * 100m, 2);
        log.EfficiencyPercentage = efficiency;

        await _dbContext.SaveChangesAsync(ct);
        return Result<WorkshopMechanicTimeLogDto>.Success(MapToTimeLogDto(log));
    }

    public async Task<Result<IReadOnlyList<WorkshopMechanicTimeLogDto>>> GetActiveTimeLogsAsync(int? companyId = null, CancellationToken ct = default)
    {
        int targetCompanyId = ResolveCompanyId(companyId);

        var list = await _dbContext.WorkshopMechanicTimeLogs
            .AsNoTracking()
            .Where(l => l.CompanyId == targetCompanyId && l.TaskStatus == WorkshopTaskStatus.EnProceso)
            .OrderByDescending(l => l.StartDateTimeUtc)
            .ToListAsync(ct);

        return Result<IReadOnlyList<WorkshopMechanicTimeLogDto>>.Success(list.Select(MapToTimeLogDto).ToList());
    }

    private static ExternalWorkshopOrderDto MapToExternalOrderDto(ExternalWorkshopOrder o) => new(
        o.Id,
        o.CompanyId,
        o.ExternalOrderFolio,
        o.UnitId,
        o.EconomicNumber,
        o.CurrentOdometerKm,
        o.VendorSupplierId,
        o.VendorSupplierName,
        o.VendorRfc,
        o.VendorContactPhone,
        o.BreakdownLocation,
        o.FailureDescription,
        o.QuotedAmount,
        o.AuthorizedAmount,
        o.ServiceDateUtc,
        o.PromisedDeliveryDateUtc,
        o.ActualReceivedDateUtc,
        o.ReceivingTechnician,
        o.AuthorizedByUser,
        o.SecondAuthorizedByUser,
        o.AuthorizationDigitalSealSha256,
        o.Status,
        o.AssociatedCxPInvoiceUuid,
        o.InvoicedAmountFinal,
        o.InspectionChecklistResult,
        o.Notes
    );

    private static WorkshopMechanicTimeLogDto MapToTimeLogDto(WorkshopMechanicTimeLog l) => new(
        l.Id,
        l.CompanyId,
        l.WorkOrderId,
        l.WorkOrderFolio,
        l.WorkshopStandardTaskId,
        l.TaskName,
        l.MechanicEmployeeId,
        l.MechanicEmployeeNumber,
        l.MechanicName,
        l.AssistantMechanicName,
        l.StartDateTimeUtc,
        l.EndDateTimeUtc,
        l.ActualMinutesElapsed,
        l.StandardMinutesAllocated,
        l.EfficiencyPercentage,
        l.TaskStatus,
        l.DiagnosticNotes
    );
}
