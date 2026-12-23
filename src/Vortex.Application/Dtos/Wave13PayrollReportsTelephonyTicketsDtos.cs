using System.Collections.Generic;

namespace Vortex.Application.Dtos;

public record WorkerStampingRequirementWave13Dto(
    int EmployeeId,
    string EmployeeNumber,
    string FullName,
    string Rfc,
    string Curp,
    string PostalCode,
    string Status,
    bool MeetsStampingMinimum,
    string MissingFields);

public record SavingsLoanRequestPickWave13Dto(
    int LoanId,
    string LoanFolio,
    int EmployeeId,
    string EmployeeFullName,
    decimal PrincipalAmount,
    decimal TotalAmountPayable,
    string LoanType);

public record ManageUserReportAssignmentWave13Request(
    int CompanyId,
    int ReportDefinitionId,
    string TargetUserName,
    bool Assign);

public record UserReportAssignmentWave13Dto(
    int ReportDefinitionId,
    string Name,
    string ReportTitle,
    string Status,
    bool IsAssigned);

public record ClientStampingRequirementWave13Dto(
    int BeneficiaryId,
    string BeneficiaryCode,
    string LegalName,
    string TaxId,
    bool MeetsStampingMinimum,
    string MissingFields);

public record TelephonyCatalogItemWave13Dto(
    int ItemId,
    string CatalogKind,
    string CodeOrSerial,
    string Description,
    string Status);

public record AssignTelephonyAccessoriesWave13Request(
    int CompanyId,
    int AssignmentId,
    IReadOnlyList<int> AccessoryIds);

public record TicketMonitorOrCloseWave13Request(
    int CompanyId,
    int TicketId,
    string ActionType,
    string CommentOrReason,
    int? RatingScore = null);

public record TicketMonitorResultWave13Dto(
    int TicketId,
    string TicketFolio,
    string Status,
    int RatingScore,
    string Message);
