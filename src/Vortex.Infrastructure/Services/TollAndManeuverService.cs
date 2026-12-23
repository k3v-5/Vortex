using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Vortex.Infrastructure.Services
{
    public partial class TollAndManeuverService : ITollAndManeuverService
    {
        private readonly VortexDbContext _context;
        private readonly ITenantPolicyProvider _policyProvider;
        private readonly ITenantContext _tenantContext;
        private readonly ILogger<TollAndManeuverService> _logger;

        private readonly IValidator<CreateTollBoothRequest> _createBoothValidator;
        private readonly IValidator<RegisterVehicleTollTagRequest> _registerTagValidator;
        private readonly IValidator<RecordTollCrossingRequest> _recordCrossingValidator;
        private readonly IValidator<CreateManeuverVoucherRequest> _createManeuverValidator;
        private readonly IValidator<RunTollInvoiceReconciliationRequest> _runReconciliationValidator;

        public TollAndManeuverService(
            VortexDbContext context,
            ITenantPolicyProvider policyProvider,
            ITenantContext tenantContext,
            ILogger<TollAndManeuverService> logger,
            IValidator<CreateTollBoothRequest> createBoothValidator,
            IValidator<RegisterVehicleTollTagRequest> registerTagValidator,
            IValidator<RecordTollCrossingRequest> recordCrossingValidator,
            IValidator<CreateManeuverVoucherRequest> createManeuverValidator,
            IValidator<RunTollInvoiceReconciliationRequest> runReconciliationValidator)
        {
            _context = context;
            _policyProvider = policyProvider;
            _tenantContext = tenantContext;
            _logger = logger;
            _createBoothValidator = createBoothValidator;
            _registerTagValidator = registerTagValidator;
            _recordCrossingValidator = recordCrossingValidator;
            _createManeuverValidator = createManeuverValidator;
            _runReconciliationValidator = runReconciliationValidator;
        }

        private int CurrentCompanyId => _tenantContext.CurrentCompanyId == 0 ? 1 : _tenantContext.CurrentCompanyId;
        private ITollAndManeuverPolicy Policy => _policyProvider.GetPolicy<ITollAndManeuverPolicy>(CurrentCompanyId);

        public async Task<Result<IReadOnlyList<TollBoothDto>>> GetTollBoothsAsync()
        {
            var booths = await _context.TollBooths
                .AsNoTracking()
                .OrderBy(b => b.BoothCode)
                .Select(b => MapBoothToDto(b))
                .ToListAsync();

            return Result<IReadOnlyList<TollBoothDto>>.Success(booths);
        }

        public async Task<Result<TollBoothDto>> GetTollBoothByIdAsync(int id)
        {
            var booth = await _context.TollBooths
                .AsNoTracking()
                .FirstOrDefaultAsync(b => b.Id == id);

            if (booth == null)
                return Result<TollBoothDto>.Failure("Caseta de peaje no encontrada.");

            return Result<TollBoothDto>.Success(MapBoothToDto(booth));
        }

        public async Task<Result<TollBoothDto>> CreateTollBoothAsync(CreateTollBoothRequest request)
        {
            var validation = await _createBoothValidator.ValidateAsync(request);
            if (!validation.IsValid)
                return Result<TollBoothDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));

            var exists = await _context.TollBooths
                .AnyAsync(b => b.BoothCode == request.BoothCode);
            if (exists)
                return Result<TollBoothDto>.Failure($"Ya existe una caseta registrada con el código '{request.BoothCode}'.");

            var entity = new TollBooth
            {
                CompanyId = CurrentCompanyId,
                BoothCode = request.BoothCode,
                BoothName = request.BoothName,
                HighwayRoute = request.HighwayRoute,
                HighwaySegment = request.HighwaySegment,
                ConcessionaireName = request.ConcessionaireName,
                ConcessionaireRfc = request.ConcessionaireRfc,
                Latitude = request.Latitude,
                Longitude = request.Longitude,
                KilometerMarker = request.KilometerMarker,
                RateAxles2 = request.RateAxles2,
                RateAxles3 = request.RateAxles3,
                RateAxles5 = request.RateAxles5,
                RateAxles6 = request.RateAxles6,
                RateAxles8 = request.RateAxles8,
                RateAxles9 = request.RateAxles9,
                VatRate = request.VatRate,
                RequiresTaxInvoice = true,
                IaveSctCode = request.IaveSctCode,
                Status = "ACTIVO",
                CreatedAtUtc = DateTime.UtcNow
            };

            await _context.TollBooths.AddAsync(entity);
            await _context.SaveChangesAsync();

            return Result<TollBoothDto>.Success(MapBoothToDto(entity));
        }

        public async Task<Result<IReadOnlyList<VehicleTollTagDto>>> GetVehicleTollTagsAsync(int? unitId = null)
        {
            var query = _context.VehicleTollTags.AsNoTracking();
            if (unitId.HasValue && unitId.Value > 0)
                query = query.Where(t => t.UnitId == unitId.Value);

            var tags = await query
                .OrderBy(t => t.EconomicNumber)
                .Select(t => MapTagToDto(t))
                .ToListAsync();

            return Result<IReadOnlyList<VehicleTollTagDto>>.Success(tags);
        }

        public async Task<Result<VehicleTollTagDto>> CreateVehicleTollTagAsync(RegisterVehicleTollTagRequest request)
        {
            var validation = await _registerTagValidator.ValidateAsync(request);
            if (!validation.IsValid)
                return Result<VehicleTollTagDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));

            var duplicate = await _context.VehicleTollTags
                .AnyAsync(t => t.TagCardNumber == request.TagCardNumber);
            if (duplicate)
                return Result<VehicleTollTagDto>.Failure($"El tag o tarjeta '{request.TagCardNumber}' ya se encuentra asignado en el sistema.");

            var entity = new VehicleTollTag
            {
                CompanyId = CurrentCompanyId,
                UnitId = request.UnitId,
                EconomicNumber = request.EconomicNumber,
                TagProvider = request.TagProvider,
                TagCardNumber = request.TagCardNumber,
                AccountNumber = request.AccountNumber,
                TagModality = request.TagModality,
                CurrentBalanceAmount = 0.0m,
                CreditLimitAmount = request.CreditLimitAmount,
                AssignedDateUtc = DateTime.UtcNow,
                Status = "ACTIVO",
                SystemNotes = request.SystemNotes,
                CreatedAtUtc = DateTime.UtcNow
            };

            await _context.VehicleTollTags.AddAsync(entity);
            await _context.SaveChangesAsync();

            return Result<VehicleTollTagDto>.Success(MapTagToDto(entity));
        }

        public async Task<Result<TollAndManeuverSummaryDto>> GetTollAndManeuverSummaryAsync()
        {
            var firstDayMonth = new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month, 1);

            var boothsCount = await _context.TollBooths.CountAsync(b => b.Status == "ACTIVO");
            var tagsCount = await _context.VehicleTollTags.CountAsync(t => t.Status == "ACTIVO");

            var monthCrossings = await _context.TollCrossingTransactions
                .AsNoTracking()
                .Where(c => c.CrossingTimestampUtc >= firstDayMonth)
                .ToListAsync();

            var crossingsCount = monthCrossings.Count;
            var tollExpense = monthCrossings.Sum(c => c.ChargedAmount);
            var unauthorizedCount = monthCrossings.Count(c => c.AuditStatus == "CRUCE_NO_AUTORIZADO");
            var axleDiscrepancy = monthCrossings
                .Where(c => c.AuditStatus == "DISCREPANCIA_EJES")
                .Sum(c => Math.Abs(c.VarianceAmount));

            var monthManeuvers = await _context.LoadingUnloadingManeuverVouchers
                .AsNoTracking()
                .Where(m => m.CreatedAtUtc >= firstDayMonth)
                .ToListAsync();

            var maneuversCount = monthManeuvers.Count;
            var maneuverExpense = monthManeuvers.Sum(m => m.TotalAmount);

            var summary = new TollAndManeuverSummaryDto(
                ActiveTollBoothsCount: boothsCount,
                ActiveTagsCount: tagsCount,
                MonthlyCrossingsCount: crossingsCount,
                MonthlyTollExpenseAmount: tollExpense,
                MonthlyManeuversCount: maneuversCount,
                MonthlyManeuverExpenseAmount: maneuverExpense,
                UnauthorizedCrossingsCount: unauthorizedCount,
                AxleDiscrepancyAmount: axleDiscrepancy
            );

            return Result<TollAndManeuverSummaryDto>.Success(summary);
        }
    }
}
