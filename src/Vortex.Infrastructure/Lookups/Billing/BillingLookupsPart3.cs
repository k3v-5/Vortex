using System;
using System.Collections.Generic;
using Vortex.Domain.Lookups;

namespace Vortex.Infrastructure.Lookups.Billing;

public static class BillingLookupsPart3
{
    public static void Register(LookupRegistrationCallback register)
    {
        register(new LookupDefinition
        {
        Key = "pick-clientes-addenda",
        DisplayName = "Clientes con Requerimiento de Addenda Comercial",
        StoredProcedureName = "stp_Clientes_Addenda_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "CustomerName",
        CodeColumn = "VendorCode",
        VisibleColumns = new[] { "Id", "CustomerName", "AddendaType", "VendorCode", "StoreCedisCode", "IsActive" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-viajes-pendientes-facturar",
        DisplayName = "Viajes Entregados Pendientes de Facturación",
        StoredProcedureName = "stp_Viajes_PendientesFacturar_Pick_v1",
        IdColumn = "TripAssignmentId",
        DescriptionColumn = "CustomerName",
        CodeColumn = "TripFolio",
        VisibleColumns = new[] { "TripAssignmentId", "TripFolio", "CustomerName", "OriginCity", "DestinationCity", "EstimatedFreightAmount" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-complementos-pago",
        DisplayName = "Complementos de Recepción de Pagos (REP 2.0)",
        StoredProcedureName = "stp_ComplementoPago_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "CustomerName",
        CodeColumn = "Folio",
        VisibleColumns = new[] { "Id", "Folio", "CustomerName", "PaymentDateUtc", "TotalAmountPaid", "Status", "FiscalUuid" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-pronostico-cobranza",
        DisplayName = "Facturas en Pronóstico de Cobranza y Cartera",
        StoredProcedureName = "stp_PronosticoCobranza_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "CustomerName",
        CodeColumn = "InvoiceFolio",
        VisibleColumns = new[] { "Id", "InvoiceFolio", "CustomerName", "DueDateUtc", "CurrentBalance", "ProjectedCollectionAmount", "RiskLevel" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-facturas-proveedor-cxp",
        DisplayName = "Facturas Fiscales de Proveedor (CxP)",
        StoredProcedureName = "stp_ComprobanteFiscalProveedores_List",
        IdColumn = "Id",
        DescriptionColumn = "VendorName",
        CodeColumn = "Folio",
        VisibleColumns = new[] { "Id", "Folio", "Serie", "VendorName", "VendorRfc", "TotalAmount", "PendingBalance", "Status" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-factura-cliente-proveedor-neteo",
        DisplayName = "Facturas Cliente y Proveedor Candidatas a Neteo",
        StoredProcedureName = "stp_NeteoFacturas_SelectPick",
        IdColumn = "Id",
        DescriptionColumn = "Nombre",
        CodeColumn = "Folio",
        VisibleColumns = new[] { "Id", "Folio", "Tipo", "Nombre", "RFC", "Total", "Saldo" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-facturas-proveedor-viaje",
        DisplayName = "Facturas de Proveedor Permisionario para Conciliación de Viaje",
        StoredProcedureName = "stp_FacturasProveedor_ViajePermisionario_List",
        IdColumn = "idFacturaProveedor",
        DescriptionColumn = "UUID",
        CodeColumn = "FolioFactura",
        VisibleColumns = new[] { "idFacturaProveedor", "FolioFactura", "UUID", "Total", "FechaEmision", "EstatusSat" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-facturas-proveedor-casetas",
        DisplayName = "Facturas Fiscales CFDI de Concesionarias de Peaje Pendientes",
        StoredProcedureName = "stp_BuscarFacturasProveedor_CasetasCFDI_v2pendientes",
        IdColumn = "idFactura",
        DescriptionColumn = "UUID_Docto",
        CodeColumn = "Folio",
        VisibleColumns = new[] { "idFactura", "Folio", "UUID_Docto", "Proveedor", "Total_Docto", "FechaDocto", "EstatusConciliacion" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-rutas-clientes",
        DisplayName = "Rutas Comerciales y Tarifas por Cliente",
        StoredProcedureName = "stp_RutasCliente_Select_v3",
        IdColumn = "ID",
        DescriptionColumn = "RutaCliente",
        CodeColumn = "idRutaCliente",
        VisibleColumns = new[] { "ID", "idRutaCliente", "RutaCliente", "Cliente", "Kilometros", "TipoCobro", "Tarifa", "Estatus" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-rutas-clientes-acuerdos",
        DisplayName = "Rutas con Acuerdos y Convenios Comerciales",
        StoredProcedureName = "stp_RutasClientes_Acuerdos_List",
        IdColumn = "ID",
        DescriptionColumn = "Acuerdo",
        CodeColumn = "idAcuerdo",
        VisibleColumns = new[] { "ID", "idAcuerdo", "Acuerdo", "Cliente", "Ruta", "Vigencia", "Estatus" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-rutinas-preventivas",
        DisplayName = "Rutinas de Mantenimiento Preventivo por Odómetro / Horas",
        StoredProcedureName = "stp_TareasPreventivas_GetByTareaId",
        IdColumn = "idTarea",
        DescriptionColumn = "Nombre",
        CodeColumn = "CodigoTarea",
        VisibleColumns = new[] { "idTarea", "CodigoTarea", "Nombre", "CadaKm", "CadaHoras", "AvisoKm1", "AvisoKm2", "Estatus" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-evidencias-cliente",
        DisplayName = "Evidencias Digitales Registradas por Cliente",
        StoredProcedureName = "stp_EvidenciasCliente_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "CustomerName",
        CodeColumn = "CustomerCode",
        VisibleColumns = new[] { "Id", "CustomerCode", "CustomerName", "Folio", "Status" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-expedientes-pendientes-facturacion",
        DisplayName = "Expedientes POD Pendientes de Liberación para Facturación",
        StoredProcedureName = "stp_ExpedientesPendientesFacturacion_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "Folio",
        CodeColumn = "AssignmentOrderFolio",
        VisibleColumns = new[] { "Id", "Folio", "AssignmentOrderFolio", "CustomerName", "PlannedDeliveryUtc", "Status" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-facturas-cartera",
        DisplayName = "Facturas de Flete en Cartera por Cobrar (AR)",
        StoredProcedureName = "stp_FacturasCarteraCobranza_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "InvoiceFolio",
        CodeColumn = "CustomerName",
        VisibleColumns = new[] { "Id", "InvoiceFolio", "CustomerName", "IssuedAtUtc", "DueDateUtc", "TotalAmount", "OutstandingBalance", "OverdueDays" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-pronosticos-cobranza",
        DisplayName = "Partidas Proyectadas de Pronóstico de Cobranza",
        StoredProcedureName = "stp_PronosticosCobranza_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "ForecastFolio",
        CodeColumn = "PeriodDescription",
        VisibleColumns = new[] { "Id", "ForecastFolio", "PeriodDescription", "CutoffDateUtc", "TotalProjectedAmount", "TotalCollectedAmount", "ComplianceRatePercentage" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-addendas-masivas",
        DisplayName = "Addendas Comerciales Retail Inyectadas",
        StoredProcedureName = "stp_AddendasRetail_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "InvoiceFolio",
        CodeColumn = "PurchaseOrderNumber",
        VisibleColumns = new[] { "Id", "InvoiceFolio", "CustomerName", "PurchaseOrderNumber", "AddendaType", "IsSchemaValid", "IsInjectedToXml" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-clientes-addenda",
        DisplayName = "Clientes Corporativos con Addenda Retail Requerida",
        StoredProcedureName = "stp_ClientesAddendaRetail_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "CustomerName",
        CodeColumn = "CustomerCode",
        VisibleColumns = new[] { "Id", "CustomerCode", "CustomerName", "AddendaType", "VendorGlnNumber" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-frecuencia-facturacion",
        DisplayName = "Reglas de Frecuencia y Consolidación de Facturación",
        StoredProcedureName = "stp_FrecuenciaFacturacion_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "CustomerName",
        CodeColumn = "Frequency",
        VisibleColumns = new[] { "Id", "CustomerCode", "CustomerName", "Frequency", "CutoffDayOfWeek", "ConsolidateMultipleTripsInSingleInvoice" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-cortes-cobranza",
        DisplayName = "Cortes Semanales y Mensuales de Flujo de Efectivo",
        StoredProcedureName = "stp_CortesCobranzaFlujo_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "PeriodDescription",
        CodeColumn = "CutoffDateUtc",
        VisibleColumns = new[] { "Id", "PeriodDescription", "CutoffDateUtc", "TotalCollectedAmount", "IsClosed" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-facturas-proveedor",
        DisplayName = "Facturas de Proveedores en Bóveda Fiscal",
        StoredProcedureName = "stp_FacturasProveedor_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "InvoiceFolio",
        CodeColumn = "VendorLegalName",
        VisibleColumns = new[] { "Id", "InvoiceFolio", "FiscalUuid", "VendorRfc", "VendorLegalName", "TotalAmount", "OutstandingBalance", "ApprovalStatus", "SatStatus" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

    }
}
