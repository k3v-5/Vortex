using System;
using Vortex.Application.Features.Browsers.DTOs;

namespace Vortex.Infrastructure.Browsers.Treasury;

public static class TreasuryBrowsersPart3
{
    public static void Register(BrowserRegistrationCallback registerBrowser)
    {
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "brw-movimiento-caja-chica-hist",
        Title = "Histórico de Movimientos de Caja Chica (brwMovimientoCajaChicaHist)",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("TransactionFolio", "Folio", "string", null, true, "center"),
        new BrowserColumnDto("TransactionDateUtc", "Fecha", "datetime", "yyyy-MM-dd HH:mm", true, "center"),
        new BrowserColumnDto("TransactionType", "Tipo Movimiento", "string", null, true, "center"),
        new BrowserColumnDto("BeneficiaryName", "Beneficiario", "string", null, true, "left"),
        new BrowserColumnDto("TotalAmount", "Monto", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text")
        }
        },
        storedProcedure: "stp_CajaChica_Reposicion_Historico_2"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "brw-movimiento-caja-chica-rep",
        Title = "Gastos en Reposición Tramitada (brwMovimientoCajaChicaRep)",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("TransactionFolio", "Folio Gasto", "string", null, true, "center"),
        new BrowserColumnDto("ReplenishmentId", "ID Reposición", "number", null, true, "center"),
        new BrowserColumnDto("TransactionDateUtc", "Fecha", "datetime", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("BeneficiaryName", "Beneficiario", "string", null, true, "left"),
        new BrowserColumnDto("TotalAmount", "Total", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text")
        }
        },
        storedProcedure: "stp_CajaChica_Movimientos_Reposicion_CajaChica"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "brw-movimiento-caja-chica-sin-rep",
        Title = "Gastos Pendientes de Reposición (brwMovimientoCajaChicaSinRep)",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("TransactionFolio", "Folio Gasto", "string", null, true, "center"),
        new BrowserColumnDto("TransactionDateUtc", "Fecha", "datetime", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("BeneficiaryName", "Beneficiario", "string", null, true, "left"),
        new BrowserColumnDto("ConceptDescription", "Concepto", "string", null, true, "left"),
        new BrowserColumnDto("TotalAmount", "Total a Reponer", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text")
        }
        },
        storedProcedure: "stp_CajaChica_Movimiento_Filtro"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "brw-movimientos-transfer",
        Title = "Monitor General de Cruces Internacionales Transfer",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("Folio", "Folio Cruce", "string", null, true, "center"),
        new BrowserColumnDto("CustomsBridgeName", "Puente Fronterizo", "string", null, true, "left"),
        new BrowserColumnDto("CrossingType", "Sentido Cruce", "string", null, true, "center"),
        new BrowserColumnDto("TractorUnitCode", "Tracto Transfer", "string", null, true, "center"),
        new BrowserColumnDto("Trailer1Code", "Remolque 1", "string", null, true, "center"),
        new BrowserColumnDto("Trailer2Code", "Remolque 2", "string", null, true, "center"),
        new BrowserColumnDto("TransferDriverFullName", "Operador Transfer", "string", null, true, "left"),
        new BrowserColumnDto("DriverGafeteUnico", "Gafete Único", "string", null, true, "center"),
        new BrowserColumnDto("DriverFastCardId", "FAST Card", "string", null, true, "center"),
        new BrowserColumnDto("CrossingCost", "Costo Cruce", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Currency", "Moneda", "string", null, true, "center"),
        new BrowserColumnDto("ScheduledCrossingDateUtc", "Fecha Programada", "date", "yyyy-MM-dd HH:mm", true, "center"),
        new BrowserColumnDto("Status", "Estatus Cruce", "string", null, true, "center"),
        new BrowserColumnDto("SatInspectionResult", "Semáforo SAT", "string", null, true, "center"),
        new BrowserColumnDto("CbpInspectionStatus", "Estatus CBP", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Folio / Puente / Operador / Tracto", "text"),
        new BrowserFilterDto("status", "Filtrar por Estatus", "text")
        }
        },
        storedProcedure: "stp_MovimientosTransfer_List_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "seguimiento-movimiento-transfer",
        Title = "Seguimiento en Tiempo Real de Checkpoints y Garitas Aduanales",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("TransferCrossingId", "ID Cruce", "number", null, true, "center"),
        new BrowserColumnDto("CheckpointStage", "Etapa de Control", "string", null, true, "center"),
        new BrowserColumnDto("TimestampUtc", "Fecha / Hora", "date", "yyyy-MM-dd HH:mm", true, "center"),
        new BrowserColumnDto("LocationName", "Ubicación", "string", null, true, "left"),
        new BrowserColumnDto("BridgeWaitTimeMinutes", "Espera Puente (min)", "number", null, true, "right"),
        new BrowserColumnDto("SatResult", "Semáforo SAT", "string", null, true, "center"),
        new BrowserColumnDto("CbpResult", "Inspección CBP", "string", null, true, "center"),
        new BrowserColumnDto("Observations", "Observaciones", "string", null, true, "left"),
        new BrowserColumnDto("ReportedByUser", "Reportado Por", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("transferCrossingId", "ID de Cruce Transfer", "number", DefaultValue: "1")
        }
        },
        storedProcedure: "stp_SeguimientoTransfer_DetalleObservacion"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "gastos-extraordinarios-autorizar",
        Title = "Mesa de Control - Autorización de Gastos Extraordinarios",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("Folio", "Folio", "string", null, true, "center"),
        new BrowserColumnDto("DriverFullName", "Operador", "string", null, true),
        new BrowserColumnDto("ConceptName", "Concepto", "string", null, true),
        new BrowserColumnDto("Amount", "Importe ($)", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("ExpenseDateUtc", "Fecha", "date", "{0:yyyy-MM-dd}", true, "center"),
        new BrowserColumnDto("Notes", "Observaciones", "string", null, true),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Operador o Folio", "text"),
        new BrowserFilterDto("status", "Estatus", "text")
        }
        },
        storedProcedure: "stp_GastosExtraordinarios_SelectAutorizacion"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "abc-recibo-gastos-extraordinarios",
        Title = "Recibos de Comprobación y Liquidación de Gastos",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("ReceiptFolio", "Folio Recibo", "string", null, true, "center"),
        new BrowserColumnDto("DriverFullName", "Operador", "string", null, true),
        new BrowserColumnDto("SettlementDateUtc", "Fecha Emisión", "date", "{0:yyyy-MM-dd}", true, "center"),
        new BrowserColumnDto("TotalExpensesPerception", "Total Percepciones", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("TotalDeductions", "Total Deducciones", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("NetSettlementAmount", "Importe Neto", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center"),
        new BrowserColumnDto("GeneratedByUser", "Generado Por", "string", null, true)
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Folio Recibo u Operador", "text"),
        new BrowserFilterDto("status", "Estatus", "text")
        }
        },
        storedProcedure: "stp_ReciboGastosExtraordinarios_Select"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "layout-bancario-liquidaciones",
        Title = "Generación y Transmisión de Layouts Bancarios SPEI",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("BatchFolio", "Folio Lote", "string", null, true, "center"),
        new BrowserColumnDto("BankCode", "Banco", "string", null, true, "center"),
        new BrowserColumnDto("SourceAccount", "Cuenta Origen", "string", null, true, "center"),
        new BrowserColumnDto("SettlementsCount", "No. Pagos", "number", null, true, "right"),
        new BrowserColumnDto("TotalAmountDisbursed", "Monto Dispersado", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("Status", "Estatus Lote", "string", null, true, "center"),
        new BrowserColumnDto("DispersedAtUtc", "Fecha Dispersión", "date", "{0:yyyy-MM-dd HH:mm}", true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar Lote", "text")
        }
        },
        storedProcedure: "stp_Tesoreria_LayOut_Banorte_Liquidaciones"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "detalle-polizas-asientos",
        Title = "Detalle Analítico de Asientos Contables y Comprobantes Fiscales",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("JournalEntryFolio", "Folio Póliza", "string", null, true, "center"),
        new BrowserColumnDto("LineNumber", "Línea", "number", null, true, "center"),
        new BrowserColumnDto("AccountCode", "Cuenta Contable", "string", null, true, "center"),
        new BrowserColumnDto("AccountName", "Nombre Cuenta", "string", null, true),
        new BrowserColumnDto("CostCenterCode", "Centro Costo", "string", null, true, "center"),
        new BrowserColumnDto("Debit", "Debe (Cargo)", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("Credit", "Haber (Abono)", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("Reference", "Referencia", "string", null, true),
        new BrowserColumnDto("FiscalUuid", "UUID SAT", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Cuenta o Referencia", "text"),
        new BrowserFilterDto("JournalEntryId", "ID de Póliza", "number")
        }
        },
        storedProcedure: "stp_Poliza_LibrodeDiario_Detalle_Select"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "auxiliar-mayor-contable",
        Title = "Auxiliar Mayor de Cuentas y Movimientos Contables",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("EntryDate", "Fecha", "date", "{0:yyyy-MM-dd}", true, "center"),
        new BrowserColumnDto("Folio", "Póliza", "string", null, true, "center"),
        new BrowserColumnDto("AccountCode", "Cuenta", "string", null, true, "center"),
        new BrowserColumnDto("Concept", "Concepto de Asiento", "string", null, true),
        new BrowserColumnDto("Debit", "Cargo", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("Credit", "Abono", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("RunningBalance", "Saldo Acumulado", "currency", "{0:C2}", true, "right")
        },
        Filters = new[]
        {
        new BrowserFilterDto("AccountCode", "Código de Cuenta Contable", "text"),
        new BrowserFilterDto("StartDate", "Fecha Inicial", "date"),
        new BrowserFilterDto("EndDate", "Fecha Final", "date")
        }
        },
        storedProcedure: "F_ImportePolizasidCuenta_Suma_V4"
        );
    }
}
