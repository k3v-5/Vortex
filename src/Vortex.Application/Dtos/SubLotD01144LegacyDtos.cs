using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

// L746: brwConciliarManiobrasFactura.aspx
public record ManeuverVoucherItemInputDto(
    int ManeuverVoucherId,
    string EconomicNumber,
    string VendorName,
    DateTime ManeuverDateUtc,
    decimal ManeuverAmount);

public record LinkManeuverVouchersToInvoiceLegacyRequest(
    int CompanyId,
    int VendorInvoiceId,
    List<ManeuverVoucherItemInputDto> Vouchers,
    string User);

public record UnlinkManeuverVouchersFromInvoiceLegacyRequest(
    int CompanyId,
    int VendorInvoiceId,
    List<int> ManeuverVoucherIds,
    string User);

public record SendManeuverInvoiceToCxPLegacyRequest(
    int CompanyId,
    int VendorInvoiceId,
    string User);

public record ManeuverInvoiceLinkLegacyDto(
    int Id,
    int CompanyId,
    int VendorInvoiceId,
    int VendorId,
    string InvoiceFolio,
    string FiscalUuid,
    int ManeuverVoucherId,
    string EconomicNumber,
    string VendorName,
    DateTime ManeuverDateUtc,
    decimal ManeuverAmount,
    int? LinkedCxPId,
    string Status);

// L747: brwConciliarSalidasAlmacenConsignaFactura.aspx
public record ConsignmentWarehouseExitInputDto(
    int WarehouseExitId,
    int WarehouseId,
    string WarehouseName,
    string VendorName,
    DateTime ExitDateUtc,
    decimal Quantity,
    decimal ExitAmount);

public record LinkConsignmentExitsToInvoiceLegacyRequest(
    int CompanyId,
    int VendorInvoiceId,
    List<ConsignmentWarehouseExitInputDto> Exits,
    string User);

public record UnlinkConsignmentExitsFromInvoiceLegacyRequest(
    int CompanyId,
    int VendorInvoiceId,
    List<int> WarehouseExitIds,
    string User);

public record SendConsignmentExitInvoiceToCxPLegacyRequest(
    int CompanyId,
    int VendorInvoiceId,
    string User);

public record ConsignmentExitInvoiceMarginLegacyDto(
    int VendorInvoiceId,
    string InvoiceFolio,
    decimal InvoiceSubtotal,
    decimal LinkedExitsTotal,
    decimal MarginToleranceMxn,
    decimal VarianceAmount,
    bool MarginRuleEnabled,
    bool CanSendToCxP,
    string ValidationMessage,
    int? LinkedCxPId,
    bool CanEdit);

public record ConsignmentWarehouseExitLinkLegacyDto(
    int Id,
    int CompanyId,
    int VendorInvoiceId,
    int VendorId,
    string InvoiceFolio,
    int WarehouseExitId,
    int WarehouseId,
    string WarehouseName,
    string VendorName,
    DateTime ExitDateUtc,
    decimal Quantity,
    decimal ExitAmount,
    int? LinkedCxPId,
    string Status);

// L748: brwConciliarValeManiobrasFactura.aspx
public record YardManeuverVoucherInputDto(
    int YardVoucherId,
    int OrderId,
    string ContainerNumber,
    string VendorName,
    DateTime VoucherDateUtc,
    decimal VoucherTotalAmount);

public record LinkYardManeuverVouchersToInvoiceLegacyRequest(
    int CompanyId,
    int VendorInvoiceId,
    List<YardManeuverVoucherInputDto> Vouchers,
    string User);

public record UnlinkYardManeuverVouchersFromInvoiceLegacyRequest(
    int CompanyId,
    int VendorInvoiceId,
    List<int> YardVoucherIds,
    string User);

public record SendYardManeuverVoucherInvoiceToCxPLegacyRequest(
    int CompanyId,
    int VendorInvoiceId,
    string User);

public record YardManeuverVoucherLinkLegacyDto(
    int Id,
    int CompanyId,
    int VendorInvoiceId,
    int VendorId,
    string InvoiceFolio,
    int YardVoucherId,
    int OrderId,
    string ContainerNumber,
    string VendorName,
    DateTime VoucherDateUtc,
    decimal VoucherTotalAmount,
    int? LinkedCxPId,
    string Status);

// L749: brwConciliarViajePermisionarioFactura.aspx
public record PermitCarrierTripInputDto(
    int TripBitacoraId,
    int OrderId,
    string ContainerNumber,
    string CarrierVendorName,
    DateTime TripDateUtc,
    decimal TripTotalAmount);

public record LinkPermitCarrierTripsToInvoiceLegacyRequest(
    int CompanyId,
    int VendorInvoiceId,
    List<PermitCarrierTripInputDto> Trips,
    string User);

public record UnlinkPermitCarrierTripsFromInvoiceLegacyRequest(
    int CompanyId,
    int VendorInvoiceId,
    List<int> TripBitacoraIds,
    string User);

public record PermitCarrierTripLinkLegacyDto(
    int Id,
    int CompanyId,
    int VendorInvoiceId,
    int VendorId,
    string InvoiceFolio,
    int TripBitacoraId,
    int OrderId,
    string ContainerNumber,
    string CarrierVendorName,
    DateTime TripDateUtc,
    decimal TripTotalAmount,
    string Status);

// L750: brwconfigidgrupowhatsappporreglasusuario.aspx
public record SaveUserWhatsAppRuleGroupLegacyRequest(
    int CompanyId,
    int? RecordId,
    int TargetUserId,
    string TargetUsername,
    string RuleCode,
    string? RuleDescription,
    string WhatsAppGroupId,
    string User);

public record UserValidationRuleWhatsAppGroupLegacyDto(
    int Id,
    int CompanyId,
    int TargetUserId,
    string TargetUsername,
    string RuleCode,
    string RuleDescription,
    string WhatsAppGroupId,
    bool IsActive);

// L751: brwConfiguracionBeneficiarioCFDI.aspx
public record UpsertBeneficiaryCfdiXmlConfigLegacyRequest(
    int CompanyId,
    int BeneficiaryId,
    string BeneficiaryName,
    string BeneficiaryRfc,
    bool EnableConfiguration,
    bool IncludeLocalityNode,
    bool IncludeColonyNode,
    string User);

public record ToggleBeneficiaryCfdiXmlNodeParamLegacyRequest(
    int CompanyId,
    int ConfigId,
    int BeneficiaryId,
    string ParameterName,
    bool ParameterValue,
    string User);

public record BeneficiaryCfdiXmlNodeConfigLegacyDto(
    int Id,
    int CompanyId,
    int BeneficiaryId,
    string BeneficiaryName,
    string BeneficiaryRfc,
    bool EnableConfiguration,
    bool IncludeLocalityNode,
    bool IncludeColonyNode,
    string? LastChangeAuditLog);
