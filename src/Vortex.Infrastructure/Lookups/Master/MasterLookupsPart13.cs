using System;
using System.Collections.Generic;
using Vortex.Domain.Lookups;

namespace Vortex.Infrastructure.Lookups.Master;

public static class MasterLookupsPart13
{
    public static void Register(LookupRegistrationCallback register)
    {
        register(new LookupDefinition
        {
        Key = "pick-mapa",
        DisplayName = "Selector de Coordenadas Geográficas y Polígonos de Patio",
        StoredProcedureName = "stp_MapaCoordenadas_Pick",
        IdColumn = "ID",
        DescriptionColumn = "DescripcionLugar",
        CodeColumn = "CodigoGeocerca",
        VisibleColumns = new[] { "ID", "CodigoGeocerca", "DescripcionLugar", "Latitud", "Longitud", "Radio" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-posicion-activos",
        DisplayName = "Posición Geográfica de Activos Móviles",
        StoredProcedureName = "stp_consulta_LastPosicionByActivo",
        IdColumn = "ID",
        DescriptionColumn = "UltimaUbicacion",
        CodeColumn = "NoEconomico",
        VisibleColumns = new[] { "ID", "NoEconomico", "UltimaUbicacion", "Latitud", "Longitud", "VelocidadKmh", "FechaHora" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-seleccion-activos",
        DisplayName = "Selección de Activos Capitalizables",
        StoredProcedureName = "stp_activosfijos_select",
        IdColumn = "ID",
        DescriptionColumn = "Descripcion",
        CodeColumn = "Codigo",
        VisibleColumns = new[] { "ID", "Codigo", "Descripcion", "TasaAnual", "PlantillaContable" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-seleccion-activos-v2",
        DisplayName = "Selección de Activos con Valor en Libros",
        StoredProcedureName = "stp_activosfijos_select_v2",
        IdColumn = "ID",
        DescriptionColumn = "Descripcion",
        CodeColumn = "Codigo",
        VisibleColumns = new[] { "ID", "Codigo", "Descripcion", "CostoHistorico", "DepreciacionAcumulada", "ValorEnLibros" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-tipos-activos",
        DisplayName = "Catálogo General de Tipos de Activos",
        StoredProcedureName = "stp_TipoActivo_List",
        IdColumn = "ID",
        DescriptionColumn = "Nombre",
        CodeColumn = "Codigo",
        VisibleColumns = new[] { "ID", "Codigo", "Nombre", "CuentaContable", "PorcentajeDepreciacion" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-localidades",
        DisplayName = "Localidades y Nodos Nacionales",
        StoredProcedureName = "stp_Localidades_SelectPick_v1",
        IdColumn = "Id",
        DescriptionColumn = "Nombre",
        CodeColumn = "CodigoPostal",
        VisibleColumns = new[] { "Id", "Nombre", "Estado", "Municipio", "CodigoPostal", "Latitud", "Longitud" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-localidades-b",
        DisplayName = "Localidades Alternas y Paradores Seguros",
        StoredProcedureName = "stp_LocalidadesB_SelectPick_v1",
        IdColumn = "Id",
        DescriptionColumn = "NombreLocalidad",
        CodeColumn = "Clave",
        VisibleColumns = new[] { "Id", "Clave", "NombreLocalidad", "Estado", "EsParadorSeguro" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-agregar-codigo-postal-localidad",
        DisplayName = "Códigos Postales para Localidad",
        StoredProcedureName = "stp_Localidades_CodigoPostal_SelectPick_v1",
        IdColumn = "Id",
        DescriptionColumn = "Asentamiento",
        CodeColumn = "CodigoPostal",
        VisibleColumns = new[] { "Id", "CodigoPostal", "Asentamiento", "Municipio", "Estado" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-mapa",
        DisplayName = "Capas y Coordenadas de Cartografía",
        StoredProcedureName = "stp_MapaCoordenadas_SelectPick_v1",
        IdColumn = "Id",
        DescriptionColumn = "NombrePunto",
        CodeColumn = "Identificador",
        VisibleColumns = new[] { "Id", "Identificador", "NombrePunto", "Latitud", "Longitud", "TipoCapa" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-distribuidor-mapa",
        DisplayName = "Puntos de Distribución en Mapa Logístico",
        StoredProcedureName = "stp_DistribuidorMapa_SelectPick_v1",
        IdColumn = "Id",
        DescriptionColumn = "NombreDistribuidor",
        CodeColumn = "Codigo",
        VisibleColumns = new[] { "Id", "Codigo", "NombreDistribuidor", "Ciudad", "Latitud", "Longitud" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-tipo-documentos-adjuntos-contenedores",
        DisplayName = "Tipos de Documento Adjunto Contenedor",
        StoredProcedureName = "stp_TipoDocumentosAdjuntosContenedores_SelectPick_v1",
        IdColumn = "Id",
        DescriptionColumn = "Descripcion",
        CodeColumn = "CodigoTipo",
        VisibleColumns = new[] { "Id", "CodigoTipo", "Descripcion" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-team",
        DisplayName = "Cuadrillas Operativas Team Driver",
        StoredProcedureName = "stp_Team_SelectPick_v1",
        IdColumn = "Id",
        DescriptionColumn = "NombreCuadrilla",
        CodeColumn = "CodigoTeam",
        VisibleColumns = new[] { "Id", "CodigoTeam", "NombreCuadrilla", "Operador1", "Operador2", "Tractor" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-info-team",
        DisplayName = "Información Detallada de Cuadrilla Team",
        StoredProcedureName = "stp_InfoTeam_SelectPick_v1",
        IdColumn = "Id",
        DescriptionColumn = "Descripcion",
        CodeColumn = "CodigoTeam",
        VisibleColumns = new[] { "Id", "CodigoTeam", "Descripcion", "CertificacionFast", "CertificacionHazmat" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-team-asignar",
        DisplayName = "Asignación de Cuadrillas Team a Viajes",
        StoredProcedureName = "stp_TeamAsignar_SelectPick_v1",
        IdColumn = "Id",
        DescriptionColumn = "FolioViaje",
        CodeColumn = "CodigoTeam",
        VisibleColumns = new[] { "Id", "CodigoTeam", "FolioViaje", "Tractor", "Estatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-team-pedido-especializado",
        DisplayName = "Pedidos Especializados para Team Driving",
        StoredProcedureName = "stp_TeamPedidoEspecializado_SelectPick_v1",
        IdColumn = "Id",
        DescriptionColumn = "Cliente",
        CodeColumn = "PedidoFolio",
        VisibleColumns = new[] { "Id", "PedidoFolio", "Cliente", "TiempoCompromisoHoras", "EsUrgente" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-pricing-parametros",
        DisplayName = "Parámetros de Costeo y Pricing del Sistema",
        StoredProcedureName = "stp_e_Parametros_Sistema_Pricing_Get",
        IdColumn = "Id",
        DescriptionColumn = "Name",
        CodeColumn = "Code",
        VisibleColumns = new[] { "Id", "Code", "Name", "UnitOfMeasure", "CurrentValue", "CalculationRule", "IsMandatory" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-pricing-permisos",
        DisplayName = "Permisos y Niveles de Descuento de Pricing",
        StoredProcedureName = "stp_e_pricing_permisos_autorizacion_Get",
        IdColumn = "Id",
        DescriptionColumn = "UserName",
        CodeColumn = "UserRole",
        VisibleColumns = new[] { "Id", "UserId", "UserName", "UserRole", "MaxDiscountPercentageAllowed", "MinProfitMarginPercentageRequired", "RequiresDualApproval" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-convenios-de-venta-folio",
        DisplayName = "Convenios de Venta Vigentes",
        StoredProcedureName = "stp_ConveniosVenta_List_v1",
        IdColumn = "Id",
        DescriptionColumn = "CustomerName",
        CodeColumn = "Folio",
        VisibleColumns = new[] { "Id", "Folio", "CustomerName", "AgreementCategory", "BaseTariffAmount", "Status", "EffectiveTo" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-convenios-de-venta-pedido",
        DisplayName = "Convenios Comerciales Vinculados a Pedidos",
        StoredProcedureName = "stp_ConveniosVentaPedidos_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "CustomerName",
        CodeColumn = "Folio",
        VisibleColumns = new[] { "Id", "Folio", "CustomerName", "BaseTariffAmount", "FuelSurchargePercentage", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-convenios-pago-directo",
        DisplayName = "Convenios de Pago Directo y Aliados",
        StoredProcedureName = "stp_ConveniosPagoDirecto_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "CustomerName",
        CodeColumn = "Folio",
        VisibleColumns = new[] { "Id", "Folio", "CustomerName", "AgreementCategory", "PaymentCreditDays", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-convenio-productos",
        DisplayName = "Productos y Cargas Especializadas en Convenio",
        StoredProcedureName = "stp_ConvenioProductos_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "Name",
        CodeColumn = "Code",
        VisibleColumns = new[] { "Id", "Code", "Name", "RateValue", "IsActive" },
        RequiresCompanyId = true
        });

    }
}
