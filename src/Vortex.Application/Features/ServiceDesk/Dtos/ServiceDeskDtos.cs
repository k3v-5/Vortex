using System;
using System.Collections.Generic;

namespace Vortex.Application.Features.ServiceDesk.Dtos
{
    public class ServiceDeskDashboardKpisDto
    {
        public int TotalActiveTickets { get; set; }
        public int NewTicketsCount { get; set; }
        public int InProgressTicketsCount { get; set; }
        public int ResolvedTicketsCount { get; set; }
        public int ClosedThisMonthCount { get; set; }
        public int SlaBreachedCount { get; set; }
        public decimal SlaCompliancePercentage { get; set; }
        public decimal AverageResolutionHours { get; set; }
        public int CriticalHaltsCount { get; set; }
        public decimal AverageUserSatisfactionScore { get; set; }
    }

    public class ServiceDeskTicketDto
    {
        public int Id { get; set; }
        public int CompanyId { get; set; }
        public string TicketFolio { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string TicketType { get; set; } = string.Empty;
        public string Priority { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string RequesterUserName { get; set; } = string.Empty;
        public string RequesterEmail { get; set; } = string.Empty;
        public string RequesterDepartment { get; set; } = string.Empty;
        public string RequesterWorkstationOrDevice { get; set; } = string.Empty;
        public string SystemModuleCategory { get; set; } = string.Empty;
        public string? AssignedEngineerUserName { get; set; }
        public DateTime? AssignedAtUtc { get; set; }
        public DateTime ReportedAtUtc { get; set; }
        public DateTime? WorkStartedAtUtc { get; set; }
        public DateTime? WorkFinishedAtUtc { get; set; }
        public DateTime? ResolvedAtUtc { get; set; }
        public DateTime? ClosedAtUtc { get; set; }
        public string? ClosedByUserName { get; set; }
        public int SlaCommittedHours { get; set; }
        public DateTime SlaDueAtUtc { get; set; }
        public bool IsSlaBreached { get; set; }
        public bool IsCriticalSystemHalt { get; set; }
        public decimal EstimatedLaborHours { get; set; }
        public decimal ActualLaborHours { get; set; }
        public string? ResolutionNotes { get; set; }
        public string? RootCauseAnalysis { get; set; }
        public int UserRatingScore { get; set; }
        public string? UserFeedbackComments { get; set; }
        public string? DigitalClosingSealSha256 { get; set; }
        public int ParentTicketId { get; set; }
        public int ReworkCount { get; set; }
        public int TasksCount { get; set; }
        public int AttachmentsCount { get; set; }
    }

    public class CreateTicketRequest
    {
        public int CompanyId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string TicketType { get; set; } = "Incidente";
        public string Priority { get; set; } = "Media";
        public string RequesterUserName { get; set; } = string.Empty;
        public string RequesterEmail { get; set; } = string.Empty;
        public string RequesterDepartment { get; set; } = string.Empty;
        public string RequesterWorkstationOrDevice { get; set; } = string.Empty;
        public string SystemModuleCategory { get; set; } = "General";
        public bool IsCriticalSystemHalt { get; set; }
        public decimal EstimatedLaborHours { get; set; } = 1.0m;
        public int ParentTicketId { get; set; }
    }

    public class AssignTicketRequest
    {
        public string AssignedEngineerUserName { get; set; } = string.Empty;
        public string AssignedByUserName { get; set; } = string.Empty;
        public decimal? EstimatedLaborHours { get; set; }
    }

    public class ResolveTicketRequest
    {
        public string ResolvedByUserName { get; set; } = string.Empty;
        public string ResolutionNotes { get; set; } = string.Empty;
        public string? RootCauseAnalysis { get; set; }
        public decimal ActualLaborHours { get; set; }
    }

    public class CloseTicketRequest
    {
        public string ClosedByUserName { get; set; } = string.Empty;
        public string? ClosingTokenHmac { get; set; }
        public int UserRatingScore { get; set; } = 5;
        public string? UserFeedbackComments { get; set; }
    }

    public class ServiceDeskTaskDto
    {
        public int Id { get; set; }
        public int TicketId { get; set; }
        public string TaskFolio { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string KanbanColumn { get; set; } = string.Empty;
        public string Priority { get; set; } = string.Empty;
        public string AssignedToUserName { get; set; } = string.Empty;
        public decimal EstimatedHours { get; set; }
        public decimal ActualHours { get; set; }
        public DateTime? DueDateUtc { get; set; }
        public bool IsCompleted { get; set; }
        public int OrderIndex { get; set; }
    }

    public class CreateTaskRequest
    {
        public int TicketId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string KanbanColumn { get; set; } = "Backlog";
        public string Priority { get; set; } = "Media";
        public string AssignedToUserName { get; set; } = string.Empty;
        public decimal EstimatedHours { get; set; } = 1.0m;
        public DateTime? DueDateUtc { get; set; }
    }

    public class UpdateTaskKanbanRequest
    {
        public string NewKanbanColumn { get; set; } = "InProgress";
        public decimal? ActualHoursSpent { get; set; }
    }

    public class ServiceDeskKnowledgeArticleDto
    {
        public int Id { get; set; }
        public int CompanyId { get; set; }
        public string ArticleCode { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string SystemModuleCategory { get; set; } = string.Empty;
        public string ContentMarkdown { get; set; } = string.Empty;
        public string SearchKeywords { get; set; } = string.Empty;
        public int HelpfulVotesCount { get; set; }
        public int TotalViewsCount { get; set; }
        public string Status { get; set; } = string.Empty;
        public DateTime CreatedAtUtc { get; set; }
    }

    public class CreateKnowledgeArticleRequest
    {
        public int CompanyId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string SystemModuleCategory { get; set; } = "General";
        public string ContentMarkdown { get; set; } = string.Empty;
        public string SearchKeywords { get; set; } = string.Empty;
    }

    public class ServiceDeskModuleClassificationDto
    {
        public int Id { get; set; }
        public int CompanyId { get; set; }
        public string ModuleCode { get; set; } = string.Empty;
        public string ModuleName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string DefaultAssignedLeadEngineer { get; set; } = string.Empty;
        public int DefaultSlaHoursCritical { get; set; }
        public int DefaultSlaHoursStandard { get; set; }
        public bool IsActive { get; set; }
    }

    public class ServiceDeskPreventiveTaskDto
    {
        public int Id { get; set; }
        public int CompanyId { get; set; }
        public string TaskCode { get; set; } = string.Empty;
        public string TaskName { get; set; } = string.Empty;
        public string ClassificationCategory { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int FrequencyDays { get; set; }
        public DateTime? LastExecutionDateUtc { get; set; }
        public DateTime NextScheduledDateUtc { get; set; }
        public string ResponsibleEngineer { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
    }

    public record SaveLegacyModuleClassificationRequest(
        int Id,
        string ModuleCode,
        string Description,
        string? User
    );

    public record LegacyModuleClassificationSaveResultDto(
        int Id,
        int CompanyId,
        string ModuleCode,
        string Description,
        string Message
    );
}
