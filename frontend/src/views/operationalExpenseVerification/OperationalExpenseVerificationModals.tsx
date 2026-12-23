import React from 'react';
import { useAuth, formatSessionAuthorizer } from '../../contexts/AuthContext';
import { VortexButton, VortexModal, VortexValidatedInput, useVortexI18n } from '../../components/vortex';
import { LookupPicker } from '../../components/modular/LookupPicker';
import type { LookupItem } from '../../types/modular-engine';
import type { VortexThemeTokens } from '../../components/vortex';
import type {
  NewVoucherFormState,
  NewReceiptFormState,
  NewKeywordFormState,
  NewAgreementFormState,
} from './types';
import { OperationalExpenseKeywordAgreementModals } from './OperationalExpenseKeywordAgreementModals';

interface OperationalExpenseVerificationModalsProps {
  companyId: number;
  tokens: VortexThemeTokens;
  isSubmitting: boolean;
  modalError?: string | null;
  onClearError?: () => void;
  isVoucherModalOpen: boolean;
  setIsVoucherModalOpen: (val: boolean) => void;
  newVoucher: NewVoucherFormState;
  setNewVoucher: React.Dispatch<React.SetStateAction<NewVoucherFormState>>;
  handleCreateVoucher: () => Promise<void>;
  isReceiptModalOpen: boolean;
  setIsReceiptModalOpen: (val: boolean) => void;
  newReceipt: NewReceiptFormState;
  setNewReceipt: React.Dispatch<React.SetStateAction<NewReceiptFormState>>;
  handleRegisterReceipt: () => Promise<void>;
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

export const OperationalExpenseVerificationModals: React.FC<
  OperationalExpenseVerificationModalsProps
> = ({
  companyId,
  tokens,
  isSubmitting,
  modalError,
  onClearError,
  isVoucherModalOpen,
  setIsVoucherModalOpen,
  newVoucher,
  setNewVoucher,
  handleCreateVoucher,
  isReceiptModalOpen,
  setIsReceiptModalOpen,
  newReceipt,
  setNewReceipt,
  handleRegisterReceipt,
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
}) => {
  const { t } = useVortexI18n();
  const { user } = useAuth();
  const sessionAuthorizer = formatSessionAuthorizer(user);

  React.useEffect(() => {
    if (sessionAuthorizer && newAgreement.authorizedByUser !== sessionAuthorizer) {
      setNewAgreement((p) => ({ ...p, authorizedByUser: sessionAuthorizer }));
    }
  }, [sessionAuthorizer, newAgreement.authorizedByUser]);

  return (
    <>
      <VortexModal
        isOpen={isVoucherModalOpen}
        onClose={() => setIsVoucherModalOpen(false)}
        title={t('Emitir Vale de Gasto por Comprobar (Carretera / B1 / Patio)')}
        subtitle={t('Generación y asignación de anticipos de viáticos a choferes y gastos en patio.')}
        tokens={tokens}
        errorMessage={modalError}
        onClearError={onClearError}
        footer={
          <>
            <VortexButton
              tokens={tokens}
              variant="secondary"
              size="sm"
              onClick={() => setIsVoucherModalOpen(false)}
            >
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton
              tokens={tokens}
              variant="primary"
              size="sm"
              loading={isSubmitting}
              disabled={isSubmitting}
              processSteps={['Validando Política...', 'Emitiendo Vale...']}
              onClick={handleCreateVoucher}
            >
              
              {t('Emitir Vale')}
            </VortexButton>
          </>
        }
      >
        <div className="grid grid-cols-1 sm:grid-cols-2 gap-3">
          <VortexValidatedInput
            id="vch-emp-id"
            label="UUID Empleado"
            value={newVoucher.employeeId}
            onChange={(val) => setNewVoucher((p) => ({ ...p, employeeId: val }))}
            validationRule="UUID"
            tokens={tokens}
          />
          <LookupPicker
            lookupKey="operadores"
            label="Clave Operador / Empleado"
            companyId={companyId}
            value={newVoucher.employeeCode}
            placeholder={t('Seleccionar operador...')}
            onSelect={(item: LookupItem | null) =>
              setNewVoucher((p) => ({
                ...p,
                employeeCode: item ? (item.code || item.id) : '',
                employeeName: item ? (item.description || item.code || item.id) : '',
              }))
            }
          />
          <VortexValidatedInput
            id="vch-emp-name"
            label={t('Nombre del Operador')}
            value={newVoucher.employeeName}
            onChange={(val) => setNewVoucher((p) => ({ ...p, employeeName: val }))}
            validationRule="REQUIRED"
            tokens={tokens}
          />
          <VortexValidatedInput
            id="vch-dep-ref"
            label="Referencia SPEI / Depósito"
            value={newVoucher.depositReferenceFolio}
            onChange={(val) => setNewVoucher((p) => ({ ...p, depositReferenceFolio: val }))}
            validationRule="REQUIRED"
            tokens={tokens}
          />
          <VortexValidatedInput
            id="vch-amount"
            label="Monto Anticipado"
            value={newVoucher.advancedAmount}
            onChange={(val) => setNewVoucher((p) => ({ ...p, advancedAmount: val }))}
            validationRule="DECIMAL"
            tokens={tokens}
          />
          <VortexValidatedInput
            id="vch-assignment"
            label="Folio Orden de Asignación (Opcional)"
            value={newVoucher.assignmentOrderFolio}
            onChange={(val) => setNewVoucher((p) => ({ ...p, assignmentOrderFolio: val }))}
            tokens={tokens}
          />
          <LookupPicker
            lookupKey="unidades-tracto"
            label="Económico Unidad (Opcional)"
            companyId={companyId}
            value={newVoucher.unitEcoNumber}
            placeholder={t('Seleccionar unidad...')}
            onSelect={(item: LookupItem | null) =>
              setNewVoucher((p) => ({ ...p, unitEcoNumber: item ? (item.code || item.description || item.id) : '' }))
            }
          />
          <div className="sm:col-span-2">
            <VortexValidatedInput
              id="vch-observations"
              label={t('Observaciones')}
              value={newVoucher.observations}
              onChange={(val) => setNewVoucher((p) => ({ ...p, observations: val }))}
              tokens={tokens}
            />
          </div>
        </div>
      </VortexModal>

      <VortexModal
        isOpen={isReceiptModalOpen}
        onClose={() => setIsReceiptModalOpen(false)}
        title="Registrar Comprobante Verificado y Conciliación CFDI 4.0"
        subtitle={t('Evaluación automática contra reglas de palabras clave XML SAT')}
        tokens={tokens}
        errorMessage={modalError}
        onClearError={onClearError}
        footer={
          <>
            <VortexButton
              tokens={tokens}
              variant="secondary"
              size="sm"
              onClick={() => setIsReceiptModalOpen(false)}
            >
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton
              tokens={tokens}
              variant="primary"
              size="sm"
              loading={isSubmitting}
              disabled={isSubmitting}
              processSteps={['Analizando XML CFDI...', 'Clasificando Palabra Clave...']}
              onClick={handleRegisterReceipt}
            >
              Registrar y Clasificar
            </VortexButton>
          </>
        }
      >
        <div className="grid grid-cols-1 sm:grid-cols-2 gap-3">
          <VortexValidatedInput
            id="rcp-rfc"
            label="RFC Proveedor Emisor"
            value={newReceipt.vendorRfc}
            onChange={(val) => setNewReceipt((p) => ({ ...p, vendorRfc: val }))}
            validationRule="RFC"
            tokens={tokens}
          />
          <VortexValidatedInput
            id="rcp-vendor"
            label="Razón Social Emisor"
            value={newReceipt.vendorName}
            onChange={(val) => setNewReceipt((p) => ({ ...p, vendorName: val }))}
            validationRule="REQUIRED"
            tokens={tokens}
          />
          <VortexValidatedInput
            id="rcp-folio"
            label="Folio Documento"
            value={newReceipt.documentFolio}
            onChange={(val) => setNewReceipt((p) => ({ ...p, documentFolio: val }))}
            validationRule="REQUIRED"
            tokens={tokens}
          />
          <VortexValidatedInput
            id="rcp-uuid"
            label="UUID Fiscal CFDI 4.0"
            value={newReceipt.cfdiUuid}
            onChange={(val) => setNewReceipt((p) => ({ ...p, cfdiUuid: val }))}
            validationRule="UUID"
            tokens={tokens}
          />
          <VortexValidatedInput
            id="rcp-subtotal"
            label="Subtotal (MXN)"
            value={newReceipt.subtotalAmount}
            onChange={(val) => setNewReceipt((p) => ({ ...p, subtotalAmount: val }))}
            validationRule="DECIMAL"
            tokens={tokens}
          />
          <div className="sm:col-span-2">
            <VortexValidatedInput
              id="rcp-concept"
              label="Descripción / Concepto XML (Evaluado por Motor de Palabras Clave)"
              value={newReceipt.conceptDescription}
              onChange={(val) => setNewReceipt((p) => ({ ...p, conceptDescription: val }))}
              validationRule="REQUIRED"
              tokens={tokens}
            />
          </div>
        </div>
      </VortexModal>

      <OperationalExpenseKeywordAgreementModals
        tokens={tokens}
        isSubmitting={isSubmitting}
        modalError={modalError}
        onClearError={onClearError}
        sessionAuthorizer={sessionAuthorizer}
        isKeywordModalOpen={isKeywordModalOpen}
        setIsKeywordModalOpen={setIsKeywordModalOpen}
        newKeyword={newKeyword}
        setNewKeyword={setNewKeyword}
        handleUpsertKeyword={handleUpsertKeyword}
        isAgreementModalOpen={isAgreementModalOpen}
        setIsAgreementModalOpen={setIsAgreementModalOpen}
        newAgreement={newAgreement}
        setNewAgreement={setNewAgreement}
        handleConvertAgreement={handleConvertAgreement}
      />
    </>
  );
};
