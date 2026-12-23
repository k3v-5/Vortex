using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public class AssignmentOrder : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; private set; }
    public string Serie { get; private set; } = "OA";
    public string Folio { get; private set; } = string.Empty;
    public string Status { get; private set; } = "PROGRAMADO"; 
    public string TripType { get; private set; } = "SENCILLO";   
    public string? Origin { get; private set; }
    public string? Destination { get; private set; }

    public AssignmentOrderResources? Resources { get; private set; }
    public AssignmentOrderSchedule? Schedule { get; private set; }
    public AssignmentOrderTracking? Tracking { get; private set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    private AssignmentOrder() { }

    public AssignmentOrder(int companyId, string serie, string folio, string tripType, string? origin, string? destination)
        : this(0, companyId, serie, folio, tripType, origin, destination)
    {
    }

    public AssignmentOrder(int id, int companyId, string serie, string folio, string tripType, string? origin, string? destination)
    {
        Id = id;
        CompanyId = companyId;
        Serie = serie;
        Folio = folio;
        TripType = tripType;
        Origin = origin;
        Destination = destination;
    }

    public void AssignResources(int unitId, int primaryDriverId, string? trailer1Number = null, string? trailer2Number = null)
    {
        Resources = new AssignmentOrderResources(Id, unitId, primaryDriverId, trailer1Number, trailer2Number);
    }

    public void SetSchedule(DateTime scheduledDeparture, DateTime scheduledArrival, DateTime? actualDeparture = null, DateTime? actualArrival = null)
    {
        Schedule = new AssignmentOrderSchedule(Id, scheduledDeparture, scheduledArrival, actualDeparture, actualArrival);
    }

    public void SetTracking(string cartaPorteFolio, string cartaPorteStatus, string evidencesStatus)
    {
        Tracking = new AssignmentOrderTracking(Id, cartaPorteFolio, cartaPorteStatus, evidencesStatus);
    }

    public void UpdateStatus(string newStatus, string user)
    {
        Status = newStatus;
        UpdatedAtUtc = DateTime.UtcNow;
        UpdatedBy = user;
    }
}

public class AssignmentOrderResources
{
    public int AssignmentOrderId { get; private set; }
    public int UnitId { get; private set; }
    public int PrimaryDriverId { get; private set; }
    public string? Trailer1Number { get; private set; }
    public string? Trailer2Number { get; private set; }

    private AssignmentOrderResources() { }

    public AssignmentOrderResources(int assignmentOrderId, int unitId, int primaryDriverId, string? trailer1Number, string? trailer2Number)
    {
        AssignmentOrderId = assignmentOrderId;
        UnitId = unitId;
        PrimaryDriverId = primaryDriverId;
        Trailer1Number = trailer1Number;
        Trailer2Number = trailer2Number;
    }
}

public class AssignmentOrderSchedule
{
    public int AssignmentOrderId { get; private set; }
    public DateTime ScheduledDeparture { get; private set; }
    public DateTime ScheduledArrival { get; private set; }
    public DateTime? ActualDeparture { get; private set; }
    public DateTime? ActualArrival { get; private set; }

    private AssignmentOrderSchedule() { }

    public AssignmentOrderSchedule(int assignmentOrderId, DateTime scheduledDeparture, DateTime scheduledArrival, DateTime? actualDeparture, DateTime? actualArrival)
    {
        AssignmentOrderId = assignmentOrderId;
        ScheduledDeparture = scheduledDeparture;
        ScheduledArrival = scheduledArrival;
        ActualDeparture = actualDeparture;
        ActualArrival = actualArrival;
    }
}

public class AssignmentOrderTracking
{
    public int AssignmentOrderId { get; private set; }
    public string CartaPorteFolio { get; private set; } = string.Empty;
    public string CartaPorteStatus { get; private set; } = "PENDIENTE";
    public string EvidencesStatus { get; private set; } = "SIN_EVIDENCIAS";

    private AssignmentOrderTracking() { }

    public AssignmentOrderTracking(int assignmentOrderId, string cartaPorteFolio, string cartaPorteStatus, string evidencesStatus)
    {
        AssignmentOrderId = assignmentOrderId;
        CartaPorteFolio = cartaPorteFolio;
        CartaPorteStatus = cartaPorteStatus;
        EvidencesStatus = evidencesStatus;
    }
}
