using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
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

public partial class ExtraordinaryExpenseService : IExtraordinaryExpenseService
{
    private readonly VortexDbContext _dbContext;
    private readonly ITenantPolicyProvider _policyProvider;
    private readonly ILogger<ExtraordinaryExpenseService> _logger;

    public ExtraordinaryExpenseService(
        VortexDbContext dbContext,
        ITenantPolicyProvider policyProvider,
        ILogger<ExtraordinaryExpenseService> logger)
    {
        _dbContext = dbContext;
        _policyProvider = policyProvider;
        _logger = logger;
    }

    public async Task<Result<ExtraordinaryExpensesSummaryDto>> GetSummaryAsync(int companyId, CancellationToken ct = default)
    {
        try
        {
            var expenses = await _dbContext.ExtraordinaryExpenses
                .Where(e => e.CompanyId == companyId && !e.IsDeleted)
                .ToListAsync(ct);

            var vouchers = await _dbContext.ManeuverVouchers
                .Where(v => v.CompanyId == companyId && !v.IsDeleted)
                .ToListAsync(ct);

            var reconciliations = await _dbContext.ManeuverInvoiceReconciliations
                .Where(r => r.CompanyId == companyId && !r.IsDeleted)
                .ToListAsync(ct);

            var totalExpensesCount = expenses.Count;
            var totalExpensesAmount = expenses.Sum(e => e.Amount);
            var pendingApprovalCount = expenses.Count(e => e.Status == ExtraordinaryExpenseStatus.PendienteAutorizar);
            var pendingApprovalAmount = expenses.Where(e => e.Status == ExtraordinaryExpenseStatus.PendienteAutorizar).Sum(e => e.Amount);

            var maneuverVouchersCount = vouchers.Count;
            var maneuverVouchersTotalAmount = vouchers.Sum(v => v.Amount);

            var reconciledInvoicesCount = reconciliations.Count;
            var reconciledAmount = reconciliations.Sum(r => r.ReconciledAmount);

            var summary = new ExtraordinaryExpensesSummaryDto(
                totalExpensesCount,
                totalExpensesAmount,
                pendingApprovalCount,
                pendingApprovalAmount,
                maneuverVouchersCount,
                maneuverVouchersTotalAmount,
                reconciledInvoicesCount,
                reconciledAmount
            );

            return Result<ExtraordinaryExpensesSummaryDto>.Success(summary);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener resumen de gastos extraordinarios para empresa {CompanyId}", companyId);
            return Result<ExtraordinaryExpensesSummaryDto>.Failure($"Error al obtener resumen: {ex.Message}");
        }
    }

    public async Task<Result<List<ExtraordinaryExpenseDto>>> GetExpensesAsync(
        int companyId,
        ExtraordinaryExpenseStatus? status = null,
        int? driverId = null,
        CancellationToken ct = default)
    {
        try
        {
            var query = _dbContext.ExtraordinaryExpenses
                .Where(e => e.CompanyId == companyId && !e.IsDeleted);

            if (status.HasValue)
                query = query.Where(e => e.Status == status.Value);

            if (driverId.HasValue && driverId.Value > 0)
                query = query.Where(e => e.DriverEmployeeId == driverId.Value);

            var list = await query
                .OrderByDescending(e => e.ExpenseDateUtc)
                .Select(e => MapToDto(e))
                .ToListAsync(ct);

            return Result<List<ExtraordinaryExpenseDto>>.Success(list);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al listar gastos extraordinarios para empresa {CompanyId}", companyId);
            return Result<List<ExtraordinaryExpenseDto>>.Failure($"Error al listar gastos: {ex.Message}");
        }
    }

    public async Task<Result<ExtraordinaryExpenseDto>> GetExpenseByIdAsync(int id, CancellationToken ct = default)
    {
        try
        {
            var entity = await _dbContext.ExtraordinaryExpenses
                .FirstOrDefaultAsync(e => e.Id == id && !e.IsDeleted, ct);

            if (entity == null)
                return Result<ExtraordinaryExpenseDto>.Failure("Gasto extraordinario no encontrado.");

            return Result<ExtraordinaryExpenseDto>.Success(MapToDto(entity));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener gasto extraordinario {Id}", id);
            return Result<ExtraordinaryExpenseDto>.Failure($"Error al obtener gasto: {ex.Message}");
        }
    }

    public async Task<Result<ExtraordinaryExpenseDto>> CreateExpenseAsync(CreateExtraordinaryExpenseDto dto, CancellationToken ct = default)
    {
        try
        {
            var policy = _policyProvider.GetPolicy<IExtraordinaryExpensePolicy>(dto.CompanyId);

            var count = await _dbContext.ExtraordinaryExpenses.CountAsync(e => e.CompanyId == dto.CompanyId, ct);
            var folio = $"GEX-{DateTime.UtcNow:yyyy}-{count + 1:D5}";

            var status = ExtraordinaryExpenseStatus.PendienteAutorizar;
            string? authorizedBy = null;
            DateTime? authorizedAt = null;

            if (policy.CanAutoAuthorize(dto.Amount, dto.ConceptName))
            {
                status = ExtraordinaryExpenseStatus.Autorizado;
                authorizedBy = "SISTEMA_AUTO_APROBACION";
                authorizedAt = DateTime.UtcNow;
            }

            var signatureRaw = $"{dto.CompanyId}|{folio}|{dto.Amount}|{dto.DriverEmployeeId}|{dto.ExpenseDateUtc:O}|{status}";
            var signature = ComputeSha256(signatureRaw);

            var entity = new ExtraordinaryExpense
            {
                CompanyId = dto.CompanyId,
                Folio = folio,
                ConceptId = dto.ConceptId,
                ConceptName = dto.ConceptName,
                DriverEmployeeId = dto.DriverEmployeeId,
                DriverFullName = dto.DriverFullName,
                TractorUnitCode = dto.TractorUnitCode,
                TripFolio = dto.TripFolio,
                Amount = dto.Amount,
                ExpenseDateUtc = dto.ExpenseDateUtc,
                Notes = dto.Notes,
                ExpenseType = dto.ExpenseType,
                Status = status,
                AuthorizedBy = authorizedBy,
                AuthorizedAtUtc = authorizedAt,
                DigitalSignatureSha256 = signature,
                ProofTicketReference = dto.ProofTicketReference,
                ProofInvoiceUuid = dto.ProofInvoiceUuid,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = authorizedBy ?? "USUARIO_OPERATIVO"
            };

            _dbContext.ExtraordinaryExpenses.Add(entity);
            await _dbContext.SaveChangesAsync(ct);

            return Result<ExtraordinaryExpenseDto>.Success(MapToDto(entity));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al registrar gasto extraordinario");
            return Result<ExtraordinaryExpenseDto>.Failure($"Error al registrar gasto: {ex.Message}");
        }
    }

    public async Task<Result<ExtraordinaryExpenseDto>> AuthorizeExpenseAsync(AuthorizeExtraordinaryExpenseDto dto, CancellationToken ct = default)
    {
        try
        {
            var entity = await _dbContext.ExtraordinaryExpenses
                .FirstOrDefaultAsync(e => e.Id == dto.ExpenseId && !e.IsDeleted, ct);

            if (entity == null)
                return Result<ExtraordinaryExpenseDto>.Failure("Gasto extraordinario no encontrado.");

            if (entity.ReceiptGenerated || entity.Status == ExtraordinaryExpenseStatus.ComprobadoEnRecibo)
                return Result<ExtraordinaryExpenseDto>.Failure("No se puede modificar un gasto que ya forma parte de un recibo de liquidación.");

            if (dto.Approved)
            {
                entity.Status = ExtraordinaryExpenseStatus.Autorizado;
                entity.AuthorizedBy = dto.AuthorizerUser;
                entity.AuthorizedAtUtc = DateTime.UtcNow;
                entity.RejectionReason = null;
                var signatureRaw = $"{entity.CompanyId}|{entity.Folio}|{entity.Amount}|{dto.AuthorizerUser}|{DateTime.UtcNow:O}|AUTORIZADO";
                entity.DigitalSignatureSha256 = ComputeSha256(signatureRaw);
            }
            else
            {
                entity.Status = ExtraordinaryExpenseStatus.Rechazado;
                entity.RejectionReason = dto.Notes ?? "Rechazado por supervisión operativa.";
            }

            entity.UpdatedAtUtc = DateTime.UtcNow;
            entity.UpdatedBy = dto.AuthorizerUser;

            await _dbContext.SaveChangesAsync(ct);
            return Result<ExtraordinaryExpenseDto>.Success(MapToDto(entity));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al autorizar gasto {ExpenseId}", dto.ExpenseId);
            return Result<ExtraordinaryExpenseDto>.Failure($"Error al autorizar gasto: {ex.Message}");
        }
    }

    public async Task<Result<int>> ProcessAuthorizeExpensesAsync(BatchAuthorizeExpensesDto dto, CancellationToken ct = default)
    {
        try
        {
            var expenses = await _dbContext.ExtraordinaryExpenses
                .Where(e => dto.ExpenseIds.Contains(e.Id) && !e.IsDeleted && e.Status == ExtraordinaryExpenseStatus.PendienteAutorizar)
                .ToListAsync(ct);

            if (expenses.Count == 0)
                return Result<int>.Success(0);

            var now = DateTime.UtcNow;
            foreach (var exp in expenses)
            {
                exp.Status = ExtraordinaryExpenseStatus.Autorizado;
                exp.AuthorizedBy = dto.AuthorizerUser;
                exp.AuthorizedAtUtc = now;
                exp.DigitalSignatureSha256 = ComputeSha256($"{exp.CompanyId}|{exp.Folio}|{exp.Amount}|{dto.AuthorizerUser}|{now:O}|BATCH_AUTH");
                exp.UpdatedAtUtc = now;
                exp.UpdatedBy = dto.AuthorizerUser;
            }

            await _dbContext.SaveChangesAsync(ct);
            return Result<int>.Success(expenses.Count);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al autorizar lote de gastos");
            return Result<int>.Failure($"Error en autorización por lote: {ex.Message}");
        }
    }

    public async Task<Result<bool>> DeleteExpenseAsync(int id, string user, CancellationToken ct = default)
    {
        try
        {
            var entity = await _dbContext.ExtraordinaryExpenses
                .FirstOrDefaultAsync(e => e.Id == id && !e.IsDeleted, ct);

            if (entity == null)
                return Result<bool>.Failure("Gasto extraordinario no encontrado.");

            if (entity.ReceiptGenerated || entity.ReceiptId.HasValue && entity.ReceiptId > 0)
                return Result<bool>.Failure("El gasto se encuentra en un recibo de liquidación; no se puede eliminar.");

            entity.IsDeleted = true;
            entity.DeletedAtUtc = DateTime.UtcNow;
            entity.DeletedBy = user;

            await _dbContext.SaveChangesAsync(ct);
            return Result<bool>.Success(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al eliminar gasto {Id}", id);
            return Result<bool>.Failure($"Error al eliminar gasto: {ex.Message}");
        }
    }

    private static ExtraordinaryExpenseDto MapToDto(ExtraordinaryExpense e) => new(
        e.Id, e.CompanyId, e.Folio, e.ReceiptId, e.ConceptId, e.ConceptName,
        e.DriverEmployeeId, e.DriverFullName, e.TractorUnitCode, e.TripFolio,
        e.Amount, e.ExpenseDateUtc, e.Notes, e.ExpenseType, e.Status,
        e.AuthorizedBy, e.AuthorizedAtUtc, e.RejectionReason, e.ReceiptGenerated,
        e.DigitalSignatureSha256, e.ProofTicketReference, e.ProofInvoiceUuid, e.CreatedAtUtc
    );

    private static ManeuverVoucherDto MapManeuverToDto(ManeuverVoucher v) => new(
        v.Id, v.CompanyId, v.Folio, v.VendorId, v.VendorName, v.RelatedToTrip,
        v.TripAssignmentOrderId, v.TripFolio, v.TractorUnitId, v.TractorUnitCode,
        v.DriverEmployeeId, v.DriverFullName, v.RequestingDriverId, v.RequestingDriverFullName,
        v.VoucherDateUtc, v.Amount, v.Status, v.AuthorizedBy, v.AuthorizedAtUtc,
        v.Comments, v.BaseLocationCode, v.DigitalSignatureSha256, v.CreatedAtUtc
    );

    private static ManeuverInvoiceReconciliationDto MapReconciliationToDto(ManeuverInvoiceReconciliation r) => new(
        r.Id, r.CompanyId, r.VendorInvoiceId, r.InvoiceFolio, r.InvoiceFiscalUuid,
        r.VendorId, r.VendorName, r.ManeuverVoucherId, r.ManeuverVoucherFolio,
        r.InvoiceTotalAmount, r.VoucherAmount, r.ReconciledAmount, r.VarianceAmount,
        r.ReconciliationDateUtc, r.Status, r.ReconciledByUser, r.Notes,
        r.ReconciliationHashSha256, r.CreatedAtUtc
    );

    private static string ComputeSha256(string raw)
    {
        return Vortex.Common.Security.AuditDigestHelper.ComputeHexLower(raw);
    }
}
