using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.FiscalAudit.DTOs;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class ImssFiscalConfrontaService
{
    public async Task<Result<List<XmlCfdiAuditRecordDto>>> GetXmlCfdiAuditsAsync(int companyId)
    {

        var items = await _context.XmlCfdiAuditRecords
            .Where(x => x.CompanyId == companyId)
            .OrderByDescending(x => x.EmissionDateUtc)
            .Select(x => new XmlCfdiAuditRecordDto(
                x.Id,
                x.CompanyId,
                x.Uuid,
                x.Folio,
                x.Series,
                x.CfdiType,
                x.IssuerRfc,
                x.IssuerName,
                x.ReceiverRfc,
                x.ReceiverName,
                x.EmissionDateUtc,
                x.StampedDateUtc,
                x.SubtotalMxn,
                x.TotalTaxesMxn,
                x.TotalAmountMxn,
                x.PacRfc,
                x.SatStatus,
                x.SatCancellationDateUtc,
                x.HasValidDigitalStamp,
                x.HasValidXmlSchema,
                x.ValidationNotes,
                x.XmlContentSnippet))
            .ToListAsync();

        return Result<List<XmlCfdiAuditRecordDto>>.Success(items);
    }

    public async Task<Result<XmlCfdiAuditRecordDto>> IngestXmlCfdiAuditAsync(IngestXmlCfdiAuditRequest request, int companyId)
    {
        var policy = _policyProvider.GetPolicy<IImssFiscalAuditPolicy>(companyId);

        if (policy.RequirePacSignatureVerificationOnIngest && !request.HasValidDigitalStamp)
        {
            return Result<XmlCfdiAuditRecordDto>.Failure("INVALID_DIGITAL_STAMP", "El comprobante XML carece de sello digital válido de emisor o PAC autorizado.");
        }

        var exists = await _context.XmlCfdiAuditRecords.AnyAsync(x => x.CompanyId == companyId && x.Uuid == request.Uuid);
        if (exists)
            return Result<XmlCfdiAuditRecordDto>.Failure("DUPLICATE_UUID", $"El comprobante con UUID '{request.Uuid}' ya se encuentra registrado.");

        var xmlRecord = new XmlCfdiAuditRecord
        {
            CompanyId = companyId,
            Uuid = request.Uuid,
            Folio = request.Folio,
            Series = request.Series,
            CfdiType = request.CfdiType,
            IssuerRfc = request.IssuerRfc,
            IssuerName = request.IssuerName,
            ReceiverRfc = request.ReceiverRfc,
            ReceiverName = request.ReceiverName,
            EmissionDateUtc = request.EmissionDateUtc,
            StampedDateUtc = request.StampedDateUtc,
            SubtotalMxn = request.SubtotalMxn,
            TotalTaxesMxn = request.TotalTaxesMxn,
            TotalAmountMxn = request.TotalAmountMxn,
            PacRfc = request.PacRfc,
            SatStatus = "VIGENTE",
            HasValidDigitalStamp = request.HasValidDigitalStamp,
            HasValidXmlSchema = request.HasValidXmlSchema,
            ValidationNotes = request.ValidationNotes,
            XmlContentSnippet = request.XmlContentSnippet
        };

        _context.XmlCfdiAuditRecords.Add(xmlRecord);
        await _context.SaveChangesAsync();

        return Result<XmlCfdiAuditRecordDto>.Success(new XmlCfdiAuditRecordDto(
            xmlRecord.Id,
            xmlRecord.CompanyId,
            xmlRecord.Uuid,
            xmlRecord.Folio,
            xmlRecord.Series,
            xmlRecord.CfdiType,
            xmlRecord.IssuerRfc,
            xmlRecord.IssuerName,
            xmlRecord.ReceiverRfc,
            xmlRecord.ReceiverName,
            xmlRecord.EmissionDateUtc,
            xmlRecord.StampedDateUtc,
            xmlRecord.SubtotalMxn,
            xmlRecord.TotalTaxesMxn,
            xmlRecord.TotalAmountMxn,
            xmlRecord.PacRfc,
            xmlRecord.SatStatus,
            xmlRecord.SatCancellationDateUtc,
            xmlRecord.HasValidDigitalStamp,
            xmlRecord.HasValidXmlSchema,
            xmlRecord.ValidationNotes,
            xmlRecord.XmlContentSnippet));
    }

    public async Task<Result<XmlCfdiAuditRecordDto>> ReconcileSatCancellationAsync(ReconcileSatCancellationRequest request, int companyId)
    {
        var record = await _context.XmlCfdiAuditRecords.FirstOrDefaultAsync(x => x.Id == request.Id && x.CompanyId == companyId);
        if (record == null)
            return Result<XmlCfdiAuditRecordDto>.Failure("XML_NOT_FOUND", "El registro XML no fue encontrado.");

        record.SatStatus = "CANCELADO";
        record.SatCancellationDateUtc = request.SatCancellationDateUtc;
        record.ValidationNotes = $"Cancelación confirmada ante SAT: {request.ReasonNotes}";

        await _context.SaveChangesAsync();

        return Result<XmlCfdiAuditRecordDto>.Success(new XmlCfdiAuditRecordDto(
            record.Id,
            record.CompanyId,
            record.Uuid,
            record.Folio,
            record.Series,
            record.CfdiType,
            record.IssuerRfc,
            record.IssuerName,
            record.ReceiverRfc,
            record.ReceiverName,
            record.EmissionDateUtc,
            record.StampedDateUtc,
            record.SubtotalMxn,
            record.TotalTaxesMxn,
            record.TotalAmountMxn,
            record.PacRfc,
            record.SatStatus,
            record.SatCancellationDateUtc,
            record.HasValidDigitalStamp,
            record.HasValidXmlSchema,
            record.ValidationNotes,
            record.XmlContentSnippet));
    }

    public async Task<Result<List<FiscalTaxMasterDto>>> GetFiscalTaxesAsync(int companyId)
    {

        var items = await _context.FiscalTaxMasters
            .Where(x => x.CompanyId == companyId)
            .OrderBy(x => x.TaxCode)
            .Select(x => new FiscalTaxMasterDto(
                x.Id,
                x.CompanyId,
                x.TaxCode,
                x.Name,
                x.TaxType,
                x.SatTaxCode,
                x.RatePercentage,
                x.IsFactorCuota,
                x.AppliesToFreight,
                x.IsActive,
                x.Description))
            .ToListAsync();

        return Result<List<FiscalTaxMasterDto>>.Success(items);
    }

    public async Task<Result<FiscalTaxMasterDto>> CreateFiscalTaxAsync(CreateFiscalTaxMasterRequest request, int companyId)
    {
        var exists = await _context.FiscalTaxMasters.AnyAsync(x => x.CompanyId == companyId && x.TaxCode == request.TaxCode);
        if (exists)
            return Result<FiscalTaxMasterDto>.Failure("DUPLICATE_CODE", $"Ya existe un impuesto con el código '{request.TaxCode}'.");

        var tax = new FiscalTaxMaster
        {
            CompanyId = companyId,
            TaxCode = request.TaxCode,
            Name = request.Name,
            TaxType = request.TaxType,
            SatTaxCode = request.SatTaxCode,
            RatePercentage = request.RatePercentage,
            IsFactorCuota = request.IsFactorCuota,
            AppliesToFreight = request.AppliesToFreight,
            IsActive = true,
            Description = request.Description
        };

        _context.FiscalTaxMasters.Add(tax);
        await _context.SaveChangesAsync();

        return Result<FiscalTaxMasterDto>.Success(new FiscalTaxMasterDto(
            tax.Id,
            tax.CompanyId,
            tax.TaxCode,
            tax.Name,
            tax.TaxType,
            tax.SatTaxCode,
            tax.RatePercentage,
            tax.IsFactorCuota,
            tax.AppliesToFreight,
            tax.IsActive,
            tax.Description));
    }
}
