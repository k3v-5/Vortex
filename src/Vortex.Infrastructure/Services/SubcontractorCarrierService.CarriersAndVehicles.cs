using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Features.SubcontractorCarriers;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class SubcontractorCarrierService
{
    public async Task<Result<IReadOnlyList<SubcontractorCarrierDto>>> GetCarriersAsync(int companyId, CancellationToken ct = default)
    {
        try
        {
            var carriers = await _context.SubcontractorCarriers
                .AsNoTracking()
                .Where(c => companyId == 0 || c.CompanyId == companyId)
                .Include(c => c.BankAccounts)
                .Include(c => c.TripAgreements)
                .OrderByDescending(c => c.Id)
                .ToListAsync(ct);

            var dtos = carriers.Select(MapToDto).ToList();
            return Result<IReadOnlyList<SubcontractorCarrierDto>>.Success(dtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar transportistas permisionarios.");
            return Result<IReadOnlyList<SubcontractorCarrierDto>>.Failure($"Error al consultar permisionarios: {ex.Message}");
        }
    }

    public async Task<Result<SubcontractorCarrierDto>> GetCarrierByIdAsync(int id, CancellationToken ct = default)
    {
        try
        {
            var carrier = await _context.SubcontractorCarriers
                .AsNoTracking()
                .Include(c => c.BankAccounts)
                .Include(c => c.TripAgreements)
                .FirstOrDefaultAsync(c => c.Id == id, ct);

            if (carrier == null)
                return Result<SubcontractorCarrierDto>.Failure($"No se encontró el transportista permisionario con Id {id}.");

            return Result<SubcontractorCarrierDto>.Success(MapToDto(carrier));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar permisionario {Id}.", id);
            return Result<SubcontractorCarrierDto>.Failure($"Error al consultar permisionario: {ex.Message}");
        }
    }

    public async Task<Result<SubcontractorCarrierDto>> CreateCarrierAsync(CreateSubcontractorCarrierRequest request, CancellationToken ct = default)
    {
        var valResult = await _createCarrierValidator.ValidateAsync(request, ct);
        if (!valResult.IsValid)
            return Result<SubcontractorCarrierDto>.Failure(string.Join("; ", valResult.Errors.Select(e => e.ErrorMessage)));

        var policy = _policyProvider.GetPolicy<ISubcontractorCarrierPolicy>(request.CompanyId);

        var carrier = new SubcontractorCarrier
        {
            CompanyId = request.CompanyId,
            Code = request.Code.Trim().ToUpperInvariant(),
            LegalName = request.LegalName.Trim(),
            TradeName = request.TradeName.Trim(),
            Rfc = request.Rfc.Trim().ToUpperInvariant(),
            TaxRegime = request.TaxRegime.Trim(),
            PostalCode = request.PostalCode.Trim(),
            Street = request.Street.Trim(),
            ExteriorNumber = request.ExteriorNumber.Trim(),
            InteriorNumber = request.InteriorNumber?.Trim(),
            Neighborhood = request.Neighborhood.Trim(),
            Municipality = request.Municipality.Trim(),
            State = request.State.Trim(),
            PhoneNumber = request.PhoneNumber.Trim(),
            Email = request.Email.Trim(),
            SctPermitType = request.SctPermitType.Trim(),
            SctPermitNumber = request.SctPermitNumber.Trim(),
            DefaultCommissionPercentage = request.DefaultCommissionPercentage,
            AllowsAdvances = request.AllowsAdvances,
            AllowsFuelVouchers = request.AllowsFuelVouchers,
            Status = SubcontractorCarrierStatus.Active,
            CreatedAtUtc = DateTime.UtcNow
        };

        var policyCheck = policy.ValidateCarrierForAssignment(carrier);
        if (!policyCheck.IsSuccess)
            return Result<SubcontractorCarrierDto>.Failure(policyCheck.Error);

        carrier.SecurityHashSha256 = ComputeSha256($"{carrier.CompanyId}|{carrier.Code}|{carrier.Rfc}|{carrier.CreatedAtUtc:O}");

        _context.SubcontractorCarriers.Add(carrier);
        await _context.SaveChangesAsync(ct);

        return Result<SubcontractorCarrierDto>.Success(MapToDto(carrier));
    }

    public async Task<Result<SubcontractorCarrierDto>> UpdateCarrierAsync(UpdateSubcontractorCarrierRequest request, CancellationToken ct = default)
    {
        var valResult = await _updateCarrierValidator.ValidateAsync(request, ct);
        if (!valResult.IsValid)
            return Result<SubcontractorCarrierDto>.Failure(string.Join("; ", valResult.Errors.Select(e => e.ErrorMessage)));

        var carrier = await _context.SubcontractorCarriers.FirstOrDefaultAsync(c => c.Id == request.Id, ct);
        if (carrier == null)
            return Result<SubcontractorCarrierDto>.Failure($"No se encontró el permisionario con Id {request.Id}.");

        carrier.LegalName = request.LegalName.Trim();
        carrier.TradeName = request.TradeName.Trim();
        carrier.TaxRegime = request.TaxRegime.Trim();
        carrier.PostalCode = request.PostalCode.Trim();
        carrier.Street = request.Street.Trim();
        carrier.ExteriorNumber = request.ExteriorNumber.Trim();
        carrier.InteriorNumber = request.InteriorNumber?.Trim();
        carrier.Neighborhood = request.Neighborhood.Trim();
        carrier.Municipality = request.Municipality.Trim();
        carrier.State = request.State.Trim();
        carrier.PhoneNumber = request.PhoneNumber.Trim();
        carrier.Email = request.Email.Trim();
        carrier.SctPermitType = request.SctPermitType.Trim();
        carrier.SctPermitNumber = request.SctPermitNumber.Trim();
        carrier.DefaultCommissionPercentage = request.DefaultCommissionPercentage;
        carrier.AllowsAdvances = request.AllowsAdvances;
        carrier.AllowsFuelVouchers = request.AllowsFuelVouchers;
        carrier.Status = request.Status;
        carrier.UpdatedAtUtc = DateTime.UtcNow;

        var policy = _policyProvider.GetPolicy<ISubcontractorCarrierPolicy>(carrier.CompanyId);
        var policyCheck = policy.ValidateCarrierForAssignment(carrier);
        if (!policyCheck.IsSuccess)
            return Result<SubcontractorCarrierDto>.Failure(policyCheck.Error);

        carrier.SecurityHashSha256 = ComputeSha256($"{carrier.CompanyId}|{carrier.Code}|{carrier.Rfc}|{carrier.UpdatedAtUtc:O}");

        await _context.SaveChangesAsync(ct);
        return Result<SubcontractorCarrierDto>.Success(MapToDto(carrier));
    }

    public async Task<Result<IReadOnlyList<SubcontractorBankAccountDto>>> GetBankAccountsAsync(int carrierId, CancellationToken ct = default)
    {
        var accounts = await _context.SubcontractorBankAccounts
            .AsNoTracking()
            .Where(b => b.SubcontractorCarrierId == carrierId)
            .OrderByDescending(b => b.IsDefault)
            .ThenBy(b => b.BankName)
            .ToListAsync(ct);

        var dtos = accounts.Select(b => new SubcontractorBankAccountDto(
            b.Id,
            b.SubcontractorCarrierId,
            b.BankName,
            b.BankCode,
            b.AccountNumber,
            b.Clabe,
            b.Currency,
            b.BeneficiaryName,
            b.Alias,
            b.IsDefault,
            b.IsActive
        )).ToList();

        return Result<IReadOnlyList<SubcontractorBankAccountDto>>.Success(dtos);
    }

    public async Task<Result<SubcontractorBankAccountDto>> CreateBankAccountAsync(CreateSubcontractorBankAccountRequest request, CancellationToken ct = default)
    {
        var valResult = await _bankAccountValidator.ValidateAsync(request, ct);
        if (!valResult.IsValid)
            return Result<SubcontractorBankAccountDto>.Failure(string.Join("; ", valResult.Errors.Select(e => e.ErrorMessage)));

        var carrier = await _context.SubcontractorCarriers.FirstOrDefaultAsync(c => c.Id == request.SubcontractorCarrierId, ct);
        if (carrier == null)
            return Result<SubcontractorBankAccountDto>.Failure($"No se encontró el permisionario {request.SubcontractorCarrierId}.");

        if (request.IsDefault)
        {
            var existingDefaults = await _context.SubcontractorBankAccounts
                .Where(b => b.SubcontractorCarrierId == request.SubcontractorCarrierId && b.IsDefault)
                .ToListAsync(ct);
            foreach (var b in existingDefaults)
                b.IsDefault = false;
        }

        var account = new SubcontractorBankAccount
        {
            SubcontractorCarrierId = request.SubcontractorCarrierId,
            BankName = request.BankName.Trim(),
            BankCode = request.BankCode.Trim(),
            AccountNumber = request.AccountNumber.Trim(),
            Clabe = request.Clabe.Trim(),
            Currency = string.IsNullOrWhiteSpace(request.Currency) ? "MXN" : request.Currency.Trim().ToUpperInvariant(),
            BeneficiaryName = request.BeneficiaryName.Trim(),
            Alias = request.Alias.Trim(),
            IsDefault = request.IsDefault,
            IsActive = true,
            CreatedAtUtc = DateTime.UtcNow
        };

        _context.SubcontractorBankAccounts.Add(account);
        await _context.SaveChangesAsync(ct);

        return Result<SubcontractorBankAccountDto>.Success(new SubcontractorBankAccountDto(
            account.Id,
            account.SubcontractorCarrierId,
            account.BankName,
            account.BankCode,
            account.AccountNumber,
            account.Clabe,
            account.Currency,
            account.BeneficiaryName,
            account.Alias,
            account.IsDefault,
            account.IsActive
        ));
    }

    public async Task<Result<SubcontractorVehicleAssignmentDto>> AssignVehicleAsync(AssignSubcontractorVehicleRequest request, CancellationToken ct = default)
    {
        var valResult = await _vehicleAssignmentValidator.ValidateAsync(request, ct);
        if (!valResult.IsValid)
            return Result<SubcontractorVehicleAssignmentDto>.Failure(string.Join("; ", valResult.Errors.Select(e => e.ErrorMessage)));

        var carrier = await _context.SubcontractorCarriers.FirstOrDefaultAsync(c => c.Id == request.SubcontractorCarrierId, ct);
        if (carrier == null)
            return Result<SubcontractorVehicleAssignmentDto>.Failure($"No se encontró el permisionario con Id {request.SubcontractorCarrierId}.");

        var policy = _policyProvider.GetPolicy<ISubcontractorCarrierPolicy>(carrier.CompanyId);

        var assignment = new SubcontractorVehicleAssignment
        {
            SubcontractorCarrierId = request.SubcontractorCarrierId,
            AssignmentOrderId = request.AssignmentOrderId,
            UnitEconomicNumber = request.UnitEconomicNumber.Trim().ToUpperInvariant(),
            UnitPlate = request.UnitPlate.Trim().ToUpperInvariant(),
            UnitYear = request.UnitYear.Trim(),
            VehicleConfiguration = string.IsNullOrWhiteSpace(request.VehicleConfiguration) ? "T3S2" : request.VehicleConfiguration.Trim().ToUpperInvariant(),
            InsuranceCompany = request.InsuranceCompany.Trim(),
            InsurancePolicyNumber = request.InsurancePolicyNumber.Trim(),
            InsuranceExpirationUtc = request.InsuranceExpirationUtc,
            OperatorFullName = request.OperatorFullName.Trim(),
            OperatorRfc = request.OperatorRfc.Trim().ToUpperInvariant(),
            OperatorLicenseNumber = request.OperatorLicenseNumber.Trim(),
            Trailer1Plate = request.Trailer1Plate?.Trim().ToUpperInvariant(),
            Trailer1Subtype = request.Trailer1Subtype?.Trim(),
            Trailer2Plate = request.Trailer2Plate?.Trim().ToUpperInvariant(),
            Trailer2Subtype = request.Trailer2Subtype?.Trim(),
            CreatedAtUtc = DateTime.UtcNow
        };

        var policyCheck = policy.ValidateVehicleAssignment(assignment);
        if (!policyCheck.IsSuccess)
            return Result<SubcontractorVehicleAssignmentDto>.Failure(policyCheck.Error);

        _context.SubcontractorVehicleAssignments.Add(assignment);
        await _context.SaveChangesAsync(ct);

        return Result<SubcontractorVehicleAssignmentDto>.Success(new SubcontractorVehicleAssignmentDto(
            assignment.Id,
            assignment.SubcontractorCarrierId,
            carrier.LegalName,
            assignment.AssignmentOrderId,
            assignment.UnitEconomicNumber,
            assignment.UnitPlate,
            assignment.UnitYear,
            assignment.VehicleConfiguration,
            assignment.InsuranceCompany,
            assignment.InsurancePolicyNumber,
            assignment.InsuranceExpirationUtc,
            assignment.OperatorFullName,
            assignment.OperatorRfc,
            assignment.OperatorLicenseNumber,
            assignment.Trailer1Plate,
            assignment.Trailer1Subtype,
            assignment.Trailer2Plate,
            assignment.Trailer2Subtype,
            assignment.InsuranceExpirationUtc < DateTime.UtcNow
        ));
    }
}
