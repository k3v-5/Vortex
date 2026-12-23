using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using Vortex.Domain.Entities;

namespace Vortex.Domain.Policies;

public interface IFleetAccessoryAndEquipmentPolicy
{
    string PolicyName { get; }
    bool RequireSatelliteLockForTrailers { get; }
    bool RequireDualFireExtinguisherCalibration { get; }
    bool RequireNistCalibratedThermographs { get; }
    bool BlockDispatchIfMandatoryAccessoryMissing { get; }
    int PhysicalAuditFrequencyDays { get; }
    decimal MaxUnaccountedLossToleranceMxn { get; }

        (bool IsAllowed, string Reason) ValidateVehicleDispatch(
        IEnumerable<VehicleAccessoryAssignment> installedAccessories,
        bool isRefrigerated,
        bool isHazardous,
        bool isCrossBorderCtpat);

        string GenerateIntegrityHash(long companyId, string folio, string accessoryCode, string serialNumber, string performedBy);
}

public class DefaultFleetAccessoryPolicy : IFleetAccessoryAndEquipmentPolicy
{
    public string PolicyName => "VTX-Standard-Fleet-Accessory-Policy";
    public bool RequireSatelliteLockForTrailers => false; 
    public bool RequireDualFireExtinguisherCalibration => false; 
    public bool RequireNistCalibratedThermographs => false;
    public bool BlockDispatchIfMandatoryAccessoryMissing => false; 
    public int PhysicalAuditFrequencyDays => 60; 
    public decimal MaxUnaccountedLossToleranceMxn => 5000.00m;

    public (bool IsAllowed, string Reason) ValidateVehicleDispatch(
        IEnumerable<VehicleAccessoryAssignment> installedAccessories,
        bool isRefrigerated,
        bool isHazardous,
        bool isCrossBorderCtpat)
    {
        var accessoriesList = installedAccessories?.Where(a => a.Status == AccessoryAssignmentStatus.Active).ToList() 
                              ?? new List<VehicleAccessoryAssignment>();

        bool hasExtinguisher = accessoriesList.Any(a => 
            (a.AccessoryCode.Contains("EXT", StringComparison.OrdinalIgnoreCase) || 
             a.AccessoryName.Contains("Extintor", StringComparison.OrdinalIgnoreCase) ||
             a.AccessoryName.Contains("Extinguidor", StringComparison.OrdinalIgnoreCase)) &&
            a.PhysicalCondition != AccessoryPhysicalCondition.Damaged);

        if (!hasExtinguisher)
        {
            return (false, "La unidad carece de extinguidor de incendios reglamentario en condiciones operativas.");
        }

        if (isHazardous)
        {

            bool hasSafetyKit = accessoriesList.Any(a => 
                a.AccessoryCode.Contains("TRIAN", StringComparison.OrdinalIgnoreCase) ||
                a.AccessoryName.Contains("Triángulo", StringComparison.OrdinalIgnoreCase) ||
                a.AccessoryName.Contains("Kit", StringComparison.OrdinalIgnoreCase));

            if (!hasSafetyKit)
            {
                return (false, "Transporte de materiales peligrosos requiere kit de emergencia/triángulos reflejantes.");
            }
        }

        return (true, "Equipamiento vehicular autorizado para despacho en política estándar.");
    }

    public string GenerateIntegrityHash(long companyId, string folio, string accessoryCode, string serialNumber, string performedBy)
    {
        var raw = $"VTX|{companyId}|{folio}|{accessoryCode}|{serialNumber}|{performedBy}";
        using var sha = SHA256.Create();
        var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(raw));
        return Convert.ToHexString(bytes).ToLowerInvariant();
    }
}

public class StrictProfileFleetAccessoryPolicy : IFleetAccessoryAndEquipmentPolicy
{
    public string PolicyName => "VTX-Specialized-Fleet-Accessory-Policy";
    public bool RequireSatelliteLockForTrailers => true; 
    public bool RequireDualFireExtinguisherCalibration => true; 
    public bool RequireNistCalibratedThermographs => true; 
    public bool BlockDispatchIfMandatoryAccessoryMissing => true; 
    public int PhysicalAuditFrequencyDays => 15; 
    public decimal MaxUnaccountedLossToleranceMxn => 0.00m; 

    public (bool IsAllowed, string Reason) ValidateVehicleDispatch(
        IEnumerable<VehicleAccessoryAssignment> installedAccessories,
        bool isRefrigerated,
        bool isHazardous,
        bool isCrossBorderCtpat)
    {
        var accessoriesList = installedAccessories?.Where(a => a.Status == AccessoryAssignmentStatus.Active).ToList() 
                              ?? new List<VehicleAccessoryAssignment>();

        int extinguisherCount = accessoriesList.Count(a => 
            (a.AccessoryCode.Contains("EXT", StringComparison.OrdinalIgnoreCase) || 
             a.AccessoryName.Contains("Extintor", StringComparison.OrdinalIgnoreCase) ||
             a.AccessoryName.Contains("Extinguidor", StringComparison.OrdinalIgnoreCase)) &&
            a.PhysicalCondition == AccessoryPhysicalCondition.Good);

        if (extinguisherCount < 2)
        {
            return (false, "Exigencia de seguridad: doble extinguidor verificado en estado óptimo (detectados: " + extinguisherCount + ").");
        }

        if (isCrossBorderCtpat)
        {
            bool hasSatelliteLock = accessoriesList.Any(a => 
                (a.AccessoryCode.Contains("CAND", StringComparison.OrdinalIgnoreCase) ||
                 a.AccessoryName.Contains("Candado", StringComparison.OrdinalIgnoreCase) ||
                 a.AccessoryName.Contains("Satelital", StringComparison.OrdinalIgnoreCase)) &&
                a.PhysicalCondition == AccessoryPhysicalCondition.Good);

            if (!hasSatelliteLock)
            {
                return (false, "Despacho Seguridad bloqueado: Caja/Remolque no tiene candado satelital homologado activo.");
            }
        }

        if (isRefrigerated)
        {
            bool hasThermograph = accessoriesList.Any(a => 
                (a.AccessoryCode.Contains("TERMO", StringComparison.OrdinalIgnoreCase) ||
                 a.AccessoryName.Contains("Termógrafo", StringComparison.OrdinalIgnoreCase) ||
                 a.AccessoryName.Contains("Sensor Temperatura", StringComparison.OrdinalIgnoreCase)) &&
                a.PhysicalCondition != AccessoryPhysicalCondition.PendingCalibration &&
                a.PhysicalCondition != AccessoryPhysicalCondition.Damaged);

            if (!hasThermograph)
            {
                return (false, "Despacho Refrigerado bloqueado: No cuenta con termógrafo calibrado con certificación NIST vigente.");
            }
        }

        bool hasSafetyTriangles = accessoriesList.Any(a => 
            a.AccessoryCode.Contains("TRIAN", StringComparison.OrdinalIgnoreCase) ||
            a.AccessoryName.Contains("Triángulo", StringComparison.OrdinalIgnoreCase));

        if (!hasSafetyTriangles)
        {
            return (false, "Falta juego reglamentario de triángulos reflejantes para carretera.");
        }

        return (true, "Equipamiento vehicular 100% conforme con estándares Físico-Mecánica-SCT y Seguridad.");
    }

    public string GenerateIntegrityHash(long companyId, string folio, string accessoryCode, string serialNumber, string performedBy)
    {

        var raw = $"VTX_SECURE|{companyId}|{folio}|{accessoryCode}|{serialNumber}|{performedBy}|NIST_COMPLIANT";
        using var hmac = SHA256.Create();
        var bytes = hmac.ComputeHash(Encoding.UTF8.GetBytes(raw));
        return Convert.ToHexString(bytes).ToLowerInvariant();
    }
}
