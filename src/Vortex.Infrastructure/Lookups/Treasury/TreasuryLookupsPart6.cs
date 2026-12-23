using System;
using System.Collections.Generic;
using Vortex.Domain.Lookups;

namespace Vortex.Infrastructure.Lookups.Treasury;

public static class TreasuryLookupsPart6
{
    public static void Register(LookupRegistrationCallback register)
    {
        register(new LookupDefinition
        {
        Key = "pick-contab-electronica-poliza",
        DisplayName = "Envíos de Pólizas del Periodo XML 1.3 SAT (PickContabilidadElectronicaPoliza)",
        StoredProcedureName = "usp_Accounting_SatPolizasXml_List",
        IdColumn = "Id",
        DescriptionColumn = "SubmissionFolio",
        CodeColumn = "RequestType",
        VisibleColumns = new[] { "Id", "SubmissionFolio", "Rfc", "FiscalYear", "FiscalMonth", "RequestType", "OrderNumber", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-periodos-contabilidad-polizas",
        DisplayName = "Periodos Contables Habilitados para Pólizas (PickPeriodosContabilidadPolizas)",
        StoredProcedureName = "Sp_regeneraPolizas",
        IdColumn = "Id",
        DescriptionColumn = "BatchFolio",
        CodeColumn = "SourceModule",
        VisibleColumns = new[] { "Id", "BatchFolio", "FiscalYear", "FiscalMonth", "SourceModule", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-bancos",
        DisplayName = "Catálogo de Bancos SAT (PickBancos)",
        StoredProcedureName = "stp_banco_Select",
        IdColumn = "Id",
        DescriptionColumn = "Name",
        CodeColumn = "BankCode",
        VisibleColumns = new[] { "Id", "BankCode", "Name", "BusinessName", "Rfc", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-cuenta-banco",
        DisplayName = "Cuentas Bancarias Corporativas (PickCuentaBanco)",
        StoredProcedureName = "stp_BancoCuenta_Select",
        IdColumn = "Id",
        DescriptionColumn = "Alias",
        CodeColumn = "AccountNumber",
        VisibleColumns = new[] { "Id", "Alias", "AccountNumber", "Clabe", "Currency", "AccountType", "CurrentBalance", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-cuenta-banco-tipo",
        DisplayName = "Tipos de Cuenta Bancaria (PickCuentaBancoTipo)",
        StoredProcedureName = "stp_TipoCuentaBanco_Select",
        IdColumn = "Id",
        DescriptionColumn = "AccountType",
        CodeColumn = "Currency",
        VisibleColumns = new[] { "Id", "AccountType", "Currency", "Alias" },
        RequiresCompanyId = false
        });

        register(new LookupDefinition
        {
        Key = "pick-cuentas-banco-beneficiario",
        DisplayName = "Cuentas Bancarias de Beneficiarios (PickCuentasBancoBeneficiario)",
        StoredProcedureName = "stp_CuentasBancoBeneficiario_Select",
        IdColumn = "Id",
        DescriptionColumn = "BeneficiaryName",
        CodeColumn = "Clabe",
        VisibleColumns = new[] { "Id", "BeneficiaryType", "BeneficiaryName", "AccountNumber", "Clabe", "Currency", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-periodos-conciliacion-banco",
        DisplayName = "Periodos de Conciliación Bancaria (pickPeriodosConciliacionBanco)",
        StoredProcedureName = "stp_PeriodosConciliacion_Select",
        IdColumn = "Id",
        DescriptionColumn = "Status",
        CodeColumn = "Year",
        VisibleColumns = new[] { "Id", "Year", "Month", "StatementClosingBalance", "LedgerClosingBalance", "ReconciliationDiscrepancy", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-caja-ahorro",
        DisplayName = "Cuentas de Caja de Ahorro de Trabajadores",
        StoredProcedureName = "stp_CajaAhorro_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "EmployeeFullName",
        CodeColumn = "AccountNumber",
        VisibleColumns = new[] { "Id", "AccountNumber", "EmployeeFullName", "EmployeeRfc", "TotalAccumulatedSavings", "TotalLoansBorrowed", "CurrentOutstandingLoanBalance", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-caja-ahorro-pago-prestamo",
        DisplayName = "Abonos y Pagos de Préstamos de Caja de Ahorro",
        StoredProcedureName = "stp_CajaAhorroPagoPrestamo_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "PaymentFolio",
        CodeColumn = "PaymentFolio",
        VisibleColumns = new[] { "Id", "PaymentFolio", "SavingsLoanId", "PrincipalAmount", "InterestAmount", "TotalPaymentAmount", "PaymentDate", "PaymentSource", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-solicitud-prestamo-caja-ahorro",
        DisplayName = "Solicitudes de Préstamo de Caja de Ahorro",
        StoredProcedureName = "stp_SolicitudPrestamoCajaAhorro_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "LoanFolio",
        CodeColumn = "LoanFolio",
        VisibleColumns = new[] { "Id", "LoanFolio", "EmployeeFullName", "PrincipalAmount", "TermInstallmentsCount", "InstallmentAmount", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-gastos-comprobar",
        DisplayName = "Vales de Gastos por Comprobar (Carretera / Operativos)",
        StoredProcedureName = "stp_GastosComprobar_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "VoucherFolio",
        CodeColumn = "VoucherFolio",
        VisibleColumns = new[] { "Id", "VoucherFolio", "EmployeeName", "AssignmentOrderFolio", "AdvancedAmount", "PendingBalanceAmount", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-gastos-comprobar-b1",
        DisplayName = "Vales de Gastos por Comprobar B1 (Transfer / Frontera USD-MXN)",
        StoredProcedureName = "stp_GastosComprobarB1_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "VoucherFolio",
        CodeColumn = "VoucherFolio",
        VisibleColumns = new[] { "Id", "VoucherFolio", "EmployeeName", "DriverClassificationB1", "CurrencyCodeB1", "AdvancedAmount", "PendingBalanceAmount" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-gastos-comprobar-patio",
        DisplayName = "Vales de Gastos por Comprobar de Movimientos de Patio",
        StoredProcedureName = "stp_GastosComprobarPatio_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "VoucherFolio",
        CodeColumn = "VoucherFolio",
        VisibleColumns = new[] { "Id", "VoucherFolio", "EmployeeName", "UnitEcoNumber", "AdvancedAmount", "PendingBalanceAmount", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-gastos-comprobados",
        DisplayName = "Comprobantes de Gastos Verificados y Conciliados CFDI",
        StoredProcedureName = "stp_GastosComprobados_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "ReceiptFolio",
        CodeColumn = "ReceiptFolio",
        VisibleColumns = new[] { "Id", "ReceiptFolio", "VoucherFolio", "VendorName", "DocumentType", "NetVerifiedAmount", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-palabras-clave-gastos-comprobados-automaticos",
        DisplayName = "Reglas de Palabras Clave para Clasificación Automática CFDI",
        StoredProcedureName = "stp_PalabrasClaveGastosComprobadosAutomaticos_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "ExpenseTypeClassification",
        CodeColumn = "RuleCode",
        VisibleColumns = new[] { "Id", "RuleCode", "KeywordPattern", "ExpenseTypeClassification", "LedgerAccountCode", "MaxAutoApproveAmountMxn" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-tipo-gasto-patio",
        DisplayName = "Catálogo de Tipos de Gasto de Movimientos de Patio",
        StoredProcedureName = "stp_TipoGastoPatio_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "ExpenseName",
        CodeColumn = "YardExpenseCode",
        VisibleColumns = new[] { "Id", "YardExpenseCode", "ExpenseName", "YardLocationName", "DefaultTariffAmount", "LedgerAccountCode" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-abc-estado-resultados-mayor",
        DisplayName = "Cuentas de Mayor para Estado de Resultados",
        StoredProcedureName = "stp_CatalogodeCuentasEstadoResultadosMayorDetalle_select",
        IdColumn = "Id",
        DescriptionColumn = "AccountName",
        CodeColumn = "AccountCode",
        VisibleColumns = new[] { "Id", "AccountCode", "AccountName", "AccountType", "IsMajorAccount" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-estado-resultados-detalle-polizas",
        DisplayName = "Pólizas Contables Asociadas a Resultados",
        StoredProcedureName = "stp_Reporte_Auxiliar_Contable_ReporteAuxiliar_v1",
        IdColumn = "Id",
        DescriptionColumn = "Concept",
        CodeColumn = "JournalEntryFolio",
        VisibleColumns = new[] { "Id", "JournalEntryFolio", "JournalEntryType", "EntryDate", "AccountCode", "Debit", "Credit", "Concept" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-cuentas-contables-estado-resultados",
        DisplayName = "Cuentas Contables Asignadas a Estados Financieros",
        StoredProcedureName = "stp_CuentasContablesEstadoResultados_List_v1",
        IdColumn = "Id",
        DescriptionColumn = "AccountName",
        CodeColumn = "AccountCode",
        VisibleColumns = new[] { "Id", "AccountCode", "AccountName", "SectionTitle", "SignMultiplier", "SatGroupingCode" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-cuenta-contable-beneficiario",
        DisplayName = "Cuentas Contables por Beneficiario y Terceros",
        StoredProcedureName = "stp_Cuentas_Tipos",
        IdColumn = "Id",
        DescriptionColumn = "AccountName",
        CodeColumn = "AccountCode",
        VisibleColumns = new[] { "Id", "AccountCode", "AccountName", "BeneficiaryType", "Nature", "IsAffectable" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-cuenta-contable-cierre",
        DisplayName = "Cuentas de Cierre y Traspaso de Ejercicio",
        StoredProcedureName = "stp_CuentaContablePolizas_PickCierre_V2",
        IdColumn = "Id",
        DescriptionColumn = "AccountName",
        CodeColumn = "AccountCode",
        VisibleColumns = new[] { "Id", "AccountCode", "AccountName", "Nature", "AccountLevel", "SatGroupingCode" },
        RequiresCompanyId = true
        });

    }
}
