import React from 'react';
import {
  VortexBlockShell,
  VortexButton,
  VortexStatusBadge,
  useVortexTheme,
 useVortexI18n, } from '../../components/vortex';
import { Plus, Upload, CheckCircle, XCircle, FileCheck } from 'lucide-react';
import { PersonnelRequisitionDto } from '../../types/modular-engine';

interface CorporateGovernanceRequisitionsTabProps {
  requisitions: PersonnelRequisitionDto[];
  onOpenRequisitionModal: () => void;
  onOpenEvidenceModal: (reqId: number) => void;
  onApproveHr: (id: number) => void;
  onApproveDirector: (id: number) => void;
  onRejectRequisition: (id: number) => void;
}

export const CorporateGovernanceRequisitionsTab: React.FC<CorporateGovernanceRequisitionsTabProps> = ({
  requisitions,
  onOpenRequisitionModal,
  onOpenEvidenceModal,
  onApproveHr,
  onApproveDirector,
  onRejectRequisition,
}) => {
  const { t } = useVortexI18n();
  const { tokens } = useVortexTheme();

  return (
    <VortexBlockShell
      title={t('Mesa de Requisiciones de Personal y Autorizaciones Jerárquicas')}
      headerExtra={
        <VortexButton
          variant="primary"
          onClick={onOpenRequisitionModal}
        >
          <Plus className="w-4 h-4 mr-1.5" />
          
          {t('Nueva Requisición')}
        </VortexButton>
      }
    >
      <div className="space-y-4">
        {requisitions.map((req) => (
          <div
            key={req.id}
            className="p-5 rounded-lg border space-y-4"
            style={{
              backgroundColor: tokens.bgElevated,
              borderColor: tokens.borderDefault,
            }}
          >
            <div
              className="flex flex-col sm:flex-row sm:items-center justify-between gap-2 border-b pb-3"
              style={{ borderColor: tokens.borderDefault }}
            >
              <div>
                <div className="flex items-center gap-2">
                  <span className="font-mono text-base font-bold" style={{ color: tokens.accentPrimary }}>{req.folio}</span>
                  <span
                    className="text-xs px-2 py-0.5 rounded font-semibold border"
                    style={{
                      backgroundColor: tokens.bgSurface,
                      borderColor: tokens.borderDefault,
                      color: tokens.textSecondary,
                    }}
                  >
                    {req.contractType} • {req.requisitionReason}
                  </span>
                </div>
                <div className="text-sm font-semibold mt-1" style={{ color: tokens.textPrimary }}>
                  {req.jobPositionTitle} ({req.positionsRequestedCount} Vacantes) — {req.departmentName}
                </div>
              </div>
              <div className="flex items-center gap-2">
                <span className="text-xs" style={{ color: tokens.textMuted }}>
                  Terminal: <strong>{req.baseName}</strong>
                </span>
                <VortexStatusBadge
                  status={
                    req.status === 'APROBADA_DIR'
                      ? 'OK'
                      : req.status === 'APROBADA_RH'
                      ? 'INFO'
                      : req.status === 'RECHAZADA'
                      ? 'CRIT'
                      : 'WARN'
                  }
                  labelOverride={req.status}
                />
              </div>
            </div>

            <div className="grid grid-cols-1 sm:grid-cols-3 gap-3 text-xs" style={{ color: tokens.textSecondary }}>
              <div>Solicitante: <strong>{req.requestedByName}</strong></div>
              <div>Jefe Directo: <strong>{req.directBossName}</strong></div>
              <div>
                Rango Salarial Ofrecido:{' '}
                <strong className="font-mono" style={{ color: tokens.accentPrimary }}>
                  ${req.minOfferedSalaryMxn.toLocaleString()} - ${req.maxOfferedSalaryMxn.toLocaleString()} MXN
                </strong>
              </div>
            </div>

            {req.notes && (
              <p
                className="text-xs p-2 rounded border italic"
                style={{
                  backgroundColor: tokens.bgSurface,
                  borderColor: tokens.borderDefault,
                  color: tokens.textSecondary,
                }}
              >
                "{req.notes}"
              </p>
            )}

            {req.evidences.length > 0 && (
              <div className="pt-2 border-t" style={{ borderColor: tokens.borderDefault }}>
                <div className="text-xs font-semibold mb-2 flex items-center gap-1" style={{ color: tokens.textPrimary }}>
                  <FileCheck className="w-3.5 h-3.5 text-[var(--vtx-semanticOkText)]" />
                  Evidencias Documentales Validadas ({req.evidences.length})
                </div>
                <div className="grid grid-cols-1 sm:grid-cols-2 gap-2">
                  {req.evidences.map((ev) => (
                    <div
                      key={ev.id}
                      className="p-2 rounded border text-xs flex items-center justify-between"
                      style={{
                        backgroundColor: tokens.bgSurface,
                        borderColor: tokens.borderDefault,
                      }}
                    >
                      <div>
                        <div className="font-semibold" style={{ color: tokens.textPrimary }}>{ev.candidateName}</div>
                        <div className="text-[11px]" style={{ color: tokens.textMuted }}>{ev.checklistItemDescription}</div>
                      </div>
                      <span className="font-semibold text-[11px]" style={{ color: tokens.semanticOkText }}>
                        {ev.verificationStatus}
                      </span>
                    </div>
                  ))}
                </div>
              </div>
            )}

            <div className="flex flex-wrap items-center justify-end gap-2 pt-2 border-t" style={{ borderColor: tokens.borderDefault }}>
              <VortexButton
                variant="ghost"
                onClick={() => onOpenEvidenceModal(req.id)}
              >
                <Upload className="w-3.5 h-3.5 mr-1" />
                Adjuntar Evidencia
              </VortexButton>

              {req.status === 'PENDIENTE' && (
                <VortexButton
                  variant="primary"
                  onClick={() => onApproveHr(req.id)}
                >
                  <CheckCircle className="w-3.5 h-3.5 mr-1" />
                  Aprobar Capital Humano
                </VortexButton>
              )}

              {req.status === 'APROBADA_RH' && (
                <VortexButton
                  variant="primary"
                  onClick={() => onApproveDirector(req.id)}
                >
                  <CheckCircle className="w-3.5 h-3.5 mr-1" />
                  Autorizar Dirección General
                </VortexButton>
              )}

              {req.status !== 'RECHAZADA' && req.status !== 'APROBADA_DIR' && (
                <VortexButton
                  variant="secondary"
                  onClick={() => onRejectRequisition(req.id)}
                >
                  <XCircle className="w-3.5 h-3.5 mr-1 text-[var(--vtx-semanticCritText)]" />
                  
                  {t('Rechazar')}
                </VortexButton>
              )}
            </div>
          </div>
        ))}
      </div>
    </VortexBlockShell>
  );
};
