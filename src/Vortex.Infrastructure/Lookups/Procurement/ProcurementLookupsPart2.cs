using System;
using System.Collections.Generic;
using Vortex.Domain.Lookups;

namespace Vortex.Infrastructure.Lookups.Procurement;

public static class ProcurementLookupsPart2
{
    public static void Register(LookupRegistrationCallback register)
    {
        register(new LookupDefinition
        {
        Key = "pick-cotizaciones",
        DisplayName = "Cotizaciones Comerciales Activas de Pricing",
        StoredProcedureName = "stp_Pricing_Cotizacion_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "CustomerName",
        CodeColumn = "QuotationFolio",
        VisibleColumns = new[] { "Id", "QuotationFolio", "CustomerName", "OriginLocationName", "DestinationLocationName", "TotalFreightOffered", "Status" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-convertir-convenio-cotizacion",
        DisplayName = "Cotizaciones Aprobadas Disponibles para Conversión a Convenio",
        StoredProcedureName = "stp_Cotizacion_A_Convenio_Convert_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "CustomerName",
        CodeColumn = "QuotationFolio",
        VisibleColumns = new[] { "Id", "QuotationFolio", "CustomerName", "OriginLocationName", "DestinationLocationName", "ExpirationDateUtc", "Status" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-leyendas-cotizacion",
        DisplayName = "Cláusulas y Leyendas Legales para Cotizaciones PDF",
        StoredProcedureName = "stp_Pricing_Leyendas_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "Title",
        CodeColumn = "ClauseCode",
        VisibleColumns = new[] { "Id", "ClauseCode", "Title", "IsMandatory", "IsActive" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-rutas-cotizacion",
        DisplayName = "Rutas Vinculadas a Cotizaciones de Pricing",
        StoredProcedureName = "stp_RutaCotizacionVenta_List",
        IdColumn = "idRuta",
        DescriptionColumn = "Descripcion",
        CodeColumn = "FolioCotizacion",
        VisibleColumns = new[] { "idRuta", "FolioCotizacion", "Descripcion", "Cliente", "TarifaCalculada", "Estatus" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-ordenes-compra",
        DisplayName = "Órdenes de Compra Vigentes y por Autorizar",
        StoredProcedureName = "stp_OrdenDeCompra_List",
        IdColumn = "idOrdenCompra",
        DescriptionColumn = "Folio",
        CodeColumn = "Folio",
        VisibleColumns = new[] { "idOrdenCompra", "Folio", "idProveedor", "NombreProveedor", "Subtotal", "Total", "Estatus" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-requisiciones-compra",
        DisplayName = "Requisiciones de Materiales, Insumos y Refacciones",
        StoredProcedureName = "stp_Requisiciones_Select_6_v2",
        IdColumn = "idRequisicion",
        DescriptionColumn = "Folio",
        CodeColumn = "Folio",
        VisibleColumns = new[] { "idRequisicion", "Folio", "Solicitante", "Departamento", "Destino", "FechaRequerida", "Estatus" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-cotizaciones-proveedores",
        DisplayName = "Cotizaciones de Proveedores para Cuadro Comparativo",
        StoredProcedureName = "stp_CotizacionesProveedores_Select",
        IdColumn = "idCotizacion",
        DescriptionColumn = "Folio",
        CodeColumn = "Folio",
        VisibleColumns = new[] { "idCotizacion", "Folio", "idRequisicion", "idProveedor", "NombreProveedor", "Total", "Estatus" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-proveedores-compras",
        DisplayName = "Padrón de Proveedores Autorizados de Compras",
        StoredProcedureName = "stp_Proveedores_List",
        IdColumn = "idProveedor",
        DescriptionColumn = "RazonSocial",
        CodeColumn = "RFC",
        VisibleColumns = new[] { "idProveedor", "RFC", "RazonSocial", "NombreComercial", "Telefono", "DiasCredito", "Estatus" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-articulos-compra",
        DisplayName = "Catálogo de Artículos, Refacciones e Insumos",
        StoredProcedureName = "stp_Articulos_List",
        IdColumn = "idArticulo",
        DescriptionColumn = "Descripcion",
        CodeColumn = "Codigo",
        VisibleColumns = new[] { "idArticulo", "Codigo", "Descripcion", "NumeroParte", "UnidadMedida", "UltimoCosto", "Existencia" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-partidas-requisicion",
        DisplayName = "Partidas Requisitadas Pendientes de Ordenar",
        StoredProcedureName = "stp_Requisicion_aOrdenProductos_Select",
        IdColumn = "idPartida",
        DescriptionColumn = "Descripcion",
        CodeColumn = "Codigo",
        VisibleColumns = new[] { "idPartida", "idRequisicion", "Codigo", "Descripcion", "CantidadSolicitada", "CantidadAprobada" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-preordenes-compra",
        DisplayName = "Pre-Órdenes de Compra y Borradores de Gasto",
        StoredProcedureName = "stp_PreOrdenDeCompra_List",
        IdColumn = "idPreOrden",
        DescriptionColumn = "Folio",
        CodeColumn = "Folio",
        VisibleColumns = new[] { "idPreOrden", "Folio", "idProveedor", "NombreProveedor", "Total", "Estatus" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-comprobantes-fiscales-proveedores",
        DisplayName = "Comprobantes Fiscales Digitales Recibidos",
        StoredProcedureName = "stp_ComprobantesFiscalesProveedores_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "FiscalUuid",
        CodeColumn = "VendorRfc",
        VisibleColumns = new[] { "Id", "FiscalUuid", "VendorRfc", "VendorLegalName", "TotalAmount", "IssuedAtUtc", "SatStatus" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-articulos-requeridos-viaje",
        DisplayName = "Artículos e Insumos Requeridos por Viaje",
        StoredProcedureName = "stp_Articulos_RequeridosParaViaje_List",
        IdColumn = "ID",
        DescriptionColumn = "Nombre",
        CodeColumn = "idUnidadMedida",
        VisibleColumns = new[] { "ID", "Nombre", "CantidadRequerida", "idUnidadMedida", "Estatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-productos-dispersion-viajes",
        DisplayName = "Proveedores y Permisionarios para Dispersión de Viajes",
        StoredProcedureName = "stp_DispersionViajes_Proveedores",
        IdColumn = "ID",
        DescriptionColumn = "Razon",
        CodeColumn = "RFC",
        VisibleColumns = new[] { "ID", "Razon", "RFC", "Estatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-almacen",
        DisplayName = "Selector de Almacenes y Bodegas Generales",
        StoredProcedureName = "stp_Almacenes_Pick_v1",
        IdColumn = "IdAlmacen",
        DescriptionColumn = "NombreAlmacen",
        CodeColumn = "ClaveAlmacen",
        VisibleColumns = new[] { "IdAlmacen", "ClaveAlmacen", "NombreAlmacen", "TipoAlmacen", "Encargado", "Estatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-almacen-herramienta",
        DisplayName = "Selector de Pañoles y Almacenes de Herramienta Especial",
        StoredProcedureName = "stp_AlmacenHerramienta_Pick_v1",
        IdColumn = "IdAlmacen",
        DescriptionColumn = "NombreAlmacen",
        CodeColumn = "ClaveAlmacen",
        VisibleColumns = new[] { "IdAlmacen", "ClaveAlmacen", "NombreAlmacen", "Encargado", "Estatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-entrada-almacen",
        DisplayName = "Selector de Folios de Entrada y Recepción a Almacén",
        StoredProcedureName = "stp_EntradaAlmacen_Pick_v1",
        IdColumn = "FolioEntrada",
        DescriptionColumn = "Proveedor",
        CodeColumn = "FolioEntrada",
        VisibleColumns = new[] { "FolioEntrada", "FechaEntrada", "Proveedor", "Factura", "TotalMxn", "Estatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-entrada-almacen-num-serie",
        DisplayName = "Selector de Números de Serie Ingresados a Almacén",
        StoredProcedureName = "stp_EntradaAlmacenNumSerie_Pick_v1",
        IdColumn = "NumeroSerie",
        DescriptionColumn = "Producto",
        CodeColumn = "NumeroSerie",
        VisibleColumns = new[] { "NumeroSerie", "Producto", "FolioEntrada", "Almacen", "Estatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-entrada-cambio-almacen",
        DisplayName = "Selector de Entradas por Cambio o Devolución a Almacén",
        StoredProcedureName = "stp_EntradaCambioAlmacen_Pick_v1",
        IdColumn = "FolioCambio",
        DescriptionColumn = "MotivoCambio",
        CodeColumn = "FolioCambio",
        VisibleColumns = new[] { "FolioCambio", "Fecha", "MotivoCambio", "Unidad", "Almacen", "Estatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-folio-salida-almacen",
        DisplayName = "Selector de Vales de Salida de Refacciones y Materiales",
        StoredProcedureName = "stp_FolioSalidaAlmacen_Pick_v1",
        IdColumn = "FolioSalida",
        DescriptionColumn = "Solicitante",
        CodeColumn = "FolioSalida",
        VisibleColumns = new[] { "FolioSalida", "FechaSalida", "Almacen", "Solicitante", "UnidadEco", "TotalMxn", "Estatus" },
        RequiresCompanyId = true
        });

    }
}
