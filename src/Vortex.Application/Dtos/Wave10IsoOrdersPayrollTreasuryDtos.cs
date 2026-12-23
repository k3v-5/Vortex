using System;

namespace Vortex.Application.Dtos;

public record IsoHierarchyItemWave10Dto(int Id, string HierarchyCode, string LevelName, string ProcessArea);
public record IsoDocTypeItemWave10Dto(int Id, string TypeCode, string TypeName, int HierarchyRank);
public record IsoRetentionPolicyItemWave10Dto(int Id, string PolicyCode, string PolicyName, int ActiveArchiveYears, int InactiveArchiveYears, string FinalDispositionMethod);
public record IsoControllerContactWave10Dto(int EmployeeId, string FullName, string JobTitle, string Email);

public record ManageOrderDocumentWave10Request(
    int CompanyId,
    int FreightOrderId,
    string DocumentTypeName,
    string FileName,
    string StorageUrl,
    bool IsDelete = false,
    int? AttachmentId = null,
    string PerformedBy = "SYSTEM");

public record UpdateOrderRequiredEquipmentWave10Request(
    int CompanyId,
    int FreightOrderId,
    string RequiredEquipmentSpec,
    bool RemoveSpec = false,
    string PerformedBy = "SYSTEM");

public record UpdatePermisionarioUnitEcoWave10Request(
    int CompanyId,
    int UnitId,
    string NewEconomicNumber,
    string PerformedBy = "SYSTEM");

public record ToggleEnterpriseKpiChartWave10Request(
    int CompanyId,
    string ChartCode,
    bool Enabled,
    string PerformedBy = "SYSTEM");

public record UpdateScheduledDeductionWave10Request(
    int CompanyId,
    int EmployeeSavingsAccountId,
    decimal NewScheduledAmount,
    string PerformedBy = "SYSTEM");

public record EditBankMovementWave10Request(
    int CompanyId,
    int BankMovementId,
    decimal NewAmount,
    string Concept,
    string ReferenceNumber,
    string PerformedBy = "SYSTEM");
