using System;
using System.Collections.Generic;
using Vortex.Domain.Lookups;

namespace Vortex.Infrastructure.Lookups.Billing;

public static class BillingLookupsPart7
{
    public static void Register(LookupRegistrationCallback register)
    {
        register(new LookupDefinition
        {
        Key = "pick-facturas-relacionadas",
        DisplayName = "Selector de Facturas Relacionadas Tipo de Relación CFDI 01/04",
        StoredProcedureName = "stp_FacturasRelacionadas_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "Folio",
        CodeColumn = "FiscalUuid",
        VisibleColumns = new[] { "Id", "Series", "Folio", "FiscalUuid", "ClientBusinessName", "TotalAmount", "IssueDateUtc" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-motivo-factura",
        DisplayName = "Selector de Catálogo de Motivos de Cancelación y Sustitución SAT",
        StoredProcedureName = "stp_MotivoFactura_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "Description",
        CodeColumn = "MotiveCode",
        VisibleColumns = new[] { "Id", "MotiveCode", "Description", "RequiresReplacementUuid" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-prefactura-importes",
        DisplayName = "Selector de Prefacturas con Desglose de Retenciones e Importes",
        StoredProcedureName = "stp_PrefacturaImportes_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "Folio",
        CodeColumn = "ClientRfc",
        VisibleColumns = new[] { "Id", "Folio", "ClientBusinessName", "SubtotalAmount", "VatAmount", "RetentionVatAmount", "TotalAmount" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-agrupacion-conceptos-facturacion",
        DisplayName = "Selector de Agrupaciones de Conceptos Comerciales de Facturación",
        StoredProcedureName = "stp_AgrupacionConceptosFacturacion_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "Name",
        CodeColumn = "GroupCode",
        VisibleColumns = new[] { "Id", "GroupCode", "Name", "DefaultSatProductCode", "DefaultSatUnitCode", "AppliesVatRetention4Pct" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-configuracion-factura",
        DisplayName = "Selector de Parámetros de Configuración y Periodicidad de Facturación",
        StoredProcedureName = "stp_ConfiguracionFactura_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "ClientBusinessName",
        CodeColumn = "FrequencyType",
        VisibleColumns = new[] { "Id", "ClientId", "ClientBusinessName", "FrequencyType", "CutoffDay", "CreditDaysAllowed", "MaxCreditAmount" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-clientes-comercial",
        DisplayName = "Selector de Clientes Comerciales B2B y Cuentas Activas",
        StoredProcedureName = "stp_ClientesComercial_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "BusinessName",
        CodeColumn = "AccountCode",
        VisibleColumns = new[] { "Id", "AccountCode", "BusinessName", "RfcTaxId", "CreditLimitAmount", "CreditDays", "IsCreditBlocked", "HomologationStatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-cuentas-cliente",
        DisplayName = "Selector de Cuentas Bancarias y Convenios de Pago de Clientes",
        StoredProcedureName = "stp_CuentasCliente_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "AccountDescription",
        CodeColumn = "AccountNumber",
        VisibleColumns = new[] { "Id", "ClientId", "BankName", "AccountNumber", "ClabeInterbancaria", "Currency", "IsDefault" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-distribuidor-cliente",
        DisplayName = "Selector de Distribuidores, Sucursales y Consignatarios de Clientes",
        StoredProcedureName = "stp_DistribuidorCliente_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "DistributorName",
        CodeColumn = "DistributorCode",
        VisibleColumns = new[] { "Id", "DistributorCode", "DistributorName", "BranchCity", "StateCode", "ContactEmail", "IsActive" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-productos-clientes-externos",
        DisplayName = "Selector de Catálogo de Productos y SKUs de Clientes Externos",
        StoredProcedureName = "stp_MuestraProductosClientesExternos_v2",
        IdColumn = "Id",
        DescriptionColumn = "ProductName",
        CodeColumn = "ProductSku",
        VisibleColumns = new[] { "Id", "ProductSku", "ProductName", "ProductCategory", "SatUnitCode", "HandlingRequirements", "IsHazardous" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-requerido-timbrar-clientes",
        DisplayName = "Selector de Requisitos Mandatorios de Timbrado CFDI 4.0 por Cliente",
        StoredProcedureName = "stp_RequeridoTimbrarClientes_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "ClientName",
        CodeColumn = "RfcTaxId",
        VisibleColumns = new[] { "Id", "ClientId", "ClientName", "RfcTaxId", "RequiresPurchaseOrderRef", "RequiresDeliveryProofPod", "RequiresXmlAddenda", "DefaultCfdiUsageCode" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-documentos-iso-archivar-en",
        DisplayName = "Bóvedas y Ubicaciones de Archivo ISO",
        StoredProcedureName = "stp_DocumentosISOArchivarEn_Pick_v2",
        IdColumn = "Id",
        DescriptionColumn = "LocationName",
        CodeColumn = "LocationCode",
        VisibleColumns = new[] { "Id", "LocationCode", "LocationName", "VaultRoomOrPath", "ClassificationTier", "PhysicalCapacityBoxes" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-documentos-iso-retencion",
        DisplayName = "Tiempos de Retención y Custodia Normativa",
        StoredProcedureName = "stp_DocumentosISOTiempoRetencion_Pick_v2",
        IdColumn = "Id",
        DescriptionColumn = "Name",
        CodeColumn = "Code",
        VisibleColumns = new[] { "Id", "Code", "Name", "Description", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-tipo-relacion-cfdi-laboral",
        DisplayName = "Catálogo SAT de Tipos de Relación CFDI y Laboral",
        StoredProcedureName = "stp_TipoRelacion_Pick_v2",
        IdColumn = "Id",
        DescriptionColumn = "Description",
        CodeColumn = "RelationCode",
        VisibleColumns = new[] { "Id", "RelationCode", "Description" },
        RequiresCompanyId = false
        });

        register(new LookupDefinition
        {
        Key = "pick-cancela-factura-motivos",
        DisplayName = "Motivos de Cancelación CFDI 4.0 del SAT",
        StoredProcedureName = "stp_CancelaFactura_Motivos_Pick_v2",
        IdColumn = "Id",
        DescriptionColumn = "Description",
        CodeColumn = "SatCode",
        VisibleColumns = new[] { "Id", "SatCode", "Description", "RequiresReplacementUuid" },
        RequiresCompanyId = false
        });

        register(new LookupDefinition
        {
        Key = "pick-configuracion-factura-series",
        DisplayName = "Series y Certificados CSD de Facturación",
        StoredProcedureName = "stp_ConfiguracionFactura_Series_Pick_v2",
        IdColumn = "Id",
        DescriptionColumn = "SeriesName",
        CodeColumn = "SeriesCode",
        VisibleColumns = new[] { "Id", "SeriesCode", "SeriesName", "CurrentFolio", "CertificateNumber" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-comentarios-factura-leyendas",
        DisplayName = "Leyendas y Notas Comerciales para Facturas",
        StoredProcedureName = "stp_ComentariosFactura_Pick_v2",
        IdColumn = "Id",
        DescriptionColumn = "LegendTitle",
        CodeColumn = "LegendCode",
        VisibleColumns = new[] { "Id", "LegendCode", "LegendTitle", "LegendText" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-facturas-contrarecibo-relacion",
        DisplayName = "Facturas Pendientes de Asociar a Contrarrecibo",
        StoredProcedureName = "stp_FacturasContraRecibo_Pick_v2",
        IdColumn = "Id",
        DescriptionColumn = "InvoiceFolio",
        CodeColumn = "InvoiceFolio",
        VisibleColumns = new[] { "Id", "InvoiceFolio", "CustomerBusinessName", "TotalAmount", "PendingBalance" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-facturas-relacionadas-cfdi",
        DisplayName = "Comprobantes Fiscales para CFDI Relacionados",
        StoredProcedureName = "stp_FacturasRelacionadas_Pick_v2",
        IdColumn = "Id",
        DescriptionColumn = "InvoiceFolio",
        CodeColumn = "InvoiceUuid",
        VisibleColumns = new[] { "Id", "InvoiceUuid", "InvoiceFolio", "CustomerRfc", "TotalAmount", "StampDate" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-requerido-timbrar-clientes-lista",
        DisplayName = "Clientes con Timbrado Mandatorio Previo a Despacho",
        StoredProcedureName = "stp_ClientesRequeridoTimbrar_Pick_v2",
        IdColumn = "Id",
        DescriptionColumn = "CustomerName",
        CodeColumn = "CustomerRfc",
        VisibleColumns = new[] { "Id", "CustomerRfc", "CustomerName", "BillingFrequency", "EnforceStampBeforeDispatch" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-pronosticos-cobranza",
        DisplayName = "Pronósticos de Cobranza (CxC Clientes)",
        StoredProcedureName = "stp_PronosticosCobranza_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "PartnerName",
        CodeColumn = "ForecastFolio",
        VisibleColumns = new[] { "Id", "ForecastFolio", "PartnerName", "InvoiceNumber", "DueDateUtc", "ExpectedAmount", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-lista-facturas-proveedor-viaje",
        DisplayName = "Facturas de Terceros y Permisionarios Vinculadas a Viaje",
        StoredProcedureName = "stp_GetListaFacturasProvedorRelacionViaje",
        IdColumn = "Id",
        DescriptionColumn = "SupplierName",
        CodeColumn = "InvoiceFolio",
        VisibleColumns = new[] { "Id", "TripFolio", "SupplierName", "InvoiceFolio", "Amount", "Currency", "Status" },
        RequiresCompanyId = true
        });

    }
}
