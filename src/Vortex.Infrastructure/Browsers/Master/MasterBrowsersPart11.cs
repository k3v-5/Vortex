using System;
using Vortex.Application.Features.Browsers.DTOs;

namespace Vortex.Infrastructure.Browsers.Master;

public static class MasterBrowsersPart11
{
    public static void Register(BrowserRegistrationCallback registerBrowser)
    {
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "monitoreo-doctos-pendientes-grid",
        Title = "Monitoreo y Auditoría de Documentos Pendientes de Conciliar o Timbrar",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("DocumentType", "Tipo Documento", "string", null, true, "center"),
        new BrowserColumnDto("SourceFolio", "Folio Origen", "string", null, true, "center"),
        new BrowserColumnDto("CustomerName", "Cliente", "string", null, true, "left"),
        new BrowserColumnDto("DocumentDateUtc", "Fecha Documento", "datetime", "{0:yyyy-MM-dd}", true, "center"),
        new BrowserColumnDto("ElapsedDays", "Días Transcurridos", "number", null, true, "center"),
        new BrowserColumnDto("PendingAmount", "Monto Pendiente", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("AlertSeverity", "Severidad", "string", null, true, "center"),
        new BrowserColumnDto("IsResolved", "Resuelto", "boolean", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Folio o Cliente", "text"),
        new BrowserFilterDto("AlertSeverity", "Severidad", "text"),
        new BrowserFilterDto("DocumentType", "Tipo de Documento", "text")
        }
        },
        storedProcedure: "stp_MonitoreoDoctosPendientes_List"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "registro-venta-bascula-grid",
        Title = "Tickets de Pesaje y Ventas en Báscula Industrial",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("TicketFolio", "Folio Ticket", "string", null, true, "center"),
        new BrowserColumnDto("WeighingType", "Tipo Pesaje", "string", null, true, "center"),
        new BrowserColumnDto("ClientBusinessName", "Cliente / Razón Social", "string", null, true, "left"),
        new BrowserColumnDto("VehiclePlates", "Placas", "string", null, true, "center"),
        new BrowserColumnDto("DriverName", "Operador", "string", null, true, "left"),
        new BrowserColumnDto("ProductName", "Producto / Material", "string", null, true, "left"),
        new BrowserColumnDto("GrossWeightKg", "Peso Bruto (kg)", "number", "#,##0.00", true, "right"),
        new BrowserColumnDto("TareWeightKg", "Tara (kg)", "number", "#,##0.00", true, "right"),
        new BrowserColumnDto("NetWeightKg", "Peso Neto (kg)", "number", "#,##0.00", true, "right"),
        new BrowserColumnDto("TotalAmount", "Importe Total", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center"),
        new BrowserColumnDto("CreatedAtUtc", "Fecha Pesaje", "datetime", "{0:yyyy-MM-dd HH:mm}", true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Folio, Placas o Cliente", "text"),
        new BrowserFilterDto("WeighingType", "Tipo de Pesaje", "text"),
        new BrowserFilterDto("Status", "Estatus", "text")
        }
        },
        storedProcedure: "stp_RegistroVentaBascula_List"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "tipos-operacion-beneficiario-grid",
        Title = "Catálogo de Tipos de Operación y Beneficiarios Industriales",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("OperationCode", "Código Operación", "string", null, true, "center"),
        new BrowserColumnDto("OperationName", "Nombre Operación", "string", null, true, "left"),
        new BrowserColumnDto("BeneficiaryCategory", "Categoría Beneficiario", "string", null, true, "center"),
        new BrowserColumnDto("AllowsDifferentialRates", "Tarifa Diferencial", "boolean", null, true, "center"),
        new BrowserColumnDto("RequiresSupervisorDigitalSign", "Requiere Firma Digital", "boolean", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Código o Nombre", "text"),
        new BrowserFilterDto("Status", "Estatus", "text")
        }
        },
        storedProcedure: "stp_TipoOperacionBeneficiario_List"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "canales-venta-grid",
        Title = "Catálogo de Canales Comerciales de Venta y Distribución",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("ChannelCode", "Código Canal", "string", null, true, "center"),
        new BrowserColumnDto("ChannelName", "Nombre del Canal", "string", null, true, "left"),
        new BrowserColumnDto("Description", "Descripción", "string", null, true, "left"),
        new BrowserColumnDto("DefaultCommissionRatePercent", "Comisión (%)", "number", "#,##0.00'%'", true, "right"),
        new BrowserColumnDto("RequiresManagerApproval", "Vbº Gerencia", "boolean", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Código o Nombre", "text"),
        new BrowserFilterDto("Status", "Estatus", "text")
        }
        },
        storedProcedure: "stp_Canales_List"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "tipos-devolucion-grid",
        Title = "Catálogo de Tipos y Motivos de Devolución Comercial",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("ReturnTypeCode", "Código", "string", null, true, "center"),
        new BrowserColumnDto("ReturnTypeName", "Motivo de Devolución", "string", null, true, "left"),
        new BrowserColumnDto("Category", "Categoría", "string", null, true, "center"),
        new BrowserColumnDto("GeneratesCreditNote", "Genera Nota Crédito", "boolean", null, true, "center"),
        new BrowserColumnDto("RequiresClaimInspection", "Requiere Peritaje", "boolean", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Código o Motivo", "text"),
        new BrowserFilterDto("Category", "Categoría", "text")
        }
        },
        storedProcedure: "stp_TipoDevolucion_List"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "viaticos-unir-solicitudes-grid",
        Title = "Consolidación y Unificación de Anticipos de Viáticos Operativos",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("ConsolidationFolio", "Folio Consolidado", "string", null, true, "center"),
        new BrowserColumnDto("OperatorFullName", "Operador", "string", null, true, "left"),
        new BrowserColumnDto("UnifiedRequestsCount", "Solicitudes Unificadas", "number", null, true, "center"),
        new BrowserColumnDto("TotalUnifiedAmountMxn", "Monto Total Consolidado", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("DisbursementBankClabe", "Cuenta CLABE Dispersión", "string", null, true, "center"),
        new BrowserColumnDto("ConsolidatedAtUtc", "Fecha Consolidación", "datetime", "{0:yyyy-MM-dd}", true, "center"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Folio u Operador", "text")
        }
        },
        storedProcedure: "stp_ViaticosUnirSolicitudes_List"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "evidencias-digitales-grid",
        Title = "Repositorio Centralizado de Evidencias Digitales y Acuses",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("ModuleName", "Módulo", "string", null, true, "center"),
        new BrowserColumnDto("AssociatedRecordFolio", "Folio Registro", "string", null, true, "center"),
        new BrowserColumnDto("FileName", "Nombre Archivo", "string", null, true, "left"),
        new BrowserColumnDto("FileExtension", "Ext", "string", null, true, "center"),
        new BrowserColumnDto("FileSizeBytes", "Tamaño (Bytes)", "number", "#,##0", true, "right"),
        new BrowserColumnDto("DocumentCategory", "Categoría", "string", null, true, "center"),
        new BrowserColumnDto("CreatedAtUtc", "Fecha Carga", "datetime", "{0:yyyy-MM-dd HH:mm}", true, "center"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Folio, Archivo o Módulo", "text")
        }
        },
        storedProcedure: "stp_EvidenciasDigitales_List"
        );
    }
}
