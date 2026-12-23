using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Application.Services;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Application.Tenancy;
using Vortex.Infrastructure.Data;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Vortex.Infrastructure.Services;

public partial class CustomerPaymentApplicationService : ICustomerPaymentApplicationService
{
    private readonly VortexDbContext _context;
    private readonly ILogger<CustomerPaymentApplicationService> _logger;
    private readonly IValidator<RegisterCustomerBankDepositRequest> _depositValidator;
    private readonly IValidator<ReconcileDepositSpeiRequest> _speiValidator;
    private readonly IValidator<CreateCustomerPaymentApplicationRequest> _applicationValidator;
    private readonly IValidator<GeneratePaymentComplementRepRequest> _repValidator;

    private readonly DefaultCustomerPaymentApplicationPolicy _defaultPolicy = new();
    private readonly ITenantPolicyProvider? _tenantPolicyProvider;

    public CustomerPaymentApplicationService(
        VortexDbContext context,
        ILogger<CustomerPaymentApplicationService> logger,
        IValidator<RegisterCustomerBankDepositRequest> depositValidator,
        IValidator<ReconcileDepositSpeiRequest> speiValidator,
        IValidator<CreateCustomerPaymentApplicationRequest> applicationValidator,
        IValidator<GeneratePaymentComplementRepRequest> repValidator,
        ITenantPolicyProvider? tenantPolicyProvider = null)
    {
        _context = context;
        _logger = logger;
        _depositValidator = depositValidator;
        _speiValidator = speiValidator;
        _applicationValidator = applicationValidator;
        _repValidator = repValidator;
        _tenantPolicyProvider = tenantPolicyProvider;
    }

    private ICustomerPaymentApplicationPolicy GetPolicy(int companyId) =>
        _tenantPolicyProvider != null ? _tenantPolicyProvider.GetPolicy<ICustomerPaymentApplicationPolicy>(companyId) : _defaultPolicy;

    public async Task<Result<CustomerPaymentKpisDto>> GetKpisAsync(int? companyId = null, CancellationToken ct = default)
    {
        try
        {
            var targetCompanyId = companyId ?? _context.CurrentCompanyId;
            var depositQuery = _context.CustomerBankDepositRecords.AsQueryable();
            var appQuery = _context.CustomerPaymentApplicationRecords.AsQueryable();
            var repQuery = _context.CfdiPaymentComplementReps.AsQueryable();

            if (targetCompanyId > 0)
            {
                depositQuery = depositQuery.Where(d => d.CompanyId == targetCompanyId);
                appQuery = appQuery.Where(a => a.CompanyId == targetCompanyId);
                repQuery = repQuery.Where(r => r.CompanyId == targetCompanyId);
            }

            var deposits = await depositQuery.ToListAsync(ct);
            var applications = await appQuery.ToListAsync(ct);
            var complements = await repQuery.ToListAsync(ct);

            var totalDepositosMes = deposits.Count;
            var montoTotalDepositos = deposits.Sum(d => d.ImporteTotal);
            var saldoPendientePorAplicar = deposits.Sum(d => d.SaldoDisponible);

            var totalAplicaciones = applications.Count(a => a.Estatus != "Cancelado");
            var montoTotalAplicado = applications.Where(a => a.Estatus != "Cancelado").Sum(a => a.MontoTotalAplicado);

            var complementosRepTimbrados = complements.Count(c => c.EstatusTimbrado == "Timbrado");
            var complementosRepPendientes = complements.Count(c => c.EstatusTimbrado == "Generado");

            var eficacia = montoTotalDepositos > 0
                ? Math.Round((montoTotalAplicado / montoTotalDepositos) * 100m, 2)
                : 100m;

            var dto = new CustomerPaymentKpisDto(
                totalDepositosMes,
                montoTotalDepositos,
                saldoPendientePorAplicar,
                totalAplicaciones,
                montoTotalAplicado,
                complementosRepTimbrados,
                complementosRepPendientes,
                eficacia
            );

            return Result<CustomerPaymentKpisDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error calculando KPIs de aplicaciones de pago y REP");
            return Result<CustomerPaymentKpisDto>.Failure($"Error al calcular KPIs: {ex.Message}");
        }
    }

    private static CustomerBankDepositDto MapDepositToDto(CustomerBankDepositRecord d) =>
        new(
            d.Id,
            d.Folio,
            d.CompanyId,
            d.BeneficiarioId,
            d.ClienteNombre,
            d.RfcCliente,
            d.BancoCuentaId,
            d.BancoNombre,
            d.CuentaBancaria,
            d.ClabeInterbancaria,
            d.FechaDeposito,
            d.ReferenciaSpei,
            d.ClaveRastreo,
            d.ImporteTotal,
            d.ImporteAplicado,
            d.SaldoDisponible,
            d.ComisionBancaria,
            d.CompensacionReserva,
            d.Factoraje,
            d.Moneda,
            d.TipoCambio,
            d.TipoDeposito,
            d.Estatus,
            d.Conciliado,
            d.FechaConciliacion,
            d.UsuarioConcilia,
            d.Notas,
            d.CreatedAtUtc,
            d.CreatedBy
        );

    private static CustomerPaymentApplicationDto MapApplicationToDto(CustomerPaymentApplicationRecord a) =>
        new(
            a.Id,
            a.Folio,
            a.CompanyId,
            a.DepositoId,
            a.BeneficiarioId,
            a.ClienteNombre,
            a.FechaAplicacion,
            a.MontoTotalAplicado,
            a.MontoComision,
            a.MontoCompensacion,
            a.SaldoRestanteDeposito,
            a.TokenAplicacion,
            a.PolizaContableId,
            a.Estatus,
            a.Notas,
            a.CreatedAtUtc,
            a.CreatedBy,
            a.Partidas.Select(p => new CustomerPaymentApplicationItemDto(
                p.Id,
                p.AplicacionId,
                p.FacturaId,
                p.SerieDR,
                p.FolioDR,
                p.UuidFactura,
                p.MonedaDR,
                p.EquivalenciaDR,
                p.NumParcialidad,
                p.ImpSaldoAnt,
                p.ImpPagado,
                p.ImpSaldoInsoluto,
                p.ObjetoImpDR,
                p.BaseIva16,
                p.ImporteIva16,
                p.RetencionIva4
            )).ToList()
        );

    private static CfdiPaymentComplementRepDto MapComplementToDto(CfdiPaymentComplementRep c) =>
        new(
            c.Id,
            c.CompanyId,
            c.DepositoId,
            c.AplicacionId,
            c.Serie,
            c.Folio,
            c.FechaEmision,
            c.FechaPago,
            c.FormaPagoSat,
            c.MonedaPago,
            c.TipoCambioPago,
            c.MontoTotal,
            c.RfcEmisor,
            c.NombreEmisor,
            c.RegimenFiscalEmisor,
            c.CodigoPostalEmisor,
            c.BeneficiarioId,
            c.RfcReceptor,
            c.NombreReceptor,
            c.DomicilioFiscalReceptor,
            c.RegimenFiscalReceptor,
            c.UsoCfdi,
            c.CtaOrdenanteRfc,
            c.CtaOrdenanteBanco,
            c.CtaOrdenanteCuenta,
            c.CtaBeneficiarioRfc,
            c.CtaBeneficiarioCuenta,
            c.ClaveRastreoSpei,
            c.UuidSat,
            c.FechaTimbradoSat,
            c.SelloDigitalSat,
            c.NoCertificadoSat,
            c.CadenaOriginalSat,
            c.EstatusTimbrado,
            c.AcuseCancelacion,
            c.TotalTrasladosBaseIva16,
            c.TotalTrasladosIva16,
            c.TotalRetencionesIva,
            c.TotalRetencionesIsr,
            c.CreatedAtUtc,
            c.CreatedBy,
            c.DocumentosRelacionados.Select(d => new PaymentComplementDoctoRelacionadoDto(
                d.Id,
                d.ComplementoId,
                d.IdDocumentoDR,
                d.SerieDR,
                d.FolioDR,
                d.MonedaDR,
                d.EquivalenciaDR,
                d.NumParcialidad,
                d.ImpSaldoAnt,
                d.ImpPagado,
                d.ImpSaldoInsoluto,
                d.ObjetoImpDR,
                d.BaseIva16DR,
                d.ImporteIva16DR,
                d.RetencionIvaDR
            )).ToList()
        );
}
