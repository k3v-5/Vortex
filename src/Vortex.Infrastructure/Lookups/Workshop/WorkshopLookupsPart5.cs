using System;
using System.Collections.Generic;
using Vortex.Domain.Lookups;

namespace Vortex.Infrastructure.Lookups.Workshop;

public static class WorkshopLookupsPart5
{
    public static void Register(LookupRegistrationCallback register)
    {
        register(new LookupDefinition
        {
        Key = "pick-modelo-llantas",
        DisplayName = "Modelos y Diseños de Banda de Neumáticos",
        StoredProcedureName = "stp_ModeloLllantas_Pick",
        IdColumn = "Id",
        DescriptionColumn = "Name",
        CodeColumn = "ModelCode",
        VisibleColumns = new[] { "Id", "ModelCode", "Name", "RecommendedApplication", "StandardTreadDepthMm" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-posiciones-llantas",
        DisplayName = "Posiciones de Montaje por Configuración de Ejes",
        StoredProcedureName = "stp_Set_PosicionesLlantas",
        IdColumn = "Id",
        DescriptionColumn = "PositionCode",
        CodeColumn = "PositionCode",
        VisibleColumns = new[] { "Id", "PositionCode", "AxleNumber", "Side", "Location", "Description" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-tipo-llanta",
        DisplayName = "Tipos y Clasificación de Neumático",
        StoredProcedureName = "stp_tipoLlanta_Listar_v3",
        IdColumn = "Id",
        DescriptionColumn = "Nombre",
        CodeColumn = "Codigo",
        VisibleColumns = new[] { "Id", "Codigo", "Nombre", "Estatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-proveedor-llantas",
        DisplayName = "Proveedores y Plantas de Renovado Certificadas",
        StoredProcedureName = "stp_Proveedores_Llantas_List_v1",
        IdColumn = "Id",
        DescriptionColumn = "ProviderName",
        CodeColumn = "Rfc",
        VisibleColumns = new[] { "Id", "Rfc", "ProviderName", "City", "WarrantyMonthsDefault" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-unidades-llantas",
        DisplayName = "Unidades y Remolques Disponibles para Asignación de Llantas",
        StoredProcedureName = "stp_UnidadesSelec_v4",
        IdColumn = "Id",
        DescriptionColumn = "EconomicNumber",
        CodeColumn = "PlateNumber",
        VisibleColumns = new[] { "Id", "EconomicNumber", "PlateNumber", "UnitType", "AxleCount", "TireCount" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-incidencias-fallas",
        DisplayName = "Catálogo de Incidencias y Fallas Mecánicas",
        StoredProcedureName = "stp_ReportarIncidenciaFallas_Select",
        IdColumn = "Id",
        DescriptionColumn = "Description",
        CodeColumn = "IncidentFolio",
        VisibleColumns = new[] { "Id", "IncidentFolio", "IncidentType", "SeverityLevel", "Description", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-llantas-usadas",
        DisplayName = "Catálogo de Neumáticos Usados y Renovados",
        StoredProcedureName = "stp_LlantasUsadas_Select",
        IdColumn = "Id",
        DescriptionColumn = "TireBrandModel",
        CodeColumn = "TireSerialNumber",
        VisibleColumns = new[] { "Id", "TireSerialNumber", "TireBrandModel", "RemainingTreadMm", "ConditionStatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-condiciones-llantas",
        DisplayName = "Condiciones y Profundidades de Neumáticos",
        StoredProcedureName = "stp_CondicionesLlantas_Select",
        IdColumn = "Id",
        DescriptionColumn = "ConditionDescription",
        CodeColumn = "ConditionCode",
        VisibleColumns = new[] { "Id", "ConditionCode", "ConditionDescription", "MinTreadMm", "MaxTreadMm" },
        RequiresCompanyId = false
        });

    }
}
