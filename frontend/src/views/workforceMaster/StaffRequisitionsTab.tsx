import { Briefcase, CheckCircle2, UserX, UserCheck, Plus } from 'lucide-react';
import type { StaffRequisitionDto } from './types';
import {
  VortexButton,
  VortexBlockShell,
  VortexStatusBadge,
  VortexSpinner,
 useVortexI18n, } from '../../components/vortex';

interface StaffRequisitionsTabProps {
  requisitions: StaffRequisitionDto[];
  isLoadingRequisitions: boolean;
  onOpenNewRequisition: () => void;
  handleApproveRequisition: (req: StaffRequisitionDto, approved: boolean) => void;
  onOpenCandidateModal: (req: StaffRequisitionDto) => void;
  onOpenHireModal: (req: StaffRequisitionDto, candId: number) => void;
}

export const StaffRequisitionsTab = ({
  requisitions,
  isLoadingRequisitions,
  onOpenNewRequisition,
  handleApproveRequisition,
  onOpenCandidateModal,
  onOpenHireModal,
}: StaffRequisitionsTabProps) => {
  const { t } = useVortexI18n();
  return (
    <VortexBlockShell title={t('Mesa de Control de Requisiciones de Personal y Candidatos')}>
      <div className="flex items-center justify-between mb-4">
        <p className="text-sm text-[var(--vtx-textMuted)]">
          Solicitudes de contratación y vacantes operativas conforme a tabulador salarial y requerimientos de operación.
        </p>
        <VortexButton
          variant="primary"
          size="md"
          onClick={onOpenNewRequisition}
        >
          <Plus className="w-4 h-4 mr-1.5" />  {t('Nueva Requisición')}
        </VortexButton>
      </div>

      <div className="space-y-4">
        {isLoadingRequisitions ? (
          <div className="p-8 flex justify-center"><VortexSpinner /></div>
        ) : requisitions.length === 0 ? (
          <div className="text-center py-8 text-[var(--vtx-textMuted)]">No hay requisiciones de personal registradas.</div>
        ) : (
          requisitions.map((req) => (
            <div
              key={req.id}
              className="bg-[var(--vtx-bgElevated)] border border-[var(--vtx-borderStrong)] rounded-xl p-4 transition-all hover:border-[var(--vtx-borderStrong)]"
            >
              <div className="flex flex-col md:flex-row md:items-center justify-between gap-3 border-b border-[var(--vtx-borderStrong)] pb-3">
                <div className="flex items-center gap-3">
                  <Briefcase className="w-5 h-5 text-[var(--vtx-semanticCryoText)]" />
                  <div>
                    <div className="flex items-center gap-2">
                      <span className="font-mono font-bold text-[var(--vtx-semanticCryoText)]">{req.requisitionNumber}</span>
                      <span className="text-[var(--vtx-textPrimary)] font-semibold">{req.positionTitle}</span>
                      <VortexStatusBadge status={req.status} />
                    </div>
                    <div className="text-xs text-[var(--vtx-textMuted)]">
                      Depto: {req.departmentName} · Plazas: {req.vacanciesFilled} / {req.vacanciesRequested} · Urgencia: {req.urgencyLevel}
                    </div>
                  </div>
                </div>

                <div className="flex items-center gap-2">
                  {req.status === 'PENDING_APPROVAL' && (
                    <>
                      <VortexButton
                        variant="primary"
                        size="sm"
                        onClick={() => handleApproveRequisition(req, true)}
                      >
                        <CheckCircle2 className="w-3.5 h-3.5 mr-1" />  {t('Autorizar')}
                      </VortexButton>
                      <VortexButton
                        variant="secondary"
                        size="sm"
                        onClick={() => handleApproveRequisition(req, false)}
                      >
                        <UserX className="w-3.5 h-3.5 text-[var(--vtx-semanticCritText)] mr-1" />  {t('Rechazar')}
                      </VortexButton>
                    </>
                  )}
                  {req.status === 'APPROVED' && (
                    <VortexButton
                      variant="secondary"
                      size="sm"
                      onClick={() => onOpenCandidateModal(req)}
                    >
                      <UserCheck className="w-3.5 h-3.5 mr-1" /> Evaluar Candidato
                    </VortexButton>
                  )}
                </div>
              </div>

              {req.candidates && req.candidates.length > 0 && (
                <div className="mt-3 pt-2">
                  <div className="text-xs font-semibold text-[var(--vtx-textMuted)] uppercase tracking-wider mb-2">
                    Candidatos Evaluados ({req.candidates.length}):
                  </div>
                  <div className="grid grid-cols-1 md:grid-cols-2 gap-2">
                    {req.candidates.map((cand) => (
                      <div
                        key={cand.id}
                        className="flex items-center justify-between bg-[var(--vtx-bgSurface)] p-2.5 rounded-lg border border-[var(--vtx-borderStrong)] text-xs"
                      >
                        <div>
                          <span className="font-medium text-[var(--vtx-textPrimary)]">{cand.candidateName}</span>
                          <div className="text-[var(--vtx-textMuted)]">{t('RFC:')} {cand.candidateRfc} · Exp: {cand.yearsOfExperience}  {t('años')}</div>
                        </div>
                        <div>
                          {cand.isHired ? (
                            <VortexStatusBadge status="ACTIVO" labelOverride="CONTRATADO" />
                          ) : req.status === 'APPROVED' ? (
                            <VortexButton
                              variant="primary"
                              size="sm"
                              onClick={() => onOpenHireModal(req, cand.id)}
                            >
                              Contratar
                            </VortexButton>
                          ) : null}
                        </div>
                      </div>
                    ))}
                  </div>
                </div>
              )}
            </div>
          ))
        )}
      </div>
    </VortexBlockShell>
  );
};
