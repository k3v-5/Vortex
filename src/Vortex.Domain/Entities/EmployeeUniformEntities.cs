using System;
using System.Collections.Generic;

namespace Vortex.Domain.Entities;

public enum UniformItemCategory
{
    Camisa,
    Pantalon,
    Calzado,
    ChalecoReflejante,
    ChamarraTermica,
    CascoProteccion,
    LentesSeguridad,
    GuantesCarnaza,
    TaponesAuditivos,
    Impermeable
}

public enum UniformIssuanceType
{
    PeriodicaProgramada,
    IngresoNuevo,
    ReposicionDesgaste,
    ReposicionExtraordinariaDano,
    ReposicionPerdidaExtravio
}

public enum UniformOrderStatus
{
    Borrador,
    Entregado,
    Cancelado
}

public enum UniformItemStatus
{
    Entregado,
    Devuelto,
    Extraviado,
    CobradoNomina
}

public enum UniformReturnReason
{
    BajaLaboralFiniquito,
    RenovacionCiclo,
    CambioTalla,
    BajaPorIncapacidad
}

public enum UniformSecurityDisposition
{
    DestruccionInsignias,
    LavadoYReutilizacion,
    BajaTotalDesecho
}

public class UniformPpeItemCatalog
{
    public int Id { get; set; }
    public string ItemCode { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public UniformItemCategory Category { get; set; }
    public string StandardNorm { get; set; } = string.Empty; 
    public decimal UnitCost { get; set; }
    public int ReplacementCycleMonths { get; set; } = 6;
    public bool IsMandatoryReturnOnSeparation { get; set; } = true; 
    public int StockQuantity { get; set; }
    public int ReorderPoint { get; set; } = 10;
    public string YardLocation { get; set; } = "Patio Central";
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
    public int CompanyId { get; set; }
}

public class EmployeeUniformProfile
{
    public int Id { get; set; }
    public int EmployeeId { get; set; }
    public string EmployeeNumber { get; set; } = string.Empty;
    public string EmployeeName { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty; 
    public string ShirtSize { get; set; } = "M"; 
    public string PantsSize { get; set; } = "32"; 
    public string ShoeSize { get; set; } = "27.0"; 
    public string ReflectiveVestSize { get; set; } = "G";
    public string JacketSize { get; set; } = "G";
    public DateTime? LastIssuanceDate { get; set; }
    public DateTime? NextScheduledIssuanceDate { get; set; }
    public string? Remarks { get; set; }
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
    public int CompanyId { get; set; }
}

public class UniformIssuanceOrder
{
    public int Id { get; set; }
    public string Folio { get; set; } = string.Empty;
    public int EmployeeId { get; set; }
    public string EmployeeNumber { get; set; } = string.Empty;
    public string EmployeeName { get; set; } = string.Empty;
    public DateTime IssuanceDate { get; set; } = DateTime.UtcNow;
    public UniformIssuanceType IssuanceType { get; set; } = UniformIssuanceType.PeriodicaProgramada;
    public string DeliveryYard { get; set; } = "Patio Central";
    public UniformOrderStatus Status { get; set; } = UniformOrderStatus.Entregado;
    public int TotalPieces { get; set; }
    public decimal TotalValue { get; set; }
    public string EmployeeSignatureAcuse { get; set; } = string.Empty; 
    public string DeliveredByUserId { get; set; } = string.Empty;
    public string? Remarks { get; set; }

    public ICollection<UniformIssuanceItem> Items { get; set; } = new List<UniformIssuanceItem>();

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
    public int CompanyId { get; set; }
}

public class UniformIssuanceItem
{
    public int Id { get; set; }
    public int IssuanceOrderId { get; set; }
    public UniformIssuanceOrder? IssuanceOrder { get; set; }
    public int UniformPpeItemId { get; set; }
    public string ItemCode { get; set; } = string.Empty;
    public string ItemName { get; set; } = string.Empty;
    public UniformItemCategory Category { get; set; }
    public string StandardNorm { get; set; } = string.Empty;
    public string Size { get; set; } = string.Empty;
    public int Quantity { get; set; } = 1;
    public decimal UnitCost { get; set; }
    public decimal TotalCost { get; set; }
    public string? SerialOrLotNumber { get; set; }
    public DateTime LifecycleExpiryDate { get; set; } 
    public bool IsReturned { get; set; } = false;
    public UniformItemStatus Status { get; set; } = UniformItemStatus.Entregado;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
    public int CompanyId { get; set; }
}

public class UniformReturnRecord
{
    public int Id { get; set; }
    public string Folio { get; set; } = string.Empty;
    public int EmployeeId { get; set; }
    public string EmployeeNumber { get; set; } = string.Empty;
    public string EmployeeName { get; set; } = string.Empty;
    public DateTime ReturnDate { get; set; } = DateTime.UtcNow;
    public UniformReturnReason Reason { get; set; } = UniformReturnReason.BajaLaboralFiniquito;
    public int TotalItemsExpected { get; set; }
    public int TotalItemsReturned { get; set; }
    public int TotalItemsMissingOrDamaged { get; set; }
    public decimal PenaltyDeductionAmount { get; set; } 
    public bool IsPayrollDeductionAuthorized { get; set; } = false;
    public string InspectorUserId { get; set; } = string.Empty;
    public UniformSecurityDisposition SecurityDisposition { get; set; } = UniformSecurityDisposition.DestruccionInsignias;
    public string? Remarks { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
    public int CompanyId { get; set; }
}
