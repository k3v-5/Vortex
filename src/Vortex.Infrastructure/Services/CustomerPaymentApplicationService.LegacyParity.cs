using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class CustomerPaymentApplicationService
{
    public async Task<Result<PaymentComplementLegacyResultDto>> SavePaymentComplementLegacyAsync(
        SavePaymentComplementLegacyRequest request,
        int companyId,
        CancellationToken ct = default)
    {
        if (request.BancoCuentaId <= 0)
            return Result<PaymentComplementLegacyResultDto>.Failure("Debe tener una cuenta seleccionada.");
        if (request.BeneficiarioId <= 0)
            return Result<PaymentComplementLegacyResultDto>.Failure("Debe tener un cliente seleccionado.");
        if (request.TipoCambioPago <= 0m)
            return Result<PaymentComplementLegacyResultDto>.Failure("El tipo de cambio no es válido.");
        if (request.ImportePago <= 0m)
            return Result<PaymentComplementLegacyResultDto>.Failure("La cantidad debe ser mayor a 0.");
        if (string.IsNullOrWhiteSpace(request.FormaPagoSat))
            return Result<PaymentComplementLegacyResultDto>.Failure("Debe seleccionar una forma de pago.");
        if (request.FechaPago == null || request.FechaPago.Value == default)
            return Result<PaymentComplementLegacyResultDto>.Failure("Debe seleccionar una fecha válida.");
        if (string.IsNullOrWhiteSpace(request.Referencia))
            return Result<PaymentComplementLegacyResultDto>.Failure("El campo Folio/Referencia es Requerido.");

        var performer = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var policy = GetPolicy(companyId) ?? _defaultPolicy;
        var tipoCambioP = Math.Round(request.TipoCambioPago, 4, MidpointRounding.ToEven);
        var monedaPago = NormalizeIsoCurrency(request.MonedaPago);

        decimal totalBaseIva16 = 0m;
        decimal totalIva16 = 0m;
        decimal totalRetencionesP = 0m;
        decimal totalBaseTasa0P = 0m;
        var calculatedDoctos = new List<PaymentComplementDoctoCalculatedDto>();
        var entityDoctos = new List<PaymentComplementDoctoRelacionado>();

        foreach (var p in request.Partidas ?? [])
        {
            var monedaDr = NormalizeIsoCurrency(p.MonedaFactura);
            var tipoCambioFactura = p.TipoCambioFactura <= 0m ? 1m : p.TipoCambioFactura;
            decimal equivalencia = monedaPago == monedaDr
                ? 1m
                : Math.Round(tipoCambioP / tipoCambioFactura, 6, MidpointRounding.ToEven);

            if (equivalencia < 1m)
                equivalencia = Math.Round(equivalencia, 6, MidpointRounding.AwayFromZero);
            else if (equivalencia > 1m)
                equivalencia = Math.Round(equivalencia, 4, MidpointRounding.AwayFromZero);

            var impSaldoInsoluto = Math.Round(p.SaldoAnterior - p.MontoPagado, 2, MidpointRounding.AwayFromZero);
            var taxes = p.Impuestos ?? [];
            var sumaTasasTraslados = taxes.Where(t => !t.IsRetention).Sum(t => t.Rate);
            var sumaTasasRetenciones = taxes.Where(t => t.IsRetention).Sum(t => t.Rate);
            var denominadorBase = 1m + sumaTasasTraslados - sumaTasasRetenciones;
            if (denominadorBase <= 0m) denominadorBase = 1m;

            decimal docBaseIva16 = 0m;
            decimal docIva16 = 0m;
            decimal docRetIva = 0m;

            foreach (var tx in taxes.Where(t => !t.IsRetention))
            {
                var subBase = Math.Round(Math.Round(p.MontoPagado, 2) / denominadorBase, 2, MidpointRounding.AwayFromZero);
                var baseVal = Math.Round(p.BaseIva16Declarada > 0m ? p.BaseIva16Declarada : subBase, 2, MidpointRounding.AwayFromZero);
                var impCalc = Math.Round(baseVal * tx.Rate, 2, MidpointRounding.AwayFromZero);

                if (Math.Abs(subBase - baseVal) <= 0.01m)
                {
                    baseVal = subBase;
                    impCalc = Math.Round(baseVal * tx.Rate, 2, MidpointRounding.AwayFromZero);
                }

                if (tx.Rate == 0.16m && tx.TaxType == "002")
                {
                    docBaseIva16 += baseVal;
                    docIva16 += impCalc;
                    totalBaseIva16 += baseVal / equivalencia;
                    totalIva16 += impCalc / equivalencia;
                }
                else if (tx.Rate == 0.00m && tx.TaxType == "002")
                {
                    totalBaseTasa0P += baseVal / equivalencia;
                }
            }

            foreach (var ret in taxes.Where(t => t.IsRetention))
            {
                var subBase = Math.Round(Math.Round(p.MontoPagado, 2) / denominadorBase, 2, MidpointRounding.AwayFromZero);
                var baseVal = Math.Round(p.BaseIva16Declarada > 0m ? p.BaseIva16Declarada : subBase, 2, MidpointRounding.AwayFromZero);
                var impCalc = Math.Round(baseVal * ret.Rate, 2, MidpointRounding.AwayFromZero);
                if (Math.Abs(subBase - baseVal) <= 0.01m)
                    impCalc = Math.Round(subBase * ret.Rate, 2, MidpointRounding.AwayFromZero);

                docRetIva += impCalc;
                totalRetencionesP += impCalc / equivalencia;
            }

            calculatedDoctos.Add(new PaymentComplementDoctoCalculatedDto(
                p.Uuid,
                monedaDr,
                equivalencia,
                p.SaldoAnterior,
                Math.Round(p.MontoPagado, 2, MidpointRounding.AwayFromZero),
                impSaldoInsoluto,
                docBaseIva16,
                docIva16,
                docRetIva));

            entityDoctos.Add(new PaymentComplementDoctoRelacionado
            {
                IdDocumentoDR = string.IsNullOrWhiteSpace(p.Uuid) ? Guid.NewGuid().ToString().ToUpperInvariant() : p.Uuid.Trim(),
                SerieDR = p.Serie,
                FolioDR = p.Folio,
                MonedaDR = monedaDr,
                EquivalenciaDR = equivalencia,
                NumParcialidad = 1,
                ImpSaldoAnt = p.SaldoAnterior,
                ImpPagado = Math.Round(p.MontoPagado, 2, MidpointRounding.AwayFromZero),
                ImpSaldoInsoluto = impSaldoInsoluto,
                ObjetoImpDR = "02",
                BaseIva16DR = docBaseIva16,
                ImporteIva16DR = docIva16,
                RetencionIvaDR = docRetIva,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = performer
            });
        }

        var totalBaseIva16Mxn = Math.Round(totalBaseIva16 * tipoCambioP, 2, MidpointRounding.AwayFromZero);
        var totalIva16Mxn = Math.Round(totalIva16 * tipoCambioP, 2, MidpointRounding.AwayFromZero);
        var totalRetMxn = Math.Round(totalRetencionesP * tipoCambioP, 2, MidpointRounding.AwayFromZero);
        var totalBase0Mxn = Math.Round(totalBaseTasa0P * tipoCambioP, 2, MidpointRounding.AwayFromZero);
        var montoTotalMxn = Math.Round(Math.Round(request.ImportePago, 2) * tipoCambioP, 2, MidpointRounding.AwayFromZero);

        CfdiPaymentComplementRep entity;
        if (request.Id > 0)
        {
            entity = await _context.CfdiPaymentComplementReps
                .Include(c => c.DocumentosRelacionados)
                .FirstOrDefaultAsync(c => c.Id == request.Id && c.CompanyId == companyId && !c.IsDeleted, ct)
                ?? new CfdiPaymentComplementRep();
        }
        else
        {
            entity = new CfdiPaymentComplementRep();
        }

        var nextCount = await _context.CfdiPaymentComplementReps.CountAsync(c => c.CompanyId == companyId, ct) + 1;
        entity.CompanyId = companyId;
        entity.DepositoId = request.DepositoId;
        entity.Serie = string.IsNullOrWhiteSpace(request.Serie) ? "PAG" : request.Serie.Trim();
        if (string.IsNullOrWhiteSpace(entity.Folio))
            entity.Folio = $"{entity.Serie}-{DateTime.UtcNow:yyyyMM}-{nextCount:D4}";
        entity.FechaPago = request.FechaPago.Value;
        entity.FormaPagoSat = request.FormaPagoSat!.Trim().ToUpperInvariant();
        entity.MonedaPago = monedaPago;
        entity.TipoCambioPago = tipoCambioP;
        entity.MontoTotal = Math.Round(request.ImportePago, 2, MidpointRounding.AwayFromZero);
        entity.RfcEmisor = policy.TenantRfc;
        entity.NombreEmisor = policy.TenantName;
        entity.BeneficiarioId = request.BeneficiarioId;
        entity.NombreReceptor = request.ClienteNombre.Trim();
        entity.CtaBeneficiarioCuenta = request.ClabeTercero ?? request.CuentaCliente;
        entity.ClaveRastreoSpei = request.Referencia?.Trim();
        entity.TotalTrasladosBaseIva16 = totalBaseIva16Mxn;
        entity.TotalTrasladosIva16 = totalIva16Mxn;
        entity.TotalRetencionesIva = totalRetMxn;
        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = performer;

        if (entity.Id == 0)
        {
            entity.CreatedAtUtc = DateTime.UtcNow;
            entity.CreatedBy = performer;
            foreach (var d in entityDoctos)
                entity.DocumentosRelacionados.Add(d);
            _context.CfdiPaymentComplementReps.Add(entity);
        }
        else
        {
            entity.DocumentosRelacionados.Clear();
            foreach (var d in entityDoctos)
                entity.DocumentosRelacionados.Add(d);
        }

        await _context.SaveChangesAsync(ct);

        return Result<PaymentComplementLegacyResultDto>.Success(new PaymentComplementLegacyResultDto(
            entity.Id,
            entity.CompanyId,
            entity.Folio,
            totalBaseIva16Mxn,
            totalIva16Mxn,
            totalRetMxn,
            totalBase0Mxn,
            montoTotalMxn,
            "Se guardó el complemento de pago.",
            calculatedDoctos));
    }

    public async Task<Result<string>> DeletePaymentComplementLegacyAsync(
        int id,
        int companyId,
        string? user,
        CancellationToken ct = default)
    {
        if (id <= 0)
            return Result<string>.Failure("Ocurrió un error al intentar eliminar el complemento de pago, por favor, llame a soporte.");

        var entity = await _context.CfdiPaymentComplementReps
            .FirstOrDefaultAsync(c => c.Id == id && c.CompanyId == companyId && !c.IsDeleted, ct);

        if (entity == null)
            return Result<string>.Failure("Ocurrió un error al intentar eliminar el complemento de pago, por favor, llame a soporte.");

        entity.IsDeleted = true;
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();

        await _context.SaveChangesAsync(ct);
        return Result<string>.Success("El registro se eliminó correctamente.");
    }

    private static string NormalizeIsoCurrency(string? currency)
    {
        var c = (currency ?? "MXN").Trim().ToUpperInvariant();
        return c == "DOLARES" ? "USD" : (c.Length >= 3 ? c[..3] : "MXN");
    }
}
