using System;
using System.Collections.Generic;
using Vortex.Domain.Lookups;

namespace Vortex.Infrastructure.Lookups.Payroll;

public static class PayrollLookupsPart7
{
    public static void Register(LookupRegistrationCallback register)
    {
        register(new LookupDefinition
        {
        Key = "pick-trabajador-viaticos",
        DisplayName = "Personal y Operadores con Saldo o Solicitudes de Viáticos",
        StoredProcedureName = "stp_TrabajadoresViaticos_Select",
        IdColumn = "Id",
        DescriptionColumn = "EmployeeFullName",
        CodeColumn = "EmployeeCode",
        VisibleColumns = new[] { "Id", "EmployeeCode", "EmployeeFullName", "Department", "CurrentDisbursedBalance" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-trabajador-gastos",
        DisplayName = "Colaboradores Sujetos a Liquidación de Gastos Operativos",
        StoredProcedureName = "stp_TrabajadoresGastos_Pick",
        IdColumn = "Id",
        DescriptionColumn = "EmployeeFullName",
        CodeColumn = "EmployeeCode",
        VisibleColumns = new[] { "Id", "EmployeeCode", "EmployeeFullName", "JobTitle", "ActiveAdvanceAmount" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-trabajadores-patio",
        DisplayName = "Selector de Operadores de Patio y Maniobristas Hostler",
        StoredProcedureName = "stp_TrabajadoresPatio_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "WorkerName",
        CodeColumn = "EmployeeNumber",
        VisibleColumns = new[] { "Id", "EmployeeNumber", "WorkerName", "Shift", "LicenseNumber", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-trabajador-entrada-a-patios",
        DisplayName = "Selector de Conductor en Registro de Caseta (Gate In)",
        StoredProcedureName = "stp_TrabajadorEntradaAPatios_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "DriverName",
        CodeColumn = "DriverLicense",
        VisibleColumns = new[] { "Id", "DriverLicense", "DriverName", "CarrierName", "TractorUnitNumber" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-trabajadores-finiquito",
        DisplayName = "Selector de Trabajadores en Proceso de Finiquito y Liquidación",
        StoredProcedureName = "stp_TrabajadoresFiniquito_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "EmployeeName",
        CodeColumn = "EmployeeNumber",
        VisibleColumns = new[] { "Id", "EmployeeNumber", "EmployeeName", "Department", "TerminationReason", "TerminationDate", "NetPayableAmount" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-concepto-percepcion-sat",
        DisplayName = "Selector de Conceptos de Percepción SAT Anexo 20",
        StoredProcedureName = "stp_ConceptoPercepcionSAT_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "Description",
        CodeColumn = "SatCode",
        VisibleColumns = new[] { "Id", "SatCode", "Description", "CalculationType", "IsExemptAllowed", "IsActive" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-deducciones-nomina",
        DisplayName = "Selector Universal de Deducciones de Nómina y Judiciales",
        StoredProcedureName = "stp_DeduccionesNomina_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "Description",
        CodeColumn = "DeductionCode",
        VisibleColumns = new[] { "Id", "DeductionCode", "Description", "DeductionType", "PriorityOrder", "IsActive" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-edita-deduccion-programada",
        DisplayName = "Selector de Descuentos Programados y Saldos Activos",
        StoredProcedureName = "stp_EditaMontoDeduccionProgramada_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "EmployeeName",
        CodeColumn = "DeductionCode",
        VisibleColumns = new[] { "Id", "DeductionCode", "EmployeeNumber", "EmployeeName", "TotalDebtAmount", "BalanceRemaining", "ScheduledPeriodAmount" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-nomina-antiguedad",
        DisplayName = "Selector de Tabla de Prestaciones por Antigüedad LFT",
        StoredProcedureName = "stp_NominaTablaAntiguedad_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "SeniorityYears",
        CodeColumn = "IntegrationFactor",
        VisibleColumns = new[] { "Id", "SeniorityYears", "VacationDays", "VacationPremiumPercentage", "BonusDays", "IntegrationFactor" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-nomina-impuesto-estatal",
        DisplayName = "Selector de Entidades Federativas y Tasas de Impuesto Estatal Sobre Nómina (ISN)",
        StoredProcedureName = "stp_Nomina_ImpuestoEstatal_List",
        IdColumn = "Id",
        DescriptionColumn = "StateName",
        CodeColumn = "StateCode",
        VisibleColumns = new[] { "Id", "StateCode", "StateName", "TaxRatePercentage", "TotalEffectiveRate", "LegalTreasuryKey", "IsActive" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-categorias-nomina-trabajadores",
        DisplayName = "Selector de Categorías Salariales y Puestos de Operadores",
        StoredProcedureName = "stp_NominaCategorias_Lista_v2",
        IdColumn = "Id",
        DescriptionColumn = "CategoryName",
        CodeColumn = "CategoryCode",
        VisibleColumns = new[] { "Id", "CategoryCode", "CategoryName", "OperationType", "GuaranteedDailyRate", "RatePerKilometer", "IsActive" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-nomina-bonos-descuento",
        DisplayName = "Selector de Bonos, Compensaciones e Incentivos de Productividad",
        StoredProcedureName = "stp_NominaBonosDescuento_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "Name",
        CodeColumn = "Code",
        VisibleColumns = new[] { "Id", "Code", "Name", "Description", "NumericValue", "IsActive" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-trabajadores-incapacidades",
        DisplayName = "Trabajadores y Operadores para Registro de Incapacidad IMSS",
        StoredProcedureName = "stp_TrabajadoresIncapacidades_Pick_v2",
        IdColumn = "Id",
        DescriptionColumn = "Name",
        CodeColumn = "Code",
        VisibleColumns = new[] { "Id", "Code", "Name", "Description", "NumericValue", "IsActive" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-trabajador-historial-medico",
        DisplayName = "Colaboradores con Expediente Clínico Ocupacional",
        StoredProcedureName = "stp_TrabajadorHistorialMedico_Pick_v2",
        IdColumn = "Id",
        DescriptionColumn = "WorkerFullName",
        CodeColumn = "WorkerEmployeeNumber",
        VisibleColumns = new[] { "Id", "WorkerEmployeeNumber", "WorkerFullName", "WorkerJobRole", "AptitudeStatus", "NextEvaluationDueDate" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-operadores-transporte-carga",
        DisplayName = "Operadores Calificados para Madrinas y Fletes",
        StoredProcedureName = "stp_OperadoresMadrina_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "FullName",
        CodeColumn = "DriverLicenseNumber",
        VisibleColumns = new[] { "Id", "EmployeeNumber", "FullName", "DriverLicenseNumber", "LicenseExpirationDate", "OperationalStatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-presupuestos-anuales",
        DisplayName = "Presupuestos Anuales por Ejercicio Fiscal",
        StoredProcedureName = "stp_PresupuestoAnual_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "AccountDescription",
        CodeColumn = "AccountCode",
        VisibleColumns = new[] { "Id", "FiscalYear", "AccountCode", "AccountDescription", "TotalAnnualBudget", "TotalExecutedAmount", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-deducciones-grupo",
        DisplayName = "Reglas de Deducción Colectiva por Grupo",
        StoredProcedureName = "stp_DeduccionesGrupo_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "DeductionConcept",
        CodeColumn = "DeductionCode",
        VisibleColumns = new[] { "Id", "DeductionCode", "DeductionConcept", "TargetGroupType", "Percentage", "MaximumCapMxn" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-op-deducciones",
        DisplayName = "Catálogo de Deducciones de Nómina de Operadores",
        StoredProcedureName = "stp_DeduccionesOperadores_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "ConceptName",
        CodeColumn = "Code",
        VisibleColumns = new[] { "Id", "Code", "ConceptName", "DefaultPercentage", "DefaultAmountMxn", "SatDeductionCode" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-incidencias-operaciones",
        DisplayName = "Catálogo de Incidencias Operativas de Tráfico",
        StoredProcedureName = "stp_IncidenciasOperaciones_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "Description",
        CodeColumn = "IncidentType",
        VisibleColumns = new[] { "Id", "Folio", "IncidentType", "Severity", "ReportedBy", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-tipos-semanas-nomina",
        DisplayName = "Semanas Fiscales y Calendario de Nómina",
        StoredProcedureName = "stp_SemanasNomina_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "Notes",
        CodeColumn = "WeekNumber",
        VisibleColumns = new[] { "Id", "WeekNumber", "FiscalYear", "PeriodStartDate", "PeriodEndDate", "WeekType" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-confronta-batches",
        DisplayName = "Lotes de Confronta IMSS-SUA",
        StoredProcedureName = "stp_ImssConfrontaBatches_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "BatchFolio",
        CodeColumn = "BatchFolio",
        VisibleColumns = new[] { "Id", "BatchFolio", "FiscalYear", "FiscalMonth", "BatchType", "DiscrepanciesCount", "Status" },
        RequiresCompanyId = true
        });

    }
}
