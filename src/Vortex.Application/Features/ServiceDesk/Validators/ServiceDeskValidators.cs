using FluentValidation;
using Vortex.Application.Features.ServiceDesk.Dtos;

namespace Vortex.Application.Features.ServiceDesk.Validators
{
    public class CreateTicketRequestValidator : AbstractValidator<CreateTicketRequest>
    {
        public CreateTicketRequestValidator()
        {
            RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("La empresa es obligatoria.");
            RuleFor(x => x.Title).NotEmpty().MaximumLength(150).WithMessage("El título del ticket es obligatorio y no debe exceder 150 caracteres.");
            RuleFor(x => x.Description).NotEmpty().MaximumLength(4000).WithMessage("La descripción detallada del ticket es requerida.");
            RuleFor(x => x.RequesterUserName).NotEmpty().MaximumLength(100).WithMessage("El usuario solicitante es obligatorio.");
            RuleFor(x => x.RequesterDepartment).NotEmpty().MaximumLength(100).WithMessage("El departamento solicitante es obligatorio.");
            RuleFor(x => x.TicketType).NotEmpty().Must(t => t == "Incidente" || t == "PeticionServicio" || t == "BugReport" || t == "Mejora" || t == "SoporteHardware")
                .WithMessage("Tipo de ticket inválido (Incidente, PeticionServicio, BugReport, Mejora, SoporteHardware).");
            RuleFor(x => x.Priority).NotEmpty().Must(p => p == "Baja" || p == "Media" || p == "Alta" || p == "CriticaSLA")
                .WithMessage("Prioridad inválida (Baja, Media, Alta, CriticaSLA).");
        }
    }

    public class AssignTicketRequestValidator : AbstractValidator<AssignTicketRequest>
    {
        public AssignTicketRequestValidator()
        {
            RuleFor(x => x.AssignedEngineerUserName).NotEmpty().MaximumLength(100).WithMessage("El ingeniero asignado es obligatorio.");
            RuleFor(x => x.AssignedByUserName).NotEmpty().MaximumLength(100).WithMessage("El usuario que realiza la asignación es obligatorio.");
        }
    }

    public class ResolveTicketRequestValidator : AbstractValidator<ResolveTicketRequest>
    {
        public ResolveTicketRequestValidator()
        {
            RuleFor(x => x.ResolvedByUserName).NotEmpty().MaximumLength(100).WithMessage("El ingeniero que resuelve es obligatorio.");
            RuleFor(x => x.ResolutionNotes).NotEmpty().MinimumLength(10).MaximumLength(4000).WithMessage("Las notas de resolución técnica son obligatorias (mínimo 10 caracteres).");
        }
    }

    public class CloseTicketRequestValidator : AbstractValidator<CloseTicketRequest>
    {
        public CloseTicketRequestValidator()
        {
            RuleFor(x => x.ClosedByUserName).NotEmpty().MaximumLength(100).WithMessage("El usuario de cierre es obligatorio.");
            RuleFor(x => x.UserRatingScore).InclusiveBetween(1, 5).WithMessage("La calificación del usuario debe estar entre 1 y 5 estrellas.");
        }
    }

    public class CreateTaskRequestValidator : AbstractValidator<CreateTaskRequest>
    {
        public CreateTaskRequestValidator()
        {
            RuleFor(x => x.TicketId).GreaterThan(0).WithMessage("El ticket asociado es obligatorio.");
            RuleFor(x => x.Title).NotEmpty().MaximumLength(150).WithMessage("El título de la tarea es obligatorio.");
            RuleFor(x => x.AssignedToUserName).NotEmpty().MaximumLength(100).WithMessage("El responsable de la tarea es obligatorio.");
            RuleFor(x => x.KanbanColumn).NotEmpty().Must(k => k == "Backlog" || k == "ToDo" || k == "InProgress" || k == "Testing" || k == "Done")
                .WithMessage("Columna Kanban inválida (Backlog, ToDo, InProgress, Testing, Done).");
        }
    }

    public class CreateKnowledgeArticleRequestValidator : AbstractValidator<CreateKnowledgeArticleRequest>
    {
        public CreateKnowledgeArticleRequestValidator()
        {
            RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("La empresa es obligatoria.");
            RuleFor(x => x.Title).NotEmpty().MaximumLength(200).WithMessage("El título del artículo es obligatorio.");
            RuleFor(x => x.ContentMarkdown).NotEmpty().MaximumLength(4000).WithMessage("El contenido explicativo es obligatorio.");
        }
    }

    public class SaveLegacyModuleClassificationValidator : AbstractValidator<SaveLegacyModuleClassificationRequest>
    {
        public SaveLegacyModuleClassificationValidator()
        {
            RuleFor(x => x.ModuleCode).NotEmpty().WithMessage("La clave es requerida.").MaximumLength(30);
            RuleFor(x => x.Description).NotEmpty().WithMessage("La Descripción es requerida.").MaximumLength(250);
        }
    }
}
