using System;
using Vortex.Application.Features.Browsers.DTOs;

namespace Vortex.Infrastructure.Browsers.Executive;

public static class ExecutiveBrowsersPart8
{
    public static void Register(BrowserRegistrationCallback registerBrowser)
    {
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "brw-relacion-pedido-bitacora",
        Title = "Relación y Consolidación de Pedidos en Bitácora Operativa",
        AllowExport = true,
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("TripMasterLogId", "Bitácora ID", "number"),
        new("CustomerOrderId", "Pedido Cliente ID", "number"),
        new("CustomerName", "Razón Social Cliente", "string"),
        new("DistributorCode", "Código Distribuidor", "string"),
        new("DeliverySequence", "Secuencia Entrega", "number"),
        new("GrossWeightKg", "Peso Bruto (KG)", "number"),
        new("DeliveryStatus", "Estatus Entrega", "string")
        },
        Filters = new List<BrowserFilterDto>
        {
        new("filtro", "Buscar Pedido / Cliente", "string"),
        new("deliveryStatus", "Estatus Entrega", "string")
        }
        },
        storedProcedure: "stp_RelacionaPedidosABitacora_Select_v1"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "revision-comprobantes-viaticos",
        Title = "Mesa de Control y Revisión Operativa de Comprobantes",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("DocumentFolio", "Folio Doc", "string"),
        new("SupplierName", "Emisor", "string"),
        new("ExpenseCategory", "Concepto", "string"),
        new("NetTotalAmount", "Monto Neto ($)", "currency"),
        new("ImmediateBossAuditor", "Revisor Operativo", "string"),
        new("Status", "Estatus Revisión", "string")
        },
        Filters = new List<BrowserFilterDto>
        {
        new("filtro", "Buscar Emisor / Folio", "string"),
        new("status", "Estatus", "string")
        }
        },
        storedProcedure: "stp_RevisionComprobantesViaticos_List"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-historico-comprobantes-viaticos",
        Title = "Historial y Trazabilidad de Comprobaciones Dictaminadas",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("Folio", "Folio", "string"),
        new("EmployeeFullName", "Operador", "string"),
        new("VerifiedAmount", "Monto Finiquitado ($)", "currency"),
        new("VerificationDate", "Fecha Finiquito", "date"),
        new("AuthorizedByName", "Auditado Por", "string"),
        new("Status", "Estatus Final", "string")
        },
        Filters = new List<BrowserFilterDto>
        {
        new("filtro", "Buscar Histórico", "string")
        }
        },
        storedProcedure: "stp_HistoricoComprobantesViaticos_List"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "portal-usuarios-grid",
        Title = "Usuarios y Credenciales de Acceso a Portales B2B",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("CommercialAccountName", "Cuenta Comercial", "string"),
        new("Username", "Usuario", "string"),
        new("FullName", "Nombre Completo", "string"),
        new("Email", "Correo Electrónico", "string"),
        new("Role", "Rol Portal", "string"),
        new("IsActive", "Activo", "string"),
        new("MustChangePasswordOnNextLogin", "Cambio Contraseña", "string"),
        new("LastLoginAtUtc", "Último Acceso", "datetime")
        }
        },
        storedProcedure: "stp_PortalUsuarios_List"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "edis-recibidos-grid",
        Title = "Monitor de Lotes EDI y Archivos de Intercambio SOIS Recibidos",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("BatchFolio", "Folio Lote", "string"),
        new("TradingPartnerCode", "Socio EDI", "string"),
        new("TradingPartnerName", "Razón Social Socio", "string"),
        new("TransactionType", "Tipo Transacción", "string"),
        new("OriginalFileName", "Archivo Original", "string"),
        new("TotalRecordsCount", "Total Registros", "number"),
        new("SuccessfulOrdersGeneratedCount", "Pedidos Generados", "number"),
        new("ErrorRecordsCount", "Errores", "number"),
        new("Status", "Estatus Lote", "string"),
        new("IngestionTimestampUtc", "Fecha Ingestión", "datetime")
        }
        },
        storedProcedure: "stp_EDISRecibidos_List_v1"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "reporte-historial-clinico-grid",
        Title = "Reporte Clínico Integral de Salud Laboral",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("WorkerEmployeeNumber", "No. Empleado", "string"),
        new("WorkerFullName", "Colaborador", "string"),
        new("EvaluationDate", "Fecha", "date"),
        new("BloodType", "Grupo Sanguíneo", "string"),
        new("SystolicPressure", "Sistólica", "number"),
        new("DiastolicPressure", "Diastólica", "number"),
        new("HeartRateBpm", "FC (lpm)", "number"),
        new("ClinicalDiagnosis", "Diagnóstico Clínico", "string"),
        new("MedicalObservations", "Observaciones", "string")
        }
        },
        storedProcedure: "stp_HistorialMedico_ReporteImprimir_v2"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "reporte-consultar-documentos-iso-grid",
        Title = "Consulta y Auditoría Avanzada de Documentación ISO",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("IsoCode", "Código ISO", "string"),
        new("DocumentTitle", "Documento", "string"),
        new("PreparedByWorkerName", "Elaboró", "string"),
        new("ReviewedByWorkerName", "Revisó", "string"),
        new("ApprovedByWorkerName", "Aprobó", "string"),
        new("ArchiveLocationName", "Ubicación Archivo", "string"),
        new("RetentionTimeName", "Tiempo Retención", "string"),
        new("DigitalFileSha256Hash", "Hash Integridad", "string")
        }
        },
        storedProcedure: "stp_ReporteConsultarDocumentosISO2_v2"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "archivo-retencion-iso-grid",
        Title = "Control de Retención y Custodia Normativa ISO",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("Code", "Código", "string"),
        new("Name", "Tiempo de Retención", "string"),
        new("Description", "Criterio de Conservación", "string"),
        new("Status", "Estatus", "string")
        }
        },
        storedProcedure: "stp_TiempoRetencion_list_v2"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "catalogo-jerarquias-iso-grid",
        Title = "Jerarquías y Niveles de Documentación Normativa ISO",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("Code", "Código", "string"),
        new("Name", "Nivel Jerárquico", "string"),
        new("Description", "Alcance en el SGC", "string"),
        new("Status", "Estatus", "string")
        }
        },
        storedProcedure: "stp_JerarquiaDocumentosISO_List_v2"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "permisos-grupos-usuarios-grid",
        Title = "Matriz de Permisos de Grupos y Usuarios",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("UserId", "ID Usuario", "number"),
        new("UserLogin", "Usuario", "string"),
        new("UserGroupOrRole", "Grupo / Rol", "string"),
        new("CanApproveDocumentReleases", "Aprobar Liberación", "boolean"),
        new("CanAuthorizeDocumentArchival", "Autorizar Archivo", "boolean"),
        new("CanPrintUncontrolledCopies", "Imprimir No Controladas", "boolean"),
        new("CanAuthorizePricingDiscount", "Autorizar Descuento", "boolean"),
        new("MaxDiscountPercentageAuthorized", "Máx Descuento %", "number"),
        new("Status", "Estatus", "string")
        }
        },
        storedProcedure: "stp_PermisosGruposUsuarios_List_v2"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "configuracion-web-control-dinamicos-grid",
        Title = "Configuración Global de Controles Web Dinámicos",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("ScreenKey", "Clave Pantalla", "string"),
        new("ControlOrColumnId", "Control / Columna", "string"),
        new("LabelOverride", "Etiqueta Personalizada", "string"),
        new("IsVisible", "Visible", "boolean"),
        new("IsReadOnly", "Solo Lectura", "boolean"),
        new("IsRequired", "Obligatorio", "boolean"),
        new("DisplayOrder", "Orden Visual", "number")
        }
        },
        storedProcedure: "stp_ConfiguracionWebControlDinamicos_List_v2"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "configuracion-web-control-usuario-grid",
        Title = "Configuraciones Dinámicas y Grids Personalizados por Usuario",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("UserId", "ID Usuario", "number"),
        new("ScreenKey", "Clave Pantalla", "string"),
        new("ControlOrColumnId", "Control / Columna", "string"),
        new("LabelOverride", "Etiqueta Personalizada", "string"),
        new("IsVisible", "Visible", "boolean"),
        new("IsReadOnly", "Solo Lectura", "boolean"),
        new("DisplayOrder", "Orden Visual", "number"),
        new("UserSpecificPreferencesJson", "Preferencias JSON", "string")
        }
        },
        storedProcedure: "stp_ConfiguracionWebControlDinamicosPorUsuario_List_v2"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "ubicaciones-archivo-iso-grid",
        Title = "Bóvedas y Ubicaciones Físicas y Digitales de Archivo ISO",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("LocationCode", "Código Ubicación", "string"),
        new("LocationName", "Nombre Bóveda / Ubicación", "string"),
        new("VaultRoomOrPath", "Sala / Ruta Digital", "string"),
        new("ClassificationTier", "Nivel Clasificación", "string"),
        new("PhysicalCapacityBoxes", "Capacidad Cajas", "number"),
        new("IsFireProofProtected", "Protección Ignífuga", "boolean"),
        new("IsAccessRestricted", "Acceso Restringido", "boolean"),
        new("CustodianWorkerName", "Custodio Responsable", "string")
        }
        },
        storedProcedure: "stp_DocumentosISOArchivarEn_List_v2"
        );
    }
}
