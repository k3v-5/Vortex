using System;
using System.Collections.Generic;
using Vortex.Domain.Lookups;

namespace Vortex.Infrastructure.Lookups.Master;

public static class MasterLookupsPart14
{
    public static void Register(LookupRegistrationCallback register)
    {
        register(new LookupDefinition
        {
        Key = "pick-convenio-recolecciones",
        DisplayName = "Recolecciones y Entregas en Convenio",
        StoredProcedureName = "stp_ConvenioRecolecciones_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "Name",
        CodeColumn = "Code",
        VisibleColumns = new[] { "Id", "Code", "Name", "RateValue", "IsActive" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-telefonia-plan",
        DisplayName = "Planes Tarifarios de Telefonía",
        StoredProcedureName = "stp_Telefonia_Plan_Pick_v1",
        IdColumn = "idPlan",
        DescriptionColumn = "nombrePlan",
        CodeColumn = "costoRenta",
        VisibleColumns = new[] { "idPlan", "nombrePlan", "costoRenta", "limiteDatosMB", "tipoRed" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-telefonia-equipos",
        DisplayName = "Terminales y Equipos Celulares",
        StoredProcedureName = "stp_Telefonia_Equipos_Pick_v1",
        IdColumn = "idEquipo",
        DescriptionColumn = "modelo",
        CodeColumn = "imei",
        VisibleColumns = new[] { "idEquipo", "imei", "marca", "modelo", "numeroSerie", "estadoEquipo" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-telefonia-chip",
        DisplayName = "Tarjetas SIM / Chips Celulares",
        StoredProcedureName = "stp_Telefonia_Chip_Pick_v1",
        IdColumn = "idChip",
        DescriptionColumn = "numeroTelefono",
        CodeColumn = "numeroSIM",
        VisibleColumns = new[] { "idChip", "numeroSIM", "numeroTelefono", "operador", "estatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-telefonia-accesorios",
        DisplayName = "Accesorios de Telefonía y Terminales",
        StoredProcedureName = "stp_Telefonia_Accesorios_Pick_v1",
        IdColumn = "idAccesorio",
        DescriptionColumn = "descripcion",
        CodeColumn = "codigo",
        VisibleColumns = new[] { "idAccesorio", "codigo", "descripcion", "tipoAccesorio", "stockDisponible" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-imei-usuario-app",
        DisplayName = "IMEI Autorizado para App Móvil",
        StoredProcedureName = "stp_VortexMovil_ImeiUsuario_Pick_v1",
        IdColumn = "idAccesoMovil",
        DescriptionColumn = "nombreTrabajador",
        CodeColumn = "imeiAutorizado",
        VisibleColumns = new[] { "idAccesoMovil", "numeroTrabajador", "nombreTrabajador", "imeiAutorizado", "bloqueoImeiActivo" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-vortex-movil-acceso",
        DisplayName = "Accesos y Credenciales de App Móvil Vortex",
        StoredProcedureName = "stp_VortexMovil_Acceso_Pick_v1",
        IdColumn = "idAcceso",
        DescriptionColumn = "usuarioApp",
        CodeColumn = "numeroTrabajador",
        VisibleColumns = new[] { "idAcceso", "numeroTrabajador", "usuarioApp", "activo", "ultimoLogin" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-dispositivos-medicion",
        DisplayName = "Dispositivos Móviles de Medición y Telemetría",
        StoredProcedureName = "stp_DispositivosMedicion_Pick_v1",
        IdColumn = "idDispositivo",
        DescriptionColumn = "nombreDispositivo",
        CodeColumn = "numeroSerie",
        VisibleColumns = new[] { "idDispositivo", "numeroSerie", "nombreDispositivo", "tipoSensor", "estatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-team-from-master",
        DisplayName = "Tripulaciones Team desde Catálogo Maestro",
        StoredProcedureName = "stp_TeamFromMaster_Pick_v1",
        IdColumn = "idTeam",
        DescriptionColumn = "nombreTripulacion",
        CodeColumn = "codigoTeam",
        VisibleColumns = new[] { "idTeam", "codigoTeam", "nombreTripulacion", "tractorEco", "operadorTitular", "operadorCopiloto" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-team-seguimiento",
        DisplayName = "Monitoreo y Seguimiento de Tripulaciones en Tránsito",
        StoredProcedureName = "stp_TeamSeguimiento_Pick_v1",
        IdColumn = "idTeam",
        DescriptionColumn = "operadorEnTurno",
        CodeColumn = "tractorEco",
        VisibleColumns = new[] { "idTeam", "tractorEco", "operadorEnTurno", "estatusRuta", "horasManejoContinuas" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-tipo-apoyo",
        DisplayName = "Tipos de Apoyo Económico y Sindical",
        StoredProcedureName = "stp_Apoyo_Tipo_Pick_v1",
        IdColumn = "idTipoApoyo",
        DescriptionColumn = "descripcion",
        CodeColumn = "codigoTipo",
        VisibleColumns = new[] { "idTipoApoyo", "codigoTipo", "descripcion", "esFondoPerdido", "topeMaximo" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-elimina-convenios-apoyos",
        DisplayName = "Convenios y Apoyos para Suspensión o Cancelación",
        StoredProcedureName = "stp_ConveniosApoyos_Elimina_Pick_v1",
        IdColumn = "idConvenio",
        DescriptionColumn = "motivo",
        CodeColumn = "folioConvenio",
        VisibleColumns = new[] { "idConvenio", "folioConvenio", "motivo", "fechaSuspension", "estatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-convenio-recolecciones",
        DisplayName = "Convenios y Tarifas de Maniobra y Recolección",
        StoredProcedureName = "stp_Convenio_Recolecciones_Pick_v1",
        IdColumn = "idRecoleccion",
        DescriptionColumn = "puntoRecoleccion",
        CodeColumn = "codigoServicio",
        VisibleColumns = new[] { "idRecoleccion", "codigoServicio", "puntoRecoleccion", "costoManiobra", "estatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-convenios-de-venta-folio",
        DisplayName = "Folios de Convenios de Venta y Fletes",
        StoredProcedureName = "stp_ConveniosVenta_Folio_Pick_v1",
        IdColumn = "idConvenio",
        DescriptionColumn = "descripcion",
        CodeColumn = "folioConvenio",
        VisibleColumns = new[] { "idConvenio", "folioConvenio", "descripcion", "tarifaBase", "vigencia" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-convenios-de-venta-pago-categoria",
        DisplayName = "Tarifas Pactadas por Categoría Vehicular",
        StoredProcedureName = "stp_ConveniosVenta_PagoCategoria_Pick_v1",
        IdColumn = "idTarifa",
        DescriptionColumn = "categoriaUnidad",
        CodeColumn = "codigoCategoria",
        VisibleColumns = new[] { "idTarifa", "codigoCategoria", "categoriaUnidad", "tarifaAcordada", "estatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-convenios-de-venta-pedido",
        DisplayName = "Convenios Asociados a Pedidos de Clientes",
        StoredProcedureName = "stp_ConveniosVenta_Pedido_Pick_v1",
        IdColumn = "idPedidoConvenio",
        DescriptionColumn = "cliente",
        CodeColumn = "folioPedido",
        VisibleColumns = new[] { "idPedidoConvenio", "folioPedido", "cliente", "importeConvenio", "estatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "supplier-price-lists",
        DisplayName = "Listas de Precios de Compra de Proveedores",
        StoredProcedureName = "stp_SupplierPriceLists_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "SupplierName",
        CodeColumn = "ListCode",
        VisibleColumns = new[] { "Id", "ListCode", "SupplierName", "StartDate", "EndDate", "DefaultDiscountPercent", "IsActive" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "operational-supply-items",
        DisplayName = "Catálogo Maestro de Insumos y Repuestos Operativos",
        StoredProcedureName = "stp_OperationalSupplyItems_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "Name",
        CodeColumn = "ItemCode",
        VisibleColumns = new[] { "Id", "ItemCode", "Name", "Category", "UnitOfMeasure", "CurrentStock", "AverageCost", "IsActive" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "wfrm-agregar-observacion",
        DisplayName = "Notas Rápidas y Observaciones de Monitoreo",
        StoredProcedureName = "stp_Seguimiento_Observaciones_Select_v1",
        IdColumn = "Id",
        DescriptionColumn = "Notes",
        CodeColumn = "CreatedByUser",
        VisibleColumns = new[] { "Id", "Notes", "DelayMinutes", "CreatedByUser", "EventTimestampUtc" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-evidencias-incapacidades",
        DisplayName = "Certificados y Evidencias de Incapacidad Médica IMSS",
        StoredProcedureName = "stp_TipoIncapacidad_List",
        IdColumn = "Id",
        DescriptionColumn = "DisabilityBranch",
        CodeColumn = "CertificateFolio",
        VisibleColumns = new[] { "Id", "CertificateFolio", "DisabilityBranch", "DisabilityType", "DaysSubsidized", "IsSt7Approved" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-causas-bajas",
        DisplayName = "Causas y Motivos de Baja Laboral e IMSS",
        StoredProcedureName = "stp_CausaBajas_Select",
        IdColumn = "Id",
        DescriptionColumn = "Description",
        CodeColumn = "Code",
        VisibleColumns = new[] { "Id", "Code", "Description", "ImssReasonCode", "IsActive" },
        RequiresCompanyId = true
        });

    }
}
