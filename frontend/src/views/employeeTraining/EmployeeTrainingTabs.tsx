import {
  BookOpen,
  Users,
  Award,
  Truck,
  FolderArchive,
  Plus,
} from 'lucide-react';
import {
  VortexTabs,
  VortexButton,
  VortexDataTable,
  type VortexDataTableColumn,
} from '../../components/vortex';
import type {
  TrainingTabType,
  TrainingCourseDto,
  TrainingModuleSessionDto,
  CourseEnrollmentDto,
  CourseCertificationDto,
  EmployeeTrainingProfileDto,
  CourseAttachmentEvidenceDto,
} from './employeeTrainingTypes';
import { EmployeeTrainingCoursesTab } from './EmployeeTrainingCoursesTab';
import { EmployeeTrainingEscuelitaTab } from './EmployeeTrainingEscuelitaTab';

interface EmployeeTrainingTabsProps {
  activeTab: TrainingTabType;
  setActiveTab: (tab: TrainingTabType) => void;
  courses: TrainingCourseDto[];
  selectedCourse: TrainingCourseDto | null;
  onSelectCourse: (course: TrainingCourseDto) => void;
  courseSessions: TrainingModuleSessionDto[];
  enrollments: CourseEnrollmentDto[];
  enrollmentColumns: VortexDataTableColumn<CourseEnrollmentDto>[];
  certifications: CourseCertificationDto[];
  escuelitaProfiles: EmployeeTrainingProfileDto[];
  evidences: CourseAttachmentEvidenceDto[];
  onOpenCourseModal: () => void;
  onOpenSessionModal: () => void;
  onOpenEnrollModal: () => void;
  onOpenDc3Modal: () => void;
  onOpenEscuelitaModal: () => void;
  onOpenReleaseModal: (prof: EmployeeTrainingProfileDto) => void;
  onOpenEvidenceModal: () => void;
}

const TABS = [
  { id: 'courses', label: 'Catálogo de Cursos & Módulos', icon: BookOpen },
  { id: 'enrollments', label: 'Participantes & Asistencias', icon: Users },
  { id: 'certifications', label: 'Constancias DC-3 STPS & Seguridad', icon: Award },
  { id: 'escuelita', label: '"La Escuelita" & Liberación a Ruta', icon: Truck },
  { id: 'evidence', label: 'Repositorio de Evidencias Digitales', icon: FolderArchive },
];

export function EmployeeTrainingTabs({
  activeTab,
  setActiveTab,
  courses,
  selectedCourse,
  onSelectCourse,
  courseSessions,
  enrollments,
  enrollmentColumns,
  certifications,
  escuelitaProfiles,
  evidences,
  onOpenCourseModal,
  onOpenSessionModal,
  onOpenEnrollModal,
  onOpenDc3Modal,
  onOpenEscuelitaModal,
  onOpenReleaseModal,
  onOpenEvidenceModal,
}: EmployeeTrainingTabsProps) {
  return (
    <>
      <div className="mb-6">
        <VortexTabs
          tabs={TABS}
          activeTab={activeTab}
          onChange={(tabId) => setActiveTab(tabId as TrainingTabType)}
        />
      </div>

      {activeTab === 'courses' && (
        <EmployeeTrainingCoursesTab
          courses={courses}
          selectedCourse={selectedCourse}
          onSelectCourse={onSelectCourse}
          courseSessions={courseSessions}
          onOpenCourseModal={onOpenCourseModal}
          onOpenSessionModal={onOpenSessionModal}
        />
      )}

      {activeTab === 'enrollments' && (
        <div className="space-y-6">
          <div className="flex flex-col md:flex-row justify-between items-start md:items-center gap-4">
            <div>
              <h2 className="text-lg font-bold text-[var(--vtx-textPrimary)]">Participantes Inscritos y Evaluación de Competencias</h2>
              <p className="text-xs text-[var(--vtx-textMuted)]">
                Curso activo: <strong className="text-[var(--vtx-semanticCryoText)]">{selectedCourse ? selectedCourse.courseName : 'Ninguno'}</strong>
              </p>
            </div>
            {selectedCourse && (
              <VortexButton
                variant="primary"
                icon={Plus}
                onClick={onOpenEnrollModal}
              >
                Inscribir Participante
              </VortexButton>
            )}
          </div>

          <VortexDataTable
            columns={enrollmentColumns}
            data={enrollments}
            emptyText="No hay colaboradores inscritos en este curso actualmente."
          />
        </div>
      )}

      {activeTab === 'certifications' && (
        <div className="space-y-6">
          <div className="flex justify-between items-center">
            <div>
              <h2 className="text-lg font-bold text-[var(--vtx-textPrimary)]">Constancias de Habilidades Laborales (Formato DC-3 STPS)</h2>
              <p className="text-xs text-[var(--vtx-textMuted)]">
                Documentación oficial con validación criptográfica Control para auditorías SCT, STPS y Seguridad
              </p>
            </div>
            <VortexButton
              variant="success"
              icon={Plus}
              onClick={onOpenDc3Modal}
            >
              Emitir Constancia DC-3
            </VortexButton>
          </div>

          <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-4">
            {certifications.length === 0 ? (
              <div className="col-span-full p-8 text-center bg-[var(--vtx-bgElevated)] rounded-xl border border-[var(--vtx-borderDefault)] text-[var(--vtx-textMuted)]">
                No hay constancias DC-3 emitidas para esta empresa.
              </div>
            ) : (
              certifications.map((cert) => (
                <div key={cert.id} className="p-4 bg-[var(--vtx-bgElevated)] rounded-xl border border-[var(--vtx-borderStrong)] space-y-3">
                  <div className="flex justify-between items-start">
                    <span className="font-mono text-xs font-bold text-[var(--vtx-semanticOkText)] bg-[var(--vtx-semanticOkBg)] px-2 py-0.5 rounded border border-[var(--vtx-semanticOkBorder)]">
                      {cert.certificateFolio}
                    </span>
                    {cert.isCtpatEndorsed && (
                      <span className="text-[10px] font-bold px-2 py-0.5 rounded bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)] border border-[var(--vtx-semanticCryoBorder)]">
                        Seguridad Endorsed
                      </span>
                    )}
                  </div>

                  <div>
                    <h3 className="font-bold text-[var(--vtx-textPrimary)] text-sm">{cert.employeeName}</h3>
                    <p className="text-xs text-[var(--vtx-textMuted)] font-mono">CURP: {cert.employeeCurp}</p>
                    <p className="text-xs text-[var(--vtx-textSecondary)] mt-1">{cert.courseName}</p>
                  </div>

                  <div className="p-2.5 bg-[var(--vtx-bgSurface)] rounded-lg text-xs space-y-1 font-mono text-[var(--vtx-textMuted)]">
                    <div className="flex justify-between">
                      <span>Calificación:</span>
                      <strong className="text-[var(--vtx-textPrimary)]">{cert.finalGrade} / 100</strong>
                    </div>
                    <div className="flex justify-between">
                      <span>Emisión:</span>
                      <span>{cert.issueDateUtc.substring(0, 10)}</span>
                    </div>
                    <div className="flex justify-between">
                      <span>Vigencia:</span>
                      <span className={cert.isExpired ? 'text-[var(--vtx-semanticCritText)] font-bold' : 'text-[var(--vtx-semanticOkText)] font-semibold'}>
                        {cert.expiryDateUtc.substring(0, 10)} {cert.isExpired && '(Expirada)'}
                      </span>
                    </div>
                  </div>

                  <div className="pt-2 border-t border-[var(--vtx-borderStrong)] flex items-center justify-between text-[11px] text-[var(--vtx-textMuted)]">
                    <span className="truncate max-w-[180px]">Hash: {cert.digitalValidationQrHash.substring(0, 16)}...</span>
                    <span className="text-[var(--vtx-semanticOkText)] font-bold">✓ Válido STPS</span>
                  </div>
                </div>
              ))
            )}
          </div>
        </div>
      )}

      {activeTab === 'escuelita' && (
        <EmployeeTrainingEscuelitaTab
          escuelitaProfiles={escuelitaProfiles}
          onOpenEscuelitaModal={onOpenEscuelitaModal}
          onOpenReleaseModal={onOpenReleaseModal}
        />
      )}

      {activeTab === 'evidence' && (
        <div className="space-y-6">
          <div className="flex justify-between items-center">
            <div>
              <h2 className="text-lg font-bold text-[var(--vtx-textPrimary)]">Repositorio de Evidencias Digitales de Capacitación</h2>
              <p className="text-xs text-[var(--vtx-textMuted)]">
                Listas de asistencia firmadas, diplomas, fotografías de cursos y exámenes digitalizados
              </p>
            </div>
            {selectedCourse && (
              <VortexButton
                variant="primary"
                icon={Plus}
                onClick={onOpenEvidenceModal}
              >
                Subir Evidencia
              </VortexButton>
            )}
          </div>

          <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-4">
            {evidences.length === 0 ? (
              <div className="col-span-full p-8 text-center bg-[var(--vtx-bgElevated)] rounded-xl border border-[var(--vtx-borderDefault)] text-[var(--vtx-textMuted)]">
                No hay evidencias documentales adjuntadas.
              </div>
            ) : (
              evidences.map((ev) => (
                <div key={ev.id} className="p-4 bg-[var(--vtx-bgElevated)] rounded-xl border border-[var(--vtx-borderStrong)] space-y-2">
                  <div className="flex justify-between items-start">
                    <span className="text-xs font-semibold px-2 py-0.5 rounded bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)] border border-[var(--vtx-semanticCryoBorder)]">
                      {ev.evidenceType}
                    </span>
                    <span className="text-[10px] text-[var(--vtx-textMuted)] font-mono">
                      {(ev.fileSizeBytes / 1024).toFixed(1)} KB
                    </span>
                  </div>
                  <h3 className="font-bold text-[var(--vtx-textPrimary)] text-sm mt-1">{ev.documentTitle}</h3>
                  <p className="text-xs text-[var(--vtx-textMuted)] font-mono truncate">{ev.fileName}</p>
                  <p className="text-xs text-[var(--vtx-textSecondary)]">Curso: {ev.courseName}</p>

                  <div className="pt-2 border-t border-[var(--vtx-borderStrong)] flex justify-between items-center text-[11px] text-[var(--vtx-textMuted)]">
                    <span>Subido por: {ev.uploadedByUserId}</span>
                    <span>{ev.uploadDateUtc.substring(0, 10)}</span>
                  </div>
                </div>
              ))
            )}
          </div>
        </div>
      )}
    </>
  );
}
