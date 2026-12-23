using System;
using System.Collections.Generic;
using Vortex.Domain.Lookups;

namespace Vortex.Infrastructure.Lookups.Fleet;

public static class FleetLookupsPart6
{
    public static void Register(LookupRegistrationCallback register)
    {
        register(new LookupDefinition
        {
        Key = "pick-asignacion-unidad",
        DisplayName = "Unidades de Flota en Equipo Operativo (Team)",
        StoredProcedureName = "stp_UnidadesTeam_Select_v1",
        IdColumn = "Id",
        DescriptionColumn = "Plates",
        CodeColumn = "EconomicNumber",
        VisibleColumns = new[] { "Id", "EconomicNumber", "Plates", "Brand", "Model", "Color", "OperatorName" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-unidades-maquinaria",
        DisplayName = "Unidades de Maquinaria Pesada y Equipos Especiales",
        StoredProcedureName = "stp_UnidadesMaquinaria_Select",
        IdColumn = "Id",
        DescriptionColumn = "Description",
        CodeColumn = "EconomicNumber",
        VisibleColumns = new[] { "Id", "EconomicNumber", "SerialNumber", "EquipmentType", "Brand", "CapacityTons" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-unidades-express",
        DisplayName = "Unidades para Servicio Express y Paquetería",
        StoredProcedureName = "stp_UnidadesLista_Express_2",
        IdColumn = "Id",
        DescriptionColumn = "Plates",
        CodeColumn = "EconomicNumber",
        VisibleColumns = new[] { "Id", "EconomicNumber", "Plates", "VehicleType", "PayloadCapacityKg", "BaseName" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-unidades-contenedores",
        DisplayName = "Unidades Portacontenedores con Accesorios",
        StoredProcedureName = "stp_UnidadesContenedores_V2",
        IdColumn = "Id",
        DescriptionColumn = "ContainerType",
        CodeColumn = "EconomicNumber",
        VisibleColumns = new[] { "Id", "EconomicNumber", "Plates", "ContainerType", "LockPistonsCount", "ChassisLengthFt" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-unidades-pedido",
        DisplayName = "Unidades Disponibles para Pedidos de Carga",
        StoredProcedureName = "stp_Unidades_List_2",
        IdColumn = "Id",
        DescriptionColumn = "Plates",
        CodeColumn = "EconomicNumber",
        VisibleColumns = new[] { "Id", "EconomicNumber", "Plates", "Brand", "UnitType", "OperationalStatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-unidades-externa",
        DisplayName = "Unidades y Proveedores Fleteros Externos",
        StoredProcedureName = "Stp_UnidadesClientesExternos",
        IdColumn = "Id",
        DescriptionColumn = "CarrierName",
        CodeColumn = "EconomicNumber",
        VisibleColumns = new[] { "Id", "EconomicNumber", "Plates", "CarrierName", "OperatorName", "InsurancePolicy" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-grupos-unidades",
        DisplayName = "Grupos Operativos de Unidades",
        StoredProcedureName = "stp_GetAll_GruposUnidades",
        IdColumn = "Id",
        DescriptionColumn = "Description",
        CodeColumn = "GroupCode",
        VisibleColumns = new[] { "Id", "GroupCode", "Description", "Segment", "AssignedUnitsCount" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-estatus-unidades",
        DisplayName = "Estatus Operativo de Unidades",
        StoredProcedureName = "stp_ListEstatusUnidades",
        IdColumn = "Id",
        DescriptionColumn = "Description",
        CodeColumn = "StatusCode",
        VisibleColumns = new[] { "Id", "StatusCode", "Description", "ColorHex", "AllowsDispatch" },
        RequiresCompanyId = false
        });

        register(new LookupDefinition
        {
        Key = "pick-relaciona-unidades",
        DisplayName = "Relación de Unidades para Mantenimiento / Servicio",
        StoredProcedureName = "stp_MttoPreventivo_SelectRelacionUnidad_v3",
        IdColumn = "Id",
        DescriptionColumn = "SecondaryEconomicNumber",
        CodeColumn = "PrimaryEconomicNumber",
        VisibleColumns = new[] { "Id", "PrimaryEconomicNumber", "SecondaryEconomicNumber", "SecondaryType", "RelationshipType", "IsActive" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-display-mapa-posicion",
        DisplayName = "Última Posición Satelital Transmitida por Unidad",
        StoredProcedureName = "f_UltimaPosicion_GPS_Portal",
        IdColumn = "Id",
        DescriptionColumn = "GeocodedAddress",
        CodeColumn = "VehicleUnitEconomic",
        VisibleColumns = new[] { "Id", "VehicleUnitEconomic", "Latitude", "Longitude", "SpeedKmh", "TimestampUtc" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-display-mapa-remolque",
        DisplayName = "Posición Satelital de Remolques y Cajas Secas",
        StoredProcedureName = "stp_PosicionesSatelite_Select",
        IdColumn = "Id",
        DescriptionColumn = "NearestLocationName",
        CodeColumn = "TrailerEconomic",
        VisibleColumns = new[] { "Id", "TrailerEconomic", "Latitude", "Longitude", "TimestampUtc" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-unidades-cercas-destino",
        DisplayName = "Unidades Próximas a Destino y Patios de Entrega",
        StoredProcedureName = "stp_UnidadesCercas_Select",
        IdColumn = "Id",
        DescriptionColumn = "DestinationCity",
        CodeColumn = "VehicleUnitEconomic",
        VisibleColumns = new[] { "Id", "VehicleUnitEconomic", "ShipmentFolio", "DestinationCity", "EstimatedDeliveryUtc" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-geocercas-cliente",
        DisplayName = "Geocercas y Patios de Embarque de Cliente",
        StoredProcedureName = "stp_GeocercasCliente_Select",
        IdColumn = "Id",
        DescriptionColumn = "LocationName",
        CodeColumn = "LocationType",
        VisibleColumns = new[] { "Id", "LocationName", "LocationType", "RadiusMeters", "FullAddress", "IsActive" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-unidades-relleno-sanitario",
        DisplayName = "Unidades y Tolvas de Relleno Sanitario",
        StoredProcedureName = "stp_UnidadesRellenoSanitario_Pick",
        IdColumn = "Id",
        DescriptionColumn = "LandfillFacilityName",
        CodeColumn = "EconomicNumber",
        VisibleColumns = new[] { "Id", "EconomicNumber", "VehiclePlates", "EnvironmentalPermitNumber", "LandfillFacilityName", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-unidades-maquinaria",
        DisplayName = "Unidades de Maquinaria y Grúas",
        StoredProcedureName = "stp_UnidadesMaquinaria_Select",
        IdColumn = "Id",
        DescriptionColumn = "Brand",
        CodeColumn = "EconomicNumber",
        VisibleColumns = new[] { "Id", "EconomicNumber", "MachineryType", "Brand", "Model", "CurrentHourMeter", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-recolecciones-asignacion",
        DisplayName = "Asignación de Rutas de Recolección",
        StoredProcedureName = "stp_Asignacion_Recolecciones_Selecciona_actual_v3",
        IdColumn = "Id",
        DescriptionColumn = "CollectionAddress",
        CodeColumn = "CollectionFolio",
        VisibleColumns = new[] { "Id", "CollectionFolio", "RouteOrder", "CollectionAddress", "AssignedVehiclePlates", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-servicio-vehiculo",
        DisplayName = "Servicios por Tipo de Vehículo",
        StoredProcedureName = "stp_ServicioVehiculo_Select",
        IdColumn = "Id",
        DescriptionColumn = "TipoVehiculo",
        CodeColumn = "CodigoServicio",
        VisibleColumns = new[] { "Id", "CodigoServicio", "TipoVehiculo", "RequiereRemolque", "Status" },
        RequiresCompanyId = false
        });

        register(new LookupDefinition
        {
        Key = "pick-unidades-medida-sat",
        DisplayName = "Unidades de Medida SAT (c_ClaveUnidad)",
        StoredProcedureName = "stp_UnidadesDeMedida_Select",
        IdColumn = "Id",
        DescriptionColumn = "UnitName",
        CodeColumn = "SatCode",
        VisibleColumns = new[] { "Id", "SatCode", "UnitName", "Symbol", "Description" },
        RequiresCompanyId = false
        });

        register(new LookupDefinition
        {
        Key = "pick-unidades-sat",
        DisplayName = "Configuración Vehicular SAT Carta Porte",
        StoredProcedureName = "stp_UnidadesSAT_Select",
        IdColumn = "Id",
        DescriptionColumn = "ConfigName",
        CodeColumn = "SatVehicleConfigCode",
        VisibleColumns = new[] { "Id", "SatVehicleConfigCode", "ConfigName", "AxlesCount", "TiresCount" },
        RequiresCompanyId = false
        });

        register(new LookupDefinition
        {
        Key = "pick-adjuntos-unidad",
        DisplayName = "Tipos de Documentos Adjuntos a Unidades",
        StoredProcedureName = "stp_TipoDocumentosAdjuntosUnidad_Select",
        IdColumn = "Id",
        DescriptionColumn = "DocumentTypeName",
        CodeColumn = "DocumentTypeCode",
        VisibleColumns = new[] { "Id", "DocumentTypeCode", "DocumentTypeName", "RequiresExpirationAlert" },
        RequiresCompanyId = false
        });

        register(new LookupDefinition
        {
        Key = "pick-unidades-tipo",
        DisplayName = "Unidades por Tipo y Segmento Operativo",
        StoredProcedureName = "stp_UnidadesByTipo_Select",
        IdColumn = "Id",
        DescriptionColumn = "UnitDescription",
        CodeColumn = "EconomicNumber",
        VisibleColumns = new[] { "Id", "EconomicNumber", "UnitDescription", "VehicleType", "Status" },
        RequiresCompanyId = true
        });

    }
}
