using System;
using System.Collections.Generic;
using Vortex.Domain.Lookups;

namespace Vortex.Infrastructure.Lookups.Logistics;

public static class LogisticsLookupsPart6
{
    public static void Register(LookupRegistrationCallback register)
    {
        register(new LookupDefinition
        {
        Key = "pick-tarifa-pedido-logistica",
        DisplayName = "Selector de Tarifas de Pedido de Logística y Flete",
        StoredProcedureName = "stp_TarifaPedidoLogistica_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "RouteName",
        CodeColumn = "RateCode",
        VisibleColumns = new[] { "Id", "RateCode", "RouteName", "ClientName", "BaseRateAmount", "Currency", "EffectiveUntilUtc" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-productos-dispersion-viajes",
        DisplayName = "Selector de Cuentas y Productos Bancarios para Dispersión de Salarios y Viáticos",
        StoredProcedureName = "stp_DispersionViajes_ActivoMotriz_List_v2",
        IdColumn = "Id",
        DescriptionColumn = "Name",
        CodeColumn = "Code",
        VisibleColumns = new[] { "Id", "Code", "Name", "Description", "NumericValue", "IsActive" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-madrinas-patio",
        DisplayName = "Madrinas Portavehículos Disponibles en Patio",
        StoredProcedureName = "stp_MadrinasPatio_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "MadrinaNumber",
        CodeColumn = "LicensePlate",
        VisibleColumns = new[] { "Id", "MadrinaNumber", "LicensePlate", "VehicleCapacity", "CurrentOccupiedSlots", "CurrentYardLocation", "OperationalStatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-tipo-movimiento-viaje",
        DisplayName = "Tipos de Movimiento Operativo de Viaje",
        StoredProcedureName = "stp_TipoViaje_PickSelect_v1",
        IdColumn = "Id",
        DescriptionColumn = "MovementDescription",
        CodeColumn = "MovementCode",
        VisibleColumns = new[] { "Id", "MovementCode", "MovementDescription", "Category", "IsBillable" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-origenes-colocacion-equipo",
        DisplayName = "Patios y Orígenes de Colocación de Equipos",
        StoredProcedureName = "stp_OrigenesDDL_Select",
        IdColumn = "Id",
        DescriptionColumn = "LocationName",
        CodeColumn = "LocationCode",
        VisibleColumns = new[] { "Id", "LocationCode", "LocationName", "City", "State" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-tipos-suelo-rutas",
        DisplayName = "Clasificación de Tipos de Suelo y Superficie de Rodamiento",
        StoredProcedureName = "Stp_TipoSuelo_Select",
        IdColumn = "Id",
        DescriptionColumn = "Description",
        CodeColumn = "Code",
        VisibleColumns = new[] { "Id", "Code", "Description", "TerrainCategory", "RollingResistanceFactor", "TireWearImpactFactor", "RequiresAllTerrainTractor" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-embarques-fletes",
        DisplayName = "Embarques y Fletes en Tránsito para Clientes",
        StoredProcedureName = "stp_SeguiminentoDePedidos_v1",
        IdColumn = "Id",
        DescriptionColumn = "DestinationCity",
        CodeColumn = "ShipmentFolio",
        VisibleColumns = new[] { "Id", "ShipmentFolio", "CustomerName", "OriginCity", "DestinationCity", "CurrentStatus", "VehicleUnitEconomic" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-mapa-geografico",
        DisplayName = "Puntos Geográficos y Ubicaciones en Mapa Cartográfico",
        StoredProcedureName = "stp_LocalidadesTramosMapa_Select",
        IdColumn = "Id",
        DescriptionColumn = "LocationName",
        CodeColumn = "LocationCode",
        VisibleColumns = new[] { "Id", "LocationCode", "LocationName", "Latitude", "Longitude", "LocationType" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-detalle-tarifa",
        DisplayName = "Tramos y Renglones de Tarifa Pactada por Convenio",
        StoredProcedureName = "stp_DetalleTarifa_Select",
        IdColumn = "Id",
        DescriptionColumn = "RouteCode",
        CodeColumn = "RouteCode",
        VisibleColumns = new[] { "Id", "RouteCode", "OriginCity", "DestinationCity", "VehicleType", "AgreedBaseRate", "RatePerKm" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-tarifario-maniobras",
        DisplayName = "Cuotas de Maniobras, Cargas y Estiba",
        StoredProcedureName = "stp_TarifarioManiobras_Select",
        IdColumn = "Id",
        DescriptionColumn = "ManueverName",
        CodeColumn = "ManueverCode",
        VisibleColumns = new[] { "Id", "ManueverCode", "ManueverName", "ServiceType", "BaseFee", "ExtraTonFee", "IsActive" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-beneficiarios-tarifas",
        DisplayName = "Beneficiarios de Tarifas Especiales y Descuentos",
        StoredProcedureName = "stp_BeneficiariosTarifas_Pick",
        IdColumn = "Id",
        DescriptionColumn = "BeneficiaryName",
        CodeColumn = "BeneficiaryCode",
        VisibleColumns = new[] { "Id", "BeneficiaryCode", "BeneficiaryName", "DiscountPercentage", "IsActive" },
        RequiresCompanyId = true
        });

    }
}
