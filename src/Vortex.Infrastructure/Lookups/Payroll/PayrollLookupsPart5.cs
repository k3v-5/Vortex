using System;
using System.Collections.Generic;
using Vortex.Domain.Lookups;

namespace Vortex.Infrastructure.Lookups.Payroll;

public static class PayrollLookupsPart5
{
    public static void Register(LookupRegistrationCallback register)
    {
        register(new LookupDefinition
        {
        Key = "pick-trabajadores-finiquito",
        DisplayName = "Trabajadores Elegibles para Finiquito / Liquidación",
        StoredProcedureName = "stp_TrabajadoresFiniquito_Pick_v1",
        IdColumn = "EmployeeId",
        DescriptionColumn = "EmployeeFullName",
        CodeColumn = "EmployeeCode",
        VisibleColumns = new[] { "EmployeeId", "EmployeeCode", "EmployeeFullName", "DepartmentName", "PositionTitle", "HireDate", "DailySalary" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-baja-trabajador",
        DisplayName = "Solicitudes de Baja de Personal Autorizadas",
        StoredProcedureName = "stp_BajaTrabajador_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "EmployeeFullName",
        CodeColumn = "Folio",
        VisibleColumns = new[] { "Id", "Folio", "EmployeeCode", "EmployeeFullName", "TerminationDate", "TerminationCauseName", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-caja-ahorro-anexar-trabajadores",
        DisplayName = "Trabajadores Candidatos para Afiliación a Caja de Ahorro",
        StoredProcedureName = "stp_CajaAhorroAnexarTrabajadores_Pick_v1",
        IdColumn = "EmployeeId",
        DescriptionColumn = "EmployeeFullName",
        CodeColumn = "EmployeeNumber",
        VisibleColumns = new[] { "EmployeeId", "EmployeeNumber", "EmployeeFullName", "Department", "Position", "MonthlySalary", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-trabajador-caja-ahorro",
        DisplayName = "Trabajadores Afiliados a Caja de Ahorro",
        StoredProcedureName = "stp_TrabajadorCajaAhorro_Pick_v1",
        IdColumn = "EmployeeId",
        DescriptionColumn = "EmployeeFullName",
        CodeColumn = "EmployeeNumber",
        VisibleColumns = new[] { "EmployeeId", "EmployeeNumber", "EmployeeFullName", "AccountNumber", "TotalAccumulatedSavings", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-trabajador-caja-ahorro-prestamo",
        DisplayName = "Préstamos Activos por Trabajador",
        StoredProcedureName = "stp_TrabajadorCajaAhorroPrestamo_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "LoanFolio",
        CodeColumn = "LoanFolio",
        VisibleColumns = new[] { "Id", "LoanFolio", "EmployeeFullName", "PrincipalAmount", "TotalInterestAmount", "TotalAmountPayable", "OutstandingBalance", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-caja-ahorro-periodo-trabajador",
        DisplayName = "Cuentas por Periodo de Caja y Trabajador",
        StoredProcedureName = "stp_CajaAhorroPeriodoTrabajador_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "EmployeeFullName",
        CodeColumn = "CycleCode",
        VisibleColumns = new[] { "Id", "CycleCode", "CycleName", "EmployeeFullName", "ScheduledDeductionAmount", "TotalAccumulatedSavings", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-operador-ecm",
        DisplayName = "Operadores con Incidencias y Descargas ECM",
        StoredProcedureName = "stp_PickOperadorECM_Select_v1",
        IdColumn = "Id",
        DescriptionColumn = "FullName",
        CodeColumn = "EmployeeNumber",
        VisibleColumns = new[] { "Id", "EmployeeNumber", "FullName", "Position", "LicenseNumber", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-trabajador-gastos-comprobar",
        DisplayName = "Operadores y Trabajadores con Saldos de Gastos por Comprobar",
        StoredProcedureName = "stp_TrabajadorGastosComprobar_Pick_v1",
        IdColumn = "EmployeeId",
        DescriptionColumn = "EmployeeName",
        CodeColumn = "EmployeeCode",
        VisibleColumns = new[] { "EmployeeId", "EmployeeCode", "EmployeeName", "DriverClassificationB1", "PendingBalanceAmount" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-op-liquidacion-v2",
        DisplayName = "Operadores Habilitados para Liquidación",
        StoredProcedureName = "stp_OperadoresLiquidacion_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "OperatorName",
        CodeColumn = "OperatorNumber",
        VisibleColumns = new[] { "Id", "OperatorNumber", "OperatorName", "TractorEconomicNumber", "PendingTripsCount", "HasDocumentHold", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-nomina-provisiones",
        DisplayName = "Provisiones de Pasivos Laborales y PTU",
        StoredProcedureName = "stp_NominaProvisiones_Lookup",
        IdColumn = "Id",
        DescriptionColumn = "ProvisionName",
        CodeColumn = "ProvisionCode",
        VisibleColumns = new[] { "Id", "ProvisionCode", "ProvisionName", "Category", "PercentageRate", "PaymentPeriodicity", "IsActive" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-nomina-periodicidad",
        DisplayName = "Periodicidad de Nómina y Pagos Extraordinarios",
        StoredProcedureName = "stp_NominaPeriodicidad_Lookup",
        IdColumn = "Id",
        DescriptionColumn = "PeriodicityName",
        CodeColumn = "PeriodicityCode",
        VisibleColumns = new[] { "Id", "PeriodicityCode", "PeriodicityName", "DaysCount", "IsActive" },
        RequiresCompanyId = false
        });

        register(new LookupDefinition
        {
        Key = "pick-nomina-periodos-empresa",
        DisplayName = "Periodos de Nómina y Ejercicios Fiscales por Empresa",
        StoredProcedureName = "stp_NominaPeriodosEmpresa_Lookup",
        IdColumn = "Id",
        DescriptionColumn = "PeriodName",
        CodeColumn = "PeriodFolio",
        VisibleColumns = new[] { "Id", "PeriodFolio", "PeriodName", "FiscalYear", "StartDate", "EndDate", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-nomina-recibo-ptu",
        DisplayName = "Recibos de PTU y Utilidades por Trabajador",
        StoredProcedureName = "stp_RecibosPTU_Lookup",
        IdColumn = "Id",
        DescriptionColumn = "EmployeeFullName",
        CodeColumn = "FolioNumber",
        VisibleColumns = new[] { "Id", "FolioNumber", "EmployeeNumber", "EmployeeFullName", "GrossPtuPayable", "NetPtuToPay", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-trabajador",
        DisplayName = "Selector de Trabajadores Activos",
        StoredProcedureName = "stp_TrabajadoresActivos_Lookup",
        IdColumn = "Id",
        DescriptionColumn = "FullName",
        CodeColumn = "EmployeeNumber",
        VisibleColumns = new[] { "Id", "EmployeeNumber", "FullName", "Rfc", "Curp", "DepartmentName", "PositionTitle", "WorkerType", "EmploymentStatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-trabajador-master",
        DisplayName = "Selector Maestro de Personal y Operadores",
        StoredProcedureName = "stp_TrabajadoresMaster_Lookup",
        IdColumn = "Id",
        DescriptionColumn = "FullName",
        CodeColumn = "EmployeeNumber",
        VisibleColumns = new[] { "Id", "EmployeeNumber", "FullName", "Rfc", "WorkerType", "DepartmentName", "PositionTitle", "EmploymentStatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-tipo-trabajador",
        DisplayName = "Catálogo de Tipos y Categorías de Trabajador",
        StoredProcedureName = "stp_TipoTrabajador_Lookup",
        IdColumn = "Id",
        DescriptionColumn = "TypeName",
        CodeColumn = "TypeCode",
        VisibleColumns = new[] { "Id", "TypeCode", "TypeName", "RequiresFederalLicense", "IsUnionEligible", "IsActive" },
        RequiresCompanyId = false
        });

        register(new LookupDefinition
        {
        Key = "pick-trabajadores-ejecutivo",
        DisplayName = "Selector de Personal Ejecutivo y Confidencial",
        StoredProcedureName = "stp_TrabajadoresEjecutivo_Lookup",
        IdColumn = "Id",
        DescriptionColumn = "FullName",
        CodeColumn = "EmployeeNumber",
        VisibleColumns = new[] { "Id", "EmployeeNumber", "FullName", "DepartmentName", "PositionTitle", "EmploymentStatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-trabajadores-externos",
        DisplayName = "Selector de Personal Externo y Contratistas",
        StoredProcedureName = "stp_TrabajadoresExternos_Lookup",
        IdColumn = "Id",
        DescriptionColumn = "FullName",
        CodeColumn = "EmployeeNumber",
        VisibleColumns = new[] { "Id", "EmployeeNumber", "FullName", "Rfc", "WorkerType", "EmploymentStatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-trabajadores-incapacidades",
        DisplayName = "Selector de Trabajadores para Incapacidades IMSS",
        StoredProcedureName = "stp_TrabajadoresIncapacidades_Lookup",
        IdColumn = "Id",
        DescriptionColumn = "FullName",
        CodeColumn = "EmployeeNumber",
        VisibleColumns = new[] { "Id", "EmployeeNumber", "FullName", "Rfc", "SocialSecurityNumber", "DepartmentName", "EmploymentStatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-categorias-sueldo-operador",
        DisplayName = "Categorías de Sueldo de Operador",
        StoredProcedureName = "stp_CatalogoCuentaSueldoOperadorConvenios_List_v1",
        IdColumn = "Id",
        DescriptionColumn = "Name",
        CodeColumn = "CategoryCode",
        VisibleColumns = new[] { "Id", "CategoryCode", "Name", "Description", "IsActive" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-tabulador-pago-operador",
        DisplayName = "Tabuladores de Pago de Operador",
        StoredProcedureName = "stp_TabuladorPagoOperador_Lookup",
        IdColumn = "Id",
        DescriptionColumn = "Name",
        CodeColumn = "Code",
        VisibleColumns = new[] { "Id", "Code", "Name", "ScaleType", "EffectiveDate", "IsActive" },
        RequiresCompanyId = true
        });

    }
}
