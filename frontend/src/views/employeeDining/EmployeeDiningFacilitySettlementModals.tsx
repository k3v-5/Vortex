import React from 'react';
import { VortexModal, VortexButton, VortexInput, VortexSelect, useVortexI18n } from '../../components/vortex';
import {
  CreateIndustrialDiningFacilityDto,
  GenerateCateringSettlementDto,
  ApproveCateringSettlementDto,
  CateringVendorSettlementResponseDto
} from './employeeDiningTypes';
import { formatCurrency } from './employeeDiningColumns';

interface EmployeeDiningFacilitySettlementModalsProps {
  showFacilityModal: boolean;
  setShowFacilityModal: (show: boolean) => void;
  showSettlementModal: boolean;
  setShowSettlementModal: (show: boolean) => void;
  showApproveModal: boolean;
  setShowApproveModal: (show: boolean) => void;
  selectedSettlement: CateringVendorSettlementResponseDto | null;
  facilityForm: CreateIndustrialDiningFacilityDto;
  setFacilityForm: React.Dispatch<React.SetStateAction<CreateIndustrialDiningFacilityDto>>;
  settlementForm: GenerateCateringSettlementDto;
  setSettlementForm: React.Dispatch<React.SetStateAction<GenerateCateringSettlementDto>>;
  approveForm: ApproveCateringSettlementDto;
  setApproveForm: React.Dispatch<React.SetStateAction<ApproveCateringSettlementDto>>;
  handleCreateFacility: (e: React.FormEvent) => Promise<void>;
  handleGenerateSettlement: (e: React.FormEvent) => Promise<void>;
  handleApproveSettlement: (e: React.FormEvent) => Promise<void>;
}

export const EmployeeDiningFacilitySettlementModals: React.FC<EmployeeDiningFacilitySettlementModalsProps> = ({
  showFacilityModal,
  setShowFacilityModal,
  showSettlementModal,
  setShowSettlementModal,
  showApproveModal,
  setShowApproveModal,
  selectedSettlement,
  facilityForm,
  setFacilityForm,
  settlementForm,
  setSettlementForm,
  approveForm,
  setApproveForm,
  handleCreateFacility,
  handleGenerateSettlement,
  handleApproveSettlement
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      {showFacilityModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowFacilityModal(false)}
          title="Registrar Comedor Industrial"
          maxWidthClass="max-w-lg"
        >
          <form onSubmit={handleCreateFacility} className="p-1 space-y-4 text-xs">
            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label="Código de Comedor"
                required
                placeholder={t('Ej. COM-SLP-01')}
                value={facilityForm.facilityCode}
                onChange={(val) => setFacilityForm({ ...facilityForm, facilityCode: val.toUpperCase() })}
              />
              <VortexInput
                label="Capacidad Comensales"
                type="number"
                required
                value={facilityForm.seatingCapacity}
                onChange={(val) => setFacilityForm({ ...facilityForm, seatingCapacity: Number(val) })}
              />
            </div>

            <VortexInput
              label="Nombre de la Instalación"
              required
              placeholder={t('Ej. Comedor Central Patio San Luis Potosí')}
              value={facilityForm.facilityName}
              onChange={(val) => setFacilityForm({ ...facilityForm, facilityName: val })}
            />

            <VortexInput
              label={t('Ubicación / Patio')}
              required
              placeholder="Ej. Eje 120 Zona Industrial SLP"
              value={facilityForm.operatingYardLocation}
              onChange={(val) => setFacilityForm({ ...facilityForm, operatingYardLocation: val })}
            />

            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label="Concesionario de Catering"
                required
                value={facilityForm.cateringVendorName}
                onChange={(val) => setFacilityForm({ ...facilityForm, cateringVendorName: val })}
              />
              <VortexInput
                label="RFC del Proveedor"
                required
                value={facilityForm.cateringVendorRfc}
                onChange={(val) => setFacilityForm({ ...facilityForm, cateringVendorRfc: val.toUpperCase() })}
              />
            </div>

            <div className="flex justify-end gap-2 pt-4 border-t border-[var(--vtx-borderStrong)] mt-4">
              <VortexButton
                variant="secondary"
                onClick={() => setShowFacilityModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                type="submit"
              >
                Guardar Comedor
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showSettlementModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowSettlementModal(false)}
          title={t('Conciliación Mensual con Catering')}
          maxWidthClass="max-w-lg"
        >
          <form onSubmit={handleGenerateSettlement} className="p-1 space-y-4 text-xs">
            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label={t('Año Fiscal')}
                type="number"
                required
                value={settlementForm.fiscalYear}
                onChange={(val) => setSettlementForm({ ...settlementForm, fiscalYear: Number(val) })}
              />
              <VortexSelect
                label="Mes Fiscal"
                value={String(settlementForm.fiscalMonth)}
                onChange={(val) => setSettlementForm({ ...settlementForm, fiscalMonth: Number(val) })}
                options={[1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12].map(m => ({
                  value: String(m),
                  label: `Mes ${m}`
                }))}
              />
            </div>

            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label="Comidas Facturadas (Proveedor)"
                type="number"
                required
                value={settlementForm.totalMealsInvoicedByVendor}
                onChange={(val) => setSettlementForm({ ...settlementForm, totalMealsInvoicedByVendor: Number(val) })}
              />
              <VortexInput
                label="Monto Facturado ($)"
                type="number"
                step="0.01"
                required
                value={settlementForm.vendorInvoicedAmount}
                onChange={(val) => setSettlementForm({ ...settlementForm, vendorInvoicedAmount: Number(val) })}
              />
            </div>

            <VortexInput
              label="UUID Factura SAT (CFDI 4.0)"
              placeholder="Ej. UUID-CFDI-202604-001"
              value={settlementForm.vendorInvoiceUuid || ''}
              onChange={(val) => setSettlementForm({ ...settlementForm, vendorInvoiceUuid: val })}
            />

            <div className="flex justify-end gap-2 pt-4 border-t border-[var(--vtx-borderStrong)] mt-4">
              <VortexButton
                variant="secondary"
                onClick={() => setShowSettlementModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                type="submit"
              >
                Conciliar y Comparar
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showApproveModal && selectedSettlement && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowApproveModal(false)}
          title={t('Aprobar Dispersión de Catering')}
          maxWidthClass="max-w-md"
        >
          <form onSubmit={handleApproveSettlement} className="p-1 space-y-4 text-xs">
            <div className="p-3 bg-[var(--vtx-bgElevated)] rounded-lg space-y-1">
              <div className="text-[var(--vtx-textMuted)]">
                
                {t('Folio:')} <strong className="text-[var(--vtx-textPrimary)] font-mono">{selectedSettlement.settlementFolio}</strong>
              </div>
              <div className="text-[var(--vtx-textMuted)]">
                Total Validado: <strong className="text-[var(--vtx-semanticOkText)]">{formatCurrency(selectedSettlement.facilityTotalAmount)}</strong>
              </div>
              <div className="text-[var(--vtx-textMuted)]">
                Discrepancia: <strong className="text-[var(--vtx-semanticCritText)]">{formatCurrency(selectedSettlement.discrepancyAmount)}</strong>
              </div>
            </div>

            <VortexInput
              label="Clave de Rastreo SPEI / Referencia Bancaria"
              required
              value={approveForm.bankDisbursementReference || ''}
              onChange={(val) => setApproveForm({ ...approveForm, bankDisbursementReference: val })}
            />

            <VortexInput
              label="Usuario que Autoriza"
              required
              value={approveForm.approverUser}
              onChange={(val) => setApproveForm({ ...approveForm, approverUser: val })}
            />

            <div className="flex justify-end gap-2 pt-4 border-t border-[var(--vtx-borderStrong)] mt-4">
              <VortexButton
                variant="secondary"
                onClick={() => setShowApproveModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="success"
                type="submit"
              >
                Confirmar Aprobación
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
};
