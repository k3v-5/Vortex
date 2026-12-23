using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public class AccidentClaimRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string Folio { get; set; } = string.Empty; 
    public string InsuranceClaimNumber { get; set; } = string.Empty; 
    public string InternalReportFolio { get; set; } = string.Empty;
    public string InsuranceCompany { get; set; } = "Quálitas Compañía de Seguros"; 
    public int? AssignmentOrderId { get; set; }
    public string OrderFolio { get; set; } = string.Empty;

    public int UnitId { get; set; }
    public string TractorEconomicNumber { get; set; } = string.Empty;
    public string Trailer1EconomicNumber { get; set; } = string.Empty;
    public string Trailer2EconomicNumber { get; set; } = string.Empty;
    public string DollyEconomicNumber { get; set; } = string.Empty;
    public int OperatorId { get; set; }
    public string OperatorName { get; set; } = string.Empty;

    public DateTime IncidentDateUtc { get; set; }
    public string LocationDescription { get; set; } = string.Empty;
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public string IncidentType { get; set; } = "COLISION_TRANSITO"; 
    public string Severity { get; set; } = "MODERADO"; 
    public bool HasInjuries { get; set; } = false;
    public bool HasFatalities { get; set; } = false;
    public bool IsCompanyAtFault { get; set; } = false; 

    public decimal TowingCostMxn { get; set; } = 0.0m;
    public decimal TrafficFinesCostMxn { get; set; } = 0.0m;
    public decimal MaintenanceRepairCostMxn { get; set; } = 0.0m;
    public decimal InsuranceDeductibleCostMxn { get; set; } = 0.0m;
    public bool WithOperatorCharge { get; set; } = false;
    public decimal OperatorChargeAmountMxn { get; set; } = 0.0m;
    public decimal TotalIncidentCostMxn => TowingCostMxn + TrafficFinesCostMxn + MaintenanceRepairCostMxn + InsuranceDeductibleCostMxn;

    public string Status { get; set; } = "REPORTADO"; 
    public string StatusTractorEquipment { get; set; } = "OPERATIVO"; 
    public string StatusTrailerEquipment { get; set; } = "OPERATIVO";
    public string AdjusterName { get; set; } = string.Empty;
    public string AdjusterPhone { get; set; } = string.Empty;
    public string Notes { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public AccidentClaimRecord() { }

    public AccidentClaimRecord(
        int id,
        int companyId,
        string folio,
        string insuranceClaimNumber,
        string insuranceCompany,
        string tractorEconomicNumber,
        string operatorName,
        string incidentType,
        string severity,
        DateTime incidentDateUtc,
        string locationDescription)
    {
        Id = id;
        CompanyId = companyId;
        Folio = folio;
        InsuranceClaimNumber = insuranceClaimNumber;
        InsuranceCompany = insuranceCompany;
        TractorEconomicNumber = tractorEconomicNumber;
        OperatorName = operatorName;
        IncidentType = incidentType;
        Severity = severity;
        IncidentDateUtc = incidentDateUtc;
        LocationDescription = locationDescription;
    }
}

public class SecurityEscortMission : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string Folio { get; set; } = string.Empty; 
    public int? AssignmentOrderId { get; set; }
    public string OrderFolio { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;

    public string TractorEconomicNumber { get; set; } = string.Empty;
    public string TrailerEconomicNumber { get; set; } = string.Empty;
    public string OperatorName { get; set; } = string.Empty;

    public string EscortType { get; set; } = "CUSTODIA_SATELITAL_DEDICADA"; 
    public string SecurityVendorName { get; set; } = "C2 Central de Monitoreo Vortex";
    public string EscortVehiclePlates { get; set; } = string.Empty;
    public string LeadOfficerName { get; set; } = string.Empty;
    public string LeadOfficerPhone { get; set; } = string.Empty;

    public string RouteOrigin { get; set; } = string.Empty;
    public string RouteDestination { get; set; } = string.Empty;
    public string HighRiskCorridorName { get; set; } = string.Empty; 
    public string Status { get; set; } = "PROGRAMADA"; 

    public DateTime ScheduledStartUtc { get; set; }
    public DateTime? ActualStartUtc { get; set; }
    public DateTime? CompletedAtUtc { get; set; }
    public int CheckpointsReportedCount { get; set; } = 0;
    public string Notes { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public SecurityEscortMission() { }

    public SecurityEscortMission(
        int id,
        int companyId,
        string folio,
        string orderFolio,
        string customerName,
        string tractorEconomicNumber,
        string escortType,
        string highRiskCorridorName,
        DateTime scheduledStartUtc)
    {
        Id = id;
        CompanyId = companyId;
        Folio = folio;
        OrderFolio = orderFolio;
        CustomerName = customerName;
        TractorEconomicNumber = tractorEconomicNumber;
        EscortType = escortType;
        HighRiskCorridorName = highRiskCorridorName;
        ScheduledStartUtc = scheduledStartUtc;
    }
}

public class RemoteEngineCutProtocol : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string Folio { get; set; } = string.Empty; 
    public int UnitId { get; set; }
    public string TractorEconomicNumber { get; set; } = string.Empty;

    public string TriggerReason { get; set; } = "SOS_PANICO_OPERADOR"; 
    public string RequestedBy { get; set; } = string.Empty;
    public string AuthorizedBy { get; set; } = string.Empty;
    public string ExecutionType { get; set; } = "SEGURO_DESACELERACION_GRADUAL"; 

    public double CurrentSpeedKmHAtExecution { get; set; }
    public double LatitudeAtExecution { get; set; }
    public double LongitudeAtExecution { get; set; }
    public string LocationDescriptionAtExecution { get; set; } = string.Empty;

    public string Status { get; set; } = "SOLICITADO"; 
    public DateTime? ExecutedAtUtc { get; set; }
    public DateTime? RestoredAtUtc { get; set; }
    public string? RestoredBy { get; set; }
    public string Notes { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public RemoteEngineCutProtocol() { }

    public RemoteEngineCutProtocol(
        int id,
        int companyId,
        string folio,
        int unitId,
        string tractorEconomicNumber,
        string triggerReason,
        string requestedBy,
        string executionType,
        double currentSpeedKmH)
    {
        Id = id;
        CompanyId = companyId;
        Folio = folio;
        UnitId = unitId;
        TractorEconomicNumber = tractorEconomicNumber;
        TriggerReason = triggerReason;
        RequestedBy = requestedBy;
        ExecutionType = executionType;
        CurrentSpeedKmHAtExecution = currentSpeedKmH;
    }
}
