using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Vortex.Infrastructure.Services;

public partial class EmployeeTrainingService
{
    public async Task<Result<IReadOnlyList<CourseCertificationDto>>> GetCertificationsAsync(int companyId, int? employeeId = null, CancellationToken cancellationToken = default)
    {
        try
        {
            var query = _dbContext.CourseCertifications
                .AsNoTracking()
                .Include(c => c.TrainingCourse)
                .Where(c => c.CompanyId == companyId && !c.IsDeleted);

            if (employeeId.HasValue && employeeId.Value > 0)
            {
                query = query.Where(c => c.EmployeeId == employeeId.Value);
            }

            var certs = await query
                .OrderByDescending(c => c.IssueDateUtc)
                .Select(c => new CourseCertificationDto(
                    c.Id,
                    c.CertificateFolio,
                    c.TrainingCourseId,
                    c.TrainingCourse != null ? c.TrainingCourse.CourseName : string.Empty,
                    c.EmployeeId,
                    c.EmployeeNumber,
                    c.EmployeeName,
                    c.EmployeeCurp,
                    c.EmployeeOccupationCategory,
                    c.FinalGrade,
                    c.Result,
                    c.IssueDateUtc,
                    c.ExpiryDateUtc,
                    c.IsExpired,
                    c.StpsTrainerRegistrationNumber,
                    c.StpsTrainerRepresentativeSignature,
                    c.CompanyLegalRepresentativeSignature,
                    c.JointCommissionRepresentativeSignature,
                    c.DigitalValidationQrHash,
                    c.IsCtpatEndorsed,
                    c.CompanyId
                ))
                .ToListAsync(cancellationToken);

            return Result<IReadOnlyList<CourseCertificationDto>>.Success(certs);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al listar certificaciones para CompanyId {CompanyId}", companyId);
            return Result<IReadOnlyList<CourseCertificationDto>>.Failure("Ocurrió un error al consultar las constancias DC-3.");
        }
    }

    public async Task<Result<CourseCertificationDto>> IssueDc3CertificateAsync(IssueDc3CertificateRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            var course = await _dbContext.TrainingCourses
                .FirstOrDefaultAsync(c => c.Id == request.TrainingCourseId && c.CompanyId == request.CompanyId && !c.IsDeleted, cancellationToken);

            if (course == null)
                return Result<CourseCertificationDto>.Failure("El curso no existe.");

            var policy = _tenantPolicyProvider.GetPolicy<ITrainingPolicy>(request.CompanyId);

            var currentYear = DateTime.UtcNow.Year;
            var certCountThisYear = await _dbContext.CourseCertifications
                .CountAsync(c => c.CompanyId == request.CompanyId && c.IssueDateUtc.Year == currentYear, cancellationToken);
            var folio = $"DC3-{currentYear}-{(certCountThisYear + 1):D6}";

            var rawDataForHash = $"{folio}|{request.EmployeeCurp}|{request.TrainingCourseId}|{request.FinalGrade}|{DateTime.UtcNow:yyyyMMddHHmmss}|{request.CompanyId}";
                        var qrHash = Vortex.Common.Security.AuditDigestHelper.ComputeHexUpper(rawDataForHash);

            var issueDate = DateTime.UtcNow;
            var validityMonths = course.CertificateValidityMonths > 0 ? course.CertificateValidityMonths : policy.Dc3CertificateValidityMonths;
            var expiryDate = issueDate.AddMonths(validityMonths);

            var evalResult = request.FinalGrade >= policy.MinimumPassingGrade
                ? CertificationResult.Acreditado
                : CertificationResult.NoAcreditado;

            var cert = new CourseCertification
            {
                CertificateFolio = folio,
                TrainingCourseId = request.TrainingCourseId,
                EmployeeId = request.EmployeeId,
                EmployeeNumber = request.EmployeeNumber,
                EmployeeName = request.EmployeeName,
                EmployeeCurp = request.EmployeeCurp.ToUpperInvariant(),
                EmployeeOccupationCategory = request.EmployeeOccupationCategory,
                FinalGrade = request.FinalGrade,
                Result = evalResult,
                IssueDateUtc = issueDate,
                ExpiryDateUtc = expiryDate,
                StpsTrainerRegistrationNumber = string.IsNullOrWhiteSpace(request.StpsTrainerRegistrationNumber)
                    ? course.InstructorStpsRegistrationKey
                    : request.StpsTrainerRegistrationNumber,
                StpsTrainerRepresentativeSignature = request.StpsTrainerRepresentativeSignature,
                CompanyLegalRepresentativeSignature = request.CompanyLegalRepresentativeSignature,
                JointCommissionRepresentativeSignature = request.JointCommissionRepresentativeSignature,
                DigitalValidationQrHash = qrHash,
                IsCtpatEndorsed = request.IsCtpatEndorsed || policy.RequiresMandatoryCtpatAnnualCertification,
                CompanyId = request.CompanyId,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = "STPS-DC3-ISSUER-01"
            };

            _dbContext.CourseCertifications.Add(cert);
            await _dbContext.SaveChangesAsync(cancellationToken);

            var dto = new CourseCertificationDto(
                cert.Id,
                cert.CertificateFolio,
                cert.TrainingCourseId,
                course.CourseName,
                cert.EmployeeId,
                cert.EmployeeNumber,
                cert.EmployeeName,
                cert.EmployeeCurp,
                cert.EmployeeOccupationCategory,
                cert.FinalGrade,
                cert.Result,
                cert.IssueDateUtc,
                cert.ExpiryDateUtc,
                cert.IsExpired,
                cert.StpsTrainerRegistrationNumber,
                cert.StpsTrainerRepresentativeSignature,
                cert.CompanyLegalRepresentativeSignature,
                cert.JointCommissionRepresentativeSignature,
                cert.DigitalValidationQrHash,
                cert.IsCtpatEndorsed,
                cert.CompanyId
            );

            return Result<CourseCertificationDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al emitir constancia DC-3 para trabajador {EmployeeId}", request.EmployeeId);
            return Result<CourseCertificationDto>.Failure("Ocurrió un error al emitir la constancia DC-3.");
        }
    }

    public async Task<Result<IReadOnlyList<EmployeeTrainingProfileDto>>> GetTrainingProfilesAsync(int companyId, string? department = null, CancellationToken cancellationToken = default)
    {
        try
        {
            var query = _dbContext.EmployeeTrainingProfiles
                .AsNoTracking()
                .Where(p => p.CompanyId == companyId && !p.IsDeleted);

            if (!string.IsNullOrWhiteSpace(department))
            {
                query = query.Where(p => p.Department == department);
            }

            var profiles = await query
                .OrderBy(p => p.EmployeeName)
                .Select(p => new EmployeeTrainingProfileDto(
                    p.Id,
                    p.EmployeeId,
                    p.EmployeeNumber,
                    p.EmployeeName,
                    p.Department,
                    p.ProgramType,
                    p.TrainingStartDateUtc,
                    p.GraduationDateUtc,
                    p.IsGraduatedAndReleasedToSoloRoute,
                    p.ClassroomHoursCompleted,
                    p.SimulatorHoursCompleted,
                    p.YardManeuverHoursCompleted,
                    p.SupervisedRouteHoursCompleted,
                    p.TotalTrainingHoursCompleted,
                    p.MentorInstructorEmployeeId,
                    p.MentorInstructorName,
                    p.HasPassedMedicalPsychophysicalExam,
                    p.HasPassedToxicologyAntidopingExam,
                    p.HasPassedCtpatBackgroundSecurityCheck,
                    p.EvaluationStatus,
                    p.PerformanceNotes,
                    p.CompanyId
                ))
                .ToListAsync(cancellationToken);

            return Result<IReadOnlyList<EmployeeTrainingProfileDto>>.Success(profiles);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar expedientes de capacitación para CompanyId {CompanyId}", companyId);
            return Result<IReadOnlyList<EmployeeTrainingProfileDto>>.Failure("Ocurrió un error al consultar los expedientes.");
        }
    }

    public async Task<Result<EmployeeTrainingProfileDto>> GetTrainingProfileByEmployeeIdAsync(int employeeId, int companyId, CancellationToken cancellationToken = default)
    {
        try
        {
            var profile = await _dbContext.EmployeeTrainingProfiles
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.EmployeeId == employeeId && p.CompanyId == companyId && !p.IsDeleted, cancellationToken);

            if (profile == null)
                return Result<EmployeeTrainingProfileDto>.Failure("El expediente de formación del colaborador no existe.");

            var dto = new EmployeeTrainingProfileDto(
                profile.Id,
                profile.EmployeeId,
                profile.EmployeeNumber,
                profile.EmployeeName,
                profile.Department,
                profile.ProgramType,
                profile.TrainingStartDateUtc,
                profile.GraduationDateUtc,
                profile.IsGraduatedAndReleasedToSoloRoute,
                profile.ClassroomHoursCompleted,
                profile.SimulatorHoursCompleted,
                profile.YardManeuverHoursCompleted,
                profile.SupervisedRouteHoursCompleted,
                profile.TotalTrainingHoursCompleted,
                profile.MentorInstructorEmployeeId,
                profile.MentorInstructorName,
                profile.HasPassedMedicalPsychophysicalExam,
                profile.HasPassedToxicologyAntidopingExam,
                profile.HasPassedCtpatBackgroundSecurityCheck,
                profile.EvaluationStatus,
                profile.PerformanceNotes,
                profile.CompanyId
            );

            return Result<EmployeeTrainingProfileDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener expediente del colaborador {EmployeeId}", employeeId);
            return Result<EmployeeTrainingProfileDto>.Failure("Ocurrió un error al consultar el expediente.");
        }
    }
}
