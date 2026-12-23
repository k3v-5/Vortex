using System;
using System.Collections.Generic;
using Vortex.Domain.Lookups;

namespace Vortex.Infrastructure.Lookups.Logistics;

public static class LogisticsLookupsPart4
{
    public static void Register(LookupRegistrationCallback register)
    {
        register(new LookupDefinition
        {
        Key = "rutas-desviaciones-permitidas-lookup",
        DisplayName = "Tolerancias y Márgenes de Desviación Autorizados",
        StoredProcedureName = "stp_RutasDesviacionesPermitidas_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "MotivoDesviacion",
        CodeColumn = "CodigoTolerancia",
        VisibleColumns = new[] { "CodigoTolerancia", "MotivoDesviacion", "MetrosPermitidos", "RequiereAutorizacionTorre" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "rutas-velocidades-maximas-lookup",
        DisplayName = "Límites de Velocidad por Configuración Vehicular",
        StoredProcedureName = "stp_RutasVelocidadesMaximas_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "TipoConfiguracion",
        CodeColumn = "CodigoRegla",
        VisibleColumns = new[] { "CodigoRegla", "TipoConfiguracion", "VelocidadAutopista", "VelocidadUrbana", "AplicaAlertaSCT" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "rutas-peligrosas-restringidas-lookup",
        DisplayName = "Tramos Peligrosos, Alto Riesgo y Restricciones de Carga",
        StoredProcedureName = "stp_RutasPeligrosasRestringidas_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "Description",
        CodeColumn = "RestrictionCode",
        VisibleColumns = new[] { "RestrictionCode", "RestrictionType", "SeverityLevel", "RequiresSecurityEscort", "RequiresArmedConvoy" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "rutas-corredor-seguro-lookup",
        DisplayName = "Corredores Seguros Certificados Seguridad / OEA",
        StoredProcedureName = "stp_RutasCorredorSeguro_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "Name",
        CodeColumn = "RouteCode",
        VisibleColumns = new[] { "RouteCode", "Name", "SctAuthorizedRouteCode", "DistanceKm", "IsSecurityCorridor", "Status" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "rutas-horarios-circulacion-lookup",
        DisplayName = "Ventanas Horarias de Circulación y Restricciones Nocturnas",
        StoredProcedureName = "stp_RutasHorariosCirculacion_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "TipoHorario",
        CodeColumn = "CodigoHorario",
        VisibleColumns = new[] { "CodigoHorario", "TipoHorario", "HoraInicio", "HoraFin", "PermiteCirculacionNocturna", "RequiereCustodiaArmada" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "dolly-entrada-patio-lookup",
        DisplayName = "Registro de Dollys en Entrada a Patio",
        StoredProcedureName = "stp_DollyEntradaPatio_Pick_v9",
        IdColumn = "Id",
        DescriptionColumn = "EquipmentCode",
        CodeColumn = "EquipmentCode",
        VisibleColumns = new[] { "EquipmentCode", "Brand", "LicensePlate", "CurrentLocationYard", "Status" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "origen-danos-lookup",
        DisplayName = "Clasificación de Origen del Siniestro Automotriz",
        StoredProcedureName = "stp_OrigenDano_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "Descripcion",
        CodeColumn = "ClaveOrigen",
        VisibleColumns = new[] { "ClaveOrigen", "Descripcion", "TipoResponsabilidad", "AplicaAseguradora" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-conceptos-viajes",
        DisplayName = "Conceptos de Viajes Vacíos y Desvíos",
        StoredProcedureName = "stp_ConceptosViajeVacio_list",
        IdColumn = "ID",
        DescriptionColumn = "Concepto",
        CodeColumn = "Estatus",
        VisibleColumns = new[] { "ID", "Concepto", "Estatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-historico-liberacion-viajes-mc",
        DisplayName = "Histórico de Liberación de Viajes en Tránsito",
        StoredProcedureName = "stp_HistoricoLiberacionViajes_Select",
        IdColumn = "NombreCampo",
        DescriptionColumn = "Comentarios",
        CodeColumn = "Estatuschk",
        VisibleColumns = new[] { "NombreCampo", "Estatuschk", "UserMod", "FechaMod", "Comentarios" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-viajes",
        DisplayName = "Selector de Viajes y Pedidos Asignados",
        StoredProcedureName = "stp_PedidosAsignados_List",
        IdColumn = "ID",
        DescriptionColumn = "Folio",
        CodeColumn = "Unidad",
        VisibleColumns = new[] { "ID", "Folio", "Unidad", "Operador", "Ruta", "Estatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-viajes-en-transito",
        DisplayName = "Selector de Viajes Activos en Tránsito",
        StoredProcedureName = "stp_ViajesEnTransito_Listar_V6",
        IdColumn = "ID",
        DescriptionColumn = "Folio",
        CodeColumn = "Unidad",
        VisibleColumns = new[] { "ID", "Folio", "Unidad", "Operador", "Ruta", "FechaSalida" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-tipo-movimiento-viaje",
        DisplayName = "Selector de Tipos de Movimiento de Viaje",
        StoredProcedureName = "stp_TipoViajeabc_Select_v1",
        IdColumn = "ID",
        DescriptionColumn = "Nombre",
        CodeColumn = "PagoOperador",
        VisibleColumns = new[] { "ID", "Nombre", "PagoOperador", "Estatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-casetas",
        DisplayName = "Catálogo Maestro de Casetas de Peaje",
        StoredProcedureName = "stp_Casetas_List_v2",
        IdColumn = "id",
        DescriptionColumn = "Nombre",
        CodeColumn = "Clave",
        VisibleColumns = new[] { "id", "Clave", "Nombre", "Concesionaria", "TramoCarretero", "Tarifa5Ejes", "Tarifa6Ejes", "Estatus" },
        RequiresCompanyId = false
        });

        register(new LookupDefinition
        {
        Key = "pick-aclaracion-casetas",
        DisplayName = "Aclaraciones y Disputas de Peaje",
        StoredProcedureName = "stp_ReporteCasetasIaveCobradas",
        IdColumn = "id",
        DescriptionColumn = "FolioAclaracion",
        CodeColumn = "TarjetaIAVE",
        VisibleColumns = new[] { "id", "FolioAclaracion", "TarjetaIAVE", "NoEconomico", "Caseta", "ImporteReclamado", "EstatusAclaracion" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-documentos-viaje",
        DisplayName = "Documentos Digitalizados Obligatorios de Viaje",
        StoredProcedureName = "stp_PickDocumentosViaje_List_v1",
        IdColumn = "id",
        DescriptionColumn = "DocumentName",
        CodeColumn = "TripFolio",
        VisibleColumns = new[] { "id", "TripId", "TripFolio", "DocumentCode", "DocumentName", "DocumentFolio", "IsValidated", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-patios",
        DisplayName = "Patios y Terminales Logísticas",
        StoredProcedureName = "stp_Patios_List",
        IdColumn = "Id",
        DescriptionColumn = "Name",
        CodeColumn = "TerminalCode",
        VisibleColumns = new[] { "Id", "TerminalCode", "Name", "City", "State", "TotalTractorCapacity", "TotalTrailerCapacity" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-servicios-patio",
        DisplayName = "Servicios Tarifados de Patio",
        StoredProcedureName = "stp_ServiciosPatio_Insert",
        IdColumn = "Id",
        DescriptionColumn = "Name",
        CodeColumn = "ServiceCode",
        VisibleColumns = new[] { "Id", "ServiceCode", "Name", "UnitOfMeasure", "BasePrice" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-pedido-movimiento-patio",
        DisplayName = "Pedidos para Movimiento Interno de Patio",
        StoredProcedureName = "stp_Select_PickPedidos_MovimientoPatio",
        IdColumn = "idPedido",
        DescriptionColumn = "FolioPedido",
        CodeColumn = "FolioPedido",
        VisibleColumns = new[] { "idPedido", "FolioPedido", "Cliente", "Origen", "Destino", "UnidadAsignada" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-seguimiento-movimientos-patio",
        DisplayName = "Seguimiento de Movimientos de Patio",
        StoredProcedureName = "stp_PickSeguimientoMovimientosPatio_select_v1",
        IdColumn = "Id",
        DescriptionColumn = "MoveFolio",
        CodeColumn = "MoveFolio",
        VisibleColumns = new[] { "Id", "MoveFolio", "VehicleEconomicNumber", "SourceSlotNumber", "TargetSlotNumber", "MoveStatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-comentarios-patio-seguimiento",
        DisplayName = "Comentarios de Movimiento en Patio",
        StoredProcedureName = "stp_MovimientoPatio_Comentarios",
        IdColumn = "Id",
        DescriptionColumn = "Remarks",
        CodeColumn = "MoveFolio",
        VisibleColumns = new[] { "Id", "MoveFolio", "Remarks", "CreatedAtUtc" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-pedidos-vale-maniobras",
        DisplayName = "Pedidos y Viajes para Vales de Maniobra",
        StoredProcedureName = "stp_Pedido_SelectimporteManiobras",
        IdColumn = "idPedido",
        DescriptionColumn = "FolioPedido",
        CodeColumn = "FolioPedido",
        VisibleColumns = new[] { "idPedido", "FolioPedido", "Cliente", "ImporteManiobra" },
        RequiresCompanyId = true
        });

    }
}
