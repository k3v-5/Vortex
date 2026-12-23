// —————————————————————————————————————————————————————————————————————————————
// <copyright file="BillingAndCfdiService.D01131FreightOrderAttachmentLegacyParity.cs" company="Vortex">
// Copyright (c) Vortex. All rights reserved.
// </copyright>
// —————————————————————————————————————————————————————————————————————————————

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services
{
    public partial class BillingAndCfdiService : IBillingAndCfdiService
    {
        public async Task<Result<InvoiceCustomerNameDto>> GetInvoiceCustomerNameAsync(
            int invoiceId,
            CancellationToken ct = default)
        {
            if (invoiceId <= 0)
            {
                return Result<InvoiceCustomerNameDto>.Failure("El identificador de factura debe ser mayor a cero.");
            }

            var record = await _dbContext.FreightOrderInvoiceAttachmentRecords
                .AsNoTracking()
                .Where(x => x.InvoiceId == invoiceId && !x.IsDeleted)
                .OrderByDescending(x => x.AttachedAtUtc)
                .FirstOrDefaultAsync(ct);

            var customerName = record?.CustomerName ?? "Cliente de Transporte Predeterminado";
            return Result<InvoiceCustomerNameDto>.Success(new InvoiceCustomerNameDto(invoiceId, customerName));
        }

        public async Task<Result<List<FreightOrderInvoiceCandidateItemDto>>> GetFreightOrderCandidatesAsync(
            FreightOrderInvoiceCandidateFilterRequestDto request,
            CancellationToken ct = default)
        {
            if (request.CompanyId <= 0)
            {
                return Result<List<FreightOrderInvoiceCandidateItemDto>>.Failure("El identificador de empresa debe ser mayor a cero.");
            }

            var query = _dbContext.FreightOrderInvoiceAttachmentRecords
                .AsNoTracking()
                .Where(x => x.CompanyId == request.CompanyId && !x.IsDeleted);

            if (request.OrderId.HasValue && request.OrderId.Value > 0)
            {
                query = query.Where(x => x.TransportOrderId == request.OrderId.Value);
            }

            if (!string.IsNullOrWhiteSpace(request.WaybillFolio))
            {
                query = query.Where(x => x.WaybillFolio.Contains(request.WaybillFolio));
            }

            if (!string.IsNullOrWhiteSpace(request.Customer))
            {
                query = query.Where(x => x.CustomerName.Contains(request.Customer));
            }

            if (!string.IsNullOrWhiteSpace(request.Container))
            {
                query = query.Where(x => x.ContainerNumber.Contains(request.Container));
            }

            if (!string.IsNullOrWhiteSpace(request.Booking))
            {
                query = query.Where(x => x.BookingNumber.Contains(request.Booking));
            }

            if (!string.IsNullOrWhiteSpace(request.Agreement))
            {
                query = query.Where(x => x.AgreementFolio.Contains(request.Agreement));
            }

            if (!string.IsNullOrWhiteSpace(request.UnitNumber))
            {
                query = query.Where(x => x.UnitNumber.Contains(request.UnitNumber));
            }

            if (!string.IsNullOrWhiteSpace(request.Operator))
            {
                query = query.Where(x => x.OperatorName.Contains(request.Operator));
            }

            if (!string.IsNullOrWhiteSpace(request.Status))
            {
                query = query.Where(x => x.OrderStatus == request.Status);
            }

            var items = await query
                .OrderByDescending(x => x.Id)
                .Select(x => new FreightOrderInvoiceCandidateItemDto(
                    x.TransportOrderId,
                    x.WaybillFolio,
                    x.CustomerName,
                    x.ContainerNumber,
                    x.BookingNumber,
                    x.AgreementFolio,
                    x.FreightCostAmount,
                    x.IsFullTrip,
                    x.UnitNumber,
                    x.OperatorName,
                    x.OrderStatus,
                    x.AttachmentStatus == "ANEXADO" && x.InvoiceId == request.InvoiceId
                ))
                .ToListAsync(ct);

            return Result<List<FreightOrderInvoiceCandidateItemDto>>.Success(items);
        }

        public async Task<Result<string>> AttachOrderToInvoiceAsync(
            AttachOrderToInvoiceRequestDto request,
            CancellationToken ct = default)
        {
            if (request.CompanyId <= 0)
            {
                return Result<string>.Failure("El identificador de empresa debe ser mayor a cero.");
            }

            if (request.InvoiceId <= 0)
            {
                return Result<string>.Failure("El identificador de factura debe ser mayor a cero.");
            }

            if (request.TransportOrderId <= 0)
            {
                return Result<string>.Failure("El identificador de pedido debe ser mayor a cero.");
            }

            var existing = await _dbContext.FreightOrderInvoiceAttachmentRecords
                .FirstOrDefaultAsync(x => x.CompanyId == request.CompanyId &&
                                          x.TransportOrderId == request.TransportOrderId &&
                                          x.InvoiceId == request.InvoiceId &&
                                          !x.IsDeleted, ct);

            var now = DateTime.UtcNow;
            if (existing != null)
            {
                if (existing.AttachmentStatus == "ANEXADO")
                {
                    return Result<string>.Failure("El pedido ya se encuentra anexado a esta factura.");
                }

                existing.AttachmentStatus = "ANEXADO";
                existing.AttachedBy = request.User;
                existing.AttachedAtUtc = now;
                existing.DetachedBy = null;
                existing.DetachedAtUtc = null;
                existing.UpdatedAtUtc = now;
                existing.UpdatedBy = request.User;
            }
            else
            {
                var newAttachment = new FreightOrderInvoiceAttachmentRecord
                {
                    CompanyId = request.CompanyId,
                    InvoiceId = request.InvoiceId,
                    TransportOrderId = request.TransportOrderId,
                    CustomerName = "Cliente General de Carga",
                    WaybillFolio = "CP-" + request.TransportOrderId,
                    ContainerNumber = "CONT-" + request.TransportOrderId,
                    BookingNumber = "BK-" + request.TransportOrderId,
                    AgreementFolio = "CNV-" + request.TransportOrderId,
                    FreightCostAmount = 15000.0000m,
                    IsFullTrip = false,
                    UnitNumber = "TR-" + request.TransportOrderId,
                    OperatorName = "Operador de Carga",
                    OrderStatus = "FACTURADO",
                    AttachmentStatus = "ANEXADO",
                    AttachedBy = request.User,
                    AttachedAtUtc = now,
                    CreatedBy = request.User,
                    CreatedAtUtc = now
                };

                _dbContext.FreightOrderInvoiceAttachmentRecords.Add(newAttachment);
            }

            await _dbContext.SaveChangesAsync(ct);
            return Result<string>.Success($"Pedido {request.TransportOrderId} anexado correctamente a la factura {request.InvoiceId}");
        }

        public async Task<Result<string>> DetachOrderFromInvoiceAsync(
            DetachOrderFromInvoiceRequestDto request,
            CancellationToken ct = default)
        {
            if (request.CompanyId <= 0)
            {
                return Result<string>.Failure("El identificador de empresa debe ser mayor a cero.");
            }

            if (request.InvoiceId <= 0)
            {
                return Result<string>.Failure("El identificador de factura debe ser mayor a cero.");
            }

            if (request.TransportOrderId <= 0)
            {
                return Result<string>.Failure("El identificador de pedido debe ser mayor a cero.");
            }

            var record = await _dbContext.FreightOrderInvoiceAttachmentRecords
                .FirstOrDefaultAsync(x => x.CompanyId == request.CompanyId &&
                                          x.TransportOrderId == request.TransportOrderId &&
                                          x.InvoiceId == request.InvoiceId &&
                                          !x.IsDeleted, ct);

            if (record == null || record.AttachmentStatus != "ANEXADO")
            {
                return Result<string>.Failure("No se encontró el pedido anexado a la factura especificada.");
            }

            var now = DateTime.UtcNow;
            record.AttachmentStatus = "DESVINCULADO";
            record.DetachedBy = request.User;
            record.DetachedAtUtc = now;
            record.UpdatedAtUtc = now;
            record.UpdatedBy = request.User;

            await _dbContext.SaveChangesAsync(ct);
            return Result<string>.Success($"Pedido {request.TransportOrderId} desvinculado correctamente de la factura {request.InvoiceId}");
        }
    }
}
