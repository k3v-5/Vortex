namespace Vortex.Application.Features.AssignmentOrders.DTOs;

public record AssignmentOrderSummaryDto
{
    public int Id { get; init; }
    public int CompanyId { get; init; }
    public string Serie { get; init; } = string.Empty;
    public string Folio { get; init; } = string.Empty;
    public string Status { get; init; } = string.Empty;
    public string TripType { get; init; } = string.Empty;
    public string? Origin { get; init; }
    public string? Destination { get; init; }
    public int? UnitId { get; init; }
    public string? UnitEconomicNumber { get; init; }
    public int? DriverId { get; init; }
    public string? DriverFullName { get; init; }
    public DateTime? ScheduledDepartureUtc { get; init; }
    public DateTime? ScheduledArrivalUtc { get; init; }
}

public record AssignmentOrderDetailsDto
{
    public int Id { get; init; }
    public int CompanyId { get; init; }
    public string Serie { get; init; } = string.Empty;
    public string Folio { get; init; } = string.Empty;
    public string Status { get; init; } = string.Empty;
    public string TripType { get; init; } = string.Empty;
    public string? Origin { get; init; }
    public string? Destination { get; init; }

    public int? UnitId { get; init; }
    public string? UnitEconomicNumber { get; init; }
    public int? DriverId { get; init; }
    public string? DriverFullName { get; init; }
    public string? Trailer1Number { get; init; }
    public string? Trailer2Number { get; init; }

    public DateTime? ScheduledDepartureUtc { get; init; }
    public DateTime? ScheduledArrivalUtc { get; init; }
    public DateTime? ActualDepartureUtc { get; init; }
    public DateTime? ActualArrivalUtc { get; init; }

    public string? CartaPorteFolio { get; init; }
    public string? CartaPorteStatus { get; init; }
    public string? EvidencesStatus { get; init; }

    public DateTime CreatedAtUtc { get; init; }
    public string CreatedBy { get; init; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; init; }
    public string? UpdatedBy { get; init; }
}

public record CreateAssignmentOrderRequest
{
    public int CompanyId { get; init; }
    public string Serie { get; init; } = "OA";
    public required string Folio { get; init; }
    public string TripType { get; init; } = "SENCILLO";
    public string? Origin { get; init; }
    public string? Destination { get; init; }

    public int? UnitId { get; init; }
    public int? DriverId { get; init; }
    public string? Trailer1Number { get; init; }
    public string? Trailer2Number { get; init; }

    public DateTime? ScheduledDepartureUtc { get; init; }
    public DateTime? ScheduledArrivalUtc { get; init; }

    public string? CartaPorteFolio { get; init; }
}

public record UpdateAssignmentOrderStatusRequest
{
    public required string NewStatus { get; init; }
    public string? Reason { get; init; }
}
