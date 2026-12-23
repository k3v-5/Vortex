using System;
using Vortex.Application.Features.Browsers.DTOs;

namespace Vortex.Infrastructure.Browsers.Billing;

public static class BillingBrowsersPart8
{
    public static void Register(BrowserRegistrationCallback registerBrowser)
    {
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "browser-saldos-cliente-morosidad",
        Title = "Matriz de Saldos por Cliente, Cartera Vencida y Saldos Incobrables",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Nombrecliente", "Razón Social Cliente", "string", null, true, "left"),
        new BrowserColumnDto("Moneda", "Moneda", "string", null, true, "center"),
        new BrowserColumnDto("TotalMXN", "Saldo Total (MXN)", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Por Vencer", "Por Vencer (MXN)", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Vencido", "Total Vencido (MXN)", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("1 a 7 Dias", "1 - 7 Días", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("8 a 14 Dias", "8 - 14 Días", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("15 a 21 Dias", "15 - 21 Días", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("22 a 28 Dias", "22 - 28 Días", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("29 a 35 Dias", "29 - 35 Días", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("+ 36 Dias", "Mora Crítica (+36 Días)", "currency", "$#,##0.00", true, "right")
        },
        Filters = new[]
        {
        new BrowserFilterDto("Cliente", "Buscar Cliente", "text"),
        new BrowserFilterDto("Moneda", "Moneda (PESOS/DOLARES)", "text"),
        new BrowserFilterDto("IncluirSaldoIncobrable", "Incluir Incobrables", "boolean")
        }
        },
        storedProcedure: "stp_PronosticosDeCobros_cliente_V2"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "browser-cancelacion-saldo-cliente",
        Title = "Mesa de Cancelación de Saldos, Quitas Comerciales y Castigos Fiscales",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Proveedor", "Cliente / Razón Social", "string", null, true, "left"),
        new BrowserColumnDto("ID", "ID Factura", "number", "#0", true, "center"),
        new BrowserColumnDto("Fecha", "Fecha Factura", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("Saldo", "Saldo Insoluto a Cancelar (MXN)", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Importe", "Importe Total Factura (MXN)", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("idPoliza", "Póliza Contable", "string", null, true, "center"),
        new BrowserColumnDto("Referencia", "Referencia / Observaciones", "string", null, true, "left"),
        new BrowserColumnDto("Estatus", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("Provedor", "Buscar por Cliente", "text"),
        new BrowserFilterDto("Estatus", "Estatus (PENDIENTES/CANCELADO)", "text"),
        new BrowserFilterDto("FechaInicio", "Fecha Desde", "date"),
        new BrowserFilterDto("FechaFin", "Fecha Hasta", "date")
        }
        },
        storedProcedure: "stp_CancelacionSaldoCliente_List_V1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "browser-saldos-facturas-insolutas",
        Title = "Auditoría Contable de Saldos Insolutos y Facturas Vencidas",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Cliente", "Cliente", "string", null, true, "left"),
        new BrowserColumnDto("FolioFactura", "Factura", "string", null, true, "center"),
        new BrowserColumnDto("FechaFactura", "Fecha Emisión", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("TotalFactura", "Importe Factura (MXN)", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("TotalPagado", "Abonos Realizados (MXN)", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("TotalCancelado", "Quitas / Cancelado (MXN)", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("SaldoInsoluto", "Saldo Insoluto Pendiente (MXN)", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("EstatusCobranza", "Estatus Cobranza", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("feCHA", "Fecha de Corte", "date"),
        new BrowserFilterDto("cliente", "Cliente", "text")
        }
        },
        storedProcedure: "stp_reporte_contadores_SAldoDeFActuras"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-reporte-aplicacion-pagos",
        Title = "Reporte Analítico de Aplicación de Pagos a Facturas CFDI",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("ID", "ID", "number", null, true, "center"),
        new BrowserColumnDto("DepositoFolio", "Folio Depósito", "string", null, true, "center"),
        new BrowserColumnDto("ReferenciaBancaria", "Referencia Bancaria", "string", null, true, "center"),
        new BrowserColumnDto("FechaAplicacion", "Fecha Aplicación", "date", "yyyy-MM-dd HH:mm", true, "center"),
        new BrowserColumnDto("SerieFactura", "Serie", "string", null, true, "center"),
        new BrowserColumnDto("FolioFactura", "Folio Factura", "string", null, true, "center"),
        new BrowserColumnDto("UUID", "UUID Fiscal", "string", null, true, "left"),
        new BrowserColumnDto("Cliente", "Cliente", "string", null, true, "left"),
        new BrowserColumnDto("SaldoAnterior", "Saldo Anterior", "number", "$#,##0.00", true, "right"),
        new BrowserColumnDto("MontoAplicado", "Monto Pagado", "number", "$#,##0.00", true, "right"),
        new BrowserColumnDto("SaldoInsoluto", "Saldo Insoluto", "number", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Comision", "Comisión Deducción", "number", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Estatus", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("FechaDesde", "Fecha Desde", "date"),
        new BrowserFilterDto("FechaHasta", "Fecha Hasta", "date"),
        new BrowserFilterDto("Cliente", "Cliente", "text"),
        new BrowserFilterDto("Estatus", "Estatus", "select")
        }
        },
        storedProcedure: "stp_ReporteAplicacionPagos"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-aplicaciones-de-pago-a-facturas",
        Title = "Historial de Pagos y Complementos de Recepción de Pagos",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("ID", "ID", "number", null, true, "center"),
        new BrowserColumnDto("FolioPago", "Folio Pago", "string", null, true, "center"),
        new BrowserColumnDto("FechaPago", "Fecha de Pago", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("Serie", "Serie", "string", null, true, "center"),
        new BrowserColumnDto("Folio", "Folio Factura", "string", null, true, "center"),
        new BrowserColumnDto("UUID", "UUID Factura", "string", null, true, "left"),
        new BrowserColumnDto("Cliente", "Cliente / Receptor", "string", null, true, "left"),
        new BrowserColumnDto("Moneda", "Moneda", "string", null, true, "center"),
        new BrowserColumnDto("MontoPagado", "Importe Pagado", "number", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Parcialidad", "No. Parcialidad", "number", null, true, "center"),
        new BrowserColumnDto("SaldoInsoluto", "Saldo Insoluto", "number", "$#,##0.00", true, "right"),
        new BrowserColumnDto("ComplementoUUID", "UUID Complemento SAT", "string", null, true, "left"),
        new BrowserColumnDto("Estatus", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("Cliente", "Cliente", "text"),
        new BrowserFilterDto("Moneda", "Moneda", "select"),
        new BrowserFilterDto("Estatus", "Estatus", "select")
        }
        },
        storedProcedure: "stp_AplicacionesDePagoAFacturas_List"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-factoraje-financiero-cartera",
        Title = "Cartera de Factoraje Financiero y Cesión de Crédito",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("ID", "ID", "number", null, true, "center"),
        new BrowserColumnDto("Folio", "Folio Contrato", "string", null, true, "center"),
        new BrowserColumnDto("InstitucionFinanciera", "Factorista / Banco", "string", null, true, "left"),
        new BrowserColumnDto("TipoFactoraje", "Modalidad", "string", null, true, "center"),
        new BrowserColumnDto("NumeroContrato", "No. Contrato Bancario", "string", null, true, "center"),
        new BrowserColumnDto("TotalFacturas", "Cartera Nominal", "number", "$#,##0.00", true, "right"),
        new BrowserColumnDto("MontoFinanciado", "Importe Financiado", "number", "$#,##0.00", true, "right"),
        new BrowserColumnDto("TasaDescuento", "Tasa Descuento", "number", "0.00%", true, "right"),
        new BrowserColumnDto("ReservaGarantia", "Reserva Aforo", "number", "$#,##0.00", true, "right"),
        new BrowserColumnDto("ComisionBancaria", "Comisión Banco", "number", "$#,##0.00", true, "right"),
        new BrowserColumnDto("FechaContrato", "Fecha Contrato", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("Estatus", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("InstitucionFinanciera", "Institución Financiera", "text"),
        new BrowserFilterDto("TipoFactoraje", "Tipo Factoraje", "select"),
        new BrowserFilterDto("Estatus", "Estatus", "select")
        }
        },
        storedProcedure: "stp_FactorajeEncabezado_Select_v4"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-depositos-clientes-conciliacion",
        Title = "Conciliación Bancaria y Aplicación de Depósitos",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("ID", "ID", "number", null, true, "center"),
        new BrowserColumnDto("Folio", "Folio Depósito", "string", null, true, "center"),
        new BrowserColumnDto("Referencia", "Referencia / Rastreo SPEI", "string", null, true, "center"),
        new BrowserColumnDto("Banco", "Banco Receptor", "string", null, true, "left"),
        new BrowserColumnDto("Cuenta", "Cuenta Bancaria", "string", null, true, "center"),
        new BrowserColumnDto("Cliente", "Cliente Pagador", "string", null, true, "left"),
        new BrowserColumnDto("FechaBanco", "Fecha Depósito", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("MontoTotal", "Monto Total", "number", "$#,##0.00", true, "right"),
        new BrowserColumnDto("SaldoDisponible", "Saldo Disponible", "number", "$#,##0.00", true, "right"),
        new BrowserColumnDto("MontoAplicado", "Monto Aplicado", "number", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Moneda", "Moneda", "string", null, true, "center"),
        new BrowserColumnDto("TipoDeposito", "Tipo de Depósito", "string", null, true, "center"),
        new BrowserColumnDto("EstatusConciliacion", "Estado Conciliación", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("Banco", "Banco", "text"),
        new BrowserFilterDto("Cliente", "Cliente", "text"),
        new BrowserFilterDto("EstatusConciliacion", "Estado Conciliación", "select"),
        new BrowserFilterDto("TipoDeposito", "Tipo Depósito", "select")
        }
        },
        storedProcedure: "stp_DepositosCliente_List"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-devolucion-deposito",
        Title = "Devoluciones de Depósitos y Saldos a Favor",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("ID", "ID", "number", null, true, "center"),
        new BrowserColumnDto("Folio", "Folio Devolución", "string", null, true, "center"),
        new BrowserColumnDto("Fecha", "Fecha Devolución", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("TipoEntidad", "Tipo Entidad", "string", null, true, "center"),
        new BrowserColumnDto("Beneficiario", "Beneficiario", "string", null, true, "left"),
        new BrowserColumnDto("MontoOriginal", "Depósito Original", "number", "$#,##0.00", true, "right"),
        new BrowserColumnDto("MontoDevuelto", "Importe Devuelto", "number", "$#,##0.00", true, "right"),
        new BrowserColumnDto("SaldoRestante", "Saldo Restante", "number", "$#,##0.00", true, "right"),
        new BrowserColumnDto("MotivoDevolucion", "Motivo", "string", null, true, "left"),
        new BrowserColumnDto("MetodoPago", "Método Devolución", "string", null, true, "center"),
        new BrowserColumnDto("ReferenciaBancaria", "Referencia Bancaria", "string", null, true, "center"),
        new BrowserColumnDto("Estatus", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("Beneficiario", "Beneficiario", "text"),
        new BrowserFilterDto("TipoEntidad", "Tipo Entidad", "select"),
        new BrowserFilterDto("MotivoDevolucion", "Motivo", "select"),
        new BrowserFilterDto("Estatus", "Estatus", "select")
        }
        },
        storedProcedure: "stp_DevoculcionDepositosClientes_List"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-cfdi-emitidos",
        Title = "Navegador General de CFDIs 4.0 Emitidos",
        Columns = new[]
        {
        new BrowserColumnDto("SerieFolio", "Serie / Folio", "string", null, true, "center"),
        new BrowserColumnDto("UuidSat", "Folio Fiscal UUID SAT", "string", null, true, "left"),
        new BrowserColumnDto("FechaEmision", "Fecha Emisión", "date", "yyyy-MM-dd HH:mm", true, "center"),
        new BrowserColumnDto("FechaTimbrado", "Fecha Timbrado", "date", "yyyy-MM-dd HH:mm", true, "center"),
        new BrowserColumnDto("TipoComprobante", "Tipo", "string", null, true, "center"),
        new BrowserColumnDto("RfcReceptor", "RFC Receptor", "string", null, true, "center"),
        new BrowserColumnDto("RazonSocialReceptor", "Cliente / Receptor", "string", null, true, "left"),
        new BrowserColumnDto("Subtotal", "Subtotal", "number", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Total", "Total Facturado", "number", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Moneda", "Moneda", "string", null, true, "center"),
        new BrowserColumnDto("EstadoTimbrado", "Estado Timbrado", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("Folio", "Folio / UUID", "text"),
        new BrowserFilterDto("RfcReceptor", "RFC Receptor", "text"),
        new BrowserFilterDto("TipoComprobante", "Tipo Comprobante", "select"),
        new BrowserFilterDto("EstadoTimbrado", "Estado SAT", "select")
        }
        },
        storedProcedure: "stp_CFDIEmitidos_List_v2"
        );
    }
}
