using System;
using System.Collections.Generic;
using Vortex.Domain.Lookups;

namespace Vortex.Infrastructure.Lookups.Logistics;

public static class LogisticsLookupsPart3
{
    public static void Register(LookupRegistrationCallback register)
    {
        register(new LookupDefinition
        {
        Key = "pick-origenes-destinos-patio",
        DisplayName = "Nodos, Muelles y Cajones de Patio",
        StoredProcedureName = "stp_OrigenDestinoMovPatio_List",
        IdColumn = "idOrigenDestino",
        DescriptionColumn = "NombreNodo",
        CodeColumn = "CodigoNodo",
        VisibleColumns = new[] { "idOrigenDestino", "CodigoNodo", "NombreNodo", "ZonaPatio", "TipoNodo", "Estatus" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-tarifas-demoras",
        DisplayName = "Tarifas de Estadías y Demoras por Patio",
        StoredProcedureName = "stp_CatalogoDemoras_List",
        IdColumn = "idTarifa",
        DescriptionColumn = "ConceptoDemora",
        CodeColumn = "CodigoTarifa",
        VisibleColumns = new[] { "idTarifa", "CodigoTarifa", "ConceptoDemora", "HorasLibres", "TarifaPorHoraExcedente", "Moneda", "Estatus" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-inspecciones-previaje",
        DisplayName = "Inspecciones de Salida y Checklists Pre-Viaje",
        StoredProcedureName = "stp_InspeccionesPreviaje_List",
        IdColumn = "idPreviaje",
        DescriptionColumn = "FolioPreviaje",
        CodeColumn = "NumeroEconomico",
        VisibleColumns = new[] { "idPreviaje", "FolioPreviaje", "NumeroEconomico", "Operador", "Semaforo", "AprobadoDespacho", "FechaInspeccion" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-seguimiento-viajes",
        DisplayName = "Bitácoras de Seguimiento de Viaje en Torre de Control",
        StoredProcedureName = "stp_SeguimientoBitacora_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "Folio",
        CodeColumn = "AssignmentOrderFolio",
        VisibleColumns = new[] { "Id", "Folio", "AssignmentOrderFolio", "EmployeeFullName", "VehicleEconomicNumber", "CurrentCheckpointName", "Status" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-checkpoints-ruta",
        DisplayName = "Puntos de Control y Checkpoints en Tránsito",
        StoredProcedureName = "stp_CheckpointsRuta_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "Name",
        CodeColumn = "SequenceOrder",
        VisibleColumns = new[] { "Id", "SequenceOrder", "Name", "City", "State", "DistanceKmFromOrigin", "Status" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-viajes-sin-seguimiento",
        DisplayName = "Órdenes de Asignación Pendientes de Apertura de Bitácora",
        StoredProcedureName = "stp_ViajesSinBitacora_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "Folio",
        CodeColumn = "Operador",
        VisibleColumns = new[] { "Id", "Folio", "Operador", "Unidad", "RutaOrigenDestino", "FechaSalida" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-documentos-viaje",
        DisplayName = "Documentos y Remisiones Adjuntas al Viaje",
        StoredProcedureName = "stp_DocumentosViaje_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "FileName",
        CodeColumn = "DocumentTypeName",
        VisibleColumns = new[] { "Id", "DocumentTypeName", "FileName", "FileSizeBytes", "AuditStatus", "AuditedByUsername" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "tarifas-rutas-lookup",
        DisplayName = "Catálogo de Tarifas por Ruta y Tramo Operativo",
        StoredProcedureName = "stp_TarifasRutas_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "OriginDestination",
        CodeColumn = "RouteCode",
        VisibleColumns = new[] { "RouteCode", "OriginName", "DestinationName", "BaseFreightRate", "EquipmentCategory", "Status" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "tarifas-diferenciales-lookup",
        DisplayName = "Matriz de Tarifas Diferenciales por Peso y Rango",
        StoredProcedureName = "stp_TarifasDiferenciales_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "WeightRange",
        CodeColumn = "DifferentialRatePerKm",
        VisibleColumns = new[] { "Id", "MinWeightTons", "MaxWeightTons", "DifferentialRatePerKm", "BaseFeeMxn", "Currency" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "tarifa-importes-lookup",
        DisplayName = "Desglose de Importes y Cuotas de Tarifa",
        StoredProcedureName = "stp_TarifaImportes_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "Concepto",
        CodeColumn = "BaseFreightRate",
        VisibleColumns = new[] { "Id", "RouteCode", "BaseFreightRate", "FuelSurchargePercentage", "TollIncludedAmount" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "detalle-tarifa-lookup",
        DisplayName = "Detalle Tabular de Tarifa por Tramo",
        StoredProcedureName = "stp_DetalleTarifa_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "RouteCode",
        CodeColumn = "BaseFreightRate",
        VisibleColumns = new[] { "Id", "RouteCode", "DistanceKm", "BaseFreightRate", "Currency", "Status" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "detalle-tarifa-dif",
        DisplayName = "Detalle de Diferenciales y Rangos Volumétricos",
        StoredProcedureName = "stp_DetalleTarifaDif_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "DifferentialRange",
        CodeColumn = "DifferentialRatePerKm",
        VisibleColumns = new[] { "Id", "MinWeightTons", "MaxWeightTons", "DifferentialRatePerKm", "Currency" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "rutas-maestras-lookup",
        DisplayName = "Catálogo Maestro de Rutas Carreteras",
        StoredProcedureName = "stp_Rutas_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "Name",
        CodeColumn = "RouteCode",
        VisibleColumns = new[] { "RouteCode", "Name", "OriginLocationName", "DestinationLocationName", "DistanceKm", "EstimatedTransitHours", "RouteType", "Status" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "rutas-maestras-v2-lookup",
        DisplayName = "Catálogo de Rutas con Matriz de Costos de Peaje v2",
        StoredProcedureName = "stp_Rutas_v2_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "Name",
        CodeColumn = "RouteCode",
        VisibleColumns = new[] { "RouteCode", "Name", "DistanceKm", "StandardTollCost", "FullTollCost", "SctAuthorizedRouteCode", "IsSecurityCorridor" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "rutas-subtramos-lookup",
        DisplayName = "Sub-Tramos Carreteros y Trayectorias Operativas",
        StoredProcedureName = "stp_RutaSubTramos_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "OriginPointName",
        CodeColumn = "SegmentCode",
        VisibleColumns = new[] { "SegmentCode", "OriginPointName", "DestinationPointName", "DistanceKm", "RoadType", "HighwayName", "TollCost" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "rutas-sct-lookup",
        DisplayName = "Códigos y Corredores Federales Oficiales SCT",
        StoredProcedureName = "stp_RutasSCT_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "Descripcion",
        CodeColumn = "ClaveSCT",
        VisibleColumns = new[] { "ClaveSCT", "Descripcion", "TipoCarretera", "Jurisdiccion" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "rutas-casetas-lookup",
        DisplayName = "Casetas de Cobro y Lectura Electrónica TAG IAVE",
        StoredProcedureName = "stp_RutasCasetas_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "Name",
        CodeColumn = "CheckpointCode",
        VisibleColumns = new[] { "CheckpointCode", "Name", "TagIaveIdentifier", "ConcessionaireName", "StandardTollCost" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "rutas-puntos-control-lookup",
        DisplayName = "Puntos de Control Carretero y Retenes Oficiales",
        StoredProcedureName = "stp_PuntosDeControlRuta_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "Name",
        CodeColumn = "CheckpointCode",
        VisibleColumns = new[] { "CheckpointCode", "Name", "CheckpointType", "Latitude", "Longitude", "IsMandatoryStop", "MaxAllowedStayMinutes" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "rutas-paraderos-autorizados-lookup",
        DisplayName = "Paraderos Autorizados y Áreas de Descanso Certificadas",
        StoredProcedureName = "stp_ParaderosAutorizadosRuta_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "Name",
        CodeColumn = "CheckpointCode",
        VisibleColumns = new[] { "CheckpointCode", "Name", "HasArmedSecurityGuard", "HasCctvSurveillance", "HasFuelStation", "HasSafeParking" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "rutas-tiempos-transito-lookup",
        DisplayName = "Matriz de Tiempos Estándar de Tránsito y Descansos Horas de Servicio",
        StoredProcedureName = "stp_TiemposTransitoRuta_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "VehicleConfigurationType",
        CodeColumn = "CargoType",
        VisibleColumns = new[] { "VehicleConfigurationType", "CargoType", "MinTransitHours", "MaxTransitHours", "MaxSpeedHighwayKmH", "MandatoryRestMinutes" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

    }
}
