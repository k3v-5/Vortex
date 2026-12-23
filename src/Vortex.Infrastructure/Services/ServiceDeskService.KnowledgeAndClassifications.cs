using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.ServiceDesk.Dtos;
using Vortex.Application.Features.ServiceDesk.Validators;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services
{
    public partial class ServiceDeskService
    {
        public async Task<IReadOnlyList<ServiceDeskKnowledgeArticleDto>> GetKnowledgeArticlesAsync(int companyId, string? category = null, string? query = null, CancellationToken cancellationToken = default)
        {
            var dbQuery = _dbContext.ServiceDeskKnowledgeArticles
                .AsNoTracking()
                .Where(a => a.CompanyId == companyId && !a.IsDeleted && a.Status == "Publicado");

            if (!string.IsNullOrWhiteSpace(category))
            {
                dbQuery = dbQuery.Where(a => a.SystemModuleCategory == category);
            }

            if (!string.IsNullOrWhiteSpace(query))
            {
                var q = query.Trim().ToLower();
                dbQuery = dbQuery.Where(a => a.Title.ToLower().Contains(q) ||
                                             a.SearchKeywords.ToLower().Contains(q) ||
                                             a.ContentMarkdown.ToLower().Contains(q));
            }

            var list = await dbQuery.OrderByDescending(a => a.HelpfulVotesCount).ToListAsync(cancellationToken);

            return list.Select(a => new ServiceDeskKnowledgeArticleDto
            {
                Id = a.Id,
                CompanyId = a.CompanyId,
                ArticleCode = a.ArticleCode,
                Title = a.Title,
                SystemModuleCategory = a.SystemModuleCategory,
                ContentMarkdown = a.ContentMarkdown,
                SearchKeywords = a.SearchKeywords,
                HelpfulVotesCount = a.HelpfulVotesCount,
                TotalViewsCount = a.TotalViewsCount,
                Status = a.Status,
                CreatedAtUtc = a.CreatedAtUtc
            }).ToList();
        }

        public async Task<ServiceDeskKnowledgeArticleDto> CreateKnowledgeArticleAsync(CreateKnowledgeArticleRequest request, CancellationToken cancellationToken = default)
        {
            var validator = new CreateKnowledgeArticleRequestValidator();
            var valResult = await validator.ValidateAsync(request, cancellationToken);
            if (!valResult.IsValid)
            {
                throw new InvalidOperationException($"Error de validación al crear artículo: {string.Join(", ", valResult.Errors.Select(e => e.ErrorMessage))}");
            }

            var count = await _dbContext.ServiceDeskKnowledgeArticles.CountAsync(a => a.CompanyId == request.CompanyId, cancellationToken);
            var code = $"KB-{(count + 1):D4}";

            var article = new ServiceDeskKnowledgeArticle
            {
                CompanyId = request.CompanyId,
                ArticleCode = code,
                Title = request.Title.Trim(),
                SystemModuleCategory = request.SystemModuleCategory.Trim(),
                ContentMarkdown = request.ContentMarkdown.Trim(),
                SearchKeywords = request.SearchKeywords?.Trim() ?? string.Empty,
                Status = "Publicado",
                HelpfulVotesCount = 0,
                TotalViewsCount = 1,
                CreatedBy = "IT_ADMIN"
            };

            _dbContext.ServiceDeskKnowledgeArticles.Add(article);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return new ServiceDeskKnowledgeArticleDto
            {
                Id = article.Id,
                CompanyId = article.CompanyId,
                ArticleCode = article.ArticleCode,
                Title = article.Title,
                SystemModuleCategory = article.SystemModuleCategory,
                ContentMarkdown = article.ContentMarkdown,
                SearchKeywords = article.SearchKeywords,
                HelpfulVotesCount = article.HelpfulVotesCount,
                TotalViewsCount = article.TotalViewsCount,
                Status = article.Status,
                CreatedAtUtc = article.CreatedAtUtc
            };
        }

        public async Task<bool> VoteArticleHelpfulAsync(int articleId, CancellationToken cancellationToken = default)
        {
            var article = await _dbContext.ServiceDeskKnowledgeArticles
                .FirstOrDefaultAsync(a => a.Id == articleId && !a.IsDeleted, cancellationToken);

            if (article == null) return false;

            article.HelpfulVotesCount++;
            article.TotalViewsCount++;
            await _dbContext.SaveChangesAsync(cancellationToken);
            return true;
        }

        public async Task<IReadOnlyList<ServiceDeskModuleClassificationDto>> GetModuleClassificationsAsync(int companyId, CancellationToken cancellationToken = default)
        {
            var list = await _dbContext.ServiceDeskModuleClassifications
                .AsNoTracking()
                .Where(m => m.CompanyId == companyId && !m.IsDeleted && m.IsActive)
                .OrderBy(m => m.ModuleName)
                .ToListAsync(cancellationToken);

            return list.Select(m => new ServiceDeskModuleClassificationDto
            {
                Id = m.Id,
                CompanyId = m.CompanyId,
                ModuleCode = m.ModuleCode,
                ModuleName = m.ModuleName,
                Description = m.Description,
                DefaultAssignedLeadEngineer = m.DefaultAssignedLeadEngineer,
                DefaultSlaHoursCritical = m.DefaultSlaHoursCritical,
                DefaultSlaHoursStandard = m.DefaultSlaHoursStandard,
                IsActive = m.IsActive
            }).ToList();
        }

        public async Task<IReadOnlyList<ServiceDeskPreventiveTaskDto>> GetPreventiveTasksAsync(int companyId, CancellationToken cancellationToken = default)
        {
            var list = await _dbContext.ServiceDeskPreventiveTasks
                .AsNoTracking()
                .Where(p => p.CompanyId == companyId && !p.IsDeleted)
                .OrderBy(p => p.NextScheduledDateUtc)
                .ToListAsync(cancellationToken);

            return list.Select(p => new ServiceDeskPreventiveTaskDto
            {
                Id = p.Id,
                CompanyId = p.CompanyId,
                TaskCode = p.TaskCode,
                TaskName = p.TaskName,
                ClassificationCategory = p.ClassificationCategory,
                Description = p.Description,
                FrequencyDays = p.FrequencyDays,
                LastExecutionDateUtc = p.LastExecutionDateUtc,
                NextScheduledDateUtc = p.NextScheduledDateUtc,
                ResponsibleEngineer = p.ResponsibleEngineer,
                Status = p.Status
            }).ToList();
        }
    }
}
