using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public class BorderCrossingTransfer : Entity<int>, IAuditableEntity
{
    public int CompanyId { get; set; }
    public string Folio { get; set; } = string.Empty; 
    public int? AssignmentOrderId { get; set; } 
    public string OrderFolio { get; set; } = string.Empty;

    public string MovementType { get; set; } = "EXPORTACION"; 
    public string Status { get; set; } = "PROGRAMADO"; 
    public DateTime MovementDateUtc { get; set; } = DateTime.UtcNow;

    public int? TractorUnitId { get; set; }
    public string TractorEconomicNumber { get; set; } = string.Empty;
    public int? TrailerId { get; set; }
    public string TrailerEconomicNumber { get; set; } = string.Empty;
    public int? OperatorId { get; set; }
    public string OperatorName { get; set; } = string.Empty;

    public bool IsInHouseTractor { get; set; } = true;
    public int? TransferVendorId { get; set; }
    public string TransferVendorName { get; set; } = string.Empty;

    public string OriginLocation { get; set; } = string.Empty; 
    public string DestinationLocation { get; set; } = string.Empty; 
    public string BorderPortName { get; set; } = "PUENTE_COMERCIO_MUNDIAL_LAREDO"; 
    public string CustomsBrokerName { get; set; } = string.Empty; 
    public string EntryNumberOrPedimento { get; set; } = string.Empty; 
    public double DistanceKm { get; set; } = 35.0;

    public decimal CrossingCost { get; set; } = 150.0m;
    public string Currency { get; set; } = "USD"; 
    public decimal ExchangeRate { get; set; } = 18.50m;
    public decimal CrossingCostMxn => Currency == "USD" ? CrossingCost * ExchangeRate : CrossingCost;

    public bool IsDryRun { get; set; } = false;
    public string? DryRunReason { get; set; }
    public decimal DryRunChargeAmount { get; set; } = 0.0m;

    public DateTime? ConfirmedAtUtc { get; set; }
    public DateTime? DepartureFromYardAtUtc { get; set; }
    public DateTime? ArrivalAtCustomsAtUtc { get; set; }
    public DateTime? CompletedAtUtc { get; set; }

    public string Notes { get; set; } = string.Empty;

    public List<BorderCrossingSegment> Segments { get; set; } = new();

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public BorderCrossingTransfer() { }

    public BorderCrossingTransfer(
        int id,
        int companyId,
        string folio,
        string movementType,
        string originLocation,
        string destinationLocation,
        string borderPortName,
        decimal crossingCost,
        string currency = "USD",
        decimal exchangeRate = 18.50m,
        string tractorEconomicNumber = "",
        string trailerEconomicNumber = "",
        string operatorName = "",
        bool isInHouseTractor = true)
    {
        Id = id;
        CompanyId = companyId;
        Folio = folio;
        MovementType = movementType;
        OriginLocation = originLocation;
        DestinationLocation = destinationLocation;
        BorderPortName = borderPortName;
        CrossingCost = crossingCost;
        Currency = currency;
        ExchangeRate = exchangeRate;
        TractorEconomicNumber = tractorEconomicNumber;
        TrailerEconomicNumber = trailerEconomicNumber;
        OperatorName = operatorName;
        IsInHouseTractor = isInHouseTractor;
        MovementDateUtc = DateTime.UtcNow;
        CreatedAtUtc = DateTime.UtcNow;
    }
}

public class BorderCrossingSegment : Entity<int>, IAuditableEntity
{
    public int BorderCrossingTransferId { get; set; }
    public BorderCrossingTransfer Transfer { get; set; } = null!;

    public int SequenceNumber { get; set; } = 1;
    public string SegmentName { get; set; } = string.Empty; 
    public string Status { get; set; } = "PENDIENTE"; 
    public DateTime? StartedAtUtc { get; set; }
    public DateTime? CompletedAtUtc { get; set; }
    public double DistanceKm { get; set; } = 10.0;
    public string Notes { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public BorderCrossingSegment() { }

    public BorderCrossingSegment(
        int id,
        int transferId,
        int sequenceNumber,
        string segmentName,
        double distanceKm = 10.0)
    {
        Id = id;
        BorderCrossingTransferId = transferId;
        SequenceNumber = sequenceNumber;
        SegmentName = segmentName;
        DistanceKm = distanceKm;
        CreatedAtUtc = DateTime.UtcNow;
    }
}

public class TripProfitabilityRecord : Entity<int>, IAuditableEntity
{
    public int CompanyId { get; set; }
    public int AssignmentOrderId { get; set; }
    public string OrderFolio { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
    public string RouteName { get; set; } = string.Empty;
    public DateTime CompletionDateUtc { get; set; } = DateTime.UtcNow;

    public double TotalDistanceKm { get; set; }

    public decimal FreightRevenueMxn { get; set; }
    public decimal AccessorialRevenueMxn { get; set; } 
    public decimal TotalRevenueMxn => FreightRevenueMxn + AccessorialRevenueMxn;

    public decimal FuelCostMxn { get; set; }
    public decimal TollsCostMxn { get; set; }
    public decimal OperatorWagesMxn { get; set; }
    public decimal BorderTransferCostMxn { get; set; }
    public decimal OtherDirectCostsMxn { get; set; }
    public decimal TotalDirectCostsMxn => FuelCostMxn + TollsCostMxn + OperatorWagesMxn + BorderTransferCostMxn + OtherDirectCostsMxn;

    public decimal GrossProfitMxn => TotalRevenueMxn - TotalDirectCostsMxn;
    public double ProfitMarginPercent => TotalRevenueMxn > 0 ? (double)(GrossProfitMxn / TotalRevenueMxn) * 100.0 : 0.0;
    public decimal RevenuePerKm => TotalDistanceKm > 0 ? TotalRevenueMxn / (decimal)TotalDistanceKm : 0.0m;
    public decimal CostPerKm => TotalDistanceKm > 0 ? TotalDirectCostsMxn / (decimal)TotalDistanceKm : 0.0m;
    public decimal MarginPerKm => TotalDistanceKm > 0 ? GrossProfitMxn / (decimal)TotalDistanceKm : 0.0m;

    public string ProfitabilityEvaluation { get; set; } = "RENTABLE"; 

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public TripProfitabilityRecord() { }

    public TripProfitabilityRecord(
        int id,
        int companyId,
        int assignmentOrderId,
        string orderFolio,
        string customerName,
        string routeName,
        double totalDistanceKm,
        decimal freightRevenueMxn,
        decimal fuelCostMxn,
        decimal tollsCostMxn,
        decimal operatorWagesMxn,
        decimal borderTransferCostMxn = 0.0m)
    {
        Id = id;
        CompanyId = companyId;
        AssignmentOrderId = assignmentOrderId;
        OrderFolio = orderFolio;
        CustomerName = customerName;
        RouteName = routeName;
        TotalDistanceKm = totalDistanceKm;
        FreightRevenueMxn = freightRevenueMxn;
        FuelCostMxn = fuelCostMxn;
        TollsCostMxn = tollsCostMxn;
        OperatorWagesMxn = operatorWagesMxn;
        BorderTransferCostMxn = borderTransferCostMxn;
        CompletionDateUtc = DateTime.UtcNow;
        CreatedAtUtc = DateTime.UtcNow;

        decimal profit = (freightRevenueMxn) - (fuelCostMxn + tollsCostMxn + operatorWagesMxn + borderTransferCostMxn);
        double margin = freightRevenueMxn > 0 ? (double)(profit / freightRevenueMxn) * 100.0 : 0.0;

        ProfitabilityEvaluation = margin >= 25.0 ? "ALTAMENTE_RENTABLE"
            : margin >= 15.0 ? "RENTABLE"
            : margin >= 5.0 ? "MARGEN_BAJO"
            : "DEFICITARIO";
    }
}
