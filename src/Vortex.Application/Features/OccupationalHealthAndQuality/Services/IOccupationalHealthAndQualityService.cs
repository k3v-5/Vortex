using System;
using System.Collections.Generic;
using System.Threading;
using Vortex.Application.Features.OccupationalHealthAndQuality.DTOs;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Application.Features.OccupationalHealthAndQuality.Services;

public interface IOccupationalHealthAndQualityService
{

    Task<Result<WorkerClinicalHistoryDto>> CreateClinicalEvaluationAsync(CreateWorkerClinicalHistoryRequest request, CancellationToken cancellationToken = default);
    Task<Result<WorkerClinicalHistoryDto>> GetClinicalEvaluationByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Result<PagedResult<WorkerClinicalHistoryDto>>> GetClinicalEvaluationsPagedAsync(int companyId, int? workerId, PsychophysicalAptitudeStatus? aptitudeStatus, int pageNumber = 1, int pageSize = 20, CancellationToken cancellationToken = default);
    Task<Result<WorkerMedicalPrescriptionDto>> IssuePrescriptionAsync(CreateWorkerPrescriptionRequest request, CancellationToken cancellationToken = default);
    Task<Result<List<WorkerMedicalPrescriptionDto>>> GetPrescriptionsByHistoryIdAsync(int clinicalHistoryId, CancellationToken cancellationToken = default);

    Task<Result<WorkerTrainingCourseDto>> CreateTrainingCourseAsync(CreateWorkforceTrainingCourseRequest request, CancellationToken cancellationToken = default);
    Task<Result<WorkerTrainingCourseDto>> GetTrainingCourseByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Result<PagedResult<WorkerTrainingCourseDto>>> GetTrainingCoursesPagedAsync(int companyId, string? filter, int pageNumber = 1, int pageSize = 20, CancellationToken cancellationToken = default);
    Task<Result<WorkerTrainingEnrollmentDto>> EnrollWorkerInCourseAsync(EnrollWorkerInCourseRequest request, CancellationToken cancellationToken = default);
    Task<Result<WorkerTrainingEnrollmentDto>> GradeCourseEnrollmentAsync(GradeCourseEnrollmentRequest request, CancellationToken cancellationToken = default);

    Task<Result<WorkerStaffingRequisitionDto>> CreateStaffingRequisitionAsync(CreateStaffingRequisitionRequest request, CancellationToken cancellationToken = default);
    Task<Result<PagedResult<WorkerStaffingRequisitionDto>>> GetStaffingRequisitionsPagedAsync(int companyId, StaffingRequisitionStatus? status, int pageNumber = 1, int pageSize = 20, CancellationToken cancellationToken = default);
    Task<Result<WorkerStaffingAssignmentDto>> AssignWorkerToAreaAsync(AssignWorkerToAreaRequest request, CancellationToken cancellationToken = default);
    Task<Result<PagedResult<WorkerStaffingAssignmentDto>>> GetWorkerAssignmentsPagedAsync(int companyId, string? areaType, int pageNumber = 1, int pageSize = 20, CancellationToken cancellationToken = default);
    Task<Result<WorkerIncidentAgreementDto>> CreateIncidentAgreementAsync(RegisterIncidentAgreementRequest request, CancellationToken cancellationToken = default);
    Task<Result<PagedResult<WorkerIncidentAgreementDto>>> GetIncidentAgreementsPagedAsync(int companyId, int? workerId, int pageNumber = 1, int pageSize = 20, CancellationToken cancellationToken = default);

    Task<Result<List<HealthAndQualityLookupItemDto>>> GetLookupItemsAsync(int companyId, string categoryGroup, CancellationToken cancellationToken = default);
    Task<Result<HealthAndQualityLookupItemDto>> CreateLookupItemAsync(int companyId, string categoryGroup, string code, string name, string description, int? parentId, bool isRevisionCheck, CancellationToken cancellationToken = default);

    Task<Result<HealthAndQualityKpiSummaryDto>> GetKpiSummaryAsync(int companyId, CancellationToken cancellationToken = default);

    Task<Result<IncidentAgreementCatalogItemDto>> GetIncidentAgreementCatalogByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Result<PagedResult<IncidentAgreementCatalogItemDto>>> GetIncidentAgreementCatalogPagedAsync(int companyId, int? id, string? name, int pageNumber = 1, int pageSize = 20, CancellationToken cancellationToken = default);
    Task<Result<IncidentAgreementCatalogItemDto>> SaveIncidentAgreementCatalogItemAsync(SaveIncidentAgreementCatalogRequest request, CancellationToken cancellationToken = default);
    Task<Result<bool>> DeleteIncidentAgreementCatalogItemAsync(int id, CancellationToken cancellationToken = default);
    Task<Result<WorkerIncidentAgreementDto>> GetIncidentAgreementByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Result<bool>> DeleteIncidentAgreementAsync(int id, CancellationToken cancellationToken = default);
}
