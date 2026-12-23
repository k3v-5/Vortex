using System;
using Vortex.Application.Features.Browsers.DTOs;

namespace Vortex.Infrastructure.Browsers.Master;

public static class MasterBrowsersPart6
{
    public static void Register(BrowserRegistrationCallback registerBrowser)
    {
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "brw-pricing-mail",
        Title = "Bandeja de Envíos y Solicitudes de Cotización por Correo",
        AllowExport = true,
        Columns = new List<BrowserColumnDto>
        {
        new("Folio", "Folio Cotización", "string"),
        new("RecipientEmail", "Destinatario", "string"),
        new("CustomerName", "Cliente", "string"),
        new("SentStatus", "Estatus Envío", "string"),
        new("SentAtUtc", "Fecha Envío", "date")
        },
        Filters = new List<BrowserFilterDto>
        {
        new("filtro", "Buscar Correo / Cliente", "string")
        }
        },
        storedProcedure: "stp_e_pricing_BandejaCorreo_Brw_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "abc-tripulacion-team",
        Title = "Catálogo y Padrón de Tripulaciones Team Driving",
        AllowExport = true,
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("TeamCode", "Código Team", "string"),
        new("Name", "Nombre Cuadrilla", "string"),
        new("TractorEco", "Tractor", "string"),
        new("Operador1", "Operador Titular (Driver 1)", "string"),
        new("Operador2", "Operador Copiloto (Driver 2)", "string"),
        new("Remolque1", "Remolque 1", "string"),
        new("Remolque2", "Remolque 2", "string"),
        new("Dolly", "Dolly", "string"),
        new("Status", "Estatus", "string")
        },
        Filters = new List<BrowserFilterDto>
        {
        new("filtro", "Buscar Cuadrilla / Tractor / Operador", "string"),
        new("estatus", "Estatus", "string")
        }
        },
        storedProcedure: "stp_Team_Browser_Select_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "abc-insumos",
        Title = "Catálogo Maestro de Insumos, Repuestos y Consumibles",
        AllowExport = true,
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("ItemCode", "Código Insumo", "string"),
        new("Name", "Descripción del Insumo", "string"),
        new("Category", "Categoría", "string"),
        new("UnitOfMeasure", "U.M.", "string"),
        new("CurrentStock", "Stock Actual", "number"),
        new("MinimumStock", "Stock Mínimo", "number"),
        new("AverageCost", "Costo Promedio", "currency"),
        new("IsActive", "Activo", "boolean")
        },
        Filters = new List<BrowserFilterDto>
        {
        new("filtro", "Buscar Código / Nombre", "string"),
        new("category", "Categoría Insumo", "string")
        }
        },
        storedProcedure: "stp_Insumos_Browser_Select_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "abc-insumos-tarea",
        Title = "Insumos y Repuestos Asignados a Tareas Operativas",
        AllowExport = true,
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("TaskCode", "Código Tarea", "string"),
        new("ItemCode", "Código Insumo", "string"),
        new("ItemName", "Descripción", "string"),
        new("QuantityRequired", "Cantidad Requerida", "number"),
        new("UnitOfMeasure", "U.M.", "string"),
        new("IsMandatory", "Obligatorio", "boolean")
        },
        Filters = new List<BrowserFilterDto>
        {
        new("filtro", "Buscar Tarea / Insumo", "string")
        }
        },
        storedProcedure: "stp_InsumosTarea_Browser_Select_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "abc-deducciones-por-grupo",
        Title = "Deducciones Programadas Asignadas por Grupo Laboral",
        AllowExport = true,
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("DeductionCode", "Concepto", "string"),
        new("TargetGroup", "Grupo Laboral", "string"),
        new("RuleType", "Tipo Regla", "string"),
        new("RateValue", "Valor Descuento", "number"),
        new("MaxCapAmount", "Tope ($)", "currency"),
        new("Periodicity", "Periodicidad", "string"),
        new("IsActive", "Activo", "boolean")
        },
        Filters = new List<BrowserFilterDto>
        {
        new("filtro", "Buscar Concepto / Grupo", "string"),
        new("targetGroup", "Grupo Laboral", "string")
        }
        },
        storedProcedure: "stp_SelectDeduccionesPorGrupo"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "abc-deducciones-porcentaje-grupo",
        Title = "Reglas Porcentuales de Descuento por Grupo Laboral",
        AllowExport = true,
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("DeductionCode", "Concepto", "string"),
        new("TargetGroup", "Grupo", "string"),
        new("RateValue", "Porcentaje (%)", "number"),
        new("MaxCapAmount", "Tope ($)", "currency"),
        new("IsActive", "Activo", "boolean")
        },
        Filters = new List<BrowserFilterDto>
        {
        new("filtro", "Buscar Concepto / Grupo", "string")
        }
        },
        storedProcedure: "stp_SelectDeduccionesGrupoPorcentaje"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-autorizar-viaticos",
        Title = "Aprobación y Dispersión de Solicitudes de Viáticos",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("Folio", "Folio Viático", "string"),
        new("EmployeeFullName", "Beneficiario", "string"),
        new("TripFolio", "Viaje", "string"),
        new("RequestedAmount", "Solicitado ($)", "currency"),
        new("DisbursedAmount", "Dispersado ($)", "currency"),
        new("Status", "Estatus", "string")
        },
        Filters = new List<BrowserFilterDto>
        {
        new("filtro", "Buscar Folio / Viaje", "string"),
        new("status", "Estatus", "string")
        }
        },
        storedProcedure: "stp_AutorizarViaticos_List"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-viaticos-pendientes-revision",
        Title = "Comprobaciones en Cola de Auditoría",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("Folio", "Folio Viático", "string"),
        new("EmployeeFullName", "Operador", "string"),
        new("VerifiedAmount", "Monto a Revisar ($)", "currency"),
        new("VoucherCount", "Comprobantes Adjuntos", "number"),
        new("Status", "Estatus", "string")
        },
        Filters = new List<BrowserFilterDto>
        {
        new("filtro", "Buscar Folio / Operador", "string")
        }
        },
        storedProcedure: "stp_ViaticosPendientesRevision_List"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-viaticos-unir-solicitudes",
        Title = "Consola de Fusión y Consolidación de Viáticos",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("BatchFolio", "Folio Lote Fusión", "string"),
        new("EmployeeFullName", "Operador", "string"),
        new("ConsolidatedRequestsCount", "Solicitudes Unidas", "number"),
        new("TotalVerifiedAmount", "Total Consolidado ($)", "currency"),
        new("Status", "Estatus Lote", "string"),
        new("CreatedAtUtc", "Fecha Consolidación", "date")
        },
        Filters = new List<BrowserFilterDto>
        {
        new("filtro", "Buscar Lote / Operador", "string")
        }
        },
        storedProcedure: "stp_ViaticosUnirSolicitudes_List"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "evidencias-entrega-grid",
        Title = "Bóveda Digital de Evidencias de Entrega (e-POD) y Acuses",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("Folio", "Folio e-POD", "string"),
        new("ShippingOrderFolio", "Orden Embarque", "string"),
        new("CommercialAccountName", "Cliente / Proveedor", "string"),
        new("EvidenceType", "Tipo Documento", "string"),
        new("ReceivedByName", "Recibido Por", "string"),
        new("DeliveredAtUtc", "Fecha Entrega", "datetime"),
        new("Sha256Checksum", "Firma Criptográfica Integridad", "string"),
        new("IsVerified", "Verificado", "string")
        }
        },
        storedProcedure: "stp_EvidenciasEntrega_List"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "solicitud-autorizacion-nuevos-cargos-grid",
        Title = "Solicitudes y Autorizaciones de Nuevos Cargos Adicionales a Pedidos",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("Folio", "Folio Solicitud", "string"),
        new("FreightOrderFolio", "Folio Pedido", "string"),
        new("CommercialAccountName", "Cliente", "string"),
        new("ChargeConceptName", "Concepto Cargo", "string"),
        new("RequestedAmount", "Monto Solicitado ($)", "number"),
        new("Currency", "Moneda", "string"),
        new("Status", "Estatus Aprobación", "string"),
        new("RequestedBy", "Solicitante", "string"),
        new("AuthorizedBy", "Autorizado Por", "string"),
        new("AuthorizedAtUtc", "Fecha Autorización", "datetime")
        }
        },
        storedProcedure: "stp_SolicitudAutorizacionNuevosCargosPedido_List_v1"
        );
    }
}
