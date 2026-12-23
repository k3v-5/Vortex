using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Common.Results;
using Vortex.Application.Dtos;
using Vortex.Domain.Entities;

namespace Vortex.Application.Interfaces;

public interface IEmployeeToolEquipmentService
{

    Task<Result<IReadOnlyList<ToolEquipmentCategoryDto>>> GetCategoriesAsync(int companyId, CancellationToken ct = default);
    Task<Result<ToolEquipmentCategoryDto>> GetCategoryByIdAsync(int id, int companyId, CancellationToken ct = default);
    Task<Result<ToolEquipmentCategoryDto>> CreateCategoryAsync(CreateToolEquipmentCategoryRequest request, string currentUser, CancellationToken ct = default);
    Task<Result<ToolEquipmentCategoryDto>> UpdateCategoryAsync(UpdateToolEquipmentCategoryRequest request, string currentUser, CancellationToken ct = default);

    Task<PagedResult<ToolEquipmentItemDto>> GetItemsPagedAsync(int companyId, int? categoryId, ToolItemStatus? status, string? searchTerm, int pageNumber, int pageSize, CancellationToken ct = default);
    Task<Result<ToolEquipmentItemDto>> GetItemByIdAsync(int id, int companyId, CancellationToken ct = default);
    Task<Result<ToolEquipmentItemDto>> CreateItemAsync(CreateToolEquipmentItemRequest request, string currentUser, CancellationToken ct = default);
    Task<Result<ToolEquipmentItemDto>> UpdateItemAsync(UpdateToolEquipmentItemRequest request, string currentUser, CancellationToken ct = default);

    Task<PagedResult<ToolEquipmentAssignmentDto>> GetAssignmentsPagedAsync(int companyId, int? employeeId, int? unitId, AssignmentStatus? status, string? searchTerm, int pageNumber, int pageSize, CancellationToken ct = default);
    Task<Result<ToolEquipmentAssignmentDto>> GetAssignmentByIdAsync(int id, int companyId, CancellationToken ct = default);
    Task<Result<ToolEquipmentAssignmentDto>> CreateAssignmentAsync(CreateToolEquipmentAssignmentRequest request, string currentUser, CancellationToken ct = default);
    Task<Result<ToolEquipmentAssignmentDto>> ReturnAssignmentAsync(ReturnToolEquipmentAssignmentRequest request, string currentUser, CancellationToken ct = default);
    Task<Result<ToolEquipmentAssignmentDto>> TransferCustodyAsync(TransferCustodyRequest request, string currentUser, CancellationToken ct = default);
    Task<Result<IReadOnlyList<CustodyTransferHistoryDto>>> GetTransferHistoryAsync(int assignmentId, int companyId, CancellationToken ct = default);

    Task<PagedResult<VehicleAccessoryAuditRecordDto>> GetAuditsPagedAsync(int companyId, int? unitId, DateTime? fromDate, DateTime? toDate, int pageNumber, int pageSize, CancellationToken ct = default);
    Task<Result<VehicleAccessoryAuditRecordDto>> CreateCabAuditAsync(CreateVehicleAccessoryAuditRequest request, string currentUser, CancellationToken ct = default);

    Task<Result<ToolEquipmentSummaryKpisDto>> GetSummaryKpisAsync(int companyId, CancellationToken ct = default);
}
