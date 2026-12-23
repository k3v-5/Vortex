using System.Collections.Generic;
using System.Threading.Tasks;
using Vortex.Application.Features.FiscalAudit.DTOs;
using Vortex.Common.Results;

namespace Vortex.Application.Features.FiscalAudit.Services;

public interface IImssFiscalConfrontaService
{
    Task<Result<FiscalAuditKpisDto>> GetKpisAsync(int companyId);

    Task<Result<List<ImssConfrontaBatchDto>>> GetBatchesAsync(int companyId);
    Task<Result<ImssConfrontaBatchDto>> CreateBatchAsync(CreateImssConfrontaBatchRequest request, int companyId);

    Task<Result<List<ImssConfrontaDiscrepancyDto>>> GetDiscrepanciesAsync(int companyId, int? batchId = null);
    Task<Result<ImssConfrontaDiscrepancyDto>> ResolveDiscrepancyAsync(ResolveDiscrepancyRequest request, int companyId);

    Task<Result<List<ImssDeterminationCedulaDto>>> GetCedulasAsync(int companyId);
    Task<Result<ImssDeterminationCedulaDto>> CreateCedulaAsync(CreateImssDeterminationCedulaRequest request, int companyId);
    Task<Result<ImssDeterminationCedulaDto>> CreateCedulaPaymentAsync(RegisterCedulaPaymentRequest request, int companyId);

    Task<Result<List<AnnualTaxAdjustmentRecordDto>>> GetAnnualTaxAdjustmentsAsync(int companyId, int? fiscalYear = null);
    Task<Result<AnnualTaxAdjustmentRecordDto>> CreateAnnualTaxAdjustmentAsync(CreateAnnualTaxAdjustmentRequest request, int companyId);

    Task<Result<List<GenericLayoutMasterDto>>> GetLayoutMastersAsync(int companyId);
    Task<Result<GenericLayoutMasterDto>> CreateLayoutMasterAsync(CreateGenericLayoutMasterRequest request, int companyId);

    Task<Result<List<GenericLayoutFieldMappingDto>>> GetLayoutFieldMappingsAsync(int companyId, int layoutMasterId);
    Task<Result<GenericLayoutFieldMappingDto>> CreateLayoutFieldMappingAsync(CreateGenericLayoutFieldMappingRequest request, int companyId);

    Task<Result<List<FiscalVoucherConceptDto>>> GetVoucherConceptsAsync(int companyId);
    Task<Result<FiscalVoucherConceptDto>> CreateVoucherConceptAsync(CreateFiscalVoucherConceptRequest request, int companyId);

    Task<Result<List<XmlCfdiAuditRecordDto>>> GetXmlCfdiAuditsAsync(int companyId);
    Task<Result<XmlCfdiAuditRecordDto>> IngestXmlCfdiAuditAsync(IngestXmlCfdiAuditRequest request, int companyId);
    Task<Result<XmlCfdiAuditRecordDto>> ReconcileSatCancellationAsync(ReconcileSatCancellationRequest request, int companyId);

    Task<Result<List<FiscalTaxMasterDto>>> GetFiscalTaxesAsync(int companyId);
    Task<Result<FiscalTaxMasterDto>> CreateFiscalTaxAsync(CreateFiscalTaxMasterRequest request, int companyId);

    Task<Result<StagedImssConfrontaPreviewDto>> StageImssConfrontaExcelAsync(StageImssConfrontaExcelRequest request, int companyId);
    Task<Result<StagedImssConfrontaPreviewDto>> GetStagedImssConfrontaPreviewAsync(string token, int companyId);
    Task<Result<ConfirmStagedImssConfrontaResultDto>> ConfirmStagedImssConfrontaAsync(string token, int companyId, string user);
    Task<Result<string>> DeleteStagedImssConfrontaAsync(string token, int companyId, string user);
    Task<Result<GenericLayoutUploadResultDto>> ExecuteGenericLayoutUploadAsync(ExecuteGenericLayoutUploadRequest request, int companyId);
    Task<Result<IReadOnlyList<CatalogLayoutDownloadItemDto>>> GetCatalogLayoutDownloadsAsync(int companyId);
    Task<Result<CatalogLayoutExecutionResultDto>> ExecuteCatalogLayoutUploadAsync(ExecuteCatalogLayoutRequest request, int companyId);

    // Sub-lot D-01.193: L1045 brwReporteCalculo2021.aspx
    Task<Result<Vortex.Application.Dtos.OperatorAnnualTaxCalculationReportResultLegacyDto>> QueryOperatorAnnualTaxCalculationReportLegacyAsync(int companyId, int? fiscalYear = null, string? operatorSearch = null, System.Threading.CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.SaveOperatorAnnualTaxCalculationsResultLegacyDto>> SaveOperatorAnnualTaxCalculationsLegacyAsync(Vortex.Application.Dtos.SaveOperatorAnnualTaxCalculationsLegacyRequest request, System.Threading.CancellationToken ct = default);

    // Sub-lot D-01.196: L1060-L1063 Confronta Infonavit, Empleados y Movimientos IMSS/SUA
    Task<Result<Vortex.Application.Dtos.InfonavitConfrontaReportResultLegacyDto>> QueryInfonavitConfrontaReportLegacyAsync(int companyId, int? fiscalYear = null, int? monthNumber = null, System.Threading.CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.EmployeeConfrontaReportResultLegacyDto>> QueryEmployeeConfrontaReportLegacyAsync(int companyId, int? batchId = null, string? employeeSearch = null, System.Threading.CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.MovementConfrontaReportResultLegacyDto>> QueryMovementConfrontaReportLegacyAsync(int companyId, System.DateTime? startDateUtc = null, System.DateTime? endDateUtc = null, string? movementType = null, System.Threading.CancellationToken ct = default);

    // Sub-lot D-01.197: L1064-L1068 Confronta Nombres, NSS, Salarios, Fonacot y Valor Descuento
    Task<Result<Vortex.Application.Dtos.EmployeeConfrontaReportResultLegacyDto>> QueryDomainConfrontaReportLegacyAsync(int companyId, string domainCategory, string? employeeSearch = null, System.Threading.CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.FonacotConfrontaReportResultLegacyDto>> QueryFonacotConfrontaReportLegacyAsync(int companyId, string? employeeSearch = null, System.Threading.CancellationToken ct = default);
}
