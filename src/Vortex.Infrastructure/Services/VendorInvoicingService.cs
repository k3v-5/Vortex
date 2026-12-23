using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services;

public partial class VendorInvoicingService : IVendorInvoicingService
{
    private readonly VortexDbContext _dbContext;
    private readonly ITenantPolicyProvider _policyProvider;
    private readonly ITenantContext _tenantContext;
    private readonly ILogger<VendorInvoicingService> _logger;

    public VendorInvoicingService(
        VortexDbContext dbContext,
        ITenantPolicyProvider policyProvider,
        ITenantContext tenantContext,
        ILogger<VendorInvoicingService> logger)
    {
        _dbContext = dbContext;
        _policyProvider = policyProvider;
        _tenantContext = tenantContext;
        _logger = logger;
    }

    public async Task<Result<VendorTaxInvoiceDto>> CreateVendorInvoiceAsync(RegisterVendorInvoiceRequest request, CancellationToken cancellationToken = default)
    {
        var companyId = request.CompanyId > 0 ? request.CompanyId : _tenantContext.CurrentCompanyId;
        var policy = _policyProvider.GetPolicy<IVendorInvoicingPolicy>(companyId);

        var existsUuid = await _dbContext.VendorTaxInvoices
            .AnyAsync(i => i.FiscalUuid.ToLower() == request.FiscalUuid.ToLower(), cancellationToken);

        if (existsUuid)
        {
            return Result<VendorTaxInvoiceDto>.Failure($"La factura con UUID fiscal {request.FiscalUuid} ya se encuentra registrada en la bóveda.");
        }

        if (request.PurchaseOrderTotalExpected.HasValue && request.PurchaseOrderTotalExpected.Value > 0)
        {
            var (isMatchValid, matchError) = policy.ValidatePurchaseOrderMatch(request.TotalAmount, request.PurchaseOrderTotalExpected.Value);
            if (!isMatchValid)
            {
                return Result<VendorTaxInvoiceDto>.Failure(matchError!);
            }
        }

        var calculatedIvaWithholding = request.IvaWithholdingAmount ?? 0m;
        if (calculatedIvaWithholding == 0m)
        {
            calculatedIvaWithholding = policy.CalculateFreightIvaWithholding(
                request.SubtotalAmount,
                request.ExpenseCategory,
                request.ExpenseCategory == VendorExpenseCategory.FletePermisionarioTercero
            );
        }

        var internalFolio = $"CXP-{DateTime.UtcNow:yyyyMM}-{Guid.NewGuid().ToString("N")[..6].ToUpper()}";

        var invoice = new VendorTaxInvoice
        {
            CompanyId = companyId,
            InternalFolio = internalFolio,
            Series = request.Series ?? string.Empty,
            InvoiceFolio = request.InvoiceFolio,
            FiscalUuid = request.FiscalUuid,
            IssuedAtUtc = request.IssuedAtUtc,
            StampedAtUtc = request.StampedAtUtc ?? request.IssuedAtUtc,
            VendorId = request.VendorId,
            VendorRfc = request.VendorRfc.ToUpperInvariant(),
            VendorLegalName = request.VendorLegalName,
            VendorTaxRegime = request.VendorTaxRegime ?? "601",
            VendorPostalCode = request.VendorPostalCode ?? "64000",
            ReceiverRfc = request.ReceiverRfc ?? "TNO950101XYZ",
            ReceiverLegalName = request.ReceiverLegalName ?? "Vortex Transportes S.A. de C.V.",
            CfdiUse = request.CfdiUse ?? "G03",
            SubtotalAmount = request.SubtotalAmount,
            DiscountAmount = request.DiscountAmount,
            IvaAmount = request.IvaAmount,
            IvaWithholdingAmount = calculatedIvaWithholding,
            IsrWithholdingAmount = request.IsrWithholdingAmount ?? 0m,
            OtherTaxesAmount = 0m,
            TotalAmount = request.TotalAmount,
            OutstandingBalance = request.TotalAmount,
            PaidAmount = 0m,
            CurrencyCode = request.CurrencyCode ?? "MXN",
            ExchangeRate = request.ExchangeRate > 0 ? request.ExchangeRate : 1.0m,
            PaymentMethod = request.PaymentMethod,
            PaymentFormCode = request.PaymentFormCode ?? "99",
            ExpenseCategory = request.ExpenseCategory,
            SatStatus = VendorInvoiceSatStatus.PendienteValidacion,
            Blacklist69BStatus = VendorTaxBlacklistStatus.Limpio,
            ApprovalStatus = VendorInvoiceApprovalStatus.PendienteRevision,
            PurchaseOrderId = request.PurchaseOrderId,
            PurchaseOrderFolio = request.PurchaseOrderFolio,
            XmlStorageUri = request.XmlStorageUri,
            PdfStorageUri = request.PdfStorageUri,
            Notes = request.Notes,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "CxpVaultService"
        };

        if (request.Items != null && request.Items.Count > 0)
        {
            int itemSeq = 1;
            foreach (var itm in request.Items)
            {
                invoice.Items.Add(new VendorBillPurchaseItem
                {
                    ItemNumber = itemSeq++,
                    ProductServiceSatCode = itm.ProductServiceSatCode,
                    UnitOfMeasureSatCode = itm.UnitOfMeasureSatCode,
                    InternalSku = itm.InternalSku,
                    Description = itm.Description,
                    Quantity = itm.Quantity,
                    UnitPrice = itm.UnitPrice,
                    Subtotal = itm.Subtotal,
                    Discount = itm.Discount,
                    IvaRatePercentage = itm.IvaRatePercentage,
                    IvaAmount = itm.IvaAmount,
                    Total = itm.Total,
                    LinkedPurchaseOrderItemId = itm.LinkedPurchaseOrderItemId,
                    LinkedWorkOrderPartId = itm.LinkedWorkOrderPartId,
                    Notes = itm.Notes
                });
            }
        }

        if (request.AddendaFields != null)
        {
            foreach (var kvp in request.AddendaFields)
            {
                invoice.Addendas.Add(new VendorInvoiceAddenda
                {
                    AddendaFormat = "GenericaProveedor",
                    FieldKey = kvp.Key,
                    FieldValue = kvp.Value,
                    DataType = "string",
                    IsMandatory = false,
                    CreatedAtUtc = DateTime.UtcNow
                });
            }
        }

        _dbContext.VendorTaxInvoices.Add(invoice);
        await _dbContext.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Factura de proveedor {InvoiceFolio} (UUID: {FiscalUuid}) registrada en bóveda para empresa {CompanyId}.", invoice.InvoiceFolio, invoice.FiscalUuid, companyId);

        return Result<VendorTaxInvoiceDto>.Success(MapToDto(invoice));
    }

    public async Task<Result<VendorTaxInvoiceDto>> ValidateSatAndBlacklistAsync(ValidateVendorInvoiceSatRequest request, CancellationToken cancellationToken = default)
    {
        var invoice = await _dbContext.VendorTaxInvoices
            .Include(i => i.Items)
            .Include(i => i.Addendas)
            .Include(i => i.CarrierComplements)
            .FirstOrDefaultAsync(i => i.Id == request.InvoiceId, cancellationToken);

        if (invoice == null)
        {
            return Result<VendorTaxInvoiceDto>.Failure($"No se encontró la factura de proveedor con ID {request.InvoiceId}.");
        }

        var policy = _policyProvider.GetPolicy<IVendorInvoicingPolicy>(invoice.CompanyId);

        var (isAllowed, blockReason) = policy.ValidateTaxBlacklist(request.BlacklistStatus);
        invoice.Blacklist69BStatus = request.BlacklistStatus;
        invoice.BlacklistCheckedAtUtc = DateTime.UtcNow;

        if (!isAllowed)
        {
            invoice.SatStatus = VendorInvoiceSatStatus.RechazadoListaNegra69B;
            invoice.ApprovalStatus = VendorInvoiceApprovalStatus.Rechazada;
            invoice.SatValidationMessage = blockReason;
            await _dbContext.SaveChangesAsync(cancellationToken);
            return Result<VendorTaxInvoiceDto>.Failure(blockReason!);
        }

        invoice.SatStatus = request.SatStatus;
        invoice.SatValidationDateUtc = DateTime.UtcNow;
        invoice.SatValidationMessage = request.ValidationMessage ?? "Validación exitosa ante el SAT";

        if (invoice.SatStatus == VendorInvoiceSatStatus.Vigente && invoice.ApprovalStatus == VendorInvoiceApprovalStatus.PendienteRevision)
        {
            invoice.ApprovalStatus = VendorInvoiceApprovalStatus.EnAprobacion;
        }

        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<VendorTaxInvoiceDto>.Success(MapToDto(invoice));
    }

    public async Task<Result<VendorTaxInvoiceDto>> AuthorizeVendorInvoiceAsync(AuthorizeVendorInvoiceRequest request, CancellationToken cancellationToken = default)
    {
        var invoice = await _dbContext.VendorTaxInvoices
            .Include(i => i.Items)
            .Include(i => i.Addendas)
            .Include(i => i.CarrierComplements)
            .FirstOrDefaultAsync(i => i.Id == request.InvoiceId, cancellationToken);

        if (invoice == null)
        {
            return Result<VendorTaxInvoiceDto>.Failure($"No se encontró la factura de proveedor con ID {request.InvoiceId}.");
        }

        if (invoice.SatStatus != VendorInvoiceSatStatus.Vigente)
        {
            return Result<VendorTaxInvoiceDto>.Failure($"No se puede autorizar una factura en estatus SAT {invoice.SatStatus}. Debe estar Vigente ante el SAT.");
        }

        var policy = _policyProvider.GetPolicy<IVendorInvoicingPolicy>(invoice.CompanyId);

        var (requiresCarrierComplement, carrierReason) = policy.EvaluateCarrierComplementRequirement(invoice.ExpenseCategory, invoice.TotalAmount);
        if (requiresCarrierComplement && !invoice.CarrierComplements.Any(c => c.IsVerifiedByLogistics))
        {
            return Result<VendorTaxInvoiceDto>.Failure($"No se puede autorizar: {carrierReason}");
        }

        var (requiresDual, approverRole) = policy.EvaluateApprovalRequirement(invoice.TotalAmount);
        if (requiresDual && !request.DualApprovalGranted)
        {
            return Result<VendorTaxInvoiceDto>.Failure($"Se requiere doble autorización mancomunada ({approverRole}) para autorizar esta factura.");
        }

        var authorizedAtUtc = DateTime.UtcNow;
        invoice.ApprovalStatus = VendorInvoiceApprovalStatus.Aprobada;
        invoice.ApprovedByUsername = request.AuthorizerUsername;
        invoice.ApprovedAtUtc = authorizedAtUtc;
        invoice.ApprovalNotes = request.Notes ?? "Autorización satisfactoria para pago diferido CXP.";

        var rawData = $"{invoice.InternalFolio}|{invoice.FiscalUuid}|{invoice.VendorRfc}|{invoice.TotalAmount:F2}|{authorizedAtUtc:O}|{request.AuthorizerUsername}|{invoice.CompanyId}";
                invoice.DigitalSealSha256 = Vortex.Common.Security.AuditDigestHelper.ComputeHexUpper(rawData);

        await _dbContext.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Factura de proveedor {InvoiceFolio} autorizada por {Authorizer}. Sello: {Seal}", invoice.InvoiceFolio, request.AuthorizerUsername, invoice.DigitalSealSha256);

        return Result<VendorTaxInvoiceDto>.Success(MapToDto(invoice));
    }
}
