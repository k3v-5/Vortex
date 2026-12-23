import React from 'react';
import {
  VortexButton,
  VortexModal,
  VortexInput,
  VortexSelect,
  VortexTextarea, useVortexI18n } from '../../components/vortex';
import {
  EdiTransactionType,
  EdiTransactionErrorDto,
  UploadEdiBatchRequest,
  ResolveEdiErrorRequest
} from '../../types/modular-engine';

interface AdvancedFreightOrderEdiModalsProps {
  showUploadEdiModal: boolean;
  setShowUploadEdiModal: (show: boolean) => void;
  uploadEdiForm: UploadEdiBatchRequest;
  setUploadEdiForm: React.Dispatch<React.SetStateAction<UploadEdiBatchRequest>>;
  handleUploadEdi: (e: React.FormEvent) => Promise<void>;
  showResolveErrorModal: boolean;
  setShowResolveErrorModal: (show: boolean) => void;
  selectedErrorToResolve: EdiTransactionErrorDto | null;
  resolveErrorForm: ResolveEdiErrorRequest;
  setResolveErrorForm: React.Dispatch<React.SetStateAction<ResolveEdiErrorRequest>>;
  handleResolveError: (e: React.FormEvent) => Promise<void>;
}

export const AdvancedFreightOrderEdiModals: React.FC<AdvancedFreightOrderEdiModalsProps> = ({
  showUploadEdiModal,
  setShowUploadEdiModal,
  uploadEdiForm,
  setUploadEdiForm,
  handleUploadEdi,
  showResolveErrorModal,
  setShowResolveErrorModal,
  selectedErrorToResolve,
  resolveErrorForm,
  setResolveErrorForm,
  handleResolveError
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      <VortexModal
        isOpen={showUploadEdiModal}
        onClose={() => setShowUploadEdiModal(false)}
        title={t('Ingestar Archivo EDI 204/214/210 o Intercambio SOIS')}
      >
        <form onSubmit={handleUploadEdi} className="space-y-4">
          <div className="grid grid-cols-2 gap-4">
            <VortexInput
              label="Código Socio EDI *"
              required
              placeholder="ej. GM-MEXICO"
              value={uploadEdiForm.tradingPartnerCode}
              onChange={(val) => setUploadEdiForm({ ...uploadEdiForm, tradingPartnerCode: val })}
            />
            <VortexSelect
              label="Tipo de Transacción *"
              value={String(uploadEdiForm.transactionType)}
              onChange={(val) => setUploadEdiForm({ ...uploadEdiForm, transactionType: parseInt(val) as EdiTransactionType })}
              options={[
                { value: '204', label: 'EDI 204 - Oferta de Carga (Load Tender)' },
                { value: '214', label: 'EDI 214 - Estatus de Embarque del Transportista' },
                { value: '210', label: 'EDI 210 - Factura de Flete (Freight Invoice)' },
                { value: '900', label: 'SOIS - Intercambio de Embarques Corporativo' },
              ]}
            />
          </div>

          <VortexInput
            label="Nombre o Razón Social del Socio *"
            required
            placeholder="ej. GENERAL MOTORS DE MEXICO S DE RL DE CV"
            value={uploadEdiForm.tradingPartnerName}
            onChange={(val) => setUploadEdiForm({ ...uploadEdiForm, tradingPartnerName: val })}
          />

          <div className="grid grid-cols-2 gap-4">
            <VortexInput
              label="Nombre de Archivo *"
              required
              placeholder="ej. GM_204_TENDER_20261017.edi"
              value={uploadEdiForm.originalFileName}
              onChange={(val) => setUploadEdiForm({ ...uploadEdiForm, originalFileName: val })}
            />
            <VortexInput
              type="number"
              min={1}
              label="Total de Registros / Envíos *"
              required
              value={uploadEdiForm.totalRecordsCount}
              onChange={(val) => {
                const num = parseInt(val) || 1;
                setUploadEdiForm({ ...uploadEdiForm, totalRecordsCount: num, successfulOrdersGeneratedCount: num });
              }}
            />
          </div>

          <VortexInput
            label="Hash Criptográfico Control de Integridad *"
            required
            placeholder={t('64 caracteres hexadecimales (ej. e3b0c44298fc1c149afbf4c8...)')}
            value={uploadEdiForm.fileSha256Checksum}
            onChange={(val) => setUploadEdiForm({ ...uploadEdiForm, fileSha256Checksum: val })}
          />

          <VortexTextarea
            label="Resumen del Procesamiento"
            rows={2}
            placeholder="Observaciones operativas o bitácora de transmisión..."
            value={uploadEdiForm.processingSummary ?? ''}
            onChange={(val) => setUploadEdiForm({ ...uploadEdiForm, processingSummary: val })}
          />

          <div className="flex justify-end gap-3 pt-3 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton variant="secondary" type="button" onClick={() => setShowUploadEdiModal(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit">
              Procesar e Ingestar Lote
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={showResolveErrorModal}
        onClose={() => setShowResolveErrorModal(false)}
        title="Solventar Inconsistencia o Error de Lote EDI"
      >
        <form onSubmit={handleResolveError} className="space-y-4">
          <div className="p-3 bg-[var(--vtx-bgElevated)] rounded-lg text-xs space-y-1">
            <div><span className="font-semibold text-[var(--vtx-textSecondary)]">Segmento:</span> <span className="font-mono text-[var(--vtx-semanticWarnText)]">{selectedErrorToResolve?.segmentIdentifier}</span></div>
            <div><span className="font-semibold text-[var(--vtx-textSecondary)]">Código Error:</span> <span className="font-mono text-[var(--vtx-semanticCritText)]">{selectedErrorToResolve?.errorCode}</span></div>
            <div><span className="font-semibold text-[var(--vtx-textSecondary)]">Falla:</span> {selectedErrorToResolve?.errorDescription}</div>
          </div>

          <VortexTextarea
            label="Notas de Solventación y Justificación *"
            required
            rows={3}
            placeholder={t('Describa la corrección efectuada en catálogos o retransmisión autorizada...')}
            value={resolveErrorForm.resolutionNotes}
            onChange={(val) => setResolveErrorForm({ ...resolveErrorForm, resolutionNotes: val })}
          />

          <div className="flex justify-end gap-3 pt-3 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton variant="secondary" type="button" onClick={() => setShowResolveErrorModal(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit">
              Marcar Error como Solventado
            </VortexButton>
          </div>
        </form>
      </VortexModal>
    </>
  );
};
