using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Application.Features.ServiceDesk.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.ServiceDesk.Services
{
    public partial interface IServiceDeskService
    {
        Task<ServiceDeskDashboardKpisDto> GetDashboardKpisAsync(int companyId, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<ServiceDeskTicketDto>> GetTicketsAsync(int companyId, string? status = null, string? priority = null, string? moduleCategory = null, string? engineer = null, CancellationToken cancellationToken = default);
        Task<ServiceDeskTicketDto?> GetTicketByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<ServiceDeskTicketDto> CreateTicketAsync(CreateTicketRequest request, CancellationToken cancellationToken = default);
        Task<ServiceDeskTicketDto> AssignTicketAsync(int id, AssignTicketRequest request, CancellationToken cancellationToken = default);
        Task<ServiceDeskTicketDto> ResolveTicketAsync(int id, ResolveTicketRequest request, CancellationToken cancellationToken = default);
        Task<ServiceDeskTicketDto> CloseTicketAsync(int id, CloseTicketRequest request, CancellationToken cancellationToken = default);

        Task<IReadOnlyList<ServiceDeskTaskDto>> GetWorkBoardTasksAsync(int companyId, int? ticketId = null, CancellationToken cancellationToken = default);
        Task<ServiceDeskTaskDto> CreateTaskAsync(CreateTaskRequest request, CancellationToken cancellationToken = default);
        Task<ServiceDeskTaskDto> UpdateTaskKanbanColumnAsync(int taskId, UpdateTaskKanbanRequest request, CancellationToken cancellationToken = default);

        Task<IReadOnlyList<ServiceDeskKnowledgeArticleDto>> GetKnowledgeArticlesAsync(int companyId, string? category = null, string? query = null, CancellationToken cancellationToken = default);
        Task<ServiceDeskKnowledgeArticleDto> CreateKnowledgeArticleAsync(CreateKnowledgeArticleRequest request, CancellationToken cancellationToken = default);
        Task<bool> VoteArticleHelpfulAsync(int articleId, CancellationToken cancellationToken = default);

        Task<IReadOnlyList<ServiceDeskModuleClassificationDto>> GetModuleClassificationsAsync(int companyId, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<ServiceDeskPreventiveTaskDto>> GetPreventiveTasksAsync(int companyId, CancellationToken cancellationToken = default);
        Task<Result<PagedResult<ServiceDeskModuleClassificationDto>>> GetModuleClassificationsPagedAsync(int companyId, int pageIndex, int pageSize, int? id = null, string? moduleCode = null, string? description = null, CancellationToken cancellationToken = default);
        Task<Result<LegacyModuleClassificationSaveResultDto>> SaveLegacyModuleClassificationAsync(int companyId, SaveLegacyModuleClassificationRequest request, string user, CancellationToken cancellationToken = default);
        Task<Result<string>> DeleteLegacyModuleClassificationAsync(int companyId, int id, string user, CancellationToken cancellationToken = default);

        Task<Result<IReadOnlyList<LegacySupportTicketDto>>> ListLegacySupportTicketsAsync(int companyId, CancellationToken cancellationToken = default);
        Task<Result<LegacySupportTicketDto>> CreateLegacySupportTicketAsync(CreateLegacySupportTicketRequest request, string user, CancellationToken cancellationToken = default);
        Task<Result<LegacySupportTicketDto>> CreateLegacyTiTicketAsync(CreateLegacyTiTicketRequest request, string user, CancellationToken cancellationToken = default);
        Task<Result<IReadOnlyList<LegacyTiAssigneeUserDto>>> ListLegacyTiAssigneeUsersAsync(int companyId, CancellationToken cancellationToken = default);
        Task<Result<LegacyTiTicketDetailDto>> GetLegacyTiTicketDetailAsync(int companyId, int ticketId, CancellationToken cancellationToken = default);
        Task<Result<LegacyTiTicketDetailDto>> SaveLegacyTiTicketDetailAsync(SaveLegacyTiTicketDetailRequest request, string user, CancellationToken cancellationToken = default);
        Task<Result<LegacyTiTicketAttachmentDto>> UploadLegacyTiTicketAttachmentAsync(UploadLegacyTiTicketAttachmentRequest request, string user, CancellationToken cancellationToken = default);
        Task<Result<string>> DeleteLegacyTiTicketAttachmentAsync(int companyId, int ticketId, int attachmentId, string user, CancellationToken cancellationToken = default);

        // Wave 3 (L1194 brwSeguimientoTickets & L1195 brwSeguimientoTicketsTI)
        Task<Result<ServiceDeskTrackingReportWave03Dto>> QueryTicketsTrackingWave03Async(int companyId, string? status = null, string? moduleCategory = null, string? search = null, CancellationToken cancellationToken = default);
        Task<Result<TransitionTicketWave03Response>> TransitionTicketWave03Async(int companyId, int ticketId, TransitionTicketWave03Request request, CancellationToken cancellationToken = default);
        Task<Result<ServiceDeskTrackingReportWave03Dto>> QueryItTicketsTrackingWave03Async(int companyId, string? status = null, string? engineerSearch = null, CancellationToken cancellationToken = default);
        Task<Result<AutoCloseItTicketsWave03Response>> AutoCloseItTicketsWave03Async(int companyId, int daysThreshold = 3, string? performedBy = null, CancellationToken cancellationToken = default);
    }
}
