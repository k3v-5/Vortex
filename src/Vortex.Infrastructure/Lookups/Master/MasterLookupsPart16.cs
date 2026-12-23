using System;
using System.Collections.Generic;
using Vortex.Domain.Lookups;

namespace Vortex.Infrastructure.Lookups.Master;

public static class MasterLookupsPart16
{
    public static void Register(LookupRegistrationCallback register)
    {
        register(new LookupDefinition
        {
        Key = "pick-documentos-iso",
        DisplayName = "Documentos del Sistema de Gestión de Calidad (ISO)",
        StoredProcedureName = "stp_DocumentosISO_Pick_v2",
        IdColumn = "Id",
        DescriptionColumn = "DocumentTitle",
        CodeColumn = "IsoCode",
        VisibleColumns = new[] { "Id", "IsoCode", "DocumentTitle", "HierarchyLevelName", "DocumentTypeName", "ResponsibleDepartmentName", "RevisionNumber", "LifecycleStatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-documentos-iso-tipo",
        DisplayName = "Tipos de Documento Normativo SGC ISO",
        StoredProcedureName = "stp_DocumentosISOTipoDocumento_Pick_v2",
        IdColumn = "Id",
        DescriptionColumn = "Name",
        CodeColumn = "Code",
        VisibleColumns = new[] { "Id", "Code", "Name", "Description", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-documentos-iso-jerarquia",
        DisplayName = "Jerarquías y Niveles Normativos ISO",
        StoredProcedureName = "stp_DocumentosISOJerarquia_Pick_v2",
        IdColumn = "Id",
        DescriptionColumn = "Name",
        CodeColumn = "Code",
        VisibleColumns = new[] { "Id", "Code", "Name", "Description", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-documentos-iso-disposicion",
        DisplayName = "Disposición al Término de Vigencia Normativa",
        StoredProcedureName = "stp_DocumentosISODisposicionalTermino_Pick_v2",
        IdColumn = "Id",
        DescriptionColumn = "Name",
        CodeColumn = "Code",
        VisibleColumns = new[] { "Id", "Code", "Name", "Description", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-documentos-iso-registro-sin-control",
        DisplayName = "Copias Impresas No Controladas Registradas",
        StoredProcedureName = "stp_DocumentosISORegistroSinControl_Pick_v2",
        IdColumn = "Id",
        DescriptionColumn = "WatermarkLegend",
        CodeColumn = "SecurityTrackingHash",
        VisibleColumns = new[] { "Id", "SecurityTrackingHash", "RequesterName", "WatermarkLegend", "CopiesIssued", "IssuedAtUtc" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-pricing-permisos",
        DisplayName = "Permisos de Pricing y Grupos de Tarifas",
        StoredProcedureName = "stp_PricingPermisos_Pick_v2",
        IdColumn = "Id",
        DescriptionColumn = "UserGroupOrRole",
        CodeColumn = "UserLogin",
        VisibleColumns = new[] { "Id", "UserLogin", "UserGroupOrRole", "CanAuthorizePricingDiscount", "CanModifyStandardTariff", "MaxDiscountPercentageAuthorized" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-fecha-calidad-entrega",
        DisplayName = "Estimaciones SLA y Fechas de Entrega Asegurada",
        StoredProcedureName = "stp_FechaEstimadaEntregaCalidad_Pick_v2",
        IdColumn = "Id",
        DescriptionColumn = "ClientName",
        CodeColumn = "OrderFolio",
        VisibleColumns = new[] { "Id", "OrderFolio", "ClientName", "EstimatedDeliveryDateUtc", "ConfidencePercentage", "SlaComplianceStatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-localidades-pedido",
        DisplayName = "Localidades de Pedido y Geocercas de Calidad",
        StoredProcedureName = "stp_LocalidadesPedido_Pick_v2",
        IdColumn = "Id",
        DescriptionColumn = "LocationName",
        CodeColumn = "LocationCode",
        VisibleColumns = new[] { "Id", "LocationCode", "LocationName", "FullAddress", "Latitude", "Longitude", "GeofenceRadiusMeters" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-parametros-volumetricos",
        DisplayName = "Parámetros y Calibraciones de Controles Volumétricos",
        StoredProcedureName = "stp_ParametrosControlesVolumetricos_Pick_v2",
        IdColumn = "Id",
        DescriptionColumn = "TankEquipmentType",
        CodeColumn = "ParameterCode",
        VisibleColumns = new[] { "Id", "ParameterCode", "TankEquipmentType", "MaxGrossCapacityLiters", "ExpansionTolerancePercentage", "FuelProductType" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-usuario-sistema",
        DisplayName = "Usuarios y Credenciales del Sistema ERP",
        StoredProcedureName = "stp_Usuarios_list_v2",
        IdColumn = "Id",
        DescriptionColumn = "FullName",
        CodeColumn = "Username",
        VisibleColumns = new[] { "Id", "Username", "FullName", "Email", "ProfileRole", "DepartmentName", "IsActive" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-acciones-sistema-permisos",
        DisplayName = "Acciones y Privilegios Granulares del Sistema",
        StoredProcedureName = "stp_Acciones_Pick_v2",
        IdColumn = "Id",
        DescriptionColumn = "ActionName",
        CodeColumn = "ActionCode",
        VisibleColumns = new[] { "Id", "ActionCode", "ActionName", "ModuleCategory" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-cancelar-nota-fiscal",
        DisplayName = "Notas de Crédito y Cargo para Cancelación",
        StoredProcedureName = "stp_NotasFiscales_Cancelables_Pick_v2",
        IdColumn = "Id",
        DescriptionColumn = "Folio",
        CodeColumn = "Folio",
        VisibleColumns = new[] { "Id", "Folio", "NoteType", "CustomerBusinessName", "TotalAmount", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-concepto-notas-catalogo",
        DisplayName = "Catálogo de Conceptos de Notas Fiscales",
        StoredProcedureName = "stp_ConceptosNotas_Pick_v2",
        IdColumn = "Id",
        DescriptionColumn = "ConceptName",
        CodeColumn = "ConceptCode",
        VisibleColumns = new[] { "Id", "ConceptCode", "ConceptName", "DefaultVatRate" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-clave-producto-partes",
        DisplayName = "Catálogo de Claves de Refacciones y Partes Automotrices",
        StoredProcedureName = "stp_ClaveProductoPartes_Pick_v2",
        IdColumn = "Id",
        DescriptionColumn = "PartName",
        CodeColumn = "PartCode",
        VisibleColumns = new[] { "Id", "PartCode", "PartName", "BrandName", "CurrentStock", "UnitCost" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-producto-sat-homologacion",
        DisplayName = "Códigos de Producto y Servicio SAT para Refacciones",
        StoredProcedureName = "stp_ProductoSATHomologacion_Pick_v2",
        IdColumn = "Id",
        DescriptionColumn = "SatDescription",
        CodeColumn = "SatCode",
        VisibleColumns = new[] { "Id", "SatCode", "SatDescription", "SuggestedUnitCode", "IsAutomotive" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-vin-encontrados-lista",
        DisplayName = "Vehículos y VINs Rastreados",
        StoredProcedureName = "stp_VinesRastreados_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "VinNumber",
        CodeColumn = "Brand",
        VisibleColumns = new[] { "Id", "VinNumber", "Brand", "Model", "ModelYear", "Color", "AssignedCarHaulerNumber", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-ordenes-pedido-transporte",
        DisplayName = "Órdenes de Pedido de Clientes Pendientes",
        StoredProcedureName = "stp_OrdenesPedido_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "OrderFolio",
        CodeColumn = "ClientName",
        VisibleColumns = new[] { "Id", "OrderFolio", "ClientName", "PickupAddress", "DeliveryAddress", "RequestedVehicleCount", "AgreedFreightRate", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-planes-carga-activos",
        DisplayName = "Planes de Carga Logística Activos",
        StoredProcedureName = "stp_PlanesCarga_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "PlanFolio",
        CodeColumn = "AssignedCarHaulerMadrinaNumber",
        VisibleColumns = new[] { "Id", "PlanFolio", "OriginTerminal", "DestinationTerminal", "ScheduledDepartureDateUtc", "AssignedCarHaulerMadrinaNumber", "LoadedVehicleCount", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-equipos-amarre-rigging",
        DisplayName = "Equipos de Amarre y Rigging de Carga",
        StoredProcedureName = "stp_EquiposAmarre_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "AssignmentFolio",
        CodeColumn = "EquipmentType",
        VisibleColumns = new[] { "Id", "AssignmentFolio", "EquipmentType", "SerialOrCode", "Quantity", "AssignedTractorOrTrailerNumber", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-tipos-carga-clasificacion",
        DisplayName = "Catálogo de Clasificación de Cargas",
        StoredProcedureName = "stp_TiposCarga_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "Name",
        CodeColumn = "CargoCode",
        VisibleColumns = new[] { "Id", "CargoCode", "Name", "Category", "MaxAllowableWeightKg", "RequiresSpecialRiggingPermit" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-centros-costo",
        DisplayName = "Centros de Costo Activos",
        StoredProcedureName = "stp_CentrosCosto_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "Name",
        CodeColumn = "Code",
        VisibleColumns = new[] { "Id", "Code", "Name", "CostType", "BusinessUnitName", "Status" },
        RequiresCompanyId = true
        });

    }
}
