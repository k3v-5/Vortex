using System.Collections.Generic;
using System.Linq;
using Vortex.Application.Dtos;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class PodControlService
{
    private static PodTripMasterDto MapToDossierDto(PodTripMaster p)
    {
        return new PodTripMasterDto(
            p.Id,
            p.CompanyId,
            p.Folio,
            p.AssignmentOrderId,
            p.AssignmentOrderFolio,
            p.TripTrackingFolio,
            p.CustomerId,
            p.CustomerCode,
            p.CustomerName,
            p.DeliveryDestinationCity,
            p.DeliveryAddress,
            p.PlannedDeliveryUtc,
            p.ActualDeliveryUtc,
            p.Status,
            p.HasDiscrepancy,
            p.IsLiberatedForBilling,
            p.LiberatedForBillingAtUtc,
            p.LiberatedByUsername,
            p.DualSupervisorApprover,
            p.DualApprovedAtUtc,
            p.RejectionReason,
            p.DigitalSealSha256,
            p.Notes,
            p.CreatedAtUtc,
            p.Files?.Select(MapToFileDto).OrderBy(f => f.CreatedAtUtc).ToList() ?? new List<PodDocumentFileDto>(),
            p.Discrepancies?.Select(MapToDiscrepancyDto).OrderByDescending(d => d.ExpectedQuantity).ToList() ?? new List<PodDeliveryDiscrepancyDto>()
        );
    }

    private static PodDocumentFileDto MapToFileDto(PodDocumentFile f)
    {
        return new PodDocumentFileDto(
            f.Id,
            f.CompanyId,
            f.PodTripMasterId,
            f.DocumentType,
            f.DocumentTypeName,
            f.FileName,
            f.FileExtension,
            f.FileStorageUri,
            f.FileSizeBytes,
            f.FileHashSha256,
            f.IsLegible,
            f.HasOfficialStamp,
            f.HasRecipientSignature,
            f.RecipientFullName,
            f.RecipientIdNumber,
            f.AuditStatus,
            f.AuditNotes,
            f.AuditedByUsername,
            f.AuditedAtUtc,
            f.CreatedAtUtc
        );
    }

    private static PodDeliveryDiscrepancyDto MapToDiscrepancyDto(PodDeliveryDiscrepancy d)
    {
        return new PodDeliveryDiscrepancyDto(
            d.Id,
            d.CompanyId,
            d.PodTripMasterId,
            d.DiscrepancyType,
            d.ProductSku,
            d.ProductDescription,
            d.ExpectedQuantity,
            d.DeliveredQuantity,
            d.ShortageQuantity,
            d.EstimatedLossAmount,
            d.UnitOfMeasure,
            d.DiscrepancyNotes,
            d.IsResolved,
            d.ResolutionNotes,
            d.ResolvedByUsername,
            d.ResolvedAtUtc
        );
    }
}
