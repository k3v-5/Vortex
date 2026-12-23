using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Features.TollAudit;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class TollAuditService
{
    #region Concessionaire Statements & Invoice Reconciliation

    public async Task<Result<List<TollConcessionaireStatementDto>>> GetStatementsAsync(CancellationToken ct = default)
    {
        var list = await _dbContext.TollConcessionaireStatements
            .AsNoTracking()
            .OrderByDescending(s => s.StatementDateUtc)
            .ToListAsync(ct);

        var dtos = list.Select(MapToStatementDto).ToList();
        return Result<List<TollConcessionaireStatementDto>>.Success(dtos);
    }

    public async Task<Result<TollConcessionaireStatementDto>> CreateStatementAsync(CreateConcessionaireStatementCommand command, CancellationToken ct = default)
    {
        if (command == null)
            return Result<TollConcessionaireStatementDto>.Failure("El comando no puede ser nulo.");

        var statement = new TollConcessionaireStatement
        {
            CompanyId = CurrentCompanyId,
            ProviderId = command.ProviderId,
            ProviderName = command.ProviderName.Trim(),
            StatementFolio = command.StatementFolio.Trim(),
            StatementDateUtc = command.StatementDateUtc,
            InvoiceUuid = command.InvoiceUuid?.Trim() ?? string.Empty,
            TotalGrossAmount = command.TotalGrossAmount,
            TotalVatAmount = command.TotalVatAmount,
            TotalNetAmount = command.TotalNetAmount,
            CrossingCount = command.CrossingCount,
            ReconciledCount = 0,
            DiscrepancyCount = 0,
            Status = TollStatementStatus.Imported,
            Notes = command.Notes?.Trim() ?? string.Empty
        };

        _dbContext.TollConcessionaireStatements.Add(statement);
        await _dbContext.SaveChangesAsync(ct);

        return Result<TollConcessionaireStatementDto>.Success(MapToStatementDto(statement));
    }

    public async Task<Result<TollConcessionaireStatementDto>> ReconcileStatementAsync(ReconcileStatementWithInvoiceCommand command, CancellationToken ct = default)
    {
        if (command == null || command.CrossingEventIds == null || command.CrossingEventIds.Count == 0)
            return Result<TollConcessionaireStatementDto>.Failure("Debe especificarse el estado de cuenta y cruces a conciliar.");

        var statement = await _dbContext.TollConcessionaireStatements.FirstOrDefaultAsync(s => s.Id == command.StatementId, ct);
        if (statement == null)
            return Result<TollConcessionaireStatementDto>.Failure($"No se encontró el estado de cuenta con ID {command.StatementId}.");

        statement.InvoiceUuid = command.InvoiceUuid?.Trim() ?? statement.InvoiceUuid;

        var crossings = await _dbContext.TollCrossingEvents
            .Where(c => command.CrossingEventIds.Contains(c.Id))
            .ToListAsync(ct);

        decimal calculatedTotal = crossings.Sum(c => c.ChargedAmount);

        var policy = _policyProvider.GetPolicy<ITollAuditPolicy>(CurrentCompanyId);
        var valRes = policy.ValidateConcessionaireStatementReconciliation(statement, calculatedTotal);
        if (!valRes.IsSuccess)
        {
            return Result<TollConcessionaireStatementDto>.Failure(valRes.Error);
        }

        foreach (var c in crossings)
        {
            c.ConcessionaireInvoiceId = statement.Id;
            c.InvoiceUuid = statement.InvoiceUuid;
            c.ReconciliationDateUtc = DateTime.UtcNow;
            c.ReconciledBy = "USER_SESSION";
            if (c.Status == TollCrossingStatus.Pending)
                c.Status = TollCrossingStatus.Reconciled;
        }

        statement.ReconciledCount = crossings.Count;
        statement.Status = TollStatementStatus.FullyReconciled;
        statement.ReconciledAtUtc = DateTime.UtcNow;
        if (!string.IsNullOrWhiteSpace(command.Notes))
            statement.Notes += $" | Conciliado con UUID {statement.InvoiceUuid}: {command.Notes.Trim()}";

        await _dbContext.SaveChangesAsync(ct);

        _logger.LogInformation("Estado de cuenta {Folio} conciliado exitosamente con UUID {Uuid}.", statement.StatementFolio, statement.InvoiceUuid);
        return Result<TollConcessionaireStatementDto>.Success(MapToStatementDto(statement));
    }

    #endregion

    #region KPIs

    public async Task<Result<TollAuditKpisDto>> GetKpisAsync(CancellationToken ct = default)
    {
        int totalBooths = await _dbContext.ElectronicTollBooths.CountAsync(b => b.IsActive, ct);
        int activeTags = await _dbContext.TollAuditDeviceTags.CountAsync(t => t.Status == TollTagStatus.Active, ct);

        var startOfMonth = new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month, 1, 0, 0, 0, DateTimeKind.Utc);
        var monthCrossings = await _dbContext.TollCrossingEvents
            .Where(c => c.CrossingDateTimeUtc >= startOfMonth)
            .ToListAsync(ct);

        int totalCrossingsMonth = monthCrossings.Count;
        decimal totalChargedMonth = monthCrossings.Sum(c => c.ChargedAmount);
        int reconciledCrossings = monthCrossings.Count(c => c.Status == TollCrossingStatus.Reconciled);

        var pendingDiscrepanciesList = await _dbContext.TollDiscrepancyAudits
            .Where(d => d.Resolution == TollDiscrepancyResolution.Pending)
            .ToListAsync(ct);

        int pendingDiscrepancies = pendingDiscrepanciesList.Count;
        decimal financialImpactDiscrepancies = pendingDiscrepanciesList.Sum(d => d.FinancialImpact);

        var deductedList = await _dbContext.TollDiscrepancyAudits
            .Where(d => d.ResolvedAtUtc >= startOfMonth &&
                       (d.Resolution == TollDiscrepancyResolution.OperatorDeduction || d.Resolution == TollDiscrepancyResolution.CarrierDeduction))
            .ToListAsync(ct);

        decimal deductedToOperatorsMonth = deductedList.Sum(d => d.FinancialImpact);

        var kpi = new TollAuditKpisDto(
            totalBooths,
            activeTags,
            totalCrossingsMonth,
            totalChargedMonth,
            reconciledCrossings,
            pendingDiscrepancies,
            financialImpactDiscrepancies,
            deductedToOperatorsMonth
        );

        return Result<TollAuditKpisDto>.Success(kpi);
    }

    #endregion

    #region Mapping & Helper Methods

    private static ElectronicTollBoothDto MapToBoothDto(ElectronicTollBooth b) => new(
        b.Id,
        b.CompanyId,
        b.Code,
        b.Name,
        b.SctName,
        b.ConcessionaireProviderId,
        b.ProviderName,
        b.RouteType,
        b.StandardAxleClass,
        b.Rate2Axles,
        b.Rate3Axles,
        b.Rate4Axles,
        b.Rate5Axles,
        b.Rate6Axles,
        b.Rate7Axles,
        b.Rate8Axles,
        b.Rate9Axles,
        b.TaxRate,
        b.IsActive,
        b.Latitude,
        b.Longitude,
        b.Comments
    );

    private static TollCrossingEventDto MapToCrossingDto(TollCrossingEvent c) => new(
        c.Id,
        c.CompanyId,
        c.CrossingFolio,
        c.TagNumber,
        c.EconomicNumber,
        c.VehicleId,
        c.DriverId,
        c.DriverName,
        c.TripAssignmentId,
        c.TripFolio,
        c.CrossingDateTimeUtc,
        c.BoothId,
        c.BoothCode,
        c.BoothName,
        c.LaneNumber,
        c.BilledAxleClass,
        c.AuthorizedAxleClass,
        c.ChargedAmount,
        c.ExpectedAmount,
        c.DifferenceAmount,
        c.Status,
        c.VerificationSource,
        c.ConcessionaireInvoiceId,
        c.InvoiceUuid,
        c.GpsVerificationStatus,
        c.ReconciliationDateUtc,
        c.ReconciledBy,
        c.Comments,
        c.AuditSignatureSha256
    );

    private static TollConcessionaireStatementDto MapToStatementDto(TollConcessionaireStatement s) => new(
        s.Id,
        s.CompanyId,
        s.ProviderId,
        s.ProviderName,
        s.StatementFolio,
        s.StatementDateUtc,
        s.InvoiceUuid,
        s.TotalGrossAmount,
        s.TotalVatAmount,
        s.TotalNetAmount,
        s.CrossingCount,
        s.ReconciledCount,
        s.DiscrepancyCount,
        s.Status,
        s.ReconciledAtUtc,
        s.ClosedAtUtc,
        s.Notes
    );

    private static string ComputeSha256(string rawData)
    {
        return Vortex.Common.Security.AuditDigestHelper.ComputeHexUpper(rawData);
    }

    #endregion
}
