using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Common.Results;
using Vortex.Application.Dtos;

namespace Vortex.Application.Interfaces;

public interface IInternationalDrayageService
{
    Task<Result<InternationalDrayageDashboardDto>> GetDashboardMetricsAsync(CancellationToken cancellationToken = default);

    Task<PagedResult<DrayageTransferTripDto>> GetTransferTripsAsync(
        string? filter,
        string? status,
        string? transferType,
        int page = 1,
        int pageSize = 15,
        CancellationToken cancellationToken = default);

    Task<Result<DrayageTransferTripDto>> GetTransferTripByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<Result<DrayageTransferTripDto>> CreateTransferTripAsync(CreateDrayageTransferTripDto dto, string user, CancellationToken cancellationToken = default);

    Task<Result<DrayageTransferTripDto>> UpdateTripStatusAsync(int id, UpdateDrayageTransferTripStatusDto dto, string user, CancellationToken cancellationToken = default);

    Task<PagedResult<InterchangeContractTirDto>> GetInterchangesAsync(
        string? filter,
        string? boxOwner,
        int page = 1,
        int pageSize = 15,
        CancellationToken cancellationToken = default);

    Task<Result<InterchangeContractTirDto>> CreateInterchangeTirAsync(CreateInterchangeContractTirDto dto, string user, CancellationToken cancellationToken = default);

    Task<PagedResult<CustomsPedimentoRegistrationDto>> GetPedimentosAsync(
        string? filter,
        string? customsPort,
        int page = 1,
        int pageSize = 15,
        CancellationToken cancellationToken = default);

    Task<Result<CustomsPedimentoRegistrationDto>> CreatePedimentoAsync(CreateCustomsPedimentoRegistrationDto dto, string user, CancellationToken cancellationToken = default);

    Task<PagedResult<CrossBorderBridgeTollRecordDto>> GetBridgeTollsAsync(
        string? filter,
        string? bridgeName,
        int page = 1,
        int pageSize = 15,
        CancellationToken cancellationToken = default);

    Task<Result<CrossBorderBridgeTollRecordDto>> CreateBridgeTollAsync(CreateCrossBorderBridgeTollRecordDto dto, string user, CancellationToken cancellationToken = default);

    Task<PagedResult<InternationalFreightInvoiceDto>> GetInvoicesAsync(
        string? filter,
        string? paymentStatus,
        int page = 1,
        int pageSize = 15,
        CancellationToken cancellationToken = default);

    Task<Result<InternationalFreightInvoiceDto>> GenerateInternationalFreightInvoiceAsync(GenerateInternationalInvoiceDto dto, string user, CancellationToken cancellationToken = default);
}
