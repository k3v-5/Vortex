using System;
using System.Collections.Generic;
using Vortex.Domain.Lookups;

namespace Vortex.Infrastructure.Lookups.Logistics;

public static class LogisticsLookupsPart5
{
    public static void Register(LookupRegistrationCallback register)
    {
        register(new LookupDefinition
        {
        Key = "pick-localidades-pedido",
        DisplayName = "Localidades y Nodos de Tarifa Transportista",
        StoredProcedureName = "stp_Get_LocalidadesPedido_TarifaTransportista_v2_003",
        IdColumn = "Id",
        DescriptionColumn = "NombreLocalidad",
        CodeColumn = "ClaveSatLocalidad",
        VisibleColumns = new[] { "Id", "ClaveSatLocalidad", "NombreLocalidad", "Municipio", "Estado", "TarifaBaseTransportista" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-seguimiento-viaje2",
        DisplayName = "Viajes Asignados Disponibles para Bitácora",
        StoredProcedureName = "stp_PickSeguimientoViaje_Select",
        IdColumn = "Id",
        DescriptionColumn = "Folio",
        CodeColumn = "Folio",
        VisibleColumns = new[] { "Id", "Folio", "Unidad", "Remolque", "Operador", "Origen", "Destino", "FechaSalida" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-bitacora-fin-ruta",
        DisplayName = "Validación y Liberación de Fin de Ruta",
        StoredProcedureName = "stp_SeguimientoBitacora_FinRuta_Valida",
        IdColumn = "Id",
        DescriptionColumn = "FolioAsignacion",
        CodeColumn = "Unidad",
        VisibleColumns = new[] { "Id", "FolioAsignacion", "Unidad", "OdometroFinal", "FechaLlegada", "ValidacionCierre" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-motivo-ruta-truncada",
        DisplayName = "Catálogo de Motivos de Interrupción y Truncado de Ruta",
        StoredProcedureName = "stp_MotivoRutaTruncada_List",
        IdColumn = "Id",
        DescriptionColumn = "Descripcion",
        CodeColumn = "Clave",
        VisibleColumns = new[] { "Id", "Clave", "Descripcion", "Categoria", "RequiereRescate", "AplicaPenalizacion" },
        RequiresCompanyId = false
        });

        register(new LookupDefinition
        {
        Key = "pick-detalle-reporte-patios",
        DisplayName = "Detalle Operativo de Unidades y Remolques en Patio",
        StoredProcedureName = "stp_ReportePatiosVines_Select",
        IdColumn = "Id",
        DescriptionColumn = "Economico",
        CodeColumn = "VIN",
        VisibleColumns = new[] { "Id", "VIN", "Economico", "Patio", "Cajon", "FechaIngreso", "Estatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-documentos-viaje",
        DisplayName = "Documentos y Requisitos por Viaje",
        StoredProcedureName = "stp_documentosviaje_list",
        IdColumn = "ID",
        DescriptionColumn = "Descripcion",
        CodeColumn = "TipoDocumento",
        VisibleColumns = new[] { "ID", "TipoDocumento", "Descripcion", "Obligatorio", "Estatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-distribuidor-detalle-destino",
        DisplayName = "Puntos de Destino Final de Red de Distribución",
        StoredProcedureName = "stp_DistribuidorDestinos_List",
        IdColumn = "ID",
        DescriptionColumn = "DestinoNombre",
        CodeColumn = "CodigoDestino",
        VisibleColumns = new[] { "ID", "CodigoDestino", "DestinoNombre", "Ciudad", "Estado" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-localidades-rutas",
        DisplayName = "Localidades y Puntos de Paso en Rutas de Distribución",
        StoredProcedureName = "stp_LocalidadesRutas_List",
        IdColumn = "ID",
        DescriptionColumn = "Localidad",
        CodeColumn = "CodigoRuta",
        VisibleColumns = new[] { "ID", "CodigoRuta", "Localidad", "Municipio", "Estado" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-parametros-ruta-tramo",
        DisplayName = "Parámetros Operativos por Tramo de Distribución",
        StoredProcedureName = "stp_ParametrosRutaTramo_List",
        IdColumn = "ID",
        DescriptionColumn = "TramoNombre",
        CodeColumn = "CodigoTramo",
        VisibleColumns = new[] { "ID", "CodigoTramo", "TramoNombre", "Kilometros", "TiempoEstimadoMin", "CostoCasetas" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-activo-motriz",
        DisplayName = "Activos Motrices y Flota Pesada",
        StoredProcedureName = "stp_DispersionViajes_ActivoMotriz_List_v2",
        IdColumn = "ID",
        DescriptionColumn = "ModeloMarca",
        CodeColumn = "NumeroEconomico",
        VisibleColumns = new[] { "ID", "NumeroEconomico", "Placas", "ModeloMarca", "EstatusOperativo" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-tramos",
        DisplayName = "Catálogo de Tramos Carreteros",
        StoredProcedureName = "stp_Tramos_SelectPick_v1",
        IdColumn = "ID",
        DescriptionColumn = "SegmentName",
        CodeColumn = "SegmentCode",
        VisibleColumns = new[] { "ID", "SegmentCode", "SegmentName", "Kilometros", "Origen", "Destino", "EsRutaCritica" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-localidades-rutas",
        DisplayName = "Localidades Georreferenciadas en Ruta",
        StoredProcedureName = "stp_LocalidadesRutas_SelectPick_v1",
        IdColumn = "Id",
        DescriptionColumn = "Nombre",
        CodeColumn = "Clave",
        VisibleColumns = new[] { "Id", "Clave", "Nombre", "Estado", "Municipio", "TipoHub" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-parametros-ruta-tramo",
        DisplayName = "Parámetros Operativos de Ruta y Tramo",
        StoredProcedureName = "stp_ParametrosRutaTramo_SelectPick_v1",
        IdColumn = "Id",
        DescriptionColumn = "Descripcion",
        CodeColumn = "CodigoParametro",
        VisibleColumns = new[] { "Id", "CodigoParametro", "Descripcion", "RendimientoEstimado", "TiempoTransitoHoras" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-clasificaciones-movimientos-tramo",
        DisplayName = "Clasificaciones de Movimiento por Tramo",
        StoredProcedureName = "stp_ClasificacionesMovimientosTramo_SelectPick_v1",
        IdColumn = "Id",
        DescriptionColumn = "Descripcion",
        CodeColumn = "Codigo",
        VisibleColumns = new[] { "Id", "Codigo", "Descripcion", "TipoMovimiento", "FactorPagoOperador" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-tarifa-importe-convenio",
        DisplayName = "Importes y Tarifas Base por Ruta en Convenio",
        StoredProcedureName = "stp_TarifaImporteConvenio_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "Name",
        CodeColumn = "Code",
        VisibleColumns = new[] { "Id", "Code", "Name", "RateValue", "IsActive" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-tarifa-pedido-logistica",
        DisplayName = "Tarifas de Cotización de Pedidos Logísticos",
        StoredProcedureName = "stp_TarifaPedidoLogistica_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "TravelType",
        CodeColumn = "TripModality",
        VisibleColumns = new[] { "Id", "TravelType", "CargoType", "TripModality", "PricePerKm", "TargetProfitMarginPercentage", "Currency" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-comentarios-bitacora-seguimiento-historial",
        DisplayName = "Historial de Observaciones y Demoras en Ruta",
        StoredProcedureName = "stp_SeguimientodeViaje_DetalleObservacion_Select_v2",
        IdColumn = "Id",
        DescriptionColumn = "Observations",
        CodeColumn = "FolioBitacora",
        VisibleColumns = new[] { "Id", "FolioBitacora", "Observations", "DelayMinutes", "EventTimestampUtc" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-pedido-movimiento-patio",
        DisplayName = "Selector de Pedido / Embarque Vinculado a Maniobra de Patio",
        StoredProcedureName = "stp_PedidoMovimientoPatio_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "CustomerName",
        CodeColumn = "DispatchOrderFolio",
        VisibleColumns = new[] { "Id", "DispatchOrderFolio", "CustomerName", "OriginOrDestination", "TrailerNumber" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-seguimiento-movimientos-patio",
        DisplayName = "Selector de Trazabilidad y Eventos de Movimientos de Patio",
        StoredProcedureName = "stp_SeguimientoMovimientosPatio_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "UnitOrTrailerIdentifier",
        CodeColumn = "Folio",
        VisibleColumns = new[] { "Id", "Folio", "MovementType", "Status", "UnitOrTrailerIdentifier", "HostlerOperatorName" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-servicios-patio",
        DisplayName = "Selector de Catálogo de Servicios y Maniobras de Patio",
        StoredProcedureName = "stp_ServiciosPatio_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "ServiceName",
        CodeColumn = "ServiceCode",
        VisibleColumns = new[] { "Id", "ServiceCode", "ServiceName", "RateAmount", "OperatingHours" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-comentarios-patio-seguimiento",
        DisplayName = "Selector de Observaciones y Bitácora de Patio",
        StoredProcedureName = "stp_ComentariosPatioSeguimiento_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "Observations",
        CodeColumn = "Folio",
        VisibleColumns = new[] { "Id", "Folio", "Observations", "CreatedBy", "CreatedAtUtc" },
        RequiresCompanyId = true
        });

    }
}
