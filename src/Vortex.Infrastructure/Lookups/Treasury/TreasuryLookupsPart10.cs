using System;
using System.Collections.Generic;
using Vortex.Domain.Lookups;

namespace Vortex.Infrastructure.Lookups.Treasury;

public static class TreasuryLookupsPart10
{
    public static void Register(LookupRegistrationCallback register)
    {
        register(new LookupDefinition
        {
        Key = "pick-liquidaciones-comentarios",
        DisplayName = "Aclaraciones y Comentarios de Liquidación",
        StoredProcedureName = "stp_LiquidacionesComentarios_Consulta",
        IdColumn = "Id",
        DescriptionColumn = "CommentText",
        CodeColumn = "Category",
        VisibleColumns = new[] { "Id", "TripFolio", "AuthorUserName", "Category", "CommentText", "RequiresSupervisorResolution", "IsResolved" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-motivo-cancela-liquidacion-desautoriza",
        DisplayName = "Motivos de Desautorización de Liquidación",
        StoredProcedureName = "stp_MotivoCancelaLiquidacionDesAutoriza_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "Name",
        CodeColumn = "Code",
        VisibleColumns = new[] { "Id", "Code", "Name", "ModuleCategory", "RequiresSupervisorAuthorization" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-tipo-movimiento",
        DisplayName = "Tipos de Movimiento Operativo y Caja",
        StoredProcedureName = "stp_TipoMovimientoCaja_Select",
        IdColumn = "Id",
        DescriptionColumn = "Name",
        CodeColumn = "Code",
        VisibleColumns = new[] { "Id", "Code", "Name", "SignNature", "AffectsCashBalance", "IsActive" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-tarifa-gastos-convenio",
        DisplayName = "Conceptos de Gastos Adicionales de Convenio",
        StoredProcedureName = "stp_TarifaGastosConvenio_Select",
        IdColumn = "Id",
        DescriptionColumn = "Concepto",
        CodeColumn = "Codigo",
        VisibleColumns = new[] { "Id", "Codigo", "Concepto", "Importe", "Estatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-evidencias-deposito",
        DisplayName = "Evidencias Digitales de Depósitos Directos",
        StoredProcedureName = "stp_DepDirectosAdjuntarEvidencia_Select",
        IdColumn = "Id",
        DescriptionColumn = "FileName",
        CodeColumn = "AssociatedRecordFolio",
        VisibleColumns = new[] { "Id", "AssociatedRecordFolio", "FileName", "FileSizeBytes", "MimeType", "Status" },
        RequiresCompanyId = true
        });

    }
}
