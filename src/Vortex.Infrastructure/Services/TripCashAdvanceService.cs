using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services;

public partial class TripCashAdvanceService : ITripCashAdvanceService
{
    private readonly VortexDbContext _dbContext;
    private readonly ITenantPolicyProvider _tenantPolicyProvider;
    private readonly ILogger<TripCashAdvanceService> _logger;
    private readonly ITenantContext? _tenantContext;

    public TripCashAdvanceService(
        VortexDbContext dbContext,
        ITenantPolicyProvider tenantPolicyProvider,
        ILogger<TripCashAdvanceService> logger,
        ITenantContext? tenantContext = null)
    {
        _dbContext = dbContext;
        _tenantPolicyProvider = tenantPolicyProvider;
        _logger = logger;
        _tenantContext = tenantContext;
    }

    public async Task<Result<TripCashAdvanceDisbursementDto>> RequestOperatorAdvanceAsync(
        CreateTripCashAdvanceDisbursementRequest request,
        CancellationToken cancellationToken = default)
    {
        var validator = new CreateTripCashAdvanceDisbursementRequestValidator();
        var validation = await validator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
        {
            return Result<TripCashAdvanceDisbursementDto>.Failure(validation.Errors[0].ErrorMessage);
        }

        var policy = _tenantPolicyProvider.GetPolicy<ITripCashAdvanceDisbursementPolicy>(request.CompanyId);

        var advance = new TripCashAdvanceDisbursement
        {
            CompanyId = request.CompanyId,
            AdvanceNumber = $"ADV-{DateTime.UtcNow:yyyyMMdd}-{Random.Shared.Next(1000, 9999)}",
            AssignmentOrderId = request.AssignmentOrderId,
            TripReference = request.TripReference,
            OperatorId = request.OperatorId,
            OperatorName = request.OperatorName,
            SecondaryOperatorId = request.SecondaryOperatorId,
            SecondaryOperatorName = request.SecondaryOperatorName,
            ConceptId = request.ConceptId,
            ConceptName = string.IsNullOrWhiteSpace(request.ConceptName) ? "ANTICIPO_GASTOS_VIAJE" : request.ConceptName,
            Amount = request.Amount,
            Currency = request.Currency,
            ExchangeRate = request.ExchangeRate <= 0 ? 1.0m : request.ExchangeRate,
            DisbursementMethod = request.DisbursementMethod,
            RecipientAccount = request.RecipientAccount,
            RecipientBank = request.RecipientBank,
            Status = "PENDIENTE",
            VoucherToken = Guid.NewGuid().ToString("N")[..12].ToUpper(),
            Notes = request.Notes,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "DISPATCH"
        };

        var policyResult = policy.ValidateCashAdvanceRequest(advance, request.EstimatedFreightAmount);
        if (!policyResult.IsValid)
        {
            return Result<TripCashAdvanceDisbursementDto>.Failure(policyResult.ErrorMessage ?? "Validación de política de anticipo rechazada.");
        }

        _dbContext.TripCashAdvanceDisbursements.Add(advance);

        _dbContext.CashAdvanceAuditLogs.Add(new CashAdvanceAuditLog
        {
            CompanyId = request.CompanyId,
            EntityName = nameof(TripCashAdvanceDisbursement),
            EntityId = 0,
            Action = "SOLICITUD_ANTICIPO",
            Details = $"Solicitud de anticipo {advance.AdvanceNumber} por ${advance.Amount:N2} {advance.Currency} para operador {advance.OperatorName}",
            PerformedBy = advance.CreatedBy,
            PerformedAtUtc = DateTime.UtcNow
        });

        await _dbContext.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Anticipo de operador {AdvanceNumber} registrado exitosamente para empresa {CompanyId}", advance.AdvanceNumber, request.CompanyId);
        return Result<TripCashAdvanceDisbursementDto>.Success(MapDisbursementToDto(advance));
    }

    public async Task<Result<TripCashAdvanceDisbursementDto>> AuthorizeOperatorAdvanceAsync(
        AuthorizeCashAdvanceRequest request,
        CancellationToken cancellationToken = default)
    {
        var validator = new AuthorizeCashAdvanceRequestValidator();
        var validation = await validator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
        {
            return Result<TripCashAdvanceDisbursementDto>.Failure(validation.Errors[0].ErrorMessage);
        }

        var advance = await _dbContext.TripCashAdvanceDisbursements
            .FirstOrDefaultAsync(x => x.Id == request.AdvanceId, cancellationToken);

        if (advance == null)
            return Result<TripCashAdvanceDisbursementDto>.Failure($"No se encontró el anticipo con ID {request.AdvanceId}.");

        if (request.Approve)
        {
            advance.Status = "AUTORIZADO";
            advance.AuthorizedBy = request.AuthorizedBy;
            advance.AuthorizedAtUtc = DateTime.UtcNow;
            advance.UpdatedAtUtc = DateTime.UtcNow;
            advance.UpdatedBy = request.AuthorizedBy;
        }
        else
        {
            advance.Status = "RECHAZADO";
            advance.Notes = $"Rechazado: {request.RejectionReason}";
            advance.UpdatedAtUtc = DateTime.UtcNow;
            advance.UpdatedBy = request.AuthorizedBy;
        }

        _dbContext.CashAdvanceAuditLogs.Add(new CashAdvanceAuditLog
        {
            CompanyId = advance.CompanyId,
            EntityName = nameof(TripCashAdvanceDisbursement),
            EntityId = advance.Id,
            Action = request.Approve ? "AUTORIZACION_ANTICIPO" : "RECHAZO_ANTICIPO",
            Details = request.Approve ? $"Anticipo {advance.AdvanceNumber} autorizado por {request.AuthorizedBy}" : $"Anticipo {advance.AdvanceNumber} rechazado: {request.RejectionReason}",
            PerformedBy = request.AuthorizedBy,
            PerformedAtUtc = DateTime.UtcNow
        });

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<TripCashAdvanceDisbursementDto>.Success(MapDisbursementToDto(advance));
    }

    public async Task<Result<List<TripCashAdvanceDisbursementDto>>> GetPendingDisbursementsAsync(
        int companyId,
        CancellationToken cancellationToken = default)
    {
        var items = await _dbContext.TripCashAdvanceDisbursements
            .Where(x => x.CompanyId == companyId && (x.Status == "PENDIENTE" || x.Status == "AUTORIZADO"))
            .OrderByDescending(x => x.CreatedAtUtc)
            .ToListAsync(cancellationToken);

        return Result<List<TripCashAdvanceDisbursementDto>>.Success(items.Select(MapDisbursementToDto).ToList());
    }

    public async Task<Result<string>> GenerateCashAdvanceVoucherAsync(
        int advanceId,
        CancellationToken cancellationToken = default)
    {
        var advance = await _dbContext.TripCashAdvanceDisbursements
            .FirstOrDefaultAsync(x => x.Id == advanceId, cancellationToken);

        if (advance == null)
            return Result<string>.Failure($"Anticipo {advanceId} no encontrado.");

        var policy = _tenantPolicyProvider.GetPolicy<ITripCashAdvanceDisbursementPolicy>(advance.CompanyId);

        var voucher = $@"=====================================================
 VALE DE ANTICIPO OPERATIVO DE VIAJE - Vortex
=====================================================
 Folio Anticipo : {advance.AdvanceNumber}
 Token Vale     : {advance.VoucherToken}
 Estatus        : {advance.Status}
-----------------------------------------------------
 Viaje / Bitácora: {advance.TripReference} (ID: {advance.AssignmentOrderId})
 Operador       : {advance.OperatorName} (ID: {advance.OperatorId})
 {(advance.SecondaryOperatorId.HasValue ? $"2do Operador   : {advance.SecondaryOperatorName}\n" : "")} Concepto       : {advance.ConceptName}
 Importe        : ${advance.Amount:N2} {advance.Currency}
 Método Pago    : {advance.DisbursementMethod} ({advance.RecipientBank} - {advance.RecipientAccount})
 Fecha Emisión  : {advance.CreatedAtUtc:dd/MM/yyyy HH:mm} UTC
 Autorizado Por : {advance.AuthorizedBy ?? "PENDIENTE"} ({advance.AuthorizedAtUtc:dd/MM/yyyy})
 Sello Digital  : {policy.SecurityStamp}
=====================================================";

        return Result<string>.Success(voucher);
    }

    public async Task<Result<TripCashAdvanceKpisDto>> GetKpisAsync(
        int companyId,
        CancellationToken cancellationToken = default)
    {
        var pendingAdvances = await _dbContext.TripCashAdvanceDisbursements
            .Where(x => x.CompanyId == companyId && x.Status == "PENDIENTE")
            .ToListAsync(cancellationToken);

        var firstDayOfMonth = new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month, 1, 0, 0, 0, DateTimeKind.Utc);
        var disbursedBatches = await _dbContext.TreasuryDisbursementBatches
            .Where(x => x.CompanyId == companyId && x.GeneratedAtUtc >= firstDayOfMonth)
            .ToListAsync(cancellationToken);

        var pendingVendors = await _dbContext.VendorSubcontractorAdvances
            .Where(x => x.CompanyId == companyId && x.AuthorizationStatus == "PENDIENTE")
            .ToListAsync(cancellationToken);

        var pendingTeams = await _dbContext.TeamDriverAdvanceSettlements
            .Where(x => x.CompanyId == companyId && x.Status == "PENDIENTE")
            .ToListAsync(cancellationToken);

        var activeFixedPolicies = await _dbContext.RouteFixedCashAdvancePolicies
            .CountAsync(x => x.CompanyId == companyId && x.IsActive, cancellationToken);

        var kpi = new TripCashAdvanceKpisDto(
            PendingOperatorAdvancesCount: pendingAdvances.Count,
            PendingOperatorAdvancesAmount: pendingAdvances.Sum(x => x.Amount),
            DisbursedBatchesThisMonthCount: disbursedBatches.Count,
            DisbursedBatchesThisMonthAmount: disbursedBatches.Sum(x => x.TotalAmount),
            PendingVendorAdvancesCount: pendingVendors.Count,
            PendingVendorAdvancesAmount: pendingVendors.Sum(x => x.Amount),
            TeamDriverSettlementsPendingCount: pendingTeams.Count,
            TeamDriverSettlementsPendingAmount: pendingTeams.Sum(x => x.TotalAdvanceAmount),
            ActiveFixedPoliciesCount: activeFixedPolicies
        );

        return Result<TripCashAdvanceKpisDto>.Success(kpi);
    }

    public async Task<Result<List<CashAdvanceAuditLogDto>>> GetAuditLogsAsync(
        int companyId,
        string? entityName = null,
        CancellationToken cancellationToken = default)
    {
        var query = _dbContext.CashAdvanceAuditLogs
            .Where(x => x.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(entityName))
        {
            query = query.Where(x => x.EntityName == entityName);
        }

        var logs = await query.OrderByDescending(x => x.PerformedAtUtc).Take(100).ToListAsync(cancellationToken);

        var dtos = logs.Select(x => new CashAdvanceAuditLogDto(
            x.Id,
            x.CompanyId,
            x.EntityName,
            x.EntityId,
            x.Action,
            x.Details,
            x.PerformedBy,
            x.PerformedAtUtc,
            x.IpAddress
        )).ToList();

        return Result<List<CashAdvanceAuditLogDto>>.Success(dtos);
    }
}
