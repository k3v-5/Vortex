using System;
using System.Collections.Generic;
using Vortex.Domain.Lookups;

namespace Vortex.Infrastructure.Lookups.Master;

public static class MasterLookupsPart6
{
    public static void Register(LookupRegistrationCallback register)
    {
        register(new LookupDefinition
        {
        Key = "pick-periodos-conciliacion-mensual",
        DisplayName = "Periodos Fiscales de Conciliación Bancaria",
        StoredProcedureName = "stp_BankConciliationPeriods_Pick_v1",
        IdColumn = "PeriodCode",
        DescriptionColumn = "PeriodDescription",
        CodeColumn = "PeriodCode",
        VisibleColumns = new[] { "PeriodCode", "PeriodDescription", "PeriodYear", "PeriodMonth", "IsClosed" },
        RequiresCompanyId = false,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-precios-terminal-tar",
        DisplayName = "Precios Oficiales de Combustible por Terminal TAR",
        StoredProcedureName = "stp_FuelTerminalPricing_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "TerminalZoneName",
        CodeColumn = "TerminalZoneCode",
        VisibleColumns = new[] { "Id", "TerminalZoneCode", "TerminalZoneName", "FuelBrand", "BasePricePerLiterExTax", "FinalPumpPriceWithTax", "IsCurrentActivePrice" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-cargas-pendientes-conciliar-cxp",
        DisplayName = "Cargas de Combustible Pendientes de Conciliar con Factura CXP",
        StoredProcedureName = "stp_UnreconciledFuelDispensations_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "DispensationTicketFolio",
        CodeColumn = "DispensationTicketFolio",
        VisibleColumns = new[] { "Id", "DispensationTicketFolio", "DispensedLiters", "TotalAmountMxn", "DispensedAtUtc", "Status" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pricing-tipos-lookup",
        DisplayName = "Tipos de Catálogo de Pricing y Cotizaciones",
        StoredProcedureName = "stp_Pricing_TipoCatalogo_List_v1",
        IdColumn = "idTipo",
        DescriptionColumn = "NombreTipo",
        CodeColumn = "Clave",
        VisibleColumns = new[] { "idTipo", "Clave", "NombreTipo", "Descripcion" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "convenio-venta-lookup",
        DisplayName = "Convenios Comerciales de Venta Vigentes",
        StoredProcedureName = "stp_ConvenioVenta_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "CustomerName",
        CodeColumn = "AgreementFolio",
        VisibleColumns = new[] { "AgreementFolio", "CustomerName", "CustomerRfc", "Currency", "Status", "ExpirationDate" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "convenio-venta-v2-lookup",
        DisplayName = "Convenios Comerciales V2 con Desglose de Servicios",
        StoredProcedureName = "stp_ConvenioVenta_Pick_v2",
        IdColumn = "Id",
        DescriptionColumn = "CustomerName",
        CodeColumn = "AgreementFolio",
        VisibleColumns = new[] { "AgreementFolio", "CustomerName", "CreditLimitMxn", "Currency", "HasHazmatCargo", "Status" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "convenio-aliados-lookup",
        DisplayName = "Convenios con Aliados Transportistas y Permisionarios B1",
        StoredProcedureName = "stp_ConvenioAliados_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "PartnerName",
        CodeColumn = "PartnerCarrierFolio",
        VisibleColumns = new[] { "PartnerCarrierFolio", "PartnerName", "AgreementType", "CommissionPercentage", "Status" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "convenio-venta-agrega-productos",
        DisplayName = "Productos Autorizados y Mercancías por Convenio",
        StoredProcedureName = "stp_ConvenioVenta_Productos_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "ProductDescription",
        CodeColumn = "ProductCode",
        VisibleColumns = new[] { "ProductCode", "ProductDescription", "HasHazmatCargo", "RequiresRefrigeration" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pedidos-pendientes-asignar-lookup",
        DisplayName = "Pedidos de Carga Pendientes de Asignar Tráfico",
        StoredProcedureName = "stp_PedidoPendientesAsignar_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "CustomerName",
        CodeColumn = "Folio",
        VisibleColumns = new[] { "Folio", "CustomerName", "RouteDescription", "ScheduledLoadingDate", "TotalWeightKg", "CargoClassification", "Status" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "orden-pedido-folio-lookup",
        DisplayName = "Catálogo de Folios y Claves de Pedidos de Clientes",
        StoredProcedureName = "stp_OrdenPedidoFolio_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "CustomerName",
        CodeColumn = "Folio",
        VisibleColumns = new[] { "Folio", "CustomerName", "BookingReference", "ContainerNumber", "Currency", "Status" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "equipo-requerido-pedido-lookup",
        DisplayName = "Equipo Requerido y Accesorios para Despacho de Pedido",
        StoredProcedureName = "stp_Pedido_EquipoRequerido_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "NombreConcepto",
        CodeColumn = "Codigo",
        VisibleColumns = new[] { "Codigo", "NombreConcepto", "Cantidad", "UnidadDeMedida" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "documentos-pedido-lookup",
        DisplayName = "Expediente Documental y Archivos Adjuntos del Pedido",
        StoredProcedureName = "stp_PedidoArchivosAdjuntos_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "OriginalFileName",
        CodeColumn = "DocumentCategory",
        VisibleColumns = new[] { "DocumentCategory", "OriginalFileName", "FileSizeBytes", "DigitalSignatureSha256", "CreatedAtUtc" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "distribuidor-pedido-lookup",
        DisplayName = "Distribuidores y Puntos de Entrega Autorizados por Cliente",
        StoredProcedureName = "stp_DistribuidorPedido_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "NombreDistribuidor",
        CodeColumn = "CodigoDistribuidor",
        VisibleColumns = new[] { "CodigoDistribuidor", "NombreDistribuidor", "Localidad", "RfcDistribuidor" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "distribuidor-pedido-devolucion-lookup",
        DisplayName = "Distribuidores y Plantas para Devoluciones de Mercancía",
        StoredProcedureName = "stp_DistribuidorPedidoDevolucion_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "NombreDistribuidor",
        CodeColumn = "CodigoDistribuidor",
        VisibleColumns = new[] { "CodigoDistribuidor", "NombreDistribuidor", "Localidad", "MotivoDevolucion" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "ordenes-mtto-tareas-lookup",
        DisplayName = "Órdenes de Mantenimiento y Partidas de Tareas",
        StoredProcedureName = "stp_OrdenMttoTarea_Pick_v9",
        IdColumn = "Id",
        DescriptionColumn = "Folio",
        CodeColumn = "EquipmentCode",
        VisibleColumns = new[] { "Folio", "EquipmentCode", "OrderType", "Status", "EstimatedCostMxn", "TotalActualCostMxn" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "gasolineras-layout-masivo-lookup",
        DisplayName = "Layout Masivo de Cargas de Gasolineras",
        StoredProcedureName = "stp_GasolinerasLayoutMasivo_Pick_v9",
        IdColumn = "Id",
        DescriptionColumn = "EstacionNombre",
        CodeColumn = "EstacionCodigo",
        VisibleColumns = new[] { "EstacionCodigo", "EstacionNombre", "RfcEstacion", "TipoCombustible", "LitrosTotales" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "cargas-autoconsumo-lookup",
        DisplayName = "Recepciones de Combustible en Tanque de Autoconsumo",
        StoredProcedureName = "stp_CargasAutoconsumo_Pick_v9",
        IdColumn = "Id",
        DescriptionColumn = "RemisionFolio",
        CodeColumn = "ReceptionFolio",
        VisibleColumns = new[] { "ReceptionFolio", "TankCode", "VendorName", "InvoicedLiters", "PhysicalLitersReceived", "Status" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "carrier-madrinas-lookup",
        DisplayName = "Madrinas / Camiones Nodriza Automotrices",
        StoredProcedureName = "stp_Madrinas_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "CarrierModel",
        CodeColumn = "EconomicNumber",
        VisibleColumns = new[] { "EconomicNumber", "PlateNumber", "CarrierModel", "MaxCapacityUnits", "UpperDeckCapacity", "LowerDeckCapacity", "Status", "CurrentYardLocation" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "vin-disponibles-lookup",
        DisplayName = "Vehículos VIN Disponibles para Carga",
        StoredProcedureName = "stp_VIN_Disponibles_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "VehicleModel",
        CodeColumn = "Vin",
        VisibleColumns = new[] { "Vin", "OemManufacturer", "VehicleModel", "ColorDescription", "BodyType", "DestinationDealershipName", "UnitTariffMxn", "CurrentStatus" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "vin-activos-lookup",
        DisplayName = "Padrón Maestro de VINs en Tránsito",
        StoredProcedureName = "stp_VIN_Activos_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "VehicleModel",
        CodeColumn = "Vin",
        VisibleColumns = new[] { "Vin", "OemManufacturer", "VehicleModel", "DestinationCity", "DestinationState", "CommercialInvoiceFolio", "CurrentStatus" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

    }
}
