using System;
using System.Collections.Generic;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public enum MealServiceType
{
    Desayuno = 1,
    Comida = 2,
    Cena = 3,
    BoxLunchRuta = 4,
    ColacionNocturna = 5
}

public enum VoucherStatus
{
    Emitido = 1,
    Canjeado = 2,
    Expirado = 3,
    Cancelado = 4
}

public enum CateringSettlementStatus
{
    Borrador = 1,
    Conciliado = 2,
    Aprobado = 3,
    FacturadoCFDI = 4,
    Dispersado = 5,
    EnDisputa = 6
}

public class IndustrialDiningFacility : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id { get => base.Id; set => base.Id = value; }
    public int CompanyId { get; set; }
    public string FacilityCode { get; set; } = string.Empty;
    public string FacilityName { get; set; } = string.Empty;
    public string OperatingYardLocation { get; set; } = string.Empty;
    public int SeatingCapacity { get; set; }
    public bool IsActive { get; set; } = true;

    public int CateringVendorId { get; set; }
    public string CateringVendorName { get; set; } = string.Empty;
    public string CateringVendorRfc { get; set; } = string.Empty;

    public string ContactPhone { get; set; } = string.Empty;
    public string Notes { get; set; } = string.Empty;

    public virtual ICollection<MealServiceShift> Shifts { get; set; } = new List<MealServiceShift>();
    public virtual ICollection<MealConsumptionRecord> Consumptions { get; set; } = new List<MealConsumptionRecord>();

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class MealServiceShift : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id { get => base.Id; set => base.Id = value; }
    public int CompanyId { get; set; }
    public int DiningFacilityId { get; set; }
    public virtual IndustrialDiningFacility DiningFacility { get; set; } = null!;

    public string ShiftName { get; set; } = string.Empty;
    public MealServiceType ServiceType { get; set; }
    public TimeSpan StartTime { get; set; }
    public TimeSpan EndTime { get; set; }

    public decimal FullMealPriceToCompany { get; set; }
    public decimal StandardEmployeeCostShare { get; set; }
    public decimal StandardCompanySubsidyAmount { get; set; }
    public bool IsActive { get; set; } = true;
    public string Notes { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class EmployeeMealVoucher : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id { get => base.Id; set => base.Id = value; }
    public int CompanyId { get; set; }
    public string VoucherFolio { get; set; } = string.Empty;
    public int EmployeeId { get; set; }
    public string EmployeeNumber { get; set; } = string.Empty;
    public string EmployeeFullName { get; set; } = string.Empty;
    public string JobPosition { get; set; } = string.Empty;
    public bool IsLongHaulDriver { get; set; }

    public int DiningFacilityId { get; set; }
    public MealServiceType ServiceType { get; set; }
    public DateTime ValidDateUtc { get; set; }
    public VoucherStatus Status { get; set; } = VoucherStatus.Emitido;

    public string QrSecurityToken { get; set; } = string.Empty;
    public string? RfidBadgeTag { get; set; }

    public decimal AgreedMealPrice { get; set; }
    public decimal CompanySubsidyAmount { get; set; }
    public decimal EmployeePayrollDeductionAmount { get; set; }

    public DateTime? RedeemedAtUtc { get; set; }
    public string? RedeemedAtFacilityName { get; set; }
    public string Notes { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class MealConsumptionRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id { get => base.Id; set => base.Id = value; }
    public int CompanyId { get; set; }
    public string ConsumptionFolio { get; set; } = string.Empty;

    public int DiningFacilityId { get; set; }
    public virtual IndustrialDiningFacility DiningFacility { get; set; } = null!;

    public int? MealVoucherId { get; set; }
    public int EmployeeId { get; set; }
    public string EmployeeNumber { get; set; } = string.Empty;
    public string EmployeeFullName { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;

    public DateTime ConsumptionDateUtc { get; set; }
    public MealServiceType ServiceType { get; set; }
    public string MenuDescription { get; set; } = string.Empty;

    public decimal TotalMealCost { get; set; }
    public decimal SubsidizedAmountByCompany { get; set; }
    public decimal ChargedAmountToEmployee { get; set; }
    public bool IsExemptFromSbcIntegration { get; set; } 

    public bool IsDeductedFromPayroll { get; set; }
    public string? PayrollPeriodReference { get; set; }
    public bool IsFraudSuspect { get; set; }
    public string? FraudAlertReason { get; set; }

    public string Notes { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class CateringVendorSettlement : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id { get => base.Id; set => base.Id = value; }
    public int CompanyId { get; set; }
    public string SettlementFolio { get; set; } = string.Empty;

    public int DiningFacilityId { get; set; }
    public int CateringVendorId { get; set; }
    public string CateringVendorName { get; set; } = string.Empty;

    public int FiscalYear { get; set; }
    public int FiscalMonth { get; set; }

    public int TotalMealsRecordedByFacility { get; set; }
    public int TotalMealsInvoicedByVendor { get; set; }
    public int DiscrepancyMealsCount { get; set; }

    public decimal FacilityTotalAmount { get; set; }
    public decimal VendorInvoicedAmount { get; set; }
    public decimal DiscrepancyAmount { get; set; }
    public decimal FinalApprovedPaymentAmount { get; set; }

    public CateringSettlementStatus Status { get; set; } = CateringSettlementStatus.Borrador;
    public string? VendorInvoiceUuid { get; set; }
    public string? BankDisbursementReference { get; set; }
    public string Notes { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
