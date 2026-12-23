// —————————————————————————————————————————————————————————————————————————————
// <copyright file="CorporateGovernanceService.D01131SystemHelpLegacyParity.cs" company="Vortex">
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
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services
{
    public partial class CorporateGovernanceService
    {
        public async Task<Result<List<SystemModuleHelpSectionDto>>> GetSystemModuleHelpDocumentationAsync(
            SystemModuleHelpRequestDto request,
            CancellationToken ct = default)
        {
            var effectiveCompanyId = request.CompanyId > 0 ? request.CompanyId : CurrentCompanyId;

            if (string.IsNullOrWhiteSpace(request.PageReference))
            {
                return Result<List<SystemModuleHelpSectionDto>>.Failure("La referencia de página es obligatoria.");
            }

            var query = _dbContext.SystemModuleHelpDocumentationRecords
                .AsNoTracking()
                .Where(r => r.CompanyId == effectiveCompanyId && !r.IsDeleted && r.IsActive);

            var pageRef = request.PageReference.Trim();
            query = query.Where(r => r.PageReference == pageRef);

            if (request.SectionId > 0)
            {
                query = query.Where(r => r.Id == request.SectionId);
            }

            var items = await query
                .OrderBy(r => r.SortOrder)
                .ThenBy(r => r.Id)
                .Select(r => new SystemModuleHelpSectionDto(
                    r.Id,
                    r.CompanyId,
                    r.PageReference,
                    r.SectionTitle,
                    r.ContentType,
                    r.TextContent,
                    r.FileName,
                    r.FileToken,
                    r.AssistantId,
                    r.SortOrder,
                    r.IsActive
                ))
                .ToListAsync(ct);

            return Result<List<SystemModuleHelpSectionDto>>.Success(items);
        }

        public async Task<Result<SystemModuleAssistantIdDto>> GetSystemModuleAssistantIdAsync(
            string pageReference,
            CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(pageReference))
            {
                return Result<SystemModuleAssistantIdDto>.Failure("La página consultada no puede ser nula ni vacía.");
            }

            var cleanPage = pageReference.Trim();
            var record = await _dbContext.SystemModuleHelpDocumentationRecords
                .AsNoTracking()
                .Where(r => r.PageReference == cleanPage && !r.IsDeleted && !string.IsNullOrEmpty(r.AssistantId))
                .OrderBy(r => r.SortOrder)
                .FirstOrDefaultAsync(ct);

            var assistantId = record?.AssistantId ?? "asst_vortex_erp_default";
            return Result<SystemModuleAssistantIdDto>.Success(new SystemModuleAssistantIdDto(cleanPage, assistantId));
        }
    }
}
