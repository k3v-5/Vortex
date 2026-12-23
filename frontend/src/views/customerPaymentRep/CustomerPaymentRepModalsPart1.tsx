import React from 'react';
import {
  VortexModal,
  VortexInput,
  VortexSelect,
  VortexTextarea,
  VortexButton,
 useVortexI18n, } from '../../components/vortex';
import { CustomerPaymentRepOperations } from './customerPaymentRepTypes';

interface CustomerPaymentRepModalsPart1Props {
  operations: CustomerPaymentRepOperations;
}

export const CustomerPaymentRepModalsPart1: React.FC<CustomerPaymentRepModalsPart1Props> = ({ operations }) => {
  const { t } = useVortexI18n();
  const {
    showNewDepositModal,
    setShowNewDepositModal,
    showReconcileModal,
    setShowReconcileModal,
    newDeposit,
    setNewDeposit,
    reconcileData,
    setReconcileData,
    handleCreateDeposit,
    handleReconcileSpei,
  } = operations;

  return (
    <>
      {showNewDepositModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowNewDepositModal(false)}
          title="Registrar Depósito Bancario de Cliente"
        >
          <form onSubmit={handleCreateDeposit} className="space-y-4 text-sm">
            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label="Cliente / Beneficiario"
                value={newDeposit.clienteNombre}
                onChange={(val) => setNewDeposit({ ...newDeposit, clienteNombre: val })}
                required
              />
              <VortexInput
                label={t('RFC Cliente')}
                value={newDeposit.rfcCliente}
                onChange={(val) => setNewDeposit({ ...newDeposit, rfcCliente: val.toUpperCase() })}
                className="font-mono uppercase"
              />
            </div>

            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label={t('Banco Receptor')}
                value={newDeposit.bancoNombre}
                onChange={(val) => setNewDeposit({ ...newDeposit, bancoNombre: val })}
                required
              />
              <VortexInput
                label="Fecha Depósito"
                type="date"
                value={newDeposit.fechaDeposito}
                onChange={(val) => setNewDeposit({ ...newDeposit, fechaDeposito: val })}
                required
              />
            </div>

            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label="Importe Total Recaudado ($ MXN)"
                type="number"
                step="0.01"
                value={String(newDeposit.importeTotal)}
                onChange={(val) => setNewDeposit({ ...newDeposit, importeTotal: parseFloat(val) || 0 })}
                required
                className="font-bold text-[var(--vtx-textPrimary)]"
              />
              <VortexSelect
                label="Tipo de Depósito"
                value={newDeposit.tipoDeposito}
                onChange={(val) => setNewDeposit({ ...newDeposit, tipoDeposito: val })}
                options={[
                  { value: 'Transferencia SPEI', label: 'Transferencia SPEI' },
                  { value: 'Cheque', label: 'Cheque' },
                  { value: 'Efectivo', label: 'Efectivo' },
                  { value: 'Factoraje', label: 'Factoraje / Cesión de Derechos' },
                ]}
              />
            </div>

            <VortexInput
              label="Clave de Rastreo SPEI Banxico (Mandatoria en VLE Seguridad)"
              value={newDeposit.claveRastreo}
              onChange={(val) => setNewDeposit({ ...newDeposit, claveRastreo: val })}
              placeholder="202610150000BANXICO..."
              className="font-mono text-xs"
            />

            <VortexTextarea
              label={t('Notas / Observaciones')}
              value={newDeposit.notas}
              onChange={(val) => setNewDeposit({ ...newDeposit, notas: val })}
              rows={2}
            />

            <div className="flex justify-end gap-2 pt-3 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton
                variant="secondary"
                onClick={() => setShowNewDepositModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                type="submit"
                variant="primary"
              >
                Registrar Depósito
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showReconcileModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowReconcileModal(false)}
          title={t('Conciliar Depósito vía SPEI (Banxico CEP)')}
        >
          <form onSubmit={handleReconcileSpei} className="space-y-3 text-sm">
            <VortexInput
              label="Clave de Rastreo Banxico SPEI"
              value={reconcileData.claveRastreoSpei}
              onChange={(val) => setReconcileData({ ...reconcileData, claveRastreoSpei: val })}
              required
              className="font-mono text-xs"
            />

            <VortexInput
              label="RFC Banco Emisor"
              value={reconcileData.bancoEmisorRfc}
              onChange={(val) => setReconcileData({ ...reconcileData, bancoEmisorRfc: val.toUpperCase() })}
              className="font-mono uppercase text-xs"
            />

            <VortexTextarea
              label="Observaciones de Conciliación"
              value={reconcileData.observaciones}
              onChange={(val) => setReconcileData({ ...reconcileData, observaciones: val })}
              rows={2}
            />

            <div className="flex justify-end gap-2 pt-3 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton
                variant="secondary"
                onClick={() => setShowReconcileModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                type="submit"
                variant="primary"
              >
                Confirmar Conciliación
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
};
