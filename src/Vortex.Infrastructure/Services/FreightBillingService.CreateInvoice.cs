using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Features.FreightBilling.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Vortex.Infrastructure.Services;

public partial class FreightBillingService
{
    public async Task<Result<FreightInvoiceSummaryDto>> CreateInvoiceFromTripsAsync(
        CreateFreightInvoiceCommand cmd,
        CancellationToken ct = default)
    {
        var policy = _policyProvider.GetPolicy<IFreightBillingPolicy>(cmd.CompanyId);

        var config = await _context.FreightBillingConfigurations
            .FirstOrDefaultAsync(x => x.CompanyId == cmd.CompanyId, ct);

        if (config == null)
        {
            config = new FreightBillingConfiguration
            {
                CompanyId = cmd.CompanyId,
                DefaultSeries = "F",
                NextFolio = 1001,
                PrimaryPacProvider = BillingPacProvider.Edicom,
                PrimaryPacUrl = "https://pac1.edicomnet.com/cfdi/ws"
            };
            _context.FreightBillingConfigurations.Add(config);
            await _context.SaveChangesAsync(ct);
        }

        string serie = config.DefaultSeries;
        int nextNumber = config.NextFolio;
        config.NextFolio++;

        string folio = $"{serie}-{nextNumber:D6}";

        var invoice = new FreightInvoice
        {
            CompanyId = cmd.CompanyId,
            Folio = folio,
            Serie = serie,
            CustomerId = cmd.CustomerId,
            CustomerName = cmd.CustomerName,
            CustomerRfc = cmd.CustomerRfc.Trim().ToUpperInvariant(),
            CustomerTaxRegime = cmd.CustomerTaxRegime,
            CustomerZipCode = cmd.CustomerZipCode,
            CfdiUse = cmd.CfdiUse,
            PaymentMethod = cmd.PaymentMethod,
            PaymentForm = cmd.PaymentForm,
            Currency = "MXN",
            ExchangeRate = 1.0m,
            PacProvider = config.PrimaryPacProvider,
            PacEnvironment = "PRODUCCION",
            Status = FreightInvoiceStatus.Draft,
            HasAddenda = cmd.HasAddenda,
            AddendaType = cmd.AddendaType,
            HasCartaPorteComplement = cmd.HasCartaPorteComplement,
            CartaPorteVersion = "3.1",
            IdCcp = cmd.HasCartaPorteComplement ? $"CCC{Guid.NewGuid().ToString("N")[..28].ToUpperInvariant()}" : null,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "SISTEMA"
        };

        decimal rawSubtotal = 0;
        var pendingTrips = await GetPendingTripsToBillAsync(cmd.CompanyId, ct);

        if (cmd.SelectedTripIds != null && cmd.SelectedTripIds.Count > 0)
        {
            foreach (var tripId in cmd.SelectedTripIds)
            {
                var trip = pendingTrips.FirstOrDefault(t => t.TripAssignmentId == tripId);
                decimal unitPrice = trip?.EstimatedFreightAmount ?? 25000.00m;
                decimal itemSubtotal = unitPrice;
                var taxItem = policy.CalculateTaxes(itemSubtotal, cmd.IsBorderZone, cmd.ApplyVatRetention);

                invoice.Items.Add(new FreightInvoiceItem
                {
                    TripAssignmentId = tripId,
                    TripFolio = trip?.TripFolio ?? $"VIAJE-ASIG-{tripId}",
                    SatProductCode = "78101802",
                    SatUnitCode = "E48",
                    Description = $"SERVICIO DE TRANSPORTE DE CARGA FEDERAL EN RUTA {(trip != null ? $"{trip.OriginCity} - {trip.DestinationCity}" : "CONVENIDA")}",
                    Quantity = 1.0m,
                    UnitPrice = unitPrice,
                    Subtotal = itemSubtotal,
                    VatAmount = taxItem.VatAmount,
                    RetentionVatAmount = taxItem.RetentionVatAmount,
                    TotalAmount = taxItem.TotalAmount,
                    StretchOrigin = trip?.OriginCity ?? "ORIGEN",
                    StretchDestination = trip?.DestinationCity ?? "DESTINO",
                    DistanceKm = trip?.DistanceKm ?? 500.0m
                });

                rawSubtotal += itemSubtotal;
            }
        }
        else if (cmd.CustomItems != null && cmd.CustomItems.Count > 0)
        {
            foreach (var ci in cmd.CustomItems)
            {
                decimal itemSubtotal = ci.Quantity * ci.UnitPrice;
                var taxItem = policy.CalculateTaxes(itemSubtotal, cmd.IsBorderZone, cmd.ApplyVatRetention);

                invoice.Items.Add(new FreightInvoiceItem
                {
                    TripAssignmentId = ci.TripAssignmentId,
                    TripFolio = ci.TripFolio,
                    SatProductCode = string.IsNullOrWhiteSpace(ci.SatProductCode) ? "78101802" : ci.SatProductCode,
                    SatUnitCode = string.IsNullOrWhiteSpace(ci.SatUnitCode) ? "E48" : ci.SatUnitCode,
                    Description = ci.Description,
                    Quantity = ci.Quantity,
                    UnitPrice = ci.UnitPrice,
                    Subtotal = itemSubtotal,
                    VatAmount = taxItem.VatAmount,
                    RetentionVatAmount = taxItem.RetentionVatAmount,
                    TotalAmount = taxItem.TotalAmount,
                    StretchOrigin = ci.StretchOrigin,
                    StretchDestination = ci.StretchDestination,
                    DistanceKm = ci.DistanceKm
                });

                rawSubtotal += itemSubtotal;
            }
        }
        else
        {
            decimal defaultPrice = 30000.00m;
            var taxDefault = policy.CalculateTaxes(defaultPrice, cmd.IsBorderZone, cmd.ApplyVatRetention);
            invoice.Items.Add(new FreightInvoiceItem
            {
                SatProductCode = "78101802",
                SatUnitCode = "E48",
                Description = "SERVICIO DE FLETE Y TRANSPORTE DE CARGA GENERAL",
                Quantity = 1.0m,
                UnitPrice = defaultPrice,
                Subtotal = defaultPrice,
                VatAmount = taxDefault.VatAmount,
                RetentionVatAmount = taxDefault.RetentionVatAmount,
                TotalAmount = taxDefault.TotalAmount,
                DistanceKm = 600.0m
            });
            rawSubtotal = defaultPrice;
        }

        var taxes = policy.CalculateTaxes(rawSubtotal, cmd.IsBorderZone, cmd.ApplyVatRetention);
        invoice.Subtotal = taxes.Subtotal;
        invoice.VatRate = taxes.VatRate;
        invoice.VatAmount = taxes.VatAmount;
        invoice.RetentionVatRate = taxes.RetentionVatRate;
        invoice.RetentionVatAmount = taxes.RetentionVatAmount;
        invoice.TotalAmount = taxes.TotalAmount;

        invoice.SecurityHashSha256 = ComputeSha256($"{invoice.CompanyId}|{invoice.Folio}|{invoice.CustomerRfc}|{invoice.Subtotal}|{invoice.TotalAmount}");

        _context.FreightInvoices.Add(invoice);
        await _context.SaveChangesAsync(ct);

        _logger.LogInformation("Factura de flete {Folio} creada con Id {Id} y Total {Total:C2}", invoice.Folio, invoice.Id, invoice.TotalAmount);

        return Result<FreightInvoiceSummaryDto>.Success(new FreightInvoiceSummaryDto(
            invoice.Id,
            invoice.CompanyId,
            invoice.Folio,
            invoice.Serie,
            invoice.CustomerId,
            invoice.CustomerName,
            invoice.CustomerRfc,
            invoice.CustomerTaxRegime,
            invoice.CustomerZipCode,
            invoice.CfdiUse,
            invoice.PaymentMethod,
            invoice.PaymentForm,
            invoice.Subtotal,
            invoice.VatAmount,
            invoice.RetentionVatAmount,
            invoice.TotalAmount,
            invoice.Status,
            invoice.FiscalUuid,
            invoice.TimbradoAtUtc,
            invoice.PacProvider,
            invoice.HasAddenda,
            invoice.AddendaType,
            invoice.HasCartaPorteComplement,
            invoice.IdCcp,
            invoice.SecurityHashSha256,
            invoice.CreatedAtUtc
        ));
    }
}
