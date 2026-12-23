using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class EmployeeSeveranceService
{
    private const string MsgInvalidOvertimeHours = "Por favor agregue una cantiad de horas que sea válida";
    private const string MsgPendingDaysChanged = "Se modifico los dias pendientes de pago; Se debe guardar el recibo antes de recalcular";

    public async Task<Result<FiniquitoReceiptLegacyDto>> AddFiniquitoConceptLegacyAsync(
        int receiptId,
        AddFiniquitoConceptLegacyRequest request,
        CancellationToken cancellationToken = default)
    {
        var loaded = await LoadFiniquitoAsync(receiptId, request.CompanyId, cancellationToken);
        if (!loaded.IsSuccess)
            return Result<FiniquitoReceiptLegacyDto>.Failure(loaded.Error!);

        var (settlement, ext) = loaded.Value;
        if (string.Equals(ext.SubStatus, "AUTORIZADO", StringComparison.OrdinalIgnoreCase))
            return Result<FiniquitoReceiptLegacyDto>.Failure("El recibo de finiquito se encuentra autorizado.");

        var actor = ResolveActor(request.User);
        var conceptType = (request.ConceptType ?? "P").Trim().ToUpperInvariant();
        var rawCode = (request.ConceptCode ?? string.Empty).Trim();
        var normalizedCode = rawCode.Replace("-", "_", StringComparison.Ordinal).ToUpperInvariant();

        if (normalizedCode is "P_102" or "P_104")
        {
            if (request.AmountOrHours <= 0m)
                return Result<FiniquitoReceiptLegacyDto>.Failure(MsgInvalidOvertimeHours);

            await AddOvertimeFiniquitoConceptAsync(settlement, request, rawCode, normalizedCode, actor, cancellationToken);
        }
        else if (conceptType == "D")
        {
            if (request.AmountOrHours <= 0m)
                return Result<FiniquitoReceiptLegacyDto>.Failure("El importe de la deducción debe ser mayor a cero.");

            settlement.Deductions.Add(new EmployeeSeveranceDeductionItem
            {
                CompanyId = settlement.CompanyId,
                SeveranceSettlementId = settlement.Id,
                DeductionConceptCode = rawCode,
                ConceptDescription = request.ConceptDescription.Trim(),
                SatDeductionCode = "004",
                Amount = Math.Round(request.AmountOrHours, 2),
                CreatedBy = actor
            });
        }
        else
        {
            if (request.AmountOrHours <= 0m)
                return Result<FiniquitoReceiptLegacyDto>.Failure("El importe de la percepción debe ser mayor a cero.");

            var gross = Math.Round(request.AmountOrHours, 2);
            settlement.Perceptions.Add(new EmployeeSeverancePerceptionItem
            {
                CompanyId = settlement.CompanyId,
                SeveranceSettlementId = settlement.Id,
                PerceptionConceptCode = rawCode,
                ConceptDescription = request.ConceptDescription.Trim(),
                SatPerceptionCode = "001",
                FactorDays = 0m,
                GrossAmount = gross,
                ExemptAmount = 0m,
                TaxableAmount = gross,
                CreatedBy = actor
            });
        }

        RecomputeFiniquitoTotals(settlement, actor, ext.IsFiscal);
        await _context.SaveChangesAsync(cancellationToken);

        return Result<FiniquitoReceiptLegacyDto>.Success(
            MapFiniquitoLegacyDto(settlement, ext, "Concepto agregado correctamente."));
    }

    public async Task<Result<FiniquitoReceiptLegacyDto>> DeleteFiniquitoConceptLegacyAsync(
        int receiptId,
        int companyId,
        int conceptItemId,
        bool isPerception,
        string? user,
        CancellationToken cancellationToken = default)
    {
        var loaded = await LoadFiniquitoAsync(receiptId, companyId, cancellationToken);
        if (!loaded.IsSuccess)
            return Result<FiniquitoReceiptLegacyDto>.Failure(loaded.Error!);

        var (settlement, ext) = loaded.Value;
        if (string.Equals(ext.SubStatus, "AUTORIZADO", StringComparison.OrdinalIgnoreCase))
            return Result<FiniquitoReceiptLegacyDto>.Failure("El recibo de finiquito se encuentra autorizado.");

        var actor = ResolveActor(user);
        if (isPerception)
        {
            var item = settlement.Perceptions.FirstOrDefault(p => p.Id == conceptItemId && !p.IsDeleted);
            if (item is null)
                return Result<FiniquitoReceiptLegacyDto>.Failure("Concepto de percepción no encontrado.");
            item.IsDeleted = true;
            item.DeletedAtUtc = DateTime.UtcNow;
            item.DeletedBy = actor;
        }
        else
        {
            var item = settlement.Deductions.FirstOrDefault(d => d.Id == conceptItemId && !d.IsDeleted);
            if (item is null)
                return Result<FiniquitoReceiptLegacyDto>.Failure("Concepto de deducción no encontrado.");
            item.IsDeleted = true;
            item.DeletedAtUtc = DateTime.UtcNow;
            item.DeletedBy = actor;
        }

        RecomputeFiniquitoTotals(settlement, actor, ext.IsFiscal);
        await _context.SaveChangesAsync(cancellationToken);

        return Result<FiniquitoReceiptLegacyDto>.Success(
            MapFiniquitoLegacyDto(settlement, ext, "Concepto eliminado."));
    }

    public async Task<Result<FiniquitoReceiptLegacyDto>> RecalculateFiniquitoLegacyAsync(
        int receiptId,
        RecalculateFiniquitoLegacyRequest request,
        CancellationToken cancellationToken = default)
    {
        var loaded = await LoadFiniquitoAsync(receiptId, request.CompanyId, cancellationToken);
        if (!loaded.IsSuccess)
            return Result<FiniquitoReceiptLegacyDto>.Failure(loaded.Error!);

        var (settlement, ext) = loaded.Value;
        if (request.PendingPaymentDays != ext.PendingPaymentDays)
            return Result<FiniquitoReceiptLegacyDto>.Failure(MsgPendingDaysChanged);

        if (string.Equals(ext.SubStatus, "AUTORIZADO", StringComparison.OrdinalIgnoreCase))
            return Result<FiniquitoReceiptLegacyDto>.Failure("El recibo ya se encuentra autorizado, desautorizar para recalcular.");

        var actor = ResolveActor(request.User);
        settlement.WorkedDaysPendingAmount = Math.Round(ext.PendingPaymentDays * settlement.DailyBaseSalary, 2);
        RecomputeFiniquitoTotals(settlement, actor, ext.IsFiscal);
        await _context.SaveChangesAsync(cancellationToken);

        return Result<FiniquitoReceiptLegacyDto>.Success(
            MapFiniquitoLegacyDto(settlement, ext, "Finiquito recalculado."));
    }

    public async Task<Result<FiniquitoReceiptLegacyDto>> AuthorizeFiniquitoLegacyAsync(
        int receiptId,
        AuthorizeFiniquitoLegacyRequest request,
        CancellationToken cancellationToken = default)
    {
        var loaded = await LoadFiniquitoAsync(receiptId, request.CompanyId, cancellationToken);
        if (!loaded.IsSuccess)
            return Result<FiniquitoReceiptLegacyDto>.Failure(loaded.Error!);

        var (settlement, ext) = loaded.Value;
        if (string.Equals(ext.SubStatus, "AUTORIZADO", StringComparison.OrdinalIgnoreCase))
            return Result<FiniquitoReceiptLegacyDto>.Failure("El finiquito ya se encuentra autorizado.");

        var actor = ResolveActor(request.User);
        ext.SubStatus = "AUTORIZADO";
        ext.AuthorizationPolicyFolio ??= $"POL-FIN-{settlement.Id:D6}";
        ext.UpdatedAtUtc = DateTime.UtcNow;
        ext.UpdatedBy = actor;

        settlement.Status = SeveranceSettlementStatus.AprobadoRRHH;
        settlement.ApprovedByHR = actor;
        settlement.ApprovedByHRAtUtc = DateTime.UtcNow;
        settlement.UpdatedAtUtc = DateTime.UtcNow;
        settlement.UpdatedBy = actor;

        await _context.SaveChangesAsync(cancellationToken);
        return Result<FiniquitoReceiptLegacyDto>.Success(
            MapFiniquitoLegacyDto(settlement, ext, "Finiquito autorizado"));
    }

    public async Task<Result<FiniquitoReceiptLegacyDto>> UnauthorizeFiniquitoLegacyAsync(
        int receiptId,
        AuthorizeFiniquitoLegacyRequest request,
        CancellationToken cancellationToken = default)
    {
        var loaded = await LoadFiniquitoAsync(receiptId, request.CompanyId, cancellationToken);
        if (!loaded.IsSuccess)
            return Result<FiniquitoReceiptLegacyDto>.Failure(loaded.Error!);

        var (settlement, ext) = loaded.Value;
        if (settlement.Status >= SeveranceSettlementStatus.DispersadoTesoreria)
            return Result<FiniquitoReceiptLegacyDto>.Failure("No es posible desautorizar un finiquito dispersado o ratificado.");

        var actor = ResolveActor(request.User);
        ext.SubStatus = "PENDIENTE";
        ext.UpdatedAtUtc = DateTime.UtcNow;
        ext.UpdatedBy = actor;

        settlement.Status = SeveranceSettlementStatus.Calculado;
        settlement.ApprovedByHR = null;
        settlement.ApprovedByHRAtUtc = null;
        settlement.UpdatedAtUtc = DateTime.UtcNow;
        settlement.UpdatedBy = actor;

        await _context.SaveChangesAsync(cancellationToken);
        return Result<FiniquitoReceiptLegacyDto>.Success(
            MapFiniquitoLegacyDto(settlement, ext, "Finiquito desautorizado"));
    }

    public async Task<Result<string>> DeleteFiniquitoReceiptLegacyAsync(
        int receiptId,
        int companyId,
        string? user,
        CancellationToken cancellationToken = default)
    {
        var loaded = await LoadFiniquitoAsync(receiptId, companyId, cancellationToken);
        if (!loaded.IsSuccess)
            return Result<string>.Failure(loaded.Error!);

        var (settlement, ext) = loaded.Value;
        if (!string.Equals(ext.SubStatus, "PENDIENTE", StringComparison.OrdinalIgnoreCase))
            return Result<string>.Failure("Solo se pueden eliminar recibos de finiquito en estatus PENDIENTE.");

        var actor = ResolveActor(user);
        var now = DateTime.UtcNow;

        settlement.IsDeleted = true;
        settlement.Status = SeveranceSettlementStatus.Cancelado;
        settlement.DeletedAtUtc = now;
        settlement.DeletedBy = actor;

        ext.IsDeleted = true;
        ext.DeletedAtUtc = now;
        ext.DeletedBy = actor;

        foreach (var p in settlement.Perceptions.Where(p => !p.IsDeleted))
        {
            p.IsDeleted = true;
            p.DeletedAtUtc = now;
            p.DeletedBy = actor;
        }

        foreach (var d in settlement.Deductions.Where(d => !d.IsDeleted))
        {
            d.IsDeleted = true;
            d.DeletedAtUtc = now;
            d.DeletedBy = actor;
        }

        await _context.SaveChangesAsync(cancellationToken);
        return Result<string>.Success("Finiquito eliminado correctamente");
    }

    private async Task AddOvertimeFiniquitoConceptAsync(
        EmployeeSeveranceSettlement settlement,
        AddFiniquitoConceptLegacyRequest request,
        string rawCode,
        string normalizedCode,
        string actor,
        CancellationToken cancellationToken)
    {
        var isTriple = normalizedCode == "P_104";
        var multiplier = isTriple ? 3m : 2m;
        var hourlyRate = settlement.DailyBaseSalary > 0m ? Math.Round(settlement.DailyBaseSalary / 8m, 4) : 0m;
        var amount = Math.Round(request.AmountOrHours * hourlyRate * multiplier, 2);
        var overtimeType = isTriple ? "HR3" : "HR2";

        var seq = await _context.OvertimeWorkRecords.CountAsync(cancellationToken) + 1;
        _context.OvertimeWorkRecords.Add(new OvertimeWorkRecord
        {
            Folio = $"OT-FIN-{settlement.Id}-{seq:D4}",
            CompanyId = settlement.CompanyId,
            EmployeeId = settlement.EmployeeId,
            EmployeeNumber = settlement.EmployeeNumber,
            EmployeeFullName = settlement.EmployeeFullName,
            Department = settlement.Department,
            ShiftDate = settlement.TerminationDateUtc.Date,
            HoursRequested = request.AmountOrHours,
            OvertimeType = overtimeType,
            HourlyRateMxn = Math.Round(hourlyRate, 2),
            TotalAmountMxn = amount,
            Reason = string.IsNullOrWhiteSpace(request.ConceptDescription)
                ? $"Horas extra finiquito ({normalizedCode})"
                : request.ConceptDescription.Trim(),
            ApprovalStatus = "APPROVED",
            CreatedBy = actor
        });

        settlement.Perceptions.Add(new EmployeeSeverancePerceptionItem
        {
            CompanyId = settlement.CompanyId,
            SeveranceSettlementId = settlement.Id,
            PerceptionConceptCode = rawCode,
            ConceptDescription = string.IsNullOrWhiteSpace(request.ConceptDescription)
                ? $"Tiempo extra ({overtimeType})"
                : request.ConceptDescription.Trim(),
            SatPerceptionCode = "019",
            FactorDays = request.AmountOrHours,
            GrossAmount = amount,
            ExemptAmount = 0m,
            TaxableAmount = amount,
            Notes = overtimeType,
            CreatedBy = actor
        });
    }

    private static void RecomputeFiniquitoTotals(
        EmployeeSeveranceSettlement settlement,
        string actor,
        bool isFiscal = true)
    {
        var activePerceptions = settlement.Perceptions.Where(p => !p.IsDeleted).ToList();
        var activeDeductions = settlement.Deductions.Where(d => !d.IsDeleted).ToList();

        var gross = Math.Round(activePerceptions.Sum(p => p.GrossAmount), 2);
        var exempt = Math.Round(activePerceptions.Sum(p => p.ExemptAmount), 2);
        var taxable = Math.Round(activePerceptions.Sum(p => p.TaxableAmount), 2);
        var isr = isFiscal ? CalculateEstimatedIsr(taxable) : 0m;
        var totalDeductions = Math.Round(activeDeductions.Sum(d => d.Amount), 2);
        var net = Math.Max(0m, Math.Round(gross - isr - totalDeductions, 2));

        settlement.GrossSeveranceAmount = gross;
        settlement.ExemptSeveranceAmount = exempt;
        settlement.TaxableSeveranceAmount = taxable;
        settlement.IsrWithholdingAmount = isr;
        settlement.TotalDeductionsAmount = totalDeductions;
        settlement.NetSeveranceAmountToPay = net;
        settlement.UpdatedAtUtc = DateTime.UtcNow;
        settlement.UpdatedBy = actor;
    }
}
