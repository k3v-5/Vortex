using System;
using Vortex.Application.Features.Browsers.DTOs;

namespace Vortex.Infrastructure.Browsers.Treasury;

public static class TreasuryBrowsersPart9
{
    public static void Register(BrowserRegistrationCallback registerBrowser)
    {
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-autoriza-gasto-viaticos",
        Title = "Bandeja de Autorización de Gastos de Viáticos",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("Folio", "Folio Viático", "string"),
        new("EmployeeFullName", "Operador", "string"),
        new("Destination", "Destino", "string"),
        new("RequestedAmount", "Monto Solicitado ($)", "currency"),
        new("Status", "Estatus", "string"),
        new("RequestDate", "Fecha Solicitud", "date")
        },
        Filters = new List<BrowserFilterDto>
        {
        new("filtro", "Buscar Folio / Operador", "string"),
        new("status", "Estatus", "string")
        }
        },
        storedProcedure: "stp_AutorizaGastoViaticos_List"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-viaticos-consolidado-contabilidad",
        Title = "Consolidado Contable de Viáticos por Centro de Costo",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("Department", "Centro Costo / Dpto", "string"),
        new("RequestsCount", "Total Solicitudes", "number"),
        new("TotalDisbursed", "Total Anticipado ($)", "currency"),
        new("TotalVerified", "Total Comprobado ($)", "currency"),
        new("NetBalance", "Saldo Neto ($)", "currency")
        },
        Filters = new List<BrowserFilterDto>
        {
        new("filtro", "Buscar Departamento", "string")
        }
        },
        storedProcedure: "stp_ViaticosConsolidadoContabilidad_List"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-viaticos-pendientes-comprobar",
        Title = "Saldos a Favor y Viáticos Pendientes de Comprobar",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("Folio", "Folio Viático", "string"),
        new("EmployeeFullName", "Operador", "string"),
        new("DisbursedAmount", "Anticipo Pendiente ($)", "currency"),
        new("ReturnDate", "Fecha Regreso", "date"),
        new("DaysElapsed", "Días Vencidos", "number"),
        new("Status", "Estatus", "string")
        },
        Filters = new List<BrowserFilterDto>
        {
        new("filtro", "Buscar Operador / Folio", "string")
        }
        },
        storedProcedure: "stp_ViaticosPendientesComprobar_List"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-autoriza-gasto",
        Title = "Bandeja General de Autorización de Gastos Operativos",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("Folio", "Folio", "string"),
        new("EmployeeFullName", "Solicitante", "string"),
        new("ExpenseConcept", "Concepto Gasto", "string"),
        new("AmountRequested", "Monto Solicitado ($)", "currency"),
        new("ApprovalStatus", "Estatus Aprobación", "string")
        },
        Filters = new List<BrowserFilterDto>
        {
        new("filtro", "Buscar Solicitante", "string")
        }
        },
        storedProcedure: "stp_AutorizaGasto_List"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-gastos-extraordinarios-autorizar",
        Title = "Autorización Gerencial de Gastos Extraordinarios",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("IncidentFolio", "Folio Contingencia", "string"),
        new("TripFolio", "Viaje", "string"),
        new("EmployeeFullName", "Operador", "string"),
        new("ExpenseConcept", "Maniobra / Reparación", "string"),
        new("AmountRequested", "Solicitado ($)", "currency"),
        new("AmountApproved", "Aprobado ($)", "currency"),
        new("ApprovalStatus", "Estatus Gerencia", "string")
        },
        Filters = new List<BrowserFilterDto>
        {
        new("filtro", "Buscar Contingencia / Viaje", "string"),
        new("status", "Estatus", "string")
        }
        },
        storedProcedure: "stp_GastosExtraordinariosAutorizar_List"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "cuentas-bancarias-corporativas-grid",
        Title = "Cuentas Bancarias Corporativas y Concentradoras",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("AccountNumber", "Número de Cuenta", "string"),
        new("ClabeNumber", "CLABE Interbancaria", "string"),
        new("BankName", "Banco", "string"),
        new("BranchName", "Sucursal", "string"),
        new("Currency", "Divisa", "string"),
        new("AccountType", "Tipo de Cuenta", "string"),
        new("CurrentBalance", "Saldo Disponible ($)", "number"),
        new("RequiresDualAuthorization", "Doble Autorización", "boolean"),
        new("IsActive", "Activa", "boolean")
        }
        },
        storedProcedure: "stp_CuentaBanco_List_v2"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "movimientos-banco-transacciones-grid",
        Title = "Movimientos Bancarios, Depósitos y Cargos en Cuenta",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("MovementFolio", "Folio Movimiento", "string"),
        new("ValueDate", "Fecha Valor", "date"),
        new("MovementType", "Tipo Movimiento", "string"),
        new("Amount", "Monto ($)", "number"),
        new("Currency", "Divisa", "string"),
        new("ReferenceNumber", "Referencia / Rastreo", "string"),
        new("BeneficiaryOrPayerName", "Beneficiario / Ordenante", "string"),
        new("IsReconciled", "Conciliado", "boolean"),
        new("Description", "Concepto", "string")
        }
        },
        storedProcedure: "stp_BancoMovimientos_List_v2"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "conciliacion-bancaria-manual-grid",
        Title = "Lotes de Conciliación Bancaria Manual y Cuadre de Saldos",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("BatchFolio", "Folio Lote", "string"),
        new("FiscalYear", "Ejercicio", "number"),
        new("MonthNumber", "Mes", "number"),
        new("BankStatementClosingBalance", "Saldo Extracto ($)", "number"),
        new("BookLedgerClosingBalance", "Saldo Libros ($)", "number"),
        new("NetReconciliationDifference", "Diferencia Neta ($)", "number"),
        new("Status", "Estatus", "string"),
        new("IsApproved", "Aprobado", "boolean")
        }
        },
        storedProcedure: "stp_ConciliacionBancaria_List_v2"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "tesoreria-layouts-dispersion-grid",
        Title = "Layouts de Dispersión Bancaria y Pagos Masivos",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("LayoutFolio", "Folio Layout", "string"),
        new("BankDestinationProtocol", "Protocolo Bancario", "string"),
        new("ExecutionDate", "Fecha Dispersión", "date"),
        new("TotalTransactionsCount", "Total Registros", "number"),
        new("TotalBatchAmount", "Importe Total ($)", "number"),
        new("PayloadSha256Hash", "Hash Integridad", "string"),
        new("IsDispersed", "Dispersado", "boolean"),
        new("Status", "Estatus", "string")
        }
        },
        storedProcedure: "stp_TesoreriaLayOut_List_v2"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "conciliacion-devoluciones-spei-grid",
        Title = "Conciliación de Devoluciones SPEI y Aclaraciones Bancarias",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("MovementFolio", "Folio Devolución", "string"),
        new("ValueDate", "Fecha", "date"),
        new("Amount", "Monto ($)", "number"),
        new("Currency", "Divisa", "string"),
        new("ReferenceNumber", "Rastreo SPEI", "string"),
        new("BeneficiaryOrPayerName", "Beneficiario / Ordenante", "string"),
        new("Description", "Motivo Devolución", "string")
        }
        },
        storedProcedure: "stp_ConciliacionDevolucion_List_v2"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "presupuestos-anuales-grid",
        Title = "Matriz Presupuestal Anual por Cuenta Contable y Centro de Costos",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID Partida", "number"),
        new("FiscalYear", "Ejercicio", "number"),
        new("AccountCode", "Cuenta", "string"),
        new("AccountDescription", "Descripción Cuenta", "string"),
        new("CostCenterCode", "Centro Costo", "string"),
        new("TotalAnnualBudget", "Presupuesto Anual ($)", "currency"),
        new("TotalExecutedAmount", "Monto Ejercido ($)", "currency"),
        new("ExecutionVariancePercentage", "Variación (%)", "number"),
        new("Status", "Estatus Presupuesto", "string")
        }
        },
        storedProcedure: "stp_PresupuestoAnual_List_v1"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "libro-mayor-polizas-grid",
        Title = "Auxiliar y Libro Mayor Contable con Asignación de Centros de Costo",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID Asiento", "number"),
        new("VoucherNumber", "Póliza", "string"),
        new("VoucherType", "Tipo Póliza", "string"),
        new("VoucherDate", "Fecha", "date"),
        new("AccountCode", "Cuenta Contable", "string"),
        new("AccountDescription", "Descripción Cuenta", "string"),
        new("CostCenterCode", "Centro Costo", "string"),
        new("DebitAmount", "Cargos / Débito ($)", "currency"),
        new("CreditAmount", "Abonos / Crédito ($)", "currency"),
        new("Balance", "Saldo Acumulado ($)", "currency")
        }
        },
        storedProcedure: "stp_LibroMayor_List_v1"
        );
    }
}
