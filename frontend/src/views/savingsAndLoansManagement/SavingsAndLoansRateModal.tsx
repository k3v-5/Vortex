import React from 'react';
import {
  useVortexTheme,
  VortexModal,
  VortexInput,
  VortexButton,
  VortexSpinner,
  VortexDataTable,
  type VortexDataTableColumn, useVortexI18n,
} from '../../components/vortex';
import type {
  CreateOrUpdateVehicleRateRequest,
  AgreementVehicleRateDto,
} from './savingsAndLoansTypes';

interface SavingsAndLoansRateModalProps {
  actionLoading: boolean;
  isRateModalOpen: boolean;
  setIsRateModalOpen: (open: boolean) => void;
  rateForm: CreateOrUpdateVehicleRateRequest;
  setRateForm: React.Dispatch<React.SetStateAction<CreateOrUpdateVehicleRateRequest>>;
  onSaveRate: (e: React.FormEvent) => void;
  selectedAgreementRates: AgreementVehicleRateDto[];
  rateColumns: VortexDataTableColumn<AgreementVehicleRateDto>[];
}

export const SavingsAndLoansRateModal: React.FC<SavingsAndLoansRateModalProps> = ({
  actionLoading,
  isRateModalOpen,
  setIsRateModalOpen,
  rateForm,
  setRateForm,
  onSaveRate,
  selectedAgreementRates,
  rateColumns,
}) => {
  const { t } = useVortexI18n();
  const { tokens } = useVortexTheme();

  return (
    <VortexModal
      isOpen={isRateModalOpen}
      onClose={() => setIsRateModalOpen(false)}
      title="Tarifario Acordado por Categoría de Unidad"
    >
      <div className="space-y-4">
        <form
          onSubmit={onSaveRate}
          className="space-y-3 p-3 rounded-xl border"
          style={{ borderColor: tokens.borderDefault, backgroundColor: tokens.bgElevated }}
        >
          <h4 className="text-xs font-bold uppercase tracking-wider text-[var(--vtx-semanticOkText)]">
            Agregar o Actualizar Tarifa por Categoría
          </h4>

          <div className="grid grid-cols-2 gap-2">
            <div>
              <label className="block text-[11px] font-semibold mb-1" style={{ color: tokens.textSecondary }}>
                Código de Categoría
              </label>
              <VortexInput
                required
                value={rateForm.vehicleCategoryCode}
                onChange={val => setRateForm(prev => ({ ...prev, vehicleCategoryCode: String(val) }))}
                placeholder="ej. TRACTO_5TA"
              />
            </div>
            <div>
              <label className="block text-[11px] font-semibold mb-1" style={{ color: tokens.textSecondary }}>
                Nombre de Categoría
              </label>
              <VortexInput
                required
                value={rateForm.vehicleCategoryName}
                onChange={val => setRateForm(prev => ({ ...prev, vehicleCategoryName: String(val) }))}
                placeholder="ej. Tractocamión Quinta Rueda"
              />
            </div>
          </div>

          <div className="grid grid-cols-3 gap-2">
            <div>
              <label className="block text-[11px] font-semibold mb-1" style={{ color: tokens.textSecondary }}>
                Tarifa Acordada ($)
              </label>
              <VortexInput
                type="number"
                required
                value={rateForm.agreedRate}
                onChange={val => setRateForm(prev => ({ ...prev, agreedRate: Number(val) }))}
              />
            </div>
            <div>
              <label className="block text-[11px] font-semibold mb-1" style={{ color: tokens.textSecondary }}>
                Hora Extra ($)
              </label>
              <VortexInput
                type="number"
                value={rateForm.overtimeRatePerHour}
                onChange={val => setRateForm(prev => ({ ...prev, overtimeRatePerHour: Number(val) }))}
              />
            </div>
            <div>
              <label className="block text-[11px] font-semibold mb-1" style={{ color: tokens.textSecondary }}>
                Costo Maniobra ($)
              </label>
              <VortexInput
                type="number"
                value={rateForm.maneuverCost}
                onChange={val => setRateForm(prev => ({ ...prev, maneuverCost: Number(val) }))}
              />
            </div>
          </div>

          <div className="flex justify-end pt-1">
            <VortexButton variant="primary" size="sm" type="submit" disabled={actionLoading}>
              {actionLoading ? <VortexSpinner size="sm" /> : 'Guardar Tarifa'}
            </VortexButton>
          </div>
        </form>

        <VortexDataTable
          data={selectedAgreementRates}
          columns={rateColumns}
          emptyMessage="Sin tarifas registradas para este convenio"
        />

        <div className="flex justify-end pt-2">
          <VortexButton variant="secondary" onClick={() => setIsRateModalOpen(false)}>
            
            {t('Cerrar')}
          </VortexButton>
        </div>
      </div>
    </VortexModal>
  );
};
