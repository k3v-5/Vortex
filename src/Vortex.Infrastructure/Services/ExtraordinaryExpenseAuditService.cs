using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.ExtraordinaryExpensesAudit.Dtos;
using Vortex.Application.Features.ExtraordinaryExpensesAudit.Services;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Application.Tenancy;

namespace Vortex.Infrastructure.Services;

public partial class ExtraordinaryExpenseAuditService : IExtraordinaryExpenseAuditService
{
    private readonly VortexDbContext _dbContext;
    private readonly ITenantPolicyProvider _tenantPolicyProvider;

    public ExtraordinaryExpenseAuditService(
        VortexDbContext dbContext,
        ITenantPolicyProvider tenantPolicyProvider)
    {
        _dbContext = dbContext;
        _tenantPolicyProvider = tenantPolicyProvider;
    }

    public async Task<ExtraordinaryExpenseAuditKpisDto> GetKpisAsync(int companyId, CancellationToken ct = default)
    {
        var now = DateTime.UtcNow;
        var startOfMonth = new DateTime(now.Year, now.Month, 1, 0, 0, 0, DateTimeKind.Utc);

        var receipts = await _dbContext.ExtraordinaryExpenseReceiptMasters
            .Where(r => r.CompanyId == companyId && !r.IsDeleted)
            .ToListAsync(ct);

        var activeReceiptsCount = receipts.Count(r => r.Status != "ANULADO");
        var pendingApprovalCount = receipts.Count(r => r.Status == "PENDIENTE");
        var totalExpensesReceiptMonthMxn = receipts
            .Where(r => r.ReceiptDateUtc >= startOfMonth && r.Status != "ANULADO" && r.Status != "RECHAZADO")
            .Sum(r => r.TotalAmountMxn);

        var cancellationsMonthCount = await _dbContext.OperationalStatusAuditLogs
            .Where(a => a.CompanyId == companyId && a.ChangedAtUtc >= startOfMonth && a.CancellationReasonId.HasValue && !a.IsDeleted)
            .CountAsync(ct);

        var activeReplenishmentsCount = await _dbContext.AutomaticReplenishmentMovements
            .Where(rep => rep.CompanyId == companyId && (rep.Status == "SOLICITADA" || rep.Status == "AUTORIZADA") && !rep.IsDeleted)
            .CountAsync(ct);

        return new ExtraordinaryExpenseAuditKpisDto(
            ActiveReceiptsCount: activeReceiptsCount,
            PendingApprovalCount: pendingApprovalCount,
            TotalExpensesReceiptMonthMxn: totalExpensesReceiptMonthMxn,
            CancellationsMonthCount: cancellationsMonthCount,
            ActiveReplenishmentsCount: activeReplenishmentsCount
        );
    }

    public async Task<IReadOnlyList<ExtraordinaryExpenseReceiptDto>> GetReceiptsAsync(int companyId, int? driverId = null, CancellationToken ct = default)
    {
        var query = _dbContext.ExtraordinaryExpenseReceiptMasters
            .Include(r => r.Details)
            .Where(r => r.CompanyId == companyId && !r.IsDeleted);

        if (driverId.HasValue && driverId.Value > 0)
        {
            query = query.Where(r => r.DriverEmployeeId == driverId.Value);
        }

        var list = await query
            .OrderByDescending(r => r.ReceiptDateUtc)
            .ToListAsync(ct);

        return list.Select(MapToReceiptDto).ToList();
    }

    public async Task<ExtraordinaryExpenseReceiptDto?> GetReceiptByIdAsync(int id, CancellationToken ct = default)
    {
        var entity = await _dbContext.ExtraordinaryExpenseReceiptMasters
            .Include(r => r.Details)
            .FirstOrDefaultAsync(r => r.Id == id && !r.IsDeleted, ct);

        return entity is null ? null : MapToReceiptDto(entity);
    }

    public async Task<ExtraordinaryExpenseReceiptDto> CreateReceiptAsync(CreateExtraordinaryExpenseReceiptRequest request, CancellationToken ct = default)
    {
        var policy = _tenantPolicyProvider.GetPolicy<IExtraordinaryExpenseAuditPolicy>(request.CompanyId);

        var subtotal = request.Details.Sum(d => d.AmountMxn);
        var taxes = request.Details.Sum(d => d.TaxAmountMxn);
        var total = subtotal + taxes;

        foreach (var d in request.Details)
        {
            if (policy.RequiresTicketOrFiscalUuid(request.CompanyId, d.AmountMxn) &&
                string.IsNullOrWhiteSpace(d.TicketOrInvoiceRef) &&
                string.IsNullOrWhiteSpace(d.FiscalUuid))
            {
                throw new InvalidOperationException($"La partida {d.ConceptName} (${d.AmountMxn:N2}) supera el límite de la política tenant y requiere ticket o UUID fiscal.");
            }
        }

        var count = await _dbContext.ExtraordinaryExpenseReceiptMasters
            .CountAsync(r => r.CompanyId == request.CompanyId, ct);
        var folio = $"GER-{DateTime.UtcNow:yyyy}-{(count + 1):D5}";

        var threshold = policy.GetMaxUnapprovedExpenseReceiptThreshold(request.CompanyId);
        var status = total > threshold ? "PENDIENTE" : "AUTORIZADO";

        var master = new ExtraordinaryExpenseReceiptMaster
        {
            CompanyId = request.CompanyId,
            ReceiptFolio = folio,
            ReceiptDateUtc = DateTime.UtcNow,
            DriverEmployeeId = request.DriverEmployeeId,
            DriverFullName = request.DriverFullName,
            TractorUnitCode = request.TractorUnitCode,
            TrailerCode = request.TrailerCode,
            TripAssignmentId = request.TripAssignmentId,
            TripFolio = request.TripFolio,
            SubtotalAmountMxn = subtotal,
            TaxesAmountMxn = taxes,
            TotalAmountMxn = total,
            Status = status,
            Notes = request.Notes,
            AuthorizedBy = status == "AUTORIZADO" ? "AUTO_POLICY" : null,
            AuthorizedAtUtc = status == "AUTORIZADO" ? DateTime.UtcNow : null,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "System"
        };

        if (status == "AUTORIZADO")
        {
            master.DigitalSignatureSha256 = GenerateSignature(folio, master.ReceiptDateUtc, total, master.DriverEmployeeId);
        }

        foreach (var det in request.Details)
        {
            master.Details.Add(new ExtraordinaryExpenseReceiptDetail
            {
                CompanyId = request.CompanyId,
                ExpenseConceptId = det.ExpenseConceptId,
                ConceptCode = det.ConceptCode,
                ConceptName = det.ConceptName,
                AmountMxn = det.AmountMxn,
                TaxAmountMxn = det.TaxAmountMxn,
                TicketOrInvoiceRef = det.TicketOrInvoiceRef,
                FiscalUuid = det.FiscalUuid,
                ProviderName = det.ProviderName,
                Justification = det.Justification,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = "System"
            });
        }

        _dbContext.ExtraordinaryExpenseReceiptMasters.Add(master);
        await _dbContext.SaveChangesAsync(ct);

        return MapToReceiptDto(master);
    }

    public async Task<ExtraordinaryExpenseReceiptDto> AuthorizeReceiptAsync(AuthorizeExpenseReceiptRequest request, CancellationToken ct = default)
    {
        var entity = await _dbContext.ExtraordinaryExpenseReceiptMasters
            .Include(r => r.Details)
            .FirstOrDefaultAsync(r => r.Id == request.ReceiptId && !r.IsDeleted, ct)
            ?? throw new KeyNotFoundException($"No se encontró el recibo de gasto extraordinario con ID {request.ReceiptId}.");

        if (request.Approved)
        {
            entity.Status = "AUTORIZADO";
            entity.AuthorizedBy = request.AuthorizedByUser;
            entity.AuthorizedAtUtc = DateTime.UtcNow;
            entity.RejectionReason = null;
            entity.DigitalSignatureSha256 = GenerateSignature(entity.ReceiptFolio, entity.ReceiptDateUtc, entity.TotalAmountMxn, entity.DriverEmployeeId);
        }
        else
        {
            entity.Status = "RECHAZADO";
            entity.RejectionReason = request.RejectionReason ?? "Rechazado por mesa de control y auditoría.";
            entity.AuthorizedBy = request.AuthorizedByUser;
            entity.AuthorizedAtUtc = DateTime.UtcNow;
        }

        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = request.AuthorizedByUser;

        await _dbContext.SaveChangesAsync(ct);
        return MapToReceiptDto(entity);
    }

    private static ExtraordinaryExpenseReceiptDto MapToReceiptDto(ExtraordinaryExpenseReceiptMaster entity)
    {
        var details = entity.Details.Select(d => new ExtraordinaryExpenseReceiptDetailDto(
            d.Id,
            d.ReceiptMasterId,
            d.CompanyId,
            d.ExpenseConceptId,
            d.ConceptCode,
            d.ConceptName,
            d.AmountMxn,
            d.TaxAmountMxn,
            d.TicketOrInvoiceRef,
            d.FiscalUuid,
            d.ProviderName,
            d.Justification
        )).ToList();

        return new ExtraordinaryExpenseReceiptDto(
            entity.Id,
            entity.CompanyId,
            entity.ReceiptFolio,
            entity.ReceiptDateUtc,
            entity.DriverEmployeeId,
            entity.DriverFullName,
            entity.TractorUnitCode,
            entity.TrailerCode,
            entity.TripAssignmentId,
            entity.TripFolio,
            entity.SubtotalAmountMxn,
            entity.TaxesAmountMxn,
            entity.TotalAmountMxn,
            entity.Status,
            entity.AuthorizedBy,
            entity.AuthorizedAtUtc,
            entity.RejectionReason,
            entity.Notes,
            entity.DigitalSignatureSha256,
            details
        );
    }

    private static string GenerateSignature(string folio, DateTime dateUtc, decimal amount, int subjectId)
    {
        var raw = $"{folio}|{dateUtc:O}|{amount:F2}|{subjectId}|VORTEX-AUDIT-VALIDATION";
                return Vortex.Common.Security.AuditDigestHelper.ComputeHexUpper(raw);
    }
}
