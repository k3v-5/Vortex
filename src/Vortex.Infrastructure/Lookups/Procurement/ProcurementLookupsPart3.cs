using System;
using System.Collections.Generic;
using Vortex.Domain.Lookups;

namespace Vortex.Infrastructure.Lookups.Procurement;

public static class ProcurementLookupsPart3
{
    public static void Register(LookupRegistrationCallback register)
    {
        register(new LookupDefinition
        {
        Key = "pick-destino-traspaso-almacen",
        DisplayName = "Selector de Almacén Destino en Transferencias",
        StoredProcedureName = "stp_DestinoTraspasoAlmacen_Pick_v1",
        IdColumn = "IdAlmacen",
        DescriptionColumn = "NombreAlmacen",
        CodeColumn = "ClaveAlmacen",
        VisibleColumns = new[] { "IdAlmacen", "ClaveAlmacen", "NombreAlmacen", "Ubicacion", "Estatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-responsable-entrega-almacen",
        DisplayName = "Selector de Almacenista Responsable de Entrega",
        StoredProcedureName = "stp_ResponsableEntregaAlmacen_Pick_v1",
        IdColumn = "IdEmpleado",
        DescriptionColumn = "NombreCompleto",
        CodeColumn = "NoEmpleado",
        VisibleColumns = new[] { "IdEmpleado", "NoEmpleado", "NombreCompleto", "AlmacenAsignado", "Puesto", "Estatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-cotizacion-agrega-producto",
        DisplayName = "Conceptos y Partidas Cotizables de Flete",
        StoredProcedureName = "stp_CotizacionAgregaProducto_Lookup",
        IdColumn = "Id",
        DescriptionColumn = "Description",
        CodeColumn = "ItemCode",
        VisibleColumns = new[] { "Id", "ItemCode", "Description", "UnitPrice", "UnitOfMeasure" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-cotizacion-adjuntos",
        DisplayName = "Anexos y Documentos de Cotización",
        StoredProcedureName = "stp_CotizacionAdjuntos_Lookup",
        IdColumn = "Id",
        DescriptionColumn = "DocumentName",
        CodeColumn = "FolioNumber",
        VisibleColumns = new[] { "Id", "FolioNumber", "DocumentName", "FileType", "CreatedAtUtc" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-almacen-traspasos",
        DisplayName = "Almacenes Origen / Destino para Traspasos",
        StoredProcedureName = "stp_TrasladosEntreAlmacen_Pick_v3",
        IdColumn = "Id",
        DescriptionColumn = "WarehouseName",
        CodeColumn = "WarehouseCode",
        VisibleColumns = new[] { "Id", "WarehouseCode", "WarehouseName", "LocationCity", "IsActive" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-traspaso-almacen-urea",
        DisplayName = "Traspasos y Cargas de Urea / AdBlue",
        StoredProcedureName = "stp_TraspasoAlmacenesUrea_List",
        IdColumn = "Id",
        DescriptionColumn = "DispersionFolio",
        CodeColumn = "DispersionFolio",
        VisibleColumns = new[] { "Id", "DispersionFolio", "OriginWarehouseName", "DestinationWarehouseName", "LitersDispatched", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-entrada-almacen-evidencia",
        DisplayName = "Evidencias Digitales de Entradas a Almacén",
        StoredProcedureName = "stp_EntradaAlmacen_Evidencia_Select_v2",
        IdColumn = "Id",
        DescriptionColumn = "FileName",
        CodeColumn = "DocumentHashSha256",
        VisibleColumns = new[] { "Id", "FileName", "MimeType", "FileSizeBytes", "CreatedAtUtc" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-inventario-fisico-activos",
        DisplayName = "Sesiones Activas de Inventario Físico / Cíclico",
        StoredProcedureName = "stp_InventarioCiclico_Select",
        IdColumn = "Id",
        DescriptionColumn = "AuditFolio",
        CodeColumn = "AuditFolio",
        VisibleColumns = new[] { "Id", "AuditFolio", "WarehouseName", "AuditType", "Status", "FreezeDateUtc" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-solicitudes-almacen",
        DisplayName = "Solicitudes y Vales de Surtimiento de Almacén",
        StoredProcedureName = "stp_Productos_SolicitudAlmacen_Select",
        IdColumn = "Id",
        DescriptionColumn = "RequestFolio",
        CodeColumn = "RequestFolio",
        VisibleColumns = new[] { "Id", "RequestFolio", "WarehouseName", "RequestedByUserName", "Status", "CreatedAtUtc" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-beneficiarios-proveedores",
        DisplayName = "Beneficiarios Clasificados como Proveedores Comerciales",
        StoredProcedureName = "stp_BeneficiariosProveedores_List",
        IdColumn = "Id",
        DescriptionColumn = "LegalName",
        CodeColumn = "TaxId",
        VisibleColumns = new[] { "Id", "TaxId", "LegalName", "PaymentTermsDays", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-proveedores-dispersion",
        DisplayName = "Proveedores Habilitados para Dispersión Electrónica Bancaria",
        StoredProcedureName = "stp_ProveedoresDispersion_List",
        IdColumn = "Id",
        DescriptionColumn = "Proveedor",
        CodeColumn = "CLABE",
        VisibleColumns = new[] { "Id", "Proveedor", "RFC", "Banco", "CLABE", "Moneda" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-solicitud-almacen",
        DisplayName = "Selector de Solicitudes y Vales de Almacén",
        StoredProcedureName = "stp_e_SolicitudAlmacen_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "FolioSolicitud",
        CodeColumn = "FolioSolicitud",
        VisibleColumns = new[] { "Id", "FolioSolicitud", "AlmacenNombre", "Solicitante", "Prioridad", "Estatus", "TotalEstimado", "FechaSolicitud" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-solicitud-almacen-v2",
        DisplayName = "Selector Avanzado de Solicitudes de Almacén v2",
        StoredProcedureName = "stp_e_SolicitudAlmacen_Pick_v2",
        IdColumn = "Id",
        DescriptionColumn = "FolioSolicitud",
        CodeColumn = "FolioSolicitud",
        VisibleColumns = new[] { "Id", "FolioSolicitud", "OrdenTrabajoFolio", "UnidadEconomico", "Solicitante", "Estatus", "AutorizadoPor", "FechaAutorizacion" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-salida-almacen",
        DisplayName = "Selector de Salidas y Vales Despachados de Almacén",
        StoredProcedureName = "stp_r_Salida_Almacen_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "FolioMovimiento",
        CodeColumn = "FolioMovimiento",
        VisibleColumns = new[] { "Id", "FolioMovimiento", "AlmacenNombre", "NumeroParte", "Descripcion", "Cantidad", "CostoUnitario", "TotalImporte", "FechaMovimiento" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-salida-almacen-num-serie",
        DisplayName = "Selector de Salidas con Trazabilidad de Número de Serie",
        StoredProcedureName = "stp_r_Salida_Almacen_NumSerie_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "NumeroSerie",
        CodeColumn = "NumeroParte",
        VisibleColumns = new[] { "Id", "NumeroParte", "Descripcion", "NumeroSerie", "FolioMovimiento", "Destinatario", "FechaMovimiento" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-traspasos-entre-almacen",
        DisplayName = "Selector de Traspasos Inter-Almacén y Sucursales",
        StoredProcedureName = "stp_TraspasosEntreAlmacen_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "FolioTraspaso",
        CodeColumn = "FolioTraspaso",
        VisibleColumns = new[] { "Id", "FolioTraspaso", "AlmacenOrigen", "AlmacenDestino", "Estatus", "Transportador", "TotalPiezas", "FechaSalida" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-documentos-requisicion",
        DisplayName = "Selector de Documentos y Folios de Requisición",
        StoredProcedureName = "stp_DocumentosRequisicion_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "FolioRequisicion",
        CodeColumn = "FolioRequisicion",
        VisibleColumns = new[] { "Id", "FolioRequisicion", "TipoDocumento", "Solicitante", "UnidadEconomico", "Estatus", "FechaCreacion" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-productos-almacenes-general",
        DisplayName = "Catálogo General de Partes y Refacciones de Almacén",
        StoredProcedureName = "stp_r_ProductosAlmacen_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "Descripcion",
        CodeColumn = "NumeroParte",
        VisibleColumns = new[] { "Id", "NumeroParte", "Descripcion", "Categoria", "StockActual", "StockMinimo", "UbicacionEstante", "UnidadMedida" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-recupera-articulo",
        DisplayName = "Selector de Artículos y Cores para Recuperación Técnica",
        StoredProcedureName = "stp_RecuperaArticulo_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "DescripcionArticulo",
        CodeColumn = "CodigoArticulo",
        VisibleColumns = new[] { "Id", "CodigoArticulo", "DescripcionArticulo", "OrdenTrabajoOrigen", "UnidadOrigen", "TecnicoInspector", "Estatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-existencias-almacen",
        DisplayName = "Selector de Existencias y Stocks de Seguridad por Almacén",
        StoredProcedureName = "stp_ExistenciaAlmacen_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "Descripcion",
        CodeColumn = "NumeroParte",
        VisibleColumns = new[] { "Id", "AlmacenCodigo", "NumeroParte", "Descripcion", "StockActual", "StockMinimo", "PuntoReorden", "CostoPromedio" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-fechas-orden-compra",
        DisplayName = "Selector de Fechas y Periodos de Órdenes de Compra",
        StoredProcedureName = "stp_FechasOrdenCompra_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "FolioOrden",
        CodeColumn = "FolioOrden",
        VisibleColumns = new[] { "Id", "FolioOrden", "ProveedorNombre", "FechaOrden", "FechaPrometida", "Estatus" },
        RequiresCompanyId = true
        });

    }
}
