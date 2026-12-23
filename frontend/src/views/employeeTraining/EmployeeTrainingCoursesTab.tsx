import { Plus } from 'lucide-react';
import { VortexButton } from '../../components/vortex';
import type {
  TrainingCourseDto,
  TrainingModuleSessionDto,
} from './employeeTrainingTypes';

interface EmployeeTrainingCoursesTabProps {
  courses: TrainingCourseDto[];
  selectedCourse: TrainingCourseDto | null;
  onSelectCourse: (course: TrainingCourseDto) => void;
  courseSessions: TrainingModuleSessionDto[];
  onOpenCourseModal: () => void;
  onOpenSessionModal: () => void;
}

export function EmployeeTrainingCoursesTab({
  courses,
  selectedCourse,
  onSelectCourse,
  courseSessions,
  onOpenCourseModal,
  onOpenSessionModal,
}: EmployeeTrainingCoursesTabProps) {
  return (
    <div className="space-y-6">
      <div className="flex justify-between items-center">
        <h2 className="text-lg font-bold text-[var(--vtx-textPrimary)]">Programación de Cursos de Formación y Adiestramiento</h2>
        <VortexButton
          variant="primary"
          icon={Plus}
          onClick={onOpenCourseModal}
        >
          Nuevo Curso
        </VortexButton>
      </div>

      <div className="grid grid-cols-1 lg:grid-cols-3 gap-6">
        <div className="lg:col-span-2 space-y-3">
          {courses.length === 0 ? (
            <div className="p-8 text-center bg-[var(--vtx-bgElevated)] rounded-xl border border-[var(--vtx-borderDefault)] text-[var(--vtx-textMuted)]">
              No hay cursos registrados para esta empresa.
            </div>
          ) : (
            courses.map((course) => {
              const isSelected = selectedCourse?.id === course.id;
              const isFull = course.enrolledCount >= course.maxAttendeesCapacity;
              return (
                <div
                  key={course.id}
                  onClick={() => onSelectCourse(course)}
                  className={`p-4 rounded-xl border cursor-pointer transition ${
                    isSelected
                      ? 'bg-[var(--vtx-bgElevated)] border-[var(--vtx-semanticCryoBorder)] ring-1 ring-[var(--vtx-accentPrimary)]'
                      : 'bg-[var(--vtx-bgElevated)] border-[var(--vtx-borderDefault)] hover:border-[var(--vtx-borderStrong)]'
                  }`}
                >
                  <div className="flex justify-between items-start">
                    <div>
                      <div className="flex items-center gap-2">
                        <span className="font-mono text-xs font-bold px-2 py-0.5 rounded bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)] border border-[var(--vtx-semanticCryoBorder)]">
                          {course.courseCode}
                        </span>
                        <span className="text-xs px-2 py-0.5 rounded bg-[var(--vtx-bgSubtle)] text-[var(--vtx-textSecondary)]">
                          {course.modality}
                        </span>
                        <span className="text-xs font-medium px-2 py-0.5 rounded bg-[var(--vtx-semanticWarnBg)] text-[var(--vtx-semanticWarnText)] border border-[var(--vtx-semanticWarnBorder)]">
                          {course.standardTopicNorm}
                        </span>
                      </div>
                      <h3 className="text-base font-bold text-[var(--vtx-textPrimary)] mt-1.5">{course.courseName}</h3>
                      <p className="text-xs text-[var(--vtx-textMuted)] line-clamp-1 mt-0.5">{course.description}</p>
                    </div>
                    <div className="text-right">
                      <span
                        className={`text-xs font-semibold px-2 py-0.5 rounded-full ${
                          course.status === 'Programado'
                            ? 'bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)] border border-[var(--vtx-semanticCryoBorder)]'
                            : course.status === 'EnCurso'
                            ? 'bg-[var(--vtx-semanticWarnBg)] text-[var(--vtx-semanticWarnText)] border border-[var(--vtx-semanticWarnBorder)]'
                            : 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)] border border-[var(--vtx-semanticOkBorder)]'
                        }`}
                      >
                        {course.status}
                      </span>
                    </div>
                  </div>

                  <div className="mt-4 pt-3 border-t border-[var(--vtx-borderStrong)] grid grid-cols-2 md:grid-cols-4 gap-2 text-xs">
                    <div>
                      <span className="text-[var(--vtx-textMuted)]">Instructor:</span>
                      <p className="font-medium text-[var(--vtx-textPrimary)] truncate">{course.instructorName}</p>
                    </div>
                    <div>
                      <span className="text-[var(--vtx-textMuted)]">Duración / Sesiones:</span>
                      <p className="font-medium text-[var(--vtx-textPrimary)]">
                        {course.totalDurationHours}h ({course.totalSessionsCount} ses.)
                      </p>
                    </div>
                    <div>
                      <span className="text-[var(--vtx-textMuted)]">Cupo:</span>
                      <p className={`font-semibold ${isFull ? 'text-[var(--vtx-semanticCritText)]' : 'text-[var(--vtx-semanticOkText)]'}`}>
                        {course.enrolledCount} / {course.maxAttendeesCapacity} {isFull && '(Lleno)'}
                      </p>
                    </div>
                    <div>
                      <span className="text-[var(--vtx-textMuted)]">Constancia DC-3:</span>
                      <p className="font-medium text-[var(--vtx-textPrimary)]">
                        {course.issuesStpsDc3Certificate ? '✓ Sí (Vig. ' + course.certificateValidityMonths + 'm)' : 'No'}
                      </p>
                    </div>
                  </div>
                </div>
              );
            })
          )}
        </div>

        <div className="bg-[var(--vtx-bgElevated)] p-5 rounded-xl border border-[var(--vtx-borderStrong)] h-fit space-y-4">
          <div className="flex justify-between items-center border-b border-[var(--vtx-borderStrong)] pb-3">
            <h3 className="text-sm font-bold text-[var(--vtx-textPrimary)] flex items-center gap-2">
              <span>📅 Sesiones del Curso</span>
            </h3>
            {selectedCourse && (
              <VortexButton
                variant="secondary"
                size="sm"
                icon={Plus}
                onClick={onOpenSessionModal}
              >
                Módulo / Sesión
              </VortexButton>
            )}
          </div>

          {!selectedCourse ? (
            <p className="text-xs text-[var(--vtx-textMuted)] text-center py-6">Selecciona un curso para ver sus sesiones.</p>
          ) : courseSessions.length === 0 ? (
            <div className="text-center py-6 text-xs text-[var(--vtx-textMuted)]">
              Este curso no tiene módulos o sesiones agendadas aún.
            </div>
          ) : (
            <div className="space-y-2.5">
              {courseSessions.map((session) => (
                <div key={session.id} className="p-3 bg-[var(--vtx-bgSurface)] rounded-lg border border-[var(--vtx-borderDefault)]">
                  <div className="flex justify-between items-start">
                    <span className="text-xs font-bold text-[var(--vtx-semanticCryoText)]">Módulo #{session.sessionOrderNumber}</span>
                    <span className="text-[11px] font-mono text-[var(--vtx-textMuted)]">{session.durationHours} hrs</span>
                  </div>
                  <h4 className="text-xs font-semibold text-[var(--vtx-textPrimary)] mt-1">{session.topicTitle}</h4>
                  <div className="mt-2 text-[11px] text-[var(--vtx-textMuted)] flex flex-wrap gap-x-3">
                    <span>🗓 {session.sessionDateUtc.substring(0, 10)}</span>
                    <span>⏰ {session.startTime} - {session.endTime}</span>
                    <span>📍 {session.venueRoom}</span>
                  </div>
                </div>
              ))}
            </div>
          )}
        </div>
      </div>
    </div>
  );
}
