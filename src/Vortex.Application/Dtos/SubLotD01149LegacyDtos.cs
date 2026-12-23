using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

// L779: brwcontabilidadelectronica_periodosfiscales.aspx
public record UpsertElectronicAccountingFiscalPeriodLegacyRequest(
    int CompanyId,
    int FiscalYear,
    int FiscalMonth,
    DateTime PeriodStartDateUtc,
    DateTime PeriodEndDateUtc,
    string CompanyRfc,
    string? SchemaVersion,
    bool IsClosed,
    string User);

public record ElectronicAccountingFiscalPeriodLegacyDto(
    int Id,
    int CompanyId,
    int FiscalYear,
    int FiscalMonth,
    DateTime PeriodStartDateUtc,
    DateTime PeriodEndDateUtc,
    string StartDateFormatted,
    string EndDateFormatted,
    string CompanyRfc,
    string SchemaVersion,
    bool IsClosed);

// L777 & L778: brwcontabilidadelectronica_cuentas.aspx & brwContabilidadElectronica_CuentasXML.aspx
public record UpsertElectronicAccountingChartAccountLegacyRequest(
    int CompanyId,
    string AccountNumber,
    string AccountName,
    string? ParentAccountNumber,
    string? SatGroupingCode,
    int AccountLevel,
    string AccountNature,
    bool HasMovementsInPeriod,
    string User);

public record ElectronicAccountingChartAccountLegacyDto(
    int Id,
    int CompanyId,
    string AccountNumber,
    string AccountName,
    string? ParentAccountNumber,
    string? SatGroupingCode,
    int AccountLevel,
    string AccountNature,
    bool HasMovementsInPeriod);

public record GenerateElectronicAccountingChartXmlLegacyRequest(
    int CompanyId,
    int FiscalPeriodId,
    int? AccountLevel,
    bool OnlyAccountsWithMovements,
    string User);

public record ElectronicAccountingChartXmlLegacyDto(
    int Id,
    int CompanyId,
    int FiscalPeriodId,
    string CompanyRfc,
    int FiscalYear,
    int FiscalMonth,
    string SchemaVersion,
    string FileName,
    int TotalAccountsIncluded,
    bool OnlyAccountsWithMovements,
    string XmlPayload);

// L776: brwContabilidadElectronica_BalanzaXML.aspx
public record GenerateAndSaveTrialBalanceXmlLegacyRequest(
    int CompanyId,
    int FiscalPeriodId,
    string SendType,
    string OutputFormat,
    int? AccountLevel,
    string User);

public record ElectronicAccountingTrialBalanceXmlLegacyDto(
    int Id,
    int CompanyId,
    int FiscalPeriodId,
    string CompanyRfc,
    int FiscalYear,
    int FiscalMonth,
    string SchemaVersion,
    string SendType,
    string OutputFormat,
    string FileName,
    int TotalAccountsIncluded,
    decimal TotalDebit,
    decimal TotalCredit,
    string XmlPayload);

// L780 & L781: brwcontabilidadelectronica_polizas.aspx & brwContabilidadElectronica_PolizaXML.aspx
public record UpsertElectronicAccountingPolicyHeaderLegacyRequest(
    int CompanyId,
    int FiscalPeriodId,
    string RequestType,
    string? OrderNumber,
    string? ProcessNumber,
    string User);

public record AddElectronicAccountingPolicyEntryLegacyRequest(
    int CompanyId,
    int PolicyHeaderId,
    string PolicyNumber,
    DateTime PolicyDateUtc,
    string Concept,
    string AccountNumber,
    string AccountName,
    decimal DebitAmount,
    decimal CreditAmount,
    string? CfdiUuid,
    string User);

public record GenerateElectronicAccountingPolicyXmlLegacyRequest(
    int CompanyId,
    int PolicyHeaderId,
    string User);

public record ElectronicAccountingPolicyEntryLegacyDto(
    int Id,
    int PolicyHeaderId,
    string PolicyNumber,
    DateTime PolicyDateUtc,
    string Concept,
    string AccountNumber,
    string AccountName,
    decimal DebitAmount,
    decimal CreditAmount,
    string? CfdiUuid);

public record ElectronicAccountingPolicyHeaderLegacyDto(
    int Id,
    int CompanyId,
    int FiscalPeriodId,
    string CompanyRfc,
    int FiscalYear,
    int FiscalMonth,
    string SchemaVersion,
    string RequestType,
    string? OrderNumber,
    string? ProcessNumber,
    string FileName,
    decimal TotalDebit,
    decimal TotalCredit,
    string? XmlPayload,
    List<ElectronicAccountingPolicyEntryLegacyDto> Entries);
