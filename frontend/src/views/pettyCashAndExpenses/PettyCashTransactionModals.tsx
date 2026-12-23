import React from 'react';
import {
  VortexModal,
  VortexInput,
  VortexSelect,
  VortexButton, useVortexI18n } from '../../components/vortex';
import {
  PettyCashFundDto,
  CreateOrUpdatePettyCashFundPayload,
  CreatePettyCashMovementPayload,
  AddVoucherDetailPayload
} from './types';

interface PettyCashTransactionModalsProps {
  showFundModal: boolean;
  setShowFundModal: (show: boolean) => void;
  editingFund: PettyCashFundDto | null;
  fundForm: CreateOrUpdatePettyCashFundPayload;
  setFundForm: (form: CreateOrUpdatePettyCashFundPayload) => void;
  handleSaveFund: (e: React.FormEvent) => void;

  showMovementModal: boolean;
  setShowMovementModal: (show: boolean) => void;
  movementForm: CreatePettyCashMovementPayload;
  setMovementForm: (form: CreatePettyCashMovementPayload) => void;
  handleSaveMovement: (e: React.FormEvent) => void;
  funds: PettyCashFundDto[];

  showVoucherModal: boolean;
  setShowVoucherModal: (show: boolean) => void;
  voucherForm: AddVoucherDetailPayload;
  setVoucherForm: (form: AddVoucherDetailPayload) => void;
  handleSaveVoucher: (e: React.FormEvent) => void;
}

export const PettyCashTransactionModals: React.FC<PettyCashTransactionModalsProps> = ({
  showFundModal,
  setShowFundModal,
  editingFund,
  fundForm,
  setFundForm,
  handleSaveFund,
  showMovementModal,
  setShowMovementModal,
  movementForm,
  setMovementForm,
  handleSaveMovement,
  funds,
  showVoucherModal,
  setShowVoucherModal,
  voucherForm,
  setVoucherForm,
  handleSaveVoucher
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      <VortexModal
        isOpen={showFundModal}
        onClose={() => setShowFundModal(false)}
        title={editingFund ? `Editar Fondo ${editingFund.fundCode}` : 'Nuevo Fondo Fijo de Caja Chica'}
      >
        <form onSubmit={handleSaveFund} className="space-y-4">
          <div className="grid grid-cols-2 gap-3">
            <VortexInput
              label="Código de Fondo *"
              required
              value={fundForm.fundCode}
              onChange={val => setFundForm({ ...fundForm, fundCode: val })}
            />
            <VortexInput
              label="Monto Asignado (MXN) *"
              type="number"
              required
              min={1000}
              step={500}
              value={fundForm.assignedAmount}
              onChange={val => setFundForm({ ...fundForm, assignedAmount: Number(val) })}
            />
          </div>

          <VortexInput
            label="Nombre Descriptivo del Fondo *"
            required
            value={fundForm.fundName}
            onChange={val => setFundForm({ ...fundForm, fundName: val })}
            placeholder={t('Ej. Caja Chica Terminal Monterrey')}
          />

          <div className="grid grid-cols-2 gap-3">
            <VortexInput
              label="Terminal / Base Operativa *"
              required
              value={fundForm.terminalOrHub}
              onChange={val => setFundForm({ ...fundForm, terminalOrHub: val })}
              placeholder={t('Ej. Patio Principal Monterrey')}
            />
            <VortexInput
              label="Responsable / Custodio *"
              required
              value={fundForm.custodianEmployeeName}
              onChange={val => setFundForm({ ...fundForm, custodianEmployeeName: val })}
              placeholder="Ej. Lic. Carlos Méndez"
            />
          </div>

          <div className="grid grid-cols-2 gap-3">
            <VortexInput
              label="Cuenta Bancaria Vinculada"
              value={fundForm.bankAccountCode}
              onChange={val => setFundForm({ ...fundForm, bankAccountCode: val })}
              placeholder={t('Ej. BBVA-01928374')}
            />
            <VortexInput
              label={t('Cuenta Contable')}
              value={fundForm.accountingAccountCode}
              onChange={val => setFundForm({ ...fundForm, accountingAccountCode: val })}
              placeholder={t('Ej. 1102-01-001')}
            />
          </div>

          <div className="flex justify-end gap-2 pt-3 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton variant="ghost" onClick={() => setShowFundModal(false)}>{t('Cancelar')}</VortexButton>
            <VortexButton variant="primary" type="submit">Guardar Fondo</VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={showMovementModal}
        onClose={() => setShowMovementModal(false)}
        title="Registrar Movimiento de Caja Chica"
      >
        <form onSubmit={handleSaveMovement} className="space-y-4">
          <div className="grid grid-cols-2 gap-3">
            <VortexSelect
              label="Fondo Fijo *"
              required
              value={movementForm.fundId}
              onChange={val => setMovementForm({ ...movementForm, fundId: Number(val) })}
              options={funds.map(f => ({
                value: f.id,
                label: `${f.fundCode} ($${f.currentBalance.toLocaleString('es-MX')} disp.)`
              }))}
            />
            <VortexSelect
              label="Tipo de Movimiento *"
              required
              value={movementForm.movementType}
              onChange={val => setMovementForm({ ...movementForm, movementType: String(val) })}
              options={[
                { value: 'EGRESO_GASTO', label: 'Egreso / Gasto Operativo' },
                { value: 'REPOSICION_FONDO', label: 'Reposición Bancaria de Fondo' },
                { value: 'INGRESO_REEMBOLSO', label: 'Ingreso / Reembolso o Ajuste' },
                { value: 'ANTICIPO_GASTOS', label: 'Anticipo de Gastos de Viaje' }
              ]}
            />
          </div>

          <div className="grid grid-cols-3 gap-3">
            <VortexInput
              label="Subtotal *"
              type="number"
              step={0.01}
              required
              value={movementForm.subtotalAmount}
              onChange={val => {
                const sub = Number(val);
                const tot = sub + movementForm.taxesAmount;
                setMovementForm({ ...movementForm, subtotalAmount: sub, totalAmount: tot });
              }}
            />
            <VortexInput
              label="Impuestos (IVA)"
              type="number"
              step={0.01}
              value={movementForm.taxesAmount}
              onChange={val => {
                const tax = Number(val);
                const tot = movementForm.subtotalAmount + tax;
                setMovementForm({ ...movementForm, taxesAmount: tax, totalAmount: tot });
              }}
            />
            <VortexInput
              label="Total (MXN) *"
              type="number"
              step={0.01}
              required
              value={movementForm.totalAmount}
              onChange={val => setMovementForm({ ...movementForm, totalAmount: Number(val) })}
            />
          </div>

          <VortexInput
            label="Concepto / Motivo del Movimiento *"
            required
            value={movementForm.conceptReason}
            onChange={val => setMovementForm({ ...movementForm, conceptReason: val })}
            placeholder={t('Ej. Compra de insumos de empaque y sellos para patio')}
          />

          <div className="grid grid-cols-2 gap-3">
            <VortexInput
              label="Beneficiario / Proveedor"
              value={movementForm.beneficiaryOrPayee || ''}
              onChange={val => setMovementForm({ ...movementForm, beneficiaryOrPayee: val })}
              placeholder="Ej. Ferretería El Tornillo"
            />
            <VortexInput
              label="Colaborador Solicitante"
              value={movementForm.requestingEmployeeName || ''}
              onChange={val => setMovementForm({ ...movementForm, requestingEmployeeName: val })}
              placeholder={t('Ej. Operador Luis Morales')}
            />
          </div>

          <div className="flex justify-end gap-2 pt-3 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton variant="ghost" onClick={() => setShowMovementModal(false)}>{t('Cancelar')}</VortexButton>
            <VortexButton variant="primary" type="submit">{t('Guardar Movimiento')}</VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={showVoucherModal}
        onClose={() => setShowVoucherModal(false)}
        title={t('Adjuntar Comprobante / CFDI SAT')}
      >
        <form onSubmit={handleSaveVoucher} className="space-y-4">
          <div className="grid grid-cols-2 gap-3">
            <VortexSelect
              label="Concepto de Gasto *"
              value={voucherForm.expenseConceptCode}
              onChange={val => {
                const strVal = String(val);
                const nameMap: Record<string, string> = {
                  REFACCIONES: 'Refacciones Menores de Flota',
                  COMBUSTIBLE: 'Combustible Diésel de Emergencia',
                  CASETAS: 'Peajes y Casetas Extraordinarias',
                  MANIOBRAS: 'Maniobras y Descargas Locales',
                  PENSIONES: 'Pensión de Seguridad y Estacionamiento'
                };
                setVoucherForm({
                  ...voucherForm,
                  expenseConceptCode: strVal,
                  expenseConceptName: nameMap[strVal] || strVal
                });
              }}
              options={[
                { value: '', label: 'Seleccione concepto...' },
                { value: 'REFACCIONES', label: 'Refacciones Menores' },
                { value: 'COMBUSTIBLE', label: 'Combustible de Emergencia' },
                { value: 'CASETAS', label: 'Peajes y Casetas' },
                { value: 'MANIOBRAS', label: 'Maniobras y Descargas' },
                { value: 'PENSIONES', label: 'Pensión y Estacionamiento' }
              ]}
            />
            <VortexInput
              label="Folio de Factura"
              value={voucherForm.invoiceFolio || ''}
              onChange={val => setVoucherForm({ ...voucherForm, invoiceFolio: val })}
              placeholder="Ej. FAC-10294"
            />
          </div>

          <VortexInput
            label="UUID Fiscal SAT (36 caracteres)"
            value={voucherForm.fiscalUuid || ''}
            onChange={val => setVoucherForm({ ...voucherForm, fiscalUuid: val })}
            placeholder={t('Ej. 4A8B9C1D-2E3F-4A5B-6C7D-8E9F0A1B2C3D')}
          />

          <div className="grid grid-cols-2 gap-3">
            <VortexInput
              label="RFC del Proveedor"
              value={voucherForm.supplierTaxId || ''}
              onChange={val => setVoucherForm({ ...voucherForm, supplierTaxId: val.toUpperCase() })}
              placeholder="Ej. PEM901010AB1"
            />
            <VortexInput
              label={t('Razón Social del Proveedor')}
              value={voucherForm.supplierName || ''}
              onChange={val => setVoucherForm({ ...voucherForm, supplierName: val })}
              placeholder={t('Ej. Combustibles del Norte SA de CV')}
            />
          </div>

          <div className="grid grid-cols-3 gap-3">
            <VortexInput
              label="Subtotal *"
              type="number"
              step={0.01}
              required
              value={voucherForm.subtotal}
              onChange={val => setVoucherForm({ ...voucherForm, subtotal: Number(val) })}
            />
            <VortexInput
              label="Impuestos *"
              type="number"
              step={0.01}
              required
              value={voucherForm.taxes}
              onChange={val => setVoucherForm({ ...voucherForm, taxes: Number(val) })}
            />
            <VortexInput
              label="Total *"
              type="number"
              step={0.01}
              required
              value={voucherForm.total}
              onChange={val => setVoucherForm({ ...voucherForm, total: Number(val) })}
            />
          </div>

          <div className="flex justify-end gap-2 pt-3 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton variant="ghost" onClick={() => setShowVoucherModal(false)}>{t('Cancelar')}</VortexButton>
            <VortexButton variant="primary" type="submit">Adjuntar Comprobante</VortexButton>
          </div>
        </form>
      </VortexModal>
    </>
  );
};
