using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Common.Fiscal;
using Vortex.Application.Features.Treasury.DTOs;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.PacEmulator.Contracts;
using Vortex.PacEmulator.Models;

namespace Vortex.Infrastructure.Services.Treasury;

public sealed class TreasuryPaymentComplementsService
{
    private readonly VortexDbContext _context;
    private readonly ITenantPolicyProvider _policyProvider;
    private readonly ITenantContext _tenantContext;
    private readonly IPacTimbradoService _pacService;
    private readonly IPacProviderInfoService? _pacProviderInfo;
    private readonly ILogger _logger;
    private readonly IValidator<CreatePaymentComplementRequest> _createComplementValidator;

    public TreasuryPaymentComplementsService(
        VortexDbContext context,
        ITenantPolicyProvider policyProvider,
        ITenantContext tenantContext,
        IPacTimbradoService pacService,
        ILogger logger,
        IValidator<CreatePaymentComplementRequest> createComplementValidator,
        IPacProviderInfoService? pacProviderInfo = null)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _policyProvider = policyProvider ?? throw new ArgumentNullException(nameof(policyProvider));
        _tenantContext = tenantContext ?? throw new ArgumentNullException(nameof(tenantContext));
        _pacService = pacService ?? throw new ArgumentNullException(nameof(pacService));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _createComplementValidator = createComplementValidator ?? throw new ArgumentNullException(nameof(createComplementValidator));
        _pacProviderInfo = pacProviderInfo;
    }

    public async Task<Result<IReadOnlyList<PaymentComplementSummaryDto>>> GetPaymentComplementsAsync(
        int? companyId = null,
        string? status = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var query = _context.PaymentComplements
                .Include(p => p.Stamp)
                .Include(p => p.RelatedDocuments)
                .AsNoTracking();

            if (companyId.HasValue && companyId.Value > 0)
            {
                query = query.Where(p => p.CompanyId == companyId.Value);
            }

            if (!string.IsNullOrWhiteSpace(status))
            {
                var upperStatus = status.Trim().ToUpperInvariant();
                query = query.Where(p => p.Status.ToUpper() == upperStatus);
            }

            var complements = await query
                .OrderByDescending(p => p.PaymentDateUtc)
                .ToListAsync(cancellationToken);

            var dtos = complements.Select(TreasuryPaymentComplementMapper.MapToSummary).ToList();
            return Result<IReadOnlyList<PaymentComplementSummaryDto>>.Success(dtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar complementos de pago.");
            return Result<IReadOnlyList<PaymentComplementSummaryDto>>.Failure("No fue posible consultar los complementos de pago.");
        }
    }

    public async Task<Result<PaymentComplementDetailDto>> GetPaymentComplementByIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var complement = await _context.PaymentComplements
                .Include(p => p.Stamp)
                .Include(p => p.RelatedDocuments)
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

            if (complement == null)
            {
                return Result<PaymentComplementDetailDto>.Failure($"Complemento de pago con ID {id} no encontrado.");
            }

            return Result<PaymentComplementDetailDto>.Success(TreasuryPaymentComplementMapper.MapToDetail(complement));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar complemento de pago {Id}.", id);
            return Result<PaymentComplementDetailDto>.Failure("Error al consultar el complemento de pago.");
        }
    }

    public async Task<Result<PaymentComplementDetailDto>> CreatePaymentComplementAsync(
        CreatePaymentComplementRequest request,
        CancellationToken cancellationToken = default)
    {
        var validation = await _createComplementValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
        {
            return Result<PaymentComplementDetailDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));
        }

        try
        {
            var count = await _context.PaymentComplements.CountAsync(cancellationToken);
            var folio = $"REP-{DateTime.UtcNow:yyyy}-{(count + 1):D4}";

            var complement = new PaymentComplement(
                id: 0,
                companyId: request.CompanyId,
                folio: folio,
                series: "REP",
                clientId: request.ClientId,
                clientRfc: request.ClientRfc.Trim().ToUpperInvariant(),
                clientBusinessName: request.ClientBusinessName.Trim(),
                totalAmountPaid: 0m,
                paymentForm: request.PaymentForm,
                currency: request.Currency)
            {
                BankMovementId = request.BankMovementId,
                PaymentDateUtc = request.PaymentDateUtc ?? DateTime.UtcNow,
                CreatedBy = _tenantContext.CurrentUser ?? "SYSTEM",
                CreatedAtUtc = DateTime.UtcNow
            };

            if (request.RelatedDocuments != null)
            {
                foreach (var docReq in request.RelatedDocuments)
                {
                    var invoice = await _context.Invoices
                        .Include(i => i.Timbre)
                        .AsNoTracking()
                        .FirstOrDefaultAsync(i => i.Id == docReq.RelatedInvoiceId, cancellationToken);

                    var invoiceUuid = invoice?.Timbre?.Uuid ?? Guid.NewGuid().ToString().ToUpperInvariant();
                    var invoiceFolio = invoice?.Folio ?? $"FACT-{docReq.RelatedInvoiceId:D4}";

                    complement.RelatedDocuments.Add(new PaymentComplementItem
                    {
                        RelatedInvoiceId = docReq.RelatedInvoiceId,
                        RelatedInvoiceUuid = invoiceUuid,
                        RelatedInvoiceFolio = invoiceFolio,
                        InstallmentNumber = docReq.InstallmentNumber,
                        PreviousBalanceAmount = docReq.PreviousBalanceAmount,
                        PaidAmount = docReq.PaidAmount,
                        Currency = request.Currency
                    });
                }
            }

            complement.RecalculateTotals();

            var policy = _policyProvider.GetPolicy<ITreasuryPolicy>(request.CompanyId);
            var policyValidation = policy.ValidatePaymentComplement(complement, complement.PaymentDateUtc);
            if (!policyValidation.IsAllowed)
            {
                return Result<PaymentComplementDetailDto>.Failure(policyValidation.Message);
            }

            _context.PaymentComplements.Add(complement);
            await _context.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Complemento de pago {Folio} creado en borrador por ${Total} MXN.", complement.Folio, complement.TotalAmountPaid);
            return Result<PaymentComplementDetailDto>.Success(TreasuryPaymentComplementMapper.MapToDetail(complement));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al crear complemento de pago.");
            return Result<PaymentComplementDetailDto>.Failure("No fue posible crear el complemento de pago.");
        }
    }

    public async Task<Result<PaymentComplementDetailDto>> StampPaymentComplementAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var complement = await _context.PaymentComplements
                .Include(p => p.Stamp)
                .Include(p => p.RelatedDocuments)
                .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

            if (complement == null)
            {
                return Result<PaymentComplementDetailDto>.Failure($"Complemento de pago con ID {id} no encontrado.");
            }

            if (complement.Status == "TIMBRADO")
            {
                return Result<PaymentComplementDetailDto>.Failure("El complemento de pago ya se encuentra timbrado ante el SAT.");
            }

            var company = await _context.Companies
                .Include(c => c.TaxProfile)
                .Include(c => c.DigitalCertificate)
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Id == complement.CompanyId, cancellationToken);

            var emisorRfc = company?.Rfc?.Trim();
            var emisorNombre = company?.BusinessName?.Trim();
            var emisorRegimen = company?.TaxProfile?.TaxRegime?.Trim();
            var emisorCp = company?.TaxProfile?.PostalCode?.Trim();

            if (string.IsNullOrWhiteSpace(emisorRfc) || string.IsNullOrWhiteSpace(emisorNombre))
            {
                return Result<PaymentComplementDetailDto>.Failure(
                    "La empresa emisora debe tener RFC y razón social configurados para timbrar el complemento de pago.",
                    "COMPANY_TAX_DATA_REQUIRED");
            }

            if (string.IsNullOrWhiteSpace(emisorRegimen) || string.IsNullOrWhiteSpace(emisorCp))
            {
                return Result<PaymentComplementDetailDto>.Failure(
                    "La empresa emisora debe tener régimen fiscal y código postal de expedición configurados.",
                    "COMPANY_TAX_PROFILE_REQUIRED");
            }

            var relatedDocs = complement.RelatedDocuments.Select(d => new PacDoctoRelacionado(
                IdDocumento: d.RelatedInvoiceUuid,
                Serie: null,
                Folio: d.RelatedInvoiceFolio,
                MonedaDR: string.IsNullOrWhiteSpace(complement.Currency) ? "MXN" : complement.Currency,
                EquivalenciaDR: 1m,
                NumParcialidad: Math.Max(1, d.InstallmentNumber),
                ImpSaldoAnt: d.PreviousBalanceAmount,
                ImpPagado: d.PaidAmount,
                ImpSaldoInsoluto: d.OutstandingBalanceAmount,
                ObjetoImpDR: "02"
            )).ToList();

            var totalPaid = relatedDocs.Count > 0 ? relatedDocs.Sum(x => x.ImpPagado) : complement.TotalAmountPaid;
            var pacPagos = new PacPagosData(
                Version: "2.0",
                Totales: new PacPagosTotales(MontoTotalPagos: totalPaid),
                Pagos: new List<PacPagoItem>
                {
                    new(
                        FechaPagoUtc: complement.PaymentDateUtc,
                        FormaDePagoP: complement.PaymentForm,
                        MonedaP: string.IsNullOrWhiteSpace(complement.Currency) ? "MXN" : complement.Currency,
                        TipoCambioP: 1m,
                        Monto: totalPaid,
                        DoctosRelacionados: relatedDocs)
                });

            var pacRequest = new PacTimbradoRequest(
                Folio: complement.Folio,
                Serie: complement.Series,
                FechaEmisionUtc: DateTime.UtcNow,
                RfcEmisor: emisorRfc,
                NombreEmisor: emisorNombre,
                RegimenFiscalEmisor: emisorRegimen,
                LugarExpedicion: emisorCp,
                RfcReceptor: complement.ClientRfc,
                NombreReceptor: complement.ClientBusinessName,
                DomicilioFiscalReceptor: complement.ClientPostalCode,
                RegimenFiscalReceptor: complement.ClientTaxRegime,
                UsoCFDI: "CP01",
                FormaPago: null,
                MetodoPago: null,
                Moneda: "XXX",
                TipoDeComprobante: "P",
                SubTotal: 0m,
                Total: 0m,
                TotalImpuestosTrasladados: 0m,
                TotalImpuestosRetenidos: 0m,
                Conceptos: new List<PacConcepto>
                {
                    new(
                        ClaveProdServ: "84111506",
                        NoIdentificacion: null,
                        Cantidad: 1m,
                        ClaveUnidad: "ACT",
                        Unidad: "Actividad",
                        Descripcion: "Pago",
                        ValorUnitario: 0m,
                        Importe: 0m,
                        ObjetoImp: "01"
                    )
                },
                Pagos: pacPagos
            );

            var stampResult = await _pacService.TimbrarCfdiAsync(pacRequest, cancellationToken);
            if (!stampResult.IsSuccess)
            {
                return Result<PaymentComplementDetailDto>.Failure($"Fallo en timbrado ante PAC: {stampResult.Error}");
            }

            var timbreData = stampResult.Value;
            complement.Status = "TIMBRADO";
            complement.Stamp = new PaymentComplementStamp
            {
                PaymentComplementId = complement.Id,
                SatUuid = timbreData.Uuid,
                StampedAtUtc = timbreData.FechaTimbradoUtc,
                SatCertificateNumber = timbreData.NoCertificadoSAT,
                CfdiStamp = timbreData.SelloCFD,
                SatStamp = timbreData.SelloSAT,
                OriginalString = timbreData.CadenaOriginalSAT,
                QrCode = timbreData.QrCodeString,
                XmlPayload = timbreData.XmlTimbrado,
                PacProvider = _pacProviderInfo?.GetActiveProviderInfo().ActiveProvider ?? "Sandbox"
            };

            complement.UpdatedAtUtc = DateTime.UtcNow;
            complement.UpdatedBy = _tenantContext.CurrentUser ?? "SISTEMA_TIMBRADO";

            await _context.SaveChangesAsync(cancellationToken);
            _logger.LogInformation("Complemento de pago {Folio} timbrado exitosamente. UUID: {Uuid}", complement.Folio, timbreData.Uuid);

            return Result<PaymentComplementDetailDto>.Success(TreasuryPaymentComplementMapper.MapToDetail(complement));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al timbrar complemento de pago {Id}.", id);
            return Result<PaymentComplementDetailDto>.Failure("No fue posible timbrar el complemento de pago.");
        }
    }

    public async Task<Result<PaymentComplementDetailDto>> CancelPaymentComplementAsync(
        int id,
        string motive = "02",
        CancellationToken cancellationToken = default)
    {
        try
        {
            var complement = await _context.PaymentComplements
                .Include(p => p.Stamp)
                .Include(p => p.RelatedDocuments)
                .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

            if (complement == null)
            {
                return Result<PaymentComplementDetailDto>.Failure($"Complemento de pago con ID {id} no encontrado.");
            }

            if (complement.Status != "TIMBRADO" || complement.Stamp == null)
            {
                return Result<PaymentComplementDetailDto>.Failure("Solo se pueden cancelar complementos timbrados ante el SAT.");
            }

            var company = await _context.Companies
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Id == complement.CompanyId, cancellationToken);
            var emisorRfc = company?.Rfc?.Trim();
            if (string.IsNullOrWhiteSpace(emisorRfc))
            {
                return Result<PaymentComplementDetailDto>.Failure(
                    "La empresa emisora no tiene RFC configurado para cancelar el complemento de pago.",
                    "COMPANY_TAX_DATA_REQUIRED");
            }

            var cancelRequest = new PacCancelacionRequest(
                Uuid: complement.Stamp.SatUuid,
                RfcEmisor: emisorRfc,
                RfcReceptor: complement.ClientRfc,
                Total: 0m,
                MotivoCancelacion: motive);

            var cancelResult = await _pacService.CancelarCfdiAsync(cancelRequest, cancellationToken);
            if (!cancelResult.IsSuccess)
            {
                return Result<PaymentComplementDetailDto>.Failure($"Fallo en cancelación ante PAC: {cancelResult.Error}");
            }

            complement.Status = "CANCELADO";
            complement.UpdatedAtUtc = DateTime.UtcNow;
            complement.UpdatedBy = _tenantContext.CurrentUser ?? "SISTEMA_CANCELACION";

            await _context.SaveChangesAsync(cancellationToken);
            _logger.LogInformation("Complemento de pago {Folio} cancelado ante el SAT. Acuse: {Acuse}", complement.Folio, cancelResult.Value.AcuseCancelacionXml);

            return Result<PaymentComplementDetailDto>.Success(TreasuryPaymentComplementMapper.MapToDetail(complement));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al cancelar complemento de pago {Id}.", id);
            return Result<PaymentComplementDetailDto>.Failure("No fue posible cancelar el complemento de pago.");
        }
    }
}
