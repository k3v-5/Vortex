using System;
using Vortex.Application.Features.Browsers.DTOs;

namespace Vortex.Infrastructure.Browsers.Master;

public static class MasterBrowsersPart4
{
    public static void Register(BrowserRegistrationCallback registerBrowser)
    {
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-seguimiento-tickets",
        Title = "Seguimiento Integral de Tickets de Soporte y Mesa de Ayuda",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("TicketFolio", "Folio Ticket", "string", null, true),
        new BrowserColumnDto("Title", "Título / Asunto", "string", null, true),
        new BrowserColumnDto("SystemModuleCategory", "Módulo", "string", null, true),
        new BrowserColumnDto("Priority", "Prioridad", "badge", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus", "badge", null, true, "center"),
        new BrowserColumnDto("RequesterUserName", "Solicitante", "string", null, true),
        new BrowserColumnDto("AssignedEngineerUserName", "Ingeniero Asignado", "string", null, true),
        new BrowserColumnDto("SlaCommittedHours", "SLA (Hrs)", "number", null, true, "center"),
        new BrowserColumnDto("SlaDueAtUtc", "Vencimiento SLA", "datetime", "yyyy-MM-dd HH:mm", true, "center"),
        new BrowserColumnDto("IsSlaBreached", "SLA Vencido", "badge", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Folio, Título o Solicitante", "text"),
        new BrowserFilterDto("Status", "Estatus", "select"),
        new BrowserFilterDto("Priority", "Prioridad", "select")
        }
        },
        storedProcedure: "stp_ServiceDesk_Tickets_Monitoring_List"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-seguimiento-tickets-ti",
        Title = "Seguimiento Técnico Especializado de Tickets TI y Operaciones",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("TicketFolio", "Folio", "string", null, true),
        new BrowserColumnDto("Title", "Título", "string", null, true),
        new BrowserColumnDto("SystemModuleCategory", "Módulo Afectado", "string", null, true),
        new BrowserColumnDto("Priority", "Prioridad", "badge", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus", "badge", null, true, "center"),
        new BrowserColumnDto("AssignedEngineerUserName", "Ingeniero", "string", null, true),
        new BrowserColumnDto("EstimatedLaborHours", "Hrs Estimadas", "number", null, true, "right"),
        new BrowserColumnDto("ActualLaborHours", "Hrs Reales", "number", null, true, "right"),
        new BrowserColumnDto("ReportedAtUtc", "Fecha Reporte", "datetime", "yyyy-MM-dd HH:mm", true, "center"),
        new BrowserColumnDto("SlaDueAtUtc", "Vencimiento SLA", "datetime", "yyyy-MM-dd HH:mm", true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Folio, Título o Ingeniero", "text"),
        new BrowserFilterDto("Status", "Estatus", "select")
        }
        },
        storedProcedure: "stp_ServiceDesk_Tickets_TechDetail_List"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "workboard-ti",
        Title = "Tablero de Trabajo WorkBoard Kanban TI",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("TaskFolio", "Folio Tarea", "string", null, true),
        new BrowserColumnDto("Title", "Título Tarea", "string", null, true),
        new BrowserColumnDto("TicketFolio", "Ticket Relacionado", "string", null, true),
        new BrowserColumnDto("KanbanColumn", "Columna Kanban", "badge", null, true, "center"),
        new BrowserColumnDto("Priority", "Prioridad", "badge", null, true, "center"),
        new BrowserColumnDto("AssignedToUserName", "Responsable", "string", null, true),
        new BrowserColumnDto("EstimatedHours", "Hrs Estimadas", "number", null, true, "right"),
        new BrowserColumnDto("ActualHours", "Hrs Reales", "number", null, true, "right"),
        new BrowserColumnDto("DueDateUtc", "Fecha Límite", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("IsCompleted", "Completada", "badge", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Tarea, Ticket o Ingeniero", "text"),
        new BrowserFilterDto("KanbanColumn", "Columna Kanban", "select")
        }
        },
        storedProcedure: "stp_ServiceDesk_Workboard_Kanban_List"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-ayuda",
        Title = "Base de Conocimiento, Guías de Solución y Manuales de Ayuda",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("ArticleCode", "Código KB", "string", null, true),
        new BrowserColumnDto("Title", "Título Artículo", "string", null, true),
        new BrowserColumnDto("SystemModuleCategory", "Módulo", "string", null, true),
        new BrowserColumnDto("HelpfulVotesCount", "Votos Útiles", "number", null, true, "center"),
        new BrowserColumnDto("TotalViewsCount", "Lecturas", "number", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus", "badge", null, true, "center"),
        new BrowserColumnDto("CreatedAtUtc", "Fecha Publicación", "date", "yyyy-MM-dd", true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Código, Título o Palabras Clave", "text"),
        new BrowserFilterDto("SystemModuleCategory", "Módulo", "select")
        }
        },
        storedProcedure: "stp_ServiceDesk_KnowledgeBase_List"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-liquidacion-consulta-b1",
        Title = "Liquidaciones Transfronterizas B1 y Cruces Internacionales",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("SettlementFolio", "Folio", "string", null, true),
        new BrowserColumnDto("OperatorName", "Operador Transfer B1", "string", null, true),
        new BrowserColumnDto("TractorEconomicNumber", "Unidad", "string", null, true),
        new BrowserColumnDto("TotalLoadedKm", "Km Cargado", "number", null, true, "right"),
        new BrowserColumnDto("TotalEmptyKm", "Km Vacío", "number", null, true, "right"),
        new BrowserColumnDto("TotalFreightAmount", "Flete Total", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("NetPayableAmount", "Neto Liquidado", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Currency", "Moneda", "badge", null, true, "center"),
        new BrowserColumnDto("ExchangeRate", "T.C. FIX", "number", "0.0000", true, "right"),
        new BrowserColumnDto("Status", "Estatus", "badge", null, true, "center"),
        new BrowserColumnDto("SettlementDateUtc", "Fecha", "date", "yyyy-MM-dd", true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Folio, Chofer o Placas", "text"),
        new BrowserFilterDto("Currency", "Moneda", "select")
        }
        },
        storedProcedure: "stp_TripSettlements_B1_CrossBorder_List"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-liquidacion-anterior-convenio",
        Title = "Historial de Liquidaciones Anteriores a Convenios",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("SettlementFolio", "Folio Liq", "string", null, true),
        new BrowserColumnDto("OperatorName", "Operador", "string", null, true),
        new BrowserColumnDto("GrossPayAmount", "Sueldo Previo", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("TotalAdvancesDeduction", "Anticipos Amortizados", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("NetPayableAmount", "Neto Histórico", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Status", "Estatus", "badge", null, true, "center"),
        new BrowserColumnDto("SettlementDateUtc", "Fecha", "date", "yyyy-MM-dd", true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Folio u Operador", "text")
        }
        },
        storedProcedure: "stp_TripSettlements_PriorAgreement_List"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-contactos-crm",
        Title = "Directorio de Contactos Comerciales y Tomadores de Decisiones",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("FirstName", "Nombre", "string", null, true),
        new BrowserColumnDto("LastName", "Apellidos", "string", null, true),
        new BrowserColumnDto("JobTitle", "Cargo / Puesto", "string", null, true),
        new BrowserColumnDto("CompanyName", "Empresa", "string", null, true),
        new BrowserColumnDto("Department", "Departamento", "string", null, true),
        new BrowserColumnDto("EmailAddress", "Correo Electrónico", "string", null, true),
        new BrowserColumnDto("PhoneNumber", "Teléfono / Ext", "string", null, true, "center"),
        new BrowserColumnDto("DecisionLevel", "Nivel de Decisión", "badge", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Nombre, Puesto o Empresa", "text"),
        new BrowserFilterDto("DecisionLevel", "Nivel Decisión", "select")
        }
        },
        storedProcedure: "stp_ContactosCRM_List"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-preventivo-fecha-kms",
        Title = "Monitoreo Preventivo por Intervalo de Fechas y Kilómetros",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("EconomicNumber", "Económico", "string", null, true, "center"),
        new BrowserColumnDto("IntervalKilometers", "Intervalo Km", "number", "#,##0", true, "right"),
        new BrowserColumnDto("IntervalDays", "Intervalo Días", "number", "#,##0", true, "right"),
        new BrowserColumnDto("ToleranceKilometers", "Tolerancia Km", "number", "#,##0", true, "right"),
        new BrowserColumnDto("ToleranceDays", "Tolerancia Días", "number", "#,##0", true, "right"),
        new BrowserColumnDto("UrgencyLevel", "Nivel Urgencia", "badge", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Unidad", "text")
        }
        },
        storedProcedure: "mtto_PreventivoMonitoreo"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-liquidacion-socios",
        Title = "Liquidaciones Generadas a Socios y Permisionarios",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("Folio", "Folio", "string"),
        new("SettlementDate", "Fecha Liquidación", "date"),
        new("PartnerName", "Socio Comercial", "string"),
        new("PartnerTaxId", "RFC", "string"),
        new("SettlementType", "Tipo Socio", "string"),
        new("TotalFreightRevenue", "Ingreso Fletes", "currency"),
        new("TotalPerceptions", "Percepciones", "currency"),
        new("TotalDeductions", "Deducciones", "currency"),
        new("NetPayableAmount", "Neto a Pagar", "currency"),
        new("Status", "Estado", "string")
        },
        Filters = new List<BrowserFilterDto>
        {
        new BrowserFilterDto("Status", "Estado", "select"),
        new BrowserFilterDto("PartnerName", "Socio", "text")
        }
        },
        storedProcedure: "stp_Generar_LiquidacionSocio"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-liquidacion-a2",
        Title = "Resumen Total de Liquidaciones Modalidad A2",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("Folio", "Folio", "string"),
        new("PartnerName", "Socio A2", "string"),
        new("TotalFreightRevenue", "Total Flete", "currency"),
        new("NetPayableAmount", "Importe Neto", "currency"),
        new("Status", "Estado", "string")
        },
        Filters = new List<BrowserFilterDto>
        {
        new BrowserFilterDto("Status", "Estado", "select")
        }
        },
        storedProcedure: "stp_GetResumenTotal_LiquidacionSocio_v1"
        );
    }
}
