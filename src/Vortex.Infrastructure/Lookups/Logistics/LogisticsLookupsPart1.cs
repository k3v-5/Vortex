using System;
using System.Collections.Generic;
using Vortex.Domain.Lookups;

namespace Vortex.Infrastructure.Lookups.Logistics;

public static class LogisticsLookupsPart1
{
    public static void Register(LookupRegistrationCallback register)
    {
        register(new LookupDefinition
        {
        Key = "rutas",
        DisplayName = "Rutas de Transporte",
        StoredProcedureName = "stp_Rutas_SelectPick",
        IdColumn = "ID",
        DescriptionColumn = "Ruta",
        CodeColumn = "Kilometros",
        VisibleColumns = new[] { "ID", "LocalidadOrigen", "LocalidadDestino", "Kilometros", "No. Tramos", "Predeterminada" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["LocalidadDestino"] = string.Empty,
        ["LocalidadOrigen"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "patios-logisticos-activos",
        DisplayName = "Patios Logísticos y Terminales",
        StoredProcedureName = "stp_Patios_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "Name",
        CodeColumn = "Code",
        VisibleColumns = new[] { "Id", "Code", "Name", "City", "State", "YardType", "TotalCapacitySlots", "AvailableSlots" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "cajones-patio-disponibles",
        DisplayName = "Cajones y Rampas Disponibles en Patio",
        StoredProcedureName = "stp_CajonesPatio_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "SpotCode",
        CodeColumn = "Zone",
        VisibleColumns = new[] { "Id", "SpotCode", "Zone", "SpotType", "Status" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "casetas-autopista-peaje",
        DisplayName = "Casetas de Autopista y Peaje",
        StoredProcedureName = "stp_CasetasAutopista_Pick_v1",
        IdColumn = "BoothCode",
        DescriptionColumn = "BoothName",
        CodeColumn = "HighwayName",
        VisibleColumns = new[] { "BoothCode", "BoothName", "HighwayName", "ConcessionaireName", "StandardAxles5Cost", "Status" },
        RequiresCompanyId = false,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "vales-maniobras-pendientes",
        DisplayName = "Vales de Maniobras y Servicios Intermodales",
        StoredProcedureName = "stp_ValesManiobras_Pick_v1",
        IdColumn = "VoucherFolio",
        DescriptionColumn = "ServiceConcept",
        CodeColumn = "AssignedVehicle",
        VisibleColumns = new[] { "VoucherFolio", "ManeuverType", "AssignedVehicle", "TerminalOrLocation", "TotalAmount", "Status" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "temperaturas-consigna-ruta",
        DisplayName = "Catálogo Paramétrico de Zonas Térmicas y SetPoints",
        StoredProcedureName = "stp_TemperaturasConsigna_Pick_v1",
        IdColumn = "CargoType",
        DescriptionColumn = "TemperatureZone",
        CodeColumn = "CargoType",
        VisibleColumns = new[] { "CargoType", "TemperatureZone", "DefaultSetPointCelsius", "MinAllowedCelsius", "MaxAllowedCelsius" },
        RequiresCompanyId = false,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "viajes-cadena-frio-activos",
        DisplayName = "Viajes en Ruta con Cadena de Frío Monitoreada",
        StoredProcedureName = "stp_ViajesCadenaFrio_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "AssignmentOrderFolio",
        CodeColumn = "ReeferEquipmentCode",
        VisibleColumns = new[] { "Id", "AssignmentOrderFolio", "ReeferEquipmentCode", "TrailerEconomicNumber", "TargetSetPointCelsius", "ColdChainStatus" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "convenios-tarifas-recoleccion",
        DisplayName = "Convenios y Tarifarios por Zona de Recolección",
        StoredProcedureName = "stp_ConveniosRecoleccion_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "ZoneName",
        CodeColumn = "AgreementCode",
        VisibleColumns = new[] { "Id", "AgreementCode", "ZoneName", "ZoneClassification", "BasePickupFee", "PricePerExcessKg", "DetentionFeePerHour" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "patios-logisticos-activos",
        DisplayName = "Patios Logísticos y Terminales Activas",
        StoredProcedureName = "stp_Patios_SelectPick",
        IdColumn = "Id",
        DescriptionColumn = "YardName",
        CodeColumn = "YardCode",
        VisibleColumns = new[] { "Id", "YardCode", "YardName", "City", "State", "YardType", "TotalSlotsCapacity", "Status" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "movimientos-patio-activos",
        DisplayName = "Órdenes de Movimiento y Maniobra en Patio",
        StoredProcedureName = "stp_MovimientosPatio_SelectPick",
        IdColumn = "Id",
        DescriptionColumn = "UnitOrTrailerIdentifier",
        CodeColumn = "MovementFolio",
        VisibleColumns = new[] { "Id", "MovementFolio", "UnitOrTrailerIdentifier", "OriginSlotCode", "DestinationSlotCode", "MovementReason", "Status" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "tarifario-maniobras-patio",
        DisplayName = "Catálogo de Tarifas de Maniobra de Patio",
        StoredProcedureName = "stp_TarifarioManiobras_SelectPick",
        IdColumn = "Id",
        DescriptionColumn = "ServiceDescription",
        CodeColumn = "RateCode",
        VisibleColumns = new[] { "Id", "RateCode", "ServiceDescription", "BaseAmount", "TotalAmount", "Currency", "Status" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "accesos-caseta-patio",
        DisplayName = "Bitácora de Accesos de Caseta (Gate Check-In/Out)",
        StoredProcedureName = "stp_EntradaSalidaPatio_SelectPick",
        IdColumn = "Id",
        DescriptionColumn = "DriverFullName",
        CodeColumn = "AccessFolio",
        VisibleColumns = new[] { "Id", "AccessFolio", "AccessType", "UnitEconomicNumber", "DriverFullName", "AccessDateUtc", "Status" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "rutas-casetas-catalogo",
        DisplayName = "Rutas Carreteras y Tramos con Casetas",
        StoredProcedureName = "stp_RutaCasetas_SelectPick",
        IdColumn = "Id",
        DescriptionColumn = "RouteName",
        CodeColumn = "RouteCode",
        VisibleColumns = new[] { "Id", "RouteCode", "RouteName", "OriginCity", "DestinationCity", "TotalDistanceKm", "ExpectedTollCostC5", "Status" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "cruces-peaje-pendientes",
        DisplayName = "Cruces de Telepeaje Pendientes de Conciliar",
        StoredProcedureName = "stp_CasetasCargadas_SelectPick",
        IdColumn = "Id",
        DescriptionColumn = "TollBoothName",
        CodeColumn = "CrossFolio",
        VisibleColumns = new[] { "Id", "CrossFolio", "TagNumber", "TollBoothName", "VehicleEconomicNumber", "CrossDateUtc", "DebitedAmount", "MatchedStatus" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "cascos-renovado-patio",
        DisplayName = "Cascos y Órdenes de Renovado",
        StoredProcedureName = "stp_EnvioCascosRenovado_SelectPick",
        IdColumn = "Id",
        DescriptionColumn = "RetreadPlantName",
        CodeColumn = "OrderFolio",
        VisibleColumns = new[] { "Id", "OrderFolio", "TireCode", "RetreadPlantName", "RetreadCycleIndex", "Status" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "comedores-activos-patio",
        DisplayName = "Comedores Industriales y Puntos de Alimentación en Patio",
        StoredProcedureName = "stp_ComedoresIndustriales_Pick",
        IdColumn = "Id",
        DescriptionColumn = "FacilityName",
        CodeColumn = "FacilityCode",
        VisibleColumns = new[] { "Id", "FacilityCode", "FacilityName", "OperatingYardLocation", "SeatingCapacity", "CateringVendorName" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

    }
}
