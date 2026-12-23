using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Features.DriverTravelExpenses.Dtos;
using Vortex.Application.Features.DriverTravelExpenses.Services;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services;

public partial class DriverTravelExpenseService : IDriverTravelExpenseService
{
    private readonly VortexDbContext _context;
    private readonly ITenantPolicyProvider _policyProvider;
    private readonly ILogger<DriverTravelExpenseService> _logger;

    public DriverTravelExpenseService(
        VortexDbContext context,
        ITenantPolicyProvider policyProvider,
        ILogger<DriverTravelExpenseService> logger)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _policyProvider = policyProvider ?? throw new ArgumentNullException(nameof(policyProvider));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<DriverTravelAdvanceDto> CreateAdvanceAsync(CreateDriverAdvancePayload payload, int companyId, CancellationToken ct = default)
    {
        var policy = _policyProvider.GetPolicy<IDriverTravelExpensePolicy>(companyId);

        var unsettledCount = await _context.DriverTravelAdvances
            .CountAsync(a => a.CompanyId == companyId &&
                             a.OperatorEmployeeId == payload.OperatorEmployeeId &&
                             a.Status != DriverAdvanceStatus.LIQUIDADO &&
                             a.Status != DriverAdvanceStatus.CANCELADO, ct);

        var advance = new DriverTravelAdvance
        {
            CompanyId = companyId,
            Folio = $"VIAT-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..6].ToUpper()}",
            OperatorEmployeeId = payload.OperatorEmployeeId,
            OperatorName = payload.OperatorName,
            UnitId = payload.UnitId,
            UnitEconomicNumber = payload.UnitEconomicNumber,
            AssignmentOrderId = payload.AssignmentOrderId,
            RouteName = payload.RouteName,
            OriginCity = payload.OriginCity,
            DestinationCity = payload.DestinationCity,
            RequestDateUtc = DateTime.UtcNow,
            DepartureDateUtc = payload.DepartureDateUtc,
            EstimatedReturnDateUtc = payload.EstimatedReturnDateUtc,
            RequestedAmount = payload.RequestedAmount,
            AuthorizedAmount = 0,
            DisbursedAmount = 0,
            VerifiedAmount = 0,
            BalanceAmount = 0,
            Status = DriverAdvanceStatus.SOLICITADO,
            Comments = payload.Comments,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "dispatcher"
        };

        var (isValid, message) = policy.ValidateAdvanceRequest(advance, unsettledCount);
        if (!isValid)
        {
            _logger.LogWarning("Validación de solicitud de viático fallida para operador {Operator}: {Msg}", payload.OperatorName, message);
            throw new InvalidOperationException(message);
        }

        _context.DriverTravelAdvances.Add(advance);
        await _context.SaveChangesAsync(ct);

        _logger.LogInformation("Anticipo de viático {Folio} creado exitosamente para unidad {Unit}", advance.Folio, advance.UnitEconomicNumber);
        return MapToDto(advance, 0);
    }

    public async Task<DriverTravelAdvanceDto> AuthorizeAdvanceAsync(int advanceId, AuthorizeDriverAdvancePayload payload, int companyId, CancellationToken ct = default)
    {
        var advance = await _context.DriverTravelAdvances
            .Include(a => a.ExpenseProofs)
            .FirstOrDefaultAsync(a => a.Id == advanceId && a.CompanyId == companyId, ct)
            ?? throw new KeyNotFoundException($"No se encontró el anticipo de viático con ID {advanceId}.");

        if (advance.Status != DriverAdvanceStatus.SOLICITADO)
        {
            throw new InvalidOperationException($"El anticipo en estatus '{advance.Status}' no puede ser autorizado.");
        }

        advance.AuthorizedAmount = payload.AuthorizedAmount;
        advance.AuthorizedBy = payload.User;
        advance.AuthorizedAtUtc = DateTime.UtcNow;
        advance.Status = DriverAdvanceStatus.AUTORIZADO;
        advance.UpdatedAtUtc = DateTime.UtcNow;
        advance.UpdatedBy = payload.User;

        await _context.SaveChangesAsync(ct);
        return MapToDto(advance, advance.ExpenseProofs.Count);
    }

    public async Task<DriverTravelAdvanceDto> DisburseAdvanceAsync(int advanceId, DisburseDriverAdvancePayload payload, int companyId, CancellationToken ct = default)
    {
        var advance = await _context.DriverTravelAdvances
            .Include(a => a.ExpenseProofs)
            .FirstOrDefaultAsync(a => a.Id == advanceId && a.CompanyId == companyId, ct)
            ?? throw new KeyNotFoundException($"No se encontró el anticipo de viático con ID {advanceId}.");

        if (advance.Status != DriverAdvanceStatus.AUTORIZADO)
        {
            throw new InvalidOperationException($"El anticipo debe encontrarse en estatus 'AUTORIZADO' para su dispersión bancaria.");
        }

        advance.DisbursedAmount = payload.DisbursedAmount;
        advance.BalanceAmount = payload.DisbursedAmount - advance.VerifiedAmount;
        advance.BankDepositReference = payload.BankDepositReference;
        advance.DisbursementBankLayoutId = payload.DisbursementBankLayoutId;
        advance.DisbursedBy = payload.User;
        advance.DisbursedAtUtc = DateTime.UtcNow;
        advance.Status = DriverAdvanceStatus.DISPERSADO;
        advance.UpdatedAtUtc = DateTime.UtcNow;
        advance.UpdatedBy = payload.User;

        await _context.SaveChangesAsync(ct);
        return MapToDto(advance, advance.ExpenseProofs.Count);
    }

    public async Task<DriverTravelAdvanceDto> LiquidateAdvanceAsync(int advanceId, LiquidateAdvancePayload payload, int companyId, CancellationToken ct = default)
    {
        var policy = _policyProvider.GetPolicy<IDriverTravelExpensePolicy>(companyId);

        var advance = await _context.DriverTravelAdvances
            .Include(a => a.ExpenseProofs)
            .FirstOrDefaultAsync(a => a.Id == advanceId && a.CompanyId == companyId, ct)
            ?? throw new KeyNotFoundException($"No se encontró el anticipo de viático con ID {advanceId}.");

        var totalVerified = advance.ExpenseProofs
            .Where(p => p.Status != ExpenseProofStatus.RECHAZADO)
            .Sum(p => p.AuthorizedAmount);

        var (canClose, message) = policy.ValidateAdvanceLiquidation(advance, totalVerified);
        if (!canClose)
        {
            _logger.LogWarning("Liquidación de viático {Folio} rechazada por política: {Msg}", advance.Folio, message);
            throw new InvalidOperationException(message);
        }

        advance.VerifiedAmount = totalVerified;
        advance.BalanceAmount = advance.DisbursedAmount - totalVerified;
        advance.Status = DriverAdvanceStatus.LIQUIDADO;
        advance.ActualReturnDateUtc = DateTime.UtcNow;
        advance.Comments = string.IsNullOrEmpty(advance.Comments)
            ? $"Liquidado por {payload.User}: {payload.SettlementNotes}"
            : $"{advance.Comments} | Liquidado por {payload.User}: {payload.SettlementNotes}";
        advance.UpdatedAtUtc = DateTime.UtcNow;
        advance.UpdatedBy = payload.User;

        await _context.SaveChangesAsync(ct);
        return MapToDto(advance, advance.ExpenseProofs.Count);
    }

    public async Task<DriverTravelAdvanceDto> CancelAdvanceAsync(int advanceId, CancelAdvancePayload payload, int companyId, CancellationToken ct = default)
    {
        var advance = await _context.DriverTravelAdvances
            .Include(a => a.ExpenseProofs)
            .FirstOrDefaultAsync(a => a.Id == advanceId && a.CompanyId == companyId, ct)
            ?? throw new KeyNotFoundException($"No se encontró el anticipo de viático con ID {advanceId}.");

        if (advance.Status == DriverAdvanceStatus.LIQUIDADO)
        {
            throw new InvalidOperationException("No se puede cancelar un anticipo ya liquidado.");
        }

        if (advance.ExpenseProofs.Any(p => p.Status != ExpenseProofStatus.RECHAZADO))
        {
            throw new InvalidOperationException("No se puede cancelar un anticipo que cuenta con comprobantes de gastos registrados.");
        }

        advance.Status = DriverAdvanceStatus.CANCELADO;
        advance.CancellationReason = payload.Reason;
        advance.UpdatedAtUtc = DateTime.UtcNow;
        advance.UpdatedBy = payload.User;

        await _context.SaveChangesAsync(ct);
        return MapToDto(advance, advance.ExpenseProofs.Count);
    }

    public async Task<DriverTravelAdvanceDto> ConsolidateAdvancesAsync(ConsolidateAdvancesPayload payload, int companyId, CancellationToken ct = default)
    {
        if (payload.AdvanceIdsToConsolidate == null || payload.AdvanceIdsToConsolidate.Count < 2)
        {
            throw new InvalidOperationException("Se requieren al menos 2 anticipos para consolidar en una sola bitácora.");
        }

        var advances = await _context.DriverTravelAdvances
            .Include(a => a.ExpenseProofs)
            .Where(a => a.CompanyId == companyId && payload.AdvanceIdsToConsolidate.Contains(a.Id))
            .ToListAsync(ct);

        if (advances.Count != payload.AdvanceIdsToConsolidate.Count)
        {
            throw new InvalidOperationException("Uno o más anticipos especificados no existen o pertenecen a otra empresa.");
        }

        var primary = advances.OrderBy(a => a.DepartureDateUtc).First();
        var secondaries = advances.Where(a => a.Id != primary.Id).ToList();

        foreach (var sec in secondaries)
        {
            primary.RequestedAmount += sec.RequestedAmount;
            primary.AuthorizedAmount += sec.AuthorizedAmount;
            primary.DisbursedAmount += sec.DisbursedAmount;
            primary.VerifiedAmount += sec.VerifiedAmount;

            foreach (var proof in sec.ExpenseProofs)
            {
                proof.DriverTravelAdvanceId = primary.Id;
            }

            sec.Status = DriverAdvanceStatus.CANCELADO;
            sec.CancellationReason = $"Consolidado en anticipo maestro #{primary.Id} ({primary.Folio})";
            sec.ParentAdvanceId = primary.Id;
            sec.UpdatedAtUtc = DateTime.UtcNow;
            sec.UpdatedBy = payload.User;
        }

        primary.BalanceAmount = primary.DisbursedAmount - primary.VerifiedAmount;
        primary.IsConsolidated = true;
        primary.UpdatedAtUtc = DateTime.UtcNow;
        primary.UpdatedBy = payload.User;

        await _context.SaveChangesAsync(ct);

        var proofsCount = await _context.TravelExpenseProofs.CountAsync(p => p.DriverTravelAdvanceId == primary.Id, ct);
        return MapToDto(primary, proofsCount);
    }

    private static DriverTravelAdvanceDto MapToDto(DriverTravelAdvance advance, int proofsCount)
    {
        return new DriverTravelAdvanceDto(
            advance.Id,
            advance.CompanyId,
            advance.Folio,
            advance.OperatorEmployeeId,
            advance.OperatorName,
            advance.UnitId,
            advance.UnitEconomicNumber,
            advance.AssignmentOrderId,
            advance.RouteName,
            advance.OriginCity,
            advance.DestinationCity,
            advance.RequestDateUtc,
            advance.DepartureDateUtc,
            advance.EstimatedReturnDateUtc,
            advance.ActualReturnDateUtc,
            advance.RequestedAmount,
            advance.AuthorizedAmount,
            advance.DisbursedAmount,
            advance.VerifiedAmount,
            advance.BalanceAmount,
            advance.Status.ToString(),
            advance.AuthorizedBy,
            advance.AuthorizedAtUtc,
            advance.DisbursedBy,
            advance.DisbursedAtUtc,
            advance.BankDepositReference,
            advance.IsConsolidated,
            advance.Comments,
            advance.CreatedAtUtc,
            proofsCount
        );
    }
}
