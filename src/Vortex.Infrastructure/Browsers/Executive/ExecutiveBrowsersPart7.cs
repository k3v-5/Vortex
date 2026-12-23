using System;
using Vortex.Application.Features.Browsers.DTOs;

namespace Vortex.Infrastructure.Browsers.Executive;

public static class ExecutiveBrowsersPart7
{
    public static void Register(BrowserRegistrationCallback registerBrowser)
    {
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-reporte-seguimiento-maquinaria",
        Title = "Navegador y Reporte de Seguimiento de Maquinaria y Equipo Especial",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID Maquinaria", "number"),
        new("CodigoEquipo", "Código Equipo", "string"),
        new("Descripcion", "Descripción Maquinaria", "string"),
        new("UbicacionActual", "Ubicación / Patio", "string"),
        new("Horometro", "Horómetro Actual", "number"),
        new("AsignadoA", "Frente de Trabajo / Viaje", "string"),
        new("OperadorResponsable", "Operador Responsable", "string"),
        new("EstatusMantenimiento", "Estatus Mantenimiento", "string")
        },
        Filters = new List<BrowserFilterDto>
        {
        new BrowserFilterDto("CodigoEquipo", "Código de Equipo", "string"),
        new BrowserFilterDto("UbicacionActual", "Ubicación / Patio", "string")
        }
        },
        storedProcedure: "stp_SeguimientoMaquinaria_Select"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-reporte-adjuntos-de-entregas",
        Title = "Auditoría de Soportes de Entrega POD y Acuses Sellados",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID POD", "number"),
        new("TripFolio", "Bitácora", "string"),
        new("DocumentType", "Tipo Documento", "string"),
        new("FileName", "Nombre Archivo", "string"),
        new("HasCustomerStamp", "Sello Cliente", "boolean"),
        new("HasCustomerSignature", "Firma Recibido", "boolean"),
        new("HasPhysicalDocumentReceived", "Entregado Físico", "boolean"),
        new("Status", "Estatus Dictamen", "string"),
        new("ValidatedBy", "Auditor", "string"),
        new("CreatedAtUtc", "Fecha Carga", "datetime")
        },
        Filters = new List<BrowserFilterDto>
        {
        new("filtro", "Búsqueda Rápida", "string"),
        new("Bitacora", "Bitácora", "string"),
        new("Status", "Estatus", "string")
        }
        },
        storedProcedure: "stp_DoctosSoporteEntrega_Consultar_V3"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "abc-usuarios-distribuidores",
        Title = "Usuarios y Credenciales de Acceso a Portal de Concesionarios",
        Columns = new List<BrowserColumnDto>
        {
        new("ID", "ID Usuario", "number"),
        new("Distribuidor", "Distribuidor", "string"),
        new("Usuario", "Usuario Portal", "string"),
        new("Email", "Correo Notificaciones", "string"),
        new("Rol", "Rol Operativo", "string"),
        new("AccesoPortal", "Acceso Habilitado", "boolean"),
        new("UltimoAcceso", "Último Acceso", "date")
        },
        Filters = new List<BrowserFilterDto>
        {
        new("filtro", "Búsqueda Rápida", "string"),
        new("Distribuidor", "Distribuidor", "string"),
        new("AccesoPortal", "Acceso Activo", "boolean")
        }
        },
        storedProcedure: "stp_UsuariosDistribuidores_Brw"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "brw-pricing-parameters-system",
        Title = "Catálogo de Parámetros de Pricing del Sistema",
        AllowExport = true,
        Columns = new List<BrowserColumnDto>
        {
        new("Code", "Código", "string"),
        new("Name", "Nombre Parámetro", "string"),
        new("UnitOfMeasure", "UM", "string"),
        new("CurrentValue", "Valor Actual", "currency"),
        new("AddLoadingCost", "Costo Carga", "currency"),
        new("AddUnloadingCost", "Costo Descarga", "currency"),
        new("DivideRouteKm", "Divisor KM", "number"),
        new("IsMandatory", "Obligatorio", "boolean"),
        new("IsActive", "Activo", "boolean")
        },
        Filters = new List<BrowserFilterDto>
        {
        new("filtro", "Buscar Parámetro", "string")
        }
        },
        storedProcedure: "stp_e_Parametros_Sistema_Pricing_Brw_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "brw-pricing-permission-ro",
        Title = "Matriz de Permisos y Autorizaciones de Descuento",
        AllowExport = true,
        Columns = new List<BrowserColumnDto>
        {
        new("UserName", "Usuario", "string"),
        new("UserRole", "Rol", "string"),
        new("MaxDiscountPercentageAllowed", "Descuento Máx (%)", "number"),
        new("MinProfitMarginPercentageRequired", "Margen Mín (%)", "number"),
        new("MaxCreditDaysAllowed", "Días Crédito Máx", "number"),
        new("RequiresDualApproval", "Doble Aprobación", "boolean")
        },
        Filters = new List<BrowserFilterDto>
        {
        new("filtro", "Buscar Usuario / Rol", "string")
        }
        },
        storedProcedure: "stp_e_pricing_permisos_autorizacion_Brw_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "brw-pricing-notes",
        Title = "Bitácora de Notas Comerciales y Condiciones de Cotización",
        AllowExport = true,
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("NoteText", "Contenido de Nota", "string"),
        new("CreatedBy", "Registrado Por", "string"),
        new("CreatedAtUtc", "Fecha Registro", "date")
        },
        Filters = new List<BrowserFilterDto>
        {
        new("filtro", "Buscar en Notas", "string")
        }
        },
        storedProcedure: "stp_e_pricing_notas_Brw_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "brw-config-id-grupo-whatsapp-por-reglas-usuario",
        Title = "Configuración de Grupos WhatsApp por Reglas de Usuario y Operación",
        AllowExport = true,
        Columns = new List<BrowserColumnDto>
        {
        new("IdRegla", "ID Regla", "number"),
        new("NombreRegla", "Regla de Disparo", "string"),
        new("IdGrupoWhatsApp", "ID Grupo WhatsApp", "string"),
        new("EventoDisparador", "Evento Operativo", "string"),
        new("Destinatarios", "Destinatarios", "string"),
        new("Activo", "Estatus", "boolean")
        },
        Filters = new List<BrowserFilterDto>
        {
        new("filtro", "Buscar Regla / Grupo / Evento", "string")
        }
        },
        storedProcedure: "stp_ConfigGrupoWhatsApp_ReglasUsuario_Select"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "brw-notificaciones",
        Title = "Bitácora Central de Notificaciones y Alertas Operativas a Terminales",
        AllowExport = true,
        Columns = new List<BrowserColumnDto>
        {
        new("IdNotificacion", "ID Notificación", "number"),
        new("Canal", "Canal de Envío", "string"),
        new("Destinatario", "Destinatario / Terminal", "string"),
        new("Titulo", "Título", "string"),
        new("Mensaje", "Contenido Mensaje", "string"),
        new("EstatusEnvio", "Estatus Envío", "string"),
        new("FechaEnvio", "Fecha / Hora Envío", "date")
        },
        Filters = new List<BrowserFilterDto>
        {
        new("filtro", "Buscar Notificación / Destinatario", "string"),
        new("canal", "Canal (WhatsApp/Push/SMS)", "string"),
        new("fechaInicio", "Fecha Inicio", "date"),
        new("fechaFin", "Fecha Fin", "date")
        }
        },
        storedProcedure: "stp_Notificaciones_Browser_Select"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "brw-reporte-apoyos",
        Title = "Reporte y Bitácora de Apoyos Económicos y Fondos Sindicales",
        AllowExport = true,
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("FolioApoyo", "Folio Apoyo", "string"),
        new("Colaborador", "Colaborador Beneficiario", "string"),
        new("TipoApoyo", "Tipo de Apoyo", "string"),
        new("MontoAprobado", "Monto Aprobado", "currency"),
        new("DescuentoMensual", "Recuperación Mensual", "currency"),
        new("Recuperado", "Total Recuperado", "currency"),
        new("SaldoPendiente", "Saldo Pendiente", "currency"),
        new("EsFondoPerdido", "Fondo Perdido", "boolean"),
        new("FechaAprobacion", "Fecha Aprobación", "date"),
        new("Estatus", "Estatus", "string")
        },
        Filters = new List<BrowserFilterDto>
        {
        new("filtro", "Buscar Colaborador / Folio", "string"),
        new("tipoApoyo", "Tipo de Apoyo", "string"),
        new("estatus", "Estatus Apoyo", "string")
        }
        },
        storedProcedure: "stp_ReporteApoyos_Browser_Select_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "brw-reporte-convenios-apoyos",
        Title = "Reporte de Convenios de Apoyos y Descuentos Operativos",
        AllowExport = true,
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("FolioConvenio", "Folio Convenio", "string"),
        new("Operador", "Operador", "string"),
        new("ConceptoApoyo", "Concepto de Descuento", "string"),
        new("MontoTotal", "Importe Total", "currency"),
        new("AbonoAplicado", "Abonos Realizados", "currency"),
        new("SaldoInsoluto", "Saldo Insoluto", "currency"),
        new("FechaConvenio", "Fecha Convenio", "date"),
        new("Estatus", "Estatus", "string")
        },
        Filters = new List<BrowserFilterDto>
        {
        new("filtro", "Buscar Folio / Operador", "string"),
        new("estatus", "Estatus Convenio", "string")
        }
        },
        storedProcedure: "stp_ReporteConveniosApoyos_Browser_Select_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "brw-bitacora-cancelacion",
        Title = "Bitácora de Cancelaciones, Excepciones y Dictámenes Operativos",
        AllowExport = true,
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("TripMasterLogId", "Bitácora ID", "number"),
        new("CancellationReason", "Motivo Cancelación", "string"),
        new("CancellationDateUtc", "Fecha Cancelación", "date"),
        new("PenaltyAmount", "Penalización", "currency"),
        new("IsCustomerPenalized", "Penaliza Cliente", "boolean"),
        new("Status", "Estatus Dictamen", "string")
        },
        Filters = new List<BrowserFilterDto>
        {
        new("filtro", "Buscar Motivo / Observaciones", "string"),
        new("status", "Estatus Dictamen", "string")
        }
        },
        storedProcedure: "stp_Bitacora_Cancelacion_Select"
        );
    }
}
