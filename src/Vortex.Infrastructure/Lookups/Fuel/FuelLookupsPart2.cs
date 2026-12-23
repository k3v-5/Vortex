using System;
using System.Collections.Generic;
using Vortex.Domain.Lookups;

namespace Vortex.Infrastructure.Lookups.Fuel;

public static class FuelLookupsPart2
{
    public static void Register(LookupRegistrationCallback register)
    {
        register(new LookupDefinition
        {
        Key = "pick-estaciones-combustible",
        DisplayName = "Estaciones de Servicio y Dispensarios Internos",
        StoredProcedureName = "stp_FuelStations_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "StationName",
        CodeColumn = "StationCode",
        VisibleColumns = new[] { "Id", "StationCode", "StationName", "StationType", "Rfc", "City", "HasActiveConvenio" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "remolques-asignacion-despacho-lookup",
        DisplayName = "Selector de Remolques para Asignación a Despacho",
        StoredProcedureName = "stp_RemolquesAsignacion_Pick_v9",
        IdColumn = "Id",
        DescriptionColumn = "EquipmentCode",
        CodeColumn = "EquipmentCode",
        VisibleColumns = new[] { "EquipmentCode", "EquipmentType", "Brand", "CurrentLocationYard", "TargetSetPointTemperatureCelsius", "IsAvailableForDispatch" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "carga-vales-diesel-lookup",
        DisplayName = "Vales y Cargas de Diésel Autoconsumo",
        StoredProcedureName = "stp_CargaValeDiesel_Pick_v9",
        IdColumn = "Id",
        DescriptionColumn = "TractorCode",
        CodeColumn = "DispensationFolio",
        VisibleColumns = new[] { "DispensationFolio", "TractorCode", "OperatorName", "LitersDispensed", "OdometerKm", "TotalCostMxn" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "convenios-venta-combustible-lookup",
        DisplayName = "Convenios de Venta y Suministro de Combustible",
        StoredProcedureName = "stp_ConveniosVentaCombustible_Pick_v9",
        IdColumn = "Id",
        DescriptionColumn = "CustomerName",
        CodeColumn = "AgreementCode",
        VisibleColumns = new[] { "AgreementCode", "CustomerName", "FuelType", "PriceFormulaType", "PricePerLiterMxn", "Status" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "costeo-diesel-compras-lookup",
        DisplayName = "Costeo de Adquisición de Diésel a Granel",
        StoredProcedureName = "stp_CosteoDieselCompras_Pick_v9",
        IdColumn = "Id",
        DescriptionColumn = "VendorName",
        CodeColumn = "BatchFolio",
        VisibleColumns = new[] { "BatchFolio", "VendorName", "PurchasedLiters", "NetCostPerLiterMxn", "IepsPerLiterMxn", "TotalAmountMxn" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "cxp-cargas-diesel-lookup",
        DisplayName = "Cuentas por Pagar de Cargas de Diésel",
        StoredProcedureName = "stp_CxPCargasDiesel_Pick_v9",
        IdColumn = "Id",
        DescriptionColumn = "VendorName",
        CodeColumn = "InvoiceUuid",
        VisibleColumns = new[] { "InvoiceUuid", "VendorName", "TotalInvoicedAmount", "PendingBalanceMxn", "DueDateUtc" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "correo-autorizacion-combustible-lookup",
        DisplayName = "Notificaciones de Autorización de Combustible",
        StoredProcedureName = "stp_EnviaCorreoAutorizacionCombustible_Pick_v9",
        IdColumn = "Id",
        DescriptionColumn = "RecipientEmail",
        CodeColumn = "NotificationCode",
        VisibleColumns = new[] { "NotificationCode", "RecipientEmail", "Subject", "SentDateUtc", "Status" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "unidad-carga-diesel-lookup",
        DisplayName = "Unidades Habilitadas para Carga en Patio",
        StoredProcedureName = "stp_UnidadCargaDiesel_Pick_v9",
        IdColumn = "Id",
        DescriptionColumn = "EconomicNumber",
        CodeColumn = "LicensePlate",
        VisibleColumns = new[] { "EconomicNumber", "LicensePlate", "VehicleType", "TankCapacityLiters", "CurrentOdometerKm", "IsActive" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "vale-diesel-externo-lookup",
        DisplayName = "Vales de Combustible para Estaciones Externas",
        StoredProcedureName = "stp_ValeDieselExterno_Pick_v9",
        IdColumn = "Id",
        DescriptionColumn = "VoucherFolio",
        CodeColumn = "GasStationName",
        VisibleColumns = new[] { "VoucherFolio", "GasStationName", "TractorCode", "OperatorName", "AuthorizedLiters", "Status" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "viajes-carga-diesel-lookup",
        DisplayName = "Viajes Activos Vinculados a Carga de Diésel",
        StoredProcedureName = "stp_ViajesCargaDiesel_Pick_v9",
        IdColumn = "Id",
        DescriptionColumn = "TripFolio",
        CodeColumn = "RouteName",
        VisibleColumns = new[] { "TripFolio", "TractorCode", "RouteName", "OriginCity", "DestinationCity", "Status" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "agrega-vale-diesel-convenio-lookup",
        DisplayName = "Asociación de Vales a Convenios Comerciales",
        StoredProcedureName = "stp_AgregaValeDieselConvenioVenta_Pick_v9",
        IdColumn = "Id",
        DescriptionColumn = "AgreementName",
        CodeColumn = "AgreementCode",
        VisibleColumns = new[] { "AgreementCode", "AgreementName", "ClientName", "MaxLitersPerTrip", "DiscountPerLiter" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "bitacora-layout-combustible-lookup",
        DisplayName = "Bitácoras para Cargas de Combustible por Layout",
        StoredProcedureName = "stp_BitacoraLayoutCombustible_Pick_v9",
        IdColumn = "Id",
        DescriptionColumn = "LogFolio",
        CodeColumn = "BatchNumber",
        VisibleColumns = new[] { "BatchNumber", "LogFolio", "RecordsCount", "TotalLiters", "ProcessedDateUtc", "Status" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "conciliar-diesel-bitacoras-lookup",
        DisplayName = "Conciliación de Cargas Diésel contra Bitácora de Viaje",
        StoredProcedureName = "stp_ConciliarDieselBitacoras_Pick_v9",
        IdColumn = "Id",
        DescriptionColumn = "TripFolio",
        CodeColumn = "TractorCode",
        VisibleColumns = new[] { "TripFolio", "TractorCode", "DispensedLiters", "LoggedKm", "CalculatedEfficiencyKmpl", "VarianceStatus" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "tanques-combustible-patio-lookup",
        DisplayName = "Tanques de Almacenamiento a Granel en Patio",
        StoredProcedureName = "stp_TanquesCombustiblePatio_Pick_v9",
        IdColumn = "Id",
        DescriptionColumn = "TankName",
        CodeColumn = "TankCode",
        VisibleColumns = new[] { "TankCode", "TankName", "YardLocation", "FuelType", "NominalCapacityLiters", "CurrentVolumeLiters", "Status" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "bombas-dispensarios-patio-lookup",
        DisplayName = "Dispensarios y Bombas Despachadoras de Patio",
        StoredProcedureName = "stp_BombasDispensariosPatio_Pick_v9",
        IdColumn = "Id",
        DescriptionColumn = "DispensaryName",
        CodeColumn = "DispensaryCode",
        VisibleColumns = new[] { "DispensaryCode", "DispensaryName", "TankCode", "CurrentElectronicTotalizerLiters", "FlowRateLitersPerMinute", "IsActive" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "traspasos-combustible-patio-lookup",
        DisplayName = "Traspasos de Combustible entre Tanques y Patios",
        StoredProcedureName = "stp_TraspasosCombustiblePatio_Pick_v9",
        IdColumn = "Id",
        DescriptionColumn = "TransferFolio",
        CodeColumn = "SourceTankCode",
        VisibleColumns = new[] { "TransferFolio", "SourceTankCode", "TargetTankCode", "TransferredLitersSent", "TransferredLitersReceived", "Status" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-vale-diesel",
        DisplayName = "Vales de Combustible Diesel",
        StoredProcedureName = "stp_cargadiesel_pick_V4",
        IdColumn = "id",
        DescriptionColumn = "Folio",
        CodeColumn = "TractorUnitCode",
        VisibleColumns = new[] { "id", "Folio", "OperatorName", "TractorUnitCode", "AuthorizedLiters", "TotalAmount", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-vale-diesel-externo",
        DisplayName = "Vales de Diesel Foráneos y Externos",
        StoredProcedureName = "stp_cargadiesel_pick_V4",
        IdColumn = "id",
        DescriptionColumn = "Folio",
        CodeColumn = "StationOrVendorName",
        VisibleColumns = new[] { "id", "Folio", "OperatorName", "TractorUnitCode", "StationOrVendorName", "AuthorizedLiters", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-carga-vale-diesel",
        DisplayName = "Cargas y Despachos de Diesel Conciliados",
        StoredProcedureName = "stp_cargadiesel_ConciliarBitacora_pick_v3",
        IdColumn = "id",
        DescriptionColumn = "NotaVale",
        CodeColumn = "Litros",
        VisibleColumns = new[] { "id", "NotaVale", "Litros", "PrecioUnitario", "MontoTotal", "EstatusConciliacion" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-trabajadores-vale-diesel",
        DisplayName = "Operadores para Asignación de Vales de Diesel",
        StoredProcedureName = "stp_TrabajadoresActivos_Pick_v2",
        IdColumn = "id",
        DescriptionColumn = "NombreCompleto",
        CodeColumn = "NumEmpleado",
        VisibleColumns = new[] { "id", "NumEmpleado", "NombreCompleto", "RFC", "TipoLicencia", "VigenciaLicencia" },
        RequiresCompanyId = true
        });

    }
}
