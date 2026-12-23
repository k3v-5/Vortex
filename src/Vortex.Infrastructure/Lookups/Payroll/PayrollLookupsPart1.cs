using System;
using System.Collections.Generic;
using Vortex.Domain.Lookups;

namespace Vortex.Infrastructure.Lookups.Payroll;

public static class PayrollLookupsPart1
{
    public static void Register(LookupRegistrationCallback register)
    {
        register(new LookupDefinition
        {
        Key = "conceptos-sat",
        DisplayName = "Conceptos de Deducción SAT",
        StoredProcedureName = "stp_Nomina_ConceptoDeduccion_List",
        IdColumn = "ID",
        DescriptionColumn = "DESCRIPCION_SAT",
        CodeColumn = "CODIGOSAT",
        VisibleColumns = new[] { "CODIGOSAT", "DESCRIPCION_SAT", "CONCEPTO" },
        RequiresCompanyId = false
        });

        register(new LookupDefinition
        {
        Key = "operadores",
        DisplayName = "Operadores / Choferes",
        StoredProcedureName = "stp_Trabajadores_Operadores_List_v2",
        IdColumn = "idTrabajador",
        DescriptionColumn = "NombreCompleto",
        CodeColumn = "NumeroEmpleado",
        VisibleColumns = new[] { "idTrabajador", "NumeroEmpleado", "NombreCompleto", "Licencia" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "empleados-activos",
        DisplayName = "Personal y Empleados de la Empresa",
        StoredProcedureName = "stp_e_Trabajadores_List",
        IdColumn = "idTrabajador",
        DescriptionColumn = "NombreCompleto",
        CodeColumn = "NoNomina",
        VisibleColumns = new[] { "idTrabajador", "NoNomina", "NombreCompleto", "Puesto", "Departamento", "Estatus" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "puestos",
        DisplayName = "Puestos de Trabajo",
        StoredProcedureName = "stp_Puestos_List",
        IdColumn = "idPuesto",
        DescriptionColumn = "NombrePuesto",
        CodeColumn = "idPuesto",
        VisibleColumns = new[] { "idPuesto", "NombrePuesto", "Nivel" },
        RequiresCompanyId = false,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "tipos-incidencia",
        DisplayName = "Catálogo de Incidencias Laborales",
        StoredProcedureName = "stp_Incidencias_List",
        IdColumn = "idIncidencia",
        DescriptionColumn = "Descripcion",
        CodeColumn = "Codigo",
        VisibleColumns = new[] { "idIncidencia", "Codigo", "Descripcion", "AfectaSueldo" },
        RequiresCompanyId = false,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "siniestros-aseguradora-activos",
        DisplayName = "Expedientes de Siniestros y Accidentes Viales",
        StoredProcedureName = "stp_Incidencias_ReporteSelect_AvisoPrevio",
        IdColumn = "id",
        DescriptionColumn = "Folio",
        CodeColumn = "NoSiniestro",
        VisibleColumns = new[] { "id", "Folio", "NoSiniestro", "Aseguradora", "Tracto", "Operador", "TipoSiniestro", "Estatus" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "periodos-nomina-activos",
        DisplayName = "Periodos de Nómina Activos",
        StoredProcedureName = "stp_PeriodosNomina_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "Code",
        CodeColumn = "PeriodType",
        VisibleColumns = new[] { "Id", "Code", "PeriodType", "FiscalYear", "PeriodNumber", "StartDate", "EndDate", "Status" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "conceptos-nomina-sat",
        DisplayName = "Catálogo de Conceptos de Nómina SAT (Percepciones y Deducciones)",
        StoredProcedureName = "stp_ConceptosNominaSAT_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "Description",
        CodeColumn = "SatCode",
        VisibleColumns = new[] { "Id", "SatCode", "ConceptCode", "ItemType", "Description" },
        RequiresCompanyId = false,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "prestamos-empleados-activos",
        DisplayName = "Préstamos y Amortizaciones de Empleados Vigentes",
        StoredProcedureName = "stp_PrestamosEmpleados_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "EmployeeName",
        CodeColumn = "Folio",
        VisibleColumns = new[] { "Id", "Folio", "EmployeeNumber", "EmployeeName", "LoanType", "RemainingBalance", "InstallmentAmount", "Status" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "operadores-patio-hostler",
        DisplayName = "Operadores de Maniobras de Patio (Hostler / Shunter)",
        StoredProcedureName = "stp_OperadoresPatio_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "NombreCompleto",
        CodeColumn = "NoNomina",
        VisibleColumns = new[] { "Id", "NoNomina", "NombreCompleto", "Turno", "Estatus" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "anticipos-viaje-operador",
        DisplayName = "Catálogo de Anticipos de Viaje a Operadores",
        StoredProcedureName = "stp_AnticiposViaje_Pick_v1",
        IdColumn = "AdvanceFolio",
        DescriptionColumn = "OperatorName",
        CodeColumn = "UnitEconomicNumber",
        VisibleColumns = new[] { "AdvanceFolio", "OperatorName", "UnitEconomicNumber", "RouteName", "TotalAuthorizedAmount", "Currency", "Status" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "operadores-liquidables",
        DisplayName = "Operadores con Viajes Concluidos por Liquidar",
        StoredProcedureName = "stp_OperadoresLiquidacion_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "FullName",
        CodeColumn = "EmployeeNumber",
        VisibleColumns = new[] { "Id", "EmployeeNumber", "FullName", "Rfc", "SettlementType", "BaseSalary" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "conceptos-percepcion-destajo",
        DisplayName = "Catálogo de Percepciones a Destajo (Comisiones, Km, Bonos)",
        StoredProcedureName = "stp_ConceptosPercepcion_Pick_v1",
        IdColumn = "PerceptionType",
        DescriptionColumn = "Description",
        CodeColumn = "SatPerceptionCode",
        VisibleColumns = new[] { "PerceptionType", "Description", "SatPerceptionCode", "DefaultRate", "IsFiscalExempt" },
        RequiresCompanyId = false,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "conceptos-deduccion-operador",
        DisplayName = "Catálogo de Deducciones de Liquidación (Anticipos, Diésel, Faltantes)",
        StoredProcedureName = "stp_ConceptosDeduccion_Pick_v1",
        IdColumn = "DeductionType",
        DescriptionColumn = "Description",
        CodeColumn = "SatDeductionCode",
        VisibleColumns = new[] { "DeductionType", "Description", "SatDeductionCode", "IsFiscalDeduction" },
        RequiresCompanyId = false,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "expedientes-medicos-operadores",
        DisplayName = "Expedientes Médicos y Dictámenes Psicofísicos",
        StoredProcedureName = "stp_HistorialMedico_PickSelect",
        IdColumn = "Id",
        DescriptionColumn = "EmployeeFullName",
        CodeColumn = "ExamFolio",
        VisibleColumns = new[] { "Id", "ExamFolio", "EmployeeFullName", "EmployeeRfc", "ExamType", "ExamDateUtc", "ExpirationDateUtc", "MedicalFitnessResult" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "incapacidades-medicas-imss",
        DisplayName = "Incapacidades Laborales y Accidentes IMSS",
        StoredProcedureName = "stp_TrabajadorIncapacidades_Select_v2",
        IdColumn = "Id",
        DescriptionColumn = "MedicalDiagnosisCie10",
        CodeColumn = "ImssFolio",
        VisibleColumns = new[] { "Id", "ImssFolio", "EmployeeFullName", "DisabilityType", "StartDate", "EndDate", "AuthorizedDays", "Status" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

    }
}
