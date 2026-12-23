using System.Text.Json;
using Vortex.Domain.Screens;

namespace Vortex.Infrastructure.Services;

public sealed partial class CanonicalScreenRegistry
{
    private static CanonicalScreenRegistry CreateDefaultRegistry()
    {
        var registry = new CanonicalScreenRegistry();

        var catalogPath = LocateCatalogPath();
        if (catalogPath != null && File.Exists(catalogPath))
        {
            try
            {
                using var stream = File.OpenRead(catalogPath);
                using var doc = JsonDocument.Parse(stream);
                if (doc.RootElement.TryGetProperty("screens", out var screensElement) &&
                    screensElement.ValueKind == JsonValueKind.Array)
                {
                    foreach (var screen in screensElement.EnumerateArray())
                    {
                        var key = screen.TryGetProperty("key", out var k) ? k.GetString() : null;
                        var stdName = screen.TryGetProperty("standardName", out var sn) ? sn.GetString() : null;
                        var domain = screen.TryGetProperty("domain", out var d) ? d.GetString() : null;
                        var type = screen.TryGetProperty("type", out var t) ? t.GetString() : null;
                        var legacyScreen = screen.TryGetProperty("legacyScreen", out var ls) ? ls.GetString() : null;
                        var storedProcedure = screen.TryGetProperty("storedProcedure", out var sp) ? sp.GetString() : null;
                        var standardStoredProcedure = screen.TryGetProperty("standardStoredProcedure", out var ssp) ? ssp.GetString() : null;
                        var legacyStoredProcedure = screen.TryGetProperty("legacyStoredProcedure", out var lsp) ? lsp.GetString() : null;
                        var modernEntity = screen.TryGetProperty("modernEntity", out var me) ? me.GetString() : null;

                        if (!string.IsNullOrWhiteSpace(key) &&
                            !string.IsNullOrWhiteSpace(stdName) &&
                            !string.IsNullOrWhiteSpace(domain) &&
                            !string.IsNullOrWhiteSpace(type))
                        {
                            registry.Register(new CanonicalScreenDefinition(
                                Key: key,
                                StandardName: stdName,
                                Domain: domain,
                                FunctionalType: type,
                                LegacyScreen: legacyScreen,
                                StoredProcedure: storedProcedure,
                                StandardStoredProcedure: standardStoredProcedure,
                                LegacyStoredProcedure: legacyStoredProcedure,
                                ModernEntity: modernEntity));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Fallback to in-memory core screens when running in isolated test environments
                System.Diagnostics.Debug.WriteLine($"CanonicalScreenRegistry catalog load fallback: {ex.Message}");
            }
        }

        RegisterCoreFallbackScreens(registry);
        RegisterMissingDomainScreens(registry);
        RegisterCrossCompatibilityAliases(registry);

        return registry;
    }

    private static void RegisterCrossCompatibilityAliases(CanonicalScreenRegistry registry)
    {
        registry.RegisterAlias("ordenes-servicio", "Workshop.MaintenanceOrderBrowser");
        registry.RegisterAlias("brwOrdenServicio.aspx", "Workshop.MaintenanceOrderBrowser");
        registry.RegisterAlias("brwOrdenServicio", "Workshop.MaintenanceOrderBrowser");
        registry.RegisterAlias("work-orders", "Workshop.WorkOrderBrowser");
        registry.RegisterAlias("ordenes-trabajo", "Workshop.WorkOrderBrowser");
        registry.RegisterAlias("Workshop.WorkOrderBrowser", "Workshop.WorkOrderBrowser");
        registry.RegisterAlias("assignment-orders", "Fleet.AssignmentOrderBrowser");
        registry.RegisterAlias("invoices", "Billing.CfdiInvoiceBrowser");
        registry.RegisterAlias("Billing.CfdiInvoiceBrowser", "Billing.CfdiInvoiceBrowser");
        registry.RegisterAlias("purchase-orders", "Workshop.PurchaseOrderBrowser");
        registry.RegisterAlias("trip-logistics", "Fleet.TripLogisticsBrowser");
        registry.RegisterAlias("Fleet.TripLogisticsBrowser", "Fleet.TripLogisticsBrowser");
        registry.RegisterAlias("settlements", "Payroll.TripSettlementBrowser");
        registry.RegisterAlias("Payroll.TripSettlementBrowser", "Payroll.TripSettlementBrowser");
        registry.RegisterAlias("petty-cash", "Treasury.PettyCashFundBrowser");
        registry.RegisterAlias("dispatch", "Fuel.FuelDispatchBrowser");
        registry.RegisterAlias("tanks", "Fuel.BulkStorageTankBrowser");
        registry.RegisterAlias("loans", "Payroll.EmployeePersonalLoanBrowser");
        registry.RegisterAlias("employees", "Payroll.EmployeeBrowser");
        registry.RegisterAlias("accounts", "Treasury.BankAccountBrowser");
        registry.RegisterAlias("reconciliation", "Treasury.BankReconciliationBrowser");
        registry.RegisterAlias("customers", "Commercial.CustomerBrowser");
        registry.RegisterAlias("agreements", "Commercial.CommercialAgreementBrowser");
        registry.RegisterAlias("companies", "Master.CompanyBrowser");
        registry.RegisterAlias("tenant-rules", "Master.TenantBusinessRuleBrowser");
        registry.RegisterAlias("users", "Master.UserBrowser");
        registry.RegisterAlias("units", "Fleet.UnitBrowser");
        registry.RegisterAlias("trailers", "Fleet.TrailerBrowser");
        registry.RegisterAlias("routes", "Fleet.RouteBrowser");
        registry.RegisterAlias("tires", "Workshop.TireAssetBrowser");
        registry.RegisterAlias("payment-complements", "Billing.PaymentComplementBrowser");
        registry.RegisterAlias("credit-notes", "Billing.CreditNoteBrowser");

        registry.RegisterAlias("facturacion-cfdi", "Billing.BillingReportBrowser");
        registry.RegisterAlias("brwFacturacion.aspx", "Billing.BillingReportBrowser");
        registry.RegisterAlias("brwFacturacion", "Billing.BillingReportBrowser");
        registry.RegisterAlias("liquidacion-viajes", "Treasury.TripsettlementBrowser");
        registry.RegisterAlias("brwLiquidacion.aspx", "Treasury.TripsettlementBrowser");
        registry.RegisterAlias("cargas-combustible", "Treasury.FuelloadBrowser");
        registry.RegisterAlias("Fuel.FuelLoadBrowser", "Treasury.FuelloadBrowser");
        registry.RegisterAlias("brwCargasCombustible.aspx", "Treasury.FuelloadBrowser");
        registry.RegisterAlias("PickSubLineas.aspx", "Master.BusinessSubLineLookup");
        registry.RegisterAlias("PickSubLineas", "Master.BusinessSubLineLookup");
        registry.RegisterAlias("usp_Workshop_MaintenanceOrder_List", "Workshop.MaintenanceOrderBrowser");
        registry.RegisterAlias("usp_Billing_BillingReport_List", "Billing.BillingReportBrowser");
        registry.RegisterAlias("usp_Treasury_Tripsettlement_List", "Treasury.TripsettlementBrowser");
        registry.RegisterAlias("usp_Treasury_Fuelload_List", "Treasury.FuelloadBrowser");
        registry.RegisterAlias("usp_Master_BusinessSubLine_Pick", "Master.BusinessSubLineLookup");

        registry.RegisterProcedureMapping("stp_Unidades_List_v1", "usp_Fleet_Unit_Pick");
        registry.RegisterProcedureMapping("stp_Unidades_List_v3", "usp_Fleet_Unit_Pick");
        registry.RegisterProcedureMapping("stp_Operadores_List_v1", "usp_Fleet_Operator_Pick");
        registry.RegisterProcedureMapping("stp_Trabajadores_Operadores_List_v2", "usp_Fleet_Operator_Pick");
        registry.RegisterProcedureMapping("stp_WorkOrder_Browser_v1", "usp_Workshop_MaintenanceOrder_List");
        registry.RegisterProcedureMapping("stp_Facturacion_List_v2", "usp_Billing_BillingReport_List");
        registry.RegisterProcedureMapping("stp_CuentasContables_List_v1", "usp_Treasury_Account_Pick");
        registry.RegisterProcedureMapping("stp_CuentasContables_List_2", "usp_Treasury_Account_Pick");
        registry.RegisterProcedureMapping("stp_Productos_SalidaAlmacen1_v5", "usp_Workshop_WarehouseDispatch_List");
        registry.RegisterProcedureMapping("stp_OrdenAsignacion_List", "usp_Fleet_AssignmentOrder_List");
        registry.RegisterProcedureMapping("stp_OrdenAsignacion_List_v8", "usp_Fleet_AssignmentOrder_List");
        registry.RegisterProcedureMapping("stp_OrdenesAsignacion_List_v8", "usp_Fleet_AssignmentOrder_List");
        registry.RegisterProcedureMapping("stp_OrdenesAsignacion_List_v2", "usp_Fleet_AssignmentOrder_List");
        registry.RegisterProcedureMapping("stp_OrdenesAsignacion_Guardar_v2", "usp_Fleet_AssignmentOrder_Insert");
        registry.RegisterProcedureMapping("stp_Rutas_SelectPick", "usp_Fleet_Route_List");
        registry.RegisterProcedureMapping("stp_CargasDiesel_Browser_v1", "usp_Treasury_Fuelload_List");
        registry.RegisterProcedureMapping("stp_ConceptosDeduccionSAT_List_v1", "usp_Payroll_SatDeduction_Pick");
        registry.RegisterProcedureMapping("stp_Gastos_Autorizacion_List_v2", "usp_Treasury_ExpenseAuthorization_List");
        registry.RegisterProcedureMapping("stp_Liquidacion_Browser_v1", "usp_Treasury_Tripsettlement_List");
        registry.RegisterProcedureMapping("stp_SubLineasNegocio_List_v1", "usp_Master_BusinessSubLine_Pick");
        registry.RegisterProcedureMapping("stp_Almacenes_list", "usp_Master_Warehouse_Pick");
        registry.RegisterProcedureMapping("stp_Listado_Modulos_v1", "usp_Master_Module_List");
        registry.RegisterProcedureMapping("stp_AreaTrabajo_Select_v2", "usp_Master_WorkArea_GetById");
        registry.RegisterProcedureMapping("stp_AreaTrabajo_Guardar_v2", "usp_Master_WorkArea_Save");
        registry.RegisterProcedureMapping("stp_AreaTrabajo_List_v1", "usp_Master_WorkArea_List");
        registry.RegisterProcedureMapping("stp_MonitoreoUnidades_Remolques", "usp_Fleet_UnitTrailerTracking_List");
        registry.RegisterProcedureMapping("stp_Beneficiarios_Filtra9", "usp_Master_Beneficiary_Lookup");
        registry.RegisterProcedureMapping("stp_PickOrdenesMtto_Select_V6", "usp_Workshop_MaintenanceOrder_Lookup");
    }

    private static string? LocateCatalogPath()
    {
        var current = AppContext.BaseDirectory;
        while (!string.IsNullOrEmpty(current))
        {
            var candidate = Path.Combine(current, "scripts", "migration_catalog.json");
            if (File.Exists(candidate))
                return candidate;

            var parent = Directory.GetParent(current);
            if (parent == null || parent.FullName == current)
                break;
            current = parent.FullName;
        }

        current = Directory.GetCurrentDirectory();
        while (!string.IsNullOrEmpty(current))
        {
            var candidate = Path.Combine(current, "scripts", "migration_catalog.json");
            if (File.Exists(candidate))
                return candidate;

            var parent = Directory.GetParent(current);
            if (parent == null || parent.FullName == current)
                break;
            current = parent.FullName;
        }

        return null;
    }
}
