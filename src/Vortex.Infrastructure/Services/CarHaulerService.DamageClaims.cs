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
        public async Task<Result<AutomotiveAiagDamageClaimDto>> CreateAiagDamageClaimAsync(CreateAiagDamageClaimRequest request, CancellationToken ct = default)
        {
            var valResult = await _createDamageClaimValidator.ValidateAsync(request, ct);
            if (!valResult.IsValid)
            {
                return Result<AutomotiveAiagDamageClaimDto>.Failure(string.Join(" | ", valResult.Errors.Select(e => e.ErrorMessage)));
            }

            var policy = _policyProvider.GetPolicy<ICarHaulerPolicy>(request.CompanyId);

            int photoCount = request.InitialPhotoUrls?.Count ?? 0;
            if (!policy.ValidateAiagDamageClaim(request.FullAiagCode, photoCount, out string policyViolation))
            {
                return Result<AutomotiveAiagDamageClaimDto>.Failure(policyViolation);
            }

            var vin = await _context.VehicleVinMasters.FindAsync(new object[] { request.VehicleVinMasterId }, ct);
            if (vin == null)
            {
                return Result<AutomotiveAiagDamageClaimDto>.Failure($"No se encontró la unidad VIN con ID {request.VehicleVinMasterId}.");
            }

            string pe = request.FullAiagCode.Substring(0, 2);
            string td = request.FullAiagCode.Substring(2, 2);
            string sd = request.FullAiagCode.Substring(4, 2);
            string ld = request.FullAiagCode.Substring(6, 2);

            string peDesc = AiagPartDescriptions.GetValueOrDefault(pe, "Componente de Carrocería");
            string tdDesc = AiagDamageTypeDescriptions.GetValueOrDefault(td, "Incidencia de Daño");
            string sdDesc = AiagSeverityDescriptions.GetValueOrDefault(sd, "Severidad AIAG");
            string ldDesc = AiagSideDescriptions.GetValueOrDefault(ld, "Lado del Daño");

            string claimFolio = $"AIAG-CLM-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..6].ToUpper()}";

            var claim = new AutomotiveAiagDamageClaim
            {
                CompanyId = request.CompanyId,
                ClaimFolio = claimFolio,
                VehicleVinMasterId = vin.Id,
                Vin = vin.Vin,
                CarrierAssignmentId = vin.CurrentCarrierAssignmentId,
                PreManifestId = vin.CurrentPreManifestId,
                InspectionType = request.InspectionType,
                AiagPartCode = pe,
                AiagPartDescription = peDesc,
                AiagDamageTypeCode = td,
                AiagDamageTypeDescription = tdDesc,
                AiagSeverityCode = sd,
                AiagSeverityDescription = sdDesc,
                AiagLocationSideCode = ld,
                AiagLocationSideDescription = ldDesc,
                FullAiagCode = request.FullAiagCode,
                DamageOrigin = request.DamageOrigin,
                DamageZone = request.DamageZone,
                StowagePositionNumber = request.StowagePositionNumber,
                DamageHeadingDirection = request.DamageHeadingDirection,
                ReceivedWithDamageAtOrigin = request.ReceivedWithDamageAtOrigin,
                RepairCostMxn = request.RepairCostMxn,
                InHouseFloorRepair = request.InHouseFloorRepair,
                DriverLiability = request.DriverLiability,
                DriverLiabilityAmountMxn = request.DriverLiabilityAmountMxn,
                AgreedSettlement = request.AgreedSettlement,
                Observations = request.Observations,
                Status = "Registrado",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = "AIAG_DAMAGE_INSPECTOR"
            };

            if (request.InitialPhotoUrls != null && request.InitialPhotoUrls.Any())
            {
                foreach (var url in request.InitialPhotoUrls)
                {
                    claim.EvidenceAttachments.Add(new AiagDamageEvidenceAttachment
                    {
                        CompanyId = request.CompanyId,
                        PhotoUrl = url,
                        PhotoAngle = "AcercamientoMilimetrico",
                        UploadedDevice = "AndroidHandheld_Honeywell",
                        UploadedAtUtc = DateTime.UtcNow,
                        UploadedBy = "INSPECTION_CAMERA",
                        CreatedAtUtc = DateTime.UtcNow,
                        CreatedBy = "AIAG_DAMAGE_INSPECTOR"
                    });
                }
            }

            vin.HasActiveDamageClaims = true;
            vin.TotalDamageClaimsCount++;
            if (sd == "03" || sd == "04" || sd == "05" || request.RepairCostMxn > 15000m)
            {
                vin.IsHoldForDamage = true;
                vin.DamageHoldReason = $"Retenido por daño severo AIAG {request.FullAiagCode} ({sdDesc}).";
                vin.CurrentStatus = "RetenidoPorDano";
            }

            _context.AutomotiveAiagDamageClaims.Add(claim);
            await _context.SaveChangesAsync(ct);

            return Result<AutomotiveAiagDamageClaimDto>.Success(MapClaimToDto(claim));
        }

        public async Task<Result<AutomotiveAiagDamageClaimDto>> GetAiagDamageClaimByIdAsync(int claimId, CancellationToken ct = default)
        {
            var claim = await _context.AutomotiveAiagDamageClaims
                .Include(c => c.EvidenceAttachments.Where(e => !e.IsDeleted))
                .FirstOrDefaultAsync(c => c.Id == claimId, ct);

            if (claim == null)
            {
                return Result<AutomotiveAiagDamageClaimDto>.Failure($"No se encontró la reclamación AIAG {claimId}.");
            }

            return Result<AutomotiveAiagDamageClaimDto>.Success(MapClaimToDto(claim));
        }

        public async Task<PagedResult<AutomotiveAiagDamageClaimDto>> GetAiagDamageClaimsPagedAsync(int pageNumber, int pageSize, string? vin = null, string? status = null, CancellationToken ct = default)
        {
            var query = _context.AutomotiveAiagDamageClaims
                .Include(c => c.EvidenceAttachments.Where(e => !e.IsDeleted))
                .AsNoTracking();

            if (!string.IsNullOrWhiteSpace(vin))
            {
                string term = vin.Trim().ToUpper();
                query = query.Where(c => c.Vin.Contains(term));
            }

            if (!string.IsNullOrWhiteSpace(status))
            {
                query = query.Where(c => c.Status == status);
            }

            int total = await query.CountAsync(ct);
            var items = await query
                .OrderByDescending(c => c.Id)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(ct);

            var dtos = items.Select(MapClaimToDto).ToList();
            return new PagedResult<AutomotiveAiagDamageClaimDto>(dtos, total, pageNumber, pageSize);
        }

        public async Task<Result<AutomotiveAiagDamageClaimDto>> ApproveDamageClaimQualityAsync(ApproveDamageClaimQualityRequest request, CancellationToken ct = default)
        {
            var valResult = await _approveQualityValidator.ValidateAsync(request, ct);
            if (!valResult.IsValid)
            {
                return Result<AutomotiveAiagDamageClaimDto>.Failure(string.Join(" | ", valResult.Errors.Select(e => e.ErrorMessage)));
            }

            var claim = await _context.AutomotiveAiagDamageClaims
                .Include(c => c.EvidenceAttachments.Where(e => !e.IsDeleted))
                .Include(c => c.VehicleVinMaster)
                .FirstOrDefaultAsync(c => c.Id == request.ClaimId, ct);

            if (claim == null)
            {
                return Result<AutomotiveAiagDamageClaimDto>.Failure($"No se encontró la reclamación AIAG {request.ClaimId}.");
            }

            claim.QualityApproved = request.Approved;
            claim.QualityApprovedBy = request.QualityAuditorName;
            claim.QualityApprovalDateUtc = DateTime.UtcNow;
            claim.Status = request.Approved ? "AprobadoCalidad" : "Rechazado";
            claim.Observations += $" | Dictamen Calidad ({request.QualityAuditorName}): {request.AuditorComments}";
            claim.UpdatedAtUtc = DateTime.UtcNow;
            claim.UpdatedBy = request.QualityAuditorName;

            if (request.Approved && claim.VehicleVinMaster != null && claim.VehicleVinMaster.IsHoldForDamage)
            {
                if (claim.InHouseFloorRepair)
                {
                    claim.VehicleVinMaster.IsHoldForDamage = false;
                    claim.VehicleVinMaster.DamageHoldReason = "Liberado tras dictamen de reparación rápida en piso.";
                    claim.VehicleVinMaster.CurrentStatus = "EnPatioOrigen";
                }
            }

            await _context.SaveChangesAsync(ct);
            return Result<AutomotiveAiagDamageClaimDto>.Success(MapClaimToDto(claim));
        }

        public async Task<Result<AutomotiveAiagDamageClaimDto>> AssessDriverDamageLiabilityAsync(AssessDriverDamageLiabilityRequest request, CancellationToken ct = default)
        {
            var valResult = await _assessLiabilityValidator.ValidateAsync(request, ct);
            if (!valResult.IsValid)
            {
                return Result<AutomotiveAiagDamageClaimDto>.Failure(string.Join(" | ", valResult.Errors.Select(e => e.ErrorMessage)));
            }

            var claim = await _context.AutomotiveAiagDamageClaims
                .Include(c => c.EvidenceAttachments.Where(e => !e.IsDeleted))
                .FirstOrDefaultAsync(c => c.Id == request.ClaimId, ct);

            if (claim == null)
            {
                return Result<AutomotiveAiagDamageClaimDto>.Failure($"No se encontró la reclamación AIAG {request.ClaimId}.");
            }

            claim.DriverLiability = request.DriverLiabilityApproved;
            claim.DriverLiabilityApproved = request.DriverLiabilityApproved;
            claim.DriverLiabilityApprovedBy = request.SupervisorName;
            claim.DriverLiabilityApprovalDateUtc = DateTime.UtcNow;
            claim.DriverLiabilityAmountMxn = request.FinalLiabilityAmountMxn;
            claim.Observations += $" | Dictamen Cargo a Operador ({request.SupervisorName}): {request.Justification}";
            claim.UpdatedAtUtc = DateTime.UtcNow;
            claim.UpdatedBy = request.SupervisorName;

            await _context.SaveChangesAsync(ct);
            return Result<AutomotiveAiagDamageClaimDto>.Success(MapClaimToDto(claim));
        }

        public async Task<Result<AiagDamageEvidenceAttachmentDto>> CreateDamageEvidencePhotoAsync(AddDamageEvidencePhotoRequest request, CancellationToken ct = default)
        {
            var claim = await _context.AutomotiveAiagDamageClaims.FindAsync(new object[] { request.ClaimId }, ct);
            if (claim == null)
            {
                return Result<AiagDamageEvidenceAttachmentDto>.Failure($"No se encontró la reclamación AIAG {request.ClaimId}.");
            }

            var attachment = new AiagDamageEvidenceAttachment
            {
                CompanyId = claim.CompanyId,
                DamageClaimId = claim.Id,
                PhotoUrl = request.PhotoUrl,
                PhotoAngle = request.PhotoAngle,
                UploadedDevice = request.UploadedDevice,
                UploadedAtUtc = DateTime.UtcNow,
                UploadedBy = "AIAG_CAMERA_AGENT",
                Notes = request.Notes,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = "AIAG_CAMERA_AGENT"
            };

            _context.AiagDamageEvidenceAttachments.Add(attachment);
            await _context.SaveChangesAsync(ct);

            return Result<AiagDamageEvidenceAttachmentDto>.Success(MapAttachmentToDto(attachment));
        }
    }
}
