using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class EmployeeSeveranceService
{
    public async Task<Result<FiniquitoNoFiscalReceiptLegacyDto>> GetFiniquitoNoFiscalLegacyAsync(
        int companyId,
        int receiptId,
        CancellationToken cancellationToken = default)
    {
        var loaded = await LoadFiniquitoAsync(receiptId, companyId, cancellationToken);
        if (!loaded.IsSuccess)
            return Result<FiniquitoNoFiscalReceiptLegacyDto>.Failure(loaded.Error!);

        var (settlement, ext) = loaded.Value;
        if (ext.IsFiscal)
            return Result<FiniquitoNoFiscalReceiptLegacyDto>.Failure("El recibo corresponde a un finiquito fiscal; utilice la vista fiscal.");

        return Result<FiniquitoNoFiscalReceiptLegacyDto>.Success(
            MapFiniquitoNoFiscalLegacyDto(settlement, ext, "OK"));
    }

    public async Task<Result<FiniquitoNoFiscalReceiptLegacyDto>> SaveFiniquitoNoFiscalLegacyAsync(
        SaveFiniquitoReceiptLegacyRequest request,
        CancellationToken cancellationToken = default)
    {
        var saved = await SaveFiniquitoInternalAsync(request, isFiscal: false, cancellationToken);
        if (!saved.IsSuccess)
            return Result<FiniquitoNoFiscalReceiptLegacyDto>.Failure(saved.Error!);

        return Result<FiniquitoNoFiscalReceiptLegacyDto>.Success(
            ToNoFiscalDto(saved.Value!, isFiscal: false));
    }

    public async Task<Result<FiniquitoNoFiscalReceiptLegacyDto>> RecalculateFiniquitoNoFiscalLegacyAsync(
        int receiptId,
        RecalculateFiniquitoLegacyRequest request,
        CancellationToken cancellationToken = default)
    {
        var loaded = await LoadFiniquitoAsync(receiptId, request.CompanyId, cancellationToken);
        if (!loaded.IsSuccess)
            return Result<FiniquitoNoFiscalReceiptLegacyDto>.Failure(loaded.Error!);

        if (loaded.Value.Extension.IsFiscal)
            return Result<FiniquitoNoFiscalReceiptLegacyDto>.Failure("El recibo corresponde a un finiquito fiscal; utilice la vista fiscal.");

        var result = await RecalculateFiniquitoLegacyAsync(receiptId, request, cancellationToken);
        if (!result.IsSuccess)
            return Result<FiniquitoNoFiscalReceiptLegacyDto>.Failure(result.Error!);

        return Result<FiniquitoNoFiscalReceiptLegacyDto>.Success(
            ToNoFiscalDto(result.Value!, isFiscal: false));
    }

    public async Task<Result<FiniquitoNoFiscalReceiptLegacyDto>> RegenerateFiniquitoNoFiscalAmountsLegacyAsync(
        int receiptId,
        AuthorizeFiniquitoLegacyRequest request,
        CancellationToken cancellationToken = default)
    {
        var loaded = await LoadFiniquitoAsync(receiptId, request.CompanyId, cancellationToken);
        if (!loaded.IsSuccess)
            return Result<FiniquitoNoFiscalReceiptLegacyDto>.Failure(loaded.Error!);

        var (settlement, ext) = loaded.Value;
        if (string.Equals(ext.SubStatus, "AUTORIZADO", StringComparison.OrdinalIgnoreCase))
            return Result<FiniquitoNoFiscalReceiptLegacyDto>.Failure("El recibo ya se encuentra autorizado, desautorizar para regenerar importes.");

        var actor = ResolveActor(request.User);
        ext.IsFiscal = false;
        ext.UpdatedAtUtc = DateTime.UtcNow;
        ext.UpdatedBy = actor;

        settlement.WorkedDaysPendingAmount = Math.Round(ext.PendingPaymentDays * settlement.DailyBaseSalary, 2);
        var pendingPerception = settlement.Perceptions.FirstOrDefault(p => !p.IsDeleted && p.PerceptionConceptCode == "P-001");
        if (pendingPerception is not null)
        {
            pendingPerception.FactorDays = ext.PendingPaymentDays;
            pendingPerception.GrossAmount = settlement.WorkedDaysPendingAmount;
            pendingPerception.TaxableAmount = settlement.WorkedDaysPendingAmount;
        }

        RecomputeFiniquitoTotals(settlement, actor, isFiscal: false);
        await _context.SaveChangesAsync(cancellationToken);

        return Result<FiniquitoNoFiscalReceiptLegacyDto>.Success(
            MapFiniquitoNoFiscalLegacyDto(settlement, ext, "Importes no fiscales regenerados."));
    }

    public async Task<Result<FiniquitoNoFiscalReceiptLegacyDto>> AuthorizeFiniquitoNoFiscalLegacyAsync(
        int receiptId,
        AuthorizeFiniquitoLegacyRequest request,
        CancellationToken cancellationToken = default)
    {
        var loaded = await LoadFiniquitoAsync(receiptId, request.CompanyId, cancellationToken);
        if (!loaded.IsSuccess)
            return Result<FiniquitoNoFiscalReceiptLegacyDto>.Failure(loaded.Error!);

        var (settlement, ext) = loaded.Value;
        if (ext.IsFiscal)
            return Result<FiniquitoNoFiscalReceiptLegacyDto>.Failure("El recibo corresponde a un finiquito fiscal; utilice la autorización fiscal.");

        if (string.Equals(ext.SubStatus, "AUTORIZADO", StringComparison.OrdinalIgnoreCase))
            return Result<FiniquitoNoFiscalReceiptLegacyDto>.Failure("El finiquito ya se encuentra autorizado.");

        var actor = ResolveActor(request.User);
        ext.SubStatus = "AUTORIZADO";
        ext.AuthorizationPolicyFolio ??= $"POL-FIN-NF-{settlement.Id:D6}";
        ext.UpdatedAtUtc = DateTime.UtcNow;
        ext.UpdatedBy = actor;

        settlement.Status = SeveranceSettlementStatus.AprobadoRRHH;
        settlement.ApprovedByHR = actor;
        settlement.ApprovedByHRAtUtc = DateTime.UtcNow;
        settlement.UpdatedAtUtc = DateTime.UtcNow;
        settlement.UpdatedBy = actor;

        await _context.SaveChangesAsync(cancellationToken);
        return Result<FiniquitoNoFiscalReceiptLegacyDto>.Success(
            MapFiniquitoNoFiscalLegacyDto(settlement, ext, "Finiquito autorizado"));
    }

    public async Task<Result<FiniquitoNoFiscalReceiptLegacyDto>> UnauthorizeFiniquitoNoFiscalLegacyAsync(
        int receiptId,
        AuthorizeFiniquitoLegacyRequest request,
        CancellationToken cancellationToken = default)
    {
        var loaded = await LoadFiniquitoAsync(receiptId, request.CompanyId, cancellationToken);
        if (!loaded.IsSuccess)
            return Result<FiniquitoNoFiscalReceiptLegacyDto>.Failure(loaded.Error!);

        var (settlement, ext) = loaded.Value;
        if (ext.IsFiscal)
            return Result<FiniquitoNoFiscalReceiptLegacyDto>.Failure("El recibo corresponde a un finiquito fiscal; utilice la desautorización fiscal.");

        if (settlement.Status >= SeveranceSettlementStatus.DispersadoTesoreria)
            return Result<FiniquitoNoFiscalReceiptLegacyDto>.Failure("No es posible desautorizar un finiquito dispersado o ratificado.");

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
        return Result<FiniquitoNoFiscalReceiptLegacyDto>.Success(
            MapFiniquitoNoFiscalLegacyDto(settlement, ext, "Finiquito desautorizado"));
    }

    private static FiniquitoNoFiscalReceiptLegacyDto MapFiniquitoNoFiscalLegacyDto(
        EmployeeSeveranceSettlement settlement,
        SeveranceReceiptLegacyExtension ext,
        string message) =>
        ToNoFiscalDto(MapFiniquitoLegacyDto(settlement, ext, message), ext.IsFiscal);

    private static FiniquitoNoFiscalReceiptLegacyDto ToNoFiscalDto(
        FiniquitoReceiptLegacyDto dto,
        bool isFiscal) =>
        new(
            dto.ReceiptId,
            dto.CompanyId,
            dto.EmployeeId,
            dto.EmployeeFullName,
            dto.SubStatus,
            isFiscal,
            dto.HireDateUtc,
            dto.TerminationDateUtc,
            dto.DailyBaseSalary,
            dto.PendingPaymentDays,
            dto.IsLiquidacion,
            dto.IsrCalculationType,
            dto.GrossAmount,
            dto.IsrAmount,
            dto.TotalDeductionsAmount,
            dto.NetPayAmount,
            dto.AuthorizationPolicyFolio,
            dto.Perceptions,
            dto.Deductions,
            dto.Message);
}
