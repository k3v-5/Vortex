using System;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Common.Results;
using Vortex.Application.Dtos;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Microsoft.EntityFrameworkCore;

namespace Vortex.Infrastructure.Services;

public partial class PodControlService
{
    public async Task<Result<PodDocumentFileDto>> AuditDocumentAsync(AuditPodDocumentFileRequest request, CancellationToken cancellationToken = default)
    {
        var validation = await _auditValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
            return Result<PodDocumentFileDto>.Failure(string.Join(", ", validation.Errors.Select(e => e.ErrorMessage)));

        var file = await _context.PodDocumentFiles
            .Include(f => f.PodTripMaster)
            .ThenInclude(m => m!.Files)
            .FirstOrDefaultAsync(f => f.Id == request.DocumentFileId, cancellationToken);

        if (file == null)
            return Result<PodDocumentFileDto>.Failure($"No se encontró el archivo documental con ID {request.DocumentFileId}.");

        file.IsLegible = request.IsLegible;
        file.HasOfficialStamp = request.HasOfficialStamp;
        file.HasRecipientSignature = request.HasRecipientSignature;
        file.AuditNotes = request.AuditNotes;
        file.AuditedByUsername = request.AuditedByUsername;
        file.AuditedAtUtc = DateTime.UtcNow;
        file.UpdatedAtUtc = DateTime.UtcNow;

        var dossier = file.PodTripMaster;
        if (request.IsApproved && request.IsLegible)
        {
            file.AuditStatus = PodAuditStatus.AprobadoParaFacturacion;
        }
        else
        {
            file.AuditStatus = PodAuditStatus.RechazadoPorIlegible;
            if (dossier != null)
            {
                dossier.Status = PodAuditStatus.RechazadoPorIlegible;
                dossier.RejectionReason = request.AuditNotes;
                dossier.UpdatedAtUtc = DateTime.UtcNow;
            }
        }

        await _context.SaveChangesAsync(cancellationToken);
        return Result<PodDocumentFileDto>.Success(MapToFileDto(file));
    }

    public async Task<Result<PodDeliveryDiscrepancyDto>> CreateDiscrepancyAsync(RegisterPodDiscrepancyRequest request, CancellationToken cancellationToken = default)
    {
        var validation = await _discrepancyValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
            return Result<PodDeliveryDiscrepancyDto>.Failure(string.Join(", ", validation.Errors.Select(e => e.ErrorMessage)));

        var dossier = await _context.PodTripMasters
            .Include(p => p.Discrepancies)
            .FirstOrDefaultAsync(p => p.Id == request.PodTripMasterId, cancellationToken);

        if (dossier == null)
            return Result<PodDeliveryDiscrepancyDto>.Failure($"No se encontró el expediente POD con ID {request.PodTripMasterId}.");

        decimal shortage = Math.Max(0m, request.ExpectedQuantity - request.DeliveredQuantity);

        var discrepancy = new PodDeliveryDiscrepancy
        {
            CompanyId = dossier.CompanyId,
            PodTripMasterId = dossier.Id,
            DiscrepancyType = request.DiscrepancyType,
            ProductSku = request.ProductSku,
            ProductDescription = request.ProductDescription,
            ExpectedQuantity = request.ExpectedQuantity,
            DeliveredQuantity = request.DeliveredQuantity,
            ShortageQuantity = shortage,
            EstimatedLossAmount = request.EstimatedLossAmount,
            UnitOfMeasure = !string.IsNullOrWhiteSpace(request.UnitOfMeasure) ? request.UnitOfMeasure : "PZA",
            DiscrepancyNotes = request.DiscrepancyNotes,
            IsResolved = false,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = request.ReportedByUsername
        };

        dossier.HasDiscrepancy = true;
        dossier.Status = PodAuditStatus.EnAclaracionDiscrepancia;
        dossier.Discrepancies.Add(discrepancy);
        dossier.UpdatedAtUtc = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);
        return Result<PodDeliveryDiscrepancyDto>.Success(MapToDiscrepancyDto(discrepancy));
    }

    public async Task<Result<PodDeliveryDiscrepancyDto>> ResolveDiscrepancyAsync(ResolvePodDiscrepancyRequest request, CancellationToken cancellationToken = default)
    {
        var validation = await _resolveValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
            return Result<PodDeliveryDiscrepancyDto>.Failure(string.Join(", ", validation.Errors.Select(e => e.ErrorMessage)));

        var discrepancy = await _context.PodDeliveryDiscrepancies
            .Include(d => d.PodTripMaster)
            .ThenInclude(m => m!.Discrepancies)
            .FirstOrDefaultAsync(d => d.Id == request.DiscrepancyId, cancellationToken);

        if (discrepancy == null)
            return Result<PodDeliveryDiscrepancyDto>.Failure($"No se encontró la discrepancia con ID {request.DiscrepancyId}.");

        discrepancy.IsResolved = true;
        discrepancy.ResolutionNotes = request.ResolutionNotes;
        discrepancy.ResolvedByUsername = request.ResolvedByUsername;
        discrepancy.ResolvedAtUtc = DateTime.UtcNow;
        discrepancy.UpdatedAtUtc = DateTime.UtcNow;

        var dossier = discrepancy.PodTripMaster;
        if (dossier != null)
        {
            bool hasRemainingDiscrepancies = dossier.Discrepancies.Any(d => !d.IsResolved && d.Id != discrepancy.Id);
            dossier.HasDiscrepancy = hasRemainingDiscrepancies;

            if (!hasRemainingDiscrepancies)
            {
                if (dossier.Status == PodAuditStatus.EnAclaracionDiscrepancia)
                    dossier.Status = PodAuditStatus.EnAuditoriaCalidad;
            }

            dossier.UpdatedAtUtc = DateTime.UtcNow;
        }

        await _context.SaveChangesAsync(cancellationToken);
        return Result<PodDeliveryDiscrepancyDto>.Success(MapToDiscrepancyDto(discrepancy));
    }

    public async Task<Result<PodTripMasterDto>> LiberateForBillingAsync(LiberatePodForBillingRequest request, CancellationToken cancellationToken = default)
    {
        var validation = await _liberateValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
            return Result<PodTripMasterDto>.Failure(string.Join(", ", validation.Errors.Select(e => e.ErrorMessage)));

        var dossier = await _context.PodTripMasters
            .Include(p => p.Files)
            .Include(p => p.Discrepancies)
            .FirstOrDefaultAsync(p => p.Id == request.PodTripMasterId, cancellationToken);

        if (dossier == null)
            return Result<PodTripMasterDto>.Failure($"No se encontró el expediente POD con ID {request.PodTripMasterId}.");

        var policy = _policyProvider.GetPolicy<IPodControlPolicy>(dossier.CompanyId);

        bool hasUnresolvedDiscrepancies = dossier.Discrepancies.Any(d => !d.IsResolved);
        var approvedDocTypes = dossier.Files
            .Where(f => f.AuditStatus == PodAuditStatus.AprobadoParaFacturacion)
            .Select(f => f.DocumentType);

        bool isDualApproved = !string.IsNullOrWhiteSpace(request.AuditorUsername) && !string.IsNullOrWhiteSpace(request.SupervisorUsername);

        var liberationCheck = policy.ValidateBillingLiberation(hasUnresolvedDiscrepancies, approvedDocTypes, isDualApproved);
        if (!liberationCheck.IsAllowed)
        {
            return Result<PodTripMasterDto>.Failure(liberationCheck.ErrorMessage ?? "El expediente POD no cumple con los requisitos normativos para liberación de facturación.");
        }

        dossier.IsLiberatedForBilling = true;
        dossier.LiberatedForBillingAtUtc = DateTime.UtcNow;
        dossier.LiberatedByUsername = request.AuditorUsername;
        dossier.DualSupervisorApprover = request.SupervisorUsername ?? string.Empty;
        dossier.DualApprovedAtUtc = isDualApproved ? DateTime.UtcNow : null;
        dossier.Status = PodAuditStatus.AprobadoParaFacturacion;

        if (!string.IsNullOrWhiteSpace(request.ApprovalNotes))
        {
            dossier.Notes = string.IsNullOrWhiteSpace(dossier.Notes)
                ? $"Liberación Facturación: {request.ApprovalNotes}"
                : $"{dossier.Notes} | Liberación: {request.ApprovalNotes}";
        }

        string rawSignature = $"{dossier.Folio}|{dossier.AssignmentOrderFolio}|{dossier.LiberatedForBillingAtUtc:O}|{dossier.LiberatedByUsername}|{dossier.DualSupervisorApprover}|{dossier.CompanyId}";
        dossier.DigitalSealSha256 = Vortex.Common.Security.AuditDigestHelper.ComputeHexLower(rawSignature);

        dossier.UpdatedAtUtc = DateTime.UtcNow;
        dossier.UpdatedBy = request.AuditorUsername;

        await _context.SaveChangesAsync(cancellationToken);
        return Result<PodTripMasterDto>.Success(MapToDossierDto(dossier));
    }

    public async Task<Result<PodDashboardSummaryDto>> GetDashboardSummaryAsync(CancellationToken cancellationToken = default)
    {
        var dossiers = await _context.PodTripMasters
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        int totalPending = dossiers.Count(d => d.Status == PodAuditStatus.PendienteRecepcion);
        int totalInAudit = dossiers.Count(d => d.Status == PodAuditStatus.EnAuditoriaCalidad || d.Status == PodAuditStatus.RecibidoDigital);
        int totalApproved = dossiers.Count(d => d.Status == PodAuditStatus.AprobadoParaFacturacion || d.IsLiberatedForBilling);
        int totalDiscrepancies = dossiers.Count(d => d.HasDiscrepancy || d.Status == PodAuditStatus.EnAclaracionDiscrepancia);
        int totalRejected = dossiers.Count(d => d.Status == PodAuditStatus.RechazadoPorIlegible);

        int totalEvaluated = dossiers.Count;
        decimal liberationRate = totalEvaluated > 0 ? Math.Round((decimal)totalApproved / totalEvaluated * 100m, 2) : 100m;

        int onTimeUploadCount = dossiers.Count(d => !d.ActualDeliveryUtc.HasValue || (d.CreatedAtUtc - d.ActualDeliveryUtc.Value).TotalHours <= 72);
        decimal onTimeSla = totalEvaluated > 0 ? Math.Round((decimal)onTimeUploadCount / totalEvaluated * 100m, 2) : 100m;

        var summary = new PodDashboardSummaryDto(
            totalPending,
            totalInAudit,
            totalApproved,
            totalDiscrepancies,
            totalRejected,
            onTimeSla,
            liberationRate
        );

        return Result<PodDashboardSummaryDto>.Success(summary);
    }
}
