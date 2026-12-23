using System;
using Vortex.Domain.Entities;

namespace Vortex.Domain.Policies;

public record SettlementTaxResult(
    decimal GrossFreight,
    decimal ManeuversAndAccessorials,
    decimal TaxableAmount,
    decimal IvaRate,
    decimal IvaAmount,
    decimal IvaWithholdingRate,
    decimal IvaWithholdingAmount,
    decimal ResicoWithholdingRate,
    decimal ResicoWithholdingAmount,
    decimal TotalAdvancesDeduction,
    decimal CargoDamageDeduction,
    decimal NetPayableAmount
);

public interface IThirdPartyCarrierPolicy
{
    SettlementTaxResult CalculateSettlementWithholdings(
        decimal freightSubtotal,
        decimal accessorials,
        decimal advances,
        decimal damages,
        bool isResico = false);

    bool ValidateCarrierEligibility(ThirdPartyCarrier carrier, CarrierAssignedEquipment equipment, out string reason);
    int GetPaymentCreditDays();
    bool RequiresCtpatCertification();
}

public class DefaultThirdPartyCarrierPolicy : IThirdPartyCarrierPolicy
{
    public SettlementTaxResult CalculateSettlementWithholdings(
        decimal freightSubtotal,
        decimal accessorials,
        decimal advances,
        decimal damages,
        bool isResico = false)
    {
        decimal taxable = Math.Round(freightSubtotal + accessorials, 2);
        decimal ivaRate = 0.16m;
        decimal ivaAmount = Math.Round(taxable * ivaRate, 2);

        decimal ivaWithholdingRate = 0.04m;
        decimal ivaWithholdingAmount = Math.Round(taxable * ivaWithholdingRate, 2);

        decimal resicoRate = isResico ? 0.0125m : 0.00m;
        decimal resicoAmount = Math.Round(taxable * resicoRate, 2);

        decimal netPayable = Math.Round(taxable + ivaAmount - ivaWithholdingAmount - resicoAmount - advances - damages, 2);

        return new SettlementTaxResult(
            freightSubtotal,
            accessorials,
            taxable,
            ivaRate,
            ivaAmount,
            ivaWithholdingRate,
            ivaWithholdingAmount,
            resicoRate,
            resicoAmount,
            advances,
            damages,
            Math.Max(0.00m, netPayable)
        );
    }

    public bool ValidateCarrierEligibility(ThirdPartyCarrier carrier, CarrierAssignedEquipment equipment, out string reason)
    {
        if (carrier.Status != "Activo")
        {
            reason = "El transportista permisionario se encuentra inactivo o suspendido.";
            return false;
        }

        if (string.IsNullOrWhiteSpace(carrier.TaxIdRfc) || carrier.TaxIdRfc.Length < 12)
        {
            reason = "El RFC del permisionario es inválido o no está registrado.";
            return false;
        }

        if (equipment.InsuranceExpirationDate < DateTime.UtcNow)
        {
            reason = $"La póliza de seguro vehicular ({equipment.InsurancePolicyNumber}) expiró el {equipment.InsuranceExpirationDate:yyyy-MM-dd}.";
            return false;
        }

        if (string.IsNullOrWhiteSpace(equipment.LicensePlate) || string.IsNullOrWhiteSpace(equipment.Trailer1Plate))
        {
            reason = "Se requieren placas vigentes del tractor y al menos un semirremolque.";
            return false;
        }

        reason = "Apto para despacho operativo.";
        return true;
    }

    public int GetPaymentCreditDays() => 7;
    public bool RequiresCtpatCertification() => false;
}

public class StrictProfileThirdPartyCarrierPolicy : IThirdPartyCarrierPolicy
{
    public SettlementTaxResult CalculateSettlementWithholdings(
        decimal freightSubtotal,
        decimal accessorials,
        decimal advances,
        decimal damages,
        bool isResico = false)
    {
        decimal taxable = Math.Round(freightSubtotal + accessorials, 2);
        decimal ivaRate = 0.16m;
        decimal ivaAmount = Math.Round(taxable * ivaRate, 2);

        decimal ivaWithholdingRate = 0.04m;
        decimal ivaWithholdingAmount = Math.Round(taxable * ivaWithholdingRate, 2);

        decimal resicoRate = isResico ? 0.0125m : 0.00m;
        decimal resicoAmount = Math.Round(taxable * resicoRate, 2);

        decimal netPayable = Math.Round(taxable + ivaAmount - ivaWithholdingAmount - resicoAmount - advances - damages, 2);

        return new SettlementTaxResult(
            freightSubtotal,
            accessorials,
            taxable,
            ivaRate,
            ivaAmount,
            ivaWithholdingRate,
            ivaWithholdingAmount,
            resicoRate,
            resicoAmount,
            advances,
            damages,
            Math.Max(0.00m, netPayable)
        );
    }

    public bool ValidateCarrierEligibility(ThirdPartyCarrier carrier, CarrierAssignedEquipment equipment, out string reason)
    {
        if (carrier.Status != "Activo")
        {
            reason = "El transportista permisionario se encuentra bloqueado o inactivo.";
            return false;
        }

        if (RequiresCtpatCertification() && !carrier.RequiresCtpatCertification)
        {
            reason = "El transportista debe contar con validación y auditoría Seguridad de seguridad en instalaciones y tractores.";
            return false;
        }

        if (equipment.InsuranceExpirationDate < DateTime.UtcNow.AddDays(7))
        {
            reason = "La póliza de seguro vehicular vence en menos de 7 días naturales; se requiere renovación previa al viaje.";
            return false;
        }

        if (string.IsNullOrWhiteSpace(equipment.DriverTaxIdRfc) || string.IsNullOrWhiteSpace(equipment.DriverLicenseNumber))
        {
            reason = "Datos completos del operador (RFC y Licencia Federal) son mandatorios para trazabilidad Seguridad.";
            return false;
        }

        reason = "Aprobado para operaciones especializadas Seguridad.";
        return true;
    }

    public int GetPaymentCreditDays() => 15;
    public bool RequiresCtpatCertification() => true;
}
