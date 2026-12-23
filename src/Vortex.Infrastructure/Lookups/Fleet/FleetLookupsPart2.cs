using System;
using System.Collections.Generic;
using Vortex.Domain.Lookups;

namespace Vortex.Infrastructure.Lookups.Fleet;

public static class FleetLookupsPart2
{
    public static void Register(LookupRegistrationCallback register)
    {
        register(new LookupDefinition
        {
        Key = "pick-asignacion-tags",
        DisplayName = "Asignación Histórica y Vigente de TAGs a Unidades Tractocamiones",
        StoredProcedureName = "stp_GetUnidadesByTag",
        IdColumn = "idAsignacion",
        DescriptionColumn = "noTarjeta",
        CodeColumn = "NoEconomico",
        VisibleColumns = new[] { "idAsignacion", "NoEconomico", "Placas", "noTarjeta", "Proveedor", "FechaAsignacion", "Estatus" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-entradas-salidas-patios",
        DisplayName = "Pases de Caseta y Registro Gate Pass",
        StoredProcedureName = "stp_ControlUnidadesEnPatio_List",
        IdColumn = "idControl",
        DescriptionColumn = "FolioPase",
        CodeColumn = "TipoAcceso",
        VisibleColumns = new[] { "idControl", "FolioPase", "TipoAcceso", "TipoVehiculo", "NumeroEconomico", "NumeroRemolque", "Operador", "FechaRegistro" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-unidades-en-patio",
        DisplayName = "Unidades y Equipos Actualmente en Patio",
        StoredProcedureName = "stp_UnidadesEnPatio_List",
        IdColumn = "idEquipo",
        DescriptionColumn = "NumeroEquipo",
        CodeColumn = "TipoEquipo",
        VisibleColumns = new[] { "idEquipo", "NumeroEquipo", "TipoEquipo", "CajonAsignado", "FechaIngreso", "HorasEstadia", "Estatus" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-remolques-entrada-patio",
        DisplayName = "Remolques para Ingreso a Patio",
        StoredProcedureName = "stp_Remolques_List",
        IdColumn = "idRemolque",
        DescriptionColumn = "NumeroEconomico",
        CodeColumn = "Placas",
        VisibleColumns = new[] { "idRemolque", "NumeroEconomico", "Placas", "TipoRemolque", "Capacidad", "Estatus" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-inspecciones-caja",
        DisplayName = "Inspecciones de Remolques, Cajas Secas y Refrigeradas NOM-035",
        StoredProcedureName = "stp_InspeccionesCajasRemolques_List",
        IdColumn = "idInspeccionCaja",
        DescriptionColumn = "NumeroEconomicoCaja",
        CodeColumn = "FolioInspeccionCaja",
        VisibleColumns = new[] { "idInspeccionCaja", "FolioInspeccionCaja", "NumeroEconomicoCaja", "TipoCaja", "PernosQuintaRueda", "PisoYLuces", "Estatus" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-vehiculos-viaticos",
        DisplayName = "Unidades y Tractocamiones Asignados a Viáticos",
        StoredProcedureName = "stp_VehiculosViaticos_Pick",
        IdColumn = "idUnidad",
        DescriptionColumn = "NoEconomico",
        CodeColumn = "Placas",
        VisibleColumns = new[] { "idUnidad", "NoEconomico", "Placas", "Marca", "TipoUnidad" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-pings-gps",
        DisplayName = "Pings Telemáticos y Posiciones Satelitales",
        StoredProcedureName = "stp_PingsGpsSatelite_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "AddressReverseGeocoded",
        CodeColumn = "SpeedKph",
        VisibleColumns = new[] { "Id", "RecordedAtUtc", "Latitude", "Longitude", "SpeedKph", "FuelLevelPercentage", "AddressReverseGeocoded" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-unidades-preventivos-urgentes",
        DisplayName = "Unidades con Preventivo Próximo o Vencido Crítico",
        StoredProcedureName = "stp_UnitsOverduePreventatives_Pick_v1",
        IdColumn = "TractorPlate",
        DescriptionColumn = "MaintenancePlanName",
        CodeColumn = "RemainingKm",
        VisibleColumns = new[] { "TractorPlate", "MaintenancePlanName", "CurrentOdometerKm", "NextMaintenanceOdometerKm", "RemainingKm", "Status" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "remolque-pedido-lookup",
        DisplayName = "Remolques y Cajas Disponibles para Asignación a Pedido",
        StoredProcedureName = "stp_PedidosPendientesAsignar_AsignaRemolquePedido_List_v1",
        IdColumn = "Id",
        DescriptionColumn = "TrailerType",
        CodeColumn = "TrailerEconomicNumber",
        VisibleColumns = new[] { "TrailerEconomicNumber", "PlateNumber", "TrailerType", "IsCtpatCertified", "Status" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "rutas-geocercas-lookup",
        DisplayName = "Geocercas Satelitales GPS y Polígonos de Monitoreo",
        StoredProcedureName = "stp_GeocercasRuta_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "Name",
        CodeColumn = "GeofenceCode",
        VisibleColumns = new[] { "GeofenceCode", "Name", "GeofenceType", "RadiusMeters", "MaxAllowedDeviationMeters", "ActionOnDeviation" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "rutas-geocercas-alertas-lookup",
        DisplayName = "Alertas y Protocolos de Desviación de Geocerca",
        StoredProcedureName = "stp_GeocercasAlertasRuta_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "DescripcionAlerta",
        CodeColumn = "CodigoAlerta",
        VisibleColumns = new[] { "CodigoAlerta", "DescripcionAlerta", "Severidad", "AccionInmediata" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "remolques-maestro-lookup",
        DisplayName = "Catálogo Maestro de Remolques y Semirremolques",
        StoredProcedureName = "stp_Remolques_Pick_v9",
        IdColumn = "Id",
        DescriptionColumn = "EquipmentCode",
        CodeColumn = "EquipmentCode",
        VisibleColumns = new[] { "EquipmentCode", "EquipmentType", "Brand", "ModelYear", "LicensePlate", "AxleCount", "HasReeferUnit", "Status" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "remolques-avanzado-master-lookup",
        DisplayName = "Selector Avanzado de Remolques y Cajas",
        StoredProcedureName = "stp_RemolqueMaster_Pick_v9",
        IdColumn = "Id",
        DescriptionColumn = "EquipmentCode",
        CodeColumn = "SerialNumber",
        VisibleColumns = new[] { "EquipmentCode", "SerialNumber", "LicensePlate", "SctPermitNumber", "CurrentLocationYard", "OwnershipType", "IsAvailableForDispatch" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "remolques-captura-rapida-lookup",
        DisplayName = "Captura Rápida de Remolques en Patio",
        StoredProcedureName = "stp_RemolquesCapturaRapida_Pick_v9",
        IdColumn = "Id",
        DescriptionColumn = "EquipmentCode",
        CodeColumn = "LicensePlate",
        VisibleColumns = new[] { "EquipmentCode", "LicensePlate", "CurrentLocationYard", "Status" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "remolques-pendientes-asignacion-lookup",
        DisplayName = "Remolques Disponibles Pendientes de Asignación",
        StoredProcedureName = "stp_RemolquesPendientesAsignacion_Pick_v9",
        IdColumn = "Id",
        DescriptionColumn = "EquipmentCode",
        CodeColumn = "EquipmentCode",
        VisibleColumns = new[] { "EquipmentCode", "EquipmentType", "CurrentLocationYard", "MinimumTireTreadDepthMm", "HasReeferUnit", "IsAvailableForDispatch" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "dolly-remolque-acople-lookup",
        DisplayName = "Selector de Dollys para Acoplamiento Full",
        StoredProcedureName = "stp_DollyRemolque_Pick_v9",
        IdColumn = "Id",
        DescriptionColumn = "EquipmentCode",
        CodeColumn = "EquipmentCode",
        VisibleColumns = new[] { "EquipmentCode", "Brand", "ModelYear", "LicensePlate", "CurrentLocationYard", "IsAvailableForDispatch" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "dolly-remolque-equipo-team-lookup",
        DisplayName = "Acoplamientos Activos Dolly-Remolque (Team Drivers)",
        StoredProcedureName = "stp_DollyRemolqueUnidadTeam_Pick_v9",
        IdColumn = "Id",
        DescriptionColumn = "DollyCode",
        CodeColumn = "DollyCode",
        VisibleColumns = new[] { "DollyCode", "LeadTrailerCode", "TrailingTrailerCode", "AssignedTractorCode", "AssignedOperatorName", "CouplingDateUtc", "YardLocation" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "remolques-asignar-propietario-lookup",
        DisplayName = "Asignación de Remolques a Propietarios / Permisionarios B1",
        StoredProcedureName = "stp_RemolqueAsignarPropietario_Pick_v9",
        IdColumn = "Id",
        DescriptionColumn = "EquipmentCode",
        CodeColumn = "OwnershipType",
        VisibleColumns = new[] { "EquipmentCode", "OwnershipType", "OwnerPartnerName", "LicensePlate", "Status" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "remolques-entrada-patio-lookup",
        DisplayName = "Registro de Remolques en Entrada a Patio",
        StoredProcedureName = "stp_RemolquesEntradaPatio_Pick_v9",
        IdColumn = "Id",
        DescriptionColumn = "EquipmentCode",
        CodeColumn = "EquipmentCode",
        VisibleColumns = new[] { "EquipmentCode", "LicensePlate", "CurrentLocationYard", "LastInspectionDateUtc", "Status" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "remolques-asignacion-directa-lookup",
        DisplayName = "Asignación Directa de Remolques a Ruta",
        StoredProcedureName = "stp_RemolqueAsignar_Pick_v9",
        IdColumn = "Id",
        DescriptionColumn = "EquipmentCode",
        CodeColumn = "EquipmentCode",
        VisibleColumns = new[] { "EquipmentCode", "EquipmentType", "AxleCount", "TireCount", "IsAvailableForDispatch" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

    }
}
