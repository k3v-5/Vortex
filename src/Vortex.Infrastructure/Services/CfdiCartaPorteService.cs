using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Common.Results;
using Vortex.Application.Features.BillingCartaPorte.Dtos;
using Vortex.Application.Features.BillingCartaPorte.Services;
using Vortex.Application.Common.Fiscal;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Application.Tenancy;
using Vortex.Infrastructure.Data;
using Vortex.PacEmulator.Contracts;
using Vortex.PacEmulator.Models;
using Vortex.PacEmulator.Services;

namespace Vortex.Infrastructure.Services;

public partial class CfdiCartaPorteService : ICfdiCartaPorteService
{
    private readonly VortexDbContext _context;
    private readonly ITenantPolicyProvider _policyProvider;
    private readonly IPacTimbradoService _pacService;
    private readonly IPacProviderInfoService? _pacProviderInfo;

    public CfdiCartaPorteService(
        VortexDbContext context,
        ITenantPolicyProvider policyProvider,
        IPacTimbradoService? pacService = null,
        IPacProviderInfoService? pacProviderInfo = null)
    {
        _context = context;
        _policyProvider = policyProvider;
        _pacService = pacService ?? new PacTimbradoEmulatorService();
        _pacProviderInfo = pacProviderInfo;
    }

    public async Task<Result<PagedResult<CfdiCartaPorteDocumentDto>>> GetCartaPorteDocumentsAsync(
        int companyId,
        string? searchTerm,
        string? status,
        int pageNumber,
        int pageSize,
        CancellationToken ct = default)
    {
        var query = _context.CfdiCartaPorteDocuments
            .Include(d => d.Locations)
            .Include(d => d.Merchandises)
            .Include(d => d.FederalTransport)
            .Include(d => d.Insurance)
            .Where(d => d.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var term = searchTerm.Trim().ToLower();
            query = query.Where(d => d.Folio.ToLower().Contains(term)
                                  || d.ClientName.ToLower().Contains(term)
                                  || d.VehiclePlates.ToLower().Contains(term)
                                  || d.OperatorName.ToLower().Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(status))
        {
            query = query.Where(d => d.StampingStatus == status);
        }

        var totalCount = await query.CountAsync(ct);
        if (totalCount == 0)
        {
            await SeedInitialDataAsync(companyId, ct);
            totalCount = await query.CountAsync(ct);
        }

        var items = await query
            .OrderByDescending(d => d.CreatedAtUtc)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(d => MapToDto(d))
            .ToListAsync(ct);

        return Result<PagedResult<CfdiCartaPorteDocumentDto>>.Success(
            new PagedResult<CfdiCartaPorteDocumentDto>(items, totalCount, pageNumber, pageSize));
    }

    public async Task<Result<CfdiCartaPorteDocumentDto>> GetCartaPorteDocumentByIdAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        var document = await _context.CfdiCartaPorteDocuments
            .Include(d => d.Locations)
            .Include(d => d.Merchandises)
            .Include(d => d.FederalTransport)
            .Include(d => d.Insurance)
            .FirstOrDefaultAsync(d => d.CompanyId == companyId && d.Id == id, ct);

        if (document == null)
            return Result<CfdiCartaPorteDocumentDto>.Failure("El documento de Carta Porte no fue encontrado.");

        return Result<CfdiCartaPorteDocumentDto>.Success(MapToDto(document));
    }

    public async Task<Result<CfdiCartaPorteDocumentDto>> CreateCartaPorteDocumentAsync(
        CreateCfdiCartaPorteRequest request,
        CancellationToken ct = default)
    {
        var policy = _policyProvider.GetPolicy<ICfdiCartaPortePolicy>(request.CompanyId);

        if (request.DocumentType == "Traslado" && !policy.AllowSelfTransportTraslado())
        {
            return Result<CfdiCartaPorteDocumentDto>.Failure("La política empresarial no autoriza la emisión de cartas porte de traslado en medios propios.");
        }

        if (policy.RequireStrictInsuranceValidation() && request.Insurance == null)
        {
            return Result<CfdiCartaPorteDocumentDto>.Failure("La política empresarial requiere el registro obligatorio de póliza de responsabilidad civil vigente.");
        }

        var document = new CfdiCartaPorteDocument
        {
            CompanyId = request.CompanyId,
            Folio = request.Folio,
            Series = request.Series,
            CcpVersion = request.CcpVersion,
            DocumentType = request.DocumentType,
            RelatedTripOrderId = request.RelatedTripOrderId,
            TripReferenceFolio = request.TripReferenceFolio,
            EconomicNumber = request.EconomicNumber,
            VehiclePlates = request.VehiclePlates,
            OperatorName = request.OperatorName,
            OperatorTaxId = request.OperatorTaxId,
            ClientName = request.ClientName,
            ClientTaxId = request.ClientTaxId,
            TotalDistanceKm = request.TotalDistanceKm,
            TotalGrossWeightKg = request.TotalGrossWeightKg,
            SubtotalAmount = request.SubtotalAmount,
            TaxIvaAmount = request.TaxIvaAmount,
            TaxRetainedAmount = request.TaxRetainedAmount,
            TotalAmount = request.TotalAmount,
            StampingStatus = "BORRADOR",
            Notes = request.Notes,
            CreatedAtUtc = DateTime.UtcNow
        };

        if (request.Locations != null)
        {
            foreach (var loc in request.Locations)
            {
                document.Locations.Add(new CartaPorteLocation
                {
                    LocationType = loc.LocationType,
                    SequenceOrder = loc.SequenceOrder,
                    LocationCodeIdSat = loc.LocationCodeIdSat,
                    TaxIdRfc = loc.TaxIdRfc,
                    NameOrBusinessName = loc.NameOrBusinessName,
                    EstimatedDateTimeUtc = loc.EstimatedDateTimeUtc,
                    DistanceTraveledKm = loc.DistanceTraveledKm,
                    Street = loc.Street,
                    ExteriorNumber = loc.ExteriorNumber,
                    InteriorNumber = loc.InteriorNumber,
                    ColonyName = loc.ColonyName,
                    MunicipalityName = loc.MunicipalityName,
                    StateCode = loc.StateCode,
                    CountryCode = loc.CountryCode,
                    PostalCode = loc.PostalCode
                });
            }
        }

        if (request.Merchandises != null)
        {
            foreach (var m in request.Merchandises)
            {
                document.Merchandises.Add(new CartaPorteMerchandise
                {
                    SatProductCode = m.SatProductCode,
                    Description = m.Description,
                    Quantity = m.Quantity,
                    SatUnitCode = m.SatUnitCode,
                    WeightInKg = m.WeightInKg,
                    DeclaredValueAmount = m.DeclaredValueAmount,
                    CurrencyCode = m.CurrencyCode,
                    IsHazardousMaterial = m.IsHazardousMaterial,
                    HazardousMaterialCode = m.HazardousMaterialCode,
                    PackagingCode = m.PackagingCode,
                    TariffFractionCode = m.TariffFractionCode,
                    ForeignTradeUuid = m.ForeignTradeUuid
                });
            }
        }

        if (request.FederalTransport != null)
        {
            document.FederalTransport = new CartaPorteFederalTransport
            {
                SctPermitType = request.FederalTransport.SctPermitType,
                SctPermitNumber = request.FederalTransport.SctPermitNumber,
                VehicleConfigurationSat = request.FederalTransport.VehicleConfigurationSat,
                LicensePlates = request.FederalTransport.LicensePlates,
                ModelYear = request.FederalTransport.ModelYear,
                GrossVehicleWeightTons = request.FederalTransport.GrossVehicleWeightTons,
                Trailer1SubtypeSat = request.FederalTransport.Trailer1SubtypeSat,
                Trailer1Plates = request.FederalTransport.Trailer1Plates,
                Trailer2SubtypeSat = request.FederalTransport.Trailer2SubtypeSat,
                Trailer2Plates = request.FederalTransport.Trailer2Plates
            };
        }

        if (request.Insurance != null)
        {
            document.Insurance = new CartaPorteInsurance
            {
                CivilLiabilityInsurer = request.Insurance.CivilLiabilityInsurer,
                CivilLiabilityPolicyNumber = request.Insurance.CivilLiabilityPolicyNumber,
                EnvironmentalInsurer = request.Insurance.EnvironmentalInsurer,
                EnvironmentalPolicyNumber = request.Insurance.EnvironmentalPolicyNumber,
                CargoInsurer = request.Insurance.CargoInsurer,
                CargoPolicyNumber = request.Insurance.CargoPolicyNumber,
                InsuranceCoverageAmount = request.Insurance.InsuranceCoverageAmount
            };
        }

        _context.CfdiCartaPorteDocuments.Add(document);
        await _context.SaveChangesAsync(ct);

        return Result<CfdiCartaPorteDocumentDto>.Success(MapToDto(document));
    }

    public async Task<Result<CfdiCartaPorteDocumentDto>> StampCartaPorteFiscalAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        var document = await _context.CfdiCartaPorteDocuments
            .Include(d => d.Locations)
            .Include(d => d.Merchandises)
            .Include(d => d.FederalTransport)
            .Include(d => d.Insurance)
            .FirstOrDefaultAsync(d => d.CompanyId == companyId && d.Id == id, ct);

        if (document == null)
            return Result<CfdiCartaPorteDocumentDto>.Failure("El documento de Carta Porte no fue encontrado.");

        if (document.StampingStatus == "TIMBRADO")
            return Result<CfdiCartaPorteDocumentDto>.Failure("El documento ya se encuentra timbrado ante el SAT.");

        if (document.StampingStatus == "CANCELADO")
            return Result<CfdiCartaPorteDocumentDto>.Failure("No se puede timbrar un documento que ha sido cancelado.");

        var pacRequestResult = await BuildPacCartaPorteRequestAsync(document, ct);
        if (pacRequestResult.IsFailure)
            return Result<CfdiCartaPorteDocumentDto>.Failure(pacRequestResult.Error, pacRequestResult.ErrorCode);

        var stampResult = await _pacService.TimbrarCfdiAsync(pacRequestResult.Value, ct);
        if (stampResult.IsFailure)
            return Result<CfdiCartaPorteDocumentDto>.Failure($"Fallo en timbrado Carta Porte ante PAC: {stampResult.Error}", stampResult.ErrorCode);

        var timbre = stampResult.Value;
        document.StampingStatus = "TIMBRADO";
        document.SatFiscalUuid = timbre.Uuid;
        document.StampedAtUtc = timbre.FechaTimbradoUtc;
        document.PacProviderName = _pacProviderInfo?.GetActiveProviderInfo().ActiveProvider ?? "Sandbox";
        document.DigitalStampSat = timbre.SelloSAT;
        document.DigitalStampEmisor = timbre.SelloCFD;
        document.OriginalString = timbre.CadenaOriginalSAT;
        document.QrCodeUrl = timbre.QrCodeString;

        await _context.SaveChangesAsync(ct);

        return Result<CfdiCartaPorteDocumentDto>.Success(MapToDto(document));
    }

    public async Task<Result<CfdiCartaPorteCancellationLogDto>> CancelCartaPorteFiscalAsync(
        CancelCartaPorteFiscalRequest request,
        CancellationToken ct = default)
    {
        var document = await _context.CfdiCartaPorteDocuments
            .FirstOrDefaultAsync(d => d.CompanyId == request.CompanyId && d.Id == request.CartaPorteId, ct);

        if (document == null)
            return Result<CfdiCartaPorteCancellationLogDto>.Failure("El documento de Carta Porte no fue encontrado.");

        if (document.StampingStatus != "TIMBRADO")
            return Result<CfdiCartaPorteCancellationLogDto>.Failure("Solo los comprobantes timbrados pueden ser cancelados ante el SAT.");

        if (request.CancellationReasonCode == "01" && string.IsNullOrWhiteSpace(request.SubstitutionSatUuid))
            return Result<CfdiCartaPorteCancellationLogDto>.Failure("Para motivo de cancelación 01 es obligatorio indicar el UUID de sustitución.");

        var company = await _context.Companies.AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == request.CompanyId, ct);
        var emisorRfc = company?.Rfc?.Trim();
        if (string.IsNullOrWhiteSpace(emisorRfc))
            return Result<CfdiCartaPorteCancellationLogDto>.Failure("La empresa emisora no tiene RFC configurado para cancelar la Carta Porte.", "COMPANY_TAX_DATA_REQUIRED");

        var cancelResult = await _pacService.CancelarCfdiAsync(new PacCancelacionRequest(
            Uuid: document.SatFiscalUuid ?? string.Empty,
            RfcEmisor: emisorRfc,
            RfcReceptor: document.ClientTaxId,
            Total: document.TotalAmount,
            MotivoCancelacion: request.CancellationReasonCode,
            FolioSustitucion: request.SubstitutionSatUuid), ct);

        if (cancelResult.IsFailure)
            return Result<CfdiCartaPorteCancellationLogDto>.Failure($"Fallo en cancelación Carta Porte ante PAC: {cancelResult.Error}", cancelResult.ErrorCode);

        document.StampingStatus = "CANCELADO";

        var log = new CfdiCartaPorteCancellationLog
        {
            CompanyId = request.CompanyId,
            CartaPorteDocumentId = document.Id,
            Folio = document.Folio,
            SatFiscalUuid = document.SatFiscalUuid ?? string.Empty,
            CancellationReasonCode = request.CancellationReasonCode,
            SubstitutionSatUuid = request.SubstitutionSatUuid,
            RequestedByUserName = request.RequestedByUserName,
            JustificationComments = request.JustificationComments,
            SatCancellationStatus = cancelResult.Value.EstatusCancelacion,
            SatAcknowledgmentXml = cancelResult.Value.AcuseCancelacionXml,
            CancelledAtUtc = cancelResult.Value.FechaCancelacionUtc
        };

        _context.CfdiCartaPorteCancellationLogs.Add(log);
        await _context.SaveChangesAsync(ct);

        return Result<CfdiCartaPorteCancellationLogDto>.Success(new CfdiCartaPorteCancellationLogDto(
            log.Id,
            log.CompanyId,
            log.CartaPorteDocumentId,
            log.Folio,
            log.SatFiscalUuid,
            log.CancellationReasonCode,
            log.SubstitutionSatUuid,
            log.RequestedByUserName,
            log.JustificationComments,
            log.SatCancellationStatus,
            log.SatAcknowledgmentXml,
            log.CancelledAtUtc
        ));
    }

    public async Task<Result<CartaPortePrintPayload>> GetPrintableRepresentationAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        var document = await _context.CfdiCartaPorteDocuments
            .Include(d => d.Locations)
            .Include(d => d.Merchandises)
            .Include(d => d.FederalTransport)
            .Include(d => d.Insurance)
            .FirstOrDefaultAsync(d => d.CompanyId == companyId && d.Id == id, ct);

        if (document == null)
            return Result<CartaPortePrintPayload>.Failure("El documento de Carta Porte no fue encontrado.");

        var satUuid = document.SatFiscalUuid ?? "SIN-TIMBRAR";
        var qrBase64 = Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(document.QrCodeUrl ?? satUuid));
        var printableHtml = $@"<div class='carta-porte-print'>
            <h2>Representación Digital Oficial de CFDI 4.0 con Complemento Carta Porte {document.CcpVersion}</h2>
            <p><strong>Folio:</strong> {document.Folio} | <strong>Tipo:</strong> {document.DocumentType} | <strong>Estado:</strong> {document.StampingStatus}</p>
            <p><strong>UUID SAT:</strong> {satUuid}</p>
            <p><strong>Cliente:</strong> {document.ClientName} ({document.ClientTaxId})</p>
            <p><strong>Operador:</strong> {document.OperatorName} | <strong>Unidad:</strong> {document.EconomicNumber} ({document.VehiclePlates})</p>
            <p><strong>Total Importe:</strong> ${document.TotalAmount:N2} MXN | <strong>Peso Bruto:</strong> {document.TotalGrossWeightKg:N2} kg</p>
        </div>";

        return Result<CartaPortePrintPayload>.Success(new CartaPortePrintPayload(
            document.Id,
            document.Folio,
            satUuid,
            qrBase64,
            document.OriginalString ?? string.Empty,
            document.DigitalStampSat ?? string.Empty,
            document.DigitalStampEmisor ?? string.Empty,
            printableHtml
        ));
    }
}
