import { Plus } from 'lucide-react';
import { VortexButton } from '../../components/vortex';
import type { EmployeeTrainingProfileDto } from './employeeTrainingTypes';

interface EmployeeTrainingEscuelitaTabProps {
  escuelitaProfiles: EmployeeTrainingProfileDto[];
  onOpenEscuelitaModal: () => void;
  onOpenReleaseModal: (prof: EmployeeTrainingProfileDto) => void;
}

export function EmployeeTrainingEscuelitaTab({
  escuelitaProfiles,
  onOpenEscuelitaModal,
  onOpenReleaseModal,
}: EmployeeTrainingEscuelitaTabProps) {
  return (
    <div className="space-y-6">
      <div className="flex justify-between items-center">
        <div>
          <h2 className="text-lg font-bold text-[var(--vtx-textPrimary)]">Programa de Formación de Operadores Aprendices ("La Escuelita")</h2>
          <p className="text-xs text-[var(--vtx-textMuted)]">
            Control estricto de horas en Simulador de Cabina, Patio de Maniobras, Ruta Supervisada y Protocolos de Liberación
          </p>
        </div>
        <VortexButton
          variant="primary"
          icon={Plus}
          onClick={onOpenEscuelitaModal}
        >
          Alta de Aprendiz
        </VortexButton>
      </div>

      <div className="space-y-4">
        {escuelitaProfiles.length === 0 ? (
          <div className="p-8 text-center bg-[var(--vtx-bgElevated)] rounded-xl border border-[var(--vtx-borderDefault)] text-[var(--vtx-textMuted)]">
            No hay operadores aprendices dados de alta en este programa.
          </div>
        ) : (
          escuelitaProfiles.map((prof) => {
            const isSpecialized =
              prof.programType === 'CertificacionCtpatOea' ||
              prof.programType === 'MaterialesPeligrososHazmat' ||
              prof.programType === 'EspecialidadReeferCadenaFrio';
            const reqHours = isSpecialized ? 160 : 80;
            const progressPct = Math.min(100, Math.round((prof.totalTrainingHoursCompleted / reqHours) * 100));
            return (
              <div key={prof.id} className="p-5 bg-[var(--vtx-bgElevated)] rounded-xl border border-[var(--vtx-borderStrong)] space-y-4">
                <div className="flex flex-col md:flex-row justify-between items-start md:items-center gap-2">
                  <div>
                    <div className="flex items-center gap-2">
                      <span className="font-mono text-xs font-bold px-2 py-0.5 rounded bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)] border border-[var(--vtx-semanticCryoBorder)]">
                        {prof.employeeNumber}
                      </span>
                      <span className="text-xs text-[var(--vtx-textSecondary)]">{prof.department}</span>
                      <span className="text-xs px-2 py-0.5 rounded bg-[var(--vtx-bgSubtle)] text-[var(--vtx-textSecondary)]">
                        Mentor: {prof.mentorInstructorName || 'Sin asignar'}
                      </span>
                    </div>
                    <h3 className="text-base font-bold text-[var(--vtx-textPrimary)] mt-1">{prof.employeeName}</h3>
                  </div>

                  <div className="flex items-center gap-3">
                    <span
                      className={`text-xs font-semibold px-2.5 py-1 rounded-full ${
                        prof.isGraduatedAndReleasedToSoloRoute
                          ? 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)] border border-[var(--vtx-semanticOkBorder)]'
                          : 'bg-[var(--vtx-semanticWarnBg)] text-[var(--vtx-semanticWarnText)] border border-[var(--vtx-semanticWarnBorder)]'
                      }`}
                    >
                      {prof.evaluationStatus}
                    </span>

                    {!prof.isGraduatedAndReleasedToSoloRoute && (
                      <VortexButton
                        variant="success"
                        size="sm"
                        onClick={() => onOpenReleaseModal(prof)}
                      >
                        Liberar a Ruta
                      </VortexButton>
                    )}
                  </div>
                </div>

                <div>
                  <div className="flex justify-between text-xs mb-1">
                    <span className="text-[var(--vtx-textMuted)]">
                      Horas de Formación Acumuladas: <strong>{prof.totalTrainingHoursCompleted}h</strong> de {reqHours}h mínimas
                    </span>
                    <span className="font-bold text-[var(--vtx-textPrimary)]">{progressPct}%</span>
                  </div>
                  <div className="w-full bg-[var(--vtx-bgSubtle)] rounded-full h-2.5 overflow-hidden">
                    <div
                      className={`h-2.5 rounded-full ${
                        progressPct >= 100 ? 'bg-[var(--vtx-semanticOkText)]' : 'bg-[var(--vtx-accentPrimary)]'
                      }`}
                      style={{ width: `${progressPct}%` }}
                    />
                  </div>
                </div>

                <div className="grid grid-cols-2 md:grid-cols-4 gap-3 text-xs">
                  <div className="p-3 bg-[var(--vtx-bgSurface)] rounded-lg border border-[var(--vtx-borderDefault)]">
                    <span className="text-[var(--vtx-textMuted)]">Aula Teórica:</span>
                    <p className="font-bold text-[var(--vtx-textPrimary)] text-sm">{prof.classroomHoursCompleted} hrs</p>
                  </div>
                  <div className="p-3 bg-[var(--vtx-bgSurface)] rounded-lg border border-[var(--vtx-borderDefault)]">
                    <span className="text-[var(--vtx-textMuted)]">Simulador Cabina:</span>
                    <p className="font-bold text-[var(--vtx-semanticCryoText)] text-sm">{prof.simulatorHoursCompleted} hrs</p>
                  </div>
                  <div className="p-3 bg-[var(--vtx-bgSurface)] rounded-lg border border-[var(--vtx-borderDefault)]">
                    <span className="text-[var(--vtx-textMuted)]">Patio de Maniobras:</span>
                    <p className="font-bold text-[var(--vtx-semanticWarnText)] text-sm">{prof.yardManeuverHoursCompleted} hrs</p>
                  </div>
                  <div className="p-3 bg-[var(--vtx-bgSurface)] rounded-lg border border-[var(--vtx-borderDefault)]">
                    <span className="text-[var(--vtx-textMuted)]">Ruta Supervisada:</span>
                    <p className="font-bold text-[var(--vtx-semanticOkText)] text-sm">{prof.supervisedRouteHoursCompleted} hrs</p>
                  </div>
                </div>

                <div className="flex flex-wrap gap-4 pt-2 border-t border-[var(--vtx-borderStrong)] text-xs">
                  <span className={prof.hasPassedMedicalPsychophysicalExam ? 'text-[var(--vtx-semanticOkText)]' : 'text-[var(--vtx-textMuted)]'}>
                    {prof.hasPassedMedicalPsychophysicalExam ? '✓' : '○'} Apto Psicofísico Médico
                  </span>
                  <span className={prof.hasPassedToxicologyAntidopingExam ? 'text-[var(--vtx-semanticOkText)]' : 'text-[var(--vtx-textMuted)]'}>
                    {prof.hasPassedToxicologyAntidopingExam ? '✓' : '○'} Examen Antidoping Negativo
                  </span>
                  <span className={prof.hasPassedCtpatBackgroundSecurityCheck ? 'text-[var(--vtx-semanticOkText)]' : 'text-[var(--vtx-textMuted)]'}>
                    {prof.hasPassedCtpatBackgroundSecurityCheck ? '✓' : '○'} Background Check Seguridad
                  </span>
                </div>
              </div>
            );
          })
        )}
      </div>
    </div>
  );
}
