using Vortex.Domain.Screens;

namespace Vortex.Infrastructure.Services;

public sealed partial class CanonicalScreenRegistry
{
    private static void RegisterCoreFallbackScreensPart1(CanonicalScreenRegistry registry)
    {
        // Fleet Core Screens
        registry.Register(new CanonicalScreenDefinition(
            Key: "ordenes-asignacion",
            StandardName: "Fleet.AssignmentOrderBrowser",
            Domain: "Fleet",
            FunctionalType: "Browser",
            LegacyScreen: "brwOrdenAsignacion.aspx",
            StoredProcedure: "usp_Fleet_AssignmentOrder_List",
            StandardStoredProcedure: "usp_Fleet_AssignmentOrder_List",
            LegacyStoredProcedure: "stp_OrdenesAsignacion_List_v2",
            ModernEntity: "AssignmentOrders"));

        registry.Register(new CanonicalScreenDefinition(
            Key: "abc-orden-asignacion",
            StandardName: "Fleet.AssignmentOrderManagement",
            Domain: "Fleet",
            FunctionalType: "Management",
            LegacyScreen: "abcOrdenAsignacion.aspx",
            StoredProcedure: "usp_Fleet_AssignmentOrder_Insert",
            StandardStoredProcedure: "usp_Fleet_AssignmentOrder_Insert",
            LegacyStoredProcedure: "stp_OrdenesAsignacion_Guardar_v2",
            ModernEntity: "AssignmentOrders"));

        registry.Register(new CanonicalScreenDefinition(
            Key: "units",
            StandardName: "Fleet.UnitBrowser",
            Domain: "Fleet",
            FunctionalType: "Browser",
            LegacyScreen: "brwUnidades.aspx",
            StoredProcedure: "usp_Fleet_Unit_List",
            StandardStoredProcedure: "usp_Fleet_Unit_List",
            LegacyStoredProcedure: "stp_Unidades_List_v1",
            ModernEntity: "Vehicles"));

        registry.Register(new CanonicalScreenDefinition(
            Key: "trailers",
            StandardName: "Fleet.TrailerBrowser",
            Domain: "Fleet",
            FunctionalType: "Browser",
            LegacyScreen: "brwRemolques.aspx",
            StoredProcedure: "usp_Fleet_Trailer_List",
            StandardStoredProcedure: "usp_Fleet_Trailer_List",
            LegacyStoredProcedure: "stp_MonitoreoUnidades_Remolques",
            ModernEntity: "Trailers"));

        registry.Register(new CanonicalScreenDefinition(
            Key: "routes",
            StandardName: "Fleet.RouteBrowser",
            Domain: "Fleet",
            FunctionalType: "Browser",
            LegacyScreen: "brwRutas.aspx",
            StoredProcedure: "usp_Fleet_Route_List",
            StandardStoredProcedure: "usp_Fleet_Route_List",
            LegacyStoredProcedure: "stp_Rutas_SelectPick",
            ModernEntity: "MasterRoutes"));

        registry.Register(new CanonicalScreenDefinition(
            Key: "trip-logistics",
            StandardName: "Fleet.TripLogisticsBrowser",
            Domain: "Fleet",
            FunctionalType: "Browser",
            LegacyScreen: "brwBitacoraTrafico.aspx",
            StoredProcedure: "usp_Fleet_TripLogistics_List",
            StandardStoredProcedure: "usp_Fleet_TripLogistics_List",
            LegacyStoredProcedure: "stp_OrdenAsignacion_List_v8",
            ModernEntity: "AssignmentOrders"));

        registry.Register(new CanonicalScreenDefinition(
            Key: "unidades-tracto",
            StandardName: "Fleet.UnitLookup",
            Domain: "Fleet",
            FunctionalType: "Lookup",
            LegacyScreen: "PickUnidades.aspx",
            StoredProcedure: "usp_Fleet_Unit_Pick",
            StandardStoredProcedure: "usp_Fleet_Unit_Pick",
            LegacyStoredProcedure: "stp_Unidades_List_v3",
            ModernEntity: "Vehicles"));

        registry.Register(new CanonicalScreenDefinition(
            Key: "operadores",
            StandardName: "Fleet.OperatorLookup",
            Domain: "Fleet",
            FunctionalType: "Lookup",
            LegacyScreen: "PickOperadores.aspx",
            StoredProcedure: "usp_Fleet_Operator_Pick",
            StandardStoredProcedure: "usp_Fleet_Operator_Pick",
            LegacyStoredProcedure: "stp_Trabajadores_Operadores_List_v2",
            ModernEntity: "Employees"));

        // Workshop Core Screens
        registry.Register(new CanonicalScreenDefinition(
            Key: "ordenes-mantenimiento",
            StandardName: "Workshop.MaintenanceOrderBrowser",
            Domain: "Workshop",
            FunctionalType: "Browser",
            LegacyScreen: "brwOrdenServicio.aspx",
            StoredProcedure: "usp_Workshop_MaintenanceOrder_List",
            StandardStoredProcedure: "usp_Workshop_MaintenanceOrder_List",
            LegacyStoredProcedure: "stp_WorkOrder_Browser_v1",
            ModernEntity: "WorkOrders"));

        registry.Register(new CanonicalScreenDefinition(
            Key: "purchase-orders",
            StandardName: "Workshop.PurchaseOrderBrowser",
            Domain: "Workshop",
            FunctionalType: "Browser",
            LegacyScreen: "brwOrdenCompraRefacciones.aspx",
            StoredProcedure: "usp_Workshop_PurchaseOrder_List",
            StandardStoredProcedure: "usp_Workshop_PurchaseOrder_List",
            LegacyStoredProcedure: "stp_Productos_SalidaAlmacen1_v5",
            ModernEntity: "PurchaseOrders"));

        registry.Register(new CanonicalScreenDefinition(
            Key: "salida-almacen",
            StandardName: "Workshop.WarehouseDispatchBrowser",
            Domain: "Workshop",
            FunctionalType: "Browser",
            LegacyScreen: "brwSalidaAlmacen.aspx",
            StoredProcedure: "usp_Workshop_WarehouseDispatch_List",
            StandardStoredProcedure: "usp_Workshop_WarehouseDispatch_List",
            LegacyStoredProcedure: "stp_Productos_SalidaAlmacen1_v5",
            ModernEntity: "WarehouseDispatches"));

        registry.Register(new CanonicalScreenDefinition(
            Key: "tires",
            StandardName: "Workshop.TireAssetBrowser",
            Domain: "Workshop",
            FunctionalType: "Browser",
            LegacyScreen: "brwLlantas.aspx",
            StoredProcedure: "usp_Workshop_TireAsset_List",
            StandardStoredProcedure: "usp_Workshop_TireAsset_List",
            LegacyStoredProcedure: "stp_Llantas_List_v1",
            ModernEntity: "TireAssets"));

        // Billing Core Screens
        registry.Register(new CanonicalScreenDefinition(
            Key: "reporte-facturacion",
            StandardName: "Billing.BillingReportBrowser",
            Domain: "Billing",
            FunctionalType: "Browser",
            LegacyScreen: "brwFacturacion.aspx",
            StoredProcedure: "usp_Billing_BillingReport_List",
            StandardStoredProcedure: "usp_Billing_BillingReport_List",
            LegacyStoredProcedure: "stp_Facturacion_List_v2",
            ModernEntity: "CustomerInvoices"));

        registry.Register(new CanonicalScreenDefinition(
            Key: "payment-complements",
            StandardName: "Billing.PaymentComplementBrowser",
            Domain: "Billing",
            FunctionalType: "Browser",
            LegacyScreen: "brwComplementosPago.aspx",
            StoredProcedure: "usp_Billing_PaymentComplement_List",
            StandardStoredProcedure: "usp_Billing_PaymentComplement_List",
            LegacyStoredProcedure: "stp_ComplementosPago_List_v1",
            ModernEntity: "CustomerInvoices"));

        registry.Register(new CanonicalScreenDefinition(
            Key: "credit-notes",
            StandardName: "Billing.CreditNoteBrowser",
            Domain: "Billing",
            FunctionalType: "Browser",
            LegacyScreen: "brwNotasCredito.aspx",
            StoredProcedure: "usp_Billing_CreditNote_List",
            StandardStoredProcedure: "usp_Billing_CreditNote_List",
            LegacyStoredProcedure: "stp_NotasCredito_List_v1",
            ModernEntity: "CustomerInvoices"));
    }
}
