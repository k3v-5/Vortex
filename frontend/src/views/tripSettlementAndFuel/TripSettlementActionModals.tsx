import React from 'react';
import { CheckCircle2, CreditCard } from 'lucide-react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexTextarea,
 useVortexI18n, } from '../../components/vortex';
import { AuthorizeSettlementPayload } from '../../types/modular-engine';

interface TripSettlementActionModalsProps {
  tokens: {
    borderDefault: string;
  };
  loading: boolean;
  showAuthorizeModal: boolean;
  onCloseAuthorize: () => void;
  authPayload: AuthorizeSettlementPayload;
  setAuthPayload: (val: AuthorizeSettlementPayload) => void;
  onSubmitAuthorize: (e: React.FormEvent) => void;
  showPayModal: boolean;
  onClosePay: () => void;
  payBankRef: string;
  setPayBankRef: (val: string) => void;
  onSubmitPay: (e: React.FormEvent) => void;
}

export const TripSettlementActionModals: React.FC<TripSettlementActionModalsProps> = ({
  tokens,
  loading,
  showAuthorizeModal,
  onCloseAuthorize,
  authPayload,
  setAuthPayload,
  onSubmitAuthorize,
  showPayModal,
  onClosePay,
  payBankRef,
  setPayBankRef,
  onSubmitPay,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      {/* Authorize Modal */}
      {showAuthorizeModal && (
        <VortexModal
          isOpen={true}
          onClose={onCloseAuthorize}
          title={t('Autorizar Liquidación para Pago')}
          subtitle={t('Confirmar autorización formal para dispersión bancaria.')}
          maxWidthClass="max-w-md"
        >
          <form onSubmit={onSubmitAuthorize} className="space-y-4 text-xs">
            <VortexInput
              label="Referencia de Autorización / Folio"
              type="text"
              value={authPayload.bankDepositReference || ''}
              onChange={(val) => setAuthPayload({ ...authPayload, bankDepositReference: val })}
              placeholder="ej. AUT-DISP-001"
            />

            <VortexTextarea
              label="Notas del Supervisor / Auditor"
              rows={3}
              value={authPayload.comments || ''}
              onChange={(val) => setAuthPayload({ ...authPayload, comments: val })}
            />

            <div
              style={{ borderColor: tokens.borderDefault }}
              className="pt-3 border-t flex justify-end gap-2"
            >
              <VortexButton
                type="button"
                variant="ghost"
                size="sm"
                onClick={onCloseAuthorize}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                type="submit"
                variant="primary"
                size="sm"
                loading={loading} disabled={loading}
                icon={CheckCircle2}
              >
                
                {t('Confirmar Autorización')}
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {/* Disburse Modal */}
      {showPayModal && (
        <VortexModal
          isOpen={true}
          onClose={onClosePay}
          title={t('Dispersar Pago de Liquidación')}
          subtitle="Registrar clave de rastreo SPEI o folio bancario de dispersión."
          maxWidthClass="max-w-md"
        >
          <form onSubmit={onSubmitPay} className="space-y-4 text-xs">
            <VortexInput
              label="Clave de Rastreo SPEI / Referencia Bancaria"
              type="text"
              required
              value={payBankRef}
              onChange={(val) => setPayBankRef(val)}
              placeholder="ej. SPEI-BBVA-998822"
            />

            <div
              style={{ borderColor: tokens.borderDefault }}
              className="pt-3 border-t flex justify-end gap-2"
            >
              <VortexButton
                type="button"
                variant="ghost"
                size="sm"
                onClick={onClosePay}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                type="submit"
                variant="cryo"
                size="sm"
                disabled={loading}
                icon={CreditCard}
              >
                Dispersar y Cerrar
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
};
