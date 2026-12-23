using System;
using Vortex.Application.Features.Browsers.DTOs;

namespace Vortex.Infrastructure.Browsers.Logistics;

public static class LogisticsBrowsersPart5
{
    public static void Register(BrowserRegistrationCallback registerBrowser)
    {
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "abc-tipo-cierre-viaje",
        Title = "Catálogo Maestro de Tipos de Cierre de Viaje",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("Code", "Código", "string", null, true, "center"),
        new BrowserColumnDto("Name", "Nombre de Cierre", "string", null, true),
        new BrowserColumnDto("Description", "Descripción", "string", null, true),
        new BrowserColumnDto("RequiresSupervisorApproval", "Requiere Supervisor", "boolean", null, true, "center"),
        new BrowserColumnDto("DeductsOperatingBonus", "Deduce Bono", "boolean", null, true, "center"),
        new BrowserColumnDto("IsActive", "Activo", "boolean", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Código o Nombre", "text")
        }
        },
        storedProcedure: "stp_TipoCierreViaje_List"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "detalle-gastos-extraordinarios",
        Title = "Registro Transaccional de Gastos Extraordinarios de Ruta",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("Folio", "Folio Gasto", "string", null, true, "center"),
        new BrowserColumnDto("ConceptName", "Concepto", "string", null, true),
        new BrowserColumnDto("DriverFullName", "Operador", "string", null, true),
        new BrowserColumnDto("TractorUnitCode", "Tracto", "string", null, true, "center"),
        new BrowserColumnDto("TripFolio", "Folio Viaje", "string", null, true, "center"),
        new BrowserColumnDto("Amount", "Importe ($)", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("ExpenseDateUtc", "Fecha Gasto", "date", "{0:yyyy-MM-dd}", true, "center"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center"),
        new BrowserColumnDto("AuthorizedBy", "Autorizado Por", "string", null, true)
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Folio, Operador o Concepto", "text"),
        new BrowserFilterDto("status", "Estatus", "text")
        }
        },
        storedProcedure: "stp_GastosExtraordinarios_Insert_6"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "reporte-gastos-extraordinarios",
        Title = "Reporte Histórico y Auditoría de Gastos de Ruta",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("Folio", "Folio Gasto", "string", null, true, "center"),
        new BrowserColumnDto("DriverFullName", "Operador", "string", null, true),
        new BrowserColumnDto("ConceptName", "Concepto", "string", null, true),
        new BrowserColumnDto("Amount", "Monto", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("ExpenseDateUtc", "Fecha", "date", "{0:yyyy-MM-dd}", true, "center"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center"),
        new BrowserColumnDto("AuthorizedBy", "Autorizador", "string", null, true),
        new BrowserColumnDto("ProofInvoiceUuid", "UUID Factura", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Folio u Operador", "text"),
        new BrowserFilterDto("status", "Estatus", "text")
        }
        },
        storedProcedure: "stp_ReporteGastosExtraordinarios_Select"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "comprobacion-gastos-ruta",
        Title = "Mesa de Comprobación de Viáticos y Gastos de Ruta (CFDI & RMF)",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("Folio", "Folio", "string", null, true, "center"),
        new BrowserColumnDto("DriverFullName", "Operador", "string", null, true),
        new BrowserColumnDto("TripFolio", "Viaje", "string", null, true, "center"),
        new BrowserColumnDto("ConceptName", "Concepto", "string", null, true),
        new BrowserColumnDto("Amount", "Importe Comprobado", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("ProofTicketReference", "Ticket / Referencia", "string", null, true),
        new BrowserColumnDto("ProofInvoiceUuid", "UUID SAT", "string", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Folio o Operador", "text"),
        new BrowserFilterDto("status", "Estatus", "text")
        }
        },
        storedProcedure: "stp_ComprobacionGastos_Select"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "bitacoras-despacho-operativo",
        Title = "Mesa de Control de Despacho Operativo y Bitácoras de Tráfico",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("DispatchFolio", "Folio Despacho", "string", null, true, "center"),
        new BrowserColumnDto("FreightOrderFolio", "Pedido de Carga", "string", null, true, "center"),
        new BrowserColumnDto("AssignmentOrderFolio", "Asignación", "string", null, true, "center"),
        new BrowserColumnDto("DriverFullName", "Operador", "string", null, true),
        new BrowserColumnDto("TractorUnitCode", "Tracto", "string", null, true, "center"),
        new BrowserColumnDto("Trailer1Code", "Remolque 1", "string", null, true, "center"),
        new BrowserColumnDto("RouteOrigin", "Origen", "string", null, true),
        new BrowserColumnDto("RouteDestination", "Destino", "string", null, true),
        new BrowserColumnDto("ScheduledDepartureUtc", "Salida Programada", "date", "{0:yyyy-MM-dd HH:mm}", true, "center"),
        new BrowserColumnDto("Status", "Estatus Despacho", "string", null, true, "center"),
        new BrowserColumnDto("SecuritySealVerificationHash", "Sello Integridad", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Folio, Operador o Unidad", "text"),
        new BrowserFilterDto("status", "Estatus", "text")
        }
        },
        storedProcedure: "stp_masterBitacorasConsulta_v12"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "bitacoras-despacho-avanzado",
        Title = "Mesa de Despacho Avanzado y Validación de Carta Porte Fiscal",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("DispatchFolio", "Folio Despacho", "string", null, true, "center"),
        new BrowserColumnDto("FreightOrderFolio", "Pedido Carga", "string", null, true, "center"),
        new BrowserColumnDto("DriverFullName", "Operador", "string", null, true),
        new BrowserColumnDto("TractorUnitCode", "Tracto", "string", null, true, "center"),
        new BrowserColumnDto("RouteOrigin", "Origen", "string", null, true),
        new BrowserColumnDto("RouteDestination", "Destino", "string", null, true),
        new BrowserColumnDto("CartaPorteUuid", "UUID Carta Porte", "string", null, true, "center"),
        new BrowserColumnDto("IsCartaPorteStamped", "Timbrada SAT", "boolean", null, true, "center"),
        new BrowserColumnDto("RequiresStampBeforeDispatch", "Timbrado Obligatorio", "boolean", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center"),
        new BrowserColumnDto("DepartureCheckOk", "Listo Salida", "boolean", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Folio o UUID", "text"),
        new BrowserFilterDto("status", "Estatus", "text")
        }
        },
        storedProcedure: "stp_bitacoraDespachable"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "documentos-despacho-viaje",
        Title = "Expediente de Documentación Obligatoria Previa a Salida",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("DispatchFolio", "Folio Despacho", "string", null, true, "center"),
        new BrowserColumnDto("DocumentCode", "Código Documento", "string", null, true, "center"),
        new BrowserColumnDto("DocumentName", "Documento", "string", null, true),
        new BrowserColumnDto("DocumentType", "Tipo", "string", null, true, "center"),
        new BrowserColumnDto("IsMandatory", "Obligatorio", "boolean", null, true, "center"),
        new BrowserColumnDto("IsApproved", "Aprobado", "boolean", null, true, "center"),
        new BrowserColumnDto("VerifiedByUser", "Verificado Por", "string", null, true),
        new BrowserColumnDto("VerificationDateUtc", "Fecha Verificación", "date", "{0:yyyy-MM-dd HH:mm}", true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Documento o Folio", "text"),
        new BrowserFilterDto("documentType", "Tipo Documento", "text")
        }
        },
        storedProcedure: "stp_ReporteDocumentosDespacho_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "configuracion-documentos-despacho",
        Title = "Matriz de Configuración de Documentos por Cliente y Tipo de Viaje",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("DocumentCode", "Código", "string", null, true, "center"),
        new BrowserColumnDto("DocumentName", "Nombre Documento", "string", null, true),
        new BrowserColumnDto("DocumentType", "Tipo", "string", null, true, "center"),
        new BrowserColumnDto("ApplicableTripType", "Tipo de Viaje", "string", null, true, "center"),
        new BrowserColumnDto("IsMandatory", "Obligatorio", "boolean", null, true, "center"),
        new BrowserColumnDto("RequiresPhysicalSignature", "Firma Física", "boolean", null, true, "center"),
        new BrowserColumnDto("IsActive", "Activo", "boolean", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Nombre o Código", "text"),
        new BrowserFilterDto("tripType", "Tipo Viaje", "text")
        }
        },
        storedProcedure: "stp_ConfiguracionDocumentosDespacho_v2"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "autorizacion-pedidos-despacho",
        Title = "Mesa de Autorización y Liberación de Pedidos para Despacho",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("DispatchFolio", "Folio Despacho", "string", null, true, "center"),
        new BrowserColumnDto("FreightOrderFolio", "Pedido Carga", "string", null, true, "center"),
        new BrowserColumnDto("AssignmentOrderFolio", "Asignación", "string", null, true, "center"),
        new BrowserColumnDto("CustomerName", "Cliente", "string", null, true),
        new BrowserColumnDto("DriverFullName", "Operador", "string", null, true),
        new BrowserColumnDto("TractorUnitCode", "Tracto", "string", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center"),
        new BrowserColumnDto("AuthorizedByUser", "Autorizado Por", "string", null, true),
        new BrowserColumnDto("AuthorizationDateUtc", "Fecha Autorización", "date", "{0:yyyy-MM-dd HH:mm}", true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Folio, Cliente u Operador", "text"),
        new BrowserFilterDto("status", "Estatus", "text")
        }
        },
        storedProcedure: "stp_AutorizacionPedidosDespacho_v3"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "abc-salida-express",
        Title = "Registro y Control de Salidas Express de Patio con Sellos de Seguridad",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("ExitTicketFolio", "Folio Ticket Salida", "string", null, true, "center"),
        new BrowserColumnDto("DispatchFolio", "Folio Despacho", "string", null, true, "center"),
        new BrowserColumnDto("TractorUnitCode", "Tracto", "string", null, true, "center"),
        new BrowserColumnDto("Trailer1Code", "Remolque 1", "string", null, true, "center"),
        new BrowserColumnDto("DriverFullName", "Operador", "string", null, true),
        new BrowserColumnDto("ActualExitTimeUtc", "Hora Salida Real", "date", "{0:yyyy-MM-dd HH:mm}", true, "center"),
        new BrowserColumnDto("DepartureOdometerKm", "Odómetro Salida (Km)", "number", "{0:N0}", true, "right"),
        new BrowserColumnDto("SecuritySeal1", "Sello Fiscal 1", "string", null, true, "center"),
        new BrowserColumnDto("SecuritySeal2", "Sello Fiscal 2", "string", null, true, "center"),
        new BrowserColumnDto("GateOfficerUser", "Oficial de Caseta", "string", null, true)
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Folio, Tracto u Operador", "text"),
        new BrowserFilterDto("tractorCode", "Tracto", "text")
        }
        },
        storedProcedure: "stp_SalidaExpress_Guardar_v1"
        );
    }
}
