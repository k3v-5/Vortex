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
        public async Task<Result<CarHaulerLoadingAssignmentDto>> CreateLoadingAssignmentAsync(CreateCarHaulerLoadingAssignmentRequest request, CancellationToken ct = default)
        {
            var valResult = await _createAssignmentValidator.ValidateAsync(request, ct);
            if (!valResult.IsValid)
            {
                return Result<CarHaulerLoadingAssignmentDto>.Failure(string.Join(" | ", valResult.Errors.Select(e => e.ErrorMessage)));
            }

            var carrier = await _context.CarHaulerCarriers.FindAsync(new object[] { request.CarrierId }, ct);
            if (carrier == null)
            {
                return Result<CarHaulerLoadingAssignmentDto>.Failure($"La madrina con ID {request.CarrierId} no existe.");
            }

            string folio = $"FVL-EST-{DateTime.UtcNow:yyyyMMdd}-{request.CarrierId:D3}-{Guid.NewGuid().ToString("N")[..4].ToUpper()}";

            var assignment = new CarHaulerLoadingAssignment
            {
                CompanyId = request.CompanyId,
                AssignmentFolio = folio,
                CarrierId = request.CarrierId,
                CarrierEconomicNumber = carrier.EconomicNumber,
                TractorUnitId = request.TractorUnitId,
                TractorEconomicNumber = request.TractorEconomicNumber,
                Trailer1Id = request.Trailer1Id,
                Trailer1Plate = request.Trailer1Plate,
                DollyId = request.DollyId,
                Trailer2Id = request.Trailer2Id,
                Trailer2Plate = request.Trailer2Plate,
                PrimaryDriverId = request.PrimaryDriverId,
                PrimaryDriverName = request.PrimaryDriverName,
                SecondaryDriverId = request.SecondaryDriverId,
                SecondaryDriverName = request.SecondaryDriverName,
                PreManifestFolio = request.PreManifestFolio,
                TripFolio = request.TripFolio,
                TotalAssignedUnits = 0,
                UpperDeckUnitsCount = 0,
                LowerDeckUnitsCount = 0,
                MaxMeasuredOverallHeightMeters = 0.0m,
                TotalPayloadWeightTons = 0.0m,
                IsHeightCompliant = true,
                IsWeightCompliant = true,
                HasCtpatSecurityChecklistPassed = true,
                Status = "Borrador",
                AssignmentDateUtc = DateTime.UtcNow,
                Comments = request.Comments,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = "STOWAGE_SUPERVISOR"
            };

            carrier.Status = "EnEstiba";
            _context.CarHaulerLoadingAssignments.Add(assignment);
            await _context.SaveChangesAsync(ct);

            return Result<CarHaulerLoadingAssignmentDto>.Success(MapAssignmentToDto(assignment, new List<CarHaulerStowagePosition>()));
        }

        public async Task<Result<CarHaulerLoadingAssignmentDto>> GetLoadingAssignmentByIdAsync(int assignmentId, CancellationToken ct = default)
        {
            var assignment = await _context.CarHaulerLoadingAssignments
                .Include(a => a.StowagePositions.Where(p => !p.IsDeleted))
                .FirstOrDefaultAsync(a => a.Id == assignmentId, ct);

            if (assignment == null)
            {
                return Result<CarHaulerLoadingAssignmentDto>.Failure($"No se encontró la asignación de estiba {assignmentId}.");
            }

            return Result<CarHaulerLoadingAssignmentDto>.Success(MapAssignmentToDto(assignment, assignment.StowagePositions.ToList()));
        }

        public async Task<PagedResult<CarHaulerLoadingAssignmentDto>> GetLoadingAssignmentsPagedAsync(int pageNumber, int pageSize, string? status = null, CancellationToken ct = default)
        {
            var query = _context.CarHaulerLoadingAssignments
                .Include(a => a.StowagePositions.Where(p => !p.IsDeleted))
                .AsNoTracking();

            if (!string.IsNullOrWhiteSpace(status))
            {
                query = query.Where(a => a.Status == status);
            }

            int total = await query.CountAsync(ct);
            var items = await query
                .OrderByDescending(a => a.Id)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(ct);

            var dtos = items.Select(a => MapAssignmentToDto(a, a.StowagePositions.ToList())).ToList();
            return new PagedResult<CarHaulerLoadingAssignmentDto>(dtos, total, pageNumber, pageSize);
        }

        public async Task<Result<CarHaulerStowagePositionDto>> StowVinInCarrierAsync(StowVinInCarrierRequest request, CancellationToken ct = default)
        {
            var valResult = await _stowVinValidator.ValidateAsync(request, ct);
            if (!valResult.IsValid)
            {
                return Result<CarHaulerStowagePositionDto>.Failure(string.Join(" | ", valResult.Errors.Select(e => e.ErrorMessage)));
            }

            var assignment = await _context.CarHaulerLoadingAssignments
                .Include(a => a.StowagePositions.Where(p => !p.IsDeleted && !p.IsUnstowed))
                .FirstOrDefaultAsync(a => a.Id == request.LoadingAssignmentId, ct);

            if (assignment == null)
            {
                return Result<CarHaulerStowagePositionDto>.Failure($"No se encontró la asignación de madrina {request.LoadingAssignmentId}.");
            }

            var carrier = await _context.CarHaulerCarriers.FindAsync(new object[] { assignment.CarrierId }, ct);
            if (carrier == null)
            {
                return Result<CarHaulerStowagePositionDto>.Failure("Madrina asociada no encontrada.");
            }

            var policy = _policyProvider.GetPolicy<ICarHaulerPolicy>(assignment.CompanyId);

            bool posOccupied = assignment.StowagePositions.Any(p => p.PositionNumber == request.PositionNumber);
            if (posOccupied)
            {
                return Result<CarHaulerStowagePositionDto>.Failure($"La posición física {request.PositionNumber} de la madrina ya se encuentra ocupada por otro vehículo.");
            }

            if (assignment.StowagePositions.Count >= carrier.MaxCapacityUnits)
            {
                return Result<CarHaulerStowagePositionDto>.Failure($"La madrina ha alcanzado su capacidad máxima permitida de {carrier.MaxCapacityUnits} unidades.");
            }

            var vin = await _context.VehicleVinMasters.FindAsync(new object[] { request.VehicleVinMasterId }, ct);
            if (vin == null)
            {
                return Result<CarHaulerStowagePositionDto>.Failure($"El VIN con ID {request.VehicleVinMasterId} no existe.");
            }

            if (vin.IsHoldForDamage)
            {
                return Result<CarHaulerStowagePositionDto>.Failure($"La unidad VIN '{vin.Vin}' está retenida por daños automotrices pendientes ({vin.DamageHoldReason}). No puede ser estibada.");
            }

            if (request.TieDownStrapsCount < policy.MinTieDownStrapsPerVehicle)
            {
                return Result<CarHaulerStowagePositionDto>.Failure($"La política de la empresa requiere al menos {policy.MinTieDownStrapsPerVehicle} correas de trinquete de sujeción (especificado: {request.TieDownStrapsCount}).");
            }

            decimal newTotalWeightTons = assignment.StowagePositions.Sum(p => p.VehicleVinMaster?.WeightKg ?? 1350m) / 1000m + (vin.WeightKg / 1000m);
            decimal measuredHeight = request.DeckLevel == "Upper" ? Math.Max(assignment.MaxMeasuredOverallHeightMeters, 4.15m) : Math.Max(assignment.MaxMeasuredOverallHeightMeters, 3.80m);

            if (!policy.ValidateStowageHeightAndWeight(measuredHeight, newTotalWeightTons, out string heightWeightViolation))
            {
                return Result<CarHaulerStowagePositionDto>.Failure(heightWeightViolation);
            }

            string posDesc = request.DeckLevel == "Upper"
                ? (request.PositionNumber == 1 ? "Posición 1: Puesto Over-Cab Frontal" : $"Posición {request.PositionNumber}: Piso Superior")
                : $"Posición {request.PositionNumber}: Piso Inferior";

            var stowage = new CarHaulerStowagePosition
            {
                CompanyId = assignment.CompanyId,
                LoadingAssignmentId = assignment.Id,
                PositionNumber = request.PositionNumber,
                DeckLevel = request.DeckLevel,
                PositionDescription = posDesc,
                VehicleVinMasterId = vin.Id,
                Vin = vin.Vin,
                RampAngleDegrees = request.RampAngleDegrees,
                TieDownStrapsCount = request.TieDownStrapsCount,
                WheelChocksCount = request.WheelChocksCount,
                LoadingSequenceOrder = request.LoadingSequenceOrder,
                UnloadingSequenceOrder = request.UnloadingSequenceOrder,
                IsUnstowed = false,
                StowedAtUtc = DateTime.UtcNow,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = "STOWAGE_RACK_OPERATOR"
            };

            assignment.TotalAssignedUnits = assignment.StowagePositions.Count + 1;
            if (request.DeckLevel == "Upper") assignment.UpperDeckUnitsCount++;
            else assignment.LowerDeckUnitsCount++;
            assignment.TotalPayloadWeightTons = Math.Round(newTotalWeightTons, 2);
            assignment.MaxMeasuredOverallHeightMeters = measuredHeight;
            assignment.Status = "EstibadoVerificado";

            vin.CurrentStatus = "AsignadoMadrina";
            vin.CurrentCarrierAssignmentId = assignment.Id;

            _context.CarHaulerStowagePositions.Add(stowage);
            await _context.SaveChangesAsync(ct);

            return Result<CarHaulerStowagePositionDto>.Success(MapStowageToDto(stowage));
        }

        public async Task<Result<CarHaulerStowagePositionDto>> UnstowVinFromCarrierAsync(UnstowVinFromCarrierRequest request, CancellationToken ct = default)
        {
            var valResult = await _unstowVinValidator.ValidateAsync(request, ct);
            if (!valResult.IsValid)
            {
                return Result<CarHaulerStowagePositionDto>.Failure(string.Join(" | ", valResult.Errors.Select(e => e.ErrorMessage)));
            }

            var stowage = await _context.CarHaulerStowagePositions
                .Include(s => s.LoadingAssignment)
                .Include(s => s.VehicleVinMaster)
                .FirstOrDefaultAsync(s => s.Id == request.StowagePositionId, ct);

            if (stowage == null)
            {
                return Result<CarHaulerStowagePositionDto>.Failure($"No se encontró la posición de estiba {request.StowagePositionId}.");
            }

            if (stowage.IsUnstowed)
            {
                return Result<CarHaulerStowagePositionDto>.Failure("Este vehículo ya fue desestibado previamente.");
            }

            stowage.IsUnstowed = true;
            stowage.UnstowedAtUtc = DateTime.UtcNow;
            stowage.UnstowReason = request.Reason;
            stowage.UpdatedAtUtc = DateTime.UtcNow;
            stowage.UpdatedBy = "UNSTOW_OPERATOR";

            if (stowage.VehicleVinMaster != null)
            {
                stowage.VehicleVinMaster.CurrentCarrierAssignmentId = null;
                if (request.Reason == "EntregaConforme")
                {
                    stowage.VehicleVinMaster.CurrentStatus = "EntregadoConcesionario";
                }
                else if (request.Reason == "DanoDetectado")
                {
                    stowage.VehicleVinMaster.CurrentStatus = "RetenidoPorDano";
                    stowage.VehicleVinMaster.IsHoldForDamage = true;
                    stowage.VehicleVinMaster.DamageHoldReason = "Daño detectado durante desestiba de madrina";
                }
                else
                {
                    stowage.VehicleVinMaster.CurrentStatus = "EnPatioOrigen";
                }

                if (request.NewDestinationDealershipId.HasValue && request.NewDestinationDealershipId.Value > 0)
                {
                    stowage.VehicleVinMaster.DestinationDealershipId = request.NewDestinationDealershipId.Value;
                }
            }

            if (stowage.LoadingAssignment != null)
            {
                stowage.LoadingAssignment.TotalAssignedUnits = Math.Max(0, stowage.LoadingAssignment.TotalAssignedUnits - 1);
                if (stowage.DeckLevel == "Upper")
                    stowage.LoadingAssignment.UpperDeckUnitsCount = Math.Max(0, stowage.LoadingAssignment.UpperDeckUnitsCount - 1);
                else
                    stowage.LoadingAssignment.LowerDeckUnitsCount = Math.Max(0, stowage.LoadingAssignment.LowerDeckUnitsCount - 1);

                if (stowage.LoadingAssignment.TotalAssignedUnits == 0)
                {
                    stowage.LoadingAssignment.Status = "DesestibadoCompleto";
                    stowage.LoadingAssignment.CompletionDateUtc = DateTime.UtcNow;
                }
            }

            await _context.SaveChangesAsync(ct);
            return Result<CarHaulerStowagePositionDto>.Success(MapStowageToDto(stowage));
        }
    }
}
