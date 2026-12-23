using Vortex.Domain.Screens;

namespace Vortex.Infrastructure.Services;

public sealed partial class CanonicalScreenRegistry
{
    private static void RegisterCoreFallbackScreens(CanonicalScreenRegistry registry)
    {
        RegisterCoreFallbackScreensPart1(registry);
        RegisterCoreFallbackScreensPart2(registry);
    }

    private static void RegisterCoreFallbackScreensPart2(CanonicalScreenRegistry registry)
    {
        // Fuel Core Screens
        registry.Register(new CanonicalScreenDefinition(
            Key: "control-cargas-diesel",
            StandardName: "Treasury.FuelloadBrowser",
            Domain: "Treasury",
            FunctionalType: "Browser",
            LegacyScreen: "brwCargasDiesel.aspx",
            StoredProcedure: "usp_Treasury_Fuelload_List",
            StandardStoredProcedure: "usp_Treasury_Fuelload_List",
            LegacyStoredProcedure: "stp_CargasDiesel_Browser_v1",
            ModernEntity: "FuelLoads"));

        registry.Register(new CanonicalScreenDefinition(
            Key: "tanks",
            StandardName: "Fuel.BulkStorageTankBrowser",
            Domain: "Fuel",
            FunctionalType: "Browser",
            LegacyScreen: "brwTanquesCombustible.aspx",
            StoredProcedure: "usp_Fuel_BulkStorageTank_List",
            StandardStoredProcedure: "usp_Fuel_BulkStorageTank_List",
            LegacyStoredProcedure: "stp_TanquesCombustible_List_v1",
            ModernEntity: "FuelLoads"));

        registry.Register(new CanonicalScreenDefinition(
            Key: "dispatch",
            StandardName: "Fuel.FuelDispatchBrowser",
            Domain: "Fuel",
            FunctionalType: "Browser",
            LegacyScreen: "brwDespachoCombustible.aspx",
            StoredProcedure: "usp_Fuel_FuelDispatch_List",
            StandardStoredProcedure: "usp_Fuel_FuelDispatch_List",
            LegacyStoredProcedure: "stp_CargasDiesel_Browser_v1",
            ModernEntity: "FuelLoads"));

        // Payroll Core Screens
        registry.Register(new CanonicalScreenDefinition(
            Key: "settlements",
            StandardName: "Payroll.TripSettlementBrowser",
            Domain: "Payroll",
            FunctionalType: "Browser",
            LegacyScreen: "brwLiquidacionOperadores.aspx",
            StoredProcedure: "usp_Payroll_TripSettlement_List",
            StandardStoredProcedure: "usp_Payroll_TripSettlement_List",
            LegacyStoredProcedure: "stp_Liquidacion_Browser_v1",
            ModernEntity: "TripSettlements"));

        registry.Register(new CanonicalScreenDefinition(
            Key: "loans",
            StandardName: "Payroll.EmployeePersonalLoanBrowser",
            Domain: "Payroll",
            FunctionalType: "Browser",
            LegacyScreen: "brwPrestamosEmpleados.aspx",
            StoredProcedure: "usp_Payroll_EmployeePersonalLoan_List",
            StandardStoredProcedure: "usp_Payroll_EmployeePersonalLoan_List",
            LegacyStoredProcedure: "stp_PrestamosEmpleados_List_v1",
            ModernEntity: "EmployeeIncidents"));

        registry.Register(new CanonicalScreenDefinition(
            Key: "employees",
            StandardName: "Payroll.EmployeeBrowser",
            Domain: "Payroll",
            FunctionalType: "Browser",
            LegacyScreen: "brwTrabajadores.aspx",
            StoredProcedure: "usp_Payroll_Employee_List",
            StandardStoredProcedure: "usp_Payroll_Employee_List",
            LegacyStoredProcedure: "stp_e_Trabajadores_List",
            ModernEntity: "Employees"));

        registry.Register(new CanonicalScreenDefinition(
            Key: "conceptos-sat",
            StandardName: "Payroll.SatDeductionLookup",
            Domain: "Payroll",
            FunctionalType: "Lookup",
            LegacyScreen: "PickConceptoDeduccionSAT.aspx",
            StoredProcedure: "usp_Payroll_SatDeduction_Pick",
            StandardStoredProcedure: "usp_Payroll_SatDeduction_Pick",
            LegacyStoredProcedure: "stp_ConceptosDeduccionSAT_List_v1",
            ModernEntity: "EmployeeIncidents"));

        // Treasury Core Screens
        registry.Register(new CanonicalScreenDefinition(
            Key: "accounts",
            StandardName: "Treasury.BankAccountBrowser",
            Domain: "Treasury",
            FunctionalType: "Browser",
            LegacyScreen: "brwCuentasBancarias.aspx",
            StoredProcedure: "usp_Treasury_BankAccount_List",
            StandardStoredProcedure: "usp_Treasury_BankAccount_List",
            LegacyStoredProcedure: "stp_CuentasBancarias_List_v1",
            ModernEntity: "BankAccounts"));

        registry.Register(new CanonicalScreenDefinition(
            Key: "reconciliation",
            StandardName: "Treasury.BankReconciliationBrowser",
            Domain: "Treasury",
            FunctionalType: "Browser",
            LegacyScreen: "brwConciliacionBancaria.aspx",
            StoredProcedure: "usp_Treasury_BankReconciliation_List",
            StandardStoredProcedure: "usp_Treasury_BankReconciliation_List",
            LegacyStoredProcedure: "stp_ConciliacionBancaria_List_v1",
            ModernEntity: "JournalEntries"));

        registry.Register(new CanonicalScreenDefinition(
            Key: "petty-cash",
            StandardName: "Treasury.PettyCashFundBrowser",
            Domain: "Treasury",
            FunctionalType: "Browser",
            LegacyScreen: "brwMovimientoCajaChica.aspx",
            StoredProcedure: "usp_Treasury_PettyCashFund_List",
            StandardStoredProcedure: "usp_Treasury_PettyCashFund_List",
            LegacyStoredProcedure: "stp_CajaChica_List_v1",
            ModernEntity: "TripCashAdvances"));

        registry.Register(new CanonicalScreenDefinition(
            Key: "autoriza-gasto",
            StandardName: "Treasury.ExpenseAuthorizationBrowser",
            Domain: "Treasury",
            FunctionalType: "Browser",
            LegacyScreen: "brwAutorizaGasto.aspx",
            StoredProcedure: "usp_Treasury_ExpenseAuthorization_List",
            StandardStoredProcedure: "usp_Treasury_ExpenseAuthorization_List",
            LegacyStoredProcedure: "stp_Gastos_Autorizacion_List_v2",
            ModernEntity: "TravelExpenses"));

        registry.Register(new CanonicalScreenDefinition(
            Key: "monitor-liquidaciones-viaje",
            StandardName: "Treasury.TripsettlementBrowser",
            Domain: "Treasury",
            FunctionalType: "Browser",
            LegacyScreen: "brwLiquidacion.aspx",
            StoredProcedure: "usp_Treasury_Tripsettlement_List",
            StandardStoredProcedure: "usp_Treasury_Tripsettlement_List",
            LegacyStoredProcedure: "stp_Liquidacion_Browser_v1",
            ModernEntity: "TripSettlements"));

        registry.Register(new CanonicalScreenDefinition(
            Key: "cuentas-contables",
            StandardName: "Treasury.AccountLookup",
            Domain: "Treasury",
            FunctionalType: "Lookup",
            LegacyScreen: "PickCuentasContables.aspx",
            StoredProcedure: "usp_Treasury_Account_Pick",
            StandardStoredProcedure: "usp_Treasury_Account_Pick",
            LegacyStoredProcedure: "stp_CuentasContables_List_2",
            ModernEntity: "AccountingAccounts"));

        // Commercial Core Screens
        registry.Register(new CanonicalScreenDefinition(
            Key: "customers",
            StandardName: "Commercial.CustomerBrowser",
            Domain: "Commercial",
            FunctionalType: "Browser",
            LegacyScreen: "brwClientes.aspx",
            StoredProcedure: "usp_Commercial_Customer_List",
            StandardStoredProcedure: "usp_Commercial_Customer_List",
            LegacyStoredProcedure: "stp_Clientes_List_v1",
            ModernEntity: "Customers"));

        registry.Register(new CanonicalScreenDefinition(
            Key: "agreements",
            StandardName: "Commercial.CommercialAgreementBrowser",
            Domain: "Commercial",
            FunctionalType: "Browser",
            LegacyScreen: "brwConveniosTarifas.aspx",
            StoredProcedure: "usp_Commercial_CommercialAgreement_List",
            StandardStoredProcedure: "usp_Commercial_CommercialAgreement_List",
            LegacyStoredProcedure: "stp_ConveniosTarifas_List_v1",
            ModernEntity: "CommercialAgreements"));

        // Master Core Screens
        registry.Register(new CanonicalScreenDefinition(
            Key: "companies",
            StandardName: "Master.CompanyBrowser",
            Domain: "Master",
            FunctionalType: "Browser",
            LegacyScreen: "brwEmpresas.aspx",
            StoredProcedure: "usp_Master_Company_List",
            StandardStoredProcedure: "usp_Master_Company_List",
            LegacyStoredProcedure: "stp_Empresas_List_v1",
            ModernEntity: "Companies"));

        registry.Register(new CanonicalScreenDefinition(
            Key: "tenant-rules",
            StandardName: "Master.TenantBusinessRuleBrowser",
            Domain: "Master",
            FunctionalType: "Browser",
            LegacyScreen: "brwReglasNegocio.aspx",
            StoredProcedure: "usp_Master_TenantBusinessRule_List",
            StandardStoredProcedure: "usp_Master_TenantBusinessRule_List",
            LegacyStoredProcedure: "stp_ReglasNegocio_List_v1",
            ModernEntity: "TenantBusinessRules"));

        registry.Register(new CanonicalScreenDefinition(
            Key: "users",
            StandardName: "Master.UserBrowser",
            Domain: "Master",
            FunctionalType: "Browser",
            LegacyScreen: "brwUsuarios.aspx",
            StoredProcedure: "usp_Master_User_List",
            StandardStoredProcedure: "usp_Master_User_List",
            LegacyStoredProcedure: "stp_Usuarios_List_v1",
            ModernEntity: "SystemUsers"));

        registry.Register(new CanonicalScreenDefinition(
            Key: "sublineas-negocio",
            StandardName: "Master.BusinessSubLineLookup",
            Domain: "Master",
            FunctionalType: "Lookup",
            LegacyScreen: "PickSubLineaNegocio.aspx",
            StoredProcedure: "usp_Master_BusinessSubLine_Pick",
            StandardStoredProcedure: "usp_Master_BusinessSubLine_Pick",
            LegacyStoredProcedure: "stp_SubLineasNegocio_List_v1",
            ModernEntity: "BusinessSubLines"));

        registry.Register(new CanonicalScreenDefinition(
            Key: "almacenes",
            StandardName: "Master.WarehouseLookup",
            Domain: "Master",
            FunctionalType: "Lookup",
            LegacyScreen: "PickAlmacen.aspx",
            StoredProcedure: "usp_Master_Warehouse_Pick",
            StandardStoredProcedure: "usp_Master_Warehouse_Pick",
            LegacyStoredProcedure: "stp_Almacenes_list",
            ModernEntity: "WarehouseMasters"));
    }
}
