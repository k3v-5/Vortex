import React from 'react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexTextarea, useVortexI18n,
} from '../../components/vortex';
import { DirectDepositReimbursementState } from './directDepositReimbursementTypes';

interface DirectDepositReimbursementModalsPart2Props {
  state: DirectDepositReimbursementState;
  operations: {
    handleCreateReturn: (e: React.FormEvent) => void;
    handleCreateViatico: (e: React.FormEvent) => void;
    handleCreatePettyCash: (e: React.FormEvent) => void;
  };
}

export const DirectDepositReimbursementModalsPart2: React.FC<DirectDepositReimbursementModalsPart2Props> = ({
  state,
  operations,
}) => {
  const { t } = useVortexI18n();
  const {
    showCreateReturnModal,
    setShowCreateReturnModal,
    newReturn,
    setNewReturn,
    showCreateViaticoModal,
    setShowCreateViaticoModal,
    newViatico,
    setNewViatico,
    showCreatePettyCashModal,
    setShowCreatePettyCashModal,
    newPettyCash,
    setNewPettyCash,
  } = state;

  const { handleCreateReturn, handleCreateViatico, handleCreatePettyCash } = operations;

  return (
    <>
      {showCreateReturnModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowCreateReturnModal(false)}
          title="Registrar Devolución de Depósito"
          maxWidthClass="max-w-lg"
        >
          <form onSubmit={handleCreateReturn} className="space-y-4">
            <div className="grid grid-cols-2 gap-4">
              <VortexSelect
                label="Tipo Entidad"
                value={newReturn.entityType}
                onChange={(val) => setNewReturn({ ...newReturn, entityType: val })}
                options={[
                  { value: 'CLIENTE', label: 'Cliente' },
                  { value: 'PROVEEDOR', label: 'Proveedor' },
                  { value: 'OPERADOR', label: 'Operador' },
                ]}
              />
              <VortexInput
                label="Beneficiario *"
                required
                value={newReturn.beneficiaryName}
                onChange={(val) => setNewReturn({ ...newReturn, beneficiaryName: val })}
              />
            </div>

            <div className="grid grid-cols-2 gap-4">
              <VortexInput
                label="Depósito Original ($ MXN) *"
                type="number"
                step="0.01"
                required
                value={String(newReturn.originalDepositAmount)}
                onChange={(val) => setNewReturn({ ...newReturn, originalDepositAmount: Number(val) })}
              />
              <VortexInput
                label="Importe a Devolver ($ MXN) *"
                type="number"
                step="0.01"
                required
                className="font-bold text-[var(--vtx-semanticCritText)]"
                value={String(newReturn.returnedAmount)}
                onChange={(val) => setNewReturn({ ...newReturn, returnedAmount: Number(val) })}
              />
            </div>

            <VortexSelect
              label="Motivo de Devolución"
              value={newReturn.returnReason}
              onChange={(val) => setNewReturn({ ...newReturn, returnReason: val })}
              options={[
                { value: 'ANTICIPO_NO_UTILIZADO', label: 'Anticipo no Utilizado' },
                { value: 'VIAJE_CANCELADO', label: 'Viaje Cancelado' },
                { value: 'DEPOSITO_DUPLICADO', label: 'Depósito Duplicado' },
                { value: 'SALDO_A_FAVOR', label: 'Saldo a Favor' },
              ]}
            />

            <div className="flex justify-end gap-2 pt-2 border-t">
              <VortexButton
                variant="secondary"
                onClick={() => setShowCreateReturnModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton variant="primary" type="submit">
                Aplicar Devolución
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showCreateViaticoModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowCreateViaticoModal(false)}
          title="Solicitud de Viático Adicional"
          maxWidthClass="max-w-lg"
        >
          <form onSubmit={handleCreateViatico} className="space-y-4">
            <div className="grid grid-cols-2 gap-4">
              <VortexInput
                label="Operador *"
                required
                value={newViatico.operatorName}
                onChange={(val) => setNewViatico({ ...newViatico, operatorName: val })}
              />
              <VortexInput
                label="Folio Carta Porte *"
                required
                value={newViatico.waybillNumber}
                onChange={(val) => setNewViatico({ ...newViatico, waybillNumber: val })}
              />
            </div>

            <div className="grid grid-cols-2 gap-4">
              <VortexInput
                label="Tracto / Unidad *"
                required
                value={newViatico.tractorUnitCode}
                onChange={(val) => setNewViatico({ ...newViatico, tractorUnitCode: val })}
              />
              <VortexInput
                label="Monto Solicitado ($ MXN) *"
                type="number"
                step="0.01"
                required
                className="font-bold text-[var(--vtx-textPrimary)]"
                value={String(newViatico.requestedAmount)}
                onChange={(val) => setNewViatico({ ...newViatico, requestedAmount: Number(val) })}
              />
            </div>

            <VortexSelect
              label="Causa de Contingencia"
              value={newViatico.contingencyReason}
              onChange={(val) => setNewViatico({ ...newViatico, contingencyReason: val })}
              options={[
                { value: 'DESVIO_RUTA', label: 'Desvío de Ruta por Cierre Carretero' },
                { value: 'RETRASO_CLIMA', label: 'Retraso por Contingencia Climática' },
                { value: 'FALLA_MECANICA', label: 'Falla Mecánica de Emergencia' },
                { value: 'FILA_ADUANAL', label: 'Retención / Fila Aduanal Prolongada' },
                { value: 'INSPECCION_C_TPAT', label: 'Inspección de Seguridad Seguridad' },
              ]}
            />

            <VortexTextarea
              label="Justificación Operativa *"
              required
              rows={2}
              value={newViatico.justification}
              onChange={(val) => setNewViatico({ ...newViatico, justification: val })}
            />

            <div className="flex justify-end gap-2 pt-2 border-t">
              <VortexButton
                variant="secondary"
                onClick={() => setShowCreateViaticoModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton variant="primary" type="submit">
                Solicitar Viático
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showCreatePettyCashModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowCreatePettyCashModal(false)}
          title="Reposición de Caja Chica"
          maxWidthClass="max-w-lg"
        >
          <form onSubmit={handleCreatePettyCash} className="space-y-4">
            <VortexInput
              label="Nombre de la Caja Chica *"
              required
              value={newPettyCash.pettyCashBoxName}
              onChange={(val) => setNewPettyCash({ ...newPettyCash, pettyCashBoxName: val })}
            />

            <div className="grid grid-cols-2 gap-4">
              <VortexInput
                label="Nombre Custodio *"
                required
                value={newPettyCash.custodianName}
                onChange={(val) => setNewPettyCash({ ...newPettyCash, custodianName: val })}
              />
              <VortexInput
                label="Importe Reposición ($ MXN) *"
                type="number"
                step="0.01"
                required
                className="font-bold text-[var(--vtx-textPrimary)]"
                value={String(newPettyCash.disbursementAmount)}
                onChange={(val) => setNewPettyCash({ ...newPettyCash, disbursementAmount: Number(val) })}
              />
            </div>

            <div className="grid grid-cols-2 gap-4">
              <VortexInput
                label={t('Banco Receptor')}
                required
                value={newPettyCash.bankName}
                onChange={(val) => setNewPettyCash({ ...newPettyCash, bankName: val })}
              />
              <VortexSelect
                label="Formato Layout Bancario"
                value={newPettyCash.bankLayoutFormat}
                onChange={(val) => setNewPettyCash({ ...newPettyCash, bankLayoutFormat: val })}
                options={[
                  { value: 'BBVA_MULTIPAGOS', label: 'BBVA Multipagos (0.7)' },
                  { value: 'BANORTE_EMPRESARIAL', label: 'Banorte Empresarial' },
                  { value: 'SANTANDER_ENLACE', label: 'Santander Enlace' },
                  { value: 'CITIBANAMEX_PAYMENTS', label: 'Citibanamex Payments' },
                ]}
              />
            </div>

            <div className="flex justify-end gap-2 pt-2 border-t">
              <VortexButton
                variant="secondary"
                onClick={() => setShowCreatePettyCashModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton variant="primary" type="submit">
                Registrar Reposición
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
};
