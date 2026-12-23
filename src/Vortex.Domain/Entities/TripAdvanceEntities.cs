using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public class TripAdvanceRequest : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public string AdvanceFolio { get; set; } = string.Empty; 
    public int AssignmentOrderId { get; set; } 
    public string AssignmentOrderFolio { get; set; } = string.Empty;
    public int OperatorEmployeeId { get; set; } 
    public string OperatorName { get; set; } = string.Empty;
    public string UnitEconomicNumber { get; set; } = string.Empty;
    public string RouteName { get; set; } = string.Empty;

    public DateTime RequestDateUtc { get; set; } = DateTime.UtcNow;
    public string Currency { get; set; } = "MXN"; 
    public decimal ExchangeRate { get; set; } = 1.0m;

    public decimal TollCashAmount { get; set; } 
    public decimal EmergencyFuelAmount { get; set; } 
    public decimal MealsAndLodgingAmount { get; set; } 
    public decimal MinorManeuversAmount { get; set; } 
    public decimal MechanicalTireRepairAmount { get; set; } 
    public decimal CityTransitPermitsAmount { get; set; } 

    public decimal TotalRequestedAmount { get; set; }
    public decimal TotalAuthorizedAmount { get; set; }
    public decimal TotalDisbursedAmount { get; set; }
    public decimal TotalVouchedAmount { get; set; }
    public decimal BalanceDifferenceAmount { get; set; } 

    public string Status { get; set; } = "SOLICITADO"; 

    public bool RequiresDualAuthorization { get; set; }
    public string? FirstAuthorizedBy { get; set; }
    public DateTime? FirstAuthorizedAtUtc { get; set; }
    public string? SecondAuthorizedBy { get; set; }
    public DateTime? SecondAuthorizedAtUtc { get; set; }
    public string? RejectionReason { get; set; }
    public string? Observations { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class TripAdvancePresetRate : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public string PresetCode { get; set; } = string.Empty; 
    public string RouteOrigin { get; set; } = string.Empty;
    public string RouteDestination { get; set; } = string.Empty;
    public string VehicleConfiguration { get; set; } = "T3S2"; 
    public bool IsLoadedTrip { get; set; } = true; 

    public decimal SuggestedTollsCash { get; set; }
    public decimal SuggestedEmergencyFuel { get; set; }
    public decimal SuggestedMealsAndLodging { get; set; }
    public decimal SuggestedManeuversAndScale { get; set; }
    public decimal SuggestedMiscellaneous { get; set; }
    public decimal TotalSuggestedAmount { get; set; }

    public string Status { get; set; } = "ACTIVO"; 
    public string? Notes { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class ElectronicDisbursementRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public int TripAdvanceRequestId { get; set; }
    public string DisbursementFolio { get; set; } = string.Empty; 
    public string DisbursementMethod { get; set; } = "TARJETA_VIATICOS"; 
    public string ProviderOrBankName { get; set; } = "EDENRED"; 
    public string RecipientClabeOrCard { get; set; } = string.Empty; 
    public decimal DisbursedAmount { get; set; }
    public string Currency { get; set; } = "MXN";
    public string? TransactionTrackingFolio { get; set; } 
    public DateTime DisbursedAtUtc { get; set; } = DateTime.UtcNow;
    public string DisbursedBy { get; set; } = "TESORERIA";
    public string DisbursementStatus { get; set; } = "APLICADO_EXITOSO"; 

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class TripExpenseVoucherExpense : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public int TripAdvanceRequestId { get; set; }
    public string ExpenseCategory { get; set; } = "ALIMENTOS"; 

    public bool IsFiscalCfdi { get; set; } = true; 
    public string? CfdiUuid { get; set; } 
    public string? VendorRfc { get; set; }
    public string? VendorBusinessName { get; set; }
    public string? InvoiceFolio { get; set; }
    public DateTime ExpenseDateUtc { get; set; } = DateTime.UtcNow;

    public decimal SubtotalAmount { get; set; }
    public decimal VatAmount { get; set; }
    public decimal IepsAmount { get; set; }
    public decimal RetentionAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public string Currency { get; set; } = "MXN";
    public decimal ExchangeRate { get; set; } = 1.0m;

    public bool IsDeductible { get; set; } = true;
    public string? NonDeductibleReason { get; set; }
    public bool IsFacilidadesAdministrativasRmf { get; set; } = false; 

    public string? AttachmentFileName { get; set; }
    public string? AttachmentContentType { get; set; }
    public string? AttachmentUrl { get; set; }
    public string? Notes { get; set; }

    public string ReviewStatus { get; set; } = "PENDIENTE_REVISION"; 
    public string? ReviewedBy { get; set; }
    public DateTime? ReviewedAtUtc { get; set; }
    public string? ObjectionReason { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class AdvanceLiquidationBalance : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public int TripAdvanceRequestId { get; set; }
    public int AssignmentOrderId { get; set; }
    public int OperatorEmployeeId { get; set; }
    public string OperatorName { get; set; } = string.Empty;

    public decimal DisbursedAdvanceTotal { get; set; }
    public decimal FiscalVouchedTotal { get; set; }
    public decimal NonFiscalVouchedTotal { get; set; }
    public decimal TotalVouchedAmount { get; set; }

    public decimal NetBalanceDifference { get; set; }
    public string BalanceResolutionType { get; set; } = "SQUARE_BALANCED"; 
    public string SettlementAction { get; set; } = "SALDADO_EXACTO"; 

    public DateTime? SettledAtUtc { get; set; }
    public string? SettledBy { get; set; }
    public string Status { get; set; } = "CONCILIADO_CERRADO"; 
    public string? SettlementNotes { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
