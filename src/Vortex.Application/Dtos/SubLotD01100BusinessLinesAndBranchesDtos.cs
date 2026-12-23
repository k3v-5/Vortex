using System;
using System.Collections.Generic;
using Vortex.Application.Features.BeneficiaryMaster.Dtos;

namespace Vortex.Application.Dtos;

public sealed record BusinessSubLineLegacyDto(
    int Id,
    int CompanyId,
    int TelecomBusinessLineId,
    string BusinessLineName,
    int OwnerId,
    string OwnerName,
    string SubLineName,
    string Status,
    string SystemComments,
    DateTime CreatedAtUtc);

public sealed record BusinessSubLinesCatalogLegacyDto(
    IReadOnlyList<BusinessLineOwnerLegacyOptionDto> Owners,
    IReadOnlyList<BusinessLineLegacyDto> BusinessLines,
    IReadOnlyList<BusinessSubLineLegacyDto> SubLines);

public sealed record SaveBusinessSubLineLegacyRequest(
    int? Id,
    int CompanyId,
    int OwnerId,
    int TelecomBusinessLineId,
    string SubLineName,
    string? User);

public sealed record SaveBusinessSubLineLegacyResultDto(
    int ActionResult,
    string Message,
    BusinessSubLineLegacyDto SubLine);

public sealed record BeneficiaryBranchCatalogOptionDto(
    int Id,
    string Code,
    string Name,
    string? Extra);

public sealed record BeneficiaryBranchLegacyCatalogsDto(
    IReadOnlyList<BeneficiaryBranchCatalogOptionDto> Beneficiaries,
    IReadOnlyList<BeneficiaryBranchCatalogOptionDto> Countries,
    IReadOnlyList<BeneficiaryBranchCatalogOptionDto> AccountingAccounts,
    IReadOnlyList<BeneficiaryBranchCatalogOptionDto> AccountTypes,
    IReadOnlyList<BeneficiaryBranchCatalogOptionDto> Currencies);

public sealed record BeneficiaryBranchAccountingAccountLegacyDto(
    int Id,
    int CompanyId,
    int BeneficiaryBranchId,
    int AccountingAccountId,
    string AccountNumber,
    string AccountName,
    int AccountTypeId,
    string AccountTypeName,
    string Currency,
    string Status);

public sealed record BeneficiaryBranchLegacyDto(
    int Id,
    int CompanyId,
    int BeneficiaryId,
    string BeneficiaryName,
    string BranchCode,
    string BranchName,
    string TaxId,
    string Country,
    string State,
    string Municipality,
    string City,
    string Neighborhood,
    string Street,
    string ExternalNumber,
    string? InternalNumber,
    string PostalCode,
    string AddressLine,
    string ContactPhone,
    string ContactEmail,
    bool IsMainBranch,
    string Status,
    IReadOnlyList<BeneficiaryBranchAccountingAccountLegacyDto> AccountingAccounts,
    IReadOnlyList<BeneficiaryBranchBankAccountLegacyDto> BankAccounts);

public sealed record SaveBeneficiaryBranchLegacyRequest(
    int? Id,
    int CompanyId,
    int BeneficiaryId,
    string? BranchCode,
    string BranchName,
    string? TaxId,
    string? Country,
    string? State,
    string? Municipality,
    string? City,
    string? Neighborhood,
    string? Street,
    string? ExternalNumber,
    string? InternalNumber,
    string? PostalCode,
    string? ContactPhone,
    string? ContactEmail,
    bool IsMainBranch,
    string? User);

public sealed record SaveBeneficiaryBranchAccountingAccountLegacyRequest(
    int? Id,
    int CompanyId,
    int BeneficiaryBranchId,
    int AccountingAccountId,
    int AccountTypeId,
    string? AccountTypeName,
    string Currency,
    string? User);

public sealed record SaveBeneficiaryBranchAccountingAccountResultDto(
    int ActionResult,
    string Message,
    BeneficiaryBranchAccountingAccountLegacyDto Account);
