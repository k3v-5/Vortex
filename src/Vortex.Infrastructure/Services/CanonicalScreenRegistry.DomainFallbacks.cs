using Vortex.Domain.Screens;

namespace Vortex.Infrastructure.Services;

public sealed partial class CanonicalScreenRegistry
{
    private static void RegisterMissingDomainScreens(CanonicalScreenRegistry registry)
    {
        // 1. Browsers
        registry.Register(new CanonicalScreenDefinition(
            Key: "BRW_MAPA_DISTRIBUIDORES",
            StandardName: "Commercial.DistributorMapBrowser",
            Domain: "Commercial",
            FunctionalType: "Browser",
            LegacyScreen: "brwMapaDistribuidores.aspx",
            StoredProcedure: "usp_Commercial_DistributorMap_List",
            StandardStoredProcedure: "usp_Commercial_DistributorMap_List",
            ModernEntity: "Distributors"));

        registry.Register(new CanonicalScreenDefinition(
            Key: "BRW_MAPA_LOCALIDADES",
            StandardName: "Fleet.LocalityMapBrowser",
            Domain: "Fleet",
            FunctionalType: "Browser",
            LegacyScreen: "brwMapaLocalidades.aspx",
            StoredProcedure: "usp_Fleet_LocalityMap_List",
            StandardStoredProcedure: "usp_Fleet_LocalityMap_List",
            ModernEntity: "Localities"));

        registry.Register(new CanonicalScreenDefinition(
            Key: "areas-trabajo",
            StandardName: "Master.WorkAreaBrowser",
            Domain: "Master",
            FunctionalType: "Browser",
            LegacyScreen: "brwAreaTrabajo.aspx",
            StoredProcedure: "usp_Master_WorkArea_List",
            StandardStoredProcedure: "usp_Master_WorkArea_List",
            ModernEntity: "WorkAreas"));

        registry.Register(new CanonicalScreenDefinition(
            Key: "brw-autoriza-orden-compra",
            StandardName: "Billing.PurchaseOrderAuthorizationBrowser",
            Domain: "Billing",
            FunctionalType: "Browser",
            LegacyScreen: "brwAutorizaOrdenCompra.aspx",
            StoredProcedure: "usp_Billing_PurchaseOrderAuthorization_List",
            StandardStoredProcedure: "usp_Billing_PurchaseOrderAuthorization_List",
            ModernEntity: "PurchaseOrders"));

        registry.Register(new CanonicalScreenDefinition(
            Key: "brw-liquidaciones-socios",
            StandardName: "Billing.PartnerSettlementBrowser",
            Domain: "Billing",
            FunctionalType: "Browser",
            LegacyScreen: "brwLiquidacionSocios.aspx",
            StoredProcedure: "usp_Billing_PartnerSettlement_List",
            StandardStoredProcedure: "usp_Billing_PartnerSettlement_List",
            ModernEntity: "PartnerSettlements"));

        registry.Register(new CanonicalScreenDefinition(
            Key: "eventos-bitacora-grid",
            StandardName: "Fleet.BinnacleEventBrowser",
            Domain: "Fleet",
            FunctionalType: "Browser",
            LegacyScreen: "brwBitacoraEventos.aspx",
            StoredProcedure: "usp_Fleet_BinnacleEvent_List",
            StandardStoredProcedure: "usp_Fleet_BinnacleEvent_List",
            ModernEntity: "BinnacleEvents"));

        // 2. Lookups
        registry.Register(new CanonicalScreenDefinition(
            Key: "PICK_DISTRIBUIDOR",
            StandardName: "Commercial.DistributorLookup",
            Domain: "Commercial",
            FunctionalType: "Lookup",
            LegacyScreen: "PickDistribuidor.aspx",
            StoredProcedure: "usp_Commercial_Distributor_Pick",
            StandardStoredProcedure: "usp_Commercial_Distributor_Pick",
            ModernEntity: "Distributors"));

        registry.Register(new CanonicalScreenDefinition(
            Key: "PICK_DISTRIBUIDOR_CARGA",
            StandardName: "Commercial.FreightDistributorLookup",
            Domain: "Commercial",
            FunctionalType: "Lookup",
            LegacyScreen: "PickDistribuidorCarga.aspx",
            StoredProcedure: "usp_Commercial_FreightDistributor_Pick",
            StandardStoredProcedure: "usp_Commercial_FreightDistributor_Pick",
            ModernEntity: "Distributors"));

        registry.Register(new CanonicalScreenDefinition(
            Key: "PICK_DISTRIBUIDOR_CLIENTE",
            StandardName: "Commercial.CustomerDistributorLookup",
            Domain: "Commercial",
            FunctionalType: "Lookup",
            LegacyScreen: "PickDistribuidorCliente.aspx",
            StoredProcedure: "usp_Commercial_CustomerDistributor_Pick",
            StandardStoredProcedure: "usp_Commercial_CustomerDistributor_Pick",
            ModernEntity: "Distributors"));

        registry.Register(new CanonicalScreenDefinition(
            Key: "PICK_ACUERDO_SERVICIO_DISTRIBUIDOR",
            StandardName: "Commercial.DistributorServiceAgreementLookup",
            Domain: "Commercial",
            FunctionalType: "Lookup",
            LegacyScreen: "PickAcuerdoServicioDistribuidor.aspx",
            StoredProcedure: "usp_Commercial_DistributorServiceAgreement_Pick",
            StandardStoredProcedure: "usp_Commercial_DistributorServiceAgreement_Pick",
            ModernEntity: "CommercialAgreements"));

        registry.Register(new CanonicalScreenDefinition(
            Key: "PICK_LOCALIDADES_RUTAS",
            StandardName: "Fleet.RouteLocalityLookup",
            Domain: "Fleet",
            FunctionalType: "Lookup",
            LegacyScreen: "PickLocalidadRuta.aspx",
            StoredProcedure: "usp_Fleet_RouteLocality_Pick",
            StandardStoredProcedure: "usp_Fleet_RouteLocality_Pick",
            ModernEntity: "Localities"));

        registry.Register(new CanonicalScreenDefinition(
            Key: "PICK_PARAMETROS_RUTA_TRAMO",
            StandardName: "Fleet.RouteLegParameterLookup",
            Domain: "Fleet",
            FunctionalType: "Lookup",
            LegacyScreen: "PickParametrosRutaTramo.aspx",
            StoredProcedure: "usp_Fleet_RouteLegParameter_Pick",
            StandardStoredProcedure: "usp_Fleet_RouteLegParameter_Pick",
            ModernEntity: "MasterRoutes"));

        registry.Register(new CanonicalScreenDefinition(
            Key: "pick-cliente",
            StandardName: "Commercial.CustomerLookup",
            Domain: "Commercial",
            FunctionalType: "Lookup",
            LegacyScreen: "PickClientes.aspx",
            StoredProcedure: "usp_Commercial_Customer_Pick",
            StandardStoredProcedure: "usp_Commercial_Customer_Pick",
            ModernEntity: "Customers"));

        // 3. Aliases
        registry.RegisterAlias("pick-cliente", "Commercial.CustomerLookup");
        registry.RegisterAlias("PickClientes.aspx", "Commercial.CustomerLookup");
        registry.RegisterAlias("PickClientes", "Commercial.CustomerLookup");
        registry.RegisterAlias("usp_Commercial_Customer_Pick", "Commercial.CustomerLookup");
        registry.RegisterAlias("areas-trabajo", "Master.WorkAreaBrowser");
        registry.RegisterAlias("brw-autoriza-orden-compra", "Billing.PurchaseOrderAuthorizationBrowser");
        registry.RegisterAlias("brw-liquidaciones-socios", "Billing.PartnerSettlementBrowser");
        registry.RegisterAlias("eventos-bitacora-grid", "Fleet.BinnacleEventBrowser");
        registry.RegisterAlias("BRW_MAPA_DISTRIBUIDORES", "Commercial.DistributorMapBrowser");
        registry.RegisterAlias("BRW_MAPA_LOCALIDADES", "Fleet.LocalityMapBrowser");
        registry.RegisterAlias("PICK_DISTRIBUIDOR", "Commercial.DistributorLookup");
        registry.RegisterAlias("PICK_DISTRIBUIDOR_CARGA", "Commercial.FreightDistributorLookup");
        registry.RegisterAlias("PICK_DISTRIBUIDOR_CLIENTE", "Commercial.CustomerDistributorLookup");
        registry.RegisterAlias("PICK_ACUERDO_SERVICIO_DISTRIBUIDOR", "Commercial.DistributorServiceAgreementLookup");
        registry.RegisterAlias("PICK_LOCALIDADES_RUTAS", "Fleet.RouteLocalityLookup");
        registry.RegisterAlias("PICK_PARAMETROS_RUTA_TRAMO", "Fleet.RouteLegParameterLookup");
    }
}
