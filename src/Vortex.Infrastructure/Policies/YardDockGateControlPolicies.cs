using System;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Policies;

public class DefaultYardDockGateControlPolicy : IYardDockGateControlPolicy
{
    public int MaxFreeDemurrageMinutes => 120; 
    public bool RequirePhotoEvidenceOnDiscrepancy => false; 
    public bool AllowGateExitWithToolWarnings => true; 
    public bool StrictSealMatching => false; 

    public (bool IsValid, string Message) ValidateGateAccess(GateAccessLog accessLog)
    {
        if (string.IsNullOrWhiteSpace(accessLog.UnitEconomicNumber))
        {
            return (false, "El número económico de la unidad es requerido para registro de caseta.");
        }

        if (string.IsNullOrWhiteSpace(accessLog.OperatorName))
        {
            return (false, "El nombre del operador es obligatorio para acceso a patio.");
        }

        if (accessLog.FuelLevelPercentage < 0 || accessLog.FuelLevelPercentage > 100)
        {
            return (false, "El porcentaje de combustible debe estar entre 0% y 100%.");
        }

        return (true, string.Empty);
    }

    public (bool IsValid, string Message) ValidateSealInspection(SecuritySealInspection sealInspection)
    {
        if (sealInspection.SealStatus == SealInspectionStatus.VIOLADO || sealInspection.SealStatus == SealInspectionStatus.REEMPLAZADO)
        {
            if (string.IsNullOrWhiteSpace(sealInspection.DiscrepancyNotes))
            {
                return (false, "Debe registrar la justificación/motivo ante un sello violado o reemplazado.");
            }
        }

        return (true, string.Empty);
    }

    public (bool IsValid, string Message) ValidateDemurrageCalculation(DockDemurrageRecord demurrage)
    {
        if (demurrage.TotalMinutesAtDock < 0)
        {
            return (false, "Los minutos totales en andén no pueden ser negativos.");
        }

        return (true, string.Empty);
    }

    public (bool CanExit, string Message) ValidateToolInspectionForGateExit(EquipmentToolInspection inspection)
    {
        if (inspection.InspectionResult == InspectionApprovalStatus.RECHAZADO)
        {
            return (false, "La unidad tiene inspección física RECHAZADA. Corrija los faltantes antes de autorizar la salida.");
        }

        return (true, string.Empty);
    }
}

public class StrictProfileYardDockGateControlPolicy : IYardDockGateControlPolicy
{
    public int MaxFreeDemurrageMinutes => 60; 
    public bool RequirePhotoEvidenceOnDiscrepancy => true; 
    public bool AllowGateExitWithToolWarnings => false; 
    public bool StrictSealMatching => true; 

    public (bool IsValid, string Message) ValidateGateAccess(GateAccessLog accessLog)
    {
        if (string.IsNullOrWhiteSpace(accessLog.UnitEconomicNumber))
        {
            return (false, "El número económico de la unidad es requerido para registro de caseta de alta seguridad.");
        }

        if (string.IsNullOrWhiteSpace(accessLog.OperatorName))
        {
            return (false, "El nombre del operador es obligatorio para acceso a patio.");
        }

        if (accessLog.OdometerKm <= 0)
        {
            return (false, "El kilometraje en odómetro es obligatorio bajo protocolo Seguridad.");
        }

        if (accessLog.HasDiscrepancies && string.IsNullOrWhiteSpace(accessLog.DiscrepancyDetails))
        {
            return (false, "Bajo política Seguridad, cualquier discrepancia física requiere detalle exhaustivo.");
        }

        return (true, string.Empty);
    }

    public (bool IsValid, string Message) ValidateSealInspection(SecuritySealInspection sealInspection)
    {
        if (string.IsNullOrWhiteSpace(sealInspection.SealNumber1))
        {
            return (false, "Bajo norma de seguridad estricta, el folio del Sello Fiscal 1 es mandatario.");
        }

        if (sealInspection.SealStatus != SealInspectionStatus.INTACTO)
        {
            if (string.IsNullOrWhiteSpace(sealInspection.PhotoEvidenceUrl))
            {
                return (false, "Norma de alta seguridad Seguridad: Es obligatoria la evidencia fotográfica cuando el sello presenta alteración.");
            }

            if (string.IsNullOrWhiteSpace(sealInspection.DiscrepancyNotes))
            {
                return (false, "Es mandatario detallar el reporte de incidente en sello fiscal alterado.");
            }
        }

        return (true, string.Empty);
    }

    public (bool IsValid, string Message) ValidateDemurrageCalculation(DockDemurrageRecord demurrage)
    {
        if (demurrage.ExcessDemurrageMinutes > 0 && demurrage.CustomerChargeAmount <= 0)
        {
            return (false, "La política corporativa estricta requiere tasación automática de demoras excedentes en andén.");
        }

        return (true, string.Empty);
    }

    public (bool CanExit, string Message) ValidateToolInspectionForGateExit(EquipmentToolInspection inspection)
    {
        if (!inspection.HasExtinguisher)
        {
            return (false, "Salida restringida: Unidad no cuenta con extintor vigente de seguridad reglamentario.");
        }

        if (!inspection.HasReflectiveTriangles)
        {
            return (false, "Salida restringida: Unidad no cuenta con señalamientos y triángulos reflejantes.");
        }

        if (inspection.InspectionResult != InspectionApprovalStatus.APROBADO)
        {
            return (false, "Bajo política Seguridad, únicamente unidades con estatus APROBADO al 100% pueden salir de la terminal.");
        }

        return (true, string.Empty);
    }
}
