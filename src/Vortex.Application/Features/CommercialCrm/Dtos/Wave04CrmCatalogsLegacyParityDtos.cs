using System.Collections.Generic;

namespace Vortex.Application.Features.CommercialCrm.Dtos;

public record CrmCatalogItemWave04Dto(
    string CatalogKey,
    string Code,
    string Name,
    int UsageCount,
    bool IsActive);

public record CrmCatalogBrowserWave04ResponseDto(
    string CatalogKey,
    int TotalCount,
    IReadOnlyList<CrmCatalogItemWave04Dto> Items);
