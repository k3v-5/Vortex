using System.Collections.Concurrent;

namespace Vortex.Infrastructure.Data;

public partial class SqlProcedureExecutor
{
    private static readonly IReadOnlyDictionary<string, (string Schema, string ViewName, string[] Columns)> _operationalBrowserViews =
        new Dictionary<string, (string Schema, string ViewName, string[] Columns)>(StringComparer.OrdinalIgnoreCase)
        {
            ["Fleet.AssignmentOrders"] = (
                "Fleet",
                "vw_AssignmentOrders_Browser",
                [
                    "Id", "CompanyId", "CompanyName", "CompanyCode", "Serie", "Folio", "Status",
                    "TripType", "Origin", "Destination", "UnitId", "UnitEconomicNumber", "UnitPlate",
                    "UnitBrand", "PrimaryDriverId", "DriverEmployeeNumber", "DriverFullName",
                    "Trailer1Number", "Trailer2Number", "ScheduledDeparture", "ScheduledArrival",
                    "ActualDeparture", "ActualArrival", "CartaPorteFolio", "CartaPorteStatus",
                    "EvidencesStatus", "CreatedAtUtc", "CreatedBy", "UpdatedAtUtc", "IsDeleted"
                ]),
            ["Fleet.Units"] = (
                "Fleet",
                "vw_Units_Browser",
                [
                    "Id", "CompanyId", "CompanyName", "CompanyCode", "EconomicNumber", "Vin", "Plate",
                    "Brand", "ModelYear", "UnitType", "Status", "CirculationCardNumber", "TenenciaYear",
                    "TransponderNumber", "ReserveDieselLiters", "InsurancePolicyNumber",
                    "InsuranceCompanyName", "InsuranceExpirationDateUtc", "InsuranceStatus",
                    "VerificationFolio", "VerificationDateUtc", "VerificationStatus",
                    "CreatedAtUtc", "CreatedBy", "UpdatedAtUtc", "IsDeleted"
                ]),
            ["Billing.Invoices"] = (
                "Billing",
                "vw_Invoices_Browser",
                [
                    "Id", "CompanyId", "IssuerBusinessName", "CompanyCode", "Serie", "Folio",
                    "InvoiceType", "Status", "IssueDateUtc", "PaymentForm", "PaymentMethod",
                    "Currency", "ExchangeRate", "ExpeditionPlace", "ClientId", "ClientRfc",
                    "ClientBusinessName", "AssignmentOrderId", "Subtotal", "Discount", "TaxIvaAmount",
                    "RetentionIvaAmount", "Total", "FiscalUuid", "StampedAtUtc", "CancellationStatus",
                    "CreatedAtUtc", "CreatedBy", "UpdatedAtUtc", "IsDeleted"
                ]),
            ["Treasury.TripSettlements"] = (
                "Treasury",
                "vw_TripSettlements_Browser",
                [
                    "Id", "CompanyId", "CompanyName", "Folio", "AssignmentOrderId", "AssignmentOrderFolio",
                    "TripOrigin", "TripDestination", "AssignmentStatus", "OperatorId", "OperatorCode",
                    "OperatorName", "UnitId", "UnitEconomicNumber", "UnitPlate", "UnitBrand",
                    "SettlementDateUtc", "Status", "InitialOdometerKm", "FinalOdometerKm",
                    "RouteDescription", "BaseFreightAmount", "TotalBonusesAmount", "TotalExpensesAmount",
                    "TotalAdvancesAmount", "FuelDeductionAmount", "OtherDeductionsAmount",
                    "NetAmountToPay", "PaidAtUtc", "CreatedAtUtc", "IsDeleted"
                ]),
            ["Workshop.WorkOrders"] = (
                "Workshop",
                "vw_WorkOrders_Browser",
                [
                    "Id", "CompanyId", "CompanyName", "Folio", "OrderType", "Status", "UnitId",
                    "UnitEconomicNumber", "UnitPlate", "UnitBrand", "UnitType", "WorkshopId",
                    "WorkshopName", "Mileage", "FailureReported", "Comments", "LaborCost",
                    "PartsCost", "EstimatedCost", "RequiresApproval", "IsApproved", "ApprovedBy",
                    "ApprovedAtUtc", "CreatedAtUtc", "CreatedBy", "UpdatedAtUtc", "IsDeleted"
                ]),
            ["Treasury.BankMovements"] = (
                "Treasury",
                "vw_BankMovements_Browser",
                [
                    "Id", "CompanyId", "CompanyName", "BankAccountId", "BankName", "AccountNumber",
                    "Clabe", "BankAccountAlias", "MovementFolio", "MovementType", "Category",
                    "Amount", "Currency", "ExchangeRate", "MovementDateUtc", "Status", "Concept",
                    "ReferenceNumber", "BeneficiaryOrClientName", "BeneficiaryRfc",
                    "RelatedInvoiceId", "RelatedTripSettlementId", "CreatedAtUtc", "IsDeleted"
                ]),
            ["Master.PurchaseOrders"] = (
                "Master",
                "vw_PurchaseOrders_Browser",
                [
                    "Id", "CompanyId", "CompanyName", "Folio", "OrderDateUtc", "PromisedDeliveryDateUtc",
                    "Status", "SupplierId", "SupplierName", "RequesterId", "RequesterName",
                    "WarehouseId", "WarehouseName", "Destination", "Currency", "ExchangeRate", "Notes",
                    "Subtotal", "Tax", "Total", "RequiresApproval", "IsApproved", "ApprovedBy",
                    "ApprovedAtUtc", "CreatedAtUtc", "CreatedBy", "IsDeleted"
                ]),
            ["Payroll.Employees"] = (
                "Payroll",
                "vw_Employees_Browser",
                [
                    "Id", "CompanyId", "CompanyName", "EmployeeNumber", "FullName", "Rfc", "Curp",
                    "Email", "Phone", "JobTitle", "Status", "HireDate", "Department", "Position",
                    "ContractType", "ShiftType", "PaymentFrequency", "DailySalary", "MonthlySalary",
                    "BankName", "Clabe", "CreatedAtUtc", "CreatedBy", "IsDeleted"
                ]),
        };

    private static void PreseedOperationalViewMetadata()
    {
        foreach (var (_, view) in _operationalBrowserViews)
        {
            RegisterTableInMap(view.Schema, view.ViewName);
            var colSet = _tableColumnsMap.GetOrAdd(
                $"{view.Schema}.{view.ViewName}",
                _ => new HashSet<string>(StringComparer.OrdinalIgnoreCase));
            foreach (var column in view.Columns)
                colSet.Add(column);
        }
    }

    private static bool TryResolveOperationalBrowserView(
        string schema,
        string table,
        out string viewSchema,
        out string viewTable)
    {
        if (_operationalBrowserViews.TryGetValue($"{schema}.{table}", out var view))
        {
            viewSchema = view.Schema;
            viewTable = view.ViewName;
            return true;
        }

        viewSchema = schema;
        viewTable = table;
        return false;
    }
}
