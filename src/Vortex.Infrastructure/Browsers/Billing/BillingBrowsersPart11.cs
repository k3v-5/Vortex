using System;
using Vortex.Application.Features.Browsers.DTOs;

namespace Vortex.Infrastructure.Browsers.Billing;

public static class BillingBrowsersPart11
{
    public static void Register(BrowserRegistrationCallback registerBrowser)
    {
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-facturas-cxp",
        Title = "Reporte Integral de Facturas CXP",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("Folio", "Folio Factura", "string"),
        new("Serie", "Serie", "string"),
        new("UUID", "Folio Fiscal SAT", "string"),
        new("Proveedor", "Proveedor / Razón Social", "string"),
        new("RFC", "RFC", "string"),
        new("FechaEmision", "Fecha Emisión", "date"),
        new("FechaVencimiento", "Vencimiento", "date"),
        new("Subtotal", "Subtotal", "currency"),
        new("IVA", "IVA", "currency"),
        new("Total", "Total Factura", "currency"),
        new("Saldo", "Saldo Insoluto", "currency"),
        new("Estatus", "Estatus", "badge")
        },
        Filters = new List<BrowserFilterDto>
        {
        new BrowserFilterDto("Estatus", "Estatus", "select"),
        new BrowserFilterDto("Proveedor", "Proveedor", "text"),
        new BrowserFilterDto("Folio", "Folio", "text")
        }
        },
        storedProcedure: "stp_CXP_facturaCompraReporte"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-facturas-cxp-analitico",
        Title = "Reporte Analítico y Detallado de Facturas CXP",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("Folio", "Folio", "string"),
        new("Proveedor", "Proveedor", "string"),
        new("ConceptoGasto", "Concepto de Gasto", "string"),
        new("Total", "Total Facturado", "currency"),
        new("Saldo", "Saldo Pendiente", "currency"),
        new("DiasVencido", "Días Vencido", "number"),
        new("Estatus", "Estatus Contra-Recibo", "badge")
        },
        Filters = new List<BrowserFilterDto>
        {
        new BrowserFilterDto("Estatus", "Estatus", "select"),
        new BrowserFilterDto("Proveedor", "Proveedor", "text")
        }
        },
        storedProcedure: "stp_ReporteFacturasCXP_GenerarContraRecibo_1"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-facturas-proveedor",
        Title = "Reporte General de Facturas de Proveedores",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("Folio", "Folio", "string"),
        new("UUID", "UUID SAT", "string"),
        new("RFC", "RFC Emisor", "string"),
        new("RazonSocial", "Razón Social", "string"),
        new("Total", "Total", "currency"),
        new("EstatusValidacion", "Estatus Fiscal", "badge"),
        new("Fecha", "Fecha Carga", "date")
        },
        Filters = new List<BrowserFilterDto>
        {
        new BrowserFilterDto("RFC", "RFC Emisor", "text"),
        new BrowserFilterDto("EstatusValidacion", "Estatus Validación", "select")
        }
        },
        storedProcedure: "stp_Get_ComprobanteFiscal_Factura_Proveedor_v40"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-validacion-facturas-proveedor",
        Title = "Validación y Auditoría de Facturas de Proveedores",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("Folio", "Folio", "string"),
        new("Proveedor", "Proveedor", "string"),
        new("RFC", "RFC", "string"),
        new("FechaRecepcion", "Fecha Recepción", "date"),
        new("Total", "Importe Total", "currency"),
        new("Estatus", "Estatus Revisión", "badge"),
        new("ValidadoPor", "Auditor / Validador", "string")
        },
        Filters = new List<BrowserFilterDto>
        {
        new BrowserFilterDto("Estatus", "Estatus", "select"),
        new BrowserFilterDto("Proveedor", "Proveedor", "text")
        }
        },
        storedProcedure: "stp_CartaInstruccion_Validacion_Grid_v2"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-modificaciones-tarifas-pedido",
        Title = "Auditoría de Modificaciones de Tarifas de Pedido",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("FolioPedido", "Folio Pedido", "string"),
        new("ConceptoCobro", "Concepto de Cobro", "string"),
        new("SubtotalAnterior", "Subtotal Previo", "currency"),
        new("SubtotalNuevo", "Subtotal Nuevo", "currency"),
        new("Diferencia", "Variación Neta", "currency"),
        new("MotivoModificacion", "Motivo de Ajuste", "string"),
        new("AutorizadoPor", "Autorizado Por", "string"),
        new("FechaModificacion", "Fecha Ajuste", "date")
        },
        Filters = new List<BrowserFilterDto>
        {
        new BrowserFilterDto("FolioPedido", "Folio Pedido", "text"),
        new BrowserFilterDto("AutorizadoPor", "Autorizado Por", "text")
        }
        },
        storedProcedure: "stp_pedido_Modifica_importeVenta_Guarda_v7"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-conciliar-salidas-almacen-consigna-factura",
        Title = "Conciliación de Salidas de Almacén en Consignación contra Factura Proveedor",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("FolioConciliacion", "Folio Conciliación", "string"),
        new("AlmacenNombre", "Almacén", "string"),
        new("ProveedorNombre", "Proveedor Consignante", "string"),
        new("FacturaProveedorFolio", "Factura Proveedor", "string"),
        new("PeriodoInicio", "Período Inicio", "date"),
        new("PeriodoFin", "Período Fin", "date"),
        new("PiezasConsumidas", "Piezas Consumidas", "number"),
        new("ImporteTotalPagar", "Importe a Pagar", "currency"),
        new("Estatus", "Estatus Conciliación", "badge")
        },
        Filters = new List<BrowserFilterDto>
        {
        new BrowserFilterDto("ProveedorNombre", "Proveedor", "text"),
        new BrowserFilterDto("FacturaProveedorFolio", "Factura", "text")
        }
        },
        storedProcedure: "stp_ConciliarSalidasAlmacenConsignaFactura_Select_v1"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-contabilidad-balanza-xml",
        Title = "Balanza de Comprobación XML SAT Anexo 24",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID Lote", "number"),
        new("Ejercicio", "Ejercicio", "number"),
        new("Periodo", "Mes", "number"),
        new("RFC", "RFC Emisor", "string"),
        new("TotalCuentas", "Cuentas Incluidas", "number"),
        new("TotalDebe", "Suma Cargos", "currency"),
        new("TotalHaber", "Suma Abonos", "currency"),
        new("Estatus", "Estatus Validación SAT", "string"),
        new("FechaGeneracion", "Fecha Generación", "date")
        },
        Filters = new List<BrowserFilterDto>
        {
        new BrowserFilterDto("Ejercicio", "Ejercicio", "number"),
        new BrowserFilterDto("Periodo", "Mes", "number")
        }
        },
        storedProcedure: "stp_ContabilidadElectronica_Balanza_v3"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-contabilidad-cuentas-xml",
        Title = "Catálogo de Cuentas Contables XML SAT Anexo 24",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID Lote", "number"),
        new("Ejercicio", "Ejercicio", "number"),
        new("Periodo", "Mes", "number"),
        new("RFC", "RFC Emisor", "string"),
        new("TotalCuentas", "Total Cuentas", "number"),
        new("Estatus", "Estatus XML", "string"),
        new("FechaGeneracion", "Fecha Generación", "date")
        },
        Filters = new List<BrowserFilterDto>
        {
        new BrowserFilterDto("Ejercicio", "Ejercicio", "number")
        }
        },
        storedProcedure: "stp_ContabilidadElectronica_CuentasXML_v2"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-contabilidad-polizas-xml",
        Title = "Pólizas del Periodo XML SAT Anexo 24 con UUIDs",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID Lote", "number"),
        new("Ejercicio", "Ejercicio", "number"),
        new("Periodo", "Mes", "number"),
        new("RFC", "RFC Emisor", "string"),
        new("TotalPolizas", "Total Pólizas", "number"),
        new("TotalCargos", "Suma Cargos", "currency"),
        new("TotalAbonos", "Suma Abonos", "currency"),
        new("Estatus", "Estatus SAT", "string"),
        new("FechaGeneracion", "Fecha Generación", "date")
        },
        Filters = new List<BrowserFilterDto>
        {
        new BrowserFilterDto("Ejercicio", "Ejercicio", "number"),
        new BrowserFilterDto("Periodo", "Mes", "number")
        }
        },
        storedProcedure: "stp_ContabilidadElectronica_PolizasXML_v2"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-reporte-evidencias-cliente",
        Title = "Matriz y Reporte de Evidencias Requeridas por Cliente",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID Requisito", "number"),
        new("ClientName", "Cliente", "string"),
        new("RequirementName", "Requisito Documental", "string"),
        new("DocumentType", "Tipo Documento", "string"),
        new("IsMandatoryForBilling", "Obligatorio Facturar", "boolean"),
        new("RequiresCustomerSeal", "Requiere Sello", "boolean"),
        new("RequiresSignature", "Requiere Firma", "boolean"),
        new("MaxDeliveryWindowHours", "Horas Límite", "number"),
        new("IsActive", "Activo", "boolean")
        },
        Filters = new List<BrowserFilterDto>
        {
        new("filtro", "Búsqueda Rápida", "string"),
        new("ClientName", "Cliente", "string"),
        new("IsMandatoryForBilling", "Obligatorio", "boolean")
        }
        },
        storedProcedure: "stp_GetTiposDocumentosCliente_v1"
        );
    }
}
