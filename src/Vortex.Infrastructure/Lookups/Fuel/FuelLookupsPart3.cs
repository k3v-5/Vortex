using System;
using System.Collections.Generic;
using Vortex.Domain.Lookups;

namespace Vortex.Infrastructure.Lookups.Fuel;

public static class FuelLookupsPart3
{
    public static void Register(LookupRegistrationCallback register)
    {
        register(new LookupDefinition
        {
        Key = "pick-unidades-vale-diesel",
        DisplayName = "Unidades Tractocamión para Vales de Diesel",
        StoredProcedureName = "PickUnidadesValeDiesel_BuscarTracto",
        IdColumn = "id",
        DescriptionColumn = "NoEconomico",
        CodeColumn = "Placas",
        VisibleColumns = new[] { "id", "NoEconomico", "Placas", "Marca", "Modelo", "TipoCombustible", "OdometroActual" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-convenios-venta-combustible",
        DisplayName = "Convenios de Venta y Autoconsumo de Combustible",
        StoredProcedureName = "stp_ConveniosVentaPorAutorizar_List_v1",
        IdColumn = "id",
        DescriptionColumn = "NombreConvenio",
        CodeColumn = "ClaveConvenio",
        VisibleColumns = new[] { "id", "ClaveConvenio", "NombreConvenio", "EstacionServicio", "PrecioPactadoLitro", "Estatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-envia-correo-autorizacion-combustible",
        DisplayName = "Autorizadores de Combustible por Correo",
        StoredProcedureName = "stp_UsuariosAutorizadores_List_v1",
        IdColumn = "id",
        DescriptionColumn = "NombreUsuario",
        CodeColumn = "CorreoElectronico",
        VisibleColumns = new[] { "id", "NombreUsuario", "CorreoElectronico", "Rol", "LimiteLitrosAutorizar" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-tarjetas-combustible",
        DisplayName = "Tarjetas Electrónicas de Combustible",
        StoredProcedureName = "stp_TarjetasCombustible_Pick_v1",
        IdColumn = "id",
        DescriptionColumn = "CardNumber",
        CodeColumn = "CardProvider",
        VisibleColumns = new[] { "id", "CardNumber", "CardProvider", "AssignedOperatorName", "AssignedUnitCode", "CreditLimit", "CardStatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-nomina-prestaciones",
        DisplayName = "Paquetes de Prestaciones y Factores de Integración IMSS",
        StoredProcedureName = "stp_NominaPrestaciones_Select",
        IdColumn = "Id",
        DescriptionColumn = "PackageName",
        CodeColumn = "PackageCode",
        VisibleColumns = new[] { "Id", "PackageCode", "PackageName", "VacationDays", "ChristmasBonusDays", "IntegrationFactor" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-carga-diesel",
        DisplayName = "Selector de Cargas de Diésel y Combustible",
        StoredProcedureName = "stp_CargaDiesel_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "LoadingFolio",
        CodeColumn = "VehicleCode",
        VisibleColumns = new[] { "Id", "LoadingFolio", "VehicleCode", "DriverFullName", "LitersLoaded", "TotalCost", "FuelDate" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-vale-diesel",
        DisplayName = "Selector de Vales de Combustible Emitidos",
        StoredProcedureName = "stp_ValeDiesel_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "Folio",
        CodeColumn = "VehicleCode",
        VisibleColumns = new[] { "Id", "Folio", "VehicleCode", "DriverFullName", "RequestedLiters", "TotalAmount", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-estaciones-cargas-diesel",
        DisplayName = "Selector de Estaciones de Servicio y Dispensarios",
        StoredProcedureName = "stp_EstacionesCargasDiesel_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "StationName",
        CodeColumn = "StationCode",
        VisibleColumns = new[] { "Id", "StationCode", "StationName", "SupplierRfc", "HighwayLocation", "State" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-facturas-proveedor-cargas-diesel",
        DisplayName = "Selector de Facturas de Proveedores de Diésel",
        StoredProcedureName = "stp_FacturasProveedorCargasDiesel_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "FiscalUuid",
        CodeColumn = "InvoiceFolio",
        VisibleColumns = new[] { "Id", "InvoiceFolio", "FiscalUuid", "SupplierRfc", "InvoicedLiters", "InvoicedAmount" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-conciliar-cargas-diesel-bitacoras",
        DisplayName = "Selector de Bitácoras de Viaje para Conciliar Diésel",
        StoredProcedureName = "stp_ConciliarCargasDieselBitacoras_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "TripFolio",
        CodeColumn = "VehicleCode",
        VisibleColumns = new[] { "Id", "TripFolio", "VehicleCode", "DriverFullName", "DepartureDate", "ArrivalDate" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-carga-diesel-bitacora",
        DisplayName = "Selector de Cargas Asociadas a Bitácora",
        StoredProcedureName = "stp_CargaDieselBitacora_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "LoadingFolio",
        CodeColumn = "TripFolio",
        VisibleColumns = new[] { "Id", "LoadingFolio", "TripFolio", "LitersLoaded", "CostPerLiter", "TotalCost" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-carga-diesel-pedido",
        DisplayName = "Selector de Asignación de Diésel por Pedido",
        StoredProcedureName = "stp_CargaDieselPedido_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "OrderFolio",
        CodeColumn = "VehicleCode",
        VisibleColumns = new[] { "Id", "OrderFolio", "VehicleCode", "CustomerName", "EstimatedLiters" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-trabajadores-vale-diesel",
        DisplayName = "Selector de Operadores Autorizados para Vales de Diésel",
        StoredProcedureName = "stp_TrabajadoresValeDiesel_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "FullName",
        CodeColumn = "EmployeeCode",
        VisibleColumns = new[] { "Id", "EmployeeCode", "FullName", "LicenseNumber", "CardNumber" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-unidades-vale-diesel",
        DisplayName = "Selector de Unidades Habilitadas para Carga de Combustible",
        StoredProcedureName = "stp_UnidadesValeDiesel_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "UnitNumber",
        CodeColumn = "PlateNumber",
        VisibleColumns = new[] { "Id", "UnitNumber", "PlateNumber", "TankCapacityLiters", "CurrentOdometer" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-viajes-carga-diesel",
        DisplayName = "Selector de Folios de Viaje en Tránsito para Despacho",
        StoredProcedureName = "stp_ViajesCargaDiesel_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "TripFolio",
        CodeColumn = "RouteName",
        VisibleColumns = new[] { "Id", "TripFolio", "RouteName", "OriginCity", "DestinationCity", "UnitNumber" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-categorias-rendimiento",
        DisplayName = "Selector de Categorías de Rendimiento Diésel e Incentivos de Combustible",
        StoredProcedureName = "stp_ListCategoriasRendimiento_v1",
        IdColumn = "Id",
        DescriptionColumn = "CategoryName",
        CodeColumn = "CategoryCode",
        VisibleColumns = new[] { "Id", "CategoryCode", "CategoryName", "PerformanceFuelBonusTarget", "FuelBonusAmountPerTarget", "IsActive" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-nomina-prestaciones",
        DisplayName = "Selector de Prestaciones de Ley y Convenios Sindicales CANACAR",
        StoredProcedureName = "stp_NominaPrestaciones_Select_v2",
        IdColumn = "Id",
        DescriptionColumn = "Name",
        CodeColumn = "Code",
        VisibleColumns = new[] { "Id", "Code", "Name", "Description", "NumericValue", "IsActive" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-costo-ieps-combustible",
        DisplayName = "Parámetros y Estímulos Fiscales de Costo IEPS",
        StoredProcedureName = "stp_CostoIeps_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "FuelTypeDescription",
        CodeColumn = "LegalDecreeReference",
        VisibleColumns = new[] { "Id", "FuelTypeDescription", "EffectiveStartDateUtc", "EffectiveEndDateUtc", "IncentiveAmountPerLiter", "QuotaAmountPerLiter", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-tarjetas",
        DisplayName = "Tarjetas Electrónicas de Combustible y Peaje",
        StoredProcedureName = "stp_TarjetasCombustible_Select",
        IdColumn = "Id",
        DescriptionColumn = "AssignedEconomicNumber",
        CodeColumn = "CardNumberMasked",
        VisibleColumns = new[] { "Id", "CardNumberMasked", "CardProviderName", "AssignedEconomicNumber", "MonthlySpendingLimitMxn", "Status" },
        RequiresCompanyId = true
        });

    }
}
