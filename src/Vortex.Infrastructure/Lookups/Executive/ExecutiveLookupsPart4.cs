using System;
using System.Collections.Generic;
using Vortex.Domain.Lookups;

namespace Vortex.Infrastructure.Lookups.Executive;

public static class ExecutiveLookupsPart4
{
    public static void Register(LookupRegistrationCallback register)
    {
        register(new LookupDefinition
        {
        Key = "pick-recolecciones-pedido",
        DisplayName = "Bitácora de Recolecciones por Pedido",
        StoredProcedureName = "stp_BitacoraRecolecciones",
        IdColumn = "Id",
        DescriptionColumn = "Observation",
        CodeColumn = "CollectionFolio",
        VisibleColumns = new[] { "Id", "CollectionFolio", "EstimatedWeightKg", "AgreedAmount", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-relacion-ejecutivos",
        DisplayName = "Ejecutivos de Cuenta y Clientes Asignados",
        StoredProcedureName = "stp_RelacionEjecutivos_Select",
        IdColumn = "Id",
        DescriptionColumn = "ExecutiveName",
        CodeColumn = "ExecutiveCode",
        VisibleColumns = new[] { "Id", "ExecutiveCode", "ExecutiveName", "ClientBusinessName", "CommissionSplitPercent", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-reporte-salidas",
        DisplayName = "Control de Salidas de Patio y Puerta",
        StoredProcedureName = "stp_ReporteDeSalidas_Select",
        IdColumn = "Id",
        DescriptionColumn = "TractorEconomicNumber",
        CodeColumn = "GatePassFolio",
        VisibleColumns = new[] { "Id", "GatePassFolio", "TractorEconomicNumber", "OperatorName", "DepartureTimeUtc", "Status" },
        RequiresCompanyId = true
        });

    }
}
