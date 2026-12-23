import React from 'react';
import { useAuth, formatSessionAuthorizer } from '../../contexts/AuthContext';
import {
  VortexModal,
  VortexInput,
  VortexTextarea,
  VortexCheckbox,
  VortexSelect,
  VortexButton,
 useVortexI18n, } from '../../components/vortex';
import {
  DriverSettlementBankCode,
  GenerateBankBatchDto,
} from '../../types/modular-engine';

interface DriverSettlementPayrollWorkflowModalsProps {
  showAuthorizeModal: boolean;
  setShowAuthorizeModal: (v: boolean) => void;
  onAuthorize: () => void;
  authForm: {
    authorizedByUser: string;
    isSecondLevelApproval: boolean;
    notes: string;
  };
  setAuthForm: React.Dispatch<React.SetStateAction<{
    authorizedByUser: string;
    isSecondLevelApproval: boolean;
    notes: string;
  }>>;

  showRevokeModal: boolean;
  setShowRevokeModal: (v: boolean) => void;
  onRevoke: () => void;
  revokeForm: {
    revokedByUser: string;
    revocationReason: string;
  };
  setRevokeForm: React.Dispatch<React.SetStateAction<{
    revokedByUser: string;
    revocationReason: string;
  }>>;

  showCancelModal: boolean;
  setShowCancelModal: (v: boolean) => void;
  onCancel: () => void;
  cancelForm: {
    user: string;
    cancellationReason: string;
  };
  setCancelForm: React.Dispatch<React.SetStateAction<{
    user: string;
    cancellationReason: string;
  }>>;

  showBankBatchModal: boolean;
  setShowBankBatchModal: (v: boolean) => void;
  onGenerateBankBatch: (e: React.FormEvent) => void;
  bankBatchForm: GenerateBankBatchDto;
  setBankBatchForm: React.Dispatch<React.SetStateAction<GenerateBankBatchDto>>;

  loading: boolean;
}

export const DriverSettlementPayrollWorkflowModals: React.FC<DriverSettlementPayrollWorkflowModalsProps> = ({
  showAuthorizeModal,
  setShowAuthorizeModal,
  onAuthorize,
  authForm,
  setAuthForm,
  showRevokeModal,
  setShowRevokeModal,
  onRevoke,
  revokeForm,
  setRevokeForm,
  showCancelModal,
  setShowCancelModal,
  onCancel,
  cancelForm,
  setCancelForm,
  showBankBatchModal,
  setShowBankBatchModal,
  onGenerateBankBatch,
  bankBatchForm,
  setBankBatchForm,
  loading,
}) => {
  const { t } = useVortexI18n();
  const { user } = useAuth();
  const sessionAuthorizer = formatSessionAuthorizer(user);

  React.useEffect(() => {
    if (sessionAuthorizer && authForm.authorizedByUser !== sessionAuthorizer) {
      setAuthForm({ ...authForm, authorizedByUser: sessionAuthorizer });
    }
  }, [sessionAuthorizer, authForm.authorizedByUser]);

  return (
    <>
      {showAuthorizeModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowAuthorizeModal(false)}
          title={t('Autorizar Liquidación')}
          maxWidthClass="max-w-md"
        >
          <p className="text-xs text-[var(--vtx-textMuted)] mb-4">
            Validar el cumplimiento de políticas de POD y aprobación de montos para dispersión.
          </p>
          <div className="space-y-3 text-xs">
            <VortexInput
              label={t('Usuario Autorizador')}
              readOnly
              disabled
              value={sessionAuthorizer}
            />
            <VortexCheckbox
              label="Es aprobación de 2do nivel (Dirección / Tesorería)"
              checked={authForm.isSecondLevelApproval}
              onChange={(checked) => setAuthForm({ ...authForm, isSecondLevelApproval: checked })}
            />
            <VortexTextarea
              label={t('Notas de Autorización')}
              value={authForm.notes}
              onChange={(val) => setAuthForm({ ...authForm, notes: val })}
              rows={2}
            />
          </div>
          <div className="flex justify-end gap-2 pt-4 border-t border-[var(--vtx-borderDefault)] mt-4">
            <VortexButton
              variant="secondary"
              onClick={() => setShowAuthorizeModal(false)}
            >
              
              {t('Volver')}
            </VortexButton>
            <VortexButton
              variant="success"
              onClick={onAuthorize}
              loading={loading} disabled={loading}
            >
              
              {t('Confirmar Autorización')}
            </VortexButton>
          </div>
        </VortexModal>
      )}

      {showRevokeModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowRevokeModal(false)}
          title={t('Devolver Liquidación a Revisión')}
          maxWidthClass="max-w-md"
        >
          <p className="text-xs text-[var(--vtx-textMuted)] mb-4">
            Regresa el estatus a 'InReview' para corregir o agregar comprobantes.
          </p>
          <div className="space-y-3 text-xs">
            <VortexInput
              label="Usuario que Revoca"
              value={revokeForm.revokedByUser}
              onChange={(val) => setRevokeForm({ ...revokeForm, revokedByUser: val })}
            />
            <VortexTextarea
              label="Motivo de Devolución *"
              required
              value={revokeForm.revocationReason}
              onChange={(val) => setRevokeForm({ ...revokeForm, revocationReason: val })}
              rows={3}
            />
          </div>
          <div className="flex justify-end gap-2 pt-4 border-t border-[var(--vtx-borderDefault)] mt-4">
            <VortexButton
              variant="secondary"
              onClick={() => setShowRevokeModal(false)}
            >
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton
              variant="cryo"
              onClick={onRevoke}
              loading={loading} disabled={loading}
            >
              Confirmar Devolución
            </VortexButton>
          </div>
        </VortexModal>
      )}

      {showCancelModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowCancelModal(false)}
          title={t('Cancelar Liquidación')}
          maxWidthClass="max-w-md"
        >
          <p className="text-xs text-[var(--vtx-textMuted)] mb-4">
            Esta acción marcará la liquidación como cancelada.
          </p>
          <div className="space-y-3 text-xs">
            <VortexInput
              label={t('Usuario')}
              value={cancelForm.user}
              onChange={(val) => setCancelForm({ ...cancelForm, user: val })}
            />
            <VortexTextarea
              label="Motivo de Cancelación *"
              required
              value={cancelForm.cancellationReason}
              onChange={(val) => setCancelForm({ ...cancelForm, cancellationReason: val })}
              rows={3}
            />
          </div>
          <div className="flex justify-end gap-2 pt-4 border-t border-[var(--vtx-borderDefault)] mt-4">
            <VortexButton
              variant="secondary"
              onClick={() => setShowCancelModal(false)}
            >
              
              {t('Volver')}
            </VortexButton>
            <VortexButton
              variant="danger"
              onClick={onCancel}
              disabled={loading}
            >
              
              {t('Confirmar Cancelación')}
            </VortexButton>
          </div>
        </VortexModal>
      )}

      {showBankBatchModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowBankBatchModal(false)}
          title={t('Generar Layout Bancario SPEI')}
          maxWidthClass="max-w-md"
        >
          <p className="text-xs text-[var(--vtx-textMuted)] mb-4">
            Agrupa todas las liquidaciones autorizadas para dispersión masiva electrónica.
          </p>
          <form onSubmit={onGenerateBankBatch} className="space-y-3 text-xs">
            <VortexSelect
              label="Banco Emisor"
              value={bankBatchForm.bankCode}
              onChange={(val) => setBankBatchForm({ ...bankBatchForm, bankCode: val as DriverSettlementBankCode })}
              options={[
                { value: 'BBVA', label: 'BBVA Bancomer' },
                { value: 'Banorte', label: 'Banorte' },
                { value: 'Santander', label: 'Santander' },
                { value: 'Citibanamex', label: 'Citibanamex' },
                { value: 'HSBC', label: 'HSBC' },
                { value: 'Scotiabank', label: 'Scotiabank' }
              ]}
            />
            <VortexInput
              label="Cuenta Concentradora Emisora (CLABE) *"
              className="font-mono"
              value={bankBatchForm.sourceAccount}
              onChange={(val) => setBankBatchForm({ ...bankBatchForm, sourceAccount: val })}
              required
            />
            <VortexInput
              label="Usuario Dispersor *"
              value={bankBatchForm.dispersedByUser}
              onChange={(val) => setBankBatchForm({ ...bankBatchForm, dispersedByUser: val })}
              required
            />
            <div className="bg-[var(--vtx-semanticCritBg)] p-3 rounded-lg border border-[var(--vtx-semanticCritBorder)] text-[var(--vtx-semanticCritText)] text-[11px]">
              Se incluirán automáticamente todas las liquidaciones con estado 'Authorized' del tenant seleccionado.
            </div>
            <div className="flex justify-end gap-2 pt-4 border-t border-[var(--vtx-borderDefault)] mt-4">
              <VortexButton
                variant="secondary"
                onClick={() => setShowBankBatchModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                type="submit"
                loading={loading} disabled={loading}
              >
                Generar Lote & Layout
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
};
