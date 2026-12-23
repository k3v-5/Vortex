using System;
using System.Collections.Generic;
using Vortex.Domain.Lookups;

namespace Vortex.Infrastructure.Lookups.Master;

public static class MasterLookupsPart17
{
    public static void Register(LookupRegistrationCallback register)
    {
        register(new LookupDefinition
        {
        Key = "pick-conceptos-metas",
        DisplayName = "Conceptos de Metas Financieras y Operativas",
        StoredProcedureName = "stp_ConceptosMeta_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "ConceptName",
        CodeColumn = "ConceptCode",
        VisibleColumns = new[] { "Id", "ConceptCode", "ConceptName", "UnitOfMeasure", "TargetCategory", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-pronosticos-pagos",
        DisplayName = "Programación de Pagos (CxP Proveedores)",
        StoredProcedureName = "stp_PronosticosPagos_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "PartnerName",
        CodeColumn = "ForecastFolio",
        VisibleColumns = new[] { "Id", "ForecastFolio", "PartnerName", "InvoiceNumber", "ForecastedPaymentDateUtc", "ExpectedAmount", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-seguimiento-estatus",
        DisplayName = "Estatus y Eventos de Bitácora de Seguimiento de Viaje",
        StoredProcedureName = "stp_Seguimiento_Select",
        IdColumn = "Id",
        DescriptionColumn = "CheckpointName",
        CodeColumn = "TripFolio",
        VisibleColumns = new[] { "Id", "TripFolio", "UnitCode", "EventType", "CheckpointName", "EventTimestampUtc", "SeverityLevel" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-seguimiento-recoleccion-productos",
        DisplayName = "Productos y Recolecciones en Seguimiento de Pedido",
        StoredProcedureName = "stp_Get_RecoleccionesPedidoProductos_Seguimiento",
        IdColumn = "Id",
        DescriptionColumn = "ProductName",
        CodeColumn = "TripFolio",
        VisibleColumns = new[] { "Id", "TripFolio", "ProductName", "Quantity", "UnitOfMeasure", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-documentos-confirmacion-pod",
        DisplayName = "Documentos y Evidencias POD de Cierre de Viaje",
        StoredProcedureName = "stp_RegistroDocumento_EliminaFecha",
        IdColumn = "Id",
        DescriptionColumn = "DocumentType",
        CodeColumn = "TripFolio",
        VisibleColumns = new[] { "Id", "TripFolio", "DocumentType", "ReceivedByName", "ReceivedDateUtc", "ValidationStatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-actualizar-contrasena-tokens",
        DisplayName = "Tokens y Solicitudes de Actualización de Contraseña",
        StoredProcedureName = "stp_TokenConfirmacion_Insert",
        IdColumn = "Id",
        DescriptionColumn = "Username",
        CodeColumn = "SingleUseToken",
        VisibleColumns = new[] { "Id", "Username", "SingleUseTokenType", "TokenExpiresAtUtc", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-usuarios-perfiles",
        DisplayName = "Perfiles y Preferencias de Usuario",
        StoredProcedureName = "stp_perfilbuscapassword_v2",
        IdColumn = "UserId",
        DescriptionColumn = "FullName",
        CodeColumn = "Username",
        VisibleColumns = new[] { "UserId", "Username", "FullName", "Email", "BaseLocation", "JobTitle" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-correo-adjuntos",
        DisplayName = "Archivos Adjuntos de Mensajería y Correo",
        StoredProcedureName = "stp_BandejaCorreoAdjuntos_Select",
        IdColumn = "Id",
        DescriptionColumn = "AttachmentFileNames",
        CodeColumn = "MessageTrackingId",
        VisibleColumns = new[] { "Id", "MessageTrackingId", "Subject", "AttachmentFileNames", "SentAtUtc" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-mensajes-inicio-avisos",
        DisplayName = "Avisos de Inicio y Mensajes Globales del Sistema",
        StoredProcedureName = "stp_MensajesInicio_Select",
        IdColumn = "Id",
        DescriptionColumn = "Subject",
        CodeColumn = "MessageTrackingId",
        VisibleColumns = new[] { "Id", "MessageTrackingId", "Subject", "SenderEmail", "SentAtUtc" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-archivos-repositorio",
        DisplayName = "Repositorio Central de Archivos y Documentos FTP",
        StoredProcedureName = "stp_pickDocftp_select",
        IdColumn = "Id",
        DescriptionColumn = "FileName",
        CodeColumn = "FileCode",
        VisibleColumns = new[] { "Id", "FileCode", "FileName", "Category", "StoragePathUri", "FileSizeBytes" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-accionistas-empresa",
        DisplayName = "Catálogo de Accionistas y Socios Corporativos",
        StoredProcedureName = "stp_Accionistas_List",
        IdColumn = "Id",
        DescriptionColumn = "ShareholderName",
        CodeColumn = "TaxIdRfc",
        VisibleColumns = new[] { "Id", "ShareholderName", "TaxIdRfc", "PostalCode", "Nationality", "ParticipationPercentage" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-grupo-empresa-filiales",
        DisplayName = "Grupo Corporativo y Razones Sociales Filiales",
        StoredProcedureName = "stp_ConsultaGrupoEmpresa",
        IdColumn = "Id",
        DescriptionColumn = "CompanyName",
        CodeColumn = "CompanyType",
        VisibleColumns = new[] { "Id", "CompanyType", "CompanyName", "SharesData", "Description" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-codigos-sat-arancel",
        DisplayName = "Catálogo de Códigos SAT y Fracciones Arancelarias TIGIE",
        StoredProcedureName = "stp_select_ClaveProdServ",
        IdColumn = "Id",
        DescriptionColumn = "Descripcion",
        CodeColumn = "ClaveProdServ",
        VisibleColumns = new[] { "Id", "ClaveProdServ", "Descripcion", "FraccionArancelaria", "Nico", "TasaImpuesto" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-pedimentos-documentos-aduanales",
        DisplayName = "Documentos Adicionales y Pedimentos de Comercio Exterior",
        StoredProcedureName = "stp_ComprobanteFiscal_DocumentosAdicionales_select",
        IdColumn = "Id",
        DescriptionColumn = "NumeroPedimento",
        CodeColumn = "Aduana",
        VisibleColumns = new[] { "Id", "NumeroPedimento", "Aduana", "Patente", "Regimen", "FechaValidacion" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-conceptos-comercio-exterior",
        DisplayName = "Conceptos CFDI de Comercio Exterior 2.0",
        StoredProcedureName = "stp_ConceptosComprobante_Fiscal_SelectPick",
        IdColumn = "Id",
        DescriptionColumn = "DescripcionConcepto",
        CodeColumn = "ClaveConcepto",
        VisibleColumns = new[] { "Id", "ClaveConcepto", "DescripcionConcepto", "ClaveProdServ", "ClaveUnidad", "ObjetoImp" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-cruces-transfer-frontera",
        DisplayName = "Cruces Fronterizos Transfer y Movimientos de Puente",
        StoredProcedureName = "stp_GetAll_MovimientosTransfer",
        IdColumn = "Id",
        DescriptionColumn = "NumeroEconomico",
        CodeColumn = "FolioCruce",
        VisibleColumns = new[] { "Id", "FolioCruce", "NumeroEconomico", "Puente", "Transportista", "EstatusCruce" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-distribuidores-concesionarios",
        DisplayName = "Red de Distribuidores y Concesionarios Autorizados",
        StoredProcedureName = "stp_Distribuidores_ListAll",
        IdColumn = "Id",
        DescriptionColumn = "TradeName",
        CodeColumn = "DealerCode",
        VisibleColumns = new[] { "Id", "DealerCode", "TradeName", "OemBrand", "City", "State", "Phone", "IsActive" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-acuerdos-servicio-sla",
        DisplayName = "Acuerdos de Nivel de Servicio SLA con Agencias",
        StoredProcedureName = "stp_AcuerdosServicio_List",
        IdColumn = "Id",
        DescriptionColumn = "Title",
        CodeColumn = "AgreementFolio",
        VisibleColumns = new[] { "Id", "AgreementFolio", "Title", "DealerCode", "LaborRateDiscountPercent", "MaxTurnaroundDays", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-reclamos-garantia-activos",
        DisplayName = "Reclamos de Garantía en Proceso con OEM",
        StoredProcedureName = "stp_Garantias_Select",
        IdColumn = "Id",
        DescriptionColumn = "FailureDescription",
        CodeColumn = "ClaimFolio",
        VisibleColumns = new[] { "Id", "ClaimFolio", "PolicyFolio", "VehicleVin", "ClaimedAmount", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-distribuidores-auxilio-vial",
        DisplayName = "Concesionarios Autorizados para Auxilio Vial en Ruta",
        StoredProcedureName = "stp_Distribuidor_pick_V5",
        IdColumn = "Id",
        DescriptionColumn = "TradeName",
        CodeColumn = "DealerCode",
        VisibleColumns = new[] { "Id", "DealerCode", "TradeName", "City", "State", "EmergencyHotline", "ProvidesRoadsideAssistance" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-fabricantes-oem",
        DisplayName = "Fabricantes OEM de Tractocamiones, Remolques y Autopartes",
        StoredProcedureName = "stp_Fabricantes_List_v1",
        IdColumn = "Id",
        DescriptionColumn = "Name",
        CodeColumn = "Code",
        VisibleColumns = new[] { "Id", "Code", "Name", "CountryOfOrigin", "Category", "TaxId", "HasDirectWarrantyChannel" },
        RequiresCompanyId = true
        });

    }
}
