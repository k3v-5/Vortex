using System;
using Vortex.Application.Features.ItAssets.DTOs;
using FluentValidation;

namespace Vortex.Application.Features.ItAssets.Validators;

public class CreateComputerAssetRequestValidator : AbstractValidator<CreateComputerAssetRequest>
{
    public CreateComputerAssetRequestValidator()
    {
        RuleFor(x => x.SerialNumber).NotEmpty().MaximumLength(150);
        RuleFor(x => x.Brand).NotEmpty().MaximumLength(150);
        RuleFor(x => x.Model).NotEmpty().MaximumLength(150);
        RuleFor(x => x.RamGb).GreaterThan(0).LessThanOrEqualTo(2048);
        RuleFor(x => x.CommercialValue).GreaterThanOrEqualTo(0);
        RuleFor(x => x.ComputerTypeId).GreaterThan(0);
    }
}

public class CreateComputerAccessoryRequestValidator : AbstractValidator<CreateComputerAccessoryRequest>
{
    public CreateComputerAccessoryRequestValidator()
    {
        RuleFor(x => x.AccessoryType).NotEmpty().MaximumLength(50);
        RuleFor(x => x.Brand).NotEmpty().MaximumLength(100);
        RuleFor(x => x.CommercialValue).GreaterThanOrEqualTo(0);
    }
}

public class AssignComputerAssetRequestValidator : AbstractValidator<AssignComputerAssetRequest>
{
    public AssignComputerAssetRequestValidator()
    {
        RuleFor(x => x.WorkerId).GreaterThan(0);
        RuleFor(x => x.WorkerName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.ComputerAssetId).GreaterThan(0);
    }
}

public class CreateComputerTypeRequestValidator : AbstractValidator<CreateComputerTypeRequest>
{
    public CreateComputerTypeRequestValidator()
    {
        RuleFor(x => x.Code).NotEmpty().MaximumLength(50);
        RuleFor(x => x.Description).NotEmpty().MaximumLength(200);
    }
}

public class InstallVehicleTechAccessoryRequestValidator : AbstractValidator<InstallVehicleTechAccessoryRequest>
{
    public InstallVehicleTechAccessoryRequestValidator()
    {
        RuleFor(x => x.UnitId).GreaterThan(0);
        RuleFor(x => x.UnitCode).NotEmpty().MaximumLength(50);
        RuleFor(x => x.AccessoryType).NotEmpty().MaximumLength(50);
        RuleFor(x => x.SerialNumber).NotEmpty().MaximumLength(100);
    }
}

public class CreateAssetInvoiceRecordRequestValidator : AbstractValidator<CreateAssetInvoiceRecordRequest>
{
    public CreateAssetInvoiceRecordRequestValidator()
    {
        RuleFor(x => x.InvoiceFolio).NotEmpty().MaximumLength(50);
        RuleFor(x => x.VendorRfc).NotEmpty().Length(12, 13);
        RuleFor(x => x.VendorName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.TotalAmountMxn).GreaterThan(0);
        RuleFor(x => x.DepreciationYears).InclusiveBetween(1, 10);
    }
}

public class RegisterVaultFileRequestValidator : AbstractValidator<RegisterVaultFileRequest>
{
    public RegisterVaultFileRequestValidator()
    {
        RuleFor(x => x.OriginalFileName).NotEmpty().MaximumLength(250);
        RuleFor(x => x.MimeType).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Sha256Checksum).NotEmpty().Length(64);
        RuleFor(x => x.FileSizeBytes).GreaterThan(0);
        RuleFor(x => x.StoragePathOrKey).NotEmpty().MaximumLength(500);
    }
}

public class GenerateSecurityTokenRequestValidator : AbstractValidator<GenerateSecurityTokenRequest>
{
    public GenerateSecurityTokenRequestValidator()
    {
        RuleFor(x => x.WorkerId).GreaterThan(0);
        RuleFor(x => x.Purpose).NotEmpty().MaximumLength(100);
    }
}
