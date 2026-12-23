using System;
using System.Collections.Generic;
using Vortex.Domain.Lookups;

namespace Vortex.Infrastructure.Lookups.Master;

public static class MasterLookupsPart25
{
    public static void Register(LookupRegistrationCallback register)
    {
        register(new LookupDefinition
        {
        Key = "pick-danos-catalogo",
        DisplayName = "Catálogo de Daños, Pérdidas y Averías",
        StoredProcedureName = "stp_DanosCatalogo_Select",
        IdColumn = "Id",
        DescriptionColumn = "DamageDescription",
        CodeColumn = "DamageCode",
        VisibleColumns = new[] { "Id", "DamageCode", "DamageDescription", "SeverityLevel", "ChargeToOperator" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-visor-imagenes",
        DisplayName = "Visor Seguro de Evidencias Digitales",
        StoredProcedureName = "stp_MostrarImagen_Select",
        IdColumn = "Id",
        DescriptionColumn = "FileName",
        CodeColumn = "StorageRelativePath",
        VisibleColumns = new[] { "Id", "FileName", "StorageRelativePath", "FileSizeBytes", "MimeType" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-ayuda-sistema",
        DisplayName = "Manuales de Ayuda y Artículos de Soporte",
        StoredProcedureName = "stp_AyudaPaginaDefault_Select",
        IdColumn = "Id",
        DescriptionColumn = "Title",
        CodeColumn = "ArticleCode",
        VisibleColumns = new[] { "Id", "ArticleCode", "Title", "ModuleSection", "ReleaseVersion" },
        RequiresCompanyId = false
        });

    }
}
