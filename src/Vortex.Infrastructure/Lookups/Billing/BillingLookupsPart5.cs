using System;
using System.Collections.Generic;
using Vortex.Domain.Lookups;

namespace Vortex.Infrastructure.Lookups.Billing;

public static class BillingLookupsPart5
{
    public static void Register(LookupRegistrationCallback register)
    {
        register(new LookupDefinition
        {
        Key = "pick-facturas-proveedor-salidas-almacen",
        DisplayName = "Selector de Facturas Vinculadas a Salidas Imputables",
        StoredProcedureName = "stp_FacturasProveedorSalidasAlmacen_Pick_v1",
        IdColumn = "Factura",
        DescriptionColumn = "Proveedor",
        CodeColumn = "Factura",
        VisibleColumns = new[] { "Factura", "Proveedor", "FolioSalida", "ImporteMxn", "Estatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-retencion-informacion-pagos",
        DisplayName = "Constancias de Retención e Información de Pagos SAT",
        StoredProcedureName = "stp_RetencionInfoPagos_List_V1",
        IdColumn = "id",
        DescriptionColumn = "NombreReceptor",
        CodeColumn = "FolioInt",
        VisibleColumns = new[] { "id", "FolioInt", "UuidSat", "FechaExpedicion", "CveRetenc", "DescRetenc", "NombreReceptor", "MontoTotRet", "EstadoTimbrado" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-uso-cfdi",
        DisplayName = "Catálogo Maestro de Usos de CFDI SAT",
        StoredProcedureName = "stp_UsoCFDI_SelectFiltros",
        IdColumn = "id",
        DescriptionColumn = "Descripcion",
        CodeColumn = "Clave",
        VisibleColumns = new[] { "id", "Clave", "Descripcion", "AplicaFisica", "AplicaMoral", "RegimenesPermitidos" },
        RequiresCompanyId = false
        });

        register(new LookupDefinition
        {
        Key = "pick-uso-cfdi-comprobante-fiscal",
        DisplayName = "Usos de CFDI para Comprobantes Fiscales",
        StoredProcedureName = "stp_UsoCFDI_ComprobanteFiscal_List",
        IdColumn = "id",
        DescriptionColumn = "Descripcion",
        CodeColumn = "Clave",
        VisibleColumns = new[] { "id", "Clave", "Descripcion", "RegimenFiscal" },
        RequiresCompanyId = false
        });

        register(new LookupDefinition
        {
        Key = "pick-uso-cfdi-comprobante-fiscal-proveedores",
        DisplayName = "Usos de CFDI para Gastos y Comprobantes de Proveedores",
        StoredProcedureName = "stp_UsoCFDI_Proveedores_List",
        IdColumn = "id",
        DescriptionColumn = "Descripcion",
        CodeColumn = "Clave",
        VisibleColumns = new[] { "id", "Clave", "Descripcion", "AplicaProveedor", "Estatus" },
        RequiresCompanyId = false
        });

        register(new LookupDefinition
        {
        Key = "pick-uso-cfdi-factura",
        DisplayName = "Usos de CFDI Aplicables a Facturación de Clientes",
        StoredProcedureName = "stp_UsoCFDI_Factura_List",
        IdColumn = "id",
        DescriptionColumn = "Descripcion",
        CodeColumn = "Clave",
        VisibleColumns = new[] { "id", "Clave", "Descripcion", "Estatus" },
        RequiresCompanyId = false
        });

        register(new LookupDefinition
        {
        Key = "pick-cancelacion-cfdi01",
        DisplayName = "Comprobantes Sustitutos para Cancelación Motivo 01",
        StoredProcedureName = "stp_CancelacionCFDI_Motivo01_Sustitutos_List",
        IdColumn = "id",
        DescriptionColumn = "RazonSocialReceptor",
        CodeColumn = "UuidSat",
        VisibleColumns = new[] { "id", "Serie", "Folio", "UuidSat", "FechaTimbrado", "RazonSocialReceptor", "Total", "Moneda" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-cancelacion-cfdi02",
        DisplayName = "Folios Fiscales para Cancelación Motivo 02 sin Relación",
        StoredProcedureName = "stp_CancelacionCFDI_Motivo02_List",
        IdColumn = "id",
        DescriptionColumn = "RazonSocialReceptor",
        CodeColumn = "UuidSat",
        VisibleColumns = new[] { "id", "Serie", "Folio", "UuidSat", "FechaEmision", "Total", "EstatusSAT" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-cancelacion-cfdi-madrinas",
        DisplayName = "CFDIs Vinculados a Traslado de Madrinas y Nodrizas",
        StoredProcedureName = "stp_CancelacionCFDI_Madrinas_List",
        IdColumn = "id",
        DescriptionColumn = "RazonSocial",
        CodeColumn = "UuidSat",
        VisibleColumns = new[] { "id", "Folio", "UuidSat", "UnidadEco", "TipoEquipo", "FechaViaje", "Total" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-complementos-carta-porte-clientes-externos",
        DisplayName = "Complementos Carta Porte Compartidos con Clientes Externos",
        StoredProcedureName = "stp_CartaPorte_ClientesExternos_List",
        IdColumn = "id",
        DescriptionColumn = "ClienteDestinatario",
        CodeColumn = "IdCcp",
        VisibleColumns = new[] { "id", "IdCcp", "FolioCFDI", "ClienteDestinatario", "Origen", "Destino", "PlacaTracto", "FechaSalida" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-complemento-pagos",
        DisplayName = "Complementos de Pago CFDI 4.0 REP 2.0",
        StoredProcedureName = "stp_ComplementoPagos_Pick_v1",
        IdColumn = "id",
        DescriptionColumn = "Folio",
        CodeColumn = "UuidSat",
        VisibleColumns = new[] { "id", "Serie", "Folio", "UuidSat", "FechaEmision", "MontoTotal", "NombreReceptor", "EstatusTimbrado" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-deposito-cliente-saldo",
        DisplayName = "Depósitos de Cliente con Saldo Remanente a Favor",
        StoredProcedureName = "stp_DepositoClienteSaldo_Pick_v1",
        IdColumn = "id",
        DescriptionColumn = "Concepto",
        CodeColumn = "Folio",
        VisibleColumns = new[] { "id", "Folio", "FechaDeposito", "ImporteTotal", "SaldoDisponible", "ClienteNombre", "Moneda", "Estatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-detalle-pagos-factura",
        DisplayName = "Desglose de Partidas y Pagos Aplicados a Factura",
        StoredProcedureName = "stp_DetallePagosFactura_Pick_v1",
        IdColumn = "id",
        DescriptionColumn = "FolioDR",
        CodeColumn = "UuidFactura",
        VisibleColumns = new[] { "id", "SerieDR", "FolioDR", "NumParcialidad", "ImpSaldoAnt", "ImpPagado", "ImpSaldoInsoluto", "FechaAplicacion" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-factura-activos-conceptos",
        DisplayName = "Conceptos de Facturación y Enajenación de Activos",
        StoredProcedureName = "stp_FacturaActivo_Conceptos_List",
        IdColumn = "Id",
        DescriptionColumn = "Name",
        CodeColumn = "Code",
        VisibleColumns = new[] { "Id", "Code", "Name", "CountsForSales", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-factura-activo-proveedores",
        DisplayName = "Proveedores y Facturas de Compra de Activos",
        StoredProcedureName = "stp_FacturaActivo_Proveedores_List",
        IdColumn = "Id",
        DescriptionColumn = "ProviderName",
        CodeColumn = "ProviderRfc",
        VisibleColumns = new[] { "Id", "ProviderInvoiceFolio", "ProviderRfc", "ProviderName", "TotalAmount", "Currency", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-factura-activo-pedidos-asignados",
        DisplayName = "Pedidos y Centros de Costos Asignados a Activos",
        StoredProcedureName = "stp_FacturaActivo_PedidosAsignados_List",
        IdColumn = "OrderId",
        DescriptionColumn = "CustomerName",
        CodeColumn = "OrderFolio",
        VisibleColumns = new[] { "OrderId", "OrderFolio", "CustomerName", "Origin", "Destination", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-facturas-proveedor-vale-maniobras",
        DisplayName = "Facturas de Proveedor para Vales de Maniobra",
        StoredProcedureName = "stp_Proveedores_FacturasValeManiobras",
        IdColumn = "Id",
        DescriptionColumn = "InvoiceUuid",
        CodeColumn = "InvoiceSeriesFolio",
        VisibleColumns = new[] { "Id", "InvoiceSeriesFolio", "InvoiceUuid", "VendorLegalName", "InvoicedAmount" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-facturas-proveedor-maniobras",
        DisplayName = "Conciliación de Facturas contra Vales de Maniobra",
        StoredProcedureName = "stp_ConciliarValeManiobrasFactura_Select",
        IdColumn = "Id",
        DescriptionColumn = "InvoiceUuid",
        CodeColumn = "VoucherFolio",
        VisibleColumns = new[] { "Id", "VoucherFolio", "InvoiceUuid", "VoucherAmount", "InvoicedAmount", "VarianceAmount", "ReconciliationStatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-carta-porte",
        DisplayName = "Comprobantes de Carta Porte CFDI 4.0",
        StoredProcedureName = "stp_cartaporte_list",
        IdColumn = "Id",
        DescriptionColumn = "ClientName",
        CodeColumn = "Folio",
        VisibleColumns = new[] { "Id", "Folio", "Series", "DocumentType", "ClientName", "StampingStatus", "TotalAmount" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-complementos-carta-porte-clientes-externos",
        DisplayName = "Complementos de Carta Porte para Clientes Externos",
        StoredProcedureName = "stp_MuestraProductosClientesExternos_v2",
        IdColumn = "Id",
        DescriptionColumn = "ClientName",
        CodeColumn = "ProductCode",
        VisibleColumns = new[] { "Id", "ProductCode", "Description", "ClientName", "UnitCode", "GrossWeight" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-seguros-carta-porte",
        DisplayName = "Pólizas de Seguro para Autotransporte Federal",
        StoredProcedureName = "stp_Seguros_CartaPorte_List",
        IdColumn = "Id",
        DescriptionColumn = "CivilLiabilityInsurer",
        CodeColumn = "CivilLiabilityPolicyNumber",
        VisibleColumns = new[] { "Id", "CivilLiabilityInsurer", "CivilLiabilityPolicyNumber", "EnvironmentalInsurer", "InsuranceCoverageAmount" },
        RequiresCompanyId = true
        });

    }
}
