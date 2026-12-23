import React from 'react';
import { useAuth, formatSessionAuthorizer } from '../../contexts/AuthContext';
import {
  VendorTaxInvoiceDto,
  ValidateVendorInvoiceSatRequest,
  AuthorizeVendorInvoiceRequest,
  RecordVendorInvoiceCancellationRequest,
  VendorInvoiceSatStatus,
  VendorTaxBlacklistStatus,
} from '../../types/modular-engine';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexTextarea,
  VortexCheckbox, useVortexI18n,
} from '../../components/vortex';
import {
  ShieldCheck,
  Key,
  XCircle,
} from 'lucide-react';

interface VendorInvoicingComplianceModalsProps {
  showValidateSatModal: boolean;
  setShowValidateSatModal: (open: boolean) => void;
  validateSatForm: ValidateVendorInvoiceSatRequest;
  setValidateSatForm: React.Dispatch<React.SetStateAction<ValidateVendorInvoiceSatRequest>>;
  handleValidateSat: (e: React.FormEvent) => Promise<void>;

  showApprovalModal: boolean;
  setShowApprovalModal: (open: boolean) => void;
  approvalForm: AuthorizeVendorInvoiceRequest;
  setApprovalForm: React.Dispatch<React.SetStateAction<AuthorizeVendorInvoiceRequest>>;
  handleAuthorizeInvoice: (e: React.FormEvent) => Promise<void>;

  showCancellationModal: boolean;
  setShowCancellationModal: (open: boolean) => void;
  cancellationForm: RecordVendorInvoiceCancellationRequest;
  setCancellationForm: React.Dispatch<React.SetStateAction<RecordVendorInvoiceCancellationRequest>>;
  handleRecordCancellation: (e: React.FormEvent) => Promise<void>;

  selectedInvoice: VendorTaxInvoiceDto | null;
  loading: boolean;
}

export const VendorInvoicingComplianceModals: React.FC<VendorInvoicingComplianceModalsProps> = ({
  showValidateSatModal,
  setShowValidateSatModal,
  validateSatForm,
  setValidateSatForm,
  handleValidateSat,
  showApprovalModal,
  setShowApprovalModal,
  approvalForm,
  setApprovalForm,
  handleAuthorizeInvoice,
  showCancellationModal,
  setShowCancellationModal,
  cancellationForm,
  setCancellationForm,
  handleRecordCancellation,
  selectedInvoice,
  loading,
}) => {
  const { t } = useVortexI18n();
  const { user } = useAuth();
  const sessionAuthorizer = formatSessionAuthorizer(user);

  React.useEffect(() => {
    if (sessionAuthorizer && approvalForm.authorizerUsername !== sessionAuthorizer) {
      setApprovalForm((prev) => ({ ...prev, authorizerUsername: sessionAuthorizer }));
    }
  }, [sessionAuthorizer, approvalForm.authorizerUsername]);

  return (
    <>
      {showValidateSatModal && selectedInvoice && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowValidateSatModal(false)}
          title={
            <div className="flex items-center gap-2">
              <ShieldCheck className="w-4 h-4 text-[var(--vtx-semanticOkText)]" />
              <span>Validación SAT & Lista 69-B</span>
            </div>
          }
          maxWidthClass="max-w-md"
        >
          <form onSubmit={handleValidateSat} className="space-y-4 text-xs">
            <div className="p-3 bg-[var(--vtx-bgCanvas)] rounded-xl border border-[var(--vtx-borderDefault)] space-y-1">
              <div className="font-mono text-[var(--vtx-textPrimary)] font-bold">{selectedInvoice.internalFolio}</div>
              <div className="text-[var(--vtx-textMuted)] text-[10px]">{selectedInvoice.vendorLegalName}</div>
              <div className="font-mono text-[10px] text-[var(--vtx-semanticCryoText)]">{selectedInvoice.fiscalUuid}</div>
            </div>

            <VortexSelect
              label="Estatus Webservice SAT"
              value={validateSatForm.satStatus}
              onChange={(val) => setValidateSatForm((prev) => ({ ...prev, satStatus: val as VendorInvoiceSatStatus }))}
              options={[
                { value: 'Vigente', label: 'Vigente (Aceptada)' },
                { value: 'Cancelado', label: 'Cancelado (No Deducible)' },
                { value: 'NoEncontrado', label: 'No Encontrado en SAT' },
              ]}
            />

            <VortexSelect
              label="Estatus Lista Negra EFOS Artículo 69-B"
              value={validateSatForm.blacklistStatus}
              onChange={(val) => setValidateSatForm((prev) => ({ ...prev, blacklistStatus: val as VendorTaxBlacklistStatus }))}
              options={[
                { value: 'Limpio', label: 'Limpio (No figura en lista)' },
                { value: 'Presunto', label: 'Presunto (Investigación SAT abierta)' },
                { value: 'Definitivo', label: 'Definitivo (EFOS confirmado - Bloquear)' },
                { value: 'Desvirtuado', label: 'Desvirtuado (Aclarado ante SAT)' },
                { value: 'SentenciaFavorable', label: 'Sentencia Favorable (Amparo ganado)' },
              ]}
            />

            <VortexTextarea
              label="Respuesta Webservice SAT"
              value={validateSatForm.validationMessage || ''}
              onChange={(val) => setValidateSatForm((prev) => ({ ...prev, validationMessage: val }))}
              rows={2}
            />

            <div className="flex justify-end gap-2 pt-2 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton variant="secondary" onClick={() => setShowValidateSatModal(false)}>
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton type="submit" variant="success" loading={loading} disabled={loading}>
                {loading ? 'Validando...' : 'Guardar Validación'}
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showApprovalModal && selectedInvoice && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowApprovalModal(false)}
          title={
            <div className="flex items-center gap-2">
              <Key className="w-4 h-4 text-[var(--vtx-semanticCryoText)]" />
              <span>Autorización con Folio de Control</span>
            </div>
          }
          maxWidthClass="max-w-md"
        >
          <form onSubmit={handleAuthorizeInvoice} className="space-y-4 text-xs">
            <div className="p-3 bg-[var(--vtx-bgCanvas)] rounded-xl border border-[var(--vtx-borderDefault)] space-y-1">
              <div className="font-mono text-[var(--vtx-textPrimary)] font-bold">{selectedInvoice.internalFolio}</div>
              <div className="text-[var(--vtx-textSecondary)] font-semibold">{selectedInvoice.vendorLegalName}</div>
              <div className="flex items-center justify-between pt-1">
                <span className="text-[var(--vtx-textMuted)]">Total a Pagar:</span>
                <strong className="text-[var(--vtx-semanticOkText)] font-mono text-sm">
                  ${selectedInvoice.totalAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
                </strong>
              </div>
            </div>

            <VortexInput
              label={t('Usuario Autorizador')}
              type="text"
              readOnly
              disabled
              value={sessionAuthorizer}
              required
            />

            <div className="p-2.5 bg-[var(--vtx-semanticCryoBg)] border border-[var(--vtx-semanticCryoBorder)] rounded-xl flex items-center gap-2">
              <VortexCheckbox
                checked={approvalForm.dualApprovalGranted}
                onChange={(checked) => setApprovalForm((prev) => ({ ...prev, dualApprovalGranted: checked }))}
                label="Aprobación dual otorgada para autorización mancomunada"
              />
            </div>

            <VortexTextarea
              label="Notas de Aprobación"
              value={approvalForm.notes || ''}
              onChange={(val) => setApprovalForm((prev) => ({ ...prev, notes: val }))}
              rows={2}
            />

            <div className="flex justify-end gap-2 pt-2 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton variant="secondary" onClick={() => setShowApprovalModal(false)}>
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton type="submit" variant="primary" loading={loading} disabled={loading}>
                {loading ? 'Sellando...' : 'Firmar y Autorizar'}
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showCancellationModal && selectedInvoice && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowCancellationModal(false)}
          title={
            <div className="flex items-center gap-2">
              <XCircle className="w-4 h-4 text-[var(--vtx-semanticCritText)]" />
              <span>Registrar Cancelación SAT CFDI</span>
            </div>
          }
          maxWidthClass="max-w-md"
        >
          <form onSubmit={handleRecordCancellation} className="space-y-4 text-xs">
            <div className="p-3 bg-[var(--vtx-bgCanvas)] rounded-xl border border-[var(--vtx-borderDefault)] space-y-1">
              <div className="font-mono text-[var(--vtx-textPrimary)] font-bold">{selectedInvoice.internalFolio}</div>
              <div className="text-[var(--vtx-textMuted)] text-[10px]">{selectedInvoice.vendorLegalName}</div>
            </div>

            <VortexSelect
              label={t('Motivo de Cancelación SAT')}
              value={cancellationForm.satCancellationReasonCode}
              onChange={(val) => setCancellationForm((prev) => ({ ...prev, satCancellationReasonCode: val }))}
              options={[
                { value: '01', label: '01 - Comprobante emitido con errores con relación' },
                { value: '02', label: '02 - Comprobante emitido con errores sin relación' },
                { value: '03', label: '03 - No se llevó a cabo la operación' },
                { value: '04', label: '04 - Operación nominativa relacionada en una factura global' },
              ]}
            />

            {cancellationForm.satCancellationReasonCode === '01' && (
              <VortexInput
                label="UUID Sustituto (Mandatorio para 01)"
                type="text"
                value={cancellationForm.replacementFiscalUuid || ''}
                onChange={(val) => setCancellationForm((prev) => ({ ...prev, replacementFiscalUuid: val }))}
                placeholder="XXXXXXXX-XXXX-XXXX-XXXX-XXXXXXXXXXXX"
                required
              />
            )}

            <VortexInput
              label="Usuario que Solicita"
              type="text"
              value={cancellationForm.requestedByUsername}
              onChange={(val) => setCancellationForm((prev) => ({ ...prev, requestedByUsername: val }))}
              required
            />

            <VortexTextarea
              label={t('Motivo / Justificación')}
              value={cancellationForm.cancellationNotes || ''}
              onChange={(val) => setCancellationForm((prev) => ({ ...prev, cancellationNotes: val }))}
              rows={2}
            />

            <div className="flex justify-end gap-2 pt-2 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton variant="secondary" onClick={() => setShowCancellationModal(false)}>
                
                {t('Cerrar')}
              </VortexButton>
              <VortexButton type="submit" variant="danger" loading={loading} disabled={loading}>
                {loading ? 'Cancelando...' : 'Confirmar Cancelación'}
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
};
