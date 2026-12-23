using System;
using Vortex.Application.Features.Browsers.DTOs;

namespace Vortex.Infrastructure.Browsers.Workshop;

public static class WorkshopBrowsersPart5
{
    public static void Register(BrowserRegistrationCallback registerBrowser)
    {
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "ordenes-externas-agencias-monitor",
        Title = "Monitor y Control de Órdenes Externas en Agencias y Talleres Terceros",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("ExternalOrderFolio", "Folio Externo", "string", null, true, "center"),
        new BrowserColumnDto("EconomicNumber", "No. Económico", "string", null, true, "center"),
        new BrowserColumnDto("VendorSupplierName", "Agencia / Proveedor", "string", null, true, "left"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center"),
        new BrowserColumnDto("QuotedAmount", "Monto Cotizado", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("AuthorizedAmount", "Monto Autorizado", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("AuthorizationDigitalSealSha256", "Firma Autorización", "string", null, true, "center")
        },
        Filters =
        [
        new BrowserFilterDto("ExternalOrderFolio", "Folio", "text"),
        new BrowserFilterDto("EconomicNumber", "No. Económico", "text"),
        new BrowserFilterDto("VendorSupplierName", "Agencia", "text"),
        new BrowserFilterDto("Status", "Estatus", "text")
        ]
        },
        storedProcedure: "stp_Seguimiento_Mtto_Externo2"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "kiosco-tiempos-mecanicos-log",
        Title = "Kiosco Táctil: Registro de Tiempos y Eficiencia Operativa de Mecánicos",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("MechanicName", "Técnico Mecánico", "string", null, true, "left"),
        new BrowserColumnDto("WorkOrderFolio", "Folio Orden", "string", null, true, "center"),
        new BrowserColumnDto("TaskName", "Tarea Asignada", "string", null, true, "left"),
        new BrowserColumnDto("StandardMinutes", "Tiempo Est. (Min)", "number", null, true, "center"),
        new BrowserColumnDto("ActualMinutes", "Tiempo Real (Min)", "number", null, true, "center"),
        new BrowserColumnDto("EfficiencyPercentage", "Eficiencia (%)", "number", "{0:N2}%", true, "right"),
        new BrowserColumnDto("Status", "Estatus Tarea", "string", null, true, "center")
        },
        Filters =
        [
        new BrowserFilterDto("MechanicName", "Mecánico", "text"),
        new BrowserFilterDto("WorkOrderFolio", "Folio Orden", "text"),
        new BrowserFilterDto("TaskName", "Tarea", "text"),
        new BrowserFilterDto("Status", "Estatus", "text")
        ]
        },
        storedProcedure: "stp_SelectMtto_Tareas_008"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "llantas-especificaciones-monitor",
        Title = "Monitor General de Neumáticos, Milimetraje y Costo por Kilómetro (CPK)",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("TireCode", "Código Llanta", "string", null, true, "center"),
        new BrowserColumnDto("DotCode", "Código DOT", "string", null, true, "center"),
        new BrowserColumnDto("Brand", "Marca", "string", null, true, "left"),
        new BrowserColumnDto("Model", "Modelo", "string", null, true, "left"),
        new BrowserColumnDto("Size", "Medida", "string", null, true, "center"),
        new BrowserColumnDto("ConditionStatus", "Condición", "string", null, true, "center"),
        new BrowserColumnDto("CurrentTreadDepthMm", "Milímetros (mm)", "number", "#,##0.0", true, "right"),
        new BrowserColumnDto("CurrentUnitPlate", "Unidad Montada", "string", null, true, "center"),
        new BrowserColumnDto("CurrentPositionCode", "Posición Eje", "string", null, true, "center"),
        new BrowserColumnDto("TotalAccumulatedKm", "Km Recorridos", "number", "#,##0", true, "right"),
        new BrowserColumnDto("CostPerKm", "CPK ($/km)", "currency", "$#,##0.0000", true, "right"),
        new BrowserColumnDto("IsCurrentlyMounted", "Montada", "boolean", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Código, DOT, Marca o Unidad", "text"),
        new BrowserFilterDto("conditionStatus", "Condición", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_TireSpecifications_Browse_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "posiciones-ejes-esquemas",
        Title = "Configuración y Esquemas de Posiciones de Ejes por Vehículo",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("VehicleConfiguration", "Configuración Vehicular", "string", null, true, "center"),
        new BrowserColumnDto("AxleNumber", "No. Eje", "number", null, true, "center"),
        new BrowserColumnDto("PositionCode", "Código Posición", "string", null, true, "center"),
        new BrowserColumnDto("PositionName", "Nombre Descriptivo", "string", null, true, "left"),
        new BrowserColumnDto("AxleFunction", "Función", "string", null, true, "center"),
        new BrowserColumnDto("Side", "Lado", "string", null, true, "center"),
        new BrowserColumnDto("DualPlacement", "Disposición", "string", null, true, "center"),
        new BrowserColumnDto("SequenceOrder", "Secuencia", "number", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Código o Nombre", "text"),
        new BrowserFilterDto("vehicleConfig", "Configuración Vehicular", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_TireAxleSchemes_Browse_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "servicios-talachas-carretera",
        Title = "Bitácora y Auditoría de Servicios de Talachas y Ponchaduras en Ruta",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("ServiceFolio", "Folio Servicio", "string", null, true, "center"),
        new BrowserColumnDto("ServiceDateUtc", "Fecha Servicio", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("UnitPlate", "Placas Unidad", "string", null, true, "center"),
        new BrowserColumnDto("TireCode", "Código Llanta", "string", null, true, "center"),
        new BrowserColumnDto("PositionCode", "Posición", "string", null, true, "center"),
        new BrowserColumnDto("RouteLocation", "Ubicación Carretera", "string", null, true, "left"),
        new BrowserColumnDto("RepairType", "Tipo Reparación", "string", null, true, "center"),
        new BrowserColumnDto("ServiceProviderName", "Vulcanizadora / Proveedor", "string", null, true, "left"),
        new BrowserColumnDto("ServiceCost", "Costo ($)", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("PressureBeforePsi", "Presión Entrada", "number", "#,##0", true, "right"),
        new BrowserColumnDto("PressureAfterPsi", "Presión Salida", "number", "#,##0", true, "right"),
        new BrowserColumnDto("AuthorizedByUsername", "Autorizado Por", "string", null, true, "left")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Folio, Unidad o Proveedor", "text"),
        new BrowserFilterDto("repairType", "Tipo de Reparación", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_TireRoadsideServices_Browse_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "ordenes-mantenimiento-externo-monitor",
        Title = "Monitor de Órdenes de Mantenimiento en Talleres Externos",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("WorkOrderFolio", "Folio Orden", "string", null, true, "center"),
        new BrowserColumnDto("TractorPlate", "Placas", "string", null, true, "center"),
        new BrowserColumnDto("VendorName", "Taller / Proveedor", "string", null, true, "left"),
        new BrowserColumnDto("ServiceCategory", "Categoría", "string", null, true, "center"),
        new BrowserColumnDto("FailureDescription", "Descripción Falla", "string", null, true, "left"),
        new BrowserColumnDto("AuthorizedBudgetMxn", "Presupuesto Autorizado", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("ActualCostMxn", "Costo Real", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center"),
        new BrowserColumnDto("InvoiceUuid", "Factura UUID", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Folio, Placa o Proveedor", "text"),
        new BrowserFilterDto("status", "Estatus", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_WorkshopExternalOrders_Browse_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "citas-taller-calendario-bahias",
        Title = "Calendario y Confirmación de Citas en Bahías de Taller",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("AppointmentFolio", "Folio Cita", "string", null, true, "center"),
        new BrowserColumnDto("TractorPlate", "Placas", "string", null, true, "center"),
        new BrowserColumnDto("WorkshopName", "Taller Receptor", "string", null, true, "left"),
        new BrowserColumnDto("ScheduledDateUtc", "Fecha y Hora Programada", "date", "yyyy-MM-dd HH:mm", true, "center"),
        new BrowserColumnDto("EstimatedDurationHours", "Duración Est. (Hrs)", "number", "#,##0.0", true, "right"),
        new BrowserColumnDto("ReasonCategory", "Motivo Servicio", "string", null, true, "center"),
        new BrowserColumnDto("IsConfirmed", "Confirmada", "boolean", null, true, "center"),
        new BrowserColumnDto("IsReceived", "En Bahía", "boolean", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus Cita", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Cita, Unidad o Taller", "text"),
        new BrowserFilterDto("status", "Estatus", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_ShopBayAppointments_Browse_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "programacion-mantenimientos-preventivos",
        Title = "Monitoreo de Mantenimientos Preventivos por Odómetro y Ciclo",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("TractorPlate", "Placas", "string", null, true, "center"),
        new BrowserColumnDto("MaintenancePlanName", "Plan Preventivo", "string", null, true, "left"),
        new BrowserColumnDto("ServiceIntervalKm", "Intervalo Km", "number", "#,##0", true, "right"),
        new BrowserColumnDto("LastMaintenanceOdometerKm", "Último Odómetro (km)", "number", "#,##0", true, "right"),
        new BrowserColumnDto("CurrentOdometerKm", "Odómetro Actual (km)", "number", "#,##0", true, "right"),
        new BrowserColumnDto("NextMaintenanceOdometerKm", "Próximo Límite (km)", "number", "#,##0", true, "right"),
        new BrowserColumnDto("RemainingKm", "Km Remanentes", "number", "#,##0", true, "right"),
        new BrowserColumnDto("NextMaintenanceDueDateUtc", "Fecha Límite", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("Status", "Salud Preventiva", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Unidad o Plan", "text"),
        new BrowserFilterDto("status", "Estatus", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_PreventativeSchedules_Browse_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "catalogo-maestro-tareas-taller",
        Title = "Catálogo Maestro de Tareas Estándar de Mantenimiento",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("TaskCode", "Código Tarea", "string", null, true, "center"),
        new BrowserColumnDto("TaskName", "Nombre Tarea", "string", null, true, "left"),
        new BrowserColumnDto("VehicleSystemCode", "Sistema Vehicular", "string", null, true, "center"),
        new BrowserColumnDto("StandardHours", "Horas Estándar", "number", null, true, "center"),
        new BrowserColumnDto("StandardMinutes", "Minutos Estándar", "number", null, true, "center"),
        new BrowserColumnDto("IsPreventative", "Es Preventivo", "boolean", null, true, "center"),
        new BrowserColumnDto("TriggerIntervalKm", "Detonante (km)", "number", "#,##0", true, "right"),
        new BrowserColumnDto("BlocksUnitDispatch", "Bloquea Despacho", "boolean", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Código o Nombre", "text"),
        new BrowserFilterDto("systemCode", "Sistema", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_WorkshopStandardTasks_Browse_v1"
        );
    }
}
