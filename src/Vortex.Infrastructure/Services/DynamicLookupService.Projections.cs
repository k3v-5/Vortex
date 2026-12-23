using System;
using System.Collections.Generic;
using Vortex.Domain.Lookups;

namespace Vortex.Infrastructure.Services;

public partial class DynamicLookupService
{
    private static void RegisterMissingDomainLookups(Action<LookupDefinition> register)
    {
        register(new LookupDefinition
        {
            Key = "PICK_DISTRIBUIDOR",
            DisplayName = "Distribuidores",
            StoredProcedureName = "usp_Commercial_Distributor_Pick",
            IdColumn = "Id",
            CodeColumn = "Code",
            DescriptionColumn = "Name",
            VisibleColumns = new[] { "Id", "Code", "Name", "LegalName", "State" },
            RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
            Key = "PICK_DISTRIBUIDOR_CARGA",
            DisplayName = "Distribuidores de Carga",
            StoredProcedureName = "usp_Commercial_FreightDistributor_Pick",
            IdColumn = "Id",
            CodeColumn = "Code",
            DescriptionColumn = "Name",
            VisibleColumns = new[] { "Id", "Code", "Name", "LegalName" },
            RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
            Key = "PICK_DISTRIBUIDOR_CLIENTE",
            DisplayName = "Distribuidores por Cliente",
            StoredProcedureName = "usp_Commercial_CustomerDistributor_Pick",
            IdColumn = "Id",
            CodeColumn = "Code",
            DescriptionColumn = "Name",
            VisibleColumns = new[] { "Id", "Code", "Name", "LegalName" },
            RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
            Key = "PICK_ACUERDO_SERVICIO_DISTRIBUIDOR",
            DisplayName = "Acuerdos de Servicio con Distribuidores",
            StoredProcedureName = "usp_Commercial_DistributorServiceAgreement_Pick",
            IdColumn = "Id",
            CodeColumn = "Code",
            DescriptionColumn = "Name",
            VisibleColumns = new[] { "Id", "Code", "Name", "Description" },
            RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
            Key = "PICK_LOCALIDADES_RUTAS",
            DisplayName = "Localidades de Rutas",
            StoredProcedureName = "usp_Fleet_RouteLocality_Pick",
            IdColumn = "Id",
            CodeColumn = "Code",
            DescriptionColumn = "Name",
            VisibleColumns = new[] { "Id", "Code", "Name", "State" },
            RequiresCompanyId = false
        });

        register(new LookupDefinition
        {
            Key = "PICK_PARAMETROS_RUTA_TRAMO",
            DisplayName = "Parámetros de Ruta y Tramo",
            StoredProcedureName = "usp_Fleet_RouteLegParameter_Pick",
            IdColumn = "Id",
            CodeColumn = "Code",
            DescriptionColumn = "Name",
            VisibleColumns = new[] { "Id", "Code", "Name", "Description" },
            RequiresCompanyId = false
        });

        register(new LookupDefinition
        {
            Key = "pick-cliente",
            DisplayName = "Clientes Comerciales",
            StoredProcedureName = "usp_Commercial_Customer_Pick",
            IdColumn = "Id",
            CodeColumn = "Code",
            DescriptionColumn = "LegalName",
            VisibleColumns = new[] { "Id", "Code", "LegalName", "RFC" },
            RequiresCompanyId = true
        });
    }
}
