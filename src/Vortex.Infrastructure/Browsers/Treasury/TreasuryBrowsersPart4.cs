using System;
using Vortex.Application.Features.Browsers.DTOs;

namespace Vortex.Infrastructure.Browsers.Treasury;

public static class TreasuryBrowsersPart4
{
    public static void Register(BrowserRegistrationCallback registerBrowser)
    {
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "administracion-periodos-contables",
        Title = "Administración de Periodos Contables y Cierres Operativos",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("FiscalYear", "Ejercicio", "number", null, true, "center"),
        new BrowserColumnDto("FiscalMonth", "Mes", "number", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus Periodo", "string", null, true, "center"),
        new BrowserColumnDto("IsBankingClosed", "Bancos Cerrado", "boolean", null, true, "center"),
        new BrowserColumnDto("IsAccountsPayableClosed", "CxP Cerrado", "boolean", null, true, "center"),
        new BrowserColumnDto("IsAccountsReceivableClosed", "CxC Cerrado", "boolean", null, true, "center"),
        new BrowserColumnDto("IsPayrollClosed", "Nómina Cerrada", "boolean", null, true, "center"),
        new BrowserColumnDto("IsBillingClosed", "Facturación Cerrada", "boolean", null, true, "center"),
        new BrowserColumnDto("ClosedAtUtc", "Fecha de Cierre", "date", "{0:yyyy-MM-dd}", true, "center"),
        new BrowserColumnDto("ClosedByUser", "Cerrado Por", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("FiscalYear", "Filtrar Ejercicio", "number", DefaultValue: DateTime.UtcNow.Year),
        new BrowserFilterDto("Status", "Estatus", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_PeriodosContabilidad_Inserta_2_v2"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "consolidado-contabilidad-viaticos",
        Title = "Consolidado Contable de Viáticos y Reclasificación Pólizas",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("AdvanceFolio", "Folio Anticipo", "string", null, true, "center"),
        new BrowserColumnDto("EmployeeFullName", "Operador", "string", null, true, "left"),
        new BrowserColumnDto("DisbursedAmount", "Monto Dispersado", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("TotalDeductibleAmount", "Deducible LISR", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("TotalNonDeductibleAmount", "No Deducible Art 28", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("BalanceDifference", "Saldo Liquidación", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("ActualReturnDateUtc", "Fecha Liquidación", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("status", "Estatus", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_Viaticos_ConsolidadoContabilidad_List"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "liquidaciones-socios-aliados",
        Title = "Liquidación y Cuentas de Participación de Socios Permisionarios",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("Folio", "Folio Liquidación", "string", null, true, "center"),
        new BrowserColumnDto("PartnerTradeName", "Socio Permisionario", "string", null, true, "left"),
        new BrowserColumnDto("PartnerRfc", "RFC", "string", null, true, "center"),
        new BrowserColumnDto("AssignedTractorPlate", "Placas Tracto", "string", null, true, "center"),
        new BrowserColumnDto("SettlementDateUtc", "Fecha Liquidación", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("GrossFreightAmount", "Flete Bruto", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("ManagementFeeAmount", "Comisión Admin", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("TaxRetainedIvaAmount", "Retención IVA (4%)", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("TotalPartnerDeductionsAmount", "Deducciones Socio", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("NetPayableToPartner", "Neto Socio", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("status", "Estatus", "select", DefaultValue: "TODOS"),
        new BrowserFilterDto("partnerRfc", "RFC Socio", "text")
        }
        },
        storedProcedure: "stp_LiquidacionesSocios_Browse_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "parcialidades-pagos-cxp",
        Title = "Control de Parcialidades y Aplicación de Pagos a Cuentas por Pagar",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("InternalFolio", "Folio CXP", "string", null, true, "center"),
        new BrowserColumnDto("InvoiceFolio", "Factura", "string", null, true, "center"),
        new BrowserColumnDto("VendorLegalName", "Proveedor", "string", null, true, "left"),
        new BrowserColumnDto("TotalAmount", "Monto Original ($)", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("PaidAmount", "Monto Liquidado ($)", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("OutstandingBalance", "Remanente Insoluto ($)", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("ApprovalStatus", "Estatus Cobro", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("vendorId", "ID Proveedor", "number")
        }
        },
        storedProcedure: "stp_ParcialidadesPagosCxp_Browse_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "bancos-cuentas-saldos-monitor",
        Title = "Monitor Institucional de Cuentas Bancarias y Saldos en Libros",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("BankName", "Institución", "string", null, true, "center"),
        new BrowserColumnDto("AccountNumber", "No. Cuenta", "string", null, true, "center"),
        new BrowserColumnDto("Clabe", "CLABE Interbancaria", "string", null, true, "center"),
        new BrowserColumnDto("Alias", "Nombre / Alias Cuenta", "string", null, true, "left"),
        new BrowserColumnDto("AccountType", "Tipo", "string", null, true, "center"),
        new BrowserColumnDto("Currency", "Moneda", "string", null, true, "center"),
        new BrowserColumnDto("CurrentBalance", "Saldo Disponible ($)", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("AccountingAccountCode", "Cuenta Contable", "string", null, true, "center"),
        new BrowserColumnDto("IsActive", "Activa", "boolean", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("currency", "Moneda", "select", DefaultValue: "TODAS")
        }
        },
        storedProcedure: "stp_CompanyBankAccounts_Browse_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "bancos-movimientos-tesoreria",
        Title = "Bandeja General de Movimientos Bancarios y Estatus de Conciliación",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("MovementFolio", "Folio", "string", null, true, "center"),
        new BrowserColumnDto("MovementDateUtc", "Fecha Operación", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("BankAccountAlias", "Cuenta", "string", null, true, "left"),
        new BrowserColumnDto("MovementType", "Tipo", "string", null, true, "center"),
        new BrowserColumnDto("Category", "Categoría", "string", null, true, "center"),
        new BrowserColumnDto("Concept", "Concepto", "string", null, true, "left"),
        new BrowserColumnDto("ReferenceNumber", "Referencia / SPEI", "string", null, true, "center"),
        new BrowserColumnDto("Amount", "Importe ($)", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Status", "Estatus Conciliación", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("status", "Estatus", "select", DefaultValue: "TODOS"),
        new BrowserFilterDto("type", "Tipo", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_BankMovements_Browse_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "conciliacion-bancaria-extractos",
        Title = "Navegador de Extractos Electrónicos y Conciliación Automatizada",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("BatchFolio", "Folio Lote", "string", null, true, "center"),
        new BrowserColumnDto("BankAccountAlias", "Cuenta Bancaria", "string", null, true, "left"),
        new BrowserColumnDto("PeriodYear", "Año", "number", null, true, "center"),
        new BrowserColumnDto("PeriodMonth", "Mes", "number", null, true, "center"),
        new BrowserColumnDto("StatementClosingBalance", "Saldo Extracto ($)", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("TotalItemsCount", "Partidas", "number", null, true, "center"),
        new BrowserColumnDto("AutomaticallyReconciledCount", "Conciliadas Auto", "number", null, true, "center"),
        new BrowserColumnDto("UnreconciledItemsCount", "Pendientes", "number", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus Lote", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("accountId", "ID Cuenta", "number")
        }
        },
        storedProcedure: "stp_BankConciliations_Browse_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "traspasos-entre-cuentas-monitor",
        Title = "Monitor y Auditoría de Traspasos entre Cuentas Propias",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("TransferFolio", "Folio Traspaso", "string", null, true, "center"),
        new BrowserColumnDto("TransferDateUtc", "Fecha", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("SourceBankName", "Banco Origen", "string", null, true, "center"),
        new BrowserColumnDto("SourceAccountNumber", "Cuenta Origen", "string", null, true, "center"),
        new BrowserColumnDto("DestinationBankName", "Banco Destino", "string", null, true, "center"),
        new BrowserColumnDto("DestinationAccountNumber", "Cuenta Destino", "string", null, true, "center"),
        new BrowserColumnDto("TransferAmount", "Monto ($)", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("SpeiTrackingKey", "Clave SPEI", "string", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center"),
        new BrowserColumnDto("AccountingJournalEntryFolio", "Póliza", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("status", "Estatus", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_BankInternalTransfers_Browse_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "dispersion-layouts-tesoreria",
        Title = "Control de Layouts Bancarios para Dispersión Masiva de Pagos",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("LayoutFolio", "Folio Layout", "string", null, true, "center"),
        new BrowserColumnDto("ExecutionDateUtc", "Fecha Dispersión", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("BankFormatCode", "Formato Bancario", "string", null, true, "center"),
        new BrowserColumnDto("SourceAccountNumber", "Cuenta Cargo", "string", null, true, "center"),
        new BrowserColumnDto("TargetPurpose", "Propósito", "string", null, true, "center"),
        new BrowserColumnDto("TotalOperationsCount", "Operaciones", "number", null, true, "center"),
        new BrowserColumnDto("TotalAmount", "Monto Dispersado ($)", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("formatCode", "Formato Banco", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_DisbursementLayouts_Browse_v1"
        );
    }
}
