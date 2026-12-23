import React from 'react';
import { VortexButton, VortexModal, VortexValidatedInput } from '../../components/vortex';
import type { VortexThemeTokens } from '../../components/vortex';
import type { NewKeywordFormState, NewAgreementFormState } from './types';

interface OperationalExpenseKeywordAgreementModalsProps {
  tokens: VortexThemeTokens;
  isSubmitting: boolean;
  modalError?: string | null;
  onClearError?: () => void;
  sessionAuthorizer: string;
  isKeywordModalOpen: boolean;
  setIsKeywordModalOpen: (val: boolean) => void;
  newKeyword: NewKeywordFormState;
  setNewKeyword: React.Dispatch<React.SetStateAction<NewKeywordFormState>>;
  handleUpsertKeyword: () => Promise<void>;
  isAgreementModalOpen: boolean;
  setIsAgreementModalOpen: (val: boolean) => void;
  newAgreement: NewAgreementFormState;
  setNewAgreement: React.Dispatch<React.SetStateAction<NewAgreementFormState>>;
  handleConvertAgreement: () => Promise<void>;
}

export const OperationalExpenseKeywordAgreementModals: React.FC<
  OperationalExpenseKeywordAgreementModalsProps
> = ({
  tokens,
  isSubmitting,
  modalError,
  onClearError,
  sessionAuthorizer,
  isKeywordModalOpen,
  setIsKeywordModalOpen,
  newKeyword,
  setNewKeyword,
  handleUpsertKeyword,
  isAgreementModalOpen,
  setIsAgreementModalOpen,
  newAgreement,
  setNewAgreement,
  handleConvertAgreement,
}) => (
  <>
    <VortexModal
      isOpen={isKeywordModalOpen}
      onClose={() => setIsKeywordModalOpen(false)}
      title="Configurar Regla de Palabra Clave para Clasificación Automática CFDI"
      subtitle="Mapeo de descripciones XML y conceptos a cuentas contables autorizadas."
      tokens={tokens}
      errorMessage={modalError}
      onClearError={onClearError}
      footer={
        <>
          <VortexButton
            tokens={tokens}
            variant="secondary"
            size="sm"
            onClick={() => setIsKeywordModalOpen(false)}
          >
            Cancelar
          </VortexButton>
          <VortexButton
            tokens={tokens}
            variant="primary"
            size="sm"
            loading={isSubmitting}
            disabled={isSubmitting}
            onClick={handleUpsertKeyword}
          >
            Guardar Regla
          </VortexButton>
        </>
      }
    >
      <div className="grid grid-cols-1 sm:grid-cols-2 gap-3">
        <VortexValidatedInput
          id="kw-code"
          label="Código de Regla"
          value={newKeyword.ruleCode}
          onChange={(val) => setNewKeyword((p) => ({ ...p, ruleCode: val }))}
          validationRule="REQUIRED"
          tokens={tokens}
        />
        <VortexValidatedInput
          id="kw-class"
          label="Clasificación de Gasto"
          value={newKeyword.expenseTypeClassification}
          onChange={(val) => setNewKeyword((p) => ({ ...p, expenseTypeClassification: val }))}
          validationRule="REQUIRED"
          tokens={tokens}
        />
        <div className="sm:col-span-2">
          <VortexValidatedInput
            id="kw-pattern"
            label="Patrón de Palabras Clave (separadas por |)"
            value={newKeyword.keywordPattern}
            onChange={(val) => setNewKeyword((p) => ({ ...p, keywordPattern: val }))}
            validationRule="REQUIRED"
            tokens={tokens}
          />
        </div>
        <VortexValidatedInput
          id="kw-account"
          label="Cuenta Contable Destino"
          value={newKeyword.ledgerAccountCode}
          onChange={(val) => setNewKeyword((p) => ({ ...p, ledgerAccountCode: val }))}
          validationRule="REQUIRED"
          tokens={tokens}
        />
        <VortexValidatedInput
          id="kw-max"
          label="Monto Máximo Auto-Aprobación (MXN)"
          value={newKeyword.maxAutoApproveAmountMxn}
          onChange={(val) => setNewKeyword((p) => ({ ...p, maxAutoApproveAmountMxn: val }))}
          validationRule="DECIMAL"
          tokens={tokens}
        />
      </div>
    </VortexModal>

    <VortexModal
      isOpen={isAgreementModalOpen}
      onClose={() => setIsAgreementModalOpen(false)}
      title="Documentar Saldo de Viáticos No Comprobado en Convenio de Nómina"
      subtitle="Formalización y registro contable de convenio de retención salarial"
      tokens={tokens}
      errorMessage={modalError}
      onClearError={onClearError}
      footer={
        <>
          <VortexButton
            tokens={tokens}
            variant="secondary"
            size="sm"
            onClick={() => setIsAgreementModalOpen(false)}
          >
            Cancelar
          </VortexButton>
          <VortexButton
            tokens={tokens}
            variant="primary"
            size="sm"
            loading={isSubmitting}
            disabled={isSubmitting}
            onClick={handleConvertAgreement}
          >
            Generar Convenio
          </VortexButton>
        </>
      }
    >
      <div className="grid grid-cols-1 sm:grid-cols-2 gap-3">
        <VortexValidatedInput
          id="agr-freq"
          label="Frecuencia de Descuento"
          value={newAgreement.deductionFrequency}
          onChange={(val) => setNewAgreement((p) => ({ ...p, deductionFrequency: val }))}
          validationRule="REQUIRED"
          tokens={tokens}
        />
        <VortexValidatedInput
          id="agr-inst"
          label="Número de Parcialidades"
          value={newAgreement.totalInstallmentsCount}
          onChange={(val) => setNewAgreement((p) => ({ ...p, totalInstallmentsCount: val }))}
          validationRule="DECIMAL"
          tokens={tokens}
        />
        <VortexValidatedInput
          id="agr-user"
          label="Autorizado Por"
          readOnly
          disabled
          value={sessionAuthorizer}
          onChange={() => {}}
          validationRule="REQUIRED"
          tokens={tokens}
        />
        <VortexValidatedInput
          id="agr-hmac"
          label="Token de Firma Criptográfica HMAC (Auditoría)"
          value={newAgreement.authorizationTokenHmac}
          onChange={(val) => setNewAgreement((p) => ({ ...p, authorizationTokenHmac: val }))}
          validationRule="REQUIRED"
          tokens={tokens}
        />
      </div>
    </VortexModal>
  </>
);
