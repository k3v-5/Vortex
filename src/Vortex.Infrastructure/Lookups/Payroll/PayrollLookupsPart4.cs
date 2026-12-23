using System;
using System.Collections.Generic;
using Vortex.Domain.Lookups;

namespace Vortex.Infrastructure.Lookups.Payroll;

public static class PayrollLookupsPart4
{
    public static void Register(LookupRegistrationCallback register)
    {
        register(new LookupDefinition
        {
        Key = "tipos-de-incidencias-lookup",
        DisplayName = "Tipos de Incidencias Operativas de Tráfico",
        StoredProcedureName = "stp_TiposDeIncidencias_Pick_v1",
        IdColumn = "IncidentCode",
        DescriptionColumn = "Description",
        CodeColumn = "IncidentCode",
        VisibleColumns = new[] { "IncidentCode", "Description", "SeverityLevel", "AffectsAvailability" },
        RequiresCompanyId = false,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "incidencias-aviso-previo-lookup",
        DisplayName = "Reporte de Incidencias con Aviso Previo Registrado",
        StoredProcedureName = "stp_ReportarIncidenciasAvisoPrevio_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "DriverName",
        CodeColumn = "IncidentFolio",
        VisibleColumns = new[] { "IncidentFolio", "DriverName", "AbsenceTypeName", "NoticeDateUtc", "StartDateUtc", "NoticeAdvanceHours", "Status" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "correos-autoriza-incidencias-lookup",
        DisplayName = "Usuarios y Correos que Autorizan Incidencias de Operadores",
        StoredProcedureName = "stp_CorreosAutorizaIncidencias_Pick_v1",
        IdColumn = "UserId",
        DescriptionColumn = "FullName",
        CodeColumn = "Email",
        VisibleColumns = new[] { "UserId", "FullName", "Email", "Department", "Role" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "clasificacion-operador-lookup",
        DisplayName = "Catálogo de Clasificación Operativa de Conductores",
        StoredProcedureName = "stp_ClasificacionOperador_Pick_v1",
        IdColumn = "CategoryCode",
        DescriptionColumn = "CategoryName",
        CodeColumn = "CategoryCode",
        VisibleColumns = new[] { "CategoryCode", "CategoryName", "ExperienceLevel", "EligibleForTeamDriving", "EligibleForInternational" },
        RequiresCompanyId = false,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "operadores-team-lookup",
        DisplayName = "Operadores Disponibles para Conducción en Pareja (Team Driving)",
        StoredProcedureName = "stp_OperadorTeam_Pick_v1",
        IdColumn = "DriverId",
        DescriptionColumn = "DriverName",
        CodeColumn = "DriverEmployeeNumber",
        VisibleColumns = new[] { "DriverEmployeeNumber", "DriverName", "LicenseType", "YearsExperience", "IsAvailableNow" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-trabajador-deposito-reembolso",
        DisplayName = "Trabajadores y Operadores con Reembolsos",
        StoredProcedureName = "stp_DepositosReembolsos_Pick_Select_v1",
        IdColumn = "idTrabajador",
        DescriptionColumn = "NombreCompleto",
        CodeColumn = "NumEmpleado",
        VisibleColumns = new[] { "idTrabajador", "NumEmpleado", "NombreCompleto", "RFC", "Puesto", "Banco", "Cuenta" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-nomina-provisiones",
        DisplayName = "Reglas y Cuentas de Provisiones de Pasivos Laborales",
        StoredProcedureName = "stp_NominaProvisiones_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "Name",
        CodeColumn = "ProvisionCode",
        VisibleColumns = new[] { "Id", "ProvisionCode", "Name", "MonthlyAccrualPercentage", "AccountingAccountCode", "LiabilityAccountCode", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-nomina-bonos-descuento-individual",
        DisplayName = "Bonos y Descuentos Individuales de Nómina",
        StoredProcedureName = "stp_NominaBonosDescuentoIndividual_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "ConceptName",
        CodeColumn = "ConceptCode",
        VisibleColumns = new[] { "Id", "ConceptCode", "ConceptName", "Type", "Amount", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-nomina-periodicidad",
        DisplayName = "Periodicidad y Frecuencias de Nómina",
        StoredProcedureName = "stp_NominaPeriodicidad_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "Description",
        CodeColumn = "Code",
        VisibleColumns = new[] { "Id", "Code", "Description", "DaysCount", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-nomina-impuesto-estatal",
        DisplayName = "Tasas de Impuesto Sobre Nómina Estatal (ISN)",
        StoredProcedureName = "stp_NominaImpuestoEstatal_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "StateName",
        CodeColumn = "StateCode",
        VisibleColumns = new[] { "Id", "StateCode", "StateName", "TaxRatePercentage", "MonthlyTaxPayable", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-nomina-tipo-periodo",
        DisplayName = "Tipos de Periodicidad Fiscal y Frecuencias",
        StoredProcedureName = "stp_NominaTipoPeriodo_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "Description",
        CodeColumn = "PeriodicityCode",
        VisibleColumns = new[] { "Id", "PeriodicityCode", "Description", "StandardDays", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-nomina-periodos-empresa",
        DisplayName = "Calendarios y Periodos de Nómina Empresa",
        StoredProcedureName = "stp_NominaPeriodosEmpresa_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "PeriodDescription",
        CodeColumn = "PeriodNumber",
        VisibleColumns = new[] { "Id", "PeriodNumber", "PeriodDescription", "StartDate", "EndDate", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-nomina-salario-minimo",
        DisplayName = "Tabulador de Salarios Mínimos y ZLFN",
        StoredProcedureName = "stp_NominaSalarioMinimo_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "ReferenceName",
        CodeColumn = "ReferenceTypeCode",
        VisibleColumns = new[] { "Id", "ReferenceTypeCode", "ReferenceName", "DailyAmount", "MonthlyAmount", "FiscalYear" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-nomina-canacar-sbc",
        DisplayName = "Tarifas y SBC Convenio IMSS-CANACAR",
        StoredProcedureName = "stp_NominaCanacarSbc_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "OperatorCategoryName",
        CodeColumn = "OperatorCategoryCode",
        VisibleColumns = new[] { "Id", "OperatorCategoryCode", "OperatorCategoryName", "BaseAgreedSbcDaily", "PerKmCompensationRate", "LocalTripFactorBonus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-periodo-nomina-escuelita",
        DisplayName = "Periodos de Nómina Escuela de Operadores (Escuelita)",
        StoredProcedureName = "stp_PeriodoNominaEscuelita_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "PeriodName",
        CodeColumn = "PeriodFolio",
        VisibleColumns = new[] { "Id", "PeriodFolio", "PeriodName", "PeriodNumber", "StartDate", "EndDate", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-periodo-nomina-amarradores",
        DisplayName = "Periodos de Nómina Amarradores y Trincadores de Patio",
        StoredProcedureName = "stp_PeriodoNominaAmarradores_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "PeriodName",
        CodeColumn = "PeriodFolio",
        VisibleColumns = new[] { "Id", "PeriodFolio", "PeriodName", "PeriodNumber", "StartDate", "EndDate", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-nomina-percepcion-empresa",
        DisplayName = "Catálogo de Percepciones y Prestaciones por Empresa",
        StoredProcedureName = "stp_NominaPercepcionEmpresa_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "PackageName",
        CodeColumn = "PackageCode",
        VisibleColumns = new[] { "Id", "PackageCode", "PackageName", "ApplicableCategory", "GroceryVoucherMonthlyAmount", "SavingsFundEmployerMatchPercentage" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-nomina-deduccion-empresa",
        DisplayName = "Catálogo de Deducciones Grupales por Empresa",
        StoredProcedureName = "stp_NominaDeduccionEmpresa_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "DeductionName",
        CodeColumn = "DeductionCode",
        VisibleColumns = new[] { "Id", "DeductionCode", "DeductionName", "TargetGroup", "DeductionType", "AmountOrPercentage", "Frequency" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-nomina-multiples-incidencias",
        DisplayName = "Selector Múltiple de Incidencias de Nómina por Periodo",
        StoredProcedureName = "stp_NominaMultiplesIncidencias_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "IncidentName",
        CodeColumn = "IncidentCode",
        VisibleColumns = new[] { "Id", "IncidentCode", "IncidentName", "Category", "AffectsSalary", "AffectsAguinaldo", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-tipo-incidencia",
        DisplayName = "Catálogo Maestro de Tipos de Incidencia",
        StoredProcedureName = "stp_TipoIncidencia_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "Name",
        CodeColumn = "Code",
        VisibleColumns = new[] { "Id", "Code", "Name", "Category", "AffectsSalary", "AffectsSeventhDay", "RequiresJustificationProof" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-trabajador-deduccion",
        DisplayName = "Deducciones y Retenciones del Trabajador",
        StoredProcedureName = "stp_TrabajadorDeduccion_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "ConceptName",
        CodeColumn = "EmployeeCode",
        VisibleColumns = new[] { "Id", "EmployeeCode", "EmployeeFullName", "ConceptName", "TotalOriginalAmount", "CurrentBalance", "Frequency", "Status" },
        RequiresCompanyId = true
        });

    }
}
