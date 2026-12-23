using System;
using System.Collections.Generic;
using Vortex.Domain.Lookups;

namespace Vortex.Infrastructure.Lookups.Logistics;

public static class LogisticsLookupsPart2
{
    public static void Register(LookupRegistrationCallback register)
    {
        register(new LookupDefinition
        {
        Key = "pick-vale-maniobras",
        DisplayName = "Vales de Maniobra Aduanal",
        StoredProcedureName = "stp_ValesManiobras_List",
        IdColumn = "Id",
        DescriptionColumn = "ProviderName",
        CodeColumn = "Folio",
        VisibleColumns = new[] { "Id", "Folio", "ProviderName", "TractorUnitCode", "ServiceType", "TotalAmount", "Currency", "Status" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-tarifario-maniobras",
        DisplayName = "Tarifario de Cruces y Maniobras",
        StoredProcedureName = "stp_TarifarioManiobras_List_2",
        IdColumn = "Id",
        DescriptionColumn = "CustomsBridgeName",
        CodeColumn = "ServiceType",
        VisibleColumns = new[] { "Id", "CustomsBridgeName", "ThirdPartyCarrierName", "ServiceType", "BaseAmount", "TotalAmount", "Currency" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-tramos",
        DisplayName = "Catálogo de Tramos Carreteros Federales",
        StoredProcedureName = "stp_Tramos_List",
        IdColumn = "Id",
        DescriptionColumn = "DestinationLocationName",
        CodeColumn = "OriginLocationName",
        VisibleColumns = new[] { "Id", "OriginLocationName", "DestinationLocationName", "DistanceKm", "EstimatedTravelTimeMinutes", "IsFederalJurisdiction", "ExpectedTollCostMxn" },
        RequiresCompanyId = false,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-tipo-cierre-viaje",
        DisplayName = "Catálogo de Tipos de Cierre de Viaje",
        StoredProcedureName = "stp_TipoCierreViaje_List",
        IdColumn = "Id",
        DescriptionColumn = "Name",
        CodeColumn = "Code",
        VisibleColumns = new[] { "Id", "Code", "Name", "Description", "RequiresSupervisorApproval", "DeductsOperatingBonus", "IsActive" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-costos-viaje",
        DisplayName = "Matriz de Tarifas y Costos de Viaje",
        StoredProcedureName = "stp_CostosViaje_List",
        IdColumn = "Id",
        DescriptionColumn = "VehicleConfiguration",
        CodeColumn = "OperatorCategory",
        VisibleColumns = new[] { "Id", "VehicleConfiguration", "OperatorCategory", "LoadedRatePerKm", "EmptyRatePerKm", "LoadedRateFullPerKm", "Currency" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-viajes-rentabilidad",
        DisplayName = "Auditoría de Rentabilidad de Viajes",
        StoredProcedureName = "stp_ViajesRentabilidad_List",
        IdColumn = "Id",
        DescriptionColumn = "CustomerName",
        CodeColumn = "TripFolio",
        VisibleColumns = new[] { "Id", "TripFolio", "CustomerName", "Origin", "Destination", "TotalDistanceKm", "ContributionMargin", "NetProfitMarginPercentage", "ProfitabilityStatus" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-parametros-costos-viaje",
        DisplayName = "Parámetros Corporativos de Costeo",
        StoredProcedureName = "stp_ParametrosCostosViaje_List",
        IdColumn = "Id",
        DescriptionColumn = "Status",
        CodeColumn = "CostDieselBase",
        VisibleColumns = new[] { "Id", "CostDieselBase", "CostMaintenancePerKm", "CostInsurancePerKm", "AdministrativeExpensesPercentage", "Status" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-vale-maniobra",
        DisplayName = "Vales de Maniobra (Carga / Descarga)",
        StoredProcedureName = "stp_PickValeManiobra",
        IdColumn = "Id",
        DescriptionColumn = "VendorName",
        CodeColumn = "Folio",
        VisibleColumns = new[] { "Id", "Folio", "VendorName", "TripFolio", "TractorUnitCode", "DriverFullName", "Amount", "Status" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-bitacora-viaje",
        DisplayName = "Bitácoras de Tráfico y Despacho Operativo",
        StoredProcedureName = "stp_Bitacora_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "DriverFullName",
        CodeColumn = "DispatchFolio",
        VisibleColumns = new[] { "Id", "DispatchFolio", "FreightOrderFolio", "DriverFullName", "TractorUnitCode", "RouteOrigin", "RouteDestination", "Status" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-pricing-cotizador",
        DisplayName = "Rutas y Tarifas Base del Cotizador Inteligente",
        StoredProcedureName = "stp_CotizarRuta_Ruta_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "DestinationCity",
        CodeColumn = "OriginCity",
        VisibleColumns = new[] { "Id", "OriginCity", "DestinationCity", "DistanceKm", "VehicleConfiguration", "BaseRatePerKm" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-tarifario-maniobras",
        DisplayName = "Catálogo de Tarifas de Maniobras y Servicios Complementarios",
        StoredProcedureName = "stp_TarifarioManiobras_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "ConceptName",
        CodeColumn = "ConceptCode",
        VisibleColumns = new[] { "Id", "ConceptCode", "ConceptName", "ServiceType", "DefaultChargeAmount", "UnitOfMeasurement" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-convenio-terceros",
        DisplayName = "Convenios y Tarifas de Flete Subcontratado (Retención 4% IVA)",
        StoredProcedureName = "stp_TarifaConvenioTerceros_List",
        IdColumn = "idConvenio",
        DescriptionColumn = "Ruta",
        CodeColumn = "FolioPedido",
        VisibleColumns = new[] { "idConvenio", "FolioPedido", "Ruta", "Subtotal", "Iva", "Retencion4Pct", "TotalConvenio", "SaldoPendiente" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-casetas",
        DisplayName = "Catálogo Maestro de Casetas de Peaje y Tarifas por Ejes",
        StoredProcedureName = "stp_casetas_select",
        IdColumn = "ID",
        DescriptionColumn = "Descripcion",
        CodeColumn = "nombreSCT",
        VisibleColumns = new[] { "ID", "nombreSCT", "Descripcion", "Proveedor", "CINCO", "SEIS", "TipoCruce", "Estatus" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-aclaracion-casetas",
        DisplayName = "Cruces de Peaje en Proceso de Aclaración con Concesionarias",
        StoredProcedureName = "stp_Casetasaclaracion_Select",
        IdColumn = "idAclaracion",
        DescriptionColumn = "Folio_Aclaracion",
        CodeColumn = "NoTarjeta",
        VisibleColumns = new[] { "idAclaracion", "Folio_Aclaracion", "NoTarjeta", "NoEconomico", "Caseta", "Importe", "Estatus" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-rutas",
        DisplayName = "Catálogo de Rutas Operativas e Itinerarios",
        StoredProcedureName = "stp_Rutas_list",
        IdColumn = "ID",
        DescriptionColumn = "Nombre",
        CodeColumn = "idRuta",
        VisibleColumns = new[] { "ID", "idRuta", "Nombre", "Origen", "Destino", "Kilometros", "Casetas", "Estatus" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-tramos",
        DisplayName = "Catálogo de Tramos Carreteros y Rendimientos",
        StoredProcedureName = "stp_Tramos_Select_Pick_v3",
        IdColumn = "ID",
        DescriptionColumn = "Tramo",
        CodeColumn = "idTramo",
        VisibleColumns = new[] { "ID", "idTramo", "Tramo", "Origen", "Destino", "Kilometros", "TiempoNormal", "RendimientoSenc", "EsRutaCritica" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-tramos-viaje",
        DisplayName = "Tramos Asignados por Viaje y Configuración",
        StoredProcedureName = "stp_tramosViaje",
        IdColumn = "ID",
        DescriptionColumn = "TramoViaje",
        CodeColumn = "FolioViaje",
        VisibleColumns = new[] { "ID", "FolioViaje", "TramoViaje", "Orden", "Kilometros", "TiempoEstimado", "Estatus" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-parametros-ruta",
        DisplayName = "Parámetros Operativos, Tipos de Activo y Restricciones",
        StoredProcedureName = "stp_ParametrosRuta_List",
        IdColumn = "id",
        DescriptionColumn = "Descripcion",
        CodeColumn = "TipoRuta",
        VisibleColumns = new[] { "id", "TipoRuta", "Descripcion", "TipoActivo", "EsMaterialPeligroso", "Estatus" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-patios",
        DisplayName = "Catálogo de Patios e Instalaciones Logísticas",
        StoredProcedureName = "stp_Patios_List",
        IdColumn = "idPatio",
        DescriptionColumn = "NombrePatio",
        CodeColumn = "ClavePatio",
        VisibleColumns = new[] { "idPatio", "ClavePatio", "NombrePatio", "CapacidadCajones", "TotalDocks", "Estatus" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-movimientos-patio",
        DisplayName = "Maniobras Internas de Patio y Mulas Hostlers",
        StoredProcedureName = "stp_MovimientoPatio_List",
        IdColumn = "idMovimiento",
        DescriptionColumn = "FolioMovimiento",
        CodeColumn = "EquipoObjetivo",
        VisibleColumns = new[] { "idMovimiento", "FolioMovimiento", "EquipoObjetivo", "MulaHostler", "NodoOrigen", "NodoDestino", "Estatus" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

    }
}
