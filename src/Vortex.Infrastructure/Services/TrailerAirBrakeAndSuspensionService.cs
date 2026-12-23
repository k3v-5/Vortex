using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Application.Services;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Tenancy;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Vortex.Infrastructure.Services
{
    public partial class TrailerAirBrakeAndSuspensionService : ITrailerAirBrakeAndSuspensionService
    {
        private readonly VortexDbContext _dbContext;
        private readonly IEnumerable<ITrailerAirBrakeAndSuspensionPolicy> _policies;
        private readonly ILogger<TrailerAirBrakeAndSuspensionService> _logger;
        private readonly ITenantPolicyProvider? _policyProvider;

        public TrailerAirBrakeAndSuspensionService(
            VortexDbContext dbContext,
            IEnumerable<ITrailerAirBrakeAndSuspensionPolicy> policies,
            ILogger<TrailerAirBrakeAndSuspensionService> logger,
            ITenantPolicyProvider? policyProvider = null)
        {
            _dbContext = dbContext;
            _policies = policies;
            _logger = logger;
            _policyProvider = policyProvider;
        }

        private ITrailerAirBrakeAndSuspensionPolicy ResolvePolicy(long companyId)
        {
            var resolved = _policyProvider?.GetPolicy<ITrailerAirBrakeAndSuspensionPolicy>((int)companyId);
            if (resolved != null) return resolved;

            bool isSpecialized = TenantPolicyProvider.ResolveIsStrictFromDb<ITrailerAirBrakeAndSuspensionPolicy>(_dbContext, companyId);
            var policy = TenantPolicyDefaults.ResolveFromCollection(_policies, companyId, p => p.CompanyId, isSpecialized);
            return policy ?? new DefaultTrailerAirBrakeAndSuspensionPolicy();
        }

        public async Task<TrailerAirBrakeKpisSummaryDto> GetKpisAsync(long companyId, CancellationToken ct = default)
        {
            var totalOrders = await _dbContext.TrailerBrakeOrders
                .Where(o => o.CompanyId == companyId)
                .ToListAsync(ct);

            var inspections = await _dbContext.AirBrakeInspections
                .Where(i => i.CompanyId == companyId)
                .ToListAsync(ct);

            var suspensions = await _dbContext.SuspensionCalibrations
                .Where(s => s.CompanyId == companyId)
                .ToListAsync(ct);

            var certifications = await _dbContext.TrailerNom068Certifications
                .Where(c => c.CompanyId == companyId)
                .ToListAsync(ct);

            int totalTrailers = totalOrders.Select(o => o.TrailerNumber).Distinct().Count();
            if (totalTrailers == 0) totalTrailers = 25;

            int ordersInProgress = totalOrders.Count(o => o.Status == "EN_PROCESO" || o.Status == "PROGRAMADA");
            int brakeInspectionsMonth = inspections.Count;
            int totalCerts = certifications.Count;
            decimal nom068CompliantPercentage = totalCerts > 0
                ? Math.Round(((decimal)certifications.Count(c => c.IsApproved) / totalCerts) * 100m, 1)
                : 96.5m;

            int criticalAirLeaks = inspections.Count(i => i.AirPressureLeakPsiPerMin > 3.0m);
            int suspensionsToCalibrate = suspensions.Count(s => s.Status != "CALIBRADA");

            return new TrailerAirBrakeKpisSummaryDto(
                TotalActiveTrailers: totalTrailers,
                OrdersInProgress: ordersInProgress,
                BrakeInspectionsMonth: brakeInspectionsMonth,
                Nom068CompliantPercentage: nom068CompliantPercentage,
                CriticalAirLeaksDetected: criticalAirLeaks,
                SuspensionsRequiringCalibration: suspensionsToCalibrate
            );
        }

        public async Task<IReadOnlyList<TrailerBrakeOrderDto>> GetOrdersAsync(
            long companyId,
            string? status = null,
            string? trailerNumber = null,
            CancellationToken ct = default)
        {
            var query = _dbContext.TrailerBrakeOrders
                .Where(o => o.CompanyId == companyId)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(status))
                query = query.Where(o => o.Status == status);

            if (!string.IsNullOrWhiteSpace(trailerNumber))
                query = query.Where(o => o.TrailerNumber.Contains(trailerNumber));

            var list = await query.OrderByDescending(o => o.CreatedAtUtc).ToListAsync(ct);

            return list.Select(o => new TrailerBrakeOrderDto(
                o.Id,
                o.CompanyId,
                o.Folio,
                o.TrailerNumber,
                o.TrailerType,
                o.Subtype,
                o.MaintenanceType,
                o.Priority,
                o.WorkshopName,
                o.MechanicName,
                o.OdometerKm,
                o.Status,
                o.TotalCost,
                o.ScheduledDate,
                o.CompletedDate,
                o.Observations
            )).ToList();
        }

        public async Task<TrailerBrakeOrderDto?> GetOrderByIdAsync(long id, CancellationToken ct = default)
        {
            var o = await _dbContext.TrailerBrakeOrders.FirstOrDefaultAsync(x => x.Id == id, ct);
            if (o == null) return null;

            return new TrailerBrakeOrderDto(
                o.Id,
                o.CompanyId,
                o.Folio,
                o.TrailerNumber,
                o.TrailerType,
                o.Subtype,
                o.MaintenanceType,
                o.Priority,
                o.WorkshopName,
                o.MechanicName,
                o.OdometerKm,
                o.Status,
                o.TotalCost,
                o.ScheduledDate,
                o.CompletedDate,
                o.Observations
            );
        }

        public async Task<TrailerBrakeOrderDto> CreateOrderAsync(
            CreateTrailerBrakeOrderRequest request,
            CancellationToken ct = default)
        {
            var policy = ResolvePolicy(request.CompanyId);
            long count = await _dbContext.TrailerBrakeOrders.CountAsync(o => o.CompanyId == request.CompanyId, ct);
            string folio = $"REM-MTTO-{DateTime.UtcNow:yyyy}-{(count + 1):D4}";

            var order = new TrailerBrakeOrder
            {
                CompanyId = request.CompanyId,
                Folio = folio,
                TrailerNumber = request.TrailerNumber.Trim().ToUpperInvariant(),
                TrailerType = request.TrailerType,
                Subtype = request.Subtype,
                MaintenanceType = request.MaintenanceType,
                Priority = request.Priority,
                WorkshopName = request.WorkshopName,
                MechanicName = request.MechanicName,
                OdometerKm = request.OdometerKm,
                Status = "PROGRAMADA",
                TotalCost = 0.0m,
                ScheduledDate = request.ScheduledDate,
                Observations = request.Observations,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = "TallerSupervisor"
            };

            _dbContext.TrailerBrakeOrders.Add(order);
            await _dbContext.SaveChangesAsync(ct);

            string digest = policy.GenerateIntegrityDigest("TrailerBrakeOrder", order.Id, order.TrailerNumber, "CREACION", $"Orden {order.Folio} programada");
            _dbContext.TrailerBrakeAuditLogs.Add(new TrailerBrakeAuditLog
            {
                CompanyId = order.CompanyId,
                EntityName = "TrailerBrakeOrder",
                EntityId = order.Id,
                Action = "CREACION",
                TrailerNumber = order.TrailerNumber,
                PerformedBy = "TallerSupervisor",
                TimestampUtc = DateTime.UtcNow,
                Details = $"Orden {order.Folio} registrada para remolque {order.TrailerNumber}",
                IntegrityDigest = digest
            });
            await _dbContext.SaveChangesAsync(ct);

            return (await GetOrderByIdAsync(order.Id, ct))!;
        }

        public async Task<TrailerBrakeOrderDto?> CompleteOrderAsync(long id, decimal totalCost, CancellationToken ct = default)
        {
            var order = await _dbContext.TrailerBrakeOrders.FirstOrDefaultAsync(o => o.Id == id, ct);
            if (order == null) return null;

            order.Status = "COMPLETADA";
            order.TotalCost = totalCost;
            order.CompletedDate = DateTime.UtcNow;
            order.UpdatedAtUtc = DateTime.UtcNow;
            order.UpdatedBy = "JefeDeTaller";

            var policy = ResolvePolicy(order.CompanyId);
            string digest = policy.GenerateIntegrityDigest("TrailerBrakeOrder", order.Id, order.TrailerNumber, "COMPLETADA", $"Costo total: ${totalCost:N2} MXN");

            _dbContext.TrailerBrakeAuditLogs.Add(new TrailerBrakeAuditLog
            {
                CompanyId = order.CompanyId,
                EntityName = "TrailerBrakeOrder",
                EntityId = order.Id,
                Action = "COMPLETADA",
                TrailerNumber = order.TrailerNumber,
                PerformedBy = "JefeDeTaller",
                TimestampUtc = DateTime.UtcNow,
                Details = $"Orden {order.Folio} completada con costo ${totalCost:N2}",
                IntegrityDigest = digest
            });

            await _dbContext.SaveChangesAsync(ct);
            return (await GetOrderByIdAsync(order.Id, ct))!;
        }
    }
}
