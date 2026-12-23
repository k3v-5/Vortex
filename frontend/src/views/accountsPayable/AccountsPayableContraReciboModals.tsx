import React from 'react';
import { useAuth, formatSessionAuthorizer } from '../../contexts/AuthContext';
import { Send, CheckCircle2 } from 'lucide-react';
import {
  useVortexTheme,
  useVortexI18n,
  VortexModal,
  VortexButton,
  VortexInput,
  VortexCheckbox,
} from '../../components/vortex';
import { VendorInvoiceItem } from '../../types/modular-engine';
import { AccountsPayableState } from './useAccountsPayableState';
import { AccountsPayableOperations } from './useAccountsPayableOperations';

export interface AccountsPayableContraReciboModalsProps {
  state: AccountsPayableState;
  operations: AccountsPayableOperations;
}

export const AccountsPayableContraReciboModals: React.FC<AccountsPayableContraReciboModalsProps> = ({
  state,
  operations,
}) => {
  const { tokens } = useVortexTheme();
  const { t } = useVortexI18n();

  const {
    showContraReciboModal,
    setShowContraReciboModal,
    showAuthorizeModal,
    setShowAuthorizeModal,
    selectedContraReciboForAuth,
    setSelectedContraReciboForAuth,
    newContraRecibo,
    setNewContraRecibo,
    authContraReciboForm,
    setAuthContraReciboForm,
    availableInvoicesForCR,
    loading,
  } = state;

  const { user } = useAuth();
  const sessionAuthorizer = formatSessionAuthorizer(user);

  React.useEffect(() => {
    if (sessionAuthorizer && authContraReciboForm.authorizedBy !== sessionAuthorizer) {
      setAuthContraReciboForm({ ...authContraReciboForm, authorizedBy: sessionAuthorizer });
    }
  }, [sessionAuthorizer, authContraReciboForm.authorizedBy]);

  return (
    <>
      {showContraReciboModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowContraReciboModal(false)}
          title={t('accountsPayable.modal.crTitle', 'Emisión de Contra-Recibo a Proveedor')}
          subtitle={t('accountsPayable.modal.crSubtitle', 'Recepción formal de facturas y programación de fecha compromiso de pago')}
          maxWidthClass="max-w-md"
          footer={
            <div className="flex justify-end gap-2">
              <VortexButton
                variant="secondary"
                size="sm"
                onClick={() => setShowContraReciboModal(false)}
              >
                {t('common.cancel', 'Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                size="sm"
                icon={Send}
                onClick={operations.handleCreateContraRecibo}
                loading={loading} disabled={loading}
              >
                {t('accountsPayable.issueCrBtn', 'Emitir Contra-Recibo')}
              </VortexButton>
            </div>
          }
        >
          <form onSubmit={operations.handleCreateContraRecibo} className="space-y-4 text-xs">
            <div>
              <label className="block font-semibold mb-1" style={{ color: tokens.textPrimary }}>
                {t('accountsPayable.vendorLegalName', 'Razón Social del Proveedor')}
              </label>
              <VortexInput
                required
                value={newContraRecibo.vendorLegalName}
                onChange={(val) => setNewContraRecibo({ ...newContraRecibo, vendorLegalName: val })}
                placeholder={t('Razón Social del Proveedor')}
              />
            </div>

            <div>
              <label className="block font-semibold mb-1" style={{ color: tokens.textPrimary }}>
                {t('accountsPayable.receivedBy', 'Recibido y Auditado Por')}
              </label>
              <VortexInput
                required
                value={newContraRecibo.receivedBy}
                onChange={(val) => setNewContraRecibo({ ...newContraRecibo, receivedBy: val })}
                placeholder="Nombre del Auditor / Receptor"
              />
            </div>

            <div>
              <label className="block font-semibold mb-2" style={{ color: tokens.textPrimary }}>
                {t('accountsPayable.selectInvoices', 'Seleccionar Facturas Validadas para Contra-Recibo:')}
              </label>
              <div
                className="max-h-48 overflow-y-auto space-y-2 p-2 rounded-[6px] border"
                style={{
                  backgroundColor: tokens.bgElevated,
                  borderColor: tokens.borderDefault,
                }}
              >
                {availableInvoicesForCR.length === 0 ? (
                  <div className="text-center py-4" style={{ color: tokens.textSecondary }}>
                    {t('accountsPayable.noInvoicesForCr', 'No hay facturas validadas pendientes de contra-recibo.')}
                  </div>
                ) : (
                  availableInvoicesForCR.map((inv: VendorInvoiceItem) => {
                    const isSelected = newContraRecibo.invoiceIds.includes(inv.id);
                    return (
                      <div
                        key={inv.id}
                        className="flex items-center justify-between p-2 rounded-[4px] border transition"
                        style={{
                          backgroundColor: isSelected ? tokens.bgElevated : tokens.bgSurface,
                          borderColor: isSelected ? tokens.accentPrimary : tokens.borderDefault,
                        }}
                      >
                        <div className="flex items-center gap-2">
                          <VortexCheckbox
                            checked={isSelected}
                            onChange={(checked) => {
                              const ids = checked
                                ? [...newContraRecibo.invoiceIds, inv.id]
                                : newContraRecibo.invoiceIds.filter((id) => id !== inv.id);
                              setNewContraRecibo({ ...newContraRecibo, invoiceIds: ids });
                            }}
                            label={
                              <div>
                                <strong style={{ color: tokens.textPrimary }}>{inv.invoiceNumber}</strong> - {inv.vendorLegalName}
                                <div className="text-[10px] font-mono" style={{ color: tokens.textSecondary }}>{inv.uuid}</div>
                              </div>
                            }
                          />
                        </div>
                        <span className="font-mono font-bold" style={{ color: tokens.semanticOkText }}>
                          ${inv.totalAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
                        </span>
                      </div>
                    );
                  })
                )}
              </div>
            </div>
          </form>
        </VortexModal>
      )}

      {showAuthorizeModal && selectedContraReciboForAuth && (
        <VortexModal
          isOpen={true}
          onClose={() => {
            setShowAuthorizeModal(false);
            setSelectedContraReciboForAuth(null);
          }}
          title={t('accountsPayable.modal.authTitle', 'Autorización de Pago de Contra-Recibo')}
          subtitle={`Folio: ${selectedContraReciboForAuth.folio}`}
          maxWidthClass="max-w-sm"
          footer={
            <div className="flex justify-end gap-2">
              <VortexButton
                variant="secondary"
                size="sm"
                onClick={() => {
                  setShowAuthorizeModal(false);
                  setSelectedContraReciboForAuth(null);
                }}
              >
                {t('common.cancel', 'Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                size="sm"
                icon={CheckCircle2}
                onClick={operations.handleAuthorizeContraRecibo}
                loading={loading} disabled={loading}
              >
                {t('accountsPayable.authorizePayment', 'Autorizar Pago')}
              </VortexButton>
            </div>
          }
        >
          <form onSubmit={operations.handleAuthorizeContraRecibo} className="space-y-4 text-xs">
            <div
              className="p-3 rounded-[6px] border space-y-1"
              style={{
                backgroundColor: tokens.bgElevated,
                borderColor: tokens.borderDefault,
              }}
            >
              <div>
                <strong style={{ color: tokens.textSecondary }}>{t('accountsPayable.vendor', 'Proveedor:')}</strong>{' '}
                <span style={{ color: tokens.textPrimary }}>{selectedContraReciboForAuth.vendorLegalName}</span>
              </div>
              <div style={{ color: tokens.semanticOkText }}>
                <strong>{t('accountsPayable.totalDisbursement', 'Monto Total a Dispersar:')}</strong>{' '}
                ${selectedContraReciboForAuth.totalAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })} MXN
              </div>
            </div>

            <div>
              <label className="block font-semibold mb-1" style={{ color: tokens.textPrimary }}>
                {t('accountsPayable.authorizedBy', 'Autorizado Por')}
              </label>
              <VortexInput
                required
                readOnly
                disabled
                value={sessionAuthorizer}
              />
            </div>

            <div>
              <label className="block font-semibold mb-1" style={{ color: tokens.textPrimary }}>
                {t('accountsPayable.treasuryRef', 'Referencia de Tesorería')}
              </label>
              <VortexInput
                required
                value={authContraReciboForm.paymentReference}
                onChange={(val) => setAuthContraReciboForm({ ...authContraReciboForm, paymentReference: val })}
                placeholder="REF-TESORERIA-001"
              />
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
};
