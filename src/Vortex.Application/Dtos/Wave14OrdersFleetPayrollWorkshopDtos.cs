using System;

namespace Vortex.Application.Dtos;

public record ManagePendingOrderCcpDocWave14Request(
    int CompanyId,
    int FreightOrderId,
    string ActionType,
    string DocumentTypeName,
    string FileName,
    decimal? UpdatedKm = null,
    string? CarrierRfc = null,
    int? AttachmentId = null);

public record ControlDeskAttachmentWave14Request(
    int CompanyId,
    int AttachmentId,
    bool Verify,
    int PageCount = 1,
    string? Notes = null);

public record UpdateUnitAttachmentValidityWave14Request(
    int CompanyId,
    int AttachmentId,
    DateTime? ExpirationDateUtc,
    string ValidationStatus,
    string? Notes = null);

public record WorkerLookupItemWave14Dto(
    int EmployeeId,
    string EmployeeNumber,
    string FullName,
    string JobTitle,
    string Status,
    string? Rfc);

public record SavingsWorkerLookupWave14Dto(
    int SavingsAccountId,
    int EmployeeId,
    string AccountNumber,
    string EmployeeFullName,
    decimal AccumulatedSavings,
    decimal OutstandingLoanBalance,
    string Status);

public record AssignWorkshopTaskWorkerWave14Request(
    int CompanyId,
    int WorkOrderId,
    int TaskId,
    int WorkerEmployeeId,
    string WorkerFullName,
    bool IsRemove = false);

public record AssignRequisitionReceiverWave14Request(
    int CompanyId,
    int RequisitionId,
    string ReceiverName,
    bool ClearAssignment = false);
