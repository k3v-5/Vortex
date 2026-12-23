// —————————————————————————————————————————————————————————————————————————————
// <copyright file="SubLotD01131LegacyEntities.cs" company="Vortex">
// Copyright (c) Vortex. All rights reserved.
// </copyright>
// —————————————————————————————————————————————————————————————————————————————

using System;

namespace Vortex.Domain.Entities
{
    /// <summary>
    /// Entidad de dominio para autorizaciones de recibos de reparto de utilidades (PTU).
    /// Mapeo canónico legacy: dbo.e_NominaRecibo / dbo.e_AutorizarPTU (brwAutorizarPTU.aspx).
    /// </summary>
    public class ProfitSharingAuthorizationRecord
    {
        public ProfitSharingAuthorizationRecord()
        {
            EmployeeNumber = string.Empty;
            EmployeeName = string.Empty;
            Status = "PENDIENTE";
            AuthorizationType = "DETALLE";
            CreatedBy = "System";
            CreatedAtUtc = DateTime.UtcNow;
        }

        public int Id { get; set; }
        public int CompanyId { get; set; }
        public int PeriodId { get; set; }
        public string EmployeeNumber { get; set; }
        public string EmployeeName { get; set; }
        public decimal TaxableProfitAmount { get; set; }
        public decimal ExemptProfitAmount { get; set; }
        public decimal WithholdingTaxAmount { get; set; }
        public decimal NetProfitSharingAmount { get; set; }
        public decimal TotalWorkedDays { get; set; }
        public decimal AccruedSalary { get; set; }
        public string Status { get; set; }
        public string AuthorizationType { get; set; }
        public string? AuthorizedBy { get; set; }
        public DateTime? AuthorizedAtUtc { get; set; }
        public string? CancelledBy { get; set; }
        public DateTime? CancelledAtUtc { get; set; }
        public DateTime CreatedAtUtc { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? UpdatedAtUtc { get; set; }
        public string? UpdatedBy { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAtUtc { get; set; }
        public string? DeletedBy { get; set; }
    }

    /// <summary>
    /// Entidad de dominio para solicitudes y autorizaciones de viáticos y depósitos de operadores.
    /// Mapeo canónico legacy: dbo.e_SolicitudViaticos / dbo.e_SolicitudDeposito (brwAutorizarViaticos.aspx).
    /// </summary>
    public class OperatorPerDiemTravelExpenseAuthorizationRecord
    {
        public OperatorPerDiemTravelExpenseAuthorizationRecord()
        {
            EmployeeNumber = string.Empty;
            OperatorName = string.Empty;
            ExpenseConcept = string.Empty;
            Status = "REGISTRADA";
            RequestDate = DateTime.UtcNow;
            CreatedBy = "System";
            CreatedAtUtc = DateTime.UtcNow;
        }

        public int Id { get; set; }
        public int CompanyId { get; set; }
        public int VoucherFolio { get; set; }
        public int AdditionalDepositRequestId { get; set; }
        public string EmployeeNumber { get; set; }
        public string OperatorName { get; set; }
        public DateTime RequestDate { get; set; }
        public DateTime? AuthorizedDate { get; set; }
        public string ExpenseConcept { get; set; }
        public decimal RequestedAmount { get; set; }
        public decimal AuthorizedAmount { get; set; }
        public string Status { get; set; }
        public string? AuthorizedBy { get; set; }
        public string? CancelledBy { get; set; }
        public string? AuthorizationNotes { get; set; }
        public DateTime CreatedAtUtc { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? UpdatedAtUtc { get; set; }
        public string? UpdatedBy { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAtUtc { get; set; }
        public string? DeletedBy { get; set; }
    }

    /// <summary>
    /// Entidad de dominio para autorizaciones de vales de combustible diésel para unidades de flota.
    /// Mapeo canónico legacy: dbo.e_ValesDiesel (brwAutorizaValeDiesel.aspx).
    /// </summary>
    public class DieselFuelVoucherAuthorizationRecord
    {
        public DieselFuelVoucherAuthorizationRecord()
        {
            ProviderName = string.Empty;
            RelatedTripLogFolio = string.Empty;
            UnitNumber = string.Empty;
            OperatorCode = string.Empty;
            OperatorName = string.Empty;
            RequestingOperatorName = string.Empty;
            HologramCode = string.Empty;
            FuelType = "DIESEL";
            Comments = string.Empty;
            Status = "PENDIENTE";
            VoucherDate = DateTime.UtcNow;
            CreatedBy = "System";
            CreatedAtUtc = DateTime.UtcNow;
        }

        public int Id { get; set; }
        public int CompanyId { get; set; }
        public int VoucherId { get; set; }
        public string ProviderName { get; set; }
        public string RelatedTripLogFolio { get; set; }
        public string UnitNumber { get; set; }
        public string OperatorCode { get; set; }
        public string OperatorName { get; set; }
        public string RequestingOperatorName { get; set; }
        public string HologramCode { get; set; }
        public DateTime VoucherDate { get; set; }
        public DateTime? ValidUntilDate { get; set; }
        public string FuelType { get; set; }
        public decimal RequestedLiters { get; set; }
        public decimal VoucherAmount { get; set; }
        public bool IsTankFull { get; set; }
        public bool HasOperatorCharge { get; set; }
        public bool HasCgiDelivery { get; set; }
        public string Comments { get; set; }
        public string Status { get; set; }
        public string? AuthorizationEmail { get; set; }
        public string? AuthorizedBy { get; set; }
        public DateTime? AuthorizedAtUtc { get; set; }
        public DateTime? CancelledAtUtc { get; set; }
        public DateTime CreatedAtUtc { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? UpdatedAtUtc { get; set; }
        public string? UpdatedBy { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAtUtc { get; set; }
        public string? DeletedBy { get; set; }
    }

    /// <summary>
    /// Entidad de dominio para consulta de auxiliar contable con o sin desglose analítico.
    /// Mapeo canónico legacy: dbo.e_PolizasContablesDetalle / dbo.e_Contabilidad_Auxiliar (brwAuxiliarContable.aspx).
    /// </summary>
    public class GeneralLedgerAuxiliaryInquiryRecord
    {
        public GeneralLedgerAuxiliaryInquiryRecord()
        {
            AccountNumber = string.Empty;
            AccountName = string.Empty;
            VoucherNumber = string.Empty;
            VoucherType = "DIARIO";
            PolicyOrigin = string.Empty;
            Reference = string.Empty;
            Concept = string.Empty;
            BeneficiaryName = string.Empty;
            ReportToken = string.Empty;
            PolicyStatus = "ACTIVA";
            VoucherDate = DateTime.UtcNow;
            CreatedBy = "System";
            CreatedAtUtc = DateTime.UtcNow;
        }

        public int Id { get; set; }
        public int CompanyId { get; set; }
        public string AccountNumber { get; set; }
        public string AccountName { get; set; }
        public DateTime VoucherDate { get; set; }
        public string VoucherNumber { get; set; }
        public string VoucherType { get; set; }
        public string PolicyOrigin { get; set; }
        public string Reference { get; set; }
        public string Concept { get; set; }
        public string BeneficiaryName { get; set; }
        public decimal InitialBalance { get; set; }
        public decimal DebitAmount { get; set; }
        public decimal CreditAmount { get; set; }
        public decimal RunningBalance { get; set; }
        public string ReportToken { get; set; }
        public bool HasDetail { get; set; }
        public string PolicyStatus { get; set; }
        public DateTime CreatedAtUtc { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? UpdatedAtUtc { get; set; }
        public string? UpdatedBy { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAtUtc { get; set; }
        public string? DeletedBy { get; set; }
    }

    /// <summary>
    /// Entidad de dominio para documentación y guías del sistema asociadas a pantallas y asistentes IA.
    /// Mapeo canónico legacy: dbo.e_DocumentacionModulos / dbo.e_AsistenteModulo (brwAyuda.aspx).
    /// </summary>
    public class SystemModuleHelpDocumentationRecord
    {
        public SystemModuleHelpDocumentationRecord()
        {
            PageReference = string.Empty;
            SectionTitle = string.Empty;
            ContentType = "TEXTO";
            TextContent = string.Empty;
            FileName = string.Empty;
            FileToken = string.Empty;
            AssistantId = string.Empty;
            IsActive = true;
            CreatedBy = "System";
            CreatedAtUtc = DateTime.UtcNow;
        }

        public int Id { get; set; }
        public int CompanyId { get; set; }
        public string PageReference { get; set; }
        public string SectionTitle { get; set; }
        public string ContentType { get; set; }
        public string TextContent { get; set; }
        public string FileName { get; set; }
        public string FileToken { get; set; }
        public string AssistantId { get; set; }
        public int SortOrder { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAtUtc { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? UpdatedAtUtc { get; set; }
        public string? UpdatedBy { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAtUtc { get; set; }
        public string? DeletedBy { get; set; }
    }

    /// <summary>
    /// Entidad de dominio para vinculación/desvinculación de pedidos de transporte a facturas de flete.
    /// Mapeo canónico legacy: dbo.e_Facturas_Pedidos / dbo.e_FacturaActivo_Pedido (brwAñadirQuitarPedidoToFactura.aspx).
    /// </summary>
    public class FreightOrderInvoiceAttachmentRecord
    {
        public FreightOrderInvoiceAttachmentRecord()
        {
            CustomerName = string.Empty;
            WaybillFolio = string.Empty;
            ContainerNumber = string.Empty;
            BookingNumber = string.Empty;
            AgreementFolio = string.Empty;
            UnitNumber = string.Empty;
            OperatorName = string.Empty;
            OrderStatus = "DISPONIBLE";
            AttachmentStatus = "ANEXADO";
            CreatedBy = "System";
            CreatedAtUtc = DateTime.UtcNow;
        }

        public int Id { get; set; }
        public int CompanyId { get; set; }
        public int InvoiceId { get; set; }
        public int TransportOrderId { get; set; }
        public string CustomerName { get; set; }
        public string WaybillFolio { get; set; }
        public string ContainerNumber { get; set; }
        public string BookingNumber { get; set; }
        public string AgreementFolio { get; set; }
        public decimal FreightCostAmount { get; set; }
        public bool IsFullTrip { get; set; }
        public string UnitNumber { get; set; }
        public string OperatorName { get; set; }
        public string OrderStatus { get; set; }
        public string AttachmentStatus { get; set; }
        public string? AttachedBy { get; set; }
        public DateTime? AttachedAtUtc { get; set; }
        public string? DetachedBy { get; set; }
        public DateTime? DetachedAtUtc { get; set; }
        public DateTime CreatedAtUtc { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? UpdatedAtUtc { get; set; }
        public string? UpdatedBy { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAtUtc { get; set; }
        public string? DeletedBy { get; set; }
    }
}
