using System;
using System.Collections.Generic;
using Vortex.Domain.Lookups;

namespace Vortex.Infrastructure.Lookups.Payroll;

public static class PayrollLookupsPart3
{
    public static void Register(LookupRegistrationCallback register)
    {
        register(new LookupDefinition
        {
        Key = "expedientes-seguridad-social",
        DisplayName = "Expedientes de Seguridad Social IMSS",
        StoredProcedureName = "stp_TrabajadorExpedienteIMSS_Select",
        IdColumn = "Id",
        DescriptionColumn = "EmployeeName",
        CodeColumn = "Nss",
        VisibleColumns = new[] { "Id", "EmployeeNumber", "EmployeeName", "Nss", "Curp", "EmployerRegistrationNumber", "DailySalary", "BaseContributionSalarySbc" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "pick-incidencias",
        DisplayName = "Incidencias de Asistencia y Ausentismos de Operadores",
        StoredProcedureName = "stp_Incidencias_List",
        IdColumn = "Id",
        DescriptionColumn = "Folio",
        CodeColumn = "IncidentTypeCode",
        VisibleColumns = new[] { "Id", "Folio", "EmployeeFullName", "IncidentTypeName", "IncidentDate", "DaysCount", "Status" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-tipo-incidencia",
        DisplayName = "Catálogo Maestro de Tipos de Incidencia",
        StoredProcedureName = "stp_TipoIncidencia_List",
        IdColumn = "Id",
        DescriptionColumn = "Name",
        CodeColumn = "Code",
        VisibleColumns = new[] { "Id", "Code", "Name", "Category", "AffectsPayrollAttendance", "RequiresJustificationFile", "IsActive" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "vacaciones-saldo-trabajadores",
        DisplayName = "Saldos y Días Disponibles de Vacaciones Dignas LFT",
        StoredProcedureName = "stp_VacacionesTrabajador_Select",
        IdColumn = "Id",
        DescriptionColumn = "EmployeeFullName",
        CodeColumn = "EmployeeNumber",
        VisibleColumns = new[] { "Id", "EmployeeNumber", "EmployeeFullName", "JobPosition", "SeniorityYears", "TotalEarnedDays", "DaysTaken", "RemainingDaysBalance" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-anticipos-sueldo",
        DisplayName = "Anticipos de Sueldo y Gastos sin Viaje",
        StoredProcedureName = "stp_AnticipoGastoSinViaje_Select",
        IdColumn = "Id",
        DescriptionColumn = "EmployeeFullName",
        CodeColumn = "Folio",
        VisibleColumns = new[] { "Id", "Folio", "EmployeeFullName", "AdvanceAmount", "AdvanceType", "AdvanceDateUtc", "Status" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-operador-liquidacion",
        DisplayName = "Operadores con Viajes Concluidos para Liquidación",
        StoredProcedureName = "stp_PickOpLiquidacion_v3",
        IdColumn = "Id",
        DescriptionColumn = "FullName",
        CodeColumn = "EmployeeCode",
        VisibleColumns = new[] { "Id", "EmployeeCode", "FullName", "Rfc", "UnitCode", "CompletedTripsCount", "PendingFreightBalance" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-deducciones-patio-liquidacion",
        DisplayName = "Deducciones y Cargos de Patio Atribuibles",
        StoredProcedureName = "stp_PickDeduccionesPatioLiquidacion_v2",
        IdColumn = "Id",
        DescriptionColumn = "Description",
        CodeColumn = "IncidentFolio",
        VisibleColumns = new[] { "Id", "IncidentFolio", "UnitCode", "Description", "Amount", "ReportedAtUtc", "Status" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-operadores-asignar-propietario",
        DisplayName = "Operadores Asignables a Transportistas Terceros",
        StoredProcedureName = "stp_Operadores_AsignarPropietario_List",
        IdColumn = "idOperador",
        DescriptionColumn = "NombreOperador",
        CodeColumn = "Licencia",
        VisibleColumns = new[] { "idOperador", "NombreOperador", "RFC", "Licencia", "VigenciaLicencia", "Estatus" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-periodos-nomina",
        DisplayName = "Calendario Oficial de Periodos de Nómina",
        StoredProcedureName = "stp_Nomina_PeriodosEmpresa_List_v4",
        IdColumn = "idPeriodo",
        DescriptionColumn = "PeriodoCodigo",
        CodeColumn = "NumeroPeriodo",
        VisibleColumns = new[] { "idPeriodo", "PeriodoCodigo", "Ejercicio", "NumeroPeriodo", "TipoPeriodo", "FechaInicio", "FechaFin", "FechaPago", "Estatus" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-recibos-nomina",
        DisplayName = "Recibos de Nómina por Colaborador y Periodo",
        StoredProcedureName = "stp_Nomina_Recibos_List_v4",
        IdColumn = "idRecibo",
        DescriptionColumn = "NombreColaborador",
        CodeColumn = "FolioRecibo",
        VisibleColumns = new[] { "idRecibo", "FolioRecibo", "NumeroEmpleado", "NombreColaborador", "RFC", "NetoAPagar", "Estatus", "UUID" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["idPeriodo"] = 0 }
        });

        register(new LookupDefinition
        {
        Key = "pick-percepciones-globales",
        DisplayName = "Catálogo Maestro de Percepciones SAT",
        StoredProcedureName = "stp_Nomina_PercepcionGlobal_Select_v4",
        IdColumn = "idPercepcion",
        DescriptionColumn = "DescripcionPercepcion",
        CodeColumn = "CodigoPercepcion",
        VisibleColumns = new[] { "idPercepcion", "CodigoPercepcion", "ClaveSat", "DescripcionPercepcion", "EsGravable", "TopeUMA", "Estatus" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-deducciones-globales",
        DisplayName = "Catálogo Maestro de Deducciones SAT",
        StoredProcedureName = "stp_Nomina_DeduccionGlobal_Select_v4",
        IdColumn = "idDeduccion",
        DescriptionColumn = "DescripcionDeduccion",
        CodeColumn = "CodigoDeduccion",
        VisibleColumns = new[] { "idDeduccion", "CodigoDeduccion", "ClaveSat", "DescripcionDeduccion", "EsFiscal", "Estatus" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-conceptos-individuales-nomina",
        DisplayName = "Bonos, Descuentos e Incidencias Individuales de Nómina",
        StoredProcedureName = "stp_Nomina_BonosDescuentoIndividual_List_v2",
        IdColumn = "idIncidencia",
        DescriptionColumn = "NombreEmpleado",
        CodeColumn = "CodigoConcepto",
        VisibleColumns = new[] { "idIncidencia", "NumeroEmpleado", "NombreEmpleado", "TipoConcepto", "Importe", "Estatus" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["idPeriodo"] = 0 }
        });

        register(new LookupDefinition
        {
        Key = "pick-provisiones-nomina",
        DisplayName = "Provisiones Contables de Pasivos Laborales",
        StoredProcedureName = "stp_NominaReporteProvisiones_List_v3",
        IdColumn = "idProvision",
        DescriptionColumn = "ConceptoProvision",
        CodeColumn = "CuentaContable",
        VisibleColumns = new[] { "idProvision", "ConceptoProvision", "CuentaContable", "ImporteProvisionado", "Ejercicio", "Mes" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["ejercicio"] = 2026 }
        });

        register(new LookupDefinition
        {
        Key = "pick-trabajadores-viaticos",
        DisplayName = "Operadores y Choferes Comisionados a Viaje",
        StoredProcedureName = "stp_TrabajadoresViaticos_Pick",
        IdColumn = "idTrabajador",
        DescriptionColumn = "NombreCompleto",
        CodeColumn = "NoEmpleado",
        VisibleColumns = new[] { "idTrabajador", "NoEmpleado", "NombreCompleto", "Puesto", "Licencia" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-incidencias-seguimiento",
        DisplayName = "Registro de Incidentes y Eventos en Ruta",
        StoredProcedureName = "stp_IncidenciasSeguimiento_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "Description",
        CodeColumn = "IncidentType",
        VisibleColumns = new[] { "Id", "IncidentType", "Severity", "Description", "LocationName", "IsResolved" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "posiciones-madrina-lookup",
        DisplayName = "Posiciones de Estiba en Madrina (1 a 10)",
        StoredProcedureName = "stp_posiciones_madrinasoperador_V2_Pick_v1",
        IdColumn = "PositionNumber",
        DescriptionColumn = "Description",
        CodeColumn = "PositionNumber",
        VisibleColumns = new[] { "PositionNumber", "DeckLevel", "Description", "MaxPayloadWeightKg" },
        RequiresCompanyId = false,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "incidencias-operador-lookup",
        DisplayName = "Incidencias Operativas y Permisos de Operadores",
        StoredProcedureName = "stp_IncidenciasOperador_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "Reason",
        CodeColumn = "IncidentFolio",
        VisibleColumns = new[] { "IncidentFolio", "DriverName", "AbsenceTypeName", "StartDateUtc", "EndDateUtc", "TotalDaysCount", "Status" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "incidencias-tipo-ausencia-lookup",
        DisplayName = "Catálogo de Tipos de Ausencia Operativa",
        StoredProcedureName = "stp_IncidenciasTipoAusencia_Pick_v1",
        IdColumn = "TypeCode",
        DescriptionColumn = "TypeName",
        CodeColumn = "TypeCode",
        VisibleColumns = new[] { "TypeCode", "TypeName", "RequiresPreNotice", "MinAdvanceHours", "RequiresMedicalEvidence" },
        RequiresCompanyId = false,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

    }
}
