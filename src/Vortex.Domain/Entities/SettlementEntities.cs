using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public class TripSettlement : Entity<int>, IAuditableEntity
{
    public int CompanyId { get; set; }
    public string Folio { get; set; } = string.Empty; 
    public int AssignmentOrderId { get; set; }
    public string AssignmentOrderFolio { get; set; } = string.Empty;
    public int OperatorId { get; set; }
    public string OperatorName { get; set; } = string.Empty;
    public int UnitId { get; set; }
    public string UnitEconomicNumber { get; set; } = string.Empty;
    public DateTime SettlementDateUtc { get; set; } = DateTime.UtcNow;
    public string Status { get; set; } = "BORRADOR"; 

    public decimal InitialOdometerKm { get; set; }
    public decimal FinalOdometerKm { get; set; }
    public decimal TotalKmTraveled => FinalOdometerKm >= InitialOdometerKm ? FinalOdometerKm - InitialOdometerKm : 0m;
    public string RouteDescription { get; set; } = string.Empty;

    public decimal BaseFreightAmount { get; set; }     
    public decimal TotalBonusesAmount { get; set; }     
    public decimal TotalExpensesAmount { get; set; }    
    public decimal TotalAdvancesAmount { get; set; }    
    public decimal FuelDeductionAmount { get; set; }    
    public decimal OtherDeductionsAmount { get; set; }  
    public decimal NetAmountToPay { get; set; }         

    public string? BankDepositReference { get; set; }
    public DateTime? PaidAtUtc { get; set; }
    public string? PaidBy { get; set; }
    public string? Comments { get; set; }

    public TripSettlementFuelSummary? FuelSummary { get; set; }

    public List<TripSettlementExpense> Expenses { get; set; } = new();
    public List<TripSettlementAdvance> Advances { get; set; } = new();

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public TripSettlement() { }

    public TripSettlement(
        int id,
        int companyId,
        string folio,
        int assignmentOrderId,
        string assignmentOrderFolio,
        int operatorId,
        string operatorName,
        int unitId,
        string unitEconomicNumber,
        decimal initialOdometerKm,
        decimal finalOdometerKm,
        string routeDescription = "")
    {
        Id = id;
        CompanyId = companyId;
        Folio = folio;
        AssignmentOrderId = assignmentOrderId;
        AssignmentOrderFolio = assignmentOrderFolio;
        OperatorId = operatorId;
        OperatorName = operatorName;
        UnitId = unitId;
        UnitEconomicNumber = unitEconomicNumber;
        InitialOdometerKm = initialOdometerKm;
        FinalOdometerKm = finalOdometerKm;
        RouteDescription = routeDescription;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public void RecalculateTotals()
    {
        TotalExpensesAmount = Expenses.Where(e => e.IsAuthorized).Sum(e => e.Amount);
        TotalAdvancesAmount = Advances.Sum(a => a.Amount);
        FuelDeductionAmount = FuelSummary?.FuelDeductionAmount ?? 0m;

        NetAmountToPay = (BaseFreightAmount + TotalBonusesAmount + TotalExpensesAmount)
                       - (TotalAdvancesAmount + FuelDeductionAmount + OtherDeductionsAmount);
    }
}

public class TripSettlementFuelSummary
{
    public int Id { get; set; }
    public int TripSettlementId { get; set; }

    public decimal TotalLitersLoaded { get; set; }
    public decimal TotalFuelCost { get; set; }
    public decimal ExpectedLiters { get; set; }
    public decimal LitersVariance => TotalLitersLoaded - ExpectedLiters;

    public decimal ActualEfficiencyKmPerLiter { get; set; }
    public decimal TargetEfficiencyKmPerLiter { get; set; }
    public decimal EfficiencyVariancePercent => TargetEfficiencyKmPerLiter > 0
        ? ((ActualEfficiencyKmPerLiter - TargetEfficiencyKmPerLiter) / TargetEfficiencyKmPerLiter) * 100m
        : 0m;

    public decimal FuelDeductionAmount { get; set; }
    public decimal FuelBonusAmount { get; set; }
    public string AuditStatus { get; set; } = "CONFORME"; 
}

public class TripSettlementExpense
{
    public int Id { get; set; }
    public int TripSettlementId { get; set; }

    public string ExpenseType { get; set; } = "CASETA_PEAJE"; 
    public decimal Amount { get; set; }
    public string? VoucherOrTicketNumber { get; set; }
    public string? ElectronicTagOrUuid { get; set; } 
    public bool HasElectronicInvoice { get; set; }
    public bool IsAuthorized { get; set; } = true;
    public string? AuthorizedBy { get; set; }
    public string? Notes { get; set; }
}

public class TripSettlementAdvance
{
    public int Id { get; set; }
    public int TripSettlementId { get; set; }

    public DateTime AdvanceDateUtc { get; set; } = DateTime.UtcNow;
    public decimal Amount { get; set; }
    public string PaymentMethod { get; set; } = "TRANSFERENCIA"; 
    public string ReferenceNumber { get; set; } = string.Empty;
    public string AuthorizedBy { get; set; } = "SISTEMA";
    public string? Comments { get; set; }
}

public class FuelLoad : Entity<int>, IAuditableEntity
{
    public int CompanyId { get; set; }
    public string Folio { get; set; } = string.Empty; 
    public int? AssignmentOrderId { get; set; }
    public int UnitId { get; set; }
    public string UnitEconomicNumber { get; set; } = string.Empty;
    public int OperatorId { get; set; }
    public string OperatorName { get; set; } = string.Empty;
    public DateTime LoadDateUtc { get; set; } = DateTime.UtcNow;

    public string FuelType { get; set; } = "DIESEL_UBA"; 
    public string SourceType { get; set; } = "AUTOCONSUMO_PATIO"; 
    public string StationName { get; set; } = "Patio Central Monterrey";
    public string StationCity { get; set; } = "Monterrey, N.L.";

    public decimal OdometerKm { get; set; }
    public decimal Liters { get; set; }
    public decimal PricePerLiter { get; set; }
    public decimal SubtotalAmount => Math.Round(Liters * PricePerLiter, 2);
    public decimal TaxAmount => Math.Round(SubtotalAmount * 0.16m, 2);
    public decimal TotalAmount => SubtotalAmount + TaxAmount;

    public string? TicketOrInvoiceUuid { get; set; } 
    public decimal? CalculatedEfficiencyKmPerLiter { get; set; }
    public string Status { get; set; } = "REGISTRADA"; 

    public SettlementFuelVoucher? Voucher { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public FuelLoad() { }

    public FuelLoad(
        int id,
        int companyId,
        string folio,
        int unitId,
        string unitEconomicNumber,
        int operatorId,
        string operatorName,
        decimal odometerKm,
        decimal liters,
        decimal pricePerLiter,
        string sourceType = "AUTOCONSUMO_PATIO",
        string stationName = "Patio Central Monterrey")
    {
        Id = id;
        CompanyId = companyId;
        Folio = folio;
        UnitId = unitId;
        UnitEconomicNumber = unitEconomicNumber;
        OperatorId = operatorId;
        OperatorName = operatorName;
        OdometerKm = odometerKm;
        Liters = liters;
        PricePerLiter = pricePerLiter;
        SourceType = sourceType;
        StationName = stationName;
        CreatedAtUtc = DateTime.UtcNow;
    }
}

public class SettlementFuelVoucher
{
    public int Id { get; set; }
    public int FuelLoadId { get; set; }
    public string VoucherNumber { get; set; } = string.Empty;
    public decimal AuthorizedLiters { get; set; }
    public decimal MaxAmountAuthorized { get; set; }
    public DateTime ExpirationDateUtc { get; set; }
    public bool IsRedeemed { get; set; } = true;
    public DateTime? RedeemedAtUtc { get; set; }
    public string AuthorizedBy { get; set; } = "SISTEMA";
}
