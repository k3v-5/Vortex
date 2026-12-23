using System;
using System.Collections.Generic;
using Vortex.Domain.Lookups;

namespace Vortex.Infrastructure.Lookups.Fleet;

public static class FleetLookupsPart5
{
    public static void Register(LookupRegistrationCallback register)
    {
        register(new LookupDefinition
        {
        Key = "pick-team-and-unidad-asignar",
        DisplayName = "Asignación Conjunta de Unidad y Tripulación Team",
        StoredProcedureName = "stp_TeamAndUnidadAsignar_Pick_v1",
        IdColumn = "idTeam",
        DescriptionColumn = "tractorEco",
        CodeColumn = "codigoTeam",
        VisibleColumns = new[] { "idTeam", "codigoTeam", "tractorEco", "operador1", "operador2", "baseOperativa" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-operador-asignacion",
        DisplayName = "Historial de Asignaciones por Operador",
        StoredProcedureName = "stp_OperadorAsignacion_Pick_v1",
        IdColumn = "idAsignacion",
        DescriptionColumn = "nombreOperador",
        CodeColumn = "folioViaje",
        VisibleColumns = new[] { "idAsignacion", "folioViaje", "nombreOperador", "unidadEco", "fechaAsignacion", "estatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-select-unidad",
        DisplayName = "Selector Universal Rápido de Unidades de Flota",
        StoredProcedureName = "stp_SelectUnidad_Pick_v1",
        IdColumn = "idUnidad",
        DescriptionColumn = "numeroEconomico",
        CodeColumn = "numeroEconomico",
        VisibleColumns = new[] { "idUnidad", "numeroEconomico", "tipoUnidad", "placas", "estatusOperativo", "marcaModelo" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-alta-estatus-unidades",
        DisplayName = "Estatus Operativos para Transición de Unidades",
        StoredProcedureName = "stp_AltaEstatusUnidades_Pick_v1",
        IdColumn = "idEstatus",
        DescriptionColumn = "descripcion",
        CodeColumn = "codigoEstatus",
        VisibleColumns = new[] { "idEstatus", "codigoEstatus", "descripcion", "permiteDespacho", "requiereMotivo" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-categorias-unidad",
        DisplayName = "Categorías Operativas y Configuraciones de Flota",
        StoredProcedureName = "stp_CategoriasUnidad_Pick_v1",
        IdColumn = "idCategoria",
        DescriptionColumn = "nombreCategoria",
        CodeColumn = "codigoCategoria",
        VisibleColumns = new[] { "idCategoria", "codigoCategoria", "nombreCategoria", "configuracionEjes", "pesoMaximoTon" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-asignar-insumos-unidades",
        DisplayName = "Insumos y Repuestos Asignables a Unidades",
        StoredProcedureName = "stp_InsumosUnidades_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "Name",
        CodeColumn = "ItemCode",
        VisibleColumns = new[] { "Id", "ItemCode", "Name", "Category", "UnitOfMeasure", "AverageCost" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-asignacion-amarre-bitacora",
        DisplayName = "Amarradores y Cuadrillas de Amarre de Carga",
        StoredProcedureName = "stp_AsignacionAmarresBitacoras_Amarradores",
        IdColumn = "Id",
        DescriptionColumn = "WorkerName",
        CodeColumn = "WorkerCode",
        VisibleColumns = new[] { "Id", "WorkerCode", "WorkerName", "ShiftType", "IsActive" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-gastos-variables-asignacion",
        DisplayName = "Conceptos de Gastos Variables por Asignación de Viaje",
        StoredProcedureName = "stp_GastosVariablesAsignacion_Pick",
        IdColumn = "Id",
        DescriptionColumn = "ConceptName",
        CodeColumn = "ConceptCode",
        VisibleColumns = new[] { "Id", "ConceptCode", "ConceptName", "StandardAmount", "IsRefundable" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-reubicar-ubicacion-unidades-patio",
        DisplayName = "Selector de Reubicación de Unidades en Bahías y Cajones de Patio",
        StoredProcedureName = "stp_ReubicarUbicacionUnidadesPatio_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "SpotName",
        CodeColumn = "SpotNumber",
        VisibleColumns = new[] { "Id", "SpotNumber", "SpotName", "BlockZone", "SpotType", "OccupancyStatus", "OccupyingUnitNumber" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-tractores-disponibles-carga",
        DisplayName = "Tractocamiones para Arrastre de Carga",
        StoredProcedureName = "stp_TractoresCarga_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "UnitCode",
        CodeColumn = "LicensePlate",
        VisibleColumns = new[] { "Id", "UnitCode", "LicensePlate", "Brand", "ModelYear", "OperationalStatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-unidades-medida-sat",
        DisplayName = "Unidades de Medida SAT para Comercio Exterior",
        StoredProcedureName = "stp_CodigoUnidad_SelectFiltros",
        IdColumn = "Id",
        DescriptionColumn = "Nombre",
        CodeColumn = "ClaveUnidad",
        VisibleColumns = new[] { "Id", "ClaveUnidad", "Nombre", "Simbolo", "Descripcion" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-vines-cobertura-garantia",
        DisplayName = "Trazabilidad de VINs con Cobertura OEM",
        StoredProcedureName = "stp_GarantiaUnidades_List",
        IdColumn = "Id",
        DescriptionColumn = "VehicleVin",
        CodeColumn = "UnitNumber",
        VisibleColumns = new[] { "Id", "UnitNumber", "VehicleVin", "PolicyFolio", "WarrantyStatus", "DeliveryDateUtc" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-modelos-vehiculos-pesados",
        DisplayName = "Modelos Especializados Vehiculares y Remolques de Flota",
        StoredProcedureName = "stp_ModelosVehiculos_List_v1",
        IdColumn = "Id",
        DescriptionColumn = "CommercialName",
        CodeColumn = "ModelCode",
        VisibleColumns = new[] { "Id", "ModelCode", "CommercialName", "VehicleCategory", "DefaultEngine", "AxleConfiguration", "FuelType" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-lineas-negocio-flota",
        DisplayName = "Líneas de Negocio Operativas, Comerciales y Especializadas",
        StoredProcedureName = "stp_LineasNegocio_List_v1",
        IdColumn = "Id",
        DescriptionColumn = "Descripcion",
        CodeColumn = "Clave",
        VisibleColumns = new[] { "Id", "Clave", "Descripcion", "SegmentoOperativo", "EsActivo" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-tipos-vehiculos-flota",
        DisplayName = "Configuraciones Físico-Mecánicas de Unidades Activas NOM-012",
        StoredProcedureName = "stp_TiposVehiculos_List_v1",
        IdColumn = "Id",
        DescriptionColumn = "Description",
        CodeColumn = "Code",
        VisibleColumns = new[] { "Id", "Code", "Description", "SctNom012Classification", "MaxGrossWeightTon", "TotalAxles", "AllowsDoubleArticulatedFull" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-coordenadas-geodesicas",
        DisplayName = "Puntos Geodésicos Geocodificados (Latitud / Longitud)",
        StoredProcedureName = "stp_ValidaCoordenadasLocalidadGeocerca",
        IdColumn = "Id",
        DescriptionColumn = "EntityReference",
        CodeColumn = "EntityReference",
        VisibleColumns = new[] { "Id", "EntityType", "EntityReference", "Latitude", "Longitude", "AltitudeMeters", "GeocodingSource", "IsVerified" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-equipo-computo-asignacion",
        DisplayName = "Historial de Asignaciones y Responsivas de TI a Empleados",
        StoredProcedureName = "stp_EquipoComputoAsignacion_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "WorkerName",
        CodeColumn = "ResponsiveDocumentFolio",
        VisibleColumns = new[] { "Id", "ResponsiveDocumentFolio", "WorkerName", "WorkerId", "Status", "AssignedAtUtc", "Notes" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-unidad-accesorios-tech",
        DisplayName = "Accesorios Tecnológicos y Telemetría Instalada en Unidades",
        StoredProcedureName = "stp_UnidadAccesorios_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "AccessoryType",
        CodeColumn = "SerialNumber",
        VisibleColumns = new[] { "Id", "UnitCode", "AccessoryType", "Brand", "Model", "SerialNumber", "Status", "InstalledAtUtc" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-unidades-gastos",
        DisplayName = "Unidades Imputadas a Gastos Extraordinarios",
        StoredProcedureName = "stp_UnidadesLista_v3",
        IdColumn = "idUnidad",
        DescriptionColumn = "Economico",
        CodeColumn = "Economico",
        VisibleColumns = new[] { "idUnidad", "Economico", "Placas", "TipoUnidad", "Marca", "Modelo" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-mod-estatus-asignacion",
        DisplayName = "Estatus y Asignación de Viajes en Tránsito",
        StoredProcedureName = "stp_ModRutaViaje_EstatusEquipo_Select",
        IdColumn = "Id",
        DescriptionColumn = "EstatusEquipo",
        CodeColumn = "idAsignacion",
        VisibleColumns = new[] { "Id", "idAsignacion", "Economico", "EstatusEquipo", "UbicacionActual", "FechaUltimoEstatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-unidades-vortex-avl",
        DisplayName = "Unidades con Monitoreo Satelital Vortex AVL / GPS",
        StoredProcedureName = "stp_UnidadesVortexAVL",
        IdColumn = "Id",
        DescriptionColumn = "Plates",
        CodeColumn = "EconomicNumber",
        VisibleColumns = new[] { "Id", "EconomicNumber", "Plates", "Brand", "Model", "GpsStatus", "LastSignal" },
        RequiresCompanyId = true
        });

    }
}
