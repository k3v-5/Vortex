using System;

namespace Vortex.Application.Dtos;

public record InvoiceFactoringNettingCxpCreditNoteWave24Request(
    int CompanyId,
    string DocumentKind,
    string Folio,
    string? PaymentMethodCode,
    decimal TotalAmount,
    DateTime PostingDateUtc,
    bool IsUsaInvoice = false,
    bool AllowsUsaBilling = true,
    bool IsPayableCxp = false,
    string? CfdiUuid = null);

public record PayrollSeveranceTablesTreasuryWave24Request(
    int CompanyId,
    string ModuleKind,
    int EmployeeId,
    string ConceptCode,
    decimal AmountOrRate);

public record WorkshopOrderFamilyExternalCxpWave24Request(
    int CompanyId,
    string OrderKind,
    string Folio,
    int UnitId,
    decimal EstimatedCost);

public record GovernanceSatBlacklistLabelFormulaWave24Request(
    int CompanyId,
    string CatalogKind,
    string Code,
    string Title);

public record AssignmentOrderCreateUpdateWave24Request(
    int CompanyId,
    string OrderFolio,
    string Origin,
    string Destination,
    string ServiceType = "SENCILLO");
