import React from 'react';
import {
  VortexModal,
  VortexInput,
  VortexSelect,
  VortexTextarea,
  VortexButton,
 useVortexI18n, } from '../../components/vortex';
import { ErpAccountingModalsState } from './erpAccountingTypes';
import { useErpAccountingForms } from './useErpAccountingForms';

interface ErpAccountingTransferAndCardModalsProps {
  modals: ErpAccountingModalsState;
  forms: ReturnType<typeof useErpAccountingForms>;
  onExecuteTransfer: (e: React.FormEvent) => Promise<void>;
  onCreateCutoff: (e: React.FormEvent) => Promise<void>;
  onRegisterAging: (e: React.FormEvent) => Promise<void>;
  onCreateCard: (e: React.FormEvent) => Promise<void>;
  onAssignCard: (e: React.FormEvent) => Promise<void>;
}

export const ErpAccountingTransferAndCardModals: React.FC<ErpAccountingTransferAndCardModalsProps> = ({
  modals,
  forms,
  onExecuteTransfer,
  onCreateCutoff,
  onRegisterAging,
  onCreateCard,
  onAssignCard,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      <VortexModal
        isOpen={modals.isTransferModalOpen}
        onClose={() => modals.setIsTransferModalOpen(false)}
        title="Nueva Transferencia Interbancaria Cuenta a Cuenta"
      >
        <form onSubmit={onExecuteTransfer} className="space-y-4">
          <div className="grid grid-cols-2 gap-4">
            <VortexInput
              label="Folio Transferencia"
              value={forms.transferFolio}
              onChange={forms.setTransferFolio}
              required
            />
            <VortexInput
              label="Importe a Transferir (MXN)"
              type="number"
              value={forms.transferAmount}
              onChange={(val) => forms.setTransferAmount(Number(val))}
              required
            />
          </div>
          <VortexInput
            label="Cuenta Bancaria Origen"
            value={forms.srcAccNumber}
            onChange={forms.setSrcAccNumber}
            required
          />
          <VortexInput
            label="Cuenta Bancaria Destino"
            value={forms.dstAccNumber}
            onChange={forms.setDstAccNumber}
            required
          />
          <div className="grid grid-cols-2 gap-4">
            <VortexInput
              label={t('Referencia Bancaria')}
              value={forms.transferRef}
              onChange={forms.setTransferRef}
              required
            />
            <VortexInput
              label="Usuario que Autoriza"
              value={forms.transferAuthUser}
              onChange={forms.setTransferAuthUser}
              required
            />
          </div>
          <VortexTextarea
            label={t('Observaciones')}
            value={forms.transferRemarks}
            onChange={forms.setTransferRemarks}
            rows={2}
          />
          <div className="flex justify-end gap-2 pt-2">
            <VortexButton variant="ghost" size="md" onClick={() => modals.setIsTransferModalOpen(false)}>{t('Cancelar')}</VortexButton>
            <VortexButton variant="primary" size="md" type="submit">Ejecutar Transferencia</VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={modals.isCutoffModalOpen}
        onClose={() => modals.setIsCutoffModalOpen(false)}
        title={t('Generar Corte Financiero Periódico')}
      >
        <form onSubmit={onCreateCutoff} className="space-y-4">
          <div className="grid grid-cols-3 gap-4">
            <VortexInput
              label="Folio Corte"
              value={forms.cutoffFolio}
              onChange={forms.setCutoffFolio}
              required
            />
            <VortexSelect
              label="Tipo Corte"
              value={forms.cutoffType}
              onChange={forms.setCutoffType}
              options={[
                { value: 'SEMANAL', label: 'SEMANAL' },
                { value: 'QUINCENAL', label: 'QUINCENAL' },
                { value: 'MENSUAL', label: 'MENSUAL' },
              ]}
            />
            <VortexInput
              label="Total Órdenes"
              type="number"
              value={forms.cutoffOrdersCount}
              onChange={(val) => forms.setCutoffOrdersCount(Number(val))}
              required
            />
          </div>
          <div className="grid grid-cols-2 gap-4">
            <VortexInput
              label="Total Facturado (MXN)"
              type="number"
              value={forms.cutoffBilled}
              onChange={(val) => forms.setCutoffBilled(Number(val))}
              required
            />
            <VortexInput
              label="Total Cobrado (MXN)"
              type="number"
              value={forms.cutoffCollected}
              onChange={(val) => forms.setCutoffCollected(Number(val))}
              required
            />
          </div>
          <VortexInput
            label="Aprobado Por"
            value={forms.cutoffApprover}
            onChange={forms.setCutoffApprover}
            required
          />
          <div className="flex justify-end gap-2 pt-2">
            <VortexButton variant="ghost" size="md" onClick={() => modals.setIsCutoffModalOpen(false)}>{t('Cancelar')}</VortexButton>
            <VortexButton variant="primary" size="md" type="submit">Generar Corte</VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={modals.isAgingModalOpen}
        onClose={() => modals.setIsAgingModalOpen(false)}
        title="Registrar Partida de Cartera y Antigüedad"
      >
        <form onSubmit={onRegisterAging} className="space-y-4">
          <div className="grid grid-cols-2 gap-4">
            <VortexInput
              label="Nombre Cliente"
              value={forms.agingClientName}
              onChange={forms.setAgingClientName}
              required
            />
            <VortexInput
              label={t('Folio Factura')}
              value={forms.agingInvoiceFolio}
              onChange={forms.setAgingInvoiceFolio}
              required
            />
          </div>
          <VortexInput
            label={t('UUID SAT')}
            value={forms.agingUuid}
            onChange={forms.setAgingUuid}
            required
          />
          <div className="grid grid-cols-2 gap-4">
            <VortexInput
              label={t('Fecha Emisión')}
              type="date"
              value={forms.agingInvoiceDate}
              onChange={forms.setAgingInvoiceDate}
              required
            />
            <VortexInput
              label="Fecha Vencimiento"
              type="date"
              value={forms.agingDueDate}
              onChange={forms.setAgingDueDate}
              required
            />
          </div>
          <div className="grid grid-cols-2 gap-4">
            <VortexInput
              label="Importe Total (MXN)"
              type="number"
              value={forms.agingTotalAmount}
              onChange={(val) => forms.setAgingTotalAmount(Number(val))}
              required
            />
            <VortexInput
              label="Saldo Actual (MXN)"
              type="number"
              value={forms.agingCurrentBalance}
              onChange={(val) => forms.setAgingCurrentBalance(Number(val))}
              required
            />
          </div>
          <div className="flex justify-end gap-2 pt-2">
            <VortexButton variant="ghost" size="md" onClick={() => modals.setIsAgingModalOpen(false)}>{t('Cancelar')}</VortexButton>
            <VortexButton variant="primary" size="md" type="submit">Guardar Saldo</VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={modals.isCardModalOpen}
        onClose={() => modals.setIsCardModalOpen(false)}
        title={t('Alta de Tarjeta Corporativa Operativa')}
      >
        <form onSubmit={onCreateCard} className="space-y-4">
          <div className="grid grid-cols-2 gap-4">
            <VortexInput
              label="Número Enmascarado"
              value={forms.cardNumberMasked}
              onChange={forms.setCardNumberMasked}
              required
            />
            <VortexInput
              label="Banco / Proveedor Emisor"
              value={forms.cardVendor}
              onChange={forms.setCardVendor}
              required
            />
          </div>
          <div className="grid grid-cols-3 gap-4">
            <VortexSelect
              label="Tipo Tarjeta"
              value={forms.cardType}
              onChange={forms.setCardType}
              options={[
                { value: 'COMPRAS_MANTENIMIENTO', label: 'COMPRAS_MANTENIMIENTO' },
                { value: 'GASTOS_OPERATIVOS', label: 'GASTOS_OPERATIVOS' },
                { value: 'COMBUSTIBLE', label: 'COMBUSTIBLE' },
              ]}
            />
            <VortexInput
              label="Límite Crédito (MXN)"
              type="number"
              value={forms.cardCreditLimit}
              onChange={(val) => forms.setCardCreditLimit(Number(val))}
              required
            />
            <VortexInput
              label="Fecha Vencimiento"
              type="date"
              value={forms.cardExpirationDate}
              onChange={forms.setCardExpirationDate}
              required
            />
          </div>
          <div className="flex justify-end gap-2 pt-2">
            <VortexButton variant="ghost" size="md" onClick={() => modals.setIsCardModalOpen(false)}>{t('Cancelar')}</VortexButton>
            <VortexButton variant="primary" size="md" type="submit">Crear Tarjeta</VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={modals.isAssignCardModalOpen}
        onClose={() => modals.setIsAssignCardModalOpen(false)}
        title={t('Asignación de Tarjeta a Operador / Empleado')}
      >
        <form onSubmit={onAssignCard} className="space-y-4">
          <p className="text-sm text-[var(--vtx-textSecondary)]">
            Asignando tarjeta <strong className="font-mono text-[var(--vtx-accentPrimary)]">{modals.selectedCard?.cardNumberMasked}</strong> ({modals.selectedCard?.bankOrVendorName})
          </p>
          <div className="grid grid-cols-2 gap-4">
            <VortexInput
              label="ID Operador / Empleado"
              type="number"
              value={forms.assignEmployeeId}
              onChange={(val) => forms.setAssignEmployeeId(Number(val))}
              required
            />
            <VortexInput
              label="Nombre Operador / Empleado"
              value={forms.assignEmployeeName}
              onChange={forms.setAssignEmployeeName}
              required
            />
          </div>
          <div className="grid grid-cols-2 gap-4">
            <VortexInput
              label="Límite Diario Gasto (MXN)"
              type="number"
              value={forms.assignDailyLimit}
              onChange={(val) => forms.setAssignDailyLimit(Number(val))}
              required
            />
            <VortexInput
              label="Asignado Por"
              value={forms.assignBy}
              onChange={forms.setAssignBy}
              required
            />
          </div>
          <VortexTextarea
            label="Observaciones de Entrega"
            value={forms.assignNotes}
            onChange={forms.setAssignNotes}
            rows={2}
          />
          <div className="flex justify-end gap-2 pt-2">
            <VortexButton variant="ghost" size="md" onClick={() => modals.setIsAssignCardModalOpen(false)}>{t('Cancelar')}</VortexButton>
            <VortexButton variant="primary" size="md" type="submit">Asignar Tarjeta</VortexButton>
          </div>
        </form>
      </VortexModal>
    </>
  );
};
