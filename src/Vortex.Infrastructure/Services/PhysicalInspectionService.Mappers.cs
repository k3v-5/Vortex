using System;
using System.Collections.Generic;
using System.Text;
using Vortex.Application.Features.PhysicalInspection;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class PhysicalInspectionService
{
    private static string ComputeSha256(string raw)
    {
        return Vortex.Common.Security.AuditDigestHelper.ComputeHexLower(raw);
    }

    private static PhysicalInspectionFormatDto MapToDto(PhysicalInspectionFormat f) => new(
        f.Id,
        f.CompanyId,
        f.FormatCode,
        f.FormatName,
        f.TargetVehicleType,
        f.TotalChecklistPoints,
        f.IsSctOfficialNom068,
        f.IsActive,
        f.Description,
        f.CreatedAtUtc
    );

    private static PhysicalMechanicalInspectionDto MapInspectionToDto(
        Nom068PhysicalMechanicalInspection i,
        List<PhysicalInspectionChecklistItemDto> items,
        List<InspectionDamageEvidenceDto> evidences) => new(
        i.Id,
        i.CompanyId,
        i.InspectionFormatId,
        i.InspectionFolio,
        i.UnitId,
        i.UnitEconomicNumber,
        i.LicensePlate,
        i.Trailer1Id,
        i.Trailer1Number,
        i.Trailer2Id,
        i.Trailer2Number,
        i.DollyId,
        i.DollyNumber,
        i.InspectorUserId,
        i.InspectorName,
        i.SctVerificationCenterNumber,
        i.CertificateNumber,
        i.InspectionDateUtc,
        i.OdometerKm,
        i.OverallResult,
        i.OverallResult switch
        {
            InspectionOverallResult.Passed => "Aprobado (100% Conforme)",
            InspectionOverallResult.PassedWithObservations => "Aprobado con Observaciones (OT)",
            _ => "Rechazado (Fuera de Servicio)"
        },
        i.CriticalDefectsCount,
        i.MinorDefectsCount,
        i.CanCirculate,
        i.ExpirationDateUtc,
        i.SctStickerNumber,
        i.InspectionSignatureSha256,
        i.Observations,
        items,
        evidences
    );

    private static PhysicalInspectionChecklistItemDto MapChecklistItemToDto(PhysicalInspectionChecklistItem item) => new(
        item.Id,
        item.CompanyId,
        item.PhysicalMechanicalInspectionId,
        item.Category,
        item.Category switch
        {
            InspectionComponentCategory.Brakes => "Sistema de Frenos de Aire",
            InspectionComponentCategory.Steering => "Dirección y Terminales",
            InspectionComponentCategory.Suspension => "Suspensión y Muelles",
            InspectionComponentCategory.FifthWheelCoupling => "Quinta Rueda y Acoplamientos",
            InspectionComponentCategory.TiresAndWheels => "Llantas, Rines y Birlos",
            InspectionComponentCategory.LightingAndElectrical => "Luces y Sistema Eléctrico",
            InspectionComponentCategory.FrameAndBody => "Chasis y Carrocería",
            InspectionComponentCategory.AirSystemLeaks => "Líneas Neumáticas y Fugas de Aire",
            InspectionComponentCategory.SafetyEquipment => "Equipo de Seguridad y Extintor",
            _ => "General"
        },
        item.ItemNumber,
        item.ItemName,
        item.StandardSpecification,
        item.IsCompliant,
        item.DefectSeverity,
        item.DefectSeverity switch
        {
            InspectionDefectSeverity.CriticalTypeA => "Defecto Crítico Tipo A (Inmovilización)",
            InspectionDefectSeverity.MinorTypeB => "Defecto Menor Tipo B (Mantenimiento)",
            _ => "Sin Defecto (Conforme)"
        },
        item.DefectDescription,
        item.CorrectiveActionTaken,
        item.GeneratedWorkOrderId
    );

    private static PreTripInspectionRecordDto MapPreTripToDto(PreTripInspectionRecord p, List<PreTripChecklistItemDto> items) => new(
        p.Id,
        p.CompanyId,
        p.PreTripFolio,
        p.UnitId,
        p.UnitEconomicNumber,
        p.OperatorId,
        p.OperatorName,
        p.SupervisorId,
        p.SupervisorName,
        p.AssignmentOrderId,
        p.InspectionDateTimeUtc,
        p.OdometerKm,
        p.TrafficLightStatus,
        p.IsApprovedForDispatch,
        p.RequiresImmediateShopWorkOrder,
        p.PreTripSignatureSha256,
        p.Comments,
        items
    );

    private static PreTripChecklistItemDto MapPreTripItemToDto(PreTripChecklistItem item) => new(
        item.Id,
        item.CompanyId,
        item.PreTripInspectionRecordId,
        item.ActivitySequence,
        item.ActivityName,
        item.IsOk,
        item.IsNotGoodNg,
        item.AssociatedWorkOrderId,
        item.Comments
    );

    private static InspectionDamageEvidenceDto MapEvidenceToDto(InspectionDamageEvidence e) => new(
        e.Id,
        e.CompanyId,
        e.PhysicalMechanicalInspectionId,
        e.ComponentReference,
        e.PositionNumber,
        e.DamageType,
        e.PhotoEvidenceUrl,
        e.Observations,
        e.IsCriticalEvidence,
        e.CreatedAtUtc
    );
}
