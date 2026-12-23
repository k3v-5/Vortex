using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public class WorkOrder : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; private set; }
    public string Folio { get; private set; } = string.Empty;
    public string OrderType { get; private set; } = "PREVENTIVO"; 
    public string Status { get; private set; } = "ABIERTA"; 

    public int UnitId { get; private set; }
    public string UnitEconomicNumber { get; private set; } = string.Empty;
    public int WorkshopId { get; private set; }
    public string WorkshopName { get; private set; } = string.Empty;
    public int Mileage { get; private set; }
    public string? FailureReported { get; private set; }
    public string? Comments { get; private set; }

    public WorkOrderCosts Costs { get; private set; } = null!;
    public WorkOrderSchedule Schedule { get; private set; } = null!;

    private readonly List<WorkOrderTask> _tasks = new();
    public IReadOnlyCollection<WorkOrderTask> Tasks => _tasks.AsReadOnly();

    private readonly List<WorkOrderPart> _parts = new();
    public IReadOnlyCollection<WorkOrderPart> Parts => _parts.AsReadOnly();

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    private WorkOrder() { }

    public WorkOrder(
        int companyId,
        string folio,
        string orderType,
        int unitId,
        string unitEconomicNumber,
        int workshopId,
        string workshopName,
        int mileage,
        string? failureReported,
        string? comments,
        string currentUser)
    {
        CompanyId = companyId;
        Folio = folio;
        OrderType = orderType;
        Status = "ABIERTA";
        UnitId = unitId;
        UnitEconomicNumber = unitEconomicNumber;
        WorkshopId = workshopId;
        WorkshopName = workshopName;
        Mileage = mileage;
        FailureReported = failureReported;
        Comments = comments;
        CreatedBy = currentUser;
        CreatedAtUtc = DateTime.UtcNow;

        Costs = new WorkOrderCosts(Id, 0m, 0m, 0m);
        Schedule = new WorkOrderSchedule(Id, DateTime.UtcNow, DateTime.UtcNow.AddDays(2));
    }

    public void UpdateStatus(string newStatus, string user)
    {
        Status = newStatus;
        UpdatedAtUtc = DateTime.UtcNow;
        UpdatedBy = user;
    }

    public void SetCosts(decimal laborCost, decimal partsCost, decimal estimatedCost)
    {
        Costs = new WorkOrderCosts(Id, laborCost, partsCost, estimatedCost);
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void SetSchedule(DateTime scheduledDate, DateTime? promisedDate, DateTime? closedDate = null)
    {
        Schedule = new WorkOrderSchedule(Id, scheduledDate, promisedDate, closedDate);
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void AddTask(int taskId, string taskName, int? mechanicId, string? mechanicName, decimal estimatedHours)
    {
        var task = new WorkOrderTask(Id, taskId, taskName, mechanicId, mechanicName, estimatedHours);
        _tasks.Add(task);
        RecalculateCosts();
    }

    public void AddPart(string partCode, string description, decimal quantity, decimal unitPrice)
    {
        var part = new WorkOrderPart(Id, partCode, description, quantity, unitPrice);
        _parts.Add(part);
        RecalculateCosts();
    }

    public void Authorize(string managerUser)
    {
        Costs.Authorize(managerUser);
        Status = "EN_PROCESO";
        UpdatedAtUtc = DateTime.UtcNow;
        UpdatedBy = managerUser;
    }

    private void RecalculateCosts()
    {
        var partsTotal = _parts.Sum(p => p.TotalCost);
        var laborTotal = _tasks.Sum(t => t.EstimatedHours * 350m); 
        Costs = new WorkOrderCosts(Id, laborTotal, partsTotal, laborTotal + partsTotal);
    }
}

public class WorkOrderCosts
{
    public int WorkOrderId { get; private set; }
    public decimal LaborCost { get; private set; }
    public decimal PartsCost { get; private set; }
    public decimal EstimatedCost { get; private set; }
    public decimal TotalCost => LaborCost + PartsCost;
    public bool RequiresApproval { get; private set; }
    public bool IsApproved { get; private set; }
    public string? ApprovedBy { get; private set; }
    public DateTime? ApprovedAtUtc { get; private set; }

    private WorkOrderCosts() { }

    public WorkOrderCosts(int workOrderId, decimal laborCost, decimal partsCost, decimal estimatedCost)
    {
        WorkOrderId = workOrderId;
        LaborCost = laborCost;
        PartsCost = partsCost;
        EstimatedCost = estimatedCost;
    }

    public void SetRequiresApproval(bool required)
    {
        RequiresApproval = required;
    }

    public void Authorize(string approver)
    {
        IsApproved = true;
        ApprovedBy = approver;
        ApprovedAtUtc = DateTime.UtcNow;
    }
}

public class WorkOrderSchedule
{
    public int WorkOrderId { get; private set; }
    public DateTime ScheduledDate { get; private set; }
    public DateTime? PromisedDate { get; private set; }
    public DateTime? ClosedDate { get; private set; }

    private WorkOrderSchedule() { }

    public WorkOrderSchedule(int workOrderId, DateTime scheduledDate, DateTime? promisedDate, DateTime? closedDate = null)
    {
        WorkOrderId = workOrderId;
        ScheduledDate = scheduledDate;
        PromisedDate = promisedDate;
        ClosedDate = closedDate;
    }
}

public class WorkOrderTask : Entity<int>
{
    public int WorkOrderId { get; private set; }
    public int TaskId { get; private set; }
    public string TaskName { get; private set; } = string.Empty;
    public int? MechanicId { get; private set; }
    public string? MechanicName { get; private set; }
    public decimal EstimatedHours { get; private set; }
    public decimal ActualHours { get; private set; }
    public string Status { get; private set; } = "PENDIENTE"; 

    private WorkOrderTask() { }

    public WorkOrderTask(int workOrderId, int taskId, string taskName, int? mechanicId, string? mechanicName, decimal estimatedHours)
    {
        WorkOrderId = workOrderId;
        TaskId = taskId;
        TaskName = taskName;
        MechanicId = mechanicId;
        MechanicName = mechanicName;
        EstimatedHours = estimatedHours;
        Status = "PENDIENTE";
    }

    public void Complete(decimal actualHours)
    {
        ActualHours = actualHours;
        Status = "COMPLETADA";
    }
}

public class WorkOrderPart : Entity<int>
{
    public int WorkOrderId { get; private set; }
    public string PartCode { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public decimal Quantity { get; private set; }
    public decimal UnitPrice { get; private set; }
    public decimal TotalCost => Quantity * UnitPrice;

    private WorkOrderPart() { }

    public WorkOrderPart(int workOrderId, string partCode, string description, decimal quantity, decimal unitPrice)
    {
        WorkOrderId = workOrderId;
        PartCode = partCode;
        Description = description;
        Quantity = quantity;
        UnitPrice = unitPrice;
    }
}
