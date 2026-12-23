using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Domain.Entities;

namespace Vortex.Application.Interfaces;

public partial interface IOccupationalHealthService
{
    Task<OccupationalHealthSummaryDto> GetSummaryAsync(int companyId, CancellationToken ct = default);

    Task<IReadOnlyList<DriverMedicalExamDto>> GetMedicalExamsAsync(int companyId, string? filter = null, MedicalFitnessStatus? status = null, CancellationToken ct = default);
    Task<DriverMedicalExamDto?> GetMedicalExamByIdAsync(int id, CancellationToken ct = default);
    Task<DriverMedicalExamDto> CreateMedicalExamAsync(CreateDriverMedicalExamDto dto, CancellationToken ct = default);
    Task<DriverMedicalExamDto> AddCriterionToExamAsync(int examId, AddMedicalExamCriterionDto dto, CancellationToken ct = default);

    Task<IReadOnlyList<DrugAlcoholTestRecordDto>> GetDrugAlcoholTestsAsync(int companyId, string? filter = null, DrugTestResultStatus? status = null, CancellationToken ct = default);
    Task<DrugAlcoholTestRecordDto> CreateDrugAlcoholTestAsync(CreateDrugAlcoholTestDto dto, CancellationToken ct = default);

    Task<IReadOnlyList<OccupationalDisabilityRecordDto>> GetDisabilitiesAsync(int companyId, string? filter = null, DisabilityStatus? status = null, CancellationToken ct = default);
    Task<OccupationalDisabilityRecordDto> CreateDisabilityAsync(CreateOccupationalDisabilityDto dto, CancellationToken ct = default);
    Task<OccupationalDisabilityRecordDto> AuthorizeDisabilityAsync(int id, AuthorizeDisabilityDto dto, CancellationToken ct = default);

    Task<IReadOnlyList<DriverFatigueAssessmentNOM087Dto>> GetFatigueAssessmentsAsync(int companyId, string? filter = null, Nom087FatigueStatus? status = null, CancellationToken ct = default);
    Task<DriverFatigueAssessmentNOM087Dto> CreateFatigueAssessmentAsync(CreateFatigueAssessmentDto dto, CancellationToken ct = default);

    Task<IReadOnlyList<OccupationalConsultationPrescriptionDto>> GetPrescriptionsAsync(int companyId, string? filter = null, CancellationToken ct = default);
    Task<OccupationalConsultationPrescriptionDto> CreatePrescriptionAsync(CreateConsultationPrescriptionDto dto, CancellationToken ct = default);
    Task<Vortex.Common.Results.Result<IReadOnlyList<EmployeeMedicalHistoryLegacyDto>>> GetMedicalHistoriesLegacyAsync(int companyId, int? employeeId, string? filter, CancellationToken ct = default);
    Task<Vortex.Common.Results.Result<EmployeeMedicalHistoryLegacyDto>> GetMedicalHistoryLegacyByIdAsync(int id, int companyId, CancellationToken ct = default);
    Task<Vortex.Common.Results.Result<EmployeeMedicalHistorySaveResponseDto>> SaveMedicalHistoryLegacyAsync(SaveEmployeeMedicalHistoryLegacyRequest request, CancellationToken ct = default);
    Task<Vortex.Common.Results.Result<string>> DeleteMedicalHistoryLegacyAsync(int id, int companyId, string? user, CancellationToken ct = default);
    Task<Vortex.Common.Results.Result<IReadOnlyList<EmployeeMedicalHistoryTypeDto>>> GetMedicalHistoryTypesLegacyAsync(int companyId, string? filter, CancellationToken ct = default);
    Task<Vortex.Common.Results.Result<EmployeeMedicalHistoryTypeDto>> GetMedicalHistoryTypeLegacyByIdAsync(int id, int companyId, CancellationToken ct = default);
    Task<Vortex.Common.Results.Result<EmployeeMedicalHistoryTypeDto>> SaveMedicalHistoryTypeLegacyAsync(SaveEmployeeMedicalHistoryTypeRequest request, CancellationToken ct = default);
    Task<Vortex.Common.Results.Result<string>> DeleteMedicalHistoryTypeLegacyAsync(int id, int companyId, string? user, CancellationToken ct = default);
    Task<Vortex.Common.Results.Result<IReadOnlyList<EmployeeMedicalHistorySubTypeDto>>> GetMedicalHistorySubTypesLegacyAsync(int companyId, int? typeId, string? filter, CancellationToken ct = default);
    Task<Vortex.Common.Results.Result<EmployeeMedicalHistorySubTypeDto>> GetMedicalHistorySubTypeLegacyByIdAsync(int id, int companyId, CancellationToken ct = default);
    Task<Vortex.Common.Results.Result<EmployeeMedicalHistorySubTypeDto>> SaveMedicalHistorySubTypeLegacyAsync(SaveEmployeeMedicalHistorySubTypeRequest request, CancellationToken ct = default);
    Task<Vortex.Common.Results.Result<string>> DeleteMedicalHistorySubTypeLegacyAsync(int id, int companyId, string? user, CancellationToken ct = default);
    Task<Vortex.Common.Results.Result<IReadOnlyList<OccupationalDisabilityLegacyDto>>> GetDisabilitiesLegacyAsync(int companyId, int? employeeId, string? category, string? filter, CancellationToken ct = default);
    Task<Vortex.Common.Results.Result<OccupationalDisabilityLegacyDto>> GetDisabilityLegacyByIdAsync(int id, int companyId, CancellationToken ct = default);
    Task<Vortex.Common.Results.Result<OccupationalDisabilityLegacyDto>> SaveDisabilityLegacyAsync(SaveOccupationalDisabilityLegacyRequest request, CancellationToken ct = default);
    Task<Vortex.Common.Results.Result<string>> DeleteDisabilityLegacyAsync(int id, int companyId, string? user, CancellationToken ct = default);

    // Sub-lot D-01.203: L1105 brwReporteHistorialMedico.aspx
    Task<Vortex.Common.Results.Result<MedicalHistoryReportResultLegacyDto>> QueryMedicalHistoryReportLegacyAsync(int companyId, System.DateTime? startDateUtc = null, System.DateTime? endDateUtc = null, string? operatorName = null, int? age = null, CancellationToken ct = default);
}
