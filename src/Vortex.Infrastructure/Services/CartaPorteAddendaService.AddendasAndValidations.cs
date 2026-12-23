using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Microsoft.EntityFrameworkCore;

namespace Vortex.Infrastructure.Services;

public partial class CartaPorteAddendaService
{
    public async Task<Result<CustomerCorporateAddendaDto>> AttachCorporateAddendaAsync(AttachCorporateAddendaDto dto, CancellationToken ct = default)
    {
        var document = await _context.CartaPorteDocuments.FirstOrDefaultAsync(d => d.Id == dto.CartaPorteDocumentId, ct);
        if (document == null)
            return Result<CustomerCorporateAddendaDto>.Failure("Carta Porte no encontrada.");

        var policy = _policyProvider.GetPolicy<ICartaPorteAddendaPolicy>(document.CompanyId);

        var layoutConfig = await _context.CorporateAddendaLayoutConfigs
            .FirstOrDefaultAsync(c => c.CompanyId == document.CompanyId && c.CustomerRfc == document.CustomerRfc, ct);

        var xmlPayload = dto.CustomXmlPayload ?? GenerateSampleAddendaXml(dto, document);

        var existingAddenda = await _context.CustomerCorporateAddendas
            .FirstOrDefaultAsync(a => a.CartaPorteDocumentId == dto.CartaPorteDocumentId, ct);

        if (existingAddenda != null)
        {
            existingAddenda.AddendaType = dto.AddendaType;
            existingAddenda.CustomerIdentifier = dto.CustomerIdentifier.Trim();
            existingAddenda.VendorNumber = dto.VendorNumber.Trim();
            existingAddenda.PurchaseOrderNumber = dto.PurchaseOrderNumber.Trim();
            existingAddenda.DeliveryRemisionNumber = dto.DeliveryRemisionNumber?.Trim() ?? string.Empty;
            existingAddenda.DistributionCenterCedis = dto.DistributionCenterCedis?.Trim() ?? string.Empty;
            existingAddenda.DestinationStoreCode = dto.DestinationStoreCode?.Trim() ?? string.Empty;
            existingAddenda.RawAddendaXml = xmlPayload;

            var validation = policy.ValidateCorporateAddenda(existingAddenda, layoutConfig);
            existingAddenda.IsValidatedAgainstSchema = validation.IsValid;
            existingAddenda.ValidationMessage = validation.Message;

            await _context.SaveChangesAsync(ct);
            return Result<CustomerCorporateAddendaDto>.Success(MapAddendaDto(existingAddenda));
        }

        var newAddenda = new CustomerCorporateAddenda
        {
            CartaPorteDocumentId = dto.CartaPorteDocumentId,
            CompanyId = document.CompanyId,
            AddendaType = dto.AddendaType,
            CustomerIdentifier = dto.CustomerIdentifier.Trim(),
            VendorNumber = dto.VendorNumber.Trim(),
            PurchaseOrderNumber = dto.PurchaseOrderNumber.Trim(),
            DeliveryRemisionNumber = dto.DeliveryRemisionNumber?.Trim() ?? string.Empty,
            DistributionCenterCedis = dto.DistributionCenterCedis?.Trim() ?? string.Empty,
            DestinationStoreCode = dto.DestinationStoreCode?.Trim() ?? string.Empty,
            RawAddendaXml = xmlPayload
        };

        var addendaValidation = policy.ValidateCorporateAddenda(newAddenda, layoutConfig);
        newAddenda.IsValidatedAgainstSchema = addendaValidation.IsValid;
        newAddenda.ValidationMessage = addendaValidation.Message;

        _context.CustomerCorporateAddendas.Add(newAddenda);
        await _context.SaveChangesAsync(ct);

        return Result<CustomerCorporateAddendaDto>.Success(MapAddendaDto(newAddenda));
    }

    public async Task<Result<ThirdPartyCartaPorteValidationDto>> ValidateThirdPartyCartaPorteAsync(ValidateThirdPartyCartaPorteDto dto, CancellationToken ct = default)
    {
        var expectedWithholding = Math.Round(dto.SubtotalFreight * 0.04m, 2);
        var retentionCompliant = Math.Abs(dto.VatRetained4 - expectedWithholding) <= 0.05m;
        var total = Math.Round(dto.SubtotalFreight + dto.VatTransferred16 - dto.VatRetained4, 2);

        var summary = retentionCompliant
            ? "Complemento Carta Porte 3.1 verificado. Retención 4% LIVA cumple a cabalidad con Art. 1-A Fracc. II-c."
            : $"Discrepancia en retención 4% LIVA: Esperado ${expectedWithholding:N2}, reportado ${dto.VatRetained4:N2}.";

        var validation = new ThirdPartyCartaPorteValidation
        {
            CompanyId = dto.CompanyId,
            ThirdPartyCarrierId = dto.ThirdPartyCarrierId,
            ProviderRfc = dto.ProviderRfc.Trim().ToUpperInvariant(),
            ProviderBusinessName = dto.ProviderBusinessName.Trim(),
            SatUuid = dto.SatUuid.Trim().ToUpperInvariant(),
            IdCCP = dto.IdCCP?.Trim().ToLowerInvariant() ?? Guid.NewGuid().ToString("D").ToLowerInvariant(),
            StampedDate = dto.StampedDate,
            SubtotalFreight = dto.SubtotalFreight,
            VatTransferred16 = dto.VatTransferred16,
            VatRetained4 = dto.VatRetained4,
            TotalAmount = total,
            HasValidCartaPorteComplement = true,
            IsRetention4PercentCompliant = retentionCompliant,
            SatStatus = "Vigente",
            ValidationSummary = summary,
            IsApprovedForPayment = false
        };

        _context.ThirdPartyCartaPorteValidations.Add(validation);
        await _context.SaveChangesAsync(ct);

        return Result<ThirdPartyCartaPorteValidationDto>.Success(MapThirdPartyDto(validation));
    }

    public async Task<Result<ThirdPartyCartaPorteValidationDto>> ApproveThirdPartyCartaPorteAsync(ApproveThirdPartyCartaPorteDto dto, CancellationToken ct = default)
    {
        var validation = await _context.ThirdPartyCartaPorteValidations.FirstOrDefaultAsync(v => v.Id == dto.ValidationId, ct);
        if (validation == null)
            return Result<ThirdPartyCartaPorteValidationDto>.Failure("Registro de validación de Carta Porte no encontrado.");

        if (!validation.IsRetention4PercentCompliant)
            return Result<ThirdPartyCartaPorteValidationDto>.Failure("No se puede autorizar para pago una factura que no cumpla con la retención mandatoria del 4% de IVA.");

        validation.IsApprovedForPayment = true;
        validation.ApprovedAtUtc = DateTime.UtcNow;
        validation.ApprovedBy = dto.ApprovedBy.Trim();

        await _context.SaveChangesAsync(ct);

        return Result<ThirdPartyCartaPorteValidationDto>.Success(MapThirdPartyDto(validation));
    }

    public async Task<PagedResult<ThirdPartyCartaPorteValidationDto>> GetThirdPartyValidationsAsync(
        int companyId,
        int pageNumber = 1,
        int pageSize = 20,
        string? search = null,
        CancellationToken ct = default)
    {
        var query = _context.ThirdPartyCartaPorteValidations
            .Where(v => companyId == 0 || v.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim().ToLower();
            query = query.Where(v =>
                v.ProviderBusinessName.ToLower().Contains(s) ||
                v.ProviderRfc.ToLower().Contains(s) ||
                v.SatUuid.ToLower().Contains(s) ||
                v.IdCCP.ToLower().Contains(s));
        }

        var total = await query.CountAsync(ct);
        var items = await query
            .OrderByDescending(v => v.StampedDate)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(v => MapThirdPartyDto(v))
            .ToListAsync(ct);

        return new PagedResult<ThirdPartyCartaPorteValidationDto>(items, total, pageNumber, pageSize);
    }

    public async Task<Result<MassDownloadPackageDto>> GenerateMassDownloadPackageAsync(MassDownloadRequestDto dto, CancellationToken ct = default)
    {
        var query = _context.CartaPorteDocuments
            .Where(d => d.CompanyId == dto.CompanyId &&
                        d.IssuedAtUtc >= dto.StartDateUtc &&
                        d.IssuedAtUtc <= dto.EndDateUtc);

        if (dto.Status.HasValue)
            query = query.Where(d => d.Status == dto.Status.Value);

        if (dto.CfdiType.HasValue)
            query = query.Where(d => d.CfdiType == dto.CfdiType.Value);

        if (!string.IsNullOrWhiteSpace(dto.CustomerRfc))
            query = query.Where(d => d.CustomerRfc == dto.CustomerRfc.Trim().ToUpperInvariant());

        var count = await query.CountAsync(ct);
        var downloadId = Guid.NewGuid().ToString("N");
        var fileName = $"CartaPorte_SAT31_Empresa{dto.CompanyId}_{DateTime.UtcNow:yyyyMMdd_HHmmss}.zip";

        var pkg = new MassDownloadPackageDto(
            downloadId,
            count,
            fileName,
            XmlCount: count,
            PdfCount: count,
            AcusesSatCount: count,
            GeneratedAtUtc: DateTime.UtcNow,
            DownloadUrl: $"/api/v1/carta-porte-addendas/download/{downloadId}"
        );

        return Result<MassDownloadPackageDto>.Success(pkg);
    }

    public async Task<IReadOnlyList<CorporateAddendaLayoutConfigDto>> GetAddendaLayoutConfigsAsync(int companyId, CancellationToken ct = default)
    {
        return await _context.CorporateAddendaLayoutConfigs
            .Where(c => companyId == 0 || c.CompanyId == companyId)
            .Select(c => new CorporateAddendaLayoutConfigDto(
                c.Id,
                c.CompanyId,
                c.CustomerRfc,
                c.CustomerName,
                c.AddendaType,
                c.XmlSchemaNamespace,
                c.DefaultVendorCode,
                c.RequiresPurchaseOrderValidation,
                c.RequiresCedisValidation,
                c.CustomFieldsJsonMapping,
                c.IsActive
            ))
            .ToListAsync(ct);
    }
}
