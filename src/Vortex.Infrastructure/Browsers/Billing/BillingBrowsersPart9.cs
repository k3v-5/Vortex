using System;
using Vortex.Application.Features.Browsers.DTOs;

namespace Vortex.Infrastructure.Browsers.Billing;

public static class BillingBrowsersPart9
{
    public static void Register(BrowserRegistrationCallback registerBrowser)
    {
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-cancelacion-cfdi",
        Title = "Navegador de Solicitudes de Cancelación ante el SAT",
        Columns = new[]
        {
        new BrowserColumnDto("UuidOriginal", "UUID Cancelado", "string", null, true, "left"),
        new BrowserColumnDto("MotivoCancelacion", "Motivo SAT", "string", null, true, "center"),
        new BrowserColumnDto("FolioSustitucionUuid", "UUID Sustituto", "string", null, true, "left"),
        new BrowserColumnDto("FechaSolicitud", "Fecha Solicitud", "date", "yyyy-MM-dd HH:mm", true, "center"),
        new BrowserColumnDto("FechaRespuestaSat", "Fecha Respuesta SAT", "date", "yyyy-MM-dd HH:mm", true, "center"),
        new BrowserColumnDto("EstatusCancelacion", "Estatus Cancelación", "string", null, true, "center"),
        new BrowserColumnDto("SolicitadoPor", "Solicitante", "string", null, true, "left")
        },
        Filters = new[]
        {
        new BrowserFilterDto("Uuid", "UUID Fiscal", "text"),
        new BrowserFilterDto("Motivo", "Motivo (01, 02, 03, 04)", "select"),
        new BrowserFilterDto("EstatusCancelacion", "Estatus", "select")
        }
        },
        storedProcedure: "CancelacionCFDI_SAT_List_v1"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-cancelacion-cfdi-v2",
        Title = "Conciliación Avanzada de Cancelaciones CFDI 4.0",
        Columns = new[]
        {
        new BrowserColumnDto("FolioFiscal", "UUID SAT", "string", null, true, "left"),
        new BrowserColumnDto("RazonSocialCliente", "Cliente", "string", null, true, "left"),
        new BrowserColumnDto("TotalFactura", "Total", "number", "$#,##0.00", true, "right"),
        new BrowserColumnDto("MotivoSAT", "Motivo", "string", null, true, "center"),
        new BrowserColumnDto("PlazoHorasRestantes", "Horas Restantes Plazo 72h", "number", null, true, "center"),
        new BrowserColumnDto("DictamenAceptacion", "Dictamen Receptor", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("Cliente", "Cliente / RFC", "text"),
        new BrowserFilterDto("Dictamen", "Dictamen Aceptación", "select")
        }
        },
        storedProcedure: "CancelacionCFDI2_List_v1"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-monitoreo-cfdi-timbrado",
        Title = "Monitoreo en Tiempo Real de Timbrado PAC y Cola SAT",
        Columns = new[]
        {
        new BrowserColumnDto("IdTransaccion", "ID Transacción", "string", null, true, "center"),
        new BrowserColumnDto("ComprobanteFolio", "Folio CFDI", "string", null, true, "center"),
        new BrowserColumnDto("PacCertificador", "PAC Certificador", "string", null, true, "left"),
        new BrowserColumnDto("FechaEnvioPac", "Fecha Envío", "date", "yyyy-MM-dd HH:mm:ss", true, "center"),
        new BrowserColumnDto("LatenciaRespuestaMs", "Latencia (ms)", "number", "#,##0", true, "right"),
        new BrowserColumnDto("CodigoRespuestaPac", "Código PAC", "string", null, true, "center"),
        new BrowserColumnDto("EstadoSellado", "Estado", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("Folio", "Folio Documento", "text"),
        new BrowserFilterDto("EstadoSellado", "Estado de Sellado", "select")
        }
        },
        storedProcedure: "Stp_brwMonitoreoCfdiTimbrado_SELECT_V2"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-reporte-cancelacion-cfdi-reiniciar",
        Title = "Reactivación y Reinicio de Documentos Rechazados por Cliente",
        Columns = new[]
        {
        new BrowserColumnDto("FolioFactura", "Folio Factura", "string", null, true, "center"),
        new BrowserColumnDto("UuidSat", "UUID SAT", "string", null, true, "left"),
        new BrowserColumnDto("Cliente", "Cliente", "string", null, true, "left"),
        new BrowserColumnDto("MotivoRechazoCliente", "Motivo de Rechazo", "string", null, true, "left"),
        new BrowserColumnDto("FechaRechazo", "Fecha Rechazo", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("EstatusReactivado", "Estatus Documento", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("Folio", "Folio Factura", "text"),
        new BrowserFilterDto("Cliente", "Cliente", "text")
        }
        },
        storedProcedure: "stp_CancelacionCFDI_SAT_ReactivarFactura_v1"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-aplicaciones-pago",
        Title = "Consulta General de Aplicaciones de Pago de Clientes",
        Columns = new[]
        {
        new BrowserColumnDto("Folio", "Folio Aplicación", "string", null, true, "center"),
        new BrowserColumnDto("ClienteNombre", "Cliente", "string", null, true, "left"),
        new BrowserColumnDto("FechaAplicacion", "Fecha Aplicación", "date", "yyyy-MM-dd HH:mm", true, "center"),
        new BrowserColumnDto("MontoTotalAplicado", "Monto Aplicado", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("SaldoRestanteDeposito", "Saldo Remanente", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("TokenAplicacion", "Token", "string", null, true, "center"),
        new BrowserColumnDto("Estatus", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("Folio", "Folio", "text"),
        new BrowserFilterDto("ClienteNombre", "Cliente", "text"),
        new BrowserFilterDto("Estatus", "Estatus", "select")
        }
        },
        storedProcedure: "stp_BrwAplicacionesPago_List_v1"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-depositos-clientes",
        Title = "Monitor de Depósitos Bancarios y Conciliación SPEI",
        Columns = new[]
        {
        new BrowserColumnDto("Folio", "Folio Depósito", "string", null, true, "center"),
        new BrowserColumnDto("ClienteNombre", "Cliente", "string", null, true, "left"),
        new BrowserColumnDto("FechaDeposito", "Fecha Depósito", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("BancoNombre", "Banco Receptor", "string", null, true, "left"),
        new BrowserColumnDto("ReferenciaSpei", "Referencia / SPEI", "string", null, true, "center"),
        new BrowserColumnDto("ClaveRastreo", "Clave de Rastreo", "string", null, true, "center"),
        new BrowserColumnDto("ImporteTotal", "Importe Total", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("SaldoDisponible", "Saldo Disponible", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Conciliado", "Conciliado", "boolean", null, true, "center"),
        new BrowserColumnDto("Estatus", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("Folio", "Folio", "text"),
        new BrowserFilterDto("ClienteNombre", "Cliente", "text"),
        new BrowserFilterDto("ClaveRastreo", "Clave Rastreo SPEI", "text"),
        new BrowserFilterDto("Estatus", "Estatus", "select")
        }
        },
        storedProcedure: "stp_BrwDepositosClientes_List_v1"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-complementos-pago-rep",
        Title = "Recibos Electrónicos de Pago CFDI 4.0 (REP 2.0)",
        Columns = new[]
        {
        new BrowserColumnDto("Serie", "Serie", "string", null, true, "center"),
        new BrowserColumnDto("Folio", "Folio REP", "string", null, true, "center"),
        new BrowserColumnDto("FechaEmision", "Fecha Emisión", "date", "yyyy-MM-dd HH:mm", true, "center"),
        new BrowserColumnDto("NombreReceptor", "Receptor (Cliente)", "string", null, true, "left"),
        new BrowserColumnDto("RfcReceptor", "RFC Receptor", "string", null, true, "center"),
        new BrowserColumnDto("MontoTotal", "Monto Total REP", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("UuidSat", "UUID Fiscal SAT", "string", null, true, "center"),
        new BrowserColumnDto("FechaTimbradoSat", "Fecha Timbrado", "date", "yyyy-MM-dd HH:mm", true, "center"),
        new BrowserColumnDto("EstatusTimbrado", "Estatus Timbrado", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("Folio", "Folio", "text"),
        new BrowserFilterDto("NombreReceptor", "Cliente Receptor", "text"),
        new BrowserFilterDto("UuidSat", "UUID SAT", "text"),
        new BrowserFilterDto("EstatusTimbrado", "Estatus", "select")
        }
        },
        storedProcedure: "stp_BrwComplementosPagoRep_List_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "brw-contab-electronica-balanza-xml",
        Title = "Balanza de Comprobación XML 1.3 SAT Anexo 24 (brwContabilidadElectronica_BalanzaXML)",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("SubmissionFolio", "Folio Envío SAT", "string", null, true, "center"),
        new BrowserColumnDto("Rfc", "RFC Emisor", "string", null, true, "center"),
        new BrowserColumnDto("FiscalYear", "Ejercicio", "number", null, true, "center"),
        new BrowserColumnDto("FiscalMonth", "Mes", "number", null, true, "center"),
        new BrowserColumnDto("SendType", "Tipo Envío (N/C)", "string", null, true, "center"),
        new BrowserColumnDto("SchemaVersion", "Versión Anexo 24", "string", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus SAT", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("FiscalYear", "Ejercicio", "number"),
        new BrowserFilterDto("SendType", "Tipo Envío", "select")
        }
        },
        storedProcedure: "usp_Accounting_SatBalanzaXml_List"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "brw-contab-electronica-cuentas-xml",
        Title = "Catálogo de Cuentas XML 1.3 SAT Anexo 24 (brwContabilidadElectronica_CuentasXML)",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("SubmissionFolio", "Folio Envío SAT", "string", null, true, "center"),
        new BrowserColumnDto("Rfc", "RFC Emisor", "string", null, true, "center"),
        new BrowserColumnDto("FiscalYear", "Ejercicio", "number", null, true, "center"),
        new BrowserColumnDto("FiscalMonth", "Mes", "number", null, true, "center"),
        new BrowserColumnDto("TotalAccountsOrPolicies", "Total Cuentas", "number", null, true, "right"),
        new BrowserColumnDto("SchemaVersion", "Versión Anexo 24", "string", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus SAT", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("FiscalYear", "Ejercicio", "number")
        }
        },
        storedProcedure: "usp_Accounting_SatCuentasXml_List"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "brw-contab-electronica-poliza-xml",
        Title = "Pólizas del Periodo XML 1.3 SAT Anexo 24 (brwContabilidadElectronica_PolizaXML)",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("SubmissionFolio", "Folio Envío SAT", "string", null, true, "center"),
        new BrowserColumnDto("Rfc", "RFC Emisor", "string", null, true, "center"),
        new BrowserColumnDto("FiscalYear", "Ejercicio", "number", null, true, "center"),
        new BrowserColumnDto("FiscalMonth", "Mes", "number", null, true, "center"),
        new BrowserColumnDto("RequestType", "Tipo Solicitud (AF/FC/DE/CO)", "string", null, true, "center"),
        new BrowserColumnDto("OrderNumber", "No. Orden / Trámite", "string", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus SAT", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("RequestType", "Tipo Solicitud", "select"),
        new BrowserFilterDto("FiscalYear", "Ejercicio", "number")
        }
        },
        storedProcedure: "usp_Accounting_SatPolizasXml_List"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "brw-reporte-facturacion-activos",
        Title = "Navegador de Facturación de Enajenación de Activos (brwReporteFacturacionActivos)",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("InvoiceFolio", "Folio Factura", "string", null, true, "center"),
        new BrowserColumnDto("AssetIdentifier", "Económico", "string", null, true, "center"),
        new BrowserColumnDto("BuyerName", "Comprador", "string", null, true, "left"),
        new BrowserColumnDto("BuyerRfc", "RFC", "string", null, true, "center"),
        new BrowserColumnDto("SalePrice", "Precio Venta", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("TaxAmount", "IVA", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Total", "Total Factura", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("AccountingGainLoss", "Utilidad/Pérdida", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center"),
        new BrowserColumnDto("FiscalUuid", "UUID SAT", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("Status", "Estatus", "select"),
        new BrowserFilterDto("BuyerRfc", "RFC Comprador", "text")
        }
        },
        storedProcedure: "stp_ReporteFacturacionActivos_List"
        );
    }
}
