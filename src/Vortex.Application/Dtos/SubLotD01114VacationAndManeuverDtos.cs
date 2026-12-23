using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

public sealed record VacationNonTakenPayrollSettlementDto(
    int Id,
    int CompanyId,
    int EmployeeId,
    string EmployeeNumber,
    string EmployeeFullName,
    int? VacationPeriodId,
    string? VacationPeriodLabel,
    int? PayrollCompanyPeriodId,
    string? PayrollPeriodCode,
    string SettlementFolio,
    DateTime PaymentDateUtc,
    int DaysPaid,
    decimal DailySalarySnapshot,
    decimal BasePayAmount,
    decimal VacationBonusAmount,
    decimal TotalPaidAmount,
    string PayPeriodicity,
    string? Notes,
    string Status);

public sealed record VacationNonTakenWorkerSummaryDto(
    int EmployeeId,
    string EmployeeNumber,
    string EmployeeFullName,
    string PayPeriodicity,
    decimal DailySalary,
    int? ActiveVacationPeriodId,
    string? ActiveVacationPeriodLabel,
    int EntitledDays,
    decimal TakenDays,
    int NonTakenPaidDays,
    decimal RemainingDays,
    IReadOnlyList<VacationNonTakenPayrollSettlementDto> History);

public sealed record SaveVacationNonTakenPayrollRequest(
    int CompanyId,
    int EmployeeId,
    int? VacationPeriodId,
    DateTime PaymentDateUtc,
    int DaysPaid,
    decimal DailySalaryOverride = 0m,
    string? Notes = null,
    string? ActorUser = null);

public sealed record DeleteVacationNonTakenPayrollRequest(
    int CompanyId,
    int Id,
    string? ActorUser = null);

public sealed record FieldManeuverVendorDefaultDto(
    int DefaultVendorId,
    string DefaultVendorName);

public sealed record FieldManeuverVerificationDto(
    int Id,
    string Folio,
    bool IsEditable,
    bool IsAuthorized,
    bool IsCancelled,
    string Status);

public sealed record SaveFieldManeuverVoucherLegacyRequest(
    int Id,
    int CompanyId,
    int VendorId,
    string? VendorName,
    bool RelatedToTrip,
    int? TripAssignmentOrderId,
    string? TripFolio,
    int? TractorUnitId,
    string? TractorUnitCode,
    int DriverEmployeeId,
    string? DriverFullName,
    int? RequestingDriverId,
    string? RequestingDriverFullName,
    DateTime VoucherDateUtc,
    decimal Amount,
    string BaseLocationCode = "MTY",
    string? Comments = null,
    string? ActorUser = null);

public sealed record YardContainerManeuverVoucherDto(
    int Id,
    int CompanyId,
    int? OperatingBaseId,
    string? OperatingBaseName,
    int? CustomerShippingOrderId,
    int? EmployeeId,
    string BookingReference,
    string ContainerNumber,
    string? Seals,
    DateTime? OrderDateUtc,
    DateTime VoucherDateUtc,
    int VendorId,
    string VendorName,
    string? ExternalOperatorName,
    string? Observations,
    bool IsReconciledToInvoice,
    string Status);

public sealed record SaveYardContainerManeuverVoucherRequest(
    int Id,
    int CompanyId,
    int? OperatingBaseId,
    int? CustomerShippingOrderId,
    int? EmployeeId,
    string BookingReference,
    string ContainerNumber,
    string? Seals,
    DateTime? OrderDateUtc,
    DateTime VoucherDateUtc,
    int VendorId,
    string? VendorName,
    string? ExternalOperatorName,
    string? Observations,
    string? ActorUser = null);

public sealed record DeleteYardContainerManeuverVoucherRequest(
    int CompanyId,
    int Id,
    string? ActorUser = null);
