using System;
using System.Collections.Generic;
using Vortex.Domain.Lookups;

namespace Vortex.Infrastructure.Lookups.Payroll;

public static class PayrollLookupsPart8
{
    public static void Register(LookupRegistrationCallback register)
    {
        register(new LookupDefinition
        {
        Key = "pick-confronta-discrepancies",
        DisplayName = "Inconsistencias y Discrepancias de Confronta",
        StoredProcedureName = "stp_ImssConfrontaDiscrepancies_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "EmployeeFullName",
        CodeColumn = "DiscrepancyFolio",
        VisibleColumns = new[] { "Id", "DiscrepancyFolio", "EmployeeNumber", "SocialSecurityNumber", "DiscrepancyType", "VarianceAmount", "Severity", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-imss-cedulas",
        DisplayName = "Cédulas de Determinación de Cuotas IMSS",
        StoredProcedureName = "stp_ImssDeterminationCedulas_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "CedulaFolio",
        CodeColumn = "CedulaFolio",
        VisibleColumns = new[] { "Id", "CedulaFolio", "FiscalYear", "FiscalBimester", "EmployerRegistrationNumber", "ActiveWorkersCount", "TotalAmountPayableMxn", "PaymentStatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-puestos",
        DisplayName = "Catálogo Maestro de Puestos",
        StoredProcedureName = "stp_Puestos_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "Title",
        CodeColumn = "Code",
        VisibleColumns = new[] { "Id", "Code", "Title", "DepartmentId", "WorkerCategory", "RiskLevel", "MinSalaryMxn", "MaxSalaryMxn" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-tipo-trabajador",
        DisplayName = "Tipos y Categorías de Trabajador",
        StoredProcedureName = "stp_TipoTrabajador_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "WorkerCategory",
        CodeColumn = "RiskLevel",
        VisibleColumns = new[] { "Id", "Title", "WorkerCategory", "RiskLevel" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-trabajadores-requisicion",
        DisplayName = "Candidatos y Personal para Requisición",
        StoredProcedureName = "stp_TrabajadoresRequisicion_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "CandidateName",
        CodeColumn = "CandidateName",
        VisibleColumns = new[] { "Id", "CandidateName", "RequisitionId", "VerificationStatus", "DocumentExpiryDateUtc" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-trabajador-gastos",
        DisplayName = "Personal Receptor de Gastos Extraordinarios",
        StoredProcedureName = "stp_SelectTrabajadoresPick",
        IdColumn = "idTrabajador",
        DescriptionColumn = "NombreCompleto",
        CodeColumn = "idTrabajador",
        VisibleColumns = new[] { "idTrabajador", "NombreCompleto", "Puesto", "RFC", "Estatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-impuestos-sat",
        DisplayName = "Catálogo SAT de Impuestos y Tasas CFDI 4.0",
        StoredProcedureName = "stp_ImpuestosSat_Pick",
        IdColumn = "Id",
        DescriptionColumn = "Description",
        CodeColumn = "TaxCode",
        VisibleColumns = new[] { "Id", "TaxCode", "Description", "Rate", "TaxType" },
        RequiresCompanyId = false
        });

        register(new LookupDefinition
        {
        Key = "pick-periodo-nomina-escuelita",
        DisplayName = "Periodos de Nómina Escuelita de Operadores",
        StoredProcedureName = "stp_ReportePeriodoNominaEscuelita_Select",
        IdColumn = "Id",
        DescriptionColumn = "TrainingProgramType",
        CodeColumn = "PeriodCode",
        VisibleColumns = new[] { "Id", "PeriodCode", "TrainingProgramType", "EnrolledTraineesCount", "TotalDisbursedPayrollMxn", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-periodo-nomina-amarradores",
        DisplayName = "Periodos de Nómina Amarradores de Plataforma",
        StoredProcedureName = "stp_ReportePeriodoNominaAmarradores_Select",
        IdColumn = "Id",
        DescriptionColumn = "TrainingProgramType",
        CodeColumn = "PeriodCode",
        VisibleColumns = new[] { "Id", "PeriodCode", "TrainingProgramType", "EnrolledTraineesCount", "TotalDisbursedPayrollMxn", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-incidencias-cliente",
        DisplayName = "Incidencias y Reclamaciones de Clientes",
        StoredProcedureName = "stp_ReportarIncidenciasCliente_Select",
        IdColumn = "Id",
        DescriptionColumn = "ClientName",
        CodeColumn = "IncidentFolio",
        VisibleColumns = new[] { "Id", "IncidentFolio", "ClientName", "SeverityLevel", "Description", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-reportar-incidencias",
        DisplayName = "Reporte General de Incidencias Operativas",
        StoredProcedureName = "stp_ReportarIncidencias_Select",
        IdColumn = "Id",
        DescriptionColumn = "Description",
        CodeColumn = "IncidentFolio",
        VisibleColumns = new[] { "Id", "IncidentFolio", "IncidentType", "OperatorName", "TractorEconomicNumber", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-caja-ahorro-periodo",
        DisplayName = "Periodos de Caja de Ahorro para Afiliación",
        StoredProcedureName = "stp_AnexarTrabajadorCajaAorroPeriodo_Select",
        IdColumn = "Id",
        DescriptionColumn = "PeriodName",
        CodeColumn = "PeriodYear",
        VisibleColumns = new[] { "Id", "PeriodYear", "PeriodName", "StartDateUtc", "EndDateUtc", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-caja-ahorro-trabajador",
        DisplayName = "Trabajadores Afiliados a Caja de Ahorro",
        StoredProcedureName = "stp_AnexarTrabajadorCajaAorro_Trabajador_Select",
        IdColumn = "Id",
        DescriptionColumn = "EmployeeFullName",
        CodeColumn = "EmployeeTaxIdRfc",
        VisibleColumns = new[] { "Id", "EmployeeFullName", "EmployeeTaxIdRfc", "BiweeklyContributionAmountMxn", "Status" },
        RequiresCompanyId = true
        });

    }
}
