using System;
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
    public async Task<Result<TeamDriverSettlementReadOnlyLegacyDto>> GetTeamDriverSettlementByTokenLegacyAsync(
        int companyId,
        string tokenLiquidacion,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || string.IsNullOrWhiteSpace(tokenLiquidacion))
            return Result<TeamDriverSettlementReadOnlyLegacyDto>.Failure("CompanyId y TokenLiquidacion son obligatorios.", "VALIDATION_ERROR");

        var entity = await _context.TeamDriverSettlementReadOnlyRecords
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.CompanyId == companyId && x.TokenLiquidacion == tokenLiquidacion.Trim() && !x.IsDeleted, ct);
        if (entity == null)
            return Result<TeamDriverSettlementReadOnlyLegacyDto>.Failure($"Liquidación con token '{tokenLiquidacion}' no encontrada.", "NOT_FOUND");

        return Result<TeamDriverSettlementReadOnlyLegacyDto>.Success(MapTeamSettlementDto(entity));
    }

    public async Task<Result<TeamDriverSettlementReadOnlyLegacyDto>> SaveTeamDriverSettlementCalculationLegacyAsync(
        SaveTeamDriverSettlementCalculationLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new SaveTeamDriverSettlementCalculationLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<TeamDriverSettlementReadOnlyLegacyDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR");

        TeamDriverSettlementReadOnlyRecord entity;
        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();

        if (request.Id > 0)
        {
            var existing = await _context.TeamDriverSettlementReadOnlyRecords
                .FirstOrDefaultAsync(x => x.Id == request.Id && x.CompanyId == request.CompanyId && !x.IsDeleted, ct);
            if (existing == null)
                return Result<TeamDriverSettlementReadOnlyLegacyDto>.Failure($"Liquidación #{request.Id} no encontrada.", "NOT_FOUND");
            entity = existing;
        }
        else
        {
            entity = new TeamDriverSettlementReadOnlyRecord
            {
                CompanyId = request.CompanyId,
                Status = "BORRADOR",
                CreatedBy = actor
            };
            _context.TeamDriverSettlementReadOnlyRecords.Add(entity);
        }

        entity.TokenLiquidacion = request.TokenLiquidacion.Trim();
        entity.PrimaryOperatorId = request.PrimaryOperatorId;
        entity.PrimaryOperatorName = request.PrimaryOperatorName.Trim();
        entity.SecondaryOperatorId = request.SecondaryOperatorId;
        entity.SecondaryOperatorName = request.SecondaryOperatorName.Trim();
        entity.CurrencyCode = string.Equals(request.CurrencyCode, "DOLARES", StringComparison.OrdinalIgnoreCase)
            ? "USD"
            : (string.IsNullOrWhiteSpace(request.CurrencyCode) ? "MXN" : request.CurrencyCode.Trim().ToUpperInvariant());
        entity.ExchangeRate = request.ExchangeRate;
        entity.PrimarySalary = request.PrimarySalary;
        entity.SecondarySalary = request.SecondarySalary;
        entity.PrimaryAdvances = request.PrimaryAdvances;
        entity.SecondaryAdvances = request.SecondaryAdvances;
        entity.PrimaryExpensesAndCredit = request.PrimaryExpensesAndCredit;
        entity.SecondaryExpensesAndCredit = request.SecondaryExpensesAndCredit;
        entity.PrimaryPerceptions = request.PrimaryPerceptions;
        entity.SecondaryPerceptions = request.SecondaryPerceptions;
        entity.PrimaryDeductions = request.PrimaryDeductions;
        entity.SecondaryDeductions = request.SecondaryDeductions;
        entity.BitacoraIdsCsv = request.BitacoraIdsCsv.Trim();
        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = actor;

        await _context.SaveChangesAsync(ct);
        return Result<TeamDriverSettlementReadOnlyLegacyDto>.Success(MapTeamSettlementDto(entity));
    }

    public async Task<Result<GenerateTeamSettlementResultLegacyDto>> GenerateTeamDriverSettlementLegacyAsync(
        int companyId,
        int recordId,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || recordId <= 0)
            return Result<GenerateTeamSettlementResultLegacyDto>.Failure("CompanyId y RecordId son obligatorios.", "VALIDATION_ERROR");

        var entity = await _context.TeamDriverSettlementReadOnlyRecords
            .FirstOrDefaultAsync(x => x.Id == recordId && x.CompanyId == companyId && !x.IsDeleted, ct);
        if (entity == null)
            return Result<GenerateTeamSettlementResultLegacyDto>.Failure($"Liquidación #{recordId} no encontrada.", "NOT_FOUND");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        entity.Status = "GENERADA";
        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = actor;
        await _context.SaveChangesAsync(ct);

        var op1Net = entity.PrimarySalary + entity.PrimaryPerceptions + entity.PrimaryExpensesAndCredit - entity.PrimaryAdvances - entity.PrimaryDeductions;
        var op2Net = entity.SecondaryOperatorId > 0
            ? entity.SecondarySalary + entity.SecondaryPerceptions + entity.SecondaryExpensesAndCredit - entity.SecondaryAdvances - entity.SecondaryDeductions
            : 0m;

        return Result<GenerateTeamSettlementResultLegacyDto>.Success(new GenerateTeamSettlementResultLegacyDto(
            entity.TokenLiquidacion, entity.Status, op1Net, op2Net, "Qr_Liquidacion.rpt"));
    }

    public async Task<Result<SettlementDeductionSummaryLegacyDto>> QuerySettlementDeductionDetailsLegacyAsync(
        int companyId,
        int? settlementId = null,
        string? deductionType = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<SettlementDeductionSummaryLegacyDto>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var query = _context.SettlementDeductionDetailLegacyRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId);

        if (settlementId is > 0)
            query = query.Where(x => x.SettlementId == settlementId.Value);

        if (!string.IsNullOrWhiteSpace(deductionType) && !string.Equals(deductionType, "TODOS", StringComparison.OrdinalIgnoreCase))
            query = query.Where(x => x.DeductionType == deductionType.Trim().ToUpperInvariant());

        var rows = await query.OrderByDescending(x => x.Id).ToListAsync(ct);
        var items = rows.Select(MapDeductionDto).ToList();

        return Result<SettlementDeductionSummaryLegacyDto>.Success(new SettlementDeductionSummaryLegacyDto(
            items.Count,
            items.Sum(i => i.Amount),
            items.Where(i => i.IsFiscalDeduction).Sum(i => i.Amount),
            items.Where(i => !i.IsFiscalDeduction).Sum(i => i.Amount),
            items));
    }

    public async Task<Result<SettlementDeductionDetailLegacyDto>> UpsertSettlementDeductionDetailLegacyAsync(
        UpsertSettlementDeductionDetailLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new UpsertSettlementDeductionDetailLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<SettlementDeductionDetailLegacyDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var entity = new SettlementDeductionDetailLegacyRecord
        {
            CompanyId = request.CompanyId,
            SettlementId = request.SettlementId,
            OperatorName = request.OperatorName.Trim(),
            DeductionType = request.DeductionType.Trim().ToUpperInvariant(),
            Description = request.Description.Trim(),
            Amount = request.Amount,
            SatDeductionCode = request.SatDeductionCode.Trim(),
            IsFiscalDeduction = request.IsFiscalDeduction,
            SourceReferenceFolio = request.SourceReferenceFolio.Trim(),
            CreatedBy = actor,
            UpdatedAtUtc = DateTime.UtcNow,
            UpdatedBy = actor
        };

        _context.SettlementDeductionDetailLegacyRecords.Add(entity);
        await _context.SaveChangesAsync(ct);
        return Result<SettlementDeductionDetailLegacyDto>.Success(MapDeductionDto(entity));
    }

    private static TeamDriverSettlementReadOnlyLegacyDto MapTeamSettlementDto(TeamDriverSettlementReadOnlyRecord x)
    {
        var op1Net = x.PrimarySalary + x.PrimaryPerceptions + x.PrimaryExpensesAndCredit - x.PrimaryAdvances - x.PrimaryDeductions;
        var op2Net = x.SecondaryOperatorId > 0
            ? x.SecondarySalary + x.SecondaryPerceptions + x.SecondaryExpensesAndCredit - x.SecondaryAdvances - x.SecondaryDeductions
            : 0m;
        return new TeamDriverSettlementReadOnlyLegacyDto(
            x.Id, x.CompanyId, x.TokenLiquidacion, x.PrimaryOperatorId, x.PrimaryOperatorName,
            x.SecondaryOperatorId, x.SecondaryOperatorName, x.CurrencyCode, x.ExchangeRate,
            op1Net, op2Net, x.BitacoraIdsCsv, x.Status);
    }

    private static SettlementDeductionDetailLegacyDto MapDeductionDto(SettlementDeductionDetailLegacyRecord x) => new(
        x.Id, x.CompanyId, x.SettlementId, x.OperatorName, x.DeductionType, x.Description,
        x.Amount, x.SatDeductionCode, x.IsFiscalDeduction, x.SourceReferenceFolio);
}
