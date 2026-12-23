using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

public record SatCfdiUseLegacyDto(
    int Id,
    int CompanyId,
    string SatCode,
    string SatDescription,
    bool AppliesNaturalPerson,
    bool AppliesLegalEntity,
    DateTime? EffectiveStartDateUtc,
    DateTime? EffectiveEndDateUtc,
    string Status);

public record SaveSatCfdiUseLegacyRequest(
    int Id,
    int CompanyId,
    string SatCode,
    string SatDescription,
    bool AppliesNaturalPerson,
    bool AppliesLegalEntity,
    DateTime? EffectiveStartDateUtc,
    DateTime? EffectiveEndDateUtc,
    string? ActorUser = null);

public record UserExpenseTargetSummaryDto(
    int UserId,
    int CompanyId,
    string Username,
    string FullName,
    string Email);

public record UserExpenseComplementDto(
    int Id,
    int CompanyId,
    int UserId,
    int ExpenseConceptId,
    string ExpenseConceptName,
    bool RequiresAuthorization,
    string AuthorizerUsername,
    decimal MinAmount,
    decimal MaxAmount,
    string Status);

public record SaveUserExpenseComplementRequest(
    int Id,
    int CompanyId,
    int UserId,
    int ExpenseConceptId,
    string ExpenseConceptName,
    bool RequiresAuthorization,
    string AuthorizerUsername,
    decimal MinAmount,
    decimal MaxAmount,
    string? ActorUser = null);

public record SyncUserExpenseConceptsRequest(
    int CompanyId,
    int UserId,
    IReadOnlyList<UserExpenseConceptSeedItem> Concepts,
    string? ActorUser = null);

public record UserExpenseConceptSeedItem(
    int ExpenseConceptId,
    string ExpenseConceptName);
