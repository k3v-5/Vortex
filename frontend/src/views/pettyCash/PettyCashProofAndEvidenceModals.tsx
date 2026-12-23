import React from 'react';
import { Paperclip, Upload } from 'lucide-react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexTextarea,
 useVortexI18n, } from '../../components/vortex';
import { formatCurrency } from './pettyCashColumns';
import { usePettyCashState } from './usePettyCashState';
import { usePettyCashOperations } from './usePettyCashOperations';
import { computeVatAmount } from '../../utils/fiscalTaxRates';

type PettyCashState = ReturnType<typeof usePettyCashState>;
type PettyCashOperations = ReturnType<typeof usePettyCashOperations>;

interface PettyCashProofAndEvidenceModalsProps {
  state: PettyCashState;
  operations: PettyCashOperations;
}

export const PettyCashProofAndEvidenceModals: React.FC<PettyCashProofAndEvidenceModalsProps> = ({ state, operations }) => {
  const { t } = useVortexI18n();
  return (
    <>
      {state.showVerifyProofModal && state.verifyingTx && (
        <VortexModal
          isOpen={true}
          onClose={() => state.setShowVerifyProofModal(false)}
          title={<>Comprobación Fiscal CFDI 4.0</>}
          subtitle={<>Comprobación de vale provisional con factura electrónica SAT</>}
          maxWidthClass="max-w-xl"
        >
          <form onSubmit={operations.handleVerifyExpenseProof} className="space-y-3 text-xs">
            <VortexInput
              label="UUID SAT (Folio Fiscal 36 caracteres)*"
              required
              placeholder="XXXXXXXX-XXXX-XXXX-XXXX-XXXXXXXXXXXX"
              value={state.verifyForm.cfdiUuid}
              onChange={(val) => state.setVerifyForm({ ...state.verifyForm, cfdiUuid: val.toUpperCase() })}
            />

            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label="RFC Proveedor Emisor*"
                required
                placeholder="AAA010101AAA"
                value={state.verifyForm.supplierRfc}
                onChange={(val) => state.setVerifyForm({ ...state.verifyForm, supplierRfc: val.toUpperCase() })}
              />
              <VortexInput
                label="Razón Social Emisor*"
                required
                placeholder="Proveedor S.A. de C.V."
                value={state.verifyForm.supplierName}
                onChange={(val) => state.setVerifyForm({ ...state.verifyForm, supplierName: val })}
              />
            </div>

            <div className="grid grid-cols-3 gap-2">
              <VortexInput
                label="Subtotal Facturado*"
                type="number"
                step="0.01"
                min="0"
                required
                value={state.verifyForm.subtotal}
                onChange={(val) => {
                  const sub = parseFloat(val) || 0;
                  const vat = computeVatAmount(sub);
                  const tot = parseFloat((sub + vat).toFixed(2));
                  state.setVerifyForm({ ...state.verifyForm, subtotal: sub, vatAmount: vat, totalAmount: tot });
                }}
              />
              <VortexInput
                label="IVA Trasladado*"
                type="number"
                step="0.01"
                min="0"
                required
                value={state.verifyForm.vatAmount}
                onChange={(val) => {
                  const vat = parseFloat(val) || 0;
                  const tot = parseFloat((state.verifyForm.subtotal + vat).toFixed(2));
                  state.setVerifyForm({ ...state.verifyForm, vatAmount: vat, totalAmount: tot });
                }}
              />
              <VortexInput
                label="Total Factura*"
                type="number"
                step="0.01"
                min="0.01"
                required
                value={state.verifyForm.totalAmount}
                onChange={(val) => state.setVerifyForm({ ...state.verifyForm, totalAmount: parseFloat(val) || 0 })}
              />
            </div>

            <div className="grid grid-cols-2 gap-3 p-3 bg-[var(--vtx-bgElevated)] rounded-xl border border-[var(--vtx-borderDefault)]">
              <div>
                <VortexInput
                  label="Efectivo Devuelto a Caja"
                  type="number"
                  step="0.01"
                  min="0"
                  value={state.verifyForm.returnedCashAmount}
                  onChange={(val) => state.setVerifyForm({ ...state.verifyForm, returnedCashAmount: parseFloat(val) || 0 })}
                />
                <span className="text-[10px] text-[var(--vtx-textMuted)]">Si el importe del vale fue mayor al comprobante</span>
              </div>
              <div>
                <VortexInput
                  label="Efectivo Adicional Entregado"
                  type="number"
                  step="0.01"
                  min="0"
                  value={state.verifyForm.additionalCashGivenAmount}
                  onChange={(val) => state.setVerifyForm({ ...state.verifyForm, additionalCashGivenAmount: parseFloat(val) || 0 })}
                />
                <span className="text-[10px] text-[var(--vtx-textMuted)]">Si el comprobante superó el anticipo inicial</span>
              </div>
            </div>

            <VortexInput
              label="Auditor / Verificador Fiscal*"
              required
              value={state.verifyForm.verifiedBy}
              onChange={(val) => state.setVerifyForm({ ...state.verifyForm, verifiedBy: val })}
            />

            <VortexTextarea
              label={t('Observaciones')}
              rows={2}
              value={state.verifyForm.notes || ''}
              onChange={(val) => state.setVerifyForm({ ...state.verifyForm, notes: val })}
            />

            <div className="flex justify-end gap-2 pt-3 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton
                type="button"
                variant="secondary"
                onClick={() => state.setShowVerifyProofModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                type="submit"
                variant="primary"
              >
                Registrar Comprobación SAT
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {state.showReviewModal && state.reviewingTx && (
        <VortexModal
          isOpen={true}
          onClose={() => state.setShowReviewModal(false)}
          title={<>{t('Dictamen de Contraloría')}</>}
          subtitle={<>Auditoría y resolución de gasto de caja chica ({formatCurrency(state.reviewingTx.totalAmount)})</>}
          maxWidthClass="max-w-md"
        >
          <form onSubmit={operations.handleReviewComprobacion} className="space-y-3 text-xs">
            <VortexSelect
              label="Resolución / Decisión*"
              value={state.reviewForm.decision}
              onChange={(val) => state.setReviewForm({ ...state.reviewForm, decision: val as 'ACEPTAR' | 'RECHAZAR' })}
              options={[
                { value: 'ACEPTAR', label: 'ACEPTAR COMPROBACIÓN' },
                { value: 'RECHAZAR', label: 'RECHAZAR / SOLICITAR ACLARACIÓN' }
              ]}
            />

            {state.reviewForm.decision === 'RECHAZAR' && (
              <VortexInput
                label="Motivo de Rechazo*"
                required
                placeholder={t('CFDI no corresponde al concepto autorizado...')}
                value={state.reviewForm.rejectionReason || ''}
                onChange={(val) => state.setReviewForm({ ...state.reviewForm, rejectionReason: val })}
              />
            )}

            <VortexInput
              label="Contralor Revisor*"
              required
              value={state.reviewForm.reviewer}
              onChange={(val) => state.setReviewForm({ ...state.reviewForm, reviewer: val })}
            />

            <VortexTextarea
              label="Notas del Dictamen"
              rows={2}
              value={state.reviewForm.notes || ''}
              onChange={(val) => state.setReviewForm({ ...state.reviewForm, notes: val })}
            />

            <div className="flex justify-end gap-2 pt-3 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton
                type="button"
                variant="secondary"
                onClick={() => state.setShowReviewModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                type="submit"
                variant={state.reviewForm.decision === 'ACEPTAR' ? 'primary' : 'danger'}
              >
                Emitir Dictamen
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {state.showEvidencesModal && state.evidenceTxId && (
        <VortexModal
          isOpen={true}
          onClose={() => state.setShowEvidencesModal(false)}
          title={<>Expediente Digital de Evidencias</>}
          subtitle={<>Tickets, comprobantes fiscales PDF/XML y fotos de respaldo</>}
          maxWidthClass="max-w-xl"
        >
          <div className="space-y-4 text-xs">
            <div className="space-y-2">
              <h4 className="font-semibold text-[var(--vtx-textSecondary)] uppercase tracking-wider text-[11px]">
                Archivos Adjuntos ({state.evidencesList.length})
              </h4>
              {state.evidencesList.map((ev) => (
                <div key={ev.id} className="p-3 bg-[var(--vtx-bgElevated)] rounded-xl border border-[var(--vtx-borderDefault)] flex justify-between items-center">
                  <div className="flex items-center gap-2">
                    <Paperclip className="w-4 h-4 text-[var(--vtx-textMuted)]" />
                    <div>
                      <div className="font-semibold text-[var(--vtx-textPrimary)]">{ev.fileName}</div>
                      <div className="text-[10px] text-[var(--vtx-textMuted)]">
                        {ev.fileType} • {(ev.fileSizeBytes / 1024).toFixed(1)} KB • {new Date(ev.createdAtUtc).toLocaleDateString('es-MX')}
                      </div>
                    </div>
                  </div>
                  <span className="text-[10px] font-semibold px-2 py-0.5 rounded bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)]">
                    {ev.status}
                  </span>
                </div>
              ))}
              {state.evidencesList.length === 0 && (
                <div className="p-4 bg-[var(--vtx-bgElevated)] rounded-xl text-center text-[var(--vtx-textMuted)] italic">
                  No hay evidencias adjuntas para este comprobante.
                </div>
              )}
            </div>

            <form onSubmit={operations.handleUploadEvidence} className="p-4 bg-[var(--vtx-bgElevated)] rounded-xl border border-[var(--vtx-borderDefault)] space-y-3">
              <h4 className="font-bold text-[var(--vtx-textPrimary)] text-xs">Adjuntar Nueva Evidencia</h4>
              <VortexInput
                label="Nombre del Archivo*"
                required
                placeholder="comprobante_gasolina_104.pdf"
                value={state.uploadEvidenceForm.fileName}
                onChange={(val) => state.setUploadEvidenceForm({ ...state.uploadEvidenceForm, fileName: val })}
              />
              <div className="grid grid-cols-2 gap-2">
                <VortexSelect
                  label="Tipo de Archivo*"
                  value={state.uploadEvidenceForm.fileType}
                  onChange={(val) => state.setUploadEvidenceForm({ ...state.uploadEvidenceForm, fileType: val })}
                  options={[
                    { value: 'PDF', label: 'PDF (Factura)' },
                    { value: 'XML', label: 'XML (CFDI SAT)' },
                    { value: 'IMAGEN', label: 'Foto / Ticket Escaneado' },
                    { value: 'OTRO', label: 'Otro Documento' }
                  ]}
                />
                <VortexInput
                  label="Folio Documental"
                  placeholder="TKT-8849"
                  value={state.uploadEvidenceForm.documentFolio || ''}
                  onChange={(val) => state.setUploadEvidenceForm({ ...state.uploadEvidenceForm, documentFolio: val })}
                />
              </div>
              <VortexInput
                label="Ruta en Servidor / Storage Key*"
                required
                placeholder="/evidencias/cajachica/2026/04/doc-994.pdf"
                value={state.uploadEvidenceForm.filePath}
                onChange={(val) => state.setUploadEvidenceForm({ ...state.uploadEvidenceForm, filePath: val })}
              />
              <VortexInput
                label="Comentarios del Custodio"
                placeholder="Ticket sellado por la caseta"
                value={state.uploadEvidenceForm.userComments || ''}
                onChange={(val) => state.setUploadEvidenceForm({ ...state.uploadEvidenceForm, userComments: val })}
              />
              <div className="flex justify-end pt-2">
                <VortexButton
                  type="submit"
                  variant="primary"
                  icon={Upload}
                >
                  Adjuntar Evidencia
                </VortexButton>
              </div>
            </form>

            <div className="flex justify-end pt-2 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton
                type="button"
                variant="secondary"
                onClick={() => state.setShowEvidencesModal(false)}
              >
                
                {t('Cerrar')}
              </VortexButton>
            </div>
          </div>
        </VortexModal>
      )}
    </>
  );
};
