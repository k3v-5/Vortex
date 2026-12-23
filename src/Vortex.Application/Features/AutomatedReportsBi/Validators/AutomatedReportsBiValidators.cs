using FluentValidation;
using Vortex.Application.Features.AutomatedReportsBi.Dtos;

namespace Vortex.Application.Features.AutomatedReportsBi.Validators;

public class CreateAutomatedReportScheduleRequestValidator : AbstractValidator<CreateAutomatedReportScheduleRequest>
{
    private static readonly string[] AllowedReportTypes = ["OPERATIVO", "FINANCIERO", "TALLER", "COMBUSTIBLE", "FISCAL"];
    private static readonly string[] AllowedExportFormats = ["PDF", "EXCEL", "CSV", "JSON"];
    private static readonly string[] AllowedFrequencies = ["DIARIO", "SEMANAL", "MENSUAL", "QUINCENAL", "HORARIO"];

    public CreateAutomatedReportScheduleRequestValidator()
    {
        RuleFor(x => x.ScheduleCode)
            .NotEmpty().WithMessage("El código de programación es obligatorio.")
            .MaximumLength(50).WithMessage("El código de programación no debe exceder 50 caracteres.");

        RuleFor(x => x.ReportName)
            .NotEmpty().WithMessage("El nombre del reporte es obligatorio.")
            .MaximumLength(200).WithMessage("El nombre del reporte no debe exceder 200 caracteres.");

        RuleFor(x => x.ReportType)
            .NotEmpty().WithMessage("El tipo de reporte es obligatorio.")
            .Must(t => AllowedReportTypes.Contains(t.ToUpperInvariant()))
            .WithMessage("Tipo de reporte inválido. Permitidos: OPERATIVO, FINANCIERO, TALLER, COMBUSTIBLE, FISCAL.");

        RuleFor(x => x.ExportFormat)
            .NotEmpty().WithMessage("El formato de exportación es obligatorio.")
            .Must(f => AllowedExportFormats.Contains(f.ToUpperInvariant()))
            .WithMessage("Formato de exportación inválido. Permitidos: PDF, EXCEL, CSV, JSON.");

        RuleFor(x => x.Frequency)
            .NotEmpty().WithMessage("La frecuencia es obligatoria.")
            .Must(f => AllowedFrequencies.Contains(f.ToUpperInvariant()))
            .WithMessage("Frecuencia inválida. Permitidas: DIARIO, SEMANAL, MENSUAL, QUINCENAL, HORARIO.");

        RuleFor(x => x.ExecutionTime)
            .NotEmpty().WithMessage("La hora de ejecución es obligatoria.")
            .Matches(@"^([01][0-9]|2[0-3]):[0-5][0-9]$").WithMessage("La hora de ejecución debe tener formato HH:mm (24 horas).");

        RuleFor(x => x.Recipients)
            .NotEmpty().WithMessage("Debe incluir al menos un destinatario para el reporte automático.");

        RuleForEach(x => x.Recipients).SetValidator(new CreateReportRecipientRequestValidator());
    }
}

public class CreateReportRecipientRequestValidator : AbstractValidator<CreateReportRecipientRequest>
{
    private static readonly string[] AllowedRecipientTypes = ["TO", "CC", "CCO"];

    public CreateReportRecipientRequestValidator()
    {
        RuleFor(x => x.RecipientName)
            .NotEmpty().WithMessage("El nombre del destinatario es obligatorio.")
            .MaximumLength(150).WithMessage("El nombre no debe exceder 150 caracteres.");

        RuleFor(x => x.EmailAddress)
            .NotEmpty().WithMessage("La dirección de correo electrónico es obligatoria.")
            .EmailAddress().WithMessage("El formato del correo electrónico es inválido.")
            .MaximumLength(200).WithMessage("El correo electrónico no debe exceder 200 caracteres.");

        RuleFor(x => x.RecipientType)
            .NotEmpty().WithMessage("El tipo de destinatario es obligatorio.")
            .Must(t => AllowedRecipientTypes.Contains(t.ToUpperInvariant()))
            .WithMessage("Tipo de destinatario inválido. Permitidos: TO, CC, CCO.");
    }
}

public class EnqueueAsyncReportRequestValidator : AbstractValidator<EnqueueAsyncReportRequest>
{
    private static readonly string[] AllowedFormats = ["EXCEL", "PDF", "CSV", "ZIP"];

    public EnqueueAsyncReportRequestValidator()
    {
        RuleFor(x => x.ReportIdentifier)
            .NotEmpty().WithMessage("El identificador del reporte es obligatorio.")
            .MaximumLength(100).WithMessage("El identificador no debe exceder 100 caracteres.");

        RuleFor(x => x.ReportTitle)
            .NotEmpty().WithMessage("El título del reporte es obligatorio.")
            .MaximumLength(200).WithMessage("El título no debe exceder 200 caracteres.");

        RuleFor(x => x.RequestedByUsername)
            .NotEmpty().WithMessage("El usuario solicitante es obligatorio.")
            .MaximumLength(100).WithMessage("El usuario no debe exceder 100 caracteres.");

        RuleFor(x => x.DesiredFormat)
            .NotEmpty().WithMessage("El formato deseado es obligatorio.")
            .Must(f => AllowedFormats.Contains(f.ToUpperInvariant()))
            .WithMessage("Formato de reporte inválido. Permitidos: EXCEL, PDF, CSV, ZIP.");
    }
}

public class CreateGraphicDashboardGroupRequestValidator : AbstractValidator<CreateGraphicDashboardGroupRequest>
{
    public CreateGraphicDashboardGroupRequestValidator()
    {
        RuleFor(x => x.GroupCode)
            .NotEmpty().WithMessage("El código del grupo es obligatorio.")
            .MaximumLength(50).WithMessage("El código de grupo no debe exceder 50 caracteres.");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("El nombre del tablero es obligatorio.")
            .MaximumLength(150).WithMessage("El nombre no debe exceder 150 caracteres.");

        RuleFor(x => x.OperationalArea)
            .NotEmpty().WithMessage("El área operativa es obligatoria.")
            .MaximumLength(100).WithMessage("El área operativa no debe exceder 100 caracteres.");
    }
}

public class CreateGraphicDashboardItemRequestValidator : AbstractValidator<CreateGraphicDashboardItemRequest>
{
    private static readonly string[] AllowedChartTypes = ["BAR", "LINE", "DOUGHNUT", "AREA", "KPI_SPARK"];

    public CreateGraphicDashboardItemRequestValidator()
    {
        RuleFor(x => x.GroupId)
            .GreaterThan(0).WithMessage("El identificador del grupo debe ser válido.");

        RuleFor(x => x.ItemCode)
            .NotEmpty().WithMessage("El código del elemento es obligatorio.")
            .MaximumLength(50).WithMessage("El código no debe exceder 50 caracteres.");

        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("El título de la gráfica es obligatorio.")
            .MaximumLength(150).WithMessage("El título no debe exceder 150 caracteres.");

        RuleFor(x => x.ChartType)
            .NotEmpty().WithMessage("El tipo de gráfica es obligatorio.")
            .Must(c => AllowedChartTypes.Contains(c.ToUpperInvariant()))
            .WithMessage("Tipo de gráfica inválido. Permitidos: BAR, LINE, DOUGHNUT, AREA, KPI_SPARK.");
    }
}

public class CreateAnalyticsMetricRequestValidator : AbstractValidator<CreateAnalyticsMetricRequest>
{
    public CreateAnalyticsMetricRequestValidator()
    {
        RuleFor(x => x.MetricCode)
            .NotEmpty().WithMessage("El código de métrica es obligatorio.")
            .MaximumLength(50).WithMessage("El código no debe exceder 50 caracteres.");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("El nombre de la métrica es obligatorio.")
            .MaximumLength(150).WithMessage("El nombre no debe exceder 150 caracteres.");

        RuleFor(x => x.BusinessCategory)
            .NotEmpty().WithMessage("La categoría de negocio es obligatoria.")
            .MaximumLength(100).WithMessage("La categoría no debe exceder 100 caracteres.");

        RuleFor(x => x.FormulaExpression)
            .NotEmpty().WithMessage("La expresión o fórmula es obligatoria.")
            .MaximumLength(500).WithMessage("La fórmula no debe exceder 500 caracteres.");

        RuleFor(x => x.UnitOfMeasure)
            .NotEmpty().WithMessage("La unidad de medida es obligatoria.")
            .MaximumLength(50).WithMessage("La unidad de medida no debe exceder 50 caracteres.");
    }
}

public class QueueNotificationMessageRequestValidator : AbstractValidator<QueueNotificationMessageRequest>
{
    private static readonly string[] AllowedPriorities = ["ALTA", "NORMAL", "BAJA"];

    public QueueNotificationMessageRequestValidator()
    {
        RuleFor(x => x.Subject)
            .NotEmpty().WithMessage("El asunto del correo es obligatorio.")
            .MaximumLength(250).WithMessage("El asunto no debe exceder 250 caracteres.");

        RuleFor(x => x.SenderEmail)
            .NotEmpty().WithMessage("El remitente es obligatorio.")
            .EmailAddress().WithMessage("El correo electrónico del remitente es inválido.")
            .MaximumLength(200).WithMessage("El remitente no debe exceder 200 caracteres.");

        RuleFor(x => x.RecipientsTo)
            .NotEmpty().WithMessage("Debe especificar al menos un destinatario en RecipientsTo.")
            .MaximumLength(1000).WithMessage("La lista de destinatarios no debe exceder 1000 caracteres.");

        RuleFor(x => x.BodyHtml)
            .NotEmpty().WithMessage("El cuerpo del correo es obligatorio.");

        RuleFor(x => x.Priority)
            .NotEmpty().WithMessage("La prioridad es obligatoria.")
            .Must(p => AllowedPriorities.Contains(p.ToUpperInvariant()))
            .WithMessage("Prioridad inválida. Permitidas: ALTA, NORMAL, BAJA.");
    }
}

public class ExecuteBiInsightQueryRequestValidator : AbstractValidator<ExecuteBiInsightQueryRequest>
{
    public ExecuteBiInsightQueryRequestValidator()
    {
        RuleFor(x => x.UserPrompt)
            .NotEmpty().WithMessage("La consulta analítica es obligatoria.")
            .MinimumLength(5).WithMessage("La consulta debe tener al menos 5 caracteres.")
            .MaximumLength(2000).WithMessage("La consulta no debe exceder 2000 caracteres.");

        RuleFor(x => x.AnalysisCategory)
            .NotEmpty().WithMessage("La categoría de análisis es obligatoria.")
            .MaximumLength(100).WithMessage("La categoría de análisis no debe exceder 100 caracteres.");
    }
}
