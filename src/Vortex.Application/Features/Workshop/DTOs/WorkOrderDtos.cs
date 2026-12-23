namespace Vortex.Application.Features.Workshop.DTOs;

public record WorkOrderSummaryDto
{
    public int Id { get; init; }
    public int CompanyId { get; init; }
    public string Folio { get; init; } = string.Empty;
    public string OrderType { get; init; } = string.Empty;
    public string Status { get; init; } = string.Empty;
    public int UnitId { get; init; }
    public string UnitEconomicNumber { get; init; } = string.Empty;
    public int WorkshopId { get; init; }
    public string WorkshopName { get; init; } = string.Empty;
    public int Mileage { get; init; }
    public decimal TotalCost { get; init; }
    public bool RequiresApproval { get; init; }
    public bool IsApproved { get; init; }
    public DateTime ScheduledDate { get; init; }
    public DateTime? PromisedDate { get; init; }
}

public record WorkOrderDetailsDto
{
    public int Id { get; init; }
    public int CompanyId { get; init; }
    public string Folio { get; init; } = string.Empty;
    public string OrderType { get; init; } = string.Empty;
    public string Status { get; init; } = string.Empty;
    public int UnitId { get; init; }
    public string UnitEconomicNumber { get; init; } = string.Empty;
    public int WorkshopId { get; init; }
    public string WorkshopName { get; init; } = string.Empty;
    public int Mileage { get; init; }
    public string? FailureReported { get; init; }
    public string? Comments { get; init; }

    public decimal LaborCost { get; init; }
    public decimal PartsCost { get; init; }
    public decimal EstimatedCost { get; init; }
    public decimal TotalCost { get; init; }
    public bool RequiresApproval { get; init; }
    public bool IsApproved { get; init; }
    public string? ApprovedBy { get; init; }
    public DateTime? ApprovedAtUtc { get; init; }

    public DateTime ScheduledDate { get; init; }
    public DateTime? PromisedDate { get; init; }
    public DateTime? ClosedDate { get; init; }

    public IReadOnlyList<WorkOrderTaskDto> Tasks { get; init; } = Array.Empty<WorkOrderTaskDto>();
    public IReadOnlyList<WorkOrderPartDto> Parts { get; init; } = Array.Empty<WorkOrderPartDto>();

    public DateTime CreatedAtUtc { get; init; }
    public string CreatedBy { get; init; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; init; }
    public string? UpdatedBy { get; init; }
}

public record WorkOrderTaskDto
{
    public int Id { get; init; }
    public int TaskId { get; init; }
    public string TaskName { get; init; } = string.Empty;
    public int? MechanicId { get; init; }
    public string? MechanicName { get; init; }
    public decimal EstimatedHours { get; init; }
    public decimal ActualHours { get; init; }
    public string Status { get; init; } = string.Empty;
}

public record WorkOrderPartDto
{
    public int Id { get; init; }
    public string PartCode { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public decimal Quantity { get; init; }
    public decimal UnitPrice { get; init; }
    public decimal TotalCost { get; init; }
}

public record CreateWorkOrderRequest
{
    public int CompanyId { get; init; }
    public required string Folio { get; init; }
    public string OrderType { get; init; } = "PREVENTIVO";
    public int UnitId { get; init; }
    public required string UnitEconomicNumber { get; init; }
    public int WorkshopId { get; init; }
    public required string WorkshopName { get; init; }
    public int Mileage { get; init; }
    public string? FailureReported { get; init; }
    public string? Comments { get; init; }
    public DateTime? ScheduledDate { get; init; }
    public DateTime? PromisedDate { get; init; }
}

public record UpdateWorkOrderStatusRequest
{
    public required string NewStatus { get; init; }
    public string? Reason { get; init; }
}

public record AddWorkOrderTaskRequest
{
    public int TaskId { get; init; }
    public required string TaskName { get; init; }
    public int? MechanicId { get; init; }
    public string? MechanicName { get; init; }
    public decimal EstimatedHours { get; init; }
}

public record AddWorkOrderPartRequest
{
    public required string PartCode { get; init; }
    public required string Description { get; init; }
    public decimal Quantity { get; init; }
    public decimal UnitPrice { get; init; }
}
