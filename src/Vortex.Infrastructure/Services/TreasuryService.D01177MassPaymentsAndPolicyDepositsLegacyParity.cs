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
    public async Task<Result<List<MassPaymentCandidateInvoiceLegacyDto>>> QueryMassPaymentCandidateInvoicesLegacyAsync(
        int companyId,
        int clientId,
        bool pendingOnly = true,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<List<MassPaymentCandidateInvoiceLegacyDto>>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        if (clientId <= 0)
            return Result<List<MassPaymentCandidateInvoiceLegacyDto>>.Failure("Debe seleccionar un cliente.", "MISSING_CLIENT");

        var query = _context.MassPaymentCandidateInvoiceRecords
            .AsNoTracking()
            .Where(r => r.CompanyId == companyId && r.ClientId == clientId);

        if (pendingOnly)
            query = query.Where(r => r.PendingBalance > 0m && r.PaymentStatus == "PENDIENTE");

        var rows = await query
            .OrderBy(r => r.InvoiceId)
            .ToListAsync(ct);

        return Result<List<MassPaymentCandidateInvoiceLegacyDto>>.Success(
            rows.Select(MapMassPaymentToDto).ToList());
    }

    public async Task<Result<MassPaymentCandidateInvoiceLegacyDto>> SaveMassPaymentCandidateInvoiceLegacyAsync(
        SaveMassPaymentCandidateInvoiceLegacyRequest request,
        CancellationToken ct = default)
    {
        var validation = await new SaveMassPaymentCandidateInvoiceLegacyRequestValidator().ValidateAsync(request, ct);
        if (!validation.IsValid)
            return Result<MassPaymentCandidateInvoiceLegacyDto>.Failure(validation.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var existing = await _context.MassPaymentCandidateInvoiceRecords
            .FirstOrDefaultAsync(r => r.CompanyId == request.CompanyId && r.InvoiceId == request.InvoiceId, ct);

        if (existing is null)
        {
            existing = new MassPaymentCandidateInvoiceRecord
            {
                CompanyId = request.CompanyId,
                InvoiceId = request.InvoiceId,
                CreatedBy = actor,
                CreatedAtUtc = DateTime.UtcNow
            };
            _context.MassPaymentCandidateInvoiceRecords.Add(existing);
        }

        existing.InvoiceFolio = request.InvoiceFolio.Trim().ToUpperInvariant();
        existing.ClientId = request.ClientId;
        existing.ClientName = request.ClientName.Trim();
        existing.CurrencyCode = string.IsNullOrWhiteSpace(request.CurrencyCode) ? "MXN" : request.CurrencyCode.Trim().ToUpperInvariant();
        existing.TotalAmount = request.TotalAmount;
        existing.PendingBalance = request.PendingBalance;
        existing.PaymentStatus = request.PendingBalance <= 0m ? "PAGADO" : "PENDIENTE";
        existing.UpdatedBy = actor;
        existing.UpdatedAtUtc = DateTime.UtcNow;

        await _context.SaveChangesAsync(ct);
        return Result<MassPaymentCandidateInvoiceLegacyDto>.Success(MapMassPaymentToDto(existing));
    }

    public async Task<Result<GenerateMassPaymentsResultLegacyDto>> GenerateMassPaymentsLegacyAsync(
        GenerateMassPaymentsLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<GenerateMassPaymentsResultLegacyDto>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        if (request.ClientId <= 0)
            return Result<GenerateMassPaymentsResultLegacyDto>.Failure("Debe seleccionar un cliente.", "MISSING_CLIENT");

        if (request.BankAccountId <= 0)
            return Result<GenerateMassPaymentsResultLegacyDto>.Failure("Debe seleccionar una cuenta bancaria.", "MISSING_BANK_ACCOUNT");

        if (string.IsNullOrWhiteSpace(request.SatPaymentForm) || request.SatPaymentForm.Trim() == "-1")
            return Result<GenerateMassPaymentsResultLegacyDto>.Failure("Debe seleccionar una forma de pago SAT.", "MISSING_PAYMENT_FORM");

        if (request.InvoiceRecordIds is null || request.InvoiceRecordIds.Count == 0)
            return Result<GenerateMassPaymentsResultLegacyDto>.Failure("seleccione por lo menos una factura.", "EMPTY_INVOICE_SELECTION");

        var distinctIds = request.InvoiceRecordIds.Where(id => id > 0).Distinct().ToList();
        if (distinctIds.Count == 0)
            return Result<GenerateMassPaymentsResultLegacyDto>.Failure("seleccione por lo menos una factura.", "EMPTY_INVOICE_SELECTION");

        var candidates = await _context.MassPaymentCandidateInvoiceRecords
            .Where(r => r.CompanyId == request.CompanyId
                && r.ClientId == request.ClientId
                && distinctIds.Contains(r.Id)
                && r.PendingBalance > 0m)
            .OrderBy(r => r.InvoiceId)
            .ToListAsync(ct);

        if (candidates.Count == 0)
            return Result<GenerateMassPaymentsResultLegacyDto>.Failure(
                "No se encontraron facturas pendientes para el cliente seleccionado.",
                "NOT_FOUND");

        var now = DateTime.UtcNow;
        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var batchFolio = $"PM-{request.CompanyId}-{request.ClientId}-{now:yyyyMMddHHmmssfff}";
        var form = request.SatPaymentForm.Trim();
        decimal totalPaid = 0m;

        foreach (var invoice in candidates)
        {
            totalPaid += invoice.PendingBalance;
            invoice.PendingBalance = 0m;
            invoice.PaymentStatus = "PAGADO";
            invoice.BankAccountId = request.BankAccountId;
            invoice.SatPaymentForm = form;
            invoice.DepositTimestampUtc = request.DepositTimestampUtc;
            invoice.PaymentBatchFolio = batchFolio;
            invoice.GeneratedByUser = actor;
            invoice.UpdatedBy = actor;
            invoice.UpdatedAtUtc = now;
        }

        await _context.SaveChangesAsync(ct);

        return Result<GenerateMassPaymentsResultLegacyDto>.Success(
            new GenerateMassPaymentsResultLegacyDto(
                "Depositos generados correctamente",
                batchFolio,
                candidates.Count,
                totalPaid,
                candidates.Select(MapMassPaymentToDto).ToList()));
    }

    public async Task<Result<DirectDepositPendingPolicySummaryLegacyDto>> QueryDirectDepositsPendingPolicyLegacyAsync(
        int companyId,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<DirectDepositPendingPolicySummaryLegacyDto>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var today = DateTime.UtcNow.Date;
        var windowStart = startDateUtc?.Date ?? today.AddDays(-90);
        var windowEnd = endDateUtc?.Date ?? today;
        var endExclusive = windowEnd.AddDays(1);

        var rows = await _context.DirectDepositPendingPolicyRecords
            .AsNoTracking()
            .Where(r => r.CompanyId == companyId && r.DepositDateUtc >= windowStart && r.DepositDateUtc < endExclusive)
            .OrderByDescending(r => r.DepositDateUtc)
            .ThenByDescending(r => r.DepositId)
            .ToListAsync(ct);

        var items = rows.Select(MapDirectDepositToDto).ToList();
        return Result<DirectDepositPendingPolicySummaryLegacyDto>.Success(
            new DirectDepositPendingPolicySummaryLegacyDto(
                windowStart,
                windowEnd,
                items.Count,
                items.Sum(x => x.Amount),
                items));
    }

    public async Task<Result<DirectDepositPendingPolicyLegacyDto>> SaveDirectDepositPendingPolicyLegacyAsync(
        SaveDirectDepositPendingPolicyLegacyRequest request,
        CancellationToken ct = default)
    {
        var validation = await new SaveDirectDepositPendingPolicyLegacyRequestValidator().ValidateAsync(request, ct);
        if (!validation.IsValid)
            return Result<DirectDepositPendingPolicyLegacyDto>.Failure(validation.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var existing = await _context.DirectDepositPendingPolicyRecords
            .FirstOrDefaultAsync(r => r.CompanyId == request.CompanyId && r.DepositId == request.DepositId, ct);

        if (existing is null)
        {
            existing = new DirectDepositPendingPolicyRecord
            {
                CompanyId = request.CompanyId,
                DepositId = request.DepositId,
                CreatedBy = actor,
                CreatedAtUtc = DateTime.UtcNow
            };
            _context.DirectDepositPendingPolicyRecords.Add(existing);
        }

        existing.DepositDateUtc = request.DepositDateUtc.Date;
        existing.Status = string.IsNullOrWhiteSpace(request.Status) ? "PENDIENTE" : request.Status.Trim().ToUpperInvariant();
        existing.BeneficiaryName = request.BeneficiaryName.Trim();
        existing.BeneficiaryAccount = (request.BeneficiaryAccount ?? string.Empty).Trim();
        existing.OwnAccount = (request.OwnAccount ?? string.Empty).Trim();
        existing.Amount = request.Amount;
        existing.RequesterName = (request.RequesterName ?? string.Empty).Trim();
        existing.BankReference = (request.BankReference ?? string.Empty).Trim();
        existing.UpdatedBy = actor;
        existing.UpdatedAtUtc = DateTime.UtcNow;

        await _context.SaveChangesAsync(ct);
        return Result<DirectDepositPendingPolicyLegacyDto>.Success(MapDirectDepositToDto(existing));
    }

    public async Task<Result<DirectDepositPendingPolicyLegacyDto>> GenerateDirectDepositAccountingPolicyLegacyAsync(
        int companyId,
        int recordId,
        string? user = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || recordId <= 0)
            return Result<DirectDepositPendingPolicyLegacyDto>.Failure("CompanyId y RecordId son obligatorios.", "VALIDATION_ERROR");

        var record = await _context.DirectDepositPendingPolicyRecords
            .FirstOrDefaultAsync(r => r.CompanyId == companyId && r.Id == recordId, ct);

        if (record is null)
            return Result<DirectDepositPendingPolicyLegacyDto>.Failure("Deposito directo no encontrado.", "NOT_FOUND");

        if (string.Equals(record.Status, "PAGADO", StringComparison.OrdinalIgnoreCase) || record.AccountingPolicyId.HasValue)
            return Result<DirectDepositPendingPolicyLegacyDto>.Failure("El deposito directo ya cuenta con poliza generada.", "ALREADY_HAS_POLICY");

        var nextPolicyId = (await _context.DirectDepositPendingPolicyRecords
            .AsNoTracking()
            .Where(r => r.CompanyId == companyId && r.AccountingPolicyId != null)
            .MaxAsync(r => (int?)r.AccountingPolicyId, ct) ?? 5000) + 1;

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        record.Status = "PAGADO";
        record.AccountingPolicyId = nextPolicyId;
        record.PolicyGeneratedAtUtc = DateTime.UtcNow;
        record.PolicyGeneratedBy = actor;
        record.UpdatedBy = actor;
        record.UpdatedAtUtc = DateTime.UtcNow;

        await _context.SaveChangesAsync(ct);
        return Result<DirectDepositPendingPolicyLegacyDto>.Success(MapDirectDepositToDto(record));
    }

    private static MassPaymentCandidateInvoiceLegacyDto MapMassPaymentToDto(MassPaymentCandidateInvoiceRecord r) => new(
        r.Id, r.CompanyId, r.InvoiceId, r.InvoiceFolio, r.ClientId, r.ClientName, r.CurrencyCode,
        r.TotalAmount, r.PendingBalance, r.BankAccountId, r.SatPaymentForm,
        r.DepositTimestampUtc, r.PaymentBatchFolio, r.PaymentStatus);

    private static DirectDepositPendingPolicyLegacyDto MapDirectDepositToDto(DirectDepositPendingPolicyRecord r)
    {
        var showPolicyColumn = string.Equals(r.Status, "PAGADO", StringComparison.OrdinalIgnoreCase);
        return new DirectDepositPendingPolicyLegacyDto(
            r.Id, r.CompanyId, r.DepositId, r.DepositDateUtc, r.Status, r.BeneficiaryName,
            r.BeneficiaryAccount, r.OwnAccount, r.Amount, r.RequesterName, r.BankReference,
            r.AccountingPolicyId, r.PolicyGeneratedAtUtc,
            ShowPayButton: !showPolicyColumn,
            ShowPolicyColumn: showPolicyColumn);
    }
}
