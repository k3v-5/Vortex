using System;
using Vortex.Application.Features.Browsers.DTOs;

namespace Vortex.Infrastructure.Browsers.Billing;

public static class BillingBrowsersPart17
{
    public static void Register(BrowserRegistrationCallback registerBrowser)
    {
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "depositos-clientes-grid",
        Title = "Control de Depósitos en Garantía y Anticipos de Clientes",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("DepositFolio", "Folio Depósito", "string", null, true, "center"),
        new BrowserColumnDto("CustomerName", "Cliente", "string", null, true, "left"),
        new BrowserColumnDto("DepositType", "Tipo Depósito", "string", null, true, "center"),
        new BrowserColumnDto("BankAccountName", "Cuenta Bancaria", "string", null, true, "left"),
        new BrowserColumnDto("BankReferenceTrackingCode", "Referencia / SPEI", "string", null, true, "center"),
        new BrowserColumnDto("TotalDepositAmountMxn", "Importe Recibido", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("AppliedAmountMxn", "Importe Aplicado", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("RefundedAmountMxn", "Importe Devuelto", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("AvailableBalanceMxn", "Saldo Disponible", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("DepositDateUtc", "Fecha Depósito", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Folio, Cliente o Referencia", "text"),
        new BrowserFilterDto("status", "Estatus", "text")
        }
        },
        storedProcedure: "stp_CustomerFreightDeposits_Browse_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "aplicaciones-pago-facturas-grid",
        Title = "Mesa de Aplicaciones de Pago y Conciliación de Facturas",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("ApplicationFolio", "Folio Aplicación", "string", null, true, "center"),
        new BrowserColumnDto("CustomerName", "Cliente", "string", null, true, "left"),
        new BrowserColumnDto("SourceType", "Tipo Origen", "string", null, true, "center"),
        new BrowserColumnDto("SourceFolio", "Folio Origen", "string", null, true, "center"),
        new BrowserColumnDto("TotalAppliedAmountMxn", "Importe Total Aplicado", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("BankReferenceTrackingCode", "Referencia Bancaria", "string", null, true, "center"),
        new BrowserColumnDto("ApplicationDateUtc", "Fecha Aplicación", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Folio, Cliente o Referencia", "text"),
        new BrowserFilterDto("sourceType", "Tipo Origen", "text")
        }
        },
        storedProcedure: "stp_FreightInvoicePaymentApplications_Browse_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "relacion-motivo-concepto-grid",
        Title = "Matriz de Relación Motivo - Concepto Contable de Gasto",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("ReasonCode", "Código Motivo", "string", null, true, "center"),
        new BrowserColumnDto("ReasonName", "Descripción del Motivo", "string", null, true, "left"),
        new BrowserColumnDto("ConceptCode", "Código Concepto Fiscal", "string", null, true, "center"),
        new BrowserColumnDto("ConceptName", "Concepto de Facturación / Gasto", "string", null, true, "left"),
        new BrowserColumnDto("IsDeductible", "Es Deducible", "boolean", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Código o Nombre", "text")
        }
        },
        storedProcedure: "stp_ConceptosFacturacion_Relacion"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "monitoreo-myscania-grid",
        Title = "Monitoreo y Telemetría Satelital MyScania",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("UnitEconomicNumber", "No. Económico", "string", null, true, "center"),
        new BrowserColumnDto("Vin", "VIN / Número Serie", "string", null, true, "center"),
        new BrowserColumnDto("OdometerKm", "Odómetro (km)", "number", "#,##0.0", true, "right"),
        new BrowserColumnDto("FuelLevelPercentage", "Combustible (%)", "number", "0.0'%'", true, "right"),
        new BrowserColumnDto("EngineHours", "Horas Motor", "number", "#,##0.0", true, "right"),
        new BrowserColumnDto("ActiveDtcFaultsCount", "Fallas DTC", "number", "0", true, "center"),
        new BrowserColumnDto("SyncStatus", "Estatus Sincronización", "string", null, true, "center"),
        new BrowserColumnDto("LastSignalUtc", "Última Señal (UTC)", "date", "yyyy-MM-dd HH:mm", true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Económico o VIN", "text"),
        new BrowserFilterDto("status", "Estatus Sincronización", "text")
        }
        },
        storedProcedure: "stp_ObtencionInformacionMyScania_Select"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "posicion-activos-grid",
        Title = "Monitor General de Posición Satelital GPS de Activos",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("VehicleUnitEconomic", "Unidad", "string", null, true, "center"),
        new BrowserColumnDto("TrailerEconomic", "Remolque", "string", null, true, "center"),
        new BrowserColumnDto("Latitude", "Latitud", "string", null, true, "center"),
        new BrowserColumnDto("Longitude", "Longitud", "string", null, true, "center"),
        new BrowserColumnDto("SpeedKmh", "Velocidad (km/h)", "number", "0.0", true, "right"),
        new BrowserColumnDto("IgnitionOn", "Ignición", "boolean", null, true, "center"),
        new BrowserColumnDto("NearestLocationName", "Ubicación Referencia", "string", null, true, "left"),
        new BrowserColumnDto("TimestampUtc", "Último Reporte", "datetime", "yyyy-MM-dd HH:mm", true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Unidad o Remolque", "text")
        }
        },
        storedProcedure: "stp_PosicionesSatelite_Select"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "facturacion-pendientes-r2-grid",
        Title = "Bandeja Operativa de Facturación Pendiente de Emisión y Timbrado (R2)",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("Folio", "Folio Servicio", "string", null, true, "center"),
        new BrowserColumnDto("CustomerName", "Cliente", "string", null, true, "left"),
        new BrowserColumnDto("ServiceDateUtc", "Fecha Servicio", "datetime", "{0:yyyy-MM-dd}", true, "center"),
        new BrowserColumnDto("OriginCity", "Origen", "string", null, true, "left"),
        new BrowserColumnDto("DestinationCity", "Destino", "string", null, true, "left"),
        new BrowserColumnDto("SubtotalAmount", "Subtotal", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("IvaAmount", "IVA", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("TotalAmount", "Total", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("PendingDays", "Días Pendiente", "number", null, true, "center"),
        new BrowserColumnDto("BillingFrequency", "Frecuencia", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Cliente o Folio", "text"),
        new BrowserFilterDto("BillingFrequency", "Frecuencia", "text")
        }
        },
        storedProcedure: "stp_FacturacionPendientes_17"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "reporte-facturacion-master-grid",
        Title = "Reporte Maestro de Facturación Emitida y Cartera de Clientes",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("Folio", "Folio Factura", "string", null, true, "center"),
        new BrowserColumnDto("Series", "Serie", "string", null, true, "center"),
        new BrowserColumnDto("SatUuid", "Folio Fiscal UUID", "string", null, true, "center"),
        new BrowserColumnDto("ReceiverRfc", "RFC Receptor", "string", null, true, "center"),
        new BrowserColumnDto("ReceiverBusinessName", "Razón Social Cliente", "string", null, true, "left"),
        new BrowserColumnDto("InvoiceDateUtc", "Fecha Emisión", "datetime", "{0:yyyy-MM-dd}", true, "center"),
        new BrowserColumnDto("TotalAmount", "Monto Total", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("OutstandingBalanceAmount", "Saldo Insoluto", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("InvoiceStatus", "Estatus Factura", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por UUID, Folio o Cliente", "text"),
        new BrowserFilterDto("InvoiceStatus", "Estatus", "text")
        }
        },
        storedProcedure: "stp_ReporteFacturacionAcumulado"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "reporte-factura-master-v2-grid",
        Title = "Reporte Detallado de Facturas Master con Desglose Fiscal Completo",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("Folio", "Folio", "string", null, true, "center"),
        new BrowserColumnDto("ReceiverBusinessName", "Cliente", "string", null, true, "left"),
        new BrowserColumnDto("CfdiType", "Tipo CFDI", "string", null, true, "center"),
        new BrowserColumnDto("PaymentMethod", "Método Pago", "string", null, true, "center"),
        new BrowserColumnDto("SubtotalAmount", "Subtotal", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("TransferredIvaAmount", "IVA Trasladado", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("RetainedIvaAmount", "Retención IVA", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("RetainedIsrAmount", "Retención ISR", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("TotalAmount", "Total", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("OutstandingBalanceAmount", "Saldo", "currency", "$#,##0.00", true, "right")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Folio o Cliente", "text"),
        new BrowserFilterDto("PaymentMethod", "Método de Pago", "text")
        }
        },
        storedProcedure: "stp_ReporteFacturaMasterCompleto_List"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "facturas-pagadas-complemento-grid",
        Title = "Auditoría de Facturas Pagadas con Complemento de Recepción de Pagos",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("PaymentComplementFolio", "Folio Complemento", "string", null, true, "center"),
        new BrowserColumnDto("PaymentUuid", "UUID Pago", "string", null, true, "center"),
        new BrowserColumnDto("MasterInvoiceFolio", "Folio Factura Master", "string", null, true, "center"),
        new BrowserColumnDto("CustomerName", "Cliente", "string", null, true, "left"),
        new BrowserColumnDto("PaymentDateUtc", "Fecha de Pago", "datetime", "{0:yyyy-MM-dd}", true, "center"),
        new BrowserColumnDto("InstallmentNumber", "Parcialidad", "number", null, true, "center"),
        new BrowserColumnDto("PreviousBalanceAmount", "Saldo Anterior", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("PaidAmount", "Monto Pagado", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("RemainingBalanceAmount", "Saldo Insoluto", "currency", "$#,##0.00", true, "right")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Folio o UUID", "text"),
        new BrowserFilterDto("PaymentComplementFolio", "Folio Complemento", "text")
        }
        },
        storedProcedure: "stp_ReporteFacturasPagadasComplemento_List"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "reporte-notas-cargo-grid",
        Title = "Bandeja y Auditoría de Notas de Cargo a Clientes",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("DebitNoteFolio", "Folio Nota Cargo", "string", null, true, "center"),
        new BrowserColumnDto("CustomerName", "Cliente", "string", null, true, "left"),
        new BrowserColumnDto("RelatedInvoiceFolio", "Factura Relacionada", "string", null, true, "center"),
        new BrowserColumnDto("DebitReasonCategory", "Motivo / Categoría", "string", null, true, "center"),
        new BrowserColumnDto("DebitAmount", "Subtotal", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("TaxAmount", "Impuestos", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("TotalAmount", "Total", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center"),
        new BrowserColumnDto("IsApproved", "Aprobado", "boolean", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Folio o Cliente", "text"),
        new BrowserFilterDto("DebitReasonCategory", "Motivo", "text"),
        new BrowserFilterDto("Status", "Estatus", "text")
        }
        },
        storedProcedure: "stp_ReporteNotasCargo_List"
        );
    }
}
