using System;
using Vortex.Application.Features.Browsers.DTOs;

namespace Vortex.Infrastructure.Browsers.Treasury;

public static class TreasuryBrowsersPart1
{
    public static void Register(BrowserRegistrationCallback registerBrowser)
    {
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "autoriza-gasto",
        Title = "Autorización de Gastos",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("IdGasto", "Folio Gasto", "number", null, true, "center"),
        new BrowserColumnDto("Proveedor", "Proveedor", "string", null, true, "left"),
        new BrowserColumnDto("Importe", "Importe", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Estatus", "Estatus", "string", null, true, "center"),
        new BrowserColumnDto("FechaSolicitud", "Fecha Solicitud", "date", "yyyy-MM-dd", true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("Folio", "Folio", "text"),
        new BrowserFilterDto("Proveedor", "Proveedor", "text"),
        new BrowserFilterDto("Estatus", "Estatus", "select")
        }
        },
        storedProcedure: "stp_Gastos_Autorizacion_List_v2"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "control-cuentas-bancarias",
        Title = "Control y Saldos de Cuentas Bancarias",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("CompanyName", "Empresa", "string", null, true, "left"),
        new BrowserColumnDto("BankName", "Banco", "string", null, true, "left"),
        new BrowserColumnDto("AccountNumber", "No. Cuenta", "string", null, true, "center"),
        new BrowserColumnDto("Clabe", "CLABE Interbancaria", "string", null, true, "center"),
        new BrowserColumnDto("Currency", "Moneda", "string", null, true, "center"),
        new BrowserColumnDto("CurrentBalance", "Saldo Disponible", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("Currency", "Moneda", "select", DefaultValue: "TODAS"),
        new BrowserFilterDto("Status", "Estatus", "select", DefaultValue: "ACTIVA")
        }
        },
        storedProcedure: "stp_BancoCuenta_Browser_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "movimientos-banco-tesoreria",
        Title = "Movimientos Bancarios y Conciliación",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("MovementFolio", "Folio Movimiento", "string", null, true, "center"),
        new BrowserColumnDto("BankName", "Banco", "string", null, true, "left"),
        new BrowserColumnDto("AccountNumber", "Cuenta", "string", null, true, "center"),
        new BrowserColumnDto("MovementType", "Tipo", "string", null, true, "center"),
        new BrowserColumnDto("MovementDateUtc", "Fecha Movimiento", "date", "yyyy-MM-dd HH:mm", true, "center"),
        new BrowserColumnDto("Category", "Categoría", "string", null, true, "center"),
        new BrowserColumnDto("Amount", "Importe", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Concept", "Concepto", "string", null, true, "left"),
        new BrowserColumnDto("ReferenceNumber", "Referencia / Rastreo SPEI", "string", null, true, "center"),
        new BrowserColumnDto("IsReconciled", "Conciliado", "boolean", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("MovementType", "Tipo Movimiento", "select", DefaultValue: "TODOS"),
        new BrowserFilterDto("Category", "Categoría", "select", DefaultValue: "TODAS"),
        new BrowserFilterDto("IsReconciled", "Conciliación", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_BancoMovimientos_Browser_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "antiguedad-saldos-cxc",
        Title = "Antigüedad de Saldos y Análisis de Mora",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("CustomerId", "ID Cliente", "number", null, true, "center"),
        new BrowserColumnDto("CustomerCode", "Código", "string", null, true, "center"),
        new BrowserColumnDto("CustomerName", "Cliente", "string", null, true, "left"),
        new BrowserColumnDto("Rfc", "RFC", "string", null, true, "center"),
        new BrowserColumnDto("TotalBalance", "Saldo Total", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("CurrentAmount", "Al Corriente", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Amount1To30", "1 a 30 Días", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Amount31To60", "31 a 60 Días", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Amount61To90", "61 a 90 Días", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("AmountOver90", "+90 Días", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("RiskLevel", "Nivel Riesgo", "string", null, true, "center"),
        new BrowserColumnDto("OverdueInvoicesCount", "Docs Vencidos", "number", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("RiskLevel", "Nivel de Riesgo", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_AntiguedadSaldos_Browser_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "monitor-cruces-transfer",
        Title = "Monitor de Cruces Fronterizos Transfer y Drayage",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Folio", "Folio Cruce", "string", null, true, "center"),
        new BrowserColumnDto("MovementType", "Tipo Movimiento", "string", null, true, "center"),
        new BrowserColumnDto("BorderPortName", "Puerto / Puente", "string", null, true, "left"),
        new BrowserColumnDto("OrderFolio", "Pedido / Orden", "string", null, true, "center"),
        new BrowserColumnDto("TractorEconomicNumber", "Tracto", "string", null, true, "center"),
        new BrowserColumnDto("TrailerEconomicNumber", "Remolque", "string", null, true, "center"),
        new BrowserColumnDto("OperatorName", "Operador Transfer", "string", null, true, "left"),
        new BrowserColumnDto("CrossingCost", "Tarifa", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Currency", "Moneda", "string", null, true, "center"),
        new BrowserColumnDto("IsDryRun", "Mov. Falso", "boolean", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("MovementType", "Tipo Movimiento", "select", DefaultValue: "TODOS"),
        new BrowserFilterDto("Status", "Estatus", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_MovimientosTransfer_Browser_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "monitor-conciliaciones-bancarias",
        Title = "Monitor de Expedientes de Conciliación Bancaria",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("Folio", "Folio Conciliación", "string", null, true, "center"),
        new BrowserColumnDto("BankAccountAlias", "Cuenta Bancaria", "string", null, true, "left"),
        new BrowserColumnDto("Period", "Período (YYYY-MM)", "string", null, true, "center"),
        new BrowserColumnDto("InitialBankBalance", "Saldo Inicial Banco", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("FinalBankBalance", "Saldo Final Banco", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("BookBalance", "Saldo Libros", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Difference", "Diferencia", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("MatchedItemsCount", "Partidas Conciliadas", "number", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus Período", "string", null, true, "center"),
        new BrowserColumnDto("ClosedAtUtc", "Fecha Cierre", "date", "yyyy-MM-dd", true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("Status", "Estatus", "select", DefaultValue: "TODOS"),
        new BrowserFilterDto("Period", "Período (YYYY-MM)", "text")
        }
        },
        storedProcedure: "stp_ConciliacionBanco_Browser_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "extractos-bancarios-movimientos",
        Title = "Extractos Bancarios Electrónicos (MT940 / CSV)",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("BankAccountAlias", "Cuenta Bancaria", "string", null, true, "left"),
        new BrowserColumnDto("ValueDateUtc", "Fecha Valor", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("FlowType", "Tipo Flujo", "string", null, true, "center"),
        new BrowserColumnDto("Amount", "Monto", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("ConceptOrReference", "Concepto / Referencia", "string", null, true, "left"),
        new BrowserColumnDto("TrackingKeyOrCheckNumber", "Clave SPEI / Cheque", "string", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus Conciliación", "string", null, true, "center"),
        new BrowserColumnDto("ReconciliationFolio", "Folio Expediente", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("Status", "Estatus", "select", DefaultValue: "TODOS"),
        new BrowserFilterDto("FlowType", "Tipo Flujo", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_BancoEstadoCuenta_Browser_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "proyeccion-flujo-caja-semanal",
        Title = "Proyección y Control de Flujo de Efectivo",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("ForecastDateUtc", "Fecha Proyectada", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("FlowType", "Tipo Flujo", "string", null, true, "center"),
        new BrowserColumnDto("Category", "Categoría Tesorería", "string", null, true, "left"),
        new BrowserColumnDto("ProjectedAmount", "Monto Proyectado", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("RealizedAmount", "Monto Realizado", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Variance", "Varianza", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("CertaintyLevel", "Nivel Certeza", "string", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center"),
        new BrowserColumnDto("Description", "Descripción / Motivo", "string", null, true, "left")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("FlowType", "Tipo Flujo", "select", DefaultValue: "TODOS"),
        new BrowserFilterDto("CertaintyLevel", "Nivel Certeza", "select", DefaultValue: "TODOS"),
        new BrowserFilterDto("Status", "Estatus", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_FlujoEfectivoSemanal_Browser_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "periodos-fiscales-contables",
        Title = "Control y Cierre de Periodos Fiscales Contables",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("FiscalYear", "Ejercicio", "number", null, true, "center"),
        new BrowserColumnDto("FiscalMonth", "Mes Fiscal", "number", null, true, "center"),
        new BrowserColumnDto("PeriodStatus", "Estatus Periodo", "string", null, true, "center"),
        new BrowserColumnDto("ClosedAtUtc", "Fecha de Cierre", "date", "yyyy-MM-dd HH:mm", true, "center"),
        new BrowserColumnDto("ClosedBy", "Cerrado Por", "string", null, true, "center"),
        new BrowserColumnDto("ReopenedBy", "Reabierto Por", "string", null, true, "center"),
        new BrowserColumnDto("ReopenedAtUtc", "Fecha Reapertura", "date", "yyyy-MM-dd HH:mm", true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("FiscalYear", "Ejercicio", "select", DefaultValue: "2026"),
        new BrowserFilterDto("PeriodStatus", "Estatus", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_ContabilidadElectronica_PeriodoContabilidad_v1"
        );
    }
}
