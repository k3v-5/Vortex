using System;
using System.Net.Mail;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.BeneficiaryMaster.Dtos;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class BeneficiaryMasterService
{
    public async Task<Result<BeneficiaryMailPreferencesLegacyDto>> GetBeneficiaryMailPreferencesLegacyAsync(
        int companyId,
        int beneficiaryId,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0 || beneficiaryId <= 0)
            return Result<BeneficiaryMailPreferencesLegacyDto>.Failure("Empresa y beneficiario son obligatorios.");

        var item = await _dbContext.BeneficiaryMasters
            .AsNoTracking()
            .FirstOrDefaultAsync(b => b.Id == beneficiaryId && b.CompanyId == companyId && !b.IsDeleted, cancellationToken);

        if (item == null)
            return Result<BeneficiaryMailPreferencesLegacyDto>.Failure($"No se encontró el beneficiario con ID {beneficiaryId}.");

        return Result<BeneficiaryMailPreferencesLegacyDto>.Success(MapToMailPreferencesDto(item));
    }

    public async Task<Result<SaveBeneficiaryMailPreferencesLegacyResultDto>> SaveBeneficiaryMailPreferencesLegacyAsync(
        SaveBeneficiaryMailPreferencesLegacyRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request.CompanyId <= 0 || request.BeneficiaryId <= 0)
            return Result<SaveBeneficiaryMailPreferencesLegacyResultDto>.Failure("Empresa y beneficiario son obligatorios.");

        var entity = await _dbContext.BeneficiaryMasters
            .FirstOrDefaultAsync(b => b.Id == request.BeneficiaryId && b.CompanyId == request.CompanyId && !b.IsDeleted, cancellationToken);

        if (entity == null)
            return Result<SaveBeneficiaryMailPreferencesLegacyResultDto>.Failure($"No se encontró el beneficiario con ID {request.BeneficiaryId}.");

        var invoiceEmails = NormalizeAndValidateEmails(request.InvoiceEmails, "Correos Facturas");
        if (!invoiceEmails.IsSuccess)
            return Result<SaveBeneficiaryMailPreferencesLegacyResultDto>.Failure(invoiceEmails.Error!);

        var paymentEmails = NormalizeAndValidateEmails(request.PaymentEmails, "Correos Pagos");
        if (!paymentEmails.IsSuccess)
            return Result<SaveBeneficiaryMailPreferencesLegacyResultDto>.Failure(paymentEmails.Error!);

        entity.SendInvoiceEmails = request.SendInvoiceEmails;
        entity.SendPaymentEmails = request.SendPaymentEmails;
        entity.InvoiceEmails = invoiceEmails.Value!;
        entity.PaymentEmails = paymentEmails.Value!;
        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();

        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<SaveBeneficiaryMailPreferencesLegacyResultDto>.Success(
            new SaveBeneficiaryMailPreferencesLegacyResultDto(MapToMailPreferencesDto(entity), "Información registrada correctamente"));
    }

    private static Result<string> NormalizeAndValidateEmails(string? rawEmails, string fieldLabel)
    {
        if (string.IsNullOrWhiteSpace(rawEmails))
            return Result<string>.Success(string.Empty);

        var tokens = rawEmails.Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        foreach (var token in tokens)
        {
            if (!MailAddress.TryCreate(token, out _))
                return Result<string>.Failure($"Correo inválido en {fieldLabel}: '{token}'.");
        }

        return Result<string>.Success(string.Join(", ", tokens));
    }

    private static BeneficiaryMailPreferencesLegacyDto MapToMailPreferencesDto(Domain.Entities.BeneficiaryMaster b) => new(
        b.Id,
        b.CompanyId,
        b.LegalName,
        b.TaxId,
        b.IsCustomer,
        b.IsVendor,
        b.SendInvoiceEmails,
        b.SendPaymentEmails,
        b.InvoiceEmails,
        b.PaymentEmails
    );
}
