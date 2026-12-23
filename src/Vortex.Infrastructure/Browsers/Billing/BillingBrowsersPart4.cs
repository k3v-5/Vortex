using System;
using Vortex.Application.Features.Browsers.DTOs;

namespace Vortex.Infrastructure.Browsers.Billing;

public static class BillingBrowsersPart4
{
    public static void Register(BrowserRegistrationCallback registerBrowser)
    {
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "config-plantilla-pdf-cotizaciones",
        Title = "Plantillas y Cláusulas Contractuales de Cotización PDF",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("ClauseCode", "Código Cláusula", "string", null, true, "center"),
        new BrowserColumnDto("Title", "Título Cláusula", "string", null, true),
        new BrowserColumnDto("DisplayOrder", "Orden", "number", null, true, "center"),
        new BrowserColumnDto("IsMandatory", "Obligatoria", "boolean", null, true, "center"),
        new BrowserColumnDto("IsActive", "Activa", "boolean", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar", "text")
        }
        },
        storedProcedure: "stp_Pricing_ConfiguracionPDF_v2"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "facturas-por-timbrar-mesa",
        Title = "Mesa de Facturas Pendientes de Timbrado CFDI 4.0",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("Folio", "Folio Factura", "string", null, true, "center"),
        new BrowserColumnDto("CustomerName", "Razón Social Cliente", "string", null, true),
        new BrowserColumnDto("CustomerRfc", "RFC Receptor", "string", null, true, "center"),
        new BrowserColumnDto("Subtotal", "Subtotal", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("TotalAmount", "Total Facturado", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("HasAddenda", "Lleva Addenda", "boolean", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus Fiscal", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Folio, RFC o Cliente", "text"),
        new BrowserFilterDto("status", "Estatus", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_PrefacturaListadoPendientesTimbrar_cliente_v5"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "facturas-por-timbrar-nissan",
        Title = "Emisión Especializada de Facturas Automotrices (Nissan / GM / Ford)",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("Folio", "Folio Factura", "string", null, true, "center"),
        new BrowserColumnDto("CustomerName", "Cliente Automotriz", "string", null, true),
        new BrowserColumnDto("AddendaType", "Tipo Addenda", "string", null, true, "center"),
        new BrowserColumnDto("TotalAmount", "Total Flete", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("HasCartaPorteComplement", "Carta Porte 3.1", "boolean", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar", "text"),
        new BrowserFilterDto("addendaType", "Addenda", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_PrefacturaListadoPendientesTimbrar_NISSAN_v4"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "reporte-timbrado-facturas",
        Title = "Reporte y Auditoría de Facturas Timbradas (CFDI 4.0 & PAC)",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("Folio", "Folio Fiscal", "string", null, true, "center"),
        new BrowserColumnDto("CustomerName", "Razón Social Cliente", "string", null, true),
        new BrowserColumnDto("FiscalUuid", "Folio Fiscal SAT (UUID)", "string", null, true, "center"),
        new BrowserColumnDto("TotalAmount", "Monto Total", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("PacProvider", "PAC Emisor", "string", null, true, "center"),
        new BrowserColumnDto("TimbradoAtUtc", "Fecha Timbrado", "date", "{0:yyyy-MM-dd HH:mm}", true, "center"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Folio, UUID o Cliente", "text"),
        new BrowserFilterDto("pacProvider", "Proveedor PAC", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_ReporteTimbradoFacturas_v6"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "reporte-facturas-canceladas",
        Title = "Auditoría de Facturas Canceladas ante el SAT (Motivos 01-04)",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("FiscalUuid", "UUID Cancelado", "string", null, true, "center"),
        new BrowserColumnDto("ReasonCode", "Motivo SAT", "string", null, true, "center"),
        new BrowserColumnDto("SubstituteUuid", "UUID Sustituto", "string", null, true, "center"),
        new BrowserColumnDto("RequestedByUser", "Usuario Solicitante", "string", null, true),
        new BrowserColumnDto("AuthorizedByUser", "Autorizado Por", "string", null, true),
        new BrowserColumnDto("SatResponseCode", "Código SAT", "string", null, true, "center"),
        new BrowserColumnDto("Status", "Resultado", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por UUID", "text"),
        new BrowserFilterDto("reasonCode", "Motivo SAT", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_ReporteFacturasCanceladas_v4"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "seguimiento-timbrado-pac",
        Title = "Bitácora y Trazabilidad en Tiempo Real de Encolamiento PAC",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("Folio", "Folio Factura", "string", null, true, "center"),
        new BrowserColumnDto("PacProvider", "PAC Activo", "string", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus Conexión", "string", null, true, "center"),
        new BrowserColumnDto("TimbradoAtUtc", "Fecha Transacción", "date", "{0:yyyy-MM-dd HH:mm:ss}", true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar", "text")
        }
        },
        storedProcedure: "stp_SeguimientoTimbradoPAC_v2"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "configuracion-facturacion-empresa",
        Title = "Parámetros Fiscales y Configuración de Certificados CSD / PAC",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("CompanyId", "ID Empresa", "number", null, true, "center"),
        new BrowserColumnDto("DefaultSeries", "Serie por Defecto", "string", null, true, "center"),
        new BrowserColumnDto("NextFolio", "Siguiente Folio", "number", null, true, "center"),
        new BrowserColumnDto("PrimaryPacProvider", "PAC Primario", "string", null, true, "center"),
        new BrowserColumnDto("SecondaryPacProvider", "PAC Contingencia", "string", null, true, "center"),
        new BrowserColumnDto("CertificateNumber", "Número CSD", "string", null, true, "center"),
        new BrowserColumnDto("CertificateValidToUtc", "Vigencia CSD", "date", "{0:yyyy-MM-dd}", true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar", "text")
        }
        },
        storedProcedure: "stp_ConfiguracionFacturacion_Get_v3"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "reporte-notas-credito",
        Title = "Auditoría y Consulta de Notas de Crédito CFDI 4.0 (Tipo E)",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("Folio", "Folio Nota", "string", null, true, "center"),
        new BrowserColumnDto("CustomerName", "Cliente", "string", null, true),
        new BrowserColumnDto("CustomerRfc", "RFC", "string", null, true, "center"),
        new BrowserColumnDto("TotalAmount", "Monto Total", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("AvailableBalance", "Saldo Disponible", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center"),
        new BrowserColumnDto("FiscalUuid", "UUID SAT", "string", null, true, "center"),
        new BrowserColumnDto("CreatedAtUtc", "Fecha Emisión", "date", "{0:yyyy-MM-dd}", true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Folio, Cliente o RFC", "text"),
        new BrowserFilterDto("Status", "Estatus", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_ReporteNotadeCredito_v3"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "aplicaciones-nota-credito",
        Title = "Historial de Aplicación de Saldos de Notas de Crédito a Facturas",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("CreditNoteFolio", "Folio NC", "string", null, true, "center"),
        new BrowserColumnDto("InvoiceFolio", "Factura Afectada", "string", null, true, "center"),
        new BrowserColumnDto("PreviousInvoiceBalance", "Saldo Anterior", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("AppliedAmount", "Monto Aplicado", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("RemainingInvoiceBalance", "Saldo Insoluto", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("AppliedByUser", "Usuario Aplicó", "string", null, true, "center"),
        new BrowserColumnDto("AppliedAtUtc", "Fecha Aplicación", "date", "{0:yyyy-MM-dd}", true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Folio NC o Factura", "text")
        }
        },
        storedProcedure: "stp_AplicacionesNotaCredito_List_v2"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "conceptos-nota-credito-catalogo",
        Title = "Catálogo de Conceptos SAT para Bonificaciones y Devoluciones",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("NombreConcepto", "Concepto", "string", null, true),
        new BrowserColumnDto("CodigoSAT", "Clave SAT", "string", null, true, "center"),
        new BrowserColumnDto("Estatus", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar Concepto o Clave SAT", "text")
        }
        },
        storedProcedure: "stp_ConceptosNotaCredito_Grid_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "reporte-aplicacion-cobranza",
        Title = "Monitor y Detalle de Aplicación de Cobranza y Depósitos",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("DepositFolio", "Folio Depósito", "string", null, true, "center"),
        new BrowserColumnDto("CustomerName", "Cliente", "string", null, true),
        new BrowserColumnDto("InvoiceFolio", "Factura", "string", null, true, "center"),
        new BrowserColumnDto("AmountApplied", "Importe Pagado", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("RemainingBalance", "Saldo Insoluto", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("PaymentDateUtc", "Fecha Depósito", "date", "{0:yyyy-MM-dd}", true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Cliente o Factura", "text")
        }
        },
        storedProcedure: "stp_ReporteAplicacionCobranza_v3"
        );
    }
}
