using System;
using System.Collections.Generic;
using Vortex.Domain.Lookups;

namespace Vortex.Infrastructure.Lookups.Master;

public static class MasterLookupsPart22
{
    public static void Register(LookupRegistrationCallback register)
    {
        register(new LookupDefinition
        {
        Key = "pick-rel-rep-automatico-benf",
        DisplayName = "Destinatarios y Beneficiarios de Distribución de Reportes",
        StoredProcedureName = "usp_Analytics_ReportRecipients_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "RecipientName",
        CodeColumn = "EmailAddress",
        VisibleColumns = new[] { "Id", "RecipientName", "EmailAddress", "RecipientType", "ClientOrDepartmentReference" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-graficas-dinamicas",
        DisplayName = "Catálogo de Gráficas Dinámicas de Rendimiento",
        StoredProcedureName = "usp_Analytics_GraphicDashboardItems_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "Title",
        CodeColumn = "ItemCode",
        VisibleColumns = new[] { "Id", "ItemCode", "Title", "ChartType", "MetricSourceKey", "RefreshIntervalMinutes" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-grupos-graficas",
        DisplayName = "Grupos y Tableros Ejecutivos de Gráficas",
        StoredProcedureName = "usp_Analytics_GraphicDashboardGroups_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "Name",
        CodeColumn = "GroupCode",
        VisibleColumns = new[] { "Id", "GroupCode", "Name", "OperationalArea", "DisplayOrder" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-bandeja-correo-mensajes",
        DisplayName = "Bandeja de Salida de Notificaciones por Correo",
        StoredProcedureName = "usp_Analytics_NotificationOutbox_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "Subject",
        CodeColumn = "MessageTrackingId",
        VisibleColumns = new[] { "Id", "MessageTrackingId", "Subject", "RecipientsTo", "Priority", "Status", "AttemptCount" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-posicion-activos",
        DisplayName = "Posiciones GPS Satelital de Activos Móviles",
        StoredProcedureName = "stp_PosicionesSatelite_Select",
        IdColumn = "Id",
        DescriptionColumn = "NearestLocationName",
        CodeColumn = "VehicleUnitEconomic",
        VisibleColumns = new[] { "Id", "VehicleUnitEconomic", "TrailerEconomic", "SpeedKmh", "Latitude", "Longitude", "TimestampUtc" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-posicion-activos-v2",
        DisplayName = "Historial Avanzado de Posición Satelital con Geocercas",
        StoredProcedureName = "stp_PosicionesSatelite_List",
        IdColumn = "Id",
        DescriptionColumn = "GeocodedAddress",
        CodeColumn = "VehicleUnitEconomic",
        VisibleColumns = new[] { "Id", "VehicleUnitEconomic", "SpeedKmh", "BatteryPercent", "IgnitionOn", "GeocodedAddress", "TimestampUtc" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-pricing-cotizador",
        DisplayName = "Cotizaciones y Simulaciones de Pricing de Flete",
        StoredProcedureName = "stp_PricingCotizador_Select",
        IdColumn = "Id",
        DescriptionColumn = "SimulationFolio",
        CodeColumn = "SimulationFolio",
        VisibleColumns = new[] { "Id", "SimulationFolio", "TotalKmRoundTrip", "MinimumViableRate", "RecommendedCommercialRate", "TargetProfitMarginPercentage" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-pricing-parametros",
        DisplayName = "Parámetros del Sistema de Pricing y Costeo",
        StoredProcedureName = "stp_PricingParametros_Select",
        IdColumn = "Id",
        DescriptionColumn = "ParameterDescription",
        CodeColumn = "ParameterKey",
        VisibleColumns = new[] { "Id", "ParameterKey", "ParameterDescription", "NumericValue", "UnitOfMeasure", "IsActive" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-pricing-tipos",
        DisplayName = "Modalidades y Configuraciones de Servicio de Flete",
        StoredProcedureName = "stp_PricingTipos_Select",
        IdColumn = "Id",
        DescriptionColumn = "Nombre",
        CodeColumn = "Nombre",
        VisibleColumns = new[] { "Id", "Nombre", "Descripcion", "Estatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-convenios-activos",
        DisplayName = "Convenios Comerciales de Flete Vigentes",
        StoredProcedureName = "stp_Convenios_Select",
        IdColumn = "Id",
        DescriptionColumn = "AgreementName",
        CodeColumn = "AgreementFolio",
        VisibleColumns = new[] { "Id", "AgreementFolio", "AgreementName", "AgreementType", "Currency", "Status", "EndDateUtc" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-convenio-productos",
        DisplayName = "Productos y Mercancías Amparadas por Convenio",
        StoredProcedureName = "stp_ConvenioProductos_Select",
        IdColumn = "Id",
        DescriptionColumn = "Descripcion",
        CodeColumn = "Codigo",
        VisibleColumns = new[] { "Id", "Codigo", "Descripcion", "PrecioLista", "Estatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-convenios-venta-folio",
        DisplayName = "Folios de Convenios Comerciales",
        StoredProcedureName = "stp_ConveniosVentaFolio_Select",
        IdColumn = "Id",
        DescriptionColumn = "AgreementFolio",
        CodeColumn = "AgreementFolio",
        VisibleColumns = new[] { "Id", "AgreementFolio", "AgreementName", "Currency", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-convenios-aliados-config",
        DisplayName = "Convenios con Aliados Logísticos y Permisionarios",
        StoredProcedureName = "stp_ConveniosAliados_Select",
        IdColumn = "Id",
        DescriptionColumn = "AgreementName",
        CodeColumn = "AgreementFolio",
        VisibleColumns = new[] { "Id", "AgreementFolio", "AgreementName", "AgreementType", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-perfiles-seguridad",
        DisplayName = "Perfiles de Seguridad y Roles del Sistema",
        StoredProcedureName = "stp_Perfiles_Select",
        IdColumn = "Id",
        DescriptionColumn = "ProfileName",
        CodeColumn = "ProfileCode",
        VisibleColumns = new[] { "Id", "ProfileCode", "ProfileName", "SecurityLevel", "IsActive" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-menu-opciones",
        DisplayName = "Opciones y Ramas del Menú del Sistema",
        StoredProcedureName = "stp_MenuOpciones_Select",
        IdColumn = "Id",
        DescriptionColumn = "DisplayName",
        CodeColumn = "ModuleCode",
        VisibleColumns = new[] { "Id", "ModuleCode", "DisplayName", "Classification", "DisplayOrder" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-menu-destinatarios",
        DisplayName = "Destinatarios y Visibilidad de Menú",
        StoredProcedureName = "stp_MenuDestinatarios_Select",
        IdColumn = "Id",
        DescriptionColumn = "Nombre",
        CodeColumn = "Codigo",
        VisibleColumns = new[] { "Id", "Codigo", "Nombre", "TipoDestinatario" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-agregar-modulo",
        DisplayName = "Catálogo de Módulos y Paquetes de Sistema",
        StoredProcedureName = "stp_Modulos_Select",
        IdColumn = "Id",
        DescriptionColumn = "DisplayName",
        CodeColumn = "ModuleCode",
        VisibleColumns = new[] { "Id", "ModuleCode", "DisplayName", "ImplementationStatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-layouts-genericos",
        DisplayName = "Plantillas y Layouts de Pantalla",
        StoredProcedureName = "stp_LayoutsGenericos_Select",
        IdColumn = "Id",
        DescriptionColumn = "LayoutName",
        CodeColumn = "LayoutCode",
        VisibleColumns = new[] { "Id", "LayoutCode", "LayoutName", "Category" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-restablecer-password",
        DisplayName = "Solicitudes de Restablecimiento de Credenciales",
        StoredProcedureName = "stp_RestablecerPassword_Select",
        IdColumn = "Id",
        DescriptionColumn = "Username",
        CodeColumn = "Username",
        VisibleColumns = new[] { "Id", "Username", "Email", "RequestedAtUtc", "IsUsed" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-modulos-activos",
        DisplayName = "Módulos Activos del ERP",
        StoredProcedureName = "stp_ModulosActivos_Select",
        IdColumn = "Id",
        DescriptionColumn = "DisplayName",
        CodeColumn = "ModuleCode",
        VisibleColumns = new[] { "Id", "ModuleCode", "DisplayName", "NavigationPath" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-ponderacion-pantallas",
        DisplayName = "Ponderación de Criticidad de Pantallas",
        StoredProcedureName = "stp_PonderacionPantallas_Select",
        IdColumn = "Id",
        DescriptionColumn = "ScreenReference",
        CodeColumn = "ScreenReference",
        VisibleColumns = new[] { "Id", "ScreenReference", "MenuOptionName", "PonderationPoints", "OperationalRiskLevel" },
        RequiresCompanyId = true
        });

    }
}
