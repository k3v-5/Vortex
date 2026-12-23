using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using Vortex.Domain.Entities;

namespace Vortex.Domain.Policies
{
        public interface ICarHaulerPolicy
    {
        int CompanyId { get; }
        string PolicyName { get; }
        decimal MaxAllowedOverallHeightMeters { get; }
        decimal MaxAllowedTotalPayloadWeightTons { get; }
        int MinTieDownStrapsPerVehicle { get; }
        int MinDamagePhotosRequired { get; }
        decimal MaxDriverDamageDeductibleBaremoMxn { get; }
        bool RequiresPreLoadingCtpatInspection { get; }

        bool ValidateStowageHeightAndWeight(decimal measuredHeightMeters, decimal totalWeightTons, out string violationMessage);
        bool ValidateAiagDamageClaim(string aiagCode, int photoCount, out string violationMessage);
        string GenerateDeliveryManifestDigitalSeal(VinDeliveryPreManifest manifest, IEnumerable<VehicleVinMaster> vins);
        string GenerateAiagInspectionDigitalCertificate(AutomotiveAiagDamageClaim claim);
    }

        public class DefaultCarHaulerPolicy : ICarHaulerPolicy
    {
        public int CompanyId { get; set; } = TenantPolicyDefaults.StandardProfileId;
        public string PolicyName => "Vortex Transportes - Madrinas Comercial Nacional NOM-012";
        public decimal MaxAllowedOverallHeightMeters => 4.25m; 
        public decimal MaxAllowedTotalPayloadWeightTons => 28.5m;
        public int MinTieDownStrapsPerVehicle => 2; 
        public int MinDamagePhotosRequired => 2; 
        public decimal MaxDriverDamageDeductibleBaremoMxn => 5000.00m; 
        public bool RequiresPreLoadingCtpatInspection => false;

        public bool ValidateStowageHeightAndWeight(decimal measuredHeightMeters, decimal totalWeightTons, out string violationMessage)
        {
            violationMessage = string.Empty;
            if (measuredHeightMeters > MaxAllowedOverallHeightMeters)
            {
                violationMessage = $"La altura física medida de la estiba ({measuredHeightMeters:N2} m) excede la norma NOM-012-SCT ({MaxAllowedOverallHeightMeters:N2} m). Reconfigure rampas hidráulicas.";
                return false;
            }
            if (totalWeightTons > MaxAllowedTotalPayloadWeightTons)
            {
                violationMessage = $"El peso total vehicular de los VINs estibados ({totalWeightTons:N2} t) excede la capacidad de la madrina ({MaxAllowedTotalPayloadWeightTons:N2} t).";
                return false;
            }
            return true;
        }

        public bool ValidateAiagDamageClaim(string aiagCode, int photoCount, out string violationMessage)
        {
            violationMessage = string.Empty;
            if (string.IsNullOrWhiteSpace(aiagCode) || aiagCode.Length != 8)
            {
                violationMessage = "El código AIAG debe tener exactamente 8 caracteres (2 dígitos PE + 2 dígitos TD + 2 dígitos SD + 2 dígitos LD).";
                return false;
            }
            if (photoCount < MinDamagePhotosRequired)
            {
                violationMessage = $"Se requieren al menos {MinDamagePhotosRequired} fotografías de evidencia (actual: {photoCount}).";
                return false;
            }
            return true;
        }

        public string GenerateDeliveryManifestDigitalSeal(VinDeliveryPreManifest manifest, IEnumerable<VehicleVinMaster> vins)
        {
            var sb = new StringBuilder();
            sb.Append($"E1|FVL_DELIVERY|CID:{manifest.CompanyId}|FOLIO:{manifest.PreManifestFolio}|MAD:{manifest.CarrierEconomicNumber}|DRIVER:{manifest.DriverName}|DEALER:{manifest.DealershipName}|DATE:{manifest.CreatedAtUtc:yyyyMMddHHmmss}|VINS:");
            foreach (var v in vins)
            {
                sb.Append($"{v.Vin};");
            }
            using var sha = SHA256.Create();
            byte[] hash = sha.ComputeHash(Encoding.UTF8.GetBytes(sb.ToString()));
            return $"STD-FVL-SHA256-{Convert.ToHexString(hash)}";
        }

        public string GenerateAiagInspectionDigitalCertificate(AutomotiveAiagDamageClaim claim)
        {
            string raw = $"E1|AIAG_INSPECTION|CID:{claim.CompanyId}|FOLIO:{claim.ClaimFolio}|VIN:{claim.Vin}|AIAG:{claim.FullAiagCode}|REPAIR:{claim.RepairCostMxn}|DATE:{claim.CreatedAtUtc:yyyyMMddHHmmss}";
            using var sha = SHA256.Create();
            byte[] hash = sha.ComputeHash(Encoding.UTF8.GetBytes(raw));
            return $"STD-AIAG-CERT-{Convert.ToHexString(hash)}";
        }
    }

        public class StrictProfileCarHaulerPolicy : ICarHaulerPolicy
    {
        public int CompanyId { get; set; } = TenantPolicyDefaults.SpecializedProfileId;
        public string PolicyName => "Vortex Logistics - Certificación Seguridad Nivel 3 & Exportación OEM";
        public decimal MaxAllowedOverallHeightMeters => 4.20m; 
        public decimal MaxAllowedTotalPayloadWeightTons => 26.0m;
        public int MinTieDownStrapsPerVehicle => 4; 
        public int MinDamagePhotosRequired => 8; 
        public decimal MaxDriverDamageDeductibleBaremoMxn => 0.00m; 
        public bool RequiresPreLoadingCtpatInspection => true; 

        public bool ValidateStowageHeightAndWeight(decimal measuredHeightMeters, decimal totalWeightTons, out string violationMessage)
        {
            violationMessage = string.Empty;
            if (measuredHeightMeters > MaxAllowedOverallHeightMeters)
            {
                violationMessage = $"[Seguridad / OEM Export] La altura ({measuredHeightMeters:N2} m) excede el estándar de seguridad de {MaxAllowedOverallHeightMeters:N2} m. Despacho bloqueado.";
                return false;
            }
            if (totalWeightTons > MaxAllowedTotalPayloadWeightTons)
            {
                violationMessage = $"[Seguridad] La carga vehicular ({totalWeightTons:N2} t) excede el límite certificado para madrina de exportación ({MaxAllowedTotalPayloadWeightTons:N2} t).";
                return false;
            }
            return true;
        }

        public bool ValidateAiagDamageClaim(string aiagCode, int photoCount, out string violationMessage)
        {
            violationMessage = string.Empty;
            if (string.IsNullOrWhiteSpace(aiagCode) || aiagCode.Length != 8)
            {
                violationMessage = "[AIAG OEM] El código AIAG debe contener exactamente 8 caracteres canónicos.";
                return false;
            }
            if (photoCount < MinDamagePhotosRequired)
            {
                violationMessage = $"[Seguridad / Calidad OEM] Se requiere auditoría fotográfica perimetral 360° completa (mínimo {MinDamagePhotosRequired} imágenes, registradas: {photoCount}).";
                return false;
            }
            return true;
        }

        public string GenerateDeliveryManifestDigitalSeal(VinDeliveryPreManifest manifest, IEnumerable<VehicleVinMaster> vins)
        {
            var sb = new StringBuilder();
            sb.Append($"E2|VTXSEC_OEM_DELIVERY|CID:{manifest.CompanyId}|FOLIO:{manifest.PreManifestFolio}|MAD:{manifest.CarrierEconomicNumber}|DRIVER:{manifest.DriverName}|DEALER:{manifest.DealershipName}|SIGN_HASH:{manifest.ReceivedBySignatureHash}|SALT:VTXSEC_CAR_HAULER_SECURE_2026|DATE:{manifest.CreatedAtUtc:yyyyMMddHHmmss}|VINS:");
            foreach (var v in vins)
            {
                sb.Append($"{v.Vin};");
            }
            using var sha = SHA256.Create();
            byte[] hash = sha.ComputeHash(Encoding.UTF8.GetBytes(sb.ToString()));
            return $"VTXSEC-FVL-SHA256-{Convert.ToHexString(hash)}";
        }

        public string GenerateAiagInspectionDigitalCertificate(AutomotiveAiagDamageClaim claim)
        {
            string raw = $"E2|VTXSEC_OEM_AIAG_AUDIT|CID:{claim.CompanyId}|FOLIO:{claim.ClaimFolio}|VIN:{claim.Vin}|AIAG:{claim.FullAiagCode}|REPAIR:{claim.RepairCostMxn}|DRV_LIABILITY:{claim.DriverLiabilityAmountMxn}|SALT:AIAG_AUTOMOTIVE_QUALITY_AUDIT_2026|DATE:{claim.CreatedAtUtc:yyyyMMddHHmmss}";
            using var sha = SHA256.Create();
            byte[] hash = sha.ComputeHash(Encoding.UTF8.GetBytes(raw));
            return $"VTXSEC-AIAG-CERT-{Convert.ToHexString(hash)}";
        }
    }
}
