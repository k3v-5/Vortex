using System;
using System.Collections.Generic;
using Vortex.Domain.Lookups;

namespace Vortex.Infrastructure.Lookups.Master;

public static class MasterLookupsPart11
{
    public static void Register(LookupRegistrationCallback register)
    {
        register(new LookupDefinition
        {
        Key = "pick-beneficiarios-fact",
        DisplayName = "Beneficiarios con Configuración de Facturación y CFDI",
        StoredProcedureName = "stp_BeneficiariosFact_List",
        IdColumn = "Id",
        DescriptionColumn = "LegalName",
        CodeColumn = "TaxId",
        VisibleColumns = new[] { "Id", "TaxId", "LegalName", "FiscalRegimeCode", "CfdiUseCode" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-sucursales-beneficiario",
        DisplayName = "Sucursales Operativas de Beneficiario",
        StoredProcedureName = "stp_SucursalesBeneficiario_List",
        IdColumn = "Id",
        DescriptionColumn = "BranchName",
        CodeColumn = "BranchCode",
        VisibleColumns = new[] { "Id", "BeneficiaryId", "BranchCode", "BranchName", "State", "City" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-beneficiarios-cxp",
        DisplayName = "Padrón de Beneficiarios Habilitados para Cuentas por Pagar",
        StoredProcedureName = "stp_BeneficiariosCXP_List",
        IdColumn = "Id",
        DescriptionColumn = "LegalName",
        CodeColumn = "TaxId",
        VisibleColumns = new[] { "Id", "TaxId", "LegalName", "CreditLimit", "PaymentMethodCode", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-beneficiarios-convenio",
        DisplayName = "Beneficiarios con Convenios Especiales y Descuentos",
        StoredProcedureName = "stp_BeneficiariosConvenio_List",
        IdColumn = "Id",
        DescriptionColumn = "LegalName",
        CodeColumn = "TaxId",
        VisibleColumns = new[] { "Id", "TaxId", "LegalName", "CommissionRatePercent", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-beneficiarios-adjuntos",
        DisplayName = "Expediente Digital de Documentos de Beneficiario",
        StoredProcedureName = "stp_BeneficiarioAdjuntos_List",
        IdColumn = "Id",
        DescriptionColumn = "FileName",
        CodeColumn = "DocumentType",
        VisibleColumns = new[] { "Id", "BeneficiaryId", "DocumentType", "DocumentFolio", "FileName", "VerificationStatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-aplicacion-cxp",
        DisplayName = "Aplicación de Pagos y Amortizaciones a Facturas CXP",
        StoredProcedureName = "stp_AplicacionCXP_List",
        IdColumn = "Id",
        DescriptionColumn = "Referencia",
        CodeColumn = "FolioFactura",
        VisibleColumns = new[] { "Id", "FolioFactura", "Referencia", "MontoAplicado", "FechaPago", "Estatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-aplicacion-cxp-saldos",
        DisplayName = "Consulta de Saldos e Historial de Pagos CXP",
        StoredProcedureName = "stp_AplicacionCXP_Detalle_Saldos_v2",
        IdColumn = "Id",
        DescriptionColumn = "Folio",
        CodeColumn = "Saldo",
        VisibleColumns = new[] { "Id", "Folio", "Total", "MontoPagado", "Saldo", "Moneda" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-cxp-sin-xml",
        DisplayName = "Facturas y Gastos Operativos CXP Sin XML",
        StoredProcedureName = "stp_ValidaEsCXPSinXML",
        IdColumn = "Id",
        DescriptionColumn = "Folio",
        CodeColumn = "Concepto",
        VisibleColumns = new[] { "Id", "Folio", "Proveedor", "Concepto", "Total", "Fecha" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-separa-cxp-parcialidades",
        DisplayName = "Desglose y Separación de CXP en Parcialidades",
        StoredProcedureName = "stp_MuestraDetalle_CXP",
        IdColumn = "Id",
        DescriptionColumn = "Folio",
        CodeColumn = "Parcialidad",
        VisibleColumns = new[] { "Id", "Folio", "Parcialidad", "Importe", "FechaVencimiento", "Estatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-importes-pedido",
        DisplayName = "Conceptos e Importes de Cobro por Pedido de Carga",
        StoredProcedureName = "stp_MuestraImportesPedido_v1",
        IdColumn = "Id",
        DescriptionColumn = "ConceptoCobro",
        CodeColumn = "CodigoConcepto",
        VisibleColumns = new[] { "Id", "FolioPedido", "CodigoConcepto", "ConceptoCobro", "Subtotal", "Total", "Moneda", "Estatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-modifica-importes-pedido",
        DisplayName = "Ajustes y Modificación de Tarifas de Pedido",
        StoredProcedureName = "stp_pedido_Modifica_importeVenta_Guarda_v7",
        IdColumn = "Id",
        DescriptionColumn = "ConceptoCobro",
        CodeColumn = "FolioPedido",
        VisibleColumns = new[] { "Id", "FolioPedido", "ConceptoCobro", "SubtotalAnterior", "SubtotalNuevo", "MotivoModificacion", "AutorizadoPor" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-modifica-importes-pedido-b1",
        DisplayName = "Modificación de Importes Especiales B1 (Fletes de Conexión)",
        StoredProcedureName = "stp_pedido_Modifica_importeVentaB1_Guarda_R20241214",
        IdColumn = "Id",
        DescriptionColumn = "ConceptoCobro",
        CodeColumn = "FolioPedido",
        VisibleColumns = new[] { "Id", "FolioPedido", "ConceptoCobro", "SubtotalB1", "IvaB1", "TotalB1", "Observaciones" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-modificar-importe-pedidos",
        DisplayName = "Historial de Corrección de Importes en Pedidos",
        StoredProcedureName = "stp_Pedido_Modifica_EliminaimporteVenta_V2",
        IdColumn = "Id",
        DescriptionColumn = "FolioPedido",
        CodeColumn = "ConceptoCobro",
        VisibleColumns = new[] { "Id", "FolioPedido", "ConceptoCobro", "ImporteAnterior", "ImporteNuevo", "UsuarioModifico", "FechaModifico" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-orden-pedido-agrega-producto",
        DisplayName = "Adición de Mercancías a Orden de Pedido",
        StoredProcedureName = "stp_OrdenPedidoAgregaProducto_ProductosCargados_Guarda_v7_R20250728",
        IdColumn = "Id",
        DescriptionColumn = "NombreProducto",
        CodeColumn = "ClaveSat",
        VisibleColumns = new[] { "Id", "ClaveSat", "NombreProducto", "Cantidad", "UnidadMedida", "PesoBrutoKg", "SectorCarga" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-orden-pedido-agrega-producto-readonly",
        DisplayName = "Consulta de Productos Cargados en Pedido (Lectura)",
        StoredProcedureName = "stp_OrdenPedidoAgregaProductos_V2_ProductosCargados_Select_v3",
        IdColumn = "Id",
        DescriptionColumn = "NombreProducto",
        CodeColumn = "FolioPedido",
        VisibleColumns = new[] { "Id", "FolioPedido", "NombreProducto", "Cantidad", "PesoKg", "Embalaje" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-orden-pedido-carga-sector-cofepris",
        DisplayName = "Carga de Medicamentos y Alimentos Sector COFEPRIS",
        StoredProcedureName = "stp_PedidoProductoCarga_GuardaSectorCOFEPRIS",
        IdColumn = "Id",
        DescriptionColumn = "NombreProducto",
        CodeColumn = "RegistroSanitario",
        VisibleColumns = new[] { "Id", "RegistroSanitario", "NombreProducto", "NumeroLote", "FechaCaducidad", "TempMinC", "TempMaxC", "LaboratorioEmisor" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-pedido-recolecciones",
        DisplayName = "Puntos de Recolección y Paradas Intermedias",
        StoredProcedureName = "stp_Convenio_Recolecciones_Guarda",
        IdColumn = "Id",
        DescriptionColumn = "NombreInstalacion",
        CodeColumn = "Secuencia",
        VisibleColumns = new[] { "Id", "Secuencia", "NombreInstalacion", "Direccion", "Ciudad", "Estado", "Contacto", "EstatusParada" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-pipas-pedido-especializado",
        DisplayName = "Carga Especializada en Pipas y Cisternas Químicas",
        StoredProcedureName = "stp_PipasPedidoEspecializado_List_v1",
        IdColumn = "Id",
        DescriptionColumn = "ProductoQuimico",
        CodeColumn = "TipoCisterna",
        VisibleColumns = new[] { "Id", "TipoCisterna", "ProductoQuimico", "CertificadoLavado", "Vaporizado", "SelloDomo", "SelloValvula" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-recolecciones-pedido",
        DisplayName = "Catálogo de Paradas de Recolección Multistop",
        StoredProcedureName = "stp_Get_RecoleccionesPedidoProductos",
        IdColumn = "Id",
        DescriptionColumn = "Instalacion",
        CodeColumn = "FolioPedido",
        VisibleColumns = new[] { "Id", "FolioPedido", "Secuencia", "Instalacion", "FechaCita", "ProductosContados" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-material-recuperado",
        DisplayName = "Catálogo de Materiales y Refacciones Recuperadas",
        StoredProcedureName = "stp_MaterialRecuperado_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "DescripcionRecuperada",
        CodeColumn = "FolioRecuperacion",
        VisibleColumns = new[] { "Id", "FolioRecuperacion", "NumeroParteOriginal", "DescripcionRecuperada", "Condicion", "ValuacionAsignada", "Estatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-producto-autorizar",
        DisplayName = "Selector de Artículos e Insumos por Autorizar",
        StoredProcedureName = "stp_ProductoAutorizar_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "Descripcion",
        CodeColumn = "NumeroParte",
        VisibleColumns = new[] { "Id", "NumeroParte", "Descripcion", "Cantidad", "PrecioUnitario", "Total", "Solicitante" },
        RequiresCompanyId = true
        });

    }
}
