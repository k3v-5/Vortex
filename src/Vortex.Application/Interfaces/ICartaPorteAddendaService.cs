using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Application.Interfaces;

public interface ICartaPorteAddendaService
{
    Task<Result<CartaPorteDocumentDto>> CreateCartaPorteAsync(CreateCartaPorteDocumentDto dto, CancellationToken ct = default);
    Task<Result<CartaPorteDocumentDto>> GetCartaPorteByIdAsync(int id, CancellationToken ct = default);
    Task<PagedResult<CartaPorteDocumentDto>> GetCartaPorteDocumentsAsync(
        int companyId,
        int pageNumber = 1,
        int pageSize = 20,
        string? search = null,
        CartaPorteStatus? status = null,
        CartaPorteCfdiType? cfdiType = null,
        CancellationToken ct = default);

    Task<Result<CartaPorteCargoItemDto>> CreateCargoItemAsync(AddCargoItemDto dto, CancellationToken ct = default);
    Task<Result<CartaPorteLocationStopDto>> CreateLocationStopAsync(AddLocationStopDto dto, CancellationToken ct = default);
    Task<Result<CustomerCorporateAddendaDto>> AttachCorporateAddendaAsync(AttachCorporateAddendaDto dto, CancellationToken ct = default);
    Task<Result<CartaPorteDocumentDto>> StampCartaPorteAsync(StampCartaPorteDto dto, CancellationToken ct = default);
    Task<Result<CartaPorteDocumentDto>> CancelCartaPorteAsync(CancelCartaPorteDto dto, CancellationToken ct = default);

    Task<Result<ThirdPartyCartaPorteValidationDto>> ValidateThirdPartyCartaPorteAsync(ValidateThirdPartyCartaPorteDto dto, CancellationToken ct = default);
    Task<Result<ThirdPartyCartaPorteValidationDto>> ApproveThirdPartyCartaPorteAsync(ApproveThirdPartyCartaPorteDto dto, CancellationToken ct = default);
    Task<PagedResult<ThirdPartyCartaPorteValidationDto>> GetThirdPartyValidationsAsync(
        int companyId,
        int pageNumber = 1,
        int pageSize = 20,
        string? search = null,
        CancellationToken ct = default);

    Task<Result<MassDownloadPackageDto>> GenerateMassDownloadPackageAsync(MassDownloadRequestDto dto, CancellationToken ct = default);
    Task<Result<CartaPorteDashboardDto>> GetDashboardKpisAsync(int companyId, CancellationToken ct = default);
    Task<IReadOnlyList<CorporateAddendaLayoutConfigDto>> GetAddendaLayoutConfigsAsync(int companyId, CancellationToken ct = default);

    Task<Result<IReadOnlyList<Vortex.Application.Dtos.MassiveAddendaOptionDto>>> ListMassiveAddendaOptionsLegacyAsync(int companyId, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.MassiveAddendaTemplateMetadataDto>> GetMassiveAddendaTemplateMetadataLegacyAsync(int companyId, int templateConfigId, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.ProcessMassiveAddendaUploadResponseDto>> ProcessMassiveAddendaUploadLegacyAsync(int companyId, Vortex.Application.Dtos.ProcessMassiveAddendaUploadRequest request, string user, CancellationToken ct = default);
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.InterfacturaPendingInvoiceRowDto>>> ListInterfacturaPendingInvoicesLegacyAsync(int companyId, int clientId, CancellationToken ct = default);
}
