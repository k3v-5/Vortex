import React from 'react';
import { useAuth, formatSessionAuthorizer } from '../../contexts/AuthContext';
import {
  RestructuredDebtAgreement,
  PromissoryNoteInstallment,
  CreateRestructuredDebtAgreementPayload,
  RecordPromissoryNotePaymentPayload,
  SuspendAgreementPayload,
  AuthorizeDebtWriteOffPayload,
} from '../../types/modular-engine';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexTextarea, useVortexI18n,
} from '../../components/vortex';

interface LegalDebtCollectionSecondaryModalsProps {
  showAgreementModal: boolean;
  setShowAgreementModal: (open: boolean) => void;
  newAgreementForm: CreateRestructuredDebtAgreementPayload;
  setNewAgreementForm: React.Dispatch<React.SetStateAction<CreateRestructuredDebtAgreementPayload>>;
  handleCreateAgreement: (e: React.FormEvent) => Promise<void>;

  showSuspendModal: boolean;
  setShowSuspendModal: (open: boolean) => void;
  selectedAgreementForAction: RestructuredDebtAgreement | null;
  suspendForm: SuspendAgreementPayload;
  setSuspendForm: React.Dispatch<React.SetStateAction<SuspendAgreementPayload>>;
  handleSuspendAgreement: (e: React.FormEvent) => Promise<void>;

  showPaymentModal: boolean;
  setShowPaymentModal: (open: boolean) => void;
  selectedInstallmentForAction: PromissoryNoteInstallment | null;
  paymentForm: RecordPromissoryNotePaymentPayload;
  setPaymentForm: React.Dispatch<React.SetStateAction<RecordPromissoryNotePaymentPayload>>;
  handleRecordPayment: (e: React.FormEvent) => Promise<void>;

  showWriteOffModal: boolean;
  setShowWriteOffModal: (open: boolean) => void;
  writeOffForm: AuthorizeDebtWriteOffPayload;
  setWriteOffForm: React.Dispatch<React.SetStateAction<AuthorizeDebtWriteOffPayload>>;
  handleAuthorizeWriteOff: (e: React.FormEvent) => Promise<void>;
}

export const LegalDebtCollectionSecondaryModals: React.FC<LegalDebtCollectionSecondaryModalsProps> = ({
  showAgreementModal,
  setShowAgreementModal,
  newAgreementForm,
  setNewAgreementForm,
  handleCreateAgreement,
  showSuspendModal,
  setShowSuspendModal,
  selectedAgreementForAction,
  suspendForm,
  setSuspendForm,
  handleSuspendAgreement,
  showPaymentModal,
  setShowPaymentModal,
  selectedInstallmentForAction,
  paymentForm,
  setPaymentForm,
  handleRecordPayment,
  showWriteOffModal,
  setShowWriteOffModal,
  writeOffForm,
  setWriteOffForm,
  handleAuthorizeWriteOff,
}) => {
  const { t } = useVortexI18n();
  const { user } = useAuth();
  const sessionAuthorizer = formatSessionAuthorizer(user);

  React.useEffect(() => {
    if (sessionAuthorizer && writeOffForm.authorizedByUser !== sessionAuthorizer) {
      setWriteOffForm({ ...writeOffForm, authorizedByUser: sessionAuthorizer });
    }
  }, [sessionAuthorizer, writeOffForm.authorizedByUser]);

  return (
    <>
      {showAgreementModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowAgreementModal(false)}
          title={<><span>🤝</span> Pactar Convenio de Reestructuración de Deuda</>}
          maxWidthClass="max-w-lg"
        >
          <form onSubmit={handleCreateAgreement} className="space-y-4">
            <div className="grid grid-cols-2 gap-3 text-xs">
              <div className="col-span-2">
                <VortexInput
                  label="Razón Social del Deudor"
                  required
                  value={newAgreementForm.customerName}
                  onChange={(val) => setNewAgreementForm({ ...newAgreementForm, customerName: val })}
                />
              </div>

              <VortexSelect
                label="Tipo de Convenio"
                value={newAgreementForm.agreementType}
                onChange={(val) => setNewAgreementForm({ ...newAgreementForm, agreementType: val })}
                options={[
                  { value: 'Judicial', label: 'Judicial (Ratificado ante Juez)' },
                  { value: 'Extrajudicial', label: 'Extrajudicial (Notarial / Privado)' },
                ]}
              />

              <VortexInput
                label="Oficio / Folio Ratificación"
                value={newAgreementForm.courtAgreementFolio}
                onChange={(val) => setNewAgreementForm({ ...newAgreementForm, courtAgreementFolio: val })}
              />

              <VortexInput
                label="Deuda Original (MXN)"
                type="number"
                step="0.01"
                required
                value={newAgreementForm.originalTotalDebtMxn}
                onChange={(val) => setNewAgreementForm({ ...newAgreementForm, originalTotalDebtMxn: Number(val) })}
              />

              <VortexInput
                label="Quita / Descuento Autorizado (MXN)"
                type="number"
                step="0.01"
                required
                value={newAgreementForm.agreedDiscountQuitaMxn}
                onChange={(val) => setNewAgreementForm({ ...newAgreementForm, agreedDiscountQuitaMxn: Number(val) })}
              />

              <VortexInput
                label="Número de Cuotas"
                type="number"
                min="1"
                max="12"
                required
                value={newAgreementForm.installmentsCount}
                onChange={(val) => setNewAgreementForm({ ...newAgreementForm, installmentsCount: Number(val) })}
              />

              <VortexSelect
                label="Frecuencia de Pagos"
                value={newAgreementForm.paymentFrequency}
                onChange={(val) => setNewAgreementForm({ ...newAgreementForm, paymentFrequency: val })}
                options={[
                  { value: 'Monthly', label: 'Mensual' },
                  { value: 'Biweekly', label: 'Quincenal' },
                  { value: 'Weekly', label: 'Semanal' },
                ]}
              />
            </div>

            <div className="flex justify-end gap-2 pt-2 border-t border-[var(--vtx-borderStrong)]">
              <VortexButton
                type="button"
                variant="secondary"
                onClick={() => setShowAgreementModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                type="submit"
                variant="primary"
              >
                Pactar y Generar Pagarés
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showSuspendModal && selectedAgreementForAction && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowSuspendModal(false)}
          title={<><span>⚠️</span> Suspender Convenio — {selectedAgreementForAction.agreementFolio}</>}
          maxWidthClass="max-w-md"
        >
          <form onSubmit={handleSuspendAgreement} className="space-y-4">
            <div className="space-y-3 text-xs">
              <VortexTextarea
                label="Motivo de Suspensión / Incumplimiento"
                rows={3}
                required
                value={suspendForm.suspensionReason}
                onChange={(val) => setSuspendForm({ ...suspendForm, suspensionReason: val })}
              />
            </div>

            <div className="flex justify-end gap-2 pt-2 border-t border-[var(--vtx-borderStrong)]">
              <VortexButton
                type="button"
                variant="secondary"
                onClick={() => setShowSuspendModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                type="submit"
                variant="danger"
              >
                Confirmar Suspensión
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showPaymentModal && selectedInstallmentForAction && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowPaymentModal(false)}
          title={<><span>💵</span> Amortizar Pagaré {selectedInstallmentForAction.promissoryNoteFolio}</>}
          maxWidthClass="max-w-md"
        >
          <form onSubmit={handleRecordPayment} className="space-y-4">
            <div className="space-y-3 text-xs">
              <VortexInput
                label="Monto a Depositar (MXN)"
                type="number"
                step="0.01"
                required
                value={paymentForm.paidAmountMxn}
                onChange={(val) => setPaymentForm({ ...paymentForm, paidAmountMxn: Number(val) })}
              />

              <VortexInput
                label="Referencia SPEI / Banco"
                required
                value={paymentForm.bankDepositReference}
                onChange={(val) => setPaymentForm({ ...paymentForm, bankDepositReference: val })}
              />
            </div>

            <div className="flex justify-end gap-2 pt-2 border-t border-[var(--vtx-borderStrong)]">
              <VortexButton
                type="button"
                variant="secondary"
                onClick={() => setShowPaymentModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                type="submit"
                variant="success"
              >
                Registrar Abono
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showWriteOffModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowWriteOffModal(false)}
          title={<><span>📉</span> Autorizar Quebranto Fiscal de Cartera Incobrable</>}
          maxWidthClass="max-w-lg"
        >
          <form onSubmit={handleAuthorizeWriteOff} className="space-y-4">
            <div className="grid grid-cols-2 gap-3 text-xs">
              <div className="col-span-2">
                <VortexInput
                  label="Cliente Deudor"
                  required
                  value={writeOffForm.customerName}
                  onChange={(val) => setWriteOffForm({ ...writeOffForm, customerName: val })}
                />
              </div>

              <VortexInput
                label="Factura Folio"
                required
                value={writeOffForm.invoiceFolio}
                onChange={(val) => setWriteOffForm({ ...writeOffForm, invoiceFolio: val })}
              />

              <VortexInput
                label="Monto Incobrable a Castigar (MXN)"
                type="number"
                step="0.01"
                required
                value={writeOffForm.outstandingAmountMxn}
                onChange={(val) => setWriteOffForm({ ...writeOffForm, outstandingAmountMxn: Number(val) })}
              />

              <div className="col-span-2">
                <VortexTextarea
                  label="Motivo / Fundamento LISR (Art. 27 Fracc. XV)"
                  rows={2}
                  required
                  value={writeOffForm.uncollectibleReason}
                  onChange={(val) => setWriteOffForm({ ...writeOffForm, uncollectibleReason: val })}
                />
              </div>

              <VortexInput
                label="Póliza Contable de Quebranto"
                required
                value={writeOffForm.accountingJournalEntryFolio}
                onChange={(val) => setWriteOffForm({ ...writeOffForm, accountingJournalEntryFolio: val })}
              />

              <VortexInput
                label="Auditor / Funcionario Autorizador"
                required
                readOnly
                disabled
                value={sessionAuthorizer}
              />
            </div>

            <div className="flex justify-end gap-2 pt-2 border-t border-[var(--vtx-borderStrong)]">
              <VortexButton
                type="button"
                variant="secondary"
                onClick={() => setShowWriteOffModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                type="submit"
                variant="danger"
              >
                Autorizar Castigo
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
};
