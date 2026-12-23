using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos
{
    public record CreateTollBoothRequest(
        string BoothCode,
        string BoothName,
        string HighwayRoute,
        string HighwaySegment,
        string ConcessionaireName,
        string ConcessionaireRfc,
        decimal Latitude,
        decimal Longitude,
        decimal KilometerMarker,
        decimal RateAxles2,
        decimal RateAxles3,
        decimal RateAxles5,
        decimal RateAxles6,
        decimal RateAxles8,
        decimal RateAxles9,
        decimal VatRate,
        string IaveSctCode
    );

    public record RegisterVehicleTollTagRequest(
        int UnitId,
        string EconomicNumber,
        string TagProvider,
        string TagCardNumber,
        string AccountNumber,
        string TagModality,
        decimal CreditLimitAmount,
        string SystemNotes
    );

    public record RecordTollCrossingRequest(
        int VehicleTollTagId,
        string TagCardNumber,
        int UnitId,
        string EconomicNumber,
        int? OperatorId,
        string OperatorName,
        int? TripAssignmentId,
        string TripAssignmentFolio,
        int? TollBoothId,
        string BoothCode,
        string BoothName,
        string LaneNumber,
        DateTime CrossingTimestampUtc,
        int BilledAxlesCount,
        decimal ExpectedAmount,
        decimal ChargedAmount,
        string PaymentMethod,
        string AuthorizationFolio,
        string TagProvider,
        bool IsAuthorizedRoute
    );

    public record CreateManeuverVoucherRequest(
        string TripAssignmentFolio,
        int UnitId,
        string EconomicNumber,
        int OperatorId,
        string OperatorName,
        string ManeuverType,
        string LocationFacilityName,
        string CityAndState,
        int? VendorId,
        string VendorName,
        string VendorRfc,
        decimal SubtotalAmount,
        decimal VatAmount,
        decimal VatWithholdingAmount,
        decimal TotalAmount,
        bool BillToCustomer,
        string CustomerInvoiceFolio,
        string AuthorizedBy,
        string EvidencePhotoUrl,
        string IntermodalContainerNumber
    );

    public record RunTollInvoiceReconciliationRequest(
        string TagProvider,
        string SupplierInvoiceFolio,
        string SupplierInvoiceUuid,
        DateTime InvoiceDateUtc,
        DateTime PeriodStartDateUtc,
        DateTime PeriodEndDateUtc,
        decimal TotalInvoiceAmount,
        string ResolutionNotes
    );

    public record TollBoothDto(
        int Id,
        int CompanyId,
        string BoothCode,
        string BoothName,
        string HighwayRoute,
        string HighwaySegment,
        string ConcessionaireName,
        string ConcessionaireRfc,
        decimal Latitude,
        decimal Longitude,
        decimal KilometerMarker,
        decimal RateAxles2,
        decimal RateAxles3,
        decimal RateAxles5,
        decimal RateAxles6,
        decimal RateAxles8,
        decimal RateAxles9,
        decimal VatRate,
        bool RequiresTaxInvoice,
        string IaveSctCode,
        string Status
    );

    public record VehicleTollTagDto(
        int Id,
        int CompanyId,
        int UnitId,
        string EconomicNumber,
        string TagProvider,
        string TagCardNumber,
        string AccountNumber,
        string TagModality,
        decimal CurrentBalanceAmount,
        decimal CreditLimitAmount,
        DateTime AssignedDateUtc,
        string Status,
        string SystemNotes
    );

    public record TollCrossingTransactionDto(
        int Id,
        int CompanyId,
        string TransactionFolio,
        int VehicleTollTagId,
        string TagCardNumber,
        int UnitId,
        string EconomicNumber,
        int? OperatorId,
        string OperatorName,
        int? TripAssignmentId,
        string TripAssignmentFolio,
        int? TollBoothId,
        string BoothCode,
        string BoothName,
        string LaneNumber,
        DateTime CrossingTimestampUtc,
        int BilledAxlesCount,
        decimal ExpectedAmount,
        decimal ChargedAmount,
        decimal VarianceAmount,
        string PaymentMethod,
        string AuthorizationFolio,
        string TagProvider,
        string AuditStatus,
        string AuditRemarks,
        int? TollInvoiceReconciliationId,
        DateTime CreatedAtUtc
    );

    public record LoadingUnloadingManeuverVoucherDto(
        int Id,
        int CompanyId,
        string VoucherFolio,
        string TripAssignmentFolio,
        int UnitId,
        string EconomicNumber,
        int OperatorId,
        string OperatorName,
        string ManeuverType,
        string LocationFacilityName,
        string CityAndState,
        int? VendorId,
        string VendorName,
        string VendorRfc,
        decimal SubtotalAmount,
        decimal VatAmount,
        decimal VatWithholdingAmount,
        decimal TotalAmount,
        bool BillToCustomer,
        string CustomerInvoiceFolio,
        string AuthorizedBy,
        string Status,
        string EvidencePhotoUrl,
        string IntermodalContainerNumber,
        DateTime CreatedAtUtc
    );

    public record TollInvoiceReconciliationDto(
        int Id,
        int CompanyId,
        string ReconciliationFolio,
        string TagProvider,
        string SupplierInvoiceFolio,
        string SupplierInvoiceUuid,
        DateTime InvoiceDateUtc,
        DateTime PeriodStartDateUtc,
        DateTime PeriodEndDateUtc,
        int TotalCrossingsCount,
        decimal TotalExpectedAmount,
        decimal TotalInvoiceAmount,
        decimal DiscrepancyAmount,
        string Status,
        string ResolutionNotes,
        DateTime CreatedAtUtc
    );

    public record TollAndManeuverSummaryDto(
        int ActiveTollBoothsCount,
        int ActiveTagsCount,
        int MonthlyCrossingsCount,
        decimal MonthlyTollExpenseAmount,
        int MonthlyManeuversCount,
        decimal MonthlyManeuverExpenseAmount,
        int UnauthorizedCrossingsCount,
        decimal AxleDiscrepancyAmount
    );
}
