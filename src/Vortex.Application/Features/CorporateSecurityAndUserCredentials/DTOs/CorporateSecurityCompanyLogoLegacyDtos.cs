using System;
using System.Collections.Generic;

namespace Vortex.Application.Features.CorporateSecurityAndUserCredentials.DTOs;

public record CompanyLogoLegacyItemDto(
    int Id,
    int CompanyId,
    int SlotIndex,
    string FileName,
    string ContentType,
    long FileSizeBytes,
    string StoragePathUri,
    string Sha256Checksum,
    int? ThumbnailWidthPx,
    int? ThumbnailHeightPx,
    string? ThumbnailBase64,
    DateTime UploadedAtUtc,
    string UploadedBy
);

public record CompanyLogosLegacyResponseDto(
    int CompanyId,
    bool CanManageLogos,
    IReadOnlyList<CompanyLogoLegacyItemDto> Logos
);

public record UploadCompanyLogoLegacyRequest(
    int CompanyId,
    int SlotIndex,
    string FileName,
    string ContentType,
    byte[] ImageBytes,
    int OriginalWidthPx,
    int OriginalHeightPx,
    string User
);

public record UploadCompanyLogoLegacyResultDto(
    CompanyLogoLegacyItemDto Logo,
    string Message
);
