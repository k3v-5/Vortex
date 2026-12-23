using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

// ── L962-L965 & L967 brwPedidosPendientesAsignar_v3..v6 & Despacho ──

public sealed record DispatchComplianceOrderLegacyDto(
    int Id,
    int CompanyId,
    string OrderFolio,
    int ClientId,
    bool IsDelinquentClient,
    bool RequiresUsaInvoiceBeforeDispatch,
    bool HasUsaInvoice,
    string WorkerDocsStatus,
    bool UnitDocsExpired,
    bool UnitMissingInciso,
    bool MissingBookingRef,
    bool UnitPreventiveOverdue,
    bool OperatorMissingBaseLink,
    int PriorTripMissingDocsCount,
    bool SkipTimbradoOnDispatch,
    int? ConsolidatedTripId,
    string Operator1Name,
    string Operator2Name,
    string Trailer1Ref,
    string DispatchStatus,
    DateTime? ReembarqueInheritedAtUtc);

public sealed record SaveDispatchComplianceOrderLegacyRequest(
    int CompanyId,
    string OrderFolio,
    int ClientId,
    string Operator1Name,
    string Operator2Name = "",
    string Trailer1Ref = "CAJA-01",
    bool IsDelinquentClient = false,
    bool RequiresUsaInvoiceBeforeDispatch = false,
    bool HasUsaInvoice = true,
    string WorkerDocsStatus = "VIGENTE",
    bool UnitDocsExpired = false,
    bool UnitMissingInciso = false,
    bool MissingBookingRef = false,
    bool UnitPreventiveOverdue = false,
    bool OperatorMissingBaseLink = false,
    int PriorTripMissingDocsCount = 0,
    bool SkipTimbradoOnDispatch = false,
    string? User = null);

public sealed record ExecuteCompliantDispatchLegacyRequest(
    int CompanyId,
    int RecordId,
    bool ValidateInciso = true,
    bool ValidateBookingRef = true,
    bool ValidatePriorTripDocs = true,
    bool IsReembarque = false,
    string? User = null);

public sealed record ExecuteCompliantDispatchResultLegacyDto(
    int RecordId,
    string DispatchStatus,
    bool StampedCartaPorte,
    bool InheritedReembarqueFields,
    List<string> Warnings,
    string Message);

public sealed record GenerateConsolidatedMultiOrderTripLegacyRequest(
    int CompanyId,
    List<int> OrderRecordIds,
    string? User = null);

public sealed record GenerateConsolidatedMultiOrderTripResultLegacyDto(
    int ConsolidatedTripId,
    int OrdersLinkedCount,
    string Message);

// ── L966 brwPedidosPendientesAsignarPermisionarios.aspx ──

public sealed record CarrierPermitDispatchLegacyDto(
    int Id,
    int CompanyId,
    string OrderFolio,
    int CarrierBeneficiaryId,
    string CarrierName,
    bool HasRoutes,
    bool AllowUndefinedDates,
    DateTime PickupDateUtc,
    DateTime UnloadDateUtc,
    string PurchaseOrderRef,
    string InstructionLetterFolio,
    int? CarrierUnitAssignedId,
    bool CarrierXmlAttached,
    string InstructionStatus,
    int? AssignmentId);

public sealed record SaveCarrierPermitDispatchLegacyRequest(
    int CompanyId,
    string OrderFolio,
    int CarrierBeneficiaryId,
    string CarrierName,
    bool HasRoutes,
    bool AllowUndefinedDates,
    DateTime PickupDateUtc,
    DateTime UnloadDateUtc,
    string PurchaseOrderRef = "",
    string InstructionLetterFolio = "",
    bool CarrierXmlAttached = false,
    string? User = null);

public sealed record AssignInstructionLetterLegacyRequest(
    int CompanyId,
    int RecordId,
    string InstructionLetterFolio,
    string? User = null);
