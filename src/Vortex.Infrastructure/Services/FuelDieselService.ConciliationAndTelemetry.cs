using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Common.Results;
using Vortex.Application.Features.FuelDiesel.DTOs;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class FuelDieselService
{
    public async Task<List<FuelInvoiceConciliationMatchDto>> GetConciliationMatchesAsync(
        string? matchStatus = null,
        CancellationToken cancellationToken = default)
    {
        var query = _context.FuelInvoiceConciliationMatches.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(matchStatus))
            query = query.Where(m => m.MatchStatus == matchStatus);

        var list = await query
            .OrderByDescending(m => m.InvoiceDateUtc)
            .ToListAsync(cancellationToken);

        return list.Select(MapToConciliationDto).ToList();
    }

    public async Task<Result<FuelInvoiceConciliationMatchDto>> ConciliateInvoiceAsync(
        ConciliateFuelInvoiceRequest request,
        CancellationToken cancellationToken = default)
    {
        var loading = await _context.FuelLoadingEvents
            .FirstOrDefaultAsync(l => l.Id == request.FuelLoadingEventId, cancellationToken);

        if (loading == null)
            return Result<FuelInvoiceConciliationMatchDto>.Failure("Evento de carga no encontrado.");

        var policy = _policyProvider.GetPolicy<IFuelDieselPolicy>(CurrentCompanyId);

        var varLiters = request.InvoicedLiters - loading.LitersLoaded;
        var varAmount = request.InvoicedAmount - loading.TotalCost;

        var tolCheck = policy.ValidateInvoiceTolerance(loading.TotalCost, request.InvoicedAmount);
        var matchStatus = tolCheck.IsValid
            ? (Math.Abs(varAmount) == 0 ? "CONCILIADO_EXACTO" : "CONCILIADO_TOLERANCIA")
            : "DESVIADO";

        var match = new FuelInvoiceConciliationMatch
        {
            CompanyId = CurrentCompanyId,
            FuelLoadingEventId = request.FuelLoadingEventId,
            SupplierInvoiceFolio = request.SupplierInvoiceFolio,
            FiscalUuid = request.FiscalUuid,
            SupplierRfc = request.SupplierRfc.ToUpperInvariant(),
            InvoiceDateUtc = request.InvoiceDateUtc,
            InvoicedLiters = request.InvoicedLiters,
            InvoicedAmount = request.InvoicedAmount,
            DispatchedLiters = loading.LitersLoaded,
            DispatchedAmount = loading.TotalCost,
            VarianceLiters = varLiters,
            VarianceAmount = varAmount,
            MatchStatus = matchStatus,
            PassedToAccountsPayable = false,
            ConciliatedAtUtc = DateTime.UtcNow,
            ConciliatedBy = request.ConciliatedBy,
            Observations = request.Observations,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = request.ConciliatedBy
        };

        if (matchStatus != "DESVIADO")
        {
            loading.Status = "CONCILIADO_FACTURA";
            loading.UpdatedAtUtc = DateTime.UtcNow;
        }

        _context.FuelInvoiceConciliationMatches.Add(match);
        await _context.SaveChangesAsync(cancellationToken);

        return Result<FuelInvoiceConciliationMatchDto>.Success(MapToConciliationDto(match));
    }

    public async Task<Result<FuelInvoiceConciliationMatchDto>> PassToAccountsPayableAsync(
        PassToAccountsPayableRequest request,
        CancellationToken cancellationToken = default)
    {
        var match = await _context.FuelInvoiceConciliationMatches
            .FirstOrDefaultAsync(m => m.Id == request.ConciliationMatchId, cancellationToken);

        if (match == null)
            return Result<FuelInvoiceConciliationMatchDto>.Failure("Registro de conciliación no encontrado.");

        if (match.MatchStatus == "DESVIADO" || match.MatchStatus == "RECHAZADO")
            return Result<FuelInvoiceConciliationMatchDto>.Failure("No se puede transferir a CXP una factura desviada o rechazada sin aclaración.");

        match.PassedToAccountsPayable = true;
        match.CxpFolio = request.CxpFolio;
        match.UpdatedAtUtc = DateTime.UtcNow;
        match.UpdatedBy = request.ApprovedBy;

        var loading = await _context.FuelLoadingEvents
            .FirstOrDefaultAsync(l => l.Id == match.FuelLoadingEventId, cancellationToken);
        if (loading != null)
        {
            loading.Status = "PASADO_CXP";
            loading.UpdatedAtUtc = DateTime.UtcNow;
        }

        await _context.SaveChangesAsync(cancellationToken);
        return Result<FuelInvoiceConciliationMatchDto>.Success(MapToConciliationDto(match));
    }

    public async Task<List<FuelTelemetryEcmComparisonDto>> GetTelemetryComparisonsAsync(
        string? vehicleCode = null,
        string? tripFolio = null,
        CancellationToken cancellationToken = default)
    {
        var query = _context.FuelTelemetryEcmComparisons.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(vehicleCode))
            query = query.Where(c => c.VehicleCode == vehicleCode);

        if (!string.IsNullOrWhiteSpace(tripFolio))
            query = query.Where(c => c.TripFolio == tripFolio);

        var list = await query
            .OrderByDescending(c => c.ComparisonDateUtc)
            .ToListAsync(cancellationToken);

        return list.Select(MapToEcmDto).ToList();
    }

    public async Task<Result<FuelTelemetryEcmComparisonDto>> CreateEcmComparisonAsync(
        RegisterEcmTelemetryComparisonRequest request,
        CancellationToken cancellationToken = default)
    {
        var policy = _policyProvider.GetPolicy<IFuelDieselPolicy>(CurrentCompanyId);

        var varLiters = request.ActualPumpLoadedLiters - request.EcmFuelConsumedLiters;
        var varPct = request.EcmFuelConsumedLiters > 0
            ? Math.Round((varLiters / request.EcmFuelConsumedLiters) * 100m, 2)
            : 0m;

        decimal calcEff = request.ActualPumpLoadedLiters > 0 && request.EcmFuelConsumedLiters > 0
            ? Math.Round(request.EcmEfficiencyKmL * (request.EcmFuelConsumedLiters / request.ActualPumpLoadedLiters), 4)
            : request.EcmEfficiencyKmL;

        var effValidation = policy.ValidateEfficiencyVariance(request.EcmEfficiencyKmL, calcEff);

        var comparison = new FuelTelemetryEcmComparison
        {
            CompanyId = CurrentCompanyId,
            VehicleCode = request.VehicleCode,
            TripFolio = request.TripFolio,
            DriverId = request.DriverId,
            DriverFullName = request.DriverFullName,
            EcmFuelConsumedLiters = request.EcmFuelConsumedLiters,
            ActualPumpLoadedLiters = request.ActualPumpLoadedLiters,
            VarianceLiters = varLiters,
            VariancePercentage = varPct,
            EcmEfficiencyKmL = request.EcmEfficiencyKmL,
            CalculatedEfficiencyKmL = calcEff,
            DeviationSeverity = effValidation.Severity,
            ComparisonDateUtc = DateTime.UtcNow,
            DiagnosticNotes = request.DiagnosticNotes,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "ECM_TELEMETRY_DAEMON"
        };

        _context.FuelTelemetryEcmComparisons.Add(comparison);
        await _context.SaveChangesAsync(cancellationToken);

        return Result<FuelTelemetryEcmComparisonDto>.Success(MapToEcmDto(comparison));
    }

    private static FuelDispatchVoucherDto MapToVoucherDto(FuelDispatchVoucher v) => new(
        v.Id, v.CompanyId, v.Folio, v.VehicleCode, v.DriverId, v.DriverFullName, v.TripFolio,
        v.GasStationId, v.GasStationName, v.FuelType, v.RequestedLiters, v.ConfirmedLiters,
        v.UnitPrice, v.SubtotalAmount, v.VatPercentage, v.VatAmount, v.IepsAmount, v.TotalAmount,
        v.OdometerReading, v.OdometerEcm, v.Status, v.IsExternalPermit, v.ExternalCarrierName ?? "",
        v.Notes ?? "", v.ValidityStartDateUtc, v.ValidityEndDateUtc, v.AuthorizedAtUtc,
        v.AuthorizedBy ?? "", v.CreatedAtUtc
    );

    private static FuelLoadingEventDto MapToLoadingDto(FuelLoadingEvent e) => new(
        e.Id, e.CompanyId, e.VoucherId, e.LoadingFolio, e.VehicleCode, e.DriverId, e.DriverFullName,
        e.TripFolio, e.FuelCardNumber, e.TicketNumber, e.AuthorizationCode, e.GasStationId,
        e.GasStationName, e.FuelDateUtc, e.LitersLoaded, e.CostPerLiter, e.TotalCost,
        e.OdometerAtLoading, e.PreviousOdometer, e.KilometersTraveled, e.EfficiencyKmL,
        e.Status, e.IsFullTank, e.Notes ?? "", e.CreatedAtUtc
    );

    private static FuelGasStationDispensaryDto MapToStationDto(FuelGasStationDispensary s) => new(
        s.Id, s.CompanyId, s.StationCode, s.StationName, s.SupplierRfc, s.SupplierCommercialName,
        s.CrePermitNumber, s.HighwayLocation, s.State, s.Latitude, s.Longitude,
        s.HasDirectCreditAgreement, s.AcceptsElectronicCard, s.AcceptsVoucherPaper,
        s.ContactPhone ?? "", s.ContactEmail ?? "", s.IsActive, s.CreatedAtUtc
    );

    private static FuelPriceAgreementDto MapToAgreementDto(FuelPriceAgreement a) => new(
        a.Id, a.CompanyId, a.GasStationId, a.AgreementCode, a.FuelType, a.ContractedPricePerLiter,
        a.WholesaleDiscountPerLiter, a.NetPricePerLiter, a.EffectiveStartDateUtc,
        a.EffectiveEndDateUtc, a.IsActive, a.Notes ?? "", a.CreatedAtUtc
    );

    private static FuelInvoiceConciliationMatchDto MapToConciliationDto(FuelInvoiceConciliationMatch m) => new(
        m.Id, m.CompanyId, m.FuelLoadingEventId, m.SupplierInvoiceFolio, m.FiscalUuid,
        m.SupplierRfc, m.InvoiceDateUtc, m.InvoicedLiters, m.InvoicedAmount,
        m.DispatchedLiters, m.DispatchedAmount, m.VarianceLiters, m.VarianceAmount,
        m.MatchStatus, m.PassedToAccountsPayable, m.CxpFolio ?? "", m.ConciliatedAtUtc,
        m.ConciliatedBy ?? "", m.Observations ?? "", m.CreatedAtUtc
    );

    private static FuelTelemetryEcmComparisonDto MapToEcmDto(FuelTelemetryEcmComparison c) => new(
        c.Id, c.CompanyId, c.VehicleCode, c.TripFolio, c.DriverId, c.DriverFullName,
        c.EcmFuelConsumedLiters, c.ActualPumpLoadedLiters, c.VarianceLiters,
        c.VariancePercentage, c.EcmEfficiencyKmL, c.CalculatedEfficiencyKmL,
        c.DeviationSeverity, c.ComparisonDateUtc, c.DiagnosticNotes ?? "", c.CreatedAtUtc
    );
}
