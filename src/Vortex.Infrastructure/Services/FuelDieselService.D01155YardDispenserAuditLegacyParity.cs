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

public partial class FuelDieselService
{
    public async Task<Result<YardFuelDispenserAuditSummaryLegacyDto>> QueryYardFuelDispenserAuditsLegacyAsync(
        int companyId,
        string? tankCode = null,
        string? dispenserHoseCode = null,
        string? economicNumber = null,
        string? efficiencyStatus = null,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<YardFuelDispenserAuditSummaryLegacyDto>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var query = _context.YardFuelDispenserAuditRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(tankCode))
            query = query.Where(x => x.TankCode.Contains(tankCode.Trim()));

        if (!string.IsNullOrWhiteSpace(dispenserHoseCode))
            query = query.Where(x => x.DispenserHoseCode.Contains(dispenserHoseCode.Trim()));

        if (!string.IsNullOrWhiteSpace(economicNumber))
            query = query.Where(x => x.EconomicNumber.Contains(economicNumber.Trim()));

        if (!string.IsNullOrWhiteSpace(efficiencyStatus))
            query = query.Where(x => x.EfficiencyStatus == efficiencyStatus.Trim().ToUpperInvariant());

        if (startDateUtc.HasValue)
            query = query.Where(x => x.DispensedAtUtc >= startDateUtc.Value);

        if (endDateUtc.HasValue)
            query = query.Where(x => x.DispensedAtUtc <= endDateUtc.Value);

        var rows = await query.OrderByDescending(x => x.DispensedAtUtc).ThenByDescending(x => x.Id).ToListAsync(ct);

        var dtos = rows.Select(MapYardDispenserDto).ToList();
        var totalLiters = dtos.Sum(x => x.LitersDispensed);
        var avgEff = dtos.Count > 0 ? Math.Round(dtos.Average(x => x.CalculatedEfficiencyKmpl), 4) : 0m;
        var anomalies = dtos.Count(x => x.EfficiencyStatus != "NORMAL");

        return Result<YardFuelDispenserAuditSummaryLegacyDto>.Success(new YardFuelDispenserAuditSummaryLegacyDto(
            dtos.Count, totalLiters, avgEff, anomalies, dtos));
    }

    public async Task<Result<YardFuelDispenserAuditLegacyDto>> RegisterYardFuelDispenserAuditLegacyAsync(
        RegisterYardFuelDispenserAuditLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new RegisterYardFuelDispenserAuditLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<YardFuelDispenserAuditLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        decimal kmTraveled = Math.Max(0m, request.OdometerKm - request.PreviousOdometerKm);
        decimal efficiencyKmpl = request.LitersDispensed > 0m
            ? Math.Round(kmTraveled / request.LitersDispensed, 4)
            : 0m;

        string status = "NORMAL";
        if (request.EcmOdometerKm > 0m && Math.Abs(request.OdometerKm - request.EcmOdometerKm) > 150m)
        {
            status = "ANOMALIA_ODOMETRO";
        }
        else if (request.ExpectedEfficiencyKmpl > 0m && efficiencyKmpl < request.ExpectedEfficiencyKmpl * 0.80m)
        {
            status = "ALERTA_BAJO_RENDIMIENTO";
        }

        var nowUtc = DateTime.UtcNow;
        var folio = request.TransactionFolio.Trim().ToUpperInvariant();
        var entity = await _context.YardFuelDispenserAuditRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.TransactionFolio == folio, ct);

        if (entity == null)
        {
            entity = new YardFuelDispenserAuditRecord
            {
                CompanyId = request.CompanyId,
                TransactionFolio = folio,
                CreatedBy = request.User.Trim(),
                CreatedAtUtc = nowUtc
            };
            _context.YardFuelDispenserAuditRecords.Add(entity);
        }

        entity.TankCode = request.TankCode.Trim().ToUpperInvariant();
        entity.DispenserHoseCode = request.DispenserHoseCode.Trim().ToUpperInvariant();
        entity.EconomicNumber = request.EconomicNumber.Trim().ToUpperInvariant();
        entity.OperatorName = request.OperatorName.Trim();
        entity.DispensedAtUtc = request.DispensedAtUtc;
        entity.LitersDispensed = request.LitersDispensed;
        entity.OdometerKm = request.OdometerKm;
        entity.EcmOdometerKm = request.EcmOdometerKm;
        entity.PreviousOdometerKm = request.PreviousOdometerKm;
        entity.CalculatedEfficiencyKmpl = efficiencyKmpl;
        entity.ExpectedEfficiencyKmpl = request.ExpectedEfficiencyKmpl;
        entity.EfficiencyStatus = status;
        entity.UpdatedBy = request.User.Trim();
        entity.UpdatedAtUtc = nowUtc;

        await _context.SaveChangesAsync(ct);
        return Result<YardFuelDispenserAuditLegacyDto>.Success(MapYardDispenserDto(entity));
    }

    private static YardFuelDispenserAuditLegacyDto MapYardDispenserDto(YardFuelDispenserAuditRecord x)
    {
        return new YardFuelDispenserAuditLegacyDto(
            x.Id, x.CompanyId, x.TransactionFolio, x.TankCode, x.DispenserHoseCode,
            x.EconomicNumber, x.OperatorName, x.DispensedAtUtc, x.LitersDispensed,
            x.OdometerKm, x.EcmOdometerKm, x.PreviousOdometerKm,
            x.CalculatedEfficiencyKmpl, x.ExpectedEfficiencyKmpl, x.EfficiencyStatus);
    }
}
