using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Interfaces
{
    public interface INormativeComplianceService
    {
        Task<Result<VehicleWeightAndDimensionAuditDto>> CreateWeightDimensionAuditAsync(
            CreateWeightDimensionAuditRequest request, 
            CancellationToken cancellationToken = default);

        Task<Result<IReadOnlyList<VehicleWeightAndDimensionAuditDto>>> GetWeightDimensionAuditsAsync(
            string? roadClassification = null, 
            string? complianceStatus = null, 
            CancellationToken cancellationToken = default);

        Task<Result<PhysicalMechanicalInspectionDto>> CreateInspectionAsync(
            CreateInspectionRequest request, 
            CancellationToken cancellationToken = default);

        Task<Result<PhysicalMechanicalInspectionDto>> GetInspectionByIdAsync(
            int id, 
            CancellationToken cancellationToken = default);

        Task<Result<IReadOnlyList<PhysicalMechanicalInspectionDto>>> GetInspectionsAsync(
            string? inspectionType = null, 
            string? overallResult = null, 
            bool? isOutOfService = null, 
            CancellationToken cancellationToken = default);

        Task<Result<DriverElectronicLogRecordDto>> CreateDriverDutyStatusAsync(
            RegisterDriverDutyStatusRequest request, 
            CancellationToken cancellationToken = default);

        Task<Result<DriverElectronicLogRecordDto>> GetCurrentOperatorDutyStatusAsync(
            int operatorId, 
            CancellationToken cancellationToken = default);

        Task<Result<IReadOnlyList<DriverElectronicLogRecordDto>>> GetDriverElectronicLogsAsync(
            int? operatorId = null, 
            bool? onlyAlerts = null, 
            CancellationToken cancellationToken = default);

        Task<Result<DriverElectronicLogRecordDto>> AcknowledgeDriverLogAlertAsync(
            int id, 
            AcknowledgeDriverLogAlertRequest request, 
            CancellationToken cancellationToken = default);

        Task<Result<SctRegulatoryPermitDto>> CreateSctPermitAsync(
            RegisterSctPermitRequest request, 
            CancellationToken cancellationToken = default);

        Task<Result<IReadOnlyList<SctRegulatoryPermitDto>>> GetSctPermitsAsync(
            string? permitType = null, 
            string? status = null, 
            CancellationToken cancellationToken = default);

        Task<Result<NormativeComplianceSummaryDto>> GetNormativeComplianceSummaryAsync(
            CancellationToken cancellationToken = default);

        // Sub-lot D-01.181: L972 brwpermisossct.aspx
        Task<Result<SctPermitsLegacyBrowseResultDto>> GetSctPermitsLegacyBrowseAsync(
            int companyId,
            string? permitType = null,
            string? status = null,
            string? economicNumber = null,
            string? permitFolio = null,
            bool onlyExpired = false,
            CancellationToken cancellationToken = default);
    }
}
