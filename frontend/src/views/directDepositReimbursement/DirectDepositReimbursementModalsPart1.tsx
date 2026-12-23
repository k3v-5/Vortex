import React from 'react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexTextarea,
  VortexCheckbox,
 useVortexI18n, } from '../../components/vortex';
import { DirectDepositReimbursementState } from './directDepositReimbursementTypes';

interface DirectDepositReimbursementModalsPart1Props {
  state: DirectDepositReimbursementState;
  operations: {
    handleCreateDeposit: (e: React.FormEvent) => void;
    handleCreateReimbursement: (e: React.FormEvent) => void;
  };
}

export const DirectDepositReimbursementModalsPart1: React.FC<DirectDepositReimbursementModalsPart1Props> = ({
  state,
  operations,
}) => {
  const { t } = useVortexI18n();
  const {
    showCreateDepositModal,
    setShowCreateDepositModal,
    newDeposit,
    setNewDeposit,
    showCreateReimbursementModal,
    setShowCreateReimbursementModal,
    newReimbursement,
    setNewReimbursement,
  } = state;

  const { handleCreateDeposit, handleCreateReimbursement } = operations;

  return (
    <>
      {showCreateDepositModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowCreateDepositModal(false)}
          title="Solicitud de Depósito Directo"
          maxWidthClass="max-w-xl"
        >
          <form onSubmit={handleCreateDeposit} className="space-y-4">
            <div className="grid grid-cols-2 gap-4">
              <VortexInput
                label="Nombre del Beneficiario *"
                required
                value={newDeposit.beneficiaryName}
                onChange={(val) => setNewDeposit({ ...newDeposit, beneficiaryName: val })}
                placeholder="Ej. Juan Pérez González"
              />
              <VortexSelect
                label="Categoría Beneficiario"
                value={newDeposit.beneficiaryCategory}
                onChange={(val) => setNewDeposit({ ...newDeposit, beneficiaryCategory: val })}
                options={[
                  { value: 'OPERADOR', label: 'Operador de Tractocamión' },
                  { value: 'EMPLEADO', label: 'Empleado / Mecánico' },
                  { value: 'PROVEEDOR', label: 'Proveedor de Maniobras' },
                ]}
              />
            </div>

            <div className="grid grid-cols-3 gap-4">
              <VortexInput
                label="Banco Receptor *"
                required
                value={newDeposit.beneficiaryBankName}
                onChange={(val) => setNewDeposit({ ...newDeposit, beneficiaryBankName: val })}
              />
              <VortexInput
                label={t('Cuenta Bancaria')}
                className="font-mono"
                value={newDeposit.beneficiaryAccountNumber}
                onChange={(val) => setNewDeposit({ ...newDeposit, beneficiaryAccountNumber: val })}
              />
              <VortexInput
                label="CLABE Interbancaria (18 d)"
                className="font-mono"
                value={newDeposit.beneficiaryClabe}
                onChange={(val) => setNewDeposit({ ...newDeposit, beneficiaryClabe: val })}
                placeholder={t('18 dígitos')}
              />
            </div>

            <div className="grid grid-cols-2 gap-4">
              <VortexInput
                label="Importe ($ MXN) *"
                type="number"
                step="0.01"
                min="1"
                required
                className="font-bold text-[var(--vtx-textPrimary)]"
                value={String(newDeposit.amount)}
                onChange={(val) => setNewDeposit({ ...newDeposit, amount: Number(val) })}
              />
              <VortexInput
                label="Tractocamión / Unidad"
                value={newDeposit.tractorUnitCode || ''}
                onChange={(val) => setNewDeposit({ ...newDeposit, tractorUnitCode: val })}
                placeholder="Ej. TR-101"
              />
            </div>

            <VortexTextarea
              label="Concepto del Depósito *"
              required
              rows={2}
              value={newDeposit.concept}
              onChange={(val) => setNewDeposit({ ...newDeposit, concept: val })}
              placeholder={t('Justificación y motivo operativo del depósito directo...')}
            />

            <div className="flex justify-end gap-2 pt-2 border-t">
              <VortexButton
                variant="secondary"
                onClick={() => setShowCreateDepositModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton variant="primary" type="submit">
                Registrar Depósito
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showCreateReimbursementModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowCreateReimbursementModal(false)}
          title={t('Comprobación de Gasto / Reembolso en Ruta')}
          maxWidthClass="max-w-xl"
        >
          <form onSubmit={handleCreateReimbursement} className="space-y-4">
            <div className="grid grid-cols-2 gap-4">
              <VortexInput
                label="Nombre del Operador *"
                required
                value={newReimbursement.operatorName}
                onChange={(val) => setNewReimbursement({ ...newReimbursement, operatorName: val })}
              />
              <VortexSelect
                label="Categoría de Gasto"
                value={newReimbursement.reimbursementCategory}
                onChange={(val) => setNewReimbursement({ ...newReimbursement, reimbursementCategory: val })}
                options={[
                  { value: 'CONTINGENCIA_RUTA', label: 'Contingencia de Ruta' },
                  { value: 'CASETAS', label: 'Peajes / Casetas Emergentes' },
                  { value: 'REPARACION_MENOR', label: 'Reparación Menor / Refacciones' },
                  { value: 'GASTO_MEDICO', label: 'Gasto Médico Operador' },
                  { value: 'MANIOBRA_ESPECIAL', label: 'Maniobra Especial de Carga' },
                ]}
              />
            </div>

            <div className="grid grid-cols-2 gap-4">
              <VortexInput
                label="Folio Carta Porte / Viaje"
                value={newReimbursement.waybillFolio || ''}
                onChange={(val) => setNewReimbursement({ ...newReimbursement, waybillFolio: val })}
              />
              <VortexInput
                label="Monto Comprobado ($ MXN) *"
                type="number"
                step="0.01"
                min="1"
                required
                className="font-bold"
                value={String(newReimbursement.claimedAmount)}
                onChange={(val) => setNewReimbursement({ ...newReimbursement, claimedAmount: Number(val) })}
              />
            </div>

            <VortexTextarea
              label="Descripción del Gasto *"
              required
              rows={2}
              value={newReimbursement.description}
              onChange={(val) => setNewReimbursement({ ...newReimbursement, description: val })}
            />

            <div className="p-3 bg-[var(--vtx-bgElevated)] border rounded-xl space-y-3">
              <VortexCheckbox
                label="Cuenta con Factura Fiscal CFDI 4.0 (Mandatorio para Régimen Especializado - VLE)"
                checked={newReimbursement.hasFiscalInvoice}
                onChange={(checked) => setNewReimbursement({ ...newReimbursement, hasFiscalInvoice: checked })}
              />

              {newReimbursement.hasFiscalInvoice && (
                <div className="grid grid-cols-2 gap-3 pt-2 border-t">
                  <VortexInput
                    label="Folio Fiscal UUID SAT"
                    className="font-mono text-xs"
                    value={newReimbursement.fiscalUuid || ''}
                    onChange={(val) => setNewReimbursement({ ...newReimbursement, fiscalUuid: val })}
                    placeholder="XXXXXXXX-XXXX-XXXX-XXXX-XXXXXXXXXXXX"
                  />
                  <VortexInput
                    label="Proveedor / Emisor"
                    value={newReimbursement.supplierName || ''}
                    onChange={(val) => setNewReimbursement({ ...newReimbursement, supplierName: val })}
                  />
                </div>
              )}
            </div>

            <div className="flex justify-end gap-2 pt-2 border-t">
              <VortexButton
                variant="secondary"
                onClick={() => setShowCreateReimbursementModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton variant="primary" type="submit">
                Enviar Reembolso
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
};
