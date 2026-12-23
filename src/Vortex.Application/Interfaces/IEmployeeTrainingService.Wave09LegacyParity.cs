using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Interfaces;

public partial interface IEmployeeTrainingService
{
    Task<Result<int>> AttachCourseEvidenceDocumentWave09Async(int companyId, CourseAttachmentWave09Request request, string user = "system", CancellationToken ct = default);
}
