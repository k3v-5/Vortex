using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public class CanonicalGpsPosition : IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int? ModemId { get; set; }
    public string DeviceImei { get; set; } = string.Empty;
    public decimal Latitude { get; set; }
    public decimal Longitude { get; set; }
    public decimal? Speed { get; set; }
    public decimal? Heading { get; set; }
    public DateTime FixDateTimeUtc { get; set; }
    public decimal? OdometerKm { get; set; }
    public decimal? EngineHours { get; set; }
    public decimal? FuelLevelLiters { get; set; }
    public decimal? BatteryVoltage { get; set; }
    public int? GsmSignalStrength { get; set; }
    public bool PanicButtonPressed { get; set; }
    public string? AddressDescription { get; set; }
    public bool IsValidPosition { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class CanonicalDeviceModem : IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string Imei { get; set; } = string.Empty;
    public string? SerialNumber { get; set; }
    public string? Brand { get; set; }
    public string? Model { get; set; }
    public string? PhoneNumber { get; set; }
    public string? SimCardChipId { get; set; }
    public string FunctionalStatus { get; set; } = "ACTIVE";
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class CanonicalGpsDevice : IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string DeviceCode { get; set; } = string.Empty;
    public string DeviceName { get; set; } = string.Empty;
    public string? DeviceModel { get; set; }
    public string? ServerIp { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class CanonicalDeviceCommand : IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string Imei { get; set; } = string.Empty;
    public string CommandText { get; set; } = string.Empty;
    public int? StatusId { get; set; }
    public string? Comments { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class CanonicalMobileAsset : IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string EconomicNumber { get; set; } = string.Empty;
    public string? PlateNumber { get; set; }
    public string? Brand { get; set; }
    public string? Model { get; set; }
    public string AssetType { get; set; } = "TRACTOR";
    public string StatusMobile { get; set; } = "ACTIVE";
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class CanonicalWsClient : IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string ClientCode { get; set; } = string.Empty;
    public string BusinessName { get; set; } = string.Empty;
    public string TaxId { get; set; } = string.Empty;
    public string? Email { get; set; }
    public int StatusId { get; set; } = 1;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class CanonicalJournalEntry : IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int FiscalYear { get; set; }
    public int FiscalMonth { get; set; }
    public string PolicyNumber { get; set; } = string.Empty;
    public DateTime PolicyDateUtc { get; set; }
    public string Concept { get; set; } = string.Empty;
    public decimal TotalDebits { get; set; }
    public decimal TotalCredits { get; set; }
    public int StatusId { get; set; } = 1;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class CanonicalJournalEntryLine : IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int JournalEntryId { get; set; }
    public int AccountId { get; set; }
    public int LineNumber { get; set; }
    public decimal DebitAmount { get; set; }
    public decimal CreditAmount { get; set; }
    public string? Description { get; set; }
    public string? ReferenceNumber { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class CanonicalGeneralLedgerAccount : IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string AccountCode { get; set; } = string.Empty;
    public string AccountName { get; set; } = string.Empty;
    public int? ParentAccountId { get; set; }
    public int AccountLevel { get; set; } = 1;
    public string? SatAccountCode { get; set; }
    public bool IsPostable { get; set; } = true;
    public int StatusId { get; set; } = 1;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class CanonicalExchangeRate : IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int CurrencyId { get; set; }
    public DateTime RateDate { get; set; }
    public decimal BuyRate { get; set; }
    public decimal SellRate { get; set; }
    public int StatusId { get; set; } = 1;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class CanonicalInternalTicket : IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int? ProjectId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int? AssignedUserId { get; set; }
    public int PriorityId { get; set; } = 1;
    public int StatusId { get; set; } = 1;
    public DateTime? DueDateUtc { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class CanonicalTicketPriority : IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string PriorityCode { get; set; } = string.Empty;
    public string PriorityName { get; set; } = string.Empty;
    public int? SlaHours { get; set; }
    public string? ColorHex { get; set; }
    public int StatusId { get; set; } = 1;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class CanonicalTicketProject : IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string ProjectCode { get; set; } = string.Empty;
    public string ProjectName { get; set; } = string.Empty;
    public DateTime? StartDateUtc { get; set; }
    public DateTime? EndDateUtc { get; set; }
    public int StatusId { get; set; } = 1;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
