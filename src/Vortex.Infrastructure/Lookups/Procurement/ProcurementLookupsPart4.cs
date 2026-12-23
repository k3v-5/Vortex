using System;
using System.Collections.Generic;
using Vortex.Domain.Lookups;

namespace Vortex.Infrastructure.Lookups.Procurement;

public static class ProcurementLookupsPart4
{
    public static void Register(LookupRegistrationCallback register)
    {
        register(new LookupDefinition
        {
        Key = "pick-pagos-compras",
        DisplayName = "Selector de Pagos Aplicados a Compras",
        StoredProcedureName = "stp_PagosCompras_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "FacturaFolio",
        CodeColumn = "FacturaFolio",
        VisibleColumns = new[] { "Id", "FacturaFolio", "Importe", "FechaPago", "MetodoPago", "Referencia", "Estatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-proveedores-garantia",
        DisplayName = "Selector de Proveedores con Póliza de Garantía",
        StoredProcedureName = "stp_ProveedoresGarantia_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "ProveedorNombre",
        CodeColumn = "FolioPoliza",
        VisibleColumns = new[] { "Id", "ProveedorNombre", "FolioPoliza", "TipoCobertura", "Vigencia", "MontoMaximo", "Estatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-proveedores-urea",
        DisplayName = "Selector de Proveedores de Insumos Críticos / Urea",
        StoredProcedureName = "stp_ProveedoresUrea_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "RazonSocial",
        CodeColumn = "RFC",
        VisibleColumns = new[] { "Id", "RazonSocial", "RFC", "TipoProveedor", "Ciudad", "PlazoCredito", "Estatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-partidas-orden-compra",
        DisplayName = "Selector de Partidas e Insumos de Órdenes de Compra",
        StoredProcedureName = "stp_PartidasOrdenCompra_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "Descripcion",
        CodeColumn = "NumeroParte",
        VisibleColumns = new[] { "Id", "NumeroParte", "Descripcion", "Cantidad", "PrecioUnitario", "Total", "EstatusPartida" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-ordenes-compra-autorizacion",
        DisplayName = "Selector de Órdenes de Compra para Autorización",
        StoredProcedureName = "stp_OrdenesCompraAutorizacion_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "FolioOrden",
        CodeColumn = "FolioOrden",
        VisibleColumns = new[] { "Id", "FolioOrden", "ProveedorNombre", "MontoTotal", "NivelActual", "Estatus", "FechaSolicitud" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-listas-precios-proveedores",
        DisplayName = "Selector de Listas de Precios de Proveedores",
        StoredProcedureName = "stp_ListasPreciosProveedores_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "CodigoLista",
        CodeColumn = "CodigoLista",
        VisibleColumns = new[] { "Id", "CodigoLista", "ProveedorNombre", "FechaInicio", "FechaFin", "Estatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-evidencias-proveedor",
        DisplayName = "Evidencias Operativas de Proveedores",
        StoredProcedureName = "stp_PP_EvidenciasProveedor_Select_4",
        IdColumn = "ID",
        DescriptionColumn = "NombreArchivo",
        CodeColumn = "Proveedor",
        VisibleColumns = new[] { "ID", "Proveedor", "TipoEvidencia", "NombreArchivo", "FechaAdd", "Estatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-convenio-proveedor",
        DisplayName = "Convenios con Proveedores y Permisionarios",
        StoredProcedureName = "stp_ConvenioProveedor_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "Name",
        CodeColumn = "Code",
        VisibleColumns = new[] { "Id", "Code", "Name", "RateValue", "IsActive" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-convenio-proveedor",
        DisplayName = "Convenios Comerciales con Proveedores Operativos",
        StoredProcedureName = "stp_ConvenioProveedor_Pick_v1",
        IdColumn = "idConvenio",
        DescriptionColumn = "razonSocial",
        CodeColumn = "codigoConvenio",
        VisibleColumns = new[] { "idConvenio", "codigoConvenio", "razonSocial", "categoria", "descuento", "estatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-convenio-productos",
        DisplayName = "Productos y Servicios Conveniados con Proveedor",
        StoredProcedureName = "stp_ConvenioProveedor_Productos_Pick_v1",
        IdColumn = "idProducto",
        DescriptionColumn = "descripcion",
        CodeColumn = "codigoProducto",
        VisibleColumns = new[] { "idProducto", "codigoProducto", "descripcion", "precioConvenido", "moneda" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-cancelacion-03-proveedores",
        DisplayName = "Facturas de Proveedor para Cancelación con Relación SAT 03",
        StoredProcedureName = "stp_Cancelacion03Proveedores_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "FiscalUuid",
        CodeColumn = "SupplierRfc",
        VisibleColumns = new[] { "Id", "FiscalUuid", "SupplierRfc", "SupplierName", "Total", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-emisores-proveedores",
        DisplayName = "Proveedores Emisores y Razones Sociales Registradas",
        StoredProcedureName = "stp_EmisoresProveedores_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "SupplierName",
        CodeColumn = "SupplierRfc",
        VisibleColumns = new[] { "Id", "SupplierRfc", "SupplierName", "ContactEmail", "IsActive" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-tipo-proveedor",
        DisplayName = "Selector de Tipos y Clasificación de Proveedores B2B",
        StoredProcedureName = "stp_TipoProveedor_List_v3",
        IdColumn = "Id",
        DescriptionColumn = "Description",
        CodeColumn = "TypeCode",
        VisibleColumns = new[] { "Id", "TypeCode", "Description", "StandardPaymentTermDays", "RequiresFiscal32DCompliance", "IsActive" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-tipos-evidencia-proveedor",
        DisplayName = "Selector de Tipos de Evidencia Digital de Entrega y Facturación de Proveedor",
        StoredProcedureName = "stp_TiposEvidenciaProveedor_Pick",
        IdColumn = "Id",
        DescriptionColumn = "EvidenceName",
        CodeColumn = "EvidenceCode",
        VisibleColumns = new[] { "Id", "EvidenceCode", "EvidenceName", "RequiredFormat", "MaxFileSizeBytes", "IsMandatoryForPayment" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-usuario-almacen-rol",
        DisplayName = "Usuarios con Permisos de Almacén e Inventarios",
        StoredProcedureName = "stp_Usuarios_Almacen_Pick_v2",
        IdColumn = "Id",
        DescriptionColumn = "FullName",
        CodeColumn = "Username",
        VisibleColumns = new[] { "Id", "Username", "FullName", "DepartmentName", "ProfileRole" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-beneficiarios-mtto-compras",
        DisplayName = "Proveedores y Beneficiarios de Mantenimiento y Compras",
        StoredProcedureName = "stp_BeneficiariosMttoYCompras_Pick_v2",
        IdColumn = "Id",
        DescriptionColumn = "BeneficiaryName",
        CodeColumn = "TaxIdRfc",
        VisibleColumns = new[] { "Id", "TaxIdRfc", "BeneficiaryName", "Category", "PaymentTermsDays", "IsActive" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-documentos-requisicion",
        DisplayName = "Documentos Requeridos en Requisición",
        StoredProcedureName = "stp_DocumentosRequisicion_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "ItemDescription",
        CodeColumn = "ItemCode",
        VisibleColumns = new[] { "Id", "SectionId", "ItemCode", "ItemDescription", "DocumentType", "IsMandatory" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-adjuntar-evidencia-requisicion",
        DisplayName = "Evidencias y Adjuntos de Requisición",
        StoredProcedureName = "stp_AdjuntarEvidenciaRequisicion_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "FileName",
        CodeColumn = "CandidateName",
        VisibleColumns = new[] { "Id", "RequisitionId", "CandidateName", "FileName", "FileUrl", "VerificationStatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-pricing-cotizaciones-aprobadas",
        DisplayName = "Cotizaciones de Flete Aprobadas",
        StoredProcedureName = "stp_PricingQuotes_Aprobadas_Select",
        IdColumn = "Id",
        DescriptionColumn = "QuoteFolio",
        CodeColumn = "QuoteFolio",
        VisibleColumns = new[] { "Id", "QuoteFolio", "CustomerName", "OriginAddress", "DestinationAddress", "TotalAmount", "Currency" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-clausulas-cotizacion",
        DisplayName = "Cláusulas Contractuales de Cotizaciones",
        StoredProcedureName = "stp_ClausulasCotizacion_Select",
        IdColumn = "Id",
        DescriptionColumn = "ClauseTitle",
        CodeColumn = "ClauseCode",
        VisibleColumns = new[] { "Id", "ClauseCode", "ClauseTitle", "IsMandatory", "IsActive" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-proveedores",
        DisplayName = "Proveedores y Contratistas Aprobados",
        StoredProcedureName = "stp_Proveedores_Select",
        IdColumn = "Id",
        DescriptionColumn = "SupplierName",
        CodeColumn = "SupplierCode",
        VisibleColumns = new[] { "Id", "SupplierCode", "SupplierName", "TaxIdRfc", "Status" },
        RequiresCompanyId = true
        });

    }
}
