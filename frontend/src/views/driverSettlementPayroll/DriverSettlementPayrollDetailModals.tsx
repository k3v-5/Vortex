import React from 'react';
import {
  VortexModal,
  VortexInput,
  VortexTextarea,
  VortexCheckbox,
  VortexSelect,
  VortexButton,
 useVortexI18n, } from '../../components/vortex';
import {
  DriverSettlementBonusType,
  AddSettlementBonusDto,
  DriverSettlementExpenseCategory,
  AddSettlementExpenseDto,
  AuditSettlementDocumentDto,
  DriverPayrollSettlementDto,
} from '../../types/modular-engine';

interface DriverSettlementPayrollDetailModalsProps {
  activeSettlement: DriverPayrollSettlementDto | null;

  showAddBonusModal: boolean;
  setShowAddBonusModal: (v: boolean) => void;
  onAddBonus: (e: React.FormEvent) => void;
  bonusForm: AddSettlementBonusDto;
  setBonusForm: React.Dispatch<React.SetStateAction<AddSettlementBonusDto>>;

  showAddExpenseModal: boolean;
  setShowAddExpenseModal: (v: boolean) => void;
  onAddExpense: (e: React.FormEvent) => void;
  expenseForm: AddSettlementExpenseDto;
  setExpenseForm: React.Dispatch<React.SetStateAction<AddSettlementExpenseDto>>;

  showAuditDocModal: boolean;
  setShowAuditDocModal: (v: boolean) => void;
  onAuditDocument: (e: React.FormEvent) => void;
  auditDocForm: AuditSettlementDocumentDto;
  setAuditDocForm: React.Dispatch<React.SetStateAction<AuditSettlementDocumentDto>>;

  loading: boolean;
}

export const DriverSettlementPayrollDetailModals: React.FC<DriverSettlementPayrollDetailModalsProps> = ({
  activeSettlement,
  showAddBonusModal,
  setShowAddBonusModal,
  onAddBonus,
  bonusForm,
  setBonusForm,
  showAddExpenseModal,
  setShowAddExpenseModal,
  onAddExpense,
  expenseForm,
  setExpenseForm,
  showAuditDocModal,
  setShowAuditDocModal,
  onAuditDocument,
  auditDocForm,
  setAuditDocForm,
  loading,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      {showAddBonusModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowAddBonusModal(false)}
          title={t('Agregar Bono de Rendimiento')}
          maxWidthClass="max-w-md"
        >
          <p className="text-xs text-[var(--vtx-textMuted)] mb-4">
            Liquidación Folio: {activeSettlement?.settlementFolio}
          </p>
          <form onSubmit={onAddBonus} className="space-y-3 text-xs">
            <VortexSelect
              label="Tipo de Bono"
              value={bonusForm.bonusType}
              onChange={(val) => setBonusForm({ ...bonusForm, bonusType: val as DriverSettlementBonusType })}
              options={[
                { value: 'DieselEfficiency', label: 'Eficiencia de Diésel' },
                { value: 'OnTimeDelivery', label: 'Puntualidad en Entrega' },
                { value: 'SafeDrivingMileage', label: 'Conducción Segura / Kms Limpios' },
                { value: 'CustomerService', label: 'Servicio al Cliente' },
                { value: 'ExtraordinaryService', label: 'Servicio Extraordinario' }
              ]}
            />
            <VortexInput
              label="Descripción del Bono *"
              value={bonusForm.bonusDescription}
              onChange={(val) => setBonusForm({ ...bonusForm, bonusDescription: val })}
              required
            />
            <div className="grid grid-cols-2 gap-2">
              <VortexInput
                label="Valor Meta"
                type="number"
                step="0.01"
                value={String(bonusForm.targetMetricValue)}
                onChange={(val) => setBonusForm({ ...bonusForm, targetMetricValue: Number(val) })}
              />
              <VortexInput
                label="Valor Real"
                type="number"
                step="0.01"
                value={String(bonusForm.actualMetricValue)}
                onChange={(val) => setBonusForm({ ...bonusForm, actualMetricValue: Number(val) })}
              />
            </div>
            <VortexInput
              label="Importe del Bono ($) *"
              type="number"
              className="font-bold text-[var(--vtx-textPrimary)]"
              value={String(bonusForm.bonusAmount)}
              onChange={(val) => setBonusForm({ ...bonusForm, bonusAmount: Number(val) })}
              required
            />
            <VortexCheckbox
              label="Concepto Exento de Impuestos (No acumulable)"
              checked={bonusForm.isFiscalExempt}
              onChange={(checked) => setBonusForm({ ...bonusForm, isFiscalExempt: checked })}
            />
            <div className="flex justify-end gap-2 pt-4 border-t border-[var(--vtx-borderDefault)] mt-4">
              <VortexButton
                variant="secondary"
                onClick={() => setShowAddBonusModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                type="submit"
                loading={loading} disabled={loading}
              >
                Agregar Bono
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showAddExpenseModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowAddExpenseModal(false)}
          title={t('Comprobar Gasto Operativo en Ruta')}
          maxWidthClass="max-w-md"
        >
          <p className="text-xs text-[var(--vtx-textMuted)] mb-4">
            Liquidación Folio: {activeSettlement?.settlementFolio}
          </p>
          <form onSubmit={onAddExpense} className="space-y-3 text-xs">
            <VortexSelect
              label="Categoría del Gasto"
              value={expenseForm.expenseCategory}
              onChange={(val) => setExpenseForm({ ...expenseForm, expenseCategory: val as DriverSettlementExpenseCategory })}
              options={[
                { value: 'TollHighway', label: 'Caseta de Autopista' },
                { value: 'WeighStation', label: 'Báscula y Pesaje' },
                { value: 'UnloadingManeuver', label: 'Maniobra de Carga / Descarga' },
                { value: 'TruckWash', label: 'Lavado de Unidad' },
                { value: 'MinorEmergencyRepair', label: 'Reparación Menor de Emergencia' },
                { value: 'ParkingOrYard', label: 'Pensión / Estacionamiento' },
                { value: 'OtherOperational', label: 'Otro Gasto Operativo' }
              ]}
            />
            <VortexInput
              label="Número de Ticket o Factura *"
              className="font-mono"
              value={expenseForm.ticketInvoiceNumber}
              onChange={(val) => setExpenseForm({ ...expenseForm, ticketInvoiceNumber: val })}
              required
            />
            <VortexInput
              label="Proveedor / Caseta *"
              value={expenseForm.stationOrVendorName}
              onChange={(val) => setExpenseForm({ ...expenseForm, stationOrVendorName: val })}
              required
            />
            <VortexInput
              label="Importe ($) *"
              type="number"
              className="font-bold text-[var(--vtx-textPrimary)]"
              value={String(expenseForm.expenseAmount)}
              onChange={(val) => setExpenseForm({ ...expenseForm, expenseAmount: Number(val) })}
              required
            />
            <VortexCheckbox
              label="Es Reembolsable (Pagado con dinero personal del operador)"
              checked={expenseForm.isReimbursable}
              onChange={(checked) => setExpenseForm({ ...expenseForm, isReimbursable: checked })}
            />
            <VortexTextarea
              label={t('Justificación')}
              value={expenseForm.justification || ''}
              onChange={(val) => setExpenseForm({ ...expenseForm, justification: val })}
              rows={2}
            />
            <div className="flex justify-end gap-2 pt-4 border-t border-[var(--vtx-borderDefault)] mt-4">
              <VortexButton
                variant="secondary"
                onClick={() => setShowAddExpenseModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                type="submit"
                loading={loading} disabled={loading}
              >
                Registrar Gasto
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showAuditDocModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowAuditDocModal(false)}
          title={t('Auditar Remisión / POD')}
          maxWidthClass="max-w-md"
        >
          <p className="text-xs text-[var(--vtx-textMuted)] mb-4">
            Liquidación Folio: {activeSettlement?.settlementFolio}
          </p>
          <form onSubmit={onAuditDocument} className="space-y-3 text-xs">
            <VortexInput
              label="Folio del Viaje *"
              className="font-mono"
              value={auditDocForm.tripFolio}
              onChange={(val) => setAuditDocForm({ ...auditDocForm, tripFolio: val })}
              required
            />
            <VortexInput
              label="Tipo de Documento *"
              value={auditDocForm.documentType}
              onChange={(val) => setAuditDocForm({ ...auditDocForm, documentType: val })}
              required
            />
            <VortexCheckbox
              label="Documento Original Recibido Físicamente en Caseta/Ventanilla"
              checked={auditDocForm.isPhysicallyReceived}
              onChange={(checked) => setAuditDocForm({ ...auditDocForm, isPhysicallyReceived: checked })}
            />
            <VortexInput
              label="Hash Digital Control (Scan/PDF)"
              className="font-mono text-[11px]"
              value={auditDocForm.digitalFileHash || ''}
              onChange={(val) => setAuditDocForm({ ...auditDocForm, digitalFileHash: val })}
            />
            <VortexCheckbox
              label="Aprobado para Proceder a Liquidar"
              checked={auditDocForm.isApprovedForSettlement}
              onChange={(checked) => setAuditDocForm({ ...auditDocForm, isApprovedForSettlement: checked })}
            />
            <VortexTextarea
              label="Observaciones de Auditoría"
              value={auditDocForm.observations || ''}
              onChange={(val) => setAuditDocForm({ ...auditDocForm, observations: val })}
              rows={2}
            />
            <div className="flex justify-end gap-2 pt-4 border-t border-[var(--vtx-borderDefault)] mt-4">
              <VortexButton
                variant="secondary"
                onClick={() => setShowAuditDocModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                type="submit"
                loading={loading} disabled={loading}
              >
                Guardar Auditoría
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
};
