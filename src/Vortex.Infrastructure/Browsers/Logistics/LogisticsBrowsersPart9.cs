using System;
using Vortex.Application.Features.Browsers.DTOs;

namespace Vortex.Infrastructure.Browsers.Logistics;

public static class LogisticsBrowsersPart9
{
    public static void Register(BrowserRegistrationCallback registerBrowser)
    {
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-reporte-autorizacion-anticipo-proveedor",
        Title = "Historial de Autorizaciones de Anticipos a Fleteros",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("ID", "ID Solicitud", "number", null, true, "center"),
        new BrowserColumnDto("Folio", "Folio Solicitud", "string", null, true, "center"),
        new BrowserColumnDto("Proveedor", "Razón Social Proveedor", "string", null, true, "left"),
        new BrowserColumnDto("Importe", "Importe Autorizado", "number", "$#,##0.00", true, "right"),
        new BrowserColumnDto("FechaSolicitud", "Fecha Solicitud", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("UsuarioAutoriza", "Autorizado Por", "string", null, true, "left"),
        new BrowserColumnDto("FechaAutoriza", "Fecha Autorización", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("Estatus", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("idProveedor", "ID Proveedor", "number"),
        new BrowserFilterDto("Ffecha1", "Fecha Desde", "date"),
        new BrowserFilterDto("Ffecha2", "Fecha Hasta", "date")
        }
        },
        storedProcedure: "stp_Reporte_SolicitudAnticiposProveedores_Select"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-dispersion-viajes",
        Title = "Mesa de Dispersión de Viajes a Proveedores y Permisionarios",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("IdPedido", "ID Pedido", "number", null, true, "center"),
        new BrowserColumnDto("LoadNumber", "Load Number / Ref", "string", null, true, "center"),
        new BrowserColumnDto("FechaCarga", "Fecha Carga", "datetime", "yyyy-MM-dd HH:mm", true, "center"),
        new BrowserColumnDto("FechaDescarga", "Fecha Descarga", "datetime", "yyyy-MM-dd HH:mm", true, "center"),
        new BrowserColumnDto("ProveedorDispersion", "Proveedor Asignado", "string", null, true, "left"),
        new BrowserColumnDto("Estatus", "Estatus Dispersión", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("IdPedido", "ID Pedido", "text"),
        new BrowserFilterDto("Convenio", "Convenio / Cliente", "text"),
        new BrowserFilterDto("TipoViaje", "Tipo Viaje", "text"),
        new BrowserFilterDto("Permisionario", "Proveedor Permisionario", "text"),
        new BrowserFilterDto("Estatus", "Estatus", "text")
        }
        },
        storedProcedure: "stp_DispersionViajes_List_v3"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-modifica-viaje-logistica",
        Title = "Modificación de Viajes en Tránsito y Logística",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("IdAsignacion", "ID Asignación", "number", null, true, "center"),
        new BrowserColumnDto("CartaPorte", "Carta Porte", "number", null, true, "center"),
        new BrowserColumnDto("IdPedido", "ID Pedido", "number", null, true, "center"),
        new BrowserColumnDto("Unidad", "Unidad", "string", null, true, "center"),
        new BrowserColumnDto("Bitacora", "Folio Bitácora", "string", null, true, "center"),
        new BrowserColumnDto("Operador", "Operador", "string", null, true, "left"),
        new BrowserColumnDto("Origen", "Origen", "string", null, true, "left"),
        new BrowserColumnDto("Destino", "Destino", "string", null, true, "left"),
        new BrowserColumnDto("Estatus", "Estatus de Viaje", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("CartaPorte", "Carta Porte", "text"),
        new BrowserFilterDto("IdPedido", "ID Pedido", "text"),
        new BrowserFilterDto("Unidad", "Unidad", "text"),
        new BrowserFilterDto("Bitacora", "Folio Bitácora", "text"),
        new BrowserFilterDto("Operador", "Operador", "text"),
        new BrowserFilterDto("Estatus", "Estatus", "text")
        }
        },
        storedProcedure: "stp_SeguimientoDeViajeLogistica_Actualiza_Fechas"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-modifica-fechas-viaje",
        Title = "Control de Tiempos y Fechas de Ruta de Viaje",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("id", "ID Bitácora", "number", null, true, "center"),
        new BrowserColumnDto("FolioBitacora", "Folio Bitácora", "string", null, true, "center"),
        new BrowserColumnDto("SalidaReal", "Salida Real", "datetime", "yyyy-MM-dd HH:mm", true, "center"),
        new BrowserColumnDto("LlegadaReal", "Llegada Real", "datetime", "yyyy-MM-dd HH:mm", true, "center"),
        new BrowserColumnDto("FechaInicioRuta", "Inicio Ruta", "datetime", "yyyy-MM-dd HH:mm", true, "center"),
        new BrowserColumnDto("FechaFinDescarga", "Fin Descarga", "datetime", "yyyy-MM-dd HH:mm", true, "center"),
        new BrowserColumnDto("Estatus", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("id", "ID Bitácora", "number"),
        new BrowserFilterDto("FolioBitacora", "Folio Bitácora", "text")
        }
        },
        storedProcedure: "stp_ModificaFechasViaje_Get_v3"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-modifica-viaje",
        Title = "Seguimiento y Modificación de Viajes Activos",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("CartaPorte", "Carta Porte", "number", null, true, "center"),
        new BrowserColumnDto("IdPedido", "ID Pedido", "number", null, true, "center"),
        new BrowserColumnDto("Unidad", "Unidad Tracto", "string", null, true, "center"),
        new BrowserColumnDto("Bitacora", "Bitácora", "string", null, true, "center"),
        new BrowserColumnDto("Operador", "Operador", "string", null, true, "left"),
        new BrowserColumnDto("Origen", "Origen", "string", null, true, "left"),
        new BrowserColumnDto("Destino", "Destino", "string", null, true, "left"),
        new BrowserColumnDto("Estatus", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("CartaPorte", "Carta Porte", "text"),
        new BrowserFilterDto("IdPedido", "ID Pedido", "text"),
        new BrowserFilterDto("Unidad", "Unidad", "text"),
        new BrowserFilterDto("Operador", "Operador", "text"),
        new BrowserFilterDto("Estatus", "Estatus", "text")
        }
        },
        storedProcedure: "stp_SeguimientodeViaje_Actualiza_Fechas_V3"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-historial-detalle-viajes",
        Title = "Historial General y Detalle de Liquidación de Viajes",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("ID", "ID Registro", "number", null, true, "center"),
        new BrowserColumnDto("FolioBitacora", "Folio Bitácora", "string", null, true, "center"),
        new BrowserColumnDto("Unidad", "Unidad", "string", null, true, "center"),
        new BrowserColumnDto("Operador", "Operador", "string", null, true, "left"),
        new BrowserColumnDto("Ruta", "Ruta de Tránsito", "string", null, true, "left"),
        new BrowserColumnDto("FechaSalida", "Fecha Salida", "datetime", "yyyy-MM-dd HH:mm", true, "center"),
        new BrowserColumnDto("FechaLlegada", "Fecha Llegada", "datetime", "yyyy-MM-dd HH:mm", true, "center"),
        new BrowserColumnDto("EstatusViaje", "Estatus Viaje", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("FolioBitacora", "Folio Bitácora", "text"),
        new BrowserFilterDto("Unidad", "No. Económico", "text"),
        new BrowserFilterDto("Operador", "Nombre Operador", "text"),
        new BrowserFilterDto("FechaInicio", "Fecha Inicio", "date"),
        new BrowserFilterDto("FechaFin", "Fecha Fin", "date")
        }
        },
        storedProcedure: "stp_HistorialViajes_v11"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "brw-movimiento-patio-liquidaciones",
        Title = "Control y Liquidación de Movimientos de Patio",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("ID", "ID", "number", null, true, "center"),
        new BrowserColumnDto("Folio", "Folio", "string", null, true, "center"),
        new BrowserColumnDto("Patio", "Patio", "string", null, true, "left"),
        new BrowserColumnDto("OperadorPatio", "Operador de Patio", "string", null, true, "left"),
        new BrowserColumnDto("Tractor", "Tractor / Mula", "string", null, true, "center"),
        new BrowserColumnDto("TotalMovimientos", "Total Movimientos", "number", null, true, "center"),
        new BrowserColumnDto("TarifaMovimiento", "Tarifa Movimiento", "number", "$#,##0.00", true, "right"),
        new BrowserColumnDto("TotalAPagar", "Total a Pagar", "number", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Estatus", "Estatus", "string", null, true, "center"),
        new BrowserColumnDto("FechaCorte", "Fecha Corte", "date", "yyyy-MM-dd", true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("Patio", "Patio", "text"),
        new BrowserFilterDto("OperadorPatio", "Operador de Patio", "text"),
        new BrowserFilterDto("Estatus", "Estatus", "select"),
        new BrowserFilterDto("FechaInicio", "Fecha Inicio", "date"),
        new BrowserFilterDto("FechaFin", "Fecha Fin", "date")
        }
        },
        storedProcedure: "stp_MovimientosPatioLiquidaciones_Grid"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-carta-porte-cancela",
        Title = "Cancelación y Re-emisión de Carta Porte 3.1 por Corrección",
        Columns = new[]
        {
        new BrowserColumnDto("IdCcp", "IdCCP Carta Porte", "string", null, true, "left"),
        new BrowserColumnDto("ViajeFolio", "Folio Viaje / Asignación", "string", null, true, "center"),
        new BrowserColumnDto("TractoEco", "Unidad Tracto", "string", null, true, "center"),
        new BrowserColumnDto("Operador", "Operador", "string", null, true, "left"),
        new BrowserColumnDto("MotivoCorreccion", "Motivo Cancelación Logística", "string", null, true, "left"),
        new BrowserColumnDto("FechaCancelacion", "Fecha Cancelación", "date", "yyyy-MM-dd HH:mm", true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("IdCcp", "IdCCP", "text"),
        new BrowserFilterDto("Tracto", "Tractocamión", "text")
        }
        },
        storedProcedure: "stp_CartaPorte_Cancelar_2"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-reporte-timbrado-carta-porte",
        Title = "Reporte General de Cartas Porte Timbradas",
        Columns = new[]
        {
        new BrowserColumnDto("IdCcp", "IdCCP", "string", null, true, "left"),
        new BrowserColumnDto("FolioFactura", "Folio Factura / Traslado", "string", null, true, "center"),
        new BrowserColumnDto("Origen", "Origen Ruta", "string", null, true, "left"),
        new BrowserColumnDto("Destino", "Destino Ruta", "string", null, true, "left"),
        new BrowserColumnDto("DistanciaKm", "Distancia (km)", "number", "#,##0.00", true, "right"),
        new BrowserColumnDto("PesoKg", "Peso Carga (kg)", "number", "#,##0.00", true, "right"),
        new BrowserColumnDto("PlacaTracto", "Placas Tracto", "string", null, true, "center"),
        new BrowserColumnDto("FechaTimbrado", "Fecha Timbrado", "date", "yyyy-MM-dd HH:mm", true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("Origen", "Origen", "text"),
        new BrowserFilterDto("Destino", "Destino", "text"),
        new BrowserFilterDto("Placa", "Placa Vehicular", "text")
        }
        },
        storedProcedure: "Stp_TimbradoCartaPorte_1"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-reporte-timbrado-complemento-carta-porte",
        Title = "Auditoría de Nodos Normativos en Complementos Carta Porte 3.1",
        Columns = new[]
        {
        new BrowserColumnDto("IdCcp", "IdCCP", "string", null, true, "left"),
        new BrowserColumnDto("VersionCP", "Versión CP", "string", null, true, "center"),
        new BrowserColumnDto("ValidacionGeorreferencia", "Georreferencia GPS", "string", null, true, "center"),
        new BrowserColumnDto("ValidacionHazMat", "Validación HazMat", "string", null, true, "center"),
        new BrowserColumnDto("ValidacionOperadorLicencia", "Licencia Federal SCT", "string", null, true, "center"),
        new BrowserColumnDto("EstadoAuditoria", "Dictamen Validación", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("IdCcp", "IdCCP", "text"),
        new BrowserFilterDto("Dictamen", "Dictamen", "select")
        }
        },
        storedProcedure: "stp_ReporteTimbradoComplementoCartaPorte_CanceladaSinTimbrar_select"
        );
    }
}
