using System;
using System.Collections.Generic;
using Vortex.Domain.Lookups;

namespace Vortex.Infrastructure.Lookups.Master;

public static class MasterLookupsPart12
{
    public static void Register(LookupRegistrationCallback register)
    {
        register(new LookupDefinition
        {
        Key = "pick-codigo-agrupador-sat",
        DisplayName = "Catálogo de Códigos Agrupadores SAT Anexo 24",
        StoredProcedureName = "stp_CodigoAgrupadorSAT_List",
        IdColumn = "CodigoAgrupador",
        DescriptionColumn = "NombreDeCuenta",
        CodeColumn = "CodigoAgrupador",
        VisibleColumns = new[] { "CodigoAgrupador", "NombreDeCuenta", "TIPO", "SubTipo", "Nivel" },
        RequiresCompanyId = false
        });

        register(new LookupDefinition
        {
        Key = "pick-seguimiento-recoleccion",
        DisplayName = "Eventos de Recolección y Carga en Origen",
        StoredProcedureName = "stp_Pedido_Recolecciones_Selecciona_actual",
        IdColumn = "Id",
        DescriptionColumn = "FolioPedido",
        CodeColumn = "Cliente",
        VisibleColumns = new[] { "Id", "FolioPedido", "Cliente", "DireccionRecoleccion", "CitaRecoleccion", "EstatusCarga" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-solicitud-viaticos-unir",
        DisplayName = "Consolidación y Fusión de Solicitudes de Viáticos",
        StoredProcedureName = "stp_GeneraSolicitudRembolsos_v1",
        IdColumn = "Id",
        DescriptionColumn = "OperadorNombre",
        CodeColumn = "Folio",
        VisibleColumns = new[] { "Id", "Folio", "OperadorNombre", "Origen", "Destino", "Monto", "FechaSalida" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-solicitudes-viaticos",
        DisplayName = "Solicitudes Activas de Viáticos de Operadores",
        StoredProcedureName = "stp_SolicitudesViaticos_List",
        IdColumn = "Id",
        DescriptionColumn = "OperadorNombre",
        CodeColumn = "FolioSolicitud",
        VisibleColumns = new[] { "Id", "FolioSolicitud", "OperadorNombre", "Unidad", "MontoSolicitado", "MontoAutorizado", "Estatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-valida-adjuntos-mesa-control",
        DisplayName = "Evidencias Fotográficas de Sellos en Mesa de Control",
        StoredProcedureName = "stp_EvidenciaDocumentosConvenio_v1",
        IdColumn = "Id",
        DescriptionColumn = "TipoEvidencia",
        CodeColumn = "FolioAcceso",
        VisibleColumns = new[] { "Id", "FolioAcceso", "TipoEvidencia", "NumeroSello", "FechaHora", "EstatusAuditoria" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-panel-monitoreo",
        DisplayName = "Métricas y Filtros para Panel de Monitoreo de Andenes",
        StoredProcedureName = "Stp_PanelMonitoreoDetalle",
        IdColumn = "Id",
        DescriptionColumn = "AndenNumero",
        CodeColumn = "CodigoBahia",
        VisibleColumns = new[] { "Id", "CodigoBahia", "AndenNumero", "TipoOperacion", "TiempoEstancia", "Semaforo" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-accesorios-tracto",
        DisplayName = "Accesorios y Sellos de Seguridad de Tractocamiones",
        StoredProcedureName = "stp_GetAll_AccesoriosTracto",
        IdColumn = "Id",
        DescriptionColumn = "DescripcionAccesorio",
        CodeColumn = "CodigoAccesorio",
        VisibleColumns = new[] { "Id", "CodigoAccesorio", "DescripcionAccesorio", "Categoria", "ObligatorioCaseta", "Estatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-documentos-orden",
        DisplayName = "Documentos Requeridos por Orden de Carga",
        StoredProcedureName = "stp_pickDocumentosOrden_select",
        IdColumn = "ID",
        DescriptionColumn = "Documento",
        CodeColumn = "FolioOrden",
        VisibleColumns = new[] { "ID", "FolioOrden", "Documento", "Recibido", "FechaRecibio", "Estatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-orden-adjuntos",
        DisplayName = "Archivos Adjuntos a Órdenes de Servicio",
        StoredProcedureName = "stp_ordenadjuntos_list",
        IdColumn = "ID",
        DescriptionColumn = "NombreArchivo",
        CodeColumn = "Tipo",
        VisibleColumns = new[] { "ID", "NombreArchivo", "Tipo", "ContentType", "FechaAdd", "UserAdd" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-soporte-entrega-adjuntos",
        DisplayName = "Evidencias de Entrega y Soportes POD",
        StoredProcedureName = "stp_DoctosSoporteEntrega_Consultar_V3",
        IdColumn = "Id",
        DescriptionColumn = "NombreArchivo",
        CodeColumn = "Bitacora",
        VisibleColumns = new[] { "Id", "Bitacora", "TipoDocumento", "NombreArchivo", "SelloCliente", "FirmaRecibido", "Estatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-soporte-entrega-adjuntos-historico",
        DisplayName = "Histórico de Soportes y POD de Entregas",
        StoredProcedureName = "stp_DoctosSoporteEntrega_Consultar_V3",
        IdColumn = "Id",
        DescriptionColumn = "NombreArchivo",
        CodeColumn = "Bitacora",
        VisibleColumns = new[] { "Id", "Bitacora", "TipoDocumento", "NombreArchivo", "FechaCarga", "UserAdd", "Estatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-tipo-adjuntos",
        DisplayName = "Catálogo de Tipos de Adjunto",
        StoredProcedureName = "stp_TipoAdjunto_List",
        IdColumn = "ID",
        DescriptionColumn = "Descripcion",
        CodeColumn = "Clave",
        VisibleColumns = new[] { "ID", "Clave", "Descripcion", "Modulo", "Activo" },
        RequiresCompanyId = false
        });

        register(new LookupDefinition
        {
        Key = "pick-tipo-documentos-adjuntos",
        DisplayName = "Tipos de Documentos y Formatos Adjuntos",
        StoredProcedureName = "stp_tipoadjuntodocumento",
        IdColumn = "Id",
        DescriptionColumn = "Nombre",
        CodeColumn = "Codigo",
        VisibleColumns = new[] { "Id", "Codigo", "Nombre", "RequiereFirma", "RequiereSello", "Activo" },
        RequiresCompanyId = false
        });

        register(new LookupDefinition
        {
        Key = "pick-distribuidor",
        DisplayName = "Catálogo de Distribuidores, Concesionarios y CEDIS",
        StoredProcedureName = "stp_Distribuidores_List",
        IdColumn = "ID",
        DescriptionColumn = "Nombre",
        CodeColumn = "Codigo",
        VisibleColumns = new[] { "ID", "Codigo", "Nombre", "RFC", "Ciudad", "EstadoENT", "StatusReg" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-distribuidor-asociado",
        DisplayName = "Distribuidores Asociados y Filiales",
        StoredProcedureName = "stp_DistribuidoresAsociados_List",
        IdColumn = "ID",
        DescriptionColumn = "Nombre",
        CodeColumn = "CodigoDistribuidor",
        VisibleColumns = new[] { "ID", "CodigoDistribuidor", "Nombre", "Marca_descrip_Fabricante", "Zona" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-distribuidor-carga",
        DisplayName = "Andenes y Puntos de Carga por Distribuidor",
        StoredProcedureName = "stp_DistribuidoresCarga_Pick",
        IdColumn = "ID",
        DescriptionColumn = "Nombre",
        CodeColumn = "Codigo",
        VisibleColumns = new[] { "ID", "Codigo", "Nombre", "ColoniaENT", "HorarioRecepcion" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-distribuidores-carga",
        DisplayName = "Listado de Distribuidores de Carga de Vehículos y Carga General",
        StoredProcedureName = "stp_DistribuidoresCarga_List",
        IdColumn = "ID",
        DescriptionColumn = "Nombre",
        CodeColumn = "Codigo",
        VisibleColumns = new[] { "ID", "Codigo", "Nombre", "MunicipioEnt", "EstadoENT" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-distribuidor-mapa",
        DisplayName = "Ubicación Satelital y Coordenadas GNSS de Distribuidores",
        StoredProcedureName = "stp_DistribuidoresMapa_List",
        IdColumn = "ID",
        DescriptionColumn = "Nombre",
        CodeColumn = "Codigo",
        VisibleColumns = new[] { "ID", "Codigo", "Nombre", "Latitud", "Longitud", "radioMts" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-distribuidor-transito",
        DisplayName = "Unidades y Cargas en Tránsito hacia Concesionario",
        StoredProcedureName = "stp_DistribuidoresTransito_List",
        IdColumn = "ID",
        DescriptionColumn = "NombreDistribuidor",
        CodeColumn = "ViajeFolio",
        VisibleColumns = new[] { "ID", "ViajeFolio", "NombreDistribuidor", "Tractor", "Operador", "FechaEstimada" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-acuerdo-servicio-distribuidor",
        DisplayName = "Acuerdos de Servicio y SLA con Concesionarios",
        StoredProcedureName = "stp_AcuerdoServicioDistribuidor_List",
        IdColumn = "ID",
        DescriptionColumn = "AcuerdoServicio",
        CodeColumn = "FolioAcuerdo",
        VisibleColumns = new[] { "ID", "FolioAcuerdo", "AcuerdoServicio", "HorasDescarga", "Vigencia" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-beneficiarios-relacion-distribuidor",
        DisplayName = "Contactos y Receptores de Carga Autorizados en Distribuidor",
        StoredProcedureName = "stp_BeneficiariosDistribuidor_List",
        IdColumn = "ID",
        DescriptionColumn = "ContactoNombre",
        CodeColumn = "Puesto",
        VisibleColumns = new[] { "ID", "ContactoNombre", "Puesto", "Telefono", "Email" },
        RequiresCompanyId = true
        });

    }
}
