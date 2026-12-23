using System;
using Vortex.Application.Features.Browsers.DTOs;

namespace Vortex.Infrastructure.Browsers.Executive;

public static class ExecutiveBrowsersPart9
{
    public static void Register(BrowserRegistrationCallback registerBrowser)
    {
        registerBrowser(new BrowserMetadataDto
        {
        Key = "registros-sin-control-iso-grid",
        Title = "Bitácora de Emisión de Copias Impresas No Controladas SGC",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("SecurityTrackingHash", "Hash Seguridad Integridad", "string"),
        new("IsoDocumentId", "ID Documento ISO", "number"),
        new("RequesterName", "Solicitante", "string"),
        new("PurposeOrDestination", "Propósito / Destino", "string"),
        new("CopiesIssued", "Copias", "number"),
        new("WatermarkLegend", "Marca de Agua", "string"),
        new("AuthorizedByWorkerName", "Autorizado Por", "string"),
        new("IssuedAtUtc", "Fecha Emisión", "date")
        }
        },
        storedProcedure: "stp_DocumentosISORegistroSinControl_List_v2"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "usuarios-sistema-grid",
        Title = "Padrón de Usuarios del ERP y Credenciales de Seguridad",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("Username", "Usuario", "string"),
        new("FullName", "Nombre Completo", "string"),
        new("Email", "Correo Corporativo", "string"),
        new("ProfileRole", "Rol / Perfil", "string"),
        new("DepartmentName", "Departamento", "string"),
        new("IsActive", "Activo", "boolean"),
        new("PasswordExpiresAtUtc", "Vigencia Contraseña", "date")
        }
        },
        storedProcedure: "stp_Usuarios_list_v2"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "reportes-automaticos-programados-grid",
        Title = "Matriz de Reportes Automáticos y Horarios de Dispersión",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("ReportKey", "Clave Reporte", "string"),
        new("ReportTitle", "Título Reporte", "string"),
        new("Username", "Usuario Destino", "string"),
        new("CronExpression", "Expresión Cron", "string"),
        new("OutputFormat", "Formato", "string"),
        new("RecipientEmails", "Destinatarios", "string"),
        new("IsActive", "Activo", "boolean")
        }
        },
        storedProcedure: "stp_ReportesAutomaticos_V2_Select_v2"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "equipos-amarre-rigging-grid",
        Title = "Control y Asignación de Equipos de Amarre, Bandas y Cadenas",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID Asignación", "number"),
        new("AssignmentFolio", "Folio Asignación", "string"),
        new("EquipmentType", "Tipo de Equipo", "string"),
        new("SerialOrCode", "Código / Serie", "string"),
        new("Quantity", "Piezas", "number"),
        new("AssignedTractorOrTrailerNumber", "Unidad Asignada", "string"),
        new("AssignedOperatorName", "Operador Responsable", "string"),
        new("AssignedDateUtc", "Fecha Asignación", "date"),
        new("Status", "Estatus Rigging", "string")
        }
        },
        storedProcedure: "stp_EquiposAmarreRigging_List_v1"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "metas-presupuestales-grid",
        Title = "Control de Metas Presupuestales, Operativas y Financieras por Período",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID Meta", "number"),
        new("FiscalYear", "Ejercicio", "number"),
        new("ConceptCode", "Código Concepto", "string"),
        new("ConceptName", "Nombre de la Meta", "string"),
        new("UnitOfMeasure", "Unidad Medida", "string"),
        new("TargetCategory", "Categoría", "string"),
        new("AnnualTargetTotal", "Meta Anual", "number"),
        new("AchievedActualTotal", "Alcanzado Real", "number"),
        new("CompliancePercentage", "Cumplimiento (%)", "number"),
        new("Status", "Estatus", "string")
        }
        },
        storedProcedure: "stp_PresupuestoAnualMetas_List_v1"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "razones-financieras-grid",
        Title = "Indicadores Financieros de Liquidez, Solvencia, Rentabilidad y Apalancamiento",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID Análisis", "number"),
        new("FiscalPeriod", "Período Fiscal", "string"),
        new("LiquidityRatio", "Razón Corriente", "number"),
        new("AcidTestRatio", "Prueba Ácida", "number"),
        new("WorkingCapital", "Capital de Trabajo ($)", "currency"),
        new("DebtToEquityRatio", "Apalancamiento", "number"),
        new("OperatingMarginPercentage", "Margen Operativo (%)", "number"),
        new("NetMarginPercentage", "Margen Neto (%)", "number"),
        new("FinancialHealthGrade", "Calificación Salud", "string"),
        new("CalculatedAtUtc", "Fecha Cálculo", "date")
        }
        },
        storedProcedure: "stp_RazonesFinancieras_List_v1"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "trafico-master-control-grid",
        Title = "Torre de Control de Tráfico Master en Tiempo Real",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID Monitoreo", "number"),
        new("TripFolio", "Folio Viaje", "string"),
        new("CustomerName", "Cliente", "string"),
        new("OriginCity", "Origen", "string"),
        new("DestinationCity", "Destino", "string"),
        new("UnitCode", "Unidad", "string"),
        new("TrailerCode", "Remolque", "string"),
        new("OperatorName", "Operador", "string"),
        new("CurrentStatus", "Estatus Operativo", "string"),
        new("DepartureTimeUtc", "Salida", "date"),
        new("EtaUtc", "Cita / ETA", "date"),
        new("DelayMinutes", "Retraso (Min)", "number"),
        new("LastReportLocation", "Última Ubicación", "string"),
        new("ProgressPercent", "Avance (%)", "number"),
        new("IsPanicTriggered", "Pánico", "boolean")
        }
        },
        storedProcedure: "stp_ReporteTrafico_Master_v3"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "reporte-envios-transito-grid",
        Title = "Navegador de Envíos y Monitoreo Consolidado en Tránsito",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID Envío", "number"),
        new("ShipmentFolio", "Folio Envío", "string"),
        new("TrackingNumber", "Guía Rastreo", "string"),
        new("SenderCustomerName", "Remitente", "string"),
        new("ReceiverCustomerName", "Destinatario", "string"),
        new("OriginHub", "Hub Origen", "string"),
        new("DestinationHub", "Hub Destino", "string"),
        new("DeclaredWeightKg", "Peso (KG)", "number"),
        new("PiecesCount", "Bultos", "number"),
        new("CurrentTransitStatus", "Estatus Tránsito", "string"),
        new("EstimatedDeliveryUtc", "Entrega Estimada", "date")
        }
        },
        storedProcedure: "stp_ReporteDeEnvios_List_V9"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "perfiles-usuario-grid",
        Title = "Gestión de Perfiles y Preferencias de Usuario",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("UserId", "ID", "number", null, true, "center"),
        new BrowserColumnDto("Username", "Usuario", "string", null, true, "left"),
        new BrowserColumnDto("FullName", "Nombre Completo", "string", null, true, "left"),
        new BrowserColumnDto("Email", "Correo Corporativo", "string", null, true, "left"),
        new BrowserColumnDto("PhoneNumber", "Teléfono", "string", null, true, "center"),
        new BrowserColumnDto("BaseLocation", "Base / Terminal", "string", null, true, "center"),
        new BrowserColumnDto("JobTitle", "Puesto", "string", null, true, "left"),
        new BrowserColumnDto("ThemePalette", "Tema Visual", "string", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Nombre, Usuario o Base", "text")
        }
        },
        storedProcedure: "stp_PerfilesConsultarLog"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "gobierno-accionistas-grid",
        Title = "Estructura de Accionistas y Socios de la Organización",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("ShareholderName", "Nombre / Razón Social", "string", null, true, "left"),
        new BrowserColumnDto("TaxIdRfc", "RFC", "string", null, true, "center"),
        new BrowserColumnDto("Nationality", "Nacionalidad", "string", null, true, "center"),
        new BrowserColumnDto("ParticipationPercentage", "% Participación", "number", null, true, "right"),
        new BrowserColumnDto("SharesCount", "Acciones", "number", null, true, "right"),
        new BrowserColumnDto("CapitalContribution", "Capital Aportado", "number", null, true, "right"),
        new BrowserColumnDto("IsLegalRepresentative", "Rep. Legal", "boolean", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Nombre o RFC", "text")
        }
        },
        storedProcedure: "stp_Accionistas_List"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "historial-tipos-cambio-grid",
        Title = "Historial de Tipos de Cambio Oficiales DOF y FIX",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Fecha", "Fecha T.C.", "date", null, true, "center"),
        new BrowserColumnDto("Moneda", "Moneda", "string", null, true, "center"),
        new BrowserColumnDto("TipoCambio", "Tipo Cambio DOF", "currency", null, true, "right"),
        new BrowserColumnDto("TipoCambioPromedio", "T.C. Promedio B1", "currency", null, true, "right"),
        new BrowserColumnDto("Fuente", "Fuente Oficial", "string", null, true, "left"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Moneda, Fecha o Fuente", "text")
        }
        },
        storedProcedure: "stp_TipoCambio_List_V1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "tokens-seguridad-grid",
        Title = "Tokens de Seguridad Criptográfica y Validación HMAC",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("TokenHash", "Hash Token", "string", null, true, "center"),
        new BrowserColumnDto("WorkerId", "ID Colaborador", "number", null, true, "center"),
        new BrowserColumnDto("Purpose", "Propósito / Trámite", "string", null, true, "left"),
        new BrowserColumnDto("CreatedAtUtc", "Emitido", "date", null, true, "center"),
        new BrowserColumnDto("ExpiresAtUtc", "Expira", "date", null, true, "center"),
        new BrowserColumnDto("IsRevoked", "Revocado", "boolean", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Propósito o Token", "text")
        }
        },
        storedProcedure: "stp_LiquidacionesToken_Brw_v1"
        );
    }
}
