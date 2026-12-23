using System;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class EmployeeTrainingService
{
    public async Task<Result<int>> AttachCourseEvidenceDocumentWave09Async(
        int companyId, CourseAttachmentWave09Request request, string user = "system", CancellationToken ct = default)
    {
        var entity = new CourseAttachmentEvidence
        {
            CompanyId = companyId,
            TrainingCourseId = request.TrainingCourseId,
            AttachmentName = request.AttachmentName.Trim(),
            DocumentType = string.IsNullOrWhiteSpace(request.DocumentType) ? "FormatoDC3" : request.DocumentType.Trim(),
            StoragePathOrBlobToken = request.StoragePathOrBlobToken.Trim(),
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = string.IsNullOrWhiteSpace(user) ? "system" : user
        };

        _dbContext.CourseAttachmentEvidences.Add(entity);
        await _dbContext.SaveChangesAsync(ct);
        return Result<int>.Success(entity.Id);
    }
}
