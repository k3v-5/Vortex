import React from 'react';
import { PodTripMasterDto } from '../../types/modular-engine';
import { VortexButton, useVortexI18n } from '../../components/vortex';
import {
  Lock,
  ShieldCheck,
  Clock,
  Stamp,
} from 'lucide-react';

interface PodControlLiberationTabProps {
  selectedDossier: PodTripMasterDto | null;
  onOpenLiberate: (d: PodTripMasterDto) => void;
}

export const PodControlLiberationTab: React.FC<PodControlLiberationTabProps> = ({
  selectedDossier,
  onOpenLiberate,
}) => {
  const { t } = useVortexI18n();

  return (
    <div className="mt-4 space-y-4">
      <div className="bg-[var(--vtx-bgElevated)] p-6 rounded-xl border border-[var(--vtx-borderDefault)]">
        <h3 className="text-base font-bold text-[var(--vtx-textPrimary)] mb-2 flex items-center gap-2">
          <Lock className="w-5 h-5 text-[var(--vtx-semanticOkText)]" />
          {t('podControl.liberationTitle', 'Liberación Definitiva de Expediente para Facturación y Cobranza')}
        </h3>
        <p className="text-xs text-[var(--vtx-textMuted)] mb-6">
          {t(
            'podControl.liberationDescription',
            'Una vez validada la completitud de evidencias y resueltas todas las discrepancias, se genera el Sello Criptográfico Control que certifica que el viaje puede proceder a timbrado fiscal y cobranza comercial.'
          )}
        </p>

        {selectedDossier ? (
          <div className="space-y-6">
            <div className="p-4 rounded-xl bg-[var(--vtx-bgSurface)] border border-[var(--vtx-borderStrong)]">
              <div className="flex items-center justify-between mb-3">
                <span className="text-xs font-semibold text-[var(--vtx-textSecondary)]">
                  {t('podControl.policyRequirements', 'Requisitos de Liberación Documental')}
                </span>
                <span className="text-xs font-mono font-bold text-[var(--vtx-semanticOkText)]">
                  {selectedDossier.folio}
                </span>
              </div>

              <div className="grid grid-cols-1 md:grid-cols-3 gap-3 text-xs">
                <div className="p-2.5 rounded bg-[var(--vtx-bgElevated)] border border-[var(--vtx-borderStrong)]">
                  <span className="text-[var(--vtx-textMuted)] block text-[11px]">{t('podControl.evidencesCount', 'Evidencias Registradas:')}</span>
                  <strong className="text-[var(--vtx-textPrimary)]">{selectedDossier.files.length} archivo(s)</strong>
                </div>
                <div className="p-2.5 rounded bg-[var(--vtx-bgElevated)] border border-[var(--vtx-borderStrong)]">
                  <span className="text-[var(--vtx-textMuted)] block text-[11px]">{t('podControl.pendingDiscrepancies', 'Discrepancias Pendientes:')}</span>
                  <strong className={selectedDossier.discrepancies.some((d) => !d.isResolved) ? 'text-[var(--vtx-semanticCritText)]' : 'text-[var(--vtx-semanticOkText)]'}>
                    {selectedDossier.discrepancies.filter((d) => !d.isResolved).length === 0
                      ? '0 (Resueltas)'
                      : `${selectedDossier.discrepancies.filter((d) => !d.isResolved).length} Pendiente(s)`}
                  </strong>
                </div>
                <div className="p-2.5 rounded bg-[var(--vtx-bgElevated)] border border-[var(--vtx-borderStrong)]">
                  <span className="text-[var(--vtx-textMuted)] block text-[11px]">{t('podControl.status', 'Estado de Expediente:')}</span>
                  <strong className="text-[var(--vtx-textPrimary)]">
                    {selectedDossier.isLiberatedForBilling
                      ? 'Liberado para Facturación'
                      : 'En Proceso de Auditoría'}
                  </strong>
                </div>
              </div>
            </div>

            {selectedDossier.isLiberatedForBilling ? (
              <div className="p-5 bg-[var(--vtx-semanticOkBg)] border border-[var(--vtx-semanticOkBorder)] rounded-xl space-y-3">
                <div className="flex items-center gap-2 text-[var(--vtx-semanticOkText)] font-bold text-sm">
                  <ShieldCheck className="w-5 h-5" /> EXPEDIENTE LIBERADO Y CERTIFICADO
                </div>
                <p className="text-xs text-[var(--vtx-textSecondary)]">
                  Este expediente fue liberado exitosamente el{' '}
                  {selectedDossier.liberatedForBillingAtUtc
                    ? new Date(selectedDossier.liberatedForBillingAtUtc).toLocaleString('es-MX')
                    : ''}{' '}
                  por <strong>{selectedDossier.liberatedByUsername}</strong>.
                </p>
                <div className="p-3 bg-[var(--vtx-bgSurface)] rounded font-mono text-xs break-all text-[var(--vtx-textSecondary)] border border-[var(--vtx-borderDefault)]">
                  <span className="text-[var(--vtx-textMuted)] block text-[10px] uppercase font-bold">
                    Hash Criptográfico de Certificación Control:
                  </span>
                  {selectedDossier.digitalSealSha256}
                </div>
              </div>
            ) : (
              <div className="p-5 bg-[var(--vtx-semanticWarnBg)] border border-[var(--vtx-semanticWarnBorder)] rounded-xl space-y-3">
                <div className="flex items-center gap-2 text-[var(--vtx-semanticWarnText)] font-bold text-sm">
                  <Clock className="w-5 h-5" /> PENDIENTE DE LIBERACIÓN COMERCIAL
                </div>
                <p className="text-xs text-[var(--vtx-textSecondary)]">
                  Coteja que las evidencias estén auditadas y aprobadas al 100%. Presiona el botón para ejecutar el sellado criptográfico.
                </p>
                <VortexButton
                  variant="primary"
                  icon={Stamp}
                  onClick={() => onOpenLiberate(selectedDossier)}
                >
                  Proceder al Sellado Digital
                </VortexButton>
              </div>
            )}
          </div>
        ) : (
          <div className="text-center py-8 text-[var(--vtx-textMuted)] text-xs">
            Selecciona un expediente para consultar o procesar su liberación.
          </div>
        )}
      </div>
    </div>
  );
};
