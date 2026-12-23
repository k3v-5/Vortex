using System;
using Vortex.Application.Features.Browsers.DTOs;

namespace Vortex.Infrastructure.Browsers.Master;

public static class MasterBrowsersPart10
{
    public static void Register(BrowserRegistrationCallback registerBrowser)
    {
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "accionistas-corporativos",
        Title = "Padrón de Accionistas y Consejo de Administración",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("FullName", "Nombre / Razón Social", "string", null, true, "left"),
        new BrowserColumnDto("Rfc", "RFC", "string", null, true, "center"),
        new BrowserColumnDto("PostalCode", "C.P.", "string", null, true, "center"),
        new BrowserColumnDto("Nationality", "Nacionalidad", "string", null, true, "center"),
        new BrowserColumnDto("ShareholdingPercentage", "% Accionario", "number", "0.00%", true, "right"),
        new BrowserColumnDto("SharesCount", "Acciones", "number", "#,##0", true, "right"),
        new BrowserColumnDto("VotingPowerPercentage", "% Voto", "number", "0.00%", true, "right"),
        new BrowserColumnDto("BoardRole", "Cargo en Consejo", "string", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Nombre o RFC", "text"),
        new BrowserFilterDto("boardRole", "Cargo en Consejo", "text")
        }
        },
        storedProcedure: "stp_CorporateShareholders_Browse_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "departamentos-grid",
        Title = "Departamentos y Estructura Funcional",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("Code", "Código", "string", null, true, "center"),
        new BrowserColumnDto("Name", "Departamento", "string", null, true, "left"),
        new BrowserColumnDto("ManagerName", "Responsable / Titular", "string", null, true, "left"),
        new BrowserColumnDto("CostCenterCode", "Centro de Costos", "string", null, true, "center"),
        new BrowserColumnDto("Order", "Jerarquía", "number", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Código, Nombre o Responsable", "text")
        }
        },
        storedProcedure: "stp_CorporateDepartments_Browse_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "puestos-grid",
        Title = "Catálogo Maestro de Puestos y Competencias",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("Code", "Código", "string", null, true, "center"),
        new BrowserColumnDto("Title", "Puesto", "string", null, true, "left"),
        new BrowserColumnDto("DepartmentName", "Departamento", "string", null, true, "left"),
        new BrowserColumnDto("WorkerCategory", "Categoría", "string", null, true, "center"),
        new BrowserColumnDto("RiskLevel", "Riesgo IMSS", "string", null, true, "center"),
        new BrowserColumnDto("MinSalaryMxn", "Salario Mínimo", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("MaxSalaryMxn", "Salario Máximo", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Código o Título", "text"),
        new BrowserFilterDto("workerCategory", "Categoría", "text")
        }
        },
        storedProcedure: "stp_CorporateJobPositions_Browse_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "conceptos-nota-credito-grid",
        Title = "Catálogo de Conceptos y Motivos de Nota de Crédito",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("ReasonCode", "Código", "string", null, true, "center"),
        new BrowserColumnDto("ReasonDescription", "Descripción Motivo", "string", null, true, "left"),
        new BrowserColumnDto("SatConceptCode", "Clave SAT", "string", null, true, "center"),
        new BrowserColumnDto("Category", "Categoría", "string", null, true, "center"),
        new BrowserColumnDto("RequiresOperationalClaimReport", "Requiere Reporte Reclamo", "boolean", null, true, "center"),
        new BrowserColumnDto("MaxAllowedPercentageWithoutDualApproval", "% Máx. Sin Doble V.B.", "number", "0.00%", true, "right"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Código o Descripción", "text"),
        new BrowserFilterDto("category", "Categoría", "text")
        }
        },
        storedProcedure: "stp_CommercialCreditNoteReasons_Browse_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "notas-credito-comerciales-grid",
        Title = "Mesa de Notas de Crédito y Bonificaciones de Venta",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("CreditNoteFolio", "Folio NC", "string", null, true, "center"),
        new BrowserColumnDto("Serie", "Serie", "string", null, true, "center"),
        new BrowserColumnDto("CustomerName", "Cliente", "string", null, true, "left"),
        new BrowserColumnDto("ReasonDescription", "Motivo Bonificación", "string", null, true, "left"),
        new BrowserColumnDto("RelatedInvoiceFolio", "Factura Afectada", "string", null, true, "center"),
        new BrowserColumnDto("SubtotalMxn", "Subtotal", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("VatAmountMxn", "IVA", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("TotalAmountMxn", "Total", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("AppliedAmountMxn", "Aplicado", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("AvailableBalanceMxn", "Saldo Disponible", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center"),
        new BrowserColumnDto("RequiresDualApproval", "Doble Autorización", "boolean", null, true, "center"),
        new BrowserColumnDto("CreatedAtUtc", "Fecha Emisión", "date", "yyyy-MM-dd", true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Folio, Cliente o Factura", "text"),
        new BrowserFilterDto("status", "Estatus", "text")
        }
        },
        storedProcedure: "stp_CommercialFreightCreditNotes_Browse_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "motivos-cancelacion-grid",
        Title = "Catálogo de Motivos de Cancelación y Desautorización",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("Code", "Código", "string", null, true, "center"),
        new BrowserColumnDto("Name", "Nombre de la Causal", "string", null, true, "left"),
        new BrowserColumnDto("ModuleCategory", "Módulo Aplicable", "string", null, true, "center"),
        new BrowserColumnDto("RequiresSupervisorAuthorization", "Requiere Supervisor", "boolean", null, true, "center"),
        new BrowserColumnDto("IsActive", "Activo", "boolean", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Código o Nombre", "text"),
        new BrowserFilterDto("moduleCategory", "Categoría", "text")
        }
        },
        storedProcedure: "stp_MotivoCancelacion_Select"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "retornos-operativos-grid",
        Title = "Gestión Integral de Retornos y Logística Inversa",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("Folio", "Folio Retorno", "string", null, true, "center"),
        new BrowserColumnDto("OriginalTripReference", "Viaje Origen", "string", null, true, "center"),
        new BrowserColumnDto("CustomerName", "Cliente", "string", null, true, "left"),
        new BrowserColumnDto("ReturnType", "Tipo Retorno", "string", null, true, "center"),
        new BrowserColumnDto("OriginLocation", "Origen Recolección", "string", null, true, "left"),
        new BrowserColumnDto("DestinationLocation", "Destino Devolución", "string", null, true, "left"),
        new BrowserColumnDto("InvertedSegmentsCount", "Tramos Invertidos", "number", "0", true, "center"),
        new BrowserColumnDto("TotalDistanceKm", "Distancia (km)", "number", "#,##0.0", true, "right"),
        new BrowserColumnDto("ReturnStatus", "Estatus", "string", null, true, "center"),
        new BrowserColumnDto("AuthorizedBy", "Autorizado Por", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Folio, Viaje o Cliente", "text"),
        new BrowserFilterDto("status", "Estatus", "text")
        }
        },
        storedProcedure: "stp_DevolucionPedido_Select_V2"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "autorizar-convenios-grid",
        Title = "Mesa de Autorización Multinivel de Convenios Comerciales",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("AgreementFolio", "Folio Convenio", "string", null, true, "center"),
        new BrowserColumnDto("CustomerName", "Razón Social Cliente", "string", null, true, "left"),
        new BrowserColumnDto("AgreementType", "Modalidad", "string", null, true, "center"),
        new BrowserColumnDto("MinimumMonthlyBillingAmount", "Facturación Mínima Proyectada", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("FuelSurchargeBasePercentage", "Escalatoria Diésel (%)", "number", "{0:N2}%", true, "right"),
        new BrowserColumnDto("Status", "Estatus Aprobación", "string", null, true, "center"),
        new BrowserColumnDto("StartDateUtc", "Fecha Inicio", "date", "{0:yyyy-MM-dd}", true, "center"),
        new BrowserColumnDto("EndDateUtc", "Fecha Fin", "date", "{0:yyyy-MM-dd}", true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Folio o Cliente", "text"),
        new BrowserFilterDto("Status", "Estatus", "select", DefaultValue: "EN_REVISION")
        }
        },
        storedProcedure: "stp_AutorizarConvenios_List"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "ponderacion-pantallas-grid",
        Title = "Ponderación de Criticidad y Clasificación de Pantallas",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("ID", "ID", "number", null, true, "center"),
        new BrowserColumnDto("Abuelo", "Módulo Abuelo", "string", null, true, "left"),
        new BrowserColumnDto("Padre", "Módulo Padre", "string", null, true, "left"),
        new BrowserColumnDto("Opcion", "Opción Menú", "string", null, true, "left"),
        new BrowserColumnDto("TipoMenu", "Tipo de Menú", "string", null, true, "center"),
        new BrowserColumnDto("Puntos", "Puntos Ponderación", "number", null, true, "right"),
        new BrowserColumnDto("Clasificacion", "Clasificación", "string", null, true, "center"),
        new BrowserColumnDto("RefAspx", "Referencia ASPX", "string", null, true, "left")
        },
        Filters = new[]
        {
        new BrowserFilterDto("abuelo", "Módulo Abuelo", "text"),
        new BrowserFilterDto("padre", "Módulo Padre", "text"),
        new BrowserFilterDto("opcionMenu", "Opción de Menú", "text")
        }
        },
        storedProcedure: "stp_Ponderacion_ModuloAspx_Select"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "lista-mensajes-inicio-grid",
        Title = "Bandeja y Archivo de Comunicados y Avisos de Inicio",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("NoticeCode", "Folio Aviso", "string", null, true, "center"),
        new BrowserColumnDto("Title", "Título del Aviso", "string", null, true, "left"),
        new BrowserColumnDto("Severity", "Severidad", "string", null, true, "center"),
        new BrowserColumnDto("ValidFromUtc", "Válido Desde", "datetime", "{0:yyyy-MM-dd HH:mm}", true, "center"),
        new BrowserColumnDto("ValidToUtc", "Válido Hasta", "datetime", "{0:yyyy-MM-dd HH:mm}", true, "center"),
        new BrowserColumnDto("TargetAudience", "Destinatarios", "string", null, true, "center"),
        new BrowserColumnDto("IsActive", "Activo", "boolean", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Título o Folio", "text"),
        new BrowserFilterDto("Severity", "Severidad", "text")
        }
        },
        storedProcedure: "stp_MensajesInicio_List"
        );
    }
}
