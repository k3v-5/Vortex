using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services
{
    public partial class CarHaulerService
    {
        public async Task<PagedResult<VinDeliveryPreManifestDto>> GetDeliveryPreManifestsPagedAsync(int pageNumber, int pageSize, CancellationToken ct = default)
        {
            var query = _context.VinDeliveryPreManifests.AsNoTracking();
            int total = await query.CountAsync(ct);
            var items = await query
                .OrderByDescending(m => m.Id)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(ct);

            var dtos = items.Select(MapPreManifestToDto).ToList();
            return new PagedResult<VinDeliveryPreManifestDto>(dtos, total, pageNumber, pageSize);
        }

        public async Task<Result<VinDeliveryPreManifestDto>> CreateVinDeliveryPreManifestAsync(CreateVinDeliveryPreManifestRequest request, CancellationToken ct = default)
        {
            var valResult = await _createPreManifestValidator.ValidateAsync(request, ct);
            if (!valResult.IsValid)
            {
                return Result<VinDeliveryPreManifestDto>.Failure(string.Join(" | ", valResult.Errors.Select(e => e.ErrorMessage)));
            }

            var assignment = await _context.CarHaulerLoadingAssignments
                .Include(a => a.StowagePositions.Where(p => !p.IsDeleted && !p.IsUnstowed))
                .FirstOrDefaultAsync(a => a.Id == request.CarrierAssignmentId, ct);

            if (assignment == null)
            {
                return Result<VinDeliveryPreManifestDto>.Failure($"La asignación de estiba {request.CarrierAssignmentId} no existe.");
            }

            string folio = $"PREB-{DateTime.UtcNow:yyyyMMdd}-{assignment.CarrierId:D3}-{Guid.NewGuid().ToString("N")[..4].ToUpper()}";

            var manifest = new VinDeliveryPreManifest
            {
                CompanyId = request.CompanyId,
                PreManifestFolio = folio,
                CarrierAssignmentId = assignment.Id,
                CarrierEconomicNumber = assignment.CarrierEconomicNumber,
                DriverId = assignment.PrimaryDriverId,
                DriverName = assignment.PrimaryDriverName,
                CustomerId = request.CustomerId,
                CustomerName = request.CustomerName,
                DealershipId = request.DealershipId,
                DealershipName = request.DealershipName,
                RouteId = request.RouteId,
                RouteName = request.RouteName,
                OriginBaseCode = request.OriginBaseCode,
                DestinationBaseCode = request.DestinationBaseCode,
                ScheduledDepartureUtc = request.ScheduledDepartureUtc,
                ScheduledArrivalUtc = request.ScheduledArrivalUtc,
                TotalDistanceKm = request.TotalDistanceKm,
                RouteCostMxn = request.RouteCostMxn,
                DieselLitersAssigned = request.DieselLitersAssigned,
                Status = "Activa",
                TotalVinsDelivered = 0,
                TotalVinsWithDamage = 0,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = "DISPATCH_DESK"
            };

            assignment.PreManifestFolio = folio;
            assignment.Status = "EnRuta";
            assignment.VerifiedDepartureDateUtc = DateTime.UtcNow;

            _context.VinDeliveryPreManifests.Add(manifest);
            await _context.SaveChangesAsync(ct);

            return Result<VinDeliveryPreManifestDto>.Success(MapPreManifestToDto(manifest));
        }

        public async Task<Result<VinDeliveryPreManifestDto>> CompleteVinDeliveryAsync(CompleteVinDeliveryRequest request, CancellationToken ct = default)
        {
            var valResult = await _completeDeliveryValidator.ValidateAsync(request, ct);
            if (!valResult.IsValid)
            {
                return Result<VinDeliveryPreManifestDto>.Failure(string.Join(" | ", valResult.Errors.Select(e => e.ErrorMessage)));
            }

            var manifest = await _context.VinDeliveryPreManifests.FindAsync(new object[] { request.PreManifestId }, ct);
            if (manifest == null)
            {
                return Result<VinDeliveryPreManifestDto>.Failure($"No se encontró la pre-bitácora {request.PreManifestId}.");
            }

            var assignment = await _context.CarHaulerLoadingAssignments
                .Include(a => a.StowagePositions.Where(p => !p.IsDeleted))
                .FirstOrDefaultAsync(a => a.Id == manifest.CarrierAssignmentId, ct);

            var policy = _policyProvider.GetPolicy<ICarHaulerPolicy>(manifest.CompanyId);

            var vins = await _context.VehicleVinMasters
                .Where(v => v.CurrentCarrierAssignmentId == manifest.CarrierAssignmentId)
                .ToListAsync(ct);

            int totalDelivered = vins.Count;
            int damagedCount = request.VinsWithReportedDamage?.Count ?? 0;

            manifest.ActualArrivalUtc = DateTime.UtcNow;
            manifest.TotalVinsDelivered = totalDelivered;
            manifest.TotalVinsWithDamage = damagedCount;
            manifest.ReceivedByContactName = request.ReceivedByContactName;
            manifest.DeliveryNotes = request.DeliveryNotes;
            manifest.Status = damagedCount > 0 ? "EntregadaConSalvedadDano" : "EntregadaConforme";
            manifest.ReceivedBySignatureHash = policy.GenerateDeliveryManifestDigitalSeal(manifest, vins);
            manifest.UpdatedAtUtc = DateTime.UtcNow;
            manifest.UpdatedBy = request.ReceivedByContactName;

            foreach (var vin in vins)
            {
                bool hasDamage = request.VinsWithReportedDamage != null && request.VinsWithReportedDamage.Contains(vin.Id);
                vin.CurrentStatus = hasDamage ? "RetenidoPorDano" : "EntregadoConcesionario";
                vin.CurrentCarrierAssignmentId = null;
                vin.UpdatedAtUtc = DateTime.UtcNow;
                vin.UpdatedBy = "FVL_POD_RECEIPT";
            }

            if (assignment != null)
            {
                foreach (var pos in assignment.StowagePositions.Where(p => !p.IsUnstowed))
                {
                    pos.IsUnstowed = true;
                    pos.UnstowedAtUtc = DateTime.UtcNow;
                    pos.UnstowReason = "EntregaConforme";
                }
                assignment.Status = "DesestibadoCompleto";
                assignment.CompletionDateUtc = DateTime.UtcNow;
            }

            await _context.SaveChangesAsync(ct);
            return Result<VinDeliveryPreManifestDto>.Success(MapPreManifestToDto(manifest));
        }
    }
}
