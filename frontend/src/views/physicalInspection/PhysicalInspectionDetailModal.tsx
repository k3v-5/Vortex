import React from 'react';
import { QrCode } from 'lucide-react';
import {
  VortexModal,
  VortexButton,
  useVortexTheme, useVortexI18n,
} from '../../components/vortex';
import { Nom068PhysicalInspectionDto } from '../../types/modular-engine';

interface PhysicalInspectionDetailModalProps {
  selectedInspection: Nom068PhysicalInspectionDto | null;
  onClose: () => void;
}

export const PhysicalInspectionDetailModal: React.FC<PhysicalInspectionDetailModalProps> = ({
  selectedInspection,
  onClose,
}) => {
  const { t } = useVortexI18n();
  const { tokens } = useVortexTheme();

  if (!selectedInspection) return null;

  return (
    <VortexModal
      isOpen={true}
      onClose={onClose}
      title={
        <div className="flex items-center gap-2">
          <QrCode className="w-5 h-5 text-[var(--vtx-semanticCryoText)]" />
          <span>Certificado Digital SICT Físico-Mecánica</span>
        </div>
      }
      maxWidthClass="max-w-md"
    >
      <div
        className="p-4 rounded-lg text-xs space-y-2 border"
        style={{
          backgroundColor: tokens.bgElevated,
          borderColor: tokens.borderDefault,
        }}
      >
        <div>
          <strong style={{ color: tokens.textSecondary }}>{t('Folio:')}</strong>{' '}
          <span className="font-mono font-bold" style={{ color: tokens.textPrimary }}>
            {selectedInspection.inspectionFolio}
          </span>
        </div>
        <div>
          <strong style={{ color: tokens.textSecondary }}>{t('Unidad:')}</strong>{' '}
          <span style={{ color: tokens.textPrimary }}>
            {selectedInspection.unitEconomicNumber} ({selectedInspection.licensePlate})
          </span>
        </div>
        <div>
          <strong style={{ color: tokens.textSecondary }}>Inspector:</strong>{' '}
          <span style={{ color: tokens.textPrimary }}>{selectedInspection.inspectorName}</span>
        </div>
        <div>
          <strong style={{ color: tokens.textSecondary }}>Centro UV:</strong>{' '}
          <span style={{ color: tokens.textPrimary }}>{selectedInspection.sctVerificationCenterNumber}</span>
        </div>
        <div>
          <strong style={{ color: tokens.textSecondary }}>Vigencia SCT:</strong>{' '}
          <span style={{ color: tokens.textPrimary }}>
            {new Date(selectedInspection.expirationDateUtc).toLocaleDateString()}
          </span>
        </div>
        <div>
          <strong style={{ color: tokens.textSecondary }}>Resultado:</strong>{' '}
          <span style={{ color: tokens.textPrimary }}>{selectedInspection.overallResultLabel}</span>
        </div>
        <div
          className="pt-2 border-t font-mono text-[10px] break-all"
          style={{ borderColor: tokens.borderDefault, color: tokens.textMuted }}
        >
          <strong style={{ color: tokens.textSecondary }}>Folio de Control:</strong>
          <br />
          {selectedInspection.inspectionSignatureSha256}
        </div>
      </div>

      <div className="mt-4">
        <VortexButton
          onClick={onClose}
          variant="secondary"
          className="w-full"
        >
          Cerrar Acuse
        </VortexButton>
      </div>
    </VortexModal>
  );
};
