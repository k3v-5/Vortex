using System;
using Vortex.Application.Features.Browsers.DTOs;

namespace Vortex.Infrastructure.Browsers.Treasury;

public static class TreasuryBrowsersPart5
{
    public static void Register(BrowserRegistrationCallback registerBrowser)
    {
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-depositos-directos-tesoreria-bancos",
        Title = "Mesa de Tesorería - Depósitos Directos y Bancos",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("ID", "ID", "number", null, true, "center"),
        new BrowserColumnDto("Folio", "Folio", "string", null, true, "center"),
        new BrowserColumnDto("Fecha", "Fecha Solicitud", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("Beneficiario", "Beneficiario", "string", null, true, "left"),
        new BrowserColumnDto("RFC", "RFC", "string", null, true, "center"),
        new BrowserColumnDto("Banco", "Banco Destino", "string", null, true, "left"),
        new BrowserColumnDto("Cuenta", "Cuenta / CLABE", "string", null, true, "center"),
        new BrowserColumnDto("Monto", "Importe", "number", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Moneda", "Moneda", "string", null, true, "center"),
        new BrowserColumnDto("Concepto", "Concepto", "string", null, true, "left"),
        new BrowserColumnDto("TipoPago", "Tipo de Pago", "string", null, true, "center"),
        new BrowserColumnDto("ReferenciaBancaria", "Referencia SPEI", "string", null, true, "center"),
        new BrowserColumnDto("Estatus", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("Beneficiario", "Beneficiario", "text"),
        new BrowserFilterDto("Banco", "Banco", "text"),
        new BrowserFilterDto("Estatus", "Estatus", "select"),
        new BrowserFilterDto("TipoPago", "Tipo Pago", "select")
        }
        },
        storedProcedure: "stp_SolicitudDepositoDirecto_Tesoreria3_v1"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-elimina-gastos-sin-deposito",
        Title = "Auditoría de Gastos y Anticipos sin Depósito Bancario",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("ID", "ID Gasto", "number", null, true, "center"),
        new BrowserColumnDto("Folio", "Folio Gasto", "string", null, true, "center"),
        new BrowserColumnDto("FechaGasto", "Fecha Comprobante", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("Operador", "Operador / Chofer", "string", null, true, "left"),
        new BrowserColumnDto("Viaje", "Folio Viaje", "string", null, true, "center"),
        new BrowserColumnDto("Unidad", "Tractor", "string", null, true, "center"),
        new BrowserColumnDto("ConceptoGasto", "Concepto Gasto", "string", null, true, "left"),
        new BrowserColumnDto("MontoComprobado", "Monto Comprobado", "number", "$#,##0.00", true, "right"),
        new BrowserColumnDto("TieneFactura", "Tiene CFDI", "string", null, true, "center"),
        new BrowserColumnDto("UUID", "Folio Fiscal UUID", "string", null, true, "center"),
        new BrowserColumnDto("Estatus", "Estado Auditoría", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("Operador", "Operador", "text"),
        new BrowserFilterDto("Viaje", "Folio Viaje", "text"),
        new BrowserFilterDto("ConceptoGasto", "Concepto Gasto", "select"),
        new BrowserFilterDto("Estatus", "Estatus", "select")
        }
        },
        storedProcedure: "stp_GastosComprobados_AnticiposSinDeposito_Select"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "brw-movimientos-cajas-reporte",
        Title = "Reporte Operativo de Movimientos de Caja y Estadías (ReporteMovimientosCaja)",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("MovementFolio", "Folio Movimiento", "string", null, true, "center"),
        new BrowserColumnDto("TrailerNumber", "No. Remolque", "string", null, true, "center"),
        new BrowserColumnDto("LineName", "Línea de Caja", "string", null, true, "left"),
        new BrowserColumnDto("MovementType", "Tipo Movimiento", "string", null, true, "center"),
        new BrowserColumnDto("SourceYardLocation", "Origen", "string", null, true, "left"),
        new BrowserColumnDto("DestinationYardLocation", "Destino", "string", null, true, "left"),
        new BrowserColumnDto("TractorEconomicNumber", "Tracto", "string", null, true, "center"),
        new BrowserColumnDto("DriverFullName", "Operador", "string", null, true, "left"),
        new BrowserColumnDto("MovementDateUtc", "Fecha y Hora", "date", "yyyy-MM-dd HH:mm", true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("MovementType", "Tipo Movimiento", "select")
        }
        },
        storedProcedure: "stp_MovimientosCajasReporte_List_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "brw-intercambios-caja",
        Title = "Monitor de Intercambios EIR (abcMovimientosCajaExtranjera)",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("InterchangeFolio", "Folio EIR", "string", null, true, "center"),
        new BrowserColumnDto("InterchangeType", "Tipo EIR", "string", null, true, "center"),
        new BrowserColumnDto("TrailerNumber", "No. Remolque", "string", null, true, "center"),
        new BrowserColumnDto("LineName", "Línea Propietaria", "string", null, true, "left"),
        new BrowserColumnDto("SealStatus", "Sello", "string", null, true, "center"),
        new BrowserColumnDto("TotalDamagesCount", "Daños TIR", "number", null, true, "center"),
        new BrowserColumnDto("TotalEstimatedRepairCostUsd", "Costo Daño ($ USD)", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center"),
        new BrowserColumnDto("InterchangeDateUtc", "Fecha Intercambio", "date", "yyyy-MM-dd HH:mm", true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("InterchangeType", "Tipo Intercambio", "select"),
        new BrowserFilterDto("Status", "Estatus", "select")
        }
        },
        storedProcedure: "stp_IntercambiosCaja_List_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "brw-admin-periodos-contables-modulo",
        Title = "Administración de Periodos Contables y Candados por Módulo (brwAdministracionPeriodosContablesModulo)",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("FiscalYear", "Ejercicio", "number", null, true, "center"),
        new BrowserColumnDto("FiscalMonth", "Mes", "number", null, true, "center"),
        new BrowserColumnDto("AccountCode", "Cuenta Contable", "string", null, true, "center"),
        new BrowserColumnDto("AccountName", "Nombre de Cuenta", "string", null, true, "left"),
        new BrowserColumnDto("PeriodLockStatus", "Estatus Periodo", "string", null, true, "center"),
        new BrowserColumnDto("LockedModulesList", "Módulos Bloqueados", "string", null, true, "left")
        },
        Filters = new[]
        {
        new BrowserFilterDto("FiscalYear", "Ejercicio", "number"),
        new BrowserFilterDto("PeriodLockStatus", "Estatus Candado", "select")
        }
        },
        storedProcedure: "getPeriodosContables_Saldos"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "brw-auxiliar-contable-movimientos",
        Title = "Auxiliar Contable de Movimientos y Saldos (brwAuxiliarContable)",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("AccountCode", "Cuenta Contable", "string", null, true, "center"),
        new BrowserColumnDto("AccountName", "Descripción", "string", null, true, "left"),
        new BrowserColumnDto("SatGroupCode", "Código Agrupador SAT", "string", null, true, "center"),
        new BrowserColumnDto("OpeningBalance", "Saldo Inicial", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("TotalDebits", "Cargos", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("TotalCredits", "Abonos", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("ClosingBalance", "Saldo Final", "currency", "$#,##0.00", true, "right")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Cuenta o Descripción", "text"),
        new BrowserFilterDto("FiscalYear", "Ejercicio", "number"),
        new BrowserFilterDto("FiscalMonth", "Mes", "number")
        }
        },
        storedProcedure: "getPeriodosContables_Saldos"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "brw-regenera-poliza-automatica",
        Title = "Consola de Regeneración e Importación de Pólizas (brwRegeneraPoliza)",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("BatchFolio", "Folio Lote", "string", null, true, "center"),
        new BrowserColumnDto("OperationType", "Operación", "string", null, true, "center"),
        new BrowserColumnDto("SourceModule", "Módulo Origen", "string", null, true, "center"),
        new BrowserColumnDto("TotalPoliciesProcessed", "Pólizas Procesadas", "number", null, true, "right"),
        new BrowserColumnDto("TotalDebitsAmount", "Total Cargos", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("TotalCreditsAmount", "Total Abonos", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("SourceModule", "Módulo Origen", "select"),
        new BrowserFilterDto("OperationType", "Tipo Operación", "select")
        }
        },
        storedProcedure: "Sp_regeneraPolizas"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "brw-conciliacion-bancaria",
        Title = "Consola de Conciliación Bancaria (brwConciliacionbanco)",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("Year", "Ejercicio", "number", null, true, "center"),
        new BrowserColumnDto("Month", "Periodo", "number", null, true, "center"),
        new BrowserColumnDto("StatementOpeningBalance", "Saldo Inicial Banco", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("StatementClosingBalance", "Saldo Final Banco", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("LedgerClosingBalance", "Saldo Final Libros", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("TotalOutstandingChecks", "Cheques en Tránsito", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("TotalDepositsInTransit", "Depósitos en Tránsito", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("ReconciliationDiscrepancy", "Discrepancia", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("Year", "Ejercicio Fiscal", "number"),
        new BrowserFilterDto("Status", "Estatus", "select")
        }
        },
        storedProcedure: "stp_ConciliacionBancaria_Select_V2"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "brw-conciliacion-bancaria-v2",
        Title = "Monitor Avanzado de Conciliación Bancaria (brwConciliacionbanco_v2)",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("PeriodStartDate", "Fecha Inicio", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("PeriodEndDate", "Fecha Fin", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("StatementClosingBalance", "Saldo Edo. Cuenta", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("LedgerClosingBalance", "Saldo Mayor Auxiliar", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("ReconciliationDiscrepancy", "Diferencia", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("ReconciliationType", "Tipo Conciliación", "string", null, true, "center"),
        new BrowserColumnDto("ClosedBy", "Cerrado Por", "string", null, true, "left"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("Status", "Estatus", "select"),
        new BrowserFilterDto("ReconciliationType", "Tipo", "select")
        }
        },
        storedProcedure: "stp_ConciliacionBancaria_Select_V2"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "brw-movimientos-banco",
        Title = "Navegador de Movimientos de Tesorería y Bancos (brwMovimientosBanco)",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("Folio", "Folio", "string", null, true, "center"),
        new BrowserColumnDto("OperationDate", "Fecha Operación", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("MovementType", "Tipo", "string", null, true, "center"),
        new BrowserColumnDto("Amount", "Importe", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Currency", "Moneda", "string", null, true, "center"),
        new BrowserColumnDto("Reference", "Referencia", "string", null, true, "left"),
        new BrowserColumnDto("Concept", "Concepto", "string", null, true, "left"),
        new BrowserColumnDto("BeneficiaryName", "Beneficiario / Tercero", "string", null, true, "left"),
        new BrowserColumnDto("IsReconciled", "Conciliado", "boolean", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("MovementType", "Tipo Movimiento", "select"),
        new BrowserFilterDto("Status", "Estatus", "select")
        }
        },
        storedProcedure: "stp_BancoMovimientosCuenta_Select"
        );
    }
}
