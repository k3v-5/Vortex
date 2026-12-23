using System;
using System.Security.Cryptography;
using System.Text;
using Vortex.Domain.Entities;

namespace Vortex.Domain.Policies;



public interface ITrailerMaintenancePolicy
{
	int CompanyId { get; }

	string PolicyName { get; }

	int PreventiveMaintenanceIntervalKm { get; }

	int ReeferServiceIntervalHours { get; }

	decimal MaxAllowedTemperatureDeviationCelsius { get; }

	decimal MinimumTireTreadDepthMm { get; }

	bool MandatoryCtpat17PointInspection { get; }

	bool RequireNistCalibrationCertification { get; }

	string GenerateMaintenanceCertificationSeal(TowingEquipment equipment, EquipmentMaintenanceOrder order, string authorizer);

	string GenerateInspectionDigitalSeal(TowingEquipment equipment, EquipmentInspectionRecord inspection);

	bool ValidateTemperatureReading(decimal currentTemp, decimal setPointTemp, out string message);
}



public class DefaultTrailerMaintenancePolicy : ITrailerMaintenancePolicy
{
	public int CompanyId { get; set; } = TenantPolicyDefaults.StandardProfileId;

	public string PolicyName => "Vortex Transportes - Mantenimiento Estándar de Flota y Arrastre";

	public int PreventiveMaintenanceIntervalKm => 30000;

	public int ReeferServiceIntervalHours => 1000;

	public decimal MaxAllowedTemperatureDeviationCelsius => 3.0m;

	public decimal MinimumTireTreadDepthMm => 3.0m;

	public bool MandatoryCtpat17PointInspection => false;

	public bool RequireNistCalibrationCertification => false;

	public string GenerateMaintenanceCertificationSeal(TowingEquipment equipment, EquipmentMaintenanceOrder order, string authorizer)
	{
		string s = $"E1|STD_TRAILER_MTTO|T:{equipment.CompanyId}|EQ:{equipment.EquipmentCode}|FOLIO:{order.Folio}|TYPE:{order.OrderType}|COST:{order.TotalActualCostMxn:F2}|AUTH:{authorizer}|DATE:{DateTime.UtcNow:yyyyMMddHHmmss}";
		using SHA256 sHA = SHA256.Create();
		byte[] inArray = sHA.ComputeHash(Encoding.UTF8.GetBytes(s));
		return "STD-MTTO-" + Convert.ToHexString(inArray).Substring(0, 32);
	}

	public string GenerateInspectionDigitalSeal(TowingEquipment equipment, EquipmentInspectionRecord inspection)
	{
		string s = $"E1|STD_INSP|T:{equipment.CompanyId}|EQ:{equipment.EquipmentCode}|FOLIO:{inspection.InspectionFolio}|OK:{inspection.CanDispatch}|INSP:{inspection.InspectorName}|DATE:{inspection.InspectionDateUtc:yyyyMMddHHmmss}";
		using SHA256 sHA = SHA256.Create();
		byte[] inArray = sHA.ComputeHash(Encoding.UTF8.GetBytes(s));
		return "STD-INSP-" + Convert.ToHexString(inArray).Substring(0, 32);
	}

	public bool ValidateTemperatureReading(decimal currentTemp, decimal setPointTemp, out string message)
	{
		decimal num = Math.Abs(currentTemp - setPointTemp);
		if (num > MaxAllowedTemperatureDeviationCelsius)
		{
			message = $"Desviación de temperatura de {num:F1}°C excede la tolerancia estándar de ±{MaxAllowedTemperatureDeviationCelsius:F1}°C.";
			return false;
		}
		message = $"Temperatura dentro del rango permitido (desviación: {num:F1}°C / máx: ±{MaxAllowedTemperatureDeviationCelsius:F1}°C).";
		return true;
	}
}



public class StrictProfileTrailerMaintenancePolicy : ITrailerMaintenancePolicy
{
	public int CompanyId { get; set; } = TenantPolicyDefaults.SpecializedProfileId;

	public string PolicyName => "Vortex Logistics - Mantenimiento de Alta Seguridad Seguridad & Cadena de Frío Farmacéutica";

	public int PreventiveMaintenanceIntervalKm => 15000;

	public int ReeferServiceIntervalHours => 500;

	public decimal MaxAllowedTemperatureDeviationCelsius => 0.8m;

	public decimal MinimumTireTreadDepthMm => 4.5m;

	public bool MandatoryCtpat17PointInspection => true;

	public bool RequireNistCalibrationCertification => true;

	public string GenerateMaintenanceCertificationSeal(TowingEquipment equipment, EquipmentMaintenanceOrder order, string authorizer)
	{
		string s = $"E2|VTXSEC_COLDCHAIN_MTTO|T:{equipment.CompanyId}|EQ:{equipment.EquipmentCode}|FOLIO:{order.Folio}|TYPE:{order.OrderType}|REEFER_HRS:{equipment.ReeferEngineHours}|COST:{order.TotalActualCostMxn:F2}|AUTH:{authorizer}|SALT:VTXSEC_COLD_CHAIN_MAINTENANCE_2026_PIPELINE|DATE:{DateTime.UtcNow:yyyyMMddHHmmss}";
		using SHA256 sHA = SHA256.Create();
		byte[] inArray = sHA.ComputeHash(Encoding.UTF8.GetBytes(s));
		return "VTXSEC-MTTO-" + Convert.ToHexString(inArray);
	}

	public string GenerateInspectionDigitalSeal(TowingEquipment equipment, EquipmentInspectionRecord inspection)
	{
		string s = $"E2|VTXSEC_17POINT_INSP|T:{equipment.CompanyId}|EQ:{equipment.EquipmentCode}|FOLIO:{inspection.InspectionFolio}|OK:{inspection.CanDispatch}|INSP:{inspection.InspectorName}|Seguridad_PASSED:{inspection.Ctpat17PointSecurityPassed}|SALT:VTXSEC_SECURITY_CHECK_2026|DATE:{inspection.InspectionDateUtc:yyyyMMddHHmmss}";
		using SHA256 sHA = SHA256.Create();
		byte[] inArray = sHA.ComputeHash(Encoding.UTF8.GetBytes(s));
		return "VTXSEC-INSP-" + Convert.ToHexString(inArray);
	}

	public bool ValidateTemperatureReading(decimal currentTemp, decimal setPointTemp, out string message)
	{
		decimal num = Math.Abs(currentTemp - setPointTemp);
		if (num > MaxAllowedTemperatureDeviationCelsius)
		{
			message = $"ALERTA CRÍTICA Seguridad / CADENA DE FRÍO: Desviación de {num:F2}°C sobrepasa el límite estricto de ±{MaxAllowedTemperatureDeviationCelsius:F2}°C para fármacos/perecederos.";
			return false;
		}
		message = $"Cadena de frío certificada Seguridad: Temperatura estable con desviación de {num:F2}°C (tolerancia estricta: ±{MaxAllowedTemperatureDeviationCelsius:F2}°C).";
		return true;
	}
}
