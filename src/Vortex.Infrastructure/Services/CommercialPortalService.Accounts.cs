using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Features.CommercialPortal.DTOs;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Vortex.Infrastructure.Services;

public partial class CommercialPortalService
{
    public async Task<Result<List<CommercialAccountDto>>> GetCommercialAccountsAsync(
        int? companyId = null,
        CommercialAccountType? accountType = null,
        string? search = null,
        CancellationToken ct = default)
    {
        try
        {
            var cid = companyId ?? 1;
            var query = _context.B2bCommercialAccounts.AsNoTracking().Where(a => a.CompanyId == cid);

            if (accountType.HasValue)
            {
                query = query.Where(a => a.AccountType == accountType.Value || a.AccountType == CommercialAccountType.Both);
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim().ToLower();
                query = query.Where(a =>
                    a.AccountCode.ToLower().Contains(term) ||
                    a.LegalBusinessName.ToLower().Contains(term) ||
                    a.CommercialTradeName.ToLower().Contains(term) ||
                    a.TaxIdRfc.ToLower().Contains(term));
            }

            var accounts = await query
                .OrderBy(a => a.LegalBusinessName)
                .Select(a => new CommercialAccountDto(
                    a.Id,
                    a.CompanyId,
                    a.AccountCode,
                    a.LegalBusinessName,
                    a.CommercialTradeName,
                    a.TaxIdRfc,
                    a.FiscalRegimeCode,
                    a.PostalCode,
                    a.FiscalAddress,
                    a.AccountType,
                    a.HomologationStatus,
                    a.CreditLimitAmount,
                    a.CreditDaysAllowed,
                    a.CurrentBalanceDue,
                    a.IsCreditBlocked,
                    a.CreditBlockReason,
                    a.HasPortalAccessEnabled,
                    a.PrimaryContactName,
                    a.PrimaryEmail,
                    a.PrimaryPhone,
                    a.DefaultCurrency,
                    a.Notes,
                    a.CreatedAtUtc
                ))
                .ToListAsync(ct);

            return Result<List<CommercialAccountDto>>.Success(accounts);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar cuentas comerciales B2B");
            return Result<List<CommercialAccountDto>>.Failure($"Error al obtener cuentas comerciales: {ex.Message}");
        }
    }

    public async Task<Result<CommercialAccountDto>> GetCommercialAccountByIdAsync(int id, int? companyId = null, CancellationToken ct = default)
    {
        try
        {
            var cid = companyId ?? 1;
            var a = await _context.B2bCommercialAccounts
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == cid, ct);

            if (a == null)
            {
                return Result<CommercialAccountDto>.Failure($"No se encontró la cuenta comercial con ID {id}.");
            }

            var dto = new CommercialAccountDto(
                a.Id,
                a.CompanyId,
                a.AccountCode,
                a.LegalBusinessName,
                a.CommercialTradeName,
                a.TaxIdRfc,
                a.FiscalRegimeCode,
                a.PostalCode,
                a.FiscalAddress,
                a.AccountType,
                a.HomologationStatus,
                a.CreditLimitAmount,
                a.CreditDaysAllowed,
                a.CurrentBalanceDue,
                a.IsCreditBlocked,
                a.CreditBlockReason,
                a.HasPortalAccessEnabled,
                a.PrimaryContactName,
                a.PrimaryEmail,
                a.PrimaryPhone,
                a.DefaultCurrency,
                a.Notes,
                a.CreatedAtUtc
            );

            return Result<CommercialAccountDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar cuenta comercial con ID {Id}", id);
            return Result<CommercialAccountDto>.Failure($"Error al consultar cuenta: {ex.Message}");
        }
    }

    public async Task<Result<CommercialAccountDto>> CreateCommercialAccountAsync(
        CreateCommercialAccountRequest request,
        int companyId,
        string user,
        CancellationToken ct = default)
    {
        try
        {
            var policy = _policyProvider.GetPolicy<ICommercialPortalPolicy>(companyId);

            var codeExists = await _context.B2bCommercialAccounts
                .AnyAsync(a => a.CompanyId == companyId && a.AccountCode == request.AccountCode, ct);

            if (codeExists)
            {
                return Result<CommercialAccountDto>.Failure($"El código de cuenta comercial '{request.AccountCode}' ya está registrado.");
            }

            var account = new B2bCommercialAccount
            {
                CompanyId = companyId,
                AccountCode = request.AccountCode.Trim().ToUpperInvariant(),
                LegalBusinessName = request.LegalBusinessName.Trim(),
                CommercialTradeName = string.IsNullOrWhiteSpace(request.CommercialTradeName) ? request.LegalBusinessName.Trim() : request.CommercialTradeName.Trim(),
                TaxIdRfc = request.TaxIdRfc.Trim().ToUpperInvariant(),
                FiscalRegimeCode = request.FiscalRegimeCode,
                PostalCode = request.PostalCode,
                FiscalAddress = request.FiscalAddress,
                AccountType = request.AccountType,
                HomologationStatus = CommercialHomologationStatus.Approved,
                CreditLimitAmount = request.CreditLimitAmount > 0 ? request.CreditLimitAmount : policy.MaximumStandardCreditLimit,
                CreditDaysAllowed = request.CreditDaysAllowed > 0 ? request.CreditDaysAllowed : policy.StandardCreditDaysAllowed,
                CurrentBalanceDue = 0m,
                IsCreditBlocked = false,
                HasPortalAccessEnabled = true,
                PrimaryContactName = request.PrimaryContactName,
                PrimaryEmail = request.PrimaryEmail,
                PrimaryPhone = request.PrimaryPhone,
                DefaultCurrency = request.DefaultCurrency ?? "MXN",
                Notes = request.Notes,
                CreatedBy = user,
                CreatedAtUtc = DateTime.UtcNow
            };

            _context.B2bCommercialAccounts.Add(account);
            await _context.SaveChangesAsync(ct);

            if (account.AccountType == CommercialAccountType.Client || account.AccountType == CommercialAccountType.Both)
            {
                var req = new B2bClientBillingRequirement
                {
                    CompanyId = companyId,
                    CommercialAccountId = account.Id,
                    RequiresPurchaseOrderRef = policy.RequiresPurchaseOrderToStamp,
                    RequiresDeliveryProofPod = policy.RequiresStrictPodBeforeBilling,
                    RequiresXmlAddenda = false,
                    DefaultCfdiUsageCode = "G03",
                    DefaultPaymentMethodCode = "PPD",
                    DefaultPaymentTypeCode = "99",
                    RequiresAdvanceCopyByEmail = true,
                    NotificationEmails = account.PrimaryEmail,
                    CreatedBy = user,
                    CreatedAtUtc = DateTime.UtcNow
                };
                _context.B2bClientBillingRequirements.Add(req);
                await _context.SaveChangesAsync(ct);
            }

            return await GetCommercialAccountByIdAsync(account.Id, companyId, ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al registrar cuenta comercial {AccountCode}", request.AccountCode);
            return Result<CommercialAccountDto>.Failure($"Error al crear cuenta comercial: {ex.Message}");
        }
    }

    public async Task<Result<CommercialAccountDto>> UpdateCommercialAccountCreditAsync(
        UpdateCommercialAccountCreditRequest request,
        int companyId,
        string user,
        CancellationToken ct = default)
    {
        try
        {
            var account = await _context.B2bCommercialAccounts
                .FirstOrDefaultAsync(a => a.Id == request.AccountId && a.CompanyId == companyId, ct);

            if (account == null)
            {
                return Result<CommercialAccountDto>.Failure($"No existe la cuenta comercial con ID {request.AccountId}.");
            }

            account.CreditLimitAmount = request.CreditLimitAmount;
            account.CreditDaysAllowed = request.CreditDaysAllowed;
            account.IsCreditBlocked = request.IsCreditBlocked;
            account.CreditBlockReason = request.IsCreditBlocked ? request.CreditBlockReason : null;
            account.UpdatedBy = user;
            account.UpdatedAtUtc = DateTime.UtcNow;

            await _context.SaveChangesAsync(ct);
            return await GetCommercialAccountByIdAsync(account.Id, companyId, ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al actualizar crédito de cuenta comercial {AccountId}", request.AccountId);
            return Result<CommercialAccountDto>.Failure($"Error al actualizar crédito: {ex.Message}");
        }
    }
}
