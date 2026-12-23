using System;
using Vortex.Application.Features.Browsers.DTOs;

namespace Vortex.Infrastructure.Browsers.Master;

public static class MasterBrowsersPart5
{
    public static void Register(BrowserRegistrationCallback registerBrowser)
    {
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-beneficiario-adjuntos",
        Title = "Expediente Digital de Documentos y Constancias de Beneficiario",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("BeneficiaryName", "Beneficiario", "string"),
        new("DocumentType", "Tipo Documento", "string"),
        new("DocumentFolio", "Folio / Referencia", "string"),
        new("FileName", "Nombre Archivo", "string"),
        new("ValidUntilUtc", "Vigencia", "date"),
        new("VerificationStatus", "Estatus Documento", "string")
        },
        Filters = new List<BrowserFilterDto>
        {
        new BrowserFilterDto("DocumentType", "Tipo Documento", "select"),
        new BrowserFilterDto("VerificationStatus", "Estatus Documento", "select")
        }
        },
        storedProcedure: "stp_BeneficiarioAdjuntos_Select"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-sucursales-beneficiario",
        Title = "Padrón de Sucursales y Puntos Operativos de Beneficiario",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("BeneficiaryName", "Beneficiario", "string"),
        new("BranchCode", "Clave Sucursal", "string"),
        new("BranchName", "Nombre Sucursal", "string"),
        new("State", "Estado / Entidad", "string"),
        new("City", "Municipio / Ciudad", "string"),
        new("IsMainBranch", "Sucursal Matriz", "boolean")
        },
        Filters = new List<BrowserFilterDto>
        {
        new BrowserFilterDto("State", "Estado", "select")
        }
        },
        storedProcedure: "stp_BeneficiarioSucursales_Select"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-autorizacion-generica",
        Title = "Motor Genérico de Aprobaciones y Firmas Escalonadas",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("TipoDocumento", "Módulo / Tipo", "string"),
        new("FolioDocumento", "Folio Documento", "string"),
        new("MontoDocumento", "Monto", "currency"),
        new("NivelFirma", "Nivel", "number"),
        new("RolAprobador", "Rol Requerido", "string"),
        new("UsuarioAprobador", "Aprobador", "string"),
        new("Decision", "Decisión", "string"),
        new("FechaDecision", "Fecha Firma", "date"),
        new("Comentarios", "Comentarios", "string")
        },
        Filters = new List<BrowserFilterDto>
        {
        new BrowserFilterDto("TipoDocumento", "Módulo / Tipo", "text"),
        new BrowserFilterDto("FolioDocumento", "Folio", "text"),
        new BrowserFilterDto("Decision", "Decisión", "text")
        }
        },
        storedProcedure: "stp_AutorizacionGenerica_Select_v1"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-seguimiento-num-serie",
        Title = "Auditoría de Seguimiento por Número de Serie de Equipo y Thermo",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("NumeroSerie", "Número de Serie", "string"),
        new("TipoEquipo", "Tipo Equipo", "string"),
        new("MarcaModelo", "Marca y Modelo", "string"),
        new("RemolqueAsignado", "Remolque Asignado", "string"),
        new("UltimoViajeFolio", "Último Viaje", "string"),
        new("HorasMotorThermo", "Horas Motor", "number"),
        new("UltimaTemperatura", "Última Temp (°C)", "number"),
        new("EstatusOperativo", "Estatus Operativo", "string")
        },
        Filters = new List<BrowserFilterDto>
        {
        new BrowserFilterDto("NumeroSerie", "Número de Serie", "string"),
        new BrowserFilterDto("TipoEquipo", "Tipo de Equipo", "string")
        }
        },
        storedProcedure: "stp_SeguimientoNumSerie_Select"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-viaticos-pendientes-comprobar",
        Title = "Monitor Operativo de Viáticos Pendientes de Comprobar",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID Solicitud", "number"),
        new("Folio", "Folio Viático", "string"),
        new("Trabajador", "Operador / Empleado", "string"),
        new("Concepto", "Concepto de Viaje", "string"),
        new("ImporteSolicitado", "Importe Solicitado", "currency"),
        new("ImporteDepositos", "Monto Dispersado", "currency"),
        new("ImporteComprobado", "Monto Comprobado", "currency"),
        new("Saldo", "Saldo Pendiente", "currency"),
        new("FechaSolicitud", "Fecha Solicitud", "date"),
        new("FechaDeRegreso", "Fecha Estimada Regreso", "date"),
        new("Dias", "Días Transcurridos", "number"),
        new("Vencido", "Vencido", "string"),
        new("Estatus", "Estatus", "string")
        },
        Filters = new List<BrowserFilterDto>
        {
        new("filtro", "Búsqueda Rápida", "string"),
        new("Trabajador", "Operador", "string"),
        new("Estatus", "Estatus", "string")
        }
        },
        storedProcedure: "stp_Solicitud_Viaticos_PendientesComprobacion_Select"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-revision-comprobantes-viaticos",
        Title = "Mesa de Auditoría y Revisión de Comprobantes de Viáticos",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID Comprobante", "number"),
        new("FolioViatico", "Folio Viático", "string"),
        new("Trabajador", "Operador", "string"),
        new("TipoDocumento", "Tipo Docto", "string"),
        new("FolioDocumento", "Folio / Ticket", "string"),
        new("Concepto", "Concepto Gasto", "string"),
        new("ImporteNetoComprobante", "Importe Gasto", "currency"),
        new("ImporteAutorizado", "Importe Autorizado", "currency"),
        new("Proveedor", "Proveedor", "string"),
        new("RfcEmisor", "RFC Emisor", "string"),
        new("UuidFiscal", "UUID Fiscal SAT", "string"),
        new("FechaComprobante", "Fecha Docto", "date"),
        new("Estatus", "Estatus Auditoría", "string")
        },
        Filters = new List<BrowserFilterDto>
        {
        new("filtro", "Búsqueda Rápida", "string"),
        new("Trabajador", "Operador", "string"),
        new("Estatus", "Estatus", "string")
        }
        },
        storedProcedure: "stp_solicitudViaticosComprobacionRevision_Select_v2"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-panel-monitoreo",
        Title = "Tablero Operativo de Monitoreo de Andenes y Rampas",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID Bahía", "number"),
        new("AndenNumero", "No. Andén", "string"),
        new("PatioNombre", "Patio / Terminal", "string"),
        new("TipoOperacion", "Operación", "string"),
        new("Unidad", "Tractocamión", "string"),
        new("Remolque", "Remolque", "string"),
        new("HoraLlegada", "Hora Llegada", "datetime"),
        new("HoraInicioManiobra", "Inicio Maniobra", "datetime"),
        new("MinutosEstancia", "Minutos en Andén", "number"),
        new("MinutosDemora", "Demora Acumulada", "number"),
        new("Semaforo", "Semáforo Demora", "string"),
        new("EstatusAnden", "Estatus Bahía", "string")
        },
        Filters = new List<BrowserFilterDto>
        {
        new("filtro", "Búsqueda Rápida", "string"),
        new("Patio", "Terminal", "string"),
        new("Semaforo", "Semáforo (VERDE/AMARILLO/ROJO)", "string")
        }
        },
        storedProcedure: "Stp_PanelMonitoreo"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "brw-mapa-distribuidores",
        Title = "Tablero y Mapa Georreferenciado de Red de Distribuidores",
        Columns = new List<BrowserColumnDto>
        {
        new("ID", "ID Concesionario", "number"),
        new("Codigo", "Código", "string"),
        new("Nombre", "Distribuidor / CEDIS", "string"),
        new("Ciudad", "Ciudad", "string"),
        new("EstadoENT", "Estado", "string"),
        new("Latitud", "Latitud", "string"),
        new("Longitud", "Longitud", "string"),
        new("radioMts", "Radio Geocerca (m)", "number"),
        new("StatusReg", "Activo", "boolean")
        },
        Filters = new List<BrowserFilterDto>
        {
        new("filtro", "Búsqueda Rápida", "string"),
        new("EstadoENT", "Estado", "string"),
        new("Ciudad", "Ciudad", "string"),
        new("StatusReg", "Estatus", "boolean")
        }
        },
        storedProcedure: "stp_MapaDistribuidores_Brw"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "brw-mapa-localidades",
        Title = "Cobertura Cartográfica de Localidades y Regiones de Entrega",
        Columns = new List<BrowserColumnDto>
        {
        new("ID", "ID Localidad", "number"),
        new("Codigo", "Código Localidad", "string"),
        new("Localidad", "Nombre Localidad", "string"),
        new("Municipio", "Municipio / Alcaldía", "string"),
        new("Estado", "Estado", "string"),
        new("Zona", "Zona Logística", "string"),
        new("Activo", "Activo", "boolean")
        },
        Filters = new List<BrowserFilterDto>
        {
        new("filtro", "Búsqueda Rápida", "string"),
        new("Estado", "Estado", "string"),
        new("Zona", "Zona", "string")
        }
        },
        storedProcedure: "stp_MapaLocalidades_Brw"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "brw-posicion-de-activos",
        Title = "Posición y Monitoreo de Activos Móviles",
        Columns = new List<BrowserColumnDto>
        {
        new("ID", "ID Activo", "number"),
        new("NoEconomico", "Económico", "string"),
        new("Placas", "Placas", "string"),
        new("MarcaModelo", "Marca y Modelo", "string"),
        new("UltimaUbicacion", "Última Ubicación", "string"),
        new("VelocidadKmh", "Velocidad (km/h)", "number"),
        new("NivelBateria", "Batería (%)", "number"),
        new("FechaReporte", "Último Reporte", "date"),
        new("Estatus", "Estatus Operativo", "string")
        },
        Filters = new List<BrowserFilterDto>
        {
        new("filtro", "Buscar Económico / Placas", "string"),
        new("Estatus", "Estatus Operativo", "string"),
        new("ProveedorGPS", "Proveedor GPS", "string")
        }
        },
        storedProcedure: "stp_consulta_LastPosicionByActivo"
        );
    }
}
