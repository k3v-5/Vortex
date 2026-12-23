using System;
using System.Collections.Generic;
using Vortex.Domain.Lookups;

namespace Vortex.Infrastructure.Lookups.Billing;

public static class BillingLookupsPart6
{
    public static void Register(LookupRegistrationCallback register)
    {
        register(new LookupDefinition
        {
        Key = "pick-mercancias-carta-porte",
        DisplayName = "Mercancías y Bienes SAT Carta Porte",
        StoredProcedureName = "stp_Mercancias_CartaPorte_List",
        IdColumn = "Id",
        DescriptionColumn = "Description",
        CodeColumn = "SatProductCode",
        VisibleColumns = new[] { "Id", "SatProductCode", "Description", "SatUnitCode", "WeightInKg" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-ubicaciones-carta-porte",
        DisplayName = "Ubicaciones y Nodos de Ruta Carta Porte",
        StoredProcedureName = "stp_Ubicaciones_CartaPorte_List",
        IdColumn = "Id",
        DescriptionColumn = "NameOrBusinessName",
        CodeColumn = "LocationCodeIdSat",
        VisibleColumns = new[] { "Id", "LocationCodeIdSat", "LocationType", "TaxIdRfc", "NameOrBusinessName", "StateCode" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-facturas-cxp",
        DisplayName = "Catálogo de Facturas CXP Pendientes de Liquidación",
        StoredProcedureName = "stp_FacturasCXP_List",
        IdColumn = "Id",
        DescriptionColumn = "Folio",
        CodeColumn = "UUID",
        VisibleColumns = new[] { "Id", "Folio", "UUID", "Proveedor", "FechaEmision", "Total", "Saldo" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-factura-neteo-cliente-proveedor",
        DisplayName = "Facturas para Neteo y Compensación de Cartera",
        StoredProcedureName = "stp_NetoFacturasCliente_Select_1",
        IdColumn = "Id",
        DescriptionColumn = "Factura",
        CodeColumn = "Cliente",
        VisibleColumns = new[] { "Id", "Factura", "Cliente", "Total", "Saldo", "Fecha" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-factura-proveedor-2",
        DisplayName = "Facturas de Proveedores para Comprobación Contable",
        StoredProcedureName = "stp_Get_ComprobanteFiscal_Factura_Proveedor_v40",
        IdColumn = "Id",
        DescriptionColumn = "Folio",
        CodeColumn = "UUID",
        VisibleColumns = new[] { "Id", "Folio", "UUID", "RFC", "RazonSocial", "Total" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-facturas-proveedor-oc",
        DisplayName = "Facturas de Proveedor Conciliadas con Órdenes de Compra",
        StoredProcedureName = "stp_SalidaAlmacenConsigna_ConciliarFactura",
        IdColumn = "Id",
        DescriptionColumn = "Folio",
        CodeColumn = "OrdenCompra",
        VisibleColumns = new[] { "Id", "Folio", "OrdenCompra", "Proveedor", "Total", "Estatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-facturas-proveedor-poliza",
        DisplayName = "Pólizas Contables y Facturas de Proveedores",
        StoredProcedureName = "stp_PolizaNeteoFacturaProveedor",
        IdColumn = "Id",
        DescriptionColumn = "Poliza",
        CodeColumn = "Proveedor",
        VisibleColumns = new[] { "Id", "Poliza", "Proveedor", "Importe", "FechaPoliza" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-facturas-proveedor-arrendamiento",
        DisplayName = "Facturas de Arrendamiento Financiero y Puro",
        StoredProcedureName = "stp_FacturasProveedorArrendamiento_List",
        IdColumn = "Id",
        DescriptionColumn = "Folio",
        CodeColumn = "Arrendadora",
        VisibleColumns = new[] { "Id", "Folio", "Arrendadora", "BienArrendado", "Mensualidad", "Saldo" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-orden-pedido-agrega-producto-v2",
        DisplayName = "Productos con Especificaciones de Carta Porte SAT",
        StoredProcedureName = "stp_OrdenPedido_ProductosCartaPorte_XML_Guarda_v12",
        IdColumn = "Id",
        DescriptionColumn = "DescripcionSat",
        CodeColumn = "ClaveProdServ",
        VisibleColumns = new[] { "Id", "ClaveProdServ", "DescripcionSat", "FraccionArancelaria", "MaterialPeligroso", "ClaveMaterialPeligroso" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-orden-compra-factura",
        DisplayName = "Selector y Vinculación de Orden de Compra a Factura",
        StoredProcedureName = "stp_OrdenCompraFactura_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "FolioOrden",
        CodeColumn = "FolioOrden",
        VisibleColumns = new[] { "Id", "FolioOrden", "ProveedorNombre", "Subtotal", "Total", "EstatusAprobacion", "FechaOrden" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-evidencias-convenio",
        DisplayName = "Documentos y Evidencias de Convenio de Cliente",
        StoredProcedureName = "stp_PDF_CFDI_DocumentosCliente",
        IdColumn = "ID",
        DescriptionColumn = "Descripcion",
        CodeColumn = "Convenio",
        VisibleColumns = new[] { "ID", "Convenio", "Descripcion", "ObligatorioFactura", "Estatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-distribuidor-cliente",
        DisplayName = "Asignación de Distribuidores por Cuenta de Cliente",
        StoredProcedureName = "stp_ClienteDistribuidor_List",
        IdColumn = "ID",
        DescriptionColumn = "Nombre",
        CodeColumn = "Codigo",
        VisibleColumns = new[] { "ID", "Codigo", "Nombre", "idClienteSolicitante", "StatusReg" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-relacion-cliente-distribuidor",
        DisplayName = "Matriz Relacional Cliente - Distribuidor Autorizado",
        StoredProcedureName = "stp_RelacionClienteDistribuidor_List",
        IdColumn = "ID",
        DescriptionColumn = "DistribuidorNombre",
        CodeColumn = "CODIGO",
        VisibleColumns = new[] { "ID", "CODIGO", "DistribuidorNombre", "ClienteNombre", "AGRUPAR_EN" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-factura-activo-pedidos-asignados",
        DisplayName = "Facturas de Activos - Pedidos Asignados",
        StoredProcedureName = "stp_FacturaActivo_Pedido_Select_V7",
        IdColumn = "ID",
        DescriptionColumn = "ClientePedido",
        CodeColumn = "FolioFactura",
        VisibleColumns = new[] { "ID", "FolioFactura", "ClientePedido", "ImporteTotal", "Moneda", "Fecha" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-factura-activo-proveedores",
        DisplayName = "Facturación de Activos Proveedores",
        StoredProcedureName = "stp_FacturaActivoProveedores_ObtieneArchivo",
        IdColumn = "ID",
        DescriptionColumn = "ProveedorNombre",
        CodeColumn = "UUID",
        VisibleColumns = new[] { "ID", "UUID", "ProveedorNombre", "RFC", "Total", "Moneda" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-factura-activos-conceptos",
        DisplayName = "Conceptos de Facturación de Activos",
        StoredProcedureName = "stp_ConceptoFacturaActivo_Select_V2",
        IdColumn = "ID",
        DescriptionColumn = "Concepto",
        CodeColumn = "ClaveSAT",
        VisibleColumns = new[] { "ID", "ClaveSAT", "Concepto", "PrecioUnitario", "TasaIVA" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-evidencias-viaje-factura-proveedor-e",
        DisplayName = "Evidencias Digitales de Viaje Asociadas a Factura de Proveedor",
        StoredProcedureName = "stp_EvidenciasViajeFacturaProveedor_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "EvidenceUrl",
        CodeColumn = "TripFolio",
        VisibleColumns = new[] { "Id", "TripFolio", "EvidenceType", "EvidenceUrl", "VerifiedStatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-factura-proveedor-adjuntos",
        DisplayName = "Archivos Adjuntos y Comprobantes de Factura de Proveedor",
        StoredProcedureName = "stp_FacturaProveedorAdjuntos_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "FileName",
        CodeColumn = "FiscalUuid",
        VisibleColumns = new[] { "Id", "FiscalUuid", "FileName", "FileUrl", "UploadedAt" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-facturas-proveedor-externo",
        DisplayName = "Facturas de Proveedores Externos y Contratistas",
        StoredProcedureName = "stp_FacturasProveedorExterno_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "SupplierName",
        CodeColumn = "FiscalUuid",
        VisibleColumns = new[] { "Id", "FiscalUuid", "SupplierName", "Total", "PaymentStatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-facturas-proveedor-tipo",
        DisplayName = "Facturas de Proveedores Clasificadas por Tipo de Gasto",
        StoredProcedureName = "stp_FacturasProveedorTipo_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "SupplierName",
        CodeColumn = "ExpenseType",
        VisibleColumns = new[] { "Id", "FiscalUuid", "SupplierName", "ExpenseType", "Total", "PaymentStatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-cancela-factura",
        DisplayName = "Selector de Facturas Elegibles para Solicitud de Cancelación SAT",
        StoredProcedureName = "stp_CancelaFactura_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "Folio",
        CodeColumn = "FiscalUuid",
        VisibleColumns = new[] { "Id", "Series", "Folio", "FiscalUuid", "ClientBusinessName", "TotalAmount", "Status" },
        RequiresCompanyId = true
        });

    }
}
