using System;
using System.Collections.Generic;

namespace Vortex.Domain.Entities;

public enum ToolEquipmentCategoryType
{
    HerramientasTallerMecanico = 1,
    AccesoriosCabinaNOM068 = 2,
    TelefoniaCelularYSim = 3,
    EquipoComputoYScanners = 4,
    SeguridadVialYHazmat = 5
}

public enum ToolItemStatus
{
    Disponible = 1,
    Asignado = 2,
    EnReparacion = 3,
    Extraviado = 4,
    BajaDefinitiva = 5
}

public enum AssignmentType
{
    Colaborador = 1,
    Unidad = 2,
    MixtoColaboradorYUnidad = 3
}

public enum AssignmentStatus
{
    Vigente = 1,
    Devuelto = 2,
    Reasignado = 3,
    ConFaltantes = 4,
    Cancelado = 5
}

public enum ItemCondition
{
    Nuevo = 1,
    Bueno = 2,
    Regular = 3,
    Danado = 4,
    Inservible = 5
}

public enum AuditResultStatus
{
    Conforme = 1,
    ConObservaciones = 2,
    NoConformeFaltantes = 3
}

public class ToolEquipmentCategory
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public ToolEquipmentCategoryType CategoryType { get; set; } = ToolEquipmentCategoryType.HerramientasTallerMecanico;
    public bool RequiresSerialNumber { get; set; } = true;
    public bool RequiresNom068Inspection { get; set; }
    public int InspectionFrequencyDays { get; set; } = 30;
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public ICollection<ToolEquipmentItem> Items { get; set; } = new List<ToolEquipmentItem>();
}

public class ToolEquipmentItem
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int CategoryId { get; set; }
    public ToolEquipmentCategory? Category { get; set; }

    public string ItemCode { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? SerialNumber { get; set; }
    public string? Brand { get; set; }
    public string? Model { get; set; }
    public string? Description { get; set; }

    public string? ImeiNumber { get; set; }
    public string? SimCardNumber { get; set; }
    public string? PhoneNumber { get; set; }
    public string? MacAddress { get; set; }

    public decimal CommercialValue { get; set; }
    public decimal ReplacementCost { get; set; }
    public ToolItemStatus Status { get; set; } = ToolItemStatus.Disponible;
    public ItemCondition CurrentCondition { get; set; } = ItemCondition.Bueno;

    public int? WarehouseId { get; set; }
    public string? WarehouseLocation { get; set; }
    public DateTime? PurchaseDate { get; set; }
    public DateTime? WarrantyExpirationDate { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public ICollection<ToolEquipmentAssignmentItem> AssignmentItems { get; set; } = new List<ToolEquipmentAssignmentItem>();
}

public class ToolEquipmentAssignment
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string Folio { get; set; } = string.Empty; 
    public AssignmentType AssignmentType { get; set; } = AssignmentType.Colaborador;

    public int? EmployeeId { get; set; }
    public string? EmployeeFullName { get; set; }
    public string? EmployeePosition { get; set; }

    public int? UnitId { get; set; }
    public string? UnitPlateOrEco { get; set; }

    public DateTime AssignmentDate { get; set; } = DateTime.UtcNow;
    public DateTime? ExpectedReturnDate { get; set; }
    public DateTime? ActualReturnDate { get; set; }

    public AssignmentStatus Status { get; set; } = AssignmentStatus.Vigente;
    public string? Notes { get; set; }

    public string? DigitalSignatureHash { get; set; } 
    public string? ResponsibleSignerName { get; set; }
    public DateTime? SignedAtUtc { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public ICollection<ToolEquipmentAssignmentItem> Details { get; set; } = new List<ToolEquipmentAssignmentItem>();
    public ICollection<CustodyTransferHistory> TransferHistory { get; set; } = new List<CustodyTransferHistory>();
}

public class ToolEquipmentAssignmentItem
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int AssignmentId { get; set; }
    public ToolEquipmentAssignment? Assignment { get; set; }

    public int ToolEquipmentItemId { get; set; }
    public ToolEquipmentItem? ToolEquipmentItem { get; set; }

    public decimal QuantityAssigned { get; set; } = 1m;
    public decimal QuantityReturned { get; set; }
    public decimal UnitCost { get; set; }

    public ItemCondition ConditionAtDelivery { get; set; } = ItemCondition.Bueno;
    public ItemCondition? ConditionAtReturn { get; set; }

    public bool IsChargeableToEmployee { get; set; }
    public decimal PenaltyChargeAmount { get; set; }
    public string? ChargePayrollNotes { get; set; }

    public string? Observations { get; set; }
    public string Status { get; set; } = "ASIGNADO"; 

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class CustodyTransferHistory
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int AssignmentId { get; set; }
    public ToolEquipmentAssignment? Assignment { get; set; }

    public int? PreviousEmployeeId { get; set; }
    public string? PreviousEmployeeName { get; set; }
    public int? NewEmployeeId { get; set; }
    public string? NewEmployeeName { get; set; }

    public int? UnitId { get; set; }
    public string? UnitEco { get; set; }

    public DateTime TransferDate { get; set; } = DateTime.UtcNow;
    public string Reason { get; set; } = string.Empty;
    public string? AuthorizedBy { get; set; }
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class VehicleAccessoryAuditRecord
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int UnitId { get; set; }
    public string UnitEco { get; set; } = string.Empty;

    public int? OperatorEmployeeId { get; set; }
    public string? OperatorFullName { get; set; }

    public int InspectorEmployeeId { get; set; }
    public string InspectorFullName { get; set; } = string.Empty;

    public DateTime AuditDate { get; set; } = DateTime.UtcNow;

    public bool HasExtinguisherValid { get; set; }
    public DateTime? ExtinguisherExpirationDate { get; set; }
    public bool HasReflectiveTriangles { get; set; }
    public int ReflectiveTrianglesCount { get; set; } = 3;
    public bool HasJumperCables { get; set; }
    public bool HasHydraulicJack { get; set; }
    public bool HasSatellitePadlockGps { get; set; }
    public bool HasHazmatSpillKit { get; set; }

    public int MissingItemsCount { get; set; }
    public decimal TotalMissingCost { get; set; }
    public decimal CalculatedPayrollDeduction { get; set; }

    public AuditResultStatus ResultStatus { get; set; } = AuditResultStatus.Conforme;
    public string? CorrectiveActionNotes { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
