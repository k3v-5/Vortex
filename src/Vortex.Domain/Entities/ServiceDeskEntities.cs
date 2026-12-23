using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities
{
        [Table("ServiceDeskTickets", Schema = "ServiceDesk")]
    public class ServiceDeskTicket : Entity<int>, IAuditableEntity, ISoftDeletable
    {
        public new int Id
        {
            get => base.Id;
            set => base.Id = value;
        }

        public int CompanyId { get; set; }

        [Required]
        [MaxLength(30)]
        public string TicketFolio { get; set; } = string.Empty; 

        [Required]
        [MaxLength(150)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [MaxLength(4000)]
        public string Description { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string TicketType { get; set; } = "Incidente"; 

        [Required]
        [MaxLength(30)]
        public string Priority { get; set; } = "Media"; 

        [Required]
        [MaxLength(30)]
        public string Status { get; set; } = "Nuevo"; 

        [Required]
        [MaxLength(100)]
        public string RequesterUserName { get; set; } = string.Empty;

        [MaxLength(100)]
        public string RequesterEmail { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string RequesterDepartment { get; set; } = string.Empty;

        [MaxLength(150)]
        public string RequesterWorkstationOrDevice { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string SystemModuleCategory { get; set; } = "General"; 

        [MaxLength(100)]
        public string? AssignedEngineerUserName { get; set; }

        public DateTime? AssignedAtUtc { get; set; }

        [MaxLength(100)]
        public string? AssignedByUserName { get; set; }

        public DateTime ReportedAtUtc { get; set; } = DateTime.UtcNow;

        public DateTime? WorkStartedAtUtc { get; set; }

        public DateTime? WorkFinishedAtUtc { get; set; }

        public DateTime? ResolvedAtUtc { get; set; }

        public DateTime? ClosedAtUtc { get; set; }

        [MaxLength(100)]
        public string? ClosedByUserName { get; set; }

        public int SlaCommittedHours { get; set; } = 24;

        public DateTime SlaDueAtUtc { get; set; }

        public bool IsSlaBreached { get; set; }

        public bool IsCriticalSystemHalt { get; set; }

        public decimal EstimatedLaborHours { get; set; }

        public decimal ActualLaborHours { get; set; }

        [MaxLength(4000)]
        public string? ResolutionNotes { get; set; }

        [MaxLength(2000)]
        public string? RootCauseAnalysis { get; set; }

        public int UserRatingScore { get; set; } 

        [MaxLength(1000)]
        public string? UserFeedbackComments { get; set; }

        [MaxLength(128)]
        public string? DigitalClosingSealSha256 { get; set; }

        public int ParentTicketId { get; set; }

        public int ReworkCount { get; set; }

        [MaxLength(1000)]
        public string? ReworkReason { get; set; }

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
        public string CreatedBy { get; set; } = "SYSTEM";
        public DateTime? UpdatedAtUtc { get; set; }
        public string? UpdatedBy { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAtUtc { get; set; }
        public string? DeletedBy { get; set; }

        public virtual ICollection<ServiceDeskTask> Tasks { get; set; } = new List<ServiceDeskTask>();
        public virtual ICollection<ServiceDeskAttachment> Attachments { get; set; } = new List<ServiceDeskAttachment>();
    }

        [Table("ServiceDeskTasks", Schema = "ServiceDesk")]
    public class ServiceDeskTask : Entity<int>, IAuditableEntity, ISoftDeletable
    {
        public new int Id
        {
            get => base.Id;
            set => base.Id = value;
        }

        public int TicketId { get; set; }

        [Required]
        [MaxLength(30)]
        public string TaskFolio { get; set; } = string.Empty; 

        [Required]
        [MaxLength(150)]
        public string Title { get; set; } = string.Empty;

        [MaxLength(2000)]
        public string? Description { get; set; }

        [Required]
        [MaxLength(30)]
        public string KanbanColumn { get; set; } = "Backlog"; 

        [Required]
        [MaxLength(30)]
        public string Priority { get; set; } = "Media";

        [Required]
        [MaxLength(100)]
        public string AssignedToUserName { get; set; } = string.Empty;

        public decimal EstimatedHours { get; set; } = 1.0m;

        public decimal ActualHours { get; set; } = 0.0m;

        public DateTime? DueDateUtc { get; set; }

        public DateTime? CompletedDateUtc { get; set; }

        public bool IsCompleted { get; set; }

        public int OrderIndex { get; set; }

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
        public string CreatedBy { get; set; } = "SYSTEM";
        public DateTime? UpdatedAtUtc { get; set; }
        public string? UpdatedBy { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAtUtc { get; set; }
        public string? DeletedBy { get; set; }

        [ForeignKey("TicketId")]
        public virtual ServiceDeskTicket? Ticket { get; set; }
    }

        [Table("ServiceDeskAttachments", Schema = "ServiceDesk")]
    public class ServiceDeskAttachment : Entity<int>, IAuditableEntity, ISoftDeletable
    {
        public new int Id
        {
            get => base.Id;
            set => base.Id = value;
        }

        public int TicketId { get; set; }

        [Required]
        [MaxLength(255)]
        public string FileName { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string AttachmentType { get; set; } = "Screenshot"; 

        [Required]
        [MaxLength(500)]
        public string StorageUri { get; set; } = string.Empty;

        public long FileSizeBytes { get; set; }

        [MaxLength(100)]
        public string ContentType { get; set; } = "image/png";

        [MaxLength(64)]
        public string FileHashSha256 { get; set; } = string.Empty;

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
        public string CreatedBy { get; set; } = "SYSTEM";
        public DateTime? UpdatedAtUtc { get; set; }
        public string? UpdatedBy { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAtUtc { get; set; }
        public string? DeletedBy { get; set; }

        [ForeignKey("TicketId")]
        public virtual ServiceDeskTicket? Ticket { get; set; }
    }

        [Table("ServiceDeskKnowledgeArticles", Schema = "ServiceDesk")]
    public class ServiceDeskKnowledgeArticle : Entity<int>, IAuditableEntity, ISoftDeletable
    {
        public new int Id
        {
            get => base.Id;
            set => base.Id = value;
        }

        public int CompanyId { get; set; }

        [Required]
        [MaxLength(30)]
        public string ArticleCode { get; set; } = string.Empty; 

        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string SystemModuleCategory { get; set; } = "General";

        [Required]
        [MaxLength(4000)]
        public string ContentMarkdown { get; set; } = string.Empty;

        [MaxLength(500)]
        public string SearchKeywords { get; set; } = string.Empty;

        public int HelpfulVotesCount { get; set; }

        public int TotalViewsCount { get; set; }

        public bool IsPublicForUsers { get; set; } = true;

        [Required]
        [MaxLength(20)]
        public string Status { get; set; } = "Publicado"; 

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
        public string CreatedBy { get; set; } = "SYSTEM";
        public DateTime? UpdatedAtUtc { get; set; }
        public string? UpdatedBy { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAtUtc { get; set; }
        public string? DeletedBy { get; set; }
    }

        [Table("ServiceDeskModuleClassifications", Schema = "ServiceDesk")]
    public class ServiceDeskModuleClassification : Entity<int>, IAuditableEntity, ISoftDeletable
    {
        public new int Id
        {
            get => base.Id;
            set => base.Id = value;
        }

        public int CompanyId { get; set; }

        [Required]
        [MaxLength(30)]
        public string ModuleCode { get; set; } = string.Empty; 

        [Required]
        [MaxLength(100)]
        public string ModuleName { get; set; } = string.Empty;

        [MaxLength(250)]
        public string Description { get; set; } = string.Empty;

        [MaxLength(100)]
        public string DefaultAssignedLeadEngineer { get; set; } = string.Empty;

        public int DefaultSlaHoursCritical { get; set; } = 4;

        public int DefaultSlaHoursStandard { get; set; } = 24;

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
        public string CreatedBy { get; set; } = "SYSTEM";
        public DateTime? UpdatedAtUtc { get; set; }
        public string? UpdatedBy { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAtUtc { get; set; }
        public string? DeletedBy { get; set; }
    }

        [Table("ServiceDeskPreventiveTasks", Schema = "ServiceDesk")]
    public class ServiceDeskPreventiveTask : Entity<int>, IAuditableEntity, ISoftDeletable
    {
        public new int Id
        {
            get => base.Id;
            set => base.Id = value;
        }

        public int CompanyId { get; set; }

        [Required]
        [MaxLength(30)]
        public string TaskCode { get; set; } = string.Empty; 

        [Required]
        [MaxLength(150)]
        public string TaskName { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string ClassificationCategory { get; set; } = "BaseDatos"; 

        [MaxLength(1000)]
        public string Description { get; set; } = string.Empty;

        public int FrequencyDays { get; set; } = 30;

        public DateTime? LastExecutionDateUtc { get; set; }

        public DateTime NextScheduledDateUtc { get; set; }

        [Required]
        [MaxLength(100)]
        public string ResponsibleEngineer { get; set; } = string.Empty;

        [Required]
        [MaxLength(20)]
        public string Status { get; set; } = "Programada"; 

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
        public string CreatedBy { get; set; } = "SYSTEM";
        public DateTime? UpdatedAtUtc { get; set; }
        public string? UpdatedBy { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAtUtc { get; set; }
        public string? DeletedBy { get; set; }
    }
}
