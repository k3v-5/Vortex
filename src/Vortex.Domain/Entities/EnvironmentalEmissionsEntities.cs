using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public enum EnvironmentalHologramType
{
    Exento = 0,
    DobleCero_00 = 1,
    Cero_0 = 2,
    Uno_1 = 3,
    Dos_2 = 4,
    Rechazado = 5
}

public enum VerificationInspectionStatus
{
    Aprobado = 1,
    Condicionado = 2,
    Rechazado = 3,
    Vencido = 4
}

public enum CleanTransportationProgramType
{
    TransporteLimpioSemarnat = 1,
    EpaSmartWay = 2,
    DualCertified = 3
}

public enum CleanTransportationAwardLevel
{
    Excelente = 1,
    Bueno = 2,
    Aceptable = 3,
    EnProceso = 4,
    NoAprobado = 5
}

public enum EnvironmentalCoverageType
{
    ResponsabilidadAmbientalSCT = 1,
    DerrameSustanciasPeligrosas = 2,
    CompensacionBonosCarbono = 3
}

public class VehicleEnvironmentalVerification : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int VehicleId { get; set; }
    public string EconomicNumber { get; set; } = string.Empty;
    public string VerificationCertificateFolio { get; set; } = string.Empty;
    public string VerificationPeriod { get; set; } = string.Empty; 
    public EnvironmentalHologramType HologramType { get; set; }
    public string VerificationCenterName { get; set; } = string.Empty;
    public string LocationState { get; set; } = string.Empty;
    public string LocationMunicipality { get; set; } = string.Empty;
    public DateTime TestDateUtc { get; set; }
    public DateTime ValidFromUtc { get; set; }
    public DateTime ValidToUtc { get; set; }

    public decimal SmokeAbsorptionCoefficientK { get; set; } 
    public decimal SmokeOpacityPercentage { get; set; } 
    public decimal DynamometerHydrocarbonsPpm { get; set; } 
    public decimal DynamometerCarbonMonoxidePercent { get; set; } 
    public decimal DynamometerNitrogenOxidesPpm { get; set; } 
    public int OdometerKm { get; set; }
    public decimal CostAmount { get; set; }
    public VerificationInspectionStatus Status { get; set; }
    public string ApprovedByTechnician { get; set; } = string.Empty;
    public string TechnicalNotes { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class CleanTransportationSmartWayAssessment : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int AssessmentYear { get; set; }
    public CleanTransportationProgramType ProgramType { get; set; }
    public int VehicleId { get; set; }
    public string EconomicNumber { get; set; } = string.Empty;

    public decimal AnnualDistanceKm { get; set; }
    public decimal AnnualDieselConsumedLiters { get; set; }
    public decimal AverageFuelEfficiencyKmPerLiter { get; set; }
    public decimal AnnualFreightTonKilometers { get; set; }
    public decimal CarbonIntensityGramsCo2PerTonKm { get; set; }

    public bool HasSpeedGovernor { get; set; } 
    public bool HasCabAeroRoofFairing { get; set; } 
    public bool HasTrailerSideSkirts { get; set; } 
    public bool HasLowRollingResistanceTires { get; set; } 
    public bool HasAuxiliaryPowerUnitOrIdleReduction { get; set; } 
    public bool HasTelematicsEcoDriving { get; set; } 

    public CleanTransportationAwardLevel AwardLevel { get; set; }
    public decimal AwardScore { get; set; } 
    public string AssessmentNotes { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class TripCarbonFootprintEmission : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string TripFolio { get; set; } = string.Empty;
    public int? AssignmentOrderId { get; set; }
    public int VehicleId { get; set; }
    public string EconomicNumber { get; set; } = string.Empty;
    public string OriginLocation { get; set; } = string.Empty;
    public string DestinationLocation { get; set; } = string.Empty;

    public decimal DistanceKm { get; set; }
    public decimal CargoWeightTons { get; set; }
    public decimal TonKilometers { get; set; } 
    public decimal DieselConsumedLiters { get; set; }
    public decimal EmissionFactorKgCo2ePerLiter { get; set; } 
    public decimal TotalCo2eEmissionsKg { get; set; } 
    public decimal CarbonIntensityGramsCo2ePerTonKm { get; set; } 
    public decimal BaselineExpectedEmissionsKg { get; set; }
    public decimal EmissionsSavedKg { get; set; } 
    public DateTime CalculationDateUtc { get; set; }
    public bool IsOffsetCertified { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class EnvironmentalInsuranceAndCarbonOffset : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string PolicyFolio { get; set; } = string.Empty;
    public string InsuranceCarrierName { get; set; } = string.Empty;
    public string PolicyNumber { get; set; } = string.Empty;
    public EnvironmentalCoverageType CoverageType { get; set; }
    public decimal InsuredAmount { get; set; }
    public decimal DeductibleAmount { get; set; }
    public DateTime ValidFromUtc { get; set; }
    public DateTime ValidToUtc { get; set; }

    public decimal CarbonCreditsPurchasedTons { get; set; } 
    public string CarbonOffsetProjectName { get; set; } = string.Empty;
    public string CarbonOffsetCertificateUrl { get; set; } = string.Empty;
    public string Status { get; set; } = "Vigente"; 
    public decimal AnnualPremiumAmount { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
