using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

/// <summary>
/// Catálogo SAT de Uso de CFDI con vigencias y aplicabilidad fiscal por empresa (abcUsoCFDI.aspx / e_UsoCFDI_SAT).
/// </summary>
public class SatCfdiUseCatalogRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string SatCode { get; set; } = string.Empty;
    public string SatDescription { get; set; } = string.Empty;
    public bool AppliesNaturalPerson { get; set; }
    public bool AppliesLegalEntity { get; set; }
    public DateTime? EffectiveStartDateUtc { get; set; }
    public DateTime? EffectiveEndDateUtc { get; set; }
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Relación de conceptos/complementos de gasto permitidos por usuario con autorizador y topes (abcUsuarioGastos.aspx / r_Usuario_LGastos).
/// </summary>
public class UserExpenseComplementLimit : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int UserId { get; set; }
    public SystemUser? User { get; set; }
    public int ExpenseConceptId { get; set; }
    public string ExpenseConceptName { get; set; } = string.Empty;
    public bool RequiresAuthorization { get; set; }
    public string AuthorizerUsername { get; set; } = string.Empty;
    public decimal MinAmount { get; set; }
    public decimal MaxAmount { get; set; }
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Perfil extendido de identidad, vigencia y límites de compra por usuario (abcUsuarios.aspx / abcUsuarios_v2.aspx).
/// </summary>
public class UserLegacyAccountProfile : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int UserId { get; set; }
    public SystemUser? User { get; set; }
    public string Username { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public bool IsEmailConfirmed { get; set; }
    public DateTime? EmailConfirmedAtUtc { get; set; }
    public int? ProfileRoleId { get; set; }
    public SecurityProfileRole? ProfileRole { get; set; }
    public string ProfileName { get; set; } = string.Empty;
    public int? BaseLocationId { get; set; }
    public int? RelatedEmployeeId { get; set; }
    public decimal MinPurchaseAmount { get; set; }
    public decimal MaxPurchaseAmount { get; set; }
    public decimal MinPurchaseOrderAuth { get; set; }
    public decimal MaxPurchaseOrderAuth { get; set; }
    public DateTime? PasswordExpiresAtUtc { get; set; }
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Satélite de seguridad, usuario externo y contacto por usuario (abcUsuarios_v2.aspx).
/// </summary>
public class UserLegacySecurityExtension : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int UserId { get; set; }
    public SystemUser? User { get; set; }
    public string PasswordHash { get; set; } = string.Empty;
    public bool IsTemporaryPassword { get; set; }
    public bool IsAdminVortex { get; set; }
    public bool IsVortexUser { get; set; }
    public bool IsExternalUser { get; set; }
    public string ExternalUserType { get; set; } = string.Empty;
    public int? ExternalProviderId { get; set; }
    public int? ExternalOwnerId { get; set; }
    public int? ExternalClientId { get; set; }
    public string OptionsProfileName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Extension { get; set; } = string.Empty;
    public string MobilePhone { get; set; } = string.Empty;
    public int LanguageId { get; set; } = 1;
    public int MobileAccessMode { get; set; }
    public bool IsMobileAiEnabled { get; set; }
    public string Observations { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Satélite de banderas operativas de despacho, tráfico, taller y comedor por usuario (abcUsuarios_v2.aspx).
/// </summary>
public class UserLegacyDispatchAndFleetFlags : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int UserId { get; set; }
    public SystemUser? User { get; set; }
    public bool OthersAccess { get; set; }
    public bool WorkshopAccess { get; set; }
    public bool ReceiveCashierAccess { get; set; }
    public bool MasterMaintenance { get; set; }
    public bool MasterBitacora { get; set; }
    public bool CanAddRouteSegments { get; set; }
    public bool CanEditBookingReference { get; set; }
    public bool CanModifyRouteStart { get; set; }
    public bool CanReturnTripFromHistory { get; set; }
    public bool CanCaptureDamageComments { get; set; }
    public bool CanAuthorizeScheduledTrip { get; set; }
    public bool CanAssignAgreementPendingOrders { get; set; }
    public bool CanViewOrderPendingOrders { get; set; }
    public bool CanRelateFuelLoadBitacora { get; set; }
    public bool CanSkipFuelSlipBitacoraValidation { get; set; }
    public bool CanEditFuelSlips { get; set; }
    public bool CanSafetyAccess { get; set; }
    public bool CanOnlyPartnersAccess { get; set; }
    public bool CanDiningAccess { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Satélite de banderas de compras, convenios, tesorería y nómina por usuario (abcUsuarios_v2.aspx).
/// </summary>
public class UserLegacyFinancePermissionFlags : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int UserId { get; set; }
    public SystemUser? User { get; set; }
    public bool CanModifyOrderAmount { get; set; }
    public bool CanModifyOrderDetails { get; set; }
    public bool CanModifySettlementCheck { get; set; }
    public bool CanRemoveProviderReference { get; set; }
    public bool CanDeactivateBeneficiaries { get; set; }
    public bool CanViewInactiveAgreements { get; set; }
    public bool CanModifyInactiveAgreements { get; set; }
    public bool CanSettleTrips { get; set; }
    public bool CanModifyTransfer { get; set; }
    public bool CanModifyAgreementAmount { get; set; }
    public bool CanCancelTreasuryLayout { get; set; }
    public bool CanUploadDuplicateSale { get; set; }
    public bool CanViewSaleAmountInOrder { get; set; }
    public bool CanAuthorizePurchaseOrder { get; set; }
    public bool CanViewDeletedSettlements { get; set; }
    public bool CanViewExpenses { get; set; }
    public bool CanModifyPayrollWithReceipts { get; set; }
    public bool CanDeletePayrollReceipts { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Satélite de liberación de viajes, B1 y destinatarios de reportes automáticos por usuario (abcUsuarios_v2.aspx).
/// </summary>
public class UserLegacyBillingAndAutoReportFlags : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int UserId { get; set; }
    public SystemUser? User { get; set; }
    public bool CanReleaseTripMc { get; set; }
    public bool CanReleaseTripCxc { get; set; }
    public bool CanCaptureInvoiceObs { get; set; }
    public bool CanMarkTripsSettled { get; set; }
    public bool CanEditContraReceiptDate { get; set; }
    public bool CanModifyWorkerTermination { get; set; }
    public bool CanModifyOperatorPayAmount { get; set; }
    public bool CanAuthorizeAutoReports { get; set; }
    public bool CanFollowTickets { get; set; }
    public bool NotifyOnLogin { get; set; }
    public bool UsdB1 { get; set; }
    public bool MxnB1 { get; set; }
    public bool SettlementSummaryB1 { get; set; }
    public string AutoReportRecipientEmails { get; set; } = string.Empty;
    public string AutoReportCcEmails { get; set; } = string.Empty;
    public string AutoReportBccEmails { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
