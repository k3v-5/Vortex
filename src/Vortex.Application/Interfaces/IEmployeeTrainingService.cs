using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Interfaces;

public partial interface IEmployeeTrainingService
{

    Task<Result<TrainingMetricsSummaryDto>> GetMetricsSummaryAsync(int companyId, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<TrainingCourseDto>>> GetCoursesAsync(int companyId, string? status = null, CancellationToken cancellationToken = default);
    Task<Result<TrainingCourseDto>> GetCourseByIdAsync(int id, int companyId, CancellationToken cancellationToken = default);
    Task<Result<TrainingCourseDto>> CreateCourseAsync(CreateTrainingCourseRequest request, CancellationToken cancellationToken = default);
    Task<Result<TrainingCourseDto>> UpdateCourseAsync(int id, UpdateTrainingCourseRequest request, int companyId, CancellationToken cancellationToken = default);
    Task<Result<bool>> DeleteCourseAsync(int id, int companyId, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<TrainingModuleSessionDto>>> GetCourseSessionsAsync(int courseId, int companyId, CancellationToken cancellationToken = default);
    Task<Result<TrainingModuleSessionDto>> CreateCourseSessionAsync(CreateTrainingModuleSessionRequest request, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<CourseEnrollmentDto>>> GetEnrollmentsByCourseAsync(int courseId, int companyId, CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyList<CourseEnrollmentDto>>> GetEnrollmentsByEmployeeAsync(int employeeId, int companyId, CancellationToken cancellationToken = default);
    Task<Result<CourseEnrollmentDto>> EnrollEmployeeAsync(CreateCourseEnrollmentRequest request, CancellationToken cancellationToken = default);
    Task<Result<CourseEnrollmentDto>> CreateAttendanceAndScoreAsync(RecordCourseAttendanceAndScoreRequest request, int companyId, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<CourseCertificationDto>>> GetCertificationsAsync(int companyId, int? employeeId = null, CancellationToken cancellationToken = default);
    Task<Result<CourseCertificationDto>> IssueDc3CertificateAsync(IssueDc3CertificateRequest request, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<EmployeeTrainingProfileDto>>> GetTrainingProfilesAsync(int companyId, string? department = null, CancellationToken cancellationToken = default);
    Task<Result<EmployeeTrainingProfileDto>> GetTrainingProfileByEmployeeIdAsync(int employeeId, int companyId, CancellationToken cancellationToken = default);
    Task<Result<EmployeeTrainingProfileDto>> UpdateTrainingProfileAsync(SaveEmployeeTrainingProfileRequest request, CancellationToken cancellationToken = default);
    Task<Result<EmployeeTrainingProfileDto>> ReleaseEmployeeToSoloRouteAsync(ReleaseEmployeeToRouteRequest request, int companyId, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<CourseAttachmentEvidenceDto>>> GetCourseAttachmentsAsync(int courseId, int companyId, CancellationToken cancellationToken = default);
    Task<Result<CourseAttachmentEvidenceDto>> CreateCourseAttachmentAsync(CreateCourseAttachmentRequest request, CancellationToken cancellationToken = default);

    Task<Result<string>> BatchGradeEnrollmentsAsync(BatchCourseGradeRequest request, CancellationToken cancellationToken = default);
    Task<Result<string>> RemoveAttendeeFromCourseAsync(int enrollmentId, int companyId, string user, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<OperatorTrainingAssignmentDto>>> GetOperatorTrainingAssignmentsAsync(int companyId, int? courseId, int? employeeId, CancellationToken cancellationToken = default);
    Task<Result<OperatorTrainingAssignmentDto>> RegisterOperatorTrainingAsync(RegisterOperatorTrainingRequest request, CancellationToken cancellationToken = default);
    Task<Result<string>> RemoveOperatorTrainingAssignmentAsync(int enrollmentId, int companyId, string user, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<TrainingCourseSedeOptionDto>>> GetLegacyCourseSedesAsync(int companyId, CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyList<TrainingCourseLegacyItemDto>>> ListLegacyCoursesAsync(int companyId, int? courseIdFilter = null, string? courseNameFilter = null, CancellationToken cancellationToken = default);
    Task<Result<TrainingCourseLegacyItemDto>> GetLegacyCourseByIdAsync(int companyId, int id, CancellationToken cancellationToken = default);
    Task<Result<TrainingCourseLegacyItemDto>> SaveLegacyCourseAsync(int companyId, SaveTrainingCourseLegacyRequest request, string user, CancellationToken cancellationToken = default);
    Task<Result<string>> DeleteLegacyCourseAsync(int companyId, int id, string user, CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyList<TrainingCourseFrequencyItemDto>>> ListCourseFrequencyDaysAsync(int companyId, int courseId, CancellationToken cancellationToken = default);
    Task<Result<string>> SaveCourseFrequencyDaysAsync(int companyId, SaveCourseFrequencyDaysRequest request, string user, CancellationToken cancellationToken = default);
    Task<Result<string>> DeleteCourseFrequencyDayAsync(int companyId, int frequencyId, string user, CancellationToken cancellationToken = default);

    Task<Result<CourseEnrollmentScreenLegacyDto>> GetCourseEnrollmentLegacyAsync(int companyId, int courseId, CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyList<EligibleCourseAttendeeLegacyDto>>> SearchEligibleCourseAttendeesLegacyAsync(int companyId, int courseId, string? employeeNumber = null, string? workerName = null, string? rfc = null, string? workerType = null, CancellationToken cancellationToken = default);
    Task<Result<BulkEnrollCourseAttendeesLegacyResultDto>> BulkEnrollCourseAttendeesLegacyAsync(int companyId, BulkEnrollCourseAttendeesLegacyRequest request, string user, CancellationToken cancellationToken = default);
    Task<Result<CourseProgramReportLegacyDto>> GetCourseProgramReportLegacyAsync(int companyId, int courseId, string reportKind, CancellationToken cancellationToken = default);

    // Wave 7 (L1528 PickAsistenteCurso)
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.CourseAttendeeRowWave07Dto>>> GetCourseAttendeesWave07Async(int companyId, int trainingCourseId, CancellationToken cancellationToken = default);
    Task<Result<Vortex.Application.Dtos.LegacyPickActionResultWave07Dto>> AddCourseAttendeeWave07Async(int companyId, Vortex.Application.Dtos.AddCourseAttendeeWave07Request request, string user = "system", CancellationToken cancellationToken = default);
}
