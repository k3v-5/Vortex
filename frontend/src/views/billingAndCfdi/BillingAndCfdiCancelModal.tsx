import React from 'react';
import {
  VortexModal,
  VortexInput,
  VortexSelect,
  VortexTextarea,
  VortexButton, useVortexI18n,
} from '../../components/vortex';
import type {
  CfdiBillingDocumentSummaryDto,
  CreateCancellationRequest,
} from '../../types/modular-engine';

interface BillingAndCfdiCancelModalProps {
  isOpen: boolean;
  onClose: () => void;
  selectedCfdi: CfdiBillingDocumentSummaryDto | null;
  cancelData: CreateCancellationRequest;
  setCancelData: React.Dispatch<React.SetStateAction<CreateCancellationRequest>>;
  onSubmit: (e: React.FormEvent) => Promise<void>;
}

export const BillingAndCfdiCancelModal: React.FC<BillingAndCfdiCancelModalProps> = ({
  isOpen,
  onClose,
  selectedCfdi,
  cancelData,
  setCancelData,
  onSubmit,
}) => {
  const { t } = useVortexI18n();
  if (!selectedCfdi) return null;

  return (
    <VortexModal
      isOpen={isOpen}
      onClose={onClose}
      title="Solicitar Cancelación Fiscal ante el SAT"
      maxWidthClass="max-w-lg"
    >
      <p className="text-xs text-[var(--vtx-textMuted)] mb-4">
        Comprobante:{' '}
        <span className="font-semibold text-[var(--vtx-textPrimary)]">
          {selectedCfdi.serie}-{selectedCfdi.folio}
        </span>{' '}
        (UUID: {selectedCfdi.uuidSat})
      </p>

      <form onSubmit={onSubmit} className="space-y-4">
        <VortexSelect
          label={t('Motivo de Cancelación SAT')}
          value={cancelData.motivoCancelacion}
          onChange={(val) => setCancelData({ ...cancelData, motivoCancelacion: val })}
          options={[
            { value: '02', label: '02 - Comprobante emitido con errores sin relación' },
            {
              value: '01',
              label:
                '01 - Comprobante emitido con errores con relación (Requiere UUID sustituto)',
            },
            { value: '03', label: '03 - No se llevó a cabo la operación' },
            {
              value: '04',
              label: '04 - Operación nominativa relacionada en una factura global',
            },
          ]}
        />

        {cancelData.motivoCancelacion === '01' && (
          <div>
            <VortexInput
              label="UUID del Comprobante Sustituto *"
              required
              placeholder="XXXXXXXX-XXXX-XXXX-XXXX-XXXXXXXXXXXX"
              className="font-mono"
              value={cancelData.folioSustitucionUuid || ''}
              onChange={(val) =>
                setCancelData({ ...cancelData, folioSustitucionUuid: val })
              }
            />
            <span className="text-[11px] text-[var(--vtx-textMuted)] block mt-1">
              Obligatorio por especificación SAT Anexo 20
            </span>
          </div>
        )}

        <VortexTextarea
          label={t('Justificación')}
          required
          rows={3}
          value={cancelData.justificacionCancelacion}
          onChange={(val) =>
            setCancelData({ ...cancelData, justificacionCancelacion: val })
          }
        />

        <div className="flex justify-end gap-2 pt-4 border-t border-[var(--vtx-borderDefault)]">
          <VortexButton
            variant="secondary"
            size="sm"
            onClick={onClose}
          >
            
            {t('Cerrar')}
          </VortexButton>
          <VortexButton
            type="submit"
            variant="danger"
            size="sm"
          >
            Enviar Solicitud SAT
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};
