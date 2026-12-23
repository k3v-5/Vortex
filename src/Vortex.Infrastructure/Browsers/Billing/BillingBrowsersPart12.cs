using System;
using Vortex.Application.Features.Browsers.DTOs;

namespace Vortex.Infrastructure.Browsers.Billing;

public static class BillingBrowsersPart12
{
    public static void Register(BrowserRegistrationCallback registerBrowser)
    {
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "brw-reporte-facturacion-activos",
        Title = "Facturación y Venta de Activos Capitalizables",
        Columns = new List<BrowserColumnDto>
        {
        new("ID", "ID Factura", "number"),
        new("Folio", "Folio Factura", "string"),
        new("UUID", "Folio Fiscal UUID", "string"),
        new("ActivoAsociado", "Activo / Económico", "string"),
        new("Beneficiario", "Cliente / Proveedor", "string"),
        new("RFC", "RFC / Tax ID", "string"),
        new("Subtotal", "Subtotal ($)", "number"),
        new("Total", "Total Facturado ($)", "number"),
        new("Moneda", "Moneda", "string"),
        new("EsExportacionUSA", "Exportación USA", "boolean"),
        new("Fecha", "Fecha de Emisión", "date")
        },
        Filters = new List<BrowserFilterDto>
        {
        new("filtro", "Buscar Folio / UUID / RFC", "string"),
        new("Moneda", "Moneda (MXN/USD)", "string")
        }
        },
        storedProcedure: "Stp_ReporteFacturacionActivos_09_v4"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "brw-mapa-localidades",
        Title = "Cartografía Satelital de Localidades y Nodos Operativos",
        AllowExport = true,
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("LocalityCode", "Código", "string"),
        new("Name", "Nombre Localidad", "string"),
        new("State", "Estado", "string"),
        new("PostalCode", "C.P.", "string"),
        new("HubType", "Tipo Nodo", "string"),
        new("Latitude", "Latitud", "number"),
        new("Longitude", "Longitud", "number"),
        new("HasGeofence", "Geocerca Activa", "boolean")
        },
        Filters = new List<BrowserFilterDto>
        {
        new("filtro", "Buscar Localidad / Estado", "string"),
        new("State", "Estado", "string")
        }
        },
        storedProcedure: "stp_MapaLocalidades_Select_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "brw-pricing-series-catalog",
        Title = "Series y Folios de Cotizaciones de Pricing",
        AllowExport = true,
        Columns = new List<BrowserColumnDto>
        {
        new("SeriesCode", "Serie", "string"),
        new("Description", "Descripción", "string"),
        new("CurrentFolio", "Folio Actual", "number"),
        new("IsDefault", "Default", "boolean"),
        new("IsActive", "Activo", "boolean")
        },
        Filters = new List<BrowserFilterDto>
        {
        new("filtro", "Buscar Serie", "string")
        }
        },
        storedProcedure: "stp_e_pricing_SeriesCatalogo_Brw_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "abc-convenio-proveedor",
        Title = "Convenios Comerciales y Tarifas de Proveedores Operativos",
        AllowExport = true,
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("CodigoConvenio", "Código Convenio", "string"),
        new("Proveedor", "Razón Social Proveedor", "string"),
        new("Categoria", "Giro / Categoría", "string"),
        new("DescuentoPorcentaje", "Descuento (%)", "number"),
        new("DiasCredito", "Días Crédito", "number"),
        new("Moneda", "Moneda", "string"),
        new("FechaInicio", "Inicio Vigencia", "date"),
        new("FechaFin", "Fin Vigencia", "date"),
        new("Estatus", "Estatus", "string")
        },
        Filters = new List<BrowserFilterDto>
        {
        new("filtro", "Buscar Código / Proveedor", "string"),
        new("categoria", "Categoría Insumo", "string"),
        new("estatus", "Estatus Convenio", "string")
        }
        },
        storedProcedure: "stp_ConvenioProveedor_Browser_Select_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "abc-factura-compra-2",
        Title = "Facturación de Proveedores y Conciliación Fiscal SAT",
        AllowExport = true,
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("FiscalUuid", "UUID SAT", "string"),
        new("SupplierRfc", "RFC Proveedor", "string"),
        new("SupplierName", "Razón Social", "string"),
        new("Subtotal", "Subtotal", "currency"),
        new("Tax", "IVA", "currency"),
        new("Total", "Total Factura", "currency"),
        new("PaymentStatus", "Estatus Pago", "string")
        },
        Filters = new List<BrowserFilterDto>
        {
        new("filtro", "Buscar UUID / Proveedor", "string"),
        new("paymentStatus", "Estatus Pago", "string")
        }
        },
        storedProcedure: "stp_FacturaCompra2_Browser_Select_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "abc-factura-compra-v2",
        Title = "Gestión Avanzada de Facturas de Compra V2",
        AllowExport = true,
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("FiscalUuid", "Folio Fiscal UUID", "string"),
        new("SupplierName", "Proveedor Emisor", "string"),
        new("InvoiceDate", "Fecha Emisión", "date"),
        new("Currency", "Moneda", "string"),
        new("Total", "Monto Total", "currency"),
        new("HasEvidenceAttachments", "Tiene Evidencias", "boolean"),
        new("PaymentStatus", "Estatus Pago", "string")
        },
        Filters = new List<BrowserFilterDto>
        {
        new("filtro", "Buscar Factura / Proveedor", "string"),
        new("status", "Estatus", "string")
        }
        },
        storedProcedure: "stp_FacturaCompra_v2_Browser_Select_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "envia-correo-facturas-proveedor",
        Title = "Notificaciones por Correo de Recepción y Pago a Proveedores",
        AllowExport = true,
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("FiscalUuid", "UUID Factura", "string"),
        new("SupplierName", "Proveedor", "string"),
        new("NotificationType", "Tipo Notificación", "string"),
        new("RecipientEmail", "Correo Destinatario", "string"),
        new("SentAt", "Fecha Envío", "date"),
        new("DeliveryStatus", "Estatus Entrega", "string")
        },
        Filters = new List<BrowserFilterDto>
        {
        new("filtro", "Buscar UUID / Proveedor", "string"),
        new("notificationType", "Tipo Notificación", "string")
        }
        },
        storedProcedure: "stp_EnviaCorreoFacturasProveedor_Browser_Select_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "brw-conciliar-salidas-almacen-consigna-factura",
        Title = "Conciliación de Facturas con Salidas de Almacén en Consigna",
        AllowExport = true,
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("ConsignmentFolio", "Folio Consigna", "string"),
        new("FiscalUuid", "UUID Factura", "string"),
        new("SupplierName", "Proveedor Insumos", "string"),
        new("ItemsCount", "Partidas Conciliadas", "number"),
        new("TotalAmount", "Monto Total Consigna", "currency"),
        new("ConciliatedDateUtc", "Fecha Conciliación", "date"),
        new("Status", "Estatus", "string")
        },
        Filters = new List<BrowserFilterDto>
        {
        new("filtro", "Buscar Folio / Proveedor / UUID", "string"),
        new("status", "Estatus", "string")
        }
        },
        storedProcedure: "stp_SalidaAlmacenConsigna_ConciliarFactura"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "movimientos-afiliatorios-alta-reingreso",
        Title = "Altas y Reingresos ante el IMSS / IDSE",
        AllowExport = true,
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("EmployeeCode", "Código", "string"),
        new("EmployeeFullName", "Trabajador", "string"),
        new("Nss", "NSS", "string"),
        new("MovementType", "Movimiento", "string"),
        new("MovementDate", "Fecha Movimiento", "date"),
        new("DailyIntegratedSalary", "SDI ($)", "currency"),
        new("Status", "Estatus", "string")
        },
        Filters = new List<BrowserFilterDto>
        {
        new("filtro", "Buscar Trabajador / NSS / Código", "string"),
        new("status", "Estatus", "string")
        }
        },
        storedProcedure: "stp_MovimientosAfiliatoriosAltaReingreso_Select"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "movimientos-afiliatorios-alta-reingreso-v2",
        Title = "Consola Avanzada V2 de Altas y Reingresos IMSS",
        AllowExport = true,
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("EmployeeCode", "Código", "string"),
        new("EmployeeFullName", "Trabajador", "string"),
        new("Curp", "CURP", "string"),
        new("Rfc", "RFC", "string"),
        new("DailyIntegratedSalary", "SDI ($)", "currency"),
        new("EmployerRegistration", "Registro Patronal", "string"),
        new("Status", "Estatus", "string")
        },
        Filters = new List<BrowserFilterDto>
        {
        new("filtro", "Buscar Trabajador / CURP / RFC", "string"),
        new("status", "Estatus", "string")
        }
        },
        storedProcedure: "stp_MovimientosAfiliatoriosAltaReingreso_v2_Select"
        );
    }
}
