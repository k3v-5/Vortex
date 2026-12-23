using System;
using System.Collections.Generic;
using Vortex.Domain.Lookups;

namespace Vortex.Infrastructure.Lookups.Billing;

public static class BillingLookupsPart8
{
    public static void Register(LookupRegistrationCallback register)
    {
        register(new LookupDefinition
        {
        Key = "pick-alertas-operativas-empresa",
        DisplayName = "Reglas y Catálogo de Alertas Operativas por Empresa",
        StoredProcedureName = "stp_PanelAlertas_MustraAlertas",
        IdColumn = "Id",
        DescriptionColumn = "AlertDescription",
        CodeColumn = "AlertCode",
        VisibleColumns = new[] { "Id", "AlertCode", "AlertDescription", "Severity", "MaxDelayToleranceMinutes", "IsActive" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-bases-operativas-sucursales",
        DisplayName = "Bases Operativas y Terminales de la Flota",
        StoredProcedureName = "stp_bases_List",
        IdColumn = "Id",
        DescriptionColumn = "BaseName",
        CodeColumn = "BaseCode",
        VisibleColumns = new[] { "Id", "BaseCode", "BaseName", "OperationalZone", "City", "State", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-facturas-usa-dolares",
        DisplayName = "Facturas Transfronterizas Crossborder USA en USD",
        StoredProcedureName = "stp_FacturaUSA_List",
        IdColumn = "Id",
        DescriptionColumn = "FolioFactura",
        CodeColumn = "TaxId",
        VisibleColumns = new[] { "Id", "FolioFactura", "TaxId", "Cliente", "TotalUSD", "Status", "Fecha" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-beneficiarios-facturacion-usa",
        DisplayName = "Beneficiarios y Agencias de Facturación USA",
        StoredProcedureName = "stp_FacturaUSA_Beneficiarios_Select",
        IdColumn = "Id",
        DescriptionColumn = "RazonSocial",
        CodeColumn = "BeneficiarioCode",
        VisibleColumns = new[] { "Id", "BeneficiarioCode", "RazonSocial", "TaxId", "Pais", "Moneda" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-factura-activos",
        DisplayName = "Pólizas y Facturas de Compra de Activos y Equipos TI",
        StoredProcedureName = "stp_FacturaActivo_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "VendorName",
        CodeColumn = "InvoiceFolio",
        VisibleColumns = new[] { "Id", "InvoiceFolio", "VendorRfc", "VendorName", "TotalAmountMxn", "Currency", "PurchaseDate", "DepreciationYears" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-xml-cfdi-audits",
        DisplayName = "Auditoría de Comprobantes XML CFDI 4.0",
        StoredProcedureName = "stp_XmlCfdiAuditRecords_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "Uuid",
        CodeColumn = "Folio",
        VisibleColumns = new[] { "Id", "Uuid", "Folio", "Series", "CfdiType", "IssuerRfc", "ReceiverRfc", "TotalAmountMxn", "SatStatus", "HasValidDigitalStamp" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-bases-operativas",
        DisplayName = "Terminales y Bases Operativas",
        StoredProcedureName = "stp_BasesOperativas_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "Name",
        CodeColumn = "Code",
        VisibleColumns = new[] { "Id", "Code", "Name", "LocationCity", "State", "AccountingPrefix", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-deposito-cliente",
        DisplayName = "Depósitos en Garantía de Clientes",
        StoredProcedureName = "stp_DepositoCliente_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "CustomerName",
        CodeColumn = "DepositFolio",
        VisibleColumns = new[] { "Id", "DepositFolio", "CustomerName", "DepositType", "TotalDepositAmountMxn", "AvailableBalanceMxn", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-deposito-cliente-saldo",
        DisplayName = "Depósitos con Saldo Disponible",
        StoredProcedureName = "stp_DepositoClienteSaldo_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "CustomerName",
        CodeColumn = "DepositFolio",
        VisibleColumns = new[] { "Id", "DepositFolio", "CustomerName", "AvailableBalanceMxn", "Currency", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-detalle-aplicacion-pago-factura",
        DisplayName = "Detalle de Pagos Aplicados por Factura",
        StoredProcedureName = "stp_DetalleAplicacionPagoFactura_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "InvoiceFolio",
        CodeColumn = "InvoiceFolio",
        VisibleColumns = new[] { "Id", "InvoiceFolio", "PreviousInvoiceBalanceMxn", "AppliedAmountMxn", "RemainingInvoiceBalanceMxn" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-relacion-motivo-concepto",
        DisplayName = "Relación Motivo a Concepto de Gasto",
        StoredProcedureName = "STP_ConceptosFacturacion_SelectPick",
        IdColumn = "Id",
        DescriptionColumn = "ConceptName",
        CodeColumn = "ReasonCode",
        VisibleColumns = new[] { "Id", "ReasonCode", "ReasonName", "ConceptCode", "ConceptName", "IsDeductible" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-acceso-portal-clientes",
        DisplayName = "Usuarios y Credenciales de Acceso a Portal de Clientes",
        StoredProcedureName = "stp_Beneficiario_VerificaUserPortal_2",
        IdColumn = "Id",
        DescriptionColumn = "Username",
        CodeColumn = "Username",
        VisibleColumns = new[] { "Id", "Username", "Email", "CustomerId", "CustomerName", "ContactName", "IsActive" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-portal-cuentas-activas",
        DisplayName = "Cuentas Activas de Portal Extranet",
        StoredProcedureName = "stp_PortalClientes_InfoSession",
        IdColumn = "Id",
        DescriptionColumn = "CustomerName",
        CodeColumn = "Username",
        VisibleColumns = new[] { "Id", "Username", "CustomerName", "AllowedModules", "LastLoginUtc" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-mapa-ruta-cliente",
        DisplayName = "Trazado y Puntos de Control de Rutas de Cliente",
        StoredProcedureName = "stp_RutasClientes_Select",
        IdColumn = "Id",
        DescriptionColumn = "RouteName",
        CodeColumn = "RouteCode",
        VisibleColumns = new[] { "Id", "RouteCode", "RouteName", "OriginCity", "DestinationCity", "TotalKm" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-evidencias-entrega-cliente",
        DisplayName = "Evidencias Digitales de Entrega POD del Cliente",
        StoredProcedureName = "stp_Reporte_Documentos_Adjuntos_Bitacora_V2",
        IdColumn = "Id",
        DescriptionColumn = "OriginalFileName",
        CodeColumn = "DocumentType",
        VisibleColumns = new[] { "Id", "ShipmentFolio", "DocumentType", "OriginalFileName", "ReceivedByPersonName", "EvidenceCapturedUtc" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-clientes-convenios",
        DisplayName = "Clientes con Convenios Comerciales Activos",
        StoredProcedureName = "stp_ClientesConvenios_Select",
        IdColumn = "Id",
        DescriptionColumn = "CustomerName",
        CodeColumn = "CustomerName",
        VisibleColumns = new[] { "Id", "CustomerName", "AgreementFolio", "StartDateUtc", "EndDateUtc", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-rutas-clientes-acuerdos",
        DisplayName = "Acuerdos Tarifarios de Rutas de Clientes",
        StoredProcedureName = "stp_RutasClientesAcuerdos_Select",
        IdColumn = "Id",
        DescriptionColumn = "RouteCode",
        CodeColumn = "RouteCode",
        VisibleColumns = new[] { "Id", "RouteCode", "OriginCity", "DestinationCity", "DistanceKm", "AgreedBaseRate" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-aplicar-facturas",
        DisplayName = "Facturas Pendientes de Aplicación de Cobro",
        StoredProcedureName = "stp_FacturasAplicar_Pick",
        IdColumn = "Id",
        DescriptionColumn = "ReceiverBusinessName",
        CodeColumn = "Folio",
        VisibleColumns = new[] { "Id", "Folio", "ReceiverRfc", "ReceiverBusinessName", "TotalAmount", "OutstandingBalanceAmount", "InvoiceDateUtc" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-factura-montos",
        DisplayName = "Desglose de Montos e Impuestos de Factura",
        StoredProcedureName = "stp_FacturaMontos_Pick",
        IdColumn = "Id",
        DescriptionColumn = "Folio",
        CodeColumn = "Folio",
        VisibleColumns = new[] { "Id", "Folio", "SubtotalAmount", "TransferredIvaAmount", "RetainedIvaAmount", "TotalAmount", "Currency" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-factura-montos-2",
        DisplayName = "Desglose Avanzado de Montos y Retenciones SAT",
        StoredProcedureName = "stp_FacturaMontos2_Pick",
        IdColumn = "Id",
        DescriptionColumn = "Folio",
        CodeColumn = "Folio",
        VisibleColumns = new[] { "Id", "Folio", "SubtotalAmount", "TransferredIvaAmount", "RetainedIsrAmount", "TotalAmount" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-facturable-efectivo",
        DisplayName = "Documentos Facturables y Liquidables en Efectivo",
        StoredProcedureName = "stp_FacturableEfectivo_Pick",
        IdColumn = "Id",
        DescriptionColumn = "CustomerName",
        CodeColumn = "Folio",
        VisibleColumns = new[] { "Id", "Folio", "CustomerName", "TotalAmount", "PaymentForm", "InvoiceDateUtc" },
        RequiresCompanyId = true
        });

    }
}
