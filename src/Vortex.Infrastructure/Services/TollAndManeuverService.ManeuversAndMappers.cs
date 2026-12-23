using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Vortex.Infrastructure.Services
{
    public partial class TollAndManeuverService
    {
        public async Task<Result<IReadOnlyList<LoadingUnloadingManeuverVoucherDto>>> GetManeuverVouchersAsync(string? status = null)
        {
            var query = _context.LoadingUnloadingManeuverVouchers.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(status))
                query = query.Where(v => v.Status == status);

            var list = await query
                .OrderByDescending(v => v.CreatedAtUtc)
                .Select(v => MapManeuverToDto(v))
                .ToListAsync();

            return Result<IReadOnlyList<LoadingUnloadingManeuverVoucherDto>>.Success(list);
        }

        public async Task<Result<LoadingUnloadingManeuverVoucherDto>> CreateManeuverVoucherAsync(CreateManeuverVoucherRequest request)
        {
            var validation = await _createManeuverValidator.ValidateAsync(request);
            if (!validation.IsValid)
                return Result<LoadingUnloadingManeuverVoucherDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));

            var isIntermodal = request.ManeuverType.Contains("INTERMODAL", StringComparison.OrdinalIgnoreCase) ||
                               !string.IsNullOrWhiteSpace(request.IntermodalContainerNumber);

            var hasPhoto = !string.IsNullOrWhiteSpace(request.EvidencePhotoUrl);

            var (isApproved, status, notes) = Policy.EvaluateManeuverAuthorization(
                request.ManeuverType,
                request.TotalAmount,
                hasPhoto,
                isIntermodal
            );

            if (!isApproved && status.StartsWith("RECHAZADO"))
            {
                return Result<LoadingUnloadingManeuverVoucherDto>.Failure($"No se puede autorizar maniobra: {notes}");
            }

            var folio = $"MAN-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..6].ToUpper()}";

            var entity = new LoadingUnloadingManeuverVoucher
            {
                CompanyId = CurrentCompanyId,
                VoucherFolio = folio,
                TripAssignmentFolio = request.TripAssignmentFolio,
                UnitId = request.UnitId,
                EconomicNumber = request.EconomicNumber,
                OperatorId = request.OperatorId,
                OperatorName = request.OperatorName,
                ManeuverType = request.ManeuverType,
                LocationFacilityName = request.LocationFacilityName,
                CityAndState = request.CityAndState,
                VendorId = request.VendorId,
                VendorName = request.VendorName,
                VendorRfc = request.VendorRfc,
                SubtotalAmount = request.SubtotalAmount,
                VatAmount = request.VatAmount,
                VatWithholdingAmount = request.VatWithholdingAmount,
                TotalAmount = request.TotalAmount,
                BillToCustomer = request.BillToCustomer,
                CustomerInvoiceFolio = request.CustomerInvoiceFolio,
                AuthorizedBy = request.AuthorizedBy,
                Status = status,
                EvidencePhotoUrl = request.EvidencePhotoUrl,
                IntermodalContainerNumber = request.IntermodalContainerNumber,
                CreatedAtUtc = DateTime.UtcNow
            };

            await _context.LoadingUnloadingManeuverVouchers.AddAsync(entity);
            await _context.SaveChangesAsync();

            return Result<LoadingUnloadingManeuverVoucherDto>.Success(MapManeuverToDto(entity));
        }

        public async Task<Result<LoadingUnloadingManeuverVoucherDto>> AuthorizeManeuverVoucherAsync(int id)
        {
            var voucher = await _context.LoadingUnloadingManeuverVouchers.FirstOrDefaultAsync(v => v.Id == id);
            if (voucher == null)
                return Result<LoadingUnloadingManeuverVoucherDto>.Failure("Vale de maniobra no encontrado.");

            voucher.Status = "AUTORIZADO";
            voucher.UpdatedAtUtc = DateTime.UtcNow;
            voucher.UpdatedBy = "Director / Coordinador de Operaciones";
            await _context.SaveChangesAsync();

            return Result<LoadingUnloadingManeuverVoucherDto>.Success(MapManeuverToDto(voucher));
        }

        private static TollBoothDto MapBoothToDto(TollBooth b) =>
            new(
                b.Id,
                b.CompanyId,
                b.BoothCode,
                b.BoothName,
                b.HighwayRoute,
                b.HighwaySegment,
                b.ConcessionaireName,
                b.ConcessionaireRfc,
                b.Latitude,
                b.Longitude,
                b.KilometerMarker,
                b.RateAxles2,
                b.RateAxles3,
                b.RateAxles5,
                b.RateAxles6,
                b.RateAxles8,
                b.RateAxles9,
                b.VatRate,
                b.RequiresTaxInvoice,
                b.IaveSctCode,
                b.Status
            );

        private static VehicleTollTagDto MapTagToDto(VehicleTollTag t) =>
            new(
                t.Id,
                t.CompanyId,
                t.UnitId,
                t.EconomicNumber,
                t.TagProvider,
                t.TagCardNumber,
                t.AccountNumber,
                t.TagModality,
                t.CurrentBalanceAmount,
                t.CreditLimitAmount,
                t.AssignedDateUtc,
                t.Status,
                t.SystemNotes
            );

        private static TollCrossingTransactionDto MapCrossingToDto(TollCrossingTransaction c) =>
            new(
                c.Id,
                c.CompanyId,
                c.TransactionFolio,
                c.VehicleTollTagId,
                c.TagCardNumber,
                c.UnitId,
                c.EconomicNumber,
                c.OperatorId,
                c.OperatorName,
                c.TripAssignmentId,
                c.TripAssignmentFolio,
                c.TollBoothId,
                c.BoothCode,
                c.BoothName,
                c.LaneNumber,
                c.CrossingTimestampUtc,
                c.BilledAxlesCount,
                c.ExpectedAmount,
                c.ChargedAmount,
                c.VarianceAmount,
                c.PaymentMethod,
                c.AuthorizationFolio,
                c.TagProvider,
                c.AuditStatus,
                c.AuditRemarks,
                c.TollInvoiceReconciliationId,
                c.CreatedAtUtc
            );

        private static LoadingUnloadingManeuverVoucherDto MapManeuverToDto(LoadingUnloadingManeuverVoucher m) =>
            new(
                m.Id,
                m.CompanyId,
                m.VoucherFolio,
                m.TripAssignmentFolio,
                m.UnitId,
                m.EconomicNumber,
                m.OperatorId,
                m.OperatorName,
                m.ManeuverType,
                m.LocationFacilityName,
                m.CityAndState,
                m.VendorId,
                m.VendorName,
                m.VendorRfc,
                m.SubtotalAmount,
                m.VatAmount,
                m.VatWithholdingAmount,
                m.TotalAmount,
                m.BillToCustomer,
                m.CustomerInvoiceFolio,
                m.AuthorizedBy,
                m.Status,
                m.EvidencePhotoUrl,
                m.IntermodalContainerNumber,
                m.CreatedAtUtc
            );

        private static TollInvoiceReconciliationDto MapReconciliationToDto(TollInvoiceReconciliation r) =>
            new(
                r.Id,
                r.CompanyId,
                r.ReconciliationFolio,
                r.TagProvider,
                r.SupplierInvoiceFolio,
                r.SupplierInvoiceUuid,
                r.InvoiceDateUtc,
                r.PeriodStartDateUtc,
                r.PeriodEndDateUtc,
                r.TotalCrossingsCount,
                r.TotalExpectedAmount,
                r.TotalInvoiceAmount,
                r.DiscrepancyAmount,
                r.Status,
                r.ResolutionNotes,
                r.CreatedAtUtc
            );
    }
}
