using System;
using Vortex.Application.Features.Browsers.DTOs;

namespace Vortex.Infrastructure.Browsers.Master;

public static class MasterBrowsersPart7
{
    public static void Register(BrowserRegistrationCallback registerBrowser)
    {
        registerBrowser(new BrowserMetadataDto
        {
        Key = "autorizar-aguinaldo-grid",
        Title = "Consola de Autorización y Cálculo de Lotes de Aguinaldo Fiscal y Previsión Social",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("BatchFolio", "Folio Lote", "string"),
        new("FiscalYear", "Ejercicio Fiscal", "number"),
        new("CalculationType", "Tipo Cálculo", "string"),
        new("TotalEmployees", "Colaboradores", "number"),
        new("TotalGrossAmount", "Total Bruto ($)", "number"),
        new("TotalExemptAmount", "Exento UMA ($)", "number"),
        new("TotalTaxableAmount", "Gravado ($)", "number"),
        new("TotalIsrWithheld", "Retención ISR ($)", "number"),
        new("TotalNetAmount", "Neto a Pagar ($)", "number"),
        new("Status", "Estatus Lote", "string"),
        new("AuthorizedBy", "Aprobado Por", "string")
        }
        },
        storedProcedure: "stp_AutorizarAguinaldo_List_v1"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "seguimiento-finiquito-grid",
        Title = "Mesa de Seguimiento, Dictamen y Liquidación de Finiquitos Laborales",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("SettlementFolio", "Folio Finiquito", "string"),
        new("EmployeeNumber", "Clave", "string"),
        new("EmployeeName", "Colaborador", "string"),
        new("Department", "Departamento", "string"),
        new("TerminationReason", "Causa Rescisión", "string"),
        new("TerminationDate", "Fecha Baja", "date"),
        new("TotalGrossAmount", "Bruto ($)", "number"),
        new("TotalDeductionsAmount", "Deducciones ($)", "number"),
        new("NetPayableAmount", "Neto Finiquito ($)", "number"),
        new("Status", "Estatus", "string"),
        new("HasRatificationAct", "Acta Conciliación", "boolean")
        }
        },
        storedProcedure: "stp_SeguimientoFiniquito_List_v1"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "pension-alimenticia-retenciones-grid",
        Title = "Padrón de Retenciones Judiciales de Pensión Alimenticia y Beneficiarias",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("RetentionFolio", "Folio Oficio", "string"),
        new("EmployeeNumber", "Clave Trabajador", "string"),
        new("EmployeeName", "Colaborador", "string"),
        new("JudicialCourtNumber", "Juzgado Familiar", "string"),
        new("CourtCaseNumber", "Expediente", "string"),
        new("BeneficiaryName", "Beneficiaria(o)", "string"),
        new("BeneficiaryBankName", "Banco Dispersión", "string"),
        new("BeneficiaryClabe", "CLABE Interbancaria", "string"),
        new("PercentageOrAmount", "Valor Retención", "number"),
        new("RetentionType", "Modalidad", "string"),
        new("IsActive", "Activa", "boolean")
        }
        },
        storedProcedure: "stp_PensionAlimenticiaRetenciones_List_v1"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "centro-costos-percepcion-deduccion-grid",
        Title = "Distribución Contable de Nómina por Centro de Costos y Departamentos",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("CostCenterCode", "Clave C.C.", "string"),
        new("CostCenterName", "Centro de Costos", "string"),
        new("DepartmentCode", "Departamento", "string"),
        new("TotalPerceptionsAllocated", "Percepciones Asignadas ($)", "number"),
        new("TotalDeductionsAllocated", "Deducciones Asignadas ($)", "number"),
        new("TotalNetAllocated", "Neto Asignado ($)", "number"),
        new("AccountingLedgerAccount", "Cuenta Contable", "string"),
        new("IsActive", "Activo", "boolean")
        }
        },
        storedProcedure: "stp_CentroCostosPercepcionGlobal_List_v1"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "flujo-efectivo-mensual-grid",
        Title = "Presupuesto y Flujo de Efectivo Real vs Proyectado",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("ConceptCode", "Código Concepto", "string"),
        new("ConceptName", "Rubro de Flujo", "string"),
        new("IsIncome", "Es Ingreso", "boolean"),
        new("Classification", "Clasificación", "string"),
        new("ProjectedMonthlyBudget", "Presupuesto Proyectado ($)", "number"),
        new("RealAccruedAmount", "Monto Real Devengado ($)", "number"),
        new("VarianceDelta", "Variación Neta ($)", "number"),
        new("AccountingLedgerGroup", "Grupo Contable", "string"),
        new("IsActive", "Activo", "boolean")
        }
        },
        storedProcedure: "stp_FlujoEfectivo_List_v2"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "documentos-sgc-iso-grid",
        Title = "Matriz Maestra de Documentos Normativos SGC (ISO 9001 / ISO 39001)",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("IsoCode", "Clave ISO", "string"),
        new("DocumentTitle", "Título del Documento", "string"),
        new("HierarchyLevelName", "Nivel Jerárquico", "string"),
        new("DocumentTypeName", "Tipo Documento", "string"),
        new("ResponsibleDepartmentName", "Departamento", "string"),
        new("RevisionNumber", "Revisión", "number"),
        new("ReleaseDate", "Fecha Liberación", "date"),
        new("ExpirationDate", "Fecha Vigencia", "date"),
        new("LifecycleStatus", "Estatus SGC", "string")
        }
        },
        storedProcedure: "stp_DocumentosISO_List_v2"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "disposicion-termino-iso-grid",
        Title = "Disposición Final al Término de Retención Normativa",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("Code", "Código", "string"),
        new("Name", "Método de Disposición", "string"),
        new("Description", "Protocolo de Destrucción / Purga", "string"),
        new("Status", "Estatus", "string")
        }
        },
        storedProcedure: "stp_DisposicionTerminoRetencion_List_v2"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "estimaciones-entrega-calidad-grid",
        Title = "Estimaciones SLA y Fechas de Entrega Asegurada por Calidad",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("OrderFolio", "Folio Orden", "string"),
        new("ClientName", "Cliente", "string"),
        new("DestinationAddress", "Destino", "string"),
        new("EstimatedDeliveryDateUtc", "Fecha Estimada Entrega", "date"),
        new("ConfidencePercentage", "Confianza %", "number"),
        new("SlaComplianceStatus", "Estatus SLA", "string"),
        new("QualitySupervisorNotes", "Observaciones Calidad", "string")
        }
        },
        storedProcedure: "stp_FechaEstimadaEntregaCalidad_List_v2"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "bandeja-mensajes-correo-grid",
        Title = "Bandeja de Mensajes y Notificaciones de Correo",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("MessageTrackingId", "Folio Mensaje", "string", null, true, "center"),
        new BrowserColumnDto("SenderEmail", "Remitente", "string", null, true, "left"),
        new BrowserColumnDto("RecipientEmails", "Destinatarios", "string", null, true, "left"),
        new BrowserColumnDto("Subject", "Asunto", "string", null, true, "left"),
        new BrowserColumnDto("HasAttachments", "Adjuntos", "boolean", null, true, "center"),
        new BrowserColumnDto("DeliveryStatus", "Estatus Envío", "string", null, true, "center"),
        new BrowserColumnDto("SentAtUtc", "Fecha Envío", "date", null, true, "center"),
        new BrowserColumnDto("SmtpResponseCode", "Respuesta SMTP", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Asunto, Remitente o Destino", "text"),
        new BrowserFilterDto("status", "Estatus de Entrega", "text")
        }
        },
        storedProcedure: "stp_EnviarCorreo_CONFIRMACIONCORREO"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "bases-sucursales-grid",
        Title = "Bases Operativas, Terminales y Sucursales",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("BaseCode", "Código Base", "string", null, true, "center"),
        new BrowserColumnDto("BaseName", "Nombre Terminal", "string", null, true, "left"),
        new BrowserColumnDto("OperationalZone", "Zona Operativa", "string", null, true, "center"),
        new BrowserColumnDto("City", "Ciudad", "string", null, true, "left"),
        new BrowserColumnDto("State", "Estado", "string", null, true, "left"),
        new BrowserColumnDto("Country", "País", "string", null, true, "center"),
        new BrowserColumnDto("ContactPhone", "Teléfono", "string", null, true, "center"),
        new BrowserColumnDto("CoordinatorName", "Coordinador", "string", null, true, "left"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Nombre, Ciudad o Código", "text")
        }
        },
        storedProcedure: "stp_bases_List"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "colores-estatus-operativos-grid",
        Title = "Catálogo de Colores de Estatus Operativos",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("StatusName", "Nombre de Estatus", "string", null, true, "left"),
        new BrowserColumnDto("ColorHex", "Código HEX", "string", null, true, "center"),
        new BrowserColumnDto("Category", "Categoría Visual", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Estatus o Categoría", "text")
        }
        },
        storedProcedure: "stp_SelectPickEstatusColores"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "fracciones-arancelarias-grid",
        Title = "Catálogo de Fracciones Arancelarias TIGIE y NICO",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("TariffFractionCode", "Fracción Arancelaria", "string", null, true, "center"),
        new BrowserColumnDto("NicoCode", "NICO", "string", null, true, "center"),
        new BrowserColumnDto("SatProductServiceCode", "Clave Prod/Serv SAT", "string", null, true, "center"),
        new BrowserColumnDto("SatUnitCode", "Unidad SAT", "string", null, true, "center"),
        new BrowserColumnDto("CommercialDescription", "Descripción Arancelaria", "string", null, true, "left"),
        new BrowserColumnDto("ImportDutyPercent", "Arancel Imp %", "number", null, true, "right"),
        new BrowserColumnDto("ExportDutyPercent", "Arancel Exp %", "number", null, true, "right"),
        new BrowserColumnDto("IsRegulated", "Regulado", "boolean", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Fracción, Clave SAT o Descripción", "text")
        }
        },
        storedProcedure: "stp_select_ClaveProdServ"
        );
    }
}
