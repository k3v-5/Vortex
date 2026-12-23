using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services;

public partial class FirstMilePickupService : IFirstMilePickupService
{
    private readonly VortexDbContext _context;
    private readonly ITenantPolicyProvider _policyProvider;
    private readonly ITenantContext? _tenantContext;
    private readonly ILogger<FirstMilePickupService>? _logger;

    public FirstMilePickupService(
        VortexDbContext context,
        ITenantPolicyProvider policyProvider,
        ITenantContext? tenantContext = null,
        ILogger<FirstMilePickupService>? logger = null)
    {
        _context = context;
        _policyProvider = policyProvider;
        _tenantContext = tenantContext;
        _logger = logger;
    }

    public async Task<Result<FirstMilePickupDashboardSummaryDto>> GetDashboardSummaryAsync(int companyId, CancellationToken ct = default)
    {
        var now = DateTime.UtcNow;
        var startOfMonth = new DateTime(now.Year, now.Month, 1, 0, 0, 0, DateTimeKind.Utc);
        var startOfDay = new DateTime(now.Year, now.Month, now.Day, 0, 0, 0, DateTimeKind.Utc);

        var query = _context.FirstMilePickupOrders
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId);

        var totalScheduledPickupsToday = await query
            .CountAsync(x => x.ScheduledPickupDateUtc >= startOfDay && x.ScheduledPickupDateUtc < startOfDay.AddDays(1) && x.Status == FirstMilePickupStatus.Scheduled, ct);

        var totalActivePickupsInProgress = await query
            .CountAsync(x => x.Status == FirstMilePickupStatus.EnRouteToOrigin || x.Status == FirstMilePickupStatus.AtOriginLoading || x.Status == FirstMilePickupStatus.IncidentDelayed, ct);

        var totalCompletedPickupsThisMonth = await query
            .CountAsync(x => x.Status == FirstMilePickupStatus.Completed && x.ActualDepartureDateUtc >= startOfMonth, ct);

        var totalOpenIncidentsReported = await _context.PickupDeliveryIncidentRecords
            .AsNoTracking()
            .CountAsync(x => x.FirstMilePickupOrder!.CompanyId == companyId && x.ResolutionStatus == "PendingSupervisorReview", ct);

        var totalConsolidatedHubManifests = await _context.CrossDockHubConsolidations
            .AsNoTracking()
            .CountAsync(x => x.CompanyId == companyId, ct);

        var totalBillableWeightHandledKg = await query
            .Where(x => x.Status == FirstMilePickupStatus.Completed)
            .SumAsync(x => (decimal?)x.TotalGrossWeightKg, ct) ?? 0m;

        var totalPickupRevenueAmount = await query
            .Where(x => x.Status == FirstMilePickupStatus.Completed)
            .SumAsync(x => (decimal?)x.ServiceAgreedAmount, ct) ?? 0m;

        var totalDetentionFeeAssessedAmount = await _context.PickupDeliveryIncidentRecords
            .AsNoTracking()
            .Where(x => x.FirstMilePickupOrder!.CompanyId == companyId && x.DelayTimeInMinutes > 0)
            .SumAsync(x => (decimal?)(x.DelayTimeInMinutes / 60m * 450m), ct) ?? 0m;

        var summary = new FirstMilePickupDashboardSummaryDto(
            totalScheduledPickupsToday,
            totalActivePickupsInProgress,
            totalCompletedPickupsThisMonth,
            totalOpenIncidentsReported,
            totalConsolidatedHubManifests,
            totalBillableWeightHandledKg,
            totalPickupRevenueAmount,
            totalDetentionFeeAssessedAmount
        );

        return Result<FirstMilePickupDashboardSummaryDto>.Success(summary);
    }

    public async Task<PagedResult<FirstMilePickupOrderDto>> GetPickupOrdersAsync(int companyId, string? status, string? search, int pageNumber, int pageSize, CancellationToken ct = default)
    {
        var query = _context.FirstMilePickupOrders
            .AsNoTracking()
            .Include(x => x.Packages)
            .Include(x => x.Incidents)
            .Where(x => x.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(status) && Enum.TryParse<FirstMilePickupStatus>(status, true, out var parsedStatus))
        {
            query = query.Where(x => x.Status == parsedStatus);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim().ToLower();
            query = query.Where(x =>
                x.PickupFolio.ToLower().Contains(s) ||
                x.CustomerBusinessName.ToLower().Contains(s) ||
                x.CustomerRfc.ToLower().Contains(s) ||
                x.OriginAddress.ToLower().Contains(s) ||
                (x.AssignedDriverName != null && x.AssignedDriverName.ToLower().Contains(s)));
        }

        var totalCount = await query.CountAsync(ct);

        var items = await query
            .OrderByDescending(x => x.ScheduledPickupDateUtc)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(x => MapToOrderDto(x))
            .ToListAsync(ct);

        return new PagedResult<FirstMilePickupOrderDto>(items, totalCount, pageNumber, pageSize);
    }

    public async Task<Result<FirstMilePickupOrderDto>> GetPickupOrderByIdAsync(int id, int companyId, CancellationToken ct = default)
    {
        var entity = await _context.FirstMilePickupOrders
            .AsNoTracking()
            .Include(x => x.Packages)
            .Include(x => x.Incidents)
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId, ct);

        if (entity == null)
            return Result<FirstMilePickupOrderDto>.Failure("No se encontró la orden de recolección especificada.");

        return Result<FirstMilePickupOrderDto>.Success(MapToOrderDto(entity));
    }

    private static FirstMilePickupOrderDto MapToOrderDto(FirstMilePickupOrder x)
    {
        var pkgs = x.Packages?.Select(p => new PickupWaybillPackageItemDto(
            p.Id,
            p.FirstMilePickupOrderId,
            p.WaybillTrackingCode,
            p.ProductDescription,
            p.PackagingTypeCode,
            p.QuantityPieces,
            p.GrossWeightKg,
            p.LengthCm,
            p.WidthCm,
            p.HeightCm,
            p.VolumetricWeightKg,
            p.BillableWeightKg,
            p.SatProductServiceCode,
            p.IsHazardousMaterial,
            p.UnHazardousCode,
            p.DeclaredCommercialValue,
            p.IsScannedAtPickup,
            p.ScannedAtPickupDateUtc,
            p.IsScannedAtCrossDockHub,
            p.ScannedAtCrossDockHubDateUtc,
            p.BarcodeToken
        )).ToList() ?? new List<PickupWaybillPackageItemDto>();

        var incs = x.Incidents?.Select(i => new PickupDeliveryIncidentRecordDto(
            i.Id,
            i.FirstMilePickupOrderId,
            i.IncidentFolio,
            i.IncidentType,
            i.ReportedAtUtc,
            i.ReportedByDriverName,
            i.DetailedDescription,
            i.EvidencePhotoUrl,
            i.ResolutionStatus,
            i.ResolutionNotes,
            i.DelayTimeInMinutes
        )).ToList() ?? new List<PickupDeliveryIncidentRecordDto>();

        return new FirstMilePickupOrderDto(
            x.Id,
            x.CompanyId,
            x.PickupFolio,
            x.OrderId,
            x.CustomerId,
            x.CustomerRfc,
            x.CustomerBusinessName,
            x.OriginLocationCode,
            x.OriginAddress,
            x.ContactPerson,
            x.ContactPhone,
            x.ScheduledPickupDateUtc,
            x.TimeWindowStart,
            x.TimeWindowEnd,
            x.ActualArrivalDateUtc,
            x.ActualDepartureDateUtc,
            x.Status,
            x.AssignedDriverEmployeeId,
            x.AssignedDriverName,
            x.AssignedTractorEconomicNumber,
            x.TotalPackagesCount,
            x.TotalGrossWeightKg,
            x.TotalVolumetricWeightKg,
            x.ServiceAgreedAmount,
            x.Currency,
            x.DigitalProofOfDeliveryPodToken,
            x.ReceiverSignatureName,
            x.GeneralNotes,
            pkgs,
            incs
        );
    }
}
