using System;
using System.Collections.Generic;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public enum TripSettlementStatus
{
    Borrador = 1,
    EnRevision = 2,
    PendienteAutorizacion = 3,
    Autorizada = 4,
    Dispersada = 5,
    Cancelada = 6
}

public enum PartnerSettlementStatus
{
    Borrador = 1,
    EnAuditoria = 2,
    Autorizada = 3,
    PagadaCxP = 4,
    Cancelada = 5
}

public enum SettlementExpenseCategory
{
    ExcesoCombustible = 1,
    FaltanteMercancia = 2,
    DanoUnidadOEquipo = 3,
    AnticipoViaticosAmortizacion = 4,
    PrestamoPersonalDescuento = 5,
    GastoRutaNoComprobado = 6,
    ManiobraNoAutorizada = 7,
    CuotaSindical = 8
}

public enum PerformanceBonusType
{
    RendimientoDiesel = 1,
    PuntualidadEntrega = 2,
    CeroSiniestrosSeguridad = 3,
    DisponibilidadRuta = 4,
    BonoCuidadoTracto = 5
}

public class TripSettlementMaster : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id { get => base.Id; set => base.Id = value; }
    public int CompanyId { get; set; }
    public string Folio { get; set; } = string.Empty; 
    public int EmployeeId { get; set; }
    public string EmployeeNumber { get; set; } = string.Empty;
    public string EmployeeFullName { get; set; } = string.Empty;
    public string VehiclePlate { get; set; } = string.Empty;
    public string VehicleEconomicNumber { get; set; } = string.Empty;
    public int AssignmentOrderId { get; set; }
    public string AssignmentOrderFolio { get; set; } = string.Empty;
    public DateTime SettlementDateUtc { get; set; } = DateTime.UtcNow;
    public DateTime TripStartDateUtc { get; set; }
    public DateTime TripEndDateUtc { get; set; }

    public decimal LoadedDistanceKm { get; set; }
    public decimal EmptyDistanceKm { get; set; }
    public decimal TotalDistanceKm { get; set; }

    public decimal GrossFreightBilledAmount { get; set; }
    public decimal CommissionPercentage { get; set; }
    public decimal CommissionAmount { get; set; }
    public decimal EmptyKmEarningsAmount { get; set; }
    public decimal TotalBonusesAmount { get; set; }
    public decimal TotalPerceptionsAmount { get; set; }

    public decimal TotalAdvancesDeductedAmount { get; set; }
    public decimal TotalExpensesDeductedAmount { get; set; }
    public decimal FuelExcessDeductionAmount { get; set; }
    public decimal TotalDeductionsAmount { get; set; }

    public decimal NetPayableAmount { get; set; }
    public TripSettlementStatus Status { get; set; } = TripSettlementStatus.Borrador;

    public bool RequiresDualAuthorization { get; set; }
    public string FirstAuthorizerName { get; set; } = string.Empty;
    public string SecondAuthorizerName { get; set; } = string.Empty;
    public DateTime? AuthorizedAtUtc { get; set; }
    public string DigitalSealSha256 { get; set; } = string.Empty;
    public string Observations { get; set; } = string.Empty;

    public virtual ICollection<TripSettlementExpenseDetail> Expenses { get; set; } = new List<TripSettlementExpenseDetail>();
    public virtual ICollection<TripSettlementBonusItem> Bonuses { get; set; } = new List<TripSettlementBonusItem>();
    public virtual ICollection<TripSettlementAuditModification> AuditModifications { get; set; } = new List<TripSettlementAuditModification>();

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }

    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class TripSettlementExpenseDetail : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id { get => base.Id; set => base.Id = value; }
    public int CompanyId { get; set; }
    public int TripSettlementMasterId { get; set; }
    public virtual TripSettlementMaster? TripSettlementMaster { get; set; }

    public SettlementExpenseCategory Category { get; set; } = SettlementExpenseCategory.AnticipoViaticosAmortizacion;
    public string Description { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string ReferenceDocument { get; set; } = string.Empty; 
    public bool IsDeductibleFromPayroll { get; set; } = true;
    public string Justification { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }

    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class TripSettlementBonusItem : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id { get => base.Id; set => base.Id = value; }
    public int CompanyId { get; set; }
    public int TripSettlementMasterId { get; set; }
    public virtual TripSettlementMaster? TripSettlementMaster { get; set; }

    public PerformanceBonusType BonusType { get; set; } = PerformanceBonusType.RendimientoDiesel;
    public string Description { get; set; } = string.Empty;
    public decimal CalculatedKpiValue { get; set; } 
    public decimal TargetKpiValue { get; set; } 
    public decimal BonusAmount { get; set; }
    public bool IsApproved { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }

    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class TripSettlementAuditModification : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id { get => base.Id; set => base.Id = value; }
    public int CompanyId { get; set; }
    public int TripSettlementMasterId { get; set; }
    public virtual TripSettlementMaster? TripSettlementMaster { get; set; }

    public string ReasonForChange { get; set; } = string.Empty;
    public decimal PreviousNetPayable { get; set; }
    public decimal NewNetPayable { get; set; }
    public string RequestedByUsername { get; set; } = string.Empty;
    public string ApprovedByDirectorName { get; set; } = string.Empty;
    public DateTime? ApprovedAtUtc { get; set; }
    public bool IsApproved { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }

    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class PartnerSettlementMaster : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id { get => base.Id; set => base.Id = value; }
    public int CompanyId { get; set; }
    public string Folio { get; set; } = string.Empty; 
    public int PartnerVendorId { get; set; }
    public string PartnerRfc { get; set; } = string.Empty;
    public string PartnerTradeName { get; set; } = string.Empty;
    public string AssignedTractorPlate { get; set; } = string.Empty;
    public DateTime SettlementDateUtc { get; set; } = DateTime.UtcNow;
    public DateTime PeriodStartDateUtc { get; set; }
    public DateTime PeriodEndDateUtc { get; set; }

    public decimal GrossFreightAmount { get; set; }
    public decimal ManagementFeePercentage { get; set; }
    public decimal ManagementFeeAmount { get; set; } 
    public decimal TaxRetainedIvaAmount { get; set; } 
    public decimal TaxRetainedIsrAmount { get; set; } 
    public decimal SubtotalPartnerEarnings { get; set; } 

    public decimal TotalFuelDeductionsAmount { get; set; }
    public decimal TotalTollsDeductionsAmount { get; set; }
    public decimal TotalInsuranceAndMaintenanceDeductions { get; set; }
    public decimal TotalPartnerDeductionsAmount { get; set; }

    public decimal NetPayableToPartner { get; set; }
    public PartnerSettlementStatus Status { get; set; } = PartnerSettlementStatus.Borrador;

    public string FirstAuthorizerName { get; set; } = string.Empty;
    public string SecondAuthorizerName { get; set; } = string.Empty;
    public DateTime? AuthorizedAtUtc { get; set; }
    public string DigitalSealSha256 { get; set; } = string.Empty;
    public string Observations { get; set; } = string.Empty;

    public virtual ICollection<PartnerSettlementTripDetail> TripItems { get; set; } = new List<PartnerSettlementTripDetail>();
    public virtual ICollection<PartnerSettlementExpenseDetail> PartnerExpenses { get; set; } = new List<PartnerSettlementExpenseDetail>();

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }

    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class PartnerSettlementTripDetail : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id { get => base.Id; set => base.Id = value; }
    public int CompanyId { get; set; }
    public int PartnerSettlementMasterId { get; set; }
    public virtual PartnerSettlementMaster? PartnerSettlementMaster { get; set; }

    public int AssignmentOrderId { get; set; }
    public string AssignmentOrderFolio { get; set; } = string.Empty;
    public string RouteOrigin { get; set; } = string.Empty;
    public string RouteDestination { get; set; } = string.Empty;
    public decimal DistanceKm { get; set; }
    public decimal FreightBilledAmount { get; set; }
    public decimal ManagementFeeAmount { get; set; }
    public decimal NetTripCredit { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }

    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class PartnerSettlementExpenseDetail : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id { get => base.Id; set => base.Id = value; }
    public int CompanyId { get; set; }
    public int PartnerSettlementMasterId { get; set; }
    public virtual PartnerSettlementMaster? PartnerSettlementMaster { get; set; }

    public string ConceptCode { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string ReferenceInvoiceFolio { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }

    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
