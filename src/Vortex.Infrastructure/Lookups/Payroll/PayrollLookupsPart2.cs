using System;
using System.Collections.Generic;
using Vortex.Domain.Lookups;

namespace Vortex.Infrastructure.Lookups.Payroll;

public static class PayrollLookupsPart2
{
    public static void Register(LookupRegistrationCallback register)
    {
        register(new LookupDefinition
        {
        Key = "incidencias-operativas-activas",
        DisplayName = "Incidencias Operativas en Ruta",
        StoredProcedureName = "stp_IncidenciasOperaciones_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "Description",
        CodeColumn = "Folio",
        VisibleColumns = new[] { "Id", "Folio", "IncidentTypeName", "SeverityLevel", "Status", "EstimatedDelayMinutes", "EstimatedCost" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "acuerdos-sla-clientes",
        DisplayName = "Acuerdos de Servicio y Penalización SLA por Cliente",
        StoredProcedureName = "stp_AcuerdosIncidencias_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "AgreementFolio",
        CodeColumn = "AgreementFolio",
        VisibleColumns = new[] { "Id", "AgreementFolio", "CustomerId", "CustomerName", "GracePeriodMinutes", "PenaltyPerHour", "MaximumPenaltyCap", "IsActive" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "tipos-incidencias-operativas",
        DisplayName = "Catálogo Maestro de Tipos de Incidencia en Ruta",
        StoredProcedureName = "stp_TiposIncidencias_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "TypeName",
        CodeColumn = "TypeCode",
        VisibleColumns = new[] { "Id", "TypeCode", "TypeName", "Category", "DefaultSeverity", "RequiresCustomerNotification", "StandardDelayEstimateMinutes" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "notificaciones-incidencias-clientes",
        DisplayName = "Minutas de Notificación de Incidencia a Clientes",
        StoredProcedureName = "stp_ReportarIncidenciasCliente_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "NotificationSummary",
        CodeColumn = "Folio",
        VisibleColumns = new[] { "Id", "Folio", "CustomerName", "CustomerContactName", "NotificationChannel", "AcknowledgedByCustomer", "CustomerAcceptedException" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "cuentas-caja-ahorro-trabajadores",
        DisplayName = "Cuentas de Ahorro de Trabajadores",
        StoredProcedureName = "stp_CajaAhorroTrabajadores_SelectPick",
        IdColumn = "Id",
        DescriptionColumn = "EmployeeFullName",
        CodeColumn = "AccountNumber",
        VisibleColumns = new[] { "Id", "AccountNumber", "EmployeeFullName", "EmployeeRfc", "ScheduledDeductionAmount", "TotalAccumulatedSavings", "Status" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "beneficiarios-caja-ahorro",
        DisplayName = "Beneficiarios de Caja de Ahorro",
        StoredProcedureName = "stp_CajaAhorroTrabajador_Beneficiarios_SelectPick",
        IdColumn = "Id",
        DescriptionColumn = "FullName",
        CodeColumn = "Relationship",
        VisibleColumns = new[] { "Id", "FullName", "Relationship", "Age", "AllocationPercentage", "ContactPhone" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "saldos-vacaciones-empleados",
        DisplayName = "Saldos de Vacaciones Dignas por Empleado",
        StoredProcedureName = "stp_VacacionesTrabajador_Select",
        IdColumn = "Id",
        DescriptionColumn = "EmployeeFullName",
        CodeColumn = "EmployeeNumber",
        VisibleColumns = new[] { "Id", "EmployeeNumber", "EmployeeFullName", "JobPosition", "SeniorityYears", "EntitledVacationDays", "DaysPendingEnjoyment" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "solicitudes-vacaciones-pendientes",
        DisplayName = "Solicitudes de Vacaciones en Proceso",
        StoredProcedureName = "stp_Incidencias_Vacaciones_Select",
        IdColumn = "Id",
        DescriptionColumn = "EmployeeFullName",
        CodeColumn = "RequestFolio",
        VisibleColumns = new[] { "Id", "RequestFolio", "EmployeeFullName", "StartDateUtc", "EndDateUtc", "DaysRequested", "Status" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "catalogo-tipos-incidencias",
        DisplayName = "Catálogo de Incidencias Laborales y Ausencias",
        StoredProcedureName = "stp_TipoDeIncidencias_Select",
        IdColumn = "Id",
        DescriptionColumn = "ReasonOrCause",
        CodeColumn = "IncidentFolio",
        VisibleColumns = new[] { "Id", "IncidentFolio", "EmployeeFullName", "IncidentType", "IncidentDateUtc", "ReasonOrCause", "Status" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "finiquitos-empleados-activos",
        DisplayName = "Colaboradores en Proceso de Baja o Separación Laboral",
        StoredProcedureName = "stp_Trabajadores_Finiquito_Select",
        IdColumn = "Id",
        DescriptionColumn = "EmployeeFullName",
        CodeColumn = "EmployeeNumber",
        VisibleColumns = new[] { "Id", "EmployeeNumber", "EmployeeFullName", "Department", "JobPosition", "HireDateUtc", "TerminationDateUtc" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "conceptos-percepcion-finiquito",
        DisplayName = "Conceptos de Percepción e Indemnización LFT",
        StoredProcedureName = "stp_FiniquitoConceptosPercepcion_List",
        IdColumn = "PerceptionConceptCode",
        DescriptionColumn = "ConceptDescription",
        CodeColumn = "SatPerceptionCode",
        VisibleColumns = new[] { "PerceptionConceptCode", "ConceptDescription", "SatPerceptionCode" },
        RequiresCompanyId = false,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "conceptos-deduccion-finiquito",
        DisplayName = "Conceptos de Deducción de Finiquito y Préstamos",
        StoredProcedureName = "stp_FiniquitoConceptosDeduccion_List",
        IdColumn = "DeductionConceptCode",
        DescriptionColumn = "ConceptDescription",
        CodeColumn = "SatDeductionCode",
        VisibleColumns = new[] { "DeductionConceptCode", "ConceptDescription", "SatDeductionCode" },
        RequiresCompanyId = false,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "empleados-tallas-uniformes",
        DisplayName = "Colaboradores y Matriz Antropométrica de Tallas",
        StoredProcedureName = "stp_EmpleadosTallas_Pick",
        IdColumn = "Id",
        DescriptionColumn = "EmployeeName",
        CodeColumn = "EmployeeNumber",
        VisibleColumns = new[] { "Id", "EmployeeNumber", "EmployeeName", "Department", "ShirtSize", "PantsSize", "ShoeSize", "ReflectiveVestSize" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "certificaciones-dc3-operadores",
        DisplayName = "Constancias de Competencias Laborales DC-3 STPS",
        StoredProcedureName = "stp_Cursos_Asistentes_Select",
        IdColumn = "Id",
        DescriptionColumn = "EmployeeName",
        CodeColumn = "CertificateFolio",
        VisibleColumns = new[] { "Id", "CertificateFolio", "EmployeeNumber", "EmployeeName", "FinalGrade", "Result", "IssueDateUtc", "ExpiryDateUtc", "IsCtpatEndorsed" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "trabajadores-afiliacion-imss",
        DisplayName = "Trabajadores y Operadores para Afiliación IMSS",
        StoredProcedureName = "stp_TrabajadoresPendientesAltaIMSS_List",
        IdColumn = "Id",
        DescriptionColumn = "EmployeeName",
        CodeColumn = "EmployeeNumber",
        VisibleColumns = new[] { "Id", "EmployeeNumber", "EmployeeName", "Curp", "Nss", "EmployerRegistrationNumber", "BaseContributionSalarySbc", "Status" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "movimientos-afiliatorios-sua",
        DisplayName = "Movimientos Afiliatorios IMSS / SUA / IDSE",
        StoredProcedureName = "stp_TrabajadoresMovimientosIMSS_Insert",
        IdColumn = "Id",
        DescriptionColumn = "MovementFolio",
        CodeColumn = "MovementType",
        VisibleColumns = new[] { "Id", "MovementFolio", "EmployeeNumber", "EmployeeName", "Nss", "MovementType", "MovementDateUtc", "TransmissionStatus" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

    }
}
