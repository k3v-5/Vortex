import React from 'react';
import {
  VortexButton,
  VortexModal,
  VortexInput,
  VortexSelect,
  VortexTextarea,
  VortexCheckbox, useVortexI18n,
} from '../../components/vortex';
import {
  TripClosureTypeDto,
  CalculateTripProfitabilityRequestDto,
  RegisterTripClosureRequestDto,
  AuditTripFinancialsRequestDto,
} from '../../types/modular-engine';
import { Calculator, ShieldCheck, DollarSign } from 'lucide-react';

interface Props {
  showCalculateModal: boolean;
  onCloseCalculateModal: () => void;
  calculateForm: CalculateTripProfitabilityRequestDto;
  onCalculateFormChange: (form: CalculateTripProfitabilityRequestDto) => void;
  onCalculateTrip: (e: React.FormEvent) => void;
  showClosureModal: boolean;
  onCloseClosureModal: () => void;
  closureForm: RegisterTripClosureRequestDto;
  onClosureFormChange: (form: RegisterTripClosureRequestDto) => void;
  onRegisterClosure: (e: React.FormEvent) => void;
  closureTypes: TripClosureTypeDto[];
  showAuditModal: boolean;
  onCloseAuditModal: () => void;
  auditForm: AuditTripFinancialsRequestDto;
  onAuditFormChange: (form: AuditTripFinancialsRequestDto) => void;
  onAuditFinancials: (e: React.FormEvent) => void;
  loading: boolean;
}

export const TripProfitabilityModals: React.FC<Props> = ({
  showCalculateModal,
  onCloseCalculateModal,
  calculateForm,
  onCalculateFormChange,
  onCalculateTrip,
  showClosureModal,
  onCloseClosureModal,
  closureForm,
  onClosureFormChange,
  onRegisterClosure,
  closureTypes,
  showAuditModal,
  onCloseAuditModal,
  auditForm,
  onAuditFormChange,
  onAuditFinancials,
  loading,
}) => {
  const { t: vt } = useVortexI18n();
  return (
    <>
      {showCalculateModal && (
        <VortexModal
          isOpen={true}
          onClose={onCloseCalculateModal}
          title={
            <div className="flex items-center gap-2">
              <Calculator className="h-5 w-5 text-[var(--vtx-semanticCryoText)]" />
              <span>Calcular y Registrar Rentabilidad de Viaje</span>
            </div>
          }
          maxWidthClass="max-w-2xl"
        >
          <form onSubmit={onCalculateTrip} className="space-y-4 text-xs">
            <div className="grid grid-cols-2 gap-3">
              <div>
                <label className="block font-semibold text-[var(--vtx-textSecondary)] mb-1">Folio del Viaje:</label>
                <VortexInput
                  value={calculateForm.tripFolio}
                  onChange={(v) => onCalculateFormChange({ ...calculateForm, tripFolio: v })}
                  required
                />
              </div>
              <div>
                <label className="block font-semibold text-[var(--vtx-textSecondary)] mb-1">{vt('Cliente:')}</label>
                <VortexInput
                  value={calculateForm.customerName}
                  onChange={(v) => onCalculateFormChange({ ...calculateForm, customerName: v })}
                  required
                />
              </div>
              <div>
                <label className="block font-semibold text-[var(--vtx-textSecondary)] mb-1">{vt('Origen:')}</label>
                <VortexInput
                  value={calculateForm.origin}
                  onChange={(v) => onCalculateFormChange({ ...calculateForm, origin: v })}
                  required
                />
              </div>
              <div>
                <label className="block font-semibold text-[var(--vtx-textSecondary)] mb-1">{vt('Destino:')}</label>
                <VortexInput
                  value={calculateForm.destination}
                  onChange={(v) => onCalculateFormChange({ ...calculateForm, destination: v })}
                  required
                />
              </div>
              <div>
                <label className="block font-semibold text-[var(--vtx-textSecondary)] mb-1">Unidad Tracto:</label>
                <VortexInput
                  value={calculateForm.tractorUnitCode}
                  onChange={(v) => onCalculateFormChange({ ...calculateForm, tractorUnitCode: v })}
                  required
                />
              </div>
              <div>
                <label className="block font-semibold text-[var(--vtx-textSecondary)] mb-1">{vt('Operador:')}</label>
                <VortexInput
                  value={calculateForm.driverFullName}
                  onChange={(v) => onCalculateFormChange({ ...calculateForm, driverFullName: v })}
                  required
                />
              </div>
              <div>
                <label className="block font-semibold text-[var(--vtx-textSecondary)] mb-1">Distancia Total (Km):</label>
                <VortexInput
                  type="number"
                  value={String(calculateForm.totalDistanceKm)}
                  onChange={(v) => onCalculateFormChange({ ...calculateForm, totalDistanceKm: Number(v) })}
                  required
                />
              </div>
              <div>
                <label className="block font-semibold text-[var(--vtx-textSecondary)] mb-1">Ingreso Flete ($):</label>
                <VortexInput
                  type="number"
                  value={String(calculateForm.freightRevenue)}
                  onChange={(v) => onCalculateFormChange({ ...calculateForm, freightRevenue: Number(v) })}
                  required
                />
              </div>
              <div>
                <label className="block font-semibold text-[var(--vtx-textSecondary)] mb-1">Gasto Diésel ($):</label>
                <VortexInput
                  type="number"
                  value={String(calculateForm.dieselFuelCost)}
                  onChange={(v) => onCalculateFormChange({ ...calculateForm, dieselFuelCost: Number(v) })}
                  required
                />
              </div>
              <div>
                <label className="block font-semibold text-[var(--vtx-textSecondary)] mb-1">Gasto Casetas ($):</label>
                <VortexInput
                  type="number"
                  value={String(calculateForm.tollCost)}
                  onChange={(v) => onCalculateFormChange({ ...calculateForm, tollCost: Number(v) })}
                  required
                />
              </div>
              <div className="col-span-2">
                <label className="block font-semibold text-[var(--vtx-textSecondary)] mb-1">Sueldo / Comisión Operador ($):</label>
                <VortexInput
                  type="number"
                  value={String(calculateForm.driverPayrollCost)}
                  onChange={(v) => onCalculateFormChange({ ...calculateForm, driverPayrollCost: Number(v) })}
                  required
                />
              </div>
            </div>

            <div className="flex justify-end gap-2 pt-3 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton
                type="button"
                variant="secondary"
                onClick={onCloseCalculateModal}
              >
                
                {vt('Cancelar')}
              </VortexButton>
              <VortexButton
                type="submit"
                variant="primary"
                loading={loading} disabled={loading}
              >
                Calcular y Guardar
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showClosureModal && (
        <VortexModal
          isOpen={true}
          onClose={onCloseClosureModal}
          title={
            <div className="flex items-center gap-2">
              <ShieldCheck className="h-5 w-5 text-[var(--vtx-semanticCryoText)]" />
              <span>Formalizar Cierre Operativo de Viaje</span>
            </div>
          }
          maxWidthClass="max-w-lg"
        >
          <form onSubmit={onRegisterClosure} className="space-y-4 text-xs">
            <div>
              <label className="block font-semibold text-[var(--vtx-textSecondary)] mb-1">Tipo de Cierre:</label>
              <VortexSelect
                value={String(closureForm.closureTypeId)}
                onChange={(v) => onClosureFormChange({ ...closureForm, closureTypeId: Number(v) })}
                options={closureTypes.map((t) => ({
                  value: String(t.id),
                  label: `${t.code} - ${t.name} ${t.requiresSupervisorApproval ? '(Requiere Supervisor)' : ''}`,
                }))}
              />
            </div>

            <div>
              <label className="block font-semibold text-[var(--vtx-textSecondary)] mb-1">Notas de Cierre Operativo:</label>
              <VortexTextarea
                value={closureForm.closureNotes}
                onChange={(v) => onClosureFormChange({ ...closureForm, closureNotes: v })}
                rows={3}
                required
              />
            </div>

            <div className="p-3 bg-[var(--vtx-bgSurface)] rounded border border-[var(--vtx-borderDefault)]">
              <VortexCheckbox
                checked={closureForm.supervisorAuthorized}
                onChange={(checked) => onClosureFormChange({ ...closureForm, supervisorAuthorized: checked })}
                label="Autorización de Supervisor Operativo de Flota (Firma Control)"
              />
            </div>

            <div className="flex justify-end gap-2 pt-3 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton
                type="button"
                variant="secondary"
                onClick={onCloseClosureModal}
              >
                
                {vt('Cancelar')}
              </VortexButton>
              <VortexButton
                type="submit"
                variant="primary"
                disabled={loading}
              >
                Firmar y Cerrar Viaje
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showAuditModal && (
        <VortexModal
          isOpen={true}
          onClose={onCloseAuditModal}
          title={
            <div className="flex items-center gap-2">
              <DollarSign className="h-5 w-5 text-[var(--vtx-semanticOkText)]" />
              <span>Auditoría Financiera de Rentabilidad</span>
            </div>
          }
          maxWidthClass="max-w-lg"
        >
          <form onSubmit={onAuditFinancials} className="space-y-4 text-xs">
            <div>
              <label className="block font-semibold text-[var(--vtx-textSecondary)] mb-1">Dictamen del Auditor:</label>
              <VortexTextarea
                value={auditForm.auditorNotes}
                onChange={(v) => onAuditFormChange({ ...auditForm, auditorNotes: v })}
                rows={3}
                required
              />
            </div>

            <div className="p-3 bg-[var(--vtx-semanticOkBg)] rounded border border-[var(--vtx-semanticOkBorder)]">
              <VortexCheckbox
                checked={auditForm.approved}
                onChange={(checked) => onAuditFormChange({ ...auditForm, approved: checked })}
                label="Aprobar Liquidación y Certificar Margen Financiero"
              />
            </div>

            <div className="flex justify-end gap-2 pt-3 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton
                type="button"
                variant="secondary"
                onClick={onCloseAuditModal}
              >
                
                {vt('Cancelar')}
              </VortexButton>
              <VortexButton
                type="submit"
                variant="success"
                loading={loading} disabled={loading}
              >
                Completar Auditoría
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
};
