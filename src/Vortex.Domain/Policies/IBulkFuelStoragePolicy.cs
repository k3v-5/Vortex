using System;
using System.Security.Cryptography;
using System.Text;
using Vortex.Domain.Entities;

namespace Vortex.Domain.Policies
{
    public interface IBulkFuelStoragePolicy
    {
        int CompanyId { get; }
        string PolicyName { get; }
        decimal MaxAllowedVolumetricLossPercentage { get; } 
        decimal MaxPipaReceptionDiscrepancyLiters { get; } 
        int DispensaryCalibrationIntervalDays { get; } 
        decimal CriticalLowLevelThresholdPercentage { get; } 
        decimal MaxAllowedWaterLevelMm { get; } 
        bool IsStrictSatAnnex30Mandatory { get; } 
        string TaxpayerRfc { get; }

        bool ValidateReceptionDiscrepancy(decimal invoicedLiters, decimal physicalLiters, out string violationMessage);
        bool ValidateWaterContamination(decimal waterLevelMm, out string violationMessage);
        bool ValidateVolumetricVariance(decimal variancePercentage, out string violationMessage);
        bool IsDispensaryCalibrationOverdue(DateTime? lastCalibrationUtc);
        string GenerateReceptionDigitalSeal(BulkFuelReception reception);
        string GenerateAnnex30ReconciliationDigitalSeal(VeederRootAnnex30Reconciliation reconciliation);
    }

    public class DefaultBulkFuelStoragePolicy : IBulkFuelStoragePolicy
    {
        public int CompanyId { get; set; } = TenantPolicyDefaults.StandardProfileId;
        public string PolicyName { get; set; } = "Patio Autoconsumo Estándar";
        public string TaxpayerRfc { get; set; } = string.Empty;
        public decimal MaxAllowedVolumetricLossPercentage { get; set; } = 0.50m;
        public decimal MaxPipaReceptionDiscrepancyLiters { get; set; } = 100.0m;
        public int DispensaryCalibrationIntervalDays { get; set; } = 180;
        public decimal CriticalLowLevelThresholdPercentage { get; set; } = 15.0m;
        public decimal MaxAllowedWaterLevelMm { get; set; } = 10.0m;
        public bool IsStrictSatAnnex30Mandatory { get; set; } = false;

        public bool ValidateReceptionDiscrepancy(decimal invoicedLiters, decimal physicalLiters, out string violationMessage)
        {
            violationMessage = string.Empty;
            decimal diff = Math.Abs(physicalLiters - invoicedLiters);
            if (diff > MaxPipaReceptionDiscrepancyLiters)
            {
                violationMessage = $"Discrepancia en descarga de pipa de {diff:N2} L excede el umbral estándar de {MaxPipaReceptionDiscrepancyLiters:N2} L.";
                return false;
            }
            return true;
        }

        public bool ValidateWaterContamination(decimal waterLevelMm, out string violationMessage)
        {
            violationMessage = string.Empty;
            if (waterLevelMm > MaxAllowedWaterLevelMm)
            {
                violationMessage = $"Presencia de agua en fondo del tanque ({waterLevelMm:N1} mm) excede la norma operativa de {MaxAllowedWaterLevelMm:N1} mm.";
                return false;
            }
            return true;
        }

        public bool ValidateVolumetricVariance(decimal variancePercentage, out string violationMessage)
        {
            violationMessage = string.Empty;
            if (Math.Abs(variancePercentage) > MaxAllowedVolumetricLossPercentage)
            {
                violationMessage = $"Varianza volumétrica de inventario ({variancePercentage:N2}%) excede la tolerancia estándar de ±{MaxAllowedVolumetricLossPercentage:N2}%.";
                return false;
            }
            return true;
        }

        public bool IsDispensaryCalibrationOverdue(DateTime? lastCalibrationUtc)
        {
            if (!lastCalibrationUtc.HasValue) return true;
            return (DateTime.UtcNow - lastCalibrationUtc.Value).TotalDays > DispensaryCalibrationIntervalDays;
        }

        public string GenerateReceptionDigitalSeal(BulkFuelReception reception)
        {
            string raw = $"E1|STD_RECEPTION|T:{reception.CompanyId}|F:{reception.ReceptionFolio}|TNK:{reception.TankCode}|INV:{reception.InvoicedLiters}|PHY:{reception.PhysicalLitersReceived}|DATE:{reception.CreatedAtUtc:yyyyMMddHHmmss}";
            using var sha = SHA256.Create();
            byte[] hash = sha.ComputeHash(Encoding.UTF8.GetBytes(raw));
            return $"VTX-ANNEX30-SHA256-{Convert.ToHexString(hash)}";
        }

        public string GenerateAnnex30ReconciliationDigitalSeal(VeederRootAnnex30Reconciliation reconciliation)
        {
            string raw = $"E1|STD_ANNEX30_BALANCE|T:{reconciliation.CompanyId}|FOLIO:{reconciliation.ReconciliationFolio}|TNK:{reconciliation.TankCode}|OPEN:{reconciliation.OpeningInventoryLiters}|CLOSE:{reconciliation.PhysicalVeederRootClosingLiters}|VAR:{reconciliation.VolumeVarianceLiters}|DATE:{reconciliation.ReconciliationDate:yyyyMMdd}";
            using var sha = SHA256.Create();
            byte[] hash = sha.ComputeHash(Encoding.UTF8.GetBytes(raw));
            return $"VTX-ANNEX30-SHA256-{Convert.ToHexString(hash)}";
        }
    }

    public class StrictProfileBulkFuelStoragePolicy : IBulkFuelStoragePolicy
    {
        public int CompanyId { get; set; } = TenantPolicyDefaults.SpecializedProfileId;
        public string PolicyName { get; set; } = "Controles Volumétricos Especializados";
        public string TaxpayerRfc { get; set; } = string.Empty;
        public string ReceptionSealSalt { get; set; } = "BULK_FUEL_RECEPTION";
        public string ReconciliationSealSalt { get; set; } = "BULK_FUEL_ANNEX30";
        public decimal MaxAllowedVolumetricLossPercentage { get; set; } = 0.20m;
        public decimal MaxPipaReceptionDiscrepancyLiters { get; set; } = 30.0m;
        public int DispensaryCalibrationIntervalDays { get; set; } = 90;
        public decimal CriticalLowLevelThresholdPercentage { get; set; } = 25.0m;
        public decimal MaxAllowedWaterLevelMm { get; set; } = 3.0m;
        public bool IsStrictSatAnnex30Mandatory { get; set; } = true;

        public bool ValidateReceptionDiscrepancy(decimal invoicedLiters, decimal physicalLiters, out string violationMessage)
        {
            violationMessage = string.Empty;
            decimal diff = Math.Abs(physicalLiters - invoicedLiters);
            if (diff > MaxPipaReceptionDiscrepancyLiters)
            {
                violationMessage = $"Discrepancia en recepción de pipa ({diff:N2} L) supera el límite regulatorio de {MaxPipaReceptionDiscrepancyLiters:N2} L. Descarga bloqueada.";
                return false;
            }
            return true;
        }

        public bool ValidateWaterContamination(decimal waterLevelMm, out string violationMessage)
        {
            violationMessage = string.Empty;
            if (waterLevelMm > MaxAllowedWaterLevelMm)
            {
                violationMessage = $"Contaminación de agua detectada ({waterLevelMm:N1} mm > {MaxAllowedWaterLevelMm:N1} mm). Tanque bloqueado por control de calidad.";
                return false;
            }
            return true;
        }

        public bool ValidateVolumetricVariance(decimal variancePercentage, out string violationMessage)
        {
            violationMessage = string.Empty;
            if (Math.Abs(variancePercentage) > MaxAllowedVolumetricLossPercentage)
            {
                violationMessage = $"Varianza volumétrica diaria de {variancePercentage:N2}% supera el límite legal de ±{MaxAllowedVolumetricLossPercentage:N2}%.";
                return false;
            }
            return true;
        }

        public bool IsDispensaryCalibrationOverdue(DateTime? lastCalibrationUtc)
        {
            if (!lastCalibrationUtc.HasValue) return true;
            return (DateTime.UtcNow - lastCalibrationUtc.Value).TotalDays > DispensaryCalibrationIntervalDays;
        }

        public string GenerateReceptionDigitalSeal(BulkFuelReception reception)
        {
            string raw = $"E2|SPEC_RECEPTION|T:{reception.CompanyId}|F:{reception.ReceptionFolio}|TNK:{reception.TankCode}|INVOICE_UUID:{reception.SupplierInvoiceUuid}|INV:{reception.InvoicedLiters}|PHY:{reception.PhysicalLitersReceived}|VCF:{reception.VolumeCorrectionFactorVcf}|WATER:{reception.MeasuredWaterMm}|SALT:{ReceptionSealSalt}|DATE:{reception.CreatedAtUtc:yyyyMMddHHmmss}";
            using var sha = SHA256.Create();
            byte[] hash = sha.ComputeHash(Encoding.UTF8.GetBytes(raw));
            return $"VTX-SPEC-ANNEX30-SHA256-{Convert.ToHexString(hash)}";
        }

        public string GenerateAnnex30ReconciliationDigitalSeal(VeederRootAnnex30Reconciliation reconciliation)
        {
            string raw = $"E2|SPEC_BALANCE|T:{reconciliation.CompanyId}|FOLIO:{reconciliation.ReconciliationFolio}|TNK:{reconciliation.TankCode}|OPEN:{reconciliation.OpeningInventoryLiters}|RECEPTIONS:{reconciliation.TotalReceptionsPurchasedLiters}|DISPENSED:{reconciliation.TotalDispensedLiters}|THEORETICAL:{reconciliation.TheoreticalClosingInventoryLiters}|VEEDER_ROOT:{reconciliation.PhysicalVeederRootClosingLiters}|VAR:{reconciliation.VolumeVarianceLiters}|TEMP:{reconciliation.AverageTemperatureCelsius}|SALT:{ReconciliationSealSalt}|DATE:{reconciliation.ReconciliationDate:yyyyMMdd}";
            using var sha = SHA256.Create();
            byte[] hash = sha.ComputeHash(Encoding.UTF8.GetBytes(raw));
            return $"VTX-SPEC-ANNEX30-SHA256-{Convert.ToHexString(hash)}";
        }
    }
}
