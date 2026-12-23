import React from 'react';
import {
  MaintenanceBillableOrderDto,
  CreateMaintenanceBillableOrderDto,
  AddAssociatedPartDto,
} from '../../types/modular-engine';
import {
  VortexButton,
  VortexValidatedInput,
  VortexModal,
  VortexCheckbox,
 useVortexI18n, } from '../../components/vortex';

interface FleetPreventiveBillingModalsProps {
  actionLoading: boolean;
  selectedBillableOrder: MaintenanceBillableOrderDto | null;

  showBillableOrderModal: boolean;
  setShowBillableOrderModal: (show: boolean) => void;
  billableOrderForm: CreateMaintenanceBillableOrderDto;
  setBillableOrderForm: React.Dispatch<React.SetStateAction<CreateMaintenanceBillableOrderDto>>;
  handleCreateBillableOrder: (e: React.FormEvent) => void;

  showAddPartModal: boolean;
  setShowAddPartModal: (show: boolean) => void;
  partForm: AddAssociatedPartDto;
  setPartForm: React.Dispatch<React.SetStateAction<AddAssociatedPartDto>>;
  handleAddPart: (e: React.FormEvent) => void;

  showBillOrderModal: boolean;
  setShowBillOrderModal: (show: boolean) => void;
  satFiscalUuidInput: string;
  setSatFiscalUuidInput: (val: string) => void;
  handleAuthorizeAndBill: (e: React.FormEvent) => void;
}

export const FleetPreventiveBillingModals: React.FC<FleetPreventiveBillingModalsProps> = ({
  actionLoading,
  selectedBillableOrder,
  showBillableOrderModal,
  setShowBillableOrderModal,
  billableOrderForm,
  setBillableOrderForm,
  handleCreateBillableOrder,
  showAddPartModal,
  setShowAddPartModal,
  partForm,
  setPartForm,
  handleAddPart,
  showBillOrderModal,
  setShowBillOrderModal,
  satFiscalUuidInput,
  setSatFiscalUuidInput,
  handleAuthorizeAndBill,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      <VortexModal
        isOpen={showBillableOrderModal}
        onClose={() => setShowBillableOrderModal(false)}
        title="Registrar Orden Facturable a Tercero"
      >
        <form onSubmit={handleCreateBillableOrder} className="space-y-4">
          <div className="grid grid-cols-2 gap-4">
            <VortexValidatedInput
              label="Folio de Orden de Trabajo"
              value={billableOrderForm.workOrderFolio}
              onChange={(val) => setBillableOrderForm(prev => ({ ...prev, workOrderFolio: val }))}
              placeholder="OT-TERC-2026-001"
              ruleType="REQUIRED"
            />
            <VortexValidatedInput
              label={t('Económico de Unidad')}
              value={billableOrderForm.economicNumber}
              onChange={(val) => setBillableOrderForm(prev => ({ ...prev, economicNumber: val }))}
              placeholder="EXT-889"
              ruleType="REQUIRED"
            />
          </div>
          <div className="grid grid-cols-2 gap-4">
            <VortexValidatedInput
              label={t('Razón Social del Cliente')}
              value={billableOrderForm.clientName}
              onChange={(val) => setBillableOrderForm(prev => ({ ...prev, clientName: val }))}
              placeholder="Logística Externa SA de CV"
              ruleType="REQUIRED"
            />
            <VortexValidatedInput
              label="RFC del Cliente"
              value={billableOrderForm.clientTaxId}
              onChange={(val) => setBillableOrderForm(prev => ({ ...prev, clientTaxId: val }))}
              placeholder="LEX120101XYZ"
              ruleType="RFC"
            />
          </div>
          <div className="grid grid-cols-3 gap-4">
            <VortexValidatedInput
              label="Horas de Mano de Obra"
              value={billableOrderForm.quotedLaborHours.toString()}
              onChange={(val) => setBillableOrderForm(prev => ({ ...prev, quotedLaborHours: parseFloat(val) || 0 }))}
              ruleType="DECIMAL"
            />
            <VortexValidatedInput
              label="Tarifa por Hora ($)"
              value={billableOrderForm.laborHourlyRate.toString()}
              onChange={(val) => setBillableOrderForm(prev => ({ ...prev, laborHourlyRate: parseFloat(val) || 0 }))}
              ruleType="DECIMAL"
            />
            <VortexValidatedInput
              label="Subtotal Refacciones ($)"
              value={billableOrderForm.partsSubtotal.toString()}
              onChange={(val) => setBillableOrderForm(prev => ({ ...prev, partsSubtotal: parseFloat(val) || 0 }))}
              ruleType="DECIMAL"
            />
          </div>
          <div className="flex justify-end gap-2 pt-4">
            <VortexButton variant="secondary" onClick={() => setShowBillableOrderModal(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit" loading={actionLoading} disabled={actionLoading}>
              {actionLoading ? 'Registrando...' : 'Crear Orden'}
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={showAddPartModal}
        onClose={() => setShowAddPartModal(false)}
        title={`Asociar Refacción a Orden: ${selectedBillableOrder?.workOrderFolio}`}
      >
        <form onSubmit={handleAddPart} className="space-y-4">
          <div className="grid grid-cols-2 gap-4">
            <VortexValidatedInput
              label="Número de Parte"
              value={partForm.partNumber}
              onChange={(val) => setPartForm(prev => ({ ...prev, partNumber: val }))}
              placeholder="FILT-AC-01"
              ruleType="REQUIRED"
            />
            <VortexValidatedInput
              label={t('Marca')}
              value={partForm.brand}
              onChange={(val) => setPartForm(prev => ({ ...prev, brand: val }))}
              placeholder="Donaldson, Cummins, Fleetguard"
              ruleType="REQUIRED"
            />
          </div>
          <VortexValidatedInput
            label="Descripción de la Refacción"
            value={partForm.partDescription}
            onChange={(val) => setPartForm(prev => ({ ...prev, partDescription: val }))}
            placeholder={t('Filtro de aire para motor ISX15')}
            ruleType="REQUIRED"
          />
          <div className="grid grid-cols-3 gap-4">
            <VortexValidatedInput
              label={t('Cantidad')}
              value={partForm.quantity.toString()}
              onChange={(val) => setPartForm(prev => ({ ...prev, quantity: parseFloat(val) || 1 }))}
              ruleType="DECIMAL"
            />
            <VortexValidatedInput
              label="Costo Almacén ($)"
              value={partForm.unitCost.toString()}
              onChange={(val) => setPartForm(prev => ({ ...prev, unitCost: parseFloat(val) || 0 }))}
              ruleType="DECIMAL"
            />
            <VortexValidatedInput
              label="Precio Cobrado ($)"
              value={partForm.unitPriceCharged.toString()}
              onChange={(val) => setPartForm(prev => ({ ...prev, unitPriceCharged: parseFloat(val) || 0 }))}
              ruleType="DECIMAL"
            />
          </div>
          <div className="grid grid-cols-2 gap-4">
            <VortexValidatedInput
              label="Ubicación en Almacén"
              value={partForm.warehouseLocationCode}
              onChange={(val) => setPartForm(prev => ({ ...prev, warehouseLocationCode: val }))}
              placeholder="RACK-B-04"
              ruleType="REQUIRED"
            />
            <div className="flex items-center gap-2 pt-6">
              <VortexCheckbox
                id="isOemPart"
                checked={partForm.isOemCertified}
                onChange={(chk) => setPartForm(prev => ({ ...prev, isOemCertified: chk }))}
                label="Certificación Original OEM"
              />
            </div>
          </div>
          <div className="flex justify-end gap-2 pt-4">
            <VortexButton variant="secondary" onClick={() => setShowAddPartModal(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit" loading={actionLoading} disabled={actionLoading}>
              {actionLoading ? 'Guardando...' : 'Asociar Refacción'}
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={showBillOrderModal}
        onClose={() => setShowBillOrderModal(false)}
        title={`Autorizar y Timbrar Factura CFDI: ${selectedBillableOrder?.workOrderFolio}`}
      >
        <form onSubmit={handleAuthorizeAndBill} className="space-y-4">
          <div className="p-3 rounded-lg bg-[var(--vtx-bgElevated)] bg-[var(--vtx-bgSurface)] border border-[var(--vtx-borderDefault)] text-xs space-y-1">
            <div className="flex justify-between">
              <span className="text-[var(--vtx-textMuted)]">{t('Cliente:')}</span>
              <span className="font-semibold text-[var(--vtx-textPrimary)]">{selectedBillableOrder?.clientName}</span>
            </div>
            <div className="flex justify-between">
              <span className="text-[var(--vtx-textMuted)]">{t('RFC:')}</span>
              <span className="font-semibold text-[var(--vtx-textPrimary)]">{selectedBillableOrder?.clientTaxId}</span>
            </div>
            <div className="flex justify-between">
              <span className="text-[var(--vtx-textMuted)]">Monto Total a Facturar:</span>
              <span className="font-bold text-[var(--vtx-semanticOkText)]">
                ${selectedBillableOrder?.totalAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
              </span>
            </div>
          </div>

          <VortexValidatedInput
            label="UUID Fiscal SAT (Opcional - Simulación Automática PAC si se omite)"
            value={satFiscalUuidInput}
            onChange={(val) => setSatFiscalUuidInput(val)}
            placeholder="XXXXXXXX-XXXX-XXXX-XXXX-XXXXXXXXXXXX"
            ruleType="UUID"
          />

          <div className="flex justify-end gap-2 pt-4">
            <VortexButton variant="secondary" onClick={() => setShowBillOrderModal(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit" loading={actionLoading} disabled={actionLoading}>
              {actionLoading ? 'Timbrando...' : 'Autorizar y Timbrar'}
            </VortexButton>
          </div>
        </form>
      </VortexModal>
    </>
  );
};
